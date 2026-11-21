using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

internal static partial class Items
{
    // One row per Warded piece: its device, the DD latex-black pieces its world model and ARMA are copied from, and its own texture set
    // (the Goo-Steel atlases are not shared, so a later batch can repoint one piece without touching the ARMA links) and ARMA.
    private sealed record WardedPiece(
        DeviceSpec Spec,
        FormKey SourceInventory,
        FormKey SourceArmature,
        FormKey TextureSet,
        string TextureSetEditorId,
        string Diffuse,
        string Normal,
        string EnvironmentMask,
        FormKey Armature,
        string ArmatureEditorId);

    private static readonly WardedPiece[] WardedPieces =
    [
        new(
            DeviceCatalog.WardedBelt, GameForms.BeltLatexBlackInventory, GameForms.BeltLatexBlackArmature,
            FormIds.WardedBeltTextureSet, "GooBelt_WardedBeltTS",
            GameForms.WardedBeltDiffusePath, GameForms.WardedBeltNormalPath, GameForms.WardedBeltEnvironmentMaskPath,
            FormIds.WardedBeltArmature, "GooBelt_WardedBeltAA"),
        new(
            DeviceCatalog.WardedBra, GameForms.BraLatexBlackInventory, GameForms.BraLatexBlackArmature,
            FormIds.WardedBraTextureSet, "GooBelt_WardedBraTS",
            GameForms.WardedBraDiffusePath, GameForms.WardedBraNormalPath, GameForms.WardedBraEnvironmentMaskPath,
            FormIds.WardedBraArmature, "GooBelt_WardedBraAA"),
        new(
            DeviceCatalog.WardedCollar, GameForms.CollarLatexBlackInventory, GameForms.CollarLatexBlackArmature,
            FormIds.WardedCollarTextureSet, "GooBelt_WardedCollarTS",
            GameForms.WardedCollarDiffusePath, GameForms.WardedCollarNormalPath, GameForms.WardedCollarEnvironmentMaskPath,
            FormIds.WardedCollarArmature, "GooBelt_WardedCollarAA"),
        new(
            DeviceCatalog.WardedArmCuffs, GameForms.ArmCuffsLatexBlackInventory, GameForms.ArmCuffsLatexBlackArmature,
            FormIds.WardedArmCuffsTextureSet, "GooBelt_WardedArmCuffsTS",
            GameForms.WardedArmCuffsDiffusePath, GameForms.WardedArmCuffsNormalPath, GameForms.WardedArmCuffsEnvironmentMaskPath,
            FormIds.WardedArmCuffsArmature, "GooBelt_WardedArmCuffsAA"),
        new(
            DeviceCatalog.WardedLegCuffs, GameForms.LegCuffsLatexBlackInventory, GameForms.LegCuffsLatexBlackArmature,
            FormIds.WardedLegCuffsTextureSet, "GooBelt_WardedLegCuffsTS",
            GameForms.WardedLegCuffsDiffusePath, GameForms.WardedLegCuffsNormalPath, GameForms.WardedLegCuffsEnvironmentMaskPath,
            FormIds.WardedLegCuffsArmature, "GooBelt_WardedLegCuffsAA"),
    ];

    public static void BuildWardedSet(SkyrimMod mod, SourceMods sources)
    {
        var devices = WardedPieces.Select(piece => BuildDevice(mod, piece.Spec, sources.ExpansionArmor(piece.SourceInventory))).ToList();
        var textureSets = WardedPieces
            .Select(piece => BuildTextureSet(mod, piece.TextureSet, piece.TextureSetEditorId, piece.Diffuse, piece.Normal, piece.EnvironmentMask, GameForms.DdEnvironmentPath))
            .ToList();
        for (var index = 0; index < WardedPieces.Length; index++)
        {
            var piece = WardedPieces[index];
            var armature = BuildArmature(mod, sources.ExpansionArmature(piece.SourceArmature), piece.Armature, piece.ArmatureEditorId, textureSets[index].FormKey);
            devices[index].Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(armature.FormKey));
        }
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
            NewForgeRecipe(
                mod,
                key,
                editorId,
                created,
                FormIds.WardedRecipesUnlocked,
                (baseItem, 1),
                (GameForms.ConcentratedGoo, 1),
                (GameForms.BlackSoulGemFilled, 1));
        }
    }
}
