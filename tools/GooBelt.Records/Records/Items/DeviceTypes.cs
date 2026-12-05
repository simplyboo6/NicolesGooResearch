using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;


/// <summary>
/// Everything that differs between two devices of the same kind (names, FormIDs, editor IDs).
/// </summary>
internal sealed record DeviceSpec(
    string EditorIdPrefix,
    string Name,
    string Description,
    FormKey InventoryKey,
    FormKey RenderedKey,
    // What the device is (render script, slot, keywords); shared by every device of that kind.
    DeviceKind Kind,
    // Null for the Soul-Goo set, which keeps DD's own world models and armatures untextured.
    FormKey? TextureSetKey,
    bool HasGooProtectionQuest,
    // Starts and counts toward the Warded removal lockout (monitor, lockout keywords, ward charm).
    bool IsWarded = false,
    // Sealed while a Warded lockout is active, but never starts or extends one. True for every device except Nicole's own.
    bool ObeysWardedLockout = true,
    // The quest locks that seal the rendered record while their quest runs: Goo Evolution (evolving and Warded belts), The Pure Goo
    // Belt (the prototype Soul-Goo belt) and The Pure Goo Suit (the player's spare suit). A seal with a quest also links the quest that
    // totals the belt's magic exposure.
    QuestSeal[]? QuestSeals = null,
    // No Locks section: UD_LockList and UD_LockNameList are not written (the spare suit and Nicole's own devices).
    bool NoLocks = false,
    // Nicole's own devices: the render script refuses every unlock route from every actor and ignores UD's "unlock all" flag.
    // The inventory record stays playable: the pieces show in her inventory and trade menu, and GooBelt_NicoleScript recovers one the
    // player takes.
    bool NicoleOnly = false,
    // Set on the bondage mode devices: the inventory script destroys the item when it is removed (UD reads
    // DestroyOnRemove from it).
    bool DestroyOnRemove = false,
    // False on the bondage mode devices, whose rendered script then refuses every key, lockpick and repair route.
    bool KeyUnlockable = true,
    // UD's Special menu for the rendered device (both the wearer's and the helper's), when it has one of its own.
    FormKey? SpecialMenu = null,
    // Enchantment copied onto the rendered armor from the DD source.
    FormKey? Enchantment = null,
    // Set only on the armored Soul-Goo pieces: the Skyrim slot keyword (ArmorCuirass, ArmorGauntlets, ArmorBoots or
    // ArmorHelmet) that makes the inventory record enchantable by the player. Null keeps MagicDisallowEnchanting.
    FormKey? EnchantSlotKeyword = null,
    // Set only on the armored catsuits: a keyword the inventory item's equip script removes from the base form around
    // every equip (ArmorCuirass: Devious Interests unequips a body item that carries it) and restores shortly after.
    FormKey? HideOnEquipKeyword = null,
    // Set only on the armored Soul-Goo pieces: the armor class and stats of the inventory record, which DD keeps
    // equipped while the device is locked. Null keeps the clothing type, rating 0 and the default weights.
    ArmourStats? Armour = null,
    // Set on the bondage mode items (the gag and the arm restraints): the inventory script refuses every equip
    // that bondage mode does not authorize.
    bool RequiresBondageMode = false,
    // Set on the arm restraints: the device type the render script reports (Armbinder, Boxbinder, Butterfly, Binding).
    string? BondageType = null,
    // Set on the Autonomous Master's summoned gear: UD/DD removal is refused while its contract is active; our MCM
    // removal authorizes the scripted path.
    bool ObeysAutonomousLock = false,
    // The invisible binding has no name on either record, so it stays out of the inventory list; the render script
    // reports this name to UD's menus instead.
    bool Nameless = false,
    // Set only on the Warded arm cuffs: the piece whose Special menu offers to release the arms while the cuffs tie them.
    bool TiesArms = false,
    // Set on Nicole's ring: both records weigh nothing, so it never adds to the player's carry weight.
    bool Weightless = false);

internal enum QuestLock
{
    Evolution,
    PureGooBelt,
    PureGooSuit,
}

/// <summary>One quest lock on a device, with the quest it links when the quest totals the device's exposure.</summary>
internal sealed record QuestSeal(QuestLock Lock, FormKey? Quest = null);

/// <summary>
/// Armor class and stats of an armored Soul-Goo inventory record. The weight is the vanilla class weight; the rendered
/// record then weighs nothing, so the worn total is that weight (DD puts both records in the inventory).
/// </summary>
internal sealed record ArmourStats(ArmorType Type, FormKey ClassKeyword, FormKey MaterialKeyword, float Rating, float Weight);

/// <summary>
/// Everything that differs between a belt, a bra, a collar and a cuff pair, shared by every variant of that kind.
/// </summary>
internal sealed record DeviceKind(
    string RenderScript,
    FormKey DeviousKeyword,
    BipedObjectFlag RenderedSlot,
    FormKey[] RenderedKeywords,
    FormKey[] WardedLockoutKeywords,
    // The inventory equip script. The Autonomous set overrides CheckConflict so its own belt/bra can coexist with the
    // separate plugs and piercings; every other device uses the shared GooBelt_EquipScript.
    string EquipScript = "GooBelt_EquipScript");

/// <summary>
/// The pieces Nicole wears, in FormID order; each has its own inventory and rendered armor so that no player-facing
/// device is ever registered on her. Append only; never reorder or insert: FormIDs derive from this order. The first thirteen
/// pairs run on from 0x000971; the later ones (<see cref="FormIds.NicoleExtraFirstPiece"/> on, then <see cref="FormIds.NicoleArmoredFirstPiece"/> on) have their own ranges after the ring (the gags from <see cref="FormIds.NicoleGagFirstPiece"/> on).
/// </summary>
internal enum NicolePiece
{
    GooSteelBelt,
    WardedBelt,
    WardedBra,
    WardedCollar,
    WardedArmCuffs,
    WardedLegCuffs,
    BlackCatsuit,
    BlackGloves,
    BlackBoots,
    BlackHood,
    RedCatsuit,
    RedGloves,
    RedBoots,
    // Marriage device controls (batch B5): cosmetic copies she can be set to wear.
    SoulGooBelt,
    GooSteelBra,
    // Marriage device controls (Color round): the Light armored Soul-Goo pieces she wears once her controls are unlocked, from 0x000AC2.
    LightBlackCatsuit,
    LightBlackGloves,
    LightBlackBoots,
    LightBlackHood,
    LightWhiteCatsuit,
    LightWhiteGloves,
    LightWhiteBoots,
    LightWhiteHood,
    LightRedHood,
    // Bondage mode (nicoles-ring.md "Bondage"): her large ball gag per color (Black, Red, White), from 0x000AD6.
    BlackGag,
    RedGag,
    WhiteGag,
    // Nicole's Soul-Goo belt in the Red and White of her Color (the Black one is SoulGooBelt), from 0x000ADC.
    SoulGooBeltRed,
    SoulGooBeltWhite,
}
