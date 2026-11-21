using Mutagen.Bethesda.Plugins;

namespace GooBelt.Records;

internal static partial class DeviceCatalog
{
    public static readonly DeviceSpec GooSteelBelt = new(
        "GooBelt_GooResistant",
        "Goo-Steel Chastity Belt",
        "Goo worked into the steel makes it soft and skin-tight, stopping any goo from entering under the belt and blocking plugs and piercings.",
        FormIds.GooResistantInventory,
        FormIds.GooResistantRendered,
        FormIds.LatexTextureSet,
        HasGooProtectionQuest: true,
        ObeysWardedLockout: true);

    // The Goo Evolution quest's belt, "Prototype Goo-Steel Chastity Belt": described and drawn like
    // the Goo-Steel belt (shared texture set and armature), but a separate record so only it totals
    // magic exposure. It does not advance Goo Protection and has no recipe.
    public static readonly DeviceSpec EvolvingBelt = new(
        "GooBelt_EvolvingBelt",
        "Prototype Goo-Steel Chastity Belt",
        GooSteelBelt.Description,
        FormIds.EvolvingBeltInventory,
        FormIds.EvolvingBeltRendered,
        FormIds.LatexTextureSet,
        HasGooProtectionQuest: false,
        ObeysEvolutionLock: true,
        EvolutionQuest: FormIds.GooEvolutionQuest,
        ObeysWardedLockout: true);

    public static readonly DeviceSpec GooSteelBra = new(
        "GooBelt_GooSteelBra",
        "Goo-Steel Chastity Bra",
        "Goo worked into the steel makes it soft and skin-tight, stopping any goo from entering under it and blocking nipple piercings.",
        FormIds.GooSteelBraInventory,
        FormIds.GooSteelBraRendered,
        FormIds.BraLatexTextureSet,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: true);

    // The Warded set is crafted through the forge recipes gated by GooBelt_WardedRecipesUnlocked,
    // and deliberately does not count as the quest belt, so none of its inventory scripts carry
    // GooProtectionQuest.
    public static readonly DeviceSpec WardedBelt = new(
        "GooBelt_WardedBelt",
        "Warded Goo-Steel Chastity Belt",
        "Engraved with fire-orange runes that ward against cursed chests and locks. Goo worked into the steel makes it soft and skin-tight, stopping any goo from entering under the belt and blocking plugs and piercings.",
        FormIds.WardedBeltInventory,
        FormIds.WardedBeltRendered,
        FormIds.WardedBeltTextureSet,
        HasGooProtectionQuest: false,
        IsWarded: true,
        ObeysEvolutionLock: true,
        ObeysWardedLockout: true);

    public static readonly DeviceSpec WardedBra = new(
        "GooBelt_WardedBra",
        "Warded Goo-Steel Chastity Bra",
        "Engraved with fire-orange runes that ward against cursed chests and locks. Goo worked into the steel makes it soft and skin-tight, stopping any goo from entering under it and blocking nipple piercings.",
        FormIds.WardedBraInventory,
        FormIds.WardedBraRendered,
        FormIds.WardedBraTextureSet,
        HasGooProtectionQuest: false,
        IsWarded: true,
        ObeysWardedLockout: true);

    public static readonly DeviceSpec WardedCollar = new(
        "GooBelt_WardedCollar",
        "Warded Goo-Steel Collar",
        "A goo-steel collar engraved with fire-orange runes that ward against cursed chests and locks. Its metal is soft and skin-tight.",
        FormIds.WardedCollarInventory,
        FormIds.WardedCollarRendered,
        FormIds.WardedCollarTextureSet,
        HasGooProtectionQuest: false,
        IsWarded: true,
        ObeysWardedLockout: true);

    public static readonly DeviceSpec WardedArmCuffs = new(
        "GooBelt_WardedArmCuffs",
        "Warded Goo-Steel Cuffs (Arms)",
        "Goo-steel cuffs engraved with fire-orange runes that ward against cursed chests and locks. Their metal is soft and skin-tight.",
        FormIds.WardedArmCuffsInventory,
        FormIds.WardedArmCuffsRendered,
        FormIds.WardedArmCuffsTextureSet,
        HasGooProtectionQuest: false,
        IsWarded: true,
        ObeysWardedLockout: true,
        TiesArms: true);

    public static readonly DeviceSpec WardedLegCuffs = new(
        "GooBelt_WardedLegCuffs",
        "Warded Goo-Steel Cuffs (Legs)",
        "Goo-steel cuffs engraved with fire-orange runes that ward against cursed chests and locks. Their metal is soft and skin-tight.",
        FormIds.WardedLegCuffsInventory,
        FormIds.WardedLegCuffsRendered,
        FormIds.WardedLegCuffsTextureSet,
        HasGooProtectionQuest: false,
        IsWarded: true,
        ObeysWardedLockout: true);

    // The Black Soul-Goo set: no recipes, obtained with player.additem. They obey the Warded lockout
    // but never start or extend one.
    public static readonly DeviceSpec SoulGooBelt = new(
        "GooBelt_SoulGooBelt",
        "Black Soul-Goo Chastity Belt",
        "Black goo charged with soul energy sets into a seamless belt, stopping any goo from entering under it and blocking plugs and piercings.",
        FormIds.SoulGooBeltInventory,
        FormIds.SoulGooBeltRendered,
        null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: true);

    // The Red and White Soul-Goo belts: the Black belt in DD's Red and White Ebonite, with its Kind, keywords and scripts. The
    // forge teaches them with the armored recipes (The Pure Goo Suit).
    public static readonly DeviceSpec SoulGooBeltRed = new(
        "GooBelt_SoulGooBeltRed",
        "Red Soul-Goo Chastity Belt",
        "Red goo charged with soul energy sets into a seamless belt, stopping any goo from entering under it and blocking plugs and piercings.",
        FormIds.SoulGooBeltRedInventory,
        FormIds.SoulGooBeltRedRendered,
        null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: true);

    public static readonly DeviceSpec SoulGooBeltWhite = new(
        "GooBelt_SoulGooBeltWhite",
        "White Soul-Goo Chastity Belt",
        "White goo charged with soul energy sets into a seamless belt, stopping any goo from entering under it and blocking plugs and piercings.",
        FormIds.SoulGooBeltWhiteInventory,
        FormIds.SoulGooBeltWhiteRendered,
        null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: true);

    // The Pure Goo Belt quest's belt, "Prototype Soul-Goo Chastity Belt": the Black Soul-Goo belt under its own records, so
    // only it totals magic exposure and the quest lock seals it. Not in any Soul-Goo list, recipe or merchant list, and it
    // never starts a Warded lockout.
    public static readonly DeviceSpec PureGooBelt = new(
        "GooBelt_PureGooBelt",
        "Prototype Soul-Goo Chastity Belt",
        "A prototype belt of pure goo, shaped with a soul gem. It holds its form without any metal.",
        FormIds.PureGooBeltInventory,
        FormIds.PureGooBeltRendered,
        null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: true,
        ObeysPureGooLock: true,
        PureGooQuest: FormIds.PureGooBeltQuest);

    public static readonly DeviceSpec SoulGooCatsuit = new(
        "GooBelt_SoulGooCatsuit",
        "Black Soul-Goo Catsuit",
        "A skin of soul-charged black goo that pushes off plugs, piercings, harnesses and corsets forced on the wearer and keeps other restraints from closing on the body and arms.",
        FormIds.SoulGooCatsuitInventory,
        FormIds.SoulGooCatsuitRendered,
        null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: true);

    public static readonly DeviceSpec SoulGooGloves = new(
        "GooBelt_SoulGooGloves",
        "Black Soul-Goo Gloves",
        "Soul-charged black goo gloves that keep other gloves and mittens off the wearer's hands.",
        FormIds.SoulGooGlovesInventory,
        FormIds.SoulGooGlovesRendered,
        null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: true);

    public static readonly DeviceSpec SoulGooBoots = new(
        "GooBelt_SoulGooBoots",
        "Black Soul-Goo Ballet Boots",
        "Soul-charged black goo ballet boots that keep other boots, cuffs, hobbles and shackles off the wearer's legs.",
        FormIds.SoulGooBootsInventory,
        FormIds.SoulGooBootsRendered,
        null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: true);

    public static readonly DeviceSpec SoulGooHood = new(
        "GooBelt_SoulGooHood",
        "Black Soul-Goo Hood",
        "A soul-charged black goo mask, open at the eyes and mouth, that keeps hoods, gags and blindfolds off.",
        FormIds.SoulGooHoodInventory,
        FormIds.SoulGooHoodRendered,
        null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: true);

    // The Pure Goo Suit quest's spare suit for the player, "Nicole's Spare Soul-Goo Catsuit, Gloves, Ballet Boots and Hood": the Black
    // pieces under their own records, with no Locks section and no key route, sealed by the quest lock while the quest runs and removed
    // only by Nicole's authorized removal. Not in any recipe or merchant list; they obey a Warded lockout but never start one.
    private const string SpareDescription = "Nicole's spare suit of pure goo, shaped with a soul gem. Only she can open it.";

    public static readonly DeviceSpec SpareCatsuit = SpareOf(SoulGooCatsuit, "GooBelt_SpareCatsuit", "Nicole's Spare Soul-Goo Catsuit", FormIds.SpareCatsuitInventory, FormIds.SpareCatsuitRendered);
    public static readonly DeviceSpec SpareGloves = SpareOf(SoulGooGloves, "GooBelt_SpareGloves", "Nicole's Spare Soul-Goo Gloves", FormIds.SpareGlovesInventory, FormIds.SpareGlovesRendered);
    public static readonly DeviceSpec SpareBoots = SpareOf(SoulGooBoots, "GooBelt_SpareBoots", "Nicole's Spare Soul-Goo Ballet Boots", FormIds.SpareBootsInventory, FormIds.SpareBootsRendered);
    public static readonly DeviceSpec SpareHood = SpareOf(SoulGooHood, "GooBelt_SpareHood", "Nicole's Spare Soul-Goo Hood", FormIds.SpareHoodInventory, FormIds.SpareHoodRendered);

    private static DeviceSpec SpareOf(DeviceSpec black, string editorIdPrefix, string name, FormKey inventory, FormKey rendered) =>
        black with
        {
            EditorIdPrefix = editorIdPrefix,
            Name = name,
            Description = SpareDescription,
            InventoryKey = inventory,
            RenderedKey = rendered,
            KeyUnlockable = false,
            NoLocks = true,
            ObeysPureGooSuitLock = true,
        };

    // Worn only through bondage mode; never sold or crafted. Like the rest of the set it obeys the Warded lockout
    // without starting one, but its plug may still be removed during one.
    public static readonly DeviceSpec SoulGooGag = new(
        "GooBelt_SoulGooGag",
        "Black Soul-Goo Panel Gag",
        "A panel gag of soul-charged black goo that can be worn with the Soul-Goo hood. The goo draws the plug out when a fight breaks out and presses it back in once the danger has passed, or an hour after the wearer takes it out by hand.",
        FormIds.SoulGooGagInventory,
        FormIds.SoulGooGagRendered,
        null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: true,
        DestroyOnRemove: true,
        KeyUnlockable: false,
        SpecialMenu: GameForms.UdPanelGagSpecialMsg,
        Enchantment: GameForms.SoulGooGagEnchantment,
        RequiresBondageMode: true);

    // The arm restraints of bondage mode: worn only through it, destroyed on removal, no key route, and released only
    // from their own Special menu for an hour (GooBelt_BondageSpecialMsg). Never sold or crafted.
    public static readonly DeviceSpec SoulGooArmbinder = new(
        "GooBelt_SoulGooArmbinder",
        "Black Soul-Goo Armbinder",
        "A soul-charged black goo armbinder that holds the wearer's arms behind their back while bondage mode is engaged. It cannot be taken off, only released for an hour.",
        FormIds.SoulGooArmbinderInventory,
        FormIds.SoulGooArmbinderRendered,
        null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: true,
        DestroyOnRemove: true,
        KeyUnlockable: false,
        SpecialMenu: FormIds.BondageSpecialMsg,
        Enchantment: GameForms.HeavyBondageEnchantment,
        RequiresBondageMode: true,
        BondageType: "Armbinder");

    public static readonly DeviceSpec SoulGooBoxbinder = new(
        "GooBelt_SoulGooBoxbinder",
        "Black Soul-Goo Boxbinder",
        "A soul-charged black goo boxbinder that seals the wearer's arms while bondage mode is engaged. It cannot be taken off, only released for an hour.",
        FormIds.SoulGooBoxbinderInventory,
        FormIds.SoulGooBoxbinderRendered,
        null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: true,
        DestroyOnRemove: true,
        KeyUnlockable: false,
        SpecialMenu: FormIds.BondageSpecialMsg,
        Enchantment: GameForms.HeavyBondageEnchantment,
        RequiresBondageMode: true,
        BondageType: "Boxbinder");

    public static readonly DeviceSpec SoulGooButterfly = new(
        "GooBelt_SoulGooButterfly",
        "Black Soul-Goo Butterfly Binder",
        "A soul-charged black goo butterfly binder that pins the wearer's arms out of reach while bondage mode is engaged. It cannot be taken off, only released for an hour.",
        FormIds.SoulGooButterflyInventory,
        FormIds.SoulGooButterflyRendered,
        null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: true,
        DestroyOnRemove: true,
        KeyUnlockable: false,
        SpecialMenu: FormIds.BondageSpecialMsg,
        Enchantment: GameForms.SoulGooButterflyEnchantment,
        RequiresBondageMode: true,
        BondageType: "Butterfly binder");

    // The goo tie-up used while the Warded arm cuffs are worn: an invisible binding, like UD's cuffs tie-up. Both records
    // are nameless so it never shows in the inventory; the name here is only the DD script's deviceName.
    public static readonly DeviceSpec SoulGooBinding = new(
        "GooBelt_SoulGooBinding",
        "Soul-Goo Binding",
        "",
        FormIds.SoulGooBindingInventory,
        FormIds.SoulGooBindingRendered,
        null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: true,
        DestroyOnRemove: true,
        KeyUnlockable: false,
        SpecialMenu: FormIds.BondageSpecialMsg,
        Enchantment: GameForms.HeavyBondageEnchantment,
        RequiresBondageMode: true,
        BondageType: "Binding",
        Nameless: true);
}
