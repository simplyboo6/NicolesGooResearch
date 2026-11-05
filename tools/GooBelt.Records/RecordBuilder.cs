using System.Drawing;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Assets;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Skyrim.Assets;
using Noggog;

namespace GooBelt.Records;

internal static class RecordBuilder
{
    // Difficulty 255 disables lockpicking; accessibility 100 lets the wearer use the Soul Key.
    private const int SoulLock = 0x7FE400;

    private sealed record Variant(
        string Suffix,
        string Name,
        string Description,
        FormKey InventoryKey,
        FormKey RenderedKey);

    private static readonly Variant[] Variants =
    [
        new(
            "GooResistant",
            "Goo Resistant Chastity Belt",
            "A chastity belt with Goo worked into the metal, softening it and making it skin tight, stopping any goo from entering under the belt, blocking plugs and piercings.",
            FormIds.GooResistantInventory,
            FormIds.GooResistantRendered),
        new(
            "LesserWarding",
            "Belt of Lesser Warding",
            "A chastity belt with Goo worked into the metal, softening it and making it skin tight. It has absorbed the power of a warding charm, blocking plugs and piercings.",
            FormIds.LesserWardingInventory,
            FormIds.LesserWardingRendered),
        new(
            "GreaterWarding",
            "Belt of Warding (Greater)",
            "A chastity belt with Goo worked into the metal, softening it and making it skin tight. It has absorbed the power of a greater warding charm, blocking plugs and piercings.",
            FormIds.GreaterWardingInventory,
            FormIds.GreaterWardingRendered),
    ];

    public static SkyrimMod Build()
    {
        var mod = new SkyrimMod(GameForms.GooBelt, SkyrimRelease.SkyrimSE);

        var removalToken = mod.Keywords.AddNew();
        ((IMajorRecordInternal)removalToken).FormKey = FormIds.RemovalToken;
        removalToken.EditorID = "GooBelt_RemovalToken";
        removalToken.Color = Color.Black;

        var deviceKeyword = mod.Keywords.AddNew();
        ((IMajorRecordInternal)deviceKeyword).FormKey = FormIds.DeviceKeyword;
        deviceKeyword.EditorID = "GooBelt_DeviceKeyword";
        deviceKeyword.Color = Color.Black;

        var soulKey = mod.Keys.AddNew();
        ((IMajorRecordInternal)soulKey).FormKey = FormIds.SoulKey;
        soulKey.EditorID = "GooBelt_SoulKey";
        soulKey.Name = "Soul Key";
        soulKey.Model = new Model { File = GameForms.SoulKeyModel };
        soulKey.Value = 500;
        soulKey.Weight = 0f;
        soulKey.ObjectBounds = new ObjectBounds();

        var inventories = new Dictionary<string, Armor>(StringComparer.Ordinal);
        foreach (var variant in Variants)
        {
            var inventory = mod.Armors.AddNew();
            ((IMajorRecordInternal)inventory).FormKey = variant.InventoryKey;
            var rendered = mod.Armors.AddNew();
            ((IMajorRecordInternal)rendered).FormKey = variant.RenderedKey;

            BuildInventory(variant, inventory, rendered, removalToken.FormKey, deviceKeyword.FormKey, soulKey.FormKey);
            BuildRendered(variant, inventory, rendered, removalToken.FormKey, deviceKeyword.FormKey, soulKey.FormKey);
            inventories[variant.Suffix] = inventory;
        }

        BuildInitQuest(mod, FormIds.InitQuest, removalToken.FormKey);
        BuildBeltRecipe(mod, FormIds.BeltRecipe, inventories["GooResistant"]);

        // The TS/ARMA keep their fixed FormIDs; attach the rendered belts to the
        // custom ARMA after it is built.
        var latexTextureSet = BuildLatexTextureSet(mod);
        var latexArmature = BuildLatexArmature(mod, LoadSourceArmature(), latexTextureSet.FormKey);
        foreach (var rendered in mod.Armors.Where(armor => armor.EditorID?.EndsWith("_Rendered", StringComparison.Ordinal) == true))
        {
            rendered.Armature.Add(new FormLink<IArmorAddonGetter>(latexArmature.FormKey));
        }

        Phase2Records.Build(mod, inventories["GooResistant"], soulKey);

        // TES4's record FormID is always 0.  ModHeader.FormID is not the next
        // form ID; setting it to 0x80E made CK report a header/form-count mismatch.
        mod.ModHeader.FormID = 0;
        var ckSource = Environment.GetEnvironmentVariable("GOOBELT_CK_SOURCE");
        if (!string.IsNullOrWhiteSpace(ckSource))
        {
            CkMerge.Apply(mod, Path.GetFullPath(ckSource));
        }

        // Leave HEDR.NumRecords to Mutagen's writer; HeaderFix restores the
        // CK-saved count when a donor is present, otherwise adds TES4.
        return mod;
    }

    private static TextureSet BuildLatexTextureSet(SkyrimMod mod)
    {
        var textureSet = mod.TextureSets.AddNew();
        ((IMajorRecordInternal)textureSet).FormKey = FormIds.LatexTextureSet;
        textureSet.EditorID = "GooBelt_LatexBlackTS";
        textureSet.Flags = (TextureSet.Flag)0;
        textureSet.Diffuse = new AssetLink<SkyrimTextureAssetType>(GameForms.LatexDiffusePath);
        textureSet.NormalOrGloss = new AssetLink<SkyrimTextureAssetType>(GameForms.LatexNormalPath);
        textureSet.EnvironmentMaskOrSubsurfaceTint = new AssetLink<SkyrimTextureAssetType>(GameForms.LatexEnvironmentMaskPath);
        textureSet.Environment = new AssetLink<SkyrimTextureAssetType>(GameForms.LatexEnvironmentPath);
        return textureSet;
    }

    private static ArmorAddon LoadSourceArmature()
    {
        var path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), GameForms.DeviousExpansionSource));
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"DD Expansion source not found: {path}");
        }

        var expansion = SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE);
        return expansion.ArmorAddons.Single(addon => addon.FormKey == GameForms.BeltLatexBlackArmature);
    }

    private static ArmorAddon BuildLatexArmature(SkyrimMod mod, ArmorAddon source, FormKey textureSet)
    {
        // Copy every source field first (Model.Data, male/female containers, priority,
        // weight slider, etc.), then remap only the two alternate textures. Manual
        // field-by-field copies kept producing an ARMA that the game did not render.
        var armature = source.DeepCopy();
        ((IMajorRecordInternal)armature).FormKey = FormIds.LatexArmature;
        armature.EditorID = "GooBelt_LatexBlackAA";

        var sourceFemale = source.WorldModel?.Female
            ?? throw new InvalidOperationException("DD source ARMA has no female model");
        var female = armature.WorldModel?.Female
            ?? throw new InvalidOperationException("Copied ARMA has no female model");
        female.AlternateTextures = new ExtendedList<AlternateTexture>();
        foreach (var alternate in sourceFemale.AlternateTextures ?? new ExtendedList<AlternateTexture>())
        {
            female.AlternateTextures.Add(new AlternateTexture
            {
                Name = alternate.Name,
                Index = alternate.Index,
                NewTexture = new FormLink<ITextureSetGetter>(textureSet),
            });
        }

        mod.ArmorAddons.Add(armature);
        return armature;
    }

    private static void BuildInventory(
        Variant variant,
        Armor inventory,
        Armor rendered,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey)
    {
        SetArmorBase(
            inventory,
            $"GooBelt_{variant.Suffix}_Inventory",
            variant.Name,
            variant.Description,
            value: 250,
            weight: 1.5f,
            firstPersonFlags: (BipedObjectFlag)0);

        SetKeywords(
            inventory,
            GameForms.ArmorClothingKeyword,
            GameForms.VendorItemArmorKeyword,
            GameForms.SexLabNoStrip,
            GameForms.ZadInventoryDevice,
            GameForms.UdInventoryDevice,
            GameForms.ZadQuestItem,
            GameForms.ZadBlockGeneric,
            removalToken,
            deviceKeyword);

        var script = CreateScript("GooBelt_EquipScript");
        script.Properties.Add(ObjectProperty("deviceInventory", inventory.FormKey));
        script.Properties.Add(ObjectProperty("deviceRendered", rendered.FormKey));
        script.Properties.Add(ObjectProperty("zad_DeviousDevice", GameForms.ZadDeviousBelt));
        script.Properties.Add(ObjectProperty("libs", GameForms.DdLibsQuest));
        script.Properties.Add(StringProperty("deviceName", variant.Name));
        script.Properties.Add(ObjectProperty("deviceKey", soulKey));
        script.Properties.Add(IntProperty("NumberOfKeysNeeded", 1));
        script.Properties.Add(BoolProperty("DestroyOnRemove", false));
        script.Properties.Add(FloatProperty("KeyBreakChance", 0f));
        script.Properties.Add(FloatProperty("LockJamChance", 0f));
        script.Properties.Add(FloatProperty("LockAccessDifficulty", 0f));
        script.Properties.Add(FloatProperty("LockPickEscapeChance", 0f));

        inventory.VirtualMachineAdapter = CreateAdapter(script);
    }

    private static void BuildRendered(Variant variant, Armor inventory, Armor rendered, FormKey removalToken, FormKey deviceKeyword, FormKey soulKey)
    {
        SetArmorBase(
            rendered,
            $"GooBelt_{variant.Suffix}_Rendered",
            name: null,
            description: null,
            value: 275,
            weight: 5f,
            // DD belts occupy slot 49 (0x80000), not the vanilla body slot 32 (0x4).
            firstPersonFlags: (BipedObjectFlag)0x80000);

        SetKeywords(
            rendered,
            GameForms.ArmorClothingKeyword,
            GameForms.VendorItemArmorKeyword,
            GameForms.SexLabNoStrip,
            GameForms.ZadDeviousBelt,
            GameForms.ZadLockable,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
            GameForms.ZadPlugAnal,
            GameForms.ZadPlugVaginal,
            GameForms.ZadPiercingsVaginal,
            deviceKeyword);

        var script = CreateScript("GooBelt_BeltRenderScript");
        script.Properties.Add(ObjectProperty("deviceInventory", inventory.FormKey));
        script.Properties.Add(ObjectProperty("UD_DeviceKeyword", GameForms.ZadDeviousBelt));
        script.Properties.Add(ObjectProperty("RemovalToken", removalToken));
        script.Properties.Add(ObjectProperty("zad_deviceKey", soulKey));
        script.Properties.Add(IntListProperty("UD_LockList", SoulLock));
        script.Properties.Add(StringListProperty("UD_LockNameList", "Soul Lock"));
        script.Properties.Add(IntProperty("UD_Level", 1));
        script.Properties.Add(IntProperty("UD_Cooldown", 0));
        script.Properties.Add(FloatProperty("UD_CutChance", 0f));
        script.Properties.Add(FloatProperty("UD_ResistPhysical", 0f));
        script.Properties.Add(FloatProperty("UD_ResistMagicka", 0f));
        script.Properties.Add(FloatProperty("UD_base_stat_drain", 0f));
        script.Properties.Add(FloatProperty("UD_durability_damage_base", 0f));
        script.Properties.Add(IntProperty("UD_StruggleCritChance", 0));
        script.Properties.Add(FloatProperty("UD_StruggleCritDuration", 0f));
        script.Properties.Add(FloatProperty("UD_StruggleCritMul", 0f));

        rendered.VirtualMachineAdapter = CreateAdapter(script);
    }

    private static void BuildInitQuest(SkyrimMod mod, FormKey key, FormKey removalToken)
    {
        var quest = mod.Quests.AddNew();
        ((IMajorRecordInternal)quest).FormKey = key;
        quest.EditorID = "GooBelt_InitQuest";
        quest.QuestFormVersion = 0;
        quest.Name = "Goo Belt Init";
        quest.Flags = Quest.Flag.StartGameEnabled | Quest.Flag.RunOnce;
        quest.Priority = 0;

        var script = CreateScript("GooBelt_InitScript");
        script.Properties.Add(ObjectProperty("RemovalToken", removalToken));

        quest.VirtualMachineAdapter = new QuestAdapter { Version = 5, ObjectFormat = 2 };
        quest.VirtualMachineAdapter.Scripts.Add(script);
    }

    private static void BuildBeltRecipe(SkyrimMod mod, FormKey key, Armor createdBelt)
    {
        var recipe = mod.ConstructibleObjects.AddNew();
        ((IMajorRecordInternal)recipe).FormKey = key;
        recipe.EditorID = "GooBelt_Recipe_Belt";
        recipe.WorkbenchKeyword = new FormLinkNullable<IKeywordGetter>(GameForms.CraftingSmithingForge);
        recipe.CreatedObject = new FormLinkNullable<IConstructibleGetter>(createdBelt.FormKey);
        recipe.CreatedObjectCount = 1;
        recipe.Items = new ExtendedList<ContainerEntry>
        {
            ContainerEntry(GameForms.SteelBeltInventory, 1),
            ContainerEntry(GameForms.ConcentratedGoo, 1),
        };
    }

    private static void SetArmorBase(
        Armor armor,
        string editorId,
        string? name,
        string? description,
        uint value,
        float weight,
        BipedObjectFlag firstPersonFlags)
    {
        armor.EditorID = editorId;
        if (name is not null)
        {
            armor.Name = name;
        }

        if (description is not null)
        {
            armor.Description = description;
        }

        armor.ArmorRating = 0f;
        armor.Value = value;
        armor.Weight = weight;
        armor.BodyTemplate = new BodyTemplate
        {
            ArmorType = ArmorType.Clothing,
            FirstPersonFlags = firstPersonFlags,
        };
        armor.Race = new FormLinkNullable<IRaceGetter>(GameForms.DefaultRace);
        armor.ObjectBounds = new ObjectBounds();
        armor.WorldModel = new GenderedItem<ArmorModel?>(
            new ArmorModel { Model = new Model { File = GameForms.BeltModel } },
            new ArmorModel { Model = new Model { File = GameForms.BeltModel } });
    }

    private static void SetKeywords(Armor armor, params FormKey[] keywords)
    {
        armor.Keywords = new ExtendedList<IFormLinkGetter<IKeywordGetter>>();
        foreach (var keyword in keywords)
        {
            armor.Keywords.Add(new FormLink<IKeywordGetter>(keyword));
        }
    }

    private static VirtualMachineAdapter CreateAdapter(ScriptEntry script)
    {
        var adapter = new VirtualMachineAdapter { Version = 5, ObjectFormat = 2 };
        adapter.Scripts.Add(script);
        return adapter;
    }

    private static ScriptEntry CreateScript(string name) => new()
    {
        Name = name,
        Flags = ScriptEntry.Flag.Local,
    };

    private static ScriptObjectProperty ObjectProperty(string name, FormKey key) => new()
    {
        Name = name,
        Object = new FormLink<ISkyrimMajorRecordGetter>(key),
    };

    private static ScriptStringProperty StringProperty(string name, string value) => new()
    {
        Name = name,
        Data = value,
    };

    private static ScriptIntProperty IntProperty(string name, int value) => new()
    {
        Name = name,
        Data = value,
    };

    private static ScriptFloatProperty FloatProperty(string name, float value) => new()
    {
        Name = name,
        Data = value,
    };

    private static ScriptBoolProperty BoolProperty(string name, bool value) => new()
    {
        Name = name,
        Data = value,
    };

    private static ScriptIntListProperty IntListProperty(string name, int value) => new()
    {
        Name = name,
        Data = new ExtendedList<int> { value },
    };

    private static ScriptStringListProperty StringListProperty(string name, string value) => new()
    {
        Name = name,
        Data = new ExtendedList<string> { value },
    };

    private static ContainerEntry ContainerEntry(FormKey item, short count) => new()
    {
        Item = new ContainerItem
        {
            Item = new FormLink<IItemGetter>(item),
            Count = count,
        },
    };
}
