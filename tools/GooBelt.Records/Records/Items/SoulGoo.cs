using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static partial class Items
{
    // DD's hood ArmorAddons (0x1002) lack slot 41, which is what hides an NPC's FaceGen hair, so the hoods link these copies
    // with 0x2800 (slots 41 and 43) added and the Circlet slot (0x1000) removed, so circlets can be worn with the hood. One copy per distinct DD ArmorAddon, shared by the Black hood and the armored hoods that link it.
    private static readonly (FormKey Source, FormKey Copy, string EditorId)[] SoulGooHoodArmatures =
    [
        (GameForms.SoulGooHoodArmature, FormIds.SoulGooHoodDefaultArmature, "GooBelt_SoulGooHood_DefaultAA"),
        (GameForms.SoulGooHoodArgonianArmature, FormIds.SoulGooHoodArgonianArmature, "GooBelt_SoulGooHood_ArgonianAA"),
        (GameForms.SoulGooHoodKhajiitArmature, FormIds.SoulGooHoodKhajiitArmature, "GooBelt_SoulGooHood_KhajiitAA"),
        (GameForms.SoulGooHoodOrcArmature, FormIds.SoulGooHoodOrcArmature, "GooBelt_SoulGooHood_OrcAA"),
        // The red and white hoods' DD armatures (ArmouredSoulGoo.Hoods).
        (GameForms.SoulHoodRedArmature, FormIds.SoulGooHoodRedArmature, "GooBelt_SoulGooHood_RedAA"),
        (GameForms.SoulHoodWhiteArmature, FormIds.SoulGooHoodWhiteArmature, "GooBelt_SoulGooHood_WhiteAA"),
    ];

    // Must run before BuildSoulGooSet and BuildArmouredSoulGoo, which link the copies.
    public static void BuildSoulGooHoodArmatures(SkyrimMod mod, SourceMods sources)
    {
        foreach (var (source, copy, editorId) in SoulGooHoodArmatures)
        {
            CopyArmature(mod, sources.ExpansionArmature(source), copy, editorId, (BipedObjectFlag)0x2800, (BipedObjectFlag)0x1000);
        }
    }

    // The copy of a DD hood ArmorAddon, which every Soul-Goo hood links instead of DD's own.
    private static FormKey SoulGooHoodArmature(FormKey source) =>
        SoulGooHoodArmatures.Single(entry => entry.Source == source).Copy;

    public static void BuildSoulGooSet(SkyrimMod mod, KeywordSet keywords, Key soulKey, SourceMods sources)
    {
        // The rendered ARMOs link DD Expansion's own ARMAs directly (it is a master), except the hoods' own copies.
        var pieces = new (DeviceSpec Spec, DeviceKind Kind, IArmorGetter Source, FormKey[] Armatures)[]
        {
            (DeviceCatalog.SoulGooBelt, DeviceCatalog.Belt, sources.SoulGooBeltInventory, [GameForms.SoulGooBeltArmature]),
            // The Red and White belts: the same Kind and behavior with DD's Red and White Ebonite belt looks.
            (DeviceCatalog.SoulGooBeltRed, DeviceCatalog.Belt, sources.ExpansionArmor(GameForms.SoulGooBeltRedInventorySource), [GameForms.SoulGooBeltRedArmature]),
            (DeviceCatalog.SoulGooBeltWhite, DeviceCatalog.Belt, sources.ExpansionArmor(GameForms.SoulGooBeltWhiteInventorySource), [GameForms.SoulGooBeltWhiteArmature]),
            // The Pure Goo Belt quest's prototype belt: the same source and armature as the Black Soul-Goo belt.
            (DeviceCatalog.PureGooBelt, DeviceCatalog.Belt, sources.SoulGooBeltInventory, [GameForms.SoulGooBeltArmature]),
            (DeviceCatalog.SoulGooCatsuit, DeviceCatalog.SoulGooCatsuitKind, sources.SoulGooCatsuitInventory, [GameForms.SoulGooCatsuitArmature]),
            (DeviceCatalog.SoulGooGloves, DeviceCatalog.SoulGooGlovesKind, sources.SoulGooGlovesInventory, [GameForms.SoulGooGlovesArmature]),
            (DeviceCatalog.SoulGooBoots, DeviceCatalog.SoulGooBootsKind, sources.SoulGooBootsInventory, [GameForms.SoulGooBootsArmature]),
            // Default races, then Argonian, Khajiit and Orc.
            (DeviceCatalog.SoulGooHood, DeviceCatalog.SoulGooHoodKind, sources.SoulGooHoodInventory,
                [GameForms.SoulGooHoodArmature, GameForms.SoulGooHoodArgonianArmature, GameForms.SoulGooHoodKhajiitArmature, GameForms.SoulGooHoodOrcArmature]),
            // The Pure Goo Suit quest's spare suit for the player: the Black pieces' sources and armatures.
            (DeviceCatalog.SpareCatsuit, DeviceCatalog.SoulGooCatsuitKind, sources.SoulGooCatsuitInventory, [GameForms.SoulGooCatsuitArmature]),
            (DeviceCatalog.SpareGloves, DeviceCatalog.SoulGooGlovesKind, sources.SoulGooGlovesInventory, [GameForms.SoulGooGlovesArmature]),
            (DeviceCatalog.SpareBoots, DeviceCatalog.SoulGooBootsKind, sources.SoulGooBootsInventory, [GameForms.SoulGooBootsArmature]),
            (DeviceCatalog.SpareHood, DeviceCatalog.SoulGooHoodKind, sources.SoulGooHoodInventory,
                [GameForms.SoulGooHoodArmature, GameForms.SoulGooHoodArgonianArmature, GameForms.SoulGooHoodKhajiitArmature, GameForms.SoulGooHoodOrcArmature]),
        };
        foreach (var (spec, kind, source, armatures) in pieces)
        {
            var device = BuildDevice(mod, spec, kind, keywords, soulKey, source);
            foreach (var armature in armatures)
            {
                var linked = kind == DeviceCatalog.SoulGooHoodKind ? SoulGooHoodArmature(armature) : armature;
                device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(linked));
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
}
