using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The optional "GooBelt - Tempering.esp": an ESL-flagged, records-only plugin with the 24 temper recipes of the armored Soul-Goo
// pieces (docs/spec/devices/soul-goo.md "Tempering (optional)"). It is installed together with GooBeltNative.dll, which applies the
// tempered armor to the worn rendered copy. GooBelt.esp itself has no temper records.
internal static class TemperingPatch
{
    // The masters, in file order: Skyrim.esm (workbench, perk, ingot) then GooBelt.esp (the created objects).
    internal static readonly ModKey[] Masters = [GameForms.Skyrim, GameForms.GooBelt];
    // The first FormID of the ESL range; HEDR.NextObjectID continues from the last recipe.
    private const uint EslFirstId = 0x800;

    public static string PathBeside(string mainPluginPath) =>
        Path.Combine(Path.GetDirectoryName(Path.GetFullPath(mainPluginPath)) ?? string.Empty, GameForms.TemperingPatch.FileName);

    public static string EditorId(ArmourClass armourClass, ArmourColour colour, ArmourPiece piece) =>
        "GooBelt_Temper_" + ArmouredSoulGoo.EditorIdPrefix(armourClass, colour, piece)["GooBelt_".Length..];

    public static void Write(string mainPluginPath)
    {
        var patch = new SkyrimMod(GameForms.TemperingPatch, SkyrimRelease.SkyrimSE);
        patch.ModHeader.Flags |= SkyrimModHeader.HeaderFlag.Small;
        foreach (var (armourClass, colour, piece) in ArmouredSoulGoo.All())
        {
            // Laid out like vanilla's temper recipes: the created object is the item being improved, one ingredient, and
            // "not enchanted, or Arcane Blacksmith". Never gated: tempering is always available, like vanilla.
            var recipe = patch.ConstructibleObjects.AddNew().WithFormKey(TemperingIds.Recipe(armourClass, colour, piece));
            recipe.EditorID = EditorId(armourClass, colour, piece);
            recipe.WorkbenchKeyword = new FormLinkNullable<IKeywordGetter>(GameForms.CraftingSmithingArmorTable);
            recipe.CreatedObject = new FormLinkNullable<IConstructibleGetter>(FormIds.ArmouredInventory(armourClass, colour, piece));
            recipe.CreatedObjectCount = 1;
            recipe.Items = [BuildHelpers.ContainerEntry(GameForms.IngotEbony, 1)];
            var notEnchanted = Conditions.SimpleCondition(new EPTemperingItemIsEnchantedConditionData(), CompareOperator.NotEqualTo, 1);
            notEnchanted.Flags = Condition.Flag.OR;
            recipe.Conditions.Add(notEnchanted);
            var data = new HasPerkConditionData();
            data.Perk = new FormLinkOrIndex<IPerkGetter>(data, GameForms.ArcaneBlacksmithPerk);
            recipe.Conditions.Add(Conditions.SimpleCondition(data, CompareOperator.EqualTo, 1));
        }

        // Stub mods give Mutagen the master order.
        var loadOrder = new LoadOrder<IModListingGetter<ISkyrimModGetter>>();
        foreach (var master in Masters)
        {
            loadOrder.Add(new ModListing<ISkyrimModGetter>(master, new SkyrimMod(master, SkyrimRelease.SkyrimSE), true, string.Empty));
        }

        var path = PathBeside(mainPluginPath);
        patch.BeginWrite.ToPath(path).WithLoadOrder(loadOrder).Write();
        HeaderFix.FixRecordCount(path);
        HeaderFix.FixNextFormId(path, EslFirstId + (uint)TemperingIds.AllRecipes().Count());
    }
}
