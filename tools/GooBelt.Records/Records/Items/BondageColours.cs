using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

/// <summary>
/// The Red and White arm restraints of bondage mode (docs/spec/devices/bondage-mode.md "Colors (0.3.104)"): bondage mode locks the color of the
/// worn Soul-Goo catsuit. Each is the Black restraint of its kind with another DD source and armature; behavior,
/// keywords, scripts, properties and enchantment are the Black one's. The panel gag has no Red or White version
/// (DD's red and white panel gag rendered records have no armature), and the invisible binding has no color.
/// </summary>
internal static class BondageColours
{
    // DD Expansion local IDs per color (Red, White): the inventory record the world model is copied from and the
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

    private static DeviceSpec BlackSpec(BondageKind kind) => kind switch
    {
        BondageKind.Armbinder => DeviceCatalog.SoulGooArmbinder,
        BondageKind.Boxbinder => DeviceCatalog.SoulGooBoxbinder,
        BondageKind.Butterfly => DeviceCatalog.SoulGooButterfly,
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    // The inventory and rendered record of a restraint in any color: Black is the original record, Red and White are generated.
    public static FormKey InventoryKey(ArmourColour colour, BondageKind kind) =>
        colour == ArmourColour.Black ? BlackSpec(kind).InventoryKey : FormIds.BondageColourInventory(colour, kind);

    public static FormKey RenderedKey(ArmourColour colour, BondageKind kind) =>
        colour == ArmourColour.Black ? BlackSpec(kind).RenderedKey : FormIds.BondageColourRendered(colour, kind);

    public static DeviceSpec Spec(ArmourColour colour, BondageKind kind)
    {
        var black = BlackSpec(kind);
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
    // The six colored restraints, then the list of every arm restraint (all colors and the binding) that the bondage
    // monitor uses to recognize its devices.
    public static void BuildBondageColours(SkyrimMod mod, SourceMods sources)
    {
        var devices = new List<FormKey>();
        foreach (var colour in new[] { ArmourColour.Black, ArmourColour.Red, ArmourColour.White })
        {
            foreach (var kind in Enum.GetValues<BondageKind>())
            {
                if (colour != ArmourColour.Black)
                {
                    var source = sources.ExpansionArmor(BondageColours.SourceInventory(colour, kind));
                    var device = BuildDevice(mod, BondageColours.Spec(colour, kind), source);
                    device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(BondageColours.Armature(colour, kind)));
                }

                devices.Add(BondageColours.InventoryKey(colour, kind));
                devices.Add(BondageColours.RenderedKey(colour, kind));
            }
        }

        devices.Add(FormIds.SoulGooBindingInventory);
        devices.Add(FormIds.SoulGooBindingRendered);
        NewRenderedList(mod, FormIds.BondageRestraintsList, "GooBelt_BondageRestraints", [.. devices]);
    }
}
