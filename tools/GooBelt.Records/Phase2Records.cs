using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Cache;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

internal static class Phase2Records
{
    private const string GuardScript = "TIF_GooBelt_GuardComment";
    private const string WylandriahScript = "TIF_GooBelt_Wylandriah";
    private const string NicoleScript = "TIF_GooBelt_Nicole";
    private const string NicoleBeltScript = "TIF_GooBelt_NicoleBelt";

    private static uint _nextFormId = 0x00080E;

    private static FormKey NextKey() => new(GameForms.GooBelt, _nextFormId++);

    private static T AssignKey<T>(T record) where T : IMajorRecordInternal
    {
        record.FormKey = NextKey();
        return record;
    }

    public static void Build(SkyrimMod mod, Armor gooResistant, Key soulKey)
    {
        var visibleDd = AssignKey(new GlobalInt(mod) { EditorID = "GooBelt_VisibleDD", Data = 0 });
        mod.Globals.Add(visibleDd);

        var beltRecipeUnlocked = AssignKey(new GlobalInt(mod) { EditorID = "GooBelt_BeltRecipeUnlocked", Data = 0 });
        mod.Globals.Add(beltRecipeUnlocked);

        var journal = BuildJournal(mod);
        var nicole = BuildNicole(mod);
        var guardian = new QuestRefs();
        var main = BuildMainQuest(mod, gooResistant, soulKey, beltRecipeUnlocked, guardian);
        var monitor = BuildGuardMonitor(mod, visibleDd, guardian);
        BuildStaticShack(mod, journal, nicole, main);

        BuildWylandriahDialogue(mod, main);
        BuildNicoleDialogue(mod, main, nicole);
        BuildNicoleReturnDialogue(mod, main, nicole);
        BuildNicoleLoreDialogue(mod, main, nicole);

        var view = AssignKey(mod.DialogViews.AddNew());
        view.EditorID = "GooBelt_GooProtectionView";
        view.Quest = new FormLink<IQuestGetter>(main.FormKey);
        view.ENAM = new MemorySlice<byte>(new byte[] { 0, 0, 0, 0 });
        view.DNAM = new MemorySlice<byte>(new byte[] { 0 });
        view.Branches.Add(new FormLink<IDialogBranchGetter>(mod.DialogBranches.Single(branch => branch.EditorID == "GooBelt_WylandriahBranch").FormKey));
        view.Branches.Add(new FormLink<IDialogBranchGetter>(mod.DialogBranches.Single(branch => branch.EditorID == "GooBelt_NicoleBranch").FormKey));
        view.Branches.Add(new FormLink<IDialogBranchGetter>(mod.DialogBranches.Single(branch => branch.EditorID == "GooBelt_NicoleBeltBranch").FormKey));
        view.Branches.Add(new FormLink<IDialogBranchGetter>(mod.DialogBranches.Single(branch => branch.EditorID == "GooBelt_NicoleLoreBranch").FormKey));

        BuildGuardQuestionDialogue(mod, monitor, main, visibleDd);

        foreach (var inventory in mod.Armors.Where(a => a.EditorID?.EndsWith("_Inventory", StringComparison.Ordinal) == true))
        {
            var script = inventory.VirtualMachineAdapter?.Scripts.SingleOrDefault(s => s.Name == "GooBelt_EquipScript");
            if (script is null)
            {
                continue;
            }

            script.Properties.Add(ObjectProperty("GooProtectionQuest", main.FormKey));
        }

        var beltRecipe = mod.ConstructibleObjects.SingleOrDefault(co => co.EditorID == "GooBelt_Recipe_Belt");
        if (beltRecipe is not null)
        {
            var data = new GetGlobalValueConditionData();
            data.Global = new FormLinkOrIndex<IGlobalGetter>(data, beltRecipeUnlocked.FormKey);
            beltRecipe.Conditions.Add(new ConditionFloat
            {
                Data = data,
                CompareOperator = CompareOperator.EqualTo,
                ComparisonValue = 1,
            });
        }
    }

    private sealed class QuestRefs
    {
        public Quest? Monitor { get; set; }
        public Quest? Main { get; set; }
    }

    private static Book BuildJournal(SkyrimMod mod)
    {
        var book = AssignKey(mod.Books.AddNew());
        book.EditorID = "GooBelt_Journal";
        book.Name = "Nicole's Journal";
        book.BookText = JournalText;
        book.Type = Book.BookType.BookOrTome;
        book.Model = new Model { File = GameForms.JournalModel };
        book.InventoryArt = new FormLinkNullable<IStaticGetter>(GameForms.JournalInventoryArt);
        book.Value = 5;
        book.Weight = 1f;
        book.ObjectBounds = new ObjectBounds();
        return book;
    }

    private static Npc BuildNicole(SkyrimMod mod)
    {
        var npc = AssignKey(mod.Npcs.AddNew());
        npc.EditorID = "GooBelt_Nicole";
        npc.Name = "Nicole";
        npc.ShortName = "Nicole";
        npc.Configuration = new NpcConfiguration
        {
            Flags = NpcConfiguration.Flag.Female
                | NpcConfiguration.Flag.Essential
                | NpcConfiguration.Flag.Unique
                | NpcConfiguration.Flag.UseTemplate,
            TemplateFlags = NpcConfiguration.TemplateFlag.Traits,
        };
        npc.Template = new FormLinkNullable<INpcGetter>(GameForms.NicoleTemplate);
        npc.Class = new FormLink<IClassGetter>(GameForms.NicoleClass);
        npc.Race = new FormLink<IRaceGetter>(GameForms.NicoleRace);
        npc.Voice = new FormLinkNullable<IVoiceTypeGetter>(GameForms.NicoleVoice);
        npc.DefaultOutfit = new FormLinkNullable<IOutfitGetter>(GameForms.MageRobesOutfit);
        npc.Height = 1.0f;
        npc.Weight = 1.0f;
        npc.ObjectBounds = new ObjectBounds();
        npc.AIData = new AIData
        {
            Aggression = Aggression.Unaggressive,
            Confidence = Confidence.Brave,
            Assistance = Assistance.HelpsFriendsAndAllies,
            Mood = Mood.Neutral,
        };
        return npc;
    }

    private static void BuildStaticShack(SkyrimMod mod, Book journal, Npc nicole, Quest main)
    {
        var sourcePath = Path.GetFullPath(GameForms.SkyrimSource);
        if (!File.Exists(sourcePath))
        {
            throw new FileNotFoundException(
                $"Skyrim.esm not found for static shack placement: {sourcePath}. " +
                "Set GOOBELT_SKYRIM_SOURCE to the game's Data/Skyrim.esm.");
        }

        var skyrim = SkyrimMod.CreateFromBinary(sourcePath, SkyrimRelease.SkyrimSE);
        var cellKey = GameForms.ShackCell;
        var cell = skyrim.ToImmutableLinkCache()
            .ResolveContext<ICell, ICellGetter>(cellKey)
            .GetOrAddAsOverride(mod);

        PlacedObject PlaceObject(FormKey baseKey, string editorId, float x, float y, float z, float angleZ = 0, bool persistent = false)
        {
            var placed = new PlacedObject(mod)
            {
                EditorID = editorId,
                Base = new FormLinkNullable<IPlaceableObjectGetter>(baseKey),
                Placement = new Placement
                {
                    Position = new P3Float(x, y, z),
                    Rotation = new P3Float(0, 0, angleZ),
                },
            };
            ((IMajorRecordInternal)placed).FormKey = NextKey();
            (persistent ? cell.Persistent : cell.Temporary).Add(placed);
            return placed;
        }

        // Copy Anise's Cabin's modular exterior shell: walls, roof, frames, and
        // the wall/door piece. The basement interior is in AnisesCabin01 and is
        // deliberately not copied.
        var anise = skyrim.EnumerateMajorRecords<ICellGetter>()
            .Single(source => source.EditorID == "AnisesCabinExterior01");
        var shellRefs = anise.Temporary
            .OfType<IPlacedObjectGetter>()
            .Select(reference => new
            {
                Reference = reference,
                Base = skyrim.EnumerateMajorRecords()
                    .FirstOrDefault(record => record.FormKey == reference.Base.FormKeyNullable),
            })
            .Where(pair => pair.Base?.EditorID?.StartsWith("Shack", StringComparison.Ordinal) == true)
            .ToList();
        var sourceOrigin = new P3Float(
            shellRefs.Average(pair => pair.Reference.Placement.Position.X),
            shellRefs.Average(pair => pair.Reference.Placement.Position.Y),
            shellRefs.Average(pair => pair.Reference.Placement.Position.Z));
        const float targetX = 153600;
        const float targetY = 43008;
        const float targetZ = -13900;
        var shellIndex = 0;
        foreach (var pair in shellRefs)
        {
            var sourcePlacement = pair.Reference.Placement;
            var placed = new PlacedObject(mod)
            {
                EditorID = $"GooBelt_ShackPart_{shellIndex:00}_{pair.Base!.EditorID}",
                Base = new FormLinkNullable<IPlaceableObjectGetter>(pair.Base.FormKey),
                Placement = new Placement
                {
                    Position = new P3Float(
                        targetX + sourcePlacement.Position.X - sourceOrigin.X,
                        targetY + sourcePlacement.Position.Y - sourceOrigin.Y,
                        targetZ + sourcePlacement.Position.Z - sourceOrigin.Z),
                    Rotation = new P3Float(
                        sourcePlacement.Rotation.X,
                        sourcePlacement.Rotation.Y,
                        sourcePlacement.Rotation.Z),
                },
            };
            ((IMajorRecordInternal)placed).FormKey = NextKey();
            cell.Temporary.Add(placed);
            shellIndex++;
        }

        var forge = PlaceObject(GameForms.ForgeFurniture, "GooBelt_Forge", 153750, 43100, -13900, 90);
        var smelter = PlaceObject(GameForms.SmelterFurniture, "GooBelt_Smelter", 153450, 43100, -13900, 90);
        var enchanter = PlaceObject(GameForms.EnchantingFurniture, "GooBelt_EnchantingTable", 153750, 42800, -13900, 180);
        var desk = PlaceObject(GameForms.DeskStatic, "GooBelt_Desk", 153500, 42800, -13900, 180);
        var journalRef = PlaceObject(journal.FormKey, "GooBelt_JournalRef", 153500, 42800, -13825, 180, persistent: true);
        // OnRead is an ObjectReference event; put the script on the placed book
        // reference rather than the Book base to avoid a base-type bind failure.
        journalRef.VirtualMachineAdapter = AdapterFor("GooBelt_JournalScript");
        var journalScript = journalRef.VirtualMachineAdapter.Scripts.Single(script => script.Name == "GooBelt_JournalScript");
        journalScript.Properties.Add(ObjectProperty("GooProtection", main.FormKey));

        var nicoleRef = new PlacedNpc(mod)
        {
            EditorID = "GooBelt_NicoleRef",
            Base = new FormLinkNullable<INpcGetter>(nicole.FormKey),
            Placement = new Placement
            {
                Position = new P3Float(153650, 43100, -13900),
                Rotation = new P3Float(0, 0, 180),
            },
            MajorRecordFlagsRaw = 0x800, // InitiallyDisabled; enabled at stage 40.
        };
        ((IMajorRecordInternal)nicoleRef).FormKey = NextKey();
        cell.Persistent.Add(nicoleRef);

        var nicoleAlias = main.Aliases.Single(alias => alias.ID == 2);
        nicoleAlias.ForcedReference = new FormLinkNullable<IPlacedGetter>(nicoleRef.FormKey);
        var journalAlias = main.Aliases.Single(alias => alias.ID == 3);
        journalAlias.ForcedReference = new FormLinkNullable<IPlacedGetter>(journalRef.FormKey);
        var markerAlias = main.Aliases.Single(alias => alias.ID == 4);
        // The stage-20 marker points at the journal, not a separate XMarker.
        markerAlias.ForcedReference = new FormLinkNullable<IPlacedGetter>(journalRef.FormKey);

        var controller = main.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_QuestController");
        if (controller is not null)
        {
            controller.Properties.Add(ObjectProperty("NicoleRef", nicoleRef.FormKey));
        }

        _ = forge;
        _ = smelter;
        _ = enchanter;
        _ = desk;
    }

    private static Quest BuildGuardMonitor(SkyrimMod mod, GlobalInt visibleDd, QuestRefs refs)
    {
        var quest = AssignKey(mod.Quests.AddNew());
        quest.EditorID = "GooBelt_GuardMonitor";
        quest.QuestFormVersion = 0;
        quest.Flags = Quest.Flag.StartGameEnabled | Quest.Flag.RunOnce;
        quest.Type = Quest.TypeEnum.None;
        quest.Priority = 0;
        var script = new ScriptEntry { Name = "GooBelt_GuardMonitorScript", Flags = ScriptEntry.Flag.Local };
        script.Properties.Add(ObjectProperty("VisibleDD", visibleDd.FormKey));
        script.Properties.Add(ObjectProperty("GooProtection", refs.Main?.FormKey ?? default));
        script.Properties.Add(ObjectProperty("libs", GameForms.DdLibsQuest));
        var adapter = new QuestAdapter { Version = 5, ObjectFormat = 2 };
        adapter.Scripts.Add(script);
        quest.VirtualMachineAdapter = adapter;
        refs.Monitor = quest;
        return quest;
    }

    private static Quest BuildMainQuest(
        SkyrimMod mod,
        Armor gooResistant,
        Key soulKey,
        GlobalInt beltRecipeUnlocked,
        QuestRefs guardian)
    {
        var quest = AssignKey(mod.Quests.AddNew());
        quest.EditorID = "GooProtection";
        quest.QuestFormVersion = 0;
        quest.Name = "Goo Protection";
        quest.Description = "A reclusive researcher near Yngol Barrow may know how to survive the goo. Craft her belt and wear it to earn her help.";
        quest.Type = Quest.TypeEnum.SideQuest;
        quest.Priority = 50;
        quest.NextAliasID = 5;

        var script = new ScriptEntry { Name = "GooBelt_QuestController", Flags = ScriptEntry.Flag.Local };
        script.Properties.Add(ObjectProperty("BeltRecipeUnlocked", beltRecipeUnlocked.FormKey));
        script.Properties.Add(ObjectProperty("SoulKey", soulKey.FormKey));
        script.Properties.Add(ObjectProperty("BlackSoulGem", GameForms.BlackSoulGem));
        script.Properties.Add(ObjectProperty("Gold", GameForms.Gold));
        script.Properties.Add(ObjectProperty("GooBeltInventory", gooResistant.FormKey));
        var lesserWarding = mod.Armors.Single(armor => armor.EditorID == "GooBelt_LesserWarding_Inventory");
        var greaterWarding = mod.Armors.Single(armor => armor.EditorID == "GooBelt_GreaterWarding_Inventory");
        script.Properties.Add(ObjectProperty("GooBeltLesserWarding", lesserWarding.FormKey));
        script.Properties.Add(ObjectProperty("GooBeltGreaterWarding", greaterWarding.FormKey));
        var adapter = new QuestAdapter { Version = 5, ObjectFormat = 2 };
        adapter.Scripts.Add(script);
        quest.VirtualMachineAdapter = adapter;

        quest.Stages.Add(Stage(10, "Wylandriah may know more about the goo."));
        quest.Stages.Add(Stage(20, "Find Nicole's shack in the wilderness near Yngol Barrow."));
        quest.Stages.Add(Stage(30, "Craft and wear the Goo Resistant Chastity Belt."));
        quest.Stages.Add(Stage(40, "Return to Nicole's shack tomorrow. She may have come back."));
        quest.Stages.Add(Stage(50, "Nicole has returned to the shack."));
        quest.Stages.Add(Stage(60, "Nicole has offered to sell you a Soul Key."));
        quest.Stages.Add(Stage(100, "", complete: true));

        quest.Objectives.Add(Objective(10, "Talk to Wylandriah in Riften", 1));
        quest.Objectives.Add(Objective(20, "Find Nicole's shack in the wilderness near Yngol Barrow", 4));
        quest.Objectives.Add(Objective(30, "Craft and wear the Goo Resistant Chastity Belt"));
        quest.Objectives.Add(Objective(40, "Return to Nicole's shack tomorrow"));
        quest.Objectives.Add(Objective(50, "Talk to Nicole", 2));
        quest.Objectives.Add(Objective(60, "Ask Nicole for a Soul Key", 2));

        quest.Aliases.Add(new QuestAlias
        {
            ID = 0,
            Name = "Player",
            Type = QuestAlias.TypeEnum.Reference,
            Flags = QuestAlias.Flag.Optional,
            UniqueActor = new FormLinkNullable<INpcGetter>(GameForms.Player),
        });
        quest.Aliases.Add(new QuestAlias
        {
            ID = 1,
            Name = "Wylandriah",
            Type = QuestAlias.TypeEnum.Reference,
            // FreeformRiften14 reserves Wylandriah's reference; without
            // AllowReserved this required alias cannot fill and the quest
            // immediately stops at stage 0.
            Flags = QuestAlias.Flag.AllowDisabled | QuestAlias.Flag.AllowReserved,
            ForcedReference = new FormLinkNullable<IPlacedGetter>(GameForms.WylandriahRef),
        });
        quest.Aliases.Add(new QuestAlias
        {
            ID = 2,
            Name = "Nicole",
            Type = QuestAlias.TypeEnum.Reference,
            Flags = QuestAlias.Flag.AllowDisabled | QuestAlias.Flag.Optional,
        });
        quest.Aliases.Add(new QuestAlias
        {
            ID = 3,
            Name = "Journal",
            Type = QuestAlias.TypeEnum.Reference,
            Flags = QuestAlias.Flag.Optional,
        });
        quest.Aliases.Add(new QuestAlias
        {
            ID = 4,
            Name = "ShackObjective",
            Type = QuestAlias.TypeEnum.Reference,
            Flags = QuestAlias.Flag.Optional | QuestAlias.Flag.AllowReuseInQuest,
        });

        guardian.Main = quest;
        return quest;
    }

    private static QuestStage Stage(ushort index, string text, bool complete = false)
    {
        var stage = new QuestStage { Index = index };
        if (!string.IsNullOrEmpty(text) || complete)
        {
            stage.LogEntries.Add(new QuestLogEntry
            {
                Entry = text,
                Flags = complete ? QuestLogEntry.Flag.CompleteQuest : null,
            });
        }

        return stage;
    }

    private static QuestObjective Objective(ushort index, string text, int? targetAlias = null)
    {
        var objective = new QuestObjective { Index = index, DisplayText = text };
        if (targetAlias is not null)
        {
            objective.Targets.Add(new QuestObjectiveTarget { AliasID = targetAlias.Value });
        }

        return objective;
    }

    private static void BuildGuardQuestionDialogue(SkyrimMod mod, Quest monitor, Quest main, GlobalInt visibleDd)
    {
        var branch = AssignKey(mod.DialogBranches.AddNew());
        branch.EditorID = "GooBelt_GuardQuestionBranch";
        branch.Quest = new FormLink<IQuestGetter>(monitor.FormKey);
        branch.Category = DialogBranch.CategoryType.Player;
        branch.Flags = DialogBranch.Flag.TopLevel;

        var topic = AssignKey(mod.DialogTopics.AddNew());
        topic.EditorID = "GooBelt_GuardQuestionTopic";
        topic.Version2 = 3;
        topic.Name = "I hate the goo in those Nordic ruins.";
        topic.Quest = new FormLinkNullable<IQuestGetter>(monitor.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);
        branch.StartingTopic = new FormLinkNullable<IDialogTopicGetter>(topic.FormKey);

        var info = NewInfo(mod, topic);
        info.Conditions.Add(FactionCondition(GameForms.GuardDialogueFaction));
        info.Conditions.Add(GlobalCondition(visibleDd.FormKey, CompareOperator.EqualTo, 1));
        info.Conditions.Add(StageCondition(main.FormKey, CompareOperator.LessThan, 10));
        info.Conditions.Add(SimpleCondition(new IsInCombatConditionData(), CompareOperator.EqualTo, 0));
        info.Flags = new DialogResponseFlags { Flags = 0 };
        info.Responses.Add(new DialogResponse
        {
            ResponseNumber = 1,
            Text = "Then you want Wylandriah, the court wizard in Riften. She does all sorts of odd research. If anyone knows what that goo is, it's her.",
        });
        AttachFragment(info, GuardScript);
        topic.Responses.Add(info);

        var view = AssignKey(mod.DialogViews.AddNew());
        view.EditorID = "GooBelt_GuardMonitorView";
        view.Quest = new FormLink<IQuestGetter>(monitor.FormKey);
        view.ENAM = new MemorySlice<byte>(new byte[] { 0, 0, 0, 0 });
        view.DNAM = new MemorySlice<byte>(new byte[] { 0 });
        view.Branches.Add(new FormLink<IDialogBranchGetter>(branch.FormKey));
    }

    private static void BuildWylandriahDialogue(SkyrimMod mod, Quest main)
    {
        var topic = AssignKey(mod.DialogTopics.AddNew());
        topic.EditorID = "GooBelt_WylandriahTopic";
        topic.Version2 = 3;
        topic.Name = "I need help with this goo.";
        topic.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(AddBranch(mod, main, topic, "GooBelt_WylandriahBranch"));

        var info = NewInfo(mod, topic);
        info.Conditions.Add(StageCondition(main.FormKey, CompareOperator.EqualTo, 10));
        info.Conditions.Add(SubjectIsCondition(GameForms.Wylandriah));
        info.Flags = new DialogResponseFlags { Flags = 0 };
        info.Responses.Add(new DialogResponse
        {
            ResponseNumber = 1,
            Text = "Goo? Then you want Nicole. She has a shack in the wilderness northwest of Yngol Barrow. Mind the draugr, and the cold.",
        });
        AttachFragment(info, WylandriahScript);
        topic.Responses.Add(info);
    }

    private static void BuildNicoleDialogue(SkyrimMod mod, Quest main, Npc nicole)
    {
        var topic = AssignKey(mod.DialogTopics.AddNew());
        topic.EditorID = "GooBelt_NicoleKeyTopic";
        topic.Version2 = 3;
        topic.Name = "I need a Soul Key.";
        topic.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(AddBranch(mod, main, topic, "GooBelt_NicoleBranch"));

        var info = NewInfo(mod, topic);
        info.Conditions.Add(StageCondition(main.FormKey, CompareOperator.GreaterThanOrEqualTo, 60));
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Flags = new DialogResponseFlags { Flags = 0 };
        info.Responses.Add(new DialogResponse
        {
            ResponseNumber = 1,
            Text = "One Black Soul Gem and five hundred septims. The gem matters more than the coin.",
        });
        AttachFragment(info, NicoleScript);
        topic.Responses.Add(info);
    }

    private static void BuildNicoleReturnDialogue(SkyrimMod mod, Quest main, Npc nicole)
    {
        var topic = AssignKey(mod.DialogTopics.AddNew());
        topic.EditorID = "GooBelt_NicoleBeltTopic";
        topic.Version2 = 3;
        topic.Name = "I put on the belt.";
        topic.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        topic.Category = DialogTopic.CategoryEnum.Topic;
        topic.Subtype = DialogTopic.SubtypeEnum.Custom;
        topic.SubtypeName = "CUST";
        topic.Branch = new FormLinkNullable<IDialogBranchGetter>(AddBranch(mod, main, topic, "GooBelt_NicoleBeltBranch"));

        var info = NewInfo(mod, topic);
        info.Conditions.Add(StageCondition(main.FormKey, CompareOperator.EqualTo, 50));
        info.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        info.Flags = new DialogResponseFlags { Flags = 0 };
        info.Responses.Add(new DialogResponse
        {
            ResponseNumber = 1,
            Text = "You put it on? Gods, I left that in my journal, not on the workbench with a note saying 'please wear me'. You went through my notes, didn't you? I should be furious. I am furious. But that belt was made to keep something far worse out of you. Fine. I can sell you a Soul Key, for a price.",
        });
        AttachFragment(info, NicoleBeltScript);
        topic.Responses.Add(info);
    }

    private static void BuildNicoleLoreDialogue(SkyrimMod mod, Quest main, Npc nicole)
    {
        var branch = AssignKey(mod.DialogBranches.AddNew());
        branch.EditorID = "GooBelt_NicoleLoreBranch";
        branch.Quest = new FormLink<IQuestGetter>(main.FormKey);
        branch.Category = DialogBranch.CategoryType.Player;
        branch.Flags = DialogBranch.Flag.TopLevel;

        var why = AssignKey(mod.DialogTopics.AddNew());
        why.EditorID = "GooBelt_NicoleWhyTopic";
        why.Version2 = 3;
        why.Name = "Why did you make the belt?";
        why.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        why.Category = DialogTopic.CategoryEnum.Topic;
        why.Subtype = DialogTopic.SubtypeEnum.Custom;
        why.SubtypeName = "CUST";
        why.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var whyInfo = NewInfo(mod, why);
        whyInfo.Conditions.Add(StageCondition(main.FormKey, CompareOperator.GreaterThanOrEqualTo, 50));
        whyInfo.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        whyInfo.Responses.Add(new DialogResponse
        {
            ResponseNumber = 1,
            Text = "Because the goo at Yngol Barrow does not behave like anything else I have studied. It creeps with intent, remembers pressure, and hates clean steel. My colleague died because we mistook it for ordinary corrosion. The belt was the first containment design that held.",
        });
        why.Responses.Add(whyInfo);

        var barrow = AssignKey(mod.DialogTopics.AddNew());
        barrow.EditorID = "GooBelt_NicoleBarrowTopic";
        barrow.Version2 = 3;
        barrow.Name = "What happened at Yngol Barrow?";
        barrow.Quest = new FormLinkNullable<IQuestGetter>(main.FormKey);
        barrow.Category = DialogTopic.CategoryEnum.Topic;
        barrow.Subtype = DialogTopic.SubtypeEnum.Custom;
        barrow.SubtypeName = "CUST";
        barrow.Branch = new FormLinkNullable<IDialogBranchGetter>(branch.FormKey);

        var barrowInfo = NewInfo(mod, barrow);
        barrowInfo.Conditions.Add(StageCondition(main.FormKey, CompareOperator.GreaterThanOrEqualTo, 50));
        barrowInfo.Conditions.Add(SubjectIsCondition(nicole.FormKey));
        barrowInfo.Responses.Add(new DialogResponse
        {
            ResponseNumber = 1,
            Text = "A College expedition, years ago. We opened a sealed chamber beneath the barrow and something in the goo woke up. I have been trying to understand it ever since. The shack is my workshop, not a home.",
        });
        barrow.Responses.Add(barrowInfo);

        branch.StartingTopic = new FormLinkNullable<IDialogTopicGetter>(why.FormKey);
    }

    private static FormKey AddBranch(SkyrimMod mod, Quest quest, DialogTopic topic, string editorId)
    {
        var branch = AssignKey(mod.DialogBranches.AddNew());
        branch.EditorID = editorId;
        branch.Quest = new FormLink<IQuestGetter>(quest.FormKey);
        branch.StartingTopic = new FormLinkNullable<IDialogTopicGetter>(topic.FormKey);
        branch.Category = DialogBranch.CategoryType.Player;
        branch.Flags = DialogBranch.Flag.TopLevel;
        return branch.FormKey;
    }

    private static DialogResponses NewInfo(SkyrimMod mod, DialogTopic topic)
    {
        var info = AssignKey(new DialogResponses(mod) { Version2 = 6 });
        return info;
    }

    private static void AttachFragment(DialogResponses info, string scriptName)
    {
        var adapter = new DialogResponsesAdapter { Version = 5, ObjectFormat = 2 };
        adapter.Scripts.Add(new ScriptEntry { Name = scriptName, Flags = ScriptEntry.Flag.Local });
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

    private static VirtualMachineAdapter AdapterFor(string scriptName, bool local = true)
    {
        var adapter = new VirtualMachineAdapter { Version = 5, ObjectFormat = 2 };
        adapter.Scripts.Add(new ScriptEntry
        {
            Name = scriptName,
            Flags = local ? ScriptEntry.Flag.Local : 0,
        });
        return adapter;
    }

    private static ScriptObjectProperty ObjectProperty(string name, FormKey key) => new()
    {
        Name = name,
        Object = new FormLink<ISkyrimMajorRecordGetter>(key),
    };

    private const string JournalText =
        "Nicole's field journal. The goo in these ruins does not behave like any corrosion I know. " +
        "It creeps, it remembers pressure, and it hates clean steel. My first alloy cracked in the cold. " +
        "The second held, but only until the draugr woke. Then I tried working the goo into the steel while " +
        "the metal was still warm. It softened just enough to seal against skin, and the goo could not find " +
        "a way under it. A belt is the obvious shape. Ugly, practical, and far too personal. " +
        "I need more concentrated goo and a black soul gem to stabilise the key. If I am not here, I am out " +
        "gathering. Give me a day before you come looking. Do not touch the forge.\n\n-Nicole";
}
