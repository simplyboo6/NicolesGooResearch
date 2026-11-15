using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

internal static partial class Items
{
    public static void BuildWardedSet(SkyrimMod mod, KeywordSet keywords, Key soulKey, SourceMods sources)
    {
        var belt = BuildDevice(mod, DeviceCatalog.WardedBelt, DeviceCatalog.Belt, keywords, soulKey, sources.DeviousExpansionBeltInventory);
        var bra = BuildDevice(mod, DeviceCatalog.WardedBra, DeviceCatalog.Bra, keywords, soulKey, sources.DeviousExpansionBraInventory);
        var collar = BuildDevice(mod, DeviceCatalog.WardedCollar, DeviceCatalog.Collar, keywords, soulKey, sources.DeviousExpansionCollarInventory);
        var armCuffs = BuildDevice(mod, DeviceCatalog.WardedArmCuffs, DeviceCatalog.ArmCuffs, keywords, soulKey, sources.DeviousExpansionArmCuffsInventory);
        var legCuffs = BuildDevice(mod, DeviceCatalog.WardedLegCuffs, DeviceCatalog.LegCuffs, keywords, soulKey, sources.DeviousExpansionLegCuffsInventory);

        // Each Warded piece has its own texture set (even while the belt and bra still point at the
        // Goo-Steel atlases) so a later batch can repoint them without touching the ARMA links.
        var beltTextureSet = BuildTextureSet(
            mod,
            FormIds.WardedBeltTextureSet,
            "GooBelt_WardedBeltTS",
            GameForms.WardedBeltDiffusePath,
            GameForms.WardedBeltNormalPath,
            GameForms.WardedBeltEnvironmentMaskPath,
            GameForms.WardedBeltEnvironmentPath);
        var braTextureSet = BuildTextureSet(
            mod,
            FormIds.WardedBraTextureSet,
            "GooBelt_WardedBraTS",
            GameForms.WardedBraDiffusePath,
            GameForms.WardedBraNormalPath,
            GameForms.WardedBraEnvironmentMaskPath,
            GameForms.WardedBraEnvironmentPath);
        var collarTextureSet = BuildTextureSet(
            mod,
            FormIds.WardedCollarTextureSet,
            "GooBelt_WardedCollarTS",
            GameForms.WardedCollarDiffusePath,
            GameForms.WardedCollarNormalPath,
            GameForms.WardedCollarEnvironmentMaskPath,
            GameForms.WardedCollarEnvironmentPath);
        var armCuffsTextureSet = BuildTextureSet(
            mod,
            FormIds.WardedArmCuffsTextureSet,
            "GooBelt_WardedArmCuffsTS",
            GameForms.WardedArmCuffsDiffusePath,
            GameForms.WardedArmCuffsNormalPath,
            GameForms.WardedArmCuffsEnvironmentMaskPath,
            GameForms.WardedArmCuffsEnvironmentPath);
        var legCuffsTextureSet = BuildTextureSet(
            mod,
            FormIds.WardedLegCuffsTextureSet,
            "GooBelt_WardedLegCuffsTS",
            GameForms.WardedLegCuffsDiffusePath,
            GameForms.WardedLegCuffsNormalPath,
            GameForms.WardedLegCuffsEnvironmentMaskPath,
            GameForms.WardedLegCuffsEnvironmentPath);

        var beltArmature = BuildArmature(mod, sources.DeviousExpansionArmature, FormIds.WardedBeltArmature, "GooBelt_WardedBeltAA", beltTextureSet.FormKey);
        var braArmature = BuildArmature(mod, sources.DeviousExpansionBraArmature, FormIds.WardedBraArmature, "GooBelt_WardedBraAA", braTextureSet.FormKey);
        var collarArmature = BuildArmature(mod, sources.DeviousExpansionCollarArmature, FormIds.WardedCollarArmature, "GooBelt_WardedCollarAA", collarTextureSet.FormKey);
        var armCuffsArmature = BuildArmature(mod, sources.DeviousExpansionArmCuffsArmature, FormIds.WardedArmCuffsArmature, "GooBelt_WardedArmCuffsAA", armCuffsTextureSet.FormKey);
        var legCuffsArmature = BuildArmature(mod, sources.DeviousExpansionLegCuffsArmature, FormIds.WardedLegCuffsArmature, "GooBelt_WardedLegCuffsAA", legCuffsTextureSet.FormKey);
        belt.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(beltArmature.FormKey));
        bra.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(braArmature.FormKey));
        collar.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(collarArmature.FormKey));
        armCuffs.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(armCuffsArmature.FormKey));
        legCuffs.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(legCuffsArmature.FormKey));
    }

    // The five Warded recipes share one gate; the Goo Evolution quest will set the global. The
    // gem is the filled Black Soul Gem, matching the Soul Key sale.
    public static void BuildWardedRecipes(SkyrimMod mod)
    {
        var recipes = new (FormKey Recipe, string EditorId, FormKey Created, FormKey Base)[]
        {
            (FormIds.WardedBeltRecipe, "GooBelt_Recipe_WardedBelt", FormIds.WardedBeltInventory, GameForms.SteelBeltInventory),
            (FormIds.WardedBraRecipe, "GooBelt_Recipe_WardedBra", FormIds.WardedBraInventory, GameForms.SteelBraInventory),
            (FormIds.WardedCollarRecipe, "GooBelt_Recipe_WardedCollar", FormIds.WardedCollarInventory, GameForms.SteelCollarInventory),
            (FormIds.WardedArmCuffsRecipe, "GooBelt_Recipe_WardedArmCuffs", FormIds.WardedArmCuffsInventory, GameForms.SteelArmCuffsInventory),
            (FormIds.WardedLegCuffsRecipe, "GooBelt_Recipe_WardedLegCuffs", FormIds.WardedLegCuffsInventory, GameForms.SteelLegCuffsInventory),
        };
        foreach (var (key, editorId, created, baseItem) in recipes)
        {
            var recipe = mod.ConstructibleObjects.AddNew().WithFormKey(key);
            recipe.EditorID = editorId;
            recipe.WorkbenchKeyword = new FormLinkNullable<IKeywordGetter>(GameForms.CraftingSmithingForge);
            recipe.CreatedObject = new FormLinkNullable<IConstructibleGetter>(created);
            recipe.CreatedObjectCount = 1;
            recipe.Items = new ExtendedList<ContainerEntry>
            {
                BuildHelpers.ContainerEntry(baseItem, 1),
                BuildHelpers.ContainerEntry(GameForms.ConcentratedGoo, 1),
                BuildHelpers.ContainerEntry(GameForms.BlackSoulGemFilled, 1),
            };
            AddUnlockCondition(recipe, FormIds.WardedRecipesUnlocked);
        }
    }
}
