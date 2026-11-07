using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

internal static class Dialogue
{
    private const string GuardScript = "TIF_GooBelt_GuardComment";
    private const string WylandriahScript = "TIF_GooBelt_Wylandriah";
    private const string NicoleScript = "TIF_GooBelt_Nicole";
    private const string NicoleEatGooScript = "TIF_GooBelt_NicoleEatGoo";
    private const string NicoleGooDoneScript = "TIF_GooBelt_NicoleGooDone";
    private const string NicoleLaterScript = "TIF_GooBelt_NicoleLater";
    private const string NicoleBraScript = "TIF_GooBelt_NicoleBra";

    public static void Build(
        SkyrimMod mod,
        Quest monitor,
        Quest main,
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
        CreateView(mod, main, FormIds.GooProtectionView, "GooBelt_GooProtectionView", [keyBranch, beltBranch, gooDoneBranch, braBranch, .. loreBranches]);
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
            "I hear Wylandriah in Riften does research into a lot of strange things, perhaps she can help?");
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

    private static DialogBranch BuildNicoleDialogue(SkyrimMod mod, Quest main, Npc nicole)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.NicoleKeyTopic);
        topic.EditorID = "GooBelt_NicoleKeyTopic";
        topic.Version2 = 3;
        topic.Name = "I need a Soul Key.";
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
        AddResponses(info, "One Black Soul Gem and five hundred septims. The gem matters more than the coin.");
        AttachFragment(info, NicoleScript);
        topic.Responses.Add(info);

        return branch;
    }

    private static (DialogBranch Belt, DialogBranch GooDone) BuildNicoleReturnDialogue(SkyrimMod mod, Quest main, Npc nicole)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.NicoleBeltTopic);
        topic.EditorID = "GooBelt_NicoleBeltTopic";
        topic.Version2 = 3;
        topic.Name = "I, err... put on the belt in your journal";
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
            "Or perhaps you just have poor decision making skills.",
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
            "If you give me a black soul gem and 500 gold, I'll craft you a key.");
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
            "How are you doing? It must be lonely out here",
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
            "The goo-infused belt seems to react to plugs and piercings; it gets warmer and resonates slightly.",
            "I'm curious to explore that and maybe strengthen it. Perhaps it could repel other devices in future.",
            "Maybe using a soul gem conduit, or forcing enough exposure.");
        var researchBranch = AddBranch(mod, main, research, FormIds.NicoleResearchBranch, "GooBelt_NicoleResearchBranch");
        research.Branch = new FormLinkNullable<IDialogBranchGetter>(researchBranch.FormKey);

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

        return [checkInBranch, researchBranch, keyLoreBranch];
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
        topic.Name = "Do you know how to make a chastity goo-steel chastity bra to block piercings?";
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
        AddResponses(info, "You already know, it's the same process as the chastity belt.");
        AttachFragment(info, NicoleBraScript);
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

    private static void AttachFragment(DialogResponses info, string scriptName)
    {
        var adapter = new DialogResponsesAdapter { Version = 5, ObjectFormat = 2 };
        adapter.Scripts.Add(BuildHelpers.Script(scriptName));
        adapter.ScriptFragments = new ScriptFragments
        {
            FileName = scriptName,
            OnEnd = new ScriptFragment { ScriptName = scriptName, FragmentName = "Fragment_0" },
        };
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

    private static ConditionFloat StageCondition(FormKey quest, CompareOperator op, float value)
    {
        var data = new GetStageConditionData();
        data.Quest = new FormLinkOrIndex<IQuestGetter>(data, quest);
        return new ConditionFloat { Data = data, CompareOperator = op, ComparisonValue = value };
    }

    private static ConditionFloat SimpleCondition(ConditionData data, CompareOperator op, float value)
    {
        return new ConditionFloat { Data = data, CompareOperator = op, ComparisonValue = value };
    }
}
