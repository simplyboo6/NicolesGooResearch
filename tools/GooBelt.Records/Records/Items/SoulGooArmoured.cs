using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal enum ArmourClass
{
    Heavy,
    Light,
}

internal enum ArmourColour
{
    Black,
    Red,
    White,
}

internal enum ArmourPiece
{
    Catsuit,
    Gloves,
    Boots,
    Hood,
}

// The coloured arm restraints of bondage mode; the invisible binding has no colour.
internal enum BondageKind
{
    Armbinder,
    Boxbinder,
    Butterfly,
}

/// <summary>
/// The six armoured Soul-Goo sets (docs/spec/devices/soul-goo.md "Armoured sets (0.3.103)"): Heavy and Light in Black, Red and White, each a catsuit, gloves,
/// ballet boots and hood. Every piece behaves like the Black Soul-Goo piece of its type; only the DD source, the armour
/// class and the armour stats differ.
/// </summary>
internal static class ArmouredSoulGoo
{
    private sealed record Source(uint Inventory, uint[] Armatures);

    // Indexed by ArmourColour. DD Expansion local IDs: the inventory record the world model is copied from and the
    // armatures the rendered record links.
    private static readonly Source[] Catsuits = [new(0xA1001B, [0xA1001D]), new(0xA10023, [0xA10025]), new(0xA10027, [0xA10029])];
    private static readonly Source[] Boots = [new(0xA20085, [0xA20084]), new(0xA200A4, [0xA20096]), new(0xA200AC, [0xA200A0])];
    private static readonly Source[] Gloves = [new(0x03D2C6, [0x03D2C2]), new(0x03D91A, [0x03D8A7]), new(0x03D91E, [0x03D8A9])];
    // DD has Argonian, Khajiit and Orc hood armatures for the black hood only; red and white use the default mesh there.
    private static readonly Source[] Hoods =
    [
        new(0x03D859, [0x03D854, 0x20025B, 0x200264, 0x20026C]),
        new(0x001843, [0x00183E]),
        new(0x05850A, [0x05850C]),
    ];

    // Vanilla Daedric (heavy) and Dragonscale (light) armour rating and weight, indexed by ArmourPiece.
    private static readonly float[] HeavyRating = [49f, 18f, 18f, 23f];
    private static readonly float[] HeavyWeight = [50f, 6f, 10f, 15f];
    private static readonly float[] LightRating = [41f, 12f, 12f, 17f];
    private static readonly float[] LightWeight = [10f, 3f, 3f, 4f];

    public static IEnumerable<(ArmourClass Class, ArmourColour Colour, ArmourPiece Piece)> All() =>
        from armourClass in Enum.GetValues<ArmourClass>()
        from colour in Enum.GetValues<ArmourColour>()
        from piece in Enum.GetValues<ArmourPiece>()
        select (armourClass, colour, piece);

    public static string EditorIdPrefix(ArmourClass armourClass, ArmourColour colour, ArmourPiece piece) =>
        $"GooBelt_SoulGoo{armourClass}{colour}{piece}";

    public static FormKey SourceInventory(ArmourColour colour, ArmourPiece piece) =>
        new(GameForms.DeviousExpansion, SourceFor(colour, piece).Inventory);

    public static FormKey[] Armatures(ArmourColour colour, ArmourPiece piece) =>
        [.. SourceFor(colour, piece).Armatures.Select(id => new FormKey(GameForms.DeviousExpansion, id))];

    public static DeviceKind Kind(ArmourPiece piece) => piece switch
    {
        ArmourPiece.Catsuit => DeviceCatalog.SoulGooCatsuitKind,
        ArmourPiece.Gloves => DeviceCatalog.SoulGooGlovesKind,
        ArmourPiece.Boots => DeviceCatalog.SoulGooBootsKind,
        ArmourPiece.Hood => DeviceCatalog.SoulGooHoodKind,
        _ => throw new ArgumentOutOfRangeException(nameof(piece)),
    };

    public static DeviceSpec Spec(ArmourClass armourClass, ArmourColour colour, ArmourPiece piece)
    {
        var heavy = armourClass == ArmourClass.Heavy;
        var stats = new ArmourStats(
            heavy ? ArmorType.HeavyArmor : ArmorType.LightArmor,
            heavy ? GameForms.ArmorHeavy : GameForms.ArmorLight,
            heavy ? GameForms.ArmorMaterialDaedric : GameForms.ArmorMaterialDragonscale,
            heavy ? HeavyRating[(int)piece] : LightRating[(int)piece],
            heavy ? HeavyWeight[(int)piece] : LightWeight[(int)piece]);
        var (pieceName, slotKeyword) = piece switch
        {
            ArmourPiece.Catsuit => ("Catsuit", GameForms.ArmorCuirass),
            ArmourPiece.Gloves => ("Gloves", GameForms.ArmorGauntlets),
            ArmourPiece.Boots => ("Ballet Boots", GameForms.ArmorBoots),
            ArmourPiece.Hood => ("Hood", GameForms.ArmorHelmet),
            _ => throw new ArgumentOutOfRangeException(nameof(piece)),
        };

        return new DeviceSpec(
            EditorIdPrefix(armourClass, colour, piece),
            $"{armourClass} {colour} Soul-Goo {pieceName}",
            // No description: a DESC may replace the enchantment text on the item card (reasoned, unverified).
            "",
            FormIds.ArmouredInventory(armourClass, colour, piece),
            FormIds.ArmouredRendered(armourClass, colour, piece),
            null,
            HasGooProtectionQuest: false,
            ObeysWardedLockout: true,
            EnchantSlotKeyword: slotKeyword,
            // Devious Interests unequips an item with ArmorCuirass at its naked time; the equip script hides it around equips.
            HideOnEquipKeyword: piece == ArmourPiece.Catsuit ? slotKeyword : null,
            Armour: stats);
    }

    private static Source SourceFor(ArmourColour colour, ArmourPiece piece)
    {
        // Heavy and Light look identical (user decision 0.3.107: the Tight Ebonite models for both); only the stats differ.
        var sources = piece switch
        {
            ArmourPiece.Catsuit => Catsuits,
            ArmourPiece.Gloves => Gloves,
            ArmourPiece.Boots => Boots,
            ArmourPiece.Hood => Hoods,
            _ => throw new ArgumentOutOfRangeException(nameof(piece)),
        };
        return sources[(int)colour];
    }
}

internal static partial class Items
{
    // The 24 armoured devices, then the four form lists of rendered pieces that the monitors read: each holds the
    // Black Soul-Goo piece of its type first, then the armoured ones in ArmouredSoulGoo.All order.
    public static void BuildArmouredSoulGoo(SkyrimMod mod, KeywordSet keywords, Key soulKey, SourceMods sources)
    {
        var lists = new Dictionary<ArmourPiece, FormList>
        {
            [ArmourPiece.Catsuit] = NewRenderedList(mod, FormIds.SoulGooCatsuitsRenderedList, "GooBelt_SoulGooCatsuitsRendered", FormIds.SoulGooCatsuitRendered),
            [ArmourPiece.Gloves] = NewRenderedList(mod, FormIds.SoulGooGlovesRenderedList, "GooBelt_SoulGooGlovesRendered", FormIds.SoulGooGlovesRendered),
            [ArmourPiece.Boots] = NewRenderedList(mod, FormIds.SoulGooBootsRenderedList, "GooBelt_SoulGooBootsRendered", FormIds.SoulGooBootsRendered),
            [ArmourPiece.Hood] = NewRenderedList(mod, FormIds.SoulGooHoodsRenderedList, "GooBelt_SoulGooHoodsRendered", FormIds.SoulGooHoodRendered),
        };
        var catsuitInventories = new List<FormKey>();
        var catsuitRendered = new List<FormKey>();
        foreach (var (armourClass, colour, piece) in ArmouredSoulGoo.All())
        {
            var spec = ArmouredSoulGoo.Spec(armourClass, colour, piece);
            var source = sources.ExpansionArmor(ArmouredSoulGoo.SourceInventory(colour, piece));
            var device = BuildDevice(mod, spec, ArmouredSoulGoo.Kind(piece), keywords, soulKey, source);
            foreach (var armature in ArmouredSoulGoo.Armatures(colour, piece))
            {
                var linked = piece == ArmourPiece.Hood ? SoulGooHoodArmature(armature) : armature;
                device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(linked));
            }

            lists[piece].Items!.Add(new FormLink<ISkyrimMajorRecordGetter>(spec.RenderedKey));
            if (piece == ArmourPiece.Catsuit)
            {
                catsuitInventories.Add(spec.InventoryKey);
                catsuitRendered.Add(spec.RenderedKey);
            }
        }

        // DEVIOUS INTERESTS COMPATIBILITY: the six armoured catsuit inventory records, then the six rendered ones. Both carry
        // ArmorCuirass, which DI's naked-time handler unequips on every equip (including DD's equip of the rendered record) and
        // which GooBelt_EquipScript therefore removes around equips; the Soul-Goo monitor restores it from this list on load
        // and after the last equip.
        NewRenderedList(mod, FormIds.SoulGooArmouredCatsuitsList, "GooBelt_SoulGooArmouredCatsuits", [.. catsuitInventories, .. catsuitRendered]);

        // Bondage mode picks the colour of its restraints from the worn catsuit: Black (and no catsuit) is the default, so
        // only the Red and White catsuits are listed.
        NewRenderedList(mod, FormIds.SoulGooRedCatsuitsRenderedList, "GooBelt_SoulGooRedCatsuitsRendered", CatsuitsOf(ArmourColour.Red));
        NewRenderedList(mod, FormIds.SoulGooWhiteCatsuitsRenderedList, "GooBelt_SoulGooWhiteCatsuitsRendered", CatsuitsOf(ArmourColour.White));
    }

    private static FormKey[] CatsuitsOf(ArmourColour colour) =>
    [
        FormIds.ArmouredRendered(ArmourClass.Heavy, colour, ArmourPiece.Catsuit),
        FormIds.ArmouredRendered(ArmourClass.Light, colour, ArmourPiece.Catsuit),
    ];

    private static FormList NewRenderedList(SkyrimMod mod, FormKey formKey, string editorId, params FormKey[] members)
    {
        var list = new FormList(formKey, SkyrimRelease.SkyrimSE)
        {
            EditorID = editorId,
            Items = [.. members.Select(member => new FormLink<ISkyrimMajorRecordGetter>(member))],
        };
        mod.FormLists.Add(list);
        return list;
    }
}
