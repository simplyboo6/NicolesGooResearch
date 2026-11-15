using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static partial class Items
{
    public static void BuildSoulGooSet(SkyrimMod mod, KeywordSet keywords, Key soulKey, SourceMods sources)
    {
        // The rendered ARMOs link DD Expansion's own ARMAs directly (it is a master).
        var pieces = new (DeviceSpec Spec, DeviceKind Kind, IArmorGetter Source, FormKey[] Armatures)[]
        {
            (DeviceCatalog.SoulGooBelt, DeviceCatalog.Belt, sources.SoulGooBeltInventory, [GameForms.SoulGooBeltArmature]),
            // The Pure Goo Belt quest's prototype belt: the same source and armature as the Black Soul-Goo belt.
            (DeviceCatalog.PureGooBelt, DeviceCatalog.Belt, sources.SoulGooBeltInventory, [GameForms.SoulGooBeltArmature]),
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
}
