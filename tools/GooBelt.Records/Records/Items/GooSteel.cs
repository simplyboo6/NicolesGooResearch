using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static partial class Items
{
    internal sealed record BeltSet(Armor GooResistantInventory, Armor GooResistantRendered, Armor EvolvingRendered);

    internal sealed record BraSet(Armor Inventory, Armor Rendered);

    public static BeltSet BuildBelts(SkyrimMod mod, KeywordSet keywords, Key soulKey, SourceMods sources)
    {
        var belt = BuildDevice(mod, DeviceCatalog.GooSteelBelt, DeviceCatalog.Belt, keywords, soulKey, sources.DeviousExpansionBeltInventory);
        var evolving = BuildDevice(mod, DeviceCatalog.EvolvingBelt, DeviceCatalog.Belt, keywords, soulKey, sources.DeviousExpansionBeltInventory);
        return new BeltSet(belt.Inventory, belt.Rendered, evolving.Rendered);
    }

    public static void BuildLatexAssets(SkyrimMod mod, ArmorAddon sourceArmature, BeltSet belts)
    {
        var textureSet = BuildTextureSet(
            mod,
            FormIds.LatexTextureSet,
            "GooBelt_LatexBlackTS",
            GameForms.GooSteelBeltDiffusePath,
            GameForms.GooSteelBeltNormalPath,
            GameForms.GooSteelBeltEnvironmentMaskPath,
            GameForms.DdEnvironmentPath);
        // Copy every source field first (Model.Data, male/female containers, priority,
        // weight slider, etc.), then remap only the alternate textures. Manual
        // field-by-field copies kept producing an ARMA that the game did not render.
        var latexArmature = BuildArmature(mod, sourceArmature, FormIds.LatexArmature, "GooBelt_LatexBlackAA", textureSet.FormKey);
        belts.GooResistantRendered.Armature.Add(new FormLink<IArmorAddonGetter>(latexArmature.FormKey));
        // The evolving belt looks identical, so it shares the Goo-Steel belt's armature.
        belts.EvolvingRendered.Armature.Add(new FormLink<IArmorAddonGetter>(latexArmature.FormKey));
    }

    public static BraSet BuildGooSteelBra(SkyrimMod mod, KeywordSet keywords, Key soulKey, SourceMods sources)
    {
        var bra = BuildDevice(mod, DeviceCatalog.GooSteelBra, DeviceCatalog.Bra, keywords, soulKey, sources.DeviousExpansionBraInventory);
        return new BraSet(bra.Inventory, bra.Rendered);
    }

    public static void BuildBraLatexAssets(SkyrimMod mod, ArmorAddon sourceArmature, BraSet bra)
    {
        var textureSet = BuildTextureSet(
            mod,
            FormIds.BraLatexTextureSet,
            "GooBelt_BraLatexBlackTS",
            GameForms.GooSteelBraDiffusePath,
            GameForms.GooSteelBraNormalPath,
            GameForms.GooSteelBraEnvironmentMaskPath,
            GameForms.DdEnvironmentPath);
        // The source is the female-only LS black bra ARMA, used only for its model and
        // braPadded alternate-texture slot; the texture set is the custom goo-steel atlas.
        var latexArmature = BuildArmature(mod, sourceArmature, FormIds.BraLatexArmature, "GooBelt_BraLatexBlackAA", textureSet.FormKey);
        bra.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(latexArmature.FormKey));
    }
}
