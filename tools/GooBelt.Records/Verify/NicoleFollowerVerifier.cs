using System.Globalization;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's own follower dialogue and barks (docs/spec/quests/the-pure-goo-suit.md "Follower"): the GooBelt_NicoleFollower quest, her
// player topics, her favor, greeting and detection topics. Expectations are written out independently of the builder (literal FormIDs,
// literal text, literal conditions described as text). The vanilla subtypes and conditions were read from Skyrim.esm on 2026-11-20.
internal static class NicoleFollowerVerifier
{
    private const int MaxLineLength = 150;
    private static readonly ModKey Skyrim = ModKey.FromNameAndExtension("Skyrim.esm");
    private static readonly ModKey DeviousAssets = ModKey.FromNameAndExtension("Devious Devices - Assets.esm");
    private static readonly ModKey GooBelt = ModKey.FromNameAndExtension("GooBelt.esp");

    // Conditions as text: "<function> <argument> <operator> <value>", all run on the subject.
    private const string IsNicole = "GetIsID Nicole == 1";
    private const string NoGag = "WornHasKeyword Devious Devices - Assets.esm:007EB8 == 0";
    private const string Gagged = "WornHasKeyword Devious Devices - Assets.esm:007EB8 == 1";
    private const string Follower = "GetInFaction Skyrim.esm:05C84E";
    private const string PotentialHireling = "GetInFaction Skyrim.esm:0BCC9A";
    private const string CurrentHireling = "GetInFaction Skyrim.esm:0BD738";
    private const string Waiting = "GetActorValue WaitingForPlayer";
    private const string FollowerCount = "GetGlobalValue Skyrim.esm:0BCC98";
    private const string GooProtectionStage = "GetStage GooBelt.esp:000812";
    private const string SuitStage = "GetStage GooBelt.esp:000948";
    // Her seven Blocking quest-progress stages (GooDone, Pure Goo Belt 35/45/60, Evolution 20/50, Suit test): the favor and gagged-talk starting
    // INFOs step aside at each, because the follower quest (60) outranks those quests (50).
    private static readonly string[] QuestProgressExclusions =
    [
        "GetStage GooBelt.esp:000812 != 65",
        "GetStage GooBelt.esp:000904 != 35",
        "GetStage GooBelt.esp:000904 != 45",
        "GetStage GooBelt.esp:000904 != 60",
        "GetStage GooBelt.esp:00087A != 20",
        "GetStage GooBelt.esp:00087A != 50",
        "GetStage GooBelt.esp:000948 != 50",
    ];
    private const string BarkChance = "GetRandomPercent <= 35";
    private const string InHouse = "GetInCell GooBelt.esp:001AC8 == 1";
    private const string DialogueFollower = "Skyrim.esm:0750BA";

    private const DialogResponses.Flag Goodbye = DialogResponses.Flag.Goodbye;
    private const DialogResponses.Flag Random = DialogResponses.Flag.Random;
    private const DialogResponses.Flag RandomEnd = DialogResponses.Flag.RandomEnd;
    private const DialogResponses.Flag RandomLast = DialogResponses.Flag.Random | DialogResponses.Flag.RandomEnd;

    private sealed record Info(
        uint Id, string EditorId, string Text, DialogResponses.Flag Flags, string[] Conditions, string? Script = null, bool NeedsFollowerQuest = false,
        uint[]? Links = null);

    private sealed record Topic(
        uint Id, string EditorId, string? Prompt, DialogTopic.CategoryEnum Category, DialogTopic.SubtypeEnum Subtype, string SubtypeName,
        float Priority, uint? Branch, Info[] Infos);

    // The barks of one group share their conditions after Nicole and the gag check.
    private static Info Bark(uint id, string editorId, string text, DialogResponses.Flag flags, params string[] conditions) =>
        new(id, $"GooBelt_{editorId}", text, flags, [IsNicole, NoGag, .. conditions]);

    private static readonly string[] StageA = [$"{Follower} == 0", $"{GooProtectionStage} < 100"];
    private static readonly string[] StageB = [$"{Follower} == 0", $"{GooProtectionStage} >= 100", $"{SuitStage} < 100"];
    private static readonly string[] StageC = [$"{Follower} == 0", $"{SuitStage} >= 100"];

    private static readonly Topic[] Topics =
    [
        // The player's menu topics (vanilla's priorities 95, 95, 25, 75 and 18).
        new(0x9A5, "GooBelt_NicoleFollowFollowTopic", "Follow me.", DialogTopic.CategoryEnum.Topic, DialogTopic.SubtypeEnum.Custom, "CUST", 95, 0x9A6,
        [
            new(0x9A7, "GooBelt_NicoleFollowFollowInfo", "Right behind you.", Goodbye,
                [IsNicole, $"{Follower} == 1", $"{PotentialHireling} == 0", $"{Waiting} == 1"], "TIF_GooBelt_NicoleFollowerFollow", true),
        ]),
        new(0x9A8, "GooBelt_NicoleFollowWaitTopic", "Wait here.", DialogTopic.CategoryEnum.Topic, DialogTopic.SubtypeEnum.Custom, "CUST", 95, 0x9A9,
        [
            new(0x9AA, "GooBelt_NicoleFollowWaitInfo", "I'll be here. Try not to get yourself sealed into anything.", Goodbye,
                [IsNicole, $"{Follower} == 1", $"{PotentialHireling} == 0", $"{Waiting} == 0"], "TIF_GooBelt_NicoleFollowerWait", true),
        ]),
        new(0x9AB, "GooBelt_NicoleFollowTradeTopic", "I need to trade some things with you.", DialogTopic.CategoryEnum.Topic,
            DialogTopic.SubtypeEnum.Custom, "CUST", 25, 0x9AC,
        [
            new(0x9AD, "GooBelt_NicoleFollowTradeInfo", "What do you need me to carry? Mind the soul gems.", 0,
                [IsNicole, $"{Follower} == 1", $"{PotentialHireling} == 0"], "TIF_GooBelt_NicoleFollowerTrade"),
        ]),
        new(0x9AE, "GooBelt_NicoleFollowFavorTopic", "I need you to do something.", DialogTopic.CategoryEnum.Topic, DialogTopic.SubtypeEnum.Custom,
            "CUST", 75, 0x9AF,
        [
            new(0x9B0, "GooBelt_NicoleFollowFavorInfo", "Of course. What is it?", Goodbye, [IsNicole, $"{Follower} == 1"],
                "TIF_GooBelt_NicoleFollowerFavor"),
        ]),
        // The blocking branch: no prompt, linked to the two choices below.
        new(0x9B1, "GooBelt_NicoleFollowFavorBlockingTopic", null, DialogTopic.CategoryEnum.Topic, DialogTopic.SubtypeEnum.Custom, "CUST", 50, 0x9B2,
        [
            new(0x9B3, "GooBelt_NicoleFollowFavorBlockingInfo", "Did you still need something?", 0,
                [IsNicole, NoGag, $"{Follower} == 1", "IsInFavorState == 1", .. QuestProgressExclusions], Links: [0x9B4, 0x9B6]),
        ]),
        new(0x9B4, "GooBelt_NicoleFollowFavorContinueTopic", "Yes. Let me show you.", DialogTopic.CategoryEnum.Topic, DialogTopic.SubtypeEnum.Custom,
            "CUST", 50, 0x9B2,
        [
            new(0x9B5, "GooBelt_NicoleFollowFavorContinueInfo", "Show me.", Goodbye, [IsNicole, $"{Follower} == 1"]),
        ]),
        new(0x9B6, "GooBelt_NicoleFollowFavorEndTopic", "No. Never mind.", DialogTopic.CategoryEnum.Topic, DialogTopic.SubtypeEnum.Custom, "CUST", 50, 0x9B2,
        [
            new(0x9B7, "GooBelt_NicoleFollowFavorEndInfo", "All right.", Goodbye, [IsNicole, $"{Follower} == 1"], "TIF_GooBelt_NicoleFollowerEndFavor"),
        ]),
        new(0x9B8, "GooBelt_NicoleFollowRecruitTopic", "Follow me. I need your help.", DialogTopic.CategoryEnum.Topic, DialogTopic.SubtypeEnum.Custom,
            "CUST", 18, 0x9B9,
        [
            new(0x9BA, "GooBelt_NicoleFollowRecruitInfo", "I was hoping you'd ask. Lead the way.", Goodbye,
                [IsNicole, $"{PotentialHireling} == 0", $"{FollowerCount} == 0", $"{Follower} == 0", "GetInFaction Skyrim.esm:05C84D == 1",
                    "GetRelationshipRank >= 1"], "TIF_GooBelt_NicoleFollowerRecruit", true),
            new(0x9BB, "GooBelt_NicoleFollowRecruitBusyInfo", "You already have someone with you. Come and find me when you're on your own.", Goodbye,
                [IsNicole, $"{PotentialHireling} == 0", $"{FollowerCount} == 1", $"{Follower} == 0", "GetInFaction Skyrim.esm:05C84D == 1",
                    "GetRelationshipRank >= 1"]),
        ]),

        // Gagged talk: a Blocking branch whose starting INFO is gated on the gag, linked to five choices that mirror the follower topics (same
        // conditions and fragment, with the gag gate last).
        new(0xAE0, "GooBelt_NicoleGaggedTalkTopic", null, DialogTopic.CategoryEnum.Topic, DialogTopic.SubtypeEnum.Custom, "CUST", 50, 0xAE1,
        [
            new(0xAE2, "GooBelt_NicoleGaggedTalkInfo", "Mmmph! Mmh-mmph.", 0, [IsNicole, Gagged, .. QuestProgressExclusions], Links: [0xAE3, 0xAE5, 0xAE7, 0xAE9, 0xAEB]),
        ]),
        new(0xAE3, "GooBelt_NicoleGaggedFollowTopic", "Follow me.", DialogTopic.CategoryEnum.Topic, DialogTopic.SubtypeEnum.Custom, "CUST", 50, 0xAE1,
        [
            new(0xAE4, "GooBelt_NicoleGaggedFollowInfo", "Mmh-hmm.", Goodbye,
                [IsNicole, $"{Follower} == 1", $"{PotentialHireling} == 0", $"{Waiting} == 1", Gagged], "TIF_GooBelt_NicoleFollowerFollow", true),
        ]),
        new(0xAE5, "GooBelt_NicoleGaggedRecruitTopic", "Follow me. I need your help.", DialogTopic.CategoryEnum.Topic, DialogTopic.SubtypeEnum.Custom,
            "CUST", 50, 0xAE1,
        [
            new(0xAE6, "GooBelt_NicoleGaggedRecruitInfo", "Mmh-hmm.", Goodbye,
                [IsNicole, $"{PotentialHireling} == 0", $"{FollowerCount} == 0", $"{Follower} == 0", "GetInFaction Skyrim.esm:05C84D == 1",
                    "GetRelationshipRank >= 1", Gagged], "TIF_GooBelt_NicoleFollowerRecruit", true),
        ]),
        new(0xAE7, "GooBelt_NicoleGaggedWaitTopic", "Wait here.", DialogTopic.CategoryEnum.Topic, DialogTopic.SubtypeEnum.Custom, "CUST", 50, 0xAE1,
        [
            new(0xAE8, "GooBelt_NicoleGaggedWaitInfo", "Mmph.", Goodbye,
                [IsNicole, $"{Follower} == 1", $"{PotentialHireling} == 0", $"{Waiting} == 0", Gagged], "TIF_GooBelt_NicoleFollowerWait", true),
        ]),
        new(0xAE9, "GooBelt_NicoleGaggedTradeTopic", "I need to trade some things with you.", DialogTopic.CategoryEnum.Topic,
            DialogTopic.SubtypeEnum.Custom, "CUST", 50, 0xAE1,
        [
            new(0xAEA, "GooBelt_NicoleGaggedTradeInfo", "Mmmh?", 0, [IsNicole, $"{Follower} == 1", $"{PotentialHireling} == 0", Gagged],
                "TIF_GooBelt_NicoleFollowerTrade"),
        ]),
        new(0xAEB, "GooBelt_NicoleGaggedNeverMindTopic", "Never mind.", DialogTopic.CategoryEnum.Topic, DialogTopic.SubtypeEnum.Custom, "CUST", 50, 0xAE1,
        [
            new(0xAEC, "GooBelt_NicoleGaggedNeverMindInfo", "Mmph.", Goodbye, [IsNicole, Gagged]),
        ]),

        // Favor mode: vanilla's Favors-category topics SHOW 026ED0, AGRE 026EC9, REFU 026EC3, FEXT 026E81 and MREF 026E7D.
        new(0x9BD, "GooBelt_NicoleFollowShowTopic", null, DialogTopic.CategoryEnum.Favors, DialogTopic.SubtypeEnum.Show, "SHOW", 50, null,
            [Bark(0x9BE, "NicoleFollowShowInfo", "What do you need?", 0)]),
        new(0x9BF, "GooBelt_NicoleFollowAgreeTopic", null, DialogTopic.CategoryEnum.Favors, DialogTopic.SubtypeEnum.Agree, "AGRE", 50, null,
            [Bark(0x9C0, "NicoleFollowAgreeInfo", "Consider it done.", 0)]),
        new(0x9C1, "GooBelt_NicoleFollowRefuseTopic", null, DialogTopic.CategoryEnum.Favors, DialogTopic.SubtypeEnum.Refuse, "REFU", 50, null,
            [Bark(0x9C2, "NicoleFollowRefuseInfo", "No. Not that.", 0)]),
        new(0x9C3, "GooBelt_NicoleFollowExitFavorTopic", null, DialogTopic.CategoryEnum.Favors, DialogTopic.SubtypeEnum.ExitFavorState, "FEXT", 50, null,
            [Bark(0x9C4, "NicoleFollowExitFavorInfo", "Anything else?", 0, "GetInCurrentLoc Skyrim.esm:0F5BA7 == 0")]),
        new(0x9C5, "GooBelt_NicoleFollowMoralRefusalTopic", null, DialogTopic.CategoryEnum.Favors, DialogTopic.SubtypeEnum.MoralRefusal, "MREF", 50, null,
            [Bark(0x9C6, "NicoleFollowMoralRefusalInfo", "Absolutely not.", 0)]),

        // Follower greeting (vanilla's DialogueFollowerHellos 0284F6, HELO) and goodbye (026B30, GBYE).
        new(0x9C7, "GooBelt_NicoleFollowerHelloTopic", null, DialogTopic.CategoryEnum.Misc, DialogTopic.SubtypeEnum.RechargeExit, "HELO", 50, null,
        [
            Bark(0x9C8, "NicoleFollowerHelloWaiting1Info", "Are we heading out?", Random, $"{Follower} == 1", $"{Waiting} == 1", $"{CurrentHireling} == 0"),
            Bark(0x9C9, "NicoleFollowerHelloWaiting2Info", "Ready when you are.", RandomLast, $"{Follower} == 1", $"{Waiting} == 1", $"{CurrentHireling} == 0"),
            Bark(0x9CA, "NicoleFollowerHelloFollowing1Info", "I'm right here.", Random, $"{Follower} == 1", $"{Waiting} == 0", $"{CurrentHireling} == 0"),
            Bark(0x9CB, "NicoleFollowerHelloFollowing2Info", "Still with you.", Random, $"{Follower} == 1", $"{Waiting} == 0", $"{CurrentHireling} == 0"),
            Bark(0x9CC, "NicoleFollowerHelloFollowing3Info", "Something on your mind?", RandomLast, $"{Follower} == 1", $"{Waiting} == 0", $"{CurrentHireling} == 0"),
        ]),
        new(0x9CD, "GooBelt_NicoleFollowerGoodbyeTopic", null, DialogTopic.CategoryEnum.Misc, DialogTopic.SubtypeEnum.Recharge, "GBYE", 50, null,
        [
            Bark(0x9CE, "NicoleFollowerGoodbyeWaitingInfo", "I'll stay put, then.", 0, $"{Waiting} == 1", $"{Follower} == 1"),
            Bark(0x9CF, "NicoleFollowerGoodbyeFollowing1Info", "Lead on.", Random, $"{Waiting} == 0", $"{Follower} == 1"),
            Bark(0x9D0, "NicoleFollowerGoodbyeFollowing2Info", "After you.", RandomLast, $"{Waiting} == 0", $"{Follower} == 1"),
        ]),

        // Greeting and goodbye while she is not a follower, by story stage.
        new(0x9D1, "GooBelt_NicoleHelloTopic", null, DialogTopic.CategoryEnum.Misc, DialogTopic.SubtypeEnum.RechargeExit, "HELO", 50, null,
        [
            Bark(0x9D2, "NicoleHelloStageA1Info", "What now?", Random, StageA),
            Bark(0x9D3, "NicoleHelloStageA2Info", "If you're here about the belt, make it quick.", RandomLast, StageA),
            Bark(0x9D4, "NicoleHelloStageB1Info", "Back again? Good. I have notes to compare.", Random, StageB),
            Bark(0x9D5, "NicoleHelloStageB2Info", "Mind the forge. It's still hot.", RandomLast, [.. StageB, InHouse]),
            Bark(0x9D6, "NicoleHelloStageC1Info", "There you are. I was starting to wonder.", Random, StageC),
            Bark(0x9D7, "NicoleHelloStageC2Info", "Come in. I've missed having someone to talk to.", RandomLast, StageC),
        ]),
        new(0x9D8, "GooBelt_NicoleGoodbyeTopic", null, DialogTopic.CategoryEnum.Misc, DialogTopic.SubtypeEnum.Recharge, "GBYE", 50, null,
        [
            Bark(0x9D9, "NicoleGoodbyeStageAInfo", "Close the door on your way out.", 0, StageA),
            Bark(0x9DA, "NicoleGoodbyeStageBInfo", "Try not to break anything I made.", 0, StageB),
            Bark(0x9DB, "NicoleGoodbyeStageCInfo", "Be careful out there.", 0, StageC),
        ]),

        // Detection barks: NOTC 01C1C6, COTN 01C1C4, ALTN 01C1C5 and LOTN 01C1C2 are the vanilla topics of each subtype.
        new(0x9DC, "GooBelt_NicoleCombatStartTopic", null, DialogTopic.CategoryEnum.Detection, DialogTopic.SubtypeEnum.VoicePowerEndShort, "NOTC", 50, null,
        [
            Bark(0x9DD, "NicoleCombatStart1Info", "Stay close. Don't let them touch the goo.", Random, $"{Follower} == 1", BarkChance),
            Bark(0x9DE, "NicoleCombatStart2Info", "Here they come!", Random, $"{Follower} == 1", BarkChance),
            Bark(0x9DF, "NicoleCombatStart3Info", "You picked the wrong researcher.", RandomLast, $"{Follower} == 1", BarkChance),
        ]),
        new(0x9E0, "GooBelt_NicoleCombatEndTopic", null, DialogTopic.CategoryEnum.Detection, DialogTopic.SubtypeEnum.AlertIdle, "COTN", 50, null,
        [
            Bark(0x9E1, "NicoleCombatEnd1Info", "Is everyone in one piece?", Random, $"{Follower} == 1", BarkChance),
            Bark(0x9E2, "NicoleCombatEnd2Info", "That's done. Let me catch my breath.", RandomLast, $"{Follower} == 1", BarkChance),
        ]),
        new(0x9E3, "GooBelt_NicoleAlertEndTopic", null, DialogTopic.CategoryEnum.Detection, DialogTopic.SubtypeEnum.VoicePowerEndLong, "ALTN", 50, null,
            [Bark(0x9E4, "NicoleAlertEndInfo", "Must have been nothing.", 0, $"{Follower} == 1", BarkChance)]),
        new(0x9E5, "GooBelt_NicoleLostTargetTopic", null, DialogTopic.CategoryEnum.Detection, DialogTopic.SubtypeEnum.NormalToAlert, "LOTN", 50, null,
            [Bark(0x9E6, "NicoleLostTargetInfo", "Gone. Or hiding. Neither is comforting.", 0, $"{Follower} == 1", BarkChance)]),
    ];

    public static void Verify(VerificationContext context, string repoRoot)
    {
        var mod = context.Mod;
        var nicole = mod.Npcs.SingleOrDefault(npc => npc.EditorID == "GooBelt_Nicole")?.FormKey ?? default;
        var quest = mod.Quests.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, 0x9A4));
        context.Check("the follower quest exists at 0009A4 as GooBelt_NicoleFollower", quest?.EditorID == "GooBelt_NicoleFollower");
        if (quest is null)
        {
            return;
        }

        context.Check("the follower quest is start-game-enabled only (not run-once), priority 60, type None",
            quest.Flags == Quest.Flag.StartGameEnabled && quest.Priority == 60 && quest.Type == Quest.TypeEnum.None);
        context.Check("the follower quest has no aliases, script, event or conditions",
            quest.Aliases.Count == 0 && quest.VirtualMachineAdapter is null && quest.Event is null && quest.DialogConditions.Count == 0
            && quest.EventConditions.Count == 0);

        foreach (var expected in Topics)
        {
            VerifyTopic(context, quest, expected, nicole);
        }

        var ownTopics = mod.DialogTopics.Where(topic => topic.Quest.FormKeyNullable == quest.FormKey).ToList();
        context.Check($"the follower quest owns exactly its {Topics.Length} topics", ownTopics.Count == Topics.Length);
        VerifyBranches(context, quest);
        VerifyEveryInfo(context, ownTopics, nicole);
        VerifyScripts(context, repoRoot);

        var voiceType = mod.VoiceTypes.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_NicoleVoice");
        // With AllowDefaultDialog she would be eligible for about 600 generic no-condition INFOs of other voices, which would play silent.
        context.Check("Nicole's voice type does not allow default dialog", voiceType is not null && !voiceType.Flags.HasFlag(VoiceType.Flag.AllowDefaultDialog));
        context.Check("the dismiss topic is still the only vanilla topic overridden, apart from the 67 marriage topics (NicoleMarriageVerifier)",
            mod.DialogTopics.Count(topic => topic.FormKey.ModKey != GooBelt && !NicoleMarriageVerifier.IsMarriageOverride(topic.FormKey)) == 1);
    }

    private static void VerifyTopic(VerificationContext context, Quest quest, Topic expected, FormKey nicole)
    {
        var topic = context.Mod.DialogTopics.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, expected.Id));
        var label = $"follower topic {expected.EditorId}";
        context.Check($"{label} exists at {expected.Id:X6} on the follower quest with its prompt and priority {expected.Priority}",
            topic?.EditorID == expected.EditorId && topic.Quest.FormKeyNullable == quest.FormKey && topic.Priority == expected.Priority
            && (topic.Name?.String ?? string.Empty) == (expected.Prompt ?? string.Empty));
        if (topic is null)
        {
            return;
        }

        context.Check($"{label} has category {expected.Category}, subtype {expected.Subtype} and subtype name {expected.SubtypeName}",
            topic.Category == expected.Category && topic.Subtype == expected.Subtype && topic.SubtypeName.Type == expected.SubtypeName);
        context.Check($"{label} is in branch {expected.Branch:X6}",
            topic.Branch.FormKeyNullable == (expected.Branch is { } branch ? new FormKey(GooBelt, branch) : null));
        context.Check($"{label} holds exactly its {expected.Infos.Length} INFOs, in order",
            topic.Responses.Select(info => info.FormKey).SequenceEqual(expected.Infos.Select(info => new FormKey(GooBelt, info.Id))));
        for (var index = 0; index < Math.Min(expected.Infos.Length, topic.Responses.Count); index++)
        {
            VerifyInfo(context, label, topic.Responses[index], expected.Infos[index], nicole);
        }
    }

    private static void VerifyInfo(VerificationContext context, string topicLabel, IDialogResponsesGetter info, Info expected, FormKey nicole)
    {
        var label = $"{topicLabel} INFO {expected.Id:X6}";
        context.Check($"{label} is {expected.EditorId} and says \"{expected.Text}\" in one response",
            info.EditorID == expected.EditorId && info.Responses.Count == 1 && info.Responses[0].ResponseNumber == 1
            && info.Responses[0].Text.String == expected.Text);
        context.Check($"{label} line is at most {MaxLineLength} characters", expected.Text.Length <= MaxLineLength);
        context.Check($"{label} has the flags {expected.Flags}", (info.Flags?.Flags ?? 0) == expected.Flags);
        var actualConditions = info.Conditions.Select(condition => Describe(condition, nicole)).ToList();
        context.Check($"{label} has exactly the conditions [{string.Join("; ", expected.Conditions)}]",
            actualConditions.SequenceEqual(expected.Conditions));
        context.Check($"{label} links to {(expected.Links is null ? "no topic" : string.Join(", ", expected.Links.Select(link => link.ToString("X6"))))}",
            info.LinkTo.Select(link => link.FormKey).SequenceEqual((expected.Links ?? []).Select(link => new FormKey(GooBelt, link))));

        if (expected.Script is null)
        {
            context.Check($"{label} has no fragment", info.VirtualMachineAdapter is null);
            return;
        }

        var adapter = info.VirtualMachineAdapter as IDialogResponsesAdapterGetter;
        var script = adapter?.Scripts.SingleOrDefault();
        context.Check($"{label} runs {expected.Script} at the end of the line", script?.Name == expected.Script
            && adapter?.ScriptFragments?.FileName == expected.Script && adapter.ScriptFragments.OnEnd?.FragmentName == "Fragment_0"
            && adapter.ScriptFragments.OnBegin is null);
        var property = script?.Properties.OfType<IScriptObjectPropertyGetter>().SingleOrDefault();
        if (expected.NeedsFollowerQuest)
        {
            context.Check($"{label} sets pDialogueFollower to vanilla's DialogueFollower quest {DialogueFollower}",
                script?.Properties.Count == 1 && property?.Name == "pDialogueFollower" && Key(property.Object.FormKey, nicole) == DialogueFollower);
        }
        else
        {
            context.Check($"{label} sets no script properties", script?.Properties.Count == 0);
        }
    }

    // The favor and gagged blocking branches are flagged blocking and not top-level; the menu branches are top-level; the view lists the seven.
    private static void VerifyBranches(VerificationContext context, Quest quest)
    {
        var mod = context.Mod;
        (uint Branch, uint Start, DialogBranch.Flag Flags)[] expected =
        [
            (0x9A6, 0x9A5, DialogBranch.Flag.TopLevel), (0x9A9, 0x9A8, DialogBranch.Flag.TopLevel), (0x9AC, 0x9AB, DialogBranch.Flag.TopLevel),
            (0x9AF, 0x9AE, DialogBranch.Flag.TopLevel), (0x9B2, 0x9B1, DialogBranch.Flag.Blocking), (0x9B9, 0x9B8, DialogBranch.Flag.TopLevel),
            (0xAE1, 0xAE0, DialogBranch.Flag.Blocking),
        ];
        foreach (var (branchId, start, flags) in expected)
        {
            var branch = mod.DialogBranches.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, branchId));
            context.Check($"follower branch {branchId:X6} is on the follower quest, a player branch starting at {start:X6} with flags {flags}",
                branch is not null && branch.Quest.FormKey == quest.FormKey && branch.Category == DialogBranch.CategoryType.Player
                && branch.StartingTopic.FormKeyNullable == new FormKey(GooBelt, start) && branch.Flags == flags);
        }

        context.Check("the follower quest owns exactly those seven branches", mod.DialogBranches.Count(branch => branch.Quest.FormKey == quest.FormKey) == expected.Length);
        var view = mod.DialogViews.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, 0x9BC));
        context.Check("the follower view 0009BC is GooBelt_NicoleFollowerView on the follower quest and lists the seven branches",
            view?.EditorID == "GooBelt_NicoleFollowerView" && view.Quest.FormKey == quest.FormKey
            && view.Branches.Select(branch => branch.FormKey).SequenceEqual(expected.Select(entry => new FormKey(GooBelt, entry.Branch))));
    }

    // Independent of the table: every INFO of the quest is Nicole's, every subtype (bark) INFO and the favor blocking INFO is ungagged, every
    // detection bark is limited to followers and by chance, and only the forge greeting is tied to a cell.
    private static void VerifyEveryInfo(VerificationContext context, IReadOnlyList<DialogTopic> topics, FormKey nicole)
    {
        foreach (var topic in topics)
        {
            var isBarkTopic = topic.Subtype != DialogTopic.SubtypeEnum.Custom;
            foreach (var info in topic.Responses)
            {
                var label = $"{topic.EditorID} INFO {info.EditorID}";
                var first = info.Conditions.FirstOrDefault();
                context.Check($"{label} starts with GetIsID Nicole", first is not null && Describe(first, nicole) == IsNicole);
                var isGagged = info.EditorID?.StartsWith("GooBelt_NicoleGagged", StringComparison.Ordinal) == true;
                if (isGagged)
                {
                    // Every gagged INFO (the Blocking branch's start and its choices) is gated on the gag, joined with AND, and carries no
                    // alias condition (aliases read the owning quest's, which has none).
                    context.Check($"{label} (a gagged-talk INFO) has the gag condition, joined with AND, and no alias condition",
                        info.Conditions.Any(condition => Describe(condition, nicole) == Gagged && (condition.Flags & Condition.Flag.OR) == 0)
                        && !info.Conditions.Any(condition => condition.Data is IGetIsAliasRefConditionDataGetter));
                }

                if (isBarkTopic || info.EditorID == "GooBelt_NicoleFollowFavorBlockingInfo")
                {
                    context.Check($"{label} (a subtype INFO) has the no-gag condition, joined with AND",
                        info.Conditions.Any(condition => Describe(condition, nicole) == NoGag && (condition.Flags & Condition.Flag.OR) == 0));
                }

                var described = info.Conditions.Select(condition => Describe(condition, nicole)).ToList();
                if (topic.Category == DialogTopic.CategoryEnum.Detection)
                {
                    context.Check($"{label} (a detection bark) needs Nicole following and a {BarkChance} roll",
                        described.Contains($"{Follower} == 1") && described.Contains(BarkChance));
                }

                context.Check($"{label} {(info.EditorID == "GooBelt_NicoleHelloStageB2Info" ? "is" : "is not")} gated on her house cell",
                    described.Contains(InHouse) == (info.EditorID == "GooBelt_NicoleHelloStageB2Info"));
            }
        }
    }

    // The fragment sources exist, and the three that need it declare the property the record sets.
    private static void VerifyScripts(VerificationContext context, string repoRoot)
    {
        foreach (var name in new[]
        {
            "TIF_GooBelt_NicoleFollowerFollow", "TIF_GooBelt_NicoleFollowerWait", "TIF_GooBelt_NicoleFollowerTrade",
            "TIF_GooBelt_NicoleFollowerFavor", "TIF_GooBelt_NicoleFollowerEndFavor", "TIF_GooBelt_NicoleFollowerRecruit",
        })
        {
            var path = Path.Combine(repoRoot, "Scripts", "Source", $"{name}.psc");
            var text = File.Exists(path) ? File.ReadAllText(path) : string.Empty;
            context.Check($"{name}.psc exists and extends TopicInfo with Fragment_0",
                text.Contains($"Scriptname {name} extends TopicInfo", StringComparison.Ordinal) && text.Contains("Function Fragment_0(ObjectReference akSpeakerRef)", StringComparison.Ordinal));
            var needsQuest = name.EndsWith("Follow", StringComparison.Ordinal) || name.EndsWith("Wait", StringComparison.Ordinal) || name.EndsWith("Recruit", StringComparison.Ordinal);
            context.Check($"{name}.psc {(needsQuest ? "declares" : "does not declare")} Quest Property pDialogueFollower",
                text.Contains("Quest Property pDialogueFollower Auto", StringComparison.Ordinal) == needsQuest);
        }
    }

    private static string Key(FormKey key, FormKey nicole) => key == nicole ? "Nicole" : $"{key.ModKey.FileName}:{key.ID:X6}";

    // The condition as text, in the same shape the expectations use. Anything that is not on the subject, joined with OR or not a plain
    // float comparison is described differently, so it fails the match.
    private static string Describe(IConditionGetter condition, FormKey nicole)
    {
        var op = condition.CompareOperator switch
        {
            CompareOperator.EqualTo => "==",
            CompareOperator.LessThan => "<",
            CompareOperator.GreaterThanOrEqualTo => ">=",
            CompareOperator.LessThanOrEqualTo => "<=",
            CompareOperator.NotEqualTo => "!=",
            var other => other.ToString(),
        };
        var value = condition is IConditionFloatGetter number ? number.ComparisonValue.ToString(CultureInfo.InvariantCulture) : "(global)";
        var data = condition.Data;
        var function = data switch
        {
            IGetIsIDConditionDataGetter id => $"GetIsID {Key(id.Object.Link.FormKey, nicole)}",
            IGetInFactionConditionDataGetter faction => $"GetInFaction {Key(faction.Faction.Link.FormKey, nicole)}",
            IGetActorValueConditionDataGetter actorValue => $"GetActorValue {actorValue.ActorValue}",
            IGetGlobalValueConditionDataGetter global => $"GetGlobalValue {Key(global.Global.Link.FormKey, nicole)}",
            IIsInFavorStateConditionDataGetter => "IsInFavorState",
            IGetRelationshipRankConditionDataGetter rank when rank.TargetNpc.Link.IsNull => "GetRelationshipRank",
            IWornHasKeywordConditionDataGetter worn => $"WornHasKeyword {Key(worn.Keyword.Link.FormKey, nicole)}",
            IGetRandomPercentConditionDataGetter => "GetRandomPercent",
            IGetInCellConditionDataGetter cell => $"GetInCell {Key(cell.Cell.Link.FormKey, nicole)}",
            IGetStageConditionDataGetter stage => $"GetStage {Key(stage.Quest.Link.FormKey, nicole)}",
            IGetInCurrentLocConditionDataGetter location => $"GetInCurrentLoc {Key(location.Location.Link.FormKey, nicole)}",
            _ => data.GetType().Name,
        };
        var joined = (condition.Flags & Condition.Flag.OR) != 0 ? " OR" : string.Empty;
        var runOn = data.RunOnType == Condition.RunOnType.Subject ? string.Empty : $" run on {data.RunOnType}";
        return $"{function} {op} {value}{joined}{runOn}";
    }
}
