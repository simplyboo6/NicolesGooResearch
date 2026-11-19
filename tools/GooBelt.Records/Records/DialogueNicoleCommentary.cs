using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's location comments (docs/spec/quests/the-pure-goo-suit.md "Location comments"). While she follows, vanilla's comment triggers
// send a Story Manager Script Event (one keyword per trigger type). Per type we add a quest that only starts for her, whose one-line scene
// plays one of her lines. Everything is built in code, copying vanilla's FollowerCommentary01 and WIFollowerChatter01Scene.
internal static partial class Dialogue
{
    // The Story Manager Script Event record type, and the "Ref1" event data member the alias is filled from (vanilla's value).
    private const string ScriptEvent = "SCPT";
    private const uint EventRef1 = 12626;

    // One line: its INFO, the condition on her location (none for the generic line), and the text.
    private sealed record CommentLine(FormKey Info, string EditorId, ConditionData? Location, string Text);

    // The three trigger types: the quest, scene and topic records, the keyword the event carries, the names and the lines in
    // topic order. The Yngol line comes first with no Random flag so it wins over the generic lines.
    private sealed record CommentType(
        FormKey Quest, FormKey Scene, FormKey Topic, FormKey Keyword, string Key, string Name, IReadOnlyList<CommentLine> Lines);

    private static void BuildNicoleCommentary(SkyrimMod mod, Npc nicole)
    {
        CommentType[] types =
        [
            new(FormIds.NicoleCommentaryEntrancesQuest, FormIds.NicoleCommentaryEntrancesScene, FormIds.NicoleCommentaryEntrancesTopic,
                GameForms.WICommentEntrances, "Entrances", "Nicole's Entrance Comments",
            [
                new(FormIds.NicoleCommentaryYngolEntranceInfo, "YngolEntrance", InCurrentLocation(GameForms.YngolBarrowLocation),
                    "Yngol Barrow. The goo traps are still in there, and so are the draugr. They always come back."),
                new(FormIds.NicoleCommentaryNordicRuinInfo, "NordicRuin", LocationHasKeyword(GameForms.LocSetNordicRuin),
                    "Another barrow. If these draugr are anything like Yngol's, they won't stay dead."),
                new(FormIds.NicoleCommentaryDwemer1Info, "Dwemer1", LocationHasKeyword(GameForms.LocSetDwarvenRuin),
                    "The Dwemer bound metal without any goo. I'd trade every note I own to know how."),
                new(FormIds.NicoleCommentaryDwemer2Info, "Dwemer2", LocationHasKeyword(GameForms.LocSetDwarvenRuin),
                    "Dwarven scrap smelts down into ingots. My smelter could use the work."),
                new(FormIds.NicoleCommentaryFalmer1Info, "Falmer1", LocationHasKeyword(GameForms.LocTypeFalmerHive),
                    "Falmer are blind, but their hearing is sharp. Tread lightly."),
                new(FormIds.NicoleCommentaryFalmer2Info, "Falmer2", LocationHasKeyword(GameForms.LocTypeFalmerHive),
                    "Where there are Falmer, there are chaurus. Mind their spit."),
                new(FormIds.NicoleCommentaryWarlockLairInfo, "WarlockLair", LocationHasKeyword(GameForms.LocTypeWarlockLair),
                    "Warlocks. If they've been filling black soul gems, I want them."),
                new(FormIds.NicoleCommentaryVampireLairInfo, "VampireLair", LocationHasKeyword(GameForms.LocTypeVampireLair),
                    "If one bites you, cure it within three days. I'm not studying vampirism too."),
            ]),
            new(FormIds.NicoleCommentarySetPieceQuest, FormIds.NicoleCommentarySetPieceScene, FormIds.NicoleCommentarySetPieceTopic,
                GameForms.WICommentSetPiece, "SetPiece", "Nicole's View Comments",
            [
                new(FormIds.NicoleCommentaryYngolViewInfo, "YngolView", InCurrentLocation(GameForms.YngolBarrowLocation),
                    "Every time I come back here, I tell myself it's for the research."),
                new(FormIds.NicoleCommentaryViewInfo, "View", null,
                    "Two years in a farmhouse with my notes. I'd forgotten Skyrim could look like this."),
            ]),
            new(FormIds.NicoleCommentaryDangerQuest, FormIds.NicoleCommentaryDangerScene, FormIds.NicoleCommentaryDangerTopic,
                GameForms.WICommentDanger, "Danger", "Nicole's Danger Comments",
            [
                new(FormIds.NicoleCommentaryYngolDangerInfo, "YngolDanger", InCurrentLocation(GameForms.YngolBarrowLocation),
                    "Mind the goo traps. I've seen what they do to someone without a suit."),
                new(FormIds.NicoleCommentaryDangerInfo, "Danger", null,
                    "Careful. The last time I ignored a feeling like this, someone else paid for it."),
            ]),
        ];

        foreach (var type in types)
        {
            BuildCommentQuest(mod, nicole, type);
            BuildCommentScene(mod, type);
            BuildCommentTopic(mod, nicole, type);
        }

        BuildFollowerCommentNode(mod, types);
    }

    private static ConditionData InCurrentLocation(FormKey location)
    {
        var data = new GetInCurrentLocConditionData();
        data.Location = new FormLinkOrIndex<ILocationGetter>(data, location);
        return data;
    }

    private static ConditionData LocationHasKeyword(FormKey keyword)
    {
        var data = new LocationHasKeywordConditionData();
        data.Keyword = new FormLinkOrIndex<IKeywordGetter>(data, keyword);
        return data;
    }

    // Not run-once and not start-game-enabled, so the Story Manager can start it again for every trigger. The alias fails to fill for
    // anyone but Nicole, so the quest does not start for other followers.
    private static void BuildCommentQuest(SkyrimMod mod, Npc nicole, CommentType type)
    {
        var quest = mod.Quests.AddNew().WithFormKey(type.Quest);
        quest.EditorID = $"GooBelt_NicoleCommentary{type.Key}";
        quest.QuestFormVersion = 0;
        quest.Name = type.Name;
        quest.Type = Quest.TypeEnum.None;
        quest.Flags = 0;
        quest.Priority = 0;
        quest.Filter = "GooBelt\\";
        quest.Event = new RecordType(ScriptEvent);

        var eventData = new GetEventDataConditionData
        {
            Function = GetEventDataConditionData.EventFunction.GetIsID,
            Member = GetEventDataConditionData.EventMember.Keyword,
        };
        eventData.Record = new FormLink<ISkyrimMajorRecordGetter>(type.Keyword);
        quest.EventConditions.Add(SimpleCondition(eventData, CompareOperator.EqualTo, 1));

        quest.NextAliasID = 1;
        var alias = new QuestAlias
        {
            ID = 0,
            Name = "Nicole",
            Type = QuestAlias.TypeEnum.Reference,
            Flags = QuestAlias.Flag.AllowReserved,
            FindMatchingRefFromEvent = new FindMatchingRefFromEvent
            {
                FromEvent = new RecordType(ScriptEvent),
                EventData = (GetEventDataConditionData.EventMember)EventRef1,
            },
        };
        alias.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        quest.Aliases.Add(alias);
    }

    // Copied from vanilla's WIFollowerChatter01Scene: one dialogue action on the quest's topic, ending the quest when the line is done.
    private static void BuildCommentScene(SkyrimMod mod, CommentType type)
    {
        var scene = mod.Scenes.AddNew().WithFormKey(type.Scene);
        scene.EditorID = $"GooBelt_NicoleCommentary{type.Key}Scene";
        scene.Version2 = 1;
        scene.Flags = Scene.Flag.BeginOnQuestStart | Scene.Flag.StopQuestOnEnd | Scene.Flag.ShowAllText;
        scene.Phases.Add(new ScenePhase { Name = string.Empty, EditorWidth = 200 });
        scene.Actors.Add(new SceneActor
        {
            ID = 0,
            Flags = 0,
            BehaviorFlags = SceneActor.BehaviorFlag.DeathEnd | SceneActor.BehaviorFlag.CombatEnd | SceneActor.BehaviorFlag.DialoguePause,
        });
        scene.Actions.Add(new SceneAction
        {
            Type = SceneAction.TypeEnum.Dialog,
            ActorID = 0,
            Index = 1,
            Flags = 0,
            StartPhase = 0,
            EndPhase = 0,
            Topic = new FormLinkNullable<IDialogTopicGetter>(type.Topic),
            HeadtrackActorID = -1,
            LoopingMax = 10,
            LoopingMin = 1,
            Emotion = Emotion.Neutral,
            EmotionValue = 0,
        });
        scene.Quest = new FormLinkNullable<IQuestGetter>(type.Quest);
        scene.LastActionIndex = 1;
        scene.VNAM = new byte[] { 3, 0, 0, 0, 3, 0, 0, 0, 3, 0, 0, 0, 3, 0, 0, 0 };
    }

    // Each INFO needs Nicole, no gag on her (she cannot speak through one) and, when it has one, its location. The Yngol line is first
    // with no flags; the others are one random group, closed by the last INFO (vanilla's convention).
    private static void BuildCommentTopic(SkyrimMod mod, Npc nicole, CommentType type)
    {
        var topic = mod.DialogTopics.AddNew().WithFormKey(type.Topic);
        topic.EditorID = $"GooBelt_NicoleCommentary{type.Key}Topic";
        topic.Version2 = 3;
        topic.Quest = new FormLinkNullable<IQuestGetter>(type.Quest);
        topic.Priority = 50;
        topic.Category = DialogTopic.CategoryEnum.Scene;
        topic.Subtype = DialogTopic.SubtypeEnum.Scene;
        topic.SubtypeName = "SCEN";

        for (var index = 0; index < type.Lines.Count; index++)
        {
            var line = type.Lines[index];
            var info = NewInfo(mod, topic, line.Info, $"GooBelt_NicoleCommentary{line.EditorId}Info");
            info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
            // On the subject (her own gag), not the player: the existing helper targets the player.
            var noGag = new WornHasKeywordConditionData();
            noGag.Keyword = new FormLinkOrIndex<IKeywordGetter>(noGag, GameForms.ZadDeviousGag);
            info.Conditions.Add(SimpleCondition(noGag, CompareOperator.EqualTo, 0));
            if (line.Location is not null)
            {
                info.Conditions.Add(SimpleCondition(line.Location, CompareOperator.EqualTo, 1));
            }

            var flags = default(DialogResponses.Flag);
            if (index > 0)
            {
                flags |= DialogResponses.Flag.Random;
            }

            if (index == type.Lines.Count - 1)
            {
                flags |= DialogResponses.Flag.RandomEnd;
            }

            info.Flags = new DialogResponseFlags { Flags = flags };
            AddResponses(info, line.Text);
            topic.Responses.Add(info);
        }
    }

    // Overrides vanilla's WIFollowerCommentNode (the header of Dawnguard's winning override, version 5) with our three quests first, then
    // Dawnguard's six in Dawnguard's order, as Serana's override puts hers first. The node does not share events, so whichever quest
    // starts first takes the event; ours fail to start for anyone but Nicole, so everyone else falls through unchanged.
    private static void BuildFollowerCommentNode(SkyrimMod mod, IEnumerable<CommentType> types)
    {
        var node = new StoryManagerQuestNode(GameForms.WIFollowerCommentNode, SkyrimRelease.SkyrimSE)
        {
            Version2 = 5,
            EditorID = "WIFollowerCommentNode",
            Parent = new FormLinkNullable<IAStoryManagerNodeGetter>(GameForms.WIFollowerCommentNodeParent),
            PreviousSibling = new FormLinkNullable<IAStoryManagerNodeGetter>(GameForms.WIFollowerCommentNodePreviousSibling),
            Flags = 0,
            QuestFlags = 0,
            MaxConcurrentQuests = 0,
        };
        FormKey[] quests =
        [
            .. types.Select(type => type.Quest),
            GameForms.Dlc1NpcCommentary03, GameForms.Dlc1NpcCommentary02, GameForms.Dlc1NpcCommentary01,
            GameForms.FollowerCommentary01, GameForms.FollowerCommentary02, GameForms.FollowerCommentary03,
        ];
        foreach (var quest in quests)
        {
            node.Quests.Add(new StoryManagerQuest { Quest = new FormLinkNullable<IQuestGetter>(quest) });
        }

        mod.StoryManagerQuestNodes.Add(node);
    }
}
