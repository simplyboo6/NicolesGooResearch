using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

/// <summary>
/// The Red and White arm restraints of bondage mode (docs/spec/devices/bondage-mode.md "Colors"): bondage mode locks the color of the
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

/// <summary>
/// The large ball gags of bondage mode (docs/spec/devices/bondage-mode.md): one inventory and rendered pair per color, worn by the player and by
/// Nicole alike. The records are the three gag pairs 0x000AD6-0x000ADB (<see cref="NicolePiece.BlackGag"/> on), which began as Nicole's own; the
/// FormIDs are kept so her saves stay valid. Never sold, crafted or in a leveled list.
/// </summary>
internal static class BondageGags
{
    /// <summary>One gag: its color, its piece (which fixes the FormIDs), the DD inventory record the world model is copied from and the ArmorAddons the rendered record links.</summary>
    internal sealed record Gag(ArmourColour Colour, NicolePiece Piece, FormKey Source, FormKey[] Armatures);

    internal static readonly Gag[] All =
    [
        new(ArmourColour.Black, NicolePiece.BlackGag, GameForms.BondageGagBlackInventorySource, GameForms.BondageGagBlackArmatures),
        new(ArmourColour.Red, NicolePiece.RedGag, GameForms.BondageGagRedInventorySource, [GameForms.BondageGagRedArmature]),
        new(ArmourColour.White, NicolePiece.WhiteGag, GameForms.BondageGagWhiteInventorySource, [GameForms.BondageGagWhiteArmature]),
    ];

    internal static FormKey InventoryKey(Gag gag) => FormIds.NicoleInventory(gag.Piece);

    internal static FormKey RenderedKey(Gag gag) => FormIds.NicoleRendered(gag.Piece);

    // Mirrors the Soul-Goo arm restraints (DeviceCatalog.SoulGooArmbinder): worn only through bondage mode, destroyed on removal, no key
    // route, obeys the Warded lockout without starting one, and the shared bondage Special menu.
    internal static DeviceSpec Spec(Gag gag)
    {
        var colour = gag.Colour.ToString();
        return new DeviceSpec(
            EditorIdPrefix: $"GooBelt_SoulGoo{colour}Gag",
            Name: $"{colour} Soul-Goo Large Ball Gag",
            Description: $"A large ball gag on a harness, shaped from soul-charged {colour.ToLowerInvariant()} goo. The goo draws it out when a fight breaks out and seals it back once the danger has passed, or an hour after the wearer asks it to let go.",
            InventoryKey: InventoryKey(gag),
            RenderedKey: RenderedKey(gag),
            Kind: DeviceCatalog.BondageGagKind,
            TextureSetKey: null,
            HasGooProtectionQuest: false,
            DestroyOnRemove: true,
            KeyUnlockable: false,
            SpecialMenu: FormIds.BondageSpecialMsg,
            Enchantment: GameForms.GagEnchantment,
            RequiresBondageMode: true);
    }
}

internal static partial class Items
{
    // The three large ball gags and the list of them (inventory then rendered, Black, Red, White). The ArmorAddons are DD Expansion's own,
    // linked directly like the panel gag's. None carries NoHide: with it DD NG's hider drops the render on a bound NPC (naked-NPC setting).
    public static void BuildBondageGags(SkyrimMod mod, SourceMods sources)
    {
        var members = new List<FormKey>();
        foreach (var gag in BondageGags.All)
        {
            var device = BuildDevice(mod, BondageGags.Spec(gag), sources.ExpansionArmor(gag.Source));
            foreach (var armature in gag.Armatures)
            {
                device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(armature));
            }

            members.Add(BondageGags.InventoryKey(gag));
            members.Add(BondageGags.RenderedKey(gag));
        }

        NewRenderedList(mod, FormIds.BondageGagsList, "GooBelt_BondageGags", [.. members]);
    }
}
