using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using static GooBelt.Records.Conditions;

namespace GooBelt.Records;

// Nicole's Ring, batch B4 (docs/spec/quests/nicoles-ring.md "I really love the ring"): the player topic that explains the ring and unlocks her device
// controls.
internal static partial class Dialogue
{
    private const string MarriageRingLoveScript = "TIF_GooBelt_MarriageRingLove";
    private const string MarriageRingLovePrompt = "I really love the ring.";

    // The married (3) and eloped (4) states of GooBelt_NicoleMarriageScript.
    private const float MarriedStateMin = 3;
    private const float MarriedStateMax = 4;

    internal static readonly string[] MarriageRingLoveLines =
    [
        "I'm glad. It isn't just jewelry, though.",
        "It's bound to the ward in my collar. While you wear it, the collar can't be removed. Not by me, not by anyone.",
        "And everything else I wear is yours to decide. The belts, the cuffs, the suit. All of it.",
        "It's how I'm telling you I trust you completely. I know you'll keep me safe.",
    ];

    // A top-level player topic of its own branch. Returns the branch for the quest's view.
    private static DialogBranch BuildMarriageRingTalk(SkyrimMod mod, Quest quest, Npc nicole)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.MarriageRingLoveTopic);
        topic.EditorID = "GooBelt_NicoleMarriageRingLoveTopic";
        topic.Version2 = 3;
        topic.Name = MarriageRingLovePrompt;
        topic.Priority = 50;
        topic.Quest = new FormLinkNullable<IQuestGetter>(quest.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        var branch = AddBranch(mod, quest, topic, FormIds.MarriageRingLoveBranch, "GooBelt_NicoleMarriageRingLoveBranch");
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var info = NewNicoleInfo(mod, topic, FormIds.MarriageRingLoveInfo, "GooBelt_NicoleMarriageRingLoveInfo", nicole, goodbye: false, MarriageRingLoveLines);
        info.Conditions.Add(MarriageGlobalCondition(FormIds.NicoleMarriageState, CompareOperator.GreaterThanOrEqualTo, MarriedStateMin));
        info.Conditions.Add(MarriageGlobalCondition(FormIds.NicoleMarriageState, CompareOperator.LessThanOrEqualTo, MarriedStateMax));
        // The device is in the player's inventory exactly while it is locked on (GooBelt_Utils.IsDeviceWorn without a keyword counts the same).
        info.Conditions.Add(PlayerHasItemCondition(FormIds.NicoleRingRendered));
        info.Conditions.Add(MarriageGlobalCondition(FormIds.NicoleRingControls, CompareOperator.EqualTo, 0));
        AttachFragment(info, MarriageRingLoveScript, BuildHelpers.ObjectProperty("Marriage", FormIds.NicoleMarriageQuest));
        topic.Responses.Add(info);

        return branch;
    }
}
