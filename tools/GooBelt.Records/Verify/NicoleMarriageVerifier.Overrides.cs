using System.Text.RegularExpressions;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's Ring batch B3a: the overrides of the vanilla and HearthFires marriage topics, and the farmhouse choice. The expectations are written
// out here independently of Records/NicoleMarriageOverrides.cs: literal FormIDs, header values, lines, conditions as text and fragment
// properties, from docs/nicoles-ring-probes.md and the HearthFires.esm / Dragonborn.esm / Skyrim.esm re-read of 2026-11-24.
//
// Batch B3b adds the FIN hello, cooking and goodbye, the kidnapping (BanditAttack2) and skeever INFOs to the same table, and her own "How are the
// kids?" topic in BYOHRelationshipAdoption (VerifyKidsTopic).
//
// What is asserted for every override: the topic is a record of the vanilla or HearthFires plugin with the winning header, holds exactly one INFO,
// that INFO is ours (FormID 000A20 + its slot), has GetIsID Nicole first and then exactly the vanilla INFO's conditions without its voice type,
// at least one response of legal length, the vanilla flags, the links, and the fragment script with exactly its properties.
internal static partial class NicoleMarriageVerifier
{
    private static readonly ModKey HearthFires = ModKey.FromNameAndExtension("HearthFires.esm");
    private static readonly ModKey Dawnguard = ModKey.FromNameAndExtension("Dawnguard.esm");
    private static readonly ModKey Dragonborn = ModKey.FromNameAndExtension("Dragonborn.esm");

    private const string Fin = "Skyrim.esm:021382";
    private const string Wedding = "Skyrim.esm:07404E";
    private const string BreakUp = "Skyrim.esm:07431B";
    private const string AdoptionFaction = "HearthFires.esm:0042B0";
    private const string Adoptable = "HearthFires.esm:004291";
    private const string CcHouses = "HearthFires.esm:000DDB";
    private const string HousePurchase = "Skyrim.esm:0A7B33";
    private const string FinBlockingBranch = "Skyrim.esm:02E436";
    private const string FinMoveBranch = "Skyrim.esm:0C57FF";
    private const string AdoptionBranch = "HearthFires.esm:003F71";
    private const string Farmhouse = "GooBelt.esp:000A10";
    private const string BanditAttack2 = "HearthFires.esm:0008A8";
    private const string SkeeverInfestation = "HearthFires.esm:010A44";
    private const string Adoption = "HearthFires.esm:0042B4";
    private const string FoodMarriageMeal = "Skyrim.esm:0CD614";
    private const string KidnapRescueScript = "TIF_GooBelt_MarriageKidnapRescued";

    private const string Alias0 = "GetIsAliasRef 0 == 1";
    // Our marriage quest's Nicole alias (MarriageNicoleAliasId): GetIsAliasRef reads the alias of the quest that owns the INFO's topic.
    private const string NicoleAlias = "GetIsAliasRef 1 == 1";
    private const string NoChildOnPlayer = "GetInFaction " + AdoptionFaction + " == 0 OR" + PlayerRunOn;

    private const string HouseLine = "Then I'll move my things there. Some of my notes may come with me. Most of them.";
    private const string MoveLine = "I'll get everything ready and meet you there, my love.";

    // The ring lines, in the order the greeting speaks them.
    private static readonly string[] RingLines =
    [
        "Give me your hand. Maramal's ring is for everyone else.",
        "This one is just for us.",
        "There. It's sealed now. There's no clasp to look for.",
        "Married. It feels less like an experiment than I thought it would. Where are we living, then?",
    ];

    private sealed record OverrideInfo(
        int Slot,
        string EditorId,
        string[] Lines,
        DialogResponses.Flag Flags,
        string[] Conditions,
        string[] Links,
        string? Script,
        bool OnBegin,
        string[] Properties,
        float ResetHours = 0);

    // Header exactly as the winning plugin has it; Category and Subtype are Topic/Custom unless it is a hello or goodbye topic (Misc).
    private sealed record OverrideTopic(
        string Key,
        string? EditorId,
        string Name,
        string Quest,
        string? Branch,
        float Priority,
        ushort Version2,
        int Unknown,
        OverrideInfo Info,
        bool IsHello = false,
        bool IsGoodbye = false);

    // The topics' vanilla INFO lists of links, in HearthFires' order.
    private static readonly string[] CcWeddingTopics =
    [
        "C58", "C57", "C56", "C43", "C42", "C1D", "BD9", "BD8", "BCB", "BC4", "BC1", "B7D", "B7C", "B7B", "B7A", "B79", "B78", "B77", "B76", "B75",
    ];

    private static readonly string[] CcMoveTopics =
    [
        "B60", "B5F", "B56", "B53", "B52", "B50", "B4E", "B4C", "B4B", "A1A", "A16", "A15", "A0A", "A07", "9F9", "9F4", "9EF", "9EE", "9B9", "9AD",
    ];

    private static readonly string[] CcNames =
    [
        "Tundra Homestead", "Myrwatch", "Shadowfoot Sanctum", "Nchuanthumz", "Hendraheim", "Gallows Hall", "Bloodchill Manor", "Dead Man's Dread",
        string.Empty, "Goldenhills Plantation",
    ];

    private static string SkyrimId(string id) => $"Skyrim.esm:{id.PadLeft(6, '0')}";

    private static string HearthId(string id) => $"HearthFires.esm:{id.PadLeft(6, '0')}";

    private static string Property(string name, string key, int alias) => $"{name}={key}#{alias}";

    private static string Object(string name, string key) => $"{name}={key}";

    private static string Var(string quest, string variable, string op, int value, bool or = false) =>
        $"GetVMQuestVariable {quest} {variable} {op} {value}{(or ? " OR" : string.Empty)}";

    // The 28 wedding house topics, never 0C57DF (vanilla's spouse-house topic).
    private static string[] WeddingGreetingLinks()
    {
        var links = new List<string>
        {
            SkyrimId("C57E5"), SkyrimId("C57E3"), SkyrimId("C57E2"), SkyrimId("C57E1"), SkyrimId("C57E0"),
            HearthId("3D6E"), HearthId("3D6F"), HearthId("3D70"),
        };
        links.AddRange(CcWeddingTopics.Select(HearthId));
        return [.. links];
    }

    // The city and homestead families: label, wedding and move topics, FIN alias, the move-later "current home" value, and the three headers.
    private sealed record House(
        string Label, string WeddingId, string WeddingEditorId, string WeddingName, ushort WeddingVersion2, int WeddingUnknown,
        string MoveId, string MoveEditorId, string MoveName, ushort MoveVersion2, int MoveUnknown, int Alias, int Home, int Slot, bool Homestead);

    private static readonly House[] Houses =
    [
        new("Whiterun", "C57E0", "RelationshipMarriageWeddingWhiterunHouse", "We could live in my house in Whiterun.", 6, 165,
            "C57E8", "RelationshipMarriageFINWhiterunHouse", "Breezehome, my house in Whiterun.", 5, 156, 4, 5, 11, false),
        new("Riften", "C57E1", "RelationshipMarriageWeddingRiftenHouse", "I have a house in Riften.", 6, 150,
            "C57E9", "RelationshipMarriageFINRiftenHouse", "Honeyside, my house in Riften.", 5, 151, 8, 4, 12, false),
        new("Markarth", "C57E2", "RelationshipMarriageWeddingMarkarthHouse", "My house in Markarth would be perfect.", 6, 165,
            "C57EA", "RelationshipMarriageFINMarkarthHouse", "Vlindrel Hall, my house in Markarth.", 5, 159, 5, 3, 13, false),
        new("Windhelm", "C57E3", "RelationshipMarriageWeddingHouseWindhelm", "How about my house in Windhelm?", 6, 158,
            "C57EB", "RelationshipMarriageFINWindhelmHouse", "Hjerim, my house in Windhelm.", 5, 152, 6, 2, 14, false),
        new("Solitude", "C57E5", "RelationshipMarriageWeddingHouseSolitude", "Let's live in my house in Solitude.", 6, 162,
            "C57ED", "RelationshipMarriageFINSolitudeHouse", "Proudspire Manor, my house in Solitude.", 5, 162, 7, 1, 15, false),
        new("Falkreath", "3D6E", "RelationshipMarriageWeddingFalkreathHouse", "How about my house in Falkreath?", 4, 147,
            "3D6B", "RelationshipMarriageFINFalkreathHouse", "Lakeview Manor, my house in Falkreath.", 5, 133, 14, 6, 16, true),
        new("Hjaalmarch", "3D6F", "RelationshipMarriageWeddingHjaalmarchHouse", "We could live in my house in Hjaalmarch.", 4, 156,
            "3D6C", "RelationshipMarriageFINHjaalmarchHouse", "Windstad Manor, my house in Hjaalmarch.", 5, 135, 16, 7, 17, true),
        new("Pale", "3D70", "RelationshipMarriageWeddingPaleHouse", "I have a house in the Pale.", 4, 137,
            "3D6D", "RelationshipMarriageFINPaleHouse", "Heljarchen Hall, my house in the Pale.", 5, 127, 15, 8, 18, true),
    ];

    private static IEnumerable<OverrideTopic> BuildOverrideTable()
    {
        const string hello = "Skyrim.esm:074793";
        yield return new(SkyrimId("26AF5"), null, string.Empty, hello, null, 50, 2, 50,
            new(0, "GooBelt_MarriageCourtingEngagedInfo",
                ["Have you spoken to Maramal yet? I've already planned what to wear. Within limits."], 0,
                [IsNicole, $"GetStageDone {hello} 30 == 0", $"GetStageDone {hello} 20 == 1", Alias0], [], null, false, [], 0.49988556f),
            IsHello: true);
        yield return new(SkyrimId("26AF5"), null, string.Empty, hello, null, 50, 2, 50,
            new(1, "GooBelt_MarriageCourtingBookedInfo", ["I'll see you at the temple. Try not to be late; I keep careful records."], 0,
                [IsNicole, "IsInDialogueWithPlayer == 1", $"GetStageDone {hello} 100 == 0", $"GetStageDone {Wedding} 10 == 0",
                    $"GetStageDone {hello} 30 == 1", Alias0], [], null, false, [], 0.49988556f),
            IsHello: true);

        const string blockingTopic = "Skyrim.esm:075CA1";
        yield return new(blockingTopic, "RelationshipMarriageWeddingSceneBlockingTopic", string.Empty, Wedding, "Skyrim.esm:075CBF", 90, 2, 102,
            new(2, "GooBelt_MarriageBlockingWeddingDayInfo",
                ["I never pictured this in a temple. I pictured it in a laboratory, frankly. This is better."], DialogResponses.Flag.Goodbye,
                [IsNicole, $"GetStageDone {Wedding} 10 == 1", $"GetStageDone {Wedding} 150 == 0", "GetInCell Skyrim.esm:016BD7 == 1", Alias0],
                [], null, false, []));
        yield return new(blockingTopic, "RelationshipMarriageWeddingSceneBlockingTopic", string.Empty, Wedding, "Skyrim.esm:075CBF", 90, 2, 102,
            new(3, "GooBelt_MarriageBlockingWalkedOutInfo", ["You asked me. Remember that. Just go."], DialogResponses.Flag.Goodbye,
                [IsNicole, $"GetStageDone {Wedding} 10 == 1", $"GetStageDone {Wedding} 150 == 1", Alias0], [], null, false, []));

        const string breakUpBranch = "Skyrim.esm:07431E";
        yield return new(SkyrimId("74315"), "RelationshipMarriageBreakUpBlockingTopic", string.Empty, BreakUp, breakUpBranch, 50, 1, 97,
            new(4, "GooBelt_MarriageBreakUpBlockingInfo", ["You left me at the temple. I don't know what to say to you."], 0,
                [IsNicole, $"GetStage {BreakUp} == 0", Alias0], [SkyrimId("74314"), SkyrimId("74313")], null, false, []));
        yield return new(SkyrimId("74314"), "RelationshipMarriageBreakUpReconcile", "It was a mistake. Can we start over?", BreakUp, breakUpBranch, 50, 5, 138,
            new(5, "GooBelt_MarriageBreakUpReconcileInfo", ["All right. Because it's you, we'll try again."], DialogResponses.Flag.Goodbye,
                [IsNicole, Alias0], [], "TIF_GooBelt_MarriageReconcile", false, []));
        yield return new(SkyrimId("74313"), "RelationshipMarriageBreakUpHurtful", "I never loved you, anyway.", BreakUp, breakUpBranch, 50, 4, 124,
            new(6, "GooBelt_MarriageBreakUpHurtfulInfo", ["Then get out of my sight."], DialogResponses.Flag.Goodbye,
                [IsNicole, Alias0], [], "TIF_GooBelt_MarriageHurtful", false,
                [Object("Marriage", "GooBelt.esp:000A05"), Object("pDialogueFollower", "Skyrim.esm:0750BA"),
                    Object("CurrentFollowerFaction", "Skyrim.esm:05C84E"), Object("PotentialFollowerFaction", "Skyrim.esm:05C84D"),
                    Object("NicoleHouseFaction", "GooBelt.esp:000854")]));

        yield return new(SkyrimId("2E118"), "RelationshipMarriagePostWeddingLoveInterestBlockingTopic",
            "RelationshipMarriagePostWeddingLoveInterestBlockingTopic", Fin, FinBlockingBranch, 90, 11, 199,
            new(7, "GooBelt_MarriagePostWeddingInfo", [RingLines[0]], DialogResponses.Flag.InvisibleContinue,
                [IsNicole, $"GetStageDone {Wedding} 100 == 1", $"GetStageDone {Wedding} 200 == 0", $"GetStageDone {Fin} 10 == 0", Alias0,
                    NoChildOnPlayer],
                [PostWeddingChain[0].Topic], "TIF_GooBelt_MarriageGreeting", true,
                [Object("Marriage", "GooBelt.esp:000A05")]));
        yield return new(HearthId("3D71"), "RelationshipMarriageCeremonyPostLoveInterestBlockingWithAdoptionTopic", string.Empty, Fin, AdoptionBranch, 50, 1, 136,
            new(8, "GooBelt_MarriagePostWeddingChildrenInfo", [RingLines[0]], DialogResponses.Flag.InvisibleContinue,
                [IsNicole, "GetInFaction " + AdoptionFaction + " == 1" + PlayerRunOn, $"GetStageDone {Wedding} 100 == 1",
                    $"GetStageDone {Wedding} 200 == 0", $"GetStageDone {Fin} 10 == 0", Alias0],
                [ChildrenChain[0].Topic], "TIF_GooBelt_MarriageGreeting", true, [Object("Marriage", "GooBelt.esp:000A05")]));
        yield return new(HearthId("3D72"), "RelationshipMarriageAdoptionLimiterTopic", string.Empty, Fin, AdoptionBranch, 50, 2, 107,
            new(9, "GooBelt_MarriageAdoptionLimiterInfo", ["But you have children. We'll need somewhere with room for all of us."], 0,
                [IsNicole, Alias0], WeddingGreetingLinks(), null, false, []));

        foreach (var house in Houses)
        {
            var owns = house.Homestead
                ? Var(Adoptable, $"::BYOHAdoption_PlayerOwns_BYOH{house.Label}_var", ">=", 1)
                : Var(HousePurchase, $"::{house.Label}HouseVar_var", ">=", 1);
            var bedroom = house.Homestead
                ? Var(Adoptable, $"::BYOHAdoption_HasChildBedroom_BYOH{house.Label}_var", "==", 1, or: true)
                : Var(Adoptable, $"::BYOHAdoption_HasChildBedroom_{house.Label}_var", "==", 1, or: true);
            // The cities test the bedroom before the no-child faction; the homesteads the other way round.
            string[] pair = house.Homestead ? [NoChildOnPlayer, bedroom] : [bedroom, NoChildOnPlayer];
            yield return new(
                house.Homestead ? HearthId(house.WeddingId) : SkyrimId(house.WeddingId), house.WeddingEditorId, house.WeddingName, Fin, FinBlockingBranch, 50,
                house.WeddingVersion2, house.WeddingUnknown,
                new(house.Slot, $"GooBelt_MarriageWedding{house.Label}Info", [HouseLine], DialogResponses.Flag.Goodbye,
                    [IsNicole, Alias0, owns, .. pair], [], "TIF_GooBelt_MarriageWeddingHouse", false, [Property("House", Fin, house.Alias)]));
        }

        for (var number = 1; number <= 20; number++)
        {
            var name = number <= CcNames.Length && CcNames[number - 1].Length > 0 ? $"We could live in {CcNames[number - 1]}." : string.Empty;
            yield return new(
                HearthId(CcWeddingTopics[number - 1]), $"RelationshipMarriageWeddingCCHouseTopic{number:00}", name, Fin, FinBlockingBranch, 50, CcVersion(number), 0,
                new(18 + number, $"GooBelt_MarriageWeddingCcHouse{number:00}Info", [HouseLine], DialogResponses.Flag.Goodbye,
                    [IsNicole, Alias0, Var(CcHouses, $"PlayerOwns_CCHouse{number:00}", ">=", 1), NoChildOnPlayer,
                        Var(CcHouses, $"HasChildBedroom_CCHouse{number:00}", "==", 1, or: true)],
                    [], "TIF_GooBelt_MarriageWeddingHouse", false, [Property("House", Fin, 16 + number)]));
        }

        const string home = "::SpouseCurrentHome_var";
        foreach (var house in Houses)
        {
            var current = Var(Fin, home, "!=", house.Home);
            var owns = house.Homestead
                ? Var(Adoptable, $"::BYOHAdoption_PlayerOwns_BYOH{house.Label}_var", ">=", 1)
                : Var(HousePurchase, $"::{house.Label}HouseVar_var", ">=", 1);
            var bedroom = house.Homestead
                ? Var(Adoptable, $"::BYOHAdoption_HasChildBedroom_BYOH{house.Label}_var", "==", 1, or: true)
                : Var(Adoptable, $"::BYOHAdoption_HasChildBedroom_{house.Label}_var", "==", 1, or: true);
            // Solitude's INFO tests the alias before the ownership.
            string[] middle = house.Label == "Solitude" ? [Alias0, owns] : [owns, Alias0];
            yield return new(
                house.Homestead ? HearthId(house.MoveId) : SkyrimId(house.MoveId), house.MoveEditorId, house.MoveName, Fin, FinMoveBranch, 50,
                house.MoveVersion2, house.MoveUnknown,
                new(house.Slot + 30, $"GooBelt_MarriageMove{house.Label}Info", [MoveLine], 0,
                    [IsNicole, current, .. middle, NoChildOnPlayer, bedroom], [], "TIF_GooBelt_MarriageMoveHouse", false,
                    [Property("House", Fin, house.Alias)]));
        }

        for (var number = 1; number <= 20; number++)
        {
            var name = number <= CcNames.Length && CcNames[number - 1].Length > 0 ? $"{CcNames[number - 1]}." : string.Empty;
            yield return new(
                HearthId(CcMoveTopics[number - 1]), $"RelationshipMarriageFINCCHouseTopic{number:00}", name, Fin, FinMoveBranch, 50, CcVersion(number), 0,
                new(48 + number, $"GooBelt_MarriageMoveCcHouse{number:00}Info", [MoveLine], 0,
                    [IsNicole, Var(Fin, home, "!=", 100 + number), Var(CcHouses, $"PlayerOwns_CCHouse{number:00}", ">=", 1), Alias0, NoChildOnPlayer,
                        Var(CcHouses, $"HasChildBedroom_CCHouse{number:00}", "==", 1, or: true)],
                    [], "TIF_GooBelt_MarriageMoveHouse", false, [Property("House", Fin, 16 + number)]));
        }

        const string byohMultiple = "::BYOHAdoption_HasChildBedroom_Multiple_var";
        const string noChildOnSpeaker = "GetInFaction " + AdoptionFaction + " == 0 OR";
        yield return new(SkyrimId("C57EE"), "RelationshipMarriageFINHouseChoiceTopic", "I'd like us to move somewhere else.", Fin, FinMoveBranch, 50, 6, 161,
            new(39, "GooBelt_MarriageMoveChoiceInfo", ["Oh? Where would you like us to go?"], 0,
                [IsNicole,
                    Var(Adoptable, "::BYOHAdoption_PlayerOwnsAnyHouse_var", "==", 1, or: true),
                    Var(CcHouses, "PlayerOwns_AnyCCHouse", "==", 1),
                    Alias0,
                    noChildOnSpeaker,
                    Var(Adoptable, byohMultiple, "==", 1, or: true),
                    Var(CcHouses, "HasChildBedroom_Multiple", "==", 1, or: true),
                    Var(Adoptable, "::BYOHAdoption_HasChildBedroom_Any_var", "==", 1),
                    noChildOnSpeaker,
                    Var(Adoptable, byohMultiple, "==", 1, or: true),
                    Var(CcHouses, "HasChildBedroom_Multiple", "==", 1, or: true),
                    Var(CcHouses, "HasChildBedroom_Any", "==", 1, or: true)],
                [SkyrimId("C57ED"), SkyrimId("C57EB"), SkyrimId("C57EA"), SkyrimId("C57E9"), SkyrimId("C57E8"),
                    HearthId("3D6B"), HearthId("3D6C"), HearthId("3D6D"), .. CcMoveTopics.Select(HearthId)], null, false, []));

        // Batch B3b. FIN hello 02137B: the two plain greetings only (the store announcements stay vanilla's); none for the store topic 0D0651.
        yield return new(SkyrimId("2137B"), null, string.Empty, Fin, null, 50, 1, 50,
            new(69, "GooBelt_MarriageHelloGreetingInfo", ["Hello, my love. Back from another adventure, I see."], 0, [IsNicole, Alias0], [], null, false, [],
                0.49988556f),
            IsHello: true);
        yield return new(SkyrimId("2137B"), null, string.Empty, Fin, null, 50, 1, 50,
            new(70, "GooBelt_MarriageHelloAskInfo", ["Yes, my love? What do you need?"], 0, [IsNicole, Alias0], [], null, false, []),
            IsHello: true);
        yield return new(SkyrimId("C6446"), "RelationshipMarriageFINCookingTopic", "Would you mind cooking something for me?", Fin, "Skyrim.esm:0C646F", 40, 4, 144,
            new(71, "GooBelt_MarriageCookingInfo",
                ["I cook the way I run experiments: precisely, and with no complaints accepted. Here. Another tomorrow."], 0, [IsNicole, Alias0], [],
                "TIF_GooBelt_MarriageCooking", false, [Object("FoodMarriageMeal", FoodMarriageMeal)], 24));
        yield return new(SkyrimId("C57DE"), null, string.Empty, Fin, null, 50, 1, 40,
            new(72, "GooBelt_MarriageGoodbyeInfo", ["Be careful out there, my love."], 0, [IsNicole, Alias0], [], null, false, []),
            IsGoodbye: true);

        // BanditAttack2's spouse topic 000884: 0008A2-0008A5. The first line is not vanilla's text; 0008A4 says 000973's shared line.
        const string kidnapTopic = "HearthFires.esm:000884";
        const string captured = $"GetStageDone {BanditAttack2} 10 == 1";
        const string notRescued = $"GetStageDone {BanditAttack2} 100 == 0";
        const string spouse = "GetIsAliasRef 19 == 1";
        yield return new(kidnapTopic, "BYOHHouseBanditAttack2SpouseTopic", "Let's get out of here.", BanditAttack2, "HearthFires.esm:0008B1", 50, 3, 129,
            new(73, "GooBelt_MarriageKidnappedGetOutInfo", ["Please, let's get out of here."], DialogResponses.Flag.Goodbye,
                [IsNicole, spouse, captured, $"GetStageDone {BanditAttack2} 100 == 1", "GetInCurrentLocAlias 13 == 1"], [], null, false, []));
        yield return new(kidnapTopic, "BYOHHouseBanditAttack2SpouseTopic", "Let's get out of here.", BanditAttack2, "HearthFires.esm:0008B1", 50, 3, 129,
            new(74, "GooBelt_MarriageKidnappedKnewInfo", ["I knew you'd come for me!"], DialogResponses.Flag.Goodbye,
                [IsNicole, spouse, captured, notRescued, "IsInDialogueWithPlayer == 0"], [], null, false, []));
        yield return new(kidnapTopic, "BYOHHouseBanditAttack2SpouseTopic", "Let's get out of here.", BanditAttack2, "HearthFires.esm:0008B1", 50, 3, 129,
            new(75, "GooBelt_MarriageKidnappedFreedInfo", ["I knew you'd come for me!"], DialogResponses.Flag.Goodbye,
                [IsNicole, spouse, captured, notRescued, "GetRestrained == 0"], [], KidnapRescueScript, false, []));
        yield return new(kidnapTopic, "BYOHHouseBanditAttack2SpouseTopic", "Let's get out of here.", BanditAttack2, "HearthFires.esm:0008B1", 50, 3, 129,
            new(76, "GooBelt_MarriageKidnappedRestrainedInfo", ["I'm so glad to see you. Let's go home."], DialogResponses.Flag.Goodbye,
                [IsNicole, spouse, "GetRestrained == 1", captured, notRescued, "IsInDialogueWithPlayer == 1"], [], KidnapRescueScript, true, []));

        // The skeever hello 000887: 0008A7 has no alias test, so ours adds only GetIsID Nicole to its location and married-faction tests.
        yield return new(HearthId("887"), null, string.Empty, SkeeverInfestation, null, 50, 0, 50,
            new(77, "GooBelt_MarriageSkeeversInfo",
                ["Could you look in the basement? Something is scratching down there, and it isn't my research."], 0,
                [IsNicole, "GetInCurrentLocAlias 3 == 1", $"GetInFaction {PlayerMarriedFaction} == 1"], [], null, false, [], 3.999817f),
            IsHello: true);
    }

    // HearthFires' header versions of the Creation Club topics: house 01 is 2, 02-08 and 10 are 3, the others 0.
    private static ushort CcVersion(int number) => number == 1 ? (ushort)2 : number is >= 2 and <= 8 or 10 ? (ushort)3 : (ushort)0;

    private static string Describe(ScriptObjectProperty property) =>
        property.Alias >= 0 && property.Alias != short.MaxValue
            ? $"{property.Name}={property.Object.FormKey.ModKey.FileName}:{property.Object.FormKey.ID:X6}#{property.Alias}"
            : $"{property.Name}={property.Object.FormKey.ModKey.FileName}:{property.Object.FormKey.ID:X6}";

    private static void VerifyOverrides(VerificationContext context, string repoRoot, FormKey nicole)
    {
        var mod = context.Mod;
        var table = BuildOverrideTable().ToList();
        context.Check("the override table covers 76 INFOs in 70 topics (the courting and the wedding blocking topics hold two each, the FIN hello two, "
            + "the kidnapping four)",
            table.Count == 76 && table.Select(entry => entry.Key).Distinct().Count() == 70);
        context.Check("the override INFO slots are 0 to 77 but the retired 10 and 40, each once, as MarriageInfoSlot says (78-89 are the kids topic's)",
            table.Select(entry => entry.Info.Slot).Order().SequenceEqual(Enumerable.Range(0, 78).Where(slot => slot is not (10 or 40))));

        VerifyMasters(context);

        // The Pure Goo Suit's dismiss topic override (05C80C) is verified by PureGooSuitVerifier.
        var overrides = mod.DialogTopics.Where(topic => topic.FormKey.ModKey != GooBelt && topic.FormKey != new FormKey(Skyrim, 0x05C80C)).ToList();
        context.Check("the plugin overrides exactly 70 vanilla and HearthFires topics for the marriage, besides the dismiss topic", overrides.Count == 70);
        // 0C57DF and 0C57E7 are vanilla's "move into the spouse's own house" topics: their fragments would give the player her farmhouse, so
        // she never offers them. Nothing of ours overrides either, and no INFO of ours links to either.
        context.Check("the plugin does not override 0C57DF (RelationshipMarriageWeddingSpouseHouse) or 0C57E7 (RelationshipMarriageFINSpouseHouse)",
            mod.DialogTopics.All(topic => Describe(topic.FormKey) != SkyrimId("C57DF") && Describe(topic.FormKey) != SkyrimId("C57E7")));
        context.Check("no INFO of ours links to 0C57DF or 0C57E7",
            mod.DialogTopics.SelectMany(topic => topic.Responses).SelectMany(info => info.LinkTo)
                .All(link => Describe(link.FormKey) != SkyrimId("C57DF") && Describe(link.FormKey) != SkyrimId("C57E7")));
        var moveChoice = overrides.SingleOrDefault(topic => Describe(topic.FormKey) == SkyrimId("C57EE"))?.Responses.SingleOrDefault();
        context.Check("Nicole's 0C57EE INFO links to the 28 move destinations and not to 0C57E7",
            moveChoice is not null && moveChoice.LinkTo.Count == 28 && moveChoice.LinkTo.All(link => Describe(link.FormKey) != SkyrimId("C57E7")));
        context.Check("no vanilla topic is overridden twice", overrides.Select(topic => topic.FormKey).Distinct().Count() == overrides.Count);
        context.Check("the overridden topics are exactly the marriage topics of the table",
            overrides.Select(topic => Describe(topic.FormKey)).Order(StringComparer.Ordinal)
                .SequenceEqual(table.Select(entry => entry.Key).Distinct().Order(StringComparer.Ordinal)));
        context.Check("every override holds only our INFOs (no INFO of Skyrim, Dawnguard, Dragonborn or HearthFires)",
            overrides.SelectMany(topic => topic.Responses).All(info => info.FormKey.ModKey == GooBelt));
        context.Check("every override holds one to four INFOs, as the table says",
            overrides.All(topic => topic.Responses.Count == table.Count(entry => entry.Key == Describe(topic.FormKey))));

        foreach (var expected in table)
        {
            VerifyOverride(context, overrides, expected, nicole);
        }

        VerifyChildrenVariant(context, overrides);
        VerifyForceGreetChains(context, nicole);
        VerifyKidsTopic(context, nicole);
        VerifyFarmhouse(context, nicole, repoRoot);
        VerifyOverrideScripts(context, repoRoot);
        VerifyVowLine(context, repoRoot);
    }

    private static string Describe(FormKey key) => $"{key.ModKey.FileName}:{key.ID:X6}";

    private static readonly Lazy<HashSet<string>> OverrideKeys = new(() => BuildOverrideTable().Select(entry => entry.Key).ToHashSet(StringComparer.Ordinal));

    /// <summary>True for the 70 vanilla and HearthFires marriage topics Nicole's Ring overrides; the older verifiers' "only override" checks skip them.</summary>
    internal static bool IsMarriageOverride(FormKey key) => OverrideKeys.Value.Contains(Describe(key));

    private static void VerifyMasters(VerificationContext context)
    {
        var masters = context.Mod.ModHeader.MasterReferences.Select(reference => reference.Master).ToList();
        var index = masters.IndexOf(HearthFires);
        context.Check("HearthFires.esm is a master, between Dawnguard.esm and Dragonborn.esm",
            index > 0 && masters[index - 1] == Dawnguard && masters[index + 1] == Dragonborn);
        context.Check("the master list is Skyrim, Dawnguard, HearthFires, Dragonborn first (the SEQ's master byte counts it)",
            masters.Take(4).SequenceEqual([Skyrim, Dawnguard, HearthFires, Dragonborn]) && masters.Count == 9);
    }

    private static void VerifyOverride(VerificationContext context, List<DialogTopic> overrides, OverrideTopic expected, FormKey nicole)
    {
        var topic = overrides.SingleOrDefault(candidate => Describe(candidate.FormKey) == expected.Key);
        var label = $"override {expected.Key} ({expected.EditorId ?? "no EditorID"}) INFO {expected.Info.EditorId}";
        if (topic is null)
        {
            context.Check($"{label}: the topic exists", false);
            return;
        }

        context.Check($"{label}: the topic header matches the winning one (EditorID, prompt, quest, branch, priority, Version2 {expected.Version2}, Unknown {expected.Unknown})",
            topic.EditorID == expected.EditorId
            && (topic.Name?.String ?? string.Empty) == expected.Name
            && Describe(topic.Quest.FormKey) == expected.Quest
            && (topic.Branch.IsNull ? null : Describe(topic.Branch.FormKey)) == expected.Branch
            && topic.Priority == expected.Priority
            && topic.Version2 == expected.Version2 && topic.Unknown == expected.Unknown);
        context.Check($"{label}: the topic is {(expected.IsHello ? "Misc/HELO" : expected.IsGoodbye ? "Misc/GBYE" : "Topic/CUST")} with no topic flags",
            expected.IsHello
                ? topic.Category == DialogTopic.CategoryEnum.Misc && topic.Subtype == DialogTopic.SubtypeEnum.Hello && topic.SubtypeName.Type == "HELO"
                : expected.IsGoodbye
                    ? topic.Category == DialogTopic.CategoryEnum.Misc && topic.Subtype == DialogTopic.SubtypeEnum.Goodbye && topic.SubtypeName.Type == "GBYE"
                    : topic.Category == DialogTopic.CategoryEnum.Topic && topic.Subtype == DialogTopic.SubtypeEnum.Custom && topic.SubtypeName.Type == "CUST");
        context.Check($"{label}: prompt is at most {MaxPromptLength} characters", (topic.Name?.String ?? string.Empty).Length <= MaxPromptLength);

        var info = topic.Responses.SingleOrDefault(candidate => candidate.EditorID == expected.Info.EditorId);
        if (info is null)
        {
            context.Check($"{label}: the INFO exists", false);
            return;
        }

        context.Check($"{label}: is FormID 000A{0x20 + expected.Info.Slot:X2}", info.FormKey == new FormKey(GooBelt, (uint)(0xA20 + expected.Info.Slot)));
        context.Check($"{label}: says exactly its {expected.Info.Lines.Length} line(s), numbered in order",
            info.Responses.Select(response => response.Text.String).SequenceEqual(expected.Info.Lines)
            && info.Responses.Select(response => (int)response.ResponseNumber).SequenceEqual(Enumerable.Range(1, expected.Info.Lines.Length)));
        context.Check($"{label}: every line is 1 to {MaxLineLength} characters",
            info.Responses.All(response => (response.Text.String ?? string.Empty).Length is > 0 and <= MaxLineLength));
        context.Check($"{label}: has the flags {expected.Info.Flags}", (info.Flags?.Flags ?? 0) == expected.Info.Flags);
        context.Check($"{label}: has the reset field {expected.Info.ResetHours}", (info.Flags?.ResetHours ?? 0) == expected.Info.ResetHours);
        context.Check($"{label}: has exactly the conditions [{string.Join("; ", expected.Info.Conditions)}]",
            info.Conditions.Select(condition => Describe(condition, nicole)).SequenceEqual(expected.Info.Conditions));
        context.Check($"{label}: has no voice-type condition and speaks for no one but Nicole",
            info.Conditions.All(condition => condition.Data is not IGetIsVoiceTypeConditionDataGetter) && info.Speaker.IsNull && info.Topic.IsNull);
        context.Check($"{label}: links to exactly [{string.Join(", ", expected.Info.Links)}]",
            info.LinkTo.Select(link => Describe(link.FormKey)).SequenceEqual(expected.Info.Links));

        if (expected.Info.Script is null)
        {
            context.Check($"{label}: has no fragment", info.VirtualMachineAdapter is null);
            return;
        }

        var adapter = info.VirtualMachineAdapter as IDialogResponsesAdapterGetter;
        var script = adapter?.Scripts.SingleOrDefault();
        var fragments = adapter?.ScriptFragments;
        context.Check($"{label}: runs {expected.Info.Script}.Fragment_0 {(expected.Info.OnBegin ? "when the line starts" : "at the end of the line")}",
            script?.Name == expected.Info.Script && fragments?.FileName == expected.Info.Script
            && (expected.Info.OnBegin
                ? fragments.OnBegin?.FragmentName == "Fragment_0" && fragments.OnEnd is null
                : fragments.OnEnd?.FragmentName == "Fragment_0" && fragments.OnBegin is null));
        var properties = script?.Properties.OfType<ScriptObjectProperty>().Select(Describe).ToList() ?? [];
        context.Check($"{label}: fragment properties are exactly [{string.Join(", ", expected.Info.Properties)}]",
            script?.Properties.Count == expected.Info.Properties.Length && properties.SequenceEqual(expected.Info.Properties));
    }

    // The children variant: 003D72 offers every house but the player's own and not our farmhouse choice; the farmhouse choice is offered by the
    // end of 02E118's chain alone, last (the chains themselves: VerifyForceGreetChains).
    private static void VerifyChildrenVariant(VerificationContext context, List<DialogTopic> overrides)
    {
        DialogResponses? Only(string key) => overrides.SingleOrDefault(topic => Describe(topic.FormKey) == key)?.Responses.SingleOrDefault();
        var chain = Only(HearthId("3D71"));
        var limiter = Only(HearthId("3D72"));
        context.Check("the children variant's 003D72 does not offer the farmhouse choice or 0C57DF",
            limiter is not null && limiter.LinkTo.Count == 28
            && limiter.LinkTo.All(link => Describe(link.FormKey) != Farmhouse && Describe(link.FormKey) != SkyrimId("C57DF")));
        context.Check("the children variant's 003D71 is conditioned on the player having a child",
            chain is not null && chain.Conditions.Any(condition => condition.Data is IGetInFactionConditionDataGetter faction
                && faction.Faction.Link.FormKey == new FormKey(HearthFires, 0x42B0) && condition is IConditionFloatGetter { ComparisonValue: 1 }));
    }

    // "How are the kids?": our own topic and top-level branch in BYOHRelationshipAdoption (a quest of HearthFires.esm, written as records of this
    // plugin), with one INFO per prompt and home. Conditions follow Kallax's (location alias, spouse alias, child count) plus the home slot, then
    // GetIsID Nicole; the prompt is on the INFO, the flags are 0 and there is no fragment.
    private static void VerifyKidsTopic(VerificationContext context, FormKey nicole)
    {
        var mod = context.Mod;
        var topic = mod.DialogTopics.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, 0xA7A));
        context.Check("the kids topic 000A7A is GooBelt_NicoleAskKidsTopic: a Topic/CUST record of this plugin in BYOHRelationshipAdoption 0042B4, priority 30, "
            + "no name, so it is not one of the overridden vanilla topics",
            topic?.EditorID == "GooBelt_NicoleAskKidsTopic" && Describe(topic.Quest.FormKey) == Adoption && topic.Priority == 30
            && string.IsNullOrEmpty(topic.Name?.String) && topic.Category == DialogTopic.CategoryEnum.Topic
            && topic.Subtype == DialogTopic.SubtypeEnum.Custom && topic.SubtypeName.Type == "CUST" && topic.FormKey.ModKey == GooBelt);
        var branch = mod.DialogBranches.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, 0xA7B));
        context.Check("the kids branch 000A7B is a top-level player branch of BYOHRelationshipAdoption starting at the kids topic, and the topic names it",
            branch?.EditorID == "GooBelt_NicoleAskKidsBranch" && Describe(branch.Quest.FormKey) == Adoption && branch.Category == DialogBranch.CategoryType.Player
            && branch.Flags == DialogBranch.Flag.TopLevel && branch.StartingTopic.FormKeyNullable == new FormKey(GooBelt, 0xA7A)
            && topic?.Branch.FormKeyNullable == branch.FormKey);
        context.Check("the plugin has no other topic or branch in BYOHRelationshipAdoption",
            mod.DialogTopics.Count(candidate => Describe(candidate.Quest.FormKey) == Adoption) == 1
            && mod.DialogBranches.Count(candidate => Describe(candidate.Quest.FormKey) == Adoption) == 1);
        if (topic is null)
        {
            return;
        }

        string[] labels = ["Solitude", "Windhelm", "Markarth", "Riften", "Whiterun", "Homestead"];
        string[] lines =
        [
            "They're well. Solitude is safe, and the libraries keep them busy.",
            "Well enough. There's history in every stone here for them to learn.",
            "They're fine, though I worry. Between the Forsworn and the mines, I keep them close.",
            "Fine, my love, though I keep an eye on their pockets. Riften teaches bad habits.",
            "Happy. Plenty of children to play with and plenty of sunshine.",
            "Wonderful. Fresh air, open space, and room for them to explore.",
        ];
        context.Check("the kids topic holds exactly twelve INFOs, 000A6E-000A79, in slot order", topic.Responses.Count == 12);
        var index = 0;
        foreach (var many in new[] { false, true })
        {
            for (var home = 0; home < 6; home++)
            {
                var slot = 78 + (many ? 6 : 0) + home;
                var info = topic.Responses.ElementAtOrDefault(index++);
                var label = $"kids INFO {slot:X2} ({(many ? "many" : "one")} child, {labels[home]})";
                var homeCondition = home == 5
                    ? Var(Adoption, "::currentHome_var", ">", 5)
                    : Var(Adoption, "::currentHome_var", "==", home + 1);
                string[] conditions =
                [
                    "GetInCurrentLocAlias 24 == 1",
                    "GetIsAliasRef 1 == 1",
                    Var(Adoption, "::numChildrenAdopted_var", many ? ">" : "==", 1),
                    homeCondition,
                    IsNicole,
                ];
                context.Check($"{label}: is FormID 000A{0x20 + slot:X2}, GooBelt_MarriageKids{(many ? "Many" : "One")}{labels[home]}Info",
                    info?.FormKey == new FormKey(GooBelt, (uint)(0xA20 + slot))
                    && info.EditorID == $"GooBelt_MarriageKids{(many ? "Many" : "One")}{labels[home]}Info");
                if (info is null)
                {
                    continue;
                }

                context.Check($"{label}: prompt is vanilla 008772's, at most {MaxPromptLength} characters",
                    info.Prompt?.String == (many ? "How are the kids?" : "How's <Alias.ShortName=Child1> doing?")
                    && (info.Prompt?.String ?? string.Empty).Length <= MaxPromptLength);
                context.Check($"{label}: says exactly the spec's line for the home",
                    info.Responses.Select(response => response.Text.String).SequenceEqual([lines[home]])
                    && info.Responses.Select(response => (int)response.ResponseNumber).SequenceEqual([1]));
                context.Check($"{label}: has exactly the conditions [{string.Join("; ", conditions)}]",
                    info.Conditions.Select(condition => Describe(condition, nicole)).SequenceEqual(conditions));
                context.Check($"{label}: has flags 0, no reset, no links, no fragment, no speaker and no voice-type condition",
                    (info.Flags?.Flags ?? 0) == 0 && (info.Flags?.ResetHours ?? 0) == 0 && info.LinkTo.Count == 0 && info.VirtualMachineAdapter is null
                    && info.Speaker.IsNull && info.Topic.IsNull && info.Conditions.All(condition => condition.Data is not IGetIsVoiceTypeConditionDataGetter));
            }
        }
    }

    private static void VerifyFarmhouse(VerificationContext context, FormKey nicole, string repoRoot)
    {
        var mod = context.Mod;
        var topic = mod.DialogTopics.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, 0xA10));
        context.Check("the farmhouse topic 000A10 is \"Stay at your farmhouse for now.\" in the marriage quest",
            topic?.EditorID == "GooBelt_NicoleMarriageFarmhouseTopic" && topic.Name?.String == "Stay at your farmhouse for now."
            && topic.Quest.FormKeyNullable == new FormKey(GooBelt, 0xA05));
        var branch = mod.DialogBranches.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, 0xA11));
        context.Check("the farmhouse branch 000A11 is a plain (flags none) player branch starting at the farmhouse topic",
            (branch?.Flags ?? 0) == 0 && branch is not null && branch.Category == DialogBranch.CategoryType.Player
            && branch.StartingTopic.FormKeyNullable == new FormKey(GooBelt, 0xA10) && topic?.Branch.FormKeyNullable == branch.FormKey);
        var info = topic?.Responses.SingleOrDefault();
        context.Check("the farmhouse INFO 000A12 has 02E118's gate (wedding done, FIN stage 10 not done, the love interest, no child) and is a goodbye with the spec's line",
            info?.FormKey == new FormKey(GooBelt, 0xA12) && info.EditorID == "GooBelt_NicoleMarriageFarmhouseInfo"
            && info.Conditions.Select(condition => Describe(condition, nicole)).SequenceEqual(
                [IsNicole, $"GetStageDone {Wedding} 100 == 1", $"GetStageDone {Wedding} 200 == 0", $"GetStageDone {Fin} 10 == 0", NicoleAlias, NoChildOnPlayer])
            && info.Flags?.Flags == DialogResponses.Flag.Goodbye
            && info.Responses.Select(response => response.Text.String).SequenceEqual(["I'll keep the forge warm. Come and find me whenever you like."]));
        var script = (info?.VirtualMachineAdapter as IDialogResponsesAdapterGetter)?.Scripts.SingleOrDefault();
        context.Check("the farmhouse fragment is TIF_GooBelt_MarriageFarmhouse with only FIN = RelationshipMarriageFIN",
            script?.Name == "TIF_GooBelt_MarriageFarmhouse" && script.Properties.OfType<ScriptObjectProperty>().Select(Describe).SequenceEqual([Object("FIN", Fin)])
            && script.Properties.Count == 1);

        var source = ReadScript(repoRoot, "TIF_GooBelt_MarriageFarmhouse");
        context.Check("the farmhouse fragment sets FIN stage 10 only: no MoveSpouse, no other stage",
            source.Contains("FIN.SetStage(10)", StringComparison.Ordinal) && !source.Contains("MoveSpouse", StringComparison.Ordinal)
            && Regex.Matches(source, @"SetStage\(").Count == 1);
        var anyMove = mod.DialogTopics.Where(candidate => candidate.FormKey == new FormKey(GooBelt, 0xA10))
            .SelectMany(candidate => candidate.Responses)
            .Select(candidate => (candidate.VirtualMachineAdapter as IDialogResponsesAdapterGetter)?.Scripts.SingleOrDefault()?.Name)
            .Any(name => name is not null && name.Contains("House", StringComparison.Ordinal));
        context.Check("the farmhouse choice runs none of the house-moving scripts", !anyMove);
    }

    private static string ReadScript(string repoRoot, string name)
    {
        var path = Path.Combine(repoRoot, "Scripts", "Source", $"{name}.psc");
        // Without its comment lines, so a comment cannot satisfy or break a check of what the script does.
        return File.Exists(path)
            ? string.Join('\n', File.ReadAllLines(path).Where(line => !line.TrimStart().StartsWith(';')))
            : string.Empty;
    }

    private static void VerifyOverrideScripts(VerificationContext context, string repoRoot)
    {
        foreach (var name in new[]
        {
            "TIF_GooBelt_MarriageWeddingHouse", "TIF_GooBelt_MarriageMoveHouse",
            "TIF_GooBelt_MarriageReconcile", "TIF_GooBelt_MarriageHurtful", "TIF_GooBelt_MarriageGreeting", "TIF_GooBelt_MarriageFarmhouse",
        })
        {
            var text = ReadScript(repoRoot, name);
            context.Check($"{name}.psc extends TopicInfo with Fragment_0",
                text.Contains($"Scriptname {name} extends TopicInfo", StringComparison.Ordinal)
                && text.Contains("Function Fragment_0(ObjectReference akSpeakerRef)", StringComparison.Ordinal));
        }

        string Body(string name) => ReadScript(repoRoot, name);
        context.Check("the wedding house fragment is vanilla's: stage 10, then MoveSpouse, and no stage 20",
            Body("TIF_GooBelt_MarriageWeddingHouse").Contains("SetStage(10)", StringComparison.Ordinal)
            && Body("TIF_GooBelt_MarriageWeddingHouse").Contains("MoveSpouse(loc_speaker, House)", StringComparison.Ordinal)
            && !Body("TIF_GooBelt_MarriageWeddingHouse").Contains("SetStage(20)", StringComparison.Ordinal));
        context.Check("the move-later fragment sets no stage and moves her to the house",
            !Body("TIF_GooBelt_MarriageMoveHouse").Contains("SetStage", StringComparison.Ordinal)
            && Body("TIF_GooBelt_MarriageMoveHouse").Contains("MoveSpouse(loc_speaker, House)", StringComparison.Ordinal));
        context.Check("the own-house fragments (TIF_GooBelt_MarriageWeddingOwnHouse, TIF_GooBelt_MarriageMoveOwnHouse) are deleted",
            ReadScript(repoRoot, "TIF_GooBelt_MarriageWeddingOwnHouse").Length == 0 && ReadScript(repoRoot, "TIF_GooBelt_MarriageMoveOwnHouse").Length == 0);
        context.Check("the break-up fragments are vanilla's stages 100 and 200; the hurtful one also dismisses her if she follows, removes her from "
            + "PotentialFollowerFaction, removes the player from NicoleHouseFaction and sets the spurned state",
            Body("TIF_GooBelt_MarriageReconcile").Contains("SetStage(100)", StringComparison.Ordinal)
            && Body("TIF_GooBelt_MarriageHurtful").Contains("SetStage(200)", StringComparison.Ordinal)
            && Body("TIF_GooBelt_MarriageHurtful").Contains("DismissFollower(0, 0)", StringComparison.Ordinal)
            && Body("TIF_GooBelt_MarriageHurtful").Contains("IsInFaction(CurrentFollowerFaction)", StringComparison.Ordinal)
            && Body("TIF_GooBelt_MarriageHurtful").Contains("RemoveFromFaction(PotentialFollowerFaction)", StringComparison.Ordinal)
            && Body("TIF_GooBelt_MarriageHurtful").Contains("Game.GetPlayer().RemoveFromFaction(NicoleHouseFaction)", StringComparison.Ordinal)
            && Body("TIF_GooBelt_MarriageHurtful").Contains("SetMarriageState(Marriage.StateSpurned)", StringComparison.Ordinal));
        context.Check("the greeting fragment sets FIN stage 5, the married state and requests the ring lock",
            Body("TIF_GooBelt_MarriageGreeting").Contains("SetStage(5)", StringComparison.Ordinal)
            && Body("TIF_GooBelt_MarriageGreeting").Contains("SetMarriageState(Marriage.StateMarried)", StringComparison.Ordinal)
            && Body("TIF_GooBelt_MarriageGreeting").Contains("Marriage.RequestRingLock()", StringComparison.Ordinal));

        var quest = ReadScript(repoRoot, "GooBelt_NicoleMarriageScript");
        context.Check("RequestRingLock records ringLockPending and arms the shared update (the lock itself is checked by VerifyRingScriptSources)",
            Regex.IsMatch(quest, @"Function RequestRingLock\(\)\s+_ringLockPending = True\s+RegisterForSingleUpdate\(RingLockDelaySeconds\)\s+Debug\.Trace\([^\n]*\)\s+EndFunction"));
        context.Check("the wedding poll is RegisterForSingleUpdate(PollSeconds) with PollSeconds 3.0, armed while the wedding quest runs and stopped when it stops",
            quest.Contains("Float Property PollSeconds = 3.0 AutoReadOnly", StringComparison.Ordinal)
            && quest.Contains("Event OnUpdate()", StringComparison.Ordinal)
            && Regex.IsMatch(quest, @"Function PollWedding\(\)\s+if !WeddingQuest\s+return\s+endif\s+if !WeddingQuest\.IsRunning\(\)[\s\S]*?GetStageDone\(WeddingDoneStage\)[\s\S]*?HandleVowsDone\(\)[\s\S]*?return")
            && Regex.Matches(quest, @"RegisterForSingleUpdate\(PollSeconds\)").Count == 2);
        context.Check("the poll handles stage 10 (the gag warning, then the set) and stage 100 (the set; the re-hire waits for the ring lock) once each",
            quest.Contains("Debug.Notification(\"A gag will block your vows.\")", StringComparison.Ordinal)
            && Regex.IsMatch(quest, @"Function HandleCeremonyStart\(\)[\s\S]*?WornHasKeyword\(GagKeyword\)[\s\S]*?ReapplyNicoleSet\(\)")
            && Regex.IsMatch(quest, @"Function HandleVowsDone\(\)\s+ReapplyNicoleSet\(\)\s+EndFunction")
            && Regex.IsMatch(quest, @"Function RehireAfterWedding\(\)[\s\S]*?loc_followed[\s\S]*?SetFollower\(loc_nicole\)")
            && quest.Contains("_startHandled = True", StringComparison.Ordinal) && quest.Contains("_doneHandled = True", StringComparison.Ordinal)
            && quest.Contains("EquipNicoleSet()", StringComparison.Ordinal));
        context.Check("the hourly tick snapshots IsPlayerTeammate into the followed-before-wedding flag while engaged and before the wedding quest runs or its stage 10 is done, and the rehire clears it",
            Regex.IsMatch(quest, @"Function RecordFollowing\(\)\s+if MarriageState != StateEngaged\s+return\s+endif")
            && Regex.IsMatch(quest, @"if !WeddingQuest \|\| \(!WeddingQuest\.IsRunning\(\) && !WeddingQuest\.GetStageDone\(WeddingStartStage\)\)\s+_followedBeforeWedding = loc_following")
            && !Regex.IsMatch(quest, @"Function RecordFollowing\(\)[\s\S]*?BookedStage[\s\S]*?EndFunction")
            && Regex.IsMatch(quest, @"Function RehireAfterWedding\(\)\s+Bool loc_followed = _followedBeforeWedding\s+(;[^\n]*\s+)?_followedBeforeWedding = False")
            && quest.Contains("Nicole was not following before the wedding; not re-hired", StringComparison.Ordinal)
            && Regex.IsMatch(quest, @"_lastTick = loc_now\s+RecordFollowing\(\)\s+CheckMarriage\(\)\s+if \(_ringLockPending && !_lockingRing\) \|\| \(_divorcePending && !_divorcing\)\s+RegisterForSingleUpdate\(RingLockDelaySeconds\)\s+endif\s+SyncGlobals\(\)\s+ArmWeddingPoll\(\)"));
    }

    // The vow line is voiced for Skyrim.esm's INFO 07478E: the manifest names Skyrim.esm and the committed file sits under it.
    private static void VerifyVowLine(VerificationContext context, string repoRoot)
    {
        var path = Path.Combine(repoRoot, VoiceManifest.ManifestRelativePath);
        var manifest = File.Exists(path) ? File.ReadAllText(path).Replace("\r\n", "\n") : string.Empty;
        context.Check("the voice manifest has the vow line for Skyrim.esm's INFO 07478E: relationsh__0007478e_1.fuz, warm, \"I do. Now and forever.\"",
            manifest.Contains("\"file\": \"relationsh__0007478e_1.fuz\",\n      \"plugin\": \"Skyrim.esm\"", StringComparison.Ordinal)
            && manifest.Contains("\"text\": \"I do. Now and forever.\"", StringComparison.Ordinal)
            && manifest.Contains("\"infoEditorId\": \"GooBelt_MarriageVowInfo\"", StringComparison.Ordinal));
        context.Check("the vow file belongs under Sound/Voice/Skyrim.esm/GooBelt_NicoleVoice, where the engine finds a vanilla INFO's voice",
            VoiceManifest.AudioDirectory(Skyrim) == "assets/sound/voice/Skyrim.esm/GooBelt_NicoleVoice");
    }
}
