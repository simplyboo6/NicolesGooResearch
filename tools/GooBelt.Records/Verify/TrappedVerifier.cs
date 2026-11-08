using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Trapped in Wards records (docs/SPEC.md 5.1.1.1): the quest, the mirror global, Nicole's two topics and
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

        context.Check("Trapped in Wards is named, not start-game-enabled and has no script",
            quest.Name?.String == "Trapped in Wards"
            && !quest.Flags.HasFlag(Quest.Flag.StartGameEnabled)
            && quest.VirtualMachineAdapter is null);
        context.Check("Trapped in Wards stages 10, 20 and 100 (complete) with the specified log text",
            quest.Stages.Select(stage => (int)stage.Index).SequenceEqual([10, 20, 100])
            && quest.Stages[0].LogEntries.Single().Entry?.String == "I locked a Warded piece on over devices it is meant to block, and the goo sealed the locks. Nicole might know what happened."
            && quest.Stages[1].LogEntries.Single().Entry?.String == "Nicole thinks the goo still has some awareness and sealed the locks to protect me. She can guess how long it will take to relax."
            && quest.Stages[2].LogEntries.Single().Entry?.String == "Nicole told me roughly how long the goo will stay sealed. I can ask her again whenever it happens."
            && quest.Stages[2].LogEntries.Single().Flags?.HasFlag(QuestLogEntry.Flag.CompleteQuest) == true);
        context.Check("Trapped in Wards objectives 10 and 20 target the Nicole alias",
            quest.Objectives.Count == 2
            && quest.Objectives[0].Index == 10 && quest.Objectives[0].DisplayText?.String == "Talk to Nicole"
            && quest.Objectives[1].Index == 20 && quest.Objectives[1].DisplayText?.String == "Ask Nicole how long until the goo relaxes"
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
        context.Check("release topic is on Trapped in Wards with the specified prompt",
            release?.Quest.FormKey == quest.FormKey && release?.Name?.String == "I, err... did something I shouldn't have...");
        context.Check("release topic lines", context.ResponsesMatch(releaseInfo,
            "The goo still retains some level of awareness after evolving, it seems.",
            "It's likely it got agitated by the devices it's meant to protect against and blocked the locks to protect you.",
            "I should be able to have a guess about how long before it will relax."));
        context.Check("release topic shows only at stage 10, spoken by Nicole",
            Conditions(releaseInfo).Count == 2 && HasStage(releaseInfo, quest.FormKey, CompareOperator.EqualTo, 10) && IsSpokenBy(releaseInfo, nicole));
        context.Check("release topic fragment", FragmentIs(releaseInfo, "TIF_GooBelt_TrappedRelease", FormIds.WardedMonitor, context));

        context.Check("how-long topic is on Trapped in Wards with the specified prompt",
            howLong?.Quest.FormKey == quest.FormKey && howLong?.Name?.String == "How long do you think until the goo relaxes?");
        context.Check("how-long topic line", context.ResponsesMatch(howLongInfo, "Probably about..."));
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
