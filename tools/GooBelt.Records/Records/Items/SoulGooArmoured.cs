using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Noggog;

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

// The colored arm restraints of bondage mode; the invisible binding has no color.
internal enum BondageKind
{
    Armbinder,
    Boxbinder,
    Butterfly,
}

/// <summary>
/// The six armored Soul-Goo sets (docs/spec/devices/soul-goo.md "Armored sets"): Heavy and Light in Black, Red and White, each a catsuit, gloves,
/// ballet boots and hood. Every piece behaves like the Black Soul-Goo piece of its type; only the DD source, the armor
/// class and the armor stats differ.
/// </summary>
internal static class ArmouredSoulGoo
{
    private sealed record Source(FormKey Inventory, FormKey[] Armatures);

    // Indexed by ArmourColour: the DD Expansion inventory record the world model is copied from and the armatures the
    // rendered record links.
    private static readonly Source[] Catsuits =
    [
        new(GameForms.SoulGooCatsuitInventorySource, [GameForms.SoulGooCatsuitArmature]),
        new(GameForms.SoulCatsuitRedInventorySource, [GameForms.SoulCatsuitRedArmature]),
        new(GameForms.SoulCatsuitWhiteInventorySource, [GameForms.SoulCatsuitWhiteArmature]),
    ];
    private static readonly Source[] Boots =
    [
        new(GameForms.ArmouredBlackBootsInventorySource, [GameForms.ArmouredBlackBootsArmature]),
        new(GameForms.SoulBootsRedInventorySource, [GameForms.SoulBootsRedArmature]),
        new(GameForms.SoulBootsWhiteInventorySource, [GameForms.SoulBootsWhiteArmature]),
    ];
    private static readonly Source[] Gloves =
    [
        new(GameForms.SoulGooGlovesInventorySource, [GameForms.SoulGooGlovesArmature]),
        new(GameForms.SoulGlovesRedInventorySource, [GameForms.SoulGlovesRedArmature]),
        new(GameForms.SoulGlovesWhiteInventorySource, [GameForms.SoulGlovesWhiteArmature]),
    ];
    // DD has Argonian, Khajiit and Orc hood armatures for the black hood only; red and white use the default mesh there. The Black
    // Soul-Goo set's hood and the spare suit's take this column too (Items.BuildSoulGooSet).
    private static readonly Source[] Hoods =
    [
        new(
            GameForms.SoulGooHoodInventorySource,
            [GameForms.SoulGooHoodArmature, GameForms.SoulGooHoodArgonianArmature, GameForms.SoulGooHoodKhajiitArmature, GameForms.SoulGooHoodOrcArmature]),
        new(GameForms.SoulHoodRedInventorySource, [GameForms.SoulHoodRedArmature]),
        new(GameForms.SoulHoodWhiteInventorySource, [GameForms.SoulHoodWhiteArmature]),
    ];

    // Armor rating (vanilla Daedric heavy, Dragonscale light) and weight, indexed by ArmourPiece. The light weights are
    // Dragonscale's; the heavy weights are our own (lighter than Daedric's 50/6/10/15).
    private static readonly float[] HeavyRating = [49f, 18f, 18f, 23f];
    private static readonly float[] HeavyWeight = [40f, 6f, 6f, 6f];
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
        SourceFor(colour, piece).Inventory;

    public static FormKey[] Armatures(ArmourColour colour, ArmourPiece piece) =>
        [.. SourceFor(colour, piece).Armatures];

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
            Kind(piece),
            null,
            HasGooProtectionQuest: false,
            EnchantSlotKeyword: slotKeyword,
            // Devious Interests unequips an item with ArmorCuirass at its naked time; the equip script hides it around equips.
            HideOnEquipKeyword: piece == ArmourPiece.Catsuit ? slotKeyword : null,
            Armour: stats);
    }

    private static Source SourceFor(ArmourColour colour, ArmourPiece piece)
    {
        // Heavy and Light look identical (the Tight Ebonite models for both); only the stats differ.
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
    // The 24 armored devices, then the four form lists of rendered pieces that the monitors read: each holds the
    // Black Soul-Goo piece of its type first, then the armored ones in ArmouredSoulGoo.All order, then the player's spare piece.
    public static void BuildArmouredSoulGoo(SkyrimMod mod, SourceMods sources)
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
            LinkArmatures(BuildDevice(mod, spec, source), spec, ArmouredSoulGoo.Armatures(colour, piece));

            lists[piece].Items!.Add(new FormLink<ISkyrimMajorRecordGetter>(spec.RenderedKey));
            if (piece == ArmourPiece.Catsuit)
            {
                catsuitInventories.Add(spec.InventoryKey);
                catsuitRendered.Add(spec.RenderedKey);
            }
        }

        // The player's spare suit (The Pure Goo Suit quest) behaves like the Black piece of its type, so its rendered records join the
        // same lists (as the prototype belt joined the Soul-Goo monitor's belt checks): last, after the armored pieces.
        lists[ArmourPiece.Catsuit].Items!.Add(new FormLink<ISkyrimMajorRecordGetter>(FormIds.SpareCatsuitRendered));
        lists[ArmourPiece.Gloves].Items!.Add(new FormLink<ISkyrimMajorRecordGetter>(FormIds.SpareGlovesRendered));
        lists[ArmourPiece.Boots].Items!.Add(new FormLink<ISkyrimMajorRecordGetter>(FormIds.SpareBootsRendered));
        lists[ArmourPiece.Hood].Items!.Add(new FormLink<ISkyrimMajorRecordGetter>(FormIds.SpareHoodRendered));

        // DEVIOUS INTERESTS COMPATIBILITY: the six armored catsuit inventory records, then the six rendered ones. Both carry
        // ArmorCuirass, which DI's naked-time handler unequips on every equip (including DD's equip of the rendered record) and
        // which GooBelt_EquipScript therefore removes around equips; the Soul-Goo monitor restores it from this list on load
        // and after the last equip.
        NewRenderedList(mod, FormIds.SoulGooArmouredCatsuitsList, "GooBelt_SoulGooArmouredCatsuits", [.. catsuitInventories, .. catsuitRendered]);

        // Bondage mode picks the color of its restraints from the first worn Soul-Goo piece in priority order: catsuit,
        // then boots, gloves and hood. Black (and no colored piece) is the default, so only Red and White are listed.
        NewRenderedList(mod, FormIds.SoulGooRedCatsuitsRenderedList, "GooBelt_SoulGooRedCatsuitsRendered", PiecesOf(ArmourColour.Red, ArmourPiece.Catsuit));
        NewRenderedList(mod, FormIds.SoulGooWhiteCatsuitsRenderedList, "GooBelt_SoulGooWhiteCatsuitsRendered", PiecesOf(ArmourColour.White, ArmourPiece.Catsuit));
        NewRenderedList(mod, FormIds.SoulGooRedBootsRenderedList, "GooBelt_SoulGooRedBootsRendered", PiecesOf(ArmourColour.Red, ArmourPiece.Boots));
        NewRenderedList(mod, FormIds.SoulGooWhiteBootsRenderedList, "GooBelt_SoulGooWhiteBootsRendered", PiecesOf(ArmourColour.White, ArmourPiece.Boots));
        NewRenderedList(mod, FormIds.SoulGooRedGlovesRenderedList, "GooBelt_SoulGooRedGlovesRendered", PiecesOf(ArmourColour.Red, ArmourPiece.Gloves));
        NewRenderedList(mod, FormIds.SoulGooWhiteGlovesRenderedList, "GooBelt_SoulGooWhiteGlovesRendered", PiecesOf(ArmourColour.White, ArmourPiece.Gloves));
        NewRenderedList(mod, FormIds.SoulGooRedHoodsRenderedList, "GooBelt_SoulGooRedHoodsRendered", PiecesOf(ArmourColour.Red, ArmourPiece.Hood));
        NewRenderedList(mod, FormIds.SoulGooWhiteHoodsRenderedList, "GooBelt_SoulGooWhiteHoodsRendered", PiecesOf(ArmourColour.White, ArmourPiece.Hood));
    }

    // Ingredient counts indexed by ArmourPiece: Concentrated Goo, Ebony Ingots by class, and the Red (Red Mountain Flower)
    // or White (Tundra Cotton) extra. Black adds nothing. Every recipe also takes one filled Black Soul Gem.
    private static readonly short[] RecipeGoo = [3, 1, 1, 1];
    private static readonly short[] RecipeHeavyIngots = [5, 2, 3, 2];
    private static readonly short[] RecipeLightIngots = [2, 1, 1, 1];
    private static readonly short[] RecipeColourExtra = [2, 1, 1, 1];

    // The 24 forge recipes, taught together by The Pure Goo Suit quest (GooBelt_SoulGooArmorRecipesUnlocked).
    public static void BuildArmouredSoulGooRecipes(SkyrimMod mod)
    {
        foreach (var (armourClass, colour, piece) in ArmouredSoulGoo.All())
        {
            var inventoryEditorId = ArmouredSoulGoo.EditorIdPrefix(armourClass, colour, piece);
            var ingredients = new List<(FormKey Item, short Count)>
            {
                (GameForms.BlackSoulGemFilled, 1),
                (GameForms.ConcentratedGoo, RecipeGoo[(int)piece]),
                (GameForms.IngotEbony, armourClass == ArmourClass.Heavy ? RecipeHeavyIngots[(int)piece] : RecipeLightIngots[(int)piece]),
            };
            if (colour != ArmourColour.Black)
            {
                var extra = colour == ArmourColour.Red ? GameForms.MountainFlower01Red : GameForms.TundraCotton;
                ingredients.Add((extra, RecipeColourExtra[(int)piece]));
            }

            NewForgeRecipe(
                mod,
                FormIds.ArmouredRecipe(armourClass, colour, piece),
                "GooBelt_Recipe_" + inventoryEditorId["GooBelt_".Length..],
                FormIds.ArmouredInventory(armourClass, colour, piece),
                FormIds.SoulGooArmorRecipesUnlocked,
                [.. ingredients]);
        }
    }

    private static FormKey[] PiecesOf(ArmourColour colour, ArmourPiece piece) =>
    [
        FormIds.ArmouredRendered(ArmourClass.Heavy, colour, piece),
        FormIds.ArmouredRendered(ArmourClass.Light, colour, piece),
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
