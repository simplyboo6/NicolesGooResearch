using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's Ring, batch B6 (docs/spec/quests/nicoles-ring.md "NFF paths"): the Elope forcegreet (a package on Nicole's alias copying vanilla's
// post-wedding forcegreet 07D3A8, its topic and the four lines) and the two Divorce lines the quest script has her say. Every INFO has GetIsID
// Nicole, which also makes VoiceManifest voice it.
internal static partial class Dialogue
{
    internal const string MarriageElopeScript = "TIF_GooBelt_MarriageElope";

    // The marriage state the forcegreet waits for (GooBelt_NicoleMarriageScript.StateEloped).
    internal const float MarriageStateEloped = 4;

    internal static readonly string[] MarriageElopeLines =
    [
        "That was rather sudden. I'm not complaining.",
        "But I still want what I asked for. Give me your hand.",
        "This one is just for us.",
        "There. It's sealed now. There's no clasp to look for.",
    ];

    // Property name on the marriage script, topic, INFO, topic and INFO editor ID stems and line.
    internal static readonly (string Property, FormKey Topic, FormKey Info, string EditorId, string Line)[] MarriageDivorceLines =
    [
        ("DivorceLineOne", FormIds.DivorceLineOneTopic, FormIds.DivorceLineOneInfo, "DivorceLineOne", "Then it's over. Hold out your hand."),
        ("DivorceLineTwo", FormIds.DivorceLineTwoTopic, FormIds.DivorceLineTwoInfo, "DivorceLineTwo",
            "The ring comes off. My collar stays, and so do my decisions about everything else."),
    ];

    // Returns the Elope branch for the quest's view. The topic is a blocking branch's topic like the vanilla greeting's 02E118; the package
    // runs it when the quest's state is "eloped".
    private static DialogBranch BuildMarriageElope(SkyrimMod mod, SkyrimMod skyrim, Quest quest, Npc nicole, QuestAlias nicoleAlias)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(FormIds.ElopeTopic);
        topic.EditorID = "GooBelt_NicoleElopeTopic";
        topic.Version2 = 3;
        topic.Priority = 50;
        topic.Quest = new FormLinkNullable<IQuestGetter>(quest.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";

        var branch = mod.DialogBranches.AddNew().WithFormKey(FormIds.ElopeBranch);
        branch.EditorID = "GooBelt_NicoleElopeBranch";
        branch.Quest = new FormLink<IQuestGetter>(quest.FormKey);
        branch.StartingTopic = new FormLinkNullable<IDialogTopicGetter>(topic.FormKey);
        branch.Category = DialogBranch.CategoryType.Player;
        branch.Flags = DialogBranch.Flag.Blocking;
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        // Goodbye closes the conversation once the lines are said: nothing is left to choose.
        var info = NewNicoleInfo(mod, topic, FormIds.ElopeInfo, "GooBelt_NicoleElopeInfo", nicole, goodbye: true, MarriageElopeLines);
        info.Conditions.Add(MarriageVariableCondition(MarriageStateVariable, CompareOperator.EqualTo, MarriageStateEloped));
        AttachFragment(info, MarriageElopeScript, BuildHelpers.ObjectProperty("Marriage", FormIds.NicoleMarriageQuest));
        topic.Responses.Add(info);

        var package = Packages.BuildElopeForcegreet(mod, skyrim, FormIds.ElopeTopic, MarriageVariableCondition(MarriageStateVariable, CompareOperator.EqualTo, MarriageStateEloped));
        nicoleAlias.PackageData.Add(new FormLink<IPackageGetter>(package.FormKey));
        return branch;
    }

    private static void BuildMarriageDivorceLines(SkyrimMod mod, Quest quest, Npc nicole, ScriptEntry marriageScript)
    {
        foreach (var (property, topicKey, infoKey, name, line) in MarriageDivorceLines)
        {
            var topic = mod.DialogTopics.AddNew().WithFormKey(topicKey);
            topic.EditorID = $"GooBelt_Nicole{name}Topic";
            topic.Version2 = 3;
            topic.Priority = 50;
            topic.Quest = new FormLinkNullable<IQuestGetter>(quest.FormKey);
            topic.Category = DialogTopic.CategoryEnum.Misc;
            topic.Subtype = DialogTopic.SubtypeEnum.Custom;
            topic.SubtypeName = "CUST";
            var info = NewNicoleInfo(mod, topic, infoKey, $"GooBelt_Nicole{name}Info", nicole, goodbye: false, line);
            topic.Responses.Add(info);
            marriageScript.Properties.Add(BuildHelpers.ObjectProperty(property, topicKey));
        }
    }
}
