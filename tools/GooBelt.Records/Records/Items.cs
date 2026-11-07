using System.Drawing;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Assets;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Skyrim.Assets;
using Noggog;

namespace GooBelt.Records;

internal static class BeltCatalog
{
    internal sealed record Variant(
        string Suffix,
        string Name,
        string Description,
        FormKey InventoryKey,
        FormKey RenderedKey);

    public static readonly Variant[] All =
    [
        new(
            "GooResistant",
            "Goo-Steel Chastity Belt",
            "A goo-steel chastity belt, softening the metal and making it skin tight, stopping any goo from entering under the belt, blocking plugs and piercings.",
            FormIds.GooResistantInventory,
            FormIds.GooResistantRendered),
        new(
            "LesserWarding",
            "Belt of Lesser Warding",
            "A goo-steel chastity belt, softening the metal and making it skin tight. It has absorbed the power of a warding charm, blocking plugs and piercings.",
            FormIds.LesserWardingInventory,
            FormIds.LesserWardingRendered),
        new(
            "GreaterWarding",
            "Belt of Warding (Greater)",
            "A goo-steel chastity belt, softening the metal and making it skin tight. It has absorbed the power of a greater warding charm, blocking plugs and piercings.",
            FormIds.GreaterWardingInventory,
            FormIds.GreaterWardingRendered),
    ];
}

internal static class Items
{
    // Difficulty 255 disables lockpicking; accessibility 100 lets the wearer use the Soul Key.
    private const int SoulLock = 0x7FE400;

    internal sealed record KeywordSet(Keyword RemovalToken, Keyword DeviceKeyword);

    internal sealed record BeltSet(
        Armor GooResistantInventory,
        Armor GooResistantRendered,
        Armor LesserWardingInventory,
        Armor LesserWardingRendered,
        Armor GreaterWardingInventory,
        Armor GreaterWardingRendered)
    {
        public IEnumerable<Armor> Rendered =>
            [GooResistantRendered, LesserWardingRendered, GreaterWardingRendered];
    }

    internal sealed record BraSet(Armor Inventory, Armor Rendered);

    public static KeywordSet BuildKeywords(SkyrimMod mod)
    {
        var removalToken = mod.Keywords.AddNew().WithFormKey(FormIds.RemovalToken);
        removalToken.EditorID = "GooBelt_RemovalToken";
        removalToken.Color = Color.Black;

        var deviceKeyword = mod.Keywords.AddNew().WithFormKey(FormIds.DeviceKeyword);
        deviceKeyword.EditorID = "GooBelt_DeviceKeyword";
        deviceKeyword.Color = Color.Black;

        return new KeywordSet(removalToken, deviceKeyword);
    }

    public static Key BuildSoulKey(SkyrimMod mod)
    {
        var soulKey = mod.Keys.AddNew().WithFormKey(FormIds.SoulKey);
        soulKey.EditorID = "GooBelt_SoulKey";
        soulKey.Name = "Soul Key";
        soulKey.Model = new Model { File = GameForms.SoulKeyModel };
        soulKey.Value = 500;
        soulKey.Weight = 0f;
        soulKey.ObjectBounds = new ObjectBounds();
        return soulKey;
    }

    public static BeltSet BuildBelts(SkyrimMod mod, KeywordSet keywords, Key soulKey)
    {
        var inventories = new Dictionary<string, Armor>(StringComparer.Ordinal);
        var rendered = new Dictionary<string, Armor>(StringComparer.Ordinal);
        foreach (var variant in BeltCatalog.All)
        {
            var inventory = mod.Armors.AddNew().WithFormKey(variant.InventoryKey);
            var renderedArmor = mod.Armors.AddNew().WithFormKey(variant.RenderedKey);

            BuildInventory(variant, inventory, renderedArmor, keywords.RemovalToken.FormKey, keywords.DeviceKeyword.FormKey, soulKey.FormKey);
            BuildRendered(variant, inventory, renderedArmor, keywords.RemovalToken.FormKey, keywords.DeviceKeyword.FormKey, soulKey.FormKey);
            inventories[variant.Suffix] = inventory;
            rendered[variant.Suffix] = renderedArmor;
        }

        return new BeltSet(
            inventories["GooResistant"],
            rendered["GooResistant"],
            inventories["LesserWarding"],
            rendered["LesserWarding"],
            inventories["GreaterWarding"],
            rendered["GreaterWarding"]);
    }

    public static void BuildLatexAssets(SkyrimMod mod, ArmorAddon sourceArmature, BeltSet belts)
    {
        var textureSet = BuildLatexTextureSet(mod);
        var latexArmature = BuildLatexArmature(mod, sourceArmature, textureSet.FormKey);
        foreach (var rendered in belts.Rendered)
        {
            rendered.Armature.Add(new FormLink<IArmorAddonGetter>(latexArmature.FormKey));
        }
    }

    public static BraSet BuildGooSteelBra(SkyrimMod mod, KeywordSet keywords, Key soulKey)
    {
        var inventory = mod.Armors.AddNew().WithFormKey(FormIds.GooSteelBraInventory);
        var rendered = mod.Armors.AddNew().WithFormKey(FormIds.GooSteelBraRendered);

        BuildBraInventory(inventory, rendered, keywords.RemovalToken.FormKey, keywords.DeviceKeyword.FormKey, soulKey.FormKey);
        BuildBraRendered(inventory, rendered, keywords.RemovalToken.FormKey, keywords.DeviceKeyword.FormKey, soulKey.FormKey);
        return new BraSet(inventory, rendered);
    }

    public static void BuildBraLatexAssets(SkyrimMod mod, ArmorAddon sourceArmature, BraSet bra)
    {
        var textureSet = BuildBraLatexTextureSet(mod);
        var latexArmature = BuildBraLatexArmature(mod, sourceArmature, textureSet.FormKey);
        bra.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(latexArmature.FormKey));
    }

    public static void BuildBraRecipe(SkyrimMod mod, Armor createdBra)
    {
        var recipe = mod.ConstructibleObjects.AddNew().WithFormKey(FormIds.BraRecipe);
        recipe.EditorID = "GooBelt_Recipe_Bra";
        recipe.WorkbenchKeyword = new FormLinkNullable<IKeywordGetter>(GameForms.CraftingSmithingForge);
        recipe.CreatedObject = new FormLinkNullable<IConstructibleGetter>(createdBra.FormKey);
        recipe.CreatedObjectCount = 1;
        recipe.Items = new ExtendedList<ContainerEntry>
        {
            BuildHelpers.ContainerEntry(GameForms.SteelBraInventory, 1),
            BuildHelpers.ContainerEntry(GameForms.ConcentratedGoo, 1),
        };
        AddUnlockCondition(recipe, FormIds.BraRecipeUnlocked);
    }

    public static Book BuildJournal(SkyrimMod mod)
    {
        var book = mod.Books.AddNew().WithFormKey(FormIds.Journal);
        book.EditorID = "GooBelt_Journal";
        book.Name = "Nicole's Journal";
        book.BookText = JournalText;
        book.Type = Book.BookType.BookOrTome;
        book.Model = new Model { File = GameForms.JournalModel };
        book.InventoryArt = new FormLinkNullable<IStaticGetter>(GameForms.JournalInventoryArt);
        book.Value = 5;
        book.Weight = 1f;
        book.ObjectBounds = new ObjectBounds();
        return book;
    }

    public static void BuildBeltRecipe(SkyrimMod mod, Armor createdBelt)
    {
        var recipe = mod.ConstructibleObjects.AddNew().WithFormKey(FormIds.BeltRecipe);
        recipe.EditorID = "GooBelt_Recipe_Belt";
        recipe.WorkbenchKeyword = new FormLinkNullable<IKeywordGetter>(GameForms.CraftingSmithingForge);
        recipe.CreatedObject = new FormLinkNullable<IConstructibleGetter>(createdBelt.FormKey);
        recipe.CreatedObjectCount = 1;
        recipe.Items = new ExtendedList<ContainerEntry>
        {
            BuildHelpers.ContainerEntry(GameForms.SteelBeltInventory, 1),
            BuildHelpers.ContainerEntry(GameForms.ConcentratedGoo, 1),
        };

        AddUnlockCondition(recipe, FormIds.BeltRecipeUnlocked);
    }

    private static void AddUnlockCondition(ConstructibleObject recipe, FormKey global)
    {
        var data = new GetGlobalValueConditionData();
        data.Global = new FormLinkOrIndex<IGlobalGetter>(data, global);
        recipe.Conditions.Add(new ConditionFloat
        {
            Data = data,
            CompareOperator = CompareOperator.EqualTo,
            ComparisonValue = 1,
        });
    }

    private static TextureSet BuildLatexTextureSet(SkyrimMod mod)
    {
        var textureSet = mod.TextureSets.AddNew().WithFormKey(FormIds.LatexTextureSet);
        textureSet.EditorID = "GooBelt_LatexBlackTS";
        textureSet.Flags = (TextureSet.Flag)0;
        textureSet.Diffuse = new AssetLink<SkyrimTextureAssetType>(GameForms.LatexDiffusePath);
        textureSet.NormalOrGloss = new AssetLink<SkyrimTextureAssetType>(GameForms.LatexNormalPath);
        textureSet.EnvironmentMaskOrSubsurfaceTint = new AssetLink<SkyrimTextureAssetType>(GameForms.LatexEnvironmentMaskPath);
        textureSet.Environment = new AssetLink<SkyrimTextureAssetType>(GameForms.LatexEnvironmentPath);
        return textureSet;
    }

    private static ArmorAddon BuildLatexArmature(SkyrimMod mod, ArmorAddon source, FormKey textureSet)
    {
        // Copy every source field first (Model.Data, male/female containers, priority,
        // weight slider, etc.), then remap only the two alternate textures. Manual
        // field-by-field copies kept producing an ARMA that the game did not render.
        var armature = source.DeepCopy();
        armature.WithFormKey(FormIds.LatexArmature);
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

    private static TextureSet BuildBraLatexTextureSet(SkyrimMod mod)
    {
        var textureSet = mod.TextureSets.AddNew().WithFormKey(FormIds.BraLatexTextureSet);
        textureSet.EditorID = "GooBelt_BraLatexBlackTS";
        textureSet.Flags = (TextureSet.Flag)0;
        textureSet.Diffuse = new AssetLink<SkyrimTextureAssetType>(GameForms.BraLatexDiffusePath);
        textureSet.NormalOrGloss = new AssetLink<SkyrimTextureAssetType>(GameForms.BraLatexNormalPath);
        textureSet.EnvironmentMaskOrSubsurfaceTint = new AssetLink<SkyrimTextureAssetType>(GameForms.BraLatexEnvironmentMaskPath);
        textureSet.Environment = new AssetLink<SkyrimTextureAssetType>(GameForms.LatexEnvironmentPath);
        return textureSet;
    }

    private static ArmorAddon BuildBraLatexArmature(SkyrimMod mod, ArmorAddon source, FormKey textureSet)
    {
        // The source is the female-only LS black bra ARMA, used only for its model and
        // braPadded alternate-texture slot; the texture set is the custom goo-steel atlas.
        var armature = source.DeepCopy();
        armature.WithFormKey(FormIds.BraLatexArmature);
        armature.EditorID = "GooBelt_BraLatexBlackAA";

        var sourceFemale = source.WorldModel?.Female
            ?? throw new InvalidOperationException("DD source bra ARMA has no female model");
        var female = armature.WorldModel?.Female
            ?? throw new InvalidOperationException("Copied bra ARMA has no female model");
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
        BeltCatalog.Variant variant,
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
            firstPersonFlags: (BipedObjectFlag)0,
            model: GameForms.BeltModel);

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

        var script = BuildHelpers.Script("GooBelt_EquipScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceRendered", rendered.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("zad_DeviousDevice", GameForms.ZadDeviousBelt));
        script.Properties.Add(BuildHelpers.ObjectProperty("libs", GameForms.DdLibsQuest));
        script.Properties.Add(BuildHelpers.StringProperty("deviceName", variant.Name));
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceKey", soulKey));
        script.Properties.Add(BuildHelpers.IntProperty("NumberOfKeysNeeded", 1));
        script.Properties.Add(BuildHelpers.BoolProperty("DestroyOnRemove", false));
        script.Properties.Add(BuildHelpers.FloatProperty("KeyBreakChance", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockJamChance", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockAccessDifficulty", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockPickEscapeChance", 0f));
        script.Properties.Add(BuildHelpers.ObjectProperty("GooProtectionQuest", FormIds.GooProtectionQuest));

        inventory.VirtualMachineAdapter = BuildHelpers.Adapter(script);
    }

    private static void BuildRendered(
        BeltCatalog.Variant variant,
        Armor inventory,
        Armor rendered,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey)
    {
        SetArmorBase(
            rendered,
            $"GooBelt_{variant.Suffix}_Rendered",
            name: null,
            description: null,
            value: 275,
            weight: 5f,
            // DD belts occupy slot 49 (0x80000), not the vanilla body slot 32 (0x4).
            firstPersonFlags: (BipedObjectFlag)0x80000,
            model: GameForms.BeltModel);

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

        var script = BuildHelpers.Script("GooBelt_BeltRenderScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("UD_DeviceKeyword", GameForms.ZadDeviousBelt));
        script.Properties.Add(BuildHelpers.ObjectProperty("RemovalToken", removalToken));
        script.Properties.Add(BuildHelpers.ObjectProperty("zad_deviceKey", soulKey));
        script.Properties.Add(BuildHelpers.IntListProperty("UD_LockList", SoulLock));
        script.Properties.Add(BuildHelpers.StringListProperty("UD_LockNameList", "Soul Lock"));
        script.Properties.Add(BuildHelpers.IntProperty("UD_Level", 1));
        script.Properties.Add(BuildHelpers.IntProperty("UD_Cooldown", 0));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_CutChance", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_ResistPhysical", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_ResistMagicka", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_base_stat_drain", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_durability_damage_base", 0f));
        script.Properties.Add(BuildHelpers.IntProperty("UD_StruggleCritChance", 0));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_StruggleCritDuration", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_StruggleCritMul", 0f));

        rendered.VirtualMachineAdapter = BuildHelpers.Adapter(script);
    }

    private static void BuildBraInventory(
        Armor inventory,
        Armor rendered,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey)
    {
        SetArmorBase(
            inventory,
            "GooBelt_GooSteelBra_Inventory",
            "Goo-Steel Chastity Bra",
            "A goo-steel chastity bra, softening the metal and making it skin tight, stopping any goo from entering under it and blocking nipple piercings.",
            value: 250,
            weight: 1.5f,
            firstPersonFlags: (BipedObjectFlag)0,
            model: GameForms.BraModel);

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

        var script = BuildHelpers.Script("GooBelt_EquipScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceRendered", rendered.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("zad_DeviousDevice", GameForms.ZadDeviousBra));
        script.Properties.Add(BuildHelpers.ObjectProperty("libs", GameForms.DdLibsQuest));
        script.Properties.Add(BuildHelpers.StringProperty("deviceName", "Goo-Steel Chastity Bra"));
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceKey", soulKey));
        script.Properties.Add(BuildHelpers.IntProperty("NumberOfKeysNeeded", 1));
        script.Properties.Add(BuildHelpers.BoolProperty("DestroyOnRemove", false));
        script.Properties.Add(BuildHelpers.FloatProperty("KeyBreakChance", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockJamChance", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockAccessDifficulty", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockPickEscapeChance", 0f));

        inventory.VirtualMachineAdapter = BuildHelpers.Adapter(script);
    }

    private static void BuildBraRendered(
        Armor inventory,
        Armor rendered,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey)
    {
        SetArmorBase(
            rendered,
            "GooBelt_GooSteelBra_Rendered",
            name: null,
            description: null,
            value: 275,
            weight: 5f,
            // DD bras occupy slot 56 (0x04000000).
            firstPersonFlags: (BipedObjectFlag)0x04000000,
            model: GameForms.BraModel);

        SetKeywords(
            rendered,
            GameForms.ArmorClothingKeyword,
            GameForms.VendorItemArmorKeyword,
            GameForms.SexLabNoStrip,
            GameForms.ZadDeviousBra,
            // UD's Abadon outfit/goo routes only check this keyword, and UD's bra filter allows
            // silent equips, so zad_DeviousBra alone does not stop them adding a nipple piercing.
            GameForms.ZadPiercingsNipple,
            GameForms.ZadLockable,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
            deviceKeyword);

        var script = BuildHelpers.Script("GooBelt_BraRenderScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("UD_DeviceKeyword", GameForms.ZadDeviousBra));
        script.Properties.Add(BuildHelpers.ObjectProperty("RemovalToken", removalToken));
        script.Properties.Add(BuildHelpers.ObjectProperty("zad_deviceKey", soulKey));
        script.Properties.Add(BuildHelpers.IntListProperty("UD_LockList", SoulLock));
        script.Properties.Add(BuildHelpers.StringListProperty("UD_LockNameList", "Soul Lock"));
        script.Properties.Add(BuildHelpers.IntProperty("UD_Level", 1));
        script.Properties.Add(BuildHelpers.IntProperty("UD_Cooldown", 0));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_CutChance", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_ResistPhysical", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_ResistMagicka", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_base_stat_drain", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_durability_damage_base", 0f));
        script.Properties.Add(BuildHelpers.IntProperty("UD_StruggleCritChance", 0));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_StruggleCritDuration", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("UD_StruggleCritMul", 0f));

        rendered.VirtualMachineAdapter = BuildHelpers.Adapter(script);
    }

    private static void SetArmorBase(
        Armor armor,
        string editorId,
        string? name,
        string? description,
        uint value,
        float weight,
        BipedObjectFlag firstPersonFlags,
        string model)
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
            new ArmorModel { Model = new Model { File = model } },
            new ArmorModel { Model = new Model { File = model } });
    }

    private static void SetKeywords(Armor armor, params FormKey[] keywords)
    {
        armor.Keywords = new ExtendedList<IFormLinkGetter<IKeywordGetter>>();
        foreach (var keyword in keywords)
        {
            armor.Keywords.Add(new FormLink<IKeywordGetter>(keyword));
        }
    }

    private const string JournalText =
        "17th of Last Seed, 4E 199\n\n" +
        "Me and Amelia have arrived at the ruins. It's perfect for our research, near Winterhold for " +
        "supplies and next to Yngol Barrow for a reliable source of goo. We'll start delving tomorrow.\n\n" +
        "18th of Last Seed, 4E 199\n\n" +
        "Our first delve went well and we've cleared out the Draugr for now, those bastards always come " +
        "back. We've located the goo traps and we now need to work on a vessel to safely transport it out " +
        "of the ruins.\n\n" +
        "19th of Last Seed, 4E 199\n\n" +
        "I don't even know what just happend. I've just managed to get out of the arm restraints. My " +
        "body's still wrapped in restraints and I can feel unwelcome intruders inside of me and see dried " +
        "blood on the catsuit locked onto me, Amelia's blood.\n\n" +
        "20th of Last Seed, 4E 199\n\n" +
        "Yesterday is still fresh and raw in my mind. I've been in a daze while escaping the rest of the " +
        "restraints but I'm finally free. They destroy themselves when removed. Good. I never want to see " +
        "them again.\n\n" +
        "27th of Last Seed, 4E 199\n\n" +
        "Today I went back in to fetch Amelia's lifeless body, the beautiful person I once knew is gone " +
        "from my life forever, all because of the goo. The containment vessel broke as it fell from her " +
        "shocked hands, splashing the dark substance all over both of our bodies, leaving us both " +
        "restrained and helpless as the Draugr moved towards us. We'd be too slow to escape with our legs " +
        "bound. Amelia looked at me pleading and gesturing as she could for me to go. She died so that I " +
        "could live.\n\n" +
        "28th of Last Seed, 4E 199\n\n" +
        "I've decided to continue with the research. I want to focus on making sure this doesn't happen to " +
        "anyone again. I feel like the goo is the key. I'm going to work on merging it into metal as a " +
        "first step to see the results. It feels right to try and merge it into a Chastity Belt first, it " +
        "will offer the most protection against the goos violation.\n\n" +
        "18th of Hearthfire, 4E 199\n\n" +
        "I've done it! I've figured out how to work the goo into a goo-steel alloy. Heating both together " +
        "and pouring the hot goo onto the hot metal caused the metal to have an almost rubbery texture to " +
        "it while still being as hard as steel. The goo-steel also forms a skin tight layer that I think " +
        "should block any additional goo from entering.\n\n" +
        "19th of Hearthfire, 4E 199\n\n" +
        "I'm off to gather more resources before I can test further, I should be back in a few days.";
}
