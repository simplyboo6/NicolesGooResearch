using System.Text;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class GooProtectionVerifier
{
    public static void Verify(
        VerificationContext context,
        ConstructibleObject? beltRecipe,
        ConstructibleObject? braRecipe,
        Key soulKey)
    {
        var mod = context.Mod;
        var visibleDd = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_VisibleDD");
        var recipeUnlocked = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_BeltRecipeUnlocked");
        var braRecipeUnlocked = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_BraRecipeUnlocked");
        context.Check("visible DD global exists", visibleDd is not null);
        context.Check("belt recipe global exists", recipeUnlocked is not null);
        context.Check("bra recipe global exists", braRecipeUnlocked is not null);
        context.Check("bra recipe global defaults to 0", braRecipeUnlocked is IGlobalIntGetter braGlobal && braGlobal.Data == 0);
        context.Check("belt recipe has unlock condition",
            beltRecipe?.Conditions.Any(condition => condition.Data is GetGlobalValueConditionData global
                && global.Global.Link.FormKey == recipeUnlocked?.FormKey
                && condition.CompareOperator == CompareOperator.EqualTo
                && ((ConditionFloat)condition).ComparisonValue == 1) == true);
        context.Check("bra recipe has unlock condition",
            braRecipe?.Conditions.Any(condition => condition.Data is GetGlobalValueConditionData global
                && global.Global.Link.FormKey == braRecipeUnlocked?.FormKey
                && condition.CompareOperator == CompareOperator.EqualTo
                && ((ConditionFloat)condition).ComparisonValue == 1) == true);

        var monitor = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooBelt_GuardMonitor");
        context.Check("guard monitor quest exists", monitor is not null);
        context.Check("guard monitor is start-game enabled", monitor?.Flags.HasFlag(Quest.Flag.StartGameEnabled) == true);
        context.Check("guard monitor is hidden", monitor?.Type == Quest.TypeEnum.None);
        context.Check("guard monitor runs once", monitor?.Flags.HasFlag(Quest.Flag.RunOnce) == true);
        context.Check("guard monitor has no objectives", monitor?.Objectives.Count == 0);
        context.Check("guard monitor has no stages", monitor?.Stages.Count == 0);
        var monitorScript = monitor?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_GuardMonitorScript");
        context.Check("guard monitor script exists", monitorScript is not null);
        context.Check("guard monitor VisibilityDD link", monitorScript is not null && context.ObjectProperty(monitorScript, "VisibleDD") == visibleDd?.FormKey);
        context.Check("guard monitor main quest link", monitorScript is not null && context.ObjectProperty(monitorScript, "GooProtection") == mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection")?.FormKey);
        context.Check("guard monitor libs link", monitorScript is not null && context.ObjectProperty(monitorScript, "libs") == GameForms.DdLibsQuest);

        context.Check("all quests use QuestFormVersion 0", mod.Quests.All(quest => quest.QuestFormVersion == 0));
        // Mutagen only writes the QSDT log entry header when Flags is non-null, and every vanilla entry has one.
        context.Check("every quest log entry with text has log entry flags (QSDT)", mod.Quests.All(quest =>
            quest.Stages.All(stage => stage.LogEntries.All(entry => string.IsNullOrEmpty(entry.Entry?.String) || entry.Flags is not null))));

        var main = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection");
        context.Check("main quest exists", main is not null);
        context.Check("main quest is a side quest", main?.Type == Quest.TypeEnum.SideQuest);
        context.Check("main quest is not start-game enabled", main?.Flags.HasFlag(Quest.Flag.StartGameEnabled) == false);
        context.Check("main quest has a name and description", !string.IsNullOrWhiteSpace(main?.Name?.String) && !string.IsNullOrWhiteSpace(main?.Description?.String));
        context.Check("main quest stages", main is not null && new ushort[] { 10, 20, 30, 40, 50, 60, 65, 70, 100 }.All(stage => main.Stages.Any(s => s.Index == stage)));
        context.Check("main quest completes at 100", main?.Stages.SingleOrDefault(s => s.Index == 100)?.LogEntries.Any(entry => entry.Flags == QuestLogEntry.Flag.CompleteQuest) == true);
        foreach (ushort stageIndex in new ushort[] { 10, 20, 30, 40, 50, 60, 65, 70, 100 })
        {
            context.Check($"main quest stage {stageIndex} has a non-empty log entry", !string.IsNullOrWhiteSpace(main?.Stages.SingleOrDefault(stage => stage.Index == stageIndex)?.LogEntries.SingleOrDefault()?.Entry?.String));
        }
        context.Check("every main quest objective has display text", main?.Objectives.All(objective => !string.IsNullOrWhiteSpace(objective.DisplayText?.String)) == true);
        context.Check("main quest objective 30 has no marker", main?.Objectives.SingleOrDefault(o => o.Index == 30)?.Targets.Count == 0);
        context.Check("main quest objective 40 has no marker", main?.Objectives.SingleOrDefault(o => o.Index == 40)?.Targets.Count == 0);
        context.Check("main quest objective 50 targets Nicole", main?.Objectives.SingleOrDefault(o => o.Index == 50)?.Targets.SingleOrDefault()?.AliasID == 2);
        context.Check("main quest objective 60 targets Nicole", main?.Objectives.SingleOrDefault(o => o.Index == 60)?.Targets.SingleOrDefault()?.AliasID == 2);
        context.Check("main quest objective 65 targets Nicole", main?.Objectives.SingleOrDefault(o => o.Index == 65)?.Targets.SingleOrDefault()?.AliasID == 2);
        context.Check("main quest objective 70 targets Nicole", main?.Objectives.SingleOrDefault(o => o.Index == 70)?.Targets.SingleOrDefault()?.AliasID == 2);
        context.Check("main quest objective 10 targets Wylandriah alias", main?.Objectives.SingleOrDefault(o => o.Index == 10)?.Targets.SingleOrDefault()?.AliasID == 1);
        context.Check("main quest objective 20 targets marker alias", main?.Objectives.SingleOrDefault(o => o.Index == 20)?.Targets.SingleOrDefault()?.AliasID == 4);
        context.Check("main quest has five aliases", main?.Aliases.Count == 5);
        context.Check("Wylandriah alias uses placed reference", main?.Aliases.SingleOrDefault(alias => alias.ID == 1)?.ForcedReference.FormKeyNullable == GameForms.WylandriahRef);
        context.Check("Nicole alias is optional", main?.Aliases.SingleOrDefault(alias => alias.ID == 2)?.Flags?.HasFlag(QuestAlias.Flag.Optional) == true);
        context.Check("Journal alias is optional", main?.Aliases.SingleOrDefault(alias => alias.ID == 3)?.Flags?.HasFlag(QuestAlias.Flag.Optional) == true);
        var mainScript = main?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_QuestController");
        context.Check("main quest script exists", mainScript is not null);
        context.Check("main quest SoulKey link", mainScript is not null && context.ObjectProperty(mainScript, "SoulKey") == soulKey.FormKey);
        context.Check("main quest BlackSoulGem is the filled Black Soul Gem (Skyrim 02E504)",
            mainScript is not null && context.ObjectProperty(mainScript, "BlackSoulGem") == new FormKey(GameForms.Skyrim, 0x02E504));
        context.Check("main quest ConcentratedGoo link", mainScript is not null && context.ObjectProperty(mainScript, "ConcentratedGoo") == GameForms.ConcentratedGoo);
        var gooResistantInventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Inventory");
        var gooResistantRendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Rendered");
        context.Check("main quest GooBeltInventory link", mainScript is not null && context.ObjectProperty(mainScript, "GooBeltInventory") == gooResistantInventory?.FormKey);
        context.Check("main quest GooBeltRendered link", mainScript is not null && context.ObjectProperty(mainScript, "GooBeltRendered") == gooResistantRendered?.FormKey);
        context.Check("main quest recipe global link", mainScript is not null && context.ObjectProperty(mainScript, "BeltRecipeUnlocked") == recipeUnlocked?.FormKey);
        context.Check("main quest bra recipe global link", mainScript is not null && context.ObjectProperty(mainScript, "BraRecipeUnlocked") == braRecipeUnlocked?.FormKey);
        context.Check("old warding belts are gone",
            !mod.Armors.Any(armor => armor.EditorID is "GooBelt_LesserWarding_Inventory" or "GooBelt_LesserWarding_Rendered"
                or "GooBelt_GreaterWarding_Inventory" or "GooBelt_GreaterWarding_Rendered"));
        context.Check("main quest has no warding belt links",
            mainScript is not null && mainScript.Properties.All(property => !property.Name.Contains("Warding", StringComparison.Ordinal)));
        context.Check("main quest marker alias is optional", main?.Aliases.SingleOrDefault(alias => alias.ID == 4)?.Flags?.HasFlag(QuestAlias.Flag.Optional) == true);
        context.Check("Nicole alias uses placed NPC", main?.Aliases.SingleOrDefault(alias => alias.ID == 2)?.ForcedReference.FormKeyNullable is not null);
        context.Check("Journal alias uses placed book", main?.Aliases.SingleOrDefault(alias => alias.ID == 3)?.ForcedReference.FormKeyNullable is not null);
        context.Check("marker alias uses placed marker", main?.Aliases.SingleOrDefault(alias => alias.ID == 4)?.ForcedReference.FormKeyNullable is not null);
        context.Check("main quest controller has NicoleRef", mainScript is not null && context.ObjectProperty(mainScript, "NicoleRef") is not null);
        context.Check("main quest controller has NicoleHouseFaction", mainScript is not null && context.ObjectProperty(mainScript, "NicoleHouseFaction") == FormIds.NicoleHouseFaction);

        var journal = mod.Books.SingleOrDefault(book => book.EditorID == "GooBelt_Journal");
        context.Check("journal exists", journal is not null);
        context.Check("journal has text", !string.IsNullOrWhiteSpace(journal?.BookText?.String));
        context.Check("journal raw model path", journal?.Model?.File.GivenPath == GameForms.JournalModel);
        context.Check("journal has inventory art", journal?.InventoryArt.FormKeyNullable == GameForms.JournalInventoryArt);

        var (journalRef, nicoleRef) = NicoleVerifier.Verify(context);

        var journalScript = journalRef?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_JournalScript");
        context.Check("journal ref has script", journalScript is not null);
        context.Check("journal has quest property", journalScript is ScriptEntry journalEntry && context.ObjectProperty(journalEntry, "GooProtection") == mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection")?.FormKey);

        var nicoleRefScript = nicoleRef?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_NicoleScript");
        context.Check("Nicole ref has script", nicoleRefScript is not null);
        context.Check("Nicole ref GooProtection property", nicoleRefScript is ScriptEntry nicoleEntry && context.ObjectProperty(nicoleEntry, "GooProtection") == main?.FormKey);

        var nicoleAlias = main?.Aliases.SingleOrDefault(alias => alias.ID == 2)?.ForcedReference.FormKeyNullable;
        var journalAlias = main?.Aliases.SingleOrDefault(alias => alias.ID == 3)?.ForcedReference.FormKeyNullable;
        var markerAlias = main?.Aliases.SingleOrDefault(alias => alias.ID == 4)?.ForcedReference.FormKeyNullable;
        context.Check("Nicole alias uses placed Nicole", nicoleAlias is not null && nicoleAlias == nicoleRef?.FormKey);
        context.Check("journal alias uses placed journal", journalAlias is not null && journalAlias == journalRef?.FormKey);
        context.Check("house objective points at journal", markerAlias == journalAlias);
    }
}
