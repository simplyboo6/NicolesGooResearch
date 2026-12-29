using System.Reflection;
using Mutagen.Bethesda.Plugins;

namespace GooBelt.Records;

/// <summary>
/// Stable FormIDs owned by the generator. The named <see cref="FormKey"/> fields (and the two computed
/// tables below) are the single source: every ID is declared exactly once here. The next free ID is one above
/// the highest in <see cref="All"/>. IDs must never be renumbered (saves reference them), so this is the file to
/// scrutinize in review; <c>FormIdAudit</c> checks every entry is generated exactly once.
/// Manual scene refs are tracked in <see cref="ManualIds"/>; other plugins' IDs live in <see cref="GameForms"/>.
/// </summary>
internal static class FormIds
{
    public static readonly FormKey RemovalToken = Id(0x000800);
    public static readonly FormKey DeviceKeyword = Id(0x000801);
    public static readonly FormKey SoulKey = Id(0x000802);
    public static readonly FormKey GooResistantInventory = Id(0x000803);
    public static readonly FormKey GooResistantRendered = Id(0x000804);
    public static readonly FormKey WardedBeltInventory = Id(0x000805);
    public static readonly FormKey WardedBeltRendered = Id(0x000806);
    public static readonly FormKey WardedBraInventory = Id(0x000807);
    public static readonly FormKey WardedBraRendered = Id(0x000808);
    public static readonly FormKey InitQuest = Id(0x000809);
    public static readonly FormKey BeltRecipe = Id(0x00080A);
    public static readonly FormKey LatexTextureSet = Id(0x00080C);
    public static readonly FormKey LatexArmature = Id(0x00080D);

    public static readonly FormKey VisibleDd = Id(0x00080E);
    public static readonly FormKey BeltRecipeUnlocked = Id(0x00080F);
    public static readonly FormKey Journal = Id(0x000810);
    public static readonly FormKey Nicole = Id(0x000811);
    public static readonly FormKey GooProtectionQuest = Id(0x000812);
    public static readonly FormKey GuardMonitor = Id(0x000813);

    public static readonly FormKey GuardQuestionBranch = Id(0x000834);
    public static readonly FormKey GuardQuestionTopic = Id(0x000835);
    public static readonly FormKey GuardQuestionInfo = Id(0x000836);
    public static readonly FormKey WylandriahTopic = Id(0x000837);
    public static readonly FormKey WylandriahBranch = Id(0x000838);
    public static readonly FormKey WylandriahInfo = Id(0x000839);
    public static readonly FormKey GuardMonitorView = Id(0x00083A);
    public static readonly FormKey NicoleKeyTopic = Id(0x00083B);
    public static readonly FormKey NicoleBranch = Id(0x00083C);
    public static readonly FormKey NicoleKeyInfo = Id(0x00083D);
    public static readonly FormKey NicoleBeltTopic = Id(0x00083E);
    public static readonly FormKey NicoleBeltBranch = Id(0x00083F);
    public static readonly FormKey NicoleBeltInfo = Id(0x000840);
    public static readonly FormKey NicoleEatGooTopic = Id(0x000841);
    public static readonly FormKey NicoleEatGooInfo = Id(0x000842);
    public static readonly FormKey NicoleLaterTopic = Id(0x000843);
    public static readonly FormKey NicoleLaterInfo = Id(0x000844);
    public static readonly FormKey NicoleGooDoneTopic = Id(0x000845);
    public static readonly FormKey NicoleGooDoneBranch = Id(0x000846);
    public static readonly FormKey NicoleGooDoneInfo = Id(0x000847);
    public static readonly FormKey NicoleCheckInTopic = Id(0x000848);
    public static readonly FormKey NicoleCheckInInfo = Id(0x000849);
    public static readonly FormKey NicoleCheckInBranch = Id(0x00084A);
    public static readonly FormKey NicoleResearchTopic = Id(0x00084B);
    public static readonly FormKey NicoleResearchInfo = Id(0x00084C);
    public static readonly FormKey NicoleResearchBranch = Id(0x00084D);
    public static readonly FormKey NicoleKeyLoreTopic = Id(0x00084E);
    public static readonly FormKey NicoleKeyLoreInfo = Id(0x00084F);
    public static readonly FormKey NicoleKeyLoreBranch = Id(0x000850);
    public static readonly FormKey GooProtectionView = Id(0x000851);
    public static readonly FormKey NicoleClass = Id(0x000852);
    public static readonly FormKey NicoleCombatStyle = Id(0x000853);
    public static readonly FormKey NicoleHouseFaction = Id(0x000854);
    // 0x000855 was the former code-owned house location; the record now lives in the CK
    // source at a manual-range FormID, so the code-owned ID stays retired.

    public static readonly FormKey BraRecipeUnlocked = Id(0x000856);
    public static readonly FormKey GooSteelBraInventory = Id(0x000857);
    public static readonly FormKey GooSteelBraRendered = Id(0x000858);
    public static readonly FormKey BraRecipe = Id(0x000859);
    public static readonly FormKey BraLatexTextureSet = Id(0x00085A);
    public static readonly FormKey BraLatexArmature = Id(0x00085B);
    public static readonly FormKey NicoleBraTopic = Id(0x00085C);
    public static readonly FormKey NicoleBraBranch = Id(0x00085D);
    public static readonly FormKey NicoleBraInfo = Id(0x00085E);

    public static readonly FormKey NicoleWorkForgePackage = Id(0x00085F);
    public static readonly FormKey NicoleWorkSmelterPackage = Id(0x000860);
    public static readonly FormKey NicoleRelaxPackage = Id(0x000861);
    public static readonly FormKey NicoleSleepPackage = Id(0x000862);

    public static readonly FormKey WardedCollarInventory = Id(0x000863);
    public static readonly FormKey WardedCollarRendered = Id(0x000864);
    public static readonly FormKey WardedBeltTextureSet = Id(0x000865);
    public static readonly FormKey WardedBeltArmature = Id(0x000866);
    public static readonly FormKey WardedBraTextureSet = Id(0x000867);
    public static readonly FormKey WardedBraArmature = Id(0x000868);
    public static readonly FormKey WardedCollarTextureSet = Id(0x000869);
    public static readonly FormKey WardedCollarArmature = Id(0x00086A);

    public static readonly FormKey WardedMonitor = Id(0x00086B);
    // 0x000AEE was the GooBelt_PlayerLocks quest (quest-object aliases for the player's locked devices); ForceRefTo cannot fill an alias with an item inside an inventory, so it was removed and the ID stays retired, never reuse it.

    public static readonly FormKey WardedArmCuffsInventory = Id(0x00086C);
    public static readonly FormKey WardedArmCuffsRendered = Id(0x00086D);
    public static readonly FormKey WardedLegCuffsInventory = Id(0x00086E);
    public static readonly FormKey WardedLegCuffsRendered = Id(0x00086F);
    public static readonly FormKey WardedArmCuffsTextureSet = Id(0x000870);
    public static readonly FormKey WardedArmCuffsArmature = Id(0x000871);
    public static readonly FormKey WardedLegCuffsTextureSet = Id(0x000872);
    public static readonly FormKey WardedLegCuffsArmature = Id(0x000873);

    public static readonly FormKey WardedRecipesUnlocked = Id(0x000874);
    public static readonly FormKey WardedBeltRecipe = Id(0x000875);
    public static readonly FormKey WardedBraRecipe = Id(0x000876);
    public static readonly FormKey WardedCollarRecipe = Id(0x000877);
    public static readonly FormKey WardedArmCuffsRecipe = Id(0x000878);
    public static readonly FormKey WardedLegCuffsRecipe = Id(0x000879);

    // Goo Evolution quest (docs/spec/quests/goo-evolution.md "Goo Evolution quest").
    public static readonly FormKey GooEvolutionQuest = Id(0x00087A);
    public static readonly FormKey EvolutionThresholdOverride = Id(0x00087B);
    public static readonly FormKey EvolvingBeltInventory = Id(0x00087C);
    public static readonly FormKey EvolvingBeltRendered = Id(0x00087D);
    public static readonly FormKey AnalysisEffect = Id(0x00087E);
    public static readonly FormKey AnalysisSpell = Id(0x00087F);
    // 0x000880 and 0x000881 were the Goo Evolution briefing and analysis force-greet packages, removed
    // because a force-greet plays only the first line of a multi-line INFO; they stay retired.
    public static readonly FormKey EvolutionOfferInfo = Id(0x000882);
    public static readonly FormKey EvolutionOkayTopic = Id(0x000883);
    public static readonly FormKey EvolutionOkayRestrainedInfo = Id(0x000884);
    public static readonly FormKey EvolutionOkayStartInfo = Id(0x000885);
    public static readonly FormKey EvolutionMaybeLaterTopic = Id(0x000886);
    public static readonly FormKey EvolutionMaybeLaterInfo = Id(0x000887);
    public static readonly FormKey NicoleOtherIdeasTopic = Id(0x000888);
    public static readonly FormKey NicoleOtherIdeasInfo = Id(0x000889);
    public static readonly FormKey NicoleOtherIdeasBranch = Id(0x00088A);
    public static readonly FormKey EvolutionBriefingTopic = Id(0x00088B);
    public static readonly FormKey EvolutionBriefingInfo = Id(0x00088C);
    public static readonly FormKey EvolutionBriefingBranch = Id(0x00088D);
    public static readonly FormKey EvolutionWeirdTopic = Id(0x00088E);
    public static readonly FormKey EvolutionWeirdInfo = Id(0x00088F);
    public static readonly FormKey EvolutionWeirdBranch = Id(0x000890);
    public static readonly FormKey EvolutionResultTopic = Id(0x000891);
    public static readonly FormKey EvolutionResultInfo = Id(0x000892);
    public static readonly FormKey EvolutionResultBranch = Id(0x000893);
    public static readonly FormKey GooEvolutionView = Id(0x000894);

    // Trapped in Wards quest (docs/spec/quests/trapped-in-wards.md "Trapped in Wards quest").
    public static readonly FormKey TrappedInWardsQuest = Id(0x000895);
    public static readonly FormKey WardedLockUntilPlayer = Id(0x000896);
    public static readonly FormKey TrappedReleaseTopic = Id(0x000897);
    public static readonly FormKey TrappedReleaseInfo = Id(0x000898);
    public static readonly FormKey TrappedReleaseBranch = Id(0x000899);
    public static readonly FormKey TrappedHowLongTopic = Id(0x00089A);
    public static readonly FormKey TrappedHowLongInfo = Id(0x00089B);
    public static readonly FormKey TrappedHowLongBranch = Id(0x00089C);
    public static readonly FormKey TrappedInWardsView = Id(0x00089D);

    // Black Soul-Goo set (docs/spec/devices/soul-goo.md "Soul-Goo set").
    public static readonly FormKey SoulGooMonitor = Id(0x0008A8);
    public static readonly FormKey SoulGooBeltInventory = Id(0x00089E);
    public static readonly FormKey SoulGooBeltRendered = Id(0x00089F);
    public static readonly FormKey SoulGooCatsuitInventory = Id(0x0008A0);
    public static readonly FormKey SoulGooCatsuitRendered = Id(0x0008A1);
    public static readonly FormKey SoulGooGlovesInventory = Id(0x0008A2);
    public static readonly FormKey SoulGooGlovesRendered = Id(0x0008A3);
    public static readonly FormKey SoulGooBootsInventory = Id(0x0008A4);
    public static readonly FormKey SoulGooBootsRendered = Id(0x0008A5);
    public static readonly FormKey SoulGooHoodInventory = Id(0x0008A6);
    public static readonly FormKey SoulGooHoodRendered = Id(0x0008A7);

    // Warded special menu (docs/spec/devices/warded.md "Warded Special menu (start or extend the lockout)").
    public static readonly FormKey WardedSpecialMsg = Id(0x0008A9);
    public static readonly FormKey WardedLockoutMsg = Id(0x0008AA);

    // Bondage mode: the monitor that fits and removes its devices.
    // 0x0008AB and 0x0008AC were the Black Soul-Goo Panel Gag (inventory and rendered), removed in 0.3.171; they stay retired, never reuse them.
    public static readonly FormKey BondageMonitor = Id(0x0008AD);

    // Bondage mode, batch B: the arm restraints, the invisible binding and the restraints' Special menu.
    public static readonly FormKey SoulGooArmbinderInventory = Id(0x0008AE);
    public static readonly FormKey SoulGooArmbinderRendered = Id(0x0008AF);
    public static readonly FormKey SoulGooBoxbinderInventory = Id(0x0008B0);
    public static readonly FormKey SoulGooBoxbinderRendered = Id(0x0008B1);
    public static readonly FormKey SoulGooButterflyInventory = Id(0x0008B2);
    public static readonly FormKey SoulGooButterflyRendered = Id(0x0008B3);
    public static readonly FormKey SoulGooBindingInventory = Id(0x0008B4);
    public static readonly FormKey SoulGooBindingRendered = Id(0x0008B5);
    public static readonly FormKey BondageSpecialMsg = Id(0x0008B6);

    // Bondage mode: the hidden combat ability (an IsInCombat-conditioned constant effect) and its script effect.
    public static readonly FormKey BondageCombatAbility = Id(0x0008B7);
    public static readonly FormKey BondageCombatEffect = Id(0x0008B8);

    private const uint ArmouredBase = 0x0008C0;

    // Armored Soul-Goo sets (docs/spec/devices/soul-goo.md "Armored sets"): per piece an inventory armor then its rendered armor, in the order
    // class (Heavy, Light), color (Black, Red, White), piece (Catsuit, Gloves, Boots, Hood), from 0x0008C0.
    public static FormKey ArmouredInventory(ArmourClass armourClass, ArmourColour colour, ArmourPiece piece) =>
        Id(ArmouredBase + 2u * ArmouredIndex(armourClass, colour, piece));

    public static FormKey ArmouredRendered(ArmourClass armourClass, ArmourColour colour, ArmourPiece piece) =>
        Id(ArmouredBase + 2u * ArmouredIndex(armourClass, colour, piece) + 1u);

    private static uint ArmouredIndex(ArmourClass armourClass, ArmourColour colour, ArmourPiece piece) =>
        (uint)(((int)armourClass * 3 + (int)colour) * 4 + (int)piece);

    // Each holds the Black Soul-Goo rendered piece of its type first, then the six armored ones.
    public static readonly FormKey SoulGooCatsuitsRenderedList = Id(0x0008F0);
    public static readonly FormKey SoulGooGlovesRenderedList = Id(0x0008F1);
    public static readonly FormKey SoulGooBootsRenderedList = Id(0x0008F2);
    public static readonly FormKey SoulGooHoodsRenderedList = Id(0x0008F3);

    private const uint BondageColourBase = 0x0008F4;

    // Bondage mode colors (docs/spec/devices/bondage-mode.md "Colors"): per restraint an inventory armor then its rendered armor, in the
    // order color (Red, White), kind (Armbinder, Boxbinder, Butterfly), from 0x0008F4 (12 armors to 0x0008FF).
    public static FormKey BondageColourInventory(ArmourColour colour, BondageKind kind) =>
        Id(BondageColourBase + 2u * BondageColourIndex(colour, kind));

    public static FormKey BondageColourRendered(ArmourColour colour, BondageKind kind) =>
        Id(BondageColourBase + 2u * BondageColourIndex(colour, kind) + 1u);

    private static uint BondageColourIndex(ArmourColour colour, BondageKind kind) =>
        colour == ArmourColour.Black
            ? throw new ArgumentOutOfRangeException(nameof(colour), "Black restraints are the original records")
            : (uint)(((int)colour - 1) * 3 + (int)kind);

    // The Heavy and Light catsuits of one color (bondage mode takes its color from the worn catsuit), and every
    // arm restraint of every color (Black, Red, White; inventory and rendered) with the invisible binding.
    public static readonly FormKey SoulGooRedCatsuitsRenderedList = Id(0x000900);
    public static readonly FormKey SoulGooWhiteCatsuitsRenderedList = Id(0x000901);
    public static readonly FormKey BondageRestraintsList = Id(0x000902);

    // Devious Interests compatibility: the six armored catsuit inventory records then the six rendered ones (Heavy then Light,
    // Black, Red, White each), whose ArmorCuirass keyword the equip script hides around equips.
    public static readonly FormKey SoulGooArmouredCatsuitsList = Id(0x000903);

    // The Pure Goo Belt quest, from 0x000904.
    public static readonly FormKey PureGooBeltQuest = Id(0x000904);
    public static readonly FormKey PureGooThresholdOverride = Id(0x000905);
    public static readonly FormKey SoulGooBeltRecipeUnlocked = Id(0x000906);
    public static readonly FormKey PureGooBeltInventory = Id(0x000907);
    public static readonly FormKey PureGooBeltRendered = Id(0x000908);
    public static readonly FormKey SoulGooBeltRecipe = Id(0x000909);
    public static readonly FormKey NicoleEmptyOutfit = Id(0x00090A);
    public static readonly FormKey PureGooBeltView = Id(0x00090B);
    public static readonly FormKey PureGooOfferInfo = Id(0x00090C);
    public static readonly FormKey PureGooOkayTopic = Id(0x00090D);
    public static readonly FormKey PureGooMaybeLaterTopic = Id(0x00090E);
    public static readonly FormKey PureGooMaybeLaterInfo = Id(0x00090F);
    public static readonly FormKey PureGooOkayRestrainedInfo = Id(0x000910);
    public static readonly FormKey PureGooOkayStartInfo = Id(0x000911);
    public static readonly FormKey PureGooTestTopic = Id(0x000912);
    public static readonly FormKey PureGooTestInfo = Id(0x000913);
    public static readonly FormKey PureGooTestBranch = Id(0x000914);
    public static readonly FormKey PureGooEatGooTopic = Id(0x000915);
    public static readonly FormKey PureGooEatGooInfo = Id(0x000916);
    public static readonly FormKey PureGooTestLaterTopic = Id(0x000917);
    public static readonly FormKey PureGooTestLaterInfo = Id(0x000918);
    public static readonly FormKey PureGooResultTopic = Id(0x000919);
    public static readonly FormKey PureGooResultInfo = Id(0x00091A);
    public static readonly FormKey PureGooResultBranch = Id(0x00091B);
    public static readonly FormKey PureGooBriefingTopic = Id(0x00091C);
    public static readonly FormKey PureGooBriefingInfo = Id(0x00091D);
    public static readonly FormKey PureGooBriefingBranch = Id(0x00091E);
    public static readonly FormKey PureGooReleaseTopic = Id(0x00091F);
    public static readonly FormKey PureGooReleaseInfo = Id(0x000920);
    public static readonly FormKey PureGooReleaseBranch = Id(0x000921);
    public static readonly FormKey NicoleWearingTopic = Id(0x000922);
    public static readonly FormKey NicoleWearingInfo = Id(0x000923);
    public static readonly FormKey NicoleWearingBranch = Id(0x000924);
    public static readonly FormKey SoulGooHoodDefaultArmature = Id(0x000925);
    public static readonly FormKey SoulGooHoodArgonianArmature = Id(0x000926);
    public static readonly FormKey SoulGooHoodKhajiitArmature = Id(0x000927);
    public static readonly FormKey SoulGooHoodOrcArmature = Id(0x000928);
    public static readonly FormKey SoulGooHoodRedArmature = Id(0x000929);
    public static readonly FormKey SoulGooHoodWhiteArmature = Id(0x00092A);
    public static readonly FormKey NicoleGagTopic = Id(0x00092B);
    public static readonly FormKey NicoleGagInfo = Id(0x00092C);
    public static readonly FormKey NicoleGagBranch = Id(0x00092D);
    public static readonly FormKey NicoleGagQuietUntil = Id(0x00092E);

    // The Pure Goo Suit quest: the global that unlocks the 24 armored Soul-Goo recipes, then those recipes (0x000930-0x000947).
    public static readonly FormKey SoulGooArmorRecipesUnlocked = Id(0x00092F);

    private const uint ArmouredRecipeBase = 0x000930;

    // One forge recipe per armored piece, in ArmouredSoulGoo.All order (Heavy then Light; Black, Red, White; catsuit, gloves, boots, hood).
    public static FormKey ArmouredRecipe(ArmourClass armourClass, ArmourColour colour, ArmourPiece piece) =>
        Id(ArmouredRecipeBase + ArmouredIndex(armourClass, colour, piece));

    // The Pure Goo Suit quest, from 0x000948: the quest, the companion-state global (0 none, 1 follow, 2 wait), the
    // follow and wait packages, the dialogue view, then the dialogue (topic, INFO, branch per topic).
    public static readonly FormKey PureGooSuitQuest = Id(0x000948);
    // 0x000949 was the hold-location list for the random ruin choice, removed when the quest was fixed to Yngol Barrow; it stays retired.
    public static readonly FormKey PureGooSuitCompanionState = Id(0x00094A);
    public static readonly FormKey PureGooSuitFollowPackage = Id(0x00094B);
    public static readonly FormKey PureGooSuitWaitPackage = Id(0x00094C);
    public static readonly FormKey PureGooSuitView = Id(0x00094D);
    // The wearing topic's fifth-line offer INFO (on GooProtection) and its two replies.
    public static readonly FormKey PureGooSuitOfferInfo = Id(0x00094E);
    public static readonly FormKey PureGooSuitOkayTopic = Id(0x00094F);
    public static readonly FormKey PureGooSuitOkayInfo = Id(0x000950);
    public static readonly FormKey PureGooSuitMaybeLaterTopic = Id(0x000951);
    public static readonly FormKey PureGooSuitMaybeLaterInfo = Id(0x000952);
    public static readonly FormKey PureGooSuitCarryOnTopic = Id(0x000953);
    public static readonly FormKey PureGooSuitCarryOnInfo = Id(0x000954);
    public static readonly FormKey PureGooSuitCarryOnBranch = Id(0x000955);
    public static readonly FormKey PureGooSuitTestTopic = Id(0x000956);
    public static readonly FormKey PureGooSuitTestInfo = Id(0x000957);
    public static readonly FormKey PureGooSuitTestBranch = Id(0x000958);
    public static readonly FormKey PureGooSuitResearchTopic = Id(0x000959);
    public static readonly FormKey PureGooSuitResearchInfo = Id(0x00095A);
    public static readonly FormKey PureGooSuitResearchBranch = Id(0x00095B);
    public static readonly FormKey PureGooSuitNewSuitTopic = Id(0x00095C);
    public static readonly FormKey PureGooSuitNewSuitInfo = Id(0x00095D);
    public static readonly FormKey PureGooSuitNewSuitBranch = Id(0x00095E);
    public static readonly FormKey PureGooSuitOfCourseTopic = Id(0x00095F);
    public static readonly FormKey PureGooSuitOfCourseFollowInfo = Id(0x000960);
    public static readonly FormKey PureGooSuitOfCourseBusyInfo = Id(0x000961);
    public static readonly FormKey PureGooSuitNewSuitLaterTopic = Id(0x000962);
    public static readonly FormKey PureGooSuitNewSuitLaterInfo = Id(0x000963);
    // Nicole's INFO in vanilla's dismiss topic (the topic itself is Skyrim's 05C80C, overridden in our plugin).
    public static readonly FormKey PureGooSuitDismissInfo = Id(0x000964);

    // The player's quest-only spare suit (Nicole's Spare Soul-Goo Catsuit, Gloves, Ballet Boots and Hood), an inventory armor then
    // its rendered armor per piece, 0x000965-0x00096C.
    public static readonly FormKey SpareCatsuitInventory = Id(0x000965);
    public static readonly FormKey SpareCatsuitRendered = Id(0x000966);
    public static readonly FormKey SpareGlovesInventory = Id(0x000967);
    public static readonly FormKey SpareGlovesRendered = Id(0x000968);
    public static readonly FormKey SpareBootsInventory = Id(0x000969);
    public static readonly FormKey SpareBootsRendered = Id(0x00096A);
    public static readonly FormKey SpareHoodInventory = Id(0x00096B);
    public static readonly FormKey SpareHoodRendered = Id(0x00096C);
    // The suit quest's new dialogue: the restraint refusal INFO on the Okay topic, and the fallback topic on the Goo Protection quest.
    public static readonly FormKey PureGooSuitOkayRestrainedInfo = Id(0x00096D);
    public static readonly FormKey PureGooSuitRemoveTopic = Id(0x00096E);
    public static readonly FormKey PureGooSuitRemoveInfo = Id(0x00096F);
    public static readonly FormKey PureGooSuitRemoveBranch = Id(0x000970);

    // Append only; never reorder or insert: FormIDs derive from the NicolePiece order.
    private const uint NicoleBase = 0x000971;

    // The Coral Dragon Claw hint topic on The Pure Goo Suit (stage 10), after Nicole's devices (NicoleBase.. to 0x00098A).
    public static readonly FormKey PureGooSuitClawHintTopic = Id(0x00098B);
    public static readonly FormKey PureGooSuitClawHintInfo = Id(0x00098C);
    public static readonly FormKey PureGooSuitClawHintBranch = Id(0x00098D);

    // Nicole's location comments (docs/spec/quests/the-pure-goo-suit.md "Location comments"): per vanilla comment trigger type a
    // quest, its one-line scene, the scene's topic, then the INFOs (Entrances 0x997-0x99E, SetPiece 0x99F-0x9A0, Danger 0x9A1-0x9A2).
    public static readonly FormKey NicoleCommentaryEntrancesQuest = Id(0x00098E);
    public static readonly FormKey NicoleCommentarySetPieceQuest = Id(0x00098F);
    public static readonly FormKey NicoleCommentaryDangerQuest = Id(0x000990);
    public static readonly FormKey NicoleCommentaryEntrancesScene = Id(0x000991);
    public static readonly FormKey NicoleCommentarySetPieceScene = Id(0x000992);
    public static readonly FormKey NicoleCommentaryDangerScene = Id(0x000993);
    public static readonly FormKey NicoleCommentaryEntrancesTopic = Id(0x000994);
    public static readonly FormKey NicoleCommentarySetPieceTopic = Id(0x000995);
    public static readonly FormKey NicoleCommentaryDangerTopic = Id(0x000996);
    public static readonly FormKey NicoleCommentaryYngolEntranceInfo = Id(0x000997);
    public static readonly FormKey NicoleCommentaryNordicRuinInfo = Id(0x000998);
    public static readonly FormKey NicoleCommentaryDwemer1Info = Id(0x000999);
    public static readonly FormKey NicoleCommentaryDwemer2Info = Id(0x00099A);
    public static readonly FormKey NicoleCommentaryFalmer1Info = Id(0x00099B);
    public static readonly FormKey NicoleCommentaryFalmer2Info = Id(0x00099C);
    public static readonly FormKey NicoleCommentaryWarlockLairInfo = Id(0x00099D);
    public static readonly FormKey NicoleCommentaryVampireLairInfo = Id(0x00099E);
    public static readonly FormKey NicoleCommentaryYngolViewInfo = Id(0x00099F);
    public static readonly FormKey NicoleCommentaryViewInfo = Id(0x0009A0);
    public static readonly FormKey NicoleCommentaryYngolDangerInfo = Id(0x0009A1);
    public static readonly FormKey NicoleCommentaryDangerInfo = Id(0x0009A2);

    // Nicole's own follower dialogue and barks (docs/spec/quests/the-pure-goo-suit.md "Follower"), one start-game-enabled quest
    // holding her player topics, her follower and favor subtype topics, her greetings and her detection barks (0x9A4-0x9E6).
    public static readonly FormKey NicoleFollowerQuest = Id(0x0009A4);
    public static readonly FormKey NicoleFollowFollowTopic = Id(0x0009A5);
    public static readonly FormKey NicoleFollowFollowBranch = Id(0x0009A6);
    public static readonly FormKey NicoleFollowFollowInfo = Id(0x0009A7);
    public static readonly FormKey NicoleFollowWaitTopic = Id(0x0009A8);
    public static readonly FormKey NicoleFollowWaitBranch = Id(0x0009A9);
    public static readonly FormKey NicoleFollowWaitInfo = Id(0x0009AA);
    public static readonly FormKey NicoleFollowTradeTopic = Id(0x0009AB);
    public static readonly FormKey NicoleFollowTradeBranch = Id(0x0009AC);
    public static readonly FormKey NicoleFollowTradeInfo = Id(0x0009AD);
    public static readonly FormKey NicoleFollowFavorTopic = Id(0x0009AE);
    public static readonly FormKey NicoleFollowFavorBranch = Id(0x0009AF);
    public static readonly FormKey NicoleFollowFavorInfo = Id(0x0009B0);
    public static readonly FormKey NicoleFollowFavorBlockingTopic = Id(0x0009B1);
    public static readonly FormKey NicoleFollowFavorBlockingBranch = Id(0x0009B2);
    public static readonly FormKey NicoleFollowFavorBlockingInfo = Id(0x0009B3);
    public static readonly FormKey NicoleFollowFavorContinueTopic = Id(0x0009B4);
    public static readonly FormKey NicoleFollowFavorContinueInfo = Id(0x0009B5);
    public static readonly FormKey NicoleFollowFavorEndTopic = Id(0x0009B6);
    public static readonly FormKey NicoleFollowFavorEndInfo = Id(0x0009B7);
    public static readonly FormKey NicoleFollowRecruitTopic = Id(0x0009B8);
    public static readonly FormKey NicoleFollowRecruitBranch = Id(0x0009B9);
    public static readonly FormKey NicoleFollowRecruitInfo = Id(0x0009BA);
    public static readonly FormKey NicoleFollowRecruitBusyInfo = Id(0x0009BB);
    public static readonly FormKey NicoleFollowerView = Id(0x0009BC);
    // Her gagged talk (0x000AE0-0x000AEC, after the Red and White belts): the Blocking branch's topic, branch and starting INFO, then a topic and
    // INFO per choice.
    public static readonly FormKey NicoleGaggedTalkTopic = Id(0x000AE0);
    public static readonly FormKey NicoleGaggedTalkBranch = Id(0x000AE1);
    public static readonly FormKey NicoleGaggedTalkInfo = Id(0x000AE2);
    public static readonly FormKey NicoleGaggedFollowTopic = Id(0x000AE3);
    public static readonly FormKey NicoleGaggedFollowInfo = Id(0x000AE4);
    public static readonly FormKey NicoleGaggedRecruitTopic = Id(0x000AE5);
    public static readonly FormKey NicoleGaggedRecruitInfo = Id(0x000AE6);
    public static readonly FormKey NicoleGaggedWaitTopic = Id(0x000AE7);
    public static readonly FormKey NicoleGaggedWaitInfo = Id(0x000AE8);
    public static readonly FormKey NicoleGaggedTradeTopic = Id(0x000AE9);
    public static readonly FormKey NicoleGaggedTradeInfo = Id(0x000AEA);
    public static readonly FormKey NicoleGaggedNeverMindTopic = Id(0x000AEB);
    public static readonly FormKey NicoleGaggedNeverMindInfo = Id(0x000AEC);
    public static readonly FormKey NicoleFollowShowTopic = Id(0x0009BD);
    public static readonly FormKey NicoleFollowShowInfo = Id(0x0009BE);
    public static readonly FormKey NicoleFollowAgreeTopic = Id(0x0009BF);
    public static readonly FormKey NicoleFollowAgreeInfo = Id(0x0009C0);
    public static readonly FormKey NicoleFollowRefuseTopic = Id(0x0009C1);
    public static readonly FormKey NicoleFollowRefuseInfo = Id(0x0009C2);
    public static readonly FormKey NicoleFollowExitFavorTopic = Id(0x0009C3);
    public static readonly FormKey NicoleFollowExitFavorInfo = Id(0x0009C4);
    public static readonly FormKey NicoleFollowMoralRefusalTopic = Id(0x0009C5);
    public static readonly FormKey NicoleFollowMoralRefusalInfo = Id(0x0009C6);
    public static readonly FormKey NicoleFollowerHelloTopic = Id(0x0009C7);
    public static readonly FormKey NicoleFollowerHelloWaiting1Info = Id(0x0009C8);
    public static readonly FormKey NicoleFollowerHelloWaiting2Info = Id(0x0009C9);
    public static readonly FormKey NicoleFollowerHelloFollowing1Info = Id(0x0009CA);
    public static readonly FormKey NicoleFollowerHelloFollowing2Info = Id(0x0009CB);
    public static readonly FormKey NicoleFollowerHelloFollowing3Info = Id(0x0009CC);
    public static readonly FormKey NicoleFollowerGoodbyeTopic = Id(0x0009CD);
    public static readonly FormKey NicoleFollowerGoodbyeWaitingInfo = Id(0x0009CE);
    public static readonly FormKey NicoleFollowerGoodbyeFollowing1Info = Id(0x0009CF);
    public static readonly FormKey NicoleFollowerGoodbyeFollowing2Info = Id(0x0009D0);
    public static readonly FormKey NicoleHelloTopic = Id(0x0009D1);
    public static readonly FormKey NicoleHelloStageA1Info = Id(0x0009D2);
    public static readonly FormKey NicoleHelloStageA2Info = Id(0x0009D3);
    public static readonly FormKey NicoleHelloStageB1Info = Id(0x0009D4);
    public static readonly FormKey NicoleHelloStageB2Info = Id(0x0009D5);
    public static readonly FormKey NicoleHelloStageC1Info = Id(0x0009D6);
    public static readonly FormKey NicoleHelloStageC2Info = Id(0x0009D7);
    public static readonly FormKey NicoleGoodbyeTopic = Id(0x0009D8);
    public static readonly FormKey NicoleGoodbyeStageAInfo = Id(0x0009D9);
    public static readonly FormKey NicoleGoodbyeStageBInfo = Id(0x0009DA);
    public static readonly FormKey NicoleGoodbyeStageCInfo = Id(0x0009DB);
    public static readonly FormKey NicoleCombatStartTopic = Id(0x0009DC);
    public static readonly FormKey NicoleCombatStart1Info = Id(0x0009DD);
    public static readonly FormKey NicoleCombatStart2Info = Id(0x0009DE);
    public static readonly FormKey NicoleCombatStart3Info = Id(0x0009DF);
    public static readonly FormKey NicoleCombatEndTopic = Id(0x0009E0);
    public static readonly FormKey NicoleCombatEnd1Info = Id(0x0009E1);
    public static readonly FormKey NicoleCombatEnd2Info = Id(0x0009E2);
    public static readonly FormKey NicoleAlertEndTopic = Id(0x0009E3);
    public static readonly FormKey NicoleAlertEndInfo = Id(0x0009E4);
    public static readonly FormKey NicoleLostTargetTopic = Id(0x0009E5);
    public static readonly FormKey NicoleLostTargetInfo = Id(0x0009E6);

    // The Red and White Soul-Goo Chastity Belts (the Black belt in DD's Red and White Ebonite): inventory and rendered per
    // color, then one forge recipe per color (unlocked with the armored recipes).
    public static readonly FormKey SoulGooBeltRedInventory = Id(0x0009E7);
    public static readonly FormKey SoulGooBeltRedRendered = Id(0x0009E8);
    public static readonly FormKey SoulGooBeltWhiteInventory = Id(0x0009E9);
    public static readonly FormKey SoulGooBeltWhiteRendered = Id(0x0009EA);
    public static readonly FormKey SoulGooBeltRedRecipe = Id(0x0009EB);
    public static readonly FormKey SoulGooBeltWhiteRecipe = Id(0x0009EC);

    // 0x0009ED-0x000A04 were the 24 armored Soul-Goo tempering recipes (one per piece at the armor workbench), removed in 0.3.158
    // because tempering cannot raise the worn armor rating; they stay retired, never reuse them.

    // Nicole's Ring, batch B2 (docs/spec/quests/nicoles-ring.md "Proposal"): the hidden marriage quest, her proposal topic with its three
    // choices (accept, "What kind of ring", decline), and the quest's view (0x000A05-0x000A0F).
    public static readonly FormKey NicoleMarriageQuest = Id(0x000A05);
    public static readonly FormKey MarriageProposeTopic = Id(0x000A06);
    public static readonly FormKey MarriageProposeBranch = Id(0x000A07);
    public static readonly FormKey MarriageProposeInfo = Id(0x000A08);
    public static readonly FormKey MarriageAcceptTopic = Id(0x000A09);
    public static readonly FormKey MarriageAcceptInfo = Id(0x000A0A);
    public static readonly FormKey MarriageRingQuestionTopic = Id(0x000A0B);
    public static readonly FormKey MarriageRingQuestionInfo = Id(0x000A0C);
    public static readonly FormKey MarriageDeclineTopic = Id(0x000A0D);
    public static readonly FormKey MarriageDeclineInfo = Id(0x000A0E);
    public static readonly FormKey NicoleMarriageView = Id(0x000A0F);

    // Nicole's Ring batch B3b: her own "How are the kids?" topic in BYOHRelationshipAdoption and its top-level branch, after the last INFO slot.
    public static readonly FormKey MarriageKidsTopic = Id(0x000A7A);
    public static readonly FormKey MarriageKidsBranch = Id(0x000A7B);

    // Nicole's Ring batch B4 (docs/spec/quests/nicoles-ring.md "The ring" and "I really love the ring"), 0x000A7C-0x000A85: the ring's
    // device keyword, the slotless ring pair and its ARMA, the Special menu, and the "I really love the ring." topic with its follow-up.
    public static readonly FormKey DeviousRing = Id(0x000A7C);
    public static readonly FormKey NicoleRingInventory = Id(0x000A7D);
    public static readonly FormKey NicoleRingRendered = Id(0x000A7E);
    public static readonly FormKey NicoleRingArmature = Id(0x000A7F);
    // 0x000A80 was the ring's own Special MESG ("Nicole's devices" and "(Back)"), replaced by the controls main menu (0x000A8A); it stays retired, never reuse it.
    public static readonly FormKey MarriageRingLoveTopic = Id(0x000A81);
    public static readonly FormKey MarriageRingLoveBranch = Id(0x000A82);
    public static readonly FormKey MarriageRingLoveInfo = Id(0x000A83);
    // 0x000A84 and 0x000A85 were the "What about the collar?" topic and its INFO, removed with the follow-up; they stay retired, never reuse them.

    // Nicole's Ring batch B3a: "Stay at your farmhouse for now." (a topic of the marriage quest that her post-wedding INFO links to), its
    // blocking branch and its INFO (0x000A10-0x000A12).
    public static readonly FormKey MarriageFarmhouseTopic = Id(0x000A10);
    public static readonly FormKey MarriageFarmhouseBranch = Id(0x000A11);
    public static readonly FormKey MarriageFarmhouseInfo = Id(0x000A12);

    // Nicole's own INFO in each overridden vanilla or HearthFires marriage topic (Records/NicoleMarriageOverrides.cs), 0x000A20-0x000A79: one
    // slot per INFO, numbered as MarriageInfoSlot says. Never renumber a slot.
    private const uint MarriageOverrideInfoBase = 0x000A20;

    public static FormKey MarriageOverrideInfo(MarriageInfoSlot slot) => Id(MarriageOverrideInfoBase + (uint)slot);

    // The Creation Club house topics, 01-20, after the named slots: WeddingCcHouse01 + (number - 1) and MoveCcHouse01 + (number - 1).
    public static FormKey MarriageWeddingCcHouseInfo(int number) =>
        MarriageOverrideInfo(MarriageInfoSlot.WeddingCcHouse01 + (number - 1));

    public static FormKey MarriageMoveCcHouseInfo(int number) =>
        MarriageOverrideInfo(MarriageInfoSlot.MoveCcHouse01 + (number - 1));

    // The "How are the kids?" INFO of a home (0 Solitude, 1 Windhelm, 2 Markarth, 3 Riften, 4 Whiterun, 5 homesteads and the rest).
    public static FormKey MarriageKidsInfo(bool manyChildren, int home) =>
        MarriageOverrideInfo((manyChildren ? MarriageInfoSlot.KidsManySolitude : MarriageInfoSlot.KidsOneSolitude) + home);

    // Nicole's own voice type (synthetic voice, tools/voice): its EditorID is the voice folder name.
    public static readonly FormKey NicoleVoiceType = Id(0x0009A3);

    // Nicole's own devices: per piece an inventory armor then its rendered armor, in NicolePiece order, 0x000971-0x00098A for the first
    // thirteen pieces and 0x000A86-0x000A89 for the Soul-Goo belt and the Goo-Steel bra (batch B5, after the ring's records).
    internal const NicolePiece NicoleExtraFirstPiece = NicolePiece.SoulGooBelt;
    private const uint NicoleExtraBase = 0x000A86;

    // The Light armored pieces of the Color round: nine pairs from 0x000AC2 to 0x000AD3, after the marriage globals.
    internal const NicolePiece NicoleArmoredFirstPiece = NicolePiece.LightBlackCatsuit;
    private const uint NicoleArmoredBase = 0x000AC2;

    // The bondage mode large ball gags (the player's and Nicole's, one shared set): three pairs from 0x000AD6 to 0x000ADB, after the Color round's two menus (0x000AD4, 0x000AD5).
    internal const NicolePiece NicoleGagFirstPiece = NicolePiece.BlackGag;
    private const uint NicoleGagBase = 0x000AD6;

    // Her Red and White Soul-Goo belts: two pairs from 0x000ADC to 0x000ADF, after the gags.
    internal const NicolePiece NicoleBeltColorFirstPiece = NicolePiece.SoulGooBeltRed;
    private const uint NicoleBeltColorBase = 0x000ADC;

    public static FormKey NicoleInventory(NicolePiece piece) => Id(NicolePieceBase(piece));

    public static FormKey NicoleRendered(NicolePiece piece) => Id(NicolePieceBase(piece) + 1u);

    private static uint NicolePieceBase(NicolePiece piece) =>
        piece >= NicoleBeltColorFirstPiece
            ? NicoleBeltColorBase + 2u * (uint)(piece - NicoleBeltColorFirstPiece)
            : piece >= NicoleGagFirstPiece
            ? NicoleGagBase + 2u * (uint)(piece - NicoleGagFirstPiece)
            : piece >= NicoleArmoredFirstPiece
            ? NicoleArmoredBase + 2u * (uint)(piece - NicoleArmoredFirstPiece)
            : piece >= NicoleExtraFirstPiece
                ? NicoleExtraBase + 2u * (uint)(piece - NicoleExtraFirstPiece)
                : NicoleBase + 2u * (uint)piece;

    // Nicole's Ring batch B5 (docs/spec/quests/nicoles-ring.md "Device controls"), 0x000A8A-0x000AA1: the control menu's main MESG and one per
    // group, then the bark topics and their INFOs. The pieces' pairs are 0x000A86-0x000A89 (NicoleExtraBase).
    public static readonly FormKey ControlsMainMsg = Id(0x000A8A);
    public static readonly FormKey ControlsBeltMsg = Id(0x000A8B);
    public static readonly FormKey ControlsBraMsg = Id(0x000A8C);
    public static readonly FormKey ControlsCuffsMsg = Id(0x000A8D);
    // 0x000A8E was the separate leg-cuffs menu, merged into the Cuffs menu (0x000A8D); it stays retired.
    // 0x000A8F, 0x000A90 and 0x000A91 were the Catsuit, Gloves and Boots color menus, replaced by the Suit toggles and the Color menu
    // (0x000AD4); they stay retired, never reuse them.
    public static readonly FormKey ControlsHoodMsg = Id(0x000A92);
    // 0x000A93 was the Wards menu, replaced by the Wards toggle on the main menu; it stays retired, never reuse it.
    public static readonly FormKey ControlsApplyingTopic = Id(0x000A94);
    public static readonly FormKey ControlsApplyingInfo = Id(0x000A95);
    public static readonly FormKey ControlsBusyTopic = Id(0x000A96);
    public static readonly FormKey ControlsBusyInfo = Id(0x000A97);
    public static readonly FormKey ControlsOffTopic = Id(0x000A98);
    public static readonly FormKey ControlsOffInfo = Id(0x000A99);
    public static readonly FormKey ControlsWardsOffTopic = Id(0x000A9A);
    public static readonly FormKey ControlsWardsOffInfo = Id(0x000A9B);
    public static readonly FormKey ControlsWardsOnTopic = Id(0x000A9C);
    public static readonly FormKey ControlsWardsOnInfo = Id(0x000A9D);
    public static readonly FormKey ControlsHoodTopic = Id(0x000A9E);
    public static readonly FormKey ControlsHoodInfo = Id(0x000A9F);
    // 0x000AA0 and 0x000AA1 were the "Not the collar. Never the collar." bark topic and INFO of the removed "Collar (sealed)" button; they stay
    // retired, never reuse them.

    // Nicole's Ring batch B6 (docs/spec/quests/nicoles-ring.md "NFF paths"), 0x000AA2-0x000AA9: the Elope forcegreet package, its topic, INFO and
    // branch, and the two Divorce lines (one Say topic each, because Say plays only one response of a topic).
    public static readonly FormKey ElopePackage = Id(0x000AA2);
    public static readonly FormKey ElopeTopic = Id(0x000AA3);
    public static readonly FormKey ElopeInfo = Id(0x000AA4);
    public static readonly FormKey ElopeBranch = Id(0x000AA5);
    public static readonly FormKey DivorceLineOneTopic = Id(0x000AA6);
    public static readonly FormKey DivorceLineOneInfo = Id(0x000AA7);
    public static readonly FormKey DivorceLineTwoTopic = Id(0x000AA8);
    public static readonly FormKey DivorceLineTwoInfo = Id(0x000AA9);

    // Force-greet chains (docs/spec/quests/nicoles-ring.md "The ring is locked on" and "NFF paths"), 0x000AAA-0x000ABE: a force-greet plays only the
    // first line of an INFO, so lines 2-4 of the post-wedding greeting (02E118), of the children variant (003D71) and of the Elope INFO each sit in
    // their own chained topic (InvisibleContinue, like vanilla's 003D71 to 003D72), in a blocking branch per chain.
    public static readonly FormKey PostWeddingLine2Topic = Id(0x000AAA);
    public static readonly FormKey PostWeddingLine2Info = Id(0x000AAB);
    public static readonly FormKey PostWeddingLine3Topic = Id(0x000AAC);
    public static readonly FormKey PostWeddingLine3Info = Id(0x000AAD);
    public static readonly FormKey PostWeddingLine4Topic = Id(0x000AAE);
    public static readonly FormKey PostWeddingLine4Info = Id(0x000AAF);
    public static readonly FormKey PostWeddingChainBranch = Id(0x000AB0);
    public static readonly FormKey ChildrenLine2Topic = Id(0x000AB1);
    public static readonly FormKey ChildrenLine2Info = Id(0x000AB2);
    public static readonly FormKey ChildrenLine3Topic = Id(0x000AB3);
    public static readonly FormKey ChildrenLine3Info = Id(0x000AB4);
    public static readonly FormKey ChildrenLine4Topic = Id(0x000AB5);
    public static readonly FormKey ChildrenLine4Info = Id(0x000AB6);
    public static readonly FormKey ChildrenChainBranch = Id(0x000AB7);
    public static readonly FormKey ElopeLine2Topic = Id(0x000AB8);
    public static readonly FormKey ElopeLine2Info = Id(0x000AB9);
    public static readonly FormKey ElopeLine3Topic = Id(0x000ABA);
    public static readonly FormKey ElopeLine3Info = Id(0x000ABB);
    public static readonly FormKey ElopeLine4Topic = Id(0x000ABC);
    public static readonly FormKey ElopeLine4Info = Id(0x000ABD);
    public static readonly FormKey ElopeChainBranch = Id(0x000ABE);

    // Short globals the quest script keeps in sync (SyncGlobals) for the marriage dialogue's conditions: GetVMQuestVariable on the script's own
    // variables did not make the proposal show in game (0.3.136), so no condition reads the script any more.
    public static readonly FormKey NicoleMarriageState = Id(0x000ABF);
    public static readonly FormKey NicoleProposalReady = Id(0x000AC0);
    public static readonly FormKey NicoleRingControls = Id(0x000AC1);

    // Nicole's Ring, Color round: the Suit submenu (Catsuit, Gloves and Boots toggles and the Hood submenu) and the Color menu, after the
    // armored pieces' pairs (0x000AC2-0x000AD3, NicoleArmoredBase).
    public static readonly FormKey ControlsSuitMsg = Id(0x000AD4);
    public static readonly FormKey ControlsColorMsg = Id(0x000AD5);

    // Post-wedding greeting (02E118) chain: her last line for a player who owns no house, in the PostWeddingLine4Topic ahead of the one that offers
    // the house choices (0x000AED).
    public static readonly FormKey PostWeddingLine4NoHouseInfo = Id(0x000AED);

    // The list of the large ball gags of bondage mode (inventory then rendered, Black, Red, White): the records are Nicole's
    // gag pairs 0x000AD6-0x000ADB (NicoleGagBase), shared with the player.
    public static readonly FormKey BondageGagsList = Id(0x000AF0);

    // The slotless Dwemer Implant (docs/spec/devices/implant.md), after the bondage gag list: its custom device keyword, the
    // inventory and rendered armors, the invisible armature, and the two menus (the Special menu and the strength picker).
    public static readonly FormKey DeviousImplant = Id(0x000AF1);
    public static readonly FormKey ImplantInventory = Id(0x000AF2);
    public static readonly FormKey ImplantRendered = Id(0x000AF3);
    public static readonly FormKey ImplantArmature = Id(0x000AF4);
    public static readonly FormKey ImplantSpecialMsg = Id(0x000AF5);
    public static readonly FormKey ImplantStrengthMsg = Id(0x000AF6);

    // The MCM quest and its two Nicole's Ring confirmation messages (docs/spec/mcm.md).
    public static readonly FormKey McmQuest = Id(0x000AF7);
    public static readonly FormKey McmRemoveRingMsg = Id(0x000AF8);
    public static readonly FormKey McmInstallRingMsg = Id(0x000AF9);

    // The Autonomous Master contract (docs/spec/devices/autonomous-master.md), after the MCM block: the mandatory belt pair, the
    // controller quest, the contract messages and the early-release status message, the pet suit pair and the mark.
    public static readonly FormKey AutonomousBeltInventory = Id(0x000AFA);
    public static readonly FormKey AutonomousBeltRendered = Id(0x000AFB);
    public static readonly FormKey AutonomousMasterQuest = Id(0x000AFC);
    public static readonly FormKey AutonomousTermsMsg = Id(0x000AFD);
    public static readonly FormKey AutonomousStrictnessMsg = Id(0x000AFE);
    public static readonly FormKey AutonomousConfinementMsg = Id(0x000AFF);
    public static readonly FormKey AutonomousConfirmMsg = Id(0x000B01);
    public static readonly FormKey AutonomousStatusMsg = Id(0x000B02);
    public static readonly FormKey AutonomousPetSuitInventory = Id(0x000B03);
    public static readonly FormKey AutonomousPetSuitRendered = Id(0x000B04);
    public static readonly FormKey AutonomousPetMark = Id(0x000B05);
    // Autonomous Master's Steel set, separate piercings and plugs (docs/spec/devices/autonomous-master.md).
    public static readonly FormKey AutonomousBraInventory = Id(0x000B06);
    public static readonly FormKey AutonomousBraRendered = Id(0x000B07);
    public static readonly FormKey AutonomousCollarInventory = Id(0x000B08);
    public static readonly FormKey AutonomousCollarRendered = Id(0x000B09);
    public static readonly FormKey AutonomousArmCuffsInventory = Id(0x000B0A);
    public static readonly FormKey AutonomousArmCuffsRendered = Id(0x000B0B);
    public static readonly FormKey AutonomousLegCuffsInventory = Id(0x000B0C);
    public static readonly FormKey AutonomousLegCuffsRendered = Id(0x000B0D);
    public static readonly FormKey AutonomousGenitalPiercingInventory = Id(0x000B0E);
    public static readonly FormKey AutonomousGenitalPiercingRendered = Id(0x000B0F);
    public static readonly FormKey AutonomousNipplePiercingInventory = Id(0x000B10);
    public static readonly FormKey AutonomousNipplePiercingRendered = Id(0x000B11);
    public static readonly FormKey AutonomousPlugVaginalInventory = Id(0x000B12);
    public static readonly FormKey AutonomousPlugVaginalRendered = Id(0x000B13);
    public static readonly FormKey AutonomousPlugAnalInventory = Id(0x000B14);
    public static readonly FormKey AutonomousPlugAnalRendered = Id(0x000B15);
    public static readonly FormKey AutonomousGearMsg = Id(0x000B16);
    public static readonly FormKey AutonomousStatusBackMsg = Id(0x000B17);
    public static readonly FormKey McmRemoveImplantMsg = Id(0x000B18);
    public static readonly FormKey McmRemoveAutonomousGearMsg = Id(0x000B19);
    public static readonly FormKey AutonomousGearKeyword = Id(0x000B1A);
    public static readonly FormKey AutonomousSpendMsg = Id(0x000B1B);
    // The Autonomous bra's own copy of DD's Steel bra ArmorAddon, with slot 51 added so it covers the nipple piercings.
    public static readonly FormKey AutonomousBraArmature = Id(0x000B1C);
    public static readonly FormKey AutonomousBraFittedMsg = Id(0x000B1D);
    // Per-piece "fit queued" globals (0.3.195): 1 hides the piece's gear menu button until the background fit ends.
    public static readonly FormKey AutonomousBraPending = Id(0x000B1E);
    public static readonly FormKey AutonomousCollarPending = Id(0x000B1F);
    public static readonly FormKey AutonomousArmCuffsPending = Id(0x000B20);
    public static readonly FormKey AutonomousLegCuffsPending = Id(0x000B21);

    // Dwemer Control (docs/spec/quests/dwemer-control.md), from 0x000B22.
    public static readonly FormKey DwemerControlMonitor = Id(0x000B22);
    public static readonly FormKey DwemerControlQuest = Id(0x000B23);
    public static readonly FormKey DwemerImplantFound = Id(0x000B24);
    public static readonly FormKey DwemerImplantDiscussed = Id(0x000B25);
    public static readonly FormKey DwemerImplantPierceMsg = Id(0x000B26);
    public static readonly FormKey DwemerImplantErrorMsg = Id(0x000B27);
    public static readonly FormKey DwemerImplantWellnessMsg = Id(0x000B28);
    public static readonly FormKey DwemerImplantFortifyHealth = Id(0x000B2A);
    public static readonly FormKey DwemerImplantFortifyMagicka = Id(0x000B2B);
    public static readonly FormKey DwemerImplantFortifyStamina = Id(0x000B2C);
    public static readonly FormKey DwemerResearchInfo = Id(0x000B2D);
    public static readonly FormKey DwemerImplantTopic = Id(0x000B2E);
    public static readonly FormKey DwemerImplantInfo = Id(0x000B2F);
    public static readonly FormKey DwemerImplantBranch = Id(0x000B30);
    public static readonly FormKey DwemerControlView = Id(0x000B31);
    public static readonly FormKey DwemerImplantWellnessHealthAbility = Id(0x000B32);
    public static readonly FormKey DwemerImplantWellnessMagickaAbility = Id(0x000B33);
    public static readonly FormKey DwemerImplantWellnessStaminaAbility = Id(0x000B34);

    // Scripted conjuration visual for Goo Evolution and the Autonomous Master.
    public static readonly FormKey ConjureEffect = Id(0x000B35);
    public static readonly FormKey ConjureSpell = Id(0x000B36);

    // Bondage-mode color lists (Heavy then Light rendered pieces of each color): the color priority is catsuit, then
    // boots, gloves and hood. The catsuit lists are the earlier 0x000900/0x000901 lists.
    public static readonly FormKey SoulGooRedBootsRenderedList = Id(0x000B37);
    public static readonly FormKey SoulGooWhiteBootsRenderedList = Id(0x000B38);
    public static readonly FormKey SoulGooRedGlovesRenderedList = Id(0x000B39);
    public static readonly FormKey SoulGooWhiteGlovesRenderedList = Id(0x000B3A);
    public static readonly FormKey SoulGooRedHoodsRenderedList = Id(0x000B3B);
    public static readonly FormKey SoulGooWhiteHoodsRenderedList = Id(0x000B3C);

    // 0x000B29 was the Dwemer Implant's wellness ObjectEffect, removed in 0.3.214 when the wellness moved to three
    // ability spells; it stays retired, never reuse it.
    // 0x000AEF was the GooBelt_TemperProbe debug global (T-probe 2), removed in 0.3.158 with the tempering feature; it stays retired, never reuse it.

    /// <summary>Every FormKey declared above, named fields and computed tables alike.</summary>
    /// <summary>
    /// FormIDs of records that were removed from the plugin: saves may still reference them, so no generated record may reuse
    /// one (FormIdAudit). Keep in step with the "retired" comments next to the removed records above.
    /// </summary>
    internal static IReadOnlySet<uint> RetiredIds { get; } = new HashSet<uint>(
        new uint[] { 0x000855, 0x000880, 0x000881, 0x000949, 0x000A2A, 0x000A48, 0x000A80, 0x000A84, 0x000A85, 0x000A8E }
            .Concat(Enumerable.Range(0x000A8F, 3).Select(id => (uint)id))
            .Concat(new uint[] { 0x000A93, 0x000AA0, 0x000AA1, 0x000AEE, 0x000AEF, 0x0008AB, 0x0008AC, 0x000B00, 0x000B29 })
            .Concat(Enumerable.Range(0x0009ED, 0x000A04 - 0x0009ED + 1).Select(id => (uint)id)));

    internal static IReadOnlyList<FormKey> All { get; } = BuildAll();

    private static List<FormKey> BuildAll()
    {
        var keys = typeof(FormIds)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.FieldType == typeof(FormKey))
            .Select(field => (FormKey)field.GetValue(null)!)
            .Where(key => key.ModKey == GameForms.GooBelt)
            .ToList();
        foreach (var colour in Enum.GetValues<ArmourColour>())
        {
            foreach (var armourClass in Enum.GetValues<ArmourClass>())
            {
                foreach (var piece in Enum.GetValues<ArmourPiece>())
                {
                    keys.Add(ArmouredInventory(armourClass, colour, piece));
                    keys.Add(ArmouredRendered(armourClass, colour, piece));
                    keys.Add(ArmouredRecipe(armourClass, colour, piece));
                }
            }

            // Black restraints are the original named records.
            if (colour == ArmourColour.Black)
            {
                continue;
            }

            foreach (var kind in Enum.GetValues<BondageKind>())
            {
                keys.Add(BondageColourInventory(colour, kind));
                keys.Add(BondageColourRendered(colour, kind));
            }
        }

        foreach (var piece in Enum.GetValues<NicolePiece>())
        {
            keys.Add(NicoleInventory(piece));
            keys.Add(NicoleRendered(piece));
        }

        // The slots of the Creation Club houses are the range after WeddingCcHouse01 and MoveCcHouse01, not named members.
        for (var slot = 0; slot < MarriageInfoSlotCount; slot++)
        {
            if (IsRetiredMarriageInfoSlot(slot))
            {
                continue;
            }

            keys.Add(MarriageOverrideInfo((MarriageInfoSlot)slot));
        }

        return keys;
    }

    /// <summary>The number of marriage INFO slots, 0 to 89.</summary>
    internal const int MarriageInfoSlotCount = 90;

    /// <summary>The slots of the removed 0C57DF and 0C57E7 INFOs (see MarriageInfoSlot): never generated, never reused.</summary>
    internal static bool IsRetiredMarriageInfoSlot(int slot) => slot is 10 or 40;

    private static FormKey Id(uint id) => new(GameForms.GooBelt, id);
}

/// <summary>
/// The slot of each of Nicole's INFOs in the overridden marriage topics (FormIds.MarriageOverrideInfo: 0x000A20 plus the slot). The values
/// are explicit and never change: a released save refers to the INFOs by FormID.
/// </summary>
internal enum MarriageInfoSlot
{
    // Courting hello 026AF5 and the wedding blocking topic 075CA1.
    CourtingEngaged = 0,
    CourtingBooked = 1,
    BlockingWeddingDay = 2,
    BlockingWalkedOut = 3,
    // The break-up topics 074315, 074314 and 074313.
    BreakUpBlocking = 4,
    BreakUpReconcile = 5,
    BreakUpHurtful = 6,
    // The post-wedding greeting 02E118 and the children variant 003D71 and 003D72.
    PostWedding = 7,
    PostWeddingChildren = 8,
    AdoptionLimiter = 9,
    // Slot 10 was her INFO in 0C57DF, vanilla's "move into the spouse's own house" topic, and slot 40 her INFO in 0C57E7: both are no longer offered
    // (their fragments would make her farmhouse a player home). Both slots, 0x000A2A and 0x000A48, stay retired, never reuse them (IsRetiredMarriageInfoSlot).
    // Wedding-day house choices: the five city houses (0C57E0-0C57E3, 0C57E5) and the three HearthFires homesteads (003D6E-003D70).
    WeddingWhiterun = 11,
    WeddingRiften = 12,
    WeddingMarkarth = 13,
    WeddingWindhelm = 14,
    WeddingSolitude = 15,
    WeddingFalkreath = 16,
    WeddingHjaalmarch = 17,
    WeddingPale = 18,
    // RelationshipMarriageWeddingCCHouseTopic01-20: 19-38.
    WeddingCcHouse01 = 19,
    // "I'd like us to move somewhere else." 0C57EE, and its destinations: the five city houses (0C57E8-0C57EB, 0C57ED) and the
    // three homesteads (003D6B-003D6D).
    MoveChoice = 39,
    MoveWhiterun = 41,
    MoveRiften = 42,
    MoveMarkarth = 43,
    MoveWindhelm = 44,
    MoveSolitude = 45,
    MoveFalkreath = 46,
    MoveHjaalmarch = 47,
    MovePale = 48,
    // RelationshipMarriageFINCCHouseTopic01-20: 49-68.
    MoveCcHouse01 = 49,
    // Batch B3b. The FIN hello 02137B (INFOs 0C5D0B and 0C644A), cooking 0C6446 and goodbye 0C57DE.
    HelloGreeting = 69,
    HelloAsk = 70,
    Cooking = 71,
    Goodbye = 72,
    // BanditAttack2's spouse topic 000884 (INFOs 0008A2-0008A5) and the skeever hello 000887 (INFO 0008A7).
    KidnappedGetOut = 73,
    KidnappedKnew = 74,
    KidnappedFreed = 75,
    KidnappedRestrained = 76,
    Skeevers = 77,
    // Her own "How are the kids?" topic: one INFO per home (Solitude, Windhelm, Markarth, Riften, Whiterun, homesteads and the rest) for one
    // child (78-83) and for more than one (84-89).
    KidsOneSolitude = 78,
    KidsManySolitude = 84,
}
