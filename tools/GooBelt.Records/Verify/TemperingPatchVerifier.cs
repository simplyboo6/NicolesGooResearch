using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Checks the optional "GooBelt - Tempering.esp" beside the main plugin: an ESL-flagged, records-only plugin holding exactly the 24
// temper recipes of the armored Soul-Goo inventory items, laid out like vanilla's (docs/spec/devices/soul-goo.md "Tempering (optional)").
internal static class TemperingPatchVerifier
{
    public static void Verify(VerificationContext context, string mainPluginPath)
    {
        var patchPath = TemperingPatch.PathBeside(mainPluginPath);
        var patchExists = File.Exists(patchPath);
        context.Check($"Tempering patch exists beside the plugin ({GameForms.TemperingPatch.FileName})", patchExists);
        if (!patchExists)
        {
            return;
        }

        var patch = SkyrimMod.CreateFromBinary(patchPath, SkyrimRelease.SkyrimSE);
        context.Check("Tempering patch is ESL-flagged", patch.ModHeader.Flags.HasFlag(SkyrimModHeader.HeaderFlag.Small));
        context.Check("Tempering patch is not an ESM", !patch.ModHeader.Flags.HasFlag(SkyrimModHeader.HeaderFlag.Master));

        var masters = patch.ModHeader.MasterReferences.Select(reference => reference.Master).ToList();
        context.Check("Tempering patch masters are exactly Skyrim.esm then GooBelt.esp", masters.SequenceEqual(TemperingPatch.Masters));

        var records = patch.EnumerateMajorRecords().ToList();
        context.Check("Tempering patch has exactly 24 major records", records.Count == 24);
        context.Check("Tempering patch holds only constructible objects", records.All(record => record is ConstructibleObject));
        context.Check("Tempering patch has exactly 24 constructible objects", patch.ConstructibleObjects.Count == 24);
        context.Check("Tempering patch's records are all its own, in the ESL range 0x800-0xFFF",
            records.All(record => record.FormKey.ModKey == GameForms.TemperingPatch && record.FormKey.ID is >= 0x800 and <= 0xFFF));
        context.Check("Tempering patch's recipe IDs are the declared ones (Data/TemperingIds.cs)",
            context.SameFormKeys(records.Select(record => record.FormKey), TemperingIds.AllRecipes()));

        var inventoryKeys = ArmouredSoulGoo.All().Select(piece => FormIds.ArmouredInventory(piece.Class, piece.Colour, piece.Piece)).ToList();
        context.Check("Tempering patch has one recipe per armored Soul-Goo inventory item",
            context.SameFormKeys(patch.ConstructibleObjects.Select(recipe => recipe.CreatedObject.FormKey), inventoryKeys));

        foreach (var (armourClass, colour, piece) in ArmouredSoulGoo.All())
        {
            var label = TemperingPatch.EditorId(armourClass, colour, piece);
            var recipe = patch.ConstructibleObjects.SingleOrDefault(candidate => candidate.EditorID == label);
            context.Check($"{label} exists at {TemperingIds.Recipe(armourClass, colour, piece)}",
                recipe?.FormKey == TemperingIds.Recipe(armourClass, colour, piece));
            if (recipe is null)
            {
                continue;
            }

            context.Check($"{label} creates the armored inventory item",
                recipe.CreatedObject.FormKey == FormIds.ArmouredInventory(armourClass, colour, piece));
            context.Check($"{label} workbench is the armor table", recipe.WorkbenchKeyword.FormKey == GameForms.CraftingSmithingArmorTable);
            context.Check($"{label} creates one item", recipe.CreatedObjectCount == 1);
            context.Check($"{label} has exactly one ingredient, 1 Ebony Ingot",
                recipe.Items?.Count == 1 && context.HasItem(recipe, GameForms.IngotEbony, 1));
            VerifyConditions(context, recipe);
        }
    }

    // Exactly vanilla's: EPTemperingItemIsEnchanted != 1 (OR with the next), then HasPerk(ArcaneBlacksmith) == 1, both on the subject.
    private static void VerifyConditions(VerificationContext context, ConstructibleObject recipe)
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
}
