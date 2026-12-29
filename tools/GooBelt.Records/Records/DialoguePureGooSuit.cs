using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using static GooBelt.Records.Conditions;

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
    private const string PureGooSuitRemoveScript = "TIF_GooBelt_PureGooSuitRemove";
    private const string PureGooSuitDismissScript = "TIF_GooBelt_NicoleDismiss";
    private const string DismissPrompt = "It's time for us to part ways.";

    // The wearing topic gains the offer as its first INFO (the four existing lines plus a fifth). The original INFO, kept so its FormID
    // stays, now shows only while the quest runs before stage 70; at stage 70 she changes into the Red suit and the topic is retired.
    private static void BuildPureGooSuitOffer(SkyrimMod mod, Quest main, Npc nicole, DialogTopic wearing, DialogBranch wearingBranch) =>
        BuildOffer(
            mod,
            main,
            nicole,
            wearing,
            wearingBranch,
            new OfferSpec(
                OriginalConditions:
                [
                    QuestRunningCondition(FormIds.PureGooSuitQuest, 1),
                    StageCondition(FormIds.PureGooSuitQuest, CompareOperator.LessThan, 70),
                ],
                Prerequisite: StageCondition(main.FormKey, CompareOperator.GreaterThanOrEqualTo, 70),
                ExtraOfferConditions:
                [
                    StageCondition(FormIds.PureGooBeltQuest, CompareOperator.GreaterThanOrEqualTo, 100),
                    // A completed quest is no longer running and stays at stage 100; do not offer the adventure again.
                    StageCondition(FormIds.PureGooSuitQuest, CompareOperator.LessThan, 100),
                    // RecipeUnlocked is set by Complete(); also guards a quest whose stage may have been reset.
                    GlobalCondition(FormIds.SoulGooArmorRecipesUnlocked, CompareOperator.EqualTo, 0),
                ],
                // GetQuestRunning, not the stage, so a quest stopped by the wait timeout offers again.
                Open: () => QuestRunningCondition(FormIds.PureGooSuitQuest, 0),
                OfferLine: "Could we go on a little adventure together to test it?",
                EditorIdPrefix: "GooBelt_PureGooSuit",
                OfferInfo: FormIds.PureGooSuitOfferInfo,
                OkayTopic: FormIds.PureGooSuitOkayTopic,
                MaybeLaterTopic: FormIds.PureGooSuitMaybeLaterTopic,
                MaybeLaterInfo: FormIds.PureGooSuitMaybeLaterInfo,
                RefusedInfo: FormIds.PureGooSuitOkayRestrainedInfo,
                StartInfo: FormIds.PureGooSuitOkayInfo,
                StartInfoSuffix: "OkayInfo",
                StartLines:
                [
                    "Wonderful. You'll need protecting too, so I made you a suit of your own.",
                    "Hold still while I seal you in. Only I can take it off, so don't lose me in there.",
                    "The inner door takes a coral dragon claw, so keep an eye out for one inside.",
                ],
                // The lines are spoken before the quest tries to start; the fragment shows the notification when no ruin can be picked,
                // and locks the spare suit on only once the quest has started.
                StartScript: PureGooSuitStartScript,
                StartScriptProperty: BuildHelpers.ObjectProperty("PureGooSuit", FormIds.PureGooSuitQuest)));

    // The quest's own topics (the test topic is Blocking: Nicole speaks first; the rest are prompts from a quest objective that points at Nicole), and Nicole's INFO in the vanilla dismiss topic.
    private static IReadOnlyList<DialogBranch> BuildPureGooSuitDialogue(SkyrimMod mod, SkyrimMod skyrim, Quest suit, Npc nicole)
    {
        // Only offered while she waits at the ruin (companion state 2); the state replaces AddQuestStageTopic's stage test.
        var carryOn = AddQuestStageTopic(
            mod, suit, nicole,
            new StageTopic(
                FormIds.PureGooSuitCarryOnTopic, FormIds.PureGooSuitCarryOnInfo, FormIds.PureGooSuitCarryOnBranch,
                "GooBelt_PureGooSuitCarryOn", "Let's carry on.", 10,
                ["Lead the way."],
                FragmentScript: PureGooSuitResumeScript,
                Goodbye: true));
        carryOn.Info.Conditions.RemoveAll(condition => condition.Data is GetStageConditionData);
        carryOn.Info.Conditions.Add(GlobalCondition(FormIds.PureGooSuitCompanionState, CompareOperator.EqualTo, PureGooSuit.StateWait));

        var test = AddQuestStageTopic(
            mod, suit, nicole,
            new StageTopic(
                FormIds.PureGooSuitTestTopic, FormIds.PureGooSuitTestInfo, FormIds.PureGooSuitTestBranch,
                "GooBelt_PureGooSuitTest", null, 50,
                ["Well, that went fairly well. It kept us both safe from the traps, but without any armor it's no use.",
                 "Hold still and I'll let you out of yours.",
                 "I'm going to head home and do some research. Why don't you come visit in a few days?"],
                FragmentScript: PureGooSuitTestScript,
                Goodbye: true,
                Blocking: true));

        var research = AddQuestStageTopic(
            mod, suit, nicole,
            new StageTopic(
                FormIds.PureGooSuitResearchTopic, FormIds.PureGooSuitResearchInfo, FormIds.PureGooSuitResearchBranch,
                "GooBelt_PureGooSuitResearch", "How's the research going?", 60,
                ["Well, but quicker with fewer interruptions."]));

        var newSuit = AddQuestStageTopic(
            mod, suit, nicole,
            new StageTopic(
                FormIds.PureGooSuitNewSuitTopic, FormIds.PureGooSuitNewSuitInfo, FormIds.PureGooSuitNewSuitBranch,
                "GooBelt_PureGooSuitNewSuit", "I like the new suit. Red suits you.", 70,
                ["Thank you. It's not just pretty, though. It's armored and enchantable.",
                 "But I couldn't convince the goo to be anything other than a restraint.",
                 "You can craft it yourself by working some ebony into the Soul-Goo, with flowers for the color.",
                 "I really enjoyed our little adventure. Would you let me join you for a bit longer?"],
                FragmentScript: PureGooSuitCompleteScript));

        // The hint on the inner door's key, offered whenever the quest is at stage 10 (the player asks Nicole, wherever she is).
        var clawHint = AddQuestStageTopic(
            mod, suit, nicole,
            new StageTopic(
                FormIds.PureGooSuitClawHintTopic, FormIds.PureGooSuitClawHintInfo, FormIds.PureGooSuitClawHintBranch,
                "GooBelt_PureGooSuitClawHint", "How do we get past the inner door?", 10,
                ["It needs a coral dragon claw. There's usually one in the barrow, past the pillar puzzle.",
                 "If someone's taken it, Birna in Winterhold sells one. Her shop is Birna's Oddments."]));

        var ofCourse = NewChoiceTopic(mod, suit, newSuit.Branch, FormIds.PureGooSuitOfCourseTopic, "GooBelt_PureGooSuitOfCourseTopic", "Of course.");
        var later = NewChoiceTopic(mod, suit, newSuit.Branch, FormIds.PureGooSuitNewSuitLaterTopic, "GooBelt_PureGooSuitNewSuitLaterTopic", "Maybe later.");
        newSuit.Info.LinkTo.Add(new FormLink<IDialogTopicGetter>(ofCourse.FormKey));
        newSuit.Info.LinkTo.Add(new FormLink<IDialogTopicGetter>(later.FormKey));

        // Vanilla's recruit fragment calls SetFollower only when the player has no follower, so the two INFOs split on the count.
        var follow = NewNicoleInfo(mod, ofCourse, FormIds.PureGooSuitOfCourseFollowInfo, "GooBelt_PureGooSuitOfCourseFollowInfo", nicole, goodbye: true, "Let's go.");
        follow.Conditions.Add(GlobalCondition(GameForms.PlayerFollowerCount, CompareOperator.EqualTo, 0));
        AttachFragment(follow, PureGooSuitFollowScript, BuildHelpers.ObjectProperty("DialogueFollower", GameForms.DialogueFollowerQuest));
        ofCourse.Responses.Add(follow);

        var busy = NewNicoleInfo(
            mod, ofCourse, FormIds.PureGooSuitOfCourseBusyInfo, "GooBelt_PureGooSuitOfCourseBusyInfo", nicole, goodbye: true,
            "You already have someone with you. Come and find me when you're on your own.");
        busy.Conditions.Add(GlobalCondition(GameForms.PlayerFollowerCount, CompareOperator.EqualTo, 1));
        ofCourse.Responses.Add(busy);

        var laterInfo = NewNicoleInfo(mod, later, FormIds.PureGooSuitNewSuitLaterInfo, "GooBelt_PureGooSuitNewSuitLaterInfo", nicole, goodbye: true, SuitYourself);
        later.Responses.Add(laterInfo);

        BuildNicoleDismiss(mod, skyrim, nicole);
        return [carryOn.Branch, test.Branch, research.Branch, newSuit.Branch, clawHint.Branch];
    }

    // The fallback for a suit still on the player after the adventure ("Can you get me out of this suit?"). It lives on the Goo
    // Protection quest, which always runs, so it works while The Pure Goo Suit is stopped (the wait timeout). Offered while the
    // player holds any spare piece and the adventure is over: the quest is not running, or has reached stage 60.
    private static DialogBranch BuildPureGooSuitRemoveDialogue(SkyrimMod mod, Quest main, Npc nicole)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.PureGooSuitRemoveTopic);
        topic.EditorID = "GooBelt_PureGooSuitRemoveTopic";
        topic.Version2 = 3;
        topic.Name = "Can you get me out of this suit?";
        topic.Priority = QuestProgressTopicPriority;
        topic.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";

        var info = NewInfo(mod, topic, FormIds.PureGooSuitRemoveInfo, "GooBelt_PureGooSuitRemoveInfo");
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        // Any spare piece in the player's inventory (a rendered device is there exactly while locked), as one OR group, then the
        // adventure-over group.
        FormKey[] pieces = [FormIds.SpareCatsuitRendered, FormIds.SpareGlovesRendered, FormIds.SpareBootsRendered, FormIds.SpareHoodRendered];
        for (var index = 0; index < pieces.Length; index++)
        {
            var condition = PlayerHasItemCondition(pieces[index]);
            if (index < pieces.Length - 1)
            {
                condition.Flags |= Condition.Flag.OR;
            }

            info.Conditions.Add(condition);
        }

        var notRunning = QuestRunningCondition(FormIds.PureGooSuitQuest, 0);
        notRunning.Flags |= Condition.Flag.OR;
        info.Conditions.Add(notRunning);
        info.Conditions.Add(StageCondition(FormIds.PureGooSuitQuest, CompareOperator.GreaterThanOrEqualTo, 60));
        info.Flags = new DialogResponseFlags { Flags = DialogResponses.Flag.Goodbye };
        AddResponses(info, "Of course. Hold still.");
        AttachFragment(info, PureGooSuitRemoveScript, BuildHelpers.ObjectProperty("PureGooSuit", FormIds.PureGooSuitQuest));
        topic.Responses.Add(info);

        var branch = AddBranch(mod, main, topic, FormIds.PureGooSuitRemoveBranch, "GooBelt_PureGooSuitRemoveBranch");
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);
        return branch;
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
        // Skyrim.esm is localized: its strings live in the game's Strings folder or BSAs, which a runner holding only the .esm
        // (CI) lacks, so the copied prompt would read back empty. Set the prompt explicitly and fail when a readable
        // source disagrees, so the record is the same wherever the build runs.
        var sourcePrompt = source.Name?.String;
        if (!string.IsNullOrEmpty(sourcePrompt) && sourcePrompt != DismissPrompt)
        {
            throw new InvalidDataException($"Skyrim.esm's dismiss prompt is '{sourcePrompt}', expected '{DismissPrompt}'.");
        }
        topic.Name = DismissPrompt;
        // The header of the winning override (Dragonborn.esm, probed 2026-11-18): Dawnguard's and Dragonborn's are 7 / 145.
        topic.Version2 = 7;
        topic.Unknown = 145;

        var info = NewInfo(mod, topic, FormIds.PureGooSuitDismissInfo, "GooBelt_PureGooSuitDismissInfo");
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Conditions.Add(InFactionCondition(GameForms.CurrentFollowerFaction));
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

}
