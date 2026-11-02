using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using System.Text;

namespace GooBelt.Records;

internal static class EspVerifier
{
    private sealed record Variant(string Suffix, string Name);

    private static readonly Variant[] Variants =
    [
        new("GooResistant", "Goo Resistant Chastity Belt"),
        new("LesserWarding", "Belt of Lesser Warding"),
        new("GreaterWarding", "Belt of Warding (Greater)"),
    ];

    public static (int Checks, IReadOnlyList<string> Failures) Verify(string path)
    {
        var mod = SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE);
        var failures = new List<string>();
        var checks = 0;

        void Check(string description, bool condition)
        {
            checks++;
            if (!condition)
            {
                failures.Add(description);
            }
        }

        var masters = mod.ModHeader.MasterReferences.Select(reference => reference.Master).ToList();
        foreach (var expected in GameForms.Masters)
        {
            Check($"master {expected} is present", masters.Contains(expected));
        }

        Check("Skyrim.esm appears exactly once", masters.Count(master => master == GameForms.Skyrim) == 1);
        Check("masters are in load order", masters.SequenceEqual(GameForms.Masters));
        Check("six armor records", mod.Armors.Count == 6);
        Check("one armor addon record", mod.ArmorAddons.Count == 1);
        Check("one texture set record", mod.TextureSets.Count == 1);
        Check("no DD 000D62 override", mod.TextureSets.All(textureSet => textureSet.FormKey != new FormKey(GameForms.DeviousExpansion, 0x000D62)));
        Check("two keyword records", mod.Keywords.Count == 2);
        Check("one key record", mod.Keys.Count == 1);
        Check("one quest record", mod.Quests.Count == 1);
        Check("two constructible object records", mod.ConstructibleObjects.Count == 2);
        Check("header form version is 1.71", mod.ModHeader.Stats.Version == 1.71f);

        var removalToken = mod.Keywords.SingleOrDefault(keyword => keyword.EditorID == "GooBelt_RemovalToken");
        var deviceKeyword = mod.Keywords.SingleOrDefault(keyword => keyword.EditorID == "GooBelt_DeviceKeyword");
        var soulKey = mod.Keys.SingleOrDefault(key => key.EditorID == "GooBelt_SoulKey");
        Check("GooBelt_RemovalToken exists", removalToken is not null);
        Check("GooBelt_DeviceKeyword exists", deviceKeyword is not null);
        Check("GooBelt_SoulKey exists", soulKey is not null);
        Check("Soul Key name", soulKey?.Name?.String == "Soul Key");
        Check("Soul Key model", soulKey?.Model?.File == GameForms.SoulKeyModel);

        if (removalToken is null || deviceKeyword is null || soulKey is null)
        {
            return (checks, failures);
        }

        var latexTextureSet = mod.TextureSets.SingleOrDefault();
        VerifyLatexAssets(mod, latexTextureSet, Check);
        var latexArmature = mod.ArmorAddons.SingleOrDefault(addon => addon.EditorID == "GooBelt_LatexBlackAA");
        VerifyLatexArmature(latexArmature, latexTextureSet, Check);
        Check("serialized ARMA model path includes Meshes/",
            File.ReadAllBytes(path).AsSpan().IndexOf(Encoding.UTF8.GetBytes(GameForms.LatexBeltModel)) >= 0);

        foreach (var variant in Variants)
        {
            VerifyVariant(mod, variant, latexArmature?.FormKey, removalToken.FormKey, deviceKeyword.FormKey, soulKey.FormKey, Check);
        }

        VerifyInitQuest(mod, removalToken.FormKey, Check);

        var soulKeyRecipe = mod.ConstructibleObjects.SingleOrDefault(recipe => recipe.EditorID == "GooBelt_Recipe_SoulKey");
        var beltRecipe = mod.ConstructibleObjects.SingleOrDefault(recipe => recipe.EditorID == "GooBelt_Recipe_Belt");
        Check("GooBelt_Recipe_Belt exists", beltRecipe is not null);
        Check("GooBelt_Recipe_SoulKey exists", soulKeyRecipe is not null);

        var gooResistant = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Inventory");
        if (beltRecipe is not null && gooResistant is not null)
        {
            Check("belt recipe creates the GooResistant belt", beltRecipe.CreatedObject.FormKey == gooResistant.FormKey);
            Check("belt recipe workbench is the forge", beltRecipe.WorkbenchKeyword.FormKey == GameForms.CraftingSmithingForge);
            Check("belt recipe creates one item", beltRecipe.CreatedObjectCount == 1);
            Check("belt recipe has two ingredients", beltRecipe.Items?.Count == 2);
            Check("belt recipe uses one Steel Chastity Belt", HasItem(beltRecipe, GameForms.SteelBeltInventory, 1));
            Check("belt recipe uses one Concentrated Goo", HasItem(beltRecipe, GameForms.ConcentratedGoo, 1));
        }

        if (soulKeyRecipe is not null)
        {
            Check("Soul Key recipe creates the Soul Key", soulKeyRecipe.CreatedObject.FormKey == soulKey.FormKey);
            Check("Soul Key recipe workbench is the forge", soulKeyRecipe.WorkbenchKeyword.FormKey == GameForms.CraftingSmithingForge);
            Check("Soul Key recipe creates one item", soulKeyRecipe.CreatedObjectCount == 1);
            Check("Soul Key recipe has two ingredients", soulKeyRecipe.Items?.Count == 2);
            Check("Soul Key recipe uses one Black Soul Gem", HasItem(soulKeyRecipe, GameForms.BlackSoulGem, 1));
            Check("Soul Key recipe uses one Iron Ingot", HasItem(soulKeyRecipe, GameForms.IronIngot, 1));
        }

        return (checks, failures);
    }

    private static void VerifyLatexAssets(SkyrimMod mod, TextureSet? textureSet, Action<string, bool> check)
    {
        check("texture set exists", textureSet is not null);
        if (textureSet is null)
        {
            return;
        }

        check("texture set is not the DD 000D62 override", textureSet.FormKey != new FormKey(GameForms.DeviousExpansion, 0x000D62));
        check("texture set editor id", textureSet.EditorID == "GooBelt_LatexBlackTS");
        check("latex texture-set flags", textureSet.Flags == (TextureSet.Flag)0);
        check("latex diffuse path", string.Equals(textureSet.Diffuse?.GivenPath, GameForms.LatexDiffusePath, StringComparison.Ordinal));
        check("latex normal path", string.Equals(textureSet.NormalOrGloss?.GivenPath, GameForms.LatexNormalPath, StringComparison.Ordinal));
        check("latex environment mask path", string.Equals(textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath, GameForms.LatexEnvironmentMaskPath, StringComparison.Ordinal));
        check("latex environment path", string.Equals(textureSet.Environment?.GivenPath, GameForms.LatexEnvironmentPath, StringComparison.Ordinal));
        foreach (var (label, path) in new[]
        {
            ("diffuse", textureSet.Diffuse?.GivenPath),
            ("normal", textureSet.NormalOrGloss?.GivenPath),
            ("environment mask", textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath),
            ("environment", textureSet.Environment?.GivenPath),
        })
        {
            check($"latex {label} is relative to Textures (no textures\\ prefix, no forward slashes)",
                path is not null
                && !path.StartsWith("textures", StringComparison.OrdinalIgnoreCase)
                && !path.Contains('/'));
        }
    }

    private static void VerifyLatexArmature(ArmorAddon? armature, TextureSet? textureSet, Action<string, bool> check)
    {
        check("custom latex armature exists", armature is not null);
        if (armature is null || textureSet is null)
        {
            return;
        }

        check("custom latex armature editor id", armature.EditorID == "GooBelt_LatexBlackAA");
        check("custom latex armature uses DD padded belt mesh", armature.WorldModel?.Female?.File?.GivenPath == GameForms.LatexBeltModel);
        check("custom latex armature is female-only", armature.WorldModel?.Male?.File is null);
        check("custom latex armature has no SkinTexture", armature.SkinTexture?.Female is null && armature.SkinTexture?.Male is null);
        check("custom latex armature race", armature.Race.FormKey == GameForms.DefaultRace);
        check("custom latex armature slots", armature.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x480000);
        check("custom latex armature copies source Model.Data",
            armature.WorldModel?.Female?.Data is { Length: 12 } data
            && data.SequenceEqual(new byte[] { 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }));

        var alternateTextures = armature.WorldModel?.Female?.AlternateTextures;
        check("custom latex armature has two alternate textures", alternateTextures is { Count: 2 });
        if (alternateTextures is { Count: 2 })
        {
            var first = alternateTextures.SingleOrDefault(texture => texture.Name == "beltPadded:1");
            var second = alternateTextures.SingleOrDefault(texture => texture.Name == "beltPadded:2");
            check("custom latex armature beltPadded:1 index", first?.Index == 1);
            check("custom latex armature beltPadded:2 index", second?.Index == 0);
            check("custom latex armature beltPadded:1 texture set", first?.NewTexture.FormKey == textureSet.FormKey);
            check("custom latex armature beltPadded:2 texture set", second?.NewTexture.FormKey == textureSet.FormKey);
        }
    }

    private static void VerifyVariant(
        SkyrimMod mod,
        Variant variant,
        FormKey? latexArmature,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey,
        Action<string, bool> check)
    {
        var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"GooBelt_{variant.Suffix}_Inventory");
        var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"GooBelt_{variant.Suffix}_Rendered");

        check($"{variant.Suffix}: inventory exists", inventory is not null);
        check($"{variant.Suffix}: rendered exists", rendered is not null);
        if (inventory is null || rendered is null)
        {
            return;
        }

        check($"{variant.Suffix}: inventory name", inventory.Name?.String == variant.Name);
        check($"{variant.Suffix}: inventory body slot", inventory.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0);
        check($"{variant.Suffix}: rendered body slot", rendered.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x80000);
        check($"{variant.Suffix}: rendered armature", latexArmature is not null && rendered.Armature is { Count: 1 } && rendered.Armature[0].FormKey == latexArmature.Value);

        foreach (var keyword in InventoryKeywords(removalToken, deviceKeyword))
        {
            check($"{variant.Suffix}: inventory keyword {keyword}", HasKeyword(inventory, keyword));
        }

        foreach (var keyword in RenderedKeywords(deviceKeyword))
        {
            check($"{variant.Suffix}: rendered keyword {keyword}", HasKeyword(rendered, keyword));
        }

        var inventoryScript = Script(inventory, "GooBelt_EquipScript");
        check($"{variant.Suffix}: inventory VMAD script", inventoryScript is not null);
        if (inventoryScript is not null)
        {
            check($"{variant.Suffix}: deviceInventory link", ObjectProperty(inventoryScript, "deviceInventory") == inventory.FormKey);
            check($"{variant.Suffix}: deviceRendered link", ObjectProperty(inventoryScript, "deviceRendered") == rendered.FormKey);
            check($"{variant.Suffix}: zad_DeviousDevice link", ObjectProperty(inventoryScript, "zad_DeviousDevice") == GameForms.ZadDeviousBelt);
            check($"{variant.Suffix}: libs link", ObjectProperty(inventoryScript, "libs") == GameForms.DdLibsQuest);
            check($"{variant.Suffix}: deviceName", StringProperty(inventoryScript, "deviceName") == variant.Name);
            check($"{variant.Suffix}: deviceKey link", ObjectProperty(inventoryScript, "deviceKey") == soulKey);
            check($"{variant.Suffix}: NumberOfKeysNeeded", IntProperty(inventoryScript, "NumberOfKeysNeeded") == 1);
            check($"{variant.Suffix}: DestroyOnRemove", BoolProperty(inventoryScript, "DestroyOnRemove") == false);
            check($"{variant.Suffix}: KeyBreakChance", FloatProperty(inventoryScript, "KeyBreakChance") == 0f);
            check($"{variant.Suffix}: LockJamChance", FloatProperty(inventoryScript, "LockJamChance") == 0f);
            check($"{variant.Suffix}: LockAccessDifficulty", FloatProperty(inventoryScript, "LockAccessDifficulty") == 0f);
            check($"{variant.Suffix}: LockPickEscapeChance", FloatProperty(inventoryScript, "LockPickEscapeChance") == 0f);
        }

        var renderedScript = Script(rendered, "GooBelt_BeltRenderScript");
        check($"{variant.Suffix}: rendered VMAD script", renderedScript is not null);
        if (renderedScript is not null)
        {
            check($"{variant.Suffix}: rendered deviceInventory link", ObjectProperty(renderedScript, "deviceInventory") == inventory.FormKey);
            check($"{variant.Suffix}: rendered UD_DeviceKeyword", ObjectProperty(renderedScript, "UD_DeviceKeyword") == GameForms.ZadDeviousBelt);
            check($"{variant.Suffix}: rendered RemovalToken", ObjectProperty(renderedScript, "RemovalToken") == removalToken);
            check($"{variant.Suffix}: rendered zad_deviceKey", ObjectProperty(renderedScript, "zad_deviceKey") == soulKey);
            check($"{variant.Suffix}: one Soul Lock", IntListProperty(renderedScript, "UD_LockList")?.SequenceEqual([0x7FE400]) == true);
            check($"{variant.Suffix}: Soul Lock name", StringListProperty(renderedScript, "UD_LockNameList")?.SequenceEqual(["Soul Lock"]) == true);
            check($"{variant.Suffix}: UD_Level", IntProperty(renderedScript, "UD_Level") == 1);
            check($"{variant.Suffix}: UD_Cooldown", IntProperty(renderedScript, "UD_Cooldown") == 0);
            check($"{variant.Suffix}: UD_CutChance", FloatProperty(renderedScript, "UD_CutChance") == 0f);
            check($"{variant.Suffix}: UD_ResistPhysical", FloatProperty(renderedScript, "UD_ResistPhysical") == 0f);
            check($"{variant.Suffix}: UD_ResistMagicka", FloatProperty(renderedScript, "UD_ResistMagicka") == 0f);
            check($"{variant.Suffix}: UD_base_stat_drain", FloatProperty(renderedScript, "UD_base_stat_drain") == 0f);
            check($"{variant.Suffix}: UD_durability_damage_base", FloatProperty(renderedScript, "UD_durability_damage_base") == 0f);
            check($"{variant.Suffix}: UD_StruggleCritChance", IntProperty(renderedScript, "UD_StruggleCritChance") == 0);
            check($"{variant.Suffix}: UD_StruggleCritDuration", FloatProperty(renderedScript, "UD_StruggleCritDuration") == 0f);
            check($"{variant.Suffix}: UD_StruggleCritMul", FloatProperty(renderedScript, "UD_StruggleCritMul") == 0f);
        }
    }

    private static void VerifyInitQuest(SkyrimMod mod, FormKey removalToken, Action<string, bool> check)
    {
        var quest = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_InitQuest");
        check("GooBelt_InitQuest exists", quest is not null);
        if (quest is null)
        {
            return;
        }

        check("init quest is start-game enabled", quest.Flags.HasFlag(Quest.Flag.StartGameEnabled));
        check("init quest runs once", quest.Flags.HasFlag(Quest.Flag.RunOnce));

        var script = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_InitScript");
        check("init quest VMAD script", script is not null);
        check("init quest RemovalToken", script is not null && ObjectProperty(script, "RemovalToken") == removalToken);
    }

    private static FormKey[] InventoryKeywords(FormKey removalToken, FormKey deviceKeyword) =>
    [
        GameForms.ArmorClothingKeyword,
        GameForms.VendorItemArmorKeyword,
        GameForms.SexLabNoStrip,
        GameForms.ZadInventoryDevice,
        GameForms.UdInventoryDevice,
        GameForms.ZadQuestItem,
        GameForms.ZadBlockGeneric,
        removalToken,
        deviceKeyword,
    ];

    private static FormKey[] RenderedKeywords(FormKey deviceKeyword) =>
    [
        GameForms.ArmorClothingKeyword,
        GameForms.VendorItemArmorKeyword,
        GameForms.SexLabNoStrip,
        GameForms.ZadDeviousBelt,
        GameForms.ZadLockable,
        GameForms.UdUnforgivingDevice,
        GameForms.ZadPlugAnal,
        GameForms.ZadPlugVaginal,
        GameForms.ZadPiercingsVaginal,
        deviceKeyword,
    ];

    private static bool HasKeyword(Armor armor, FormKey keyword) =>
        armor.Keywords?.Any(candidate => candidate.FormKey == keyword) == true;

    private static ScriptEntry? Script(Armor armor, string name) =>
        armor.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == name);

    private static FormKey? ObjectProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptObjectProperty>().SingleOrDefault(property => property.Name == name)?.Object.FormKey;

    private static string? StringProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptStringProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    private static int? IntProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptIntProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    private static float? FloatProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptFloatProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    private static bool? BoolProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptBoolProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    private static IReadOnlyList<int>? IntListProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptIntListProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    private static IReadOnlyList<string>? StringListProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptStringListProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    private static bool HasItem(ConstructibleObject recipe, FormKey item, short count) =>
        recipe.Items?.Any(entry => entry.Item.Item.FormKey == item && entry.Item.Count == count) == true;
}
