using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

internal static partial class Dialogue
{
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
        info.Conditions.Add(FactionCondition(GameForms.GuardDialogueFaction));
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
        AddResponses(laterInfo, "Suit yourself. I'll be here when you're ready.");
        AttachFragment(laterInfo, NicoleLaterScript);
        later.Responses.Add(laterInfo);

        var gooDone = mod.DialogTopics.AddNew().WithFormKey(FormIds.NicoleGooDoneTopic);
        gooDone.EditorID = "GooBelt_NicoleGooDoneTopic";
        gooDone.Version2 = 3;
        gooDone.Name = "The test worked, can I have the key please?";
        gooDone.Priority = QuestProgressTopicPriority;
        gooDone.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        gooDone.Category = DialogTopic.CategoryEnum.Topic;
        gooDone.Subtype = DialogTopic.SubtypeEnum.Custom;
        gooDone.SubtypeName = "CUST";
        var gooDoneBranch = AddBranch(mod, main, gooDone, FormIds.NicoleGooDoneBranch, "GooBelt_NicoleGooDoneBranch");
        gooDone.Branch = new FormLinkNullable<IDialogBranchGetter>(gooDoneBranch.FormKey);

        var gooDoneInfo = NewInfo(mod, gooDone, FormIds.NicoleGooDoneInfo, "GooBelt_NicoleGooDoneInfo");
        gooDoneInfo.Conditions.Add(StageCondition(main.FormKey, CompareOperator.EqualTo, 65));
        gooDoneInfo.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        gooDoneInfo.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(gooDoneInfo,
            "You really are a very trusting person...",
            "I'm happy to hear the test was a success.",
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
    private static void BuildPureGooOffer(SkyrimMod mod, Quest main, Npc nicole, DialogTopic otherIdeas, DialogBranch otherIdeasBranch)
    {
        var original = otherIdeas.Responses.Single();
        original.Conditions.Add(StageCondition(FormIds.PureGooBeltQuest, CompareOperator.GreaterThan, 0));
        original.Conditions.Add(StageCondition(FormIds.PureGooBeltQuest, CompareOperator.LessThan, 100));

        var offer = NewInfo(mod, otherIdeas, FormIds.PureGooOfferInfo, "GooBelt_PureGooOfferInfo");
        offer.Conditions.Add(StageCondition(FormIds.GooEvolutionQuest, CompareOperator.GreaterThanOrEqualTo, 100));
        offer.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        offer.Conditions.Add(StageCondition(FormIds.PureGooBeltQuest, CompareOperator.EqualTo, 0));
        offer.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(offer, [.. original.Responses.Select(response => response.Text.String ?? string.Empty), "I actually have a prototype belt that needs testing, if you're interested?"]);
        otherIdeas.Responses.Insert(0, offer);

        var okay = NewChoiceTopic(mod, main, otherIdeasBranch, FormIds.PureGooOkayTopic, "GooBelt_PureGooOkayTopic", "Okay");
        var later = NewChoiceTopic(mod, main, otherIdeasBranch, FormIds.PureGooMaybeLaterTopic, "GooBelt_PureGooMaybeLaterTopic", "Maybe later");
        offer.LinkTo.Add(new FormLink<IDialogTopicGetter>(okay.FormKey));
        offer.LinkTo.Add(new FormLink<IDialogTopicGetter>(later.FormKey));

        var laterInfo = NewInfo(mod, later, FormIds.PureGooMaybeLaterInfo, "GooBelt_PureGooMaybeLaterInfo");
        laterInfo.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        laterInfo.Conditions.Add(StageCondition(FormIds.PureGooBeltQuest, CompareOperator.EqualTo, 0));
        laterInfo.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(laterInfo, "Suit yourself. I'll be here when you're ready.");
        later.Responses.Add(laterInfo);

        // Ordered refusal first, as in BuildEvolutionOffer: the first INFO whose conditions pass is spoken.
        var refused = NewInfo(mod, okay, FormIds.PureGooOkayRestrainedInfo, "GooBelt_PureGooOkayRestrainedInfo");
        refused.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        refused.Conditions.Add(StageCondition(FormIds.PureGooBeltQuest, CompareOperator.EqualTo, 0));
        refused.Conditions.Add(PlayerWearsKeywordCondition(GameForms.ZadLockable, CompareOperator.EqualTo, 1));
        refused.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(refused, "I can't start the test while you're wearing any restraints.");
        okay.Responses.Add(refused);

        var start = NewInfo(mod, okay, FormIds.PureGooOkayStartInfo, "GooBelt_PureGooOkayStartInfo");
        start.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        start.Conditions.Add(StageCondition(FormIds.PureGooBeltQuest, CompareOperator.EqualTo, 0));
        start.Conditions.Add(PlayerWearsKeywordCondition(GameForms.ZadLockable, CompareOperator.EqualTo, 0));
        start.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(start, "Hold still, this won't take long.");
        AttachFragment(start, PureGooStartScript, BuildHelpers.ObjectProperty("PureGoo", FormIds.PureGooBeltQuest));
        okay.Responses.Add(start);
    }

    // The player starts each of these talks from the quest objective that points at Nicole. The test topic's two replies
    // live in its branch, on this quest.
    private static IReadOnlyList<DialogBranch> BuildPureGooDialogue(SkyrimMod mod, Quest pureGoo, Npc nicole)
    {
        var test = AddEvolutionTopic(
            mod, pureGoo, nicole, FormIds.PureGooTestTopic, FormIds.PureGooTestInfo, FormIds.PureGooTestBranch,
            "GooBelt_PureGooTest", "What's the test?", stage: 20, fragmentScript: null, goodbye: false,
            "This belt is made purely of goo, shaped with a soul gem. First, I want to check that it blocks concentrated goo as expected.");
        var testInfo = mod.DialogTopics.Single(topic => topic.FormKey == FormIds.PureGooTestTopic).Responses.Single();

        var eatGoo = NewChoiceTopic(mod, pureGoo, test, FormIds.PureGooEatGooTopic, "GooBelt_PureGooEatGooTopic", "Okay (eat goo)");
        var later = NewChoiceTopic(mod, pureGoo, test, FormIds.PureGooTestLaterTopic, "GooBelt_PureGooTestLaterTopic", "Maybe later");
        testInfo.LinkTo.Add(new FormLink<IDialogTopicGetter>(eatGoo.FormKey));
        testInfo.LinkTo.Add(new FormLink<IDialogTopicGetter>(later.FormKey));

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
        AddResponses(laterInfo, "Suit yourself. I'll be here when you're ready.");
        later.Responses.Add(laterInfo);

        var result = AddEvolutionTopic(
            mod, pureGoo, nicole, FormIds.PureGooResultTopic, FormIds.PureGooResultInfo, FormIds.PureGooResultBranch,
            "GooBelt_PureGooResult", "The test worked. The belt protected me, even if I'm now annoyingly bound.", stage: 35,
            PureGooResultScript, goodbye: true,
            "Better you than me. Let's move on to the next part of the test.");
        var briefing = AddEvolutionTopic(
            mod, pureGoo, nicole, FormIds.PureGooBriefingTopic, FormIds.PureGooBriefingInfo, FormIds.PureGooBriefingBranch,
            "GooBelt_PureGooBriefing", "You've locked cursed devices onto and into me. What do you want me to do?", stage: 45,
            PureGooBriefingScript, goodbye: false,
            "I'm hoping that, like the Goo-Steel belt, we can force it to evolve and gain the warding effect.",
            "Though I'm not optimistic. The methods I used to force it to evolve manually didn't work here.",
            "Go ahead and do the same thing you did last time, but absorb twice as much magicka damage.");
        var release = AddEvolutionTopic(
            mod, pureGoo, nicole, FormIds.PureGooReleaseTopic, FormIds.PureGooReleaseInfo, FormIds.PureGooReleaseBranch,
            "GooBelt_PureGooRelease", "I've finished the test, and it didn't evolve. Can you please let me out now?", stage: 60,
            PureGooReleaseScript, goodbye: false,
            "Maybe we should let it absorb more to be sure? No. I think this is its limit. I'll let you out and tell you how to craft it.",
            "Thank you for helping with my latest test. I really appreciate all you've done for me.");
        return [test, result, briefing, release];
    }

    // The research topic gains an offer INFO ordered ahead of the original lines. Both are gated on the
    // Goo Evolution quest being at stage 0, so the topic exists only before the quest starts (the "other
    // ideas" topic takes over after). The original INFO is kept so its FormID stays; at stage 0 it never
    // outranks the offer, which is ordered first.
    private static void BuildEvolutionOffer(SkyrimMod mod, Quest main, Npc nicole, DialogTopic research, DialogBranch researchBranch)
    {
        var original = research.Responses.Single();
        original.Conditions.Add(StageCondition(FormIds.GooEvolutionQuest, CompareOperator.EqualTo, 0));

        var offer = NewInfo(mod, research, FormIds.EvolutionOfferInfo, "GooBelt_EvolutionOfferInfo");
        offer.Conditions.Add(StageCondition(main.FormKey, CompareOperator.GreaterThanOrEqualTo, 70));
        offer.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        offer.Conditions.Add(StageCondition(FormIds.GooEvolutionQuest, CompareOperator.EqualTo, 0));
        offer.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(offer, [.. original.Responses.Select(response => response.Text.String ?? string.Empty), "Actually, I have an experiment I want to try if you're willing?"]);
        research.Responses.Insert(0, offer);

        var okay = NewChoiceTopic(mod, main, researchBranch, FormIds.EvolutionOkayTopic, "GooBelt_EvolutionOkayTopic", "Okay");
        var later = NewChoiceTopic(mod, main, researchBranch, FormIds.EvolutionMaybeLaterTopic, "GooBelt_EvolutionMaybeLaterTopic", "Maybe later");
        offer.LinkTo.Add(new FormLink<IDialogTopicGetter>(okay.FormKey));
        offer.LinkTo.Add(new FormLink<IDialogTopicGetter>(later.FormKey));

        var laterInfo = NewInfo(mod, later, FormIds.EvolutionMaybeLaterInfo, "GooBelt_EvolutionMaybeLaterInfo");
        laterInfo.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        laterInfo.Conditions.Add(StageCondition(FormIds.GooEvolutionQuest, CompareOperator.EqualTo, 0));
        laterInfo.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(laterInfo, "Suit yourself. I'll be here when you're ready.");
        later.Responses.Add(laterInfo);

        // Ordered refusal first: the first INFO whose conditions pass is spoken. The start INFO repeats
        // the opposite condition so it never wins on order alone.
        var refused = NewInfo(mod, okay, FormIds.EvolutionOkayRestrainedInfo, "GooBelt_EvolutionOkayRestrainedInfo");
        refused.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        refused.Conditions.Add(StageCondition(FormIds.GooEvolutionQuest, CompareOperator.EqualTo, 0));
        refused.Conditions.Add(PlayerWearsKeywordCondition(GameForms.ZadLockable, CompareOperator.EqualTo, 1));
        refused.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(refused, "I can't start the test while you're wearing any restraints.");
        okay.Responses.Add(refused);

        var start = NewInfo(mod, okay, FormIds.EvolutionOkayStartInfo, "GooBelt_EvolutionOkayStartInfo");
        start.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        start.Conditions.Add(StageCondition(FormIds.GooEvolutionQuest, CompareOperator.EqualTo, 0));
        start.Conditions.Add(PlayerWearsKeywordCondition(GameForms.ZadLockable, CompareOperator.EqualTo, 0));
        start.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(start, "Hold still, this won't take long.");
        AttachFragment(start, EvolutionStartScript, BuildHelpers.ObjectProperty("GooEvolution", FormIds.GooEvolutionQuest));
        okay.Responses.Add(start);
    }

    // The player starts each of these talks from the quest objective that points at Nicole.
    private static IReadOnlyList<DialogBranch> BuildEvolutionDialogue(SkyrimMod mod, Quest evolution, Npc nicole)
    {
        var briefing = AddEvolutionTopic(
            mod, evolution, nicole, FormIds.EvolutionBriefingTopic, FormIds.EvolutionBriefingInfo, FormIds.EvolutionBriefingBranch,
            "GooBelt_EvolutionBriefing", "What the hell did you just put on me?", stage: 20, EvolutionBriefingScript, goodbye: false,
            "This is a special belt that I've been running some tests on with no luck so far.",
            "I've hypothesized that exposing the belt to devices it's meant to block could have an interesting effect.",
            "It's difficult to say for sure what could trigger it, so it needs to be exposed to various environmental factors.",
            "Explore a bit, visit some ruins, fight some necromancers.");
        var weird = AddEvolutionTopic(
            mod, evolution, nicole, FormIds.EvolutionWeirdTopic, FormIds.EvolutionWeirdInfo, FormIds.EvolutionWeirdBranch,
            "GooBelt_EvolutionWeird", "Something weird happened...", stage: 40, EvolutionAnalyseScript, goodbye: true,
            "Let me analyze the changes.");
        var result = AddEvolutionTopic(
            mod, evolution, nicole, FormIds.EvolutionResultTopic, FormIds.EvolutionResultInfo, FormIds.EvolutionResultBranch,
            "GooBelt_EvolutionResult", "What did you find?", stage: 50, EvolutionResultScript, goodbye: false,
            "Interesting... It seems that exposing it to enough magicka caused it to evolve.",
            "It has an enchantment attached for blocking against the cursed chests and locks.",
            "I think you should be able to craft it with a tweak to the Goo-Steel recipes.",
            "Include a filled Black Soul Gem and channel your intent into the process.",
            "This one might also be handy in a collar or bracelet form.",
            "I'll let you out now.");
        return [briefing, weird, result];
    }

    // Trapped in Wards (docs/spec/quests/trapped-in-wards.md "Trapped in Wards quest"). Both topics are Nicole's, on the Trapped quest, which the Warded
    // monitor starts at the first held lockout. The scripts reach the monitor through a property because the
    // quest itself has no script.
    private static IReadOnlyList<DialogBranch> BuildTrappedDialogue(SkyrimMod mod, Quest trapped, Npc nicole)
    {
        var release = AddEvolutionTopic(
            mod, trapped, nicole, FormIds.TrappedReleaseTopic, FormIds.TrappedReleaseInfo, FormIds.TrappedReleaseBranch,
            "GooBelt_TrappedRelease", "I, err... did something I shouldn't have...", stage: 10, TrappedReleaseScript, goodbye: false,
            "The goo still retains some level of awareness after evolving, it seems.",
            "It's likely it got agitated by the devices it's meant to protect against and blocked the locks to protect you.",
            "I can probably guess how long it'll take to relax.",
            "I've also figured out how to get the warded devices to keep you bound.",
            "Since you're feeling devious I've turned it on.",
            "You should be able to turn it off yourself when the lockout ends.",
            "You can ask the goo to temporarily remove your arm restraints or the plug in your gag.",
            "They'll do it automatically during combat so you stay safe.",
            "I don't want you to get hurt. You remind me a lot of Amelia.");
        AttachMonitorProperty(release, mod);
        // Only the release engages bondage mode, so the property is not part of AttachMonitorProperty.
        var releaseInfo = mod.DialogTopics.Single(topic => topic.FormKey == FormIds.TrappedReleaseTopic).Responses.Single();
        releaseInfo.VirtualMachineAdapter!.Scripts.Single().Properties.Add(
            BuildHelpers.ObjectProperty("Bondage", FormIds.BondageMonitor));

        var howLong = AddEvolutionTopic(
            mod, trapped, nicole, FormIds.TrappedHowLongTopic, FormIds.TrappedHowLongInfo, FormIds.TrappedHowLongBranch,
            "GooBelt_TrappedHowLong", "How long do you think until the goo relaxes?", stage: 20, TrappedHowLongScript, goodbye: false,
            "It will probably be about...");
        var info = mod.DialogTopics.Single(topic => topic.FormKey == FormIds.TrappedHowLongTopic).Responses.Single();
        // The topic is only offered while a lockout is running. The stage test is >= 20 so it also stays
        // available after the quest completes; replaces the exact-stage test AddEvolutionTopic added.
        info.Conditions.RemoveAll(condition => condition.Data is GetStageConditionData);
        info.Conditions.Add(StageCondition(trapped.FormKey, CompareOperator.GreaterThanOrEqualTo, 20));
        info.Conditions.Add(GameDaysBeforeGlobalCondition(FormIds.WardedLockUntilPlayer));
        AttachMonitorProperty(howLong, mod);
        return [release, howLong];
    }

    // Adds the Warded monitor link to the fragment script AddEvolutionTopic attached.
    private static void AttachMonitorProperty(DialogBranch branch, SkyrimMod mod)
    {
        var topic = mod.DialogTopics.Single(candidate => candidate.FormKey == branch.StartingTopic.FormKey);
        var script = topic.Responses.Single().VirtualMachineAdapter!.Scripts.Single();
        script.Properties.Add(BuildHelpers.ObjectProperty("Monitor", FormIds.WardedMonitor));
    }

    private static DialogBranch AddEvolutionTopic(
        SkyrimMod mod,
        Quest evolution,
        Npc nicole,
        FormKey topicKey,
        FormKey infoKey,
        FormKey branchKey,
        string editorIdPrefix,
        string name,
        ushort stage,
        string? fragmentScript,
        bool goodbye,
        params string[] responses)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(topicKey);
        topic.EditorID = $"{editorIdPrefix}Topic";
        topic.Version2 = 3;
        topic.Name = name;
        topic.Priority = QuestProgressTopicPriority;
        topic.Quest = new FormLinkNullable<IQuestGetter>(evolution.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";

        var info = NewInfo(mod, topic, infoKey, $"{editorIdPrefix}Info");
        info.Conditions.Add(StageCondition(evolution.FormKey, CompareOperator.EqualTo, stage));
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Flags = new DialogResponseFlags { Flags = goodbye ? DialogResponses.Flag.Goodbye : 0 };
        AddResponses(info, responses);
        if (fragmentScript is not null)
        {
            AttachFragment(info, fragmentScript);
        }

        topic.Responses.Add(info);

        var branch = AddBranch(mod, evolution, topic, branchKey, $"{editorIdPrefix}Branch");
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);
        return branch;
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

    private static ConditionFloat SubjectIsCondition(FormKey objectKey)
    {
        var data = new GetIsIDConditionData();
        data.Object = new FormLinkOrIndex<IReferenceableObjectGetter>(data, objectKey);
        return new ConditionFloat { Data = data, CompareOperator = CompareOperator.EqualTo, ComparisonValue = 1 };
    }

    private static ConditionFloat FactionCondition(FormKey faction)
    {
        var data = new GetInFactionConditionData();
        data.Faction = new FormLinkOrIndex<IFactionGetter>(data, faction);
        return new ConditionFloat { Data = data, CompareOperator = CompareOperator.EqualTo, ComparisonValue = 1 };
    }

    private static ConditionFloat GlobalCondition(FormKey global, CompareOperator op, float value)
    {
        var data = new GetGlobalValueConditionData();
        data.Global = new FormLinkOrIndex<IGlobalGetter>(data, global);
        return new ConditionFloat { Data = data, CompareOperator = op, ComparisonValue = value };
    }

    // GetGlobalValue(GameDaysPassed) < <global>, with the right-hand side a global rather than a literal.
    private static ConditionGlobal GameDaysBeforeGlobalCondition(FormKey global) =>
        GameDaysGlobalCondition(global, CompareOperator.LessThan);

    // GetGlobalValue(GameDaysPassed) compared with another global.
    private static ConditionGlobal GameDaysGlobalCondition(FormKey global, CompareOperator op)
    {
        var data = new GetGlobalValueConditionData();
        data.Global = new FormLinkOrIndex<IGlobalGetter>(data, GameForms.GameDaysPassed);
        return new ConditionGlobal
        {
            Data = data,
            CompareOperator = op,
            ComparisonValue = new FormLink<IGlobalGetter>(global),
        };
    }

    private static ConditionFloat StageCondition(FormKey quest, CompareOperator op, float value)
    {
        var data = new GetStageConditionData();
        data.Quest = new FormLinkOrIndex<IQuestGetter>(data, quest);
        return new ConditionFloat { Data = data, CompareOperator = op, ComparisonValue = value };
    }

    // Runs on the player explicitly: in dialogue the default subject is the speaking NPC.
    private static ConditionFloat PlayerWearsKeywordCondition(FormKey keyword, CompareOperator op, float value)
    {
        var data = new WornHasKeywordConditionData
        {
            RunOnType = Condition.RunOnType.Reference,
            Reference = new FormLink<ISkyrimMajorRecordGetter>(GameForms.PlayerRef),
        };
        data.Keyword = new FormLinkOrIndex<IKeywordGetter>(data, keyword);
        return new ConditionFloat { Data = data, CompareOperator = op, ComparisonValue = value };
    }

    private static ConditionFloat SimpleCondition(ConditionData data, CompareOperator op, float value)
    {
        return new ConditionFloat { Data = data, CompareOperator = op, ComparisonValue = value };
    }
}
