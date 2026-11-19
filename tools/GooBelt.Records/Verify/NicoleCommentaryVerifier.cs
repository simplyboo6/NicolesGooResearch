using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's location comments (docs/spec/quests/the-pure-goo-suit.md "Location comments"): three Story Manager quests with one-line scenes
// and topics, and the override of vanilla's WIFollowerCommentNode. Expectations are written out independently of the builder (literal
// FormIDs, literal text).
internal static class NicoleCommentaryVerifier
{
    private const int MaxLineLength = 150;
    private static readonly ModKey Skyrim = ModKey.FromNameAndExtension("Skyrim.esm");
    private static readonly ModKey Dawnguard = ModKey.FromNameAndExtension("Dawnguard.esm");
    private static readonly ModKey DeviousAssets = ModKey.FromNameAndExtension("Devious Devices - Assets.esm");
    private static readonly ModKey GooBelt = ModKey.FromNameAndExtension("GooBelt.esp");

    private enum Kind { None, InLocation, LocationKeyword }

    private sealed record Line(uint Info, string Text, Kind Kind, uint Record);

    private sealed record Expected(string Name, uint Quest, uint Scene, uint Topic, uint Keyword, string Title, Line[] Lines);

    private static readonly Expected[] Types =
    [
        new("Entrances", 0x98E, 0x991, 0x994, 0x4C5BA, "Nicole's Entrance Comments",
        [
            new(0x997, "Yngol Barrow. The goo traps are still in there, and so are the draugr. They always come back.", Kind.InLocation, 0x192C9),
            new(0x998, "Another barrow. If these draugr are anything like Yngol's, they won't stay dead.", Kind.LocationKeyword, 0x130F2),
            new(0x999, "The Dwemer bound metal without any goo. I'd trade every note I own to know how.", Kind.LocationKeyword, 0x130F0),
            new(0x99A, "Dwarven scrap smelts down into ingots. My smelter could use the work.", Kind.LocationKeyword, 0x130F0),
            new(0x99B, "Falmer are blind, but their hearing is sharp. Tread lightly.", Kind.LocationKeyword, 0x130E4),
            new(0x99C, "Where there are Falmer, there are chaurus. Mind their spit.", Kind.LocationKeyword, 0x130E4),
            new(0x99D, "Warlocks. If they've been filling black soul gems, I want them.", Kind.LocationKeyword, 0x130EC),
            new(0x99E, "If one bites you, cure it within three days. I'm not studying vampirism too.", Kind.LocationKeyword, 0x130EB),
        ]),
        new("SetPiece", 0x98F, 0x992, 0x995, 0x4C5D6, "Nicole's View Comments",
        [
            new(0x99F, "Every time I come back here, I tell myself it's for the research.", Kind.InLocation, 0x192C9),
            new(0x9A0, "Two years in a farmhouse with my notes. I'd forgotten Skyrim could look like this.", Kind.None, 0),
        ]),
        new("Danger", 0x990, 0x993, 0x996, 0x4C6D2, "Nicole's Danger Comments",
        [
            new(0x9A1, "Mind the goo traps. I've seen what they do to someone without a suit.", Kind.InLocation, 0x192C9),
            new(0x9A2, "Careful. The last time I ignored a feeling like this, someone else paid for it.", Kind.None, 0),
        ]),
    ];

    public static void Verify(VerificationContext context)
    {
        var nicole = context.Mod.Npcs.SingleOrDefault(npc => npc.EditorID == "GooBelt_Nicole")?.FormKey ?? default;
        foreach (var type in Types)
        {
            VerifyQuest(context, type, nicole);
            VerifyScene(context, type);
            VerifyTopic(context, type, nicole);
        }

        VerifyNode(context);
    }

    private static void VerifyQuest(VerificationContext context, Expected type, FormKey nicole)
    {
        var quest = context.Mod.Quests.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, type.Quest));
        var label = $"commentary quest {type.Name}";
        context.Check($"{label} exists at {type.Quest:X6} as GooBelt_NicoleCommentary{type.Name}",
            quest?.EditorID == $"GooBelt_NicoleCommentary{type.Name}" && quest.Name?.String == type.Title);
        if (quest is null)
        {
            return;
        }

        context.Check($"{label} is not run-once or start-game-enabled, with no flags, priority 0, type None and filter GooBelt\\",
            quest.Flags == 0 && quest.Priority == 0 && quest.Type == Quest.TypeEnum.None && quest.Filter == "GooBelt\\");
        context.Check($"{label} starts from the Story Manager Script Event and has no script", quest.Event?.Type == "SCPT" && quest.VirtualMachineAdapter is null);
        var condition = quest.EventConditions.SingleOrDefault();
        context.Check($"{label} has exactly one event condition, GetEventData GetIsID Keyword {type.Keyword:X6} == 1",
            condition is { CompareOperator: CompareOperator.EqualTo, Data: IGetEventDataConditionDataGetter data }
            && condition is IConditionFloatGetter { ComparisonValue: 1 }
            && data.Function == GetEventDataConditionData.EventFunction.GetIsID && data.Member == GetEventDataConditionData.EventMember.Keyword
            && data.Record.FormKey == new FormKey(Skyrim, type.Keyword));
        context.Check($"{label} has no dialogue conditions", quest.DialogConditions.Count == 0);

        var alias = quest.Aliases.SingleOrDefault();
        context.Check($"{label} has one alias, ID 0 Nicole, reserved-allowing and not optional, filled from event Ref1 of SCPT",
            quest.NextAliasID == 1 && alias is { ID: 0, Name: "Nicole", Type: QuestAlias.TypeEnum.Reference }
            && alias.Flags == QuestAlias.Flag.AllowReserved && alias.FindMatchingRefFromEvent?.FromEvent?.Type == "SCPT"
            && (uint?)alias.FindMatchingRefFromEvent.EventData == 12626);
        context.Check($"{label} alias is filled only by Nicole (GetIsID == 1 and nothing else)",
            alias?.Conditions.Count == 1 && IsGetIsId(alias.Conditions[0], nicole));
    }

    private static void VerifyScene(VerificationContext context, Expected type)
    {
        var scene = context.Mod.Scenes.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, type.Scene));
        var label = $"commentary scene {type.Name}";
        context.Check($"{label} exists at {type.Scene:X6} as GooBelt_NicoleCommentary{type.Name}Scene and belongs to its quest",
            scene?.EditorID == $"GooBelt_NicoleCommentary{type.Name}Scene" && scene.Quest.FormKeyNullable == new FormKey(GooBelt, type.Quest));
        if (scene is null)
        {
            return;
        }

        context.Check($"{label} begins on quest start, stops the quest on end and shows all text",
            scene.Flags == (Scene.Flag.BeginOnQuestStart | Scene.Flag.StopQuestOnEnd | Scene.Flag.ShowAllText) && scene.VirtualMachineAdapter is null);
        context.Check($"{label} has one phase", scene.Phases.Count == 1);
        var actor = scene.Actors.SingleOrDefault();
        context.Check($"{label} has one actor, ID 0, ending on death or combat and pausing on dialogue",
            actor is { ID: 0 } && actor.BehaviorFlags == (SceneActor.BehaviorFlag.DeathEnd | SceneActor.BehaviorFlag.CombatEnd | SceneActor.BehaviorFlag.DialoguePause));
        var action = scene.Actions.SingleOrDefault();
        context.Check($"{label} has exactly one Dialog action for actor 0 in phase 0 to 0 on its topic",
            action is { Type: SceneAction.TypeEnum.Dialog, ActorID: 0, StartPhase: 0, EndPhase: 0 }
            && action.Topic.FormKeyNullable == new FormKey(GooBelt, type.Topic));
    }

    private static void VerifyTopic(VerificationContext context, Expected type, FormKey nicole)
    {
        var topic = context.Mod.DialogTopics.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, type.Topic));
        var label = $"commentary topic {type.Name}";
        context.Check($"{label} exists at {type.Topic:X6} as GooBelt_NicoleCommentary{type.Name}Topic on its quest, a Scene topic with subtype SCEN",
            topic?.EditorID == $"GooBelt_NicoleCommentary{type.Name}Topic" && topic.Quest.FormKey == new FormKey(GooBelt, type.Quest)
            && topic.Category == DialogTopic.CategoryEnum.Scene && topic.Subtype == DialogTopic.SubtypeEnum.Scene
            && topic.SubtypeName.Type == "SCEN" && topic.Branch.IsNull);
        if (topic is null)
        {
            return;
        }

        context.Check($"{label} holds exactly its {type.Lines.Length} INFOs, in order",
            topic.Responses.Select(info => info.FormKey).SequenceEqual(type.Lines.Select(line => new FormKey(GooBelt, line.Info))));
        for (var index = 0; index < Math.Min(type.Lines.Length, topic.Responses.Count); index++)
        {
            var line = type.Lines[index];
            var info = topic.Responses[index];
            var expectedFlags = (index == 0 && line.Kind == Kind.InLocation ? 0 : DialogResponses.Flag.Random)
                | (index == type.Lines.Length - 1 ? DialogResponses.Flag.RandomEnd : 0);
            context.Check($"{label} INFO {line.Info:X6} says \"{line.Text}\" in one response",
                info.Responses.Count == 1 && info.Responses[0].ResponseNumber == 1 && info.Responses[0].Text.String == line.Text);
            context.Check($"{label} INFO {line.Info:X6} has the flags {expectedFlags} (Yngol first with none)", info.Flags?.Flags == expectedFlags);
            context.Check($"{label} INFO {line.Info:X6} is Nicole, ungagged and in its location, and nothing else", HasConditions(info, nicole, line));
            context.Check($"{label} INFO {line.Info:X6} line is at most {MaxLineLength} characters", line.Text.Length <= MaxLineLength);
        }
    }

    // GetIsID Nicole == 1, WornHasKeyword zad_DeviousGag == 0 (both on the subject), then the location condition when there is one.
    private static bool HasConditions(IDialogResponsesGetter info, FormKey nicole, Line line)
    {
        var conditions = info.Conditions;
        var expectedCount = line.Kind == Kind.None ? 2 : 3;
        if (conditions.Count != expectedCount || !conditions.All(IsAndJoined) || !IsGetIsId(conditions[0], nicole))
        {
            return false;
        }

        var gag = conditions[1];
        var gagOk = gag is { CompareOperator: CompareOperator.EqualTo, Data: IWornHasKeywordConditionDataGetter worn }
            && gag is IConditionFloatGetter { ComparisonValue: 0 }
            && worn.RunOnType == Condition.RunOnType.Subject && worn.Keyword.Link.FormKey == new FormKey(DeviousAssets, 0x7EB8);
        if (!gagOk)
        {
            return false;
        }

        if (line.Kind == Kind.None)
        {
            return true;
        }

        var location = conditions[2];
        var target = new FormKey(Skyrim, line.Record);
        var locationOk = location is { CompareOperator: CompareOperator.EqualTo } && location is IConditionFloatGetter { ComparisonValue: 1 };
        return line.Kind switch
        {
            Kind.InLocation => locationOk && location.Data is IGetInCurrentLocConditionDataGetter inLocation
                && inLocation.RunOnType == Condition.RunOnType.Subject && inLocation.Location.Link.FormKey == target,
            _ => locationOk && location.Data is ILocationHasKeywordConditionDataGetter hasKeyword
                && hasKeyword.RunOnType == Condition.RunOnType.Subject && hasKeyword.Keyword.Link.FormKey == target,
        };
    }

    // The OR flag joins a condition to the next one with OR instead of AND, which would change what the INFO matches.
    private static bool IsAndJoined(IConditionGetter condition) => (condition.Flags & Condition.Flag.OR) == 0;

    private static bool IsGetIsId(IConditionGetter condition, FormKey nicole) =>
        IsAndJoined(condition) && condition is { CompareOperator: CompareOperator.EqualTo } && condition is IConditionFloatGetter { ComparisonValue: 1 }
        && condition.Data is IGetIsIDConditionDataGetter id && id.Object.Link.FormKey == nicole;

    private static void VerifyNode(VerificationContext context)
    {
        var nodes = context.Mod.StoryManagerQuestNodes.ToList();
        context.Check("the only Story Manager node of any kind in the plugin is the WIFollowerCommentNode override",
            nodes.Count == 1 && context.Mod.StoryManagerBranchNodes.Count == 0 && context.Mod.StoryManagerEventNodes.Count == 0);
        var node = nodes.SingleOrDefault();
        context.Check("the node override is Skyrim 04C729 with parent 01379A, previous sibling 047AE9 and Dawnguard's header (Version2 5)",
            node?.FormKey == new FormKey(Skyrim, 0x4C729) && node.EditorID == "WIFollowerCommentNode"
            && node.Parent.FormKeyNullable == new FormKey(Skyrim, 0x1379A) && node.PreviousSibling.FormKeyNullable == new FormKey(Skyrim, 0x47AE9)
            && node.Version2 == 5);
        context.Check("the node override has no flags and no conditions, like Dawnguard's", node is { Flags: 0, QuestFlags: 0 } && node.Conditions.Count == 0);
        FormKey[] quests =
        [
            new(GooBelt, 0x98E), new(GooBelt, 0x98F), new(GooBelt, 0x990),
            new(Dawnguard, 0x15AA5), new(Dawnguard, 0x15AA4), new(Dawnguard, 0x15AA3),
            new(Skyrim, 0x4C49D), new(Skyrim, 0x4C6EB), new(Skyrim, 0x4C727),
        ];
        context.Check("the node lists our three quests, then Dawnguard's 015AA5, 015AA4, 015AA3, then Skyrim's 04C49D, 04C6EB, 04C727",
            node is not null && node.Quests.Select(entry => entry.Quest.FormKeyNullable ?? default).SequenceEqual(quests));
    }
}
