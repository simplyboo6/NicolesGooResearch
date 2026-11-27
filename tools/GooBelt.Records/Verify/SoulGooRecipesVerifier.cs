using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The 24 armored Soul-Goo forge recipes (docs/spec/quests/the-pure-goo-suit.md "Recipes"). Expectations are written out here
// independently of the builder: one recipe per piece, gated by GooBelt_SoulGooArmorRecipesUnlocked.
internal static class SoulGooRecipesVerifier
{
    private static readonly string[] Classes = ["Heavy", "Light"];
    private static readonly string[] Colours = ["Black", "Red", "White"];
    private static readonly string[] Pieces = ["Catsuit", "Gloves", "Boots", "Hood"];

    // Per piece (catsuit, gloves, ballet boots, hood).
    private static readonly short[] Goo = [3, 1, 1, 1];
    private static readonly short[] HeavyIngots = [5, 2, 3, 2];
    private static readonly short[] LightIngots = [2, 1, 1, 1];
    private static readonly short[] ColourExtra = [2, 1, 1, 1];

    public static void Verify(VerificationContext context)
    {
        var mod = context.Mod;
        var unlocked = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_SoulGooArmorRecipesUnlocked");
        context.Check("armored Soul-Goo recipes global exists at 00092F", unlocked?.FormKey == FormIds.SoulGooArmorRecipesUnlocked);
        context.Check("armored Soul-Goo recipes global is an int that defaults to 0", unlocked is IGlobalIntGetter { Data: 0 });

        var probe = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_TemperProbe");
        context.Check("debug temper probe global exists at 000AEF as a float defaulting to 0", probe is IGlobalFloatGetter { Data: 0f } && probe.FormKey == FormIds.TemperProbe);

        var armoured = mod.Armors
            .Where(armor => armor.EditorID?.EndsWith("_Inventory", StringComparison.Ordinal) == true
                && armor.EditorID.StartsWith("GooBelt_SoulGoo", StringComparison.Ordinal)
                && Classes.Any(className => armor.EditorID.StartsWith($"GooBelt_SoulGoo{className}", StringComparison.Ordinal)))
            .Select(armor => armor.FormKey)
            .ToHashSet();
        context.Check("24 armored Soul-Goo inventory records exist", armoured.Count == 24);
        // The 24 forge recipes and the 24 tempering recipes (VerifyTemperRecipes) both name the inventory record.
        context.Check("exactly 48 recipes create an armored Soul-Goo inventory record, 24 forge and 24 tempering, one of each per piece",
            mod.ConstructibleObjects.Count(recipe => armoured.Contains(recipe.CreatedObject.FormKey)) == 48
            && mod.ConstructibleObjects
                .Where(recipe => armoured.Contains(recipe.CreatedObject.FormKey))
                .Select(recipe => recipe.CreatedObject.FormKey)
                .Distinct()
                .Count() == 24);
        // Only the Black, Red and White belt recipes, the 24 armored ones and their 24 tempering recipes mention Soul-Goo.
        context.Check("no Soul-Goo recipes except the three Soul-Goo belts', the 24 armored pieces' and their 24 tempering recipes",
            mod.ConstructibleObjects.Count(recipe => recipe.EditorID?.Contains("SoulGoo", StringComparison.Ordinal) == true) == 51
            && mod.ConstructibleObjects.Any(recipe => recipe.EditorID == "GooBelt_Recipe_SoulGooBelt"));

        VerifyBeltRecipe(context, unlocked, "Red", FormIds.SoulGooBeltRedRecipe, 0x0009EB, FormIds.SoulGooBeltRedInventory, GameForms.MountainFlower01Red);
        VerifyBeltRecipe(context, unlocked, "White", FormIds.SoulGooBeltWhiteRecipe, 0x0009EC, FormIds.SoulGooBeltWhiteInventory, GameForms.TundraCotton);

        var index = 0u;
        for (var classIndex = 0; classIndex < Classes.Length; classIndex++)
        {
            for (var colourIndex = 0; colourIndex < Colours.Length; colourIndex++)
            {
                for (var pieceIndex = 0; pieceIndex < Pieces.Length; pieceIndex++, index++)
                {
                    VerifyRecipe(context, unlocked, classIndex, colourIndex, pieceIndex, new FormKey(GameForms.GooBelt, 0x000930 + index));
                }
            }
        }

        VerifyTemperRecipes(context);
        VerifyIngredientSources(context);
    }

    // The 24 tempering recipes (docs/spec/devices/soul-goo.md "Tempering"): at the armor workbench, improving the armored inventory
    // record, one Ebony Ingot each, never gated, with vanilla's two conditions (not enchanted, or Arcane Blacksmith).
    private static void VerifyTemperRecipes(VerificationContext context)
    {
        var index = 0u;
        for (var classIndex = 0; classIndex < Classes.Length; classIndex++)
        {
            for (var colourIndex = 0; colourIndex < Colours.Length; colourIndex++)
            {
                for (var pieceIndex = 0; pieceIndex < Pieces.Length; pieceIndex++, index++)
                {
                    var name = $"SoulGoo{Classes[classIndex]}{Colours[colourIndex]}{Pieces[pieceIndex]}";
                    var label = $"GooBelt_Temper_{name}";
                    var recipe = context.Mod.ConstructibleObjects.SingleOrDefault(candidate => candidate.EditorID == label);
                    context.Check($"{label} exists at {0x0009EDu + index:X6}", recipe?.FormKey == new FormKey(GameForms.GooBelt, 0x0009ED + index));
                    if (recipe is null)
                    {
                        continue;
                    }

                    var improved = context.Mod.Armors.SingleOrDefault(armor => armor.EditorID == $"GooBelt_{name}_Inventory");
                    RecipeChecks.VerifyRecipe(
                        context,
                        recipe,
                        improved?.FormKey,
                        [(GameForms.IngotEbony, 1)],
                        gated: false,
                        workbench: GameForms.CraftingSmithingArmorTable);
                    VerifyTemperConditions(context, recipe);
                }
            }
        }
    }

    // Exactly vanilla's: EPTemperingItemIsEnchanted != 1 (OR with the next), then HasPerk(ArcaneBlacksmith) == 1, both on the subject.
    private static void VerifyTemperConditions(VerificationContext context, ConstructibleObject recipe)
    {
        var label = recipe.EditorID;
        var conditions = recipe.Conditions;
        context.Check($"{label} has exactly two conditions", conditions.Count == 2);
        if (conditions.Count != 2)
        {
            return;
        }

        context.Check($"{label} condition 1 is EPTemperingItemIsEnchanted != 1, OR-ed, on the subject",
            conditions[0] is ConditionFloat { CompareOperator: CompareOperator.NotEqualTo, ComparisonValue: 1 } first
            && first.Flags.HasFlag(Condition.Flag.OR)
            && first.Data is EPTemperingItemIsEnchantedConditionData { RunOnType: Condition.RunOnType.Subject });
        context.Check($"{label} condition 2 is HasPerk(ArcaneBlacksmith) == 1, AND-ed, on the subject",
            conditions[1] is ConditionFloat { CompareOperator: CompareOperator.EqualTo, ComparisonValue: 1 } second
            && !second.Flags.HasFlag(Condition.Flag.OR)
            && second.Data is HasPerkConditionData { RunOnType: Condition.RunOnType.Subject } perk
            && perk.Perk.Link.FormKey == GameForms.ArcaneBlacksmithPerk);
    }

    // The Red and White Soul-Goo belt recipes: one filled Black Soul Gem, one Concentrated Black Goo and one Red Mountain Flower or
    // Tundra Cotton, at the forge, gated by the armored recipes' global (not the Black belt's).
    private static void VerifyBeltRecipe(VerificationContext context, IGlobalGetter? unlocked, string colour, FormKey recipeId, uint expectedId, FormKey inventoryId, FormKey extra)
    {
        var label = $"GooBelt_Recipe_SoulGooBelt{colour}";
        var recipe = context.Mod.ConstructibleObjects.SingleOrDefault(candidate => candidate.EditorID == label);
        context.Check($"{label} exists at {expectedId:X6}", recipe?.FormKey == recipeId && recipeId.ID == expectedId);
        if (recipe is null)
        {
            return;
        }

        RecipeChecks.VerifyRecipe(
            context,
            recipe,
            inventoryId,
            [(GameForms.BlackSoulGemFilled, 1), (GameForms.ConcentratedGoo, 1), (extra, 1)],
            gated: true,
            unlocked?.FormKey);
    }

    private static void VerifyRecipe(VerificationContext context, IGlobalGetter? unlocked, int classIndex, int colourIndex, int pieceIndex, FormKey recipeId)
    {
        var mod = context.Mod;
        var name = $"SoulGoo{Classes[classIndex]}{Colours[colourIndex]}{Pieces[pieceIndex]}";
        var label = $"GooBelt_Recipe_{name}";
        var recipe = mod.ConstructibleObjects.SingleOrDefault(candidate => candidate.EditorID == label);
        context.Check($"{label} exists at {recipeId.ID:X6}", recipe?.FormKey == recipeId);
        if (recipe is null)
        {
            return;
        }

        var created = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"GooBelt_{name}_Inventory");

        var expected = new List<(FormKey Item, short Count)>
        {
            (GameForms.BlackSoulGemFilled, 1),
            (GameForms.ConcentratedGoo, Goo[pieceIndex]),
            (GameForms.IngotEbony, classIndex == 0 ? HeavyIngots[pieceIndex] : LightIngots[pieceIndex]),
        };
        if (colourIndex == 1)
        {
            expected.Add((GameForms.MountainFlower01Red, ColourExtra[pieceIndex]));
        }
        else if (colourIndex == 2)
        {
            expected.Add((GameForms.TundraCotton, ColourExtra[pieceIndex]));
        }

        RecipeChecks.VerifyRecipe(context, recipe, created?.FormKey, [.. expected], gated: true, unlocked?.FormKey);
    }

    // The three ingredient FormKeys that are new to GameForms must be the Skyrim.esm records their names claim.
    private static void VerifyIngredientSources(VerificationContext context)
    {
        var skyrimPath = Path.GetFullPath(GameForms.SkyrimSource);
        if (!File.Exists(skyrimPath))
        {
            context.Check($"Skyrim.esm exists for the recipe ingredient checks: {skyrimPath}", false);
            return;
        }

        var skyrim = SkyrimMod.CreateFromBinary(skyrimPath, SkyrimRelease.SkyrimSE);
        context.Check("Skyrim.esm 05AD9D is IngotEbony",
            skyrim.MiscItems.Any(item => item.FormKey == GameForms.IngotEbony && item.EditorID == "IngotEbony"));
        context.Check("Skyrim.esm 0ADB78 is CraftingSmithingArmorTable",
            skyrim.Keywords.Any(item => item.FormKey == GameForms.CraftingSmithingArmorTable && item.EditorID == "CraftingSmithingArmorTable"));
        context.Check("Skyrim.esm 05218E is ArcaneBlacksmith",
            skyrim.Perks.Any(item => item.FormKey == GameForms.ArcaneBlacksmithPerk && item.EditorID == "ArcaneBlacksmith"));
        context.Check("Skyrim.esm 077E1D is MountainFlower01Red",
            skyrim.Ingredients.Any(item => item.FormKey == GameForms.MountainFlower01Red && item.EditorID == "MountainFlower01Red"));
        context.Check("Skyrim.esm 03F7F8 is TundraCotton",
            skyrim.Ingredients.Any(item => item.FormKey == GameForms.TundraCotton && item.EditorID == "TundraCotton"));
    }
}
