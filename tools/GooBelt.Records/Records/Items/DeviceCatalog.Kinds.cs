using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static partial class DeviceCatalog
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

    // The Black Soul-Goo set (docs/spec/devices/soul-goo.md "Soul-Goo set"). The belt reuses Belt. The
    // other four share one render script, which only differs from the cuffs script in the UD device type it
    // reports. Slots are the DD source rendered records' own.
    public static readonly DeviceKind SoulGooCatsuitKind = new(
        "GooBelt_SoulGooRenderScript",
        GameForms.ZadDeviousSuit,
        // Body, Forearms and Calves (slots 32, 34, 38). The catsuit has no chastity function: it carries no belt, bra,
        // plug, piercing or harness keyword and does not hold slot 58 (the harness and corset slot). UD counts a worn
        // harness keyword as a belt for piercings (UD_CustomDevice_RenderScript.psc:1180-1184) and ActorBelted
        // (UDCustomDeviceMain.psc:2218-2238) looks in slot 58 for it; the catsuit holds neither, so UD does not count the wearer as belted.
        // Plugs, piercings, harnesses and corsets forced on the wearer are pushed off by the Soul-Goo monitor instead.
        (BipedObjectFlag)0x114,
        [
            GameForms.ZadDeviousSuit,
            GameForms.ZadDeviousArmCuffs,
            // No zad_NoHide: an armor carrying it is not hide-valid and is dropped on a bound NPC by the hider's naked-NPC setting
            // (Hider.cpp:344-354, CheckNPCArmor :255-263), which made Nicole's whole outfit vanish under heavy bondage. DD's default
            // filters (zadDevicesUnderneathScript.psc:62-77) make slot 32 hide only slots 49, 51, 56 and 58, which this mask lacks,
            // so the catsuit cannot hide itself.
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
        // Hair, Long Hair and Ears (slots 31, 41 and 43, matching the vanilla hood ARMAs' 0x2802); not slot 42, 44 (the panel gag's) or 45. Slot 41 is what hides an NPC's
        // FaceGen hair (the player's hides with 31 alone): UD's Abadon hood ARMA is 0x02004802 and the vanilla hood ARMAs
        // are 0x2802. Those take 31/41/43 and not Circlet (42), so circlets can be worn over them; ours follow, and
        // clipping between a circlet and the hood mesh is accepted. The collar keyword (without its slot) blocks other mods' collars while the
        // hood is worn. The ARMAs it links are our own copies of DD's with the same slots (Items.SoulGooHoodArmatures).
        (BipedObjectFlag)0x2802,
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

    // The large ball gag of bondage mode (harness variant, worn by the player and by Nicole): the keywords are DD Expansion's rendered record's own (gag,
    // dial-lock gag, large gag, lockable) plus our lock, quest and UD keywords. No panel keyword, so no plug. Slot 44 is the DD source's own.
    public static readonly DeviceKind BondageGagKind = new(
        "GooBelt_BondageGagRenderScript",
        GameForms.ZadDeviousGag,
        (BipedObjectFlag)0x4000,
        [
            GameForms.ZadDeviousGag,
            GameForms.ZadDialGagHard,
            GameForms.ZadDeviousGagLarge,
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
    // removes it, with no inventory item for UD to initialize from. It keeps zad_NoHide (as UD's invisible armbinder does): it has no model
    // to hide, so the hider's naked-NPC setting dropping it changes nothing.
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
}
