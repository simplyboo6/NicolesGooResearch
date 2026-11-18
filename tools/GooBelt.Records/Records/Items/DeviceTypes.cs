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
    // Null for the Soul-Goo set, which keeps DD's own world models and armatures untextured.
    FormKey? TextureSetKey,
    bool HasGooProtectionQuest,
    // Starts and counts toward the Warded removal lockout (monitor, lockout keywords, ward charm).
    bool IsWarded = false,
    // Sealed while a Warded lockout is active, but never starts or extends one. True for every Warded
    // piece and for the Goo-Steel belt, bra and evolving belt.
    bool ObeysWardedLockout = false,
    // The quest lock seals the rendered belt while Goo Evolution runs (evolving and Warded belts only).
    bool ObeysEvolutionLock = false,
    // Set only on the evolving belt's rendered record: the quest that totals its magic exposure.
    FormKey? EvolutionQuest = null,
    // The quest lock seals the rendered belt while The Pure Goo Belt runs (the prototype Soul-Goo belt only).
    bool ObeysPureGooLock = false,
    // Set only on the prototype Soul-Goo belt's rendered record: the quest that totals its magic exposure.
    FormKey? PureGooQuest = null,
    // The quest lock seals the rendered piece while The Pure Goo Suit runs (the player's spare suit only).
    bool ObeysPureGooSuitLock = false,
    // No Locks section: UD_LockList and UD_LockNameList are not written (the spare suit and Nicole's own devices).
    bool NoLocks = false,
    // Nicole's own devices: the render script refuses every unlock route from every actor and ignores UD's "unlock all" flag.
    // The inventory record stays playable: the pieces show in her inventory and trade menu, and GooBelt_NicoleScript recovers one the
    // player takes.
    bool NicoleOnly = false,
    // Set only on the Soul-Goo panel gag: the inventory script destroys the item when it is removed (UD reads
    // DestroyOnRemove from it).
    bool DestroyOnRemove = false,
    // False only on the panel gag, whose rendered script then refuses every key, lockpick and repair route.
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
    // The invisible binding has no name on either record, so it stays out of the inventory list; the render script
    // reports this name to UD's menus instead.
    bool Nameless = false,
    // Set only on the Warded arm cuffs: the piece whose Special menu offers to release the arms while the cuffs tie them.
    bool TiesArms = false);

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
    FormKey[] WardedLockoutKeywords);

/// <summary>
/// The pieces Nicole wears (0.3.118), in FormID order; each has its own inventory and rendered armor so that no player-facing
/// device is ever registered on her. Append only; never reorder or insert: FormIDs derive from this order.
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
}
