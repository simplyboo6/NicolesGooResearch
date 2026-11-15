using System.Text;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class WardedVerifier
{
    private static readonly DeviceExpectation WardedBra = new(
        "warded bra",
        "GooBelt_WardedBra",
        @"Devious\Devices\braPadded_go.nif",
        ["braPadded002@0"],
        FormIds.WardedBraTextureSet,
        GameForms.ZadDeviousBra,
        (BipedObjectFlag)0x04000000,
        "GooBelt_BraRenderScript",
        DeviceChecks.BraRenderedKeywords());

    private static readonly DeviceExpectation WardedCollar = new(
        "warded collar",
        "GooBelt_WardedCollar",
        @"Devious\Devices\cuffsPaddedCollar_go.nif",
        ["cuffsPaddedCollar002@0"],
        FormIds.WardedCollarTextureSet,
        GameForms.ZadDeviousCollar,
        (BipedObjectFlag)0x8000,
        "GooBelt_CollarRenderScript",
        DeviceChecks.CollarRenderedKeywords());

    private static readonly DeviceExpectation WardedArmCuffs = new(
        "warded arm cuffs",
        "GooBelt_WardedArmCuffs",
        @"Devious\Devices\cuffsPaddedArms_go.nif",
        ["cuffsPaddedArms002@0"],
        FormIds.WardedArmCuffsTextureSet,
        GameForms.ZadDeviousArmCuffs,
        (BipedObjectFlag)0x20000000,
        "GooBelt_CuffsRenderScript",
        DeviceChecks.CuffsRenderedKeywords(GameForms.ZadDeviousArmCuffs));

    private static readonly DeviceExpectation WardedLegCuffs = new(
        "warded leg cuffs",
        "GooBelt_WardedLegCuffs",
        @"Devious\Devices\cuffsPaddedLegs_go.nif",
        ["cuffsPaddedLegs002@0"],
        FormIds.WardedLegCuffsTextureSet,
        GameForms.ZadDeviousLegCuffs,
        (BipedObjectFlag)0x00800000,
        "GooBelt_CuffsRenderScript",
        DeviceChecks.CuffsRenderedKeywords(GameForms.ZadDeviousLegCuffs));

    private sealed record WardedArt(
        string Label,
        string TextureSetEditorId,
        FormKey TextureSetId,
        string ArmatureEditorId,
        FormKey ArmatureId,
        string[] TexturePaths,
        string ArmatureModel,
        string[] AlternateTextures);

    public static void Verify(VerificationContext context, string path, FormKey removalToken, FormKey deviceKeyword, FormKey soulKey)
    {
        var mod = context.Mod;

        // Texture paths in the order diffuse, normal, environment mask, environment.
        var beltArt = new WardedArt(
            "warded belt", "GooBelt_WardedBeltTS", FormIds.WardedBeltTextureSet, "GooBelt_WardedBeltAA", FormIds.WardedBeltArmature,
            [@"goobelt\warded1\belt_wards_d.dds", @"goobelt\warded1\belt_wards_n.dds", @"goobelt\warded1\belt_wards_em.dds", @"devious\cubemaps\zad_chitin_e.dds"],
            GameForms.LatexBeltModel, ["beltPadded:1@1", "beltPadded:2@0"]);
        var braArt = new WardedArt(
            "warded bra", "GooBelt_WardedBraTS", FormIds.WardedBraTextureSet, "GooBelt_WardedBraAA", FormIds.WardedBraArmature,
            [@"goobelt\warded1\bra_wards_d.dds", @"goobelt\warded1\bra_wards_n.dds", @"goobelt\warded1\bra_wards_em.dds", @"devious\cubemaps\zad_chitin_e.dds"],
            GameForms.LatexBraModel, ["braPadded@0"]);
        var collarArt = new WardedArt(
            "warded collar", "GooBelt_WardedCollarTS", FormIds.WardedCollarTextureSet, "GooBelt_WardedCollarAA", FormIds.WardedCollarArmature,
            [@"goobelt\warded1\collar_ward_d.dds", @"goobelt\warded1\collar_ward_n.dds", @"goobelt\warded1\collar_ward_em.dds", @"devious\cubemaps\zad_chitin_e.dds"],
            GameForms.LatexCollarModel, ["cuffsPaddedCollar@0"]);

        var armCuffsArt = new WardedArt(
            "warded arm cuffs", "GooBelt_WardedArmCuffsTS", FormIds.WardedArmCuffsTextureSet, "GooBelt_WardedArmCuffsAA", FormIds.WardedArmCuffsArmature,
            [@"goobelt\warded1\armcuffs_ward_d.dds", @"goobelt\warded1\armcuffs_ward_n.dds", @"goobelt\warded1\armcuffs_ward_em.dds", @"devious\cubemaps\zad_chitin_e.dds"],
            GameForms.LatexArmCuffsModel, ["cuffsPaddedArms@0"]);
        var legCuffsArt = new WardedArt(
            "warded leg cuffs", "GooBelt_WardedLegCuffsTS", FormIds.WardedLegCuffsTextureSet, "GooBelt_WardedLegCuffsAA", FormIds.WardedLegCuffsArmature,
            [@"goobelt\warded1\legcuffs_ward_d.dds", @"goobelt\warded1\legcuffs_ward_n.dds", @"goobelt\warded1\legcuffs_ward_em.dds", @"devious\cubemaps\zad_chitin_e.dds"],
            GameForms.LatexLegCuffsModel, ["cuffsPaddedLegs@0"]);

        var beltArmature = VerifyWardedArt(context, beltArt);
        var braArmature = VerifyWardedArt(context, braArt);
        var collarArmature = VerifyWardedArt(context, collarArt);
        var armCuffsArmature = VerifyWardedArt(context, armCuffsArt);
        var legCuffsArmature = VerifyWardedArt(context, legCuffsArt);

        var gooSteelBeltArmature = mod.ArmorAddons.SingleOrDefault(addon => addon.EditorID == "GooBelt_LatexBlackAA");
        // The belt reuses the Goo-Steel belt checks; it differs only in the missing GooProtectionQuest.
        DeviceChecks.VerifyVariant(context, "WardedBelt", beltArmature?.FormKey, removalToken, deviceKeyword, soulKey, FormIds.WardedBeltTextureSet, hasGooProtectionQuest: false);
        DeviceChecks.VerifyDevice(context, WardedBra, braArmature?.FormKey, removalToken, deviceKeyword, soulKey);
        DeviceChecks.VerifyDevice(context, WardedCollar, collarArmature?.FormKey, removalToken, deviceKeyword, soulKey);
        DeviceChecks.VerifyDevice(context, WardedArmCuffs, armCuffsArmature?.FormKey, removalToken, deviceKeyword, soulKey);
        DeviceChecks.VerifyDevice(context, WardedLegCuffs, legCuffsArmature?.FormKey, removalToken, deviceKeyword, soulKey);
        context.Check("warded belt has its own armature, distinct from Goo-Steel", beltArmature is not null && beltArmature.FormKey != gooSteelBeltArmature?.FormKey);

        // Only the belt keeps GooProtectionQuest on the Goo-Steel inventory; every Warded inventory omits it.
        foreach (var editorId in new[] { "GooBelt_WardedBelt_Inventory", "GooBelt_WardedBra_Inventory", "GooBelt_WardedCollar_Inventory", "GooBelt_WardedArmCuffs_Inventory", "GooBelt_WardedLegCuffs_Inventory" })
        {
            var script = mod.Armors.SingleOrDefault(armor => armor.EditorID == editorId)?.VirtualMachineAdapter?.Scripts
                .SingleOrDefault(candidate => candidate.Name == "GooBelt_EquipScript");
            context.Check($"{editorId} has no GooProtectionQuest property",
                script is not null && script.Properties.All(property => property.Name != "GooProtectionQuest"));
        }

        WardedLockoutVerifier.VerifyLockoutWiring(context);

        var gooSteelBelt = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Inventory");
        var gooSteelScript = gooSteelBelt?.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_EquipScript");
        context.Check("Goo-Steel belt still has GooProtectionQuest",
            gooSteelScript is not null && context.ObjectProperty(gooSteelScript, "GooProtectionQuest") == FormIds.GooProtectionQuest);

        // The collar and cuffs block nothing, so none of the belt, bra, plug or piercing keywords may leak onto them.
        foreach (var (pieceLabel, pieceEditorId) in new[]
        {
            ("collar", "GooBelt_WardedCollar_Rendered"),
            ("arm cuffs", "GooBelt_WardedArmCuffs_Rendered"),
            ("leg cuffs", "GooBelt_WardedLegCuffs_Rendered"),
        })
        {
            var pieceRendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == pieceEditorId);
            if (pieceRendered is null)
            {
                continue;
            }

            foreach (var (name, keyword) in new[]
            {
                ("ZadDeviousBelt", GameForms.ZadDeviousBelt),
                ("ZadDeviousBra", GameForms.ZadDeviousBra),
                ("ZadPlugAnal", GameForms.ZadPlugAnal),
                ("ZadPlugVaginal", GameForms.ZadPlugVaginal),
                ("ZadPiercingsVaginal", GameForms.ZadPiercingsVaginal),
                ("ZadPiercingsNipple", GameForms.ZadPiercingsNipple),
            })
            {
                context.Check($"warded {pieceLabel} rendered does not carry {name}", !context.HasKeyword(pieceRendered, keyword));
            }
        }

        var wardedKeys = mod.Armors
            .Where(armor => armor.EditorID?.StartsWith("GooBelt_Warded", StringComparison.Ordinal) == true)
            .Select(armor => armor.FormKey)
            .ToHashSet();
        context.Check("ten Warded armors exist", wardedKeys.Count == 10);
        VerifyWardedRecipes(context);

        WardedLockoutVerifier.VerifyWardedMonitor(context);

        var gooSteelDiffuses = new[] { @"devious\devices\Naaitsab\lustrous\beltPadded_ls_black_d.dds", @"devious\devices\Naaitsab\lustrous\braPadded_ls_black_d.dds" };
        var wardedDiffuses = new[] { beltArt, braArt, collarArt, armCuffsArt, legCuffsArt }.Select(art => art.TexturePaths[0]).ToList();
        context.Check("Warded diffuse paths are unique and not shared with Goo-Steel",
            wardedDiffuses.Distinct(StringComparer.OrdinalIgnoreCase).Count() == wardedDiffuses.Count
            && !wardedDiffuses.Intersect(gooSteelDiffuses, StringComparer.OrdinalIgnoreCase).Any());

        context.Check("serialized collar ARMA model path includes Meshes/",
            File.ReadAllBytes(path).AsSpan().IndexOf(Encoding.UTF8.GetBytes(GameForms.LatexCollarModel)) >= 0);
    }

    // Exactly five Warded recipes: each makes one Warded inventory item from its Steel (Padded)
    // base, Concentrated Black Goo and a filled Black Soul Gem, gated by GooBelt_WardedRecipesUnlocked.
    // Expectations are written out independently of the builder.
    private static void VerifyWardedRecipes(VerificationContext context)
    {
        var mod = context.Mod;
        var filledGem = GameForms.BlackSoulGemFilled;
        var expected = new (string RecipeId, string CreatedId, FormKey Base)[]
        {
            ("GooBelt_Recipe_WardedBelt", "GooBelt_WardedBelt_Inventory", GameForms.SteelBeltInventory),
            ("GooBelt_Recipe_WardedBra", "GooBelt_WardedBra_Inventory", GameForms.SteelBraInventory),
            ("GooBelt_Recipe_WardedCollar", "GooBelt_WardedCollar_Inventory", GameForms.SteelCollarInventory),
            ("GooBelt_Recipe_WardedArmCuffs", "GooBelt_WardedArmCuffs_Inventory", GameForms.SteelArmCuffsInventory),
            ("GooBelt_Recipe_WardedLegCuffs", "GooBelt_WardedLegCuffs_Inventory", GameForms.SteelLegCuffsInventory),
        };

        var unlocked = mod.Globals.SingleOrDefault(global => global.EditorID == "GooBelt_WardedRecipesUnlocked");
        context.Check("Warded recipes global exists", unlocked is not null);
        context.Check("Warded recipes global is an int that defaults to 0", unlocked is IGlobalIntGetter { Data: 0 });

        var wardedKeys = mod.Armors
            .Where(armor => armor.EditorID?.StartsWith("GooBelt_Warded", StringComparison.Ordinal) == true)
            .Select(armor => armor.FormKey)
            .ToHashSet();
        context.Check("exactly five recipes create a Warded item",
            mod.ConstructibleObjects.Count(recipe => wardedKeys.Contains(recipe.CreatedObject.FormKey)) == 5);
        context.Check("no recipe uses a Warded item as an ingredient",
            mod.ConstructibleObjects.All(recipe => recipe.Items?.All(entry => !wardedKeys.Contains(entry.Item.Item.FormKey)) != false));

        foreach (var (recipeId, createdId, baseItem) in expected)
        {
            var recipe = mod.ConstructibleObjects.SingleOrDefault(candidate => candidate.EditorID == recipeId);
            var created = mod.Armors.SingleOrDefault(armor => armor.EditorID == createdId);
            context.Check($"{recipeId} exists", recipe is not null);
            if (recipe is null)
            {
                continue;
            }

            context.Check($"{recipeId} creates {createdId}", created is not null && recipe.CreatedObject.FormKey == created.FormKey);
            context.Check($"{recipeId} workbench is the forge", recipe.WorkbenchKeyword.FormKey == GameForms.CraftingSmithingForge);
            context.Check($"{recipeId} creates one item", recipe.CreatedObjectCount == 1);
            context.Check($"{recipeId} has exactly three ingredients", recipe.Items?.Count == 3);
            context.Check($"{recipeId} uses one Steel (Padded) base", context.HasItem(recipe, baseItem, 1));
            context.Check($"{recipeId} uses one Concentrated Goo", context.HasItem(recipe, GameForms.ConcentratedGoo, 1));
            context.Check($"{recipeId} uses one filled Black Soul Gem", context.HasItem(recipe, filledGem, 1));
            context.Check($"{recipeId} has exactly one condition, GooBelt_WardedRecipesUnlocked == 1",
                recipe.Conditions.Count == 1
                && recipe.Conditions[0] is ConditionFloat { CompareOperator: CompareOperator.EqualTo, ComparisonValue: 1 } condition
                && condition.Data is GetGlobalValueConditionData global
                && global.Global.Link.FormKey == unlocked?.FormKey);
        }
    }

    // Verifies one Warded texture set and its ARMA; returns the ARMA so the caller can check the ARMO link.
    private static ArmorAddon? VerifyWardedArt(VerificationContext context, WardedArt art)
    {
        var mod = context.Mod;
        var textureSet = mod.TextureSets.SingleOrDefault(candidate => candidate.EditorID == art.TextureSetEditorId);
        var armature = mod.ArmorAddons.SingleOrDefault(candidate => candidate.EditorID == art.ArmatureEditorId);
        context.Check($"{art.Label} texture set exists", textureSet is not null);
        context.Check($"{art.Label} armature exists", armature is not null);
        if (textureSet is not null)
        {
            context.Check($"{art.Label} texture set uses fixed FormID", textureSet.FormKey == art.TextureSetId);
            context.Check($"{art.Label} texture-set flags", textureSet.Flags == (TextureSet.Flag)0);
            var actualPaths = new[]
            {
                textureSet.Diffuse?.GivenPath,
                textureSet.NormalOrGloss?.GivenPath,
                textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath,
                textureSet.Environment?.GivenPath,
            };
            foreach (var (label, expectedPath, actualPath) in new[] { "diffuse", "normal", "environment mask", "environment" }
                .Select((label, index) => (label, art.TexturePaths[index], actualPaths[index])))
            {
                context.Check($"{art.Label} {label} path", string.Equals(actualPath, expectedPath, StringComparison.Ordinal));
                context.Check($"{art.Label} {label} is relative to Textures (no textures\\ prefix, no forward slashes)",
                    actualPath is not null
                    && !actualPath.StartsWith("textures", StringComparison.OrdinalIgnoreCase)
                    && !actualPath.Contains('/'));
            }
        }

        if (armature is not null)
        {
            context.Check($"{art.Label} armature uses fixed FormID", armature.FormKey == art.ArmatureId);
            context.Check($"{art.Label} armature uses the DD mesh", armature.WorldModel?.Female?.File?.GivenPath == art.ArmatureModel);
            context.Check($"{art.Label} armature is female-only", armature.WorldModel?.Male?.File is null);
            context.Check($"{art.Label} armature has no SkinTexture", armature.SkinTexture?.Female is null && armature.SkinTexture?.Male is null);
            context.Check($"{art.Label} armature race", armature.Race.FormKey == GameForms.DefaultRace);
            context.Check($"{art.Label} armature additional races stay within known masters",
                armature.AdditionalRaces.All(race => GameForms.Masters.Contains(race.FormKey.ModKey)));
            context.Check($"{art.Label} armature keeps the source additional races", armature.AdditionalRaces.Count > 0);
            var alternates = armature.WorldModel?.Female?.AlternateTextures;
            context.Check($"{art.Label} armature alternate textures (name@index)",
                alternates is not null && alternates.Select(texture => $"{texture.Name}@{texture.Index}").OrderBy(name => name, StringComparer.Ordinal)
                    .SequenceEqual(art.AlternateTextures.OrderBy(name => name, StringComparer.Ordinal)));
            context.Check($"{art.Label} armature alternate textures all use the {art.Label} texture set",
                textureSet is not null && alternates is not null && alternates.All(texture => texture.NewTexture.FormKey == textureSet.FormKey));
        }

        return armature;
    }
}
