using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using static GooBelt.Records.Conditions;

namespace GooBelt.Records;

// Nicole's Ring, batch B3a (docs/spec/quests/nicoles-ring.md "Engagement and wedding lines", "Jilting", "The ring is locked on" and "Where she
// lives"): her own INFO in each vanilla or HearthFires marriage topic, plus her "Stay at your farmhouse for now." topic. Everything vanilla
// here is copied from docs/nicoles-ring-probes.md and the HearthFires.esm re-read of 2026-11-24 (the winning header, each INFO's conditions
// without the voice type, flags and fragment body). Where the spec's IDs differ the probes win.
//
// Each override holds only our INFOs: the vanilla INFOs stay with their masters. The header is written out, not copied from a plugin, so
// the build needs neither HearthFires.esm nor Dragonborn.esm on disk (their FormKeys are enough). HearthFires.esm becomes a master through them.
internal static partial class Dialogue
{
    // The reply of every house choice.
    internal const string MarriageHouseLine = "Then I'll move my things there. Some of my notes may come with me. Most of them.";
    // Her last post-wedding line for a player who owns no house: the ring lines' fourth, with the farmhouse in place of the question.
    internal const string MarriageNoHouseLine =
        "Married. It feels less like an experiment than I thought it would. Until you have a home of your own, I'll stay on at the farmhouse.";
    internal const string MarriageMoveAskLine = "Oh? Where would you like us to go?";
    internal const string MarriageMoveLine = "I'll get everything ready and meet you there, my love.";
    internal const string MarriageFarmhousePrompt = "Stay at your farmhouse for now.";
    internal const string MarriageFarmhouseLine = "I'll keep the forge warm. Come and find me whenever you like.";

    // Her four ring lines (spec "The ring is locked on"); the children variant keeps the first three.
    internal static readonly string[] MarriageRingLines =
    [
        "Give me your hand. Maramal's ring is for everyone else.",
        "This one is just for us.",
        "There. It's sealed now. There's no clasp to look for.",
        "Married. It feels less like an experiment than I thought it would. Where are we living, then?",
    ];

    internal const string MarriageChildrenWhereLine = "This is the happiest day of my life. Where shall we live?";
    internal const string MarriageChildrenRoomLine = "But you have children. We'll need somewhere with room for all of us.";

    // RelationshipMarriageFIN aliases (probed: docs/nicoles-ring-probes.md "P1-2"): the five city houses and the three homesteads, then
    // CCHouse01-20 at 16 + the number. Alias 9 is the SpouseHouse, which her INFOs never use: 0C57DF and 0C57E7 are not offered.
    private const int FinWhiterunAlias = 4;
    private const int FinMarkarthAlias = 5;
    private const int FinWindhelmAlias = 6;
    private const int FinSolitudeAlias = 7;
    private const int FinRiftenAlias = 8;
    private const int FinFalkreathAlias = 14;
    private const int FinPaleAlias = 15;
    private const int FinHjaalmarchAlias = 16;
    private const int FinCcHouseAliasBase = 16;
    // The LoveInterest alias 0 of RelationshipMarriage, RelationshipMarriageWedding, RelationshipMarriageFIN and RelationshipMarriageBreakUp.
    private const int LoveInterestAlias = 0;
    // RelationshipMarriage stages: 20 agreed to marry, 30 booked at Maramal.
    private const int CourtingBookedStage = 30;
    private const int WeddingStartStage = 10;
    private const int WeddingBlockedStage = 150;

    // Batch B3b (spec "Spouse lines" and "HearthFires family lines").
    internal const string FinGreetingLine = "Hello, my love. Back from another adventure, I see.";
    internal const string FinAskLine = "Yes, my love? What do you need?";
    internal const string CookingLine = "I cook the way I run experiments: precisely, and with no complaints accepted. Here. Another tomorrow.";
    internal const string GoodbyeLine = "Be careful out there, my love.";
    internal const string KidnappedGetOutLine = "Please, let's get out of here.";
    // Spoken by two INFOs (0008A3, and 0008A4 which shares its line with 000973 in HearthFires).
    internal const string KidnappedKnewLine = "I knew you'd come for me!";
    internal const string KidnappedRestrainedLine = "I'm so glad to see you. Let's go home.";
    internal const string SkeeverLine = "Could you look in the basement? Something is scratching down there, and it isn't my research.";

    // "How are the kids?": one line per home (currentHome_var 1-5 are Solitude, Windhelm, Markarth, Riften, Whiterun; every homestead and
    // Creation Club house is above 5 and shares the last one).
    internal static readonly string[] KidsHomeLabels = ["Solitude", "Windhelm", "Markarth", "Riften", "Whiterun", "Homestead"];

    internal static readonly string[] KidsHomeLines =
    [
        "They're well. Solitude is safe, and the libraries keep them busy.",
        "Well enough. There's history in every stone here for them to learn.",
        "They're fine, though I worry. Between the Forsworn and the mines, I keep them close.",
        "Fine, my love, though I keep an eye on their pockets. Riften teaches bad habits.",
        "Happy. Plenty of children to play with and plenty of sunshine.",
        "Wonderful. Fresh air, open space, and room for them to explore.",
    ];

    internal const string KidsOnePrompt = "How's <Alias.ShortName=Child1> doing?";
    internal const string KidsManyPrompt = "How are the kids?";

    // BYOHRelationshipAdoption's alias 24 is CurrentHomeHouse and alias 1 the spouse (external to FIN's love interest); BanditAttack2's alias 19
    // is the kidnapped spouse and its alias 13 the bandits' hideout; the skeever quest's alias 3 is the house.
    private const int KidsHomeLocationAlias = 24;
    private const int KidsSpouseAlias = 1;
    private const int KidnapSpouseAlias = 19;
    private const int KidnapHideoutAlias = 13;
    private const int KidnapRescueStage = 100;
    private const int KidnapCapturedStage = 10;
    private const int SkeeverHouseAlias = 3;

    // The marriage scripts these INFOs run (Scripts/Source).
    private const string WeddingHouseScript = "TIF_GooBelt_MarriageWeddingHouse";
    private const string MoveHouseScript = "TIF_GooBelt_MarriageMoveHouse";
    private const string ReconcileScript = "TIF_GooBelt_MarriageReconcile";
    private const string HurtfulScript = "TIF_GooBelt_MarriageHurtful";
    private const string GreetingScript = "TIF_GooBelt_MarriageGreeting";
    private const string FarmhouseScript = "TIF_GooBelt_MarriageFarmhouse";
    private const string CookingScript = "TIF_GooBelt_MarriageCooking";
    private const string KidnapRescuedScript = "TIF_GooBelt_MarriageKidnapRescued";

    // The Creation Club house names HearthFires gives houses 01-10 (houses 09 and 11-20 have none: those topics are blank in HearthFires too).
    private static readonly string[] CcHouseNames =
    [
        "Tundra Homestead", "Myrwatch", "Shadowfoot Sanctum", "Nchuanthumz", "Hendraheim", "Gallows Hall", "Bloodchill Manor",
        "Dead Man's Dread", string.Empty, "Goldenhills Plantation",
    ];

    // Local IDs of RelationshipMarriageWeddingCCHouseTopic01-20 and RelationshipMarriageFINCCHouseTopic01-20 in HearthFires.esm.
    private static readonly uint[] CcWeddingTopicIds =
    [
        0x000C58, 0x000C57, 0x000C56, 0x000C43, 0x000C42, 0x000C1D, 0x000BD9, 0x000BD8, 0x000BCB, 0x000BC4,
        0x000BC1, 0x000B7D, 0x000B7C, 0x000B7B, 0x000B7A, 0x000B79, 0x000B78, 0x000B77, 0x000B76, 0x000B75,
    ];

    private static readonly uint[] CcMoveTopicIds =
    [
        0x000B60, 0x000B5F, 0x000B56, 0x000B53, 0x000B52, 0x000B50, 0x000B4E, 0x000B4C, 0x000B4B, 0x000A1A,
        0x000A16, 0x000A15, 0x000A0A, 0x000A07, 0x0009F9, 0x0009F4, 0x0009EF, 0x0009EE, 0x0009B9, 0x0009AD,
    ];

    // A topic header exactly as the winning plugin has it (the probes doc's winning-header table and the HearthFires.esm re-read).
    private sealed record TopicHeader(
        FormKey Topic,
        string? EditorId,
        string Name,
        FormKey Quest,
        FormKey? Branch,
        float Priority,
        DialogTopic.CategoryEnum Category,
        DialogTopic.SubtypeEnum Subtype,
        string SubtypeName,
        ushort Version2,
        int Unknown);

    // A house the wedding-day and move-later topics can name: its two topics, the FIN alias and how its ownership is tested.
    private sealed record HouseTopics(
        MarriageInfoSlot WeddingSlot,
        MarriageInfoSlot MoveSlot,
        string Label,
        FormKey WeddingTopic,
        string WeddingEditorId,
        string WeddingName,
        ushort WeddingVersion2,
        int WeddingUnknown,
        FormKey MoveTopic,
        string MoveEditorId,
        string MoveName,
        ushort MoveVersion2,
        int MoveUnknown,
        int Alias,
        int MoveHomeValue);

    private static FormKey SkyrimKey(uint id) => GameForms.Key(GameForms.Skyrim, id);

    private static FormKey HearthFiresKey(uint id) => GameForms.Key(GameForms.HearthFires, id);

    // The topics' conditions: GetVMQuestVariable on a quest, by its compiler-generated variable name.
    private static ConditionFloat QuestVariableCondition(FormKey quest, string variable, CompareOperator op, float value)
    {
        var data = new GetVMQuestVariableConditionData
        {
            RunOnType = Condition.RunOnType.Subject,
            VariableName = variable,
        };
        data.Quest = new FormLinkOrIndex<IQuestGetter>(data, quest);
        return SimpleCondition(data, op, value);
    }

    private static ConditionFloat AliasIsCondition(int alias) =>
        SimpleCondition(new GetIsAliasRefConditionData { ReferenceAliasIndex = alias }, CompareOperator.EqualTo, 1);

    private static ConditionFloat InDialogueWithPlayerCondition(float value = 1) =>
        SimpleCondition(new IsInDialogueWithPlayerConditionData(), CompareOperator.EqualTo, value);

    private static ConditionFloat InCurrentLocAliasCondition(int alias) =>
        SimpleCondition(new GetInCurrentLocAliasConditionData { LocationAliasIndex = alias }, CompareOperator.EqualTo, 1);

    private static ConditionFloat RestrainedCondition(float value) =>
        SimpleCondition(new GetRestrainedConditionData(), CompareOperator.EqualTo, value);

    // Joins the condition with the next one with OR, like the conditions of HearthFires' house INFOs.
    private static ConditionFloat Or(ConditionFloat condition)
    {
        condition.Flags |= Condition.Flag.OR;
        return condition;
    }

    // "The player has no child": HearthFires' tests run on the player, in the OR groups of its house INFOs.
    private static ConditionFloat PlayerHasNoAdoptedChild() => PlayerInFactionCondition(GameForms.ByohAdoptionFaction, 0);

    // The OR group that ends every house INFO's conditions: the player has no child, or the house has a child's bedroom. HearthFires writes the
    // two in either order, and with a trailing OR on the last (copied).
    private static ConditionFloat[] ChildOrNoChild(FormKey childQuest, string childBedroomVariable, bool noChildFirst)
    {
        var bedroom = Or(QuestVariableCondition(childQuest, childBedroomVariable, CompareOperator.EqualTo, 1));
        var noChild = Or(PlayerHasNoAdoptedChild());
        return noChildFirst ? [noChild, bedroom] : [bedroom, noChild];
    }

    private static ConditionFloat OwnsCondition(FormKey quest, string variable) =>
        QuestVariableCondition(quest, variable, CompareOperator.GreaterThanOrEqualTo, 1);

    private static ConditionFloat OwnsNoneCondition(FormKey quest, string variable) =>
        QuestVariableCondition(quest, variable, CompareOperator.EqualTo, 0);

    // Owns none of the houses the wedding choices test (ANDed), built from the same variables as the house INFOs' OwnsCondition: the five
    // city houses, the three homesteads and the 20 Creation Club houses.
    private static ConditionFloat[] OwnsNoHouseConditions() =>
    [
        .. Houses.Select(house => house.Alias is FinFalkreathAlias or FinHjaalmarchAlias or FinPaleAlias
            ? OwnsNoneCondition(GameForms.ByohAdoptableQuest, $"::BYOHAdoption_PlayerOwns_BYOH{house.Label}_var")
            : OwnsNoneCondition(GameForms.HousePurchaseQuest, $"::{house.Label}HouseVar_var")),
        .. Enumerable.Range(1, CcWeddingTopicIds.Length).Select(number => OwnsNoneCondition(GameForms.CcHouseQuest, $"PlayerOwns_CCHouse{number:00}")),
    ];

    private static DialogTopic OverrideTopic(SkyrimMod mod, TopicHeader header)
    {
        var topic = new DialogTopic(header.Topic, SkyrimRelease.SkyrimSE)
        {
            EditorID = header.EditorId,
            Priority = header.Priority,
            Quest = new FormLinkNullable<IQuestGetter>(header.Quest),
            Category = header.Category,
            Subtype = header.Subtype,
            SubtypeName = header.SubtypeName,
            Version2 = header.Version2,
            Unknown = header.Unknown,
        };
        if (header.Name.Length > 0)
        {
            topic.Name = header.Name;
        }

        if (header.Branch is { } branch)
        {
            topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch);
        }

        mod.DialogTopics.Add(topic);
        return topic;
    }

    private static TopicHeader CustomHeader(
        FormKey topic, string? editorId, string name, FormKey quest, FormKey branch, float priority, ushort version2, int unknown) =>
        new(topic, editorId, name, quest, branch, priority, DialogTopic.CategoryEnum.Topic, DialogTopic.SubtypeEnum.Custom, "CUST", version2, unknown);

    // Her INFO in an overridden topic: the speaker test first, then the vanilla INFO's conditions without its voice type.
    private static DialogResponses OverrideInfo(
        SkyrimMod mod,
        DialogTopic topic,
        FormKey key,
        string editorId,
        Npc nicole,
        DialogResponses.Flag flags,
        string[] lines,
        params ConditionFloat[] conditions)
    {
        var info = NewInfo(mod, topic, key, editorId);
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        foreach (var condition in conditions)
        {
            info.Conditions.Add(condition);
        }

        info.Flags = new DialogResponseFlags { Flags = flags };
        AddResponses(info, lines);
        topic.Responses.Add(info);
        return info;
    }

    private static void LinkTopics(DialogResponses info, IEnumerable<FormKey> topics)
    {
        foreach (var topic in topics)
        {
            info.LinkTo.Add(new FormLink<IDialogTopicGetter>(topic));
        }
    }

    // The topics 02E118 and 003D72 offer as house choices, in HearthFires' order. Neither offers 0C57DF, vanilla's "move into the spouse's own
    // house" topic: its fragment would make her farmhouse a player home.
    private static List<FormKey> WeddingHouseChoices()
    {
        var links = new List<FormKey>
        {
            SkyrimKey(0x0C57E5), SkyrimKey(0x0C57E3), SkyrimKey(0x0C57E2), SkyrimKey(0x0C57E1), SkyrimKey(0x0C57E0),
            HearthFiresKey(0x003D6E), HearthFiresKey(0x003D6F), HearthFiresKey(0x003D70),
        };
        links.AddRange(CcWeddingTopicIds.Select(HearthFiresKey));
        return links;
    }

    // The five city houses and three homesteads, in the order of the enum: the wedding-day and move-later topic of each.
    private static readonly HouseTopics[] Houses =
    [
        new(MarriageInfoSlot.WeddingWhiterun, MarriageInfoSlot.MoveWhiterun, "Whiterun",
            SkyrimKey(0x0C57E0), "RelationshipMarriageWeddingWhiterunHouse", "We could live in my house in Whiterun.", 6, 165,
            SkyrimKey(0x0C57E8), "RelationshipMarriageFINWhiterunHouse", "Breezehome, my house in Whiterun.", 5, 156, FinWhiterunAlias, 5),
        new(MarriageInfoSlot.WeddingRiften, MarriageInfoSlot.MoveRiften, "Riften",
            SkyrimKey(0x0C57E1), "RelationshipMarriageWeddingRiftenHouse", "I have a house in Riften.", 6, 150,
            SkyrimKey(0x0C57E9), "RelationshipMarriageFINRiftenHouse", "Honeyside, my house in Riften.", 5, 151, FinRiftenAlias, 4),
        new(MarriageInfoSlot.WeddingMarkarth, MarriageInfoSlot.MoveMarkarth, "Markarth",
            SkyrimKey(0x0C57E2), "RelationshipMarriageWeddingMarkarthHouse", "My house in Markarth would be perfect.", 6, 165,
            SkyrimKey(0x0C57EA), "RelationshipMarriageFINMarkarthHouse", "Vlindrel Hall, my house in Markarth.", 5, 159, FinMarkarthAlias, 3),
        new(MarriageInfoSlot.WeddingWindhelm, MarriageInfoSlot.MoveWindhelm, "Windhelm",
            SkyrimKey(0x0C57E3), "RelationshipMarriageWeddingHouseWindhelm", "How about my house in Windhelm?", 6, 158,
            SkyrimKey(0x0C57EB), "RelationshipMarriageFINWindhelmHouse", "Hjerim, my house in Windhelm.", 5, 152, FinWindhelmAlias, 2),
        new(MarriageInfoSlot.WeddingSolitude, MarriageInfoSlot.MoveSolitude, "Solitude",
            SkyrimKey(0x0C57E5), "RelationshipMarriageWeddingHouseSolitude", "Let's live in my house in Solitude.", 6, 162,
            SkyrimKey(0x0C57ED), "RelationshipMarriageFINSolitudeHouse", "Proudspire Manor, my house in Solitude.", 5, 162, FinSolitudeAlias, 1),
        new(MarriageInfoSlot.WeddingFalkreath, MarriageInfoSlot.MoveFalkreath, "Falkreath",
            HearthFiresKey(0x003D6E), "RelationshipMarriageWeddingFalkreathHouse", "How about my house in Falkreath?", 4, 147,
            HearthFiresKey(0x003D6B), "RelationshipMarriageFINFalkreathHouse", "Lakeview Manor, my house in Falkreath.", 5, 133, FinFalkreathAlias, 6),
        new(MarriageInfoSlot.WeddingHjaalmarch, MarriageInfoSlot.MoveHjaalmarch, "Hjaalmarch",
            HearthFiresKey(0x003D6F), "RelationshipMarriageWeddingHjaalmarchHouse", "We could live in my house in Hjaalmarch.", 4, 156,
            HearthFiresKey(0x003D6C), "RelationshipMarriageFINHjaalmarchHouse", "Windstad Manor, my house in Hjaalmarch.", 5, 135, FinHjaalmarchAlias, 7),
        new(MarriageInfoSlot.WeddingPale, MarriageInfoSlot.MovePale, "Pale",
            HearthFiresKey(0x003D70), "RelationshipMarriageWeddingPaleHouse", "I have a house in the Pale.", 4, 137,
            HearthFiresKey(0x003D6D), "RelationshipMarriageFINPaleHouse", "Heljarchen Hall, my house in the Pale.", 5, 127, FinPaleAlias, 8),
    ];

    // The overrides of the vanilla and HearthFires topics; the farmhouse topic they link to is built with the quest (BuildMarriageFarmhouse).
    // Returns the branches of the chained force-greet lines, for the quest's view.
    private static DialogBranch[] BuildNicoleMarriageOverrides(SkyrimMod mod, Npc nicole)
    {
        BuildMarriageCourtingAndWedding(mod, nicole);
        BuildMarriageBreakUp(mod, nicole);
        var chainBranches = BuildMarriagePostWedding(mod, nicole);
        BuildMarriageWeddingHouses(mod, nicole);
        BuildMarriageMoveTopics(mod, nicole);
        BuildMarriageSpouseLines(mod, nicole);
        return chainBranches;
    }

    // The courting hello 026AF5 (Dragonborn.esm's header wins) and the wedding blocking topic 075CA1.
    private static void BuildMarriageCourtingAndWedding(SkyrimMod mod, Npc nicole)
    {
        var courting = GameForms.RelationshipMarriageQuest;
        var wedding = GameForms.RelationshipMarriageWeddingQuest;
        var hello = OverrideTopic(mod, new TopicHeader(
            SkyrimKey(0x026AF5), null, string.Empty, courting, null, 50,
            DialogTopic.CategoryEnum.Misc, DialogTopic.SubtypeEnum.Hello, "HELO", 2, 50));
        // Vanilla's two INFOs and their reset field (0.49988556, the raw stored float, copied).
        var engaged = OverrideInfo(
            mod, hello, FormIds.MarriageOverrideInfo(MarriageInfoSlot.CourtingEngaged), "GooBelt_MarriageCourtingEngagedInfo", nicole, 0,
            ["Have you spoken to Maramal yet? I've already planned what to wear. Within limits."],
            StageDoneCondition(courting, CourtingBookedStage, 0),
            StageDoneCondition(courting, CourtingAgreedStage, 1),
            AliasIsCondition(LoveInterestAlias));
        engaged.Flags!.ResetHours = 0.49988556f;
        var booked = OverrideInfo(
            mod, hello, FormIds.MarriageOverrideInfo(MarriageInfoSlot.CourtingBooked), "GooBelt_MarriageCourtingBookedInfo", nicole, 0,
            ["I'll see you at the temple. Try not to be late; I keep careful records."],
            InDialogueWithPlayerCondition(),
            StageDoneCondition(courting, 100, 0),
            StageDoneCondition(wedding, WeddingStartStage, 0),
            StageDoneCondition(courting, CourtingBookedStage, 1),
            AliasIsCondition(LoveInterestAlias));
        booked.Flags!.ResetHours = 0.49988556f;

        var blocking = OverrideTopic(mod, CustomHeader(
            SkyrimKey(0x075CA1), "RelationshipMarriageWeddingSceneBlockingTopic", string.Empty, wedding, GameForms.MarriageWeddingBlockingBranch, 90, 2, 102));
        // 075CAB's vanilla test is GetStage(wedding) < 100, which USSEP rewrites; this one holds with or without it.
        OverrideInfo(
            mod, blocking, FormIds.MarriageOverrideInfo(MarriageInfoSlot.BlockingWeddingDay), "GooBelt_MarriageBlockingWeddingDayInfo", nicole,
            DialogResponses.Flag.Goodbye,
            ["I never pictured this in a temple. I pictured it in a laboratory, frankly. This is better."],
            StageDoneCondition(wedding, WeddingStartStage, 1),
            StageDoneCondition(wedding, WeddingBlockedStage, 0),
            InCellCondition(GameForms.RiftenTempleOfMaraCell),
            AliasIsCondition(LoveInterestAlias));
        OverrideInfo(
            mod, blocking, FormIds.MarriageOverrideInfo(MarriageInfoSlot.BlockingWalkedOut), "GooBelt_MarriageBlockingWalkedOutInfo", nicole,
            DialogResponses.Flag.Goodbye,
            ["You asked me. Remember that. Just go."],
            StageDoneCondition(wedding, WeddingStartStage, 1),
            StageDoneCondition(wedding, WeddingBlockedStage, 1),
            AliasIsCondition(LoveInterestAlias));
    }

    // RelationshipMarriageBreakUp (07431B): the blocking line and its two answers.
    private static void BuildMarriageBreakUp(SkyrimMod mod, Npc nicole)
    {
        var quest = GameForms.RelationshipMarriageBreakUpQuest;
        var branch = GameForms.MarriageBreakUpBranch;
        var blocking = OverrideTopic(mod, CustomHeader(
            SkyrimKey(0x074315), "RelationshipMarriageBreakUpBlockingTopic", string.Empty, quest, branch, 50, 1, 97));
        var reconcile = OverrideTopic(mod, CustomHeader(
            SkyrimKey(0x074314), "RelationshipMarriageBreakUpReconcile", "It was a mistake. Can we start over?", quest, branch, 50, 5, 138));
        var hurtful = OverrideTopic(mod, CustomHeader(
            SkyrimKey(0x074313), "RelationshipMarriageBreakUpHurtful", "I never loved you, anyway.", quest, branch, 50, 4, 124));

        var blockingInfo = OverrideInfo(
            mod, blocking, FormIds.MarriageOverrideInfo(MarriageInfoSlot.BreakUpBlocking), "GooBelt_MarriageBreakUpBlockingInfo", nicole, 0,
            ["You left me at the temple. I don't know what to say to you."],
            StageCondition(quest, CompareOperator.EqualTo, 0),
            AliasIsCondition(LoveInterestAlias));
        LinkTopics(blockingInfo, [reconcile.FormKey, hurtful.FormKey]);

        var reconcileInfo = OverrideInfo(
            mod, reconcile, FormIds.MarriageOverrideInfo(MarriageInfoSlot.BreakUpReconcile), "GooBelt_MarriageBreakUpReconcileInfo", nicole,
            DialogResponses.Flag.Goodbye, ["All right. Because it's you, we'll try again."], AliasIsCondition(LoveInterestAlias));
        AttachFragment(reconcileInfo, ReconcileScript);

        var hurtfulInfo = OverrideInfo(
            mod, hurtful, FormIds.MarriageOverrideInfo(MarriageInfoSlot.BreakUpHurtful), "GooBelt_MarriageBreakUpHurtfulInfo", nicole,
            DialogResponses.Flag.Goodbye, ["Then get out of my sight."], AliasIsCondition(LoveInterestAlias));
        AttachFragment(
            hurtfulInfo,
            HurtfulScript,
            BuildHelpers.ObjectProperty("Marriage", FormIds.NicoleMarriageQuest),
            BuildHelpers.ObjectProperty("pDialogueFollower", GameForms.DialogueFollowerQuest),
            BuildHelpers.ObjectProperty("CurrentFollowerFaction", GameForms.CurrentFollowerFaction),
            BuildHelpers.ObjectProperty("PotentialFollowerFaction", GameForms.PotentialFollowerFaction),
            BuildHelpers.ObjectProperty("NicoleHouseFaction", FormIds.NicoleHouseFaction));
    }

    // One line of a chained force-greet speech: its topic and INFO keys, the editor ID stem of both and the line.
    private sealed record ChainLine(FormKey Topic, FormKey Info, string Name, string Line);

    // A force-greet plays only the first line of an INFO, so the lines after the first are chained one per INFO, like vanilla's 003D71 to 003D72:
    // each INFO but the last is an InvisibleContinue that links to the next topic. The topics are ours, in one plain branch of the marriage quest
    // that starts at the first of them and is reached only through the link. The last INFO gets lastFlags, and the caller adds its links.
    // Every chained INFO also carries the gate (a fresh set per INFO) of the first line's INFO, like vanilla's 02E118/003D71 chains, so a line cannot
    // play outside its moment even if something reaches it. The gate must stay true for the whole speech, so it cannot test a stage the first line's
    // fragment sets.
    // The branch is plain (neither top-level nor blocking): a Blocking branch's starting topic plays on any activation whose INFO conditions pass, and
    // these INFOs are gated only by GetIsID Nicole (seen in game 0.3.133). Reasoned, unverified: a plain branch never plays from the dialogue root,
    // but its topics still play when an INFO links to them.
    private static (DialogBranch Branch, List<DialogResponses> Infos) BuildMarriageChain(
        SkyrimMod mod, Npc nicole, FormKey branchKey, string branchEditorId, DialogResponses.Flag lastFlags, Func<ConditionFloat[]> gate, params ChainLine[] lines)
    {
        var quest = mod.Quests.Single(candidate => candidate.FormKey == FormIds.NicoleMarriageQuest);
        var branch = mod.DialogBranches.AddNew().WithFormKey(branchKey);
        branch.EditorID = branchEditorId;
        branch.Quest = new FormLink<IQuestGetter>(quest.FormKey);
        branch.Category = DialogBranch.CategoryType.Player;
        branch.Flags = 0;

        var infos = new List<DialogResponses>();
        for (var index = 0; index < lines.Length; index++)
        {
            var chained = lines[index];
            var topic = mod.DialogTopics.AddNew().WithFormKey(chained.Topic);
            topic.EditorID = $"GooBelt_Nicole{chained.Name}Topic";
            topic.Version2 = 3;
            topic.Priority = 50;
            topic.Quest = new FormLinkNullable<IQuestGetter>(quest.FormKey);
            topic.Category = DialogTopic.CategoryEnum.Topic;
            topic.Subtype = DialogTopic.SubtypeEnum.Custom;
            topic.SubtypeName = "CUST";
            topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);
            if (index == 0)
            {
                branch.StartingTopic = new FormLinkNullable<IDialogTopicGetter>(topic.FormKey);
            }

            var info = NewNicoleInfo(mod, topic, chained.Info, $"GooBelt_Nicole{chained.Name}Info", nicole, goodbye: false, chained.Line);
            info.Conditions.AddRange(gate());
            info.Flags = new DialogResponseFlags { Flags = index == lines.Length - 1 ? lastFlags : DialogResponses.Flag.InvisibleContinue };
            if (index > 0)
            {
                LinkTopics(infos[^1], [topic.FormKey]);
            }

            topic.Responses.Add(info);
            infos.Add(info);
        }

        return (branch, infos);
    }

    // The post-wedding greeting 02E118, HearthFires' variant for a player with children (003D71 and 003D72) and our farmhouse choice. A player
    // with no house gets a last line that keeps her at the farmhouse, with no choices. Each says
    // its first line in the vanilla topic and the rest in chained topics of ours, because a force-greet plays only the first line of an INFO.
    // Returns the two chains' branches for the quest's view.
    private static DialogBranch[] BuildMarriagePostWedding(SkyrimMod mod, Npc nicole)
    {
        var fin = GameForms.RelationshipMarriageFinQuest;
        var wedding = GameForms.RelationshipMarriageWeddingQuest;
        var greeting = OverrideTopic(mod, CustomHeader(
            SkyrimKey(0x02E118), "RelationshipMarriagePostWeddingLoveInterestBlockingTopic",
            "RelationshipMarriagePostWeddingLoveInterestBlockingTopic", fin, GameForms.MarriageFinBlockingBranch, 90, 11, 199));
        // 02E118's gate, also on the chained lines and the farmhouse choice. FIN stage 10 (WeddingStartStage) is set only by a house choice or the farmhouse
        // fragment, after the speech; the greeting's own fragment sets stage 5, which is not tested, so the gate holds for every line.
        // GetIsAliasRef reads the alias of the quest that owns the INFO's topic: FIN's love interest in 02E118, our Nicole alias in the chained topics.
        ConditionFloat[] PostWeddingGate(int aliasId) =>
        [
            StageDoneCondition(wedding, 100, 1),
            StageDoneCondition(wedding, 200, 0),
            StageDoneCondition(fin, WeddingStartStage, 0),
            AliasIsCondition(aliasId),
            Or(PlayerHasNoAdoptedChild()),
        ];
        var greetingInfo = OverrideInfo(
            mod, greeting, FormIds.MarriageOverrideInfo(MarriageInfoSlot.PostWedding), "GooBelt_MarriagePostWeddingInfo", nicole,
            DialogResponses.Flag.InvisibleContinue, [MarriageRingLines[0]], PostWeddingGate(LoveInterestAlias));
        // The vanilla fragment runs when the line starts (OnBegin), as ours does: the ring lock is requested once, with the first line.
        AttachFragment(greetingInfo, GreetingScript, onBegin: true, BuildHelpers.ObjectProperty("Marriage", FormIds.NicoleMarriageQuest));
        var (greetingBranch, greetingChain) = BuildMarriageChain(
            mod, nicole, FormIds.PostWeddingChainBranch, "GooBelt_NicolePostWeddingChainBranch", 0, () => PostWeddingGate(MarriageNicoleAliasId),
            new(FormIds.PostWeddingLine2Topic, FormIds.PostWeddingLine2Info, "MarriagePostWeddingLine2", MarriageRingLines[1]),
            new(FormIds.PostWeddingLine3Topic, FormIds.PostWeddingLine3Info, "MarriagePostWeddingLine3", MarriageRingLines[2]),
            new(FormIds.PostWeddingLine4Topic, FormIds.PostWeddingLine4Info, "MarriagePostWeddingLine4", MarriageRingLines[3]));
        LinkTopics(greetingInfo, [FormIds.PostWeddingLine2Topic]);
        // Her choices, on the last line: the houses in HearthFires' order, then ours. The farmhouse is only for a player with no children.
        LinkTopics(greetingChain[^1], [.. WeddingHouseChoices(), FormIds.MarriageFarmhouseTopic]);
        // For a player who owns no house there is nothing to choose: the same last line, ahead of the one above, ends the speech and keeps her at
        // the farmhouse exactly as the farmhouse choice does (FIN stage 10 only).
        var lastTopic = mod.DialogTopics.Single(candidate => candidate.FormKey == FormIds.PostWeddingLine4Topic);
        var noHouseInfo = NewNicoleInfo(
            mod, lastTopic, FormIds.PostWeddingLine4NoHouseInfo, "GooBelt_NicoleMarriagePostWeddingLine4NoHouseInfo", nicole, goodbye: true,
            MarriageNoHouseLine);
        noHouseInfo.Conditions.AddRange(PostWeddingGate(MarriageNicoleAliasId));
        noHouseInfo.Conditions.AddRange(OwnsNoHouseConditions());
        AttachFragment(noHouseInfo, FarmhouseScript, BuildHelpers.ObjectProperty("FIN", fin));
        lastTopic.Responses.Insert(0, noHouseInfo);

        var children = OverrideTopic(mod, CustomHeader(
            HearthFiresKey(0x003D71), "RelationshipMarriageCeremonyPostLoveInterestBlockingWithAdoptionTopic", string.Empty, fin,
            GameForms.MarriageAdoptionBlockingBranch, 50, 1, 136));
        var limiter = OverrideTopic(mod, CustomHeader(
            HearthFiresKey(0x003D72), "RelationshipMarriageAdoptionLimiterTopic", string.Empty, fin, GameForms.MarriageAdoptionBlockingBranch, 50, 2, 107));
        // HearthFires' INFO is an InvisibleContinue that links on to the limiter, which offers every house. Ours chains
        // the remaining lines first and the last of them links to the limiter.
        // 003D71's gate, also on the chained lines (stage 10 is set only after the speech, as above).
        ConditionFloat[] ChildrenGate(int aliasId) =>
        [
            PlayerInFactionCondition(GameForms.ByohAdoptionFaction, 1),
            StageDoneCondition(wedding, 100, 1),
            StageDoneCondition(wedding, 200, 0),
            StageDoneCondition(fin, WeddingStartStage, 0),
            AliasIsCondition(aliasId),
        ];
        var childrenInfo = OverrideInfo(
            mod, children, FormIds.MarriageOverrideInfo(MarriageInfoSlot.PostWeddingChildren), "GooBelt_MarriagePostWeddingChildrenInfo", nicole,
            DialogResponses.Flag.InvisibleContinue, [MarriageRingLines[0]], ChildrenGate(LoveInterestAlias));
        AttachFragment(childrenInfo, GreetingScript, onBegin: true, BuildHelpers.ObjectProperty("Marriage", FormIds.NicoleMarriageQuest));
        var (childrenBranch, childrenChain) = BuildMarriageChain(
            mod, nicole, FormIds.ChildrenChainBranch, "GooBelt_NicoleChildrenChainBranch", DialogResponses.Flag.InvisibleContinue, () => ChildrenGate(MarriageNicoleAliasId),
            new(FormIds.ChildrenLine2Topic, FormIds.ChildrenLine2Info, "MarriageChildrenLine2", MarriageRingLines[1]),
            new(FormIds.ChildrenLine3Topic, FormIds.ChildrenLine3Info, "MarriageChildrenLine3", MarriageRingLines[2]),
            new(FormIds.ChildrenLine4Topic, FormIds.ChildrenLine4Info, "MarriageChildrenLine4", MarriageChildrenWhereLine));
        LinkTopics(childrenInfo, [FormIds.ChildrenLine2Topic]);
        LinkTopics(childrenChain[^1], [limiter.FormKey]);
        var limiterInfo = OverrideInfo(
            mod, limiter, FormIds.MarriageOverrideInfo(MarriageInfoSlot.AdoptionLimiter), "GooBelt_MarriageAdoptionLimiterInfo", nicole, 0,
            [MarriageChildrenRoomLine], AliasIsCondition(LoveInterestAlias));
        LinkTopics(limiterInfo, WeddingHouseChoices());
        return [greetingBranch, childrenBranch];
    }

    // The wedding-day house choices: the five city houses, the homesteads and the 20 Creation Club houses.
    private static void BuildMarriageWeddingHouses(SkyrimMod mod, Npc nicole)
    {
        var fin = GameForms.RelationshipMarriageFinQuest;
        var branch = GameForms.MarriageFinBlockingBranch;
        foreach (var house in Houses)
        {
            var topic = OverrideTopic(mod, CustomHeader(
                house.WeddingTopic, house.WeddingEditorId, house.WeddingName, fin, branch, 50, house.WeddingVersion2, house.WeddingUnknown));
            // The five city houses test HousePurchase, with the child-bedroom test first; the homesteads test BYOHRelationshipAdoptable,
            // with the no-child test first.
            var homestead = house.Alias is FinFalkreathAlias or FinHjaalmarchAlias or FinPaleAlias;
            var conditions = homestead
                ? HomesteadWeddingConditions(house)
                : [AliasIsCondition(LoveInterestAlias), OwnsCondition(GameForms.HousePurchaseQuest, $"::{house.Label}HouseVar_var"),
                    .. ChildOrNoChild(GameForms.ByohAdoptableQuest, $"::BYOHAdoption_HasChildBedroom_{house.Label}_var", noChildFirst: false)];
            var info = OverrideInfo(
                mod, topic, FormIds.MarriageOverrideInfo(house.WeddingSlot), $"GooBelt_MarriageWedding{house.Label}Info", nicole,
                DialogResponses.Flag.Goodbye, [MarriageHouseLine], conditions);
            AttachFragment(info, WeddingHouseScript, BuildHelpers.AliasProperty(fin, "House", house.Alias));
        }

        for (var number = 1; number <= CcWeddingTopicIds.Length; number++)
        {
            var topic = OverrideTopic(mod, CustomHeader(
                HearthFiresKey(CcWeddingTopicIds[number - 1]), $"RelationshipMarriageWeddingCCHouseTopic{number:00}", CcWeddingName(number), fin, branch, 50,
                CcVersion2(number), 0));
            var info = OverrideInfo(
                mod, topic, FormIds.MarriageWeddingCcHouseInfo(number), $"GooBelt_MarriageWeddingCcHouse{number:00}Info", nicole,
                DialogResponses.Flag.Goodbye, [MarriageHouseLine],
                [AliasIsCondition(LoveInterestAlias), OwnsCondition(GameForms.CcHouseQuest, $"PlayerOwns_CCHouse{number:00}"),
                    .. ChildOrNoChild(GameForms.CcHouseQuest, $"HasChildBedroom_CCHouse{number:00}", noChildFirst: true)]);
            AttachFragment(info, WeddingHouseScript, BuildHelpers.AliasProperty(fin, "House", FinCcHouseAliasBase + number));
        }

    }

    private static ConditionFloat[] HomesteadWeddingConditions(HouseTopics house)
    {
        var label = $"BYOH{house.Label}";
        return
        [
            AliasIsCondition(LoveInterestAlias),
            OwnsCondition(GameForms.ByohAdoptableQuest, $"::BYOHAdoption_PlayerOwns_{label}_var"),
            .. ChildOrNoChild(GameForms.ByohAdoptableQuest, $"::BYOHAdoption_HasChildBedroom_{label}_var", noChildFirst: true),
        ];
    }

    private static string CcWeddingName(int number) =>
        number > CcHouseNames.Length || CcHouseNames[number - 1].Length == 0 ? string.Empty : $"We could live in {CcHouseNames[number - 1]}.";

    private static string CcMoveName(int number) =>
        number > CcHouseNames.Length || CcHouseNames[number - 1].Length == 0 ? string.Empty : $"{CcHouseNames[number - 1]}.";

    // HearthFires' header versions: houses 01 is 2, 02-08 and 10 are 3, the others 0.
    private static ushort CcVersion2(int number) => number == 1 ? (ushort)2 : number is >= 2 and <= 8 or 10 ? (ushort)3 : (ushort)0;

    // "Stay at your farmhouse for now.": our own topic in the marriage quest, in its own blocking branch like the vanilla choices'. It is her
    // greeting's last link: FIN stage 10 and nothing else (spec "Her farmhouse"). Returns the branch for the quest's view.
    private static DialogBranch BuildMarriageFarmhouse(SkyrimMod mod, Npc nicole)
    {
        var quest = mod.Quests.Single(candidate => candidate.FormKey == FormIds.NicoleMarriageQuest);
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.MarriageFarmhouseTopic);
        topic.EditorID = "GooBelt_NicoleMarriageFarmhouseTopic";
        topic.Version2 = 3;
        topic.Name = MarriageFarmhousePrompt;
        topic.Priority = 50;
        topic.Quest = new FormLinkNullable<IQuestGetter>(quest.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";

        // Reached only from her greeting's link, so neither top-level nor blocking: a Blocking branch would play this INFO (GetIsID Nicole only)
        // on any activation, and the vanilla Blocking branch of the greeting's choices (02E436) is FIN-gated where ours is not.
        var branch = mod.DialogBranches.AddNew().WithFormKey(FormIds.MarriageFarmhouseBranch);
        branch.EditorID = "GooBelt_NicoleMarriageFarmhouseBranch";
        branch.Quest = new FormLink<IQuestGetter>(quest.FormKey);
        branch.StartingTopic = new FormLinkNullable<IDialogTopicGetter>(topic.FormKey);
        branch.Category = DialogBranch.CategoryType.Player;
        branch.Flags = 0;
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var info = NewNicoleInfo(
            mod, topic, FormIds.MarriageFarmhouseInfo, "GooBelt_NicoleMarriageFarmhouseInfo", nicole, goodbye: true, MarriageFarmhouseLine);
        // Her greeting's gate (02E118's, 000A27), so the choice is offered only to a player with no children, after the wedding and before a house is chosen.
        var wedding = GameForms.RelationshipMarriageWeddingQuest;
        var fin = GameForms.RelationshipMarriageFinQuest;
        info.Conditions.Add(StageDoneCondition(wedding, 100, 1));
        info.Conditions.Add(StageDoneCondition(wedding, 200, 0));
        info.Conditions.Add(StageDoneCondition(fin, WeddingStartStage, 0));
        info.Conditions.Add(AliasIsCondition(MarriageNicoleAliasId)); // Our quest owns the topic: its Nicole alias, not FIN's love interest.
        info.Conditions.Add(Or(PlayerHasNoAdoptedChild()));
        AttachFragment(info, FarmhouseScript, BuildHelpers.ObjectProperty("FIN", fin));
        topic.Responses.Add(info);
        return branch;
    }

    // "I'd like us to move somewhere else." (0C57EE) and its destinations.
    private static void BuildMarriageMoveTopics(SkyrimMod mod, Npc nicole)
    {
        var fin = GameForms.RelationshipMarriageFinQuest;
        var branch = GameForms.MarriageFinHouseChoiceBranch;
        var destinations = new List<FormKey>();

        // The destinations vanilla links, in HearthFires' order: Solitude to Whiterun, the homesteads, then CC 01-20 (not 0C57E7, the spouse's own
        // house).
        foreach (var house in Houses)
        {
            var topic = OverrideTopic(mod, CustomHeader(
                house.MoveTopic, house.MoveEditorId, house.MoveName, fin, branch, 50, house.MoveVersion2, house.MoveUnknown));
            var homestead = house.Alias is FinFalkreathAlias or FinHjaalmarchAlias or FinPaleAlias;
            var current = QuestVariableCondition(fin, "::SpouseCurrentHome_var", CompareOperator.NotEqualTo, house.MoveHomeValue);
            var alias = AliasIsCondition(LoveInterestAlias);
            ConditionFloat[] conditions;
            if (homestead)
            {
                var label = $"BYOH{house.Label}";
                conditions =
                [
                    current,
                    OwnsCondition(GameForms.ByohAdoptableQuest, $"::BYOHAdoption_PlayerOwns_{label}_var"),
                    alias,
                    .. ChildOrNoChild(GameForms.ByohAdoptableQuest, $"::BYOHAdoption_HasChildBedroom_{label}_var", noChildFirst: true),
                ];
            }
            else
            {
                var owns = OwnsCondition(GameForms.HousePurchaseQuest, $"::{house.Label}HouseVar_var");
                var pair = ChildOrNoChild(GameForms.ByohAdoptableQuest, $"::BYOHAdoption_HasChildBedroom_{house.Label}_var", noChildFirst: true);
                // HearthFires tests the alias before the ownership for Solitude, after it for the other cities (Windhelm has both orders, which
                // are the same test).
                conditions = house.Alias == FinSolitudeAlias ? [current, alias, owns, .. pair] : [current, owns, alias, .. pair];
            }

            var info = OverrideInfo(
                mod, topic, FormIds.MarriageOverrideInfo(house.MoveSlot), $"GooBelt_MarriageMove{house.Label}Info", nicole, 0, [MarriageMoveLine],
                conditions);
            AttachFragment(info, MoveHouseScript, BuildHelpers.AliasProperty(fin, "House", house.Alias));
        }

        for (var number = 1; number <= CcMoveTopicIds.Length; number++)
        {
            var topic = OverrideTopic(mod, CustomHeader(
                HearthFiresKey(CcMoveTopicIds[number - 1]), $"RelationshipMarriageFINCCHouseTopic{number:00}", CcMoveName(number), fin, branch, 50,
                CcVersion2(number), 0));
            var info = OverrideInfo(
                mod, topic, FormIds.MarriageMoveCcHouseInfo(number), $"GooBelt_MarriageMoveCcHouse{number:00}Info", nicole, 0, [MarriageMoveLine],
                [QuestVariableCondition(fin, "::SpouseCurrentHome_var", CompareOperator.NotEqualTo, 100 + number),
                    OwnsCondition(GameForms.CcHouseQuest, $"PlayerOwns_CCHouse{number:00}"),
                    AliasIsCondition(LoveInterestAlias),
                    .. ChildOrNoChild(GameForms.CcHouseQuest, $"HasChildBedroom_CCHouse{number:00}", noChildFirst: true)]);
            AttachFragment(info, MoveHouseScript, BuildHelpers.AliasProperty(fin, "House", FinCcHouseAliasBase + number));
        }

        // The question itself (0C57EE) links to every destination, in HearthFires' order. Its INFO has no fragment.
        destinations.AddRange([SkyrimKey(0x0C57ED), SkyrimKey(0x0C57EB), SkyrimKey(0x0C57EA), SkyrimKey(0x0C57E9), SkyrimKey(0x0C57E8)]);
        destinations.AddRange([HearthFiresKey(0x003D6B), HearthFiresKey(0x003D6C), HearthFiresKey(0x003D6D)]);
        destinations.AddRange(CcMoveTopicIds.Select(HearthFiresKey));
        var choice = OverrideTopic(mod, CustomHeader(
            SkyrimKey(0x0C57EE), "RelationshipMarriageFINHouseChoiceTopic", "I'd like us to move somewhere else.", fin, branch, 50, 6, 161));
        var multiple = "::BYOHAdoption_HasChildBedroom_Multiple_var";
        // Copied from HearthFires, including its GetInFaction tests that run on the speaker rather than the player.
        var choiceInfo = OverrideInfo(
            mod, choice, FormIds.MarriageOverrideInfo(MarriageInfoSlot.MoveChoice), "GooBelt_MarriageMoveChoiceInfo", nicole, 0, [MarriageMoveAskLine],
            Or(QuestVariableCondition(GameForms.ByohAdoptableQuest, "::BYOHAdoption_PlayerOwnsAnyHouse_var", CompareOperator.EqualTo, 1)),
            QuestVariableCondition(GameForms.CcHouseQuest, "PlayerOwns_AnyCCHouse", CompareOperator.EqualTo, 1),
            AliasIsCondition(LoveInterestAlias),
            Or(InFactionCondition(GameForms.ByohAdoptionFaction, 0)),
            Or(QuestVariableCondition(GameForms.ByohAdoptableQuest, multiple, CompareOperator.EqualTo, 1)),
            Or(QuestVariableCondition(GameForms.CcHouseQuest, "HasChildBedroom_Multiple", CompareOperator.EqualTo, 1)),
            QuestVariableCondition(GameForms.ByohAdoptableQuest, "::BYOHAdoption_HasChildBedroom_Any_var", CompareOperator.EqualTo, 1),
            Or(InFactionCondition(GameForms.ByohAdoptionFaction, 0)),
            Or(QuestVariableCondition(GameForms.ByohAdoptableQuest, multiple, CompareOperator.EqualTo, 1)),
            Or(QuestVariableCondition(GameForms.CcHouseQuest, "HasChildBedroom_Multiple", CompareOperator.EqualTo, 1)),
            Or(QuestVariableCondition(GameForms.CcHouseQuest, "HasChildBedroom_Any", CompareOperator.EqualTo, 1)));
        LinkTopics(choiceInfo, destinations);
    }

    // A Misc-category topic header (hello, goodbye): no EditorID, name or branch, as the winning plugin has it.
    private static TopicHeader MiscHeader(
        FormKey topic, FormKey quest, DialogTopic.SubtypeEnum subtype, string subtypeName, ushort version2, int unknown) =>
        new(topic, null, string.Empty, quest, null, 50, DialogTopic.CategoryEnum.Misc, subtype, subtypeName, version2, unknown);

    // The spouse lines of batch B3b: the FIN hello, cooking and goodbye, the kidnapping, the skeevers and her "How are the kids?" topic.
    private static void BuildMarriageSpouseLines(SkyrimMod mod, Npc nicole)
    {
        BuildMarriageFinLines(mod, nicole);
        BuildMarriageKidnapped(mod, nicole);
        BuildMarriageSkeevers(mod, nicole);
        BuildMarriageKidsTopic(mod, nicole);
    }

    // FIN hello 02137B (the plain greetings 0C5D0B and 0C644A, not the store announcements), cooking 0C6446 and goodbye 0C57DE.
    private static void BuildMarriageFinLines(SkyrimMod mod, Npc nicole)
    {
        var fin = GameForms.RelationshipMarriageFinQuest;
        var hello = OverrideTopic(mod, MiscHeader(SkyrimKey(0x02137B), fin, DialogTopic.SubtypeEnum.Hello, "HELO", 1, 50));
        // Vanilla's reset field of the first greeting (0.49988556, the raw stored float, copied); the second has none.
        var greeting = OverrideInfo(
            mod, hello, FormIds.MarriageOverrideInfo(MarriageInfoSlot.HelloGreeting), "GooBelt_MarriageHelloGreetingInfo", nicole, 0,
            [FinGreetingLine], AliasIsCondition(LoveInterestAlias));
        greeting.Flags!.ResetHours = 0.49988556f;
        OverrideInfo(
            mod, hello, FormIds.MarriageOverrideInfo(MarriageInfoSlot.HelloAsk), "GooBelt_MarriageHelloAskInfo", nicole, 0,
            [FinAskLine], AliasIsCondition(LoveInterestAlias));

        var cooking = OverrideTopic(mod, CustomHeader(
            SkyrimKey(0x0C6446), "RelationshipMarriageFINCookingTopic", "Would you mind cooking something for me?", fin,
            GameForms.MarriageFinCookingBranch, 40, 4, 144));
        // The daily limit is the INFO's reset field (24 hours), not script; the fragment only hands over the meal.
        var cookingInfo = OverrideInfo(
            mod, cooking, FormIds.MarriageOverrideInfo(MarriageInfoSlot.Cooking), "GooBelt_MarriageCookingInfo", nicole, 0,
            [CookingLine], AliasIsCondition(LoveInterestAlias));
        cookingInfo.Flags!.ResetHours = 24;
        AttachFragment(cookingInfo, CookingScript, BuildHelpers.ObjectProperty("FoodMarriageMeal", GameForms.FoodMarriageMeal));

        var goodbye = OverrideTopic(mod, MiscHeader(SkyrimKey(0x0C57DE), fin, DialogTopic.SubtypeEnum.Goodbye, "GBYE", 1, 40));
        OverrideInfo(
            mod, goodbye, FormIds.MarriageOverrideInfo(MarriageInfoSlot.Goodbye), "GooBelt_MarriageGoodbyeInfo", nicole, 0,
            [GoodbyeLine], AliasIsCondition(LoveInterestAlias));
    }

    // BanditAttack2's spouse topic 000884 (HearthFires.esm): the INFOs 0008A2-0008A5, each Goodbye, with the rescue fragments of 0008A4 and 0008A5.
    private static void BuildMarriageKidnapped(SkyrimMod mod, Npc nicole)
    {
        var quest = GameForms.ByohBanditAttack2Quest;
        var topic = OverrideTopic(mod, CustomHeader(
            HearthFiresKey(0x000884), "BYOHHouseBanditAttack2SpouseTopic", "Let's get out of here.", quest,
            GameForms.ByohBanditAttack2SpouseBranch, 50, 3, 129));
        OverrideInfo(
            mod, topic, FormIds.MarriageOverrideInfo(MarriageInfoSlot.KidnappedGetOut), "GooBelt_MarriageKidnappedGetOutInfo", nicole,
            DialogResponses.Flag.Goodbye, [KidnappedGetOutLine],
            AliasIsCondition(KidnapSpouseAlias),
            StageDoneCondition(quest, KidnapCapturedStage, 1),
            StageDoneCondition(quest, KidnapRescueStage, 1),
            InCurrentLocAliasCondition(KidnapHideoutAlias));
        OverrideInfo(
            mod, topic, FormIds.MarriageOverrideInfo(MarriageInfoSlot.KidnappedKnew), "GooBelt_MarriageKidnappedKnewInfo", nicole,
            DialogResponses.Flag.Goodbye, [KidnappedKnewLine],
            AliasIsCondition(KidnapSpouseAlias),
            StageDoneCondition(quest, KidnapCapturedStage, 1),
            StageDoneCondition(quest, KidnapRescueStage, 0),
            InDialogueWithPlayerCondition(0));
        // Vanilla's 0008A4 has no response of its own: it plays the shared 000973 line. Ours says the same line, voiced for this INFO.
        var freed = OverrideInfo(
            mod, topic, FormIds.MarriageOverrideInfo(MarriageInfoSlot.KidnappedFreed), "GooBelt_MarriageKidnappedFreedInfo", nicole,
            DialogResponses.Flag.Goodbye, [KidnappedKnewLine],
            AliasIsCondition(KidnapSpouseAlias),
            StageDoneCondition(quest, KidnapCapturedStage, 1),
            StageDoneCondition(quest, KidnapRescueStage, 0),
            RestrainedCondition(0));
        AttachFragment(freed, KidnapRescuedScript);
        var restrained = OverrideInfo(
            mod, topic, FormIds.MarriageOverrideInfo(MarriageInfoSlot.KidnappedRestrained), "GooBelt_MarriageKidnappedRestrainedInfo", nicole,
            DialogResponses.Flag.Goodbye, [KidnappedRestrainedLine],
            AliasIsCondition(KidnapSpouseAlias),
            RestrainedCondition(1),
            StageDoneCondition(quest, KidnapCapturedStage, 1),
            StageDoneCondition(quest, KidnapRescueStage, 0),
            InDialogueWithPlayerCondition());
        // Vanilla runs this one when the line starts.
        AttachFragment(restrained, KidnapRescuedScript, onBegin: true);
    }

    // The skeever hello 000887: 0008A7 has no alias test, so it is the house and the player's marriage (the speaker in PlayerMarriedFaction).
    private static void BuildMarriageSkeevers(SkyrimMod mod, Npc nicole)
    {
        var topic = OverrideTopic(mod, MiscHeader(
            HearthFiresKey(0x000887), GameForms.ByohSkeeverQuest, DialogTopic.SubtypeEnum.Hello, "HELO", 0, 50));
        var info = OverrideInfo(
            mod, topic, FormIds.MarriageOverrideInfo(MarriageInfoSlot.Skeevers), "GooBelt_MarriageSkeeversInfo", nicole, 0, [SkeeverLine],
            InCurrentLocAliasCondition(SkeeverHouseAlias),
            InFactionCondition(GameForms.PlayerMarriedFaction));
        info.Flags!.ResetHours = 3.999817f;
    }

    // "How are the kids?": our own topic in BYOHRelationshipAdoption, built like Kallax's (a top-level player branch of its own, an empty topic name
    // and the prompt on each INFO). Vanilla 008772 has one INFO per home and prompt; ours answers each with its own line.
    private static void BuildMarriageKidsTopic(SkyrimMod mod, Npc nicole)
    {
        var quest = GameForms.ByohAdoptionQuest;
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.MarriageKidsTopic);
        topic.EditorID = "GooBelt_NicoleAskKidsTopic";
        topic.Version2 = 3;
        topic.Priority = 30;
        topic.Quest = new FormLinkNullable<IQuestGetter>(quest);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";

        var branch = mod.DialogBranches.AddNew().WithFormKey(FormIds.MarriageKidsBranch);
        branch.EditorID = "GooBelt_NicoleAskKidsBranch";
        branch.Quest = new FormLink<IQuestGetter>(quest);
        branch.StartingTopic = new FormLinkNullable<IDialogTopicGetter>(topic.FormKey);
        branch.Category = DialogBranch.CategoryType.Player;
        branch.Flags = DialogBranch.Flag.TopLevel;
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        foreach (var many in new[] { false, true })
        {
            for (var home = 0; home < KidsHomeLines.Length; home++)
            {
                var info = NewInfo(
                    mod, topic, FormIds.MarriageKidsInfo(many, home), $"GooBelt_MarriageKids{(many ? "Many" : "One")}{KidsHomeLabels[home]}Info");
                info.Prompt = many ? KidsManyPrompt : KidsOnePrompt;
                info.Flags = new DialogResponseFlags { Flags = 0 };
                info.Conditions.Add(InCurrentLocAliasCondition(KidsHomeLocationAlias));
                info.Conditions.Add(AliasIsCondition(KidsSpouseAlias));
                info.Conditions.Add(QuestVariableCondition(
                    quest, "::numChildrenAdopted_var", many ? CompareOperator.GreaterThan : CompareOperator.EqualTo, 1));
                // The five cities are home 1-5 in HearthFires' order; every homestead and Creation Club house is above them.
                var last = home == KidsHomeLines.Length - 1;
                info.Conditions.Add(QuestVariableCondition(
                    quest, "::currentHome_var", last ? CompareOperator.GreaterThan : CompareOperator.EqualTo, last ? 5 : home + 1));
                info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
                AddResponses(info, KidsHomeLines[home]);
                topic.Responses.Add(info);
            }
        }
    }
}
