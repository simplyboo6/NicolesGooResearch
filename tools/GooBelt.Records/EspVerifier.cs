using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;
using System.Text;

namespace GooBelt.Records;

internal static class EspVerifier
{
    private sealed record Variant(string Suffix, string Name);

    private static readonly Variant[] Variants =
    [
        new("GooResistant", "Goo Resistant Chastity Belt"),
        new("LesserWarding", "Belt of Lesser Warding"),
        new("GreaterWarding", "Belt of Warding (Greater)"),
    ];

    public static (int Checks, IReadOnlyList<string> Failures) Verify(string path)
    {
        var mod = SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE);
        var failures = new List<string>();
        var checks = 0;

        void Check(string description, bool condition)
        {
            checks++;
            if (!condition)
            {
                failures.Add(description);
            }
        }

        FormIdAudit.Verify(mod, Check);

        var masters = mod.ModHeader.MasterReferences.Select(reference => reference.Master).ToList();
        foreach (var expected in GameForms.Masters)
        {
            Check($"master {expected} is present", masters.Contains(expected));
        }

        Check("Skyrim.esm appears exactly once", masters.Count(master => master == GameForms.Skyrim) == 1);
        Check("masters are in load order", masters.SequenceEqual(GameForms.Masters));
        Check("six armor records", mod.Armors.Count == 6);
        Check("one armor addon record", mod.ArmorAddons.Count == 1);
        Check("one texture set record", mod.TextureSets.Count == 1);
        Check("no DD 000D62 override", mod.TextureSets.All(textureSet => textureSet.FormKey != new FormKey(GameForms.DeviousExpansion, 0x000D62)));
        Check("two keyword records", mod.Keywords.Count == 2);
        Check("one key record", mod.Keys.Count == 1);
        Check("three quest records", mod.Quests.Count == 3);
        Check("one constructible object record", mod.ConstructibleObjects.Count == 1);
        Check("one journal book", mod.Books.Count == 1);
        Check("one NPC record", mod.Npcs.Count == 1);
        Check("two Phase 2 globals", mod.Globals.Count == 2);
        Check("ten dialogue topics", mod.DialogTopics.Count == 10);
        Check("one worldspace override", mod.Worldspaces.Count == 1);
        Check("no cells", mod.Cells.Count == 0);
        Check("Devious Curses is not a master", !masters.Contains(GameForms.DeviousCurses));
        Check("header form version is 1.71", mod.ModHeader.Stats.Version == 1.71f);
        Check("TES4 record FormID is zero", mod.ModHeader.FormID == 0);

        var removalToken = mod.Keywords.SingleOrDefault(keyword => keyword.EditorID == "GooBelt_RemovalToken");
        var deviceKeyword = mod.Keywords.SingleOrDefault(keyword => keyword.EditorID == "GooBelt_DeviceKeyword");
        var soulKey = mod.Keys.SingleOrDefault(key => key.EditorID == "GooBelt_SoulKey");
        Check("GooBelt_RemovalToken exists", removalToken is not null);
        Check("GooBelt_DeviceKeyword exists", deviceKeyword is not null);
        Check("GooBelt_SoulKey exists", soulKey is not null);
        Check("Soul Key name", soulKey?.Name?.String == "Soul Key");
        Check("Soul Key raw model path", soulKey?.Model?.File.GivenPath == GameForms.SoulKeyModel);

        if (removalToken is null || deviceKeyword is null || soulKey is null)
        {
            return (checks, failures);
        }

        var latexTextureSet = mod.TextureSets.SingleOrDefault();
        VerifyLatexAssets(mod, latexTextureSet, Check);
        var latexArmature = mod.ArmorAddons.SingleOrDefault(addon => addon.EditorID == "GooBelt_LatexBlackAA");
        VerifyLatexArmature(latexArmature, latexTextureSet, Check);
        Check("serialized ARMA model path includes Meshes/",
            File.ReadAllBytes(path).AsSpan().IndexOf(Encoding.UTF8.GetBytes(GameForms.LatexBeltModel)) >= 0);

        foreach (var variant in Variants)
        {
            VerifyVariant(mod, variant, latexArmature?.FormKey, removalToken.FormKey, deviceKeyword.FormKey, soulKey.FormKey, Check);
        }

        VerifyInitQuest(mod, removalToken.FormKey, Check);

        var beltRecipe = mod.ConstructibleObjects.SingleOrDefault(recipe => recipe.EditorID == "GooBelt_Recipe_Belt");
        Check("GooBelt_Recipe_Belt exists", beltRecipe is not null);
        Check("GooBelt_Recipe_SoulKey is absent", !mod.ConstructibleObjects.Any(recipe => recipe.EditorID == "GooBelt_Recipe_SoulKey"));

        var gooResistant = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Inventory");
        if (beltRecipe is not null && gooResistant is not null)
        {
            Check("belt recipe creates the GooResistant belt", beltRecipe.CreatedObject.FormKey == gooResistant.FormKey);
            Check("belt recipe workbench is the forge", beltRecipe.WorkbenchKeyword.FormKey == GameForms.CraftingSmithingForge);
            Check("belt recipe creates one item", beltRecipe.CreatedObjectCount == 1);
            Check("belt recipe has two ingredients", beltRecipe.Items?.Count == 2);
            Check("belt recipe uses one Steel Chastity Belt", HasItem(beltRecipe, GameForms.SteelBeltInventory, 1));
            Check("belt recipe uses one Concentrated Goo", HasItem(beltRecipe, GameForms.ConcentratedGoo, 1));
        }

        VerifyPhase2(mod, beltRecipe, soulKey, Check);
        VerifySeq(path, mod, Check);

        return (checks, failures);
    }

    private static void VerifySeq(string espPath, SkyrimMod mod, Action<string, bool> check)
    {
        var seqPath = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(espPath))!, "seq", "GooBelt.seq");
        check("SEQ file exists", File.Exists(seqPath));
        if (!File.Exists(seqPath))
        {
            return;
        }

        var bytes = File.ReadAllBytes(seqPath);
        check("SEQ has two SGE quests", bytes.Length == 8);
        if (bytes.Length != 8)
        {
            return;
        }

        var expected = mod.Quests
            .Where(quest => quest.Flags.HasFlag(Quest.Flag.StartGameEnabled))
            .Select(quest => ((uint)GameForms.Masters.Count << 24) | (quest.FormKey.ID & 0x00FFFFFFu))
            .ToArray();
        var actual = new uint[2];
        for (var i = 0; i < 2; i++)
        {
            actual[i] = System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(i * 4, 4));
        }

        check("SEQ entries match SGE quests", expected.SequenceEqual(actual));
    }

    private static void VerifyPhase2(SkyrimMod mod, ConstructibleObject? beltRecipe, Key soulKey, Action<string, bool> check)
    {
        var visibleDd = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_VisibleDD");
        var recipeUnlocked = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_BeltRecipeUnlocked");
        check("visible DD global exists", visibleDd is not null);
        check("belt recipe global exists", recipeUnlocked is not null);
        check("belt recipe has unlock condition",
            beltRecipe?.Conditions.Any(condition => condition.Data is GetGlobalValueConditionData global
                && global.Global.Link.FormKey == recipeUnlocked?.FormKey
                && condition.CompareOperator == CompareOperator.EqualTo
                && ((ConditionFloat)condition).ComparisonValue == 1) == true);

        var monitor = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooBelt_GuardMonitor");
        check("guard monitor quest exists", monitor is not null);
        check("guard monitor is start-game enabled", monitor?.Flags.HasFlag(Quest.Flag.StartGameEnabled) == true);
        check("guard monitor is hidden", monitor?.Type == Quest.TypeEnum.None);
        check("guard monitor runs once", monitor?.Flags.HasFlag(Quest.Flag.RunOnce) == true);
        check("guard monitor has no objectives", monitor?.Objectives.Count == 0);
        check("guard monitor has no stages", monitor?.Stages.Count == 0);
        var monitorScript = monitor?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_GuardMonitorScript");
        check("guard monitor script exists", monitorScript is not null);
        check("guard monitor VisibilityDD link", monitorScript is not null && ObjectProperty(monitorScript, "VisibleDD") == visibleDd?.FormKey);
        check("guard monitor main quest link", monitorScript is not null && ObjectProperty(monitorScript, "GooProtection") == mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection")?.FormKey);
        check("guard monitor libs link", monitorScript is not null && ObjectProperty(monitorScript, "libs") == GameForms.DdLibsQuest);

        check("all quests use QuestFormVersion 0", mod.Quests.All(quest => quest.QuestFormVersion == 0));

        var main = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection");
        check("main quest exists", main is not null);
        check("main quest is a side quest", main?.Type == Quest.TypeEnum.SideQuest);
        check("main quest is not start-game enabled", main?.Flags.HasFlag(Quest.Flag.StartGameEnabled) == false);
        check("main quest name", main?.Name?.String == "Goo Protection");
        check("main quest description", main?.Description?.String == "A reclusive researcher near Yngol Barrow may know more about the goo. Read her journal, craft her belt, and earn her help.");
        check("main quest stages", main is not null && new ushort[] { 10, 20, 30, 40, 50, 60, 65, 70, 100 }.All(stage => main.Stages.Any(s => s.Index == stage)));
        check("main quest completes at 100", main?.Stages.SingleOrDefault(s => s.Index == 100)?.LogEntries.Any(entry => entry.Flags == QuestLogEntry.Flag.CompleteQuest) == true);
        foreach (var (stageIndex, expectedLog) in new (ushort Index, string Log)[]
        {
            (30, "Craft and wear the Goo Resistant Chastity Belt."),
            (40, "Return to Nicole's shack in a few days. She may have come back."),
            (60, "Eat the Concentrated Black Goo."),
            (65, "Talk to Nicole about the goo test."),
            (70, "Ask Nicole for a Soul Key."),
        })
        {
            check($"main quest stage {stageIndex} log", main?.Stages.SingleOrDefault(stage => stage.Index == stageIndex)?.LogEntries.SingleOrDefault()?.Entry?.String == expectedLog);
        }
        check("main quest objective 30 has no marker", main?.Objectives.SingleOrDefault(o => o.Index == 30)?.Targets.Count == 0);
        check("main quest objective 40 has no marker", main?.Objectives.SingleOrDefault(o => o.Index == 40)?.Targets.Count == 0);
        check("main quest objective 50 targets Nicole", main?.Objectives.SingleOrDefault(o => o.Index == 50)?.Targets.SingleOrDefault()?.AliasID == 2);
        check("main quest objective 60 targets Nicole", main?.Objectives.SingleOrDefault(o => o.Index == 60)?.Targets.SingleOrDefault()?.AliasID == 2);
        check("main quest objective 65 targets Nicole", main?.Objectives.SingleOrDefault(o => o.Index == 65)?.Targets.SingleOrDefault()?.AliasID == 2);
        check("main quest objective 70 targets Nicole", main?.Objectives.SingleOrDefault(o => o.Index == 70)?.Targets.SingleOrDefault()?.AliasID == 2);
        check("main quest objective 10 targets Wylandriah alias", main?.Objectives.SingleOrDefault(o => o.Index == 10)?.Targets.SingleOrDefault()?.AliasID == 1);
        check("main quest objective 20 targets marker alias", main?.Objectives.SingleOrDefault(o => o.Index == 20)?.Targets.SingleOrDefault()?.AliasID == 4);
        check("main quest has five aliases", main?.Aliases.Count == 5);
        check("Wylandriah alias uses placed reference", main?.Aliases.SingleOrDefault(alias => alias.ID == 1)?.ForcedReference.FormKeyNullable == GameForms.WylandriahRef);
        check("Nicole alias is optional", main?.Aliases.SingleOrDefault(alias => alias.ID == 2)?.Flags?.HasFlag(QuestAlias.Flag.Optional) == true);
        check("Journal alias is optional", main?.Aliases.SingleOrDefault(alias => alias.ID == 3)?.Flags?.HasFlag(QuestAlias.Flag.Optional) == true);
        var mainScript = main?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_QuestController");
        check("main quest script exists", mainScript is not null);
        check("main quest SoulKey link", mainScript is not null && ObjectProperty(mainScript, "SoulKey") == soulKey.FormKey);
        check("main quest ConcentratedGoo link", mainScript is not null && ObjectProperty(mainScript, "ConcentratedGoo") == GameForms.ConcentratedGoo);
        var gooResistantInventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Inventory");
        var gooResistantRendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Rendered");
        check("main quest GooBeltInventory link", mainScript is not null && ObjectProperty(mainScript, "GooBeltInventory") == gooResistantInventory?.FormKey);
        check("main quest GooBeltRendered link", mainScript is not null && ObjectProperty(mainScript, "GooBeltRendered") == gooResistantRendered?.FormKey);
        check("main quest recipe global link", mainScript is not null && ObjectProperty(mainScript, "BeltRecipeUnlocked") == recipeUnlocked?.FormKey);
        var lesserWarding = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_LesserWarding_Inventory");
        var greaterWarding = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GreaterWarding_Inventory");
        check("main quest LesserWarding link", mainScript is not null && ObjectProperty(mainScript, "GooBeltLesserWarding") == lesserWarding?.FormKey);
        check("main quest GreaterWarding link", mainScript is not null && ObjectProperty(mainScript, "GooBeltGreaterWarding") == greaterWarding?.FormKey);
        check("main quest marker alias is optional", main?.Aliases.SingleOrDefault(alias => alias.ID == 4)?.Flags?.HasFlag(QuestAlias.Flag.Optional) == true);
        check("Nicole alias uses placed NPC", main?.Aliases.SingleOrDefault(alias => alias.ID == 2)?.ForcedReference.FormKeyNullable is not null);
        check("Journal alias uses placed book", main?.Aliases.SingleOrDefault(alias => alias.ID == 3)?.ForcedReference.FormKeyNullable is not null);
        check("marker alias uses placed marker", main?.Aliases.SingleOrDefault(alias => alias.ID == 4)?.ForcedReference.FormKeyNullable is not null);
        check("main quest controller has NicoleRef", mainScript is not null && ObjectProperty(mainScript, "NicoleRef") is not null);

        var journal = mod.Books.SingleOrDefault(book => book.EditorID == "GooBelt_Journal");
        check("journal exists", journal is not null);
        check("journal has text", !string.IsNullOrWhiteSpace(journal?.BookText?.String));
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
            check($"journal has {date}", journalText.Contains(date));
        }
        check("journal has no old one-day text", !journalText.Contains("Give me a day"));
        check("journal raw model path", journal?.Model?.File.GivenPath == GameForms.JournalModel);
        check("journal has inventory art", journal?.InventoryArt.FormKeyNullable == GameForms.JournalInventoryArt);

        var nicole = mod.Npcs.SingleOrDefault(npc => npc.EditorID == "GooBelt_Nicole");
        check("Nicole exists", nicole is not null);
        check("Nicole is essential", nicole?.Configuration.Flags.HasFlag(NpcConfiguration.Flag.Essential) == true);
        check("Nicole is female", nicole?.Configuration.Flags.HasFlag(NpcConfiguration.Flag.Female) == true);
        check("Nicole uses traits-only template", nicole?.Configuration.TemplateFlags == NpcConfiguration.TemplateFlag.Traits);
        check("Nicole uses POIMageYisra template", nicole?.Template.FormKey == GameForms.NicoleTemplate);
        check("Nicole uses template flag", nicole?.Configuration.Flags.HasFlag(NpcConfiguration.Flag.UseTemplate) == true);
        var nicoleClass = mod.Classes.SingleOrDefault(record => record.EditorID == "GooBelt_NicoleClass");
        check("Nicole class exists", nicoleClass is not null);
        check("Nicole links custom class", nicoleClass is not null && nicole?.Class.FormKey == nicoleClass.FormKey);
        check("Nicole class alteration weight", SkillWeight(nicoleClass, Skill.Alteration, 3));
        check("Nicole class conjuration weight", SkillWeight(nicoleClass, Skill.Conjuration, 3));
        check("Nicole class restoration weight", SkillWeight(nicoleClass, Skill.Restoration, 3));
        check("Nicole class destruction weight", SkillWeight(nicoleClass, Skill.Destruction, 0));

        var nicoleCombatStyle = mod.CombatStyles.SingleOrDefault(record => record.EditorID == "GooBelt_NicoleCombatStyle");
        check("Nicole combat style exists", nicoleCombatStyle is not null);
        check("Nicole links custom combat style", nicoleCombatStyle is not null && nicole?.CombatStyle.FormKey == nicoleCombatStyle.FormKey);
        check("Nicole combat style favours magic", nicoleCombatStyle is not null
            && nicoleCombatStyle.EquipmentScoreMultMagic > nicoleCombatStyle.EquipmentScoreMultMelee
            && nicoleCombatStyle.EquipmentScoreMultMagic > nicoleCombatStyle.EquipmentScoreMultRanged);

        var nicoleLevel = nicole?.Configuration.Level;
        check("Nicole uses PC level mult", nicoleLevel is PcLevelMult);
        check("Nicole level multiplier", nicoleLevel is PcLevelMult levelMult && levelMult.LevelMult == 1.0f);
        check("Nicole calc min level", nicole?.Configuration.CalcMinLevel == 10);
        check("Nicole calc max level", nicole?.Configuration.CalcMaxLevel == 50);
        check("Nicole health offset", nicole?.Configuration.HealthOffset == 50);
        check("Nicole magicka offset", nicole?.Configuration.MagickaOffset == 500);
        check("Nicole stamina offset", nicole?.Configuration.StaminaOffset == 0);
        check("Nicole auto-calc stats", nicole?.Configuration.Flags.HasFlag(NpcConfiguration.Flag.AutoCalcStats) == true);
        check("Nicole spells match", SameFormKeys(nicole?.ActorEffect?.Select(link => link.FormKey) ?? [], GameForms.NicoleSpells));
        check("Nicole perks match", SameFormKeys(nicole?.Perks?.Select(perk => perk.Perk.FormKey) ?? [], GameForms.NicolePerks));
        check("Nicole sandbox package", nicole?.Packages.Any(link => link.FormKey == GameForms.NicoleSandboxPackage) == true);

        check("Nicole has explicit race", nicole?.Race.FormKey == GameForms.NicoleRace);
        check("Nicole has explicit voice", nicole?.Voice.FormKey == GameForms.NicoleVoice);
        check("Nicole has vanilla mage robes", nicole?.DefaultOutfit.FormKey == GameForms.MageRobesOutfit);

        var tamriel = mod.Worldspaces.SingleOrDefault(world => world.EditorID == "Tamriel");
        var bleakCell = tamriel?.SubCells
            .SelectMany(block => block.Items)
            .SelectMany(subBlock => subBlock.Items)
            .SingleOrDefault(cell => cell.FormKey == GameForms.ShackCell);
        check("wilderness shack cell override", bleakCell is not null);
        var journalScript = bleakCell?.Persistent
            .OfType<IPlacedObjectGetter>()
            .FirstOrDefault(reference => reference.EditorID == "GooBelt_JournalRef")
            ?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_JournalScript");
        check("journal ref has script", journalScript is not null);
        check("journal has quest property", journalScript is ScriptEntry journalEntry && ObjectProperty(journalEntry, "GooProtection") == mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection")?.FormKey);

        check("static shack refs placed in cell", bleakCell is not null && bleakCell.Temporary.Count + bleakCell.Persistent.Count == 32);
        check("static Nicole ref is placed", bleakCell?.Temporary.Concat(bleakCell.Persistent).OfType<IPlacedNpcGetter>().Any(npc => npc.FormKey == main?.Aliases.SingleOrDefault(alias => alias.ID == 2)?.ForcedReference.FormKeyNullable) == true);
        var nicoleRef = bleakCell?.Persistent.Concat(bleakCell.Temporary)
            .OfType<IPlacedNpcGetter>()
            .SingleOrDefault(reference => reference.EditorID == "GooBelt_NicoleRef");
        var nicoleRefScript = nicoleRef?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_NicoleScript");
        check("Nicole ref has script", nicoleRefScript is not null);
        check("Nicole ref GooProtection property", nicoleRefScript is ScriptEntry nicoleEntry && ObjectProperty(nicoleEntry, "GooProtection") == main?.FormKey);
        check("Nicole ref GooBeltInventory property", nicoleRefScript is ScriptEntry inventoryEntry && ObjectProperty(inventoryEntry, "GooBeltInventory") == gooResistantInventory?.FormKey);
        check("Nicole ref GooBeltRendered property", nicoleRefScript is ScriptEntry renderedEntry && ObjectProperty(renderedEntry, "GooBeltRendered") == gooResistantRendered?.FormKey);
        check("static journal ref is placed", bleakCell?.Temporary.Concat(bleakCell.Persistent).OfType<IPlacedObjectGetter>().Any(obj => obj.FormKey == main?.Aliases.SingleOrDefault(alias => alias.ID == 3)?.ForcedReference.FormKeyNullable) == true);
        check("shack objective points at journal", main?.Aliases.SingleOrDefault(alias => alias.ID == 4)?.ForcedReference.FormKeyNullable == main?.Aliases.SingleOrDefault(alias => alias.ID == 3)?.ForcedReference.FormKeyNullable);

        var guardQuestionTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_GuardQuestionTopic");
        check("guard question topic exists", guardQuestionTopic is not null);
        check("guard question topic is custom", guardQuestionTopic?.Subtype == DialogTopic.SubtypeEnum.Custom && guardQuestionTopic?.SubtypeName == "CUST");
        check("guard question topic is on monitor", guardQuestionTopic?.Quest.FormKey == monitor?.FormKey);
        check("guard question topic prompt", guardQuestionTopic?.Name?.String == "I hate the traps in these damned ruins.");
        check("guard question topic has branch", guardQuestionTopic?.Branch.FormKeyNullable is not null);
        var guardQuestionBranch = mod.DialogBranches.SingleOrDefault(branch => branch.EditorID == "GooBelt_GuardQuestionBranch");
        check("guard question branch exists", guardQuestionBranch is not null);
        check("guard question branch links topic", guardQuestionBranch?.StartingTopic.FormKeyNullable == guardQuestionTopic?.FormKey);
        var guardQuestionInfo = guardQuestionTopic?.Responses.SingleOrDefault();
        check("guard question info has faction condition", guardQuestionInfo?.Conditions.Any(condition => condition.Data is GetInFactionConditionData faction && faction.Faction.Link.FormKey == GameForms.GuardDialogueFaction) == true);
        check("guard question info has visibility condition", guardQuestionInfo?.Conditions.Any(condition => condition.Data is GetGlobalValueConditionData global && global.Global.Link.FormKey == visibleDd?.FormKey) == true);
        check("guard question info has pre-stage condition", guardQuestionInfo?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.LessThan && ((ConditionFloat)condition).ComparisonValue == 10) == true);
        check("guard question response", ResponsesMatch(guardQuestionTopic, "I hear Wylandriah in Riften does research into a lot of strange things, perhaps she can help?"));
        var guardView = mod.DialogViews.SingleOrDefault(view => view.EditorID == "GooBelt_GuardMonitorView");
        check("guard monitor view exists", guardView is not null);
        check("guard monitor view links guard branch", guardView?.Branches.Any(branch => branch.FormKey == guardQuestionBranch?.FormKey) == true);

        var wylandriahTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_WylandriahTopic");
        check("Wylandriah topic exists", wylandriahTopic is not null);
        check("Wylandriah topic is on monitor", wylandriahTopic?.Quest.FormKey == monitor?.FormKey);
        check("Wylandriah topic prompt", wylandriahTopic?.Name?.String == "Do you know anything about the traps in the ruins?");
        check("Wylandriah topic subtype name", wylandriahTopic?.SubtypeName == "CUST");
        check("Wylandriah topic has a branch", wylandriahTopic?.Branch.FormKey is not null);
        check("Wylandriah topic has five response lines", wylandriahTopic?.Responses.SingleOrDefault()?.Responses.Count == 5);
        check("Wylandriah response lines", ResponsesMatch(wylandriahTopic,
            "They're interesting. They're set to go off randomly when you're aroused enough.",
            "Nobody knows who created the curse or the source of the goo.",
            "The old Nords set goo traps in their burial sites, but nobody knows why.",
            "The goo can take any shape, but it innately forms restraints. The possibilities are endless.",
            "When I was at Winterhold, my colleague Nicole planned to study it further at Yngol Barrow with her close friend. She's likely still there."));
        check("Wylandriah branch starts at topic", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == wylandriahTopic?.Branch.FormKey)?.StartingTopic.FormKey == wylandriahTopic?.FormKey);
        check("Wylandriah topic stage condition", wylandriahTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.LessThan && ((ConditionFloat)condition).ComparisonValue == 20) == true);
        check("Wylandriah topic subject condition", wylandriahTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetIsIDConditionData id && id.Object.Link.FormKey == GameForms.Wylandriah) == true);
        check("Wylandriah topic fragment", wylandriahTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments?.OnEnd?.ScriptName == "TIF_GooBelt_Wylandriah");
        check("guard monitor view links Wylandriah branch", guardView?.Branches.Any(branch => branch.FormKey == wylandriahTopic?.Branch.FormKey) == true);

        var nicoleTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleKeyTopic");
        check("Nicole topic exists", nicoleTopic is not null);
        check("Nicole topic subtype name", nicoleTopic?.SubtypeName == "CUST");
        check("Nicole topic has a branch", nicoleTopic?.Branch.FormKey is not null);
        check("Nicole branch starts at topic", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == nicoleTopic?.Branch.FormKey)?.StartingTopic.FormKey == nicoleTopic?.FormKey);
        check("Nicole topic subject condition", nicoleTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetIsIDConditionData id && id.Object.Link.FormKey == nicole?.FormKey) == true);
        check("Nicole topic stage condition", nicoleTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.GreaterThanOrEqualTo && ((ConditionFloat)condition).ComparisonValue == 70) == true);
        check("Nicole topic fragment", nicoleTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments?.OnEnd?.ScriptName == "TIF_GooBelt_Nicole");
        check("Nicole key topic is on GooProtection", nicoleTopic?.Quest.FormKey == main?.FormKey);
        check("Nicole key branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == nicoleTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);

        var nicoleBeltTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleBeltTopic");
        check("Nicole belt topic exists", nicoleBeltTopic is not null);
        check("Nicole belt topic prompt", nicoleBeltTopic?.Name?.String == "I, err... put on the belt in your journal");
        check("Nicole belt branch starts at stage-50 topic", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == nicoleBeltTopic?.Branch.FormKey)?.StartingTopic.FormKey == nicoleBeltTopic?.FormKey);
        check("Nicole belt response has no fragment", nicoleBeltTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter is null);
        check("Nicole belt topic has six response lines", nicoleBeltTopic?.Responses.SingleOrDefault()?.Responses.Count == 6);
        check("Nicole belt topic stage condition", nicoleBeltTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.EqualTo && ((ConditionFloat)condition).ComparisonValue == 50) == true);
        check("Nicole belt topic is on GooProtection", nicoleBeltTopic?.Quest.FormKey == main?.FormKey);
        check("Nicole belt branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == nicoleBeltTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);
        check("Nicole belt response lines", ResponsesMatch(nicoleBeltTopic,
            "You put on a chastity belt without having the key...?",
            "Putting aside how angry I am at you for reading my journal, perhaps you hate the goo as much as me.",
            "Or perhaps you just have poor decision making skills.",
            "Luckily for you, I think I've figured out how to make the key.",
            "Though since you were so willing to put it on, you can help with my test first.",
            "Eat this concentrated black goo and I'll help you get out."));

        var eatGooTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleEatGooTopic");
        check("Nicole eat-goo topic exists", eatGooTopic is not null);
        check("Nicole eat-goo topic prompt", eatGooTopic?.Name?.String == "Okay (eat goo)");
        check("Nicole eat-goo topic has one NPC response", eatGooTopic?.Responses.SingleOrDefault()?.Responses.Count == 1);
        check("Nicole eat-goo topic response line", ResponsesMatch(eatGooTopic, "Down the hatch."));
        check("Nicole eat-goo topic is a goodbye", eatGooTopic?.Responses.SingleOrDefault()?.Flags?.Flags == DialogResponses.Flag.Goodbye);
        check("Nicole eat-goo topic stage condition", eatGooTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.EqualTo && ((ConditionFloat)condition).ComparisonValue == 50) == true);
        var eatGooFragments = eatGooTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments;
        check("Nicole eat-goo topic OnEnd fragment", eatGooFragments?.OnEnd is { ScriptName: "TIF_GooBelt_NicoleEatGoo", FragmentName: "Fragment_0" });
        check("Nicole eat-goo topic has no OnBegin fragment", eatGooFragments?.OnBegin is null);
        check("Nicole eat-goo topic is on GooProtection", eatGooTopic?.Quest.FormKey == main?.FormKey);
        check("Nicole eat-goo branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == eatGooTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);

        var laterTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleLaterTopic");
        check("Nicole later topic exists", laterTopic is not null);
        check("Nicole later topic prompt", laterTopic?.Name?.String == "Maybe later");
        check("Nicole later topic has one NPC response", laterTopic?.Responses.SingleOrDefault()?.Responses.Count == 1);
        check("Nicole later topic response line", ResponsesMatch(laterTopic, "Suit yourself. I'll be here when you're ready."));
        check("Nicole later topic is a goodbye", laterTopic?.Responses.SingleOrDefault()?.Flags?.Flags == DialogResponses.Flag.Goodbye);
        check("Nicole later topic stage condition", laterTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.EqualTo && ((ConditionFloat)condition).ComparisonValue == 50) == true);
        check("Nicole later topic fragment", laterTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments?.OnEnd?.ScriptName == "TIF_GooBelt_NicoleLater");
        check("Nicole later topic is on GooProtection", laterTopic?.Quest.FormKey == main?.FormKey);
        check("Nicole later branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == laterTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);
        check("Nicole stage-50 response links eat-goo choice", nicoleBeltTopic?.Responses.SingleOrDefault()?.LinkTo.Any(link => link.FormKey == eatGooTopic?.FormKey) == true);
        check("Nicole stage-50 response links later choice", nicoleBeltTopic?.Responses.SingleOrDefault()?.LinkTo.Any(link => link.FormKey == laterTopic?.FormKey) == true);

        var gooDoneTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == "GooBelt_NicoleGooDoneTopic");
        check("Nicole goo-done topic exists", gooDoneTopic is not null);
        check("Nicole goo-done topic prompt", gooDoneTopic?.Name?.String == "The test worked, can I have the key please?");
        check("Nicole goo-done branch starts at topic", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == gooDoneTopic?.Branch.FormKeyNullable)?.StartingTopic.FormKey == gooDoneTopic?.FormKey);
        check("Nicole goo-done topic response lines", ResponsesMatch(gooDoneTopic,
            "You really are a very trusting person...",
            "I'm happy to hear the test was a success.",
            "If you give me a black soul gem and 500 gold, I'll craft you a key."));
        check("Nicole goo-done topic stage condition", gooDoneTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.EqualTo && ((ConditionFloat)condition).ComparisonValue == 65) == true);
        check("Nicole goo-done topic fragment", gooDoneTopic?.Responses.SingleOrDefault()?.VirtualMachineAdapter?.ScriptFragments?.OnEnd?.ScriptName == "TIF_GooBelt_NicoleGooDone");
        check("Nicole goo-done topic is on GooProtection", gooDoneTopic?.Quest.FormKey == main?.FormKey);
        check("Nicole goo-done branch is on GooProtection", mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == gooDoneTopic?.Branch.FormKeyNullable)?.Quest.FormKey == main?.FormKey);

        check("retired Nicole why topic is absent", !mod.DialogTopics.Any(topic => topic.EditorID == "GooBelt_NicoleWhyTopic"));
        check("retired Nicole barrow topic is absent", !mod.DialogTopics.Any(topic => topic.EditorID == "GooBelt_NicoleBarrowTopic"));
        var mainView = mod.DialogViews.SingleOrDefault(view => view.EditorID == "GooBelt_GooProtectionView");
        var loreBranchKeys = new List<FormKey>();
        foreach (var (editorId, expectedResponses) in new (string EditorId, string[] Responses)[]
        {
            ("GooBelt_NicoleCheckInTopic", [
                "I sometimes get to Windhelm, but most days are the same.",
                "At least researching alone means I won't lose anyone else, but yes, it's lonely here.",
                "Thank you, by the way. Your testing really made me feel safer. I'll be wearing the belt from now on.",
            ]),
            ("GooBelt_NicoleResearchTopic", [
                "The goo-infused belt seems to react to plugs and piercings; it gets warmer and resonates slightly.",
                "I'm curious to explore that and maybe strengthen it. Perhaps it could repel other devices in future.",
                "Maybe using a soul gem conduit, or forcing enough exposure.",
            ]),
            ("GooBelt_NicoleKeyLoreTopic", [
                "The goo has some form of basic sentience. It remembers why it was created and can react.",
                "The soul trapped within the key negotiates and reassures the goo, allowing the lock to open.",
                "Heating it seemed to reset its memory and give it a new purpose.",
            ]),
        })
        {
            var loreTopic = mod.DialogTopics.SingleOrDefault(topic => topic.EditorID == editorId);
            var loreBranchKey = loreTopic?.Branch.FormKeyNullable;
            var loreBranch = mod.DialogBranches.SingleOrDefault(branch => branch.FormKey == loreBranchKey);
            check($"{editorId} exists", loreTopic is not null);
            check($"{editorId} is on GooProtection", loreTopic?.Quest.FormKey == main?.FormKey);
            check($"{editorId} has three response lines", loreTopic?.Responses.SingleOrDefault()?.Responses.Count == 3);
            check($"{editorId} response lines", ResponsesMatch(loreTopic, expectedResponses));
            check($"{editorId} stage condition", loreTopic?.Responses.SingleOrDefault()?.Conditions.Any(condition => condition.Data is GetStageConditionData stage && stage.Quest.Link.FormKey == main?.FormKey && condition.CompareOperator == CompareOperator.GreaterThanOrEqualTo && ((ConditionFloat)condition).ComparisonValue == 70) == true);
            check($"{editorId} has top-level branch starting at topic",
                loreBranch is not null
                && loreBranch.Category == DialogBranch.CategoryType.Player
                && loreBranch.Flags?.HasFlag(DialogBranch.Flag.TopLevel) == true
                && loreBranch.StartingTopic.FormKeyNullable == loreTopic?.FormKey);
            check($"{editorId} branch is on GooProtection", loreBranch?.Quest.FormKey == main?.FormKey);
            check($"{editorId} branch is linked from main view", mainView?.Branches.Any(link => link.FormKey == loreBranchKey) == true);
            if (loreBranchKey is not null)
            {
                loreBranchKeys.Add(loreBranchKey.Value);
            }
        }
        check("lore topics have distinct branches", loreBranchKeys.Count == 3 && loreBranchKeys.Distinct().Count() == 3);
        check("eight player dialogue branches", mod.DialogBranches.Count == 8 && mod.DialogBranches.All(branch => branch.Category == DialogBranch.CategoryType.Player && branch.Flags?.HasFlag(DialogBranch.Flag.TopLevel) == true));
        check("GooProtection dialogue view", mainView is not null && mainView.Quest.FormKey == main?.FormKey);
        check("GooProtection view has six branches", mainView?.Branches.Count == 6);
        FormKey?[] expectedMainBranchKeys =
        [
            nicoleTopic?.Branch.FormKeyNullable,
            nicoleBeltTopic?.Branch.FormKeyNullable,
            gooDoneTopic?.Branch.FormKeyNullable,
            .. loreBranchKeys.Select(key => (FormKey?)key),
        ];
        check("GooProtection view has exactly the six expected branches",
            mainView is not null
            && expectedMainBranchKeys.All(key => key.HasValue)
            && SameBranches(mainView.Branches.Select(link => link.FormKey), expectedMainBranchKeys.Select(key => key!.Value).ToArray()));
        var guardBranchKey = guardQuestionBranch?.FormKey;
        var wylandriahBranchKey = wylandriahTopic?.Branch.FormKeyNullable;
        check("monitor view has exactly guard and Wylandriah branches",
            guardView is not null
            && guardBranchKey is not null
            && wylandriahBranchKey is not null
            && SameBranches(guardView.Branches.Select(link => link.FormKey), guardBranchKey.Value, wylandriahBranchKey.Value));
        check("dialogue view branch metadata", mod.DialogViews.All(view => view.ENAM?.Length == 4 && view.DNAM?.Length == 1));
        check("all player topic prompts are 80 characters or less", mod.DialogTopics.All(topic => (topic.Name?.String?.Length ?? 0) <= 80));
        check("all NPC responses are 150 characters or less", mod.DialogTopics
            .SelectMany(topic => topic.Responses)
            .SelectMany(info => info.Responses)
            .All(response => (response.Text.String?.Length ?? 0) <= 150));
        check("no Soul Key recipe", !mod.ConstructibleObjects.Any(recipe => recipe.EditorID == "GooBelt_Recipe_SoulKey"));
    }

    private static bool ResponsesMatch(IDialogTopicGetter? topic, params string[] expected)
    {
        var responses = topic?.Responses.SingleOrDefault()?.Responses;
        return responses is not null
            && responses.Count == expected.Length
            && responses.Select(response => response.Text.String).SequenceEqual(expected);
    }

    private static bool SameBranches(IEnumerable<FormKey> actual, params FormKey[] expected)
    {
        var keys = actual.ToList();
        return keys.Count == expected.Length && keys.ToHashSet().SetEquals(expected);
    }

    private static bool SkillWeight(Class? record, Skill skill, byte expected) =>
        record is not null && record.SkillWeights.TryGetValue(skill, out var weight) && weight == expected;

    private static bool SameFormKeys(IEnumerable<FormKey> actual, IEnumerable<FormKey> expected)
    {
        var actualKeys = actual.ToList();
        var expectedKeys = expected.ToList();
        return actualKeys.Count == expectedKeys.Count && actualKeys.ToHashSet().SetEquals(expectedKeys);
    }

    private static void VerifyLatexAssets(SkyrimMod mod, TextureSet? textureSet, Action<string, bool> check)
    {
        check("texture set exists", textureSet is not null);
        check("texture set uses fixed 00080C FormID", textureSet?.FormKey == new FormKey(GameForms.GooBelt, 0x00080C));
        if (textureSet is null)
        {
            return;
        }

        check("texture set is not the DD 000D62 override", textureSet.FormKey != new FormKey(GameForms.DeviousExpansion, 0x000D62));
        check("texture set editor id", textureSet.EditorID == "GooBelt_LatexBlackTS");
        check("latex texture-set flags", textureSet.Flags == (TextureSet.Flag)0);
        check("latex diffuse path", string.Equals(textureSet.Diffuse?.GivenPath, GameForms.LatexDiffusePath, StringComparison.Ordinal));
        check("latex normal path", string.Equals(textureSet.NormalOrGloss?.GivenPath, GameForms.LatexNormalPath, StringComparison.Ordinal));
        check("latex environment mask path", string.Equals(textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath, GameForms.LatexEnvironmentMaskPath, StringComparison.Ordinal));
        check("latex environment path", string.Equals(textureSet.Environment?.GivenPath, GameForms.LatexEnvironmentPath, StringComparison.Ordinal));
        foreach (var (label, path) in new[]
        {
            ("diffuse", textureSet.Diffuse?.GivenPath),
            ("normal", textureSet.NormalOrGloss?.GivenPath),
            ("environment mask", textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath),
            ("environment", textureSet.Environment?.GivenPath),
        })
        {
            check($"latex {label} is relative to Textures (no textures\\ prefix, no forward slashes)",
                path is not null
                && !path.StartsWith("textures", StringComparison.OrdinalIgnoreCase)
                && !path.Contains('/'));
        }

        var groundModel = Path.Combine("assets", "meshes", "goobelt", "beltPadded_go_black.nif");
        check("custom latex ground model exists", File.Exists(groundModel));
        if (File.Exists(groundModel))
        {
            var data = File.ReadAllBytes(groundModel);
            foreach (var path in new[]
            {
                @"textures\goobelt\latex_2\belt_latex_d.dds",
                @"textures\goobelt\latex_2\belt_latex_n.dds",
                @"textures\goobelt\latex_2\belt_latex_em.dds",
                @"textures\goobelt\latex_2\zad_chitin_e_001.dds",
            })
            {
                check($"custom latex ground model uses {path}", data.AsSpan().IndexOf(Encoding.ASCII.GetBytes(path)) >= 0);
            }

            foreach (var path in new[]
            {
                @"textures\devious\devices\beltPadded_d.dds",
                @"textures\devious\devices\beltPadded_n.dds",
                @"textures\devious\devices\beltPadded_em.dds",
                @"textures\devious\cubemaps\zad_shinydull_e.dds",
            })
            {
                check($"custom latex ground model does not use {path}", data.AsSpan().IndexOf(Encoding.ASCII.GetBytes(path)) < 0);
            }
        }
    }

    private static void VerifyLatexArmature(ArmorAddon? armature, TextureSet? textureSet, Action<string, bool> check)
    {
        check("custom latex armature exists", armature is not null);
        if (armature is null || textureSet is null)
        {
            return;
        }

        check("custom latex armature editor id", armature.EditorID == "GooBelt_LatexBlackAA");
        check("custom latex armature uses fixed 00080D FormID", armature.FormKey == new FormKey(GameForms.GooBelt, 0x00080D));
        check("custom latex armature uses DD padded belt mesh", armature.WorldModel?.Female?.File?.GivenPath == GameForms.LatexBeltModel);
        check("custom latex armature is female-only", armature.WorldModel?.Male?.File is null);
        check("custom latex armature has no SkinTexture", armature.SkinTexture?.Female is null && armature.SkinTexture?.Male is null);
        check("custom latex armature race", armature.Race.FormKey == GameForms.DefaultRace);
        check("custom latex armature slots", armature.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x480000);
        check("custom latex armature copies source Model.Data",
            armature.WorldModel?.Female?.Data is { Length: 12 } data
            && data.SequenceEqual(new byte[] { 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }));

        var alternateTextures = armature.WorldModel?.Female?.AlternateTextures;
        check("custom latex armature has two alternate textures", alternateTextures is { Count: 2 });
        if (alternateTextures is { Count: 2 })
        {
            var first = alternateTextures.SingleOrDefault(texture => texture.Name == "beltPadded:1");
            var second = alternateTextures.SingleOrDefault(texture => texture.Name == "beltPadded:2");
            check("custom latex armature beltPadded:1 index", first?.Index == 1);
            check("custom latex armature beltPadded:2 index", second?.Index == 0);
            check("custom latex armature beltPadded:1 texture set", first?.NewTexture.FormKey == textureSet.FormKey);
            check("custom latex armature beltPadded:2 texture set", second?.NewTexture.FormKey == textureSet.FormKey);
        }
    }

    private static void VerifyVariant(
        SkyrimMod mod,
        Variant variant,
        FormKey? latexArmature,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey,
        Action<string, bool> check)
    {
        var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"GooBelt_{variant.Suffix}_Inventory");
        var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"GooBelt_{variant.Suffix}_Rendered");

        check($"{variant.Suffix}: inventory exists", inventory is not null);
        check($"{variant.Suffix}: rendered exists", rendered is not null);
        if (inventory is null || rendered is null)
        {
            return;
        }

        check($"{variant.Suffix}: inventory name", inventory.Name?.String == variant.Name);
        check($"{variant.Suffix}: inventory raw belt model", inventory.WorldModel?.Female?.Model?.File.GivenPath == GameForms.BeltModel);
        check($"{variant.Suffix}: rendered raw belt model", rendered.WorldModel?.Female?.Model?.File.GivenPath == GameForms.BeltModel);
        check($"{variant.Suffix}: inventory body slot", inventory.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0);
        check($"{variant.Suffix}: rendered body slot", rendered.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x80000);
        check($"{variant.Suffix}: rendered armature", latexArmature is not null && rendered.Armature is { Count: 1 } && rendered.Armature[0].FormKey == latexArmature.Value);

        foreach (var keyword in InventoryKeywords(removalToken, deviceKeyword))
        {
            check($"{variant.Suffix}: inventory keyword {keyword}", HasKeyword(inventory, keyword));
        }

        foreach (var keyword in RenderedKeywords(deviceKeyword))
        {
            check($"{variant.Suffix}: rendered keyword {keyword}", HasKeyword(rendered, keyword));
        }

        var inventoryScript = Script(inventory, "GooBelt_EquipScript");
        check($"{variant.Suffix}: inventory VMAD script", inventoryScript is not null);
        if (inventoryScript is not null)
        {
            check($"{variant.Suffix}: deviceInventory link", ObjectProperty(inventoryScript, "deviceInventory") == inventory.FormKey);
            check($"{variant.Suffix}: deviceRendered link", ObjectProperty(inventoryScript, "deviceRendered") == rendered.FormKey);
            check($"{variant.Suffix}: zad_DeviousDevice link", ObjectProperty(inventoryScript, "zad_DeviousDevice") == GameForms.ZadDeviousBelt);
            check($"{variant.Suffix}: libs link", ObjectProperty(inventoryScript, "libs") == GameForms.DdLibsQuest);
            check($"{variant.Suffix}: deviceName", StringProperty(inventoryScript, "deviceName") == variant.Name);
            check($"{variant.Suffix}: deviceKey link", ObjectProperty(inventoryScript, "deviceKey") == soulKey);
            check($"{variant.Suffix}: GooProtectionQuest link", ObjectProperty(inventoryScript, "GooProtectionQuest") == mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection")?.FormKey);
            check($"{variant.Suffix}: NumberOfKeysNeeded", IntProperty(inventoryScript, "NumberOfKeysNeeded") == 1);
            check($"{variant.Suffix}: DestroyOnRemove", BoolProperty(inventoryScript, "DestroyOnRemove") == false);
            check($"{variant.Suffix}: KeyBreakChance", FloatProperty(inventoryScript, "KeyBreakChance") == 0f);
            check($"{variant.Suffix}: LockJamChance", FloatProperty(inventoryScript, "LockJamChance") == 0f);
            check($"{variant.Suffix}: LockAccessDifficulty", FloatProperty(inventoryScript, "LockAccessDifficulty") == 0f);
            check($"{variant.Suffix}: LockPickEscapeChance", FloatProperty(inventoryScript, "LockPickEscapeChance") == 0f);
        }

        var renderedScript = Script(rendered, "GooBelt_BeltRenderScript");
        check($"{variant.Suffix}: rendered VMAD script", renderedScript is not null);
        if (renderedScript is not null)
        {
            check($"{variant.Suffix}: rendered deviceInventory link", ObjectProperty(renderedScript, "deviceInventory") == inventory.FormKey);
            check($"{variant.Suffix}: rendered UD_DeviceKeyword", ObjectProperty(renderedScript, "UD_DeviceKeyword") == GameForms.ZadDeviousBelt);
            check($"{variant.Suffix}: rendered RemovalToken", ObjectProperty(renderedScript, "RemovalToken") == removalToken);
            check($"{variant.Suffix}: rendered zad_deviceKey", ObjectProperty(renderedScript, "zad_deviceKey") == soulKey);
            check($"{variant.Suffix}: one Soul Lock", IntListProperty(renderedScript, "UD_LockList")?.SequenceEqual([0x7FE400]) == true);
            check($"{variant.Suffix}: Soul Lock name", StringListProperty(renderedScript, "UD_LockNameList")?.SequenceEqual(["Soul Lock"]) == true);
            check($"{variant.Suffix}: UD_Level", IntProperty(renderedScript, "UD_Level") == 1);
            check($"{variant.Suffix}: UD_Cooldown", IntProperty(renderedScript, "UD_Cooldown") == 0);
            check($"{variant.Suffix}: UD_CutChance", FloatProperty(renderedScript, "UD_CutChance") == 0f);
            check($"{variant.Suffix}: UD_ResistPhysical", FloatProperty(renderedScript, "UD_ResistPhysical") == 0f);
            check($"{variant.Suffix}: UD_ResistMagicka", FloatProperty(renderedScript, "UD_ResistMagicka") == 0f);
            check($"{variant.Suffix}: UD_base_stat_drain", FloatProperty(renderedScript, "UD_base_stat_drain") == 0f);
            check($"{variant.Suffix}: UD_durability_damage_base", FloatProperty(renderedScript, "UD_durability_damage_base") == 0f);
            check($"{variant.Suffix}: UD_StruggleCritChance", IntProperty(renderedScript, "UD_StruggleCritChance") == 0);
            check($"{variant.Suffix}: UD_StruggleCritDuration", FloatProperty(renderedScript, "UD_StruggleCritDuration") == 0f);
            check($"{variant.Suffix}: UD_StruggleCritMul", FloatProperty(renderedScript, "UD_StruggleCritMul") == 0f);
        }
    }

    private static void VerifyInitQuest(SkyrimMod mod, FormKey removalToken, Action<string, bool> check)
    {
        var quest = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_InitQuest");
        check("GooBelt_InitQuest exists", quest is not null);
        if (quest is null)
        {
            return;
        }

        check("init quest is start-game enabled", quest.Flags.HasFlag(Quest.Flag.StartGameEnabled));
        check("init quest runs once", quest.Flags.HasFlag(Quest.Flag.RunOnce));

        var script = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_InitScript");
        check("init quest VMAD script", script is not null);
        check("init quest RemovalToken", script is not null && ObjectProperty(script, "RemovalToken") == removalToken);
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

    private static bool HasKeyword(Armor armor, FormKey keyword) =>
        armor.Keywords?.Any(candidate => candidate.FormKey == keyword) == true;

    private static ScriptEntry? Script(Armor armor, string name) =>
        armor.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == name);

    private static FormKey? ObjectProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptObjectProperty>().SingleOrDefault(property => property.Name == name)?.Object.FormKey;

    private static string? StringProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptStringProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    private static int? IntProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptIntProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    private static float? FloatProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptFloatProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    private static bool? BoolProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptBoolProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    private static IReadOnlyList<int>? IntListProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptIntListProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    private static IReadOnlyList<string>? StringListProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptStringListProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    private static bool HasItem(ConstructibleObject recipe, FormKey item, short count) =>
        recipe.Items?.Any(entry => entry.Item.Item.FormKey == item && entry.Item.Count == count) == true;
}
