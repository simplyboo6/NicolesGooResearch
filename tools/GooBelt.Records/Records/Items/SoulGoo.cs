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

    public static void BuildSoulGooSet(SkyrimMod mod, SourceMods sources)
    {
        // The rendered ARMOs link DD Expansion's own ARMAs directly (it is a master), except the hoods' own copies. The Black catsuit,
        // gloves and hood take their DD sources from the armored set's Black column (ArmouredSoulGoo); the set's ballet boots are a
        // different DD record from the armored Black boots, so they name their own.
        (DeviceSpec Spec, FormKey Source, FormKey[] Armatures) black(ArmourPiece piece, DeviceSpec spec) =>
            (spec, ArmouredSoulGoo.SourceInventory(ArmourColour.Black, piece), ArmouredSoulGoo.Armatures(ArmourColour.Black, piece));
        var pieces = new (DeviceSpec Spec, FormKey Source, FormKey[] Armatures)[]
        {
            (DeviceCatalog.SoulGooBelt, GameForms.SoulGooBeltInventorySource, [GameForms.SoulGooBeltArmature]),
            // The Red and White belts: the same Kind and behavior with DD's Red and White Ebonite belt looks.
            (DeviceCatalog.SoulGooBeltRed, GameForms.SoulGooBeltRedInventorySource, [GameForms.SoulGooBeltRedArmature]),
            (DeviceCatalog.SoulGooBeltWhite, GameForms.SoulGooBeltWhiteInventorySource, [GameForms.SoulGooBeltWhiteArmature]),
            // The Pure Goo Belt quest's prototype belt: the same source and armature as the Black Soul-Goo belt.
            (DeviceCatalog.PureGooBelt, GameForms.SoulGooBeltInventorySource, [GameForms.SoulGooBeltArmature]),
            black(ArmourPiece.Catsuit, DeviceCatalog.SoulGooCatsuit),
            black(ArmourPiece.Gloves, DeviceCatalog.SoulGooGloves),
            (DeviceCatalog.SoulGooBoots, GameForms.SoulGooBootsInventorySource, [GameForms.SoulGooBootsArmature]),
            black(ArmourPiece.Hood, DeviceCatalog.SoulGooHood),
            // The Pure Goo Suit quest's spare suit for the player: the Black pieces' sources and armatures.
            black(ArmourPiece.Catsuit, DeviceCatalog.SpareCatsuit),
            black(ArmourPiece.Gloves, DeviceCatalog.SpareGloves),
            (DeviceCatalog.SpareBoots, GameForms.SoulGooBootsInventorySource, [GameForms.SoulGooBootsArmature]),
            black(ArmourPiece.Hood, DeviceCatalog.SpareHood),
        };
        foreach (var (spec, source, armatures) in pieces)
        {
            LinkArmatures(BuildDevice(mod, spec, sources.ExpansionArmor(source)), spec, armatures);
        }
    }

    // The Soul-Goo panel gag (bondage mode). Built like the set's pieces; the rendered armor links DD Expansion's
    // own ARMA.
    public static void BuildSoulGooGag(SkyrimMod mod, SourceMods sources)
    {
        var device = BuildDevice(mod, DeviceCatalog.SoulGooGag, sources.ExpansionArmor(GameForms.SoulGooGagInventorySource));
        device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(GameForms.SoulGooGagArmature));
    }

    // The arm restraints of bondage mode. Like the gag they link DD Expansion's own ARMAs; the binding has none.
    public static void BuildSoulGooRestraints(SkyrimMod mod, SourceMods sources)
    {
        var restraints = new (DeviceSpec Spec, IArmorGetter? Source, FormKey? Armature)[]
        {
            (DeviceCatalog.SoulGooArmbinder, sources.ExpansionArmor(GameForms.SoulGooArmbinderInventorySource), GameForms.SoulGooArmbinderArmature),
            (DeviceCatalog.SoulGooBoxbinder, sources.ExpansionArmor(GameForms.SoulGooBoxbinderInventorySource), GameForms.SoulGooBoxbinderArmature),
            (DeviceCatalog.SoulGooButterfly, sources.ExpansionArmor(GameForms.SoulGooButterflyInventorySource), GameForms.SoulGooButterflyArmature),
            (DeviceCatalog.SoulGooBinding, null, null),
        };
        foreach (var (spec, source, armature) in restraints)
        {
            var device = BuildDevice(mod, spec, source);
            if (armature is { } link)
            {
                device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(link));
            }
        }
    }
}
