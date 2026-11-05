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
    private const string NicoleEatGooScript = "TIF_GooBelt_NicoleEatGoo";
    private const string NicoleGooDoneScript = "TIF_GooBelt_NicoleGooDone";
    private const string NicoleLaterScript = "TIF_GooBelt_NicoleLater";

    public static void Build(SkyrimMod mod, Armor gooResistant, Key soulKey)
    {
        var visibleDd = new GlobalInt(mod) { EditorID = "GooBelt_VisibleDD", Data = 0 };
        ((IMajorRecordInternal)visibleDd).FormKey = FormIds.VisibleDd;
        mod.Globals.Add(visibleDd);

        var beltRecipeUnlocked = new GlobalInt(mod) { EditorID = "GooBelt_BeltRecipeUnlocked", Data = 0 };
        ((IMajorRecordInternal)beltRecipeUnlocked).FormKey = FormIds.BeltRecipeUnlocked;
        mod.Globals.Add(beltRecipeUnlocked);

        var journal = BuildJournal(mod);
        var nicole = BuildNicole(mod);
        var guardian = new QuestRefs();
        var main = BuildMainQuest(mod, gooResistant, soulKey, beltRecipeUnlocked, guardian);
        var monitor = BuildGuardMonitor(mod, visibleDd, guardian);
        var skyrim = LoadSkyrim();
        BuildStaticShack(mod, skyrim, journal, nicole, main, gooResistant);

        var guardBranch = BuildGuardQuestionDialogue(mod, monitor, main, visibleDd);
        var wylandriahBranch = BuildWylandriahDialogue(mod, monitor, main);
        CreateView(mod, monitor, FormIds.GuardMonitorView, "GooBelt_GuardMonitorView", guardBranch, wylandriahBranch);

        var keyBranch = BuildNicoleDialogue(mod, main, nicole);
        var (beltBranch, gooDoneBranch) = BuildNicoleReturnDialogue(mod, main, nicole);
        var loreBranches = BuildNicoleLoreDialogue(mod, main, nicole);
        CreateView(mod, main, FormIds.GooProtectionView, "GooBelt_GooProtectionView", [keyBranch, beltBranch, gooDoneBranch, .. loreBranches]);

        BuildNicoleProfiles(mod, skyrim, nicole);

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

        ((IMod)mod).NextFormID = FormIds.NextFree;
    }

    private sealed class QuestRefs
    {
        public Quest? Monitor { get; set; }
        public Quest? Main { get; set; }
    }

    private static Book BuildJournal(SkyrimMod mod)
    {
        var book = mod.Books.AddNew();
        ((IMajorRecordInternal)book).FormKey = FormIds.Journal;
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
        var npc = new Npc(mod)
        {
            Packages = new ExtendedList<IFormLinkGetter<IPackageGetter>>(),
        };
        ((IMajorRecordInternal)npc).FormKey = FormIds.Nicole;
        mod.Npcs.Add(npc);
        npc.EditorID = "GooBelt_Nicole";
        npc.Name = "Nicole";
        npc.ShortName = "Nicole";
        npc.Configuration = new NpcConfiguration
        {
            Flags = NpcConfiguration.Flag.Female
                | NpcConfiguration.Flag.Essential
                | NpcConfiguration.Flag.Unique
                | NpcConfiguration.Flag.UseTemplate
                | NpcConfiguration.Flag.AutoCalcStats,
            TemplateFlags = NpcConfiguration.TemplateFlag.Traits,
            Level = new PcLevelMult { LevelMult = 1.0f },
            CalcMinLevel = 10,
            CalcMaxLevel = 50,
            HealthOffset = 50,
            MagickaOffset = 500,
            StaminaOffset = 0,
        };
        npc.Template = new FormLinkNullable<INpcGetter>(GameForms.NicoleTemplate);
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

    private static SkyrimMod LoadSkyrim()
    {
        var sourcePath = Path.GetFullPath(GameForms.SkyrimSource);
        if (!File.Exists(sourcePath))
        {
            throw new FileNotFoundException(
                $"Skyrim.esm not found for static shack placement: {sourcePath}. " +
                "Set GOOBELT_SKYRIM_SOURCE to the game's Data/Skyrim.esm.");
        }

        return SkyrimMod.CreateFromBinary(sourcePath, SkyrimRelease.SkyrimSE);
    }

    private static void BuildNicoleProfiles(SkyrimMod mod, SkyrimMod skyrim, Npc nicole)
    {
        var sourceClass = skyrim.Classes.Single(record => record.FormKey == GameForms.NicoleClassSource);
        var nicoleClass = sourceClass.DeepCopy();
        ((IMajorRecordInternal)nicoleClass).FormKey = FormIds.NicoleClass;
        nicoleClass.EditorID = "GooBelt_NicoleClass";
        nicoleClass.Name = "Goo Researcher";
        nicoleClass.SkillWeights.Clear();
        foreach (var skill in Enum.GetValues<Skill>())
        {
            nicoleClass.SkillWeights[skill] = skill is Skill.Alteration or Skill.Conjuration or Skill.Restoration
                ? (byte)3
                : (byte)0;
        }

        nicoleClass.StatWeights.Clear();
        foreach (var stat in Enum.GetValues<BasicStat>())
        {
            nicoleClass.StatWeights[stat] = stat switch
            {
                BasicStat.Health => (byte)2,
                BasicStat.Magicka => (byte)4,
                _ => (byte)0,
            };
        }

        nicoleClass.BleedoutDefault = 0.1f;
        nicoleClass.VoicePoints = 0;
        nicoleClass.MaxTrainingLevel = 0;
        nicoleClass.Teaches = null;
        mod.Classes.Add(nicoleClass);

        var sourceCombatStyle = skyrim.CombatStyles.Single(record => record.FormKey == GameForms.NicoleCombatStyleSource);
        var nicoleCombatStyle = sourceCombatStyle.DeepCopy();
        ((IMajorRecordInternal)nicoleCombatStyle).FormKey = FormIds.NicoleCombatStyle;
        nicoleCombatStyle.EditorID = "GooBelt_NicoleCombatStyle";
        mod.CombatStyles.Add(nicoleCombatStyle);

        nicole.Class = new FormLink<IClassGetter>(nicoleClass.FormKey);
        nicole.CombatStyle = new FormLinkNullable<ICombatStyleGetter>(nicoleCombatStyle.FormKey);

        nicole.ActorEffect ??= new ExtendedList<IFormLinkGetter<ISpellRecordGetter>>();
        nicole.Perks ??= new ExtendedList<PerkPlacement>();

        foreach (var spell in GameForms.NicoleSpells)
        {
            nicole.ActorEffect.Add(new FormLink<ISpellRecordGetter>(spell));
        }

        foreach (var perk in GameForms.NicolePerks)
        {
            nicole.Perks.Add(new PerkPlacement
            {
                Perk = new FormLink<IPerkGetter>(perk),
                Rank = 1,
            });
        }

        nicole.Packages.Add(new FormLink<IPackageGetter>(GameForms.NicoleSandboxPackage));
    }

    private static void BuildStaticShack(SkyrimMod mod, SkyrimMod skyrim, Book journal, Npc nicole, Quest main, Armor gooResistant)
    {
        var cellKey = GameForms.ShackCell;
        var cell = skyrim.ToImmutableLinkCache()
            .ResolveContext<ICell, ICellGetter>(cellKey)
            .GetOrAddAsOverride(mod);

        PlacedObject PlaceObject(FormKey baseKey, string editorId, FormKey formKey, float x, float y, float z, float angleZ = 0, bool persistent = false)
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
            ((IMajorRecordInternal)placed).FormKey = formKey;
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
            ((IMajorRecordInternal)placed).FormKey = FormIds.ShackPart(shellIndex);
            cell.Temporary.Add(placed);
            shellIndex++;
        }

        var forge = PlaceObject(GameForms.ForgeFurniture, "GooBelt_Forge", FormIds.Forge, 153750, 43100, -13900, 90);
        var smelter = PlaceObject(GameForms.SmelterFurniture, "GooBelt_Smelter", FormIds.Smelter, 153450, 43100, -13900, 90);
        var enchanter = PlaceObject(GameForms.EnchantingFurniture, "GooBelt_EnchantingTable", FormIds.EnchantingTable, 153750, 42800, -13900, 180);
        var desk = PlaceObject(GameForms.DeskStatic, "GooBelt_Desk", FormIds.Desk, 153500, 42800, -13900, 180);
        var journalRef = PlaceObject(journal.FormKey, "GooBelt_JournalRef", FormIds.JournalRef, 153500, 42800, -13825, 180, persistent: true);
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
        ((IMajorRecordInternal)nicoleRef).FormKey = FormIds.NicoleRef;
        nicoleRef.VirtualMachineAdapter = AdapterFor("GooBelt_NicoleScript");
        var nicoleRefScript = nicoleRef.VirtualMachineAdapter.Scripts.Single(script => script.Name == "GooBelt_NicoleScript");
        var gooResistantRendered = mod.Armors.Single(armor => armor.EditorID == "GooBelt_GooResistant_Rendered");
        nicoleRefScript.Properties.Add(ObjectProperty("GooProtection", main.FormKey));
        nicoleRefScript.Properties.Add(ObjectProperty("GooBeltInventory", gooResistant.FormKey));
        nicoleRefScript.Properties.Add(ObjectProperty("GooBeltRendered", gooResistantRendered.FormKey));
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
        var quest = mod.Quests.AddNew();
        ((IMajorRecordInternal)quest).FormKey = FormIds.GuardMonitor;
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
        var quest = mod.Quests.AddNew();
        ((IMajorRecordInternal)quest).FormKey = FormIds.GooProtectionQuest;
        quest.EditorID = "GooProtection";
        quest.QuestFormVersion = 0;
        quest.Name = "Goo Protection";
        quest.Description = "A reclusive researcher near Yngol Barrow may know more about the goo. Read her journal, craft her belt, and earn her help.";
        quest.Type = Quest.TypeEnum.SideQuest;
        quest.Priority = 50;
        quest.NextAliasID = 5;

        var script = new ScriptEntry { Name = "GooBelt_QuestController", Flags = ScriptEntry.Flag.Local };
        script.Properties.Add(ObjectProperty("BeltRecipeUnlocked", beltRecipeUnlocked.FormKey));
        script.Properties.Add(ObjectProperty("SoulKey", soulKey.FormKey));
        script.Properties.Add(ObjectProperty("BlackSoulGem", GameForms.BlackSoulGem));
        script.Properties.Add(ObjectProperty("Gold", GameForms.Gold));
        script.Properties.Add(ObjectProperty("ConcentratedGoo", GameForms.ConcentratedGoo));
        script.Properties.Add(ObjectProperty("GooBeltInventory", gooResistant.FormKey));
        var gooResistantRendered = mod.Armors.Single(armor => armor.EditorID == "GooBelt_GooResistant_Rendered");
        script.Properties.Add(ObjectProperty("GooBeltRendered", gooResistantRendered.FormKey));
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
        quest.Stages.Add(Stage(40, "Return to Nicole's shack in a few days. She may have come back."));
        quest.Stages.Add(Stage(50, "Nicole has returned to the shack."));
        quest.Stages.Add(Stage(60, "Eat the Concentrated Black Goo."));
        quest.Stages.Add(Stage(65, "Talk to Nicole about the goo test."));
        quest.Stages.Add(Stage(70, "Ask Nicole for a Soul Key."));
        quest.Stages.Add(Stage(100, "", complete: true));

        quest.Objectives.Add(Objective(10, "Talk to Wylandriah in Riften", 1));
        quest.Objectives.Add(Objective(20, "Find Nicole's shack in the wilderness near Yngol Barrow", 4));
        quest.Objectives.Add(Objective(30, "Craft and wear the Goo Resistant Chastity Belt"));
        quest.Objectives.Add(Objective(40, "Return to Nicole's shack in a few days"));
        quest.Objectives.Add(Objective(50, "Talk to Nicole", 2));
        quest.Objectives.Add(Objective(60, "Eat the Concentrated Black Goo", 2));
        quest.Objectives.Add(Objective(65, "Talk to Nicole about the goo test", 2));
        quest.Objectives.Add(Objective(70, "Ask Nicole for a Soul Key", 2));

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

    private static DialogBranch BuildGuardQuestionDialogue(SkyrimMod mod, Quest monitor, Quest main, GlobalInt visibleDd)
    {
        var branch = mod.DialogBranches.AddNew();
        ((IMajorRecordInternal)branch).FormKey = FormIds.GuardQuestionBranch;
        branch.EditorID = "GooBelt_GuardQuestionBranch";
        branch.Quest = new FormLink<IQuestGetter>(monitor.FormKey);
        branch.Category = DialogBranch.CategoryType.Player;
        branch.Flags = DialogBranch.Flag.TopLevel;

        var topic = mod.DialogTopics.AddNew();
        ((IMajorRecordInternal)topic).FormKey = FormIds.GuardQuestionTopic;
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
        var topic = mod.DialogTopics.AddNew();
        ((IMajorRecordInternal)topic).FormKey = FormIds.WylandriahTopic;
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
        var topic = mod.DialogTopics.AddNew();
        ((IMajorRecordInternal)topic).FormKey = FormIds.NicoleKeyTopic;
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
        var topic = mod.DialogTopics.AddNew();
        ((IMajorRecordInternal)topic).FormKey = FormIds.NicoleBeltTopic;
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
            "You put on a chastity belt without having the key...?",
            "Putting aside how angry I am at you for reading my journal, perhaps you hate the goo as much as me.",
            "Or perhaps you just have poor decision making skills.",
            "Luckily for you, I think I've figured out how to make the key.",
            "Though since you were so willing to put it on, you can help with my test first.",
            "Eat this concentrated black goo and I'll help you get out.");
        topic.Responses.Add(info);

        var eatGoo = mod.DialogTopics.AddNew();
        ((IMajorRecordInternal)eatGoo).FormKey = FormIds.NicoleEatGooTopic;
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

        var later = mod.DialogTopics.AddNew();
        ((IMajorRecordInternal)later).FormKey = FormIds.NicoleLaterTopic;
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

        var gooDone = mod.DialogTopics.AddNew();
        ((IMajorRecordInternal)gooDone).FormKey = FormIds.NicoleGooDoneTopic;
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
        var topic = mod.DialogTopics.AddNew();
        ((IMajorRecordInternal)topic).FormKey = topicKey;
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
        var branch = mod.DialogBranches.AddNew();
        ((IMajorRecordInternal)branch).FormKey = key;
        branch.EditorID = editorId;
        branch.Quest = new FormLink<IQuestGetter>(quest.FormKey);
        branch.StartingTopic = new FormLinkNullable<IDialogTopicGetter>(topic.FormKey);
        branch.Category = DialogBranch.CategoryType.Player;
        branch.Flags = DialogBranch.Flag.TopLevel;
        return branch;
    }

    private static void CreateView(SkyrimMod mod, Quest quest, FormKey key, string editorId, params DialogBranch[] branches)
    {
        var view = mod.DialogViews.AddNew();
        ((IMajorRecordInternal)view).FormKey = key;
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
        ((IMajorRecordInternal)info).FormKey = key;
        info.EditorID = editorId;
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

    private static void AttachBeginEndFragment(DialogResponses info, string scriptName)
    {
        var adapter = new DialogResponsesAdapter { Version = 5, ObjectFormat = 2 };
        adapter.Scripts.Add(new ScriptEntry { Name = scriptName, Flags = ScriptEntry.Flag.Local });
        adapter.ScriptFragments = new ScriptFragments
        {
            FileName = scriptName,
            OnBegin = new ScriptFragment { ScriptName = scriptName, FragmentName = "Fragment_0" },
            OnEnd = new ScriptFragment { ScriptName = scriptName, FragmentName = "Fragment_1" },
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
        "17th of Last Seed, 4E 199\n\n" +
        "Me and Amelia have arrived at the ruins. It's perfect for our research, near Winterhold for " +
        "supplies and next to Yngol Barrow for a reliable source of goo. We'll start delving tomorrow.\n\n" +
        "18th of Last Seed, 4E 199\n\n" +
        "Our first delve went well and we've cleared out the Draugr for now, those bastards always come " +
        "back. We've located the goo traps and we now need to work on a vessel to safely transport it out " +
        "of the ruins.\n\n" +
        "19th of Last Seed, 4E 199\n\n" +
        "I don't even know what just happend. I've just managed to get out of the arm restraints. My " +
        "body's still wrapped in restraints and I can feel unwelcome intruders inside of me and see dried " +
        "blood on the catsuit locked onto me, Amelia's blood.\n\n" +
        "20th of Last Seed, 4E 199\n\n" +
        "Yesterday is still fresh and raw in my mind. I've been in a daze while escaping the rest of the " +
        "restraints but I'm finally free. They destroy themselves when removed. Good. I never want to see " +
        "them again.\n\n" +
        "27th of Last Seed, 4E 199\n\n" +
        "Today I went back in to fetch Amelia's lifeless body, the beautiful person I once knew is gone " +
        "from my life forever, all because of the goo. The containment vessel broke as it fell from her " +
        "shocked hands, splashing the dark substance all over both of our bodies, leaving us both " +
        "restrained and helpless as the Draugr moved towards us. We'd be too slow to escape with our legs " +
        "bound. Amelia looked at me pleading and gesturing as she could for me to go. She died so that I " +
        "could live.\n\n" +
        "28th of Last Seed, 4E 199\n\n" +
        "I've decided to continue with the research. I want to focus on making sure this doesn't happen to " +
        "anyone again. I feel like the goo is the key. I'm going to work on merging it into metal as a " +
        "first step to see the results. It feels right to try and merge it into a Chastity Belt first, it " +
        "will offer the most protection against the goos violation.\n\n" +
        "18th of Hearthfire, 4E 199\n\n" +
        "I've done it! I've figured out how to work the goo into steel. Heating both together and pouring " +
        "the hot goo onto the hot metal caused the metal to have an almost rubbery texture to it while " +
        "still being as hard as steel. The goo also forms a skin tight layer that I think should block any " +
        "additional goo from entering.\n\n" +
        "19th of Hearthfire, 4E 199\n\n" +
        "I'm off to gather more resources before I can test further, I should be back in a few days.";
}
