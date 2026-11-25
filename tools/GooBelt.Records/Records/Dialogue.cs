using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;
using static GooBelt.Records.Conditions;

namespace GooBelt.Records;

internal static partial class Dialogue
{
    private const string SuitYourself = "Suit yourself. I'll be here when you're ready.";
    private const string RestrainedRefusal = "I can't start the test while you're wearing any restraints.";
    private const string HoldStill = "Hold still, this won't take long.";
    private const string GuardScript = "TIF_GooBelt_GuardComment";
    private const string WylandriahScript = "TIF_GooBelt_Wylandriah";
    private const string NicoleScript = "TIF_GooBelt_Nicole";
    private const string NicoleEatGooScript = "TIF_GooBelt_NicoleEatGoo";
    private const string NicoleGooDoneScript = "TIF_GooBelt_NicoleGooDone";
    private const string NicoleLaterScript = "TIF_GooBelt_NicoleLater";
    private const string NicoleGagTalkScript = "TIF_GooBelt_NicoleGagTalk";
    private const string NicoleBraScript = "TIF_GooBelt_NicoleBra";
    private const string EvolutionStartScript = "TIF_GooBelt_EvolutionStart";
    private const string EvolutionBriefingScript = "TIF_GooBelt_EvolutionBriefing";
    private const string EvolutionAnalyseScript = "TIF_GooBelt_EvolutionAnalyse";
    private const string EvolutionResultScript = "TIF_GooBelt_EvolutionResult";
    private const string PureGooStartScript = "TIF_GooBelt_PureGooStart";
    private const string PureGooEatGooScript = "TIF_GooBelt_PureGooEatGoo";
    private const string PureGooResultScript = "TIF_GooBelt_PureGooResult";
    private const string PureGooBriefingScript = "TIF_GooBelt_PureGooBriefing";
    private const string PureGooReleaseScript = "TIF_GooBelt_PureGooRelease";
    private const string TrappedReleaseScript = "TIF_GooBelt_TrappedRelease";
    private const string TrappedHowLongScript = "TIF_GooBelt_TrappedHowLong";

    public static void Build(
        SkyrimMod mod,
        SkyrimMod skyrim,
        Quest monitor,
        Quest main,
        Quest evolution,
        Quest pureGoo,
        Quest pureGooSuit,
        Quest trapped,
        Npc nicole,
        GlobalInt visibleDd,
        GlobalInt braRecipeUnlocked)
    {
        var guardBranch = BuildGuardQuestionDialogue(mod, monitor, main, visibleDd);
        var wylandriahBranch = BuildWylandriahDialogue(mod, monitor, main);
        CreateView(mod, monitor, FormIds.GuardMonitorView, "GooBelt_GuardMonitorView", guardBranch, wylandriahBranch);

        var keyBranch = BuildNicoleDialogue(mod, main, nicole);
        var (beltBranch, gooDoneBranch) = BuildNicoleReturnDialogue(mod, main, nicole);
        var loreBranches = BuildNicoleLoreDialogue(mod, main, nicole);
        var braBranch = BuildNicoleBraDialogue(mod, main, nicole, braRecipeUnlocked);
        var gagBranch = BuildNicoleGagDialogue(mod, main, nicole);
        var suitRemoveBranch = BuildPureGooSuitRemoveDialogue(mod, main, nicole);
        CreateView(mod, main, FormIds.GooProtectionView, "GooBelt_GooProtectionView", [keyBranch, beltBranch, gooDoneBranch, braBranch, gagBranch, suitRemoveBranch, .. loreBranches]);

        var evolutionBranches = BuildEvolutionDialogue(mod, evolution, nicole);
        CreateView(mod, evolution, FormIds.GooEvolutionView, "GooBelt_GooEvolutionView", [.. evolutionBranches]);

        var pureGooBranches = BuildPureGooDialogue(mod, pureGoo, nicole);
        CreateView(mod, pureGoo, FormIds.PureGooBeltView, "GooBelt_PureGooBeltView", [.. pureGooBranches]);

        var pureGooSuitBranches = BuildPureGooSuitDialogue(mod, skyrim, pureGooSuit, nicole);
        CreateView(mod, pureGooSuit, FormIds.PureGooSuitView, "GooBelt_PureGooSuitView", [.. pureGooSuitBranches]);

        BuildNicoleCommentary(mod, nicole);
        BuildNicoleFollower(mod, main, pureGooSuit, nicole);
        BuildNicoleMarriage(mod, skyrim, nicole);

        var trappedBranches = BuildTrappedDialogue(mod, trapped, nicole);
        CreateView(mod, trapped, FormIds.TrappedInWardsView, "GooBelt_TrappedInWardsView", [.. trappedBranches]);
    }

    private static DialogBranch BuildGuardQuestionDialogue(SkyrimMod mod, Quest monitor, Quest main, GlobalInt visibleDd)
    {
        var branch = mod.DialogBranches.AddNew().WithFormKey(FormIds.GuardQuestionBranch);
        branch.EditorID = "GooBelt_GuardQuestionBranch";
        branch.Quest = new FormLink<IQuestGetter>(monitor.FormKey);
        branch.Category = DialogBranch.CategoryType.Player;
        branch.Flags = DialogBranch.Flag.TopLevel;

        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.GuardQuestionTopic);
        topic.EditorID = "GooBelt_GuardQuestionTopic";
        topic.Version2 = 3;
        topic.Name = "I hate the traps in these damned ruins.";
        topic.Quest = new FormLinkNullable<IQuestGetter>(monitor.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);
        branch.StartingTopic = new FormLinkNullable<IDialogTopicGetter>(topic.FormKey);

        var info = NewInfo(mod, topic, FormIds.GuardQuestionInfo, "GooBelt_GuardQuestionInfo");
        info.Conditions.Add(InFactionCondition(GameForms.GuardDialogueFaction));
        info.Conditions.Add(GlobalCondition(visibleDd.FormKey, CompareOperator.EqualTo, 1));
        info.Conditions.Add(StageCondition(main.FormKey, CompareOperator.LessThan, 10));
        info.Conditions.Add(SimpleCondition(new IsInCombatConditionData(), CompareOperator.EqualTo, 0));
        info.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(info,
            "I hear Wylandriah in Riften does research into a lot of strange things. Perhaps she can help.");
        AttachFragment(info, GuardScript);
        topic.Responses.Add(info);

        return branch;
    }

    private static DialogBranch BuildWylandriahDialogue(SkyrimMod mod, Quest monitor, Quest main)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.WylandriahTopic);
        topic.EditorID = "GooBelt_WylandriahTopic";
        topic.Version2 = 3;
        topic.Name = "Do you know anything about the traps in the ruins?";
        topic.Quest = new FormLinkNullable<IQuestGetter>(monitor.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        var branch = AddBranch(mod, monitor, topic, FormIds.WylandriahBranch, "GooBelt_WylandriahBranch");
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var info = NewInfo(mod, topic, FormIds.WylandriahInfo, "GooBelt_WylandriahInfo");
        info.Conditions.Add(StageCondition(main.FormKey, CompareOperator.LessThan, 20));
        info.Conditions.Add(SubjectIsCondition(GameForms.Wylandriah));
        info.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(info,
            "They're interesting. They're set to go off randomly when you're aroused enough.",
            "Nobody knows who created the curse or the source of the goo.",
            "The old Nords set goo traps in their burial sites, but nobody knows why.",
            "The goo can take any shape, but it innately forms restraints. The possibilities are endless.",
            "When I was at Winterhold, my colleague Nicole planned to study it further at Yngol Barrow with her close friend. She's likely still there.");
        AttachFragment(info, WylandriahScript);
        topic.Responses.Add(info);

        return branch;
    }

    // Skyrim lists a speaker's top-level topics by descending DIAL priority (default 50), so the quest-progress
    // topics sit above Nicole's lore topics.
    private const float QuestProgressTopicPriority = 70;

    // The (quest, stage) of each of Nicole's seven prompt-less Blocking quest-progress topics: GooDone, the Pure Goo Belt's result, briefing
    // and release, the Goo Evolution briefing and result, and the Pure Goo Suit test. Topic priority only orders topics within a quest; across
    // quests the higher quest priority is assumed to win (reasoned, unverified). Her follower quest (60) outranks these quests (50), so its
    // favor and gagged-talk Blocking INFOs step aside at exactly these stages, built from this one list so it cannot drift.
    private static readonly (FormKey Quest, ushort Stage)[] QuestProgressBlockingStages =
    [
        (FormIds.GooProtectionQuest, 65),
        (FormIds.PureGooBeltQuest, 35),
        (FormIds.PureGooBeltQuest, 45),
        (FormIds.PureGooBeltQuest, 60),
        (FormIds.GooEvolutionQuest, 20),
        (FormIds.GooEvolutionQuest, 50),
        (FormIds.PureGooSuitQuest, 50),
    ];

    private static IEnumerable<ConditionFloat> QuestProgressStageExclusions() =>
        QuestProgressBlockingStages.Select(entry => StageCondition(entry.Quest, CompareOperator.NotEqualTo, entry.Stage));

    private static DialogBranch BuildNicoleDialogue(SkyrimMod mod, Quest main, Npc nicole)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.NicoleKeyTopic);
        topic.EditorID = "GooBelt_NicoleKeyTopic";
        topic.Version2 = 3;
        topic.Name = "I need a Soul Key.";
        topic.Priority = QuestProgressTopicPriority;
        topic.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        var branch = AddBranch(mod, main, topic, FormIds.NicoleBranch, "GooBelt_NicoleBranch");
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var info = NewInfo(mod, topic, FormIds.NicoleKeyInfo, "GooBelt_NicoleKeyInfo");
        info.Conditions.Add(StageCondition(main.FormKey, CompareOperator.GreaterThanOrEqualTo, 70));
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(info, "One filled Black Soul Gem and five hundred septims. The gem matters more than the coin.");
        AttachFragment(info, NicoleScript);
        topic.Responses.Add(info);

        return branch;
    }

    private static (DialogBranch Belt, DialogBranch GooDone) BuildNicoleReturnDialogue(SkyrimMod mod, Quest main, Npc nicole)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.NicoleBeltTopic);
        topic.EditorID = "GooBelt_NicoleBeltTopic";
        topic.Version2 = 3;
        topic.Name = "I, err... put on the belt in your journal.";
        topic.Priority = QuestProgressTopicPriority;
        topic.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        var branch = AddBranch(mod, main, topic, FormIds.NicoleBeltBranch, "GooBelt_NicoleBeltBranch");
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var info = NewInfo(mod, topic, FormIds.NicoleBeltInfo, "GooBelt_NicoleBeltInfo");
        info.Conditions.Add(StageCondition(main.FormKey, CompareOperator.EqualTo, 50));
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(info,
            "I can't believe you put on a chastity belt without having the key...",
            "Putting aside how angry I am at you for reading my journal, perhaps you hate the goo as much as me.",
            "Or perhaps you just have poor decision-making skills.",
            "Luckily for you, I think I've figured out how to make the key.",
            "Though since you were so willing to put it on, you can help with my test first.",
            "Eat this concentrated black goo and I'll help you get out.");
        topic.Responses.Add(info);

        var eatGoo = mod.DialogTopics.AddNew().WithFormKey(FormIds.NicoleEatGooTopic);
        eatGoo.EditorID = "GooBelt_NicoleEatGooTopic";
        eatGoo.Version2 = 3;
        eatGoo.Name = "Okay (eat goo)";
        eatGoo.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        eatGoo.Category = DialogTopic.CategoryEnum.Topic;
        eatGoo.Subtype = DialogTopic.SubtypeEnum.Custom;
        eatGoo.SubtypeName = "CUST";
        eatGoo.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var eatInfo = NewInfo(mod, eatGoo, FormIds.NicoleEatGooInfo, "GooBelt_NicoleEatGooInfo");
        eatInfo.Conditions.Add(StageCondition(main.FormKey, CompareOperator.EqualTo, 50));
        eatInfo.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        eatInfo.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(eatInfo, "Down the hatch.");
        AttachFragment(eatInfo, NicoleEatGooScript);
        eatGoo.Responses.Add(eatInfo);

        var later = mod.DialogTopics.AddNew().WithFormKey(FormIds.NicoleLaterTopic);
        later.EditorID = "GooBelt_NicoleLaterTopic";
        later.Version2 = 3;
        later.Name = "Maybe later";
        later.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        later.Category = DialogTopic.CategoryEnum.Topic;
        later.Subtype = DialogTopic.SubtypeEnum.Custom;
        later.SubtypeName = "CUST";
        later.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var laterInfo = NewInfo(mod, later, FormIds.NicoleLaterInfo, "GooBelt_NicoleLaterInfo");
        laterInfo.Conditions.Add(StageCondition(main.FormKey, CompareOperator.EqualTo, 50));
        laterInfo.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        laterInfo.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(laterInfo, SuitYourself);
        AttachFragment(laterInfo, NicoleLaterScript);
        later.Responses.Add(laterInfo);

        var gooDone = mod.DialogTopics.AddNew().WithFormKey(FormIds.NicoleGooDoneTopic);
        gooDone.EditorID = "GooBelt_NicoleGooDoneTopic";
        gooDone.Version2 = 3;
        gooDone.Priority = QuestProgressTopicPriority;
        gooDone.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        gooDone.Category = DialogTopic.CategoryEnum.Topic;
        gooDone.Subtype = DialogTopic.SubtypeEnum.Custom;
        gooDone.SubtypeName = "CUST";
        var gooDoneBranch = AddBranch(mod, main, gooDone, FormIds.NicoleGooDoneBranch, "GooBelt_NicoleGooDoneBranch");
        // No prompt: Nicole speaks first when the player activates her at stage 65.
        gooDoneBranch.Flags = DialogBranch.Flag.Blocking;
        gooDone.Branch = new FormLinkNullable<IDialogBranchGetter>(gooDoneBranch.FormKey);

        var gooDoneInfo = NewInfo(mod, gooDone, FormIds.NicoleGooDoneInfo, "GooBelt_NicoleGooDoneInfo");
        gooDoneInfo.Conditions.Add(StageCondition(main.FormKey, CompareOperator.EqualTo, 65));
        gooDoneInfo.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        gooDoneInfo.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(gooDoneInfo,
            "It looks like the test was a success. I don't see any plugs peeking out.",
            "You really are a very trusting person...",
            "If you give me a filled Black Soul Gem and five hundred septims, I'll craft you a key.");
        AttachFragment(gooDoneInfo, NicoleGooDoneScript);
        gooDone.Responses.Add(gooDoneInfo);

        info.LinkTo.Add(new FormLink<IDialogTopicGetter>(eatGoo.FormKey));
        info.LinkTo.Add(new FormLink<IDialogTopicGetter>(later.FormKey));

        return (branch, gooDoneBranch);
    }

    private static IReadOnlyList<DialogBranch> BuildNicoleLoreDialogue(SkyrimMod mod, Quest main, Npc nicole)
    {
        var checkIn = AddNicoleLoreTopic(
            mod,
            main,
            nicole,
            "GooBelt_NicoleCheckInTopic",
            "GooBelt_NicoleCheckInInfo",
            FormIds.NicoleCheckInTopic,
            FormIds.NicoleCheckInInfo,
            "How are you doing? It must be lonely out here.",
            "I sometimes get to Windhelm, but most days are the same.",
            "At least researching alone means I won't lose anyone else, but yes, it's lonely here.",
            "Thank you, by the way. Your testing really made me feel safer. I'll be wearing the belt from now on.");
        // Retired once The Pure Goo Suit completes: Nicole can then travel with the player, so "lonely out here" no longer fits.
        checkIn.Responses.Single().Conditions.Add(StageCondition(FormIds.PureGooSuitQuest, CompareOperator.LessThan, 100));
        var checkInBranch = AddBranch(mod, main, checkIn, FormIds.NicoleCheckInBranch, "GooBelt_NicoleCheckInBranch");
        checkIn.Branch = new FormLinkNullable<IDialogBranchGetter>(checkInBranch.FormKey);

        var research = AddNicoleLoreTopic(
            mod,
            main,
            nicole,
            "GooBelt_NicoleResearchTopic",
            "GooBelt_NicoleResearchInfo",
            FormIds.NicoleResearchTopic,
            FormIds.NicoleResearchInfo,
            "Where do you think the research could go from here?",
            "The goo-infused belt seems to react to plugs and piercings. It gets warmer and resonates slightly.",
            "I'm curious to explore that and strengthen it. It could even repel other devices in the future.",
            "A soul gem conduit might do it, or forcing enough exposure.");
        var researchBranch = AddBranch(mod, main, research, FormIds.NicoleResearchBranch, "GooBelt_NicoleResearchBranch");
        research.Branch = new FormLinkNullable<IDialogBranchGetter>(researchBranch.FormKey);
        BuildEvolutionOffer(mod, main, nicole, research, researchBranch);

        var keyLore = AddNicoleLoreTopic(
            mod,
            main,
            nicole,
            "GooBelt_NicoleKeyLoreTopic",
            "GooBelt_NicoleKeyLoreInfo",
            FormIds.NicoleKeyLoreTopic,
            FormIds.NicoleKeyLoreInfo,
            "Why does the key need a soul gem?",
            "The goo has some form of basic sentience. It remembers why it was created and can react.",
            "The soul trapped within the key negotiates and reassures the goo, allowing the lock to open.",
            "Heating it seemed to reset its memory and give it a new purpose.");
        var keyLoreBranch = AddBranch(mod, main, keyLore, FormIds.NicoleKeyLoreBranch, "GooBelt_NicoleKeyLoreBranch");
        keyLore.Branch = new FormLinkNullable<IDialogBranchGetter>(keyLoreBranch.FormKey);

        var otherIdeas = AddNicoleLoreTopic(
            mod,
            main,
            nicole,
            "GooBelt_NicoleOtherIdeasTopic",
            "GooBelt_NicoleOtherIdeasInfo",
            FormIds.NicoleOtherIdeasTopic,
            FormIds.NicoleOtherIdeasInfo,
            "Do you have any other ideas for your research?",
            "I'm working with the idea of shaping the heated goo using a soul gem without metal to make something more comfortable.");
        // Replaces the research topic once Goo Evolution is complete.
        otherIdeas.Responses.Single().Conditions.Add(StageCondition(FormIds.GooEvolutionQuest, CompareOperator.GreaterThanOrEqualTo, 100));
        var otherIdeasBranch = AddBranch(mod, main, otherIdeas, FormIds.NicoleOtherIdeasBranch, "GooBelt_NicoleOtherIdeasBranch");
        otherIdeas.Branch = new FormLinkNullable<IDialogBranchGetter>(otherIdeasBranch.FormKey);
        BuildPureGooOffer(mod, main, nicole, otherIdeas, otherIdeasBranch);

        var wearing = AddNicoleLoreTopic(
            mod,
            main,
            nicole,
            "GooBelt_NicoleWearingTopic",
            "GooBelt_NicoleWearingInfo",
            FormIds.NicoleWearingTopic,
            FormIds.NicoleWearingInfo,
            "What are you wearing, by the way?",
            "I had a feeling the goo belt might not evolve, so I made this suit. It blocks any goo from outside.",
            "I left off the bra and hood. They are the most uncomfortable parts, and I feel safe enough like this at home.",
            "Technically I only need one Warded piece for the ward, but I like how I look in the set.",
            "It still needs testing, and I still need the Warded devices to block the cursed traps.");
        // Only once The Pure Goo Belt is complete: Nicole wears the suit from stage 60 but explains it afterward.
        wearing.Responses.Single().Conditions.Add(StageCondition(FormIds.PureGooBeltQuest, CompareOperator.GreaterThanOrEqualTo, 100));
        var wearingBranch = AddBranch(mod, main, wearing, FormIds.NicoleWearingBranch, "GooBelt_NicoleWearingBranch");
        wearing.Branch = new FormLinkNullable<IDialogBranchGetter>(wearingBranch.FormKey);
        BuildPureGooSuitOffer(mod, main, nicole, wearing, wearingBranch);

        return [checkInBranch, researchBranch, keyLoreBranch, otherIdeasBranch, wearingBranch];
    }

    // The "other ideas" topic gains an offer INFO ordered ahead of its original line. The offer shows until The Pure Goo Belt
    // starts, the original line while it runs, and neither once it is complete (the research question is retired).
    private static void BuildPureGooOffer(SkyrimMod mod, Quest main, Npc nicole, DialogTopic otherIdeas, DialogBranch otherIdeasBranch) =>
        BuildOffer(
            mod,
            main,
            nicole,
            otherIdeas,
            otherIdeasBranch,
            new OfferSpec(
                OriginalConditions:
                [
                    StageCondition(FormIds.PureGooBeltQuest, CompareOperator.GreaterThan, 0),
                    StageCondition(FormIds.PureGooBeltQuest, CompareOperator.LessThan, 100),
                ],
                Prerequisite: StageCondition(FormIds.GooEvolutionQuest, CompareOperator.GreaterThanOrEqualTo, 100),
                ExtraOfferConditions: [],
                Open: () => StageCondition(FormIds.PureGooBeltQuest, CompareOperator.EqualTo, 0),
                OfferLine: "I actually have a prototype belt that needs testing, if you're interested?",
                EditorIdPrefix: "GooBelt_PureGoo",
                OfferInfo: FormIds.PureGooOfferInfo,
                OkayTopic: FormIds.PureGooOkayTopic,
                MaybeLaterTopic: FormIds.PureGooMaybeLaterTopic,
                MaybeLaterInfo: FormIds.PureGooMaybeLaterInfo,
                RefusedInfo: FormIds.PureGooOkayRestrainedInfo,
                StartInfo: FormIds.PureGooOkayStartInfo,
                StartInfoSuffix: "OkayStartInfo",
                StartLines: [HoldStill],
                StartScript: PureGooStartScript,
                StartScriptProperty: BuildHelpers.ObjectProperty("PureGoo", FormIds.PureGooBeltQuest)));

    // The test topic is a player prompt (from the quest objective that points at Nicole) whose two replies live in its branch, on this
    // quest. The result, briefing and release topics are Blocking: Nicole speaks first when the player activates her at that stage.
    private static IReadOnlyList<DialogBranch> BuildPureGooDialogue(SkyrimMod mod, Quest pureGoo, Npc nicole)
    {
        var test = AddQuestStageTopic(
            mod, pureGoo, nicole,
            new StageTopic(
                FormIds.PureGooTestTopic, FormIds.PureGooTestInfo, FormIds.PureGooTestBranch,
                "GooBelt_PureGooTest", "What's the test?", 20,
                ["This belt is made purely of goo, shaped with a soul gem. First, I want to check that it blocks concentrated goo as expected."]));

        var eatGoo = NewChoiceTopic(mod, pureGoo, test.Branch, FormIds.PureGooEatGooTopic, "GooBelt_PureGooEatGooTopic", "Okay (eat goo)");
        var later = NewChoiceTopic(mod, pureGoo, test.Branch, FormIds.PureGooTestLaterTopic, "GooBelt_PureGooTestLaterTopic", "Maybe later");
        test.Info.LinkTo.Add(new FormLink<IDialogTopicGetter>(eatGoo.FormKey));
        test.Info.LinkTo.Add(new FormLink<IDialogTopicGetter>(later.FormKey));

        var eatInfo = NewInfo(mod, eatGoo, FormIds.PureGooEatGooInfo, "GooBelt_PureGooEatGooInfo");
        eatInfo.Conditions.Add(StageCondition(pureGoo.FormKey, CompareOperator.EqualTo, 20));
        eatInfo.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        eatInfo.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(eatInfo, "Down the hatch.");
        AttachFragment(eatInfo, PureGooEatGooScript);
        eatGoo.Responses.Add(eatInfo);

        var laterInfo = NewInfo(mod, later, FormIds.PureGooTestLaterInfo, "GooBelt_PureGooTestLaterInfo");
        laterInfo.Conditions.Add(StageCondition(pureGoo.FormKey, CompareOperator.EqualTo, 20));
        laterInfo.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        laterInfo.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(laterInfo, SuitYourself);
        later.Responses.Add(laterInfo);

        var result = AddQuestStageTopic(
            mod, pureGoo, nicole,
            new StageTopic(
                FormIds.PureGooResultTopic, FormIds.PureGooResultInfo, FormIds.PureGooResultBranch,
                "GooBelt_PureGooResult", null, 35,
                ["Still no plugs and I'm sure you enjoy being bound if you keep eating the goo.",
                 "Better you than me. Let's move on to the next part of the test."],
                FragmentScript: PureGooResultScript,
                Goodbye: true,
                Blocking: true));
        var briefing = AddQuestStageTopic(
            mod, pureGoo, nicole,
            new StageTopic(
                FormIds.PureGooBriefingTopic, FormIds.PureGooBriefingInfo, FormIds.PureGooBriefingBranch,
                "GooBelt_PureGooBriefing", null, 45,
                ["That should provide the belt enough stimulation.",
                 "I'm hoping that, like the Goo-Steel belt, we can force it to evolve and gain the warding effect.",
                 "Though I'm not optimistic. The methods I used to force it to evolve manually didn't work here.",
                 "Go ahead and do the same thing you did last time, but absorb twice as much magicka damage."],
                FragmentScript: PureGooBriefingScript,
                Blocking: true));
        var release = AddQuestStageTopic(
            mod, pureGoo, nicole,
            new StageTopic(
                FormIds.PureGooReleaseTopic, FormIds.PureGooReleaseInfo, FormIds.PureGooReleaseBranch,
                "GooBelt_PureGooRelease", null, 60,
                ["Twice the magicka, and it still hasn't changed.",
                 "Maybe we should let it absorb more to be sure? No. I think this is its limit. I'll let you out and tell you how to craft it.",
                 "Thank you for helping with my latest test. I really appreciate all you've done for me."],
                FragmentScript: PureGooReleaseScript,
                Blocking: true));
        return [test.Branch, result.Branch, briefing.Branch, release.Branch];
    }

    // The research topic gains an offer INFO ordered ahead of the original lines. Both are gated on the
    // Goo Evolution quest being at stage 0, so the topic exists only before the quest starts (the "other
    // ideas" topic takes over after). The original INFO is kept so its FormID stays; at stage 0 it never
    // outranks the offer, which is ordered first.
    private static void BuildEvolutionOffer(SkyrimMod mod, Quest main, Npc nicole, DialogTopic research, DialogBranch researchBranch) =>
        BuildOffer(
            mod,
            main,
            nicole,
            research,
            researchBranch,
            new OfferSpec(
                OriginalConditions: [StageCondition(FormIds.GooEvolutionQuest, CompareOperator.EqualTo, 0)],
                Prerequisite: StageCondition(main.FormKey, CompareOperator.GreaterThanOrEqualTo, 70),
                ExtraOfferConditions: [],
                Open: () => StageCondition(FormIds.GooEvolutionQuest, CompareOperator.EqualTo, 0),
                OfferLine: "Actually, I have an experiment I want to try if you're willing?",
                EditorIdPrefix: "GooBelt_Evolution",
                OfferInfo: FormIds.EvolutionOfferInfo,
                OkayTopic: FormIds.EvolutionOkayTopic,
                MaybeLaterTopic: FormIds.EvolutionMaybeLaterTopic,
                MaybeLaterInfo: FormIds.EvolutionMaybeLaterInfo,
                RefusedInfo: FormIds.EvolutionOkayRestrainedInfo,
                StartInfo: FormIds.EvolutionOkayStartInfo,
                StartInfoSuffix: "OkayStartInfo",
                StartLines: [HoldStill],
                StartScript: EvolutionStartScript,
                StartScriptProperty: BuildHelpers.ObjectProperty("GooEvolution", FormIds.GooEvolutionQuest)));

    // The briefing and result topics are Blocking (Nicole speaks first when the player activates her at that stage); the "weird" topic is a
    // player prompt.
    private static IReadOnlyList<DialogBranch> BuildEvolutionDialogue(SkyrimMod mod, Quest evolution, Npc nicole)
    {
        var briefing = AddQuestStageTopic(
            mod, evolution, nicole,
            new StageTopic(
                FormIds.EvolutionBriefingTopic, FormIds.EvolutionBriefingInfo, FormIds.EvolutionBriefingBranch,
                "GooBelt_EvolutionBriefing", null, 20,
                ["This is a special belt that I've been running some tests on with no luck so far.",
                 "I've hypothesized that exposing the belt to devices it's meant to block could have an interesting effect.",
                 "It's difficult to say for sure what could trigger it, so it needs to be exposed to various environmental factors.",
                 "Explore a bit, visit some ruins, fight some necromancers."],
                FragmentScript: EvolutionBriefingScript,
                Blocking: true));
        var weird = AddQuestStageTopic(
            mod, evolution, nicole,
            new StageTopic(
                FormIds.EvolutionWeirdTopic, FormIds.EvolutionWeirdInfo, FormIds.EvolutionWeirdBranch,
                "GooBelt_EvolutionWeird", "Something weird happened...", 40,
                ["Let me analyze the changes."],
                FragmentScript: EvolutionAnalyseScript,
                Goodbye: true));
        var result = AddQuestStageTopic(
            mod, evolution, nicole,
            new StageTopic(
                FormIds.EvolutionResultTopic, FormIds.EvolutionResultInfo, FormIds.EvolutionResultBranch,
                "GooBelt_EvolutionResult", null, 50,
                ["Interesting... It seems that exposing it to enough magicka caused it to evolve.",
                 "It has an enchantment attached for blocking against the cursed chests and locks.",
                 "I think you should be able to craft it with a tweak to the Goo-Steel recipes.",
                 "Include a filled Black Soul Gem and channel your intent into the process.",
                 "This one might also be handy in a collar or bracelet form.",
                 "I'll let you out now."],
                FragmentScript: EvolutionResultScript,
                Blocking: true));
        return [briefing.Branch, weird.Branch, result.Branch];
    }

    // Trapped in Wards (docs/spec/quests/trapped-in-wards.md "Trapped in Wards quest"). Both topics are Nicole's, on the Trapped quest, which the Warded
    // monitor starts at the first held lockout. The scripts reach the monitor through a property because the
    // quest itself has no script.
    private static IReadOnlyList<DialogBranch> BuildTrappedDialogue(SkyrimMod mod, Quest trapped, Npc nicole)
    {
        var release = AddQuestStageTopic(
            mod, trapped, nicole,
            new StageTopic(
                FormIds.TrappedReleaseTopic, FormIds.TrappedReleaseInfo, FormIds.TrappedReleaseBranch,
                "GooBelt_TrappedRelease", "I, err... did something I shouldn't have...", 10,
                ["The goo still retains some level of awareness after evolving, it seems.",
                 "It's likely it got agitated by the devices it's meant to protect against and blocked the locks to protect you.",
                 "I can probably guess how long it'll take to relax.",
                 "I've also figured out how to get the warded devices to keep you bound.",
                 "Since you're feeling devious I've turned it on.",
                 "You should be able to turn it off yourself when the lockout ends.",
                 "You can ask the goo to temporarily remove your arm restraints or the plug in your gag.",
                 "They'll do it automatically during combat so you stay safe.",
                 "I don't want you to get hurt. You remind me a lot of Amelia."],
                FragmentScript: TrappedReleaseScript));
        AttachMonitorProperty(release);
        // Only the release engages bondage mode, so the property is not part of AttachMonitorProperty.
        release.Info.VirtualMachineAdapter!.Scripts.Single().Properties.Add(
            BuildHelpers.ObjectProperty("Bondage", FormIds.BondageMonitor));

        var howLong = AddQuestStageTopic(
            mod, trapped, nicole,
            new StageTopic(
                FormIds.TrappedHowLongTopic, FormIds.TrappedHowLongInfo, FormIds.TrappedHowLongBranch,
                "GooBelt_TrappedHowLong", "How long do you think until the goo relaxes?", 20,
                ["It will probably be about..."],
                FragmentScript: TrappedHowLongScript));
        // The topic is only offered while a lockout is running. The stage test is >= 20 so it also stays
        // available after the quest completes; replaces the exact-stage test AddQuestStageTopic added.
        howLong.Info.Conditions.RemoveAll(condition => condition.Data is GetStageConditionData);
        howLong.Info.Conditions.Add(StageCondition(trapped.FormKey, CompareOperator.GreaterThanOrEqualTo, 20));
        howLong.Info.Conditions.Add(GameDaysBeforeGlobalCondition(FormIds.WardedLockUntilPlayer));
        AttachMonitorProperty(howLong);
        return [release.Branch, howLong.Branch];
    }

    // Adds the Warded monitor link to the fragment script AddQuestStageTopic attached.
    private static void AttachMonitorProperty(QuestStageTopic topic) =>
        topic.Info.VirtualMachineAdapter!.Scripts.Single().Properties.Add(BuildHelpers.ObjectProperty("Monitor", FormIds.WardedMonitor));

    /// <summary>One of Nicole's quest-progress topics: the IDs, the player's prompt, the quest stage it is offered at and her lines.</summary>
    private sealed record StageTopic(
        FormKey Topic,
        FormKey Info,
        FormKey Branch,
        string EditorIdPrefix,
        string? Name,
        ushort Stage,
        string[] Lines,
        // The TIF script run when the line ends, if any.
        string? FragmentScript = null,
        bool Goodbye = false,
        // A Blocking branch with no player prompt: Nicole speaks first when the player activates her at this stage.
        bool Blocking = false);

    private sealed record QuestStageTopic(DialogTopic Topic, DialogResponses Info, DialogBranch Branch);

    // A top-level player topic (or, with Blocking, a prompt-less Blocking one) on the quest, spoken by Nicole at one quest stage, with its own branch.
    private static QuestStageTopic AddQuestStageTopic(SkyrimMod mod, Quest quest, Npc nicole, StageTopic options)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(options.Topic);
        topic.EditorID = $"{options.EditorIdPrefix}Topic";
        topic.Version2 = 3;
        if (!options.Blocking)
        {
            topic.Name = options.Name;
        }

        // Priority 70 orders this topic within its quest. Across quests the higher quest priority is assumed to win (reasoned, unverified):
        // the follower quest (60) outranks these quests (50), so its favor and gagged-talk INFOs carry stage exclusions
        // (QuestProgressBlockingStages), and DD's gag quest (0) loses to them.
        topic.Priority = QuestProgressTopicPriority;
        topic.Quest = new FormLinkNullable<IQuestGetter>(quest.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";

        var info = NewInfo(mod, topic, options.Info, $"{options.EditorIdPrefix}Info");
        info.Conditions.Add(StageCondition(quest.FormKey, CompareOperator.EqualTo, options.Stage));
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Flags = new DialogResponseFlags { Flags = options.Goodbye ? DialogResponses.Flag.Goodbye : 0 };
        AddResponses(info, options.Lines);
        if (options.FragmentScript is not null)
        {
            AttachFragment(info, options.FragmentScript);
        }

        topic.Responses.Add(info);

        var branch = AddBranch(mod, quest, topic, options.Branch, $"{options.EditorIdPrefix}Branch");
        if (options.Blocking)
        {
            branch.Flags = DialogBranch.Flag.Blocking;
        }

        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);
        return new QuestStageTopic(topic, info, branch);
    }

    /// <summary>
    /// One of Nicole's "offer" exchanges: an offer INFO ordered ahead of the original INFO of a topic, with an "Okay" topic (a refusal while the
    /// player wears any restraint, else the start line and its fragment) and a "Maybe later" topic.
    /// </summary>
    private sealed record OfferSpec(
        // Added to the original INFO, which is kept so its FormID stays.
        Condition[] OriginalConditions,
        // The offer's first condition, before the speaker test.
        Condition Prerequisite,
        // Offer-only conditions after the speaker test, before Open.
        Condition[] ExtraOfferConditions,
        // "Not started yet": gates the offer and every reply (a fresh condition each call).
        Func<Condition> Open,
        // Added after the original INFO's own lines.
        string OfferLine,
        string EditorIdPrefix,
        FormKey OfferInfo,
        FormKey OkayTopic,
        FormKey MaybeLaterTopic,
        FormKey MaybeLaterInfo,
        FormKey RefusedInfo,
        FormKey StartInfo,
        string StartInfoSuffix,
        string[] StartLines,
        string StartScript,
        ScriptProperty StartScriptProperty);

    private static void BuildOffer(SkyrimMod mod, Quest main, Npc nicole, DialogTopic parent, DialogBranch parentBranch, OfferSpec spec)
    {
        var original = parent.Responses.Single();
        foreach (var condition in spec.OriginalConditions)
        {
            original.Conditions.Add(condition);
        }

        var offer = NewInfo(mod, parent, spec.OfferInfo, $"{spec.EditorIdPrefix}OfferInfo");
        offer.Conditions.Add(spec.Prerequisite);
        offer.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        foreach (var condition in spec.ExtraOfferConditions)
        {
            offer.Conditions.Add(condition);
        }

        offer.Conditions.Add(spec.Open());
        offer.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(offer, [.. original.Responses.Select(response => response.Text.String ?? string.Empty), spec.OfferLine]);
        parent.Responses.Insert(0, offer);

        var okay = NewChoiceTopic(mod, main, parentBranch, spec.OkayTopic, $"{spec.EditorIdPrefix}OkayTopic", "Okay");
        var later = NewChoiceTopic(mod, main, parentBranch, spec.MaybeLaterTopic, $"{spec.EditorIdPrefix}MaybeLaterTopic", "Maybe later");
        offer.LinkTo.Add(new FormLink<IDialogTopicGetter>(okay.FormKey));
        offer.LinkTo.Add(new FormLink<IDialogTopicGetter>(later.FormKey));

        var laterInfo = NewNicoleInfo(mod, later, spec.MaybeLaterInfo, $"{spec.EditorIdPrefix}MaybeLaterInfo", nicole, goodbye: true, SuitYourself);
        laterInfo.Conditions.Add(spec.Open());
        later.Responses.Add(laterInfo);

        // Ordered refusal first: the first INFO whose conditions pass is spoken. The start INFO repeats the opposite condition so it
        // never wins on order alone. Any restraint (anything worn with zad_Lockable) refuses the start.
        var refused = NewNicoleInfo(mod, okay, spec.RefusedInfo, $"{spec.EditorIdPrefix}OkayRestrainedInfo", nicole, goodbye: true, RestrainedRefusal);
        refused.Conditions.Add(spec.Open());
        refused.Conditions.Add(PlayerWearsKeywordCondition(GameForms.ZadLockable, CompareOperator.EqualTo, 1));
        okay.Responses.Add(refused);

        var start = NewNicoleInfo(mod, okay, spec.StartInfo, $"{spec.EditorIdPrefix}{spec.StartInfoSuffix}", nicole, goodbye: true, spec.StartLines);
        start.Conditions.Add(spec.Open());
        start.Conditions.Add(PlayerWearsKeywordCondition(GameForms.ZadLockable, CompareOperator.EqualTo, 0));
        AttachFragment(start, spec.StartScript, spec.StartScriptProperty);
        okay.Responses.Add(start);
    }

    // A reply topic reached only by linking from an INFO; it lives in the linking topic's branch.
    private static DialogTopic NewChoiceTopic(SkyrimMod mod, Quest quest, DialogBranch branch, FormKey key, string editorId, string name)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(key);
        topic.EditorID = editorId;
        topic.Version2 = 3;
        topic.Name = name;
        topic.Quest = new FormLinkNullable<IQuestGetter>(quest.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);
        return topic;
    }

    private static DialogBranch BuildNicoleBraDialogue(
        SkyrimMod mod,
        Quest main,
        Npc nicole,
        GlobalInt braRecipeUnlocked)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.NicoleBraTopic);
        topic.EditorID = "GooBelt_NicoleBraTopic";
        topic.Version2 = 3;
        topic.Name = "Do you know how to make a goo-steel chastity bra to block piercings?";
        topic.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        var branch = AddBranch(mod, main, topic, FormIds.NicoleBraBranch, "GooBelt_NicoleBraBranch");
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var info = NewInfo(mod, topic, FormIds.NicoleBraInfo, "GooBelt_NicoleBraInfo");
        info.Conditions.Add(StageCondition(main.FormKey, CompareOperator.GreaterThanOrEqualTo, 70));
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Conditions.Add(GlobalCondition(braRecipeUnlocked.FormKey, CompareOperator.EqualTo, 0));
        info.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(info, "You already know. It's the same process as the chastity belt.");
        AttachFragment(info, NicoleBraScript);
        topic.Responses.Add(info);

        return branch;
    }

    // Nicole always understands a gagged player (docs/spec/npcs-and-places.md "Gag speak"). DD's own gag branch zadGag is
    // Blocking on zadGagQuest at priority 0; ours is on a priority-50 quest, so it is chosen first.
    private static DialogBranch BuildNicoleGagDialogue(SkyrimMod mod, Quest main, Npc nicole)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.NicoleGagTopic);
        topic.EditorID = "GooBelt_NicoleGagTopic";
        topic.Version2 = 3;
        topic.Name = "Mmph!";
        topic.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        var branch = AddBranch(mod, main, topic, FormIds.NicoleGagBranch, "GooBelt_NicoleGagBranch");
        branch.Flags = DialogBranch.Flag.Blocking;
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var info = NewInfo(mod, topic, FormIds.NicoleGagInfo, "GooBelt_NicoleGagInfo");
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Conditions.Add(PlayerWearsKeywordCondition(GameForms.ZadDeviousGag, CompareOperator.EqualTo, 1));
        info.Conditions.Add(PlayerWearsKeywordCondition(GameForms.ZadDeviousGagQuest, CompareOperator.EqualTo, 0));
        // Encoded like UD's conditional buttons (WardedMenu.Button): GetVMQuestVariable on the subject, EqualTo.
        var canTalk = new GetVMQuestVariableConditionData
        {
            RunOnType = Condition.RunOnType.Subject,
            VariableName = "::canTalk_var",
        };
        canTalk.Quest = new FormLinkOrIndex<IQuestGetter>(canTalk, GameForms.ZadGagQuest);
        info.Conditions.Add(SimpleCondition(canTalk, CompareOperator.EqualTo, 0));
        info.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(info, "I've heard enough people gagged from traps to follow you. Go on.");
        // Quiet window set by the fragment: see TIF_GooBelt_NicoleGagTalk.
        info.Conditions.Add(GameDaysGlobalCondition(FormIds.NicoleGagQuietUntil, CompareOperator.GreaterThanOrEqualTo));
        AttachFragment(
            info,
            NicoleGagTalkScript,
            onBegin: true,
            BuildHelpers.ObjectProperty("Gag", GameForms.ZadGagQuest),
            BuildHelpers.ObjectProperty("QuietUntil", FormIds.NicoleGagQuietUntil));
        topic.Responses.Add(info);

        return branch;
    }

    private static DialogTopic AddNicoleLoreTopic(
        SkyrimMod mod,
        Quest main,
        Npc nicole,
        string topicEditorId,
        string infoEditorId,
        FormKey topicKey,
        FormKey infoKey,
        string name,
        params string[] responses)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(topicKey);
        topic.EditorID = topicEditorId;
        topic.Version2 = 3;
        topic.Name = name;
        topic.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";

        var info = NewInfo(mod, topic, infoKey, infoEditorId);
        info.Conditions.Add(StageCondition(main.FormKey, CompareOperator.GreaterThanOrEqualTo, 70));
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(info, responses);
        topic.Responses.Add(info);
        return topic;
    }

    private static DialogBranch AddBranch(SkyrimMod mod, Quest quest, DialogTopic topic, FormKey key, string editorId)
    {
        var branch = mod.DialogBranches.AddNew().WithFormKey(key);
        branch.EditorID = editorId;
        branch.Quest = new FormLink<IQuestGetter>(quest.FormKey);
        branch.StartingTopic = new FormLinkNullable<IDialogTopicGetter>(topic.FormKey);
        branch.Category = DialogBranch.CategoryType.Player;
        branch.Flags = DialogBranch.Flag.TopLevel;
        return branch;
    }

    private static void CreateView(SkyrimMod mod, Quest quest, FormKey key, string editorId, params DialogBranch[] branches)
    {
        var view = mod.DialogViews.AddNew().WithFormKey(key);
        view.EditorID = editorId;
        view.Quest = new FormLink<IQuestGetter>(quest.FormKey);
        view.ENAM = new MemorySlice<byte>(new byte[] { 0, 0, 0, 0 });
        view.DNAM = new MemorySlice<byte>(new byte[] { 0 });
        foreach (var branch in branches)
        {
            view.Branches.Add(new FormLink<IDialogBranchGetter>(branch.FormKey));
        }
    }

    private static void AddResponses(DialogResponses info, params string[] texts)
    {
        for (var index = 0; index < texts.Length; index++)
        {
            info.Responses.Add(new DialogResponse
            {
                ResponseNumber = (byte)(index + 1),
                Text = texts[index],
            });
        }
    }

    private static DialogResponses NewInfo(SkyrimMod mod, DialogTopic topic, FormKey key, string editorId)
    {
        var info = new DialogResponses(mod) { Version2 = 6 };
        info.WithFormKey(key);
        info.EditorID = editorId;
        return info;
    }

    // An INFO spoken by Nicole: her speaker test first, then the flags and lines. The caller adds any further conditions.
    private static DialogResponses NewNicoleInfo(SkyrimMod mod, DialogTopic topic, FormKey key, string editorId, Npc nicole, bool goodbye, params string[] lines)
    {
        var info = NewInfo(mod, topic, key, editorId);
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Flags = new DialogResponseFlags { Flags = goodbye ? DialogResponses.Flag.Goodbye : 0 };
        AddResponses(info, lines);
        return info;
    }

    private static void AttachFragment(DialogResponses info, string scriptName, params ScriptProperty[] properties) =>
        AttachFragment(info, scriptName, onBegin: false, properties);

    // OnBegin runs when the line starts; the gag line needs that so DD's canTalk flag is set before the menu refreshes.
    private static void AttachFragment(DialogResponses info, string scriptName, bool onBegin, params ScriptProperty[] properties)
    {
        var adapter = new DialogResponsesAdapter { Version = 5, ObjectFormat = 2 };
        var script = BuildHelpers.Script(scriptName);
        foreach (var property in properties)
        {
            script.Properties.Add(property);
        }

        adapter.Scripts.Add(script);
        var fragment = new ScriptFragment { ScriptName = scriptName, FragmentName = "Fragment_0" };
        adapter.ScriptFragments = onBegin
            ? new ScriptFragments { FileName = scriptName, OnBegin = fragment }
            : new ScriptFragments { FileName = scriptName, OnEnd = fragment };
        info.VirtualMachineAdapter = adapter;
    }

}
