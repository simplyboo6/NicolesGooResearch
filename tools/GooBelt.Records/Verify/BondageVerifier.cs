using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Bondage mode, batch A: the Soul-Goo panel gag and its monitor. Slots, keywords and FormIDs are written out here
// independently of the builder; the world model is read from the DD source record it is copied from.
internal static class BondageVerifier
{
    private static readonly FormKey GagInventoryId = new(GameForms.GooBelt, 0x0008AB);
    private static readonly FormKey GagRenderedId = new(GameForms.GooBelt, 0x0008AC);
    private static readonly FormKey MonitorId = new(GameForms.GooBelt, 0x0008AD);
    private static readonly FormKey GagKeyword = new(GameForms.DeviousAssets, 0x007EB8);
    private static readonly FormKey PanelKeyword = new(GameForms.DeviousAssets, 0x01F306);
    private static readonly FormKey LockableKeyword = new(GameForms.DeviousAssets, 0x003894);
    private static readonly FormKey GagArmature = new(GameForms.DeviousExpansion, 0x0116DE);
    private static readonly FormKey GagEnchantment = new(GameForms.DeviousExpansion, 0x00DFD3);
    private static readonly FormKey PanelGagMenu = new(GameForms.UnforgivingDevices, 0x15289C);
    private static readonly FormKey GagSource = new(GameForms.DeviousExpansion, 0x00D4F3);

    public static void Verify(VerificationContext context)
    {
        var mod = context.Mod;
        var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_SoulGooGag_Inventory");
        var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_SoulGooGag_Rendered");
        context.Check("gag inventory exists at 0008AB", inventory?.FormKey == GagInventoryId);
        context.Check("gag rendered exists at 0008AC", rendered?.FormKey == GagRenderedId);
        if (inventory is not null && rendered is not null)
        {
            VerifyArmors(context, inventory, rendered);
        }

        // Key unlocking is disabled on the gag alone.
        context.Check("KeyUnlockable is set (false) only on the gag rendered record",
            mod.Armors.Where(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => script.Properties.Any(property => property.Name == "KeyUnlockable")) == true)
                .Select(armor => armor.EditorID)
                .SequenceEqual(["GooBelt_SoulGooGag_Rendered"]));
        context.Check("gag is in no recipe of ours",
            !mod.ConstructibleObjects.Any(recipe => recipe.CreatedObject.FormKeyNullable == GagInventoryId
                || recipe.Items?.Any(entry => entry.Item.Item.FormKey == GagInventoryId) == true));
        context.Check("gag is in no leveled list of ours",
            !mod.LeveledItems.Any(list => list.Entries?.Any(entry => entry.Data?.Reference.FormKey == GagInventoryId || entry.Data?.Reference.FormKey == GagRenderedId) == true));

        VerifyMonitor(context);
    }

    private static void VerifyArmors(VerificationContext context, Armor inventory, Armor rendered)
    {
        var sourcePath = Path.GetFullPath(GameForms.DeviousExpansionSource);
        var source = File.Exists(sourcePath)
            ? SkyrimMod.CreateFromBinary(sourcePath, SkyrimRelease.SkyrimSE).Armors.SingleOrDefault(armor => armor.FormKey == GagSource)
            : null;
        context.Check($"DD source gag inventory {GagSource} exists", source is not null);
        if (source is not null)
        {
            foreach (var (label, armor) in new[] { ("inventory", inventory), ("rendered", rendered) })
            {
                context.Check($"gag {label} world model path equals the DD source's",
                    source.WorldModel?.Female?.Model?.File.GivenPath is { Length: > 0 } path
                    && armor.WorldModel?.Female?.Model?.File.GivenPath == path);
            }
        }

        context.Check("gag rendered armature is exactly DD's 0116DE",
            rendered.Armature.Select(link => link.FormKey).SequenceEqual([GagArmature]));
        context.Check("gag rendered enchantment is DD's 00DFD3", rendered.ObjectEffect.FormKeyNullable == GagEnchantment);
        context.Check("gag rendered slot mask is 0x4000 (slot 44)", rendered.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x4000);
        var renderedKeywords = new[]
        {
            GagKeyword, PanelKeyword, LockableKeyword, GameForms.ZadQuestItem, GameForms.UdUnforgivingDevice, FormIds.DeviceKeyword,
        };
        context.Check("gag rendered keywords include gag, panel gag, lockable, quest item, UD device and our device keyword",
            renderedKeywords.All(keyword => context.HasKeyword(rendered, keyword)));
        context.Check("gag inventory has our device keyword", context.HasKeyword(inventory, FormIds.DeviceKeyword));

        var renderedScript = context.Script(rendered, "GooBelt_SoulGooGagRenderScript");
        context.Check("gag rendered VMAD script GooBelt_SoulGooGagRenderScript", renderedScript is not null);
        if (renderedScript is not null)
        {
            context.Check("gag UD_SpecialMenuInteraction is UD's panel gag menu",
                context.ObjectProperty(renderedScript, "UD_SpecialMenuInteraction") == PanelGagMenu);
            context.Check("gag UD_SpecialMenuInteractionWH is UD's panel gag menu",
                context.ObjectProperty(renderedScript, "UD_SpecialMenuInteractionWH") == PanelGagMenu);
            context.Check("gag ObeysWardedLockout", context.BoolProperty(renderedScript, "ObeysWardedLockout") == true);
            context.Check("gag KeyUnlockable is false", context.BoolProperty(renderedScript, "KeyUnlockable") == false);
            context.Check("gag RemovalToken", context.ObjectProperty(renderedScript, "RemovalToken") == FormIds.RemovalToken);
            context.Check("gag UD_DeviceKeyword is the gag keyword", context.ObjectProperty(renderedScript, "UD_DeviceKeyword") == GagKeyword);
        }

        var inventoryScript = context.Script(inventory, "GooBelt_EquipScript");
        context.Check("gag inventory VMAD script", inventoryScript is not null);
        if (inventoryScript is not null)
        {
            context.Check("gag inventory DestroyOnRemove is true", context.BoolProperty(inventoryScript, "DestroyOnRemove") == true);
            context.Check("gag inventory deviceRendered link", context.ObjectProperty(inventoryScript, "deviceRendered") == GagRenderedId);
            context.Check("gag inventory zad_DeviousDevice is the gag keyword", context.ObjectProperty(inventoryScript, "zad_DeviousDevice") == GagKeyword);
        }
    }

    private static void VerifyMonitor(VerificationContext context)
    {
        var quest = context.Mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_BondageMonitor");
        context.Check("bondage monitor quest exists at 0008AD", quest?.FormKey == MonitorId);
        if (quest is null)
        {
            return;
        }

        context.Check("bondage monitor is start-game enabled, run once, hidden, priority 0",
            quest.Flags == (Quest.Flag.StartGameEnabled | Quest.Flag.RunOnce)
            && quest.Type == Quest.TypeEnum.None
            && quest.Priority == 0);
        context.Check("bondage monitor has one Player alias forced to PlayerRef",
            quest.Aliases.Count == 1 && quest.NextAliasID == 1
            && quest.Aliases[0].ID == 0 && quest.Aliases[0].Name == "Player"
            && quest.Aliases[0].ForcedReference.FormKey == GameForms.PlayerRef);

        var script = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_BondageMonitorScript");
        context.Check("bondage monitor script exists", script is not null);
        if (script is not null)
        {
            context.Check("bondage monitor GagRendered link", context.ObjectProperty(script, "GagRendered") == GagRenderedId);
            context.Check("bondage monitor GagInventory link", context.ObjectProperty(script, "GagInventory") == GagInventoryId);
            context.Check("bondage monitor sets exactly those properties", script.Properties.Count == 2);
        }

        var aliasScript = quest.VirtualMachineAdapter?.Aliases.SingleOrDefault(candidate => candidate.Property.Alias == 0);
        context.Check("bondage monitor Player alias script",
            aliasScript is not null
            && aliasScript.Property.Object.FormKey == quest.FormKey
            && aliasScript.Scripts.Count == 1
            && aliasScript.Scripts[0].Name == "GooBelt_BondagePlayerAlias"
            && quest.VirtualMachineAdapter?.Aliases.Count == 1);
    }
}
