using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

/// <summary>
/// The Red and White arm restraints of bondage mode (docs/spec/devices/bondage-mode.md "Colours (0.3.104)"): bondage mode locks the colour of the
/// worn Soul-Goo catsuit. Each is the Black restraint of its kind with another DD source and armature; behaviour,
/// keywords, scripts, properties and enchantment are the Black one's. The panel gag has no Red or White version
/// (DD's red and white panel gag rendered records have no armature), and the invisible binding has no colour.
/// </summary>
internal static class BondageColours
{
    // DD Expansion local IDs per colour (Red, White): the inventory record the world model is copied from and the
    // armature the rendered record links.
    private static readonly (FormKey Inventory, FormKey Armature)[] Armbinders =
    [
        (GameForms.SoulArmbinderRedInventorySource, GameForms.SoulArmbinderRedArmature),
        (GameForms.SoulArmbinderWhiteInventorySource, GameForms.SoulArmbinderWhiteArmature),
    ];
    private static readonly (FormKey Inventory, FormKey Armature)[] Boxbinders =
    [
        (GameForms.SoulBoxbinderRedInventorySource, GameForms.SoulBoxbinderRedArmature),
        (GameForms.SoulBoxbinderWhiteInventorySource, GameForms.SoulBoxbinderWhiteArmature),
    ];
    private static readonly (FormKey Inventory, FormKey Armature)[] Butterflies =
    [
        (GameForms.SoulButterflyRedInventorySource, GameForms.SoulButterflyRedArmature),
        (GameForms.SoulButterflyWhiteInventorySource, GameForms.SoulButterflyWhiteArmature),
    ];

    public static IEnumerable<(ArmourColour Colour, BondageKind Kind)> All() =>
        from colour in new[] { ArmourColour.Red, ArmourColour.White }
        from kind in Enum.GetValues<BondageKind>()
        select (colour, kind);

    public static FormKey SourceInventory(ArmourColour colour, BondageKind kind) => SourceFor(colour, kind).Inventory;

    public static FormKey Armature(ArmourColour colour, BondageKind kind) => SourceFor(colour, kind).Armature;

    public static DeviceKind Kind(BondageKind kind) => kind switch
    {
        BondageKind.Armbinder => DeviceCatalog.SoulGooArmbinderKind,
        BondageKind.Boxbinder => DeviceCatalog.SoulGooBoxbinderKind,
        BondageKind.Butterfly => DeviceCatalog.SoulGooButterflyKind,
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    public static DeviceSpec Spec(ArmourColour colour, BondageKind kind)
    {
        var black = kind switch
        {
            BondageKind.Armbinder => DeviceCatalog.SoulGooArmbinder,
            BondageKind.Boxbinder => DeviceCatalog.SoulGooBoxbinder,
            BondageKind.Butterfly => DeviceCatalog.SoulGooButterfly,
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
        var colourName = colour.ToString();
        return black with
        {
            EditorIdPrefix = black.EditorIdPrefix.Replace("SoulGoo", $"SoulGoo{colourName}", StringComparison.Ordinal),
            Name = black.Name.Replace("Black", colourName, StringComparison.Ordinal),
            Description = black.Description.Replace("black", colourName.ToLowerInvariant(), StringComparison.Ordinal),
            InventoryKey = FormIds.BondageColourInventory(colour, kind),
            RenderedKey = FormIds.BondageColourRendered(colour, kind),
        };
    }

    private static (FormKey Inventory, FormKey Armature) SourceFor(ArmourColour colour, BondageKind kind)
    {
        var table = kind switch
        {
            BondageKind.Armbinder => Armbinders,
            BondageKind.Boxbinder => Boxbinders,
            BondageKind.Butterfly => Butterflies,
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
        return table[(int)colour - 1];
    }
}

internal static partial class Items
{
    // The six coloured restraints, then the list of every arm restraint (all colours and the binding) that the bondage
    // monitor uses to recognise its devices.
    public static void BuildBondageColours(SkyrimMod mod, KeywordSet keywords, Key soulKey, SourceMods sources)
    {
        var devices = new List<FormKey>();
        foreach (var colour in new[] { ArmourColour.Black, ArmourColour.Red, ArmourColour.White })
        {
            foreach (var kind in Enum.GetValues<BondageKind>())
            {
                if (colour == ArmourColour.Black)
                {
                    devices.Add(BlackRestraintInventory(kind));
                    devices.Add(BlackRestraintRendered(kind));
                    continue;
                }

                var spec = BondageColours.Spec(colour, kind);
                var source = sources.ExpansionArmor(BondageColours.SourceInventory(colour, kind));
                var device = BuildDevice(mod, spec, BondageColours.Kind(kind), keywords, soulKey, source);
                device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(BondageColours.Armature(colour, kind)));
                devices.Add(spec.InventoryKey);
                devices.Add(spec.RenderedKey);
            }
        }

        devices.Add(FormIds.SoulGooBindingInventory);
        devices.Add(FormIds.SoulGooBindingRendered);
        var list = new FormList(FormIds.BondageRestraintsList, SkyrimRelease.SkyrimSE)
        {
            EditorID = "GooBelt_BondageRestraints",
            Items = [.. devices.Select(device => new FormLink<ISkyrimMajorRecordGetter>(device))],
        };
        mod.FormLists.Add(list);
    }

    private static FormKey BlackRestraintInventory(BondageKind kind) => kind switch
    {
        BondageKind.Armbinder => FormIds.SoulGooArmbinderInventory,
        BondageKind.Boxbinder => FormIds.SoulGooBoxbinderInventory,
        _ => FormIds.SoulGooButterflyInventory,
    };

    private static FormKey BlackRestraintRendered(BondageKind kind) => kind switch
    {
        BondageKind.Armbinder => FormIds.SoulGooArmbinderRendered,
        BondageKind.Boxbinder => FormIds.SoulGooBoxbinderRendered,
        _ => FormIds.SoulGooButterflyRendered,
    };
}
