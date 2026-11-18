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

        var armoured = mod.Armors
            .Where(armor => armor.EditorID?.EndsWith("_Inventory", StringComparison.Ordinal) == true
                && armor.EditorID.StartsWith("GooBelt_SoulGoo", StringComparison.Ordinal)
                && Classes.Any(className => armor.EditorID.StartsWith($"GooBelt_SoulGoo{className}", StringComparison.Ordinal)))
            .Select(armor => armor.FormKey)
            .ToHashSet();
        context.Check("24 armored Soul-Goo inventory records exist", armoured.Count == 24);
        context.Check("exactly 24 recipes create an armored Soul-Goo inventory record, one per piece",
            mod.ConstructibleObjects.Count(recipe => armoured.Contains(recipe.CreatedObject.FormKey)) == 24
            && mod.ConstructibleObjects
                .Where(recipe => armoured.Contains(recipe.CreatedObject.FormKey))
                .Select(recipe => recipe.CreatedObject.FormKey)
                .Distinct()
                .Count() == 24);
        // Only the Black belt recipe and the 24 armored ones teach Soul-Goo pieces.
        context.Check("no Soul-Goo recipes except the Black Soul-Goo belt's and the 24 armored pieces'",
            mod.ConstructibleObjects.Count(recipe => recipe.EditorID?.Contains("SoulGoo", StringComparison.Ordinal) == true) == 25
            && mod.ConstructibleObjects.Any(recipe => recipe.EditorID == "GooBelt_Recipe_SoulGooBelt"));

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

        VerifyIngredientSources(context);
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
        context.Check($"{label} creates GooBelt_{name}_Inventory", created is not null && recipe.CreatedObject.FormKey == created.FormKey);
        context.Check($"{label} workbench is the forge", recipe.WorkbenchKeyword.FormKey == GameForms.CraftingSmithingForge);
        context.Check($"{label} creates one item", recipe.CreatedObjectCount == 1);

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

        var actual = recipe.Items?.Select(entry => (entry.Item.Item.FormKey, entry.Item.Count)).ToList() ?? [];
        context.Check($"{label} has exactly the expected ingredients ({expected.Count}, with counts)",
            actual.Count == expected.Count
            && expected.All(item => actual.Count(entry => entry.FormKey == item.Item && entry.Count == item.Count) == 1));
        context.Check($"{label} has exactly one condition, GooBelt_SoulGooArmorRecipesUnlocked == 1",
            recipe.Conditions.Count == 1
            && recipe.Conditions[0] is ConditionFloat { CompareOperator: CompareOperator.EqualTo, ComparisonValue: 1 } condition
            && condition.Data is GetGlobalValueConditionData global
            && global.Global.Link.FormKey == unlocked?.FormKey);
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
        context.Check("Skyrim.esm 077E1D is MountainFlower01Red",
            skyrim.Ingredients.Any(item => item.FormKey == GameForms.MountainFlower01Red && item.EditorID == "MountainFlower01Red"));
        context.Check("Skyrim.esm 03F7F8 is TundraCotton",
            skyrim.Ingredients.Any(item => item.FormKey == GameForms.TundraCotton && item.EditorID == "TundraCotton"));
    }
}
