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
            VerifyVariant(context, suffix, name, latexArmature?.FormKey, removalToken.FormKey, deviceKeyword.FormKey, soulKey.FormKey, 0x00080C);
        }

        var braTextureSet = mod.TextureSets.SingleOrDefault(textureSet => textureSet.EditorID == "GooBelt_BraLatexBlackTS");
        VerifyBraLatexAssets(context, braTextureSet);
        var braArmature = mod.ArmorAddons.SingleOrDefault(addon => addon.EditorID == "GooBelt_BraLatexBlackAA");
        VerifyBraLatexArmature(context, braArmature, braTextureSet);
        context.Check("serialized bra ARMA model path includes Meshes/",
            File.ReadAllBytes(path).AsSpan().IndexOf(Encoding.UTF8.GetBytes(GameForms.LatexBraModel)) >= 0);
        VerifyDevice(context, GooSteelBra, braArmature?.FormKey, removalToken.FormKey, deviceKeyword.FormKey, soulKey.FormKey);
        VerifyWarded(context, removalToken.FormKey, deviceKeyword.FormKey, soulKey.FormKey);
        context.Check("serialized collar ARMA model path includes Meshes/",
            File.ReadAllBytes(path).AsSpan().IndexOf(Encoding.UTF8.GetBytes(GameForms.LatexCollarModel)) >= 0);

        VerifyNoDdCopies(context, path);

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
        // Mutagen only writes the QSDT log entry header when Flags is non-null, and every vanilla entry has one.
        context.Check("every quest log entry with text has log entry flags (QSDT)", mod.Quests.All(quest =>
            quest.Stages.All(stage => stage.LogEntries.All(entry => string.IsNullOrEmpty(entry.Entry?.String) || entry.Flags is not null))));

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
            (10, "A guard mentioned that Wylandriah, the court wizard in Riften, researches all manner of strange things. She might know something about the goo traps in the ruins."),
            (20, "Wylandriah told me the old Nords set goo traps in their burial sites. Her colleague Nicole planned to study the goo near Yngol Barrow and is likely still there."),
            (30, "I found Nicole's farmhouse, but she was away. Her journal describes a chastity belt infused with the goo that stops it from getting underneath, and her notes taught me how to craft it."),
            (40, "I'm wearing the Goo-Steel Chastity Belt and I have no key. Nicole should return to her farmhouse in a few days."),
            (50, "Nicole has returned to her farmhouse. I should talk to her about the belt."),
            (60, "Nicole wants to test the belt before she helps me, and made me eat Concentrated Black Goo."),
            (65, "The belt held the goo back. I should tell Nicole the test worked."),
            (70, "The test worked. Nicole can craft a Soul Key for a filled Black Soul Gem and 500 gold."),
            (100, "Nicole sold me a Soul Key. The soul inside it reassures the goo in the belt, letting the lock open."),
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
        context.Check("main quest BlackSoulGem is the filled Black Soul Gem (Skyrim 02E504)",
            mainScript is not null && context.ObjectProperty(mainScript, "BlackSoulGem") == new FormKey(GameForms.Skyrim, 0x02E504));
        context.Check("main quest ConcentratedGoo link", mainScript is not null && context.ObjectProperty(mainScript, "ConcentratedGoo") == GameForms.ConcentratedGoo);
        var gooResistantInventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Inventory");
        var gooResistantRendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Rendered");
        context.Check("main quest GooBeltInventory link", mainScript is not null && context.ObjectProperty(mainScript, "GooBeltInventory") == gooResistantInventory?.FormKey);
        context.Check("main quest GooBeltRendered link", mainScript is not null && context.ObjectProperty(mainScript, "GooBeltRendered") == gooResistantRendered?.FormKey);
        context.Check("main quest recipe global link", mainScript is not null && context.ObjectProperty(mainScript, "BeltRecipeUnlocked") == recipeUnlocked?.FormKey);
        context.Check("main quest bra recipe global link", mainScript is not null && context.ObjectProperty(mainScript, "BraRecipeUnlocked") == braRecipeUnlocked?.FormKey);
        context.Check("old warding belts are gone",
            !mod.Armors.Any(armor => armor.EditorID is "GooBelt_LesserWarding_Inventory" or "GooBelt_LesserWarding_Rendered"
                or "GooBelt_GreaterWarding_Inventory" or "GooBelt_GreaterWarding_Rendered"));
        context.Check("main quest has no warding belt links",
            mainScript is not null && mainScript.Properties.All(property => !property.Name.Contains("Warding", StringComparison.Ordinal)));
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
        context.Check("Nicole has the Dawnguard spells (Sun Fire, Vampire's Bane)",
            Npcs.Spells.Count(spell => spell.ModKey == GameForms.Dawnguard) == 2
            && nicole?.ActorEffect?.Count(link => link.FormKey.ModKey == GameForms.Dawnguard) == 2);
        context.Check("Nicole has the Dragonborn spells (Poison Rune, Ash Shell, Seeker, Ash Spawn)",
            Npcs.Spells.Count(spell => spell.ModKey == GameForms.Dragonborn) == 4
            && nicole?.ActorEffect?.Count(link => link.FormKey.ModKey == GameForms.Dragonborn) == 4);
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
        context.Check("latex diffuse path", string.Equals(textureSet.Diffuse?.GivenPath, @"devious\devices\Naaitsab\lustrous\beltPadded_ls_black_d.dds", StringComparison.Ordinal));
        context.Check("latex normal path", string.Equals(textureSet.NormalOrGloss?.GivenPath, @"devious\devices\Naaitsab\lustrous\beltPadded_ls_n.dds", StringComparison.Ordinal));
        context.Check("latex environment mask path", string.Equals(textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath, @"devious\devices\Naaitsab\lustrous\beltPadded_ls_em.dds", StringComparison.Ordinal));
        context.Check("latex environment path", string.Equals(textureSet.Environment?.GivenPath, @"devious\cubemaps\zad_chitin_e.dds", StringComparison.Ordinal));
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
        context.Check("bra latex diffuse path", string.Equals(textureSet.Diffuse?.GivenPath, @"devious\devices\Naaitsab\lustrous\braPadded_ls_black_d.dds", StringComparison.Ordinal));
        context.Check("bra latex normal path", string.Equals(textureSet.NormalOrGloss?.GivenPath, @"devious\devices\Naaitsab\lustrous\braPadded_ls_n.dds", StringComparison.Ordinal));
        context.Check("bra latex environment mask path", string.Equals(textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath, @"devious\devices\Naaitsab\lustrous\braPadded_ls_em.dds", StringComparison.Ordinal));
        context.Check("bra latex environment path", string.Equals(textureSet.Environment?.GivenPath, @"devious\cubemaps\zad_chitin_e.dds", StringComparison.Ordinal));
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

    // DD's own Lustrous inventory ARMOs retexture their _go meshes with world-model alternate
    // textures (MO2S/MO4S); the entries below were read from the DD records, so these are
    // independent of the builder. Each entry is "name@index" and must be on both genders.
    private const string DdBeltGroundModel = @"Devious\Devices\beltPadded_go.nif";
    private static readonly string[] DdBeltWorldAlternates = ["beltPadded002_geo:1@1", "beltPadded002_geo:2@0"];

    private static void VerifyWorldModel(
        VerificationContext context,
        string label,
        Armor armor,
        string path,
        string[] alternates,
        uint textureSetId)
    {
        var textureSet = new FormKey(GameForms.GooBelt, textureSetId);
        foreach (var (gender, model) in new[] { ("male", armor.WorldModel?.Male?.Model), ("female", armor.WorldModel?.Female?.Model) })
        {
            context.Check($"{label} {gender} world model is DD's {path}", model?.File.GivenPath == path);
            context.Check($"{label} {gender} world model alternate textures (name@index)",
                model?.AlternateTextures is not null
                && model.AlternateTextures.Select(texture => $"{texture.Name}@{texture.Index}").OrderBy(entry => entry, StringComparer.Ordinal)
                    .SequenceEqual(alternates.OrderBy(entry => entry, StringComparer.Ordinal)));
            context.Check($"{label} {gender} world model alternates use texture set {textureSetId:X6}",
                model?.AlternateTextures is { Count: > 0 } && model.AlternateTextures.All(texture => texture.NewTexture.FormKey == textureSet));
        }
    }

    private static readonly DeviceExpectation GooSteelBra = new(
        "bra",
        "GooBelt_GooSteelBra",
        "Goo-Steel Chastity Bra",
        "A goo-steel chastity bra, softening the metal and making it skin tight, stopping any goo from entering under it and blocking nipple piercings.",
        @"Devious\Devices\braPadded_go.nif",
        ["braPadded002@0"],
        0x00085A,
        GameForms.ZadDeviousBra,
        (BipedObjectFlag)0x04000000,
        "GooBelt_BraRenderScript",
        BraRenderedKeywords());

    private static readonly DeviceExpectation WardedBra = new(
        "warded bra",
        "GooBelt_WardedBra",
        "Warded Goo-Steel Chastity Bra",
        "A goo-steel chastity bra engraved with fire-orange runes, its metal soft and skin tight, stopping any goo from entering under it and blocking nipple piercings.",
        @"Devious\Devices\braPadded_go.nif",
        ["braPadded002@0"],
        0x000867,
        GameForms.ZadDeviousBra,
        (BipedObjectFlag)0x04000000,
        "GooBelt_BraRenderScript",
        BraRenderedKeywords());

    private static readonly DeviceExpectation WardedCollar = new(
        "warded collar",
        "GooBelt_WardedCollar",
        "Warded Goo-Steel Chastity Collar",
        "A goo-steel collar engraved with fire-orange runes, its metal soft and skin tight.",
        @"Devious\Devices\cuffsPaddedCollar_go.nif",
        ["cuffsPaddedCollar002@0"],
        0x000869,
        GameForms.ZadDeviousCollar,
        (BipedObjectFlag)0x8000,
        "GooBelt_CollarRenderScript",
        CollarRenderedKeywords());

    private static readonly DeviceExpectation WardedArmCuffs = new(
        "warded arm cuffs",
        "GooBelt_WardedArmCuffs",
        "Warded Goo-Steel Cuffs (Arms)",
        "Goo-steel cuffs engraved with fire-orange runes, their metal soft and skin tight.",
        @"Devious\Devices\cuffsPaddedArms_go.nif",
        ["cuffsPaddedArms002@0"],
        0x000870,
        GameForms.ZadDeviousArmCuffs,
        (BipedObjectFlag)0x20000000,
        "GooBelt_CuffsRenderScript",
        CuffsRenderedKeywords(GameForms.ZadDeviousArmCuffs));

    private static readonly DeviceExpectation WardedLegCuffs = new(
        "warded leg cuffs",
        "GooBelt_WardedLegCuffs",
        "Warded Goo-Steel Cuffs (Legs)",
        "Goo-steel cuffs engraved with fire-orange runes, their metal soft and skin tight.",
        @"Devious\Devices\cuffsPaddedLegs_go.nif",
        ["cuffsPaddedLegs002@0"],
        0x000872,
        GameForms.ZadDeviousLegCuffs,
        (BipedObjectFlag)0x00800000,
        "GooBelt_CuffsRenderScript",
        CuffsRenderedKeywords(GameForms.ZadDeviousLegCuffs));

    private sealed record WardedArt(
        string Label,
        string TextureSetEditorId,
        uint TextureSetId,
        string ArmatureEditorId,
        uint ArmatureId,
        string[] TexturePaths,
        string ArmatureModel,
        string[] AlternateTextures);

    private static void VerifyWarded(VerificationContext context, FormKey removalToken, FormKey deviceKeyword, FormKey soulKey)
    {
        var mod = context.Mod;

        // Texture paths in the order diffuse, normal, environment mask, environment.
        var beltArt = new WardedArt(
            "warded belt", "GooBelt_WardedBeltTS", 0x000865, "GooBelt_WardedBeltAA", 0x000866,
            [@"goobelt\warded1\belt_wards_d.dds", @"goobelt\warded1\belt_wards_n.dds", @"goobelt\warded1\belt_wards_em.dds", @"devious\cubemaps\zad_chitin_e.dds"],
            GameForms.LatexBeltModel, ["beltPadded:1@1", "beltPadded:2@0"]);
        var braArt = new WardedArt(
            "warded bra", "GooBelt_WardedBraTS", 0x000867, "GooBelt_WardedBraAA", 0x000868,
            [@"goobelt\warded1\bra_wards_d.dds", @"goobelt\warded1\bra_wards_n.dds", @"goobelt\warded1\bra_wards_em.dds", @"devious\cubemaps\zad_chitin_e.dds"],
            GameForms.LatexBraModel, ["braPadded@0"]);
        var collarArt = new WardedArt(
            "warded collar", "GooBelt_WardedCollarTS", 0x000869, "GooBelt_WardedCollarAA", 0x00086A,
            [@"goobelt\warded1\collar_ward_d.dds", @"goobelt\warded1\collar_ward_n.dds", @"goobelt\warded1\collar_ward_em.dds", @"devious\cubemaps\zad_chitin_e.dds"],
            GameForms.LatexCollarModel, ["cuffsPaddedCollar@0"]);

        var armCuffsArt = new WardedArt(
            "warded arm cuffs", "GooBelt_WardedArmCuffsTS", 0x000870, "GooBelt_WardedArmCuffsAA", 0x000871,
            [@"goobelt\warded1\armcuffs_ward_d.dds", @"goobelt\warded1\armcuffs_ward_n.dds", @"goobelt\warded1\armcuffs_ward_em.dds", @"devious\cubemaps\zad_chitin_e.dds"],
            GameForms.LatexArmCuffsModel, ["cuffsPaddedArms@0"]);
        var legCuffsArt = new WardedArt(
            "warded leg cuffs", "GooBelt_WardedLegCuffsTS", 0x000872, "GooBelt_WardedLegCuffsAA", 0x000873,
            [@"goobelt\warded1\legcuffs_ward_d.dds", @"goobelt\warded1\legcuffs_ward_n.dds", @"goobelt\warded1\legcuffs_ward_em.dds", @"devious\cubemaps\zad_chitin_e.dds"],
            GameForms.LatexLegCuffsModel, ["cuffsPaddedLegs@0"]);

        var beltArmature = VerifyWardedArt(context, beltArt);
        var braArmature = VerifyWardedArt(context, braArt);
        var collarArmature = VerifyWardedArt(context, collarArt);
        var armCuffsArmature = VerifyWardedArt(context, armCuffsArt);
        var legCuffsArmature = VerifyWardedArt(context, legCuffsArt);

        var gooSteelBeltArmature = mod.ArmorAddons.SingleOrDefault(addon => addon.EditorID == "GooBelt_LatexBlackAA");
        // The belt reuses the Goo-Steel belt checks; it differs only in its name and the missing GooProtectionQuest.
        VerifyVariant(context, "WardedBelt", "Warded Goo-Steel Chastity Belt", beltArmature?.FormKey, removalToken, deviceKeyword, soulKey, 0x000865, hasGooProtectionQuest: false);
        context.Check("warded belt inventory description",
            mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_WardedBelt_Inventory")?.Description?.String
            == "A goo-steel chastity belt engraved with fire-orange runes, its metal soft and skin tight, stopping any goo from entering under the belt and blocking plugs and piercings.");
        VerifyDevice(context, WardedBra, braArmature?.FormKey, removalToken, deviceKeyword, soulKey);
        VerifyDevice(context, WardedCollar, collarArmature?.FormKey, removalToken, deviceKeyword, soulKey);
        VerifyDevice(context, WardedArmCuffs, armCuffsArmature?.FormKey, removalToken, deviceKeyword, soulKey);
        VerifyDevice(context, WardedLegCuffs, legCuffsArmature?.FormKey, removalToken, deviceKeyword, soulKey);
        context.Check("warded belt has its own armature, distinct from Goo-Steel", beltArmature is not null && beltArmature.FormKey != gooSteelBeltArmature?.FormKey);

        // Only the belt keeps GooProtectionQuest on the Goo-Steel inventory; every Warded inventory omits it.
        foreach (var editorId in new[] { "GooBelt_WardedBelt_Inventory", "GooBelt_WardedBra_Inventory", "GooBelt_WardedCollar_Inventory", "GooBelt_WardedArmCuffs_Inventory", "GooBelt_WardedLegCuffs_Inventory" })
        {
            var script = mod.Armors.SingleOrDefault(armor => armor.EditorID == editorId)?.VirtualMachineAdapter?.Scripts
                .SingleOrDefault(candidate => candidate.Name == "GooBelt_EquipScript");
            context.Check($"{editorId} has no GooProtectionQuest property",
                script is not null && script.Properties.All(property => property.Name != "GooProtectionQuest"));
        }

        VerifyLockoutWiring(context);

        var gooSteelBelt = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Inventory");
        var gooSteelScript = gooSteelBelt?.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_EquipScript");
        context.Check("Goo-Steel belt still has GooProtectionQuest",
            gooSteelScript is not null && context.ObjectProperty(gooSteelScript, "GooProtectionQuest") == FormIds.GooProtectionQuest);

        // The collar and cuffs block nothing, so none of the belt, bra, plug or piercing keywords may leak onto them.
        foreach (var (pieceLabel, pieceEditorId) in new[]
        {
            ("collar", "GooBelt_WardedCollar_Rendered"),
            ("arm cuffs", "GooBelt_WardedArmCuffs_Rendered"),
            ("leg cuffs", "GooBelt_WardedLegCuffs_Rendered"),
        })
        {
            var pieceRendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == pieceEditorId);
            if (pieceRendered is null)
            {
                continue;
            }

            foreach (var (name, keyword) in new[]
            {
                ("ZadDeviousBelt", GameForms.ZadDeviousBelt),
                ("ZadDeviousBra", GameForms.ZadDeviousBra),
                ("ZadPlugAnal", GameForms.ZadPlugAnal),
                ("ZadPlugVaginal", GameForms.ZadPlugVaginal),
                ("ZadPiercingsVaginal", GameForms.ZadPiercingsVaginal),
                ("ZadPiercingsNipple", GameForms.ZadPiercingsNipple),
            })
            {
                context.Check($"warded {pieceLabel} rendered does not carry {name}", !context.HasKeyword(pieceRendered, keyword));
            }
        }

        var wardedKeys = mod.Armors
            .Where(armor => armor.EditorID?.StartsWith("GooBelt_Warded", StringComparison.Ordinal) == true)
            .Select(armor => armor.FormKey)
            .ToHashSet();
        context.Check("ten Warded armors exist", wardedKeys.Count == 10);
        VerifyWardedRecipes(context);

        VerifyWardedMonitor(context);

        var gooSteelDiffuses = new[] { @"devious\devices\Naaitsab\lustrous\beltPadded_ls_black_d.dds", @"devious\devices\Naaitsab\lustrous\braPadded_ls_black_d.dds" };
        var wardedDiffuses = new[] { beltArt, braArt, collarArt, armCuffsArt, legCuffsArt }.Select(art => art.TexturePaths[0]).ToList();
        context.Check("Warded diffuse paths are unique and not shared with Goo-Steel",
            wardedDiffuses.Distinct(StringComparer.OrdinalIgnoreCase).Count() == wardedDiffuses.Count
            && !wardedDiffuses.Intersect(gooSteelDiffuses, StringComparer.OrdinalIgnoreCase).Any());

    }

    // Exactly five Warded recipes: each makes one Warded inventory item from its Steel (Padded)
    // base, Concentrated Black Goo and a filled Black Soul Gem, gated by GooBelt_WardedRecipesUnlocked.
    // Expectations are written out independently of the builder.
    private static void VerifyWardedRecipes(VerificationContext context)
    {
        var mod = context.Mod;
        var filledGem = new FormKey(GameForms.Skyrim, 0x02E504);
        var integration = GameForms.DeviousIntegration;
        var expected = new (string RecipeId, string CreatedId, FormKey Base)[]
        {
            ("GooBelt_Recipe_WardedBelt", "GooBelt_WardedBelt_Inventory", new FormKey(integration, 0x009A7B)),
            ("GooBelt_Recipe_WardedBra", "GooBelt_WardedBra_Inventory", new FormKey(integration, 0x01775A)),
            ("GooBelt_Recipe_WardedCollar", "GooBelt_WardedCollar_Inventory", new FormKey(integration, 0x01775C)),
            ("GooBelt_Recipe_WardedArmCuffs", "GooBelt_WardedArmCuffs_Inventory", new FormKey(integration, 0x01775B)),
            ("GooBelt_Recipe_WardedLegCuffs", "GooBelt_WardedLegCuffs_Inventory", new FormKey(integration, 0x01775D)),
        };

        var unlocked = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_WardedRecipesUnlocked");
        context.Check("Warded recipes global exists", unlocked is not null);
        context.Check("Warded recipes global is an int that defaults to 0", unlocked is IGlobalIntGetter { Data: 0 });

        var wardedKeys = mod.Armors
            .Where(armor => armor.EditorID?.StartsWith("GooBelt_Warded", StringComparison.Ordinal) == true)
            .Select(armor => armor.FormKey)
            .ToHashSet();
        context.Check("exactly five recipes create a Warded item",
            mod.ConstructibleObjects.Count(recipe => wardedKeys.Contains(recipe.CreatedObject.FormKey)) == 5);
        context.Check("no recipe uses a Warded item as an ingredient",
            mod.ConstructibleObjects.All(recipe => recipe.Items?.All(entry => !wardedKeys.Contains(entry.Item.Item.FormKey)) != false));

        foreach (var (recipeId, createdId, baseItem) in expected)
        {
            var recipe = mod.ConstructibleObjects.SingleOrDefault(candidate => candidate.EditorID == recipeId);
            var created = mod.Armors.SingleOrDefault(armor => armor.EditorID == createdId);
            context.Check($"{recipeId} exists", recipe is not null);
            if (recipe is null)
            {
                continue;
            }

            context.Check($"{recipeId} creates {createdId}", created is not null && recipe.CreatedObject.FormKey == created.FormKey);
            context.Check($"{recipeId} workbench is the forge", recipe.WorkbenchKeyword.FormKey == GameForms.CraftingSmithingForge);
            context.Check($"{recipeId} creates one item", recipe.CreatedObjectCount == 1);
            context.Check($"{recipeId} has exactly three ingredients", recipe.Items?.Count == 3);
            context.Check($"{recipeId} uses one Steel (Padded) base", context.HasItem(recipe, baseItem, 1));
            context.Check($"{recipeId} uses one Concentrated Goo", context.HasItem(recipe, GameForms.ConcentratedGoo, 1));
            context.Check($"{recipeId} uses one filled Black Soul Gem", context.HasItem(recipe, filledGem, 1));
            context.Check($"{recipeId} has exactly one condition, GooBelt_WardedRecipesUnlocked == 1",
                recipe.Conditions.Count == 1
                && recipe.Conditions[0] is ConditionFloat { CompareOperator: CompareOperator.EqualTo, ComparisonValue: 1 } condition
                && condition.Data is GetGlobalValueConditionData global
                && global.Global.Link.FormKey == unlocked?.FormKey);
        }
    }

    // The removal lockout is wired only on the Warded records; the Goo-Steel pair must have none of it.
    private static void VerifyLockoutWiring(VerificationContext context)
    {
        var mod = context.Mod;

        IReadOnlyList<FormKey>? Keywords(ScriptEntry script, string name) =>
            script.Properties.OfType<ScriptObjectListProperty>().SingleOrDefault(property => property.Name == name)
                ?.Objects.Select(entry => entry.Object.FormKey).ToList();

        var wardedInventories = new (string EditorId, FormKey[]? Keywords)[]
        {
            ("GooBelt_WardedBelt_Inventory", [GameForms.ZadPlugAnal, GameForms.ZadPlugVaginal, GameForms.ZadPiercingsVaginal]),
            ("GooBelt_WardedBra_Inventory", [GameForms.ZadPiercingsNipple]),
            ("GooBelt_WardedCollar_Inventory", null),
            ("GooBelt_WardedArmCuffs_Inventory", null),
            ("GooBelt_WardedLegCuffs_Inventory", null),
        };
        foreach (var (editorId, expected) in wardedInventories)
        {
            var script = mod.Armors.SingleOrDefault(armor => armor.EditorID == editorId)?.VirtualMachineAdapter?.Scripts
                .SingleOrDefault(candidate => candidate.Name == "GooBelt_EquipScript");
            if (script is null)
            {
                context.Check($"{editorId} has an equip script", false);
                continue;
            }

            if (expected is null)
            {
                // The collar and cuffs obey the lockout but can never start one.
                context.Check($"{editorId} has no lockout keywords", Keywords(script, "WardedLockoutKeywords") is null);
                context.Check($"{editorId} has no WardedMonitor", context.ObjectProperty(script, "WardedMonitor") is null);
                continue;
            }

            context.Check($"{editorId} WardedMonitor link", context.ObjectProperty(script, "WardedMonitor") == FormIds.WardedMonitor);
            context.Check($"{editorId} lockout keywords", Keywords(script, "WardedLockoutKeywords")?.SequenceEqual(expected) == true);
        }

        var gooSteelInventories = new[] { "GooBelt_GooResistant_Inventory", "GooBelt_GooSteelBra_Inventory" };
        foreach (var editorId in gooSteelInventories)
        {
            var script = mod.Armors.SingleOrDefault(armor => armor.EditorID == editorId)?.VirtualMachineAdapter?.Scripts
                .SingleOrDefault(candidate => candidate.Name == "GooBelt_EquipScript");
            context.Check($"{editorId} has no lockout properties",
                script is not null && script.Properties.All(property => property.Name is not ("WardedMonitor" or "WardedLockoutKeywords")));
        }

        var wardedRendered = new[]
        {
            "GooBelt_WardedBelt_Rendered", "GooBelt_WardedBra_Rendered", "GooBelt_WardedCollar_Rendered",
            "GooBelt_WardedArmCuffs_Rendered", "GooBelt_WardedLegCuffs_Rendered",
        };
        var gooSteelRendered = new[] { "GooBelt_GooResistant_Rendered", "GooBelt_GooSteelBra_Rendered" };
        var renderScripts = new[] { "GooBelt_BeltRenderScript", "GooBelt_BraRenderScript", "GooBelt_CollarRenderScript", "GooBelt_CuffsRenderScript" };
        foreach (var armor in mod.Armors.Where(armor => armor.EditorID is not null && armor.EditorID.EndsWith("_Rendered", StringComparison.Ordinal)))
        {
            var script = armor.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => renderScripts.Contains(candidate.Name));
            var obeys = script is null ? null : context.BoolProperty(script, "ObeysWardedLockout");
            if (wardedRendered.Contains(armor.EditorID))
            {
                context.Check($"{armor.EditorID} obeys the Warded lockout", obeys == true);
            }
            else if (gooSteelRendered.Contains(armor.EditorID))
            {
                context.Check($"{armor.EditorID} does not obey the Warded lockout", script is not null && obeys is null or false);
            }
        }

        context.Check("ObeysWardedLockout is true on exactly the five Warded rendered records",
            mod.Armors.Count(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => context.BoolProperty(script, "ObeysWardedLockout") == true) == true) == 5);
    }

    private static void VerifyWardedMonitor(VerificationContext context)
    {
        var mod = context.Mod;
        var quest = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_WardedMonitor");
        context.Check("warded monitor quest exists", quest is not null);
        if (quest is null)
        {
            return;
        }

        context.Check("warded monitor is start-game enabled", quest.Flags.HasFlag(Quest.Flag.StartGameEnabled));
        context.Check("warded monitor is hidden", quest.Type == Quest.TypeEnum.None);
        context.Check("warded monitor has no stages or objectives", quest.Stages.Count == 0 && quest.Objectives.Count == 0);
        context.Check("warded monitor has exactly two aliases (ID 2 retired in 0.3.69)", quest.Aliases.Count == 2 && quest.NextAliasID == 3);

        var player = quest.Aliases.SingleOrDefault(alias => alias.ID == 0);
        context.Check("warded monitor alias 0 is Player forced to PlayerRef",
            player?.Name == "Player" && player.ForcedReference.FormKey == GameForms.PlayerRef);
        var charm = quest.Aliases.SingleOrDefault(alias => alias.ID == 1);
        context.Check("warded monitor alias 1 is WardCharm", charm?.Name == "WardCharm");
        context.Check("warded monitor charm alias is empty", charm is not null && charm.ForcedReference.IsNull && charm.UniqueActor.IsNull);
        context.Check("warded monitor charm alias is optional, quest object and reusable",
            charm?.Flags is { } flags
            && flags.HasFlag(QuestAlias.Flag.Optional)
            && flags.HasFlag(QuestAlias.Flag.QuestObject)
            && flags.HasFlag(QuestAlias.Flag.AllowReuseInQuest));

        var script = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_WardedMonitorScript");
        context.Check("warded monitor script exists", script is not null);
        if (script is not null)
        {
            var aliasProperty = script.Properties.OfType<ScriptObjectProperty>().SingleOrDefault(property => property.Name == "WardCharmAlias");
            context.Check("warded monitor WardCharmAlias is bound to alias 1",
                aliasProperty is not null && aliasProperty.Object.FormKey == quest.FormKey && aliasProperty.Alias == 1);
            context.Check("warded monitor WardedBeltRendered link", context.ObjectProperty(script, "WardedBeltRendered") == FormIds.WardedBeltRendered);
            context.Check("warded monitor WardedBraRendered link", context.ObjectProperty(script, "WardedBraRendered") == FormIds.WardedBraRendered);
            context.Check("warded monitor WardedCollarRendered link", context.ObjectProperty(script, "WardedCollarRendered") == FormIds.WardedCollarRendered);
            context.Check("warded monitor WardedArmCuffsRendered link", context.ObjectProperty(script, "WardedArmCuffsRendered") == FormIds.WardedArmCuffsRendered);
            context.Check("warded monitor WardedLegCuffsRendered link", context.ObjectProperty(script, "WardedLegCuffsRendered") == FormIds.WardedLegCuffsRendered);
            context.Check("warded monitor libs link", context.ObjectProperty(script, "libs") == GameForms.DdLibsQuest);
            context.Check("warded monitor EvolvingBeltRendered link", context.ObjectProperty(script, "EvolvingBeltRendered") == FormIds.EvolvingBeltRendered);
            context.Check("warded monitor GooBeltDeviceKeyword link", context.ObjectProperty(script, "GooBeltDeviceKeyword") == FormIds.DeviceKeyword);
        }

        var aliasScript = quest.VirtualMachineAdapter?.Aliases.SingleOrDefault(candidate => candidate.Property.Alias == 0);
        context.Check("warded monitor Player alias script",
            aliasScript is not null
            && aliasScript.Property.Object.FormKey == quest.FormKey
            && aliasScript.Scripts.Count == 1
            && aliasScript.Scripts[0].Name == "GooBelt_WardedPlayerAlias");
        context.Check("warded monitor has no other alias scripts", quest.VirtualMachineAdapter?.Aliases.Count == 1);
        context.Check("Devious Curses is not a master of the warded monitor",
            !mod.ModHeader.MasterReferences.Any(reference => reference.Master == GameForms.DeviousCurses));
    }

    // Verifies one Warded texture set and its ARMA; returns the ARMA so the caller can check the ARMO link.
    private static ArmorAddon? VerifyWardedArt(VerificationContext context, WardedArt art)
    {
        var mod = context.Mod;
        var textureSet = mod.TextureSets.SingleOrDefault(candidate => candidate.EditorID == art.TextureSetEditorId);
        var armature = mod.ArmorAddons.SingleOrDefault(candidate => candidate.EditorID == art.ArmatureEditorId);
        context.Check($"{art.Label} texture set exists", textureSet is not null);
        context.Check($"{art.Label} armature exists", armature is not null);
        if (textureSet is not null)
        {
            context.Check($"{art.Label} texture set uses fixed FormID", textureSet.FormKey == new FormKey(GameForms.GooBelt, art.TextureSetId));
            context.Check($"{art.Label} texture-set flags", textureSet.Flags == (TextureSet.Flag)0);
            var actualPaths = new[]
            {
                textureSet.Diffuse?.GivenPath,
                textureSet.NormalOrGloss?.GivenPath,
                textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath,
                textureSet.Environment?.GivenPath,
            };
            foreach (var (label, expectedPath, actualPath) in new[] { "diffuse", "normal", "environment mask", "environment" }
                .Select((label, index) => (label, art.TexturePaths[index], actualPaths[index])))
            {
                context.Check($"{art.Label} {label} path", string.Equals(actualPath, expectedPath, StringComparison.Ordinal));
                context.Check($"{art.Label} {label} is relative to Textures (no textures\\ prefix, no forward slashes)",
                    actualPath is not null
                    && !actualPath.StartsWith("textures", StringComparison.OrdinalIgnoreCase)
                    && !actualPath.Contains('/'));
            }
        }

        if (armature is not null)
        {
            context.Check($"{art.Label} armature uses fixed FormID", armature.FormKey == new FormKey(GameForms.GooBelt, art.ArmatureId));
            context.Check($"{art.Label} armature uses the DD mesh", armature.WorldModel?.Female?.File?.GivenPath == art.ArmatureModel);
            context.Check($"{art.Label} armature is female-only", armature.WorldModel?.Male?.File is null);
            context.Check($"{art.Label} armature has no SkinTexture", armature.SkinTexture?.Female is null && armature.SkinTexture?.Male is null);
            context.Check($"{art.Label} armature race", armature.Race.FormKey == GameForms.DefaultRace);
            context.Check($"{art.Label} armature additional races stay within known masters",
                armature.AdditionalRaces.All(race => GameForms.Masters.Contains(race.FormKey.ModKey)));
            context.Check($"{art.Label} armature keeps the source additional races", armature.AdditionalRaces.Count > 0);
            var alternates = armature.WorldModel?.Female?.AlternateTextures;
            context.Check($"{art.Label} armature alternate textures (name@index)",
                alternates is not null && alternates.Select(texture => $"{texture.Name}@{texture.Index}").OrderBy(name => name, StringComparer.Ordinal)
                    .SequenceEqual(art.AlternateTextures.OrderBy(name => name, StringComparer.Ordinal)));
            context.Check($"{art.Label} armature alternate textures all use the {art.Label} texture set",
                textureSet is not null && alternates is not null && alternates.All(texture => texture.NewTexture.FormKey == textureSet.FormKey));
        }

        return armature;
    }

    // Expectations are written out here rather than read from DeviceCatalog so the verifier
    // checks the generated ESP against an independent statement of the intended records.
    private sealed record DeviceExpectation(
        string Label,
        string EditorIdPrefix,
        string Name,
        string Description,
        string Model,
        string[] WorldAlternates,
        uint TextureSetId,
        FormKey DeviousKeyword,
        BipedObjectFlag RenderedSlot,
        string RenderScript,
        FormKey[] RenderedKeywords);

    // Shared by the bra and collar variants (Goo-Steel and Warded).
    private static void VerifyDevice(
        VerificationContext context,
        DeviceExpectation expected,
        FormKey? armature,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey)
    {
        var mod = context.Mod;
        var label = expected.Label;
        var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{expected.EditorIdPrefix}_Inventory");
        var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{expected.EditorIdPrefix}_Rendered");
        context.Check($"{label} inventory exists", inventory is not null);
        context.Check($"{label} rendered exists", rendered is not null);
        if (inventory is null || rendered is null)
        {
            return;
        }

        context.Check($"{label} inventory name", inventory.Name?.String == expected.Name);
        context.Check($"{label} inventory description", inventory.Description?.String == expected.Description);
        VerifyWorldModel(context, $"{label} inventory", inventory, expected.Model, expected.WorldAlternates, expected.TextureSetId);
        VerifyWorldModel(context, $"{label} rendered", rendered, expected.Model, expected.WorldAlternates, expected.TextureSetId);
        context.Check($"{label} inventory value and weight", inventory.Value == 250 && inventory.Weight == 1.5f);
        context.Check($"{label} rendered value and weight", rendered.Value == 275 && rendered.Weight == 5f);
        context.Check($"{label} inventory body slot", inventory.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0);
        context.Check($"{label} rendered body slot", rendered.BodyTemplate?.FirstPersonFlags == expected.RenderedSlot);
        context.Check($"{label} rendered armature", armature is not null && rendered.Armature is { Count: 1 } && rendered.Armature[0].FormKey == armature.Value);

        foreach (var keyword in InventoryKeywords(removalToken, deviceKeyword))
        {
            context.Check($"{label} inventory keyword {keyword}", context.HasKeyword(inventory, keyword));
        }

        foreach (var keyword in expected.RenderedKeywords.Append(deviceKeyword).ToArray())
        {
            context.Check($"{label} rendered keyword {keyword}", context.HasKeyword(rendered, keyword));
        }

        context.Check($"{label} rendered keyword count", rendered.Keywords?.Count == expected.RenderedKeywords.Append(deviceKeyword).ToArray().Length);
        context.Check($"{label} rendered has no plug or genital-piercing keywords",
            !context.HasKeyword(rendered, GameForms.ZadPlugAnal)
            && !context.HasKeyword(rendered, GameForms.ZadPlugVaginal)
            && !context.HasKeyword(rendered, GameForms.ZadPiercingsVaginal));

        var inventoryScript = context.Script(inventory, "GooBelt_EquipScript");
        context.Check($"{label} inventory VMAD script", inventoryScript is not null);
        if (inventoryScript is not null)
        {
            context.Check($"{label} deviceInventory link", context.ObjectProperty(inventoryScript, "deviceInventory") == inventory.FormKey);
            context.Check($"{label} deviceRendered link", context.ObjectProperty(inventoryScript, "deviceRendered") == rendered.FormKey);
            context.Check($"{label} zad_DeviousDevice link", context.ObjectProperty(inventoryScript, "zad_DeviousDevice") == expected.DeviousKeyword);
            context.Check($"{label} libs link", context.ObjectProperty(inventoryScript, "libs") == GameForms.DdLibsQuest);
            context.Check($"{label} deviceName", context.StringProperty(inventoryScript, "deviceName") == expected.Name);
            context.Check($"{label} deviceKey link", context.ObjectProperty(inventoryScript, "deviceKey") == soulKey);
            context.Check($"{label} inventory has no GooProtectionQuest link", context.ObjectProperty(inventoryScript, "GooProtectionQuest") is null);
            context.Check($"{label} NumberOfKeysNeeded", context.IntProperty(inventoryScript, "NumberOfKeysNeeded") == 1);
            context.Check($"{label} DestroyOnRemove", context.BoolProperty(inventoryScript, "DestroyOnRemove") == false);
            context.Check($"{label} KeyBreakChance", context.FloatProperty(inventoryScript, "KeyBreakChance") == 0f);
            context.Check($"{label} LockJamChance", context.FloatProperty(inventoryScript, "LockJamChance") == 0f);
            context.Check($"{label} LockAccessDifficulty", context.FloatProperty(inventoryScript, "LockAccessDifficulty") == 0f);
            context.Check($"{label} LockPickEscapeChance", context.FloatProperty(inventoryScript, "LockPickEscapeChance") == 0f);
        }

        var renderedScript = context.Script(rendered, expected.RenderScript);
        context.Check($"{label} rendered VMAD script", renderedScript is not null);
        if (renderedScript is not null)
        {
            context.Check($"{label} rendered deviceInventory link", context.ObjectProperty(renderedScript, "deviceInventory") == inventory.FormKey);
            context.Check($"{label} rendered UD_DeviceKeyword", context.ObjectProperty(renderedScript, "UD_DeviceKeyword") == expected.DeviousKeyword);
            context.Check($"{label} rendered RemovalToken", context.ObjectProperty(renderedScript, "RemovalToken") == removalToken);
            context.Check($"{label} rendered zad_deviceKey", context.ObjectProperty(renderedScript, "zad_deviceKey") == soulKey);
            context.Check($"{label} one Soul Lock", context.IntListProperty(renderedScript, "UD_LockList")?.SequenceEqual([0x7FE400]) == true);
            context.Check($"{label} Soul Lock name", context.StringListProperty(renderedScript, "UD_LockNameList")?.SequenceEqual(["Soul Lock"]) == true);
            context.Check($"{label} UD_Level", context.IntProperty(renderedScript, "UD_Level") == 1);
            context.Check($"{label} UD_Cooldown", context.IntProperty(renderedScript, "UD_Cooldown") == 0);
            context.Check($"{label} UD_CutChance", context.FloatProperty(renderedScript, "UD_CutChance") == 0f);
            context.Check($"{label} UD_ResistPhysical", context.FloatProperty(renderedScript, "UD_ResistPhysical") == 0f);
            context.Check($"{label} UD_ResistMagicka", context.FloatProperty(renderedScript, "UD_ResistMagicka") == 0f);
            context.Check($"{label} UD_base_stat_drain", context.FloatProperty(renderedScript, "UD_base_stat_drain") == 0f);
            context.Check($"{label} UD_durability_damage_base", context.FloatProperty(renderedScript, "UD_durability_damage_base") == 0f);
            context.Check($"{label} UD_StruggleCritChance", context.IntProperty(renderedScript, "UD_StruggleCritChance") == 0);
            context.Check($"{label} UD_StruggleCritDuration", context.FloatProperty(renderedScript, "UD_StruggleCritDuration") == 0f);
            context.Check($"{label} UD_StruggleCritMul", context.FloatProperty(renderedScript, "UD_StruggleCritMul") == 0f);
        }
    }

    private static void VerifyVariant(
        VerificationContext context,
        string suffix,
        string name,
        FormKey? latexArmature,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey,
        uint textureSetId,
        bool hasGooProtectionQuest = true)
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
        VerifyWorldModel(context, $"{suffix}: inventory", inventory, DdBeltGroundModel, DdBeltWorldAlternates, textureSetId);
        VerifyWorldModel(context, $"{suffix}: rendered", rendered, DdBeltGroundModel, DdBeltWorldAlternates, textureSetId);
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
            if (hasGooProtectionQuest)
            {
                context.Check($"{suffix}: GooProtectionQuest link", context.ObjectProperty(inventoryScript, "GooProtectionQuest") == mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection")?.FormKey);
            }
            else
            {
                context.Check($"{suffix}: inventory has no GooProtectionQuest link", context.ObjectProperty(inventoryScript, "GooProtectionQuest") is null);
            }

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

    // The mod no longer ships DD-copied meshes or Goo-Steel textures: texture sets name DD's own
    // files and ARMO world models use DD's _go meshes with alternate textures.
    private static void VerifyNoDdCopies(VerificationContext context, string path)
    {
        var data = File.ReadAllBytes(path);
        foreach (var forbidden in new[] { @"goobelt\latex_2", "_go_black.nif", "_go_warded.nif" })
        {
            context.Check($"ESP has no reference containing {forbidden}",
                data.AsSpan().IndexOf(Encoding.ASCII.GetBytes(forbidden)) < 0);
        }

        var root = RepoRoot();
        foreach (var removed in new[]
        {
            Path.Combine("assets", "meshes", "goobelt"),
            Path.Combine("assets", "textures", "goobelt", "latex_2"),
            Path.Combine("assets", "texture-sources"),
        })
        {
            context.Check($"{removed} is not shipped", !Directory.Exists(Path.Combine(root, removed)));
        }
    }

    internal static string RepoRoot()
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

    private static FormKey[] BeltRenderedKeywords() =>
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
    ];

    private static FormKey[] RenderedKeywords(FormKey deviceKeyword) => [.. BeltRenderedKeywords(), deviceKeyword];

    private static FormKey[] BraRenderedKeywords() =>
    [
        GameForms.ArmorClothingKeyword,
        GameForms.VendorItemArmorKeyword,
        GameForms.SexLabNoStrip,
        GameForms.ZadDeviousBra,
        GameForms.ZadPiercingsNipple,
        GameForms.ZadLockable,
        GameForms.ZadQuestItem,
        GameForms.UdUnforgivingDevice,
    ];

    private static FormKey[] CuffsRenderedKeywords(FormKey deviousKeyword) =>
    [
        GameForms.ArmorClothingKeyword,
        GameForms.VendorItemArmorKeyword,
        GameForms.SexLabNoStrip,
        deviousKeyword,
        GameForms.ZadLockable,
        GameForms.ZadQuestItem,
        GameForms.UdUnforgivingDevice,
    ];

    private static FormKey[] CollarRenderedKeywords() =>
    [
        GameForms.ArmorClothingKeyword,
        GameForms.VendorItemArmorKeyword,
        GameForms.SexLabNoStrip,
        GameForms.ZadDeviousCollar,
        GameForms.ZadLockable,
        GameForms.ZadQuestItem,
        GameForms.UdUnforgivingDevice,
    ];
}
