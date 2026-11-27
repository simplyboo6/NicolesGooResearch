using System.Text;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class WardedLockoutVerifier
{
    // Only the Warded records start the removal lockout (monitor and counting keywords). The Goo-Steel belt, bra,
    // evolving belt and prototype Soul-Goo belt, like the collar and cuffs, obey it but carry none of that wiring.
    public static void VerifyLockoutWiring(VerificationContext context)
    {
        var mod = context.Mod;

        IReadOnlyList<FormKey>? Keywords(ScriptEntry script, string name) =>
            script.Properties.OfType<ScriptObjectListProperty>().SingleOrDefault(property => property.Name == name)
                ?.Objects.Select(entry => entry.Object.FormKey).ToList();

        var wardedInventories = new (string EditorId, FormKey[]? Keywords)[]
        {
            ("GooBelt_WardedBelt_Inventory", [GameForms.ZadPlugAnal, GameForms.ZadPlugVaginal, GameForms.ZadPiercingsVaginal]),
            ("GooBelt_WardedBra_Inventory", [GameForms.ZadPiercingsNipple]),
            ("GooBelt_WardedCollar_Inventory", null),
            ("GooBelt_WardedArmCuffs_Inventory", null),
            ("GooBelt_WardedLegCuffs_Inventory", null),
        };
        foreach (var (editorId, expected) in wardedInventories)
        {
            var script = mod.Armors.SingleOrDefault(armor => armor.EditorID == editorId)?.VirtualMachineAdapter?.Scripts
                .SingleOrDefault(candidate => candidate.Name == "GooBelt_EquipScript");
            if (script is null)
            {
                context.Check($"{editorId} has an equip script", false);
                continue;
            }

            if (expected is null)
            {
                // The collar and cuffs obey the lockout but can never start one.
                context.Check($"{editorId} has no lockout keywords", Keywords(script, "WardedLockoutKeywords") is null);
                context.Check($"{editorId} has no WardedMonitor", context.ObjectProperty(script, "WardedMonitor") is null);
                continue;
            }

            context.Check($"{editorId} WardedMonitor link", context.ObjectProperty(script, "WardedMonitor") == FormIds.WardedMonitor);
            context.Check($"{editorId} lockout keywords", Keywords(script, "WardedLockoutKeywords")?.SequenceEqual(expected) == true);
        }

        var gooSteelInventories = new[] { "GooBelt_GooResistant_Inventory", "GooBelt_GooSteelBra_Inventory", "GooBelt_EvolvingBelt_Inventory", "GooBelt_PureGooBelt_Inventory" };
        foreach (var editorId in gooSteelInventories)
        {
            var script = mod.Armors.SingleOrDefault(armor => armor.EditorID == editorId)?.VirtualMachineAdapter?.Scripts
                .SingleOrDefault(candidate => candidate.Name == "GooBelt_EquipScript");
            context.Check($"{editorId} has no WardedMonitor or lockout keywords",
                script is not null && script.Properties.All(property => property.Name is not ("WardedMonitor" or "WardedLockoutKeywords")));
        }

        var wardedRendered = new[]
        {
            "GooBelt_WardedBelt_Rendered", "GooBelt_WardedBra_Rendered", "GooBelt_WardedCollar_Rendered",
            "GooBelt_WardedArmCuffs_Rendered", "GooBelt_WardedLegCuffs_Rendered",
        };
        var obeyOnlyRendered = new[]
        {
            "GooBelt_GooResistant_Rendered", "GooBelt_GooSteelBra_Rendered", "GooBelt_EvolvingBelt_Rendered", "GooBelt_PureGooBelt_Rendered",
        };
        var renderScripts = new[] { "GooBelt_BeltRenderScript", "GooBelt_BraRenderScript", "GooBelt_CollarRenderScript", "GooBelt_CuffsRenderScript" };
        foreach (var armor in mod.Armors.Where(armor => armor.EditorID is not null && armor.EditorID.EndsWith("_Rendered", StringComparison.Ordinal)))
        {
            var script = armor.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => renderScripts.Contains(candidate.Name));
            var obeys = script is null ? null : context.BoolProperty(script, "ObeysWardedLockout");
            if (wardedRendered.Contains(armor.EditorID) || obeyOnlyRendered.Contains(armor.EditorID))
            {
                context.Check($"{armor.EditorID} obeys the Warded lockout", obeys == true);
            }
        }

        context.Check("ObeysWardedLockout is true on exactly the five Warded, four obey-only, five Black Soul-Goo, two Red and White Soul-Goo belt, four spare suit, 24 armored Soul-Goo, Soul-Goo gag, nine colored restraint and binding rendered records (Nicole's devices do not obey it)",
            mod.Armors.Count(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => context.BoolProperty(script, "ObeysWardedLockout") == true) == true) == 55);
    }

    public static void VerifyWardedMonitor(VerificationContext context)
    {
        var mod = context.Mod;
        var quest = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_WardedMonitor");
        context.Check("warded monitor quest exists", quest is not null);
        if (quest is null)
        {
            return;
        }

        context.Check("warded monitor is start-game enabled", quest.Flags.HasFlag(Quest.Flag.StartGameEnabled));
        context.Check("warded monitor is hidden", quest.Type == Quest.TypeEnum.None);
        context.Check("warded monitor has no stages or objectives", quest.Stages.Count == 0 && quest.Objectives.Count == 0);
        context.Check("warded monitor has exactly two aliases (ID 2 retired in 0.3.69)", quest.Aliases.Count == 2 && quest.NextAliasID == 3);

        var player = quest.Aliases.SingleOrDefault(alias => alias.ID == 0);
        context.Check("warded monitor alias 0 is Player forced to PlayerRef",
            player?.Name == "Player" && player.ForcedReference.FormKey == GameForms.PlayerRef);
        var charm = quest.Aliases.SingleOrDefault(alias => alias.ID == 1);
        context.Check("warded monitor alias 1 is WardCharm", charm?.Name == "WardCharm");
        context.Check("warded monitor charm alias is empty", charm is not null && charm.ForcedReference.IsNull && charm.UniqueActor.IsNull);
        context.Check("warded monitor charm alias is optional, quest object and reusable",
            charm?.Flags is { } flags
            && flags.HasFlag(QuestAlias.Flag.Optional)
            && flags.HasFlag(QuestAlias.Flag.QuestObject)
            && flags.HasFlag(QuestAlias.Flag.AllowReuseInQuest));

        var script = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_WardedMonitorScript");
        context.Check("warded monitor script exists", script is not null);
        if (script is not null)
        {
            var aliasProperty = script.Properties.OfType<ScriptObjectProperty>().SingleOrDefault(property => property.Name == "WardCharmAlias");
            context.Check("warded monitor WardCharmAlias is bound to alias 1",
                aliasProperty is not null && aliasProperty.Object.FormKey == quest.FormKey && aliasProperty.Alias == 1);
            context.Check("warded monitor WardedBeltRendered link", context.ObjectProperty(script, "WardedBeltRendered") == FormIds.WardedBeltRendered);
            context.Check("warded monitor WardedBraRendered link", context.ObjectProperty(script, "WardedBraRendered") == FormIds.WardedBraRendered);
            context.Check("warded monitor WardedCollarRendered link", context.ObjectProperty(script, "WardedCollarRendered") == FormIds.WardedCollarRendered);
            context.Check("warded monitor WardedArmCuffsRendered link", context.ObjectProperty(script, "WardedArmCuffsRendered") == FormIds.WardedArmCuffsRendered);
            context.Check("warded monitor WardedLegCuffsRendered link", context.ObjectProperty(script, "WardedLegCuffsRendered") == FormIds.WardedLegCuffsRendered);
            context.Check("warded monitor libs link", context.ObjectProperty(script, "libs") == GameForms.DdLibsQuest);
            context.Check("warded monitor EvolvingBeltRendered link", context.ObjectProperty(script, "EvolvingBeltRendered") == FormIds.EvolvingBeltRendered);
            context.Check("warded monitor PureGooBeltRendered link", context.ObjectProperty(script, "PureGooBeltRendered") == FormIds.PureGooBeltRendered);
            context.Check("warded monitor GooBeltDeviceKeyword link", context.ObjectProperty(script, "GooBeltDeviceKeyword") == FormIds.DeviceKeyword);
            context.Check("warded monitor GooSteelBeltRendered link", context.ObjectProperty(script, "GooSteelBeltRendered") == FormIds.GooResistantRendered);
            context.Check("warded monitor GooSteelBraRendered link", context.ObjectProperty(script, "GooSteelBraRendered") == FormIds.GooSteelBraRendered);
            context.Check("warded monitor SoulGooBeltRendered link", context.ObjectProperty(script, "SoulGooBeltRendered") == FormIds.SoulGooBeltRendered);
            context.Check("warded monitor SoulGooBeltRedRendered link", context.ObjectProperty(script, "SoulGooBeltRedRendered") == FormIds.SoulGooBeltRedRendered);
            context.Check("warded monitor SoulGooBeltWhiteRendered link", context.ObjectProperty(script, "SoulGooBeltWhiteRendered") == FormIds.SoulGooBeltWhiteRendered);
        }

        var aliasScript = quest.VirtualMachineAdapter?.Aliases.SingleOrDefault(candidate => candidate.Property.Alias == 0);
        context.Check("warded monitor Player alias script",
            aliasScript is not null
            && aliasScript.Property.Object.FormKey == quest.FormKey
            && aliasScript.Scripts.Count == 1
            && aliasScript.Scripts[0].Name == "GooBelt_WardedPlayerAlias");
        context.Check("warded monitor has no other alias scripts", quest.VirtualMachineAdapter?.Aliases.Count == 1);
        context.Check("Devious Curses is not a master of the warded monitor",
            !mod.ModHeader.MasterReferences.Any(reference => reference.Master == GameForms.DeviousCurses));
    }

    // Each slot has an empty Optional + QuestObject inventory and rendered alias that its script property is bound to, and the
    // slots cover the device type keyword of every player-wearable device in the built records (so a new kind of device
    // fails here until it has a slot). Nicole's own devices are skipped: she never goes to jail.
    public static void VerifyPlayerLocks(VerificationContext context)
    {
        var quest = context.Mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_PlayerLocks");
        context.Check("player locks quest exists at 000AEE", quest?.FormKey == FormIds.PlayerLocksQuest);
        if (quest is null)
        {
            return;
        }

        context.Check("player locks quest is start-game enabled and hidden",
            quest.Flags.HasFlag(Quest.Flag.StartGameEnabled) && quest.Type == Quest.TypeEnum.None);
        context.Check("player locks quest has only the quest-object aliases",
            quest.Aliases.Count == PlayerLockSlots.Slots.Length * 2 && quest.NextAliasID == PlayerLockSlots.NextAliasId);
        var script = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_PlayerLockScript");
        context.Check("player locks script exists", script is not null);
        if (script is not null)
        {
            context.Check("player locks libs link", context.ObjectProperty(script, "libs") == GameForms.DdLibsQuest);
            context.Check("player locks WardedBeltInventory link", context.ObjectProperty(script, "WardedBeltInventory") == FormIds.WardedBeltInventory);
            context.Check("player locks WardedBraInventory link", context.ObjectProperty(script, "WardedBraInventory") == FormIds.WardedBraInventory);
            context.Check("player locks WardedCollarInventory link", context.ObjectProperty(script, "WardedCollarInventory") == FormIds.WardedCollarInventory);
            context.Check("player locks WardedArmCuffsInventory link", context.ObjectProperty(script, "WardedArmCuffsInventory") == FormIds.WardedArmCuffsInventory);
            context.Check("player locks WardedLegCuffsInventory link", context.ObjectProperty(script, "WardedLegCuffsInventory") == FormIds.WardedLegCuffsInventory);
        }

        for (var slot = 0; slot < PlayerLockSlots.Slots.Length; slot++)
        {
            var name = PlayerLockSlots.Slots[slot].Slot;
            foreach (var rendered in new[] { false, true })
            {
                var id = rendered ? PlayerLockSlots.RenderedAliasId(slot) : PlayerLockSlots.InventoryAliasId(slot);
                var aliasName = PlayerLockSlots.AliasName(name, rendered);
                var alias = quest.Aliases.SingleOrDefault(candidate => candidate.ID == id);
                context.Check($"{aliasName} alias {id} exists, is empty, optional and a quest object",
                    alias is not null
                    && alias.Name == aliasName
                    && alias.Type == QuestAlias.TypeEnum.Reference
                    && alias.Flags == PlayerLockSlots.AliasFlags
                    && alias.ForcedReference.IsNull
                    && alias.UniqueActor.IsNull
                    && alias.Conditions.Count == 0);

                var propertyName = PlayerLockSlots.PropertyName(name, rendered);
                var property = script?.Properties.OfType<ScriptObjectProperty>().SingleOrDefault(candidate => candidate.Name == propertyName);
                context.Check($"warded monitor {propertyName} is bound to alias {id}",
                    property is not null && property.Object.FormKey == quest.FormKey && property.Alias == id);
            }
        }

        context.Check("warded monitor RingKeyword link", script is not null && context.ObjectProperty(script, "RingKeyword") == FormIds.DeviousRing);

        var slotKeywords = PlayerLockSlots.Slots.Select(candidate => candidate.Keyword).ToHashSet();
        var playerKeywords = new HashSet<FormKey>();
        foreach (var inventory in context.Mod.Armors)
        {
            var equipScript = context.Script(inventory, "GooBelt_EquipScript");
            if (equipScript is null)
            {
                continue;
            }

            var renderedKey = context.ObjectProperty(equipScript, "deviceRendered");
            var renderedArmor = context.Mod.Armors.SingleOrDefault(candidate => candidate.FormKey == renderedKey);
            var renderScript = renderedArmor?.VirtualMachineAdapter?.Scripts
                .SingleOrDefault(candidate => candidate.Name.EndsWith("RenderScript", StringComparison.Ordinal));
            if (renderScript is not null && context.BoolProperty(renderScript, "NicoleOnly") == true)
            {
                continue;
            }

            var keyword = context.ObjectProperty(equipScript, "zad_DeviousDevice");
            if (keyword is { } found)
            {
                playerKeywords.Add(found);
            }
        }

        context.Check("the player's devices were found for the quest-object slot check", playerKeywords.Count > 0);
        foreach (var keyword in playerKeywords)
        {
            context.Check($"a quest-object slot covers the device keyword {keyword}", slotKeywords.Contains(keyword));
        }
    }
}
