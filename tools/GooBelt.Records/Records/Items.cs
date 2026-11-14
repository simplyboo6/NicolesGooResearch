using System.Drawing;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Assets;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Skyrim.Assets;
using Noggog;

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
    // Set only on the Soul-Goo panel gag: the inventory script destroys the item when it is removed (UD reads
    // DestroyOnRemove from it).
    bool DestroyOnRemove = false,
    // False only on the panel gag, whose rendered script then refuses every key, lockpick and repair route.
    bool KeyUnlockable = true,
    // UD's Special menu for the rendered device (both the wearer's and the helper's), when it has one of its own.
    FormKey? SpecialMenu = null,
    // Enchantment copied onto the rendered armor from the DD source.
    FormKey? Enchantment = null,
    // Set only on the armoured Soul-Goo pieces: the Skyrim slot keyword (ArmorCuirass, ArmorGauntlets, ArmorBoots or
    // ArmorHelmet) that makes the inventory record enchantable by the player. Null keeps MagicDisallowEnchanting.
    FormKey? EnchantSlotKeyword = null,
    // Set only on the armoured catsuits: a keyword the inventory item's equip script removes from the base form around
    // every equip (ArmorCuirass: Devious Interests unequips a body item that carries it) and restores shortly after.
    FormKey? HideOnEquipKeyword = null,
    // Set only on the armoured Soul-Goo pieces: the armour class and stats of the inventory record, which DD keeps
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
/// Armour class and stats of an armoured Soul-Goo inventory record. The weight is the vanilla class weight; the rendered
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

internal static class DeviceCatalog
{
    public static readonly DeviceKind Belt = new(
        "GooBelt_BeltRenderScript",
        GameForms.ZadDeviousBelt,
        // DD belts occupy slot 49 (0x80000), not the vanilla body slot 32 (0x4).
        (BipedObjectFlag)0x80000,
        [
            GameForms.ZadDeviousBelt,
            GameForms.ZadLockable,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
            GameForms.ZadPlugAnal,
            GameForms.ZadPlugVaginal,
            GameForms.ZadPiercingsVaginal,
        ],
        // A device under a Warded belt that adds to the lockout. The Warded belt itself carries
        // these keywords, so they are counted before it is equipped.
        [GameForms.ZadPlugAnal, GameForms.ZadPlugVaginal, GameForms.ZadPiercingsVaginal]);

    public static readonly DeviceKind Bra = new(
        "GooBelt_BraRenderScript",
        GameForms.ZadDeviousBra,
        // DD bras occupy slot 56 (0x04000000).
        (BipedObjectFlag)0x04000000,
        [
            GameForms.ZadDeviousBra,
            // UD's Abadon outfit/goo routes only check this keyword, and UD's bra filter allows
            // silent equips, so zad_DeviousBra alone does not stop them adding a nipple piercing.
            GameForms.ZadPiercingsNipple,
            GameForms.ZadLockable,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
        ],
        [GameForms.ZadPiercingsNipple]);

    // The collar blocks nothing: no belt, bra, plug or piercing keyword.
    public static readonly DeviceKind Collar = new(
        "GooBelt_CollarRenderScript",
        GameForms.ZadDeviousCollar,
        // DD collars occupy slot 45 (0x8000).
        (BipedObjectFlag)0x8000,
        [
            GameForms.ZadDeviousCollar,
            GameForms.ZadLockable,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
        ],
        // The collar obeys a lockout but has nothing beneath it to count, so it never starts one.
        []);

    // One render script serves both cuffs. Like the collar they block nothing, so they obey a
    // lockout but never start one; only the keyword and slot differ between arms and legs.
    public static readonly DeviceKind ArmCuffs = new(
        "GooBelt_CuffsRenderScript",
        GameForms.ZadDeviousArmCuffs,
        // DD arm cuffs occupy slot 59 (0x20000000).
        (BipedObjectFlag)0x20000000,
        [
            GameForms.ZadDeviousArmCuffs,
            GameForms.ZadLockable,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
        ],
        []);

    public static readonly DeviceKind LegCuffs = new(
        "GooBelt_CuffsRenderScript",
        GameForms.ZadDeviousLegCuffs,
        // DD leg cuffs occupy slot 53 (0x00800000).
        (BipedObjectFlag)0x00800000,
        [
            GameForms.ZadDeviousLegCuffs,
            GameForms.ZadLockable,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
        ],
        []);

    // The Black Soul-Goo set (docs/SPEC.md 5.3). The belt reuses Belt. The other four share one render
    // script, which only differs from the cuffs script in the UD device type it reports. Slots are the
    // DD source rendered records' own.
    public static readonly DeviceKind SoulGooCatsuitKind = new(
        "GooBelt_SoulGooRenderScript",
        GameForms.ZadDeviousSuit,
        // Body, Forearms and Calves (slots 32, 34, 38) plus slot 58. UD's ActorBelted looks in slot 58 whenever the
        // harness keyword is worn (UDCustomDeviceMain.psc:2218-2238) and DD maps harness and corset to slot 58
        // (zadLibs.psc:612-655), so with the catsuit there that lookup finds the catsuit.
        // Slot 58 is kept for UD's ActorBelted harness lookup and the harness refusal, even though no slot-58
        // mesh renders. The catsuit carries the harness keyword but not the corset keyword: corsets are refused
        // through UD's own check, which refuses a corset while zad_DeviousHarness is worn
        // (UD_CustomDevice_EquipScript.psc:482). Plain DD (non-UD) corsets are unverified (reasoned, unverified).
        (BipedObjectFlag)0x10000114,
        [
            GameForms.ZadDeviousSuit,
            // Chastity belt and bra keywords without their slots, like UD's Punisher Suit, plus the harness
            // keyword: the catsuit holds slot 58.
            GameForms.ZadDeviousBelt,
            GameForms.ZadDeviousBra,
            GameForms.ZadPlugAnal,
            GameForms.ZadPlugVaginal,
            GameForms.ZadPiercingsVaginal,
            GameForms.ZadPiercingsNipple,
            GameForms.ZadDeviousArmCuffs,
            GameForms.ZadDeviousHarness,
            GameForms.ZadLockable,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
        ],
        // Our own devices are never counted, so the catsuit never starts a lockout.
        []);

    public static readonly DeviceKind SoulGooGlovesKind = new(
        "GooBelt_SoulGooRenderScript",
        GameForms.ZadDeviousGloves,
        // Hands (slot 33).
        (BipedObjectFlag)0x8,
        [
            GameForms.ZadDeviousGloves,
            GameForms.ZadLockable,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
        ],
        []);

    public static readonly DeviceKind SoulGooBootsKind = new(
        "GooBelt_SoulGooRenderScript",
        GameForms.ZadDeviousBoots,
        // Feet (slot 37).
        (BipedObjectFlag)0x80,
        [
            GameForms.ZadDeviousBoots,
            GameForms.ZadDeviousLegCuffs,
            GameForms.ZadLockable,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
        ],
        []);

    public static readonly DeviceKind SoulGooHoodKind = new(
        "GooBelt_SoulGooRenderScript",
        GameForms.ZadDeviousHood,
        // Hair and Circlet (slots 31 and 42); not slot 45. The collar keyword (without its slot) blocks other
        // mods' collars while the hood is worn.
        (BipedObjectFlag)0x1002,
        [
            GameForms.ZadDeviousHood,
            GameForms.ZadPermitOral,
            GameForms.ZadDeviousCollar,
            GameForms.ZadLockable,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
        ],
        []);

    // The Soul-Goo panel gag (bondage mode). Slot 44 is the DD source's own.
    public static readonly DeviceKind SoulGooGagKind = new(
        "GooBelt_SoulGooGagRenderScript",
        GameForms.ZadDeviousGag,
        (BipedObjectFlag)0x4000,
        [
            GameForms.ZadDeviousGag,
            GameForms.ZadDeviousGagPanel,
            GameForms.ZadLockable,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
        ],
        []);

    // The bondage mode arm restraints. Heavy bondage is the device keyword (DD's own armbinders use it on their inventory
    // scripts); the keyword lists are the DD rendered records' own, plus our lock and quest keywords like the gag.
    public static readonly DeviceKind SoulGooArmbinderKind = new(
        "GooBelt_BondageRenderScript",
        GameForms.ZadDeviousHeavyBondage,
        (BipedObjectFlag)0x10000,
        [
            GameForms.ZadLockable,
            GameForms.ZadDeviousArmbinder,
            GameForms.ZadDeviousHeavyBondage,
            GameForms.ZadHideHands,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
        ],
        []);

    public static readonly DeviceKind SoulGooBoxbinderKind = new(
        "GooBelt_BondageRenderScript",
        GameForms.ZadDeviousHeavyBondage,
        (BipedObjectFlag)0x10000,
        [
            GameForms.ZadLockable,
            GameForms.ZadDeviousArmbinder,
            GameForms.ZadDeviousHeavyBondage,
            GameForms.ZadDeviousBoxbinder,
            GameForms.ZadHideHands,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
        ],
        []);

    public static readonly DeviceKind SoulGooButterflyKind = new(
        "GooBelt_BondageRenderScript",
        GameForms.ZadDeviousHeavyBondage,
        (BipedObjectFlag)0x10000,
        [
            GameForms.ZadLockable,
            GameForms.ZadDeviousArmbinder,
            GameForms.ZadDeviousHeavyBondage,
            GameForms.ZadHideArms,
            GameForms.ZadDeviousButterfly,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
        ],
        []);

    // Mirrors UD's invisible armbinder (UD_InvisibleArmbinder 156EEB) keywords, no model and no name, except
    // zad_InventoryDevice: on a rendered record it makes Devious Interests re-lock the rendered item alone when UD
    // removes it, with no inventory item for UD to initialise from.
    public static readonly DeviceKind SoulGooBindingKind = new(
        "GooBelt_BondageRenderScript",
        GameForms.ZadDeviousHeavyBondage,
        (BipedObjectFlag)0x10000,
        [
            GameForms.ZadDeviousHeavyBondage,
            GameForms.ZadDeviousArmbinder,
            GameForms.UdInvisibleHeavyBondage,
            GameForms.ZadNoHide,
            GameForms.ZadLockable,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
        ],
        []);

    public static readonly DeviceSpec GooSteelBelt = new(
        "GooBelt_GooResistant",
        "Goo-Steel Chastity Belt",
        "Goo worked into the steel makes it soft and skin-tight, stopping any goo from entering under the belt and blocking plugs and piercings.",
        FormIds.GooResistantInventory,
        FormIds.GooResistantRendered,
        FormIds.LatexTextureSet,
        HasGooProtectionQuest: true,
        ObeysWardedLockout: true);

    // The Goo Evolution quest's belt: named, described and drawn like the Goo-Steel belt (shared
    // texture set and armature), but a separate record so only it totals magic exposure. It does not
    // advance Goo Protection and has no recipe.
    public static readonly DeviceSpec EvolvingBelt = new(
        "GooBelt_EvolvingBelt",
        "Goo-Steel Chastity Belt",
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

    public static readonly DeviceSpec SoulGooCatsuit = new(
        "GooBelt_SoulGooCatsuit",
        "Black Soul-Goo Catsuit",
        "A skin of soul-charged black goo that seals the wearer like a chastity belt and bra and keeps other restraints from closing on the body and arms.",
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

internal static partial class Items
{
    // Difficulty 255 disables lockpicking; accessibility 100 lets the wearer use the Soul Key.
    private const int SoulLock = 0x7FE400;

    internal sealed record KeywordSet(Keyword RemovalToken, Keyword DeviceKeyword);

    internal sealed record BeltSet(Armor GooResistantInventory, Armor GooResistantRendered, Armor EvolvingRendered);

    internal sealed record BraSet(Armor Inventory, Armor Rendered);

    private sealed record DevicePair(Armor Inventory, Armor Rendered);

    public static KeywordSet BuildKeywords(SkyrimMod mod)
    {
        var removalToken = mod.Keywords.AddNew().WithFormKey(FormIds.RemovalToken);
        removalToken.EditorID = "GooBelt_RemovalToken";
        removalToken.Color = Color.Black;

        var deviceKeyword = mod.Keywords.AddNew().WithFormKey(FormIds.DeviceKeyword);
        deviceKeyword.EditorID = "GooBelt_DeviceKeyword";
        deviceKeyword.Color = Color.Black;

        return new KeywordSet(removalToken, deviceKeyword);
    }

    public static Key BuildSoulKey(SkyrimMod mod)
    {
        var soulKey = mod.Keys.AddNew().WithFormKey(FormIds.SoulKey);
        soulKey.EditorID = "GooBelt_SoulKey";
        soulKey.Name = "Soul Key";
        soulKey.Model = new Model { File = GameForms.SoulKeyModel };
        soulKey.Value = 500;
        soulKey.Weight = 0f;
        soulKey.ObjectBounds = new ObjectBounds();
        return soulKey;
    }

    public static BeltSet BuildBelts(SkyrimMod mod, KeywordSet keywords, Key soulKey, SourceMods sources)
    {
        var belt = BuildDevice(mod, DeviceCatalog.GooSteelBelt, DeviceCatalog.Belt, keywords, soulKey, sources.DeviousExpansionBeltInventory);
        var evolving = BuildDevice(mod, DeviceCatalog.EvolvingBelt, DeviceCatalog.Belt, keywords, soulKey, sources.DeviousExpansionBeltInventory);
        return new BeltSet(belt.Inventory, belt.Rendered, evolving.Rendered);
    }

    public static void BuildLatexAssets(SkyrimMod mod, ArmorAddon sourceArmature, BeltSet belts)
    {
        var textureSet = BuildTextureSet(
            mod,
            FormIds.LatexTextureSet,
            "GooBelt_LatexBlackTS",
            GameForms.GooSteelBeltDiffusePath,
            GameForms.GooSteelBeltNormalPath,
            GameForms.GooSteelBeltEnvironmentMaskPath,
            GameForms.DdEnvironmentPath);
        // Copy every source field first (Model.Data, male/female containers, priority,
        // weight slider, etc.), then remap only the alternate textures. Manual
        // field-by-field copies kept producing an ARMA that the game did not render.
        var latexArmature = BuildArmature(mod, sourceArmature, FormIds.LatexArmature, "GooBelt_LatexBlackAA", textureSet.FormKey);
        belts.GooResistantRendered.Armature.Add(new FormLink<IArmorAddonGetter>(latexArmature.FormKey));
        // The evolving belt looks identical, so it shares the Goo-Steel belt's armature.
        belts.EvolvingRendered.Armature.Add(new FormLink<IArmorAddonGetter>(latexArmature.FormKey));
    }

    public static BraSet BuildGooSteelBra(SkyrimMod mod, KeywordSet keywords, Key soulKey, SourceMods sources)
    {
        var bra = BuildDevice(mod, DeviceCatalog.GooSteelBra, DeviceCatalog.Bra, keywords, soulKey, sources.DeviousExpansionBraInventory);
        return new BraSet(bra.Inventory, bra.Rendered);
    }

    public static void BuildBraLatexAssets(SkyrimMod mod, ArmorAddon sourceArmature, BraSet bra)
    {
        var textureSet = BuildTextureSet(
            mod,
            FormIds.BraLatexTextureSet,
            "GooBelt_BraLatexBlackTS",
            GameForms.GooSteelBraDiffusePath,
            GameForms.GooSteelBraNormalPath,
            GameForms.GooSteelBraEnvironmentMaskPath,
            GameForms.DdEnvironmentPath);
        // The source is the female-only LS black bra ARMA, used only for its model and
        // braPadded alternate-texture slot; the texture set is the custom goo-steel atlas.
        var latexArmature = BuildArmature(mod, sourceArmature, FormIds.BraLatexArmature, "GooBelt_BraLatexBlackAA", textureSet.FormKey);
        bra.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(latexArmature.FormKey));
    }

    public static void BuildWardedSet(SkyrimMod mod, KeywordSet keywords, Key soulKey, SourceMods sources)
    {
        var belt = BuildDevice(mod, DeviceCatalog.WardedBelt, DeviceCatalog.Belt, keywords, soulKey, sources.DeviousExpansionBeltInventory);
        var bra = BuildDevice(mod, DeviceCatalog.WardedBra, DeviceCatalog.Bra, keywords, soulKey, sources.DeviousExpansionBraInventory);
        var collar = BuildDevice(mod, DeviceCatalog.WardedCollar, DeviceCatalog.Collar, keywords, soulKey, sources.DeviousExpansionCollarInventory);
        var armCuffs = BuildDevice(mod, DeviceCatalog.WardedArmCuffs, DeviceCatalog.ArmCuffs, keywords, soulKey, sources.DeviousExpansionArmCuffsInventory);
        var legCuffs = BuildDevice(mod, DeviceCatalog.WardedLegCuffs, DeviceCatalog.LegCuffs, keywords, soulKey, sources.DeviousExpansionLegCuffsInventory);

        // Each Warded piece has its own texture set (even while the belt and bra still point at the
        // Goo-Steel atlases) so a later batch can repoint them without touching the ARMA links.
        var beltTextureSet = BuildTextureSet(
            mod,
            FormIds.WardedBeltTextureSet,
            "GooBelt_WardedBeltTS",
            GameForms.WardedBeltDiffusePath,
            GameForms.WardedBeltNormalPath,
            GameForms.WardedBeltEnvironmentMaskPath,
            GameForms.WardedBeltEnvironmentPath);
        var braTextureSet = BuildTextureSet(
            mod,
            FormIds.WardedBraTextureSet,
            "GooBelt_WardedBraTS",
            GameForms.WardedBraDiffusePath,
            GameForms.WardedBraNormalPath,
            GameForms.WardedBraEnvironmentMaskPath,
            GameForms.WardedBraEnvironmentPath);
        var collarTextureSet = BuildTextureSet(
            mod,
            FormIds.WardedCollarTextureSet,
            "GooBelt_WardedCollarTS",
            GameForms.WardedCollarDiffusePath,
            GameForms.WardedCollarNormalPath,
            GameForms.WardedCollarEnvironmentMaskPath,
            GameForms.WardedCollarEnvironmentPath);
        var armCuffsTextureSet = BuildTextureSet(
            mod,
            FormIds.WardedArmCuffsTextureSet,
            "GooBelt_WardedArmCuffsTS",
            GameForms.WardedArmCuffsDiffusePath,
            GameForms.WardedArmCuffsNormalPath,
            GameForms.WardedArmCuffsEnvironmentMaskPath,
            GameForms.WardedArmCuffsEnvironmentPath);
        var legCuffsTextureSet = BuildTextureSet(
            mod,
            FormIds.WardedLegCuffsTextureSet,
            "GooBelt_WardedLegCuffsTS",
            GameForms.WardedLegCuffsDiffusePath,
            GameForms.WardedLegCuffsNormalPath,
            GameForms.WardedLegCuffsEnvironmentMaskPath,
            GameForms.WardedLegCuffsEnvironmentPath);

        var beltArmature = BuildArmature(mod, sources.DeviousExpansionArmature, FormIds.WardedBeltArmature, "GooBelt_WardedBeltAA", beltTextureSet.FormKey);
        var braArmature = BuildArmature(mod, sources.DeviousExpansionBraArmature, FormIds.WardedBraArmature, "GooBelt_WardedBraAA", braTextureSet.FormKey);
        var collarArmature = BuildArmature(mod, sources.DeviousExpansionCollarArmature, FormIds.WardedCollarArmature, "GooBelt_WardedCollarAA", collarTextureSet.FormKey);
        var armCuffsArmature = BuildArmature(mod, sources.DeviousExpansionArmCuffsArmature, FormIds.WardedArmCuffsArmature, "GooBelt_WardedArmCuffsAA", armCuffsTextureSet.FormKey);
        var legCuffsArmature = BuildArmature(mod, sources.DeviousExpansionLegCuffsArmature, FormIds.WardedLegCuffsArmature, "GooBelt_WardedLegCuffsAA", legCuffsTextureSet.FormKey);
        belt.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(beltArmature.FormKey));
        bra.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(braArmature.FormKey));
        collar.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(collarArmature.FormKey));
        armCuffs.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(armCuffsArmature.FormKey));
        legCuffs.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(legCuffsArmature.FormKey));
    }

    public static void BuildSoulGooSet(SkyrimMod mod, KeywordSet keywords, Key soulKey, SourceMods sources)
    {
        // The rendered ARMOs link DD Expansion's own ARMAs directly (it is a master).
        var pieces = new (DeviceSpec Spec, DeviceKind Kind, IArmorGetter Source, FormKey[] Armatures)[]
        {
            (DeviceCatalog.SoulGooBelt, DeviceCatalog.Belt, sources.SoulGooBeltInventory, [GameForms.SoulGooBeltArmature]),
            (DeviceCatalog.SoulGooCatsuit, DeviceCatalog.SoulGooCatsuitKind, sources.SoulGooCatsuitInventory, [GameForms.SoulGooCatsuitArmature]),
            (DeviceCatalog.SoulGooGloves, DeviceCatalog.SoulGooGlovesKind, sources.SoulGooGlovesInventory, [GameForms.SoulGooGlovesArmature]),
            (DeviceCatalog.SoulGooBoots, DeviceCatalog.SoulGooBootsKind, sources.SoulGooBootsInventory, [GameForms.SoulGooBootsArmature]),
            // Default races, then Argonian, Khajiit and Orc.
            (DeviceCatalog.SoulGooHood, DeviceCatalog.SoulGooHoodKind, sources.SoulGooHoodInventory,
                [GameForms.SoulGooHoodArmature, GameForms.SoulGooHoodArgonianArmature, GameForms.SoulGooHoodKhajiitArmature, GameForms.SoulGooHoodOrcArmature]),
        };
        foreach (var (spec, kind, source, armatures) in pieces)
        {
            var device = BuildDevice(mod, spec, kind, keywords, soulKey, source);
            foreach (var armature in armatures)
            {
                device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(armature));
            }
        }
    }

    // The Soul-Goo panel gag (bondage mode). Built like the set's pieces; the rendered armor links DD Expansion's
    // own ARMA.
    public static void BuildSoulGooGag(SkyrimMod mod, KeywordSet keywords, Key soulKey, SourceMods sources)
    {
        var device = BuildDevice(mod, DeviceCatalog.SoulGooGag, DeviceCatalog.SoulGooGagKind, keywords, soulKey, sources.SoulGooGagInventory);
        device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(GameForms.SoulGooGagArmature));
    }

    // The arm restraints of bondage mode. Like the gag they link DD Expansion's own ARMAs; the binding has none.
    public static void BuildSoulGooRestraints(SkyrimMod mod, KeywordSet keywords, Key soulKey, SourceMods sources)
    {
        var restraints = new (DeviceSpec Spec, DeviceKind Kind, IArmorGetter? Source, FormKey? Armature)[]
        {
            (DeviceCatalog.SoulGooArmbinder, DeviceCatalog.SoulGooArmbinderKind, sources.SoulGooArmbinderInventory, GameForms.SoulGooArmbinderArmature),
            (DeviceCatalog.SoulGooBoxbinder, DeviceCatalog.SoulGooBoxbinderKind, sources.SoulGooBoxbinderInventory, GameForms.SoulGooBoxbinderArmature),
            (DeviceCatalog.SoulGooButterfly, DeviceCatalog.SoulGooButterflyKind, sources.SoulGooButterflyInventory, GameForms.SoulGooButterflyArmature),
            (DeviceCatalog.SoulGooBinding, DeviceCatalog.SoulGooBindingKind, null, null),
        };
        foreach (var (spec, kind, source, armature) in restraints)
        {
            var device = BuildDevice(mod, spec, kind, keywords, soulKey, source);
            if (armature is { } link)
            {
                device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(link));
            }
        }
    }

    // The five Warded recipes share one gate; the Goo Evolution quest will set the global. The
    // gem is the filled Black Soul Gem, matching the Soul Key sale.
    public static void BuildWardedRecipes(SkyrimMod mod)
    {
        var recipes = new (FormKey Recipe, string EditorId, FormKey Created, FormKey Base)[]
        {
            (FormIds.WardedBeltRecipe, "GooBelt_Recipe_WardedBelt", FormIds.WardedBeltInventory, GameForms.SteelBeltInventory),
            (FormIds.WardedBraRecipe, "GooBelt_Recipe_WardedBra", FormIds.WardedBraInventory, GameForms.SteelBraInventory),
            (FormIds.WardedCollarRecipe, "GooBelt_Recipe_WardedCollar", FormIds.WardedCollarInventory, GameForms.SteelCollarInventory),
            (FormIds.WardedArmCuffsRecipe, "GooBelt_Recipe_WardedArmCuffs", FormIds.WardedArmCuffsInventory, GameForms.SteelArmCuffsInventory),
            (FormIds.WardedLegCuffsRecipe, "GooBelt_Recipe_WardedLegCuffs", FormIds.WardedLegCuffsInventory, GameForms.SteelLegCuffsInventory),
        };
        foreach (var (key, editorId, created, baseItem) in recipes)
        {
            var recipe = mod.ConstructibleObjects.AddNew().WithFormKey(key);
            recipe.EditorID = editorId;
            recipe.WorkbenchKeyword = new FormLinkNullable<IKeywordGetter>(GameForms.CraftingSmithingForge);
            recipe.CreatedObject = new FormLinkNullable<IConstructibleGetter>(created);
            recipe.CreatedObjectCount = 1;
            recipe.Items = new ExtendedList<ContainerEntry>
            {
                BuildHelpers.ContainerEntry(baseItem, 1),
                BuildHelpers.ContainerEntry(GameForms.ConcentratedGoo, 1),
                BuildHelpers.ContainerEntry(GameForms.BlackSoulGemFilled, 1),
            };
            AddUnlockCondition(recipe, FormIds.WardedRecipesUnlocked);
        }
    }

    public static void BuildBraRecipe(SkyrimMod mod, Armor createdBra)
    {
        var recipe = mod.ConstructibleObjects.AddNew().WithFormKey(FormIds.BraRecipe);
        recipe.EditorID = "GooBelt_Recipe_Bra";
        recipe.WorkbenchKeyword = new FormLinkNullable<IKeywordGetter>(GameForms.CraftingSmithingForge);
        recipe.CreatedObject = new FormLinkNullable<IConstructibleGetter>(createdBra.FormKey);
        recipe.CreatedObjectCount = 1;
        recipe.Items = new ExtendedList<ContainerEntry>
        {
            BuildHelpers.ContainerEntry(GameForms.SteelBraInventory, 1),
            BuildHelpers.ContainerEntry(GameForms.ConcentratedGoo, 1),
        };
        AddUnlockCondition(recipe, FormIds.BraRecipeUnlocked);
    }

    public static Book BuildJournal(SkyrimMod mod)
    {
        var book = mod.Books.AddNew().WithFormKey(FormIds.Journal);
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

    public static void BuildBeltRecipe(SkyrimMod mod, Armor createdBelt)
    {
        var recipe = mod.ConstructibleObjects.AddNew().WithFormKey(FormIds.BeltRecipe);
        recipe.EditorID = "GooBelt_Recipe_Belt";
        recipe.WorkbenchKeyword = new FormLinkNullable<IKeywordGetter>(GameForms.CraftingSmithingForge);
        recipe.CreatedObject = new FormLinkNullable<IConstructibleGetter>(createdBelt.FormKey);
        recipe.CreatedObjectCount = 1;
        recipe.Items = new ExtendedList<ContainerEntry>
        {
            BuildHelpers.ContainerEntry(GameForms.SteelBeltInventory, 1),
            BuildHelpers.ContainerEntry(GameForms.ConcentratedGoo, 1),
        };

        AddUnlockCondition(recipe, FormIds.BeltRecipeUnlocked);
    }

    private static void AddUnlockCondition(ConstructibleObject recipe, FormKey global)
    {
        var data = new GetGlobalValueConditionData();
        data.Global = new FormLinkOrIndex<IGlobalGetter>(data, global);
        recipe.Conditions.Add(new ConditionFloat
        {
            Data = data,
            CompareOperator = CompareOperator.EqualTo,
            ComparisonValue = 1,
        });
    }

    private static DevicePair BuildDevice(
        SkyrimMod mod,
        DeviceSpec spec,
        DeviceKind kind,
        KeywordSet keywords,
        Key soulKey,
        IArmorGetter? sourceInventory)
    {
        var inventory = mod.Armors.AddNew().WithFormKey(spec.InventoryKey);
        var rendered = mod.Armors.AddNew().WithFormKey(spec.RenderedKey);

        BuildInventory(spec, kind, inventory, rendered, keywords.RemovalToken.FormKey, keywords.DeviceKeyword.FormKey, soulKey.FormKey);
        BuildRendered(spec, kind, inventory, rendered, keywords.RemovalToken.FormKey, keywords.DeviceKeyword.FormKey, soulKey.FormKey);
        if (spec.Enchantment is { } enchantment)
        {
            rendered.ObjectEffect = new FormLinkNullable<IObjectEffectGetter>(enchantment);
        }

        // The inventory preview and dropped item use the ARMO world model. Like DD's own Lustrous
        // inventory items, point it at DD's mesh and retexture it with ARMO alternate textures,
        // rather than shipping a patched NIF. Rendered armors get the same model as they share the
        // ground model with the inventory item.
        if (sourceInventory is null)
        {
            // The invisible binding: no model at all.
        }
        else if (spec.TextureSetKey is { } textureSet)
        {
            inventory.WorldModel = BuildWorldModel(sourceInventory, textureSet);
            rendered.WorldModel = BuildWorldModel(sourceInventory, textureSet);
        }
        else
        {
            // No texture set (Soul-Goo set): DD's world model is used exactly as it is.
            inventory.WorldModel = CopyWorldModel(sourceInventory);
            rendered.WorldModel = CopyWorldModel(sourceInventory);
        }

        return new DevicePair(inventory, rendered);
    }

    private static GenderedItem<ArmorModel?> CopyWorldModel(IArmorGetter source) =>
        new(source.WorldModel?.Male?.DeepCopy(), source.WorldModel?.Female?.DeepCopy());

    private static GenderedItem<ArmorModel?> BuildWorldModel(IArmorGetter source, FormKey textureSet)
    {
        var sourceMale = source.WorldModel?.Male?.Model;
        var sourceFemale = source.WorldModel?.Female?.Model;
        var male = sourceMale ?? sourceFemale;
        var female = sourceFemale ?? sourceMale;
        var path = (female?.File.GivenPath)
            ?? throw new InvalidOperationException($"DD source armor {source.FormKey} has no world model path");

        // A gender with no entries borrows the other's, so a dropped item is correct for both.
        var maleEntries = sourceMale?.AlternateTextures is { Count: > 0 } ? sourceMale.AlternateTextures : sourceFemale?.AlternateTextures;
        var femaleEntries = sourceFemale?.AlternateTextures is { Count: > 0 } ? sourceFemale.AlternateTextures : sourceMale?.AlternateTextures;
        if (maleEntries is not { Count: > 0 } || femaleEntries is not { Count: > 0 })
        {
            throw new InvalidOperationException($"DD source armor {source.FormKey} has no world-model alternate textures");
        }

        return new GenderedItem<ArmorModel?>(
            new ArmorModel { Model = CopyModel(male?.File.GivenPath ?? path, maleEntries, textureSet) },
            new ArmorModel { Model = CopyModel(path, femaleEntries, textureSet) });
    }

    private static Model CopyModel(string path, IReadOnlyList<IAlternateTextureGetter> entries, FormKey textureSet)
    {
        var model = new Model { File = path, AlternateTextures = new ExtendedList<AlternateTexture>() };
        foreach (var entry in entries)
        {
            model.AlternateTextures.Add(new AlternateTexture
            {
                Name = entry.Name,
                Index = entry.Index,
                NewTexture = new FormLink<ITextureSetGetter>(textureSet),
            });
        }

        return model;
    }

    private static TextureSet BuildTextureSet(
        SkyrimMod mod,
        FormKey formKey,
        string editorId,
        string diffusePath,
        string normalPath,
        string environmentMaskPath,
        string environmentPath)
    {
        var textureSet = mod.TextureSets.AddNew().WithFormKey(formKey);
        textureSet.EditorID = editorId;
        textureSet.Flags = (TextureSet.Flag)0;
        textureSet.Diffuse = new AssetLink<SkyrimTextureAssetType>(diffusePath);
        textureSet.NormalOrGloss = new AssetLink<SkyrimTextureAssetType>(normalPath);
        textureSet.EnvironmentMaskOrSubsurfaceTint = new AssetLink<SkyrimTextureAssetType>(environmentMaskPath);
        textureSet.Environment = new AssetLink<SkyrimTextureAssetType>(environmentPath);
        return textureSet;
    }

    // Deep-copies the DD source ARMA (hand-built ARMAs did not render in game) and remaps only
    // its alternate textures onto the given texture set.
    private static ArmorAddon BuildArmature(SkyrimMod mod, ArmorAddon source, FormKey formKey, string editorId, FormKey textureSet)
    {
        var armature = source.DeepCopy();
        armature.WithFormKey(formKey);
        armature.EditorID = editorId;

        var sourceFemale = source.WorldModel?.Female
            ?? throw new InvalidOperationException($"DD source ARMA for {editorId} has no female model");
        var female = armature.WorldModel?.Female
            ?? throw new InvalidOperationException($"Copied ARMA {editorId} has no female model");
        female.AlternateTextures = new ExtendedList<AlternateTexture>();
        foreach (var alternate in sourceFemale.AlternateTextures ?? new ExtendedList<AlternateTexture>())
        {
            female.AlternateTextures.Add(new AlternateTexture
            {
                Name = alternate.Name,
                Index = alternate.Index,
                NewTexture = new FormLink<ITextureSetGetter>(textureSet),
            });
        }

        mod.ArmorAddons.Add(armature);
        return armature;
    }

    private static void BuildInventory(
        DeviceSpec spec,
        DeviceKind kind,
        Armor inventory,
        Armor rendered,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey)
    {
        SetArmorBase(
            inventory,
            $"{spec.EditorIdPrefix}_Inventory",
            spec.Nameless ? null : spec.Name,
            // The armoured pieces have no description: a DESC may replace the enchantment text on the item card (reasoned,
            // unverified).
            spec.Nameless || string.IsNullOrEmpty(spec.Description) ? null : spec.Description,
            value: 250,
            weight: spec.Armour?.Weight ?? 1.5f,
            firstPersonFlags: (BipedObjectFlag)0,
            armorType: spec.Armour?.Type ?? ArmorType.Clothing,
            // Shown on the item card only: the game ignores the rating of a slotless record (verified in game on 0.3.105), so it
            // never double-counts with the rendered record, which carries the counted rating.
            armorRating: spec.Armour?.Rating ?? 0f);

        // DD equips the inventory item as well as the rendered one while the device is locked (zadEquipScript.psc
        // 232-235), so an enchantment on the inventory item applies while worn. The enchanter only offers enchantments
        // whose worn-restriction keyword list matches the item, hence the slot keyword in place of the disallow keyword.
        FormKey[] enchantKeywords = spec.EnchantSlotKeyword is { } slotKeyword
            ? (spec.Armour is { } armour ? [slotKeyword, armour.ClassKeyword] : [slotKeyword])
            : [GameForms.MagicDisallowEnchanting];
        SetKeywords(
            inventory,
            [
                .. enchantKeywords,
                GameForms.VendorNoSale,
                GameForms.SexLabNoStrip,
                GameForms.ZadInventoryDevice,
                GameForms.UdInventoryDevice,
                GameForms.ZadQuestItem,
                GameForms.ZadBlockGeneric,
                removalToken,
                deviceKeyword,
            ]);

        var script = BuildHelpers.Script("GooBelt_EquipScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceRendered", rendered.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("zad_DeviousDevice", kind.DeviousKeyword));
        script.Properties.Add(BuildHelpers.ObjectProperty("libs", GameForms.DdLibsQuest));
        script.Properties.Add(BuildHelpers.StringProperty("deviceName", spec.Name));
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceKey", soulKey));
        if (spec.HideOnEquipKeyword is { } hideOnEquip)
        {
            script.Properties.Add(BuildHelpers.ObjectProperty("HideOnEquipKeyword", hideOnEquip));
        }

        script.Properties.Add(BuildHelpers.IntProperty("NumberOfKeysNeeded", 1));
        script.Properties.Add(BuildHelpers.BoolProperty("DestroyOnRemove", spec.DestroyOnRemove));
        if (spec.RequiresBondageMode)
        {
            script.Properties.Add(BuildHelpers.BoolProperty("RequiresBondageMode", true));
        }

        script.Properties.Add(BuildHelpers.FloatProperty("KeyBreakChance", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockJamChance", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockAccessDifficulty", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockPickEscapeChance", 0f));
        if (spec.HasGooProtectionQuest)
        {
            script.Properties.Add(BuildHelpers.ObjectProperty("GooProtectionQuest", FormIds.GooProtectionQuest));
        }

        if (spec.IsWarded && kind.WardedLockoutKeywords.Length > 0)
        {
            script.Properties.Add(BuildHelpers.ObjectProperty("WardedMonitor", FormIds.WardedMonitor));
            script.Properties.Add(BuildHelpers.ObjectListProperty("WardedLockoutKeywords", kind.WardedLockoutKeywords));
        }

        inventory.VirtualMachineAdapter = BuildHelpers.Adapter(script);
    }

    private static void BuildRendered(
        DeviceSpec spec,
        DeviceKind kind,
        Armor inventory,
        Armor rendered,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey)
    {
        // The armoured pieces carry their armour stats here: the game ignores the rating of the slotless inventory record
        // (verified in game on 0.3.105), and only slotted worn armour counts. The class and slot keywords let perks that test
        // item keywords or worn keywords (Juggernaut, Agile Defender, Matching Set, Well Fitted, Custom Fit) see the piece. It
        // keeps MagicDisallowEnchanting, so the enchanter lists only the inventory record, and weighs nothing (the inventory
        // record carries the vanilla weight).
        SetArmorBase(
            rendered,
            $"{spec.EditorIdPrefix}_Rendered",
            name: null,
            description: null,
            value: 275,
            weight: spec.Armour is null ? 5f : 0f,
            firstPersonFlags: kind.RenderedSlot,
            armorType: spec.Armour?.Type ?? ArmorType.Clothing,
            armorRating: spec.Armour?.Rating ?? 0f);

        FormKey[] armourKeywords = spec.Armour is { } armour && spec.EnchantSlotKeyword is { } slotKeyword
            // The vanilla Matching Set perks count a material keyword on worn apparel, and the rendered record is the counted
            // armour. The inventory record has none, so the material cannot be double-counted or affect enchanting.
            ? [armour.ClassKeyword, armour.MaterialKeyword, slotKeyword]
            : [];
        SetKeywords(
            rendered,
            [
                GameForms.MagicDisallowEnchanting,
                GameForms.VendorNoSale,
                GameForms.SexLabNoStrip,
                .. armourKeywords,
                .. kind.RenderedKeywords,
                deviceKeyword,
            ]);

        var script = BuildHelpers.Script(kind.RenderScript);
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("UD_DeviceKeyword", kind.DeviousKeyword));
        script.Properties.Add(BuildHelpers.ObjectProperty("RemovalToken", removalToken));
        script.Properties.Add(BuildHelpers.ObjectProperty("zad_deviceKey", soulKey));
        script.Properties.Add(BuildHelpers.IntListProperty("UD_LockList", SoulLock));
        script.Properties.Add(BuildHelpers.StringListProperty("UD_LockNameList", "Soul Lock"));
        script.Properties.Add(BuildHelpers.IntProperty("UD_Level", 1));
        script.Properties.Add(BuildHelpers.IntProperty("UD_Cooldown", 0));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_CutChance", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_ResistPhysical", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_ResistMagicka", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_base_stat_drain", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_durability_damage_base", 0f));
        script.Properties.Add(BuildHelpers.IntProperty("UD_StruggleCritChance", 0));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_StruggleCritDuration", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_StruggleCritMul", 0f));

        if (spec.ObeysWardedLockout)
        {
            script.Properties.Add(BuildHelpers.BoolProperty("ObeysWardedLockout", true));
        }

        if (spec.IsWarded)
        {
            // The Special menu and its duration picker; the monitor is looked up at runtime, so no link to it.
            script.Properties.Add(BuildHelpers.BoolProperty("HasWardedMenu", true));
            script.Properties.Add(BuildHelpers.ObjectProperty("UD_SpecialMenuInteraction", FormIds.WardedSpecialMsg));
            script.Properties.Add(BuildHelpers.ObjectProperty("UD_SpecialMenuInteractionWH", FormIds.WardedSpecialMsg));
            script.Properties.Add(BuildHelpers.ObjectProperty("WardedLockoutMsg", FormIds.WardedLockoutMsg));
        }

        if (spec.SpecialMenu is { } specialMenu)
        {
            script.Properties.Add(BuildHelpers.ObjectProperty("UD_SpecialMenuInteraction", specialMenu));
            script.Properties.Add(BuildHelpers.ObjectProperty("UD_SpecialMenuInteractionWH", specialMenu));
        }

        if (!spec.KeyUnlockable)
        {
            script.Properties.Add(BuildHelpers.BoolProperty("KeyUnlockable", false));
        }

        if (spec.BondageType is { } bondageType)
        {
            script.Properties.Add(BuildHelpers.StringProperty("BondageType", bondageType));
            if (spec.Nameless)
            {
                script.Properties.Add(BuildHelpers.StringProperty("DisplayName", spec.Name));
            }
        }

        if (spec.TiesArms)
        {
            script.Properties.Add(BuildHelpers.BoolProperty("TiesArms", true));
        }

        if (spec.ObeysEvolutionLock)
        {
            script.Properties.Add(BuildHelpers.BoolProperty("ObeysEvolutionLock", true));
        }

        if (spec.EvolutionQuest is { } evolutionQuest)
        {
            script.Properties.Add(BuildHelpers.ObjectProperty("EvolutionQuest", evolutionQuest));
        }

        rendered.VirtualMachineAdapter = BuildHelpers.Adapter(script);
    }

    private static void SetArmorBase(
        Armor armor,
        string editorId,
        string? name,
        string? description,
        uint value,
        float weight,
        BipedObjectFlag firstPersonFlags,
        ArmorType armorType = ArmorType.Clothing,
        float armorRating = 0f)
    {
        armor.EditorID = editorId;
        if (name is not null)
        {
            armor.Name = name;
        }

        if (description is not null)
        {
            armor.Description = description;
        }

        armor.ArmorRating = armorRating;
        armor.Value = value;
        armor.Weight = weight;
        armor.BodyTemplate = new BodyTemplate
        {
            ArmorType = armorType,
            FirstPersonFlags = firstPersonFlags,
        };
        armor.Race = new FormLinkNullable<IRaceGetter>(GameForms.DefaultRace);
        armor.ObjectBounds = new ObjectBounds();
    }

    private static void SetKeywords(Armor armor, params FormKey[] keywords)
    {
        armor.Keywords = new ExtendedList<IFormLinkGetter<IKeywordGetter>>();
        foreach (var keyword in keywords)
        {
            armor.Keywords.Add(new FormLink<IKeywordGetter>(keyword));
        }
    }

    private const string JournalText =
        "17th of Last Seed, 4E 199\n\n" +
        "Me and Amelia have arrived at the ruins. It's perfect for our research, near Winterhold for " +
        "supplies and next to Yngol Barrow for a reliable source of goo. We'll start delving tomorrow.\n\n" +
        "18th of Last Seed, 4E 199\n\n" +
        "Our first delve went well and we've cleared out the Draugr for now. Those bastards always come " +
        "back. We've located the goo traps and we now need to work on a vessel to safely transport it out " +
        "of the ruins.\n\n" +
        "19th of Last Seed, 4E 199\n\n" +
        "I don't even know what just happened. I've just managed to get out of the arm restraints. My " +
        "body's still wrapped in restraints and I can feel unwelcome intruders inside of me and see dried " +
        "blood on the catsuit locked onto me, Amelia's blood.\n\n" +
        "20th of Last Seed, 4E 199\n\n" +
        "Yesterday is still fresh and raw in my mind. I've been in a daze while escaping the rest of the " +
        "restraints but I'm finally free. They destroy themselves when removed. Good. I never want to see " +
        "them again.\n\n" +
        "27th of Last Seed, 4E 199\n\n" +
        "Today I went back in to fetch Amelia's lifeless body. The beautiful person I once knew is gone " +
        "from my life forever, all because of the goo. The containment vessel broke as it fell from her " +
        "shocked hands, splashing the dark substance all over both of our bodies, leaving us both " +
        "restrained and helpless as the Draugr moved towards us. We'd be too slow to escape with our legs " +
        "bound. Amelia looked at me pleading and gesturing as she could for me to go. She died so that I " +
        "could live.\n\n" +
        "28th of Last Seed, 4E 199\n\n" +
        "I've decided to continue with the research. I want to focus on making sure this doesn't happen to " +
        "anyone again. I feel like the goo is the key. I'm going to work on merging it into metal as a " +
        "first step to see the results. It feels right to try and merge it into a chastity belt first, it " +
        "will offer the most protection against the goo's violation.\n\n" +
        "18th of Hearthfire, 4E 199\n\n" +
        "I've done it! I've figured out how to work the goo into a goo-steel alloy. Heating both together " +
        "and pouring the hot goo onto the hot metal caused the metal to have an almost rubbery texture to " +
        "it while still being as hard as steel. The goo-steel also forms a skin-tight layer that I think " +
        "should block any additional goo from entering.\n\n" +
        "19th of Hearthfire, 4E 199\n\n" +
        "I'm off to gather more resources before I can test further. I should be back in a few days.";
}
