using Mutagen.Bethesda.Plugins;

namespace GooBelt.Records;

/// <summary>
/// FormIDs of "GooBelt - Tempering.esp", an ESL-flagged plugin with its own ID space (0x800-0xFFF); they are independent of
/// <see cref="FormIds"/>. Never renumber them (saves reference them). GooBelt.esp's retired temper-recipe IDs
/// (0x0009ED-0x000A04, <see cref="FormIds.RetiredIds"/>) are unrelated and stay retired.
/// </summary>
internal static class TemperingIds
{
    // One recipe per armored piece, in the order of ArmouredSoulGoo.All(): 0x000800-0x000817.
    private const uint RecipeBase = 0x000800;

    public static FormKey Recipe(ArmourClass armourClass, ArmourColour colour, ArmourPiece piece) =>
        new(GameForms.TemperingPatch, RecipeBase + (uint)((((int)armourClass * 3) + (int)colour) * 4 + (int)piece));

    /// <summary>Every recipe key, in ArmouredSoulGoo.All() order.</summary>
    public static IEnumerable<FormKey> AllRecipes() =>
        ArmouredSoulGoo.All().Select(piece => Recipe(piece.Class, piece.Colour, piece.Piece));
}
