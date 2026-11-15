using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Trapped in Wards records (docs/spec/quests/trapped-in-wards.md "Trapped in Wards quest"): the quest, the mirror global, Nicole's two topics and
// the monitor wiring. Expectations are written out independently of the builder.
internal static class TrappedVerifier
{
    public static void Verify(VerificationContext context)
    {
        var mod = context.Mod;
        var quest = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_TrappedInWards");
        var nicole = mod.Npcs.SingleOrDefault(npc => npc.EditorID == "GooBelt_Nicole");
        context.Check("Trapped in Wards quest exists at its fixed FormID", quest?.FormKey == FormIds.TrappedInWardsQuest);
        if (quest is null)
        {
            return;
        }

        context.Check("Trapped in Wards is not start-game-enabled and has no script",
            !quest.Flags.HasFlag(Quest.Flag.StartGameEnabled)
            && quest.VirtualMachineAdapter is null);
        context.Check("Trapped in Wards stages are 10, 20 and 100, and stage 100 completes the quest",
            quest.Stages.Select(stage => (int)stage.Index).SequenceEqual([10, 20, 100])
            && quest.Stages[2].LogEntries.Single().Flags?.HasFlag(QuestLogEntry.Flag.CompleteQuest) == true);
        context.Check("every Trapped in Wards stage has a non-empty log entry",
            quest.Stages.All(stage => !string.IsNullOrWhiteSpace(stage.LogEntries.SingleOrDefault()?.Entry?.String)));
        context.Check("Trapped in Wards objectives 10 and 20 target the Nicole alias",
            quest.Objectives.Count == 2
            && quest.Objectives[0].Index == 10 && quest.Objectives[1].Index == 20
            && quest.Objectives.All(objective => !string.IsNullOrWhiteSpace(objective.DisplayText?.String))
            && quest.Objectives.All(objective => objective.Targets.Count == 1 && objective.Targets[0].AliasID == 0));
        context.Check("Trapped in Wards has one Nicole alias bound to her reference",
            quest.Aliases.Count == 1 && quest.Aliases[0].Name == "Nicole" && quest.NextAliasID == 1
            && quest.Aliases[0].ForcedReference.FormKey == ManualIds.NicoleRef);

        var global = mod.Globals.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_WardedLockUntilPlayer");
        context.Check("lockout mirror global is a float defaulting to 0", global is IGlobalFloatGetter { Data: 0f } && global.FormKey == FormIds.WardedLockUntilPlayer);

        var release = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_TrappedReleaseTopic");
        var howLong = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_TrappedHowLongTopic");
        var releaseInfo = release?.Responses.SingleOrDefault();
        var howLongInfo = howLong?.Responses.SingleOrDefault();
        context.Check("release topic is on Trapped in Wards", release?.Quest.FormKey == quest.FormKey);
        context.Check("release topic has nine non-empty response lines", context.HasResponseLines(releaseInfo, 9));
        string[] bondageLines =
        [
            "I've also figured out how to get the warded devices to keep you bound.",
            "Since you're feeling devious I've turned it on.",
            "You should be able to turn it off yourself when the lockout ends.",
            "You can ask the goo to temporarily remove your arm restraints or the plug in your gag.",
            "They'll do it automatically during combat so you stay safe.",
            "I don't want you to get hurt. You remind me a lot of Amelia.",
        ];
        context.Check("release topic responses 4-9 are the bondage mode lines, in order",
            releaseInfo is not null && releaseInfo.Responses.Skip(3).Select(response => response.Text.String).SequenceEqual(bondageLines));
        context.Check("release topic shows only at stage 10, spoken by Nicole",
            Conditions(releaseInfo).Count == 2 && HasStage(releaseInfo, quest.FormKey, CompareOperator.EqualTo, 10) && IsSpokenBy(releaseInfo, nicole));
        context.Check("release topic fragment", FragmentIs(releaseInfo, "TIF_GooBelt_TrappedRelease", FormIds.WardedMonitor, context));
        context.Check("release fragment links the bondage monitor",
            releaseInfo?.VirtualMachineAdapter?.Scripts.SingleOrDefault()?.Properties.OfType<ScriptObjectProperty>()
                .SingleOrDefault(property => property.Name == "Bondage")?.Object.FormKey == FormIds.BondageMonitor);

        context.Check("how-long topic is on Trapped in Wards", howLong?.Quest.FormKey == quest.FormKey);
        context.Check("how-long topic has one non-empty response line", context.HasResponseLines(howLongInfo, 1));
        context.Check("how-long topic needs stage >= 20, GameDaysPassed below the mirror global, and Nicole",
            Conditions(howLongInfo).Count == 3
            && HasStage(howLongInfo, quest.FormKey, CompareOperator.GreaterThanOrEqualTo, 20)
            && IsSpokenBy(howLongInfo, nicole)
            && Conditions(howLongInfo).Any(condition => condition is ConditionGlobal global
                && condition.CompareOperator == CompareOperator.LessThan
                && condition.Data is GetGlobalValueConditionData data && data.Global.Link.FormKey == GameForms.GameDaysPassed
                && global.ComparisonValue.FormKey == FormIds.WardedLockUntilPlayer));
        context.Check("how-long topic fragment", FragmentIs(howLongInfo, "TIF_GooBelt_TrappedHowLong", FormIds.WardedMonitor, context));

        var view = mod.DialogViews.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_TrappedInWardsView");
        FormKey?[] branches = [release?.Branch.FormKeyNullable, howLong?.Branch.FormKeyNullable];
        context.Check("Trapped in Wards view has exactly the release and how-long branches",
            view?.Quest.FormKey == quest.FormKey && branches.All(key => key.HasValue)
            && context.SameBranches(view.Branches.Select(link => link.FormKey), branches.Select(key => key!.Value).ToArray()));
        foreach (var topic in new[] { release, howLong })
        {
            var branch = mod.DialogBranches.SingleOrDefault(candidate => candidate.FormKey == topic?.Branch.FormKeyNullable);
            context.Check($"{topic?.EditorID} is a top-level player branch on Trapped in Wards",
                branch is not null && branch.Quest.FormKey == quest.FormKey && branch.StartingTopic.FormKeyNullable == topic?.FormKey
                && branch.Flags?.HasFlag(DialogBranch.Flag.TopLevel) == true && branch.Category == DialogBranch.CategoryType.Player);
        }

        var monitor = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_WardedMonitor");
        var script = monitor?.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_WardedMonitorScript");
        context.Check("warded monitor links Goo Evolution, Trapped in Wards and the mirror global",
            script is not null
            && context.ObjectProperty(script, "GooEvolution") == FormIds.GooEvolutionQuest
            && context.ObjectProperty(script, "TrappedInWards") == FormIds.TrappedInWardsQuest
            && context.ObjectProperty(script, "LockUntilPlayer") == FormIds.WardedLockUntilPlayer);
    }

    private static IReadOnlyList<Condition> Conditions(IDialogResponsesGetter? info) =>
        info is null ? [] : [.. info.Conditions.Select(condition => (Condition)condition)];

    private static bool HasStage(IDialogResponsesGetter? info, FormKey quest, CompareOperator op, float value) =>
        info?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == quest
            && condition.CompareOperator == op && ((ConditionFloat)condition).ComparisonValue == value) == true;

    private static bool IsSpokenBy(IDialogResponsesGetter? info, Npc? nicole) =>
        info?.Conditions.Any(condition => condition.Data is GetIsIDConditionData id && id.Object.Link.FormKey == nicole?.FormKey) == true;

    private static bool FragmentIs(IDialogResponsesGetter? info, string script, FormKey monitor, VerificationContext context)
    {
        var entry = info?.VirtualMachineAdapter?.Scripts.SingleOrDefault();
        return info?.VirtualMachineAdapter?.ScriptFragments?.OnEnd is { } end
            && end.ScriptName == script && end.FragmentName == "Fragment_0"
            && entry is not null && entry.Name == script
            && entry.Properties.OfType<ScriptObjectProperty>().SingleOrDefault(property => property.Name == "Monitor")?.Object.FormKey == monitor;
    }
}
