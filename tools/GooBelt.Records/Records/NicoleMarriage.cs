using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using static GooBelt.Records.Conditions;

namespace GooBelt.Records;

// Nicole's Ring, batch B2 (docs/spec/quests/nicoles-ring.md "Relationship timer" and "Proposal"): the hidden GooBelt_NicoleMarriage quest
// (state, flags and the 14-day teammate timer live in its script) and the proposal topic with its three choices. Every INFO has
// GetIsID Nicole, which is also what makes VoiceManifest voice it.
internal static partial class Dialogue
{
    // Alias IDs, shared by the quest, its alias scripts and the script's alias properties.
    internal const int MarriagePlayerAliasId = 0;
    internal const int MarriageNicoleAliasId = 1;

    private const string MarriageProposeScript = "TIF_GooBelt_MarriagePropose";
    private const string MarriageDeclineScript = "TIF_GooBelt_MarriageDecline";

    // The marriage state values the proposal tests (GooBelt_NicoleMarriageScript): 0 none and 1 declined, the two that may propose.
    private const float ProposableStateMax = 1;
    // RelationshipMarriage stage 20 is "agreed to marry" (vanilla's TIF__000CDA0A sets it).
    private const int CourtingAgreedStage = 20;
    // The courting quest's LoveInterest alias.
    private const int CourtingLoveInterestAliasId = 0;

    // The mirrored globals: short, not constant, 0 until the script's first SyncGlobals.
    private static void BuildMarriageGlobals(SkyrimMod mod)
    {
        foreach (var (key, editorId) in new[]
        {
            (FormIds.NicoleMarriageState, "GooBelt_NicoleMarriageState"),
            (FormIds.NicoleProposalReady, "GooBelt_NicoleProposalReady"),
            (FormIds.NicoleRingControls, "GooBelt_NicoleRingControls"),
        })
        {
            var global = new GlobalShort(mod) { EditorID = editorId, Data = 0 };
            global.WithFormKey(key);
            mod.Globals.Add(global);
        }
    }

    private static void BuildNicoleMarriage(SkyrimMod mod, SkyrimMod skyrim, Npc nicole)
    {
        // Priority below DialogueFollower's 50: nothing here competes with the follower topics for a subtype, and a menu topic shows
        // whatever the priority. No name, journal entry or objectives: the courting quest shows the player's tasks.
        var quest = BuildHelpers.NewQuest(
            mod, FormIds.NicoleMarriageQuest, "GooBelt_NicoleMarriage",
            type: Quest.TypeEnum.None, flags: Quest.Flag.StartGameEnabled, priority: 40, nextAliasId: 2);
        quest.Filter = "GooBelt\\";

        var script = BuildHelpers.Script("GooBelt_NicoleMarriageScript");
        script.Properties.Add(BuildHelpers.AliasProperty(FormIds.NicoleMarriageQuest, "NicoleAlias", MarriageNicoleAliasId));
        script.Properties.Add(BuildHelpers.ObjectProperty("PureGooSuit", FormIds.PureGooSuitQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("RelationshipMarriage", GameForms.RelationshipMarriageQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("WeddingQuest", GameForms.RelationshipMarriageWeddingQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("DialogueFollower", GameForms.DialogueFollowerQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("GooProtection", FormIds.GooProtectionQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("GagKeyword", GameForms.ZadDeviousGag));
        script.Properties.Add(BuildHelpers.ObjectProperty("RingInventory", FormIds.NicoleRingInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("RingRendered", FormIds.NicoleRingRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("PlayerMarriedFaction", GameForms.PlayerMarriedFaction));
        script.Properties.Add(BuildHelpers.ObjectProperty("MarriageStateGlobal", FormIds.NicoleMarriageState));
        script.Properties.Add(BuildHelpers.ObjectProperty("ProposalReadyGlobal", FormIds.NicoleProposalReady));
        script.Properties.Add(BuildHelpers.ObjectProperty("RingControlsGlobal", FormIds.NicoleRingControls));
        BuildMarriageGlobals(mod);
        // The device-control menus and barks (batch B5).
        script.Properties.Add(BuildHelpers.ObjectProperty("ControlsMainMsg", FormIds.ControlsMainMsg));
        foreach (var (name, key, _, _) in NicoleControlsMenu.Groups)
        {
            script.Properties.Add(BuildHelpers.ObjectProperty($"Controls{name}Msg", key));
        }

        var adapter = BuildHelpers.QuestAdapter(script);
        adapter.Aliases.Add(
            BuildHelpers.AliasScript(FormIds.NicoleMarriageQuest, "Player", MarriagePlayerAliasId, "GooBelt_NicoleMarriagePlayerAlias"));
        quest.VirtualMachineAdapter = adapter;

        quest.Aliases.Add(BuildHelpers.ForcedReference(MarriagePlayerAliasId, "Player", GameForms.PlayerRef));
        var nicoleAlias = BuildHelpers.NicoleAlias(MarriageNicoleAliasId);
        nicoleAlias.ForcedReference = new FormLinkNullable<IPlacedGetter>(ManualIds.NicoleRef);
        quest.Aliases.Add(nicoleAlias);

        var propose = mod.DialogTopics.AddNew().WithFormKey(FormIds.MarriageProposeTopic);
        propose.EditorID = "GooBelt_NicoleMarriageProposeTopic";
        propose.Version2 = 3;
        propose.Name = "Nicole, will you marry me?";
        propose.Priority = 50;
        propose.Quest = new FormLinkNullable<IQuestGetter>(quest.FormKey);
        propose.Category = DialogTopic.CategoryEnum.Topic;
        propose.Subtype = DialogTopic.SubtypeEnum.Custom;
        propose.SubtypeName = "CUST";
        var branch = AddBranch(mod, quest, propose, FormIds.MarriageProposeBranch, "GooBelt_NicoleMarriageProposeBranch");
        propose.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var accept = NewChoiceTopic(mod, quest, branch, FormIds.MarriageAcceptTopic, "GooBelt_NicoleMarriageAcceptTopic", "I'll wear it. Always.");
        var ringQuestion = NewChoiceTopic(
            mod, quest, branch, FormIds.MarriageRingQuestionTopic, "GooBelt_NicoleMarriageRingQuestionTopic", "What kind of ring never comes off?");
        var decline = NewChoiceTopic(mod, quest, branch, FormIds.MarriageDeclineTopic, "GooBelt_NicoleMarriageDeclineTopic", "I can't promise that.");

        var info = NewNicoleInfo(
            mod, propose, FormIds.MarriageProposeInfo, "GooBelt_NicoleMarriageProposeInfo", nicole, goodbye: false,
            "Marry you? I'd hoped you might ask.",
            "I'll say yes, but I want one thing from you first.",
            "A ring of mine, not the temple's. Once it's on, it stays on.");
        // ProposalReady is 1 once TeammateDays >= 14 (spec "Relationship timer").
        info.Conditions.Add(MarriageGlobalCondition(FormIds.NicoleProposalReady, CompareOperator.EqualTo, 1));
        info.Conditions.Add(MarriageGlobalCondition(FormIds.NicoleMarriageState, CompareOperator.LessThanOrEqualTo, ProposableStateMax));
        info.Conditions.Add(PlayerWearsKeywordCondition(GameForms.ZadDeviousGag, CompareOperator.EqualTo, 0));
        info.Conditions.Add(InFactionCondition(GameForms.PlayerMarriedFaction, 0));
        info.Conditions.Add(PlayerInFactionCondition(GameForms.PlayerMarriedFaction, 0));
        info.Conditions.Add(StageDoneCondition(GameForms.RelationshipMarriageQuest, CourtingAgreedStage, 0));
        info.Conditions.Add(InFactionCondition(GameForms.MarriageExcludedFaction, 0));
        info.LinkTo.Add(new FormLink<IDialogTopicGetter>(accept.FormKey));
        info.LinkTo.Add(new FormLink<IDialogTopicGetter>(ringQuestion.FormKey));
        info.LinkTo.Add(new FormLink<IDialogTopicGetter>(decline.FormKey));
        propose.Responses.Add(info);

        var acceptInfo = NewNicoleInfo(
            mod, accept, FormIds.MarriageAcceptInfo, "GooBelt_NicoleMarriageAcceptInfo", nicole, goodbye: true,
            "Then yes. Speak to Maramal at the Temple of Mara. I'll be there.");
        AttachFragment(
            acceptInfo,
            MarriageProposeScript,
            BuildHelpers.ObjectProperty("Marriage", FormIds.NicoleMarriageQuest),
            BuildHelpers.ObjectProperty("RelationshipMarriage", GameForms.RelationshipMarriageQuest),
            BuildHelpers.AliasProperty(GameForms.RelationshipMarriageQuest, "LoveInterest", CourtingLoveInterestAliasId),
            BuildHelpers.ObjectProperty("PotentialMarriageFaction", GameForms.PotentialMarriageFaction),
            BuildHelpers.ObjectProperty("JobMiscFaction", GameForms.JobMiscFaction),
            BuildHelpers.ObjectProperty("MarriageAskedFaction", GameForms.MarriageAskedFaction),
            BuildHelpers.ObjectProperty("GagKeyword", GameForms.ZadDeviousGag));
        accept.Responses.Add(acceptInfo);

        // Loops back to the other two choices, like the proposal's first line links all three.
        var ringInfo = NewNicoleInfo(
            mod, ringQuestion, FormIds.MarriageRingQuestionInfo, "GooBelt_NicoleMarriageRingQuestionInfo", nicole, goodbye: false,
            "The kind that means something. I'll explain once it's on you, I promise.");
        ringInfo.LinkTo.Add(new FormLink<IDialogTopicGetter>(accept.FormKey));
        ringInfo.LinkTo.Add(new FormLink<IDialogTopicGetter>(decline.FormKey));
        ringQuestion.Responses.Add(ringInfo);

        var declineInfo = NewNicoleInfo(
            mod, decline, FormIds.MarriageDeclineInfo, "GooBelt_NicoleMarriageDeclineInfo", nicole, goodbye: true,
            "Then I can't say yes. Not yet. Ask me again when you can.");
        AttachFragment(declineInfo, MarriageDeclineScript, BuildHelpers.ObjectProperty("Marriage", FormIds.NicoleMarriageQuest));
        decline.Responses.Add(declineInfo);

        // Her post-wedding greeting links to the farmhouse choice, so its branch is in the view too.
        var farmhouseBranch = BuildMarriageFarmhouse(mod, nicole);
        var ringTalkBranch = BuildMarriageRingTalk(mod, quest, nicole);
        var elopeBranches = BuildMarriageElope(mod, skyrim, quest, nicole, nicoleAlias);
        var overrideChainBranches = BuildNicoleMarriageOverrides(mod, nicole);
        CreateView(mod, quest, FormIds.NicoleMarriageView, "GooBelt_NicoleMarriageView", [branch, farmhouseBranch, ringTalkBranch, .. elopeBranches, .. overrideChainBranches]);
        BuildMarriageControlBarks(mod, quest, nicole, script);
        BuildMarriageDivorceLines(mod, quest, nicole, script);
    }

    // GetGlobalValue on one of the quest script's mirrored globals (GooBelt_NicoleMarriageScript.SyncGlobals).
    private static ConditionFloat MarriageGlobalCondition(FormKey global, CompareOperator op, float value) =>
        Conditions.GlobalCondition(global, op, value);

    // GetInFaction on the player (the speaker's own test is InFactionCondition).
    private static ConditionFloat PlayerInFactionCondition(FormKey faction, float value)
    {
        var data = new GetInFactionConditionData
        {
            RunOnType = Condition.RunOnType.Reference,
            Reference = new FormLink<ISkyrimMajorRecordGetter>(GameForms.PlayerRef),
        };
        data.Faction = new FormLinkOrIndex<IFactionGetter>(data, faction);
        return SimpleCondition(data, CompareOperator.EqualTo, value);
    }

    private static ConditionFloat StageDoneCondition(FormKey quest, int stage, float value)
    {
        var data = new GetStageDoneConditionData { Stage = stage };
        data.Quest = new FormLinkOrIndex<IQuestGetter>(data, quest);
        return SimpleCondition(data, CompareOperator.EqualTo, value);
    }
}
