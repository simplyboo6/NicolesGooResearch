using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Dwemer Control (docs/spec/quests/dwemer-control.md): the hidden manager, the visible quest, its chest and globals,
// the acquisition popups and the manager's dialogue view. The dialogue itself is checked in DialogueVerifier.
internal static class DwemerControlVerifier
{
    public static void Verify(VerificationContext context)
    {
        var mod = context.Mod;
        var manager = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooBelt_DwemerControlMonitor");
        var visible = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooBelt_DwemerControl");

        context.Check("the Dwemer Control manager exists at 000B22 and is start-game enabled, run once and Type None",
            manager?.FormKey == FormIds.DwemerControlMonitor
            && manager.Flags == (Quest.Flag.StartGameEnabled | Quest.Flag.RunOnce)
            && manager.Type == Quest.TypeEnum.None
            && manager.Stages.Count == 0
            && manager.Objectives.Count == 0);
        context.Check("the visible Dwemer Control quest exists at 000B23 as a non-SGE side quest",
            visible?.FormKey == FormIds.DwemerControlQuest
            && visible.Name?.String == "Dwemer Control"
            && visible.Type == Quest.TypeEnum.SideQuest
            && !visible.Flags.HasFlag(Quest.Flag.StartGameEnabled));

        if (manager is null || visible is null)
        {
            return;
        }

        context.Check("the visible quest has stages 10, 20 and 100 and fixed-target objectives 10 (door), 11 (chest) and 20 (Nicole)",
            visible.Stages.Select(stage => (int)stage.Index).SequenceEqual([10, 20, 100])
            && visible.Objectives.Select(objective => (int)objective.Index).SequenceEqual([10, 11, 20])
            && visible.Objectives.Single(objective => objective.Index == 10).Targets.Single().AliasID == 2
            && visible.Objectives.Single(objective => objective.Index == 11).Targets.Single().AliasID == 1
            && visible.Objectives.Single(objective => objective.Index == 20).Targets.Single().AliasID == 0
            && visible.Objectives.Single(objective => objective.Index == 10).DisplayText?.String
                == visible.Objectives.Single(objective => objective.Index == 11).DisplayText?.String);

        context.Check("the visible quest aliases are optional Nicole, an unforced optional chest and a forced optional Alftand door",
            visible.Aliases.Count == 3
            && visible.Aliases.Single(alias => alias.ID == 0).Flags == (QuestAlias.Flag.AllowDisabled | QuestAlias.Flag.Optional)
            && visible.Aliases.Single(alias => alias.ID == 0).ForcedReference.FormKeyNullable == ManualIds.NicoleRef
            && visible.Aliases.Single(alias => alias.ID == 1).Flags == QuestAlias.Flag.Optional
            && visible.Aliases.Single(alias => alias.ID == 1).Type == QuestAlias.TypeEnum.Reference
            && visible.Aliases.Single(alias => alias.ID == 1).ForcedReference.FormKeyNullable is null
            && visible.Aliases.Single(alias => alias.ID == 2).Name == "Alftand"
            && visible.Aliases.Single(alias => alias.ID == 2).Flags == QuestAlias.Flag.Optional
            && visible.Aliases.Single(alias => alias.ID == 2).ForcedReference.FormKeyNullable == GameForms.AlftandAnimonculoryDoor);

        context.Check("the manager aliases are an optional forced player and an unforced optional Alftand chest",
            manager.Aliases.Count == 2
            && manager.Aliases.Single(alias => alias.ID == 0).Flags == QuestAlias.Flag.Optional
            && manager.Aliases.Single(alias => alias.ID == 0).ForcedReference.FormKeyNullable == GameForms.PlayerRef
            && manager.Aliases.Single(alias => alias.ID == 1).Flags == QuestAlias.Flag.Optional
            && manager.Aliases.Single(alias => alias.ID == 1).Type == QuestAlias.TypeEnum.Reference
            && manager.Aliases.Single(alias => alias.ID == 1).ForcedReference.FormKeyNullable is null);

        context.Check("the Dwemer Implant found and discussed globals are integer 0 at 000B24 and 000B25",
            mod.Globals.SingleOrDefault(global => global.FormKey == FormIds.DwemerImplantFound) is GlobalInt { Data: 0 }
            && mod.Globals.SingleOrDefault(global => global.FormKey == FormIds.DwemerImplantDiscussed) is GlobalInt { Data: 0 });

        foreach (var (key, editorId) in new[]
                 {
                     (FormIds.DwemerImplantPierceMsg, "GooBelt_DwemerImplantPierceMsg"),
                     (FormIds.DwemerImplantErrorMsg, "GooBelt_DwemerImplantErrorMsg"),
                     (FormIds.DwemerImplantWellnessMsg, "GooBelt_DwemerImplantWellnessMsg"),
                 })
        {
            var message = mod.Messages.SingleOrDefault(candidate => candidate.FormKey == key);
            context.Check($"the acquisition popup {editorId} is a message box with one OK button",
                message?.EditorID == editorId
                && message.Flags.HasFlag(Message.Flag.MessageBox)
                && message.Description.String?.Length > 0
                && message.MenuButtons.Select(button => button.Text?.String).SequenceEqual(["OK"]));
        }

        var script = manager.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_DwemerControlMonitorScript");
        context.Check("the manager carries GooBelt_DwemerControlMonitorScript with the implant, popups, globals, quest and chest alias",
            script is not null
            && context.ObjectProperty(script, "ImplantInventory") == FormIds.ImplantInventory
            && context.ObjectProperty(script, "ImplantRendered") == FormIds.ImplantRendered
            && context.ObjectProperty(script, "PierceMsg") == FormIds.DwemerImplantPierceMsg
            && context.ObjectProperty(script, "ErrorMsg") == FormIds.DwemerImplantErrorMsg
            && context.ObjectProperty(script, "WellnessMsg") == FormIds.DwemerImplantWellnessMsg
            && context.ObjectProperty(script, "DwemerImplantFound") == FormIds.DwemerImplantFound
            && context.ObjectProperty(script, "DwemerControl") == FormIds.DwemerControlQuest
            && context.ObjectProperty(script, "libs") == GameForms.DdLibsQuest
            && script.Properties.Count == 9);
        var chestAlias = script?.Properties.OfType<ScriptObjectProperty>().SingleOrDefault(property => property.Name == "ChestAlias");
        context.Check("the manager's ChestAlias property points at its own alias 1",
            chestAlias is not null && chestAlias.Object.FormKey == manager.FormKey && chestAlias.Alias == 1);

        context.Check("the manager's player alias carries GooBelt_DwemerControlPlayerAlias",
            manager.VirtualMachineAdapter?.Aliases.Count == 1
            && manager.VirtualMachineAdapter.Aliases[0].Property.Alias == 0
            && manager.VirtualMachineAdapter.Aliases[0].Scripts.Single().Name == "GooBelt_DwemerControlPlayerAlias");

        var view = mod.DialogViews.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_DwemerControlView");
        context.Check("the manager owns the Dwemer Control dialogue view with the found-first branch",
            view is not null
            && view.Quest.FormKey == manager.FormKey
            && view.Branches.Select(link => link.FormKey).Contains(FormIds.DwemerImplantBranch));

        var repoRoot = VerifyPaths.RepoRoot();
        var utilsPath = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_Utils.psc");
        var monitorPath = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_DwemerControlMonitorScript.psc");
        var utils = File.Exists(utilsPath) ? File.ReadAllText(utilsPath) : string.Empty;
        var monitor = File.Exists(monitorPath) ? File.ReadAllText(monitorPath) : string.Empty;
        var tifPath = Path.Combine(repoRoot, "Scripts", "Source", "TIF_GooBelt_DwemerResearch.psc");
        var tif = File.Exists(tifPath) ? File.ReadAllText(tifPath) : string.Empty;
        context.Check("the marker follows the Animonculory cell, the watch is gated to Alftand and a failed lock is not retried",
            utils.Contains("ObjectReference Function AlftandChest()", StringComparison.Ordinal)
            && utils.Contains("ObjectReference Function AlftandAnimonculoryDoor()", StringComparison.Ordinal)
            && utils.Contains("Location Function AlftandLocation()", StringComparison.Ordinal)
            && monitor.Contains("GooBelt_Utils.AlftandChest()", StringComparison.Ordinal)
            && monitor.Contains("GooBelt_Utils.AlftandAnimonculoryDoor()", StringComparison.Ordinal)
            && monitor.Contains("GooBelt_Utils.AlftandLocation()", StringComparison.Ordinal)
            && monitor.Contains("loc_playerCell == loc_chestCell", StringComparison.Ordinal)
            && monitor.Contains("ForceRefTo(loc_chest)", StringComparison.Ordinal)
            && monitor.Contains("Function ArmWatch()", StringComparison.Ordinal)
            && monitor.Contains("Function InAlftand()", StringComparison.Ordinal)
            && monitor.Contains("_acquireFailed = True", StringComparison.Ordinal)
            && monitor.Contains("!_acquireFailed", StringComparison.Ordinal)
            && monitor.Contains("DwemerControl.GetAlias(1)", StringComparison.Ordinal)
            && monitor.Contains("loc_chestAlias.ForceRefTo(loc_chest)", StringComparison.Ordinal)
            && monitor.Contains("if !DwemerControl.IsObjectiveDisplayed(11)", StringComparison.Ordinal)
            && monitor.Contains("SetObjectiveDisplayed(10, False)", StringComparison.Ordinal)
            && monitor.Contains("SetObjectiveDisplayed(11, True)", StringComparison.Ordinal)
            && monitor.Contains("if !DwemerControl.IsObjectiveDisplayed(10)", StringComparison.Ordinal)
            && monitor.Contains("SetObjectiveDisplayed(11, False)", StringComparison.Ordinal)
            && monitor.Contains("SetObjectiveDisplayed(10, True)", StringComparison.Ordinal)
            && tif.Contains("loc_monitor.EnsureMarker()", StringComparison.Ordinal)
            && tif.IndexOf("loc_monitor.EnsureMarker()", StringComparison.Ordinal) < tif.IndexOf("loc_quest.SetObjectiveDisplayed(10, True)", StringComparison.Ordinal));

        var markerTargetStart = monitor.IndexOf("ObjectReference Function MarkerTarget()", StringComparison.Ordinal);
        var markerTargetEnd = markerTargetStart < 0
            ? -1
            : monitor.IndexOf("EndFunction", markerTargetStart, StringComparison.Ordinal);
        var markerTarget = markerTargetStart >= 0 && markerTargetEnd > markerTargetStart
            ? monitor[(markerTargetStart + "ObjectReference Function MarkerTarget()".Length)..markerTargetEnd]
            : string.Empty;
        var chestReturn = markerTarget.IndexOf("return loc_chest", StringComparison.Ordinal);
        var doorReturn = markerTarget.IndexOf("return loc_door", StringComparison.Ordinal);
        context.Check("MarkerTarget prefers the chest over the door",
            chestReturn >= 0 && doorReturn > chestReturn);

        var seedStart = monitor.IndexOf("Function EnsureChestItem()", StringComparison.Ordinal);
        var seedEnd = seedStart < 0
            ? -1
            : monitor.IndexOf("EndFunction", seedStart, StringComparison.Ordinal);
        var seed = seedStart >= 0 && seedEnd > seedStart
            ? monitor[(seedStart + "Function EnsureChestItem()".Length)..seedEnd]
            : string.Empty;
        var seedLookup = seed.IndexOf("GooBelt_Utils.AlftandChest()", StringComparison.Ordinal);
        var seedAlias = seed.IndexOf("ChestAlias.GetReference()", StringComparison.Ordinal);
        context.Check("EnsureChestItem resolves the chest by ID and only seeds it while its cell is loaded",
            seedLookup >= 0
            && seedAlias > seedLookup
            && seed.Contains("loc_player.GetParentCell()", StringComparison.Ordinal)
            && seed.Contains("loc_chest.GetParentCell()", StringComparison.Ordinal)
            && seed.Contains("loc_playerCell != loc_chestCell", StringComparison.Ordinal)
            && seed.Contains("AddItem(ImplantInventory, 1)", StringComparison.Ordinal));
    }
}
