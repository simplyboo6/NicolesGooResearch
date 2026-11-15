using System.Text;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class GooSteelVerifier
{
    public static void VerifyBeltAndBra(
        VerificationContext context,
        string path,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey)
    {
        var mod = context.Mod;
        var latexTextureSet = mod.TextureSets.SingleOrDefault(textureSet => textureSet.EditorID == "GooBelt_LatexBlackTS");
        VerifyLatexAssets(
            context,
            latexTextureSet,
            prefix: "",
            expectedFormKey: FormIds.LatexTextureSet,
            editorId: "GooBelt_LatexBlackTS",
            diffusePath: @"devious\devices\Naaitsab\lustrous\beltPadded_ls_black_d.dds",
            normalPath: @"devious\devices\Naaitsab\lustrous\beltPadded_ls_n.dds",
            environmentMaskPath: @"devious\devices\Naaitsab\lustrous\beltPadded_ls_em.dds",
            checkNotDdOverride: true);
        var latexArmature = mod.ArmorAddons.SingleOrDefault(addon => addon.EditorID == "GooBelt_LatexBlackAA");
        VerifyLatexArmature(
            context,
            latexArmature,
            latexTextureSet,
            kind: "latex",
            meshNoun: "belt",
            expectedFormKey: FormIds.LatexArmature,
            editorId: "GooBelt_LatexBlackAA",
            meshPath: GameForms.LatexBeltModel,
            firstPersonFlags: (BipedObjectFlag)0x480000,
            verifyAlternateTextures: (addon, textureSet) => VerifyBeltAlternateTextures(context, addon, textureSet));
        context.Check("serialized ARMA model path includes Meshes/",
            File.ReadAllBytes(path).AsSpan().IndexOf(Encoding.UTF8.GetBytes(GameForms.LatexBeltModel)) >= 0);

        DeviceChecks.VerifyVariant(context, "GooResistant", latexArmature?.FormKey, removalToken, deviceKeyword, soulKey, FormIds.LatexTextureSet);

        var braTextureSet = mod.TextureSets.SingleOrDefault(textureSet => textureSet.EditorID == "GooBelt_BraLatexBlackTS");
        VerifyLatexAssets(
            context,
            braTextureSet,
            prefix: "bra ",
            expectedFormKey: FormIds.BraLatexTextureSet,
            editorId: "GooBelt_BraLatexBlackTS",
            diffusePath: @"devious\devices\Naaitsab\lustrous\braPadded_ls_black_d.dds",
            normalPath: @"devious\devices\Naaitsab\lustrous\braPadded_ls_n.dds",
            environmentMaskPath: @"devious\devices\Naaitsab\lustrous\braPadded_ls_em.dds",
            checkNotDdOverride: false);
        var braArmature = mod.ArmorAddons.SingleOrDefault(addon => addon.EditorID == "GooBelt_BraLatexBlackAA");
        VerifyLatexArmature(
            context,
            braArmature,
            braTextureSet,
            kind: "bra",
            meshNoun: "bra",
            expectedFormKey: FormIds.BraLatexArmature,
            editorId: "GooBelt_BraLatexBlackAA",
            meshPath: GameForms.LatexBraModel,
            firstPersonFlags: (BipedObjectFlag)0x4200000,
            verifyAlternateTextures: (addon, textureSet) => VerifyBraAlternateTextures(context, addon, textureSet));
        context.Check("serialized bra ARMA model path includes Meshes/",
            File.ReadAllBytes(path).AsSpan().IndexOf(Encoding.UTF8.GetBytes(GameForms.LatexBraModel)) >= 0);
        DeviceChecks.VerifyDevice(context, GooSteelBra, braArmature?.FormKey, removalToken, deviceKeyword, soulKey);
    }

    public static (ConstructibleObject? BeltRecipe, ConstructibleObject? BraRecipe) VerifyRecipes(VerificationContext context)
    {
        var mod = context.Mod;
        var beltRecipe = mod.ConstructibleObjects.SingleOrDefault(recipe => recipe.EditorID == "GooBelt_Recipe_Belt");
        context.Check("GooBelt_Recipe_Belt exists", beltRecipe is not null);
        context.Check("GooBelt_Recipe_SoulKey is absent", !mod.ConstructibleObjects.Any(recipe => recipe.EditorID == "GooBelt_Recipe_SoulKey"));

        var gooResistant = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Inventory");
        if (beltRecipe is not null && gooResistant is not null)
        {
            context.Check("belt recipe creates the GooResistant belt", beltRecipe.CreatedObject.FormKey == gooResistant.FormKey);
            context.Check("belt recipe workbench is the forge", beltRecipe.WorkbenchKeyword.FormKey == GameForms.CraftingSmithingForge);
            context.Check("belt recipe creates one item", beltRecipe.CreatedObjectCount == 1);
            context.Check("belt recipe has two ingredients", beltRecipe.Items?.Count == 2);
            context.Check("belt recipe uses one Steel Chastity Belt", context.HasItem(beltRecipe, GameForms.SteelBeltInventory, 1));
            context.Check("belt recipe uses one Concentrated Goo", context.HasItem(beltRecipe, GameForms.ConcentratedGoo, 1));
        }

        var braRecipe = mod.ConstructibleObjects.SingleOrDefault(recipe => recipe.EditorID == "GooBelt_Recipe_Bra");
        context.Check("GooBelt_Recipe_Bra exists", braRecipe is not null);
        var braInventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooSteelBra_Inventory");
        if (braRecipe is not null && braInventory is not null)
        {
            context.Check("bra recipe creates the GooSteel bra", braRecipe.CreatedObject.FormKey == braInventory.FormKey);
            context.Check("bra recipe workbench is the forge", braRecipe.WorkbenchKeyword.FormKey == GameForms.CraftingSmithingForge);
            context.Check("bra recipe creates one item", braRecipe.CreatedObjectCount == 1);
            context.Check("bra recipe has two ingredients", braRecipe.Items?.Count == 2);
            context.Check("bra recipe uses one Steel Chastity Bra", context.HasItem(braRecipe, GameForms.SteelBraInventory, 1));
            context.Check("bra recipe uses one Concentrated Goo", context.HasItem(braRecipe, GameForms.ConcentratedGoo, 1));
        }

        return (beltRecipe, braRecipe);
    }

    /// <summary>
    /// Shared texture-set checks for the belt and bra latex assets. <paramref name="prefix"/> is "" for the belt and
    /// "bra " for the bra so every check label stays distinct.
    /// </summary>
    private static void VerifyLatexAssets(
        VerificationContext context,
        TextureSet? textureSet,
        string prefix,
        FormKey expectedFormKey,
        string editorId,
        string diffusePath,
        string normalPath,
        string environmentMaskPath,
        bool checkNotDdOverride)
    {
        context.Check($"{prefix}texture set exists", textureSet is not null);
        context.Check($"{prefix}texture set uses fixed {expectedFormKey.ID:X6} FormID", textureSet?.FormKey == expectedFormKey);
        if (textureSet is null)
        {
            return;
        }

        if (checkNotDdOverride)
        {
            context.Check("texture set is not the DD 000D62 override", textureSet.FormKey != GameForms.DdBeltTextureSetOverride);
        }

        context.Check($"{prefix}texture set editor id", textureSet.EditorID == editorId);
        // The belt (empty prefix) historically labelled this check "latex texture-set flags"; keep both labels stable.
        var flagsPrefix = prefix.Length == 0 ? "latex " : prefix;
        context.Check($"{flagsPrefix}texture-set flags", textureSet.Flags == (TextureSet.Flag)0);
        context.Check($"{prefix}latex diffuse path", string.Equals(textureSet.Diffuse?.GivenPath, diffusePath, StringComparison.Ordinal));
        context.Check($"{prefix}latex normal path", string.Equals(textureSet.NormalOrGloss?.GivenPath, normalPath, StringComparison.Ordinal));
        context.Check($"{prefix}latex environment mask path", string.Equals(textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath, environmentMaskPath, StringComparison.Ordinal));
        context.Check($"{prefix}latex environment path", string.Equals(textureSet.Environment?.GivenPath, @"devious\cubemaps\zad_chitin_e.dds", StringComparison.Ordinal));
        foreach (var (label, assetPath) in new[]
        {
            ("diffuse", textureSet.Diffuse?.GivenPath),
            ("normal", textureSet.NormalOrGloss?.GivenPath),
            ("environment mask", textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath),
            ("environment", textureSet.Environment?.GivenPath),
        })
        {
            context.Check($"{prefix}latex {label} is relative to Textures (no textures\\ prefix, no forward slashes)",
                assetPath is not null
                && !assetPath.StartsWith("textures", StringComparison.OrdinalIgnoreCase)
                && !assetPath.Contains('/'));
        }
    }

    /// <summary>
    /// Shared armature checks for the belt and bra latex assets. <paramref name="kind"/> is "latex" or "bra" and
    /// <paramref name="meshNoun"/> is "belt" or "bra" (both only feed the check labels). The alternate-texture checks
    /// differ in wording and count between the two, so each variant passes its own <paramref name="verifyAlternateTextures"/>.
    /// </summary>
    private static void VerifyLatexArmature(
        VerificationContext context,
        ArmorAddon? armature,
        TextureSet? textureSet,
        string kind,
        string meshNoun,
        FormKey expectedFormKey,
        string editorId,
        string meshPath,
        BipedObjectFlag firstPersonFlags,
        Action<ArmorAddon, TextureSet> verifyAlternateTextures)
    {
        context.Check($"custom {kind} armature exists", armature is not null);
        if (armature is null || textureSet is null)
        {
            return;
        }

        context.Check($"custom {kind} armature editor id", armature.EditorID == editorId);
        context.Check($"custom {kind} armature uses fixed {expectedFormKey.ID:X6} FormID", armature.FormKey == expectedFormKey);
        context.Check($"custom {kind} armature uses DD padded {meshNoun} mesh", armature.WorldModel?.Female?.File?.GivenPath == meshPath);
        context.Check($"custom {kind} armature is female-only", armature.WorldModel?.Male?.File is null);
        context.Check($"custom {kind} armature has no SkinTexture", armature.SkinTexture?.Female is null && armature.SkinTexture?.Male is null);
        context.Check($"custom {kind} armature race", armature.Race.FormKey == GameForms.DefaultRace);
        context.Check($"custom {kind} armature additional races stay within known masters",
            armature.AdditionalRaces.All(race => GameForms.Masters.Contains(race.FormKey.ModKey)));
        context.Check($"custom {kind} armature keeps the source additional races", armature.AdditionalRaces.Count > 0);
        context.Check($"custom {kind} armature slots", armature.BodyTemplate?.FirstPersonFlags == firstPersonFlags);
        context.Check($"custom {kind} armature copies source Model.Data",
            armature.WorldModel?.Female?.Data is { Length: 12 } data
            && data.SequenceEqual(new byte[] { 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }));

        verifyAlternateTextures(armature, textureSet);
    }

    private static void VerifyBeltAlternateTextures(VerificationContext context, ArmorAddon armature, TextureSet textureSet)
    {
        var alternateTextures = armature.WorldModel?.Female?.AlternateTextures;
        context.Check("custom latex armature has two alternate textures", alternateTextures is { Count: 2 });
        if (alternateTextures is { Count: 2 })
        {
            var first = alternateTextures.SingleOrDefault(texture => texture.Name == "beltPadded:1");
            var second = alternateTextures.SingleOrDefault(texture => texture.Name == "beltPadded:2");
            context.Check("custom latex armature beltPadded:1 index", first?.Index == 1);
            context.Check("custom latex armature beltPadded:2 index", second?.Index == 0);
            context.Check("custom latex armature beltPadded:1 texture set", first?.NewTexture.FormKey == textureSet.FormKey);
            context.Check("custom latex armature beltPadded:2 texture set", second?.NewTexture.FormKey == textureSet.FormKey);
        }
    }

    private static void VerifyBraAlternateTextures(VerificationContext context, ArmorAddon armature, TextureSet textureSet)
    {
        var alternateTextures = armature.WorldModel?.Female?.AlternateTextures;
        context.Check("custom bra armature has one alternate texture", alternateTextures is { Count: 1 });
        if (alternateTextures is { Count: 1 })
        {
            var texture = alternateTextures[0];
            context.Check("custom bra armature alternate texture name", texture.Name == "braPadded");
            context.Check("custom bra armature alternate texture index", texture.Index == 0);
            context.Check("custom bra armature alternate texture set", texture.NewTexture.FormKey == textureSet.FormKey);
        }
    }

    private static readonly DeviceExpectation GooSteelBra = new(
        "bra",
        "GooBelt_GooSteelBra",
        @"Devious\Devices\braPadded_go.nif",
        ["braPadded002@0"],
        FormIds.BraLatexTextureSet,
        GameForms.ZadDeviousBra,
        (BipedObjectFlag)0x04000000,
        "GooBelt_BraRenderScript",
        DeviceChecks.BraRenderedKeywords());

    public static void VerifyInitQuest(VerificationContext context, FormKey removalToken)
    {
        var quest = context.Mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_InitQuest");
        context.Check("GooBelt_InitQuest exists", quest is not null);
        if (quest is null)
        {
            return;
        }

        context.Check("init quest is start-game enabled", quest.Flags.HasFlag(Quest.Flag.StartGameEnabled));
        context.Check("init quest runs once", quest.Flags.HasFlag(Quest.Flag.RunOnce));

        var script = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_InitScript");
        context.Check("init quest VMAD script", script is not null);
        context.Check("init quest RemovalToken", script is not null && context.ObjectProperty(script, "RemovalToken") == removalToken);
    }
}
