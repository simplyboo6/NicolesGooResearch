using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using static GooBelt.Records.BuildHelpers;
using static GooBelt.Records.Conditions;

namespace GooBelt.Records;

// Dwemer Control dialogue (docs/spec/quests/dwemer-control.md): the post-suit research INFO on Goo Protection and the
// found-first "Something dug under my skin..." topic on the hidden manager quest.
internal static partial class Dialogue
{
    public static void BuildDwemerControl(SkyrimMod mod, Quest manager, Quest visible, Npc nicole)
    {
        BuildDwemerResearchInfo(mod, nicole);
        BuildDwemerFoundFirst(mod, manager, nicole);
    }

    private static void BuildDwemerResearchInfo(SkyrimMod mod, Npc nicole)
    {
        var topic = mod.DialogTopics.Single(candidate => candidate.FormKey == FormIds.NicoleResearchTopic);
        var info = NewInfo(mod, topic, FormIds.DwemerResearchInfo, "GooBelt_DwemerResearchInfo");
        // The visible quest starts only after The Pure Goo Suit, from this question; it is ordered ahead of the Evolution
        // offer so a console jump that leaves Goo Evolution at 0 still offers the post-suit question.
        info.Conditions.Add(StageCondition(FormIds.GooProtectionQuest, CompareOperator.GreaterThanOrEqualTo, 70));
        info.Conditions.Add(StageCondition(FormIds.PureGooSuitQuest, CompareOperator.GreaterThanOrEqualTo, 100));
        info.Conditions.Add(GlobalCondition(FormIds.DwemerImplantFound, CompareOperator.EqualTo, 0));
        info.Conditions.Add(PlayerItemCountCondition(FormIds.ImplantInventory, CompareOperator.EqualTo, 0));
        info.Conditions.Add(PlayerItemCountCondition(FormIds.ImplantRendered, CompareOperator.EqualTo, 0));
        info.Conditions.Add(QuestRunningCondition(FormIds.DwemerControlQuest, 0));
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(info,
            "I've completed the goals I initially set out to do.",
            "There's still much unknown about the goo, such as where it came from.",
            "For now, though, I'm happy to let that mystery lie unsolved.",
            "I once found an old tome that reported the Dwemer tried different ways to get the Snow Elves to submit to them.",
            "The tome pointed to Alftand. Perhaps there's something interesting there?");
        AttachFragment(info, "TIF_GooBelt_DwemerResearch");
        topic.Responses.Insert(0, info);
    }

    private static void BuildDwemerFoundFirst(SkyrimMod mod, Quest manager, Npc nicole)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.DwemerImplantTopic);
        topic.EditorID = "GooBelt_DwemerImplantTopic";
        topic.Version2 = 3;
        topic.Name = "Something dug under my skin...";
        topic.Quest = new FormLinkNullable<IQuestGetter>(manager.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        topic.Priority = 70;
        var branch = AddBranch(mod, manager, topic, FormIds.DwemerImplantBranch, "GooBelt_DwemerImplantBranch");
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var info = NewInfo(mod, topic, FormIds.DwemerImplantInfo, "GooBelt_DwemerImplantInfo");
        // Available from Goo Protection stage 70 so an implant found or equipped early can be discussed; it never starts
        // the visible quest.
        info.Conditions.Add(StageCondition(FormIds.GooProtectionQuest, CompareOperator.GreaterThanOrEqualTo, 70));
        info.Conditions.Add(GlobalCondition(FormIds.DwemerImplantFound, CompareOperator.EqualTo, 1));
        info.Conditions.Add(GlobalCondition(FormIds.DwemerImplantDiscussed, CompareOperator.EqualTo, 0));
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Conditions.Add(StageCondition(FormIds.DwemerControlQuest, CompareOperator.NotEqualTo, 100));
        info.Flags = new DialogResponseFlags { Flags = 0 };
        AddResponses(info,
            "It seems the Dwemer did try other methods to control the Snow Elves.",
            "I'm not sure how you can remove it. If you even can.",
            "At least it doesn't seem to be hurting you.",
            "It's completely fascinating, but hard to study something I can't reach.",
            "I'm sorry I can't be more help.");
        AttachFragment(info, "TIF_GooBelt_DwemerImplant",
            ObjectProperty("DwemerImplantDiscussed", FormIds.DwemerImplantDiscussed));
        topic.Responses.Add(info);

        CreateView(mod, manager, FormIds.DwemerControlView, "GooBelt_DwemerControlView", branch);
    }
}
