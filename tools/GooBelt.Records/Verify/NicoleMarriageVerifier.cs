using System.Globalization;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's Ring batch B2 (docs/spec/quests/nicoles-ring.md "Relationship timer" and "Proposal"): the hidden GooBelt_NicoleMarriage quest and
// the proposal topic; batch B3a adds the overrides of the vanilla and HearthFires marriage topics (NicoleMarriageVerifier.Overrides.cs). Expectations are written out independently of the builder (literal FormIDs, text and conditions as text).
// Vanilla IDs were read from Skyrim.esm on 2026-11-24 (PLAN.md "Nicole's Ring (Phase 5)").
internal static partial class NicoleMarriageVerifier
{
    private const int MaxLineLength = 150;
    private const int MaxPromptLength = 80;
    private static readonly ModKey Skyrim = ModKey.FromNameAndExtension("Skyrim.esm");
    private static readonly ModKey DeviousAssets = ModKey.FromNameAndExtension("Devious Devices - Assets.esm");
    private static readonly ModKey GooBelt = ModKey.FromNameAndExtension("GooBelt.esp");

    // Conditions as text: "<function> <argument> <operator> <value>", on the subject unless "run on" is appended.
    private const string IsNicole = "GetIsID Nicole == 1";
    private const string PlayerRunOn = " run on Reference Skyrim.esm:000014";
    private const string PotentialMarriageFaction = "Skyrim.esm:019809";
    private const string JobMiscFaction = "Skyrim.esm:051599";
    private const string MarriageAskedFaction = "Skyrim.esm:0FF7F3";
    private const string PlayerMarriedFaction = "Skyrim.esm:0C6472";
    private const string MarriageExcludedFaction = "Skyrim.esm:047A01";
    private const string RelationshipMarriage = "Skyrim.esm:074793";

    private static readonly string[] ProposeConditions =
    [
        IsNicole,
        "GetGlobalValue GooBelt.esp:000AC0 == 1",
        "GetGlobalValue GooBelt.esp:000ABF <= 1",
        "WornHasKeyword Devious Devices - Assets.esm:007EB8 == 0" + PlayerRunOn,
        $"GetInFaction {PlayerMarriedFaction} == 0",
        $"GetInFaction {PlayerMarriedFaction} == 0" + PlayerRunOn,
        $"GetStageDone {RelationshipMarriage} 20 == 0",
        $"GetInFaction {MarriageExcludedFaction} == 0",
    ];

    private sealed record Info(uint Id, string EditorId, string[] Lines, DialogResponses.Flag Flags, string[] Conditions, uint[] Links, string? Script);

    private sealed record Topic(uint Id, string EditorId, string Prompt, uint Priority, Info Info);

    private static readonly Topic[] Topics =
    [
        new(0xA06, "GooBelt_NicoleMarriageProposeTopic", "Nicole, will you marry me?", 50,
            new(0xA08, "GooBelt_NicoleMarriageProposeInfo",
                [
                    "Marry you? I'd hoped you might ask.",
                    "I'll say yes, but I want one thing from you first.",
                    "A ring of mine, not the temple's. Once it's on, it stays on.",
                ],
                0, ProposeConditions, [0xA09, 0xA0B, 0xA0D], null)),
        new(0xA09, "GooBelt_NicoleMarriageAcceptTopic", "I'll wear it. Always.", 50,
            new(0xA0A, "GooBelt_NicoleMarriageAcceptInfo", ["Then yes. Speak to Maramal at the Temple of Mara. I'll be there."],
                DialogResponses.Flag.Goodbye, [IsNicole], [], "TIF_GooBelt_MarriagePropose")),
        // The loop: "What kind of ring never comes off?" returns to the two other choices.
        new(0xA0B, "GooBelt_NicoleMarriageRingQuestionTopic", "What kind of ring never comes off?", 50,
            new(0xA0C, "GooBelt_NicoleMarriageRingQuestionInfo", ["The kind that means something. I'll explain once it's on you, I promise."],
                0, [IsNicole], [0xA09, 0xA0D], null)),
        new(0xA0D, "GooBelt_NicoleMarriageDeclineTopic", "I can't promise that.", 50,
            new(0xA0E, "GooBelt_NicoleMarriageDeclineInfo", ["Then I can't say yes. Not yet. Ask me again when you can."],
                DialogResponses.Flag.Goodbye, [IsNicole], [], "TIF_GooBelt_MarriageDecline")),
    ];

    public static void Verify(VerificationContext context, string repoRoot)
    {
        var mod = context.Mod;
        var nicole = mod.Npcs.SingleOrDefault(npc => npc.EditorID == "GooBelt_Nicole");
        var quest = mod.Quests.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, 0xA05));
        context.Check("the marriage quest exists at 000A05 as GooBelt_NicoleMarriage", quest?.EditorID == "GooBelt_NicoleMarriage");
        if (quest is null || nicole is null)
        {
            return;
        }

        context.Check("the marriage quest is start-game-enabled only (not run-once), type None, priority 40 (below DialogueFollower's 50)",
            quest.Flags == Quest.Flag.StartGameEnabled && quest.Type == Quest.TypeEnum.None && quest.Priority == 40);
        context.Check("the marriage quest has no journal: no name, stages or objectives",
            string.IsNullOrEmpty(quest.Name?.String) && quest.Stages.Count == 0 && quest.Objectives.Count == 0);
        VerifyAliasesAndScript(context, quest);

        foreach (var expected in Topics)
        {
            VerifyTopic(context, quest, expected, nicole.FormKey);
        }

        VerifyBranchAndView(context, quest);
        VerifyEveryInfo(context, quest, nicole.FormKey);
        VerifyNicoleRecord(context, nicole);
        VerifyScripts(context, repoRoot);
        VerifyRing(context, quest, nicole.FormKey, repoRoot);
        VerifyMarriageGlobals(context, quest, repoRoot);
        VerifyOverrides(context, repoRoot, nicole.FormKey);
        VerifyNffPaths(context, quest, nicole.FormKey, repoRoot);
    }

    private static void VerifyAliasesAndScript(VerificationContext context, Quest quest)
    {
        context.Check("the marriage quest has two aliases and NextAliasID 2", quest.Aliases.Count == 2 && quest.NextAliasID == 2);
        var player = quest.Aliases.SingleOrDefault(alias => alias.ID == 0);
        context.Check("alias 0 is Player, forced to the player reference 000014",
            player?.Name == "Player" && player.ForcedReference.FormKeyNullable == new FormKey(Skyrim, 0x14));
        var nicole = quest.Aliases.SingleOrDefault(alias => alias.ID == 1);
        context.Check("alias 1 is Nicole, forced to GooBelt_NicoleRef 000833, optional and allowing disabled",
            nicole?.Name == "Nicole" && nicole.ForcedReference.FormKeyNullable == new FormKey(GooBelt, 0x833)
            && nicole.Flags == (QuestAlias.Flag.Optional | QuestAlias.Flag.AllowDisabled));

        var adapter = quest.VirtualMachineAdapter as IQuestAdapterGetter;
        var script = adapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_NicoleMarriageScript");
        context.Check("the quest carries exactly GooBelt_NicoleMarriageScript", adapter?.Scripts.Count == 1 && script is not null);
        var properties = script?.Properties.OfType<IScriptObjectPropertyGetter>().ToList() ?? [];
        context.Check("the script has exactly 31 properties, all objects (the thirteen of the timer, ring, faction and mirrored globals, the nine control menus, the seven bark topics and the two divorce lines)", script?.Properties.Count == 31 && properties.Count == 31);
        (string Name, FormKey Key)[] questProperties =
        [
            ("RelationshipMarriage", new FormKey(Skyrim, 0x074793)),
            ("WeddingQuest", new FormKey(Skyrim, 0x07404E)),
            ("DialogueFollower", new FormKey(Skyrim, 0x0750BA)),
            ("GooProtection", new FormKey(GooBelt, 0x812)),
            ("GagKeyword", new FormKey(DeviousAssets, 0x007EB8)),
            ("RingInventory", new FormKey(GooBelt, 0xA7D)),
            ("RingRendered", new FormKey(GooBelt, 0xA7E)),
        ];
        foreach (var (propertyName, key) in questProperties)
        {
            context.Check($"script property {propertyName} is {key.ModKey.FileName}:{key.ID:X6}",
                properties.SingleOrDefault(property => property.Name == propertyName)?.Object.FormKey == key);
        }

        var aliasProperty = properties.SingleOrDefault(property => property.Name == "NicoleAlias");
        context.Check("script property NicoleAlias is alias 1 of this quest",
            aliasProperty?.Alias == 1 && aliasProperty.Object.FormKey == quest.FormKey);
        var suit = properties.SingleOrDefault(property => property.Name == "PureGooSuit");
        context.Check("script property PureGooSuit is The Pure Goo Suit quest 000948", suit?.Object.FormKey == new FormKey(GooBelt, 0x948));

        var aliasScript = adapter?.Aliases.SingleOrDefault();
        context.Check("one alias script: GooBelt_NicoleMarriagePlayerAlias on alias 0",
            adapter?.Aliases.Count == 1 && aliasScript?.Property.Alias == 0 && aliasScript.Property.Object.FormKey == quest.FormKey
            && aliasScript.Scripts.Count == 1 && aliasScript.Scripts[0].Name == "GooBelt_NicoleMarriagePlayerAlias"
            && aliasScript.Scripts[0].Properties.Count == 0);
    }

    private static void VerifyTopic(VerificationContext context, Quest quest, Topic expected, FormKey nicole)
    {
        var topic = context.Mod.DialogTopics.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, expected.Id));
        var label = $"marriage topic {expected.EditorId}";
        context.Check($"{label} exists at {expected.Id:X6} on the marriage quest with the prompt \"{expected.Prompt}\"",
            topic?.EditorID == expected.EditorId && topic.Quest.FormKeyNullable == quest.FormKey && topic.Name?.String == expected.Prompt
            && topic.Priority == expected.Priority);
        context.Check($"{label} prompt is at most {MaxPromptLength} characters", expected.Prompt.Length <= MaxPromptLength);
        if (topic is null)
        {
            return;
        }

        context.Check($"{label} is a Topic-category Custom topic in branch 000A07",
            topic.Category == DialogTopic.CategoryEnum.Topic && topic.Subtype == DialogTopic.SubtypeEnum.Custom
            && topic.Branch.FormKeyNullable == new FormKey(GooBelt, 0xA07));
        var info = topic.Responses.SingleOrDefault();
        context.Check($"{label} holds exactly one INFO {expected.Info.Id:X6}", topic.Responses.Count == 1 && info?.FormKey == new FormKey(GooBelt, expected.Info.Id));
        if (info is null)
        {
            return;
        }

        var infoLabel = $"{label} INFO {expected.Info.Id:X6}";
        context.Check($"{infoLabel} is {expected.Info.EditorId}", info.EditorID == expected.Info.EditorId);
        context.Check($"{infoLabel} has exactly its {expected.Info.Lines.Length} response line(s), numbered in order",
            info.Responses.Select(response => response.Text.String).SequenceEqual(expected.Info.Lines)
            && info.Responses.Select(response => (int)response.ResponseNumber).SequenceEqual(Enumerable.Range(1, expected.Info.Lines.Length)));
        context.Check($"{infoLabel} has the flags {expected.Info.Flags}", (info.Flags?.Flags ?? 0) == expected.Info.Flags);
        context.Check($"{infoLabel} has exactly the conditions [{string.Join("; ", expected.Info.Conditions)}]",
            info.Conditions.Select(condition => Describe(condition, nicole)).SequenceEqual(expected.Info.Conditions));
        context.Check($"{infoLabel} links to {(expected.Info.Links.Length == 0 ? "no topic" : string.Join(", ", expected.Info.Links.Select(link => link.ToString("X6"))))}",
            info.LinkTo.Select(link => link.FormKey).SequenceEqual(expected.Info.Links.Select(link => new FormKey(GooBelt, link))));

        if (expected.Info.Script is null)
        {
            context.Check($"{infoLabel} has no fragment", info.VirtualMachineAdapter is null);
            return;
        }

        var adapter = info.VirtualMachineAdapter as IDialogResponsesAdapterGetter;
        var script = adapter?.Scripts.SingleOrDefault();
        context.Check($"{infoLabel} runs {expected.Info.Script} at the end of the line",
            script?.Name == expected.Info.Script && adapter?.ScriptFragments?.FileName == expected.Info.Script
            && adapter.ScriptFragments.OnEnd?.FragmentName == "Fragment_0" && adapter.ScriptFragments.OnBegin is null);
        VerifyFragmentProperties(context, infoLabel, expected.Info.Script, script, quest.FormKey);
    }

    private static void VerifyFragmentProperties(
        VerificationContext context, string label, string name, IScriptEntryGetter? script, FormKey marriageQuest)
    {
        var properties = script?.Properties.OfType<IScriptObjectPropertyGetter>().ToDictionary(property => property.Name) ?? [];
        context.Check($"{label} sets only object properties", script?.Properties.Count == properties.Count);
        context.Check($"{label} Marriage property is the marriage quest",
            properties.TryGetValue("Marriage", out var marriage) && marriage.Object.FormKey == marriageQuest);
        if (name == "TIF_GooBelt_MarriageDecline")
        {
            context.Check($"{label} sets only Marriage", properties.Count == 1);
            return;
        }

        (string Name, FormKey Key)[] expected =
        [
            ("RelationshipMarriage", new FormKey(Skyrim, 0x074793)),
            ("PotentialMarriageFaction", new FormKey(Skyrim, 0x019809)),
            ("JobMiscFaction", new FormKey(Skyrim, 0x051599)),
            ("MarriageAskedFaction", new FormKey(Skyrim, 0x0FF7F3)),
            ("GagKeyword", new FormKey(DeviousAssets, 0x007EB8)),
        ];
        foreach (var (propertyName, key) in expected)
        {
            context.Check($"{label} {propertyName} is {key.ModKey.FileName}:{key.ID:X6}",
                properties.TryGetValue(propertyName, out var property) && property.Object.FormKey == key);
        }

        context.Check($"{label} LoveInterest is alias 0 of RelationshipMarriage 074793",
            properties.TryGetValue("LoveInterest", out var loveInterest) && loveInterest.Alias == 0
            && loveInterest.Object.FormKey == new FormKey(Skyrim, 0x074793));
        context.Check($"{label} sets exactly seven properties", properties.Count == 7);
    }

    // The proposal is a top-level player branch (so it is offered on her normal menu next to the follower topics); its choices share it.
    private static void VerifyBranchAndView(VerificationContext context, Quest quest)
    {
        var mod = context.Mod;
        var branches = mod.DialogBranches.Where(branch => branch.Quest.FormKey == quest.FormKey).ToList();
        context.Check("the marriage quest owns exactly seven branches: the proposal, the farmhouse choice, the ring talk, the Elope and the three chains of force-greet lines", branches.Count == 7);
        var branch = branches.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, 0xA07));
        context.Check("branch 000A07 is a top-level player branch starting at the proposal topic 000A06",
            branch?.FormKey == new FormKey(GooBelt, 0xA07) && branch.Category == DialogBranch.CategoryType.Player
            && branch.Flags == DialogBranch.Flag.TopLevel && branch.StartingTopic.FormKeyNullable == new FormKey(GooBelt, 0xA06));
        // A Blocking branch's starting topic plays on any activation whose INFO conditions pass (seen in game 0.3.133), so every INFO of one needs a
        // gate beyond GetIsID. Vanilla's Blocking branches (02E436, 003F71) are FIN-gated.
        foreach (var blocking in mod.DialogBranches.Where(candidate => candidate.Flags?.HasFlag(DialogBranch.Flag.Blocking) == true))
        {
            var start = mod.DialogTopics.SingleOrDefault(candidate => candidate.FormKey == blocking.StartingTopic.FormKeyNullable);
            context.Check($"Blocking branch {blocking.EditorID} has every INFO of its starting topic gated by a condition other than GetIsID",
                start is not null && start.Responses.Count > 0
                && start.Responses.All(info => info.Conditions.Any(condition => condition.Data is not IGetIsIDConditionDataGetter)));
        }

        // GetIsAliasRef reads the alias of the quest that owns the INFO's topic (0.3.135 copied FIN's alias 0 into our own topics, where alias 0 is the
        // player). Own-quest topics must name an alias that exists, and the marriage quest's must name Nicole. Topics of other quests' (vanilla) are not resolvable here.
        var ownQuests = mod.Quests.ToDictionary(candidate => candidate.FormKey);
        var aliasChecked = 0;
        var aliasBad = new List<string>();
        foreach (var topic in mod.DialogTopics.Where(candidate => ownQuests.ContainsKey(candidate.Quest.FormKeyNullable ?? default)))
        {
            var owner = ownQuests[topic.Quest.FormKey];
            foreach (var info in topic.Responses)
            {
                foreach (var condition in info.Conditions.Where(candidate => candidate.Data is IGetIsAliasRefConditionDataGetter))
                {
                    var index = ((IGetIsAliasRefConditionDataGetter)condition.Data).ReferenceAliasIndex;
                    aliasChecked++;
                    var valid = owner.Aliases.Any(alias => alias.ID == index) && (owner.FormKey != quest.FormKey || index == Dialogue.MarriageNicoleAliasId);
                    if (!valid)
                    {
                        aliasBad.Add($"{info.EditorID} alias {index}");
                    }
                }
            }
        }

        context.Check($"every GetIsAliasRef on an INFO in a topic of our own quests names an alias of that quest, and Nicole's in the marriage quest ({aliasChecked} seen)"
            + (aliasBad.Count > 0 ? $": {string.Join(", ", aliasBad)}" : string.Empty), aliasChecked > 0 && aliasBad.Count == 0);

        foreach (var key in new uint[] { 0xABE, 0xAB0, 0xAB7, 0xA11 })
        {
            var plain = mod.DialogBranches.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, key));
            var plainInfos = mod.DialogTopics.Where(candidate => candidate.Branch.FormKeyNullable == plain?.FormKey).SelectMany(candidate => candidate.Responses).ToList();
            context.Check($"every INFO of the plain branch 000{key:X} has a condition besides GetIsID ({plainInfos.Count} INFOs)",
                plainInfos.Count > 0 && plainInfos.All(info => info.Conditions.Any(condition => condition.Data is not IGetIsIDConditionDataGetter)));
            context.Check($"branch 000{key:X}: a plain branch (flags none), so its topic plays only when an INFO links to it", plain is not null && (plain.Flags ?? 0) == 0);
        }

        var view = mod.DialogViews.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, 0xA0F));
        context.Check("view 000A0F is GooBelt_NicoleMarriageView on the marriage quest and lists branches 000A07, 000A11, 000A82, 000AA5, 000ABE, 000AB0 and 000AB7",
            view?.EditorID == "GooBelt_NicoleMarriageView" && view.Quest.FormKey == quest.FormKey
            && view.Branches.Select(link => link.FormKey).SequenceEqual([new FormKey(GooBelt, 0xA07), new FormKey(GooBelt, 0xA11), new FormKey(GooBelt, 0xA82), new FormKey(GooBelt, 0xAA5),
                new FormKey(GooBelt, 0xABE), new FormKey(GooBelt, 0xAB0), new FormKey(GooBelt, 0xAB7)]));
        context.Check("the marriage quest owns exactly its four topics, the farmhouse choice (000A10), the two ring talk topics (000A81, 000A84) and the seven device-control barks (000A94-000AA0), the Elope topic (000AA3) the two divorce lines (000AA6, 000AA8) and the nine chained force-greet topics (000AAA-000ABC)",
            mod.DialogTopics.Count(topic => topic.Quest.FormKeyNullable == quest.FormKey) == Topics.Length + 3 + ControlsBarks.Length + 1 + DivorceLines.Length + 9);
    }

    // Independent of the table: every INFO of the quest is Nicole's speaker test first, has at least one response, and legal line lengths.
    private static void VerifyEveryInfo(VerificationContext context, Quest quest, FormKey nicole)
    {
        foreach (var topic in context.Mod.DialogTopics.Where(candidate => candidate.Quest.FormKeyNullable == quest.FormKey))
        {
            foreach (var info in topic.Responses)
            {
                var label = $"{topic.EditorID} INFO {info.EditorID}";
                var first = info.Conditions.FirstOrDefault();
                context.Check($"{label} starts with GetIsID Nicole", first is not null && Describe(first, nicole) == IsNicole);
                context.Check($"{label} has at least one response", info.Responses.Count >= 1);
                context.Check($"{label} responses are at most {MaxLineLength} characters",
                    info.Responses.All(response => (response.Text.String ?? string.Empty).Length is > 0 and <= MaxLineLength));
                context.Check($"{label} names no speaker or topic backlink", info.Speaker.IsNull);
            }
        }
    }

    // Both factions are runtime only (the accept fragment adds them), so nothing marks her marriageable before the proposal.
    private static void VerifyNicoleRecord(VerificationContext context, INpcGetter nicole)
    {
        var factions = nicole.Factions.Select(rank => rank.Faction.FormKey).ToList();
        context.Check("Nicole's NPC record is not in PotentialMarriageFaction", !factions.Contains(new FormKey(Skyrim, 0x019809)));
        context.Check("Nicole's NPC record is not in JobMiscFaction", !factions.Contains(new FormKey(Skyrim, 0x051599)));
    }

    // The timer script and fragment sources exist and keep the variable names the proposal's conditions read.
    // GetVMQuestVariable on our own quest script's variables did not make the proposal show in game (0.3.136), so the dialogue reads three globals
    // that GooBelt_NicoleMarriageScript.SyncGlobals keeps in step with the script.
    private static void VerifyMarriageGlobals(VerificationContext context, Quest quest, string repoRoot)
    {
        var mod = context.Mod;
        (string EditorId, uint Id, string Property)[] expected =
        [
            ("GooBelt_NicoleMarriageState", 0xABF, "MarriageStateGlobal"),
            ("GooBelt_NicoleProposalReady", 0xAC0, "ProposalReadyGlobal"),
            ("GooBelt_NicoleRingControls", 0xAC1, "RingControlsGlobal"),
        ];
        var script = (quest.VirtualMachineAdapter as IQuestAdapterGetter)?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_NicoleMarriageScript");
        foreach (var (editorId, id, property) in expected)
        {
            var global = mod.Globals.SingleOrDefault(candidate => candidate.EditorID == editorId);
            context.Check($"{editorId} is a short global at 000{id:X}, 0 by default and not constant, and the quest script's {property}",
                global is IGlobalShortGetter { Data: 0 } && global.FormKey == new FormKey(GooBelt, id)
                && (global.MajorFlags & Global.MajorFlag.Constant) == 0
                && script?.Properties.OfType<IScriptObjectPropertyGetter>().Any(candidate => candidate.Name == property && candidate.Object.FormKey == global.FormKey) == true);
        }

        var readers = mod.DialogTopics.SelectMany(topic => topic.Responses).Select(info => (info.EditorID, info.Conditions))
            .Concat(mod.Packages.Select(package => (package.EditorID, package.Conditions)))
            .Where(item => item.Item2.Any(condition => condition.Data is IGetVMQuestVariableConditionDataGetter variable
                && variable.Quest.Link.FormKey == FormIds.NicoleMarriageQuest))
            .Select(item => item.Item1)
            .ToList();
        context.Check("no INFO or package condition is GetVMQuestVariable on the marriage quest 000A05" + (readers.Count > 0 ? $": {string.Join(", ", readers)}" : string.Empty),
            readers.Count == 0);

        var text = ReadSource(repoRoot, "GooBelt_NicoleMarriageScript");
        string Body(string header)
        {
            var start = text.IndexOf(header, StringComparison.Ordinal);
            var end = start < 0 ? -1 : text.IndexOf("\nEndFunction", start, StringComparison.Ordinal);
            var endEvent = start < 0 ? -1 : text.IndexOf("\nEndEvent", start, StringComparison.Ordinal);
            var stop = new[] { end, endEvent }.Where(index => index >= 0).DefaultIfEmpty(-1).Min();
            return start < 0 || stop < 0 ? string.Empty : text[start..stop];
        }

        context.Check("SyncGlobals sets all three globals from MarriageState, TeammateDays against ProposalDays and ControlsUnlocked",
            Body("Function SyncGlobals()") is { Length: > 0 } sync
            && sync.Contains("MarriageStateGlobal", StringComparison.Ordinal) && sync.Contains("ProposalReadyGlobal", StringComparison.Ordinal)
            && sync.Contains("RingControlsGlobal", StringComparison.Ordinal) && sync.Contains("TeammateDays >= ProposalDays", StringComparison.Ordinal)
            && sync.Contains("ControlsUnlocked", StringComparison.Ordinal));
        foreach (var header in new[] { "Event OnInit()", "Function OnGameLoaded()", "Function Tick()", "Function SetMarriageState(", "Function SetControlsUnlocked(" })
        {
            context.Check($"{header.Replace("Function ", string.Empty).Replace("Event ", string.Empty)} calls SyncGlobals",
                Body(header).Contains("SyncGlobals()", StringComparison.Ordinal));
        }
    }

    private static string ReadSource(string repoRoot, string name)
    {
        var path = Path.Combine(repoRoot, "Scripts", "Source", $"{name}.psc");
        return File.Exists(path) ? File.ReadAllText(path).Replace("\r\n", "\n") : string.Empty;
    }

    private static void VerifyScripts(VerificationContext context, string repoRoot)
    {
        string Read(string name)
        {
            var path = Path.Combine(repoRoot, "Scripts", "Source", $"{name}.psc");
            return File.Exists(path) ? File.ReadAllText(path).Replace("\r\n", "\n") : string.Empty;
        }

        var quest = Read("GooBelt_NicoleMarriageScript");
        context.Check("GooBelt_NicoleMarriageScript.psc extends Quest and declares TeammateDays as a Float and MarriageState as an Int Auto property",
            quest.Contains("Scriptname GooBelt_NicoleMarriageScript extends Quest", StringComparison.Ordinal)
            && quest.Contains("\nFloat Property TeammateDays = 0.0 Auto", StringComparison.Ordinal)
            && quest.Contains("\nInt Property MarriageState = 0 Auto", StringComparison.Ordinal));
        context.Check("the marriage script ticks hourly through RegisterForSingleUpdateGameTime and handles OnUpdateGameTime",
            quest.Contains("RegisterForSingleUpdateGameTime(TickHours)", StringComparison.Ordinal)
            && quest.Contains("Event OnUpdateGameTime()", StringComparison.Ordinal));
        // Comment lines are ignored, and so are array parameters (indented); a script-level declaration starts in column 0.
        context.Check("the marriage script declares no script-level array",
            !System.Text.RegularExpressions.Regex.IsMatch(quest, @"^\w+\[\]\s+\w+", System.Text.RegularExpressions.RegexOptions.Multiline));
        context.Check("GooBelt_NicoleMarriagePlayerAlias.psc handles OnPlayerLoadGame",
            Read("GooBelt_NicoleMarriagePlayerAlias").Contains("Event OnPlayerLoadGame()", StringComparison.Ordinal));
        foreach (var name in new[] { "TIF_GooBelt_MarriagePropose", "TIF_GooBelt_MarriageDecline" })
        {
            var text = Read(name);
            context.Check($"{name}.psc extends TopicInfo with Fragment_0",
                text.Contains($"Scriptname {name} extends TopicInfo", StringComparison.Ordinal)
                && text.Contains("Function Fragment_0(ObjectReference akSpeakerRef)", StringComparison.Ordinal));
        }
        context.Check("TIF_GooBelt_MarriagePropose.psc snapshots whether she follows right after setting the engaged state",
            System.Text.RegularExpressions.Regex.IsMatch(Read("TIF_GooBelt_MarriagePropose"),
                @"SetMarriageState\(Marriage\.StateEngaged\)\s+(;[^\n]*\s+)?Marriage\.RecordFollowing\(\)"));
    }

    private static string Key(FormKey key, FormKey nicole) => key == nicole ? "Nicole" : $"{key.ModKey.FileName}:{key.ID:X6}";

    // The condition as text. Anything that is not a plain float comparison joined with AND is described differently, so it fails the match.
    private static string Describe(IConditionGetter condition, FormKey nicole)
    {
        var op = condition.CompareOperator switch
        {
            CompareOperator.EqualTo => "==",
            CompareOperator.LessThanOrEqualTo => "<=",
            CompareOperator.GreaterThanOrEqualTo => ">=",
            CompareOperator.NotEqualTo => "!=",
            CompareOperator.GreaterThan => ">",
            var other => other.ToString(),
        };
        var value = condition is IConditionFloatGetter number ? number.ComparisonValue.ToString(CultureInfo.InvariantCulture) : "(global)";
        var data = condition.Data;
        var function = data switch
        {
            IGetIsIDConditionDataGetter id => $"GetIsID {Key(id.Object.Link.FormKey, nicole)}",
            IGetInFactionConditionDataGetter faction => $"GetInFaction {Key(faction.Faction.Link.FormKey, nicole)}",
            IWornHasKeywordConditionDataGetter worn => $"WornHasKeyword {Key(worn.Keyword.Link.FormKey, nicole)}",
            IGetStageDoneConditionDataGetter stage => $"GetStageDone {Key(stage.Quest.Link.FormKey, nicole)} {stage.Stage}",
            IGetStageConditionDataGetter stage => $"GetStage {Key(stage.Quest.Link.FormKey, nicole)}",
            IGetIsAliasRefConditionDataGetter alias => $"GetIsAliasRef {alias.ReferenceAliasIndex}",
            IGetInCellConditionDataGetter cell => $"GetInCell {Key(cell.Cell.Link.FormKey, nicole)}",
            IIsInDialogueWithPlayerConditionDataGetter => "IsInDialogueWithPlayer",
            IGetInCurrentLocAliasConditionDataGetter location => $"GetInCurrentLocAlias {location.LocationAliasIndex}",
            IGetRestrainedConditionDataGetter => "GetRestrained",
            IGetItemCountConditionDataGetter count => $"GetItemCount {Key(count.ItemOrList.Link.FormKey, nicole)}",
            IGetGlobalValueConditionDataGetter global => $"GetGlobalValue {Key(global.Global.Link.FormKey, nicole)}",
            IGetVMQuestVariableConditionDataGetter variable => $"GetVMQuestVariable {Key(variable.Quest.Link.FormKey, nicole)} {variable.VariableName}",
            _ => data.GetType().Name,
        };
        var joined = (condition.Flags & Condition.Flag.OR) != 0 ? " OR" : string.Empty;
        var runOn = data.RunOnType switch
        {
            Condition.RunOnType.Subject => string.Empty,
            Condition.RunOnType.Reference => $" run on Reference {Key(data.Reference.FormKey, nicole)}",
            var other => $" run on {other}",
        };
        return $"{function} {op} {value}{joined}{runOn}";
    }
}
