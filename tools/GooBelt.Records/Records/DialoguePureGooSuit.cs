using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Pure Goo Suit dialogue (docs/spec/quests/the-pure-goo-suit.md): the offer on the "What are you wearing, by the way?" topic, the
// quest's own topics, and Nicole's line in vanilla's follower-dismiss topic. Shares the helpers of Dialogue.cs.
internal static partial class Dialogue
{
    private const string PureGooSuitStartScript = "TIF_GooBelt_PureGooSuitStart";
    private const string PureGooSuitResumeScript = "TIF_GooBelt_PureGooSuitResume";
    private const string PureGooSuitTestScript = "TIF_GooBelt_PureGooSuitTest";
    private const string PureGooSuitCompleteScript = "TIF_GooBelt_PureGooSuitComplete";
    private const string PureGooSuitFollowScript = "TIF_GooBelt_PureGooSuitFollow";
    private const string PureGooSuitDismissScript = "TIF_GooBelt_NicoleDismiss";

    // The wearing topic gains the offer as its first INFO (the four existing lines plus a fifth). The original INFO, kept so its FormID
    // stays, now shows only while the quest runs before stage 70; at stage 70 she changes into the Red suit and the topic is retired.
    private static void BuildPureGooSuitOffer(SkyrimMod mod, Quest main, Npc nicole, DialogTopic wearing, DialogBranch wearingBranch)
    {
        var original = wearing.Responses.Single();
        original.Conditions.Add(QuestRunningCondition(FormIds.PureGooSuitQuest, 1));
        original.Conditions.Add(StageCondition(FormIds.PureGooSuitQuest, CompareOperator.LessThan, 70));

        var offer = NewInfo(mod, wearing, FormIds.PureGooSuitOfferInfo, "GooBelt_PureGooSuitOfferInfo");
        offer.Conditions.Add(StageCondition(main.FormKey, CompareOperator.GreaterThanOrEqualTo, 70));
        offer.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        offer.Conditions.Add(StageCondition(FormIds.PureGooBeltQuest, CompareOperator.GreaterThanOrEqualTo, 100));
        // GetQuestRunning, not the stage, so a quest stopped by the wait timeout offers again.
        offer.Conditions.Add(QuestRunningCondition(FormIds.PureGooSuitQuest, 0));
        offer.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(offer, [.. original.Responses.Select(response => response.Text.String ?? string.Empty), "Could we go on a little adventure together to test it?"]);
        wearing.Responses.Insert(0, offer);

        var okay = NewChoiceTopic(mod, main, wearingBranch, FormIds.PureGooSuitOkayTopic, "GooBelt_PureGooSuitOkayTopic", "Okay");
        var later = NewChoiceTopic(mod, main, wearingBranch, FormIds.PureGooSuitMaybeLaterTopic, "GooBelt_PureGooSuitMaybeLaterTopic", "Maybe later");
        offer.LinkTo.Add(new FormLink<IDialogTopicGetter>(okay.FormKey));
        offer.LinkTo.Add(new FormLink<IDialogTopicGetter>(later.FormKey));

        var okayInfo = NewInfo(mod, okay, FormIds.PureGooSuitOkayInfo, "GooBelt_PureGooSuitOkayInfo");
        okayInfo.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        okayInfo.Conditions.Add(QuestRunningCondition(FormIds.PureGooSuitQuest, 0));
        okayInfo.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(okayInfo, "Let's see what this suit can do.");
        // The line is spoken before the quest tries to start; the fragment shows the notification when no ruin can be picked.
        AttachFragment(okayInfo, PureGooSuitStartScript, BuildHelpers.ObjectProperty("PureGooSuit", FormIds.PureGooSuitQuest));
        okay.Responses.Add(okayInfo);

        var laterInfo = NewInfo(mod, later, FormIds.PureGooSuitMaybeLaterInfo, "GooBelt_PureGooSuitMaybeLaterInfo");
        laterInfo.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        laterInfo.Conditions.Add(QuestRunningCondition(FormIds.PureGooSuitQuest, 0));
        laterInfo.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(laterInfo, "Suit yourself. I'll be here when you're ready.");
        later.Responses.Add(laterInfo);
    }

    // The quest's own topics, each from a quest objective that points at Nicole, and Nicole's INFO in the vanilla dismiss topic.
    private static IReadOnlyList<DialogBranch> BuildPureGooSuitDialogue(SkyrimMod mod, SkyrimMod skyrim, Quest suit, Npc nicole)
    {
        // Only offered while she waits at the ruin (companion state 2); the state replaces AddEvolutionTopic's stage test.
        var carryOn = AddEvolutionTopic(
            mod, suit, nicole, FormIds.PureGooSuitCarryOnTopic, FormIds.PureGooSuitCarryOnInfo, FormIds.PureGooSuitCarryOnBranch,
            "GooBelt_PureGooSuitCarryOn", "Let's carry on.", stage: 10, PureGooSuitResumeScript, goodbye: true,
            "Lead the way.");
        var carryOnInfo = mod.DialogTopics.Single(topic => topic.FormKey == FormIds.PureGooSuitCarryOnTopic).Responses.Single();
        carryOnInfo.Conditions.RemoveAll(condition => condition.Data is GetStageConditionData);
        carryOnInfo.Conditions.Add(GlobalCondition(FormIds.PureGooSuitCompanionState, CompareOperator.EqualTo, PureGooSuit.StateWait));

        var test = AddEvolutionTopic(
            mod, suit, nicole, FormIds.PureGooSuitTestTopic, FormIds.PureGooSuitTestInfo, FormIds.PureGooSuitTestBranch,
            "GooBelt_PureGooSuitTest", "How did the test go?", stage: 50, PureGooSuitTestScript, goodbye: true,
            "Fairly well. It kept me safe from the traps, but without any armor it's no use.",
            "I'm going to head home and do some research. Why don't you come visit in a few days?");

        var research = AddEvolutionTopic(
            mod, suit, nicole, FormIds.PureGooSuitResearchTopic, FormIds.PureGooSuitResearchInfo, FormIds.PureGooSuitResearchBranch,
            "GooBelt_PureGooSuitResearch", "How's the research going?", stage: 60, fragmentScript: null, goodbye: false,
            "Well, but quicker with fewer interruptions.");

        var newSuit = AddEvolutionTopic(
            mod, suit, nicole, FormIds.PureGooSuitNewSuitTopic, FormIds.PureGooSuitNewSuitInfo, FormIds.PureGooSuitNewSuitBranch,
            "GooBelt_PureGooSuitNewSuit", "I like the new suit. Red suits you.", stage: 70, PureGooSuitCompleteScript, goodbye: false,
            "Thank you. It's not just pretty, though. It's armored and enchantable.",
            "But I couldn't convince the goo to be anything other than a restraint.",
            "You can craft it yourself by working some ebony into the Soul-Goo, with flowers for the color.",
            "I really enjoyed our little adventure. Would you let me join you for a bit longer?");
        var newSuitInfo = mod.DialogTopics.Single(topic => topic.FormKey == FormIds.PureGooSuitNewSuitTopic).Responses.Single();

        var ofCourse = NewChoiceTopic(mod, suit, newSuit, FormIds.PureGooSuitOfCourseTopic, "GooBelt_PureGooSuitOfCourseTopic", "Of course.");
        var later = NewChoiceTopic(mod, suit, newSuit, FormIds.PureGooSuitNewSuitLaterTopic, "GooBelt_PureGooSuitNewSuitLaterTopic", "Maybe later.");
        newSuitInfo.LinkTo.Add(new FormLink<IDialogTopicGetter>(ofCourse.FormKey));
        newSuitInfo.LinkTo.Add(new FormLink<IDialogTopicGetter>(later.FormKey));

        // Vanilla's recruit fragment calls SetFollower only when the player has no follower, so the two INFOs split on the count.
        var follow = NewInfo(mod, ofCourse, FormIds.PureGooSuitOfCourseFollowInfo, "GooBelt_PureGooSuitOfCourseFollowInfo");
        follow.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        follow.Conditions.Add(GlobalCondition(GameForms.PlayerFollowerCount, CompareOperator.EqualTo, 0));
        follow.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(follow, "I'd love to. Exploring with you is always a joy.");
        AttachFragment(follow, PureGooSuitFollowScript, BuildHelpers.ObjectProperty("DialogueFollower", GameForms.DialogueFollowerQuest));
        ofCourse.Responses.Add(follow);

        var busy = NewInfo(mod, ofCourse, FormIds.PureGooSuitOfCourseBusyInfo, "GooBelt_PureGooSuitOfCourseBusyInfo");
        busy.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        busy.Conditions.Add(GlobalCondition(GameForms.PlayerFollowerCount, CompareOperator.EqualTo, 1));
        busy.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(busy, "You already have someone with you. Come and find me when you're on your own.");
        ofCourse.Responses.Add(busy);

        var laterInfo = NewInfo(mod, later, FormIds.PureGooSuitNewSuitLaterInfo, "GooBelt_PureGooSuitNewSuitLaterInfo");
        laterInfo.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        laterInfo.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(laterInfo, "Suit yourself. I'll be here when you're ready.");
        later.Responses.Add(laterInfo);

        BuildNicoleDismiss(mod, skyrim, nicole);
        return [carryOn, test, research, newSuit];
    }

    // Overrides vanilla's DialogueFollowerDismissTopic with one INFO of ours and none of Skyrim's, Dawnguard's or Dragonborn's.
    // It has no previous-INFO link, so it is ordered ahead of the generic INFO 07A1EA (as Dragonborn's Onmund override is).
    private static void BuildNicoleDismiss(SkyrimMod mod, SkyrimMod skyrim, Npc nicole)
    {
        var source = skyrim.DialogTopics.SingleOrDefault(topic => topic.FormKey == GameForms.DialogueFollowerDismissTopic)
            ?? throw new InvalidDataException("Skyrim.esm is missing the DialogueFollowerDismissTopic.");
        var topic = source.DeepCopy();
        // DeepCopy carries Skyrim's 18 INFOs; the override must hold only ours.
        topic.Responses.Clear();
        // The header of the winning override (Dragonborn.esm, probed 2026-11-18): Dawnguard's and Dragonborn's are 7 / 145.
        topic.Version2 = 7;
        topic.Unknown = 145;

        var info = NewInfo(mod, topic, FormIds.PureGooSuitDismissInfo, "GooBelt_PureGooSuitDismissInfo");
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Conditions.Add(FactionCondition(GameForms.CurrentFollowerFaction));
        info.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(info, "I'll be back at the farm doing research if you need me. Be safe.");
        // The generic INFO 07A1EA's fragment: DismissFollower(0, 0) unless she is already in DismissedFollowerFaction.
        AttachFragment(
            info,
            PureGooSuitDismissScript,
            BuildHelpers.ObjectProperty("pDialogueFollower", GameForms.DialogueFollowerQuest),
            BuildHelpers.ObjectProperty("DismissedFollowerFaction", GameForms.DismissedFollowerFaction));
        topic.Responses.Add(info);
        mod.DialogTopics.Add(topic);
    }

    private static ConditionFloat QuestRunningCondition(FormKey quest, float value)
    {
        var data = new GetQuestRunningConditionData();
        data.Quest = new FormLinkOrIndex<IQuestGetter>(data, quest);
        return new ConditionFloat { Data = data, CompareOperator = CompareOperator.EqualTo, ComparisonValue = value };
    }
}
