using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Pure Goo Suit records (docs/spec/quests/the-pure-goo-suit.md): the quest and its five aliases, the hold list, the
// companion-state global, Nicole's two alias packages, the controller wiring and every dialogue line, including Nicole's INFO in
// vanilla's dismiss topic. Expectations are written out independently of the builder (literal FormIDs, literal text).
internal static class PureGooSuitVerifier
{
    private const string QuestEditorId = "GooBelt_PureGooSuit";
    private static readonly ModKey Skyrim = ModKey.FromNameAndExtension("Skyrim.esm");
    private static readonly ModKey GooBelt = ModKey.FromNameAndExtension("GooBelt.esp");

    private static FormKey Vanilla(uint id) => new(Skyrim, id);

    public static void Verify(VerificationContext context)
    {
        var quest = context.Mod.Quests.SingleOrDefault(candidate => candidate.EditorID == QuestEditorId);
        context.Check("The Pure Goo Suit quest exists at 000948", quest?.FormKey == new FormKey(GooBelt, 0x948));
        if (quest is null)
        {
            return;
        }

        VerifyQuest(context, quest);
        VerifyAliases(context, quest);
        VerifyListGlobalAndPackages(context, quest);
        VerifyController(context, quest);
        VerifyOffer(context, quest);
        VerifyQuestDialogue(context, quest);
        VerifyDismissOverride(context);
        VerifySuitRemoveTopic(context, quest);
    }

    // The fallback topic "Can you get me out of this suit?": on the Goo Protection quest (always running, so it works while the suit
    // quest is stopped), shown while the player holds any spare piece and the quest is not running or has reached stage 60.
    private static void VerifySuitRemoveTopic(VerificationContext context, Quest quest)
    {
        var mod = context.Mod;
        var main = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooProtection");
        var nicole = mod.Npcs.SingleOrDefault(npc => npc.EditorID == "GooBelt_Nicole")?.FormKey;
        var topic = mod.DialogTopics.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_PureGooSuitRemoveTopic");
        var info = topic?.Responses.SingleOrDefault();
        var branch = mod.DialogBranches.SingleOrDefault(candidate => candidate.FormKey == topic?.Branch.FormKeyNullable);
        context.Check("the fallback topic is on GooProtection with the prompt, priority and one INFO",
            topic?.FormKey == new FormKey(GooBelt, 0x96E) && topic.Name?.String == "Can you get me out of this suit?"
            && topic.Priority == 70 && topic.Quest.FormKey == main?.FormKey && info?.FormKey == new FormKey(GooBelt, 0x96F));
        context.Check("the fallback INFO says its line as a goodbye, spoken by Nicole, and its fragment removes the suit through the suit quest",
            Lines(info, "Of course. Hold still.") && IsGoodbye(info) && IsSpokenBy(info, nicole)
            && Fragment(info) == "TIF_GooBelt_PureGooSuitRemove" && FragmentObject(info, "PureGooSuit") == quest.FormKey);

        // Conditions: Nicole, then (any spare rendered piece held, OR-chained), then (suit quest not running OR stage >= 60).
        var held = info?.Conditions
            .Where(condition => condition.Data is IGetItemCountConditionDataGetter)
            .Select(condition => (Item: ((IGetItemCountConditionDataGetter)condition.Data).ItemOrList.Link.FormKey, Or: condition.Flags.HasFlag(Condition.Flag.OR),
                OnPlayer: condition.Data.RunOnType == Condition.RunOnType.Reference && condition.Data.Reference.FormKey == GameForms.PlayerRef,
                Min: condition.CompareOperator == CompareOperator.GreaterThanOrEqualTo && condition is IConditionFloatGetter { ComparisonValue: 1 }))
            .ToList();
        FormKey[] spareRendered = [new FormKey(GooBelt, 0x966), new FormKey(GooBelt, 0x968), new FormKey(GooBelt, 0x96A), new FormKey(GooBelt, 0x96C)];
        context.Check("the fallback INFO needs the player to hold any of the four spare rendered pieces (OR group of four, all on the player)",
            held is not null && held.Select(entry => entry.Item).SequenceEqual(spareRendered)
            && held.Take(3).All(entry => entry.Or) && !held[3].Or && held.All(entry => entry.OnPlayer && entry.Min));
        var running = info?.Conditions.SingleOrDefault(condition => condition.Data is IGetQuestRunningConditionDataGetter);
        var stage = info?.Conditions.SingleOrDefault(condition => condition.Data is IGetStageConditionDataGetter);
        context.Check("the fallback INFO is also gated by (suit quest not running OR suit stage >= 60) as an OR group",
            running is not null && running.Flags.HasFlag(Condition.Flag.OR) && HasRunning(info, quest.FormKey, 0)
            && stage is not null && !stage.Flags.HasFlag(Condition.Flag.OR) && HasStage(info, quest.FormKey, CompareOperator.GreaterThanOrEqualTo, 60));
        context.Check("the fallback topic is a top-level player branch on GooProtection in its view",
            branch is not null && branch.FormKey == new FormKey(GooBelt, 0x970) && branch.Quest.FormKey == main?.FormKey
            && branch.StartingTopic.FormKeyNullable == topic?.FormKey && branch.Flags?.HasFlag(DialogBranch.Flag.TopLevel) == true
            && mod.DialogViews.Any(view => view.EditorID == "GooBelt_GooProtectionView" && view.Branches.Any(link => link.FormKey == branch.FormKey)));
    }

    private static void VerifyQuest(VerificationContext context, Quest quest)
    {
        context.Check("The Pure Goo Suit is named", quest.Name?.String == "The Pure Goo Suit");
        context.Check("The Pure Goo Suit is a side quest at priority 50", quest.Type == Quest.TypeEnum.SideQuest && quest.Priority == 50);
        context.Check("The Pure Goo Suit is not start-game-enabled and has no Run Once flag",
            !quest.Flags.HasFlag(Quest.Flag.StartGameEnabled) && !quest.Flags.HasFlag(Quest.Flag.RunOnce));

        var stages = quest.Stages.ToDictionary(stage => (int)stage.Index);
        context.Check("The Pure Goo Suit stages are 10, 50, 60, 70 and 100", stages.Keys.OrderBy(index => index).SequenceEqual([10, 50, 60, 70, 100]));
        string? Log(int stage) => stages.TryGetValue(stage, out var found) ? found.LogEntries.SingleOrDefault()?.Entry?.String : null;
        foreach (var (stage, text) in new (int, string)[]
        {
            (10, "Nicole came with me to test her Black Soul-Goo suit by clearing <Alias=Ruin>. I should kill its leader."),
            (50, "The leader of <Alias=Ruin> is dead. I should talk to Nicole about how the suit held up."),
            (60, "The suit kept Nicole safe, but it has no armor. She went home to improve it, and I should visit her in a few days."),
            (70, "Nicole should have finished her research by now. I should go and check on her."),
            (100, "Nicole is wearing a new armored Red Soul-Goo suit, and her findings taught me how to craft the armored Soul-Goo pieces."),
        })
        {
            context.Check($"The Pure Goo Suit stage {stage} log entry text", Log(stage) == text);
        }

        context.Check("only stage 100 completes The Pure Goo Suit",
            quest.Stages.Where(stage => stage.LogEntries.Any(entry => entry.Flags?.HasFlag(QuestLogEntry.Flag.CompleteQuest) == true))
                .Select(stage => (int)stage.Index).SequenceEqual([100]));

        // Aliases: 0 Player, 1 Nicole, 2 Ruin, 3 Boss, 4 RuinMarker.
        var objectives = quest.Objectives.ToDictionary(objective => (int)objective.Index);
        context.Check("The Pure Goo Suit objectives are 10, 20, 50, 60 and 70", objectives.Keys.OrderBy(index => index).SequenceEqual([10, 20, 50, 60, 70]));
        // Objective 60 has no target, so it shows no quest marker.
        foreach (var (index, text, alias) in new (int, string, int?)[]
        {
            (10, "Clear the draugr in <Alias=Ruin>", 3),
            (20, "Return to Nicole at <Alias=Ruin>", 1),
            (50, "Talk to Nicole", 1),
            (60, "Visit Nicole in a few days", null),
            (70, "I wonder how Nicole's doing. I should go and check on her.", 1),
        })
        {
            var found = objectives.TryGetValue(index, out var objective) ? objective : null;
            context.Check($"The Pure Goo Suit objective {index} text and {(alias is null ? "no target" : $"target alias {alias}")}",
                found?.DisplayText?.String == text
                && found.Targets.Select(target => (int)target.AliasID).SequenceEqual(alias is { } target ? [target] : []));
        }
        context.Check("The Pure Goo Suit stage 10 log entry names no boss", Log(10)?.Contains("boss", StringComparison.OrdinalIgnoreCase) == false);

        var script = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_PureGooSuitQuestScript");
        context.Check("The Pure Goo Suit has exactly the one quest script", script is not null && quest.VirtualMachineAdapter?.Scripts.Count == 1);
        if (script is not null)
        {
            foreach (var (name, expected) in new (string, FormKey)[]
            {
                ("CompanionState", new FormKey(GooBelt, 0x94A)),
                ("RecipeUnlocked", new FormKey(GooBelt, 0x92F)),
                ("PotentialFollowerFaction", Vanilla(0x5C84D)),
                ("GooProtection", new FormKey(GooBelt, 0x812)),
                ("libs", GameForms.DdLibsQuest),
                ("UDCDmain", GameForms.UdCustomDeviceQuest),
                ("LockableKeyword", GameForms.ZadLockable),
                ("SpareCatsuitInventory", new FormKey(GooBelt, 0x965)),
                ("SpareGlovesInventory", new FormKey(GooBelt, 0x967)),
                ("SpareBootsInventory", new FormKey(GooBelt, 0x969)),
                ("SpareHoodInventory", new FormKey(GooBelt, 0x96B)),
            })
            {
                context.Check($"The Pure Goo Suit script {name} link", context.ObjectProperty(script, name) == expected);
            }

            foreach (var (name, alias) in new (string, int)[] { ("NicoleAlias", 1), ("Ruin", 2), ("Boss", 3) })
            {
                var property = script.Properties.OfType<ScriptObjectProperty>().SingleOrDefault(candidate => candidate.Name == name);
                context.Check($"The Pure Goo Suit script {name} is bound to alias {alias}",
                    property is not null && property.Object.FormKey == quest.FormKey && property.Alias == alias);
            }
        }

        var aliasScripts = quest.VirtualMachineAdapter?.Aliases;
        context.Check("The Pure Goo Suit has two alias scripts: the player's and the boss's",
            aliasScripts?.Count == 2
            && aliasScripts.Any(alias => alias.Property.Alias == 0 && alias.Property.Object.FormKey == quest.FormKey
                && alias.Scripts.Select(entry => entry.Name).SequenceEqual(["GooBelt_PureGooSuitPlayerAlias"]))
            && aliasScripts.Any(alias => alias.Property.Alias == 3 && alias.Property.Object.FormKey == quest.FormKey
                && alias.Scripts.Select(entry => entry.Name).SequenceEqual(["GooBelt_PureGooSuitBossAlias"])));
    }

    private static string Describe(IConditionGetter condition)
    {
        var comparison = condition is IConditionFloatGetter number ? number.ComparisonValue.ToString("0") : "?";
        var subject = condition.Data.RunOnType == Condition.RunOnType.Subject ? "" : " (not subject)";
        var or = condition.Flags.HasFlag(Condition.Flag.OR) ? " OR" : "";
        var body = condition.Data switch
        {
            ILocationHasKeywordConditionDataGetter keyword => $"LocationHasKeyword {keyword.Keyword.Link.FormKey}",
            ILocationHasRefTypeConditionDataGetter refType => $"LocationHasRefType {refType.LocationReferenceType.Link.FormKey}",
            IGetInCurrentLocFormListConditionDataGetter list => $"GetInCurrentLocFormList {list.FormList.Link.FormKey}",
            IGetIsEditorLocationConditionDataGetter location => $"GetIsEditorLocation {location.Location.Link.FormKey}",
            _ => condition.Data.GetType().Name,
        };
        return $"{body} {condition.CompareOperator} {comparison}{subject}{or}";
    }

    private static void VerifyAliases(VerificationContext context, Quest quest)
    {
        context.Check("The Pure Goo Suit has five aliases and NextAliasID 5",
            quest.Aliases.Select(alias => (int)alias.ID).OrderBy(id => id).SequenceEqual([0, 1, 2, 3, 4]) && quest.NextAliasID == 5);

        var player = quest.Aliases.SingleOrDefault(alias => alias.ID == 0);
        context.Check("alias 0 is the player, forced to PlayerRef",
            player?.Name == "Player" && player.Type == QuestAlias.TypeEnum.Reference && player.ForcedReference.FormKeyNullable == Vanilla(0x14));

        var nicole = quest.Aliases.SingleOrDefault(alias => alias.ID == 1);
        context.Check("alias 1 is Nicole, forced to her placed reference, optional and allowing disabled",
            nicole?.Name == "Nicole" && nicole.Type == QuestAlias.TypeEnum.Reference
            && nicole.ForcedReference.FormKeyNullable == ManualIds.NicoleRef
            && nicole.Flags?.HasFlag(QuestAlias.Flag.Optional) == true && nicole.Flags?.HasFlag(QuestAlias.Flag.AllowDisabled) == true);
        context.Check("Nicole's alias carries the follow package then the wait package",
            nicole?.PackageData.Select(package => package.FormKey).SequenceEqual([new FormKey(GooBelt, 0x94B), new FormKey(GooBelt, 0x94C)]) == true);

        var ruin = quest.Aliases.SingleOrDefault(alias => alias.ID == 2);
        context.Check("alias 2 is the Ruin location alias that reserves its location and stores text (so <Alias=Ruin> renders), filled by condition (not forced, not optional)",
            ruin?.Name == "Ruin" && ruin.Type == QuestAlias.TypeEnum.Location
            && ruin.Flags?.HasFlag(QuestAlias.Flag.ReservesLocationOrReference) == true && ruin.Flags?.HasFlag(QuestAlias.Flag.StoresText) == true && !(ruin.Flags?.HasFlag(QuestAlias.Flag.Optional) == true)
            && ruin.ForcedReference.FormKeyNullable is null && ruin.Location is null);
        string[] expectedRuinConditions =
        [
            $"LocationHasKeyword {Vanilla(0x130F2)} EqualTo 1",
            $"LocationHasKeyword {Vanilla(0xF5E80)} EqualTo 1",
            $"LocationHasRefType {Vanilla(0x130F7)} EqualTo 1",
            $"GetInCurrentLocFormList {new FormKey(GooBelt, 0x949)} EqualTo 1",
            .. new uint[] { 0x18EE9, 0x192BF, 0x19262, 0x19265, 0x192AB, 0x1917A, 0x19299, 0x19261, 0x19161 }
                .Select(id => $"GetIsEditorLocation {Vanilla(id)} EqualTo 0"),
        ];
        context.Check("the Ruin alias has exactly the spec's conditions: Nordic ruin, clearable, Boss ref type, in a hold, nine exclusions",
            ruin is not null && ruin.Conditions.Select(Describe).SequenceEqual(expectedRuinConditions));

        foreach (var (id, name, refType) in new (uint, string, uint)[] { (3, "Boss", 0x130F7), (4, "RuinMarker", 0x10F63C) })
        {
            var alias = quest.Aliases.SingleOrDefault(candidate => candidate.ID == id);
            context.Check($"alias {id} is {name}, required, and filled from the Ruin alias by ref type {refType:X6}",
                alias?.Name == name && alias.Type == QuestAlias.TypeEnum.Reference && !(alias.Flags?.HasFlag(QuestAlias.Flag.Optional) == true)
                && alias.ForcedReference.FormKeyNullable is null
                && alias.Location?.AliasID == 2 && alias.Location.RefType.FormKeyNullable == Vanilla(refType)
                && alias.Location.Keyword.FormKeyNullable is null);
        }
    }

    private static void VerifyListGlobalAndPackages(VerificationContext context, Quest quest)
    {
        var mod = context.Mod;
        var holds = mod.FormLists.SingleOrDefault(list => list.EditorID == "GooBelt_PureGooSuitHolds");
        FormKey[] expectedHolds =
        [
            Vanilla(0x16772), Vanilla(0x16770), Vanilla(0x1676C), Vanilla(0x1676A), Vanilla(0x16769),
            Vanilla(0x1676F), Vanilla(0x1676E), Vanilla(0x1676D), Vanilla(0x1676B),
        ];
        context.Check("the holds list is at 000949 and holds exactly the nine Skyrim hold locations",
            holds?.FormKey == new FormKey(GooBelt, 0x949) && holds.Items.Count == 9
            && context.SameFormKeys(holds.Items.Select(item => item.FormKey), expectedHolds));

        var state = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_PureGooSuitCompanionState");
        context.Check("the companion-state global is an int at 00094A defaulting to 0", state?.FormKey == new FormKey(GooBelt, 0x94A) && state is IGlobalIntGetter { Data: 0 });

        var follow = mod.Packages.SingleOrDefault(package => package.EditorID == "GooBelt_PureGooSuitFollowPackage");
        var wait = mod.Packages.SingleOrDefault(package => package.EditorID == "GooBelt_PureGooSuitWaitPackage");
        context.Check("the follow and wait packages are at 00094B and 00094C", follow?.FormKey == new FormKey(GooBelt, 0x94B) && wait?.FormKey == new FormKey(GooBelt, 0x94C));
        bool StateCondition(IPackageGetter? package, float expected) =>
            package is not null && package.Conditions.Count == 1
            && package.Conditions[0].Data is IGetGlobalValueConditionDataGetter global
            && global.Global.Link.FormKey == new FormKey(GooBelt, 0x94A)
            && package.Conditions[0].CompareOperator == CompareOperator.EqualTo
            && package.Conditions[0] is IConditionFloatGetter { ComparisonValue: var value } && value == expected;
        context.Check("the follow package is the vanilla follow template, only while the state is 1",
            follow?.PackageTemplate.FormKeyNullable == Vanilla(0xD530D) && StateCondition(follow, 1));
        context.Check("the wait package is the Sandbox template, only while the state is 2",
            wait?.PackageTemplate.FormKeyNullable == Vanilla(0x1C254) && StateCondition(wait, 2));
        context.Check("both packages are owned by the quest", follow?.OwnerQuest.FormKeyNullable == quest.FormKey && wait?.OwnerQuest.FormKeyNullable == quest.FormKey);

        var location = wait is not null && wait.Data.TryGetValue(0, out var data) ? data as IPackageDataLocationGetter : null;
        context.Check("the wait package sandboxes near the RuinMarker alias (alias 4)",
            location?.Location.Target is ILocationFallbackGetter { Type: LocationTargetRadius.LocationType.AliasForReference, Data: 4 });
        bool Flag(int index) => wait is not null && wait.Data.TryGetValue((sbyte)index, out var entry) && entry is IPackageDataBoolGetter { Data: true };
        context.Check("the wait package does not eat or sleep", wait is not null && !Flag(1) && !Flag(3));
        context.Check("no other package changed: six in all, none of them vanilla", mod.Packages.All(package => package.FormKey.ModKey == GooBelt));
    }

    private static void VerifyController(VerificationContext context, Quest quest)
    {
        var controller = context.Mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooProtection")?.VirtualMachineAdapter?.Scripts
            .SingleOrDefault(candidate => candidate.Name == "GooBelt_QuestController");
        context.Check("the quest controller links The Pure Goo Suit", controller is not null && context.ObjectProperty(controller, "PureGooSuit") == quest.FormKey);
        var mod = context.Mod;
        foreach (var (label, piece) in new (string, uint)[] { ("catsuit", 0), ("gloves", 1), ("boots", 2) })
        {
            var inventory = mod.Armors.SingleOrDefault(armor => armor.FormKey == new FormKey(GooBelt, 0x8C0u + 2 * (16 + piece)));
            context.Check($"the Light Red {label} armored inventory record is a Light Red armored one", inventory?.EditorID?.Contains("LightRed", StringComparison.Ordinal) == true);
        }
    }

    // Helpers for the dialogue checks.
    private static bool HasStage(IDialogResponsesGetter? info, FormKey stageQuest, CompareOperator op, float value) =>
        info?.Conditions.Any(condition => condition.Data is IGetStageConditionDataGetter stage && stage.Quest.Link.FormKey == stageQuest
            && condition.CompareOperator == op && condition is IConditionFloatGetter { ComparisonValue: var found } && found == value) == true;

    private static bool HasRunning(IDialogResponsesGetter? info, FormKey quest, float value) =>
        info?.Conditions.Any(condition => condition.Data is IGetQuestRunningConditionDataGetter running && running.Quest.Link.FormKey == quest
            && condition.CompareOperator == CompareOperator.EqualTo && condition is IConditionFloatGetter { ComparisonValue: var found } && found == value) == true;

    private static bool HasGlobal(IDialogResponsesGetter? info, FormKey global, float value) =>
        info?.Conditions.Any(condition => condition.Data is IGetGlobalValueConditionDataGetter found && found.Global.Link.FormKey == global
            && condition.CompareOperator == CompareOperator.EqualTo && condition is IConditionFloatGetter { ComparisonValue: var number } && number == value) == true;

    private static bool IsSpokenBy(IDialogResponsesGetter? info, FormKey? npc) =>
        info?.Conditions.Any(condition => condition.Data is IGetIsIDConditionDataGetter id && id.Object.Link.FormKey == npc
            && condition.CompareOperator == CompareOperator.EqualTo && condition is IConditionFloatGetter { ComparisonValue: 1 }) == true;

    // WornHasKeyword(zad_Lockable) on the player, compared with the given value.
    private static bool WearsLockable(IDialogResponsesGetter? info, float value) =>
        info?.Conditions.Any(condition => condition.Data is IWornHasKeywordConditionDataGetter worn
            && worn.Keyword.Link.FormKey == GameForms.ZadLockable && worn.Reference.FormKey == GameForms.PlayerRef
            && condition.CompareOperator == CompareOperator.EqualTo && condition is IConditionFloatGetter { ComparisonValue: var found } && found == value) == true;

    private static bool IsGoodbye(IDialogResponsesGetter? info) => info?.Flags?.Flags == DialogResponses.Flag.Goodbye;

    private static string? Fragment(IDialogResponsesGetter? info) =>
        info?.VirtualMachineAdapter?.ScriptFragments?.OnEnd is { FragmentName: "Fragment_0" } end ? end.ScriptName : null;

    private static bool Lines(IDialogResponsesGetter? info, params string[] expected) =>
        info is not null && info.Responses.Select(response => response.Text.String).SequenceEqual(expected);

    private static FormKey? FragmentObject(IDialogResponsesGetter? info, string property) =>
        info?.VirtualMachineAdapter?.Scripts.SingleOrDefault()?.Properties.OfType<IScriptObjectPropertyGetter>()
            .SingleOrDefault(candidate => candidate.Name == property)?.Object.FormKey;

    // The wearing topic: the offer INFO ordered first (five lines), the original four-line INFO second.
    private static void VerifyOffer(VerificationContext context, Quest quest)
    {
        var mod = context.Mod;
        var main = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooProtection");
        var nicole = mod.Npcs.SingleOrDefault(npc => npc.EditorID == "GooBelt_Nicole")?.FormKey;
        var pureGooBelt = new FormKey(GooBelt, 0x904);
        var wearing = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleWearingTopic");
        var offer = wearing?.Responses.ElementAtOrDefault(0);
        var original = wearing?.Responses.ElementAtOrDefault(1);
        string[] fourLines =
        [
            "I had a feeling the goo belt might not evolve, so I made this suit. It blocks any goo from outside.",
            "I left off the bra and hood. They are the most uncomfortable parts, and I feel safe enough like this at home.",
            "Technically I only need one Warded piece for the ward, but I like how I look in the set.",
            "It still needs testing, and I still need the Warded devices to block the cursed traps.",
        ];
        context.Check("the wearing topic has exactly two INFOs: the offer first, then the original", wearing?.Responses.Count == 2
            && offer?.FormKey == new FormKey(GooBelt, 0x94E) && original?.FormKey == new FormKey(GooBelt, 0x923));
        context.Check("the offer INFO says the four existing lines then the fifth",
            Lines(offer, [.. fourLines, "Could we go on a little adventure together to test it?"]));
        context.Check("the offer INFO needs The Pure Goo Belt at stage 100 or more and The Pure Goo Suit not running",
            HasStage(offer, pureGooBelt, CompareOperator.GreaterThanOrEqualTo, 100) && HasRunning(offer, quest.FormKey, 0)
            && IsSpokenBy(offer, nicole) && HasStage(offer, main!.FormKey, CompareOperator.GreaterThanOrEqualTo, 70) && !IsGoodbye(offer));
        context.Check("the original INFO keeps the four lines and shows only while the suit quest runs before stage 70",
            Lines(original, fourLines)
            && HasStage(original, pureGooBelt, CompareOperator.GreaterThanOrEqualTo, 100) && HasRunning(original, quest.FormKey, 1)
            && HasStage(original, quest.FormKey, CompareOperator.LessThan, 70) && IsSpokenBy(original, nicole));

        var okay = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooSuitOkayTopic");
        var later = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooSuitMaybeLaterTopic");
        context.Check("the offer INFO links Okay and Maybe later, which are on GooProtection in the wearing branch",
            offer is not null && offer.LinkTo.Select(link => link.FormKey).SequenceEqual([okay?.FormKey ?? default, later?.FormKey ?? default])
            && okay?.Name?.String == "Okay" && later?.Name?.String == "Maybe later"
            && okay.Quest.FormKey == main.FormKey && later.Quest.FormKey == main.FormKey
            && okay.Branch.FormKeyNullable == wearing?.Branch.FormKeyNullable && later.Branch.FormKeyNullable == wearing?.Branch.FormKeyNullable
            && okay.Responses.Count == 2 && later.Responses.Count == 1);
        // Two INFOs on Okay, the restraint refusal first (as The Pure Goo Belt's offer orders them), then the start.
        var refusedInfo = okay?.Responses.ElementAtOrDefault(0);
        var okayInfo = okay?.Responses.ElementAtOrDefault(1);
        context.Check("Okay while wearing any zad_Lockable device refuses, starts nothing and has no fragment",
            refusedInfo?.FormKey == new FormKey(GooBelt, 0x96D)
            && Lines(refusedInfo, "I can't start the test while you're wearing any restraints.") && IsGoodbye(refusedInfo)
            && HasRunning(refusedInfo, quest.FormKey, 0) && IsSpokenBy(refusedInfo, nicole) && refusedInfo?.VirtualMachineAdapter is null
            && WearsLockable(refusedInfo, 1));
        var laterInfo = later?.Responses.SingleOrDefault();
        context.Check("Okay says its line as a goodbye while the quest is not running, and its fragment starts the quest",
            Lines(okayInfo, "Wonderful. You'll need protecting too, so I made you a suit of your own.",
                "Hold still while I seal you in. Only I can take it off, so don't lose me in there.")
            && WearsLockable(okayInfo, 0) && IsGoodbye(okayInfo) && HasRunning(okayInfo, quest.FormKey, 0) && IsSpokenBy(okayInfo, nicole)
            && Fragment(okayInfo) == "TIF_GooBelt_PureGooSuitStart" && FragmentObject(okayInfo, "PureGooSuit") == quest.FormKey);
        context.Check("Maybe later says its line as a goodbye with no fragment",
            Lines(laterInfo, "Suit yourself. I'll be here when you're ready.") && IsGoodbye(laterInfo) && HasRunning(laterInfo, quest.FormKey, 0)
            && IsSpokenBy(laterInfo, nicole) && laterInfo?.VirtualMachineAdapter is null);
    }

    private static void VerifyQuestDialogue(VerificationContext context, Quest quest)
    {
        var mod = context.Mod;
        var nicole = mod.Npcs.SingleOrDefault(npc => npc.EditorID == "GooBelt_Nicole")?.FormKey;
        var state = new FormKey(GooBelt, 0x94A);
        var playerFollowerCount = Vanilla(0xBCC98);

        var carryOn = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooSuitCarryOnTopic");
        var test = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooSuitTestTopic");
        var research = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooSuitResearchTopic");
        var newSuit = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooSuitNewSuitTopic");
        var branches = new List<DialogBranch>();

        foreach (var (label, topic, prompt, stage, fragment, goodbye, lines) in new (string, DialogTopic?, string, float?, string?, bool, string[])[]
        {
            ("carry on", carryOn, "Let's carry on.", null, "TIF_GooBelt_PureGooSuitResume", true, ["Lead the way."]),
            ("test", test, "How did the test go?", 50, "TIF_GooBelt_PureGooSuitTest", true,
                [
                    "Fairly well. It kept us both safe from the traps, but without any armor it's no use.",
                    "Hold still and I'll let you out of yours.",
                    "I'm going to head home and do some research. Why don't you come visit in a few days?",
                ]),
            ("research", research, "How's the research going?", 60, null, false, ["Well, but quicker with fewer interruptions."]),
            ("new suit", newSuit, "I like the new suit. Red suits you.", 70, "TIF_GooBelt_PureGooSuitComplete", false,
                [
                    "Thank you. It's not just pretty, though. It's armored and enchantable.",
                    "But I couldn't convince the goo to be anything other than a restraint.",
                    "You can craft it yourself by working some ebony into the Soul-Goo, with flowers for the color.",
                    "I really enjoyed our little adventure. Would you let me join you for a bit longer?",
                ]),
        })
        {
            var info = topic?.Responses.SingleOrDefault();
            var branch = mod.DialogBranches.SingleOrDefault(candidate => candidate.FormKey == topic?.Branch.FormKeyNullable);
            context.Check($"Pure Goo Suit {label} topic prompt, priority and quest", topic?.Name?.String == prompt && topic.Priority == 70 && topic.Quest.FormKey == quest.FormKey);
            context.Check($"Pure Goo Suit {label} response lines", Lines(info, lines));
            context.Check($"Pure Goo Suit {label} is spoken by Nicole", IsSpokenBy(info, nicole));
            context.Check(stage is null
                ? $"Pure Goo Suit {label} shows only while the companion state is 2 (waiting) and has no stage test"
                : $"Pure Goo Suit {label} shows only at stage {stage}",
                stage is null
                    ? HasGlobal(info, state, 2) && info?.Conditions.All(condition => condition.Data is not IGetStageConditionDataGetter) == true
                    : HasStage(info, quest.FormKey, CompareOperator.EqualTo, stage.Value));
            context.Check($"Pure Goo Suit {label} fragment {fragment ?? "(none)"} and goodbye {goodbye}",
                Fragment(info) == fragment && (fragment is not null || info?.VirtualMachineAdapter is null) && IsGoodbye(info) == goodbye);
            context.Check($"Pure Goo Suit {label} is a top-level player branch on The Pure Goo Suit",
                branch is not null && branch.Quest.FormKey == quest.FormKey && branch.StartingTopic.FormKeyNullable == topic?.FormKey
                && branch.Flags?.HasFlag(DialogBranch.Flag.TopLevel) == true && branch.Category == DialogBranch.CategoryType.Player);
            if (branch is not null)
            {
                branches.Add(branch);
            }
        }

        var view = mod.DialogViews.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_PureGooSuitView");
        context.Check("The Pure Goo Suit dialogue view lists exactly the four branches",
            view is not null && view.FormKey == new FormKey(GooBelt, 0x94D) && view.Quest.FormKey == quest.FormKey && branches.Count == 4
            && context.SameFormKeys(view.Branches.Select(link => link.FormKey), branches.Select(branch => branch.FormKey)));

        var newSuitInfo = newSuit?.Responses.SingleOrDefault();
        var ofCourse = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooSuitOfCourseTopic");
        var later = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooSuitNewSuitLaterTopic");
        context.Check("the new-suit INFO links Of course. and Maybe later. in its branch on The Pure Goo Suit",
            newSuitInfo is not null && newSuitInfo.LinkTo.Select(link => link.FormKey).SequenceEqual([ofCourse?.FormKey ?? default, later?.FormKey ?? default])
            && ofCourse?.Name?.String == "Of course." && later?.Name?.String == "Maybe later."
            && ofCourse.Quest.FormKey == quest.FormKey && later.Quest.FormKey == quest.FormKey
            && ofCourse.Branch.FormKeyNullable == newSuit?.Branch.FormKeyNullable && later.Branch.FormKeyNullable == newSuit?.Branch.FormKeyNullable);

        var follow = ofCourse?.Responses.ElementAtOrDefault(0);
        var busy = ofCourse?.Responses.ElementAtOrDefault(1);
        context.Check("Of course. has two INFOs, split on PlayerFollowerCount", ofCourse?.Responses.Count == 2);
        context.Check("Of course. with no follower says its line and its fragment calls SetFollower through DialogueFollower",
            Lines(follow, "Let's go.") && HasGlobal(follow, playerFollowerCount, 0) && IsSpokenBy(follow, nicole) && IsGoodbye(follow)
            && Fragment(follow) == "TIF_GooBelt_PureGooSuitFollow" && FragmentObject(follow, "DialogueFollower") == Vanilla(0x750BA));
        context.Check("Of course. with a follower already says the other line with no fragment",
            Lines(busy, "You already have someone with you. Come and find me when you're on your own.")
            && HasGlobal(busy, playerFollowerCount, 1) && IsSpokenBy(busy, nicole) && IsGoodbye(busy) && busy?.VirtualMachineAdapter is null);
        var laterInfo = later?.Responses.SingleOrDefault();
        context.Check("Maybe later. says its line as a goodbye with no fragment",
            Lines(laterInfo, "Suit yourself. I'll be here when you're ready.") && IsGoodbye(laterInfo) && IsSpokenBy(laterInfo, nicole) && laterInfo?.VirtualMachineAdapter is null);
    }

    // The dismiss topic override holds only our INFO; every vanilla INFO stays with the master.
    private static void VerifyDismissOverride(VerificationContext context)
    {
        var mod = context.Mod;
        var nicole = mod.Npcs.SingleOrDefault(npc => npc.EditorID == "GooBelt_Nicole")?.FormKey;
        var overrides = mod.DialogTopics.Where(topic => topic.FormKey.ModKey != GooBelt).ToList();
        context.Check("the only dialogue topic override in the plugin is vanilla's DialogueFollowerDismissTopic 05C80C",
            overrides.Count == 1 && overrides[0].FormKey == Vanilla(0x5C80C) && overrides[0].EditorID == "DialogueFollowerDismissTopic");
        context.Check("no INFO of Skyrim, Dawnguard or Dragonborn is overridden anywhere in the plugin",
            mod.DialogTopics.SelectMany(topic => topic.Responses).All(info => info.FormKey.ModKey == GooBelt));

        var topic = overrides.SingleOrDefault();
        context.Check("the dismiss override keeps the prompt, quest and branch of the vanilla topic",
            topic?.Name?.String == "It's time for us to part ways." && topic.Quest.FormKeyNullable == Vanilla(0x750BA)
            && topic.Branch.FormKeyNullable == Vanilla(0x5C84F) && topic.Priority == 10
            && topic.Category == DialogTopic.CategoryEnum.Topic && topic.Subtype == DialogTopic.SubtypeEnum.Custom);
        context.Check("the dismiss override has the header of the winning Dragonborn override (Version2 7)", topic?.Version2 == 7);
        context.Check("the dismiss override holds exactly one INFO, ours at 000964", topic?.Responses.Count == 1 && topic.Responses[0].FormKey == new FormKey(GooBelt, 0x964));

        var info = topic?.Responses.SingleOrDefault();
        context.Check("the dismiss INFO is ordered first (no previous-INFO link) and links nothing",
            info is not null && info.PreviousDialog.IsNull && info.LinkTo.Count == 0);
        context.Check("the dismiss INFO is spoken by Nicole while she is in CurrentFollowerFaction, and nothing else",
            info is not null && info.Conditions.Count == 2 && IsSpokenBy(info, nicole)
            && info.Conditions.Any(condition => condition.Data is IGetInFactionConditionDataGetter faction && faction.Faction.Link.FormKey == Vanilla(0x5C84E)
                && condition.CompareOperator == CompareOperator.EqualTo && condition is IConditionFloatGetter { ComparisonValue: 1 }));
        context.Check("the dismiss INFO says Nicole's line as a goodbye",
            Lines(info, "I'll be back at the farm doing research if you need me. Be safe.") && IsGoodbye(info));
        var script = info?.VirtualMachineAdapter?.Scripts.SingleOrDefault();
        context.Check("the dismiss INFO's fragment replicates the generic one: pDialogueFollower 0750BA and DismissedFollowerFaction 05C84C",
            Fragment(info) == "TIF_GooBelt_NicoleDismiss" && script?.Name == "TIF_GooBelt_NicoleDismiss"
            && FragmentObject(info, "pDialogueFollower") == Vanilla(0x750BA) && FragmentObject(info, "DismissedFollowerFaction") == Vanilla(0x5C84C)
            && script?.Properties.Count == 2);
    }
}
