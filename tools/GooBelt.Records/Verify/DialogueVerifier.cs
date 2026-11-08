using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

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
        context.Check("guard question topic prompt", guardQuestionTopic?.Name?.String == "I hate the traps in these damned ruins.");
        context.Check("guard question topic has branch", guardQuestionTopic?.Branch.FormKeyNullable is not null);
        var guardQuestionBranch = mod.DialogBranches.SingleOrDefault(branch => branch.EditorID == "GooBelt_GuardQuestionBranch");
        context.Check("guard question branch exists", guardQuestionBranch is not null);
        context.Check("guard question branch links topic", guardQuestionBranch?.StartingTopic.FormKeyNullable == guardQuestionTopic?.FormKey);
        var guardQuestionInfo = guardQuestionTopic?.Responses.SingleOrDefault();
        context.Check("guard question info has faction condition", guardQuestionInfo?.Conditions.Any(condition => condition.Data is GetInFactionConditionData faction && faction.Faction.Link.FormKey == GameForms.GuardDialogueFaction) == true);
        context.Check("guard question info has visibility condition", guardQuestionInfo?.Conditions.Any(condition => condition.Data is GetGlobalValueConditionData global && global.Global.Link.FormKey == visibleDd?.FormKey) == true);
        context.Check("guard question info has pre-stage condition", guardQuestionInfo?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.LessThan && ((ConditionFloat)condition).ComparisonValue == 10) == true);
        context.Check("guard question response", context.ResponsesMatch(guardQuestionTopic, "I hear Wylandriah in Riften does research into a lot of strange things, perhaps she can help?"));
        var guardView = mod.DialogViews.SingleOrDefault(view => view.EditorID == "GooBelt_GuardMonitorView");
        context.Check("guard monitor view exists", guardView is not null);
        context.Check("guard monitor view links guard branch", guardView?.Branches.Any(branch => branch.FormKey == guardQuestionBranch?.FormKey) == true);

        var wylandriahTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_WylandriahTopic");
        context.Check("Wylandriah topic exists", wylandriahTopic is not null);
        context.Check("Wylandriah topic is on monitor", wylandriahTopic?.Quest.FormKey == monitor?.FormKey);
        context.Check("Wylandriah topic prompt", wylandriahTopic?.Name?.String == "Do you know anything about the traps in the ruins?");
        context.Check("Wylandriah topic subtype name", wylandriahTopic?.SubtypeName == "CUST");
        context.Check("Wylandriah topic has a branch", wylandriahTopic?.Branch.FormKey is not null);
        context.Check("Wylandriah topic has five response lines", wylandriahTopic?.Responses.SingleOrDefault()?.Responses.Count == 5);
        context.Check("Wylandriah response lines", context.ResponsesMatch(wylandriahTopic,
            "They're interesting. They're set to go off randomly when you're aroused enough.",
            "Nobody knows who created the curse or the source of the goo.",
            "The old Nords set goo traps in their burial sites, but nobody knows why.",
            "The goo can take any shape, but it innately forms restraints. The possibilities are endless.",
            "When I was at Winterhold, my colleague Nicole planned to study it further at Yngol Barrow with her close friend. She's likely still there."));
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
        context.Check("Nicole belt topic prompt", nicoleBeltTopic?.Name?.String == "I, err... put on the belt in your journal");
        context.Check("Nicole belt branch starts at stage-50 topic", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == nicoleBeltTopic?.Branch.FormKey)?.StartingTopic.FormKey == nicoleBeltTopic?.FormKey);
        context.Check("Nicole belt response has no fragment", nicoleBeltTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter is null);
        context.Check("Nicole belt topic has six response lines", nicoleBeltTopic?.Responses.SingleOrDefault()?.Responses.Count == 6);
        context.Check("Nicole belt topic stage condition", nicoleBeltTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.EqualTo && ((ConditionFloat)condition).ComparisonValue == 50) == true);
        context.Check("Nicole belt topic is on GooProtection", nicoleBeltTopic?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole belt branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == nicoleBeltTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole belt response lines", context.ResponsesMatch(nicoleBeltTopic,
            "I can't believe you put on a chastity belt without having the key...",
            "Putting aside how angry I am at you for reading my journal, perhaps you hate the goo as much as me.",
            "Or perhaps you just have poor decision making skills.",
            "Luckily for you, I think I've figured out how to make the key.",
            "Though since you were so willing to put it on, you can help with my test first.",
            "Eat this concentrated black goo and I'll help you get out."));

        var eatGooTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleEatGooTopic");
        context.Check("Nicole eat-goo topic exists", eatGooTopic is not null);
        context.Check("Nicole eat-goo topic prompt", eatGooTopic?.Name?.String == "Okay (eat goo)");
        context.Check("Nicole eat-goo topic has one NPC response", eatGooTopic?.Responses.SingleOrDefault()?.Responses.Count == 1);
        context.Check("Nicole eat-goo topic response line", context.ResponsesMatch(eatGooTopic, "Down the hatch."));
        context.Check("Nicole eat-goo topic is a goodbye", eatGooTopic?.Responses.SingleOrDefault()?.Flags?.Flags == DialogResponses.Flag.Goodbye);
        context.Check("Nicole eat-goo topic stage condition", eatGooTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.EqualTo && ((ConditionFloat)condition).ComparisonValue == 50) == true);
        var eatGooFragments = eatGooTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments;
        context.Check("Nicole eat-goo topic OnEnd fragment", eatGooFragments?.OnEnd is { ScriptName: "TIF_GooBelt_NicoleEatGoo", FragmentName: "Fragment_0" });
        context.Check("Nicole eat-goo topic has no OnBegin fragment", eatGooFragments?.OnBegin is null);
        context.Check("Nicole eat-goo topic is on GooProtection", eatGooTopic?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole eat-goo branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == eatGooTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);

        var laterTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleLaterTopic");
        context.Check("Nicole later topic exists", laterTopic is not null);
        context.Check("Nicole later topic prompt", laterTopic?.Name?.String == "Maybe later");
        context.Check("Nicole later topic has one NPC response", laterTopic?.Responses.SingleOrDefault()?.Responses.Count == 1);
        context.Check("Nicole later topic response line", context.ResponsesMatch(laterTopic, "Suit yourself. I'll be here when you're ready."));
        context.Check("Nicole later topic is a goodbye", laterTopic?.Responses.SingleOrDefault()?.Flags?.Flags == DialogResponses.Flag.Goodbye);
        context.Check("Nicole later topic stage condition", laterTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.EqualTo && ((ConditionFloat)condition).ComparisonValue == 50) == true);
        context.Check("Nicole later topic fragment", laterTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments?.OnEnd?.ScriptName == "TIF_GooBelt_NicoleLater");
        context.Check("Nicole later topic is on GooProtection", laterTopic?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole later branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == laterTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole stage-50 response links eat-goo choice", nicoleBeltTopic?.Responses.SingleOrDefault()?.LinkTo.Any(link => link.FormKey == eatGooTopic?.FormKey) == true);
        context.Check("Nicole stage-50 response links later choice", nicoleBeltTopic?.Responses.SingleOrDefault()?.LinkTo.Any(link => link.FormKey == laterTopic?.FormKey) == true);

        var gooDoneTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleGooDoneTopic");
        context.Check("Nicole goo-done topic exists", gooDoneTopic is not null);
        context.Check("Nicole goo-done topic prompt", gooDoneTopic?.Name?.String == "The test worked, can I have the key please?");
        context.Check("Nicole goo-done branch starts at topic", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == gooDoneTopic?.Branch.FormKeyNullable)?.StartingTopic.FormKey == gooDoneTopic?.FormKey);
        context.Check("Nicole goo-done topic response lines", context.ResponsesMatch(gooDoneTopic,
            "You really are a very trusting person...",
            "I'm happy to hear the test was a success.",
            "If you give me a filled black soul gem and 500 gold, I'll craft you a key."));
        context.Check("Nicole goo-done topic stage condition", gooDoneTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.EqualTo && ((ConditionFloat)condition).ComparisonValue == 65) == true);
        context.Check("Nicole goo-done topic fragment", gooDoneTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments?.OnEnd?.ScriptName == "TIF_GooBelt_NicoleGooDone");
        context.Check("Nicole goo-done topic is on GooProtection", gooDoneTopic?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole goo-done branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == gooDoneTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);

        var braRecipeUnlocked = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_BraRecipeUnlocked");
        var braTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleBraTopic");
        context.Check("Nicole bra topic exists", braTopic is not null);
        context.Check("Nicole bra topic prompt", braTopic?.Name?.String == "Do you know how to make a goo-steel chastity bra to block piercings?");
        context.Check("Nicole bra topic subtype name", braTopic?.SubtypeName == "CUST");
        context.Check("Nicole bra topic is on GooProtection", braTopic?.Quest.FormKey == main?.FormKey);
        context.Check("Nicole bra branch starts at topic", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == braTopic?.Branch.FormKey)?.StartingTopic.FormKey == braTopic?.FormKey);
        context.Check("Nicole bra topic response", context.ResponsesMatch(braTopic, "You already know, it's the same process as the chastity belt."));
        context.Check("Nicole bra topic subject condition", braTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetIsIDConditionData id && id.Object.Link.FormKey == nicole?.FormKey) == true);
        context.Check("Nicole bra topic stage condition", braTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.GreaterThanOrEqualTo && ((ConditionFloat)condition).ComparisonValue == 70) == true);
        context.Check("Nicole bra topic recipe-unlock condition", braTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetGlobalValueConditionData global && global.Global.Link.FormKey == braRecipeUnlocked?.FormKey && condition.CompareOperator == CompareOperator.EqualTo && ((ConditionFloat)condition).ComparisonValue == 0) == true);
        context.Check("Nicole bra topic fragment", braTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments?.OnEnd?.ScriptName == "TIF_GooBelt_NicoleBra");
        context.Check("Nicole bra branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == braTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);

        context.Check("retired Nicole why topic is absent", !mod.DialogTopics.Any(topic => topic.EditorID == "GooBelt_NicoleWhyTopic"));
        context.Check("retired Nicole barrow topic is absent", !mod.DialogTopics.Any(topic => topic.EditorID == "GooBelt_NicoleBarrowTopic"));
        var mainView = mod.DialogViews.SingleOrDefault(view => view.EditorID == "GooBelt_GooProtectionView");
        var loreBranchKeys = new List<FormKey>();
        foreach (var (editorId, infoEditorId, expectedResponses) in new (string EditorId, string InfoEditorId, string[] Responses)[]
        {
            ("GooBelt_NicoleCheckInTopic", "GooBelt_NicoleCheckInInfo", [
                "I sometimes get to Windhelm, but most days are the same.",
                "At least researching alone means I won't lose anyone else, but yes, it's lonely here.",
                "Thank you, by the way. Your testing really made me feel safer. I'll be wearing the belt from now on.",
            ]),
            ("GooBelt_NicoleResearchTopic", "GooBelt_NicoleResearchInfo", [
                "The goo-infused belt seems to react to plugs and piercings; it gets warmer and resonates slightly.",
                "I'm curious to explore that and maybe strengthen it. Perhaps it could repel other devices in future.",
                "Maybe using a soul gem conduit, or forcing enough exposure.",
            ]),
            ("GooBelt_NicoleKeyLoreTopic", "GooBelt_NicoleKeyLoreInfo", [
                "The goo has some form of basic sentience. It remembers why it was created and can react.",
                "The soul trapped within the key negotiates and reassures the goo, allowing the lock to open.",
                "Heating it seemed to reset its memory and give it a new purpose.",
            ]),
            ("GooBelt_NicoleOtherIdeasTopic", "GooBelt_NicoleOtherIdeasInfo", [
                "I'm working with the idea of shaping the heated goo using a soul gem without metal to make something more comfortable.",
            ]),
        })
        {
            var loreTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == editorId);
            // The research topic has a second INFO (the Goo Evolution offer), so pick the lore INFO by ID.
            var loreInfo = loreTopic?.Responses.SingleOrDefault(info => info.EditorID == infoEditorId);
            var loreBranchKey = loreTopic?.Branch.FormKeyNullable;
            var loreBranch = mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == loreBranchKey);
            context.Check($"{editorId} exists", loreTopic is not null);
            context.Check($"{editorId} is on GooProtection", loreTopic?.Quest.FormKey == main?.FormKey);
            context.Check($"{editorId} has {expectedResponses.Length} response line(s)", loreInfo?.Responses.Count == expectedResponses.Length);
            context.Check($"{editorId} response lines", context.ResponsesMatch(loreInfo, expectedResponses));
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
        context.Check("fifteen player dialogue branches", mod.DialogBranches.Count == 15 && mod.DialogBranches.All(branch => branch.Category == DialogBranch.CategoryType.Player && branch.Flags?.HasFlag(DialogBranch.Flag.TopLevel) == true));
        context.Check("GooProtection dialogue view", mainView is not null && mainView.Quest.FormKey == main?.FormKey);
        context.Check("GooProtection view has eight branches", mainView?.Branches.Count == 8);
        FormKey?[] expectedMainBranchKeys =
        [
            nicoleTopic?.Branch.FormKeyNullable,
            nicoleBeltTopic?.Branch.FormKeyNullable,
            gooDoneTopic?.Branch.FormKeyNullable,
            braTopic?.Branch.FormKeyNullable,
            .. loreBranchKeys.Select(key => (FormKey?)key),
        ];
        context.Check("GooProtection view has exactly the eight expected branches",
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

    // Goo Evolution dialogue (docs/SPEC.md 5.1.1): the offer, its two replies, the briefing and the
    // analysis; the player starts each talk from a quest objective.
    private static void VerifyEvolutionDialogue(VerificationContext context, Quest? main, Npc? nicole)
    {
        var mod = context.Mod;
        var evolution = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooBelt_GooEvolution");
        var research = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleResearchTopic");

        bool HasStage(IDialogResponsesGetter? info, FormKey? quest, CompareOperator op, float value) =>
            info?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == quest && condition.CompareOperator == op && ((ConditionFloat)condition).ComparisonValue == value) == true;
        bool IsSpokenBy(IDialogResponsesGetter? info) =>
            info?.Conditions.Any(condition => condition.Data is GetIsIDConditionData id && id.Object.Link.FormKey == nicole?.FormKey) == true;
        bool IsGoodbye(IDialogResponsesGetter? info) => info?.Flags?.Flags == DialogResponses.Flag.Goodbye;
        bool WearsRestraint(IDialogResponsesGetter? info, float expected) =>
            info?.Conditions.Any(condition => condition.Data is WornHasKeywordConditionData worn
                && worn.Keyword.Link.FormKey == GameForms.ZadLockable
                && worn.RunOnType == Condition.RunOnType.Reference
                && worn.Reference.FormKey == GameForms.PlayerRef
                && condition.CompareOperator == CompareOperator.EqualTo
                && ((ConditionFloat)condition).ComparisonValue == expected) == true;

        var original = research?.Responses.SingleOrDefault(info => info.EditorID == "GooBelt_NicoleResearchInfo");
        var offer = research?.Responses.SingleOrDefault(info => info.EditorID == "GooBelt_EvolutionOfferInfo");
        context.Check("research topic has the offer and the original INFO", research?.Responses.Count == 2);
        context.Check("the offer INFO is ordered before the original", research?.Responses.FirstOrDefault()?.FormKey == offer?.FormKey);
        context.Check("offer INFO response lines", context.ResponsesMatch(offer,
            "The goo-infused belt seems to react to plugs and piercings; it gets warmer and resonates slightly.",
            "I'm curious to explore that and maybe strengthen it. Perhaps it could repel other devices in future.",
            "Maybe using a soul gem conduit, or forcing enough exposure.",
            "Actually, I have an experiment I want to try if you're willing?"));
        context.Check("offer INFO needs Goo Protection stage 70 and Goo Evolution at stage 0",
            HasStage(offer, main?.FormKey, CompareOperator.GreaterThanOrEqualTo, 70)
            && HasStage(offer, evolution?.FormKey, CompareOperator.EqualTo, 0)
            && IsSpokenBy(offer));
        context.Check("original research INFO shows only while Goo Evolution is running",
            HasStage(original, evolution?.FormKey, CompareOperator.GreaterThan, 0)
            && HasStage(original, evolution?.FormKey, CompareOperator.LessThan, 100));

        var okay = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_EvolutionOkayTopic");
        var later = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_EvolutionMaybeLaterTopic");
        context.Check("Okay topic prompt", okay?.Name?.String == "Okay");
        context.Check("Maybe later topic prompt", later?.Name?.String == "Maybe later");
        context.Check("offer INFO links Okay and Maybe later",
            offer is not null && offer.LinkTo.Count == 2
            && offer.LinkTo.Any(link => link.FormKey == okay?.FormKey)
            && offer.LinkTo.Any(link => link.FormKey == later?.FormKey));
        context.Check("Okay and Maybe later are on GooProtection in the research branch",
            okay?.Quest.FormKey == main?.FormKey && later?.Quest.FormKey == main?.FormKey
            && okay?.Branch.FormKeyNullable == research?.Branch.FormKeyNullable
            && later?.Branch.FormKeyNullable == research?.Branch.FormKeyNullable);

        var laterInfo = later?.Responses.SingleOrDefault();
        context.Check("Maybe later response", context.ResponsesMatch(later, "Suit yourself. I'll be here when you're ready."));
        context.Check("Maybe later is a goodbye with no fragment", IsGoodbye(laterInfo) && laterInfo?.VirtualMachineAdapter is null);

        var refused = okay?.Responses.FirstOrDefault();
        var start = okay?.Responses.Skip(1).SingleOrDefault();
        context.Check("Okay has exactly two INFOs", okay?.Responses.Count == 2);
        context.Check("Okay refusal comes first and is conditioned on the player wearing a restraint",
            refused?.EditorID == "GooBelt_EvolutionOkayRestrainedInfo" && WearsRestraint(refused, 1) && IsSpokenBy(refused));
        context.Check("Okay refusal response", context.ResponsesMatch(refused, "I can't start the test while you're wearing any restraints."));
        context.Check("Okay refusal is a goodbye with no fragment (no state change)", IsGoodbye(refused) && refused?.VirtualMachineAdapter is null);
        context.Check("Okay start INFO is conditioned on no restraint", start?.EditorID == "GooBelt_EvolutionOkayStartInfo" && WearsRestraint(start, 0) && IsSpokenBy(start));
        context.Check("Okay start response", context.ResponsesMatch(start, "Hold still, this won't take long."));
        var startScript = start?.VirtualMachineAdapter?.Scripts.SingleOrDefault();
        context.Check("Okay start is a goodbye whose fragment starts the fitting",
            IsGoodbye(start)
            && start?.VirtualMachineAdapter?.ScriptFragments?.OnEnd is { ScriptName: "TIF_GooBelt_EvolutionStart", FragmentName: "Fragment_0" }
            && startScript is not null
            && context.ObjectProperty(startScript, "GooEvolution") == evolution?.FormKey);

        var otherIdeas = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleOtherIdeasTopic");
        var otherIdeasInfo = otherIdeas?.Responses.SingleOrDefault();
        context.Check("other-ideas topic prompt", otherIdeas?.Name?.String == "Do you have any other ideas for your research?");
        context.Check("other-ideas topic needs Goo Protection stage 70 and a complete Goo Evolution",
            HasStage(otherIdeasInfo, main?.FormKey, CompareOperator.GreaterThanOrEqualTo, 70)
            && HasStage(otherIdeasInfo, evolution?.FormKey, CompareOperator.GreaterThanOrEqualTo, 100)
            && IsSpokenBy(otherIdeasInfo));

        var briefing = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_EvolutionBriefingTopic");
        var weird = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_EvolutionWeirdTopic");
        var result = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_EvolutionResultTopic");
        var evolutionView = mod.DialogViews.SingleOrDefault(view => view.EditorID == "GooBelt_GooEvolutionView");
        FormKey?[] evolutionBranchKeys = [briefing?.Branch.FormKeyNullable, weird?.Branch.FormKeyNullable, result?.Branch.FormKeyNullable];
        context.Check("Goo Evolution dialogue view has exactly the briefing, analysis-start and result branches",
            evolutionView is not null && evolutionView.Quest.FormKey == evolution?.FormKey
            && evolutionBranchKeys.All(key => key.HasValue)
            && context.SameBranches(evolutionView.Branches.Select(link => link.FormKey), evolutionBranchKeys.Select(key => key!.Value).ToArray()));
        foreach (var (label, topic, prompt, stage, fragment, goodbye, lines) in new (string, DialogTopic?, string, float, string, bool, string[])[]
        {
            ("briefing", briefing, "What the hell did you just put on me?", 20, "TIF_GooBelt_EvolutionBriefing", false, [
                "I've hypothesized that exposing the belt to devices it's meant to block could have an interesting effect.",
                "This is a special belt that I've been running some tests on with no luck so far.",
                "It's difficult to say for sure what could trigger it, so it needs to be exposed to various environmental factors.",
                "Explore a bit, visit some ruins, fight some necromancers.",
            ]),
            ("analysis start", weird, "Something weird happened...", 40, "TIF_GooBelt_EvolutionAnalyse", true, ["Let me analyze the changes."]),
            ("analysis result", result, "What did you find?", 50, "TIF_GooBelt_EvolutionResult", false, [
                "Interesting... It seems that exposing it to enough magicka caused it to evolve.",
                "It seems like it has an enchantment attached for blocking against the cursed chests and locks.",
                "I'll let you out now.",
                "I think you should be able to craft it with a tweak to the Goo-Steel recipes.",
                "Include a filled Black Soul Gem and channel your intent into the process.",
                "This one might also be handy in a collar or bracelet form.",
            ]),
        })
        {
            var info = topic?.Responses.SingleOrDefault();
            var branch = mod.DialogBranches.SingleOrDefault(candidate => candidate.FormKey == topic?.Branch.FormKeyNullable);
            context.Check($"Goo Evolution {label} topic is on Goo Evolution, prompt '{prompt}'", topic?.Quest.FormKey == evolution?.FormKey && topic?.Name?.String == prompt);
            context.Check($"Goo Evolution {label} lines", context.ResponsesMatch(info, lines));
            context.Check($"Goo Evolution {label} stage {stage} condition", HasStage(info, evolution?.FormKey, CompareOperator.EqualTo, stage) && IsSpokenBy(info));
            context.Check($"Goo Evolution {label} fragment {fragment}", info?.VirtualMachineAdapter?.ScriptFragments?.OnEnd is { } end && end.ScriptName == fragment && end.FragmentName == "Fragment_0");
            context.Check($"Goo Evolution {label} goodbye flag is {goodbye}", IsGoodbye(info) == goodbye);
            context.Check($"Goo Evolution {label} is a top-level branch on Goo Evolution",
                branch is not null && branch.Quest.FormKey == evolution?.FormKey && branch.StartingTopic.FormKeyNullable == topic?.FormKey
                && branch.Flags?.HasFlag(DialogBranch.Flag.TopLevel) == true && branch.Category == DialogBranch.CategoryType.Player);
        }
    }
}
