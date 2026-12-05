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

        context.Check("the visible quest has stages 10, 20 and 100 and objectives 10 (Alftand map marker) and 20 (Nicole)",
            visible.Stages.Select(stage => (int)stage.Index).SequenceEqual([10, 20, 100])
            && visible.Objectives.Select(objective => (int)objective.Index).SequenceEqual([10, 20])
            && visible.Objectives.Single(objective => objective.Index == 10).Targets.Single().AliasID == 2
            && visible.Objectives.Single(objective => objective.Index == 20).Targets.Single().AliasID == 0);

        context.Check("the visible quest aliases are optional Nicole, optional Alftand chest and optional Alftand map marker",
            visible.Aliases.Count == 3
            && visible.Aliases.Single(alias => alias.ID == 0).Flags == (QuestAlias.Flag.AllowDisabled | QuestAlias.Flag.Optional)
            && visible.Aliases.Single(alias => alias.ID == 0).ForcedReference.FormKeyNullable == ManualIds.NicoleRef
            && visible.Aliases.Single(alias => alias.ID == 1).Flags == QuestAlias.Flag.Optional
            && visible.Aliases.Single(alias => alias.ID == 1).ForcedReference.FormKeyNullable == GameForms.AlftandAnimonculoryChest
            && visible.Aliases.Single(alias => alias.ID == 2).Name == "Alftand"
            && visible.Aliases.Single(alias => alias.ID == 2).Flags == QuestAlias.Flag.Optional
            && visible.Aliases.Single(alias => alias.ID == 2).ForcedReference.FormKeyNullable == GameForms.AlftandMapMarker);

        context.Check("the manager aliases are an optional forced player and an optional Alftand chest",
            manager.Aliases.Count == 2
            && manager.Aliases.Single(alias => alias.ID == 0).Flags == QuestAlias.Flag.Optional
            && manager.Aliases.Single(alias => alias.ID == 0).ForcedReference.FormKeyNullable == GameForms.PlayerRef
            && manager.Aliases.Single(alias => alias.ID == 1).Flags == QuestAlias.Flag.Optional
            && manager.Aliases.Single(alias => alias.ID == 1).ForcedReference.FormKeyNullable == GameForms.AlftandAnimonculoryChest);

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
        context.Check("the manager carries GooBelt_DwemerControlMonitorScript with the implant, popups, globals, quest, location and chest alias",
            script is not null
            && context.ObjectProperty(script, "ImplantInventory") == FormIds.ImplantInventory
            && context.ObjectProperty(script, "ImplantRendered") == FormIds.ImplantRendered
            && context.ObjectProperty(script, "PierceMsg") == FormIds.DwemerImplantPierceMsg
            && context.ObjectProperty(script, "ErrorMsg") == FormIds.DwemerImplantErrorMsg
            && context.ObjectProperty(script, "WellnessMsg") == FormIds.DwemerImplantWellnessMsg
            && context.ObjectProperty(script, "DwemerImplantFound") == FormIds.DwemerImplantFound
            && context.ObjectProperty(script, "DwemerControl") == FormIds.DwemerControlQuest
            && context.ObjectProperty(script, "libs") == GameForms.DdLibsQuest
            && context.ObjectProperty(script, "AlftandLocation") == GameForms.AlftandLocation
            && script.Properties.Count == 10);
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
    }
}
