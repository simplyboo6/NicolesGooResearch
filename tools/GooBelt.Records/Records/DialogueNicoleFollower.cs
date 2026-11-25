using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using static GooBelt.Records.Conditions;

namespace GooBelt.Records;

// Nicole's own follower dialogue and barks (docs/spec/quests/the-pure-goo-suit.md "Follower"). Her voice type is not in vanilla's
// VoicesFollowerNeutral list, so none of vanilla's follower INFOs apply to her. This quest copies the ones she needs (conditions and
// fragments from Skyrim.esm, read 2026-11-20) with her own lines, so no vanilla topic is overridden. Every INFO has GetIsID Nicole,
// which is also what makes VoiceManifest voice it. Her voice type deliberately lacks AllowDefaultDialog: with it she would be eligible
// for about 600 generic no-condition INFOs of other voices, which would play silent.
internal static partial class Dialogue
{
    private const string FollowerFollowScript = "TIF_GooBelt_NicoleFollowerFollow";
    private const string FollowerWaitScript = "TIF_GooBelt_NicoleFollowerWait";
    private const string FollowerTradeScript = "TIF_GooBelt_NicoleFollowerTrade";
    private const string FollowerFavorScript = "TIF_GooBelt_NicoleFollowerFavor";
    private const string FollowerEndFavorScript = "TIF_GooBelt_NicoleFollowerEndFavor";
    private const string FollowerRecruitScript = "TIF_GooBelt_NicoleFollowerRecruit";
    private const string FollowerFragmentProperty = "pDialogueFollower";

    // The quests' completion stage: both Goo Protection and The Pure Goo Suit end at stage 100.
    private const float QuestCompleteStage = 100;

    // The chance, in percent, that a detection bark is valid.
    private const float BarkChancePercent = 35;

    // One spoken INFO: its FormID, EditorID and text.
    // Extra is a condition of this line alone, on top of its group's (the forge line is only valid in her house).
    private sealed record Bark(FormKey Info, string EditorId, string Text, ConditionFloat? Extra = null);

    private static void BuildNicoleFollower(SkyrimMod mod, Quest main, Quest suit, Npc nicole)
    {
        var quest = BuildHelpers.NewQuest(
            mod, FormIds.NicoleFollowerQuest, "GooBelt_NicoleFollower",
            type: Quest.TypeEnum.None, flags: Quest.Flag.StartGameEnabled, priority: 60);
        quest.Filter = "GooBelt\\";

        var follow = BuildFollowerMenuTopic(
            mod, quest, nicole, FormIds.NicoleFollowFollowTopic, FormIds.NicoleFollowFollowBranch, FormIds.NicoleFollowFollowInfo,
            "GooBelt_NicoleFollowFollow", "Follow me.", priority: 95, FollowerFollowScript, "Right behind you.",
            FollowerCondition(1), PotentialHirelingCondition(0), WaitingCondition(1));
        var wait = BuildFollowerMenuTopic(
            mod, quest, nicole, FormIds.NicoleFollowWaitTopic, FormIds.NicoleFollowWaitBranch, FormIds.NicoleFollowWaitInfo,
            "GooBelt_NicoleFollowWait", "Wait here.", priority: 95, FollowerWaitScript,
            "I'll be here. Try not to get yourself sealed into anything.",
            FollowerCondition(1), PotentialHirelingCondition(0), WaitingCondition(0));
        var trade = BuildFollowerMenuTopic(
            mod, quest, nicole, FormIds.NicoleFollowTradeTopic, FormIds.NicoleFollowTradeBranch, FormIds.NicoleFollowTradeInfo,
            "GooBelt_NicoleFollowTrade", "I need to trade some things with you.", priority: 25, FollowerTradeScript,
            "What do you need me to carry? Mind the soul gems.",
            FollowerCondition(1), PotentialHirelingCondition(0));
        var favor = BuildFollowerMenuTopic(
            mod, quest, nicole, FormIds.NicoleFollowFavorTopic, FormIds.NicoleFollowFavorBranch, FormIds.NicoleFollowFavorInfo,
            "GooBelt_NicoleFollowFavor", "I need you to do something.", priority: 75, FollowerFavorScript, "Of course. What is it?",
            FollowerCondition(1));
        var blocking = BuildFavorBlockingBranch(mod, quest, nicole);
        var recruit = BuildRecruitTopic(mod, quest, nicole);
        var gagged = BuildGaggedBranch(mod, quest, nicole);

        CreateView(mod, quest, FormIds.NicoleFollowerView, "GooBelt_NicoleFollowerView", follow, wait, trade, favor, blocking, recruit, gagged);

        BuildFavorModeBarks(mod, quest, nicole);
        BuildFollowerGreetings(mod, quest, nicole);
        BuildStagedGreetings(mod, quest, nicole, main, suit);
        BuildDetectionBarks(mod, quest, nicole);
    }

    // A player topic with one INFO: Nicole first, then vanilla's conditions. Like vanilla's, it ends the conversation except for trade,
    // which keeps it open behind the inventory.
    private static DialogBranch BuildFollowerMenuTopic(
        SkyrimMod mod,
        Quest quest,
        Npc nicole,
        FormKey topicKey,
        FormKey branchKey,
        FormKey infoKey,
        string editorId,
        string prompt,
        float priority,
        string fragmentScript,
        string line,
        params ConditionFloat[] conditions)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(topicKey);
        topic.EditorID = $"{editorId}Topic";
        topic.Version2 = 3;
        topic.Name = prompt;
        topic.Priority = priority;
        topic.Quest = new FormLinkNullable<IQuestGetter>(quest.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        var branch = AddBranch(mod, quest, topic, branchKey, $"{editorId}Branch");
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var info = NewInfo(mod, topic, infoKey, $"{editorId}Info");
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Conditions.AddRange(conditions);
        info.Flags = new DialogResponseFlags { Flags = fragmentScript is FollowerTradeScript ? 0 : DialogResponses.Flag.Goodbye };
        AddResponses(info, line);
        AttachFragment(info, fragmentScript, FollowerFragmentProperties(fragmentScript));
        topic.Responses.Add(info);
        return branch;
    }

    // Only the follow and wait fragments need vanilla's DialogueFollower quest.
    private static ScriptProperty[] FollowerFragmentProperties(string fragmentScript) =>
        fragmentScript is FollowerFollowScript or FollowerWaitScript or FollowerRecruitScript
            ? [BuildHelpers.ObjectProperty(FollowerFragmentProperty, GameForms.DialogueFollowerQuest)]
            : [];

    // Vanilla's DialogueFollowerDoingFavorBlockingTopic: a blocking branch with no prompt, so once she is in favor mode her line plays
    // when the player opens dialogue, with the two choices linked from it.
    private static DialogBranch BuildFavorBlockingBranch(SkyrimMod mod, Quest quest, Npc nicole)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.NicoleFollowFavorBlockingTopic);
        topic.EditorID = "GooBelt_NicoleFollowFavorBlockingTopic";
        topic.Version2 = 3;
        topic.Quest = new FormLinkNullable<IQuestGetter>(quest.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        var branch = AddBranch(mod, quest, topic, FormIds.NicoleFollowFavorBlockingBranch, "GooBelt_NicoleFollowFavorBlockingBranch");
        // Blocking, and not top-level, as in vanilla's DialogueFollowerDoingFavorBlocking branch.
        branch.Flags = DialogBranch.Flag.Blocking;
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var info = NewInfo(mod, topic, FormIds.NicoleFollowFavorBlockingInfo, "GooBelt_NicoleFollowFavorBlockingInfo");
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        // DD's gag quest is priority 0, so this priority-60 quest's blocking branch must not let a gagged Nicole speak.
        info.Conditions.Add(NoGagOnSubjectCondition());
        info.Conditions.Add(FollowerCondition(1));
        info.Conditions.Add(SimpleCondition(new IsInFavorStateConditionData(), CompareOperator.EqualTo, 1));
        // This quest outranks the quest-progress quests (50), so step aside at their Blocking stages.
        info.Conditions.AddRange(QuestProgressStageExclusions());
        info.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(info, "Did you still need something?");
        topic.Responses.Add(info);

        var yes = NewChoiceTopic(
            mod, quest, branch, FormIds.NicoleFollowFavorContinueTopic, "GooBelt_NicoleFollowFavorContinueTopic", "Yes. Let me show you.");
        var no = NewChoiceTopic(
            mod, quest, branch, FormIds.NicoleFollowFavorEndTopic, "GooBelt_NicoleFollowFavorEndTopic", "No. Never mind.");
        info.LinkTo.Add(new FormLink<IDialogTopicGetter>(yes.FormKey));
        info.LinkTo.Add(new FormLink<IDialogTopicGetter>(no.FormKey));

        var yesInfo = NewNicoleInfo(mod, yes, FormIds.NicoleFollowFavorContinueInfo, "GooBelt_NicoleFollowFavorContinueInfo", nicole, goodbye: true, "Show me.");
        yesInfo.Conditions.Add(FollowerCondition(1));
        yes.Responses.Add(yesInfo);

        var noInfo = NewNicoleInfo(mod, no, FormIds.NicoleFollowFavorEndInfo, "GooBelt_NicoleFollowFavorEndInfo", nicole, goodbye: true, "All right.");
        noInfo.Conditions.Add(FollowerCondition(1));
        AttachFragment(noInfo, FollowerEndFavorScript);
        no.Responses.Add(noInfo);
        return branch;
    }

    // While Nicole wears a gag, talking to her plays a muffled greeting in place of her normal menu (docs/spec/quests/the-pure-goo-suit.md
    // "Gagged"). A Blocking branch's starting topic plays on any activation whose INFO conditions pass, so its INFO carries the gag gate; the
    // choices are linked topics in the same branch, each with the gag gate plus the conditions and fragment of the follower topic it mirrors.
    // Her force-greet topics (post-wedding, Elope) start their own topics and are not blocked by this branch (reasoned, unverified).
    private static DialogBranch BuildGaggedBranch(SkyrimMod mod, Quest quest, Npc nicole)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.NicoleGaggedTalkTopic);
        topic.EditorID = "GooBelt_NicoleGaggedTalkTopic";
        topic.Version2 = 3;
        topic.Quest = new FormLinkNullable<IQuestGetter>(quest.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        var branch = AddBranch(mod, quest, topic, FormIds.NicoleGaggedTalkBranch, "GooBelt_NicoleGaggedTalkBranch");
        branch.Flags = DialogBranch.Flag.Blocking;
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var greeting = NewInfo(mod, topic, FormIds.NicoleGaggedTalkInfo, "GooBelt_NicoleGaggedTalkInfo");
        greeting.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        greeting.Conditions.Add(GagOnSubjectCondition(1));
        // This quest outranks the quest-progress quests (50), so step aside at their Blocking stages.
        greeting.Conditions.AddRange(QuestProgressStageExclusions());
        greeting.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(greeting, "Mmmph! Mmh-mmph.");
        topic.Responses.Add(greeting);

        var follow = AddGaggedChoice(
            mod, quest, branch, nicole, FormIds.NicoleGaggedFollowTopic, FormIds.NicoleGaggedFollowInfo, "GooBelt_NicoleGaggedFollow",
            "Follow me.", "Mmh-hmm.", FollowerFollowScript, [FollowerCondition(1), PotentialHirelingCondition(0), WaitingCondition(1)]);
        var recruit = AddGaggedChoice(
            mod, quest, branch, nicole, FormIds.NicoleGaggedRecruitTopic, FormIds.NicoleGaggedRecruitInfo, "GooBelt_NicoleGaggedRecruit",
            "Follow me. I need your help.", "Mmh-hmm.", FollowerRecruitScript, RecruitConditions(followerCount: 0));
        var wait = AddGaggedChoice(
            mod, quest, branch, nicole, FormIds.NicoleGaggedWaitTopic, FormIds.NicoleGaggedWaitInfo, "GooBelt_NicoleGaggedWait",
            "Wait here.", "Mmph.", FollowerWaitScript, [FollowerCondition(1), PotentialHirelingCondition(0), WaitingCondition(0)]);
        var trade = AddGaggedChoice(
            mod, quest, branch, nicole, FormIds.NicoleGaggedTradeTopic, FormIds.NicoleGaggedTradeInfo, "GooBelt_NicoleGaggedTrade",
            "I need to trade some things with you.", "Mmmh?", FollowerTradeScript, [FollowerCondition(1), PotentialHirelingCondition(0)]);
        var never = AddGaggedChoice(
            mod, quest, branch, nicole, FormIds.NicoleGaggedNeverMindTopic, FormIds.NicoleGaggedNeverMindInfo, "GooBelt_NicoleGaggedNeverMind",
            "Never mind.", "Mmph.", fragmentScript: null, []);
        foreach (var choice in new[] { follow, recruit, wait, trade, never })
        {
            greeting.LinkTo.Add(new FormLink<IDialogTopicGetter>(choice.FormKey));
        }

        return branch;
    }

    // One linked choice of the gagged branch. The conditions are those of the mirrored follower topic, so the choice shows exactly when the
    // normal one would; the gag gate comes last. Like the mirrored topic it ends the conversation, except for trade.
    private static DialogTopic AddGaggedChoice(
        SkyrimMod mod,
        Quest quest,
        DialogBranch branch,
        Npc nicole,
        FormKey topicKey,
        FormKey infoKey,
        string editorId,
        string prompt,
        string line,
        string? fragmentScript,
        ConditionFloat[] mirrored)
    {
        var topic = NewChoiceTopic(mod, quest, branch, topicKey, $"{editorId}Topic", prompt);
        var info = NewNicoleInfo(mod, topic, infoKey, $"{editorId}Info", nicole, goodbye: fragmentScript is not FollowerTradeScript, line);
        info.Conditions.AddRange(mirrored);
        info.Conditions.Add(GagOnSubjectCondition(1));
        if (fragmentScript is not null)
        {
            AttachFragment(info, fragmentScript, FollowerFragmentProperties(fragmentScript));
        }

        topic.Responses.Add(info);
        return topic;
    }

    // Vanilla's "Follow me. I need your help." (DialogueFavorGenericFollowBranchTopic 0B0EE6) with INFOs 0B0EE9 and 05C829. The
    // relationship-rank condition is kept: the quest's script raises her rank to 1 when The Pure Goo Suit completes
    // (GooBelt_PureGooSuitQuestScript.psc:440), so the topic shows only from then on.
    private static DialogBranch BuildRecruitTopic(SkyrimMod mod, Quest quest, Npc nicole)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.NicoleFollowRecruitTopic);
        topic.EditorID = "GooBelt_NicoleFollowRecruitTopic";
        topic.Version2 = 3;
        topic.Name = "Follow me. I need your help.";
        topic.Priority = 18;
        topic.Quest = new FormLinkNullable<IQuestGetter>(quest.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        var branch = AddBranch(mod, quest, topic, FormIds.NicoleFollowRecruitBranch, "GooBelt_NicoleFollowRecruitBranch");
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var recruit = NewInfo(mod, topic, FormIds.NicoleFollowRecruitInfo, "GooBelt_NicoleFollowRecruitInfo");
        AddRecruitConditions(recruit, nicole, followerCount: 0);
        recruit.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(recruit, "I was hoping you'd ask. Lead the way.");
        AttachFragment(recruit, FollowerRecruitScript, FollowerFragmentProperties(FollowerRecruitScript));
        topic.Responses.Add(recruit);

        var busy = NewInfo(mod, topic, FormIds.NicoleFollowRecruitBusyInfo, "GooBelt_NicoleFollowRecruitBusyInfo");
        AddRecruitConditions(busy, nicole, followerCount: 1);
        busy.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(busy, "You already have someone with you. Come and find me when you're on your own.");
        topic.Responses.Add(busy);
        return branch;
    }

    private static void AddRecruitConditions(DialogResponses info, Npc nicole, float followerCount)
    {
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Conditions.AddRange(RecruitConditions(followerCount));
    }

    // The recruit topic's conditions after Nicole herself, shared with the gagged recruit choice.
    private static ConditionFloat[] RecruitConditions(float followerCount) =>
    [
        PotentialHirelingCondition(0),
        GlobalCondition(GameForms.PlayerFollowerCount, CompareOperator.EqualTo, followerCount),
        FollowerCondition(0),
        InFactionCondition(GameForms.PotentialFollowerFaction),
        // No target NPC: GetRelationshipRank compares her with the player.
        SimpleCondition(new GetRelationshipRankConditionData(), CompareOperator.GreaterThanOrEqualTo, 1),
    ];

    // The favor-mode answers (vanilla's Favors-category topics, one INFO each).
    private static void BuildFavorModeBarks(SkyrimMod mod, Quest quest, Npc nicole)
    {
        (FormKey Topic, string EditorId, DialogTopic.SubtypeEnum Subtype, string Name, Bark Bark, ConditionFloat[] Extra)[] topics =
        [
            (FormIds.NicoleFollowShowTopic, "Show", DialogTopic.SubtypeEnum.Show, "SHOW",
                new(FormIds.NicoleFollowShowInfo, "GooBelt_NicoleFollowShowInfo", "What do you need?"), []),
            (FormIds.NicoleFollowAgreeTopic, "Agree", DialogTopic.SubtypeEnum.Agree, "AGRE",
                new(FormIds.NicoleFollowAgreeInfo, "GooBelt_NicoleFollowAgreeInfo", "Consider it done."), []),
            (FormIds.NicoleFollowRefuseTopic, "Refuse", DialogTopic.SubtypeEnum.Refuse, "REFU",
                new(FormIds.NicoleFollowRefuseInfo, "GooBelt_NicoleFollowRefuseInfo", "No. Not that."), []),
            // Vanilla's FEXT INFO 026F64 is also suppressed at the Shrine of Boethiah.
            (FormIds.NicoleFollowExitFavorTopic, "ExitFavor", DialogTopic.SubtypeEnum.ExitFavorState, "FEXT",
                new(FormIds.NicoleFollowExitFavorInfo, "GooBelt_NicoleFollowExitFavorInfo", "Anything else?"),
                [SimpleCondition(InCurrentLocation(GameForms.ShrineOfBoethiahLocation), CompareOperator.EqualTo, 0)]),
            (FormIds.NicoleFollowMoralRefusalTopic, "MoralRefusal", DialogTopic.SubtypeEnum.MoralRefusal, "MREF",
                new(FormIds.NicoleFollowMoralRefusalInfo, "GooBelt_NicoleFollowMoralRefusalInfo", "Absolutely not."), []),
        ];
        foreach (var (topicKey, name, subtype, subtypeName, bark, extra) in topics)
        {
            var topic = NewSubtypeTopic(mod, quest, topicKey, $"GooBelt_NicoleFollow{name}Topic", DialogTopic.CategoryEnum.Favors, subtype, subtypeName);
            AddBarks(mod, topic, nicole, [bark], extra);
        }
    }

    // Vanilla's follower greeting (DialogueFollowerHellos 0284F6) and goodbye (026B30). Waiting is the WaitingForPlayer actor value.
    private static void BuildFollowerGreetings(SkyrimMod mod, Quest quest, Npc nicole)
    {
        var hello = NewSubtypeTopic(
            mod, quest, FormIds.NicoleFollowerHelloTopic, "GooBelt_NicoleFollowerHelloTopic",
            DialogTopic.CategoryEnum.Misc, DialogTopic.SubtypeEnum.RechargeExit, "HELO");
        AddBarks(
            mod, hello, nicole,
            [
                new(FormIds.NicoleFollowerHelloWaiting1Info, "GooBelt_NicoleFollowerHelloWaiting1Info", "Are we heading out?"),
                new(FormIds.NicoleFollowerHelloWaiting2Info, "GooBelt_NicoleFollowerHelloWaiting2Info", "Ready when you are."),
            ],
            FollowerCondition(1), WaitingCondition(1), CurrentHirelingCondition(0));
        AddBarks(
            mod, hello, nicole,
            [
                new(FormIds.NicoleFollowerHelloFollowing1Info, "GooBelt_NicoleFollowerHelloFollowing1Info", "I'm right here."),
                new(FormIds.NicoleFollowerHelloFollowing2Info, "GooBelt_NicoleFollowerHelloFollowing2Info", "Still with you."),
                new(FormIds.NicoleFollowerHelloFollowing3Info, "GooBelt_NicoleFollowerHelloFollowing3Info", "Something on your mind?"),
            ],
            FollowerCondition(1), WaitingCondition(0), CurrentHirelingCondition(0));

        var goodbye = NewSubtypeTopic(
            mod, quest, FormIds.NicoleFollowerGoodbyeTopic, "GooBelt_NicoleFollowerGoodbyeTopic",
            DialogTopic.CategoryEnum.Misc, DialogTopic.SubtypeEnum.Recharge, "GBYE");
        AddBarks(
            mod, goodbye, nicole,
            [new(FormIds.NicoleFollowerGoodbyeWaitingInfo, "GooBelt_NicoleFollowerGoodbyeWaitingInfo", "I'll stay put, then.")],
            WaitingCondition(1), FollowerCondition(1));
        AddBarks(
            mod, goodbye, nicole,
            [
                new(FormIds.NicoleFollowerGoodbyeFollowing1Info, "GooBelt_NicoleFollowerGoodbyeFollowing1Info", "Lead on."),
                new(FormIds.NicoleFollowerGoodbyeFollowing2Info, "GooBelt_NicoleFollowerGoodbyeFollowing2Info", "After you."),
            ],
            WaitingCondition(0), FollowerCondition(1));
    }

    // Her greeting and goodbye when she is not following, by story stage: A until Goo Protection completes, B until The Pure Goo Suit
    // completes, C after. The quests' completion is stage 100 (Quests.cs, PureGooSuit.cs), tested with GetStage as elsewhere.
    private static void BuildStagedGreetings(SkyrimMod mod, Quest quest, Npc nicole, Quest main, Quest suit)
    {
        var houseCell = ManualSource.AllCells(mod).SingleOrDefault(cell => cell.EditorID == ManualIds.HouseInteriorEditorId)
            ?? throw new InvalidDataException($"Manual source is missing the {ManualIds.HouseInteriorEditorId} interior cell.");

        ConditionFloat[] stageA = [FollowerCondition(0), StageCondition(main.FormKey, CompareOperator.LessThan, QuestCompleteStage)];
        ConditionFloat[] stageB =
        [
            FollowerCondition(0),
            StageCondition(main.FormKey, CompareOperator.GreaterThanOrEqualTo, QuestCompleteStage),
            StageCondition(suit.FormKey, CompareOperator.LessThan, QuestCompleteStage),
        ];
        ConditionFloat[] stageC = [FollowerCondition(0), StageCondition(suit.FormKey, CompareOperator.GreaterThanOrEqualTo, QuestCompleteStage)];

        var hello = NewSubtypeTopic(
            mod, quest, FormIds.NicoleHelloTopic, "GooBelt_NicoleHelloTopic",
            DialogTopic.CategoryEnum.Misc, DialogTopic.SubtypeEnum.RechargeExit, "HELO");
        AddBarks(
            mod, hello, nicole,
            [
                new(FormIds.NicoleHelloStageA1Info, "GooBelt_NicoleHelloStageA1Info", "What now?"),
                new(FormIds.NicoleHelloStageA2Info, "GooBelt_NicoleHelloStageA2Info", "If you're here about the belt, make it quick."),
            ],
            stageA);
        AddBarks(
            mod, hello, nicole,
            [
                new(FormIds.NicoleHelloStageB1Info, "GooBelt_NicoleHelloStageB1Info", "Back again? Good. I have notes to compare."),
                // The forge is in her house: GetInCell on the manual interior cell, as the line would make no sense outside.
                new(FormIds.NicoleHelloStageB2Info, "GooBelt_NicoleHelloStageB2Info", "Mind the forge. It's still hot.", InCellCondition(houseCell.FormKey)),
            ],
            stageB);
        AddBarks(
            mod, hello, nicole,
            [
                new(FormIds.NicoleHelloStageC1Info, "GooBelt_NicoleHelloStageC1Info", "There you are. I was starting to wonder."),
                new(FormIds.NicoleHelloStageC2Info, "GooBelt_NicoleHelloStageC2Info", "Come in. I've missed having someone to talk to."),
            ],
            stageC);

        var goodbye = NewSubtypeTopic(
            mod, quest, FormIds.NicoleGoodbyeTopic, "GooBelt_NicoleGoodbyeTopic",
            DialogTopic.CategoryEnum.Misc, DialogTopic.SubtypeEnum.Recharge, "GBYE");
        AddBarks(mod, goodbye, nicole, [new(FormIds.NicoleGoodbyeStageAInfo, "GooBelt_NicoleGoodbyeStageAInfo", "Close the door on your way out.")], stageA);
        AddBarks(mod, goodbye, nicole, [new(FormIds.NicoleGoodbyeStageBInfo, "GooBelt_NicoleGoodbyeStageBInfo", "Try not to break anything I made.")], stageB);
        AddBarks(mod, goodbye, nicole, [new(FormIds.NicoleGoodbyeStageCInfo, "GooBelt_NicoleGoodbyeStageCInfo", "Be careful out there.")], stageC);
    }

    // The detection subtypes: normal to combat, combat to normal, alert to normal and lost to normal.
    private static void BuildDetectionBarks(SkyrimMod mod, Quest quest, Npc nicole)
    {
        var combatStart = NewSubtypeTopic(
            mod, quest, FormIds.NicoleCombatStartTopic, "GooBelt_NicoleCombatStartTopic",
            DialogTopic.CategoryEnum.Detection, DialogTopic.SubtypeEnum.VoicePowerEndShort, "NOTC");
        AddBarks(
            mod, combatStart, nicole,
            [
                new(FormIds.NicoleCombatStart1Info, "GooBelt_NicoleCombatStart1Info", "Stay close. Don't let them touch the goo."),
                new(FormIds.NicoleCombatStart2Info, "GooBelt_NicoleCombatStart2Info", "Here they come!"),
                new(FormIds.NicoleCombatStart3Info, "GooBelt_NicoleCombatStart3Info", "You picked the wrong researcher."),
            ],
            FollowerCondition(1), BarkChanceCondition());

        var combatEnd = NewSubtypeTopic(
            mod, quest, FormIds.NicoleCombatEndTopic, "GooBelt_NicoleCombatEndTopic",
            DialogTopic.CategoryEnum.Detection, DialogTopic.SubtypeEnum.AlertIdle, "COTN");
        AddBarks(
            mod, combatEnd, nicole,
            [
                new(FormIds.NicoleCombatEnd1Info, "GooBelt_NicoleCombatEnd1Info", "Is everyone in one piece?"),
                new(FormIds.NicoleCombatEnd2Info, "GooBelt_NicoleCombatEnd2Info", "That's done. Let me catch my breath."),
            ],
            FollowerCondition(1), BarkChanceCondition());

        var alertEnd = NewSubtypeTopic(
            mod, quest, FormIds.NicoleAlertEndTopic, "GooBelt_NicoleAlertEndTopic",
            DialogTopic.CategoryEnum.Detection, DialogTopic.SubtypeEnum.VoicePowerEndLong, "ALTN");
        AddBarks(mod, alertEnd, nicole, [new(FormIds.NicoleAlertEndInfo, "GooBelt_NicoleAlertEndInfo", "Must have been nothing.")], FollowerCondition(1), BarkChanceCondition());

        var lostTarget = NewSubtypeTopic(
            mod, quest, FormIds.NicoleLostTargetTopic, "GooBelt_NicoleLostTargetTopic",
            DialogTopic.CategoryEnum.Detection, DialogTopic.SubtypeEnum.NormalToAlert, "LOTN");
        AddBarks(mod, lostTarget, nicole, [new(FormIds.NicoleLostTargetInfo, "GooBelt_NicoleLostTargetInfo", "Gone. Or hiding. Neither is comforting.")], FollowerCondition(1), BarkChanceCondition());
    }

    // A topic with no prompt and no branch, picked by the engine from its category and subtype (copied from the vanilla topic).
    private static DialogTopic NewSubtypeTopic(
        SkyrimMod mod,
        Quest quest,
        FormKey key,
        string editorId,
        DialogTopic.CategoryEnum category,
        DialogTopic.SubtypeEnum subtype,
        string subtypeName)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(key);
        topic.EditorID = editorId;
        topic.Version2 = 3;
        topic.Quest = new FormLinkNullable<IQuestGetter>(quest.FormKey);
        topic.Priority = 50;
        topic.Category = category;
        topic.Subtype = subtype;
        topic.SubtypeName = subtypeName;
        return topic;
    }

    // One group of alternatives. Each INFO needs Nicole and no gag on her (she cannot speak through one), then the group's conditions. With
    // several INFOs they are one random group, closed by the last INFO (vanilla's convention); a lone INFO has no flags.
    private static void AddBarks(SkyrimMod mod, DialogTopic topic, Npc nicole, IReadOnlyList<Bark> barks, params ConditionFloat[] conditions)
    {
        for (var index = 0; index < barks.Count; index++)
        {
            var info = NewInfo(mod, topic, barks[index].Info, barks[index].EditorId);
            info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
            info.Conditions.Add(NoGagOnSubjectCondition());
            info.Conditions.AddRange(conditions.Select(condition => condition.DeepCopy()));
            if (barks[index].Extra is { } extra)
            {
                info.Conditions.Add(extra.DeepCopy());
            }

            var flags = default(DialogResponses.Flag);
            if (barks.Count > 1)
            {
                flags |= DialogResponses.Flag.Random;
            }

            if (barks.Count > 1 && index == barks.Count - 1)
            {
                flags |= DialogResponses.Flag.RandomEnd;
            }

            info.Flags = new DialogResponseFlags { Flags = flags };
            AddResponses(info, barks[index].Text);
            topic.Responses.Add(info);
        }
    }

    // On the subject (her own gag), not the player: the existing PlayerWearsKeywordCondition targets the player.
    private static ConditionFloat NoGagOnSubjectCondition() => GagOnSubjectCondition(0);

    // 1 while she wears a gag, 0 while she does not.
    private static ConditionFloat GagOnSubjectCondition(float value)
    {
        var data = new WornHasKeywordConditionData();
        data.Keyword = new FormLinkOrIndex<IKeywordGetter>(data, GameForms.ZadDeviousGag);
        return SimpleCondition(data, CompareOperator.EqualTo, value);
    }

    // Vanilla's rate limit on its detection barks (GetRandomPercent <= 35 on most NOTC and COTN INFOs), so she does not comment on every
    // fight and every lost target. Docs: docs/spec/quests/the-pure-goo-suit.md "Follower".
    private static ConditionFloat BarkChanceCondition() =>
        SimpleCondition(new GetRandomPercentConditionData(), CompareOperator.LessThanOrEqualTo, BarkChancePercent);

    private static ConditionFloat InCellCondition(FormKey cell)
    {
        var data = new GetInCellConditionData();
        data.Cell = new FormLinkOrIndex<ICellGetter>(data, cell);
        return SimpleCondition(data, CompareOperator.EqualTo, 1);
    }

    private static ConditionFloat FollowerCondition(float value) => InFactionCondition(GameForms.CurrentFollowerFaction, value);

    private static ConditionFloat PotentialHirelingCondition(float value) => InFactionCondition(GameForms.PotentialHireling, value);

    private static ConditionFloat CurrentHirelingCondition(float value) => InFactionCondition(GameForms.CurrentHireling, value);

    // The follower state vanilla keeps in the WaitingForPlayer actor value: 1 while she was told to wait, 0 while she follows.
    private static ConditionFloat WaitingCondition(float value) =>
        SimpleCondition(new GetActorValueConditionData { ActorValue = ActorValue.WaitingForPlayer }, CompareOperator.EqualTo, value);
}
