using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The forge recipe checks every crafted device shares. Expected values come from the calling verifier, never the builder.
internal static class RecipeChecks
{
    /// <summary>
    /// Checks one recipe that creates <paramref name="createdKey"/> once at the forge from exactly <paramref name="ingredients"/>,
    /// and, when <paramref name="gated"/>, whose only condition is <paramref name="gateGlobalKey"/> == 1. Returns the recipe, or null when missing.
    /// </summary>
    public static ConstructibleObject? Verify(
        VerificationContext context,
        string recipeEditorId,
        FormKey? createdKey,
        (FormKey Item, short Count)[] ingredients,
        bool gated,
        FormKey? gateGlobalKey = null)
    {
        var recipe = context.Mod.ConstructibleObjects.SingleOrDefault(candidate => candidate.EditorID == recipeEditorId);
        context.Check($"{recipeEditorId} exists", recipe is not null);
        if (recipe is not null)
        {
            VerifyRecipe(context, recipe, createdKey, ingredients, gated, gateGlobalKey);
        }

        return recipe;
    }

    public static void VerifyRecipe(
        VerificationContext context,
        ConstructibleObject recipe,
        FormKey? createdKey,
        (FormKey Item, short Count)[] ingredients,
        bool gated,
        FormKey? gateGlobalKey = null,
        FormKey? workbench = null)
    {
        var label = recipe.EditorID;
        var expectedWorkbench = workbench ?? GameForms.CraftingSmithingForge;
        context.Check($"{label} creates the expected item", createdKey is not null && recipe.CreatedObject.FormKey == createdKey);
        context.Check($"{label} workbench is {expectedWorkbench}", recipe.WorkbenchKeyword.FormKey == expectedWorkbench);
        context.Check($"{label} creates one item", recipe.CreatedObjectCount == 1);
        context.Check($"{label} has exactly {ingredients.Length} ingredients", recipe.Items?.Count == ingredients.Length);
        foreach (var (item, count) in ingredients)
        {
            context.Check($"{label} uses {count} of {item}", context.HasItem(recipe, item, count));
        }

        if (gated)
        {
            context.Check($"{label} has exactly one condition, its unlock global == 1", ConditionChecks.IsOnlyGlobalGate(recipe.Conditions, gateGlobalKey));
        }
    }
}
