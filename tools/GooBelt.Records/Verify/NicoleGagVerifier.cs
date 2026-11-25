using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's large ball gags (bondage mode, docs/spec/quests/nicoles-ring.md "Bondage"): per color a Nicole-only inventory and rendered pair built from DD
// Expansion's "Ebonite Gag (Large Ball) (Harness)". Literal FormIDs, keywords and sources, independent of the builder (probed in DD NG on 2026-11-25).
internal static class NicoleGagVerifier
{
    private static readonly FormKey Lockable = new(GameForms.DeviousAssets, 0x003894);
    private static readonly FormKey DeviousGag = new(GameForms.DeviousAssets, 0x007EB8);
    private static readonly FormKey DialGagHard = new(GameForms.DeviousIntegration, 0x07C51F);
    private static readonly FormKey DeviousGagLarge = new(GameForms.DeviousIntegration, 0x0840F7);
    private static readonly FormKey GagEnchantment = new(GameForms.DeviousIntegration, 0x02B078);

    // Piece, inventory FormID, color, the ArmorAddons the rendered record links (the Black gag also has the race variants).
    private static readonly (string Piece, uint Id, string Colour, uint[] Armatures)[] Gags =
    [
        ("BlackGag", 0xAD6, "Black", [0x047C02, 0x200007, 0x20002F, 0x20010A, 0x2000D0]),
        ("RedGag", 0xAD8, "Red", [0x001D97]),
        ("WhiteGag", 0xADA, "White", [0x001D9E]),
    ];

    internal static IEnumerable<string> RenderedEditorIds => Gags.Select(gag => $"GooBelt_Nicole{gag.Piece}_Rendered");

    // Properties that belong only to the player-facing devices, plus the panel gag's Special menu and the bondage items' equip gate.
    private static readonly string[] Forbidden =
    [
        "GooProtectionQuest", "WardedMonitor", "WardedLockoutKeywords", "ObeysWardedLockout", "ObeysEvolutionLock", "EvolutionQuest",
        "ObeysPureGooLock", "PureGooQuest", "ObeysPureGooSuitLock", "HasWardedMenu", "WardedLockoutMsg", "UD_SpecialMenuInteraction",
        "UD_SpecialMenuInteractionWH", "TiesArms", "HideOnEquipKeyword", "RequiresBondageMode", "UD_LockList", "UD_LockNameList", "BondageType",
    ];

    public static void Verify(VerificationContext context)
    {
        var mod = context.Mod;
        var main = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection");
        var controller = main?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_QuestController");
        foreach (var (piece, id, colour, armatures) in Gags)
        {
            var label = $"Nicole's {piece}";
            var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"GooBelt_Nicole{piece}_Inventory");
            var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"GooBelt_Nicole{piece}_Rendered");
            context.Check($"{label} records exist at {id:X6} and {id + 1:X6}",
                inventory?.FormKey == new FormKey(GameForms.GooBelt, id) && rendered?.FormKey == new FormKey(GameForms.GooBelt, id + 1));
            context.Check($"the quest controller links {label} ({id:X6}, {id + 1:X6})",
                controller is not null
                && context.ObjectProperty(controller, $"Nicole{piece}Inventory") == new FormKey(GameForms.GooBelt, id)
                && context.ObjectProperty(controller, $"Nicole{piece}Rendered") == new FormKey(GameForms.GooBelt, id + 1));
            if (inventory is null || rendered is null)
            {
                continue;
            }

            context.Check($"{label} inventory is named \"Nicole's {colour} Large Ball Gag\" and the rendered record is nameless",
                inventory.Name?.String == $"Nicole's {colour} Large Ball Gag" && string.IsNullOrEmpty(rendered.Name?.String));
            context.Check($"{label} rendered keywords are the DD gag's (gag, dial-lock gag, large gag, lockable) plus quest item, UD, NoHide and ours, and no panel, plug or other device keyword",
                (rendered.Keywords ?? []).Select(keyword => keyword.FormKey).ToHashSet().SetEquals(
                [
                    DeviousGag, DialGagHard, DeviousGagLarge, Lockable, GameForms.ZadQuestItem, GameForms.UdUnforgivingDevice, GameForms.ZadNoHide,
                    GameForms.MagicDisallowEnchanting, GameForms.VendorNoSale, GameForms.SexLabNoStrip, FormIds.DeviceKeyword,
                ]));
            context.Check($"{label} inventory has the quest-item and inventory-device keywords and no worn-device keyword",
                context.HasKeyword(inventory, GameForms.ZadQuestItem) && context.HasKeyword(inventory, GameForms.ZadInventoryDevice)
                && !context.HasKeyword(inventory, DeviousGag));
            context.Check($"{label} wears slot 44 (0x4000) on the rendered record only",
                rendered.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x4000 && inventory.BodyTemplate?.FirstPersonFlags == 0);
            context.Check($"{label} rendered carries zad_enchGag (Integration 02B078)", rendered.ObjectEffect.FormKey == GagEnchantment);
            context.Check($"{label} rendered links exactly DD's own ArmorAddons {string.Join(", ", armatures.Select(armature => armature.ToString("X6")))}",
                rendered.Armature.Select(link => link.FormKey).SequenceEqual(armatures.Select(armature => new FormKey(GameForms.DeviousExpansion, armature))));
            context.Check($"{label} inventory and rendered use DD's ball gag model",
                inventory.WorldModel?.Female?.Model?.File.GivenPath == @"Devious\Expansion\GagEboniteHarnessBall_go.nif"
                && rendered.WorldModel?.Female?.Model?.File.GivenPath == @"Devious\Expansion\GagEboniteHarnessBall_go.nif");

            var script = context.Script(rendered, "GooBelt_SoulGooRenderScript");
            context.Check($"{label} rendered uses GooBelt_SoulGooRenderScript (not the panel gag's, so no plug), is Nicole-only, with no key route, no Locks section and no menu or quest wiring",
                script is not null && rendered.VirtualMachineAdapter?.Scripts.Count == 1
                && context.BoolProperty(script, "NicoleOnly") == true && context.BoolProperty(script, "KeyUnlockable") == false
                && script.Properties.All(property => !Forbidden.Contains(property.Name)));
            var inventoryScript = context.Script(inventory, "GooBelt_EquipScript");
            context.Check($"{label} inventory has the equip script with no bondage gate (the gag is not a bondage-mode item) and no quest or Warded wiring",
                inventoryScript is not null && inventoryScript.Properties.All(property => !Forbidden.Contains(property.Name)));
            context.Check($"{label} is in no recipe and no form list",
                mod.ConstructibleObjects.All(recipe => recipe.CreatedObject.FormKey != inventory.FormKey && recipe.Items?.All(entry => entry.Item.Item.FormKey != inventory.FormKey) != false)
                && mod.FormLists.All(list => list.Items?.All(item => item.FormKey != inventory.FormKey && item.FormKey != rendered.FormKey) != false));
        }

        context.Check("no Nicole gag has a panel keyword or a plug: the panel gag keyword is only on the Soul-Goo panel gag",
            mod.Armors.Where(armor => context.HasKeyword(armor, GameForms.ZadDeviousGagPanel)).Select(armor => armor.EditorID ?? "")
                .Order().SequenceEqual(["GooBelt_SoulGooGag_Rendered"]));
    }
}
