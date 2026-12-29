using Mutagen.Bethesda.Plugins;

namespace GooBelt.Records;

internal static class GameForms
{
    public static readonly ModKey GooBelt = ModKey.FromNameAndExtension("GooBelt.esp");
    public static readonly ModKey Skyrim = ModKey.FromNameAndExtension("Skyrim.esm");
    public static readonly ModKey Dawnguard = ModKey.FromNameAndExtension("Dawnguard.esm");
    public static readonly ModKey HearthFires = ModKey.FromNameAndExtension("HearthFires.esm");
    public static readonly ModKey Dragonborn = ModKey.FromNameAndExtension("Dragonborn.esm");
    public static readonly ModKey SexLab = ModKey.FromNameAndExtension("SexLab.esm");
    public static readonly ModKey DeviousAssets = ModKey.FromNameAndExtension("Devious Devices - Assets.esm");
    public static readonly ModKey DeviousIntegration = ModKey.FromNameAndExtension("Devious Devices - Integration.esm");
    public static readonly ModKey DeviousExpansion = ModKey.FromNameAndExtension("Devious Devices - Expansion.esm");
    public static readonly ModKey UnforgivingDevices = ModKey.FromNameAndExtension("UnforgivingDevices.esp");
    public static readonly ModKey DeviousCurses = ModKey.FromNameAndExtension("Devious Curses.esp");
    // KS Hairdos is an optional hair mod: only the optional KS Hair patch masters it, never GooBelt.esp (so it is not in Masters),
    // and its file is never read at build time (the hair is referenced by FormKey only).
    public static readonly ModKey KsHairdos = ModKey.FromNameAndExtension("KS Hairdo's.esp");
    // The optional patch plugin that gives Nicole the KS hair (Records/KsHairPatch.cs).
    public static readonly ModKey KsHairPatch = ModKey.FromNameAndExtension("GooBelt - KS Hair.esp");
    // The optional ESL-flagged recipe plugin that makes the armored Soul-Goo pieces temperable (Records/TemperingPatch.cs); it needs the
    // SKSE plugin to take effect. Only it masters GooBelt.esp, never the reverse.
    public static readonly ModKey TemperingPatch = ModKey.FromNameAndExtension("GooBelt - Tempering.esp");

    public static readonly IReadOnlyList<ModKey> Masters =
    [
        Skyrim,
        Dawnguard,
        // Nicole's Ring overrides HearthFires' winning marriage topics (docs/nicoles-ring-probes.md), so it is a master. Mutagen only writes
        // masters that a record references; the topic overrides and the BYOH conditions do.
        HearthFires,
        Dragonborn,
        SexLab,
        DeviousAssets,
        DeviousIntegration,
        // The Soul-Goo rendered armors link DD Expansion's ArmorAddons directly. Loads after its own masters
        // (Assets, Integration) and before UD, which also lists it.
        DeviousExpansion,
        UnforgivingDevices,
    ];

    // Nicole's vanilla hair (HairFemaleNord17) and the KS Hairdos hair the optional patch swaps it for (EditorID 0Nomi).
    public static readonly FormKey NicoleVanillaHair = Key(Skyrim, 0x000EAA74);
    public static readonly FormKey NicoleKsHair = Key(KsHairdos, 0x00081919);
    public static readonly FormKey CraftingSmithingForge = Key(Skyrim, 0x00088105);
    // Armor workbench (the tempering table); vanilla armor temper COBJs use it (probed in Skyrim.esm, PLAN.md verified facts).
    public static readonly FormKey CraftingSmithingArmorTable = Key(Skyrim, 0x000ADB78);
    // Perk that lets the player temper an enchanted item; the vanilla temper COBJs' second condition.
    public static readonly FormKey ArcaneBlacksmithPerk = Key(Skyrim, 0x0005218E);
    // SoulGemBlackFilled; the empty SoulGemBlack is 0x0002E500. SoulGem extends MiscObject, so the
    // quest controller's MiscObject property accepts it.
    public static readonly FormKey BlackSoulGemFilled = Key(Skyrim, 0x0002E504);
    // Dwemer Control (docs/spec/quests/dwemer-control.md), probed in Skyrim.esm 2026-12-06: the unlocked
    // TreasDwarvenChestSmall in the Alftand Animonculory entry bedroom (Alftand02, 0x00056C1B), and the cell's
    // persistent door back to the Glacial Ruins (Alftand01). The chest is temporary, so the door is the stage-10
    // marker until the chest's cell loads.
    public static readonly FormKey AlftandAnimonculoryChest = Key(Skyrim, 0x000925B4);
    public static readonly FormKey AlftandAnimonculoryDoor = Key(Skyrim, 0x0005704B);
    // Alftand Animonculory's location; Alftand01 and Alftand02 share it, so location changes miss cell changes.
    public static readonly FormKey AlftandLocation = Key(Skyrim, 0x00018EE1);
    // Alftand's persistent surface map marker: the last-resort fallback if the Animonculory doorway is missing.
    public static readonly FormKey AlftandMapMarker = Key(Skyrim, 0x00015D4A);
    // The vanilla constant-self Fortify effects the Dwemer Implant's wellness abilities are copied from.
    public static readonly FormKey EnchFortifyHealthConstantSelf = Key(Skyrim, 0x000493AA);
    public static readonly FormKey EnchFortifyMagickaConstantSelf = Key(Skyrim, 0x00049504);
    public static readonly FormKey EnchFortifyStaminaConstantSelf = Key(Skyrim, 0x00049507);
    // Armored Soul-Goo recipe ingredients: Ebony Ingot (MiscItem), Red Mountain Flower and Tundra Cotton (Ingredients).
    public static readonly FormKey IngotEbony = Key(Skyrim, 0x0005AD9D);
    public static readonly FormKey MountainFlower01Red = Key(Skyrim, 0x00077E1D);
    public static readonly FormKey TundraCotton = Key(Skyrim, 0x0003F7F8);
    // The Pure Goo Suit (docs/spec/quests/the-pure-goo-suit.md), all Skyrim.esm and probed on 2026-11-18.
    // Yngol Barrow, next to Nicole's farmhouse: its location, its map marker and Yngol's Shade (the barrow's only Boss-ref-type reference).
    public static readonly FormKey YngolBarrowLocation = Key(Skyrim, 0x000192C9);
    // The shrine where vanilla's favor-exit line is suppressed (FEXT INFO 026F64); Nicole's copy keeps that condition.
    public static readonly FormKey ShrineOfBoethiahLocation = Key(Skyrim, 0x000F5BA7);
    public static readonly FormKey YngolBarrowMapMarker = Key(Skyrim, 0x00016271);
    public static readonly FormKey YngolBarrowBoss = Key(Skyrim, 0x000B797E);
    // Vanilla follower system: the DialogueFollower quest, its dismiss topic, the follow package and the factions.
    public static readonly FormKey DialogueFollowerQuest = Key(Skyrim, 0x000750BA);
    public static readonly FormKey DialogueFollowerDismissTopic = Key(Skyrim, 0x0005C80C);
    public static readonly FormKey PlayerFollowerPackage = Key(Skyrim, 0x0005C84B);
    public static readonly FormKey DismissedFollowerFaction = Key(Skyrim, 0x0005C84C);
    public static readonly FormKey PotentialFollowerFaction = Key(Skyrim, 0x0005C84D);
    public static readonly FormKey PlayerFollowerCount = Key(Skyrim, 0x000BCC98);
    public static readonly FormKey PotentialHireling = Key(Skyrim, 0x000BCC9A);
    public static readonly FormKey CurrentHireling = Key(Skyrim, 0x000BD738);
    // Vanilla marriage (Nicole's Ring, probed in Skyrim.esm 2026-11-24): the courting quest RelationshipMarriage with its LoveInterest alias 0,
    // and the factions the proposal reads or sets. Her NPC record lists none of them; the TIF fragment adds them at runtime.
    public static readonly FormKey RelationshipMarriageQuest = Key(Skyrim, 0x00074793);
    public static readonly FormKey PotentialMarriageFaction = Key(Skyrim, 0x00019809);
    public static readonly FormKey JobMiscFaction = Key(Skyrim, 0x00051599);
    public static readonly FormKey MarriageAskedFaction = Key(Skyrim, 0x000FF7F3);
    public static readonly FormKey MarriageExcludedFaction = Key(Skyrim, 0x00047A01);
    public static readonly FormKey PlayerMarriedFaction = Key(Skyrim, 0x000C6472);

    // Nicole's Ring batch B3a (docs/nicoles-ring-probes.md, read from Skyrim.esm, Dragonborn.esm and HearthFires.esm on 2026-11-24): the quests,
    // branches and cell the marriage topic overrides name.
    // The post-wedding quest RelationshipMarriageFIN, its post-wedding blocking branch (02E118's) and its move-later branch (0C57EE's).
    public static readonly FormKey RelationshipMarriageFinQuest = Key(Skyrim, 0x00021382);
    public static readonly FormKey MarriageFinBlockingBranch = Key(Skyrim, 0x0002E436);
    public static readonly FormKey MarriageFinHouseChoiceBranch = Key(Skyrim, 0x000C57FF);
    // The wedding quest RelationshipMarriageWedding and the blocking branch of its scene topic 075CA1.
    public static readonly FormKey RelationshipMarriageWeddingQuest = Key(Skyrim, 0x0007404E);
    public static readonly FormKey MarriageWeddingBlockingBranch = Key(Skyrim, 0x00075CBF);
    // The break-up quest RelationshipMarriageBreakUp and its blocking branch.
    public static readonly FormKey RelationshipMarriageBreakUpQuest = Key(Skyrim, 0x0007431B);
    public static readonly FormKey MarriageBreakUpBranch = Key(Skyrim, 0x0007431E);
    // RiftenTempleofMara, the cell the wedding blocking line tests.
    public static readonly FormKey RiftenTempleOfMaraCell = Key(Skyrim, 0x00016BD7);
    // HousePurchase: vanilla's house-ownership quest, whose <City>HouseVar variables the city house topics test.
    public static readonly FormKey HousePurchaseQuest = Key(Skyrim, 0x000A7B33);
    // HearthFires: BYOHRelationshipAdoptionFaction (the player is in it once a child lives with them), the BYOHRelationshipAdoptable and
    // CCHouseQuest quests (homestead and Creation Club house ownership), and the adoption wedding branch (003D71 and 003D72's).
    public static readonly FormKey ByohAdoptionFaction = Key(HearthFires, 0x000042B0);
    public static readonly FormKey ByohAdoptableQuest = Key(HearthFires, 0x00004291);
    public static readonly FormKey CcHouseQuest = Key(HearthFires, 0x00000DDB);
    public static readonly FormKey MarriageAdoptionBlockingBranch = Key(HearthFires, 0x00003F71);
    // Nicole's Ring batch B3b (probed 2026-11-24): the cooking topic's branch and its meal (an ingestible), the HearthFires adoption quest her
    // "How are the kids?" topic joins, and the kidnapping (BanditAttack2) and skeever quests whose spouse lines she gets.
    public static readonly FormKey MarriageFinCookingBranch = Key(Skyrim, 0x000C646F);
    public static readonly FormKey FoodMarriageMeal = Key(Skyrim, 0x000CD614);
    public static readonly FormKey ByohAdoptionQuest = Key(HearthFires, 0x000042B4);
    public static readonly FormKey ByohBanditAttack2Quest = Key(HearthFires, 0x000008A8);
    public static readonly FormKey ByohBanditAttack2SpouseBranch = Key(HearthFires, 0x000008B1);
    public static readonly FormKey ByohSkeeverQuest = Key(HearthFires, 0x00010A44);
    // The wedding vow INFO "I do. Now and forever." (Skyrim.esm 07478E, the only INFO of topic 074785): only Nicole's voice file is shipped for it.
    public static readonly FormKey MarriageVowInfo = Key(Skyrim, 0x0007478E);
    // A vanilla Sandbox-template package (Aerin's Riften home sandbox) copied for the companion's wait package.
    public static readonly FormKey SandboxPackageSource = Key(Skyrim, 0x00101CD0);
    public static readonly FormKey DefaultRace = Key(Skyrim, 0x00000019);
    public static readonly FormKey Player = Key(Skyrim, 0x00000007);
    public static readonly FormKey GameDaysPassed = Key(Skyrim, 0x00000039);
    public static readonly FormKey PlayerRef = Key(Skyrim, 0x00000014);
    // Vanilla guard dialogue conditions use this dialogue-only faction, not the guard faction.
    public static readonly FormKey GuardDialogueFaction = Key(Skyrim, 0x0002BE3B);
    public static readonly FormKey Wylandriah = Key(Skyrim, 0x00019DEF);
    public static readonly FormKey WylandriahRef = Key(Skyrim, 0x00019DF0);
    public static readonly FormKey NicoleClassSource = Key(Skyrim, 0x0001317A);
    public static readonly FormKey NicoleCombatStyleSource = Key(Skyrim, 0x0003BE1C);
    // Concrete vanilla routines copied and retargeted by the generator. Alvor's work package
    // uses the SandboxWorking template, which includes work furniture; the sleep and eat
    // packages use the matching vanilla templates.
    // MarriageLoveInterestPostWeddingForcegreet: MustComplete, OncePerDay, forcegreet template 03C1C4, topic 02E118, target the player.
    public static readonly FormKey MarriageForcegreetPackageSource = Key(Skyrim, 0x0007D3A8);
    public static readonly FormKey NicoleWorkPackageSource = Key(Skyrim, 0x0001CB07); // AlvorWork8x12
    public static readonly FormKey NicoleEatPackageSource = Key(Skyrim, 0x0001CB09); // AlvorSigridDortheEat20x1
    public static readonly FormKey NicoleSleepPackageSource = Key(Skyrim, 0x000350FB); // AlvorSleepPackage
    // RestoreHealthFFActor: an aimed, harmless Restoration effect whose casting and hit visuals the
    // analysis spell borrows.
    public static readonly FormKey AnalysisVisualEffectSource = Key(Skyrim, 0x0001CEA7);
    public static readonly FormKey SandboxWorkingTemplate = Key(Skyrim, 0x000604EE);
    public static readonly FormKey EatPackageTemplate = Key(Skyrim, 0x00019714);
    public static readonly FormKey SleepPackageTemplate = Key(Skyrim, 0x00019717);
    public static readonly FormKey NicoleRace = Key(Skyrim, 0x00013746); // NordRace
    // CollegeApprenticeConjurationOutfitNoHood: College of Winterhold apprentice robes (slot 32 only)
    // and boots. The former ClothesMageRobesOutfitNoHood used a robe with a built-in hood (slots 31/32/42).
    public static readonly FormKey MageRobesOutfit = Key(Skyrim, 0x000D3DFA);
    public static readonly FormKey MapMarker = Key(Skyrim, 0x00000010);

    // Empty wilderness cell immediately northwest of Yngol Barrow, grid 37,10.
    public static readonly FormKey HouseCell = Key(Skyrim, 0x0000B474);
    public static readonly FormKey JournalInventoryArt = Key(Skyrim, 0x000B7E3D);
    public static readonly FormKey Gold = Key(Skyrim, 0x0000000F);
    public static readonly FormKey MagicDisallowEnchanting = Key(Skyrim, 0x000C27BD);
    public static readonly FormKey VendorNoSale = Key(Skyrim, 0x000FF9FB);
    // Armor-class and armor-slot keywords of the armored Soul-Goo sets: they make the inventory record count as heavy
    // or light armor for perks and as an enchantable cuirass, gauntlets, boots or helmet.
    public static readonly FormKey ArmorHeavy = Key(Skyrim, 0x0006BBD2);
    public static readonly FormKey ArmorLight = Key(Skyrim, 0x0006BBD3);
    // Armor material keywords the vanilla Matching Set perks count on worn apparel (Daedric for heavy, Dragonscale for light);
    // only the rendered armored records carry them.
    public static readonly FormKey ArmorMaterialDaedric = Key(Skyrim, 0x0006BBD4);
    public static readonly FormKey ArmorMaterialDragonscale = Key(Skyrim, 0x0006BBD6);
    public static readonly FormKey ArmorCuirass = Key(Skyrim, 0x0006C0EC);
    public static readonly FormKey ArmorGauntlets = Key(Skyrim, 0x0006C0EF);
    public static readonly FormKey ArmorBoots = Key(Skyrim, 0x0006C0ED);
    public static readonly FormKey ArmorHelmet = Key(Skyrim, 0x0006C0EE);
    public static readonly FormKey SexLabNoStrip = Key(SexLab, 0x0002F16E);

    public static readonly FormKey ZadDeviousBelt = Key(DeviousAssets, 0x00003330);
    public static readonly FormKey ZadDeviousBra = Key(DeviousAssets, 0x00003DFA);
    public static readonly FormKey ZadDeviousCollar = Key(DeviousAssets, 0x00003DF7);
    public static readonly FormKey ZadDeviousArmCuffs = Key(DeviousAssets, 0x00003DF9);
    public static readonly FormKey ZadDeviousLegCuffs = Key(DeviousAssets, 0x00003DF8);
    public static readonly FormKey ZadDeviousSuit = Key(DeviousAssets, 0x0002AFA3);
    public static readonly FormKey ZadDeviousGloves = Key(DeviousAssets, 0x0002AFA1);
    public static readonly FormKey ZadDeviousBoots = Key(DeviousAssets, 0x00027F29);
    public static readonly FormKey ZadDeviousHood = Key(DeviousAssets, 0x0002AFA2);
    // The harness and corset keywords: the Soul-Goo monitor pushes scripted harnesses and corsets off a catsuit wearer
    // (docs/spec/devices/soul-goo.md "Soul-Goo set").
    public static readonly FormKey ZadDeviousHarness = Key(DeviousAssets, 0x00017C43);
    public static readonly FormKey ZadDeviousCorset = Key(DeviousAssets, 0x00027F28);
    public static readonly FormKey ZadPermitOral = Key(DeviousAssets, 0x0000FAC9);
    // zad_PermitAnal (KYWD in Devious Devices - Assets.esm, EDID read from the pinned checkout): a belt carrying it leaves the anal hole
    // reachable. The Autonomous belt must not carry it.
    public static readonly FormKey ZadPermitAnal = Key(DeviousAssets, 0x0000FACA);
    public static readonly FormKey ZadDeviousGag = Key(DeviousAssets, 0x00007EB8);
    // Gag speak (docs/spec/npcs-and-places.md "Gag speak"): Integration's faction that makes Devious Interests skip an NPC,
    // DD's gag quest (its ::canTalk_var gates the gag branches) and the keyword on a gag that blocks even a follower's help.
    public static readonly FormKey ZadDisableDialogueFaction = Key(DeviousIntegration, 0x0004653B);
    public static readonly FormKey ZadGagQuest = Key(DeviousIntegration, 0x0002B5EF);
    public static readonly FormKey ZadDeviousGagQuest = Key(DeviousIntegration, 0x0002B07E);
    // Skyrim.esm's CurrentFollowerFaction. Her runtime membership comes from SetFollower; her NPC record must not list it as a static
    // member (NicoleVerifier.cs:59); our own follower dialogue conditions on it.
    public static readonly FormKey CurrentFollowerFaction = Key(Skyrim, 0x0005C84E);
    public static readonly FormKey ZadLockable = Key(DeviousAssets, 0x00003894);
    // Arm restraint keywords (bondage mode): DD's heavy bondage and armbinder, Expansion's boxbinder, butterfly and
    // hide-arms, Integration's hide-hands and no-hide, and UD's invisible heavy bondage.
    public static readonly FormKey ZadDeviousHeavyBondage = Key(DeviousIntegration, 0x0005226C);
    public static readonly FormKey ZadDeviousArmbinder = Key(DeviousAssets, 0x0000CA3A);
    public static readonly FormKey ZadDeviousBoxbinder = Key(DeviousExpansion, 0xA20070);
    public static readonly FormKey ZadDeviousButterfly = Key(DeviousExpansion, 0xA100A9);
    public static readonly FormKey ZadHideHands = Key(DeviousIntegration, 0xA200BB);
    public static readonly FormKey ZadHideArms = Key(DeviousExpansion, 0xA10036);
    // DD NG's device hider never hides an armor with this keyword (Hider.cpp:45-49, IsValidForHide :125-129).
    public static readonly FormKey ZadNoHide = Key(DeviousIntegration, 0x00043F84);
    public static readonly FormKey UdInvisibleHeavyBondage = Key(UnforgivingDevices, 0x00156EEE);
    public static readonly FormKey ZadPlugAnal = Key(DeviousAssets, 0x0001DD7D);
    public static readonly FormKey ZadPlugVaginal = Key(DeviousAssets, 0x0001DD7C);
    public static readonly FormKey ZadPiercingsVaginal = Key(DeviousAssets, 0x00023E70);
    public static readonly FormKey ZadPiercingsNipple = Key(DeviousAssets, 0x0000CA39);
    // DD NG's Jeweled Rings (Nipples) (Soulgem) in Devious Devices - Expansion.esm, the Autonomous nipple piercings' look: the
    // inventory zadNG_RingsNsoulInventory, the rendered zadNG_ringsNSoul_scriptInstance (slot 51) and its ArmorAddon zadNG_RingsNSoulAA
    // (slot 51, devious\devices\ringsNSoul_1.nif).
    public static readonly FormKey RingsNipplePiercingInventory = Key(DeviousExpansion, 0xA10076);
    public static readonly FormKey RingsNipplePiercingRendered = Key(DeviousExpansion, 0xA10077);
    public static readonly FormKey RingsNipplePiercingAddon = Key(DeviousExpansion, 0xA10075);
    // The Assets Steel bra's ArmorAddon zad_braPaddedAA (slot 56 only): the Autonomous bra copies it and adds slot 51, as DD's Black
    // Lustrous bra addon (Expansion 0x0012D3) has both, so a piercing addon on slot 51 stays hidden under the bra.
    public static readonly FormKey SteelBraAddon = Key(DeviousAssets, 0x000012C7);
    // Source ArmorAddon for the custom texture; only read at build time, not linked by the ESP.
    public static readonly FormKey BeltLatexBlackArmature = Key(DeviousExpansion, 0x00058633);
    public static readonly FormKey BraLatexBlackArmature = Key(DeviousExpansion, 0x0012D3);
    // zadx_cuffs_Padded_Collar_ls_BlackAA: one "cuffsPaddedCollar" alternate texture at index 0.
    public static readonly FormKey CollarLatexBlackArmature = Key(DeviousExpansion, 0x001850);
    // zadx_cuffs_Padded_Arms_ls_BlackAA / _Legs_ls_BlackAA: "cuffsPaddedArms" / "cuffsPaddedLegs"
    // alternate texture at index 0, read from the rendered ARMOs' DD records.
    public static readonly FormKey ArmCuffsLatexBlackArmature = Key(DeviousExpansion, 0x00184D);
    public static readonly FormKey LegCuffsLatexBlackArmature = Key(DeviousExpansion, 0x001855);
    // DD's Lustrous Black inventory ARMOs: build-time sources for the world model path and its
    // ARMO alternate textures (MO2S/MO4S), not linked by the ESP.
    public static readonly FormKey BeltLatexBlackInventory = Key(DeviousExpansion, 0x058630);
    public static readonly FormKey BraLatexBlackInventory = Key(DeviousExpansion, 0x058626);
    public static readonly FormKey CollarLatexBlackInventory = Key(DeviousExpansion, 0x001856);
    public static readonly FormKey ArmCuffsLatexBlackInventory = Key(DeviousExpansion, 0x001862);
    public static readonly FormKey LegCuffsLatexBlackInventory = Key(DeviousExpansion, 0x00185C);

    // DD's Black Ebonite / black latex devices behind the Black Soul-Goo set (docs/spec/devices/soul-goo.md "Soul-Goo set").
    // The inventory ARMOs are build-time sources for the world model; the ARMAs are linked directly by the rendered ARMOs.
    public static readonly FormKey SoulGooBeltInventorySource = Key(DeviousExpansion, 0xA2001E); // zadNG_beltEboniteBlack_ID
    public static readonly FormKey SoulGooCatsuitInventorySource = Key(DeviousExpansion, 0xA1001B); // zadNG_CatsuitLatexBlack_ID
    public static readonly FormKey SoulGooGlovesInventorySource = Key(DeviousExpansion, 0x03D2C6); // zadx_catsuit_gloves_black_Inventory
    public static readonly FormKey SoulGooBootsInventorySource = Key(DeviousExpansion, 0x03D2D4); // zadx_catsuit_balletboots_black_Inventory
    public static readonly FormKey SoulGooHoodInventorySource = Key(DeviousExpansion, 0x03D859); // zadx_hood_rubber_openeyesmouth_black_Inventory
    // The Autonomous Master's temporary Pet task suit: DD Expansion's Black Leather Pet Suit.
    public static readonly FormKey PetSuitBlackInventory = Key(DeviousExpansion, 0x04ACE8);
    public static readonly FormKey PetSuitBlackRendered = Key(DeviousExpansion, 0x04ACE9);
    public static readonly FormKey SoulGooBeltArmature = Key(DeviousExpansion, 0xA20020);
    // DD's Red and White Ebonite belts behind the Red and White Soul-Goo Chastity Belts. Their rendered ARMOs
    // (0xA20027, 0xA20029) are not used: the build links the ARMAs below from our own rendered records.
    public static readonly FormKey SoulGooBeltRedInventorySource = Key(DeviousExpansion, 0xA20026); // zadNG_beltEboniteRed_ID
    public static readonly FormKey SoulGooBeltRedArmature = Key(DeviousExpansion, 0xA20024); // zadNG_beltEboniteRed_AA
    public static readonly FormKey SoulGooBeltWhiteInventorySource = Key(DeviousExpansion, 0xA20028); // zadNG_beltEboniteWhite_ID
    public static readonly FormKey SoulGooBeltWhiteArmature = Key(DeviousExpansion, 0xA20025); // zadNG_beltEboniteWhite_AA
    public static readonly FormKey SoulGooCatsuitArmature = Key(DeviousExpansion, 0xA1001D);
    public static readonly FormKey SoulGooGlovesArmature = Key(DeviousExpansion, 0x03D2C2);
    public static readonly FormKey SoulGooBootsArmature = Key(DeviousExpansion, 0x03D2D3);
    public static readonly FormKey SoulGooHoodArmature = Key(DeviousExpansion, 0x03D854);
    public static readonly FormKey SoulGooHoodArgonianArmature = Key(DeviousExpansion, 0x20025B);
    public static readonly FormKey SoulGooHoodKhajiitArmature = Key(DeviousExpansion, 0x200264);
    public static readonly FormKey SoulGooHoodOrcArmature = Key(DeviousExpansion, 0x20026C);

    // Nicole's own large ball gags (bondage mode, docs/spec/quests/nicoles-ring.md "Bondage"): DD Expansion's Black, Red and White
    // "Ebonite Gag (Large Ball) (Harness)" (probed on 2026-11-25 in DD NG). Per color the inventory ARMO is the build-time source of the world
    // model and the rendered ARMO's ArmorAddons are linked directly; the Black one has four more race ArmorAddons (Argonian, Khajiit, Orc, Elf).
    public static readonly FormKey BondageGagBlackInventorySource = Key(DeviousExpansion, 0x047C07); // zadx_GagEboniteHarnessBallBig_Inventory
    public static readonly FormKey[] BondageGagBlackArmatures =
    [
        Key(DeviousExpansion, 0x047C02), Key(DeviousExpansion, 0x200007), Key(DeviousExpansion, 0x20002F), Key(DeviousExpansion, 0x20010A),
        Key(DeviousExpansion, 0x2000D0),
    ];
    public static readonly FormKey BondageGagRedInventorySource = Key(DeviousExpansion, 0x001D9A); // zadx_RDEGagEboniteHarnessBallBig_Inventory
    public static readonly FormKey BondageGagRedArmature = Key(DeviousExpansion, 0x001D97);
    public static readonly FormKey BondageGagWhiteInventorySource = Key(DeviousExpansion, 0x001DAC); // zadx_WTEGagEboniteHarnessBallBig_Inventory
    public static readonly FormKey BondageGagWhiteArmature = Key(DeviousExpansion, 0x001D9E);
    // The rendered gags' own keywords and enchantment: the dial-lock gag keyword, the large-gag keyword and zad_enchGag (all Integration).
    public static readonly FormKey ZadDialGagHard = Key(DeviousIntegration, 0x0007C51F);
    public static readonly FormKey ZadDeviousGagLarge = Key(DeviousIntegration, 0x000840F7);
    public static readonly FormKey GagEnchantment = Key(DeviousIntegration, 0x0002B078);

    // DD Expansion's black ebonite arm restraints (bondage mode); the armbinder is DD NG's "(New)" one. The inventory ARMOs are
    // build-time sources for the world model; the rendered records (A00000, A2006F, A1009E) supply the ARMAs and enchantments.
    public static readonly FormKey SoulGooArmbinderInventorySource = Key(DeviousExpansion, 0xA00001); // zadNG_BLEArmbinderNewInventory, "Black Ebonite Armbinder (New)"
    public static readonly FormKey SoulGooBoxbinderInventorySource = Key(DeviousExpansion, 0xA2006E); // zadNG_BoxbinderEboniteBlack_ID
    public static readonly FormKey SoulGooButterflyInventorySource = Key(DeviousExpansion, 0xA1009D); // zadNG_ButterflyBlackEbonite_ID
    public static readonly FormKey SoulGooArmbinderArmature = Key(DeviousExpansion, 0xA00013); // zadNG_BLEArmbinderNewAA
    public static readonly FormKey SoulGooBoxbinderArmature = Key(DeviousExpansion, 0xA20071);
    public static readonly FormKey SoulGooButterflyArmature = Key(DeviousExpansion, 0xA1009F);
    // zad_EnchHeavyBondage (armbinder, boxbinder and UD's invisible armbinder) and the butterfly's own.
    public static readonly FormKey HeavyBondageEnchantment = Key(DeviousIntegration, 0x00068BDB);
    public static readonly FormKey SoulGooButterflyEnchantment = Key(DeviousExpansion, 0x04A21D);

    // DD Expansion's red and white sources of the armored Soul-Goo sets (Black reuses the SoulGoo* fields above, except the
    // boots): the inventory record the world model is copied from and the armature the rendered record links.
    public static readonly FormKey ArmouredBlackBootsInventorySource = Key(DeviousExpansion, 0xA20085);
    public static readonly FormKey ArmouredBlackBootsArmature = Key(DeviousExpansion, 0xA20084);
    public static readonly FormKey SoulCatsuitRedInventorySource = Key(DeviousExpansion, 0xA10023);
    public static readonly FormKey SoulCatsuitRedArmature = Key(DeviousExpansion, 0xA10025);
    public static readonly FormKey SoulCatsuitWhiteInventorySource = Key(DeviousExpansion, 0xA10027);
    public static readonly FormKey SoulCatsuitWhiteArmature = Key(DeviousExpansion, 0xA10029);
    public static readonly FormKey SoulGlovesRedInventorySource = Key(DeviousExpansion, 0x03D91A);
    public static readonly FormKey SoulGlovesRedArmature = Key(DeviousExpansion, 0x03D8A7);
    public static readonly FormKey SoulGlovesWhiteInventorySource = Key(DeviousExpansion, 0x03D91E);
    public static readonly FormKey SoulGlovesWhiteArmature = Key(DeviousExpansion, 0x03D8A9);
    public static readonly FormKey SoulHoodRedInventorySource = Key(DeviousExpansion, 0x001843);
    public static readonly FormKey SoulHoodRedArmature = Key(DeviousExpansion, 0x00183E);
    public static readonly FormKey SoulHoodWhiteInventorySource = Key(DeviousExpansion, 0x05850A);
    public static readonly FormKey SoulHoodWhiteArmature = Key(DeviousExpansion, 0x05850C);
    public static readonly FormKey SoulBootsRedInventorySource = Key(DeviousExpansion, 0xA200A4);
    public static readonly FormKey SoulBootsRedArmature = Key(DeviousExpansion, 0xA20096);
    public static readonly FormKey SoulBootsWhiteInventorySource = Key(DeviousExpansion, 0xA200AC);
    public static readonly FormKey SoulBootsWhiteArmature = Key(DeviousExpansion, 0xA200A0);

    // DD Expansion's red and white arm restraints (bondage mode), per color and kind, like the black ones above; the armbinders
    // are DD NG's "(New)" ebonite ones.
    public static readonly FormKey SoulArmbinderRedInventorySource = Key(DeviousExpansion, 0xA0001C); // zadNG_RDEArmbinderNewInventory
    public static readonly FormKey SoulArmbinderRedArmature = Key(DeviousExpansion, 0xA00022); // zadNG_RDEArmbinderNewAA
    public static readonly FormKey SoulBoxbinderRedInventorySource = Key(DeviousExpansion, 0xA20074);
    public static readonly FormKey SoulBoxbinderRedArmature = Key(DeviousExpansion, 0xA20072);
    public static readonly FormKey SoulButterflyRedInventorySource = Key(DeviousExpansion, 0xA100A5);
    public static readonly FormKey SoulButterflyRedArmature = Key(DeviousExpansion, 0xA100A3);
    public static readonly FormKey SoulArmbinderWhiteInventorySource = Key(DeviousExpansion, 0xA00016); // zadNG_WTEArmbinderNewInventory
    public static readonly FormKey SoulArmbinderWhiteArmature = Key(DeviousExpansion, 0xA00018); // zadNG_WTEArmbinderNewAA
    public static readonly FormKey SoulBoxbinderWhiteInventorySource = Key(DeviousExpansion, 0xA20076);
    public static readonly FormKey SoulBoxbinderWhiteArmature = Key(DeviousExpansion, 0xA20073);
    public static readonly FormKey SoulButterflyWhiteInventorySource = Key(DeviousExpansion, 0xA100A7);
    public static readonly FormKey SoulButterflyWhiteArmature = Key(DeviousExpansion, 0xA100A4);

    // DD Expansion's stray texture set 0x000D62, which the Goo-Steel and Warded textures must never override.
    public static readonly FormKey DdBeltTextureSetOverride = Key(DeviousExpansion, 0x000D62);

    public static readonly FormKey ZadInventoryDevice = Key(DeviousIntegration, 0x0002B5F0);
    public static readonly FormKey ZadBlockGeneric = Key(DeviousIntegration, 0x000429FB);
    public static readonly FormKey ZadQuestItem = Key(DeviousIntegration, 0x0005AEA8);
    public static readonly FormKey DdLibsQuest = Key(DeviousIntegration, 0x0000F624);
    public static readonly FormKey SteelBeltInventory = Key(DeviousIntegration, 0x00009A7B);
    public static readonly FormKey SteelBraInventory = Key(DeviousIntegration, 0x0001775A);
    public static readonly FormKey SteelArmCuffsInventory = Key(DeviousIntegration, 0x0001775B);
    public static readonly FormKey SteelCollarInventory = Key(DeviousIntegration, 0x0001775C);
    public static readonly FormKey SteelLegCuffsInventory = Key(DeviousIntegration, 0x0001775D);
    public static readonly FormKey SteelCollarPostureInventory = Key(DeviousIntegration, 0x00017759);
    public static readonly FormKey SteelBeltRendered = Key(DeviousAssets, 0x00000D62);
    public static readonly FormKey SteelBraRendered = Key(DeviousAssets, 0x000012D4);
    public static readonly FormKey SteelCollarPostureRendered = Key(DeviousAssets, 0x000012D2);
    public static readonly FormKey SteelArmCuffsRendered = Key(DeviousAssets, 0x000012D3);
    public static readonly FormKey SteelLegCuffsRendered = Key(DeviousAssets, 0x000012D5);
    public static readonly FormKey GenitalPiercingInventory = Key(DeviousIntegration, 0x00047566);
    public static readonly FormKey GenitalPiercingRendered = Key(DeviousAssets, 0x000243D5);
    public static readonly FormKey NipplePiercingInventory = Key(DeviousIntegration, 0x000409A2);
    public static readonly FormKey NipplePiercingRendered = Key(DeviousAssets, 0x00023E6F);
    public static readonly FormKey IronPlugVaginal = Key(DeviousAssets, 0x00018711);
    public static readonly FormKey IronPlugAnal = Key(DeviousAssets, 0x00018712);
    // The inventory records above are also the rendered DD records' source look; the build links their own ARMAs directly.
    public static readonly FormKey DwarvenCenturionCoreModel = Key(Skyrim, 0x000F4983);
    public const string DwarvenCenturionCoreModelPath = @"Clutter\Dwemer\CenturionDynamoCore01.nif";

    public static readonly FormKey UdInventoryDevice = Key(UnforgivingDevices, 0x001553DD);
    public static readonly FormKey UdUnforgivingDevice = Key(UnforgivingDevices, 0x0011A352);
    public static readonly FormKey ConcentratedGoo = Key(UnforgivingDevices, 0x001553DF);
    // UDCustomDeviceMain's quest; the same form GooBelt_InitScript resolves at runtime.
    public static readonly FormKey UdCustomDeviceQuest = Key(UnforgivingDevices, 0x0015E73C);
    // The Goo Evolution fitting devices (inventory items), locked on in this order.
    // UD_ModEvolveHitEffect_SPELL: the spell UnforgivingDevices.esp assigns to UD_ModOutcome_Evolution's
    // EvolveExplosion property (VMAD of the MISC record UD_ModOutcome_Evolution, 0x014FBF), cast on the
    // wearer when a device evolves.
    public static readonly FormKey UdEvolveExplosionSpell = Key(UnforgivingDevices, 0x0150E9);
    public static readonly FormKey DcWardCharm = Key(DeviousCurses, 0x000845);
    public static readonly FormKey UdCursedAnalPlugInventory = Key(UnforgivingDevices, 0x0013C471);
    public static readonly FormKey UdCursedVaginalPlugInventory = Key(UnforgivingDevices, 0x000120CA);
    public static readonly FormKey UdJeweledClitoralPiercingInventory = Key(UnforgivingDevices, 0x0013FFB7);

    // Prefer the shared build-input folder: tools/deps is where the pinned checkouts and
    // a copied Skyrim.esm live, so one copy serves every build. ../Skyrim.esm keeps the
    // older sibling-checkout layout working. The relative candidates resolve from the
    // working directory, which is the repo root; tools/build-package.sh cds there before
    // dotnet run, and BuildOptions.FromEnvironment is the only consumer.
    public static string SkyrimSource
    {
        get
        {
            var configured = Environment.GetEnvironmentVariable("GOOBELT_SKYRIM_SOURCE");
            if (!string.IsNullOrWhiteSpace(configured))
            {
                return configured;
            }
            var shared = Path.Combine("tools", "deps", "Skyrim.esm");
            return File.Exists(shared) ? shared : Path.Combine("..", "Skyrim.esm");
        }
    }

    // GOOBELT_DD_SOURCE first, then the sibling DD NG checkout, then the pinned tools/deps checkout.
    public static string DeviousExpansionSource
    {
        get
        {
            var configured = Environment.GetEnvironmentVariable("GOOBELT_DD_SOURCE");
            if (!string.IsNullOrWhiteSpace(configured))
            {
                return configured;
            }
            return Path.Combine("tools", "deps", "DeviousDevicesNG", "Devious Devices - Expansion.esm");
        }
    }

    // Devious Devices Integration/Assets are read for the Steel set, Iron Plugs and piercings. They live beside the
    // Expansion source in both the sibling checkout and the pinned deps checkout.
    public static string DeviousIntegrationSource => SiblingDdSource("Devious Devices - Integration.esm");
    public static string DeviousAssetsSource => SiblingDdSource("Devious Devices - Assets.esm");

    private static string SiblingDdSource(string fileName)
    {
        var expansion = DeviousExpansionSource;
        var beside = Path.Combine(Path.GetDirectoryName(expansion) ?? string.Empty, fileName);
        if (File.Exists(beside))
        {
            return beside;
        }
        var sibling = Path.Combine("..", "DeviousDevicesNG", fileName);
        if (File.Exists(sibling))
        {
            return sibling;
        }
        return Path.Combine("tools", "deps", "DeviousDevicesNG", fileName);
    }
    public const string SoulKeyModel = @"Clutter\Key01.nif";
    public const string JournalModel = @"Clutter\Books\JournalLowPoly01.nif";
    // ArmorAddon model paths are relative to Data\Meshes; the source ARMA raw path is
    // Devious\Devices\beltPadded_1.nif (no Meshes\ prefix).
    public const string LatexBeltModel = @"Devious\Devices\beltPadded_1.nif";
    public const string LatexBraModel = @"Devious\Devices\braPadded_1.nif";
    public const string LatexCollarModel = @"Devious\Devices\cuffsPaddedCollar_1.nif";
    public const string LatexArmCuffsModel = @"Devious\Devices\cuffsPaddedArms_1.nif";
    public const string LatexLegCuffsModel = @"Devious\Devices\cuffsPaddedLegs_1.nif";
    // TextureSet paths are relative to Data\Textures: do NOT include a "textures\"
    // prefix, use backslashes, and match the on-disk case (Linux/Proton is case-sensitive).
    // DD's own Lustrous Black strings, read from its TextureSet records (belt 0x000D62, bra
    // 0x05862A); the files come from the installed Devious Devices, not from this mod.
    public const string GooSteelBeltDiffusePath = @"devious\devices\Naaitsab\lustrous\beltPadded_ls_black_d.dds";
    public const string GooSteelBeltNormalPath = @"devious\devices\Naaitsab\lustrous\beltPadded_ls_n.dds";
    public const string GooSteelBeltEnvironmentMaskPath = @"devious\devices\Naaitsab\lustrous\beltPadded_ls_em.dds";
    public const string GooSteelBraDiffusePath = @"devious\devices\Naaitsab\lustrous\braPadded_ls_black_d.dds";
    public const string GooSteelBraNormalPath = @"devious\devices\Naaitsab\lustrous\braPadded_ls_n.dds";
    public const string GooSteelBraEnvironmentMaskPath = @"devious\devices\Naaitsab\lustrous\braPadded_ls_em.dds";
    public const string DdEnvironmentPath = @"devious\cubemaps\zad_chitin_e.dds";
    // Warded texture sets: one constant per slot so each can be repointed in one place (all use DdEnvironmentPath).
    public const string WardedBeltDiffusePath = @"goobelt\warded1\belt_wards_d.dds";
    public const string WardedBeltNormalPath = @"goobelt\warded1\belt_wards_n.dds";
    public const string WardedBeltEnvironmentMaskPath = @"goobelt\warded1\belt_wards_em.dds";
    public const string WardedBraDiffusePath = @"goobelt\warded1\bra_wards_d.dds";
    public const string WardedBraNormalPath = @"goobelt\warded1\bra_wards_n.dds";
    public const string WardedBraEnvironmentMaskPath = @"goobelt\warded1\bra_wards_em.dds";
    public const string WardedCollarDiffusePath = @"goobelt\warded1\collar_ward_d.dds";
    public const string WardedCollarNormalPath = @"goobelt\warded1\collar_ward_n.dds";
    public const string WardedCollarEnvironmentMaskPath = @"goobelt\warded1\collar_ward_em.dds";
    public const string WardedArmCuffsDiffusePath = @"goobelt\warded1\armcuffs_ward_d.dds";
    public const string WardedArmCuffsNormalPath = @"goobelt\warded1\armcuffs_ward_n.dds";
    public const string WardedArmCuffsEnvironmentMaskPath = @"goobelt\warded1\armcuffs_ward_em.dds";
    public const string WardedLegCuffsDiffusePath = @"goobelt\warded1\legcuffs_ward_d.dds";
    public const string WardedLegCuffsNormalPath = @"goobelt\warded1\legcuffs_ward_n.dds";
    public const string WardedLegCuffsEnvironmentMaskPath = @"goobelt\warded1\legcuffs_ward_em.dds";

    // Vanilla spells and perks Nicole's profile gives her (Npcs.Spells and Npcs.Perks); the DLC spells she carries come from
    // Dragonborn, and the Dawnguard spell keys below are excluded from Npcs.Spells.
    // Spells:
    public static readonly FormKey SpellOakflesh = Key(Skyrim, 0x0005AD5C); // Oakflesh
    public static readonly FormKey SpellStoneflesh = Key(Skyrim, 0x0005AD5D); // Stoneflesh
    public static readonly FormKey SpellIronflesh = Key(Skyrim, 0x00051B16); // Ironflesh
    public static readonly FormKey SpellEbonyflesh = Key(Skyrim, 0x0005AD5E); // Ebonyflesh
    public static readonly FormKey SpellParalyze = Key(Skyrim, 0x0005AD5F); // Paralyze
    public static readonly FormKey SpellConjureFamiliar = Key(Skyrim, 0x000640B6); // Conjure Familiar
    public static readonly FormKey SpellConjureFlameAtronach = Key(Skyrim, 0x000204C3); // Conjure Flame Atronach
    public static readonly FormKey SpellConjureFrostAtronach = Key(Skyrim, 0x000204C4); // Conjure Frost Atronach
    public static readonly FormKey SpellConjureStormAtronach = Key(Skyrim, 0x000204C5); // Conjure Storm Atronach
    public static readonly FormKey SpellConjureDremoraLord = Key(Skyrim, 0x0010DDEC); // Conjure Dremora Lord
    public static readonly FormKey SpellRaiseZombie = Key(Skyrim, 0x0007E8E1); // Raise Zombie
    public static readonly FormKey SpellReanimateCorpse = Key(Skyrim, 0x00065BD7); // Reanimate Corpse
    public static readonly FormKey SpellRevenant = Key(Skyrim, 0x00096D94); // Revenant
    public static readonly FormKey SpellDreadZombie = Key(Skyrim, 0x00096D95); // Dread Zombie
    public static readonly FormKey SpellHealing = Key(Skyrim, 0x00012FCC); // Healing
    public static readonly FormKey SpellFastHealing = Key(Skyrim, 0x0002F3B8); // Fast Healing
    public static readonly FormKey SpellCloseWounds = Key(Skyrim, 0x000B62EF); // Close Wounds
    public static readonly FormKey SpellGrandHealing = Key(Skyrim, 0x000B62EE); // Grand Healing
    public static readonly FormKey SpellLesserWard = Key(Skyrim, 0x00013018); // Lesser Ward
    public static readonly FormKey SpellSteadfastWard = Key(Skyrim, 0x000211F1); // Steadfast Ward
    public static readonly FormKey SpellGreaterWard = Key(Skyrim, 0x000211F0); // Greater Ward
    // Undead-only spells Nicole deliberately does not carry: the combat AI does not target-gate their
    // effects, so it wastes casts on living targets. Kept as named FormKeys for Npcs.UndeadOnlySpells
    // and NicoleVerifier's exclusion check.
    public static readonly FormKey SpellTurnUndead = Key(Skyrim, 0x0005DD5D); // Turn Undead
    public static readonly FormKey SpellTurnGreaterUndead = Key(Skyrim, 0x0005DD5E); // Turn Greater Undead
    public static readonly FormKey SpellRepelUndead = Key(Skyrim, 0x0005DD60); // Repel Undead
    public static readonly FormKey SpellSunFire = Key(Dawnguard, 0x00003F52); // Sun Fire (DLC1SunFire)
    public static readonly FormKey SpellVampiresBane = Key(Dawnguard, 0x000038B6); // Vampire's Bane (DLC1VampiresBane)
    public static readonly FormKey SpellPoisonRune = Key(Dragonborn, 0x0001D74B); // Poison Rune (DLC2PoisonRune)
    public static readonly FormKey SpellAshShell = Key(Dragonborn, 0x00017731); // Ash Shell (DLC2AshShell)
    public static readonly FormKey SpellConjureSeeker = Key(Dragonborn, 0x00033C66); // Conjure Seeker (DLC2ConjureSeeker)
    public static readonly FormKey SpellConjureAshSpawn = Key(Dragonborn, 0x0001CDF6); // Conjure Ash Spawn (DLC2ConjureAshSpawn)
    // Perks:
    public static readonly FormKey PerkAlterationNovice = Key(Skyrim, 0x000F2CA6); // Alteration Novice
    public static readonly FormKey PerkAlterationApprentice = Key(Skyrim, 0x000C44B7); // Alteration Apprentice
    public static readonly FormKey PerkAlterationAdept = Key(Skyrim, 0x000C44B8); // Alteration Adept
    public static readonly FormKey PerkAlterationExpert = Key(Skyrim, 0x000C44B9); // Alteration Expert
    public static readonly FormKey PerkAlterationDualCasting = Key(Skyrim, 0x000153CD); // Alteration Dual Casting
    public static readonly FormKey PerkMageArmor30 = Key(Skyrim, 0x000D7999); // Mage Armor 30
    public static readonly FormKey PerkMageArmor50 = Key(Skyrim, 0x000D799A); // Mage Armor 50
    public static readonly FormKey PerkMagicResistance30 = Key(Skyrim, 0x00053128); // Magic Resistance 30
    public static readonly FormKey PerkMagicResistance50 = Key(Skyrim, 0x00053129); // Magic Resistance 50
    public static readonly FormKey PerkStability = Key(Skyrim, 0x000581FC); // Stability
    public static readonly FormKey PerkConjurationNovice = Key(Skyrim, 0x000F2CA7); // Conjuration Novice
    public static readonly FormKey PerkConjurationApprentice = Key(Skyrim, 0x000C44BB); // Conjuration Apprentice
    public static readonly FormKey PerkConjurationAdept = Key(Skyrim, 0x000C44BC); // Conjuration Adept
    public static readonly FormKey PerkConjurationExpert = Key(Skyrim, 0x000C44BD); // Conjuration Expert
    public static readonly FormKey PerkConjurationDualCasting = Key(Skyrim, 0x000153CE); // Conjuration Dual Casting
    public static readonly FormKey PerkAtromancy = Key(Skyrim, 0x000CB419); // Atromancy
    public static readonly FormKey PerkElementalPotency = Key(Skyrim, 0x000CB41A); // Elemental Potency
    public static readonly FormKey PerkNecromancy = Key(Skyrim, 0x000581DD); // Necromancy
    public static readonly FormKey PerkDarkSouls = Key(Skyrim, 0x000581DE); // Dark Souls
    public static readonly FormKey PerkRestorationNovice = Key(Skyrim, 0x000F2CAA); // Restoration Novice
    public static readonly FormKey PerkRestorationApprentice = Key(Skyrim, 0x000C44C7); // Restoration Apprentice
    public static readonly FormKey PerkRestorationAdept = Key(Skyrim, 0x000C44C8); // Restoration Adept
    public static readonly FormKey PerkRestorationExpert = Key(Skyrim, 0x000C44C9); // Restoration Expert
    public static readonly FormKey PerkRestorationDualCasting = Key(Skyrim, 0x000153D1); // Restoration Dual Casting
    public static readonly FormKey PerkRecovery30 = Key(Skyrim, 0x000581F4); // Recovery 30
    public static readonly FormKey PerkRecovery50 = Key(Skyrim, 0x000581F5); // Recovery 50
    public static readonly FormKey PerkRegeneration = Key(Skyrim, 0x000581F8); // Regeneration
    public static readonly FormKey PerkRespite = Key(Skyrim, 0x000581F9); // Respite
    public static readonly FormKey PerkWardAbsorb = Key(Skyrim, 0x00068BCC); // Ward Absorb

    // Nicole's location comments (docs/spec/quests/the-pure-goo-suit.md "Location comments"), probed from Skyrim.esm and Dawnguard.esm on 2026-11-19.
    public static readonly FormKey WICommentEntrances = Key(Skyrim, 0x0004C5BA); // WICommentEntrances (keyword)
    public static readonly FormKey WICommentSetPiece = Key(Skyrim, 0x0004C5D6); // WICommentSetPiece (keyword)
    public static readonly FormKey WICommentDanger = Key(Skyrim, 0x0004C6D2); // WICommentDanger (keyword)
    public static readonly FormKey LocSetNordicRuin = Key(Skyrim, 0x000130F2); // LocSetNordicRuin (keyword)
    public static readonly FormKey LocSetDwarvenRuin = Key(Skyrim, 0x000130F0); // LocSetDwarvenRuin (keyword)
    public static readonly FormKey LocTypeFalmerHive = Key(Skyrim, 0x000130E4); // LocTypeFalmerHive (keyword)
    public static readonly FormKey LocTypeWarlockLair = Key(Skyrim, 0x000130EC); // LocTypeWarlockLair (keyword)
    public static readonly FormKey LocTypeVampireLair = Key(Skyrim, 0x000130EB); // LocTypeVampireLair (keyword)

    // The Autonomous Master safety gate and Pet locations (docs/spec/devices/autonomous-master.md).
    public static readonly FormKey LocTypeDungeon = Key(Skyrim, 0x000130DB); // LocTypeDungeon (keyword)
    public static readonly FormKey LocTypeCity = Key(Skyrim, 0x00013168); // LocTypeCity (keyword)
    public static readonly FormKey LocTypeTown = Key(Skyrim, 0x00013166); // LocTypeTown (keyword)
    public static readonly FormKey LocTypeInn = Key(Skyrim, 0x0001CB87); // LocTypeInn (keyword)
    public static readonly FormKey LocTypeDwelling = Key(Skyrim, 0x000130DC); // LocTypeDwelling (keyword)
    public static readonly FormKey LocTypeHouse = Key(Skyrim, 0x0001CB85); // LocTypeHouse (keyword)
    public static readonly FormKey LocTypePlayerHouse = Key(Skyrim, 0x000FC1A3); // LocTypePlayerHouse (keyword)
    public static readonly FormKey WIFollowerCommentNode = Key(Skyrim, 0x0004C729); // WIFollowerCommentNode (Story Manager quest node)
    public static readonly FormKey WIFollowerCommentNodeParent = Key(Skyrim, 0x0001379A); // The Script Event node above it
    public static readonly FormKey WIFollowerCommentNodePreviousSibling = Key(Skyrim, 0x00047AE9); // DGIntimidateQuestNode
    public static readonly FormKey FollowerCommentary01 = Key(Skyrim, 0x0004C49D); // FollowerCommentary01
    public static readonly FormKey FollowerCommentary02 = Key(Skyrim, 0x0004C6EB); // FollowerCommentary02
    public static readonly FormKey FollowerCommentary03 = Key(Skyrim, 0x0004C727); // FollowerCommentary03
    public static readonly FormKey Dlc1NpcCommentary03 = Key(Dawnguard, 0x00015AA5); // DLC1NPCCommentary03
    public static readonly FormKey Dlc1NpcCommentary02 = Key(Dawnguard, 0x00015AA4); // DLC1NPCCommentary02
    public static readonly FormKey Dlc1NpcCommentary01 = Key(Dawnguard, 0x00015AA3); // DLC1NPCCommentary01

    // The vanilla XMarker base record, removed from the manual source's placed references.
    public static readonly FormKey VanillaXMarker = Key(Skyrim, 0x000FB1D0);
    public static FormKey Key(ModKey mod, uint id) => new(mod, id);
}
