using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using static GooBelt.Records.ConditionChecks;

namespace GooBelt.Records;

internal static class DialogueVerifier
{
    public static void Verify(VerificationContext context)
    {
        var mod = context.Mod;
        var main = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection");
        var monitor = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooBelt_GuardMonitor");
        var visibleDd = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_VisibleDD");
        var nicole = mod.Npcs.SingleOrDefault(npc => npc.EditorID == "GooBelt_Nicole");

        var guardQuestionTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_GuardQuestionTopic");
        context.Check("guard question topic exists", guardQuestionTopic is not null);
        context.Check("guard question topic is custom", guardQuestionTopic?.Subtype == DialogTopic.SubtypeEnum.Custom && guardQuestionTopic?.SubtypeName == "CUST");
        context.Check("guard question topic is on monitor", guardQuestionTopic?.Quest.FormKey == monitor?.FormKey);
        context.Check("guard question topic has branch", guardQuestionTopic?.Branch.FormKeyNullable is not null);
        var guardQuestionBranch = mod.DialogBranches.SingleOrDefault(branch => branch.EditorID == "GooBelt_GuardQuestionBranch");
        context.Check("guard question branch exists", guardQuestionBranch is not null);
        context.Check("guard question branch links topic", guardQuestionBranch?.StartingTopic.FormKeyNullable == guardQuestionTopic?.FormKey);
        var guardQuestionInfo = guardQuestionTopic?.Responses.SingleOrDefault();
        context.Check("guard question info has faction condition", guardQuestionInfo?.Conditions.Any(condition => condition.Data is GetInFactionConditionData faction && faction.Faction.Link.FormKey == GameForms.GuardDialogueFaction) == true);
        context.Check("guard question info has visibility condition", guardQuestionInfo?.Conditions.Any(condition => condition.Data is GetGlobalValueConditionData global && global.Global.Link.FormKey == visibleDd?.FormKey) == true);
        context.Check("guard question info has pre-stage condition", guardQuestionInfo?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.LessThan && ((ConditionFloat)condition).ComparisonValue == 10) == true);
        context.Check("guard question response has one non-empty line", context.HasResponseLines(guardQuestionTopic, 1));
        var guardView = mod.DialogViews.SingleOrDefault(view => view.EditorID == "GooBelt_GuardMonitorView");
        context.Check("guard monitor view exists", guardView is not null);
        context.Check("guard monitor view links guard branch", guardView?.Branches.Any(branch => branch.FormKey == guardQuestionBranch?.FormKey) == true);

        var wylandriahTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_WylandriahTopic");
        context.Check("Wylandriah topic exists", wylandriahTopic is not null);
        context.Check("Wylandriah topic is on monitor", wylandriahTopic?.Quest.FormKey == monitor?.FormKey);
        context.Check("Wylandriah topic subtype name", wylandriahTopic?.SubtypeName == "CUST");
        context.Check("Wylandriah topic has a branch", wylandriahTopic?.Branch.FormKey is not null);
        context.Check("Wylandriah topic has five non-empty response lines", context.HasResponseLines(wylandriahTopic, 5));
        context.Check("Wylandriah branch starts at topic", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == wylandriahTopic?.Branch.FormKey)?.StartingTopic.FormKey == wylandriahTopic?.FormKey);
        context.Check("Wylandriah topic stage condition", wylandriahTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.LessThan && ((ConditionFloat)condition).ComparisonValue == 20) == true);
        context.Check("Wylandriah topic subject condition", wylandriahTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetIsIDConditionData id && id.Object.Link.FormKey == GameForms.Wylandriah) == true);
        context.Check("Wylandriah topic fragment", wylandriahTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments?.OnEnd?.ScriptName == "TIF_GooBelt_Wylandriah");
        context.Check("guard monitor view links Wylandriah branch", guardView?.Branches.Any(branch => branch.FormKey == wylandriahTopic?.Branch.FormKey) == true);

        var nicoleTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleKeyTopic");
        context.Check("Nicole topic exists", nicoleTopic is not null);
        context.Check("Nicole topic subtype name", nicoleTopic?.SubtypeName == "CUST");
        context.Check("Nicole topic has a branch", nicoleTopic?.Branch.FormKey is not null);
        context.Check("Nicole branch starts at topic", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == nicoleTopic?.Branch.FormKey)?.StartingTopic.FormKey == nicoleTopic?.FormKey);
        context.Check("Nicole topic subject condition", nicoleTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetIsIDConditionData id && id.Object.Link.FormKey == nicole?.FormKey) == true);
        context.Check("Nicole topic stage condition", nicoleTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.GreaterThanOrEqualTo && ((ConditionFloat)condition).ComparisonValue == 70) == true);
        context.Check("Nicole topic fragment", nicoleTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments?.OnEnd?.ScriptName == "TIF_GooBelt_Nicole");
        context.Check("Nicole key topic is on GooProtection", nicoleTopic?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole key branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == nicoleTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);

        var nicoleBeltTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleBeltTopic");
        context.Check("Nicole belt topic exists", nicoleBeltTopic is not null);
        context.Check("Nicole belt branch starts at stage-50 topic", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == nicoleBeltTopic?.Branch.FormKey)?.StartingTopic.FormKey == nicoleBeltTopic?.FormKey);
        context.Check("Nicole belt response has no fragment", nicoleBeltTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter is null);
        context.Check("Nicole belt topic stage condition", nicoleBeltTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.EqualTo && ((ConditionFloat)condition).ComparisonValue == 50) == true);
        context.Check("Nicole belt topic is on GooProtection", nicoleBeltTopic?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole belt branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == nicoleBeltTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole belt topic has six non-empty response lines", context.HasResponseLines(nicoleBeltTopic, 6));

        var eatGooTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleEatGooTopic");
        context.Check("Nicole eat-goo topic exists", eatGooTopic is not null);
        context.Check("Nicole eat-goo topic has one non-empty response line", context.HasResponseLines(eatGooTopic, 1));
        context.Check("Nicole eat-goo topic is a goodbye", eatGooTopic?.Responses.SingleOrDefault()?.Flags?.Flags == DialogResponses.Flag.Goodbye);
        context.Check("Nicole eat-goo topic stage condition", eatGooTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.EqualTo && ((ConditionFloat)condition).ComparisonValue == 50) == true);
        var eatGooFragments = eatGooTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments;
        context.Check("Nicole eat-goo topic OnEnd fragment", eatGooFragments?.OnEnd is { ScriptName: "TIF_GooBelt_NicoleEatGoo", FragmentName: "Fragment_0" });
        context.Check("Nicole eat-goo topic has no OnBegin fragment", eatGooFragments?.OnBegin is null);
        context.Check("Nicole eat-goo topic is on GooProtection", eatGooTopic?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole eat-goo branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == eatGooTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);

        var laterTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleLaterTopic");
        context.Check("Nicole later topic exists", laterTopic is not null);
        context.Check("Nicole later topic has one non-empty response line", context.HasResponseLines(laterTopic, 1));
        context.Check("Nicole later topic is a goodbye", laterTopic?.Responses.SingleOrDefault()?.Flags?.Flags == DialogResponses.Flag.Goodbye);
        context.Check("Nicole later topic stage condition", laterTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.EqualTo && ((ConditionFloat)condition).ComparisonValue == 50) == true);
        context.Check("Nicole later topic fragment", laterTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments?.OnEnd?.ScriptName == "TIF_GooBelt_NicoleLater");
        context.Check("Nicole later topic is on GooProtection", laterTopic?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole later branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == laterTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole stage-50 response links eat-goo choice", nicoleBeltTopic?.Responses.SingleOrDefault()?.LinkTo.Any(link => link.FormKey == eatGooTopic?.FormKey) == true);
        context.Check("Nicole stage-50 response links later choice", nicoleBeltTopic?.Responses.SingleOrDefault()?.LinkTo.Any(link => link.FormKey == laterTopic?.FormKey) == true);

        var gooDoneTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleGooDoneTopic");
        context.Check("Nicole goo-done topic exists", gooDoneTopic is not null);
        context.Check("Nicole goo-done branch starts at topic", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == gooDoneTopic?.Branch.FormKeyNullable)?.StartingTopic.FormKey == gooDoneTopic?.FormKey);
        context.Check("Nicole goo-done topic has the three exact response lines",
            gooDoneTopic?.Responses.SingleOrDefault()?.Responses.Select(response => response.Text.String).SequenceEqual(
            [
                "It looks like the test was a success. I don't see any plugs peeking out.",
                "You really are a very trusting person...",
                "If you give me a filled Black Soul Gem and five hundred septims, I'll craft you a key.",
            ]) == true);
        context.Check("Nicole goo-done topic has no prompt", gooDoneTopic is not null && string.IsNullOrEmpty(gooDoneTopic?.Name?.String));
        var gooDoneBranch = mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == gooDoneTopic?.Branch.FormKeyNullable);
        context.Check("Nicole goo-done branch is Blocking and not top-level",
            gooDoneBranch?.Flags?.HasFlag(DialogBranch.Flag.Blocking) == true && gooDoneBranch.Flags?.HasFlag(DialogBranch.Flag.TopLevel) == false);
        context.Check("Nicole goo-done topic stage condition", gooDoneTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.EqualTo && ((ConditionFloat)condition).ComparisonValue == 65) == true);
        context.Check("Nicole goo-done topic fragment", gooDoneTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments?.OnEnd?.ScriptName == "TIF_GooBelt_NicoleGooDone");
        context.Check("Nicole goo-done topic is on GooProtection", gooDoneTopic?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole goo-done branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == gooDoneTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);

        var braRecipeUnlocked = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_BraRecipeUnlocked");
        var braTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleBraTopic");
        context.Check("Nicole bra topic exists", braTopic is not null);
        context.Check("Nicole bra topic subtype name", braTopic?.SubtypeName == "CUST");
        context.Check("Nicole bra topic is on GooProtection", braTopic?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole bra branch starts at topic", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == braTopic?.Branch.FormKey)?.StartingTopic.FormKey == braTopic?.FormKey);
        context.Check("Nicole bra topic has one non-empty response line", context.HasResponseLines(braTopic, 1));
        context.Check("Nicole bra topic subject condition", braTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetIsIDConditionData id && id.Object.Link.FormKey == nicole?.FormKey) == true);
        context.Check("Nicole bra topic stage condition", braTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.GreaterThanOrEqualTo && ((ConditionFloat)condition).ComparisonValue == 70) == true);
        context.Check("Nicole bra topic recipe-unlock condition", braTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetGlobalValueConditionData global && global.Global.Link.FormKey == braRecipeUnlocked?.FormKey && condition.CompareOperator == CompareOperator.EqualTo && ((ConditionFloat)condition).ComparisonValue == 0) == true);
        context.Check("Nicole bra topic fragment", braTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments?.OnEnd?.ScriptName == "TIF_GooBelt_NicoleBra");
        context.Check("Nicole bra branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == braTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);

        var gagTopic = VerifyNicoleGag(context, main, nicole);

        context.Check("retired Nicole why topic is absent", !mod.DialogTopics.Any(topic => topic.EditorID == "GooBelt_NicoleWhyTopic"));
        context.Check("retired Nicole barrow topic is absent", !mod.DialogTopics.Any(topic => topic.EditorID == "GooBelt_NicoleBarrowTopic"));
        var mainView = mod.DialogViews.SingleOrDefault(view => view.EditorID == "GooBelt_GooProtectionView");
        var loreBranchKeys = new List<FormKey>();
        foreach (var (editorId, infoEditorId, expectedResponseCount) in new (string EditorId, string InfoEditorId, int ResponseCount)[]
        {
            ("GooBelt_NicoleCheckInTopic", "GooBelt_NicoleCheckInInfo", 3),
            ("GooBelt_NicoleResearchTopic", "GooBelt_NicoleResearchInfo", 3),
            ("GooBelt_NicoleKeyLoreTopic", "GooBelt_NicoleKeyLoreInfo", 3),
            ("GooBelt_NicoleOtherIdeasTopic", "GooBelt_NicoleOtherIdeasInfo", 1),
        })
        {
            var loreTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == editorId);
            // The research topic has a second INFO (the Goo Evolution offer), so pick the lore INFO by ID.
            var loreInfo = loreTopic?.Responses.SingleOrDefault(info => info.EditorID == infoEditorId);
            var loreBranchKey = loreTopic?.Branch.FormKeyNullable;
            var loreBranch = mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == loreBranchKey);
            context.Check($"{editorId} exists", loreTopic is not null);
            context.Check($"{editorId} is on GooProtection", loreTopic?.Quest.FormKey == main?.FormKey);
            context.Check($"{editorId} has {expectedResponseCount} non-empty response line(s)", context.HasResponseLines(loreInfo, expectedResponseCount));
            context.Check($"{editorId} stage condition", loreInfo?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.GreaterThanOrEqualTo && ((ConditionFloat)condition).ComparisonValue == 70) == true);
            context.Check($"{editorId} has top-level branch starting at topic",
                loreBranch is not null
                && loreBranch.Category == DialogBranch.CategoryType.Player
                && loreBranch.Flags?.HasFlag(DialogBranch.Flag.TopLevel) == true
                && loreBranch.StartingTopic.FormKeyNullable == loreTopic?.FormKey);
            context.Check($"{editorId} branch is on GooProtection", loreBranch?.Quest.FormKey == main?.FormKey);
            context.Check($"{editorId} branch is linked from main view", mainView?.Branches.Any(link => link.FormKey == loreBranchKey) == true);
            if (loreBranchKey is not null)
            {
                loreBranchKeys.Add(loreBranchKey.Value);
            }
        }
        context.Check("lore topics have distinct branches", loreBranchKeys.Count == 4 && loreBranchKeys.Distinct().Count() == 4);
        context.Check("forty-three player dialogue branches (28 top-level, 11 Blocking, and 4 with no flags: the three force-greet chains and the farmhouse choice)",
            mod.DialogBranches.Count == 43
            && mod.DialogBranches.All(branch => branch.Category == DialogBranch.CategoryType.Player)
            // The gag branch, the follower quest's favor and gagged branches, the Elope branch and the seven quest-progress branches below are the
            // eleven Blocking branches; the rest are top level, except the four flagless ones.
            && mod.DialogBranches.Count(branch => branch.Flags?.HasFlag(DialogBranch.Flag.TopLevel) == true) == 28
            && mod.DialogBranches.Count(branch => branch.Flags?.HasFlag(DialogBranch.Flag.Blocking) == true) == 11
            && mod.DialogBranches.Count(branch => branch.Flags is null || branch.Flags == 0) == 4);

        // Her quest-progress Blocking topics are prompt-less Blocking branches. Her follower quest (priority 60) outranks their quests (50), so
        // its favor and gagged-talk starting INFOs must step aside at exactly these stages (the higher quest priority is assumed to win across
        // quests: reasoned, unverified, see AGENTS.md known caveats).
        var blockingStages = new List<(FormKey Quest, float Stage)>();
        foreach (var (editorId, stage) in new (string, float)[]
        {
            ("GooBelt_NicoleGooDoneTopic", 65),
            ("GooBelt_PureGooResultTopic", 35),
            ("GooBelt_PureGooBriefingTopic", 45),
            ("GooBelt_PureGooReleaseTopic", 60),
            ("GooBelt_EvolutionBriefingTopic", 20),
            ("GooBelt_EvolutionResultTopic", 50),
            ("GooBelt_PureGooSuitTestTopic", 50),
        })
        {
            var blockingTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == editorId);
            var blockingBranch = mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == blockingTopic?.Branch.FormKeyNullable);
            context.Check($"{editorId} exists, is on a quest and has a Blocking, non-top-level branch",
                blockingTopic is not null && !blockingTopic.Quest.IsNull
                && blockingBranch?.Flags?.HasFlag(DialogBranch.Flag.Blocking) == true && blockingBranch.Flags?.HasFlag(DialogBranch.Flag.TopLevel) == false);
            if (blockingTopic is not null)
            {
                blockingStages.Add((blockingTopic.Quest.FormKey, stage));
            }
        }

        foreach (var infoEditorId in new[] { "GooBelt_NicoleFollowFavorBlockingInfo", "GooBelt_NicoleGaggedTalkInfo" })
        {
            var startInfo = mod.DialogTopics.SelectMany(topic => topic.Responses).SingleOrDefault(info => info.EditorID == infoEditorId);
            context.Check($"{infoEditorId} exists and steps aside (GetStage != stage, joined with AND) at all seven quest-progress stages",
                startInfo is not null && blockingStages.Count == 7
                && blockingStages.All(entry => startInfo.Conditions.Any(condition =>
                    condition.Data is IGetStageConditionDataGetter stage && stage.Quest.Link.FormKey == entry.Quest
                    && condition.CompareOperator == CompareOperator.NotEqualTo && (condition.Flags & Condition.Flag.OR) == 0
                    && condition is IConditionFloatGetter { ComparisonValue: var found } && found == entry.Stage)));
        }

        context.Check("GooProtection dialogue view", mainView is not null && mainView.Quest.FormKey == main?.FormKey);
        context.Check("GooProtection view has eleven branches", mainView?.Branches.Count == 11);
        FormKey?[] expectedMainBranchKeys =
        [
            nicoleTopic?.Branch.FormKeyNullable,
            nicoleBeltTopic?.Branch.FormKeyNullable,
            gooDoneTopic?.Branch.FormKeyNullable,
            braTopic?.Branch.FormKeyNullable,
            gagTopic?.Branch.FormKeyNullable,
            .. loreBranchKeys.Select(key => (FormKey?)key),
            // The Pure Goo Belt's "What are you wearing, by the way?" topic.
            mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleWearingTopic")?.Branch.FormKeyNullable,
            // The fallback topic "Can you get me out of this suit?".
            mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooSuitRemoveTopic")?.Branch.FormKeyNullable,
        ];
        context.Check("GooProtection view has exactly the eleven expected branches",
            mainView is not null
            && expectedMainBranchKeys.All(key => key.HasValue)
            && context.SameBranches(mainView.Branches.Select(link => link.FormKey), expectedMainBranchKeys.Select(key => key!.Value).ToArray()));
        VerifyEvolutionDialogue(context, main, nicole);
        var guardBranchKey = guardQuestionBranch?.FormKey;
        var wylandriahBranchKey = wylandriahTopic?.Branch.FormKeyNullable;
        context.Check("monitor view has exactly guard and Wylandriah branches",
            guardView is not null
            && guardBranchKey is not null
            && wylandriahBranchKey is not null
            && context.SameBranches(guardView.Branches.Select(link => link.FormKey), guardBranchKey.Value, wylandriahBranchKey.Value));
        context.Check("dialogue view branch metadata", mod.DialogViews.All(view => view.ENAM?.Length == 4 && view.DNAM?.Length == 1));
        // Skyrim lists topics by descending priority; quest-progress topics must outrank the default-priority lore topics.
        string[] progressTopics =
        [
            "GooBelt_NicoleBeltTopic", "GooBelt_NicoleGooDoneTopic", "GooBelt_NicoleKeyTopic",
            "GooBelt_EvolutionBriefingTopic", "GooBelt_EvolutionWeirdTopic", "GooBelt_EvolutionResultTopic",
            "GooBelt_TrappedReleaseTopic", "GooBelt_TrappedHowLongTopic",
        ];
        string[] loreTopics =
        [
            "GooBelt_NicoleCheckInTopic", "GooBelt_NicoleResearchTopic", "GooBelt_NicoleKeyLoreTopic", "GooBelt_NicoleOtherIdeasTopic",
        ];
        context.Check("Nicole quest-progress topics have priority 70",
            progressTopics.All(id => mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == id)?.Priority == 70));
        context.Check("Nicole lore topics and the bra topic keep the default priority 50",
            loreTopics.Append("GooBelt_NicoleBraTopic").All(id => mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == id)?.Priority == 50));
        context.Check("all player topic prompts are 80 characters or less", mod.DialogTopics.All(topic => (topic.Name?.String?.Length ?? 0) <= 80));
        context.Check("all NPC responses are 150 characters or less", mod.DialogTopics
            .SelectMany(topic => topic.Responses)
            .SelectMany(info => info.Responses)
            .All(response => (response.Text.String?.Length ?? 0) <= 150));
    }

    // docs/spec/npcs-and-places.md "Gag speak": Nicole's own blocking branch that copies DD's gag INFO conditions.
    private static IDialogTopicGetter? VerifyNicoleGag(VerificationContext context, IQuestGetter? main, INpcGetter? nicole)
    {
        var mod = context.Mod;
        var topic = mod.DialogTopics.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_NicoleGagTopic");
        context.Check("Nicole gag topic exists", topic is not null);
        context.Check("Nicole gag topic name", topic?.Name?.String == "Mmph!");
        context.Check("Nicole gag topic subtype name", topic?.SubtypeName == "CUST");
        context.Check("Nicole gag topic is on GooProtection", topic?.Quest.FormKey == main?.FormKey);
        var branch = mod.DialogBranches.SingleOrDefault(candidate => candidate.FormKey == topic?.Branch.FormKeyNullable);
        context.Check("Nicole gag branch is blocking and starts at topic",
            branch is not null
            && branch.Category == DialogBranch.CategoryType.Player
            && branch.Flags == DialogBranch.Flag.Blocking
            && branch.StartingTopic.FormKeyNullable == topic?.FormKey
            && branch.Quest.FormKey == main?.FormKey);
        var mainView = mod.DialogViews.SingleOrDefault(view => view.EditorID == "GooBelt_GooProtectionView");
        context.Check("Nicole gag branch is in the GooProtection view", mainView?.Branches.Any(link => link.FormKey == branch?.FormKey) == true);

        var info = topic?.Responses.SingleOrDefault();
        context.Check("Nicole gag topic has one INFO", info is not null);
        context.Check("Nicole gag INFO is not Goodbye", info?.Flags?.Flags == 0);
        context.Check("Nicole gag INFO has the one response line",
            info?.Responses.Count == 1
            && info.Responses[0].Text.String == "I've heard enough people gagged from traps to follow you. Go on.");
        var conditions = info?.Conditions;
        context.Check("Nicole gag INFO has exactly five conditions", conditions?.Count == 5);
        context.Check("Nicole gag INFO speaker condition",
            conditions?.Any(condition => condition.Data is GetIsIDConditionData id
                && id.Object.Link.FormKey == nicole?.FormKey
                && condition.CompareOperator == CompareOperator.EqualTo
                && (condition as IConditionFloatGetter)?.ComparisonValue == 1f) == true);
        foreach (var (label, keyword, expected) in new (string Label, FormKey Keyword, float Expected)[]
        {
            ("wears zad_DeviousGag", GameForms.ZadDeviousGag, 1f),
            ("does not wear zad_DeviousGagQuest", GameForms.ZadDeviousGagQuest, 0f),
        })
        {
            context.Check($"Nicole gag INFO player {label}",
                conditions?.Any(condition => condition.Data is WornHasKeywordConditionData worn
                    && worn.Keyword.Link.FormKey == keyword
                    && worn.RunOnType == Condition.RunOnType.Reference
                    && worn.Reference.FormKey == GameForms.PlayerRef
                    && condition.CompareOperator == CompareOperator.EqualTo
                    && (condition as IConditionFloatGetter)?.ComparisonValue == expected) == true);
        }

        context.Check("Nicole gag INFO canTalk condition",
            conditions?.Any(condition => condition.Data is GetVMQuestVariableConditionData variable
                && variable.Quest.Link.FormKey == GameForms.ZadGagQuest
                && variable.VariableName == "::canTalk_var"
                && variable.RunOnType == Condition.RunOnType.Subject
                && condition.CompareOperator == CompareOperator.EqualTo
                && (condition as IConditionFloatGetter)?.ComparisonValue == 0f) == true);
        var quietGlobal = mod.Globals.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_NicoleGagQuietUntil");
        context.Check("Nicole gag quiet-until global is a float at 0x00092E defaulting to 0",
            quietGlobal is IGlobalFloatGetter { Data: 0f } && quietGlobal.FormKey == FormIds.NicoleGagQuietUntil);
        context.Check("Nicole gag INFO quiet-window condition",
            conditions?.Any(condition => condition is IConditionGlobalGetter global
                && global.Data is GetGlobalValueConditionData value
                && value.Global.Link.FormKey == GameForms.GameDaysPassed
                && global.CompareOperator == CompareOperator.GreaterThanOrEqualTo
                && global.ComparisonValue.FormKey == quietGlobal?.FormKey) == true);
        var fragments = info?.VirtualMachineAdapter?.ScriptFragments;
        context.Check("Nicole gag INFO runs the script on begin",
            fragments?.OnBegin?.ScriptName == "TIF_GooBelt_NicoleGagTalk"
            && fragments.OnBegin.FragmentName == "Fragment_0"
            && fragments.OnEnd is null);
        var gagScript = info?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "TIF_GooBelt_NicoleGagTalk");
        context.Check("Nicole gag script Gag property is zadGagQuest",
            gagScript?.Properties.OfType<ScriptObjectProperty>().SingleOrDefault(property => property.Name == "Gag")?.Object.FormKey == GameForms.ZadGagQuest);
        context.Check("Nicole gag script QuietUntil property is the quiet-until global",
            gagScript?.Properties.OfType<ScriptObjectProperty>().SingleOrDefault(property => property.Name == "QuietUntil")?.Object.FormKey == quietGlobal?.FormKey);
        return topic;
    }

    // Goo Evolution dialogue (docs/spec/quests/goo-evolution.md "Goo Evolution quest"): the offer, its two replies, the briefing and the
    // analysis; the player starts each talk from a quest objective.
    private static void VerifyEvolutionDialogue(VerificationContext context, Quest? main, Npc? nicole)
    {
        var mod = context.Mod;
        var evolution = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooBelt_GooEvolution");
        var research = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleResearchTopic");


        var original = research?.Responses.SingleOrDefault(info => info.EditorID == "GooBelt_NicoleResearchInfo");
        var offer = research?.Responses.SingleOrDefault(info => info.EditorID == "GooBelt_EvolutionOfferInfo");
        var dwemerResearch = research?.Responses.SingleOrDefault(info => info.EditorID == "GooBelt_DwemerResearchInfo");
        var pureGooSuit = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooBelt_PureGooSuit");
        context.Check("research topic has the Dwemer Control INFO, the offer and the original INFO", research?.Responses.Count == 3 && dwemerResearch is not null);
        context.Check("the merged research topic prompt is the post-suit question",
            research?.Name?.String == "Where will your research go from here?");
        context.Check("the Dwemer Control research INFO is ordered first, then the offer, then the original",
            research is not null && dwemerResearch is not null && offer is not null && original is not null
            && research.Responses.ToList().IndexOf(dwemerResearch) == 0
            && research.Responses.ToList().IndexOf(offer) < research.Responses.ToList().IndexOf(original));
        context.Check("offer INFO has four non-empty response lines", context.HasResponseLines(offer, 4));
        context.Check("offer INFO needs Goo Protection stage 70 and Goo Evolution at stage 0",
            HasStage(offer, main?.FormKey, CompareOperator.GreaterThanOrEqualTo, 70)
            && HasStage(offer, evolution?.FormKey, CompareOperator.EqualTo, 0)
            && IsSpokenBy(offer, nicole?.FormKey));
        context.Check("the original research INFO and the Evolution offer still require Goo Evolution stage 0",
            HasStage(original, evolution?.FormKey, CompareOperator.EqualTo, 0)
            && HasStage(offer, evolution?.FormKey, CompareOperator.EqualTo, 0)
            && dwemerResearch is not null
            && !dwemerResearch.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == evolution?.FormKey));
        context.Check("original research INFO has no other Goo Evolution stage condition",
            original?.Conditions.Count(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == evolution?.FormKey) == 1);
        context.Check("Dwemer Control research INFO is post-suit and has the five lines and its fragment",
            dwemerResearch is not null
            && HasStage(dwemerResearch, main?.FormKey, CompareOperator.GreaterThanOrEqualTo, 70)
            && HasStage(dwemerResearch, pureGooSuit?.FormKey, CompareOperator.GreaterThanOrEqualTo, 100)
            && HasGlobal(dwemerResearch, FormIds.DwemerImplantFound, 0)
            && HasRunning(dwemerResearch, FormIds.DwemerControlQuest, 0)
            && dwemerResearch.Conditions.Count(condition => condition.Data is GetItemCountConditionData) == 2
            && IsSpokenBy(dwemerResearch, nicole?.FormKey)
            && context.HasResponseLines(dwemerResearch, 5)
            && dwemerResearch.VirtualMachineAdapter?.Scripts.Any(script => script.Name == "TIF_GooBelt_DwemerResearch") == true);
        var dwemerManager = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooBelt_DwemerControlMonitor");
        var finalTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_DwemerImplantTopic");
        var finalInfo = finalTopic?.Responses.SingleOrDefault();
        context.Check("the found-first topic is a priority-70 top-level player topic on the Dwemer Control manager",
            finalTopic is not null && dwemerManager is not null
            && finalTopic.Quest.FormKey == dwemerManager.FormKey
            && finalTopic.Category == DialogTopic.CategoryEnum.Topic
            && finalTopic.Subtype == DialogTopic.SubtypeEnum.Custom
            && (int)finalTopic.Priority == 70
            && finalTopic.Branch.FormKeyNullable == FormIds.DwemerImplantBranch);
        context.Check("the found-first topic prompt is the Dwemer implant line",
            finalTopic?.Name?.String == "Something dug under my skin...");
        var finalBranch = mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == FormIds.DwemerImplantBranch);
        context.Check("the found-first branch is top-level",
            finalBranch?.Flags?.HasFlag(DialogBranch.Flag.TopLevel) == true);
        context.Check("the found-first INFO has its stage-70/global/discussed conditions, five lines and its fragment",
            finalInfo is not null
            && HasStage(finalInfo, main?.FormKey, CompareOperator.GreaterThanOrEqualTo, 70)
            && HasGlobal(finalInfo, FormIds.DwemerImplantFound, 1)
            && HasGlobal(finalInfo, FormIds.DwemerImplantDiscussed, 0)
            && HasStage(finalInfo, FormIds.DwemerControlQuest, CompareOperator.NotEqualTo, 100)
            && IsSpokenBy(finalInfo, nicole?.FormKey)
            && context.HasResponseLines(finalInfo, 5)
            && finalInfo.VirtualMachineAdapter?.Scripts.Any(script => script.Name == "TIF_GooBelt_DwemerImplant") == true);

        var okay = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_EvolutionOkayTopic");
        var later = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_EvolutionMaybeLaterTopic");
        context.Check("offer INFO links Okay and Maybe later",
            offer is not null && offer.LinkTo.Count == 2
            && offer.LinkTo.Any(link => link.FormKey == okay?.FormKey)
            && offer.LinkTo.Any(link => link.FormKey == later?.FormKey));
        context.Check("Okay and Maybe later are on GooProtection in the research branch",
            okay?.Quest.FormKey == main?.FormKey && later?.Quest.FormKey == main?.FormKey
            && okay?.Branch.FormKeyNullable == research?.Branch.FormKeyNullable
            && later?.Branch.FormKeyNullable == research?.Branch.FormKeyNullable);

        var laterInfo = later?.Responses.SingleOrDefault();
        context.Check("Maybe later has one non-empty response line", context.HasResponseLines(later, 1));
        context.Check("Maybe later is a goodbye with no fragment", IsGoodbye(laterInfo) && laterInfo?.VirtualMachineAdapter is null);

        var refused = okay?.Responses.FirstOrDefault();
        var start = okay?.Responses.Skip(1).SingleOrDefault();
        context.Check("Okay has exactly two INFOs", okay?.Responses.Count == 2);
        context.Check("Okay refusal comes first and is conditioned on the player wearing a restraint",
            refused?.EditorID == "GooBelt_EvolutionOkayRestrainedInfo" && WearsRestraint(refused, 1) && IsSpokenBy(refused, nicole?.FormKey));
        context.Check("Okay refusal has one non-empty response line", context.HasResponseLines(refused, 1));
        context.Check("Okay refusal is a goodbye with no fragment (no state change)", IsGoodbye(refused) && refused?.VirtualMachineAdapter is null);
        context.Check("Okay start INFO is conditioned on no restraint", start?.EditorID == "GooBelt_EvolutionOkayStartInfo" && WearsRestraint(start, 0) && IsSpokenBy(start, nicole?.FormKey));
        context.Check("Okay start has one non-empty response line", context.HasResponseLines(start, 1));
        var startScript = start?.VirtualMachineAdapter?.Scripts.SingleOrDefault();
        context.Check("Okay start is a goodbye whose fragment starts the fitting",
            IsGoodbye(start)
            && start?.VirtualMachineAdapter?.ScriptFragments?.OnEnd is { ScriptName: "TIF_GooBelt_EvolutionStart", FragmentName: "Fragment_0" }
            && startScript is not null
            && context.ObjectProperty(startScript, "GooEvolution") == evolution?.FormKey);

        var otherIdeas = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleOtherIdeasTopic");
        // The topic also has The Pure Goo Belt's offer INFO (PureGooBeltVerifier checks it), so pick the original by ID.
        var otherIdeasInfo = otherIdeas?.Responses.SingleOrDefault(info => info.EditorID == "GooBelt_NicoleOtherIdeasInfo");
        var checkInInfo = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleCheckInTopic")?.Responses.SingleOrDefault();
        context.Check("check-in topic is retired once The Pure Goo Suit completes",
            HasStage(checkInInfo, FormIds.PureGooSuitQuest, CompareOperator.LessThan, 100));
        context.Check("other-ideas topic needs Goo Protection stage 70 and a complete Goo Evolution",
            HasStage(otherIdeasInfo, main?.FormKey, CompareOperator.GreaterThanOrEqualTo, 70)
            && HasStage(otherIdeasInfo, evolution?.FormKey, CompareOperator.GreaterThanOrEqualTo, 100)
            && IsSpokenBy(otherIdeasInfo, nicole?.FormKey));

        var briefing = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_EvolutionBriefingTopic");
        var weird = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_EvolutionWeirdTopic");
        var result = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_EvolutionResultTopic");
        var evolutionView = mod.DialogViews.SingleOrDefault(view => view.EditorID == "GooBelt_GooEvolutionView");
        FormKey?[] evolutionBranchKeys = [briefing?.Branch.FormKeyNullable, weird?.Branch.FormKeyNullable, result?.Branch.FormKeyNullable];
        context.Check("Goo Evolution dialogue view has exactly the briefing, analysis-start and result branches",
            evolutionView is not null && evolutionView.Quest.FormKey == evolution?.FormKey
            && evolutionBranchKeys.All(key => key.HasValue)
            && context.SameBranches(evolutionView.Branches.Select(link => link.FormKey), evolutionBranchKeys.Select(key => key!.Value).ToArray()));
        // The briefing and result are prompt-less Blocking branches (Nicole speaks first); the analysis start is a top-level prompt.
        foreach (var (label, topic, stage, fragment, goodbye, lineCount, blocking) in new (string, DialogTopic?, float, string, bool, int, bool)[]
        {
            ("briefing", briefing, 20, "TIF_GooBelt_EvolutionBriefing", false, 4, true),
            ("analysis start", weird, 40, "TIF_GooBelt_EvolutionAnalyse", true, 1, false),
            ("analysis result", result, 50, "TIF_GooBelt_EvolutionResult", false, 6, true),
        })
        {
            var info = topic?.Responses.SingleOrDefault();
            var branch = mod.DialogBranches.SingleOrDefault(candidate => candidate.FormKey == topic?.Branch.FormKeyNullable);
            context.Check($"Goo Evolution {label} topic is on Goo Evolution", topic?.Quest.FormKey == evolution?.FormKey);
            context.Check($"Goo Evolution {label} has {lineCount} non-empty response line(s)", context.HasResponseLines(info, lineCount));
            context.Check($"Goo Evolution {label} stage {stage} condition", HasStage(info, evolution?.FormKey, CompareOperator.EqualTo, stage) && IsSpokenBy(info, nicole?.FormKey));
            context.Check($"Goo Evolution {label} fragment {fragment}", info?.VirtualMachineAdapter?.ScriptFragments?.OnEnd is { } end && end.ScriptName == fragment && end.FragmentName == "Fragment_0");
            context.Check($"Goo Evolution {label} goodbye flag is {goodbye}", IsGoodbye(info) == goodbye);
            context.Check($"Goo Evolution {label} has {(blocking ? "no prompt" : "a prompt")}", topic is not null && string.IsNullOrEmpty(topic.Name?.String) == blocking);
            context.Check($"Goo Evolution {label} is a {(blocking ? "Blocking" : "top-level")} branch on Goo Evolution",
                branch is not null && branch.Quest.FormKey == evolution?.FormKey && branch.StartingTopic.FormKeyNullable == topic?.FormKey
                && branch.Flags?.HasFlag(blocking ? DialogBranch.Flag.Blocking : DialogBranch.Flag.TopLevel) == true
                && branch.Flags?.HasFlag(blocking ? DialogBranch.Flag.TopLevel : DialogBranch.Flag.Blocking) == false
                && branch.Category == DialogBranch.CategoryType.Player);
        }
    }
}
