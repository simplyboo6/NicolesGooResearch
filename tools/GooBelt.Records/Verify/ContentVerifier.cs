using System.Text;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class ContentVerifier
{
    private static readonly (string Suffix, string Name)[] ExpectedVariants =
    [
        ("GooResistant", "Goo-Steel Chastity Belt"),
        ("LesserWarding", "Belt of Lesser Warding"),
        ("GreaterWarding", "Belt of Warding (Greater)"),
    ];

    public static void Verify(VerificationContext context, string path)
    {
        var mod = context.Mod;
        var removalToken = mod.Keywords.SingleOrDefault(keyword => keyword.EditorID == "GooBelt_RemovalToken");
        var deviceKeyword = mod.Keywords.SingleOrDefault(keyword => keyword.EditorID == "GooBelt_DeviceKeyword");
        var soulKey = mod.Keys.SingleOrDefault(key => key.EditorID == "GooBelt_SoulKey");
        context.Check("GooBelt_RemovalToken exists", removalToken is not null);
        context.Check("GooBelt_DeviceKeyword exists", deviceKeyword is not null);
        context.Check("GooBelt_SoulKey exists", soulKey is not null);
        context.Check("Soul Key name", soulKey?.Name?.String == "Soul Key");
        context.Check("Soul Key raw model path", soulKey?.Model?.File.GivenPath == GameForms.SoulKeyModel);

        if (removalToken is null || deviceKeyword is null || soulKey is null)
        {
            return;
        }

        var latexTextureSet = mod.TextureSets.SingleOrDefault(textureSet => textureSet.EditorID == "GooBelt_LatexBlackTS");
        VerifyLatexAssets(context, latexTextureSet);
        var latexArmature = mod.ArmorAddons.SingleOrDefault(addon => addon.EditorID == "GooBelt_LatexBlackAA");
        VerifyLatexArmature(context, latexArmature, latexTextureSet);
        context.Check("serialized ARMA model path includes Meshes/",
            File.ReadAllBytes(path).AsSpan().IndexOf(Encoding.UTF8.GetBytes(GameForms.LatexBeltModel)) >= 0);

        foreach (var (suffix, name) in ExpectedVariants)
        {
            VerifyVariant(context, suffix, name, latexArmature?.FormKey, removalToken.FormKey, deviceKeyword.FormKey, soulKey.FormKey);
        }

        var braTextureSet = mod.TextureSets.SingleOrDefault(textureSet => textureSet.EditorID == "GooBelt_BraLatexBlackTS");
        VerifyBraLatexAssets(context, braTextureSet);
        var braArmature = mod.ArmorAddons.SingleOrDefault(addon => addon.EditorID == "GooBelt_BraLatexBlackAA");
        VerifyBraLatexArmature(context, braArmature, braTextureSet);
        context.Check("serialized bra ARMA model path includes Meshes/",
            File.ReadAllBytes(path).AsSpan().IndexOf(Encoding.UTF8.GetBytes(GameForms.LatexBraModel)) >= 0);
        VerifyBraVariant(context, braArmature?.FormKey, removalToken.FormKey, deviceKeyword.FormKey, soulKey.FormKey);

        VerifyInitQuest(context, removalToken.FormKey);

        var beltRecipe = mod.ConstructibleObjects.SingleOrDefault(recipe => recipe.EditorID == "GooBelt_Recipe_Belt");
        context.Check("GooBelt_Recipe_Belt exists", beltRecipe is not null);
        context.Check("GooBelt_Recipe_SoulKey is absent", !mod.ConstructibleObjects.Any(recipe => recipe.EditorID == "GooBelt_Recipe_SoulKey"));

        var gooResistant = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Inventory");
        if (beltRecipe is not null && gooResistant is not null)
        {
            context.Check("belt recipe creates the GooResistant belt", beltRecipe.CreatedObject.FormKey == gooResistant.FormKey);
            context.Check("belt recipe workbench is the forge", beltRecipe.WorkbenchKeyword.FormKey == GameForms.CraftingSmithingForge);
            context.Check("belt recipe creates one item", beltRecipe.CreatedObjectCount == 1);
            context.Check("belt recipe has two ingredients", beltRecipe.Items?.Count == 2);
            context.Check("belt recipe uses one Steel Chastity Belt", context.HasItem(beltRecipe, GameForms.SteelBeltInventory, 1));
            context.Check("belt recipe uses one Concentrated Goo", context.HasItem(beltRecipe, GameForms.ConcentratedGoo, 1));
        }

        var braRecipe = mod.ConstructibleObjects.SingleOrDefault(recipe => recipe.EditorID == "GooBelt_Recipe_Bra");
        context.Check("GooBelt_Recipe_Bra exists", braRecipe is not null);
        var braInventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooSteelBra_Inventory");
        if (braRecipe is not null && braInventory is not null)
        {
            context.Check("bra recipe creates the GooSteel bra", braRecipe.CreatedObject.FormKey == braInventory.FormKey);
            context.Check("bra recipe workbench is the forge", braRecipe.WorkbenchKeyword.FormKey == GameForms.CraftingSmithingForge);
            context.Check("bra recipe creates one item", braRecipe.CreatedObjectCount == 1);
            context.Check("bra recipe has two ingredients", braRecipe.Items?.Count == 2);
            context.Check("bra recipe uses one Steel Chastity Bra", context.HasItem(braRecipe, GameForms.SteelBraInventory, 1));
            context.Check("bra recipe uses one Concentrated Goo", context.HasItem(braRecipe, GameForms.ConcentratedGoo, 1));
        }

        VerifyPhase2(context, beltRecipe, braRecipe, soulKey);
        context.Check("no Soul Key recipe", !mod.ConstructibleObjects.Any(recipe => recipe.EditorID == "GooBelt_Recipe_SoulKey"));
    }

    private static void VerifyPhase2(
        VerificationContext context,
        ConstructibleObject? beltRecipe,
        ConstructibleObject? braRecipe,
        Key soulKey)
    {
        var mod = context.Mod;
        var visibleDd = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_VisibleDD");
        var recipeUnlocked = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_BeltRecipeUnlocked");
        var braRecipeUnlocked = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_BraRecipeUnlocked");
        context.Check("visible DD global exists", visibleDd is not null);
        context.Check("belt recipe global exists", recipeUnlocked is not null);
        context.Check("bra recipe global exists", braRecipeUnlocked is not null);
        context.Check("bra recipe global defaults to 0", braRecipeUnlocked is IGlobalIntGetter braGlobal && braGlobal.Data == 0);
        context.Check("belt recipe has unlock condition",
            beltRecipe?.Conditions.Any(condition => condition.Data is GetGlobalValueConditionData global
                && global.Global.Link.FormKey == recipeUnlocked?.FormKey
                && condition.CompareOperator == CompareOperator.EqualTo
                && ((ConditionFloat)condition).ComparisonValue == 1) == true);
        context.Check("bra recipe has unlock condition",
            braRecipe?.Conditions.Any(condition => condition.Data is GetGlobalValueConditionData global
                && global.Global.Link.FormKey == braRecipeUnlocked?.FormKey
                && condition.CompareOperator == CompareOperator.EqualTo
                && ((ConditionFloat)condition).ComparisonValue == 1) == true);

        var monitor = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooBelt_GuardMonitor");
        context.Check("guard monitor quest exists", monitor is not null);
        context.Check("guard monitor is start-game enabled", monitor?.Flags.HasFlag(Quest.Flag.StartGameEnabled) == true);
        context.Check("guard monitor is hidden", monitor?.Type == Quest.TypeEnum.None);
        context.Check("guard monitor runs once", monitor?.Flags.HasFlag(Quest.Flag.RunOnce) == true);
        context.Check("guard monitor has no objectives", monitor?.Objectives.Count == 0);
        context.Check("guard monitor has no stages", monitor?.Stages.Count == 0);
        var monitorScript = monitor?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_GuardMonitorScript");
        context.Check("guard monitor script exists", monitorScript is not null);
        context.Check("guard monitor VisibilityDD link", monitorScript is not null && context.ObjectProperty(monitorScript, "VisibleDD") == visibleDd?.FormKey);
        context.Check("guard monitor main quest link", monitorScript is not null && context.ObjectProperty(monitorScript, "GooProtection") == mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection")?.FormKey);
        context.Check("guard monitor libs link", monitorScript is not null && context.ObjectProperty(monitorScript, "libs") == GameForms.DdLibsQuest);

        context.Check("all quests use QuestFormVersion 0", mod.Quests.All(quest => quest.QuestFormVersion == 0));

        var main = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection");
        context.Check("main quest exists", main is not null);
        context.Check("main quest is a side quest", main?.Type == Quest.TypeEnum.SideQuest);
        context.Check("main quest is not start-game enabled", main?.Flags.HasFlag(Quest.Flag.StartGameEnabled) == false);
        context.Check("main quest name", main?.Name?.String == "Goo Protection");
        context.Check("main quest description", main?.Description?.String == "A reclusive researcher near Yngol Barrow may know more about the goo. Read her journal, craft her belt, and earn her help.");
        context.Check("main quest stages", main is not null && new ushort[] { 10, 20, 30, 40, 50, 60, 65, 70, 100 }.All(stage => main.Stages.Any(s => s.Index == stage)));
        context.Check("main quest completes at 100", main?.Stages.SingleOrDefault(s => s.Index == 100)?.LogEntries.Any(entry => entry.Flags == QuestLogEntry.Flag.CompleteQuest) == true);
        foreach (var (stageIndex, expectedLog) in new (ushort Index, string Log)[]
        {
            (30, "Craft and wear the Goo-Steel Chastity Belt."),
            (40, "Return to Nicole's farmhouse in a few days. She may have come back."),
            (60, "Eat the Concentrated Black Goo."),
            (65, "Talk to Nicole about the goo test."),
            (70, "Ask Nicole for a Soul Key."),
        })
        {
            context.Check($"main quest stage {stageIndex} log", main?.Stages.SingleOrDefault(stage => stage.Index == stageIndex)?.LogEntries.SingleOrDefault()?.Entry?.String == expectedLog);
        }
        context.Check("main quest objective 30 has no marker", main?.Objectives.SingleOrDefault(o => o.Index == 30)?.Targets.Count == 0);
        context.Check("main quest objective 40 has no marker", main?.Objectives.SingleOrDefault(o => o.Index == 40)?.Targets.Count == 0);
        context.Check("main quest objective 50 targets Nicole", main?.Objectives.SingleOrDefault(o => o.Index == 50)?.Targets.SingleOrDefault()?.AliasID == 2);
        context.Check("main quest objective 60 targets Nicole", main?.Objectives.SingleOrDefault(o => o.Index == 60)?.Targets.SingleOrDefault()?.AliasID == 2);
        context.Check("main quest objective 65 targets Nicole", main?.Objectives.SingleOrDefault(o => o.Index == 65)?.Targets.SingleOrDefault()?.AliasID == 2);
        context.Check("main quest objective 70 targets Nicole", main?.Objectives.SingleOrDefault(o => o.Index == 70)?.Targets.SingleOrDefault()?.AliasID == 2);
        context.Check("main quest objective 10 targets Wylandriah alias", main?.Objectives.SingleOrDefault(o => o.Index == 10)?.Targets.SingleOrDefault()?.AliasID == 1);
        context.Check("main quest objective 20 targets marker alias", main?.Objectives.SingleOrDefault(o => o.Index == 20)?.Targets.SingleOrDefault()?.AliasID == 4);
        context.Check("main quest has five aliases", main?.Aliases.Count == 5);
        context.Check("Wylandriah alias uses placed reference", main?.Aliases.SingleOrDefault(alias => alias.ID == 1)?.ForcedReference.FormKeyNullable == GameForms.WylandriahRef);
        context.Check("Nicole alias is optional", main?.Aliases.SingleOrDefault(alias => alias.ID == 2)?.Flags?.HasFlag(QuestAlias.Flag.Optional) == true);
        context.Check("Journal alias is optional", main?.Aliases.SingleOrDefault(alias => alias.ID == 3)?.Flags?.HasFlag(QuestAlias.Flag.Optional) == true);
        var mainScript = main?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_QuestController");
        context.Check("main quest script exists", mainScript is not null);
        context.Check("main quest SoulKey link", mainScript is not null && context.ObjectProperty(mainScript, "SoulKey") == soulKey.FormKey);
        context.Check("main quest ConcentratedGoo link", mainScript is not null && context.ObjectProperty(mainScript, "ConcentratedGoo") == GameForms.ConcentratedGoo);
        var gooResistantInventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Inventory");
        var gooResistantRendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Rendered");
        context.Check("main quest GooBeltInventory link", mainScript is not null && context.ObjectProperty(mainScript, "GooBeltInventory") == gooResistantInventory?.FormKey);
        context.Check("main quest GooBeltRendered link", mainScript is not null && context.ObjectProperty(mainScript, "GooBeltRendered") == gooResistantRendered?.FormKey);
        context.Check("main quest recipe global link", mainScript is not null && context.ObjectProperty(mainScript, "BeltRecipeUnlocked") == recipeUnlocked?.FormKey);
        context.Check("main quest bra recipe global link", mainScript is not null && context.ObjectProperty(mainScript, "BraRecipeUnlocked") == braRecipeUnlocked?.FormKey);
        var lesserWarding = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_LesserWarding_Inventory");
        var greaterWarding = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GreaterWarding_Inventory");
        context.Check("main quest LesserWarding link", mainScript is not null && context.ObjectProperty(mainScript, "GooBeltLesserWarding") == lesserWarding?.FormKey);
        context.Check("main quest GreaterWarding link", mainScript is not null && context.ObjectProperty(mainScript, "GooBeltGreaterWarding") == greaterWarding?.FormKey);
        context.Check("main quest marker alias is optional", main?.Aliases.SingleOrDefault(alias => alias.ID == 4)?.Flags?.HasFlag(QuestAlias.Flag.Optional) == true);
        context.Check("Nicole alias uses placed NPC", main?.Aliases.SingleOrDefault(alias => alias.ID == 2)?.ForcedReference.FormKeyNullable is not null);
        context.Check("Journal alias uses placed book", main?.Aliases.SingleOrDefault(alias => alias.ID == 3)?.ForcedReference.FormKeyNullable is not null);
        context.Check("marker alias uses placed marker", main?.Aliases.SingleOrDefault(alias => alias.ID == 4)?.ForcedReference.FormKeyNullable is not null);
        context.Check("main quest controller has NicoleRef", mainScript is not null && context.ObjectProperty(mainScript, "NicoleRef") is not null);
        context.Check("main quest controller has NicoleHouseFaction", mainScript is not null && context.ObjectProperty(mainScript, "NicoleHouseFaction") == FormIds.NicoleHouseFaction);

        var journal = mod.Books.SingleOrDefault(book => book.EditorID == "GooBelt_Journal");
        context.Check("journal exists", journal is not null);
        context.Check("journal has text", !string.IsNullOrWhiteSpace(journal?.BookText?.String));
        var journalText = journal?.BookText?.String ?? string.Empty;
        foreach (var date in new[]
        {
            "17th of Last Seed, 4E 199",
            "18th of Last Seed, 4E 199",
            "19th of Last Seed, 4E 199",
            "20th of Last Seed, 4E 199",
            "27th of Last Seed, 4E 199",
            "28th of Last Seed, 4E 199",
            "18th of Hearthfire, 4E 199",
            "19th of Hearthfire, 4E 199",
        })
        {
            context.Check($"journal has {date}", journalText.Contains(date));
        }
        context.Check("journal has no old one-day text", !journalText.Contains("Give me a day"));
        context.Check("journal raw model path", journal?.Model?.File.GivenPath == GameForms.JournalModel);
        context.Check("journal has inventory art", journal?.InventoryArt.FormKeyNullable == GameForms.JournalInventoryArt);

        var nicole = mod.Npcs.SingleOrDefault(npc => npc.EditorID == "GooBelt_Nicole");
        context.Check("Nicole exists", nicole is not null);
        context.Check("Nicole is essential", nicole?.Configuration.Flags.HasFlag(NpcConfiguration.Flag.Essential) == true);
        context.Check("Nicole is female", nicole?.Configuration.Flags.HasFlag(NpcConfiguration.Flag.Female) == true);
        var nicoleClass = mod.Classes.SingleOrDefault(record => record.EditorID == "GooBelt_NicoleClass");
        context.Check("Nicole class exists", nicoleClass is not null);
        context.Check("Nicole links custom class", nicoleClass is not null && nicole?.Class.FormKey == nicoleClass.FormKey);
        context.Check("Nicole class alteration weight", context.SkillWeight(nicoleClass, Skill.Alteration, 3));
        context.Check("Nicole class conjuration weight", context.SkillWeight(nicoleClass, Skill.Conjuration, 3));
        context.Check("Nicole class restoration weight", context.SkillWeight(nicoleClass, Skill.Restoration, 3));
        context.Check("Nicole class destruction weight", context.SkillWeight(nicoleClass, Skill.Destruction, 0));

        var nicoleCombatStyle = mod.CombatStyles.SingleOrDefault(record => record.EditorID == "GooBelt_NicoleCombatStyle");
        context.Check("Nicole combat style exists", nicoleCombatStyle is not null);
        context.Check("Nicole links custom combat style", nicoleCombatStyle is not null && nicole?.CombatStyle.FormKey == nicoleCombatStyle.FormKey);
        context.Check("Nicole combat style favours magic", nicoleCombatStyle is not null
            && nicoleCombatStyle.EquipmentScoreMultMagic > nicoleCombatStyle.EquipmentScoreMultMelee
            && nicoleCombatStyle.EquipmentScoreMultMagic > nicoleCombatStyle.EquipmentScoreMultRanged);

        var nicoleLevel = nicole?.Configuration.Level;
        context.Check("Nicole uses PC level mult", nicoleLevel is PcLevelMult);
        context.Check("Nicole level multiplier", nicoleLevel is PcLevelMult levelMult && levelMult.LevelMult == 1.0f);
        context.Check("Nicole calc min level", nicole?.Configuration.CalcMinLevel == 10);
        context.Check("Nicole calc max level", nicole?.Configuration.CalcMaxLevel == 50);
        context.Check("Nicole health offset", nicole?.Configuration.HealthOffset == 50);
        context.Check("Nicole magicka offset", nicole?.Configuration.MagickaOffset == 500);
        context.Check("Nicole stamina offset", nicole?.Configuration.StaminaOffset == 0);
        context.Check("Nicole auto-calc stats", nicole?.Configuration.Flags.HasFlag(NpcConfiguration.Flag.AutoCalcStats) == true);
        context.Check("Nicole spells match", context.SameFormKeys(nicole?.ActorEffect?.Select(link => link.FormKey) ?? [], Npcs.Spells));
        context.Check("Nicole perks match", context.SameFormKeys(nicole?.Perks?.Select(perk => perk.Perk.FormKey) ?? [], Npcs.Perks));

        var houseFaction = mod.Factions.SingleOrDefault(faction => faction.EditorID == Factions.NicoleHouseEditorId);
        context.Check("Nicole's house faction exists", houseFaction is not null);
        context.Check("Nicole's house faction FormID", houseFaction?.FormKey == FormIds.NicoleHouseFaction);
        context.Check("Nicole's house faction name", houseFaction?.Name?.String == "Nicole's Household");
        context.Check("Nicole's house faction can be an owner",
            houseFaction?.Flags.HasFlag(Factions.NicoleHouseOwnerFlag) == true);
        context.Check("Nicole's house faction has one rank", houseFaction is { Ranks.Count: 1 });
        context.Check("Nicole's house faction rank is zero", houseFaction is { Ranks.Count: 1 } && houseFaction.Ranks[0].Number == 0u);

        context.Check("Nicole belongs to Nicole's house faction",
            nicole is not null
            && nicole.Factions.Count(entry => entry.Faction.FormKey == FormIds.NicoleHouseFaction) == 1
            && nicole.Factions.Single(entry => entry.Faction.FormKey == FormIds.NicoleHouseFaction).Rank == 0);

        context.Check("Nicole has explicit race", nicole?.Race.FormKey == GameForms.NicoleRace);
        context.Check("Nicole has explicit voice", nicole?.Voice.FormKey == GameForms.NicoleVoice);
        // Her face is exported from CK (shipped facegen), so a template would override it.
        context.Check("Nicole has no template", nicole?.Template.FormKeyNullable is null);
        context.Check("Nicole has no template flags", nicole?.Configuration.TemplateFlags == 0);
        context.Check("Nicole has head parts", nicole?.HeadParts.Count > 0);

        context.Check("Nicole has vanilla mage robes", nicole?.DefaultOutfit.FormKey == GameForms.MageRobesOutfit);

        var cells = ManualSource.AllCells(mod);
        var houseCell = cells.SingleOrDefault(cell => cell.FormKey == GameForms.HouseCell);
        context.Check("wilderness house cell override", houseCell is not null);
        context.Check("house cell has landscape", houseCell?.Landscape is not null);
        context.Check("house cell has navmesh", houseCell?.NavigationMeshes.Count > 0);

        var houseLocation = mod.Locations.SingleOrDefault(location => location.EditorID == Locations.NicoleHouseEditorId);
        context.Check("Nicole's house location exists", houseLocation is not null);
        context.Check("Nicole's house location name", houseLocation?.Name?.String == "Nicole's House");
        context.Check("Nicole's house location has a fast-travel marker",
            houseLocation?.WorldLocationMarkerRef.FormKeyNullable is not null);
        context.Check("house exterior cell links the house location",
            houseCell?.Location.FormKeyNullable == houseLocation?.FormKey);

        var interiorCell = cells.SingleOrDefault(cell => cell.EditorID == ManualIds.HouseInteriorEditorId);
        context.Check("house interior cell exists", interiorCell is not null);
        context.Check("house interior is owned by Nicole's faction",
            interiorCell?.Owner.FormKeyNullable == FormIds.NicoleHouseFaction);
        context.Check("house interior uses faction rank 0", interiorCell?.FactionRank == 0);
        context.Check("house interior uses the house location",
            interiorCell?.Location.FormKeyNullable == houseLocation?.FormKey);
        context.Check("house interior has navmesh", interiorCell?.NavigationMeshes.Count > 0);

        var placed = cells.SelectMany(cell => cell.Persistent.Concat(cell.Temporary)).ToList();
        var workForge = mod.Packages.SingleOrDefault(package => package.FormKey == FormIds.NicoleWorkForgePackage);
        var workSmelter = mod.Packages.SingleOrDefault(package => package.FormKey == FormIds.NicoleWorkSmelterPackage);
        var relax = mod.Packages.SingleOrDefault(package => package.FormKey == FormIds.NicoleRelaxPackage);
        var sleep = mod.Packages.SingleOrDefault(package => package.FormKey == FormIds.NicoleSleepPackage);
        var forgeRef = placed.SingleOrDefault(reference => reference.EditorID == ManualIds.ForgeRefEditorId);
        var smelterRef = placed.SingleOrDefault(reference => reference.EditorID == ManualIds.SmelterRefEditorId);
        context.Check("Nicole work forge package exists", workForge is not null);
        context.Check("Nicole work smelter package exists", workSmelter is not null);
        context.Check("Nicole relax package exists", relax is not null);
        context.Check("Nicole sleep package exists", sleep is not null);
        context.Check("Nicole work packages use SandboxWorking",
            workForge?.PackageTemplate.FormKeyNullable == GameForms.SandboxWorkingTemplate
            && workSmelter?.PackageTemplate.FormKeyNullable == GameForms.SandboxWorkingTemplate);
        context.Check("Nicole relax package uses the Eat template", relax?.PackageTemplate.FormKeyNullable == GameForms.EatPackageTemplate);
        context.Check("Nicole sleep package uses the Sleep template", sleep?.PackageTemplate.FormKeyNullable == GameForms.SleepPackageTemplate);
        context.Check("Nicole work forge schedule", workForge is not null && (int)workForge.ScheduleHour == 8 && workForge.ScheduleDurationInMinutes == 360);
        context.Check("Nicole work smelter schedule", workSmelter is not null && (int)workSmelter.ScheduleHour == 14 && workSmelter.ScheduleDurationInMinutes == 360);
        context.Check("Nicole relax schedule", relax is not null && (int)relax.ScheduleHour == 20 && relax.ScheduleDurationInMinutes == 240);
        context.Check("Nicole sleep schedule", sleep is not null && (int)sleep.ScheduleHour == 0 && sleep.ScheduleDurationInMinutes == 480);
        context.Check("Nicole work forge package targets the forge", workForge is not null && TargetsReference(workForge, forgeRef?.FormKey));
        context.Check("Nicole work smelter package targets the smelter", workSmelter is not null && TargetsReference(workSmelter, smelterRef?.FormKey));
        context.Check("Nicole relax package targets the house interior", relax is not null && TargetsCell(relax, interiorCell?.FormKey));
        context.Check("Nicole sleep package targets the house interior", sleep is not null && TargetsCell(sleep, interiorCell?.FormKey));
        context.Check("Nicole sleep package does not lock doors",
            sleep is not null && BoolData(sleep, 13) == false && BoolData(sleep, 15) == false);
        context.Check("Nicole packages do not offer services",
            new[] { workForge, workSmelter, relax, sleep }
                .All(package => package is not null && !package.Flags.HasFlag(Package.Flag.OffersServices)));
        context.Check("Nicole package order", nicole is not null && nicole.Packages.Select(link => link.FormKey).SequenceEqual(
            [FormIds.NicoleWorkForgePackage, FormIds.NicoleWorkSmelterPackage, FormIds.NicoleRelaxPackage, FormIds.NicoleSleepPackage]));

        var journalRefs = placed.OfType<IPlacedObjectGetter>()
            .Where(reference => reference.EditorID == ManualIds.JournalRefEditorId)
            .ToList();
        var nicoleRefs = placed.OfType<IPlacedNpcGetter>()
            .Where(reference => reference.EditorID == ManualIds.NicoleRefEditorId)
            .ToList();
        var journalRef = journalRefs.SingleOrDefault();
        var nicoleRef = nicoleRefs.SingleOrDefault();
        context.Check("journal ref appears once", journalRefs.Count == 1);
        context.Check("Nicole ref appears once", nicoleRefs.Count == 1);
        context.Check("journal ref is persistent", journalRef is not null && IsPersistent(cells, journalRef.FormKey));
        context.Check("Nicole ref is persistent", nicoleRef is not null && IsPersistent(cells, nicoleRef.FormKey));
        context.Check("journal ref is inside the house interior",
            interiorCell is not null && journalRef is not null && interiorCell.Persistent.Any(reference => reference.FormKey == journalRef.FormKey));
        context.Check("Nicole ref is inside the house interior",
            interiorCell is not null && nicoleRef is not null && interiorCell.Persistent.Any(reference => reference.FormKey == nicoleRef.FormKey));
        context.Check("Nicole ref is initially disabled", nicoleRef is not null && (nicoleRef.MajorRecordFlagsRaw & 0x800) != 0);

        var interiorDoor = interiorCell?.Persistent
            .OfType<IPlacedObjectGetter>()
            .FirstOrDefault(reference => reference.TeleportDestination?.Door.FormKeyNullable is not null);
        // Exterior persistent refs live in the worldspace persistent cell, not the grid cell.
        var exteriorDoor = cells
            .Where(cell => cell.FormKey != interiorCell?.FormKey)
            .SelectMany(cell => cell.Persistent)
            .OfType<IPlacedObjectGetter>()
            .FirstOrDefault(reference => reference.TeleportDestination?.Door.FormKeyNullable == interiorDoor?.FormKey);
        context.Check("house interior door is persistent", interiorDoor is not null);
        context.Check("house exterior door is persistent", exteriorDoor is not null);
        var mapMarkerRefs = placed.OfType<IPlacedObjectGetter>()
            .Where(reference => reference.EditorID == ManualIds.MapMarkerRefEditorId)
            .ToList();
        var mapMarker = mapMarkerRefs.SingleOrDefault();
        context.Check("house map marker appears once", mapMarkerRefs.Count == 1);
        context.Check("house map marker is persistent", mapMarker is not null && IsPersistent(cells, mapMarker.FormKey));
        context.Check("house map marker uses the vanilla MapMarker base", mapMarker?.Base.FormKey == GameForms.MapMarker);
        context.Check("house map marker is visible and fast-travelable", mapMarker?.MapMarker is { } marker
            && marker.Flags.HasFlag(MapMarker.Flag.Visible)
            && marker.Flags.HasFlag(MapMarker.Flag.CanTravelTo));
        context.Check("house map marker is the location's fast-travel marker",
            mapMarker is not null && houseLocation?.WorldLocationMarkerRef.FormKeyNullable == mapMarker.FormKey);
        context.Check("house doors link to each other",
            exteriorDoor?.TeleportDestination?.Door.FormKeyNullable == interiorDoor?.FormKey
            && interiorDoor?.TeleportDestination?.Door.FormKeyNullable == exteriorDoor?.FormKey);

        var journalScript = journalRef?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_JournalScript");
        context.Check("journal ref has script", journalScript is not null);
        context.Check("journal has quest property", journalScript is ScriptEntry journalEntry && context.ObjectProperty(journalEntry, "GooProtection") == mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection")?.FormKey);

        var nicoleRefScript = nicoleRef?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_NicoleScript");
        context.Check("Nicole ref has script", nicoleRefScript is not null);
        context.Check("Nicole ref GooProtection property", nicoleRefScript is ScriptEntry nicoleEntry && context.ObjectProperty(nicoleEntry, "GooProtection") == main?.FormKey);
        context.Check("Nicole ref GooBeltInventory property", nicoleRefScript is ScriptEntry inventoryEntry && context.ObjectProperty(inventoryEntry, "GooBeltInventory") == gooResistantInventory?.FormKey);
        context.Check("Nicole ref GooBeltRendered property", nicoleRefScript is ScriptEntry renderedEntry && context.ObjectProperty(renderedEntry, "GooBeltRendered") == gooResistantRendered?.FormKey);

        var nicoleAlias = main?.Aliases.SingleOrDefault(alias => alias.ID == 2)?.ForcedReference.FormKeyNullable;
        var journalAlias = main?.Aliases.SingleOrDefault(alias => alias.ID == 3)?.ForcedReference.FormKeyNullable;
        var markerAlias = main?.Aliases.SingleOrDefault(alias => alias.ID == 4)?.ForcedReference.FormKeyNullable;
        context.Check("Nicole alias uses placed Nicole", nicoleAlias is not null && nicoleAlias == nicoleRef?.FormKey);
        context.Check("journal alias uses placed journal", journalAlias is not null && journalAlias == journalRef?.FormKey);
        context.Check("house objective points at journal", markerAlias == journalAlias);
    }

    private static bool IsPersistent(IReadOnlyList<ICellGetter> cells, FormKey key) =>
        cells.Any(cell => cell.Persistent.Any(reference => reference.FormKey == key));

    private static bool TargetsReference(Package package, FormKey? reference) =>
        reference is not null
        && package.Data.TryGetValue(0, out var data)
        && data is PackageDataLocation location
        && location.Location.Target is LocationTarget target
        && target.Link.FormKey == reference.Value;

    private static bool TargetsCell(Package package, FormKey? cell) =>
        cell is not null
        && package.Data.TryGetValue(0, out var data)
        && data is PackageDataLocation location
        && location.Location.Target is LocationCell target
        && target.Link.FormKey == cell.Value;

    private static bool? BoolData(Package package, int index) =>
        package.Data.TryGetValue((sbyte)index, out var data) ? (data as PackageDataBool)?.Data : null;

    private static void VerifyLatexAssets(VerificationContext context, TextureSet? textureSet)
    {
        context.Check("texture set exists", textureSet is not null);
        context.Check("texture set uses fixed 00080C FormID", textureSet?.FormKey == new FormKey(GameForms.GooBelt, 0x00080C));
        if (textureSet is null)
        {
            return;
        }

        context.Check("texture set is not the DD 000D62 override", textureSet.FormKey != new FormKey(GameForms.DeviousExpansion, 0x000D62));
        context.Check("texture set editor id", textureSet.EditorID == "GooBelt_LatexBlackTS");
        context.Check("latex texture-set flags", textureSet.Flags == (TextureSet.Flag)0);
        context.Check("latex diffuse path", string.Equals(textureSet.Diffuse?.GivenPath, GameForms.LatexDiffusePath, StringComparison.Ordinal));
        context.Check("latex normal path", string.Equals(textureSet.NormalOrGloss?.GivenPath, GameForms.LatexNormalPath, StringComparison.Ordinal));
        context.Check("latex environment mask path", string.Equals(textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath, GameForms.LatexEnvironmentMaskPath, StringComparison.Ordinal));
        context.Check("latex environment path", string.Equals(textureSet.Environment?.GivenPath, GameForms.LatexEnvironmentPath, StringComparison.Ordinal));
        foreach (var (label, assetPath) in new[]
        {
            ("diffuse", textureSet.Diffuse?.GivenPath),
            ("normal", textureSet.NormalOrGloss?.GivenPath),
            ("environment mask", textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath),
            ("environment", textureSet.Environment?.GivenPath),
        })
        {
            context.Check($"latex {label} is relative to Textures (no textures\\ prefix, no forward slashes)",
                assetPath is not null
                && !assetPath.StartsWith("textures", StringComparison.OrdinalIgnoreCase)
                && !assetPath.Contains('/'));
        }

        var groundModel = Path.Combine(RepoRoot(), "assets", "meshes", "goobelt", "beltPadded_go_black.nif");
        context.Check("custom latex ground model exists", File.Exists(groundModel));
        if (File.Exists(groundModel))
        {
            var data = File.ReadAllBytes(groundModel);
            foreach (var assetPath in new[]
            {
                @"textures\goobelt\latex_2\belt_latex_d.dds",
                @"textures\goobelt\latex_2\belt_latex_n.dds",
                @"textures\goobelt\latex_2\belt_latex_em.dds",
                @"textures\goobelt\latex_2\zad_chitin_e_001.dds",
            })
            {
                context.Check($"custom latex ground model uses {assetPath}", data.AsSpan().IndexOf(Encoding.ASCII.GetBytes(assetPath)) >= 0);
            }

            foreach (var assetPath in new[]
            {
                @"textures\devious\devices\beltPadded_d.dds",
                @"textures\devious\devices\beltPadded_n.dds",
                @"textures\devious\devices\beltPadded_em.dds",
                @"textures\devious\cubemaps\zad_shinydull_e.dds",
            })
            {
                context.Check($"custom latex ground model does not use {assetPath}", data.AsSpan().IndexOf(Encoding.ASCII.GetBytes(assetPath)) < 0);
            }
        }
    }

    private static void VerifyLatexArmature(VerificationContext context, ArmorAddon? armature, TextureSet? textureSet)
    {
        context.Check("custom latex armature exists", armature is not null);
        if (armature is null || textureSet is null)
        {
            return;
        }

        context.Check("custom latex armature editor id", armature.EditorID == "GooBelt_LatexBlackAA");
        context.Check("custom latex armature uses fixed 00080D FormID", armature.FormKey == new FormKey(GameForms.GooBelt, 0x00080D));
        context.Check("custom latex armature uses DD padded belt mesh", armature.WorldModel?.Female?.File?.GivenPath == GameForms.LatexBeltModel);
        context.Check("custom latex armature is female-only", armature.WorldModel?.Male?.File is null);
        context.Check("custom latex armature has no SkinTexture", armature.SkinTexture?.Female is null && armature.SkinTexture?.Male is null);
        context.Check("custom latex armature race", armature.Race.FormKey == GameForms.DefaultRace);
        context.Check("custom latex armature additional races stay within known masters",
            armature.AdditionalRaces.All(race => GameForms.Masters.Contains(race.FormKey.ModKey)));
        context.Check("custom latex armature keeps the source additional races",
            armature.AdditionalRaces.Count > 0);
        context.Check("custom latex armature slots", armature.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x480000);
        context.Check("custom latex armature copies source Model.Data",
            armature.WorldModel?.Female?.Data is { Length: 12 } data
            && data.SequenceEqual(new byte[] { 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }));

        var alternateTextures = armature.WorldModel?.Female?.AlternateTextures;
        context.Check("custom latex armature has two alternate textures", alternateTextures is { Count: 2 });
        if (alternateTextures is { Count: 2 })
        {
            var first = alternateTextures.SingleOrDefault(texture => texture.Name == "beltPadded:1");
            var second = alternateTextures.SingleOrDefault(texture => texture.Name == "beltPadded:2");
            context.Check("custom latex armature beltPadded:1 index", first?.Index == 1);
            context.Check("custom latex armature beltPadded:2 index", second?.Index == 0);
            context.Check("custom latex armature beltPadded:1 texture set", first?.NewTexture.FormKey == textureSet.FormKey);
            context.Check("custom latex armature beltPadded:2 texture set", second?.NewTexture.FormKey == textureSet.FormKey);
        }
    }

    private static void VerifyBraLatexAssets(VerificationContext context, TextureSet? textureSet)
    {
        context.Check("bra texture set exists", textureSet is not null);
        context.Check("bra texture set uses fixed 00085A FormID", textureSet?.FormKey == new FormKey(GameForms.GooBelt, 0x00085A));
        if (textureSet is null)
        {
            return;
        }

        context.Check("bra texture set editor id", textureSet.EditorID == "GooBelt_BraLatexBlackTS");
        context.Check("bra texture-set flags", textureSet.Flags == (TextureSet.Flag)0);
        context.Check("bra latex diffuse path", string.Equals(textureSet.Diffuse?.GivenPath, GameForms.BraLatexDiffusePath, StringComparison.Ordinal));
        context.Check("bra latex normal path", string.Equals(textureSet.NormalOrGloss?.GivenPath, GameForms.BraLatexNormalPath, StringComparison.Ordinal));
        context.Check("bra latex environment mask path", string.Equals(textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath, GameForms.BraLatexEnvironmentMaskPath, StringComparison.Ordinal));
        context.Check("bra latex environment path", string.Equals(textureSet.Environment?.GivenPath, GameForms.LatexEnvironmentPath, StringComparison.Ordinal));
        foreach (var (label, assetPath) in new[]
        {
            ("diffuse", textureSet.Diffuse?.GivenPath),
            ("normal", textureSet.NormalOrGloss?.GivenPath),
            ("environment mask", textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath),
            ("environment", textureSet.Environment?.GivenPath),
        })
        {
            context.Check($"bra latex {label} is relative to Textures (no textures\\ prefix, no forward slashes)",
                assetPath is not null
                && !assetPath.StartsWith("textures", StringComparison.OrdinalIgnoreCase)
                && !assetPath.Contains('/'));
        }

        var groundModel = Path.Combine(RepoRoot(), "assets", "meshes", "goobelt", "braPadded_go_black.nif");
        context.Check("custom bra ground model exists", File.Exists(groundModel));
        if (!File.Exists(groundModel))
        {
            return;
        }

        var data = File.ReadAllBytes(groundModel);
        foreach (var assetPath in new[]
        {
            @"textures\goobelt\latex_2\bra_latex_d.dds",
            @"textures\goobelt\latex_2\bra_latex_n.dds",
            @"textures\goobelt\latex_2\bra_latex_em.dds",
            @"textures\goobelt\latex_2\zad_chitin_e_001.dds",
        })
        {
            context.Check($"custom bra ground model uses {assetPath}", data.AsSpan().IndexOf(Encoding.ASCII.GetBytes(assetPath)) >= 0);
        }

        foreach (var assetPath in new[]
        {
            @"textures\devious\devices\braPadded_d.dds",
            @"textures\devious\devices\braPadded_n.dds",
            @"textures\devious\devices\braPadded_em.dds",
            @"textures\devious\cubemaps\zad_shinydull_e.dds",
        })
        {
            context.Check($"custom bra ground model does not use {assetPath}", data.AsSpan().IndexOf(Encoding.ASCII.GetBytes(assetPath)) < 0);
        }
    }

    private static void VerifyBraLatexArmature(VerificationContext context, ArmorAddon? armature, TextureSet? textureSet)
    {
        context.Check("custom bra armature exists", armature is not null);
        if (armature is null || textureSet is null)
        {
            return;
        }

        context.Check("custom bra armature editor id", armature.EditorID == "GooBelt_BraLatexBlackAA");
        context.Check("custom bra armature uses fixed 00085B FormID", armature.FormKey == new FormKey(GameForms.GooBelt, 0x00085B));
        context.Check("custom bra armature uses DD padded bra mesh", armature.WorldModel?.Female?.File?.GivenPath == GameForms.LatexBraModel);
        context.Check("custom bra armature is female-only", armature.WorldModel?.Male?.File is null);
        context.Check("custom bra armature has no SkinTexture", armature.SkinTexture?.Female is null && armature.SkinTexture?.Male is null);
        context.Check("custom bra armature race", armature.Race.FormKey == GameForms.DefaultRace);
        context.Check("custom bra armature additional races stay within known masters",
            armature.AdditionalRaces.All(race => GameForms.Masters.Contains(race.FormKey.ModKey)));
        context.Check("custom bra armature keeps the source additional races", armature.AdditionalRaces.Count > 0);
        context.Check("custom bra armature slots", armature.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x4200000);
        context.Check("custom bra armature copies source Model.Data",
            armature.WorldModel?.Female?.Data is { Length: 12 } data && data.SequenceEqual(new byte[] { 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }));

        var alternateTextures = armature.WorldModel?.Female?.AlternateTextures;
        context.Check("custom bra armature has one alternate texture", alternateTextures is { Count: 1 });
        if (alternateTextures is { Count: 1 })
        {
            var texture = alternateTextures[0];
            context.Check("custom bra armature alternate texture name", texture.Name == "braPadded");
            context.Check("custom bra armature alternate texture index", texture.Index == 0);
            context.Check("custom bra armature alternate texture set", texture.NewTexture.FormKey == textureSet.FormKey);
        }
    }

    private static void VerifyBraVariant(
        VerificationContext context,
        FormKey? braArmature,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey)
    {
        var mod = context.Mod;
        var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooSteelBra_Inventory");
        var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooSteelBra_Rendered");
        context.Check("bra inventory exists", inventory is not null);
        context.Check("bra rendered exists", rendered is not null);
        if (inventory is null || rendered is null)
        {
            return;
        }

        context.Check("bra inventory name", inventory.Name?.String == "Goo-Steel Chastity Bra");
        context.Check("bra inventory raw model", inventory.WorldModel?.Female?.Model?.File.GivenPath == GameForms.BraModel);
        context.Check("bra rendered raw model", rendered.WorldModel?.Female?.Model?.File.GivenPath == GameForms.BraModel);
        context.Check("bra inventory body slot", inventory.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0);
        context.Check("bra rendered body slot", rendered.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x04000000);
        context.Check("bra rendered armature", braArmature is not null && rendered.Armature is { Count: 1 } && rendered.Armature[0].FormKey == braArmature.Value);

        foreach (var keyword in InventoryKeywords(removalToken, deviceKeyword))
        {
            context.Check($"bra inventory keyword {keyword}", context.HasKeyword(inventory, keyword));
        }

        foreach (var keyword in BraRenderedKeywords(deviceKeyword))
        {
            context.Check($"bra rendered keyword {keyword}", context.HasKeyword(rendered, keyword));
        }

        context.Check("bra rendered keyword count", rendered.Keywords?.Count == BraRenderedKeywords(deviceKeyword).Length);
        context.Check("bra rendered has no plug or genital-piercing keywords",
            !context.HasKeyword(rendered, GameForms.ZadPlugAnal)
            && !context.HasKeyword(rendered, GameForms.ZadPlugVaginal)
            && !context.HasKeyword(rendered, GameForms.ZadPiercingsVaginal));

        var inventoryScript = context.Script(inventory, "GooBelt_EquipScript");
        context.Check("bra inventory VMAD script", inventoryScript is not null);
        if (inventoryScript is not null)
        {
            context.Check("bra deviceInventory link", context.ObjectProperty(inventoryScript, "deviceInventory") == inventory.FormKey);
            context.Check("bra deviceRendered link", context.ObjectProperty(inventoryScript, "deviceRendered") == rendered.FormKey);
            context.Check("bra zad_DeviousDevice link", context.ObjectProperty(inventoryScript, "zad_DeviousDevice") == GameForms.ZadDeviousBra);
            context.Check("bra libs link", context.ObjectProperty(inventoryScript, "libs") == GameForms.DdLibsQuest);
            context.Check("bra deviceName", context.StringProperty(inventoryScript, "deviceName") == "Goo-Steel Chastity Bra");
            context.Check("bra deviceKey link", context.ObjectProperty(inventoryScript, "deviceKey") == soulKey);
            context.Check("bra inventory has no GooProtectionQuest link", context.ObjectProperty(inventoryScript, "GooProtectionQuest") is null);
            context.Check("bra NumberOfKeysNeeded", context.IntProperty(inventoryScript, "NumberOfKeysNeeded") == 1);
            context.Check("bra DestroyOnRemove", context.BoolProperty(inventoryScript, "DestroyOnRemove") == false);
            context.Check("bra KeyBreakChance", context.FloatProperty(inventoryScript, "KeyBreakChance") == 0f);
            context.Check("bra LockJamChance", context.FloatProperty(inventoryScript, "LockJamChance") == 0f);
            context.Check("bra LockAccessDifficulty", context.FloatProperty(inventoryScript, "LockAccessDifficulty") == 0f);
            context.Check("bra LockPickEscapeChance", context.FloatProperty(inventoryScript, "LockPickEscapeChance") == 0f);
        }

        var renderedScript = context.Script(rendered, "GooBelt_BraRenderScript");
        context.Check("bra rendered VMAD script", renderedScript is not null);
        if (renderedScript is not null)
        {
            context.Check("bra rendered deviceInventory link", context.ObjectProperty(renderedScript, "deviceInventory") == inventory.FormKey);
            context.Check("bra rendered UD_DeviceKeyword", context.ObjectProperty(renderedScript, "UD_DeviceKeyword") == GameForms.ZadDeviousBra);
            context.Check("bra rendered RemovalToken", context.ObjectProperty(renderedScript, "RemovalToken") == removalToken);
            context.Check("bra rendered zad_deviceKey", context.ObjectProperty(renderedScript, "zad_deviceKey") == soulKey);
            context.Check("bra one Soul Lock", context.IntListProperty(renderedScript, "UD_LockList")?.SequenceEqual([0x7FE400]) == true);
            context.Check("bra Soul Lock name", context.StringListProperty(renderedScript, "UD_LockNameList")?.SequenceEqual(["Soul Lock"]) == true);
            context.Check("bra UD_Level", context.IntProperty(renderedScript, "UD_Level") == 1);
            context.Check("bra UD_Cooldown", context.IntProperty(renderedScript, "UD_Cooldown") == 0);
            context.Check("bra UD_CutChance", context.FloatProperty(renderedScript, "UD_CutChance") == 0f);
            context.Check("bra UD_ResistPhysical", context.FloatProperty(renderedScript, "UD_ResistPhysical") == 0f);
            context.Check("bra UD_ResistMagicka", context.FloatProperty(renderedScript, "UD_ResistMagicka") == 0f);
            context.Check("bra UD_base_stat_drain", context.FloatProperty(renderedScript, "UD_base_stat_drain") == 0f);
            context.Check("bra UD_durability_damage_base", context.FloatProperty(renderedScript, "UD_durability_damage_base") == 0f);
            context.Check("bra UD_StruggleCritChance", context.IntProperty(renderedScript, "UD_StruggleCritChance") == 0);
            context.Check("bra UD_StruggleCritDuration", context.FloatProperty(renderedScript, "UD_StruggleCritDuration") == 0f);
            context.Check("bra UD_StruggleCritMul", context.FloatProperty(renderedScript, "UD_StruggleCritMul") == 0f);
        }
    }

    private static void VerifyVariant(
        VerificationContext context,
        string suffix,
        string name,
        FormKey? latexArmature,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey)
    {
        var mod = context.Mod;
        var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"GooBelt_{suffix}_Inventory");
        var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"GooBelt_{suffix}_Rendered");

        context.Check($"{suffix}: inventory exists", inventory is not null);
        context.Check($"{suffix}: rendered exists", rendered is not null);
        if (inventory is null || rendered is null)
        {
            return;
        }

        context.Check($"{suffix}: inventory name", inventory.Name?.String == name);
        context.Check($"{suffix}: inventory raw belt model", inventory.WorldModel?.Female?.Model?.File.GivenPath == GameForms.BeltModel);
        context.Check($"{suffix}: rendered raw belt model", rendered.WorldModel?.Female?.Model?.File.GivenPath == GameForms.BeltModel);
        context.Check($"{suffix}: inventory body slot", inventory.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0);
        context.Check($"{suffix}: rendered body slot", rendered.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x80000);
        context.Check($"{suffix}: rendered armature", latexArmature is not null && rendered.Armature is { Count: 1 } && rendered.Armature[0].FormKey == latexArmature.Value);

        foreach (var keyword in InventoryKeywords(removalToken, deviceKeyword))
        {
            context.Check($"{suffix}: inventory keyword {keyword}", context.HasKeyword(inventory, keyword));
        }

        foreach (var keyword in RenderedKeywords(deviceKeyword))
        {
            context.Check($"{suffix}: rendered keyword {keyword}", context.HasKeyword(rendered, keyword));
        }

        // Nipple piercings are deliberately not blocked by the belt; only the bra carries this keyword.
        context.Check($"{suffix}: rendered has no nipple-piercing keyword", !context.HasKeyword(rendered, GameForms.ZadPiercingsNipple));

        var inventoryScript = context.Script(inventory, "GooBelt_EquipScript");
        context.Check($"{suffix}: inventory VMAD script", inventoryScript is not null);
        if (inventoryScript is not null)
        {
            context.Check($"{suffix}: deviceInventory link", context.ObjectProperty(inventoryScript, "deviceInventory") == inventory.FormKey);
            context.Check($"{suffix}: deviceRendered link", context.ObjectProperty(inventoryScript, "deviceRendered") == rendered.FormKey);
            context.Check($"{suffix}: zad_DeviousDevice link", context.ObjectProperty(inventoryScript, "zad_DeviousDevice") == GameForms.ZadDeviousBelt);
            context.Check($"{suffix}: libs link", context.ObjectProperty(inventoryScript, "libs") == GameForms.DdLibsQuest);
            context.Check($"{suffix}: deviceName", context.StringProperty(inventoryScript, "deviceName") == name);
            context.Check($"{suffix}: deviceKey link", context.ObjectProperty(inventoryScript, "deviceKey") == soulKey);
            context.Check($"{suffix}: GooProtectionQuest link", context.ObjectProperty(inventoryScript, "GooProtectionQuest") == mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection")?.FormKey);
            context.Check($"{suffix}: NumberOfKeysNeeded", context.IntProperty(inventoryScript, "NumberOfKeysNeeded") == 1);
            context.Check($"{suffix}: DestroyOnRemove", context.BoolProperty(inventoryScript, "DestroyOnRemove") == false);
            context.Check($"{suffix}: KeyBreakChance", context.FloatProperty(inventoryScript, "KeyBreakChance") == 0f);
            context.Check($"{suffix}: LockJamChance", context.FloatProperty(inventoryScript, "LockJamChance") == 0f);
            context.Check($"{suffix}: LockAccessDifficulty", context.FloatProperty(inventoryScript, "LockAccessDifficulty") == 0f);
            context.Check($"{suffix}: LockPickEscapeChance", context.FloatProperty(inventoryScript, "LockPickEscapeChance") == 0f);
        }

        var renderedScript = context.Script(rendered, "GooBelt_BeltRenderScript");
        context.Check($"{suffix}: rendered VMAD script", renderedScript is not null);
        if (renderedScript is not null)
        {
            context.Check($"{suffix}: rendered deviceInventory link", context.ObjectProperty(renderedScript, "deviceInventory") == inventory.FormKey);
            context.Check($"{suffix}: rendered UD_DeviceKeyword", context.ObjectProperty(renderedScript, "UD_DeviceKeyword") == GameForms.ZadDeviousBelt);
            context.Check($"{suffix}: rendered RemovalToken", context.ObjectProperty(renderedScript, "RemovalToken") == removalToken);
            context.Check($"{suffix}: rendered zad_deviceKey", context.ObjectProperty(renderedScript, "zad_deviceKey") == soulKey);
            context.Check($"{suffix}: one Soul Lock", context.IntListProperty(renderedScript, "UD_LockList")?.SequenceEqual([0x7FE400]) == true);
            context.Check($"{suffix}: Soul Lock name", context.StringListProperty(renderedScript, "UD_LockNameList")?.SequenceEqual(["Soul Lock"]) == true);
            context.Check($"{suffix}: UD_Level", context.IntProperty(renderedScript, "UD_Level") == 1);
            context.Check($"{suffix}: UD_Cooldown", context.IntProperty(renderedScript, "UD_Cooldown") == 0);
            context.Check($"{suffix}: UD_CutChance", context.FloatProperty(renderedScript, "UD_CutChance") == 0f);
            context.Check($"{suffix}: UD_ResistPhysical", context.FloatProperty(renderedScript, "UD_ResistPhysical") == 0f);
            context.Check($"{suffix}: UD_ResistMagicka", context.FloatProperty(renderedScript, "UD_ResistMagicka") == 0f);
            context.Check($"{suffix}: UD_base_stat_drain", context.FloatProperty(renderedScript, "UD_base_stat_drain") == 0f);
            context.Check($"{suffix}: UD_durability_damage_base", context.FloatProperty(renderedScript, "UD_durability_damage_base") == 0f);
            context.Check($"{suffix}: UD_StruggleCritChance", context.IntProperty(renderedScript, "UD_StruggleCritChance") == 0);
            context.Check($"{suffix}: UD_StruggleCritDuration", context.FloatProperty(renderedScript, "UD_StruggleCritDuration") == 0f);
            context.Check($"{suffix}: UD_StruggleCritMul", context.FloatProperty(renderedScript, "UD_StruggleCritMul") == 0f);
        }
    }

    private static void VerifyInitQuest(VerificationContext context, FormKey removalToken)
    {
        var quest = context.Mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_InitQuest");
        context.Check("GooBelt_InitQuest exists", quest is not null);
        if (quest is null)
        {
            return;
        }

        context.Check("init quest is start-game enabled", quest.Flags.HasFlag(Quest.Flag.StartGameEnabled));
        context.Check("init quest runs once", quest.Flags.HasFlag(Quest.Flag.RunOnce));

        var script = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_InitScript");
        context.Check("init quest VMAD script", script is not null);
        context.Check("init quest RemovalToken", script is not null && context.ObjectProperty(script, "RemovalToken") == removalToken);
    }

    private static string RepoRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (Directory.Exists(Path.Combine(directory.FullName, "assets"))
                && Directory.Exists(Path.Combine(directory.FullName, "tools", "GooBelt.Records")))
            {
                return directory.FullName;
            }
        }

        return Directory.GetCurrentDirectory();
    }

    private static FormKey[] InventoryKeywords(FormKey removalToken, FormKey deviceKeyword) =>
    [
        GameForms.ArmorClothingKeyword,
        GameForms.VendorItemArmorKeyword,
        GameForms.SexLabNoStrip,
        GameForms.ZadInventoryDevice,
        GameForms.UdInventoryDevice,
        GameForms.ZadQuestItem,
        GameForms.ZadBlockGeneric,
        removalToken,
        deviceKeyword,
    ];

    private static FormKey[] RenderedKeywords(FormKey deviceKeyword) =>
    [
        GameForms.ArmorClothingKeyword,
        GameForms.VendorItemArmorKeyword,
        GameForms.SexLabNoStrip,
        GameForms.ZadDeviousBelt,
        GameForms.ZadLockable,
        GameForms.ZadQuestItem,
        GameForms.UdUnforgivingDevice,
        GameForms.ZadPlugAnal,
        GameForms.ZadPlugVaginal,
        GameForms.ZadPiercingsVaginal,
        deviceKeyword,
    ];

    private static FormKey[] BraRenderedKeywords(FormKey deviceKeyword) =>
    [
        GameForms.ArmorClothingKeyword,
        GameForms.VendorItemArmorKeyword,
        GameForms.SexLabNoStrip,
        GameForms.ZadDeviousBra,
        GameForms.ZadPiercingsNipple,
        GameForms.ZadLockable,
        GameForms.ZadQuestItem,
        GameForms.UdUnforgivingDevice,
        deviceKeyword,
    ];
}
