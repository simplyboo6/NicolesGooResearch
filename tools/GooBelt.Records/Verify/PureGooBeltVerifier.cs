using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Pure Goo Belt records (docs/spec/quests/the-pure-goo-belt.md): the quest, the prototype belt, the two globals, the Black
// Soul-Goo belt recipe, Nicole's empty outfit, the cover and controller wiring, and every dialogue line.
// Expectations are written out independently of the builder.
internal static class PureGooBeltVerifier
{
    private const string QuestEditorId = "GooBelt_PureGooBelt";

    public static void Verify(VerificationContext context)
    {
        var quest = context.Mod.Quests.SingleOrDefault(candidate => candidate.EditorID == QuestEditorId);
        context.Check("The Pure Goo Belt quest exists", quest is not null);
        if (quest is null)
        {
            return;
        }

        VerifyQuest(context, quest);
        VerifyBelt(context, quest);
        VerifyGlobalsRecipeAndOutfit(context);
        VerifyWiring(context, quest);
        VerifyDialogue(context, quest);
    }

    private static void VerifyQuest(VerificationContext context, Quest quest)
    {
        context.Check("The Pure Goo Belt is named", quest.Name?.String == "The Pure Goo Belt");
        context.Check("The Pure Goo Belt has its journal description",
            quest.Description?.String == "Nicole has a prototype belt made only of goo, and wants me to test it.");
        context.Check("The Pure Goo Belt is not start-game-enabled", !quest.Flags.HasFlag(Quest.Flag.StartGameEnabled));
        context.Check("The Pure Goo Belt is a side quest at priority 50", quest.Type == Quest.TypeEnum.SideQuest && quest.Priority == 50);

        var stages = quest.Stages.ToDictionary(stage => (int)stage.Index);
        context.Check("The Pure Goo Belt stages are 10, 20, 30, 35, 40, 45, 50, 60 and 100",
            stages.Keys.OrderBy(index => index).SequenceEqual([10, 20, 30, 35, 40, 45, 50, 60, 100]));
        string? Log(int stage) => stages.TryGetValue(stage, out var found) ? found.LogEntries.SingleOrDefault()?.Entry?.String : null;
        context.Check("stages 10, 30 and 40 are hidden (no log entry)",
            new[] { 10, 30, 40 }.All(stage => stages.TryGetValue(stage, out var found) && found.LogEntries.Count == 0));
        context.Check("stages 20, 35, 45, 50, 60 and 100 each have a non-empty log entry",
            new[] { 20, 35, 45, 50, 60, 100 }.All(stage => !string.IsNullOrWhiteSpace(Log(stage))));
        context.Check("only stage 100 completes the quest",
            quest.Stages.Where(stage => stage.LogEntries.Any(entry => entry.Flags?.HasFlag(QuestLogEntry.Flag.CompleteQuest) == true))
                .Select(stage => (int)stage.Index).SequenceEqual([100]));
        foreach (var (stage, text) in new (int, string)[]
        {
            (20, "Nicole has a prototype belt made purely of goo, shaped with a soul gem. She locked it on me and wants to test it."),
            (35, "Nicole fed me concentrated goo to test the belt. The belt held, but the goo has left me bound. I should tell Nicole how the test went."),
            (45, "Nicole locked cursed plugs and a piercing on me under the prototype belt, and wants to explain the next part of the test."),
            (50, "Nicole hopes the belt will evolve like the Goo-Steel belt did if it absorbs twice as much magicka. I should let hostile Destruction magic hit me."),
            (60, "The belt has absorbed all the magicka it can, but it has not evolved. I should return to Nicole."),
            (100, "The belt never evolved, but Nicole let me out and taught me how to craft the Black Soul-Goo Chastity Belt at a forge."),
        })
        {
            context.Check($"The Pure Goo Belt stage {stage} log entry text", Log(stage) == text);
        }

        var objectives = quest.Objectives.ToDictionary(objective => (int)objective.Index);
        context.Check("The Pure Goo Belt objectives are 20, 35, 45, 50 and 60", objectives.Keys.OrderBy(index => index).SequenceEqual([20, 35, 45, 50, 60]));
        foreach (var (index, text, targetsNicole) in new (int, string, bool)[]
        {
            (20, "Ask Nicole about the test", true),
            (35, "Tell Nicole how the test went", true),
            (45, "Talk to Nicole", true),
            (50, "Let the belt absorb twice as much magicka as the Goo-Steel belt", false),
            (60, "Return to Nicole", true),
        })
        {
            var found = objectives.TryGetValue(index, out var objective) ? objective : null;
            context.Check($"The Pure Goo Belt objective {index} text", found?.DisplayText?.String == text);
            context.Check($"The Pure Goo Belt objective {index} {(targetsNicole ? "targets Nicole (alias 0)" : "has no marker")}",
                found is not null && (targetsNicole ? found.Targets.Select(target => target.AliasID).SequenceEqual([0]) : found.Targets.Count == 0));
        }

        context.Check("The Pure Goo Belt has two aliases", quest.Aliases.Count == 2 && quest.NextAliasID == 2);
        var nicoleAlias = quest.Aliases.SingleOrDefault(alias => alias.ID == 0);
        context.Check("alias 0 is Nicole, forced to her placed reference, with no packages",
            nicoleAlias?.Name == "Nicole" && nicoleAlias.ForcedReference.FormKeyNullable == ManualIds.NicoleRef && nicoleAlias.PackageData.Count == 0);
        context.Check("Nicole's alias is optional and allows disabled",
            nicoleAlias?.Flags is { } flags && flags.HasFlag(QuestAlias.Flag.Optional) && flags.HasFlag(QuestAlias.Flag.AllowDisabled));
        var playerAlias = quest.Aliases.SingleOrDefault(alias => alias.ID == 1);
        context.Check("alias 1 is the player, forced to PlayerRef", playerAlias?.Name == "Player" && playerAlias.ForcedReference.FormKeyNullable == GameForms.PlayerRef);

        var aliasScript = quest.VirtualMachineAdapter?.Aliases.SingleOrDefault();
        context.Check("The Pure Goo Belt has one alias script, on the player alias",
            quest.VirtualMachineAdapter?.Aliases.Count == 1
            && aliasScript?.Property.Alias == 1
            && aliasScript.Property.Object.FormKey == quest.FormKey
            && aliasScript.Scripts.Count == 1
            && aliasScript.Scripts[0].Name == "GooBelt_PureGooBeltPlayerAlias");

        var script = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_PureGooBeltQuestScript");
        context.Check("The Pure Goo Belt quest script exists", script is not null && quest.VirtualMachineAdapter?.Scripts.Count == 1);
        if (script is null)
        {
            return;
        }

        foreach (var (name, expected) in new (string, FormKey)[]
        {
            ("libs", GameForms.DdLibsQuest),
            ("UDCDmain", GameForms.UdCustomDeviceQuest),
            ("PlugAnalInventory", GameForms.UdCursedAnalPlugInventory),
            ("PlugVaginalInventory", GameForms.UdCursedVaginalPlugInventory),
            ("PiercingInventory", GameForms.UdJeweledClitoralPiercingInventory),
            ("PureGooBeltInventory", FormIds.PureGooBeltInventory),
            ("PlugAnalKeyword", GameForms.ZadPlugAnal),
            ("PlugVaginalKeyword", GameForms.ZadPlugVaginal),
            ("PiercingKeyword", GameForms.ZadPiercingsVaginal),
            ("BeltKeyword", GameForms.ZadDeviousBelt),
            ("LockableKeyword", GameForms.ZadLockable),
            ("ConcentratedGoo", GameForms.ConcentratedGoo),
            ("ThresholdOverride", FormIds.PureGooThresholdOverride),
            ("RecipeUnlocked", FormIds.SoulGooBeltRecipeUnlocked),
            ("GooProtection", FormIds.GooProtectionQuest),
        })
        {
            context.Check($"The Pure Goo Belt script {name} link", context.ObjectProperty(script, name) == expected);
        }

        var aliasProperty = script.Properties.OfType<ScriptObjectProperty>().SingleOrDefault(property => property.Name == "NicoleAlias");
        context.Check("The Pure Goo Belt NicoleAlias is bound to alias 0",
            aliasProperty is not null && aliasProperty.Object.FormKey == quest.FormKey && aliasProperty.Alias == 0);
    }

    private static void VerifyBelt(VerificationContext context, Quest quest)
    {
        var mod = context.Mod;
        var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_PureGooBelt_Inventory");
        var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_PureGooBelt_Rendered");
        var soulGooInventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_SoulGooBelt_Inventory");
        var soulGooRendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_SoulGooBelt_Rendered");
        context.Check("prototype Soul-Goo belt records exist", inventory is not null && rendered is not null);
        if (inventory is null || rendered is null || soulGooInventory is null || soulGooRendered is null)
        {
            return;
        }

        context.Check("prototype belt inventory name", inventory.Name?.String == "Prototype Soul-Goo Chastity Belt");
        context.Check("prototype belt rendered record is nameless like every rendered device", rendered.Name?.String == soulGooRendered.Name?.String);
        context.Check("prototype belt description",
            inventory.Description?.String == "A prototype belt of pure goo, shaped with a soul gem. It holds its form without any metal.");
        context.Check("prototype belt rendered keywords equal the Black Soul-Goo belt's",
            (rendered.Keywords ?? []).Select(link => link.FormKey).Order().SequenceEqual((soulGooRendered.Keywords ?? []).Select(link => link.FormKey).Order()));
        context.Check("prototype belt inventory keywords equal the Black Soul-Goo belt's",
            (inventory.Keywords ?? []).Select(link => link.FormKey).Order().SequenceEqual((soulGooInventory.Keywords ?? []).Select(link => link.FormKey).Order()));
        context.Check("prototype belt rendered biped slots equal the Black Soul-Goo belt's (slot 49)",
            rendered.BodyTemplate?.FirstPersonFlags == soulGooRendered.BodyTemplate?.FirstPersonFlags
            && inventory.BodyTemplate?.FirstPersonFlags == soulGooInventory.BodyTemplate?.FirstPersonFlags);
        context.Check("prototype belt uses the Black Soul-Goo belt's DD ArmorAddon",
            rendered.Armature.Count > 0 && rendered.Armature.Select(link => link.FormKey).SequenceEqual(soulGooRendered.Armature.Select(link => link.FormKey)));
        context.Check("prototype belt inventory model matches the Black Soul-Goo belt's",
            inventory.WorldModel?.Female?.Model?.File.GivenPath == soulGooInventory.WorldModel?.Female?.Model?.File.GivenPath);
        context.Check("prototype belt has no recipe", mod.ConstructibleObjects.All(recipe => recipe.CreatedObject.FormKey != inventory.FormKey));
        context.Check("prototype belt is in no form list",
            mod.FormLists.All(list => list.Items.All(item => item.FormKey != inventory.FormKey && item.FormKey != rendered.FormKey)));

        var inventoryScript = context.Script(inventory, "GooBelt_EquipScript");
        context.Check("prototype belt inventory does not advance Goo Protection or start a lockout",
            inventoryScript is not null && inventoryScript.Properties.All(property => property.Name is not ("GooProtectionQuest" or "WardedMonitor" or "WardedLockoutKeywords")));
        var renderedScript = context.Script(rendered, "GooBelt_BeltRenderScript");
        context.Check("prototype belt rendered script is GooBelt_BeltRenderScript", renderedScript is not null);
        if (renderedScript is null)
        {
            return;
        }

        context.Check("prototype belt rendered obeys the Pure Goo lock", context.BoolProperty(renderedScript, "ObeysPureGooLock") == true);
        context.Check("prototype belt rendered links The Pure Goo Belt quest", context.ObjectProperty(renderedScript, "PureGooQuest") == quest.FormKey);
        context.Check("prototype belt rendered obeys the Warded lockout", context.BoolProperty(renderedScript, "ObeysWardedLockout") == true);
        context.Check("prototype belt rendered starts no Warded lockout and has no evolution wiring",
            renderedScript.Properties.All(property => property.Name is not ("IsWarded" or "WardedMonitor" or "WardedLockoutKeywords" or "ObeysEvolutionLock" or "EvolutionQuest")));

        var questLinked = mod.Armors
            .Where(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => context.ObjectProperty(script, "PureGooQuest") is not null) == true)
            .Select(armor => armor.EditorID)
            .ToList();
        context.Check("PureGooQuest is set only on the prototype belt rendered record", questLinked.SequenceEqual(["GooBelt_PureGooBelt_Rendered"]));
        var locked = mod.Armors
            .Where(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => context.BoolProperty(script, "ObeysPureGooLock") == true) == true)
            .Select(armor => armor.EditorID)
            .ToList();
        context.Check("ObeysPureGooLock is set only on the prototype belt rendered record", locked.SequenceEqual(["GooBelt_PureGooBelt_Rendered"]));
    }

    private static void VerifyGlobalsRecipeAndOutfit(VerificationContext context)
    {
        var mod = context.Mod;
        context.Check("Pure Goo threshold override global exists as an int defaulting to 0",
            mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_PureGooThresholdOverride") is IGlobalIntGetter { Data: 0 });
        var unlocked = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_SoulGooBeltRecipeUnlocked");
        context.Check("Black Soul-Goo belt recipe-unlock global exists, defaulting to 0", unlocked is IGlobalIntGetter { Data: 0 });

        var recipe = mod.ConstructibleObjects.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_Recipe_SoulGooBelt");
        context.Check("Black Soul-Goo belt recipe exists", recipe is not null);
        if (recipe is not null)
        {
            context.Check("recipe is crafted at the forge", recipe.WorkbenchKeyword.FormKeyNullable == GameForms.CraftingSmithingForge);
            context.Check("recipe creates one Black Soul-Goo belt inventory item",
                recipe.CreatedObject.FormKey == FormIds.SoulGooBeltInventory && recipe.CreatedObjectCount == 1);
            context.Check("recipe needs exactly one filled Black Soul Gem and one Concentrated Black Goo",
                recipe.Items?.Count == 2
                && context.HasItem(recipe, GameForms.BlackSoulGemFilled, 1)
                && context.HasItem(recipe, GameForms.ConcentratedGoo, 1));
            context.Check("recipe is gated by the recipe-unlock global",
                recipe.Conditions.Count == 1
                && recipe.Conditions[0] is ConditionFloat { CompareOperator: CompareOperator.EqualTo, ComparisonValue: 1 } condition
                && condition.Data is GetGlobalValueConditionData global
                && global.Global.Link.FormKey == unlocked?.FormKey);
        }

        var outfit = mod.Outfits.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_NicoleEmptyOutfit");
        context.Check("Nicole's empty outfit exists with no items", outfit is not null && (outfit.Items is null || outfit.Items.Count == 0));
        context.Check("Nicole's default outfit is still the mage robes", mod.Npcs.SingleOrDefault(npc => npc.EditorID == "GooBelt_Nicole")?.DefaultOutfit.FormKey == GameForms.MageRobesOutfit);
    }

    private static void VerifyWiring(VerificationContext context, Quest quest)
    {
        var mod = context.Mod;
        foreach (var (editorId, scriptName) in new[]
        {
            ("GooBelt_WardedMonitor", "GooBelt_WardedMonitorScript"),
            ("GooBelt_SoulGooMonitor", "GooBelt_SoulGooMonitorScript"),
        })
        {
            var script = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == editorId)?.VirtualMachineAdapter?.Scripts
                .SingleOrDefault(candidate => candidate.Name == scriptName);
            context.Check($"{editorId} links the prototype belt's rendered record as a cover",
                script is not null && context.ObjectProperty(script, "PureGooBeltRendered") == FormIds.PureGooBeltRendered);
        }

        var controller = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooProtection")?.VirtualMachineAdapter?.Scripts
            .SingleOrDefault(candidate => candidate.Name == "GooBelt_QuestController");
        context.Check("the quest controller links The Pure Goo Belt", controller is not null && context.ObjectProperty(controller, "PureGoo") == quest.FormKey);
        context.Check("the quest controller links Nicole's empty outfit",
            controller is not null && context.ObjectProperty(controller, "NicoleEmptyOutfit") == FormIds.NicoleEmptyOutfit);
        foreach (var (name, expected) in new (string, FormKey)[]
        {
            ("SoulGooCatsuitInventory", FormIds.SoulGooCatsuitInventory),
            ("SoulGooCatsuitRendered", FormIds.SoulGooCatsuitRendered),
            ("SoulGooGlovesInventory", FormIds.SoulGooGlovesInventory),
            ("SoulGooGlovesRendered", FormIds.SoulGooGlovesRendered),
            ("SoulGooBootsInventory", FormIds.SoulGooBootsInventory),
            ("SoulGooBootsRendered", FormIds.SoulGooBootsRendered),
        })
        {
            context.Check($"quest controller {name} link", controller is not null && context.ObjectProperty(controller, name) == expected);
        }

        context.Check("the quest controller has no Soul-Goo hood links (Nicole does not wear the hood)",
            controller is not null && controller.Properties.All(property => !property.Name.StartsWith("SoulGooHood", StringComparison.Ordinal)));
    }

    private static void VerifyDialogue(VerificationContext context, Quest quest)
    {
        var mod = context.Mod;
        var main = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooProtection");
        var evolution = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_GooEvolution");
        var nicole = mod.Npcs.SingleOrDefault(npc => npc.EditorID == "GooBelt_Nicole");

        bool HasStage(IDialogResponsesGetter? info, FormKey? stageQuest, CompareOperator op, float value) =>
            info?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == stageQuest
                && condition.CompareOperator == op && ((ConditionFloat)condition).ComparisonValue == value) == true;
        bool IsSpokenBy(IDialogResponsesGetter? info) =>
            info?.Conditions.Any(condition => condition.Data is GetIsIDConditionData id && id.Object.Link.FormKey == nicole?.FormKey) == true;
        bool IsGoodbye(IDialogResponsesGetter? info) => info?.Flags?.Flags == DialogResponses.Flag.Goodbye;
        bool WearsRestraint(IDialogResponsesGetter? info, float expected) =>
            info?.Conditions.Any(condition => condition.Data is WornHasKeywordConditionData worn
                && worn.Keyword.Link.FormKey == GameForms.ZadLockable
                && worn.RunOnType == Condition.RunOnType.Reference
                && worn.Reference.FormKey == GameForms.PlayerRef
                && condition.CompareOperator == CompareOperator.EqualTo
                && ((ConditionFloat)condition).ComparisonValue == expected) == true;
        string? Fragment(IDialogResponsesGetter? info) => info?.VirtualMachineAdapter?.ScriptFragments?.OnEnd is { FragmentName: "Fragment_0" } end ? end.ScriptName : null;
        bool Lines(IDialogResponsesGetter? info, params string[] expected) =>
            info is not null && info.Responses.Select(response => response.Text.String).SequenceEqual(expected);

        // The "other ideas" topic: the offer first, the original line while the quest runs, nothing once it is complete.
        var otherIdeas = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleOtherIdeasTopic");
        var offer = otherIdeas?.Responses.FirstOrDefault();
        var original = otherIdeas?.Responses.SingleOrDefault(info => info.EditorID == "GooBelt_NicoleOtherIdeasInfo");
        const string OriginalLine = "I'm working with the idea of shaping the heated goo using a soul gem without metal to make something more comfortable.";
        context.Check("the other-ideas topic has the offer and the original INFO", otherIdeas?.Responses.Count == 2);
        context.Check("the offer INFO is ordered first in the other-ideas topic", offer?.EditorID == "GooBelt_PureGooOfferInfo");
        context.Check("the offer INFO says the existing line, then the prototype belt line",
            Lines(offer, OriginalLine, "I actually have a prototype belt that needs testing, if you're interested?"));
        context.Check("the offer INFO needs Goo Evolution complete and The Pure Goo Belt at stage 0",
            HasStage(offer, evolution?.FormKey, CompareOperator.GreaterThanOrEqualTo, 100)
            && HasStage(offer, quest.FormKey, CompareOperator.EqualTo, 0)
            && IsSpokenBy(offer));
        context.Check("the original other-ideas INFO keeps its text",
            Lines(original, OriginalLine));
        context.Check("the original other-ideas INFO shows only while The Pure Goo Belt runs (stage above 0 and below 100)",
            HasStage(original, evolution?.FormKey, CompareOperator.GreaterThanOrEqualTo, 100)
            && HasStage(original, quest.FormKey, CompareOperator.GreaterThan, 0)
            && HasStage(original, quest.FormKey, CompareOperator.LessThan, 100)
            && IsSpokenBy(original));

        var okay = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooOkayTopic");
        var later = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooMaybeLaterTopic");
        context.Check("Okay and Maybe later have their prompts", okay?.Name?.String == "Okay" && later?.Name?.String == "Maybe later");
        context.Check("the offer INFO links Okay and Maybe later",
            offer is not null && offer.LinkTo.Count == 2
            && offer.LinkTo.Any(link => link.FormKey == okay?.FormKey)
            && offer.LinkTo.Any(link => link.FormKey == later?.FormKey));
        context.Check("Okay and Maybe later are on GooProtection in the other-ideas branch",
            okay?.Quest.FormKey == main?.FormKey && later?.Quest.FormKey == main?.FormKey
            && okay?.Branch.FormKeyNullable == otherIdeas?.Branch.FormKeyNullable
            && later?.Branch.FormKeyNullable == otherIdeas?.Branch.FormKeyNullable);

        var laterInfo = later?.Responses.SingleOrDefault();
        context.Check("Maybe later says its line, at stage 0, as a goodbye with no fragment",
            Lines(laterInfo, "Suit yourself. I'll be here when you're ready.")
            && HasStage(laterInfo, quest.FormKey, CompareOperator.EqualTo, 0) && IsSpokenBy(laterInfo)
            && IsGoodbye(laterInfo) && laterInfo?.VirtualMachineAdapter is null);

        var refused = okay?.Responses.FirstOrDefault();
        var start = okay?.Responses.Skip(1).SingleOrDefault();
        context.Check("Okay has exactly two INFOs", okay?.Responses.Count == 2);
        context.Check("Okay refusal comes first: restrained, stage 0, a goodbye with no fragment",
            refused?.EditorID == "GooBelt_PureGooOkayRestrainedInfo"
            && Lines(refused, "I can't start the test while you're wearing any restraints.")
            && WearsRestraint(refused, 1) && HasStage(refused, quest.FormKey, CompareOperator.EqualTo, 0) && IsSpokenBy(refused)
            && IsGoodbye(refused) && refused.VirtualMachineAdapter is null);
        var startScript = start?.VirtualMachineAdapter?.Scripts.SingleOrDefault();
        context.Check("Okay start: unrestrained, stage 0, a goodbye whose fragment starts the fitting",
            start?.EditorID == "GooBelt_PureGooOkayStartInfo"
            && Lines(start, "Hold still, this won't take long.")
            && WearsRestraint(start, 0) && HasStage(start, quest.FormKey, CompareOperator.EqualTo, 0) && IsSpokenBy(start)
            && IsGoodbye(start)
            && Fragment(start) == "TIF_GooBelt_PureGooStart"
            && startScript is not null && context.ObjectProperty(startScript, "PureGoo") == quest.FormKey);

        // The quest's own topics, each from a quest objective that points at Nicole.
        var test = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooTestTopic");
        var eatGoo = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooEatGooTopic");
        var testLater = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooTestLaterTopic");
        var result = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooResultTopic");
        var briefing = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooBriefingTopic");
        var release = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_PureGooReleaseTopic");

        foreach (var (label, topic, prompt, stage, fragment, goodbye, lines) in new (string, DialogTopic?, string, float, string?, bool, string[])[]
        {
            ("test", test, "What's the test?", 20, null, false,
                ["This belt is made purely of goo, shaped with a soul gem. First, I want to check that it blocks concentrated goo as expected."]),
            ("result", result, "The test worked. The belt protected me, even if I'm now annoyingly bound.", 35, "TIF_GooBelt_PureGooResult", true,
                ["Better you than me. Let's move on to the next part of the test."]),
            ("briefing", briefing, "You've locked cursed devices onto and into me. What do you want me to do?", 45, "TIF_GooBelt_PureGooBriefing", false,
                [
                    "I'm hoping that, like the Goo-Steel belt, we can force it to evolve and gain the warding effect.",
                    "Though I'm not optimistic. The methods I used to force it to evolve manually didn't work here.",
                    "Go ahead and do the same thing you did last time, but absorb twice as much magicka damage.",
                ]),
            ("release", release, "I've finished the test, and it didn't evolve. Can you please let me out now?", 60, "TIF_GooBelt_PureGooRelease", false,
                [
                    "Maybe we should let it absorb more to be sure? No. I think this is its limit. I'll let you out and tell you how to craft it.",
                    "Thank you for helping with my latest test. I really appreciate all you've done for me.",
                ]),
        })
        {
            var info = topic?.Responses.SingleOrDefault();
            var branch = mod.DialogBranches.SingleOrDefault(candidate => candidate.FormKey == topic?.Branch.FormKeyNullable);
            context.Check($"Pure Goo {label} topic prompt", topic?.Name?.String == prompt && topic.Priority == 70);
            context.Check($"Pure Goo {label} topic is on The Pure Goo Belt", topic?.Quest.FormKey == quest.FormKey);
            context.Check($"Pure Goo {label} response lines", Lines(info, lines));
            context.Check($"Pure Goo {label} stage {stage} condition", HasStage(info, quest.FormKey, CompareOperator.EqualTo, stage) && IsSpokenBy(info));
            context.Check($"Pure Goo {label} fragment {fragment ?? "(none)"}", Fragment(info) == fragment && (fragment is not null || info?.VirtualMachineAdapter is null));
            context.Check($"Pure Goo {label} goodbye flag is {goodbye}", IsGoodbye(info) == goodbye);
            context.Check($"Pure Goo {label} is a top-level branch on The Pure Goo Belt",
                branch is not null && branch.Quest.FormKey == quest.FormKey && branch.StartingTopic.FormKeyNullable == topic?.FormKey
                && branch.Flags?.HasFlag(DialogBranch.Flag.TopLevel) == true && branch.Category == DialogBranch.CategoryType.Player);
        }

        var testInfo = test?.Responses.SingleOrDefault();
        var eatInfo = eatGoo?.Responses.SingleOrDefault();
        var testLaterInfo = testLater?.Responses.SingleOrDefault();
        context.Check("the test INFO links Okay (eat goo) and Maybe later",
            testInfo is not null && testInfo.LinkTo.Count == 2
            && testInfo.LinkTo.Any(link => link.FormKey == eatGoo?.FormKey)
            && testInfo.LinkTo.Any(link => link.FormKey == testLater?.FormKey));
        context.Check("the test choices are on The Pure Goo Belt in the test branch",
            eatGoo?.Name?.String == "Okay (eat goo)" && testLater?.Name?.String == "Maybe later"
            && eatGoo.Quest.FormKey == quest.FormKey && testLater.Quest.FormKey == quest.FormKey
            && eatGoo.Branch.FormKeyNullable == test?.Branch.FormKeyNullable && testLater.Branch.FormKeyNullable == test?.Branch.FormKeyNullable);
        context.Check("Okay (eat goo) says its line at stage 20 as a goodbye whose fragment feeds the goo",
            Lines(eatInfo, "Down the hatch.") && HasStage(eatInfo, quest.FormKey, CompareOperator.EqualTo, 20) && IsSpokenBy(eatInfo)
            && IsGoodbye(eatInfo) && Fragment(eatInfo) == "TIF_GooBelt_PureGooEatGoo");
        context.Check("the test Maybe later says its line at stage 20 as a goodbye with no fragment",
            Lines(testLaterInfo, "Suit yourself. I'll be here when you're ready.") && HasStage(testLaterInfo, quest.FormKey, CompareOperator.EqualTo, 20)
            && IsSpokenBy(testLaterInfo) && IsGoodbye(testLaterInfo) && testLaterInfo?.VirtualMachineAdapter is null);

        var pureGooView = mod.DialogViews.SingleOrDefault(view => view.EditorID == "GooBelt_PureGooBeltView");
        FormKey?[] viewBranches = [test?.Branch.FormKeyNullable, result?.Branch.FormKeyNullable, briefing?.Branch.FormKeyNullable, release?.Branch.FormKeyNullable];
        context.Check("The Pure Goo Belt dialogue view has exactly the test, result, briefing and release branches",
            pureGooView is not null && pureGooView.Quest.FormKey == quest.FormKey
            && viewBranches.All(key => key.HasValue)
            && new HashSet<FormKey>(pureGooView.Branches.Select(link => link.FormKey)).SetEquals(viewBranches.Select(key => key!.Value))
            && pureGooView.Branches.Count == 4);

        var wearing = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleWearingTopic");
        // The Pure Goo Suit adds an offer INFO ahead of it (PureGooSuitVerifier), so it is the original, second INFO.
        var wearingInfo = wearing?.Responses.SingleOrDefault(info => info.FormKey == FormIds.NicoleWearingInfo);
        var wearingBranch = mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == wearing?.Branch.FormKeyNullable);
        context.Check("the lore topic prompt and lines",
            wearing?.Name?.String == "What are you wearing, by the way?"
            && Lines(wearingInfo,
                "I had a feeling the goo belt might not evolve, so I made this suit. It blocks any goo from outside.",
                "I left off the bra and hood. They are the most uncomfortable parts, and I feel safe enough like this at home.",
                "Technically I only need one Warded piece for the ward, but I like how I look in the set.",
                "It still needs testing, and I still need the Warded devices to block the cursed traps."));
        context.Check("the lore topic is on GooProtection, shown once The Pure Goo Belt is complete (stage 100 or more)",
            wearing?.Quest.FormKey == main?.FormKey && HasStage(wearingInfo, quest.FormKey, CompareOperator.GreaterThanOrEqualTo, 100) && IsSpokenBy(wearingInfo));
        context.Check("the lore topic is a goodbye-less top-level branch on GooProtection linked from the main view",
            !IsGoodbye(wearingInfo) && wearingBranch is not null && wearingBranch.Quest.FormKey == main?.FormKey
            && wearingBranch.StartingTopic.FormKeyNullable == wearing?.FormKey
            && mod.DialogViews.SingleOrDefault(view => view.EditorID == "GooBelt_GooProtectionView")?.Branches.Any(link => link.FormKey == wearingBranch.FormKey) == true);
        context.Check("the lore topic keeps the default priority 50", wearing?.Priority == 50);
    }
}
