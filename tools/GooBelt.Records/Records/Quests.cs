using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class Quests
{
    internal sealed record Globals(GlobalInt VisibleDd, GlobalInt BeltRecipeUnlocked, GlobalInt BraRecipeUnlocked, GlobalInt WardedRecipesUnlocked, GlobalInt EvolutionThresholdOverride, GlobalFloat WardedLockUntilPlayer, GlobalInt PureGooThresholdOverride, GlobalInt SoulGooBeltRecipeUnlocked);

    public static Globals BuildGlobals(SkyrimMod mod)
    {
        var visibleDd = new GlobalInt(mod) { EditorID = "GooBelt_VisibleDD", Data = 0 };
        visibleDd.WithFormKey(FormIds.VisibleDd);
        mod.Globals.Add(visibleDd);

        var beltRecipeUnlocked = new GlobalInt(mod) { EditorID = "GooBelt_BeltRecipeUnlocked", Data = 0 };
        beltRecipeUnlocked.WithFormKey(FormIds.BeltRecipeUnlocked);
        mod.Globals.Add(beltRecipeUnlocked);

        var braRecipeUnlocked = new GlobalInt(mod) { EditorID = "GooBelt_BraRecipeUnlocked", Data = 0 };
        braRecipeUnlocked.WithFormKey(FormIds.BraRecipeUnlocked);
        mod.Globals.Add(braRecipeUnlocked);

        // Set to 1 by the Goo Evolution quest when it completes (or by console for testing).
        var wardedRecipesUnlocked = new GlobalInt(mod) { EditorID = "GooBelt_WardedRecipesUnlocked", Data = 0 };
        wardedRecipesUnlocked.WithFormKey(FormIds.WardedRecipesUnlocked);
        mod.Globals.Add(wardedRecipesUnlocked);

        // 0 means "use 250 + 25 x level"; any positive value replaces the exposure threshold (console testing).
        var evolutionThresholdOverride = new GlobalInt(mod) { EditorID = "GooBelt_EvolutionThresholdOverride", Data = 0 };
        evolutionThresholdOverride.WithFormKey(FormIds.EvolutionThresholdOverride);
        mod.Globals.Add(evolutionThresholdOverride);

        // Mirrors the player's StorageUtil lockout expiry (game days) so dialogue conditions can compare it with
        // GameDaysPassed. Only the monitor script writes it; 0 means no lockout has ever been set.
        var wardedLockUntilPlayer = new GlobalFloat(mod) { EditorID = "GooBelt_WardedLockUntilPlayer", Data = 0f };
        wardedLockUntilPlayer.WithFormKey(FormIds.WardedLockUntilPlayer);
        mod.Globals.Add(wardedLockUntilPlayer);

        // Like the Goo Evolution override: 0 means "use 2 x (250 + 25 x level)"; any positive value replaces the threshold.
        var pureGooThresholdOverride = new GlobalInt(mod) { EditorID = "GooBelt_PureGooThresholdOverride", Data = 0 };
        pureGooThresholdOverride.WithFormKey(FormIds.PureGooThresholdOverride);
        mod.Globals.Add(pureGooThresholdOverride);

        // Set to 1 by The Pure Goo Belt quest when it completes; gates the Black Soul-Goo belt recipe.
        var soulGooBeltRecipeUnlocked = new GlobalInt(mod) { EditorID = "GooBelt_SoulGooBeltRecipeUnlocked", Data = 0 };
        soulGooBeltRecipeUnlocked.WithFormKey(FormIds.SoulGooBeltRecipeUnlocked);
        mod.Globals.Add(soulGooBeltRecipeUnlocked);

        // Set to 1 by The Pure Goo Suit quest when it completes; gates the 24 armored Soul-Goo recipes.
        var soulGooArmorRecipesUnlocked = new GlobalInt(mod) { EditorID = "GooBelt_SoulGooArmorRecipesUnlocked", Data = 0 };
        soulGooArmorRecipesUnlocked.WithFormKey(FormIds.SoulGooArmorRecipesUnlocked);
        mod.Globals.Add(soulGooArmorRecipesUnlocked);

        // Game day until which Nicole's gag line stays quiet; TIF_GooBelt_NicoleGagTalk sets it a few game minutes ahead.
        var nicoleGagQuietUntil = new GlobalFloat(mod) { EditorID = "GooBelt_NicoleGagQuietUntil", Data = 0f };
        nicoleGagQuietUntil.WithFormKey(FormIds.NicoleGagQuietUntil);
        mod.Globals.Add(nicoleGagQuietUntil);

        return new Globals(visibleDd, beltRecipeUnlocked, braRecipeUnlocked, wardedRecipesUnlocked, evolutionThresholdOverride, wardedLockUntilPlayer, pureGooThresholdOverride, soulGooBeltRecipeUnlocked);
    }

    public static Quest BuildInitQuest(SkyrimMod mod, FormKey removalToken)
    {
        var quest = mod.Quests.AddNew().WithFormKey(FormIds.InitQuest);
        quest.EditorID = "GooBelt_InitQuest";
        quest.QuestFormVersion = 0;
        quest.Name = "Goo Belt Init";
        quest.Flags = Quest.Flag.StartGameEnabled | Quest.Flag.RunOnce;
        quest.Priority = 0;

        var script = BuildHelpers.Script("GooBelt_InitScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("RemovalToken", removalToken));
        quest.VirtualMachineAdapter = BuildHelpers.QuestAdapter(script);
        return quest;
    }

    public static Quest BuildMainQuest(SkyrimMod mod, Items.BeltSet belts, Key soulKey)
    {
        var quest = mod.Quests.AddNew().WithFormKey(FormIds.GooProtectionQuest);
        quest.EditorID = "GooProtection";
        quest.QuestFormVersion = 0;
        quest.Name = "Goo Protection";
        quest.Description = "A reclusive researcher near Yngol Barrow may know more about the goo. Read her journal, craft her belt, and earn her help.";
        quest.Type = Quest.TypeEnum.SideQuest;
        quest.Priority = 50;
        quest.NextAliasID = 5;

        var script = BuildHelpers.Script("GooBelt_QuestController");
        script.Properties.Add(BuildHelpers.ObjectProperty("BeltRecipeUnlocked", FormIds.BeltRecipeUnlocked));
        script.Properties.Add(BuildHelpers.ObjectProperty("BraRecipeUnlocked", FormIds.BraRecipeUnlocked));
        script.Properties.Add(BuildHelpers.ObjectProperty("SoulKey", soulKey.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("BlackSoulGem", GameForms.BlackSoulGemFilled));
        script.Properties.Add(BuildHelpers.ObjectProperty("Gold", GameForms.Gold));
        script.Properties.Add(BuildHelpers.ObjectProperty("ConcentratedGoo", GameForms.ConcentratedGoo));
        script.Properties.Add(BuildHelpers.ObjectProperty("GooBeltInventory", belts.GooResistantInventory.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("GooBeltRendered", belts.GooResistantRendered.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("NicoleHouseFaction", FormIds.NicoleHouseFaction));
        // Nicole's Warded set, worn a game day after Goo Evolution completes.
        script.Properties.Add(BuildHelpers.ObjectProperty("GooEvolution", FormIds.GooEvolutionQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedBeltInventory", FormIds.WardedBeltInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedBeltRendered", FormIds.WardedBeltRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedBraInventory", FormIds.WardedBraInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedBraRendered", FormIds.WardedBraRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedCollarInventory", FormIds.WardedCollarInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedCollarRendered", FormIds.WardedCollarRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedArmCuffsInventory", FormIds.WardedArmCuffsInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedArmCuffsRendered", FormIds.WardedArmCuffsRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedLegCuffsInventory", FormIds.WardedLegCuffsInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedLegCuffsRendered", FormIds.WardedLegCuffsRendered));
        // The Pure Goo Belt quest moves Nicole into a Soul-Goo outfit once it reaches stage 60.
        script.Properties.Add(BuildHelpers.ObjectProperty("PureGoo", FormIds.PureGooBeltQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("NicoleEmptyOutfit", FormIds.NicoleEmptyOutfit));
        script.Properties.Add(BuildHelpers.ObjectProperty("SoulGooCatsuitInventory", FormIds.SoulGooCatsuitInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("SoulGooCatsuitRendered", FormIds.SoulGooCatsuitRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("SoulGooGlovesInventory", FormIds.SoulGooGlovesInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("SoulGooGlovesRendered", FormIds.SoulGooGlovesRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("SoulGooBootsInventory", FormIds.SoulGooBootsInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("SoulGooBootsRendered", FormIds.SoulGooBootsRendered));
        // The Pure Goo Suit quest changes her again from its stage 70: the Light Red armored catsuit, gloves and ballet boots.
        script.Properties.Add(BuildHelpers.ObjectProperty("PureGooSuit", FormIds.PureGooSuitQuest));
        foreach (var (piece, label) in new[] { (ArmourPiece.Catsuit, "Catsuit"), (ArmourPiece.Gloves, "Gloves"), (ArmourPiece.Boots, "Boots") })
        {
            script.Properties.Add(BuildHelpers.ObjectProperty($"ArmoredRed{label}Inventory", FormIds.ArmouredInventory(ArmourClass.Light, ArmourColour.Red, piece)));
            script.Properties.Add(BuildHelpers.ObjectProperty($"ArmoredRed{label}Rendered", FormIds.ArmouredRendered(ArmourClass.Light, ArmourColour.Red, piece)));
        }
        quest.VirtualMachineAdapter = BuildHelpers.QuestAdapter(script);

        quest.Stages.Add(Stage(10, "A guard mentioned that Wylandriah, the court wizard in Riften, researches all manner of strange things. She might know something about the goo traps in the ruins."));
        quest.Stages.Add(Stage(20, "Wylandriah told me the old Nords set goo traps in their burial sites. Her colleague Nicole planned to study the goo near Yngol Barrow and is likely still there."));
        quest.Stages.Add(Stage(30, "I found Nicole's farmhouse, but she was away. Her journal describes a chastity belt infused with the goo that stops it from getting underneath, and her notes taught me how to craft it."));
        quest.Stages.Add(Stage(40, "I'm wearing the Goo-Steel Chastity Belt and I have no key. Nicole should return to her farmhouse in a few days."));
        quest.Stages.Add(Stage(50, "Nicole has returned to her farmhouse. I should talk to her about the belt."));
        quest.Stages.Add(Stage(60, "Nicole wants to test the belt before she helps me, and made me eat Concentrated Black Goo."));
        quest.Stages.Add(Stage(65, "The belt held the goo back. I should tell Nicole the test worked."));
        quest.Stages.Add(Stage(70, "The test worked. Nicole can craft a Soul Key for a filled Black Soul Gem and 500 septims."));
        quest.Stages.Add(Stage(100, "Nicole sold me a Soul Key. The soul inside it reassures the goo in the belt, letting the lock open.", complete: true));

        quest.Objectives.Add(Objective(10, "Talk to Wylandriah in Riften", 1));
        quest.Objectives.Add(Objective(20, "Find Nicole's farmhouse in the wilderness near Yngol Barrow", 4));
        quest.Objectives.Add(Objective(30, "Craft and wear the Goo-Steel Chastity Belt"));
        quest.Objectives.Add(Objective(40, "Return to Nicole's farmhouse in a few days"));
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
            Name = "HouseObjective",
            Type = QuestAlias.TypeEnum.Reference,
            Flags = QuestAlias.Flag.Optional | QuestAlias.Flag.AllowReuseInQuest,
        });

        return quest;
    }

    public static Quest BuildGuardMonitor(SkyrimMod mod, Globals globals, Quest main)
    {
        var quest = mod.Quests.AddNew().WithFormKey(FormIds.GuardMonitor);
        quest.EditorID = "GooBelt_GuardMonitor";
        quest.QuestFormVersion = 0;
        quest.Flags = Quest.Flag.StartGameEnabled | Quest.Flag.RunOnce;
        quest.Type = Quest.TypeEnum.None;
        quest.Priority = 0;

        var script = BuildHelpers.Script("GooBelt_GuardMonitorScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("VisibleDD", globals.VisibleDd.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("GooProtection", main.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("libs", GameForms.DdLibsQuest));
        quest.VirtualMachineAdapter = BuildHelpers.QuestAdapter(script);
        return quest;
    }

    // Goo Evolution (docs/spec/quests/goo-evolution.md "Goo Evolution quest"). Not start-game-enabled: the Okay dialogue starts it. Alias 0
    // is Nicole; alias 1 is the player, only so the quest sees game loads.
    public static Quest BuildEvolutionQuest(SkyrimMod mod, Globals globals)
    {
        var quest = mod.Quests.AddNew().WithFormKey(FormIds.GooEvolutionQuest);
        quest.EditorID = "GooBelt_GooEvolution";
        quest.QuestFormVersion = 0;
        quest.Name = "Goo Evolution";
        quest.Description = "Nicole has an experiment for the Goo-Steel belt, and wants to see what exposure to magic does to it.";
        quest.Type = Quest.TypeEnum.SideQuest;
        quest.Flags = 0;
        quest.Priority = 50;
        quest.NextAliasID = 2;

        var script = BuildHelpers.Script("GooBelt_EvolutionQuestScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("libs", GameForms.DdLibsQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("UDCDmain", GameForms.UdCustomDeviceQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("PlugAnalInventory", GameForms.UdCursedAnalPlugInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("PlugVaginalInventory", GameForms.UdCursedVaginalPlugInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("PiercingInventory", GameForms.UdJeweledClitoralPiercingInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("EvolvingBeltInventory", FormIds.EvolvingBeltInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedBeltInventory", FormIds.WardedBeltInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("PlugAnalKeyword", GameForms.ZadPlugAnal));
        script.Properties.Add(BuildHelpers.ObjectProperty("PlugVaginalKeyword", GameForms.ZadPlugVaginal));
        script.Properties.Add(BuildHelpers.ObjectProperty("PiercingKeyword", GameForms.ZadPiercingsVaginal));
        script.Properties.Add(BuildHelpers.ObjectProperty("BeltKeyword", GameForms.ZadDeviousBelt));
        script.Properties.Add(BuildHelpers.ObjectProperty("LockableKeyword", GameForms.ZadLockable));
        script.Properties.Add(BuildHelpers.ObjectProperty("ThresholdOverride", globals.EvolutionThresholdOverride.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedRecipesUnlocked", globals.WardedRecipesUnlocked.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("AnalysisSpell", FormIds.AnalysisSpell));
        script.Properties.Add(BuildHelpers.ObjectProperty("EvolveExplosion", GameForms.UdEvolveExplosionSpell));
        script.Properties.Add(BuildHelpers.ObjectProperty("GooProtection", FormIds.GooProtectionQuest));
        script.Properties.Add(new ScriptObjectProperty
        {
            Name = "NicoleAlias",
            Object = new FormLink<ISkyrimMajorRecordGetter>(FormIds.GooEvolutionQuest),
            Alias = 0,
        });
        var adapter = BuildHelpers.QuestAdapter(script);
        adapter.Aliases.Add(new QuestFragmentAlias
        {
            Property = new ScriptObjectProperty
            {
                Name = "Player",
                Object = new FormLink<ISkyrimMajorRecordGetter>(FormIds.GooEvolutionQuest),
                Alias = 1,
            },
            Version = 5,
            ObjectFormat = 2,
            Scripts = { BuildHelpers.Script("GooBelt_EvolutionPlayerAlias") },
        });
        quest.VirtualMachineAdapter = adapter;

        // Stage 10 is the hidden fitting. Stage 50 follows the analysis spell and shows the objective for the result talk.
        quest.Stages.Add(Stage(10, ""));
        quest.Stages.Add(Stage(20, "Nicole has an experiment in mind. She fitted me with cursed plugs, a piercing and a special Goo-Steel belt she has been testing, and wants to tell me more."));
        quest.Stages.Add(Stage(30, "Nicole thinks exposing the belt to the devices it is meant to block could change it. I should explore ruins and fight necromancers until something interesting happens."));
        quest.Stages.Add(Stage(40, "After absorbing enough magic, the belt changed and is now covered in fire-orange runes. I should return to Nicole."));
        quest.Stages.Add(Stage(50, "Nicole cast a spell on the belt to analyze it. I should talk to her about what she found."));
        quest.Stages.Add(Stage(100, "The magic I absorbed made the belt evolve, and it now wards against cursed chests and locks. Nicole kept the belt, and I can craft the Warded Goo-Steel set at a forge with a filled Black Soul Gem.", complete: true));

        quest.Objectives.Add(Objective(20, "Talk to Nicole", 0));
        quest.Objectives.Add(Objective(30, "Explore until something interesting happens..."));
        quest.Objectives.Add(Objective(40, "Return to Nicole", 0));
        quest.Objectives.Add(Objective(50, "Talk to Nicole", 0));

        quest.Aliases.Add(new QuestAlias
        {
            ID = 0,
            Name = "Nicole",
            Type = QuestAlias.TypeEnum.Reference,
            Flags = QuestAlias.Flag.AllowDisabled | QuestAlias.Flag.Optional,
        });
        quest.Aliases.Add(new QuestAlias
        {
            ID = 1,
            Name = "Player",
            Type = QuestAlias.TypeEnum.Reference,
            ForcedReference = new FormLinkNullable<IPlacedGetter>(GameForms.PlayerRef),
        });
        return quest;
    }

    // The Pure Goo Belt (docs/spec/quests/the-pure-goo-belt.md). Not start-game-enabled: the Okay dialogue starts it. Alias 0
    // is Nicole; alias 1 is the player, only so the quest sees game loads.
    public static Quest BuildPureGooBeltQuest(SkyrimMod mod, Globals globals)
    {
        var quest = mod.Quests.AddNew().WithFormKey(FormIds.PureGooBeltQuest);
        quest.EditorID = "GooBelt_PureGooBelt";
        quest.QuestFormVersion = 0;
        quest.Name = "The Pure Goo Belt";
        quest.Description = "Nicole has a prototype belt made only of goo, and wants me to test it.";
        quest.Type = Quest.TypeEnum.SideQuest;
        quest.Flags = 0;
        quest.Priority = 50;
        quest.NextAliasID = 2;

        var script = BuildHelpers.Script("GooBelt_PureGooBeltQuestScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("libs", GameForms.DdLibsQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("UDCDmain", GameForms.UdCustomDeviceQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("PlugAnalInventory", GameForms.UdCursedAnalPlugInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("PlugVaginalInventory", GameForms.UdCursedVaginalPlugInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("PiercingInventory", GameForms.UdJeweledClitoralPiercingInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("PureGooBeltInventory", FormIds.PureGooBeltInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("PlugAnalKeyword", GameForms.ZadPlugAnal));
        script.Properties.Add(BuildHelpers.ObjectProperty("PlugVaginalKeyword", GameForms.ZadPlugVaginal));
        script.Properties.Add(BuildHelpers.ObjectProperty("PiercingKeyword", GameForms.ZadPiercingsVaginal));
        script.Properties.Add(BuildHelpers.ObjectProperty("BeltKeyword", GameForms.ZadDeviousBelt));
        script.Properties.Add(BuildHelpers.ObjectProperty("LockableKeyword", GameForms.ZadLockable));
        script.Properties.Add(BuildHelpers.ObjectProperty("ConcentratedGoo", GameForms.ConcentratedGoo));
        script.Properties.Add(BuildHelpers.ObjectProperty("ThresholdOverride", globals.PureGooThresholdOverride.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("RecipeUnlocked", globals.SoulGooBeltRecipeUnlocked.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("GooProtection", FormIds.GooProtectionQuest));
        script.Properties.Add(new ScriptObjectProperty
        {
            Name = "NicoleAlias",
            Object = new FormLink<ISkyrimMajorRecordGetter>(FormIds.PureGooBeltQuest),
            Alias = 0,
        });
        var adapter = BuildHelpers.QuestAdapter(script);
        adapter.Aliases.Add(new QuestFragmentAlias
        {
            Property = new ScriptObjectProperty
            {
                Name = "Player",
                Object = new FormLink<ISkyrimMajorRecordGetter>(FormIds.PureGooBeltQuest),
                Alias = 1,
            },
            Version = 5,
            ObjectFormat = 2,
            Scripts = { BuildHelpers.Script("GooBelt_PureGooBeltPlayerAlias") },
        });
        quest.VirtualMachineAdapter = adapter;

        // Stages 10 (belt being fitted), 30 (goo equipping) and 40 (refitting) are hidden: they have no log entry.
        quest.Stages.Add(Stage(10, ""));
        quest.Stages.Add(Stage(20, "Nicole has a prototype belt made purely of goo, shaped with a soul gem. She locked it on me and wants to test it."));
        quest.Stages.Add(Stage(30, ""));
        quest.Stages.Add(Stage(35, "Nicole fed me concentrated goo to test the belt. The belt held, but the goo has left me bound. I should tell Nicole how the test went."));
        quest.Stages.Add(Stage(40, ""));
        quest.Stages.Add(Stage(45, "Nicole locked cursed plugs and a piercing on me under the prototype belt, and wants to explain the next part of the test."));
        quest.Stages.Add(Stage(50, "Nicole hopes the belt will evolve like the Goo-Steel belt did if it absorbs twice as much magicka. I should let hostile Destruction magic hit me."));
        quest.Stages.Add(Stage(60, "The belt has absorbed all the magicka it can, but it has not evolved. I should return to Nicole."));
        quest.Stages.Add(Stage(100, "The belt never evolved, but Nicole let me out and taught me how to craft the Black Soul-Goo Chastity Belt at a forge.", complete: true));

        quest.Objectives.Add(Objective(20, "Ask Nicole about the test", 0));
        quest.Objectives.Add(Objective(35, "Tell Nicole how the test went", 0));
        quest.Objectives.Add(Objective(45, "Talk to Nicole", 0));
        quest.Objectives.Add(Objective(50, "Let the belt absorb twice as much magicka as the Goo-Steel belt"));
        quest.Objectives.Add(Objective(60, "Return to Nicole", 0));

        quest.Aliases.Add(new QuestAlias
        {
            ID = 0,
            Name = "Nicole",
            Type = QuestAlias.TypeEnum.Reference,
            Flags = QuestAlias.Flag.AllowDisabled | QuestAlias.Flag.Optional,
        });
        quest.Aliases.Add(new QuestAlias
        {
            ID = 1,
            Name = "Player",
            Type = QuestAlias.TypeEnum.Reference,
            ForcedReference = new FormLinkNullable<IPlacedGetter>(GameForms.PlayerRef),
        });
        return quest;
    }

    // Trapped in Wards (docs/spec/quests/trapped-in-wards.md "Trapped in Wards quest"). Not start-game-enabled and has no script: the Warded monitor
    // starts it, drives its stages and objectives, and its dialogue only runs once it is started. Alias 0
    // is Nicole, the target of both objectives.
    public static Quest BuildTrappedInWardsQuest(SkyrimMod mod)
    {
        var quest = mod.Quests.AddNew().WithFormKey(FormIds.TrappedInWardsQuest);
        quest.EditorID = "GooBelt_TrappedInWards";
        quest.QuestFormVersion = 0;
        quest.Name = "Trapped in Wards";
        quest.Description = "The goo in my Warded set has sealed its locks, and Nicole may know why.";
        quest.Type = Quest.TypeEnum.SideQuest;
        quest.Flags = 0;
        quest.Priority = 50;
        quest.NextAliasID = 1;

        quest.Stages.Add(Stage(10, "I locked a Warded piece on over devices it is meant to block, and the goo sealed the locks. Nicole might know what happened."));
        quest.Stages.Add(Stage(20, "Nicole thinks the goo still has some awareness and sealed the locks to protect me. She can guess how long it will take to relax."));
        quest.Stages.Add(Stage(100, "Nicole told me roughly how long the goo will stay sealed. I can ask her again whenever it happens.", complete: true));

        quest.Objectives.Add(Objective(10, "Talk to Nicole", 0));
        quest.Objectives.Add(Objective(20, "Ask Nicole how long until the goo relaxes", 0));

        quest.Aliases.Add(new QuestAlias
        {
            ID = 0,
            Name = "Nicole",
            Type = QuestAlias.TypeEnum.Reference,
            Flags = QuestAlias.Flag.AllowDisabled | QuestAlias.Flag.Optional,
        });
        return quest;
    }

    // Grants the Warded ward charm while any Warded piece is locked on the player. Runs from the
    // start of the game so a load with a piece already worn resyncs through the alias script.
    public static Quest BuildWardedMonitor(SkyrimMod mod)
    {
        var quest = mod.Quests.AddNew().WithFormKey(FormIds.WardedMonitor);
        quest.EditorID = "GooBelt_WardedMonitor";
        quest.QuestFormVersion = 0;
        quest.Flags = Quest.Flag.StartGameEnabled | Quest.Flag.RunOnce;
        quest.Type = Quest.TypeEnum.None;
        quest.Priority = 0;
        quest.NextAliasID = 3;

        var script = BuildHelpers.Script("GooBelt_WardedMonitorScript");
        script.Properties.Add(new ScriptObjectProperty
        {
            Name = "WardCharmAlias",
            Object = new FormLink<ISkyrimMajorRecordGetter>(FormIds.WardedMonitor),
            Alias = 1,
        });
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedBeltRendered", FormIds.WardedBeltRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedBraRendered", FormIds.WardedBraRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedCollarRendered", FormIds.WardedCollarRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedArmCuffsRendered", FormIds.WardedArmCuffsRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedLegCuffsRendered", FormIds.WardedLegCuffsRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("GooEvolution", FormIds.GooEvolutionQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("TrappedInWards", FormIds.TrappedInWardsQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("LockUntilPlayer", FormIds.WardedLockUntilPlayer));
        script.Properties.Add(BuildHelpers.ObjectProperty("libs", GameForms.DdLibsQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("EvolvingBeltRendered", FormIds.EvolvingBeltRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("GooBeltDeviceKeyword", FormIds.DeviceKeyword));
        // The Goo-Steel and Soul-Goo belts, the Goo-Steel bra and the Soul-Goo
        // catsuits (the Black one and the armored ones, as a form list) are put-back covers like the Warded belt and bra.
        script.Properties.Add(BuildHelpers.ObjectProperty("GooSteelBeltRendered", FormIds.GooResistantRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("GooSteelBraRendered", FormIds.GooSteelBraRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("SoulGooBeltRendered", FormIds.SoulGooBeltRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("PureGooBeltRendered", FormIds.PureGooBeltRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("SoulGooCatsuitList", FormIds.SoulGooCatsuitsRenderedList));
        var adapter = BuildHelpers.QuestAdapter(script);

        var playerScript = BuildHelpers.Script("GooBelt_WardedPlayerAlias");
        adapter.Aliases.Add(new QuestFragmentAlias
        {
            Property = new ScriptObjectProperty
            {
                Name = "Player",
                Object = new FormLink<ISkyrimMajorRecordGetter>(FormIds.WardedMonitor),
                Alias = 0,
            },
            Version = 5,
            ObjectFormat = 2,
            Scripts = { playerScript },
        });
        quest.VirtualMachineAdapter = adapter;

        quest.Aliases.Add(new QuestAlias
        {
            ID = 0,
            Name = "Player",
            Type = QuestAlias.TypeEnum.Reference,
            ForcedReference = new FormLinkNullable<IPlacedGetter>(GameForms.PlayerRef),
        });
        // Filled by script with the granted charm. QuestObject makes the engine refuse to drop or
        // sell it; AllowReuseInQuest lets the same alias take a replacement after a re-grant.
        quest.Aliases.Add(new QuestAlias
        {
            ID = 1,
            Name = "WardCharm",
            Type = QuestAlias.TypeEnum.Reference,
            Flags = QuestAlias.Flag.Optional | QuestAlias.Flag.QuestObject | QuestAlias.Flag.AllowReuseInQuest,
        });
        return quest;
    }

    // Covered devices (docs/spec/devices/soul-goo.md "Covered devices"): makes plugs and piercings under a cover inaccessible. Runs from the
    // start of the game; its player alias script re-registers the UD mod events on every load.
    public static Quest BuildSoulGooMonitor(SkyrimMod mod)
    {
        var quest = mod.Quests.AddNew().WithFormKey(FormIds.SoulGooMonitor);
        quest.EditorID = "GooBelt_SoulGooMonitor";
        quest.QuestFormVersion = 0;
        quest.Flags = Quest.Flag.StartGameEnabled | Quest.Flag.RunOnce;
        quest.Type = Quest.TypeEnum.None;
        quest.Priority = 0;
        quest.NextAliasID = 1;

        var script = BuildHelpers.Script("GooBelt_SoulGooMonitorScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("libs", GameForms.DdLibsQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("UDCDmain", GameForms.UdCustomDeviceQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("GooBeltDeviceKeyword", FormIds.DeviceKeyword));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedBeltRendered", FormIds.WardedBeltRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("WardedBraRendered", FormIds.WardedBraRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("EvolvingBeltRendered", FormIds.EvolvingBeltRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("PureGooBeltRendered", FormIds.PureGooBeltRendered));
        // Form lists of every rendered Soul-Goo piece of a type (the Black one and the armored ones).
        script.Properties.Add(BuildHelpers.ObjectProperty("SoulGooCatsuitList", FormIds.SoulGooCatsuitsRenderedList));
        script.Properties.Add(BuildHelpers.ObjectProperty("SoulGooGlovesList", FormIds.SoulGooGlovesRenderedList));
        script.Properties.Add(BuildHelpers.ObjectProperty("SoulGooBootsList", FormIds.SoulGooBootsRenderedList));
        script.Properties.Add(BuildHelpers.ObjectProperty("SoulGooHoodList", FormIds.SoulGooHoodsRenderedList));
        // The armored catsuit inventory records whose ArmorCuirass is restored on load and after an equip.
        script.Properties.Add(BuildHelpers.ObjectProperty("ArmouredCatsuitList", FormIds.SoulGooArmouredCatsuitsList));
        var adapter = BuildHelpers.QuestAdapter(script);

        adapter.Aliases.Add(new QuestFragmentAlias
        {
            Property = new ScriptObjectProperty
            {
                Name = "Player",
                Object = new FormLink<ISkyrimMajorRecordGetter>(FormIds.SoulGooMonitor),
                Alias = 0,
            },
            Version = 5,
            ObjectFormat = 2,
            Scripts = { BuildHelpers.Script("GooBelt_SoulGooPlayerAlias") },
        });
        quest.VirtualMachineAdapter = adapter;

        quest.Aliases.Add(new QuestAlias
        {
            ID = 0,
            Name = "Player",
            Type = QuestAlias.TypeEnum.Reference,
            ForcedReference = new FormLinkNullable<IPlacedGetter>(GameForms.PlayerRef),
        });
        return quest;
    }

    // Bondage mode (batch A): owns the Soul-Goo panel gag's plug timer and combat handling for the player. Runs from
    // the start of the game; its player alias script resumes the loop on every load.
    public static Quest BuildBondageMonitor(SkyrimMod mod)
    {
        var quest = mod.Quests.AddNew().WithFormKey(FormIds.BondageMonitor);
        quest.EditorID = "GooBelt_BondageMonitor";
        quest.QuestFormVersion = 0;
        quest.Flags = Quest.Flag.StartGameEnabled | Quest.Flag.RunOnce;
        quest.Type = Quest.TypeEnum.None;
        quest.Priority = 0;
        quest.NextAliasID = 1;

        var script = BuildHelpers.Script("GooBelt_BondageMonitorScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("GagRendered", FormIds.SoulGooGagRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("GagInventory", FormIds.SoulGooGagInventory));
        // Bondage mode locks restraints in the color of the worn Soul-Goo catsuit: Black unless a Red or White catsuit is
        // worn.
        script.Properties.Add(BuildHelpers.ObjectProperty("RedCatsuitList", FormIds.SoulGooRedCatsuitsRenderedList));
        script.Properties.Add(BuildHelpers.ObjectProperty("WhiteCatsuitList", FormIds.SoulGooWhiteCatsuitsRenderedList));
        script.Properties.Add(BuildHelpers.ObjectProperty("RestraintList", FormIds.BondageRestraintsList));
        var adapter = BuildHelpers.QuestAdapter(script);

        adapter.Aliases.Add(new QuestFragmentAlias
        {
            Property = new ScriptObjectProperty
            {
                Name = "Player",
                Object = new FormLink<ISkyrimMajorRecordGetter>(FormIds.BondageMonitor),
                Alias = 0,
            },
            Version = 5,
            ObjectFormat = 2,
            Scripts = { BuildHelpers.Script("GooBelt_BondagePlayerAlias") },
        });
        quest.VirtualMachineAdapter = adapter;

        quest.Aliases.Add(new QuestAlias
        {
            ID = 0,
            Name = "Player",
            Type = QuestAlias.TypeEnum.Reference,
            ForcedReference = new FormLinkNullable<IPlacedGetter>(GameForms.PlayerRef),
        });
        return quest;
    }

    public static void BindShackRefs(Quest main, Quest evolution, Quest pureGoo, Quest pureGooSuit, Quest trapped, FormKey journalRef, FormKey nicoleRef)
    {
        PureGooSuit.BindNicole(pureGooSuit, nicoleRef);
        trapped.Aliases.Single(alias => alias.ID == 0).ForcedReference = new FormLinkNullable<IPlacedGetter>(nicoleRef);
        evolution.Aliases.Single(alias => alias.ID == 0).ForcedReference = new FormLinkNullable<IPlacedGetter>(nicoleRef);
        pureGoo.Aliases.Single(alias => alias.ID == 0).ForcedReference = new FormLinkNullable<IPlacedGetter>(nicoleRef);
        var nicoleAlias = main.Aliases.Single(alias => alias.ID == 2);
        nicoleAlias.ForcedReference = new FormLinkNullable<IPlacedGetter>(nicoleRef);
        var journalAlias = main.Aliases.Single(alias => alias.ID == 3);
        journalAlias.ForcedReference = new FormLinkNullable<IPlacedGetter>(journalRef);
        var markerAlias = main.Aliases.Single(alias => alias.ID == 4);
        // The stage-20 marker points at the journal, not a separate XMarker.
        markerAlias.ForcedReference = new FormLinkNullable<IPlacedGetter>(journalRef);

        var controller = main.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_QuestController");
        if (controller is not null)
        {
            controller.Properties.Add(BuildHelpers.ObjectProperty("NicoleRef", nicoleRef));
        }
    }

    private static QuestStage Stage(ushort index, string text, bool complete = false)
    {
        var stage = new QuestStage { Index = index };
        if (!string.IsNullOrEmpty(text) || complete)
        {
            stage.LogEntries.Add(new QuestLogEntry
            {
                Entry = text,
                // Always set: Mutagen only writes the QSDT log entry header when Flags is non-null, and every
                // vanilla log entry has one.
                Flags = complete ? QuestLogEntry.Flag.CompleteQuest : 0,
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
}
