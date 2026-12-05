using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Assets;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Skyrim.Assets;
using Noggog;

namespace GooBelt.Records;

internal static partial class Items
{
    /// <summary>UD lock-list entry (UD_LockList value, not a FormID) for the Soul Lock.</summary>
    internal const int SoulLock = 0x7FE400;

    /// <summary>
    /// The engine Quest Item record flag (UESP record flags). The vanilla jail's RemoveAllItems call leaves
    /// quest-flagged items on the player (it uses the default abRemoveQuestItems=false); DD's zad_QuestItem
    /// keyword alone does not stop the jail. A modded jail that passes abRemoveQuestItems=true or calls
    /// RemoveItem directly is not covered by the flag, which is why GooBelt_EquipScript's move-back remains.
    /// Nicole's dedicated pairs are excluded: the jail only strips the player.
    /// </summary>
    internal const int QuestItemFlag = 0x400;

    private sealed record DevicePair(Armor Inventory, Armor Rendered);

    private static DevicePair BuildDevice(
        SkyrimMod mod,
        DeviceSpec spec,
        IArmorGetter? sourceInventory)
    {
        var inventory = mod.Armors.AddNew().WithFormKey(spec.InventoryKey);
        var rendered = mod.Armors.AddNew().WithFormKey(spec.RenderedKey);

        BuildInventory(spec, inventory, rendered);
        BuildRendered(spec, inventory, rendered);

        // The engine Quest Item flag keeps the vanilla jail from stripping the device; DD's zad_QuestItem
        // keyword alone does not (see QuestItemFlag).
        if (!spec.NicoleOnly)
        {
            inventory.MajorRecordFlagsRaw |= QuestItemFlag;
            rendered.MajorRecordFlagsRaw |= QuestItemFlag;
        }

        if (spec.Enchantment is { } enchantment)
        {
            rendered.ObjectEffect = new FormLinkNullable<IObjectEffectGetter>(enchantment);
        }

        // The inventory preview and dropped item use the ARMO world model. Like DD's own Lustrous
        // inventory items, point it at DD's mesh and retexture it with ARMO alternate textures,
        // rather than shipping a patched NIF. Rendered armors get the same model as they share the
        // ground model with the inventory item.
        // A null source is the invisible binding: no model at all.
        if (sourceInventory is not null)
        {
            if (spec.TextureSetKey is { } textureSet)
            {
                inventory.WorldModel = BuildWorldModel(sourceInventory, textureSet);
                rendered.WorldModel = BuildWorldModel(sourceInventory, textureSet);
            }
            else
            {
                // No texture set (Soul-Goo set): DD's world model is used exactly as it is.
                inventory.WorldModel = CopyWorldModel(sourceInventory);
                rendered.WorldModel = CopyWorldModel(sourceInventory);
            }
        }

        return new DevicePair(inventory, rendered);
    }

    // The script property of each quest lock's flag, and of the quest it links (the suit lock links none).
    private static readonly (QuestLock Lock, string Flag, string? QuestProperty)[] QuestLockProperties =
    [
        (QuestLock.Evolution, "ObeysEvolutionLock", "EvolutionQuest"),
        (QuestLock.PureGooBelt, "ObeysPureGooLock", "PureGooQuest"),
        (QuestLock.PureGooSuit, "ObeysPureGooSuitLock", null),
    ];

    // Links the DD ArmorAddons a device's rendered armor wears. The hoods link our slot-adjusted copies of DD's instead (SoulGooHoodArmature).
    private static void LinkArmatures(DevicePair device, DeviceSpec spec, IEnumerable<FormKey> armatures)
    {
        foreach (var armature in armatures)
        {
            var linked = spec.Kind == DeviceCatalog.SoulGooHoodKind ? SoulGooHoodArmature(armature) : armature;
            device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(linked));
        }
    }

    private static GenderedItem<ArmorModel?> CopyWorldModel(IArmorGetter source) =>
        new(source.WorldModel?.Male?.DeepCopy(), source.WorldModel?.Female?.DeepCopy());

    private static GenderedItem<ArmorModel?> BuildWorldModel(IArmorGetter source, FormKey textureSet)
    {
        var sourceMale = source.WorldModel?.Male?.Model;
        var sourceFemale = source.WorldModel?.Female?.Model;
        var male = sourceMale ?? sourceFemale;
        var female = sourceFemale ?? sourceMale;
        var path = (female?.File.GivenPath)
            ?? throw new InvalidOperationException($"DD source armor {source.FormKey} has no world model path");

        // A gender with no entries borrows the other's, so a dropped item is correct for both.
        var maleEntries = sourceMale?.AlternateTextures is { Count: > 0 } ? sourceMale.AlternateTextures : sourceFemale?.AlternateTextures;
        var femaleEntries = sourceFemale?.AlternateTextures is { Count: > 0 } ? sourceFemale.AlternateTextures : sourceMale?.AlternateTextures;
        if (maleEntries is not { Count: > 0 } || femaleEntries is not { Count: > 0 })
        {
            throw new InvalidOperationException($"DD source armor {source.FormKey} has no world-model alternate textures");
        }

        return new GenderedItem<ArmorModel?>(
            new ArmorModel { Model = CopyModel(male?.File.GivenPath ?? path, maleEntries, textureSet) },
            new ArmorModel { Model = CopyModel(path, femaleEntries, textureSet) });
    }

    private static Model CopyModel(string path, IReadOnlyList<IAlternateTextureGetter> entries, FormKey textureSet)
    {
        var model = new Model { File = path, AlternateTextures = new ExtendedList<AlternateTexture>() };
        foreach (var entry in entries)
        {
            model.AlternateTextures.Add(new AlternateTexture
            {
                Name = entry.Name,
                Index = entry.Index,
                NewTexture = new FormLink<ITextureSetGetter>(textureSet),
            });
        }

        return model;
    }

    private static TextureSet BuildTextureSet(
        SkyrimMod mod,
        FormKey formKey,
        string editorId,
        string diffusePath,
        string normalPath,
        string environmentMaskPath,
        string environmentPath)
    {
        var textureSet = mod.TextureSets.AddNew().WithFormKey(formKey);
        textureSet.EditorID = editorId;
        textureSet.Flags = (TextureSet.Flag)0;
        textureSet.Diffuse = new AssetLink<SkyrimTextureAssetType>(diffusePath);
        textureSet.NormalOrGloss = new AssetLink<SkyrimTextureAssetType>(normalPath);
        textureSet.EnvironmentMaskOrSubsurfaceTint = new AssetLink<SkyrimTextureAssetType>(environmentMaskPath);
        textureSet.Environment = new AssetLink<SkyrimTextureAssetType>(environmentPath);
        return textureSet;
    }

    // Deep-copies the DD source ARMA (hand-built ARMAs did not render in game) and remaps only
    // its alternate textures onto the given texture set.
    private static ArmorAddon BuildArmature(SkyrimMod mod, ArmorAddon source, FormKey formKey, string editorId, FormKey textureSet)
    {
        var armature = source.DeepCopy();
        armature.WithFormKey(formKey);
        armature.EditorID = editorId;

        var sourceFemale = source.WorldModel?.Female
            ?? throw new InvalidOperationException($"DD source ARMA for {editorId} has no female model");
        var female = armature.WorldModel?.Female
            ?? throw new InvalidOperationException($"Copied ARMA {editorId} has no female model");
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

    // Deep-copies the DD source ARMA unchanged except for its biped flags: the extra slots are added and the removed ones cleared.
    private static ArmorAddon CopyArmature(
        SkyrimMod mod,
        ArmorAddon source,
        FormKey formKey,
        string editorId,
        BipedObjectFlag extraSlots,
        BipedObjectFlag removedSlots)
    {
        var armature = source.DeepCopy();
        armature.WithFormKey(formKey);
        armature.EditorID = editorId;
        var bodyTemplate = armature.BodyTemplate
            ?? throw new InvalidOperationException($"DD source ARMA for {editorId} has no body template");
        bodyTemplate.FirstPersonFlags = (bodyTemplate.FirstPersonFlags | extraSlots) & ~removedSlots;
        mod.ArmorAddons.Add(armature);
        return armature;
    }

    private static void BuildInventory(DeviceSpec spec, Armor inventory, Armor rendered)
    {
        var kind = spec.Kind;
        SetArmorBase(
            inventory,
            $"{spec.EditorIdPrefix}_Inventory",
            spec.Nameless ? null : spec.Name,
            // The armored pieces have no description: a DESC may replace the enchantment text on the item card (reasoned,
            // unverified).
            spec.Nameless || string.IsNullOrEmpty(spec.Description) ? null : spec.Description,
            value: 250,
            weight: spec.Weightless ? 0f : (spec.Armour?.Weight ?? 1.5f),
            firstPersonFlags: (BipedObjectFlag)0,
            armorType: spec.Armour?.Type ?? ArmorType.Clothing,
            // Shown on the item card only: the game ignores the rating of a slotless record (verified in game), so it
            // never double-counts with the rendered record, which carries the counted rating.
            armorRating: spec.Armour?.Rating ?? 0f);

        // DD equips the inventory item as well as the rendered one while the device is locked (zadEquipScript.psc
        // 232-235), so an enchantment on the inventory item applies while worn. The enchanter only offers enchantments
        // whose worn-restriction keyword list matches the item, hence the slot keyword in place of the disallow keyword.
        FormKey[] enchantKeywords = spec.EnchantSlotKeyword is { } slotKeyword
            ? (spec.Armour is { } armour ? [slotKeyword, armour.ClassKeyword] : [slotKeyword])
            : [GameForms.MagicDisallowEnchanting];
        SetKeywords(
            inventory,
            [
                .. enchantKeywords,
                GameForms.VendorNoSale,
                GameForms.SexLabNoStrip,
                GameForms.ZadInventoryDevice,
                GameForms.UdInventoryDevice,
                GameForms.ZadQuestItem,
                GameForms.ZadBlockGeneric,
                FormIds.RemovalToken,
                FormIds.DeviceKeyword,
            ]);

        var script = BuildHelpers.Script(kind.EquipScript);
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceRendered", rendered.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("zad_DeviousDevice", kind.DeviousKeyword));
        script.Properties.Add(BuildHelpers.ObjectProperty("libs", GameForms.DdLibsQuest));
        script.Properties.Add(BuildHelpers.StringProperty("deviceName", spec.Name));
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceKey", FormIds.SoulKey));
        if (spec.HideOnEquipKeyword is { } hideOnEquip)
        {
            script.Properties.Add(BuildHelpers.ObjectProperty("HideOnEquipKeyword", hideOnEquip));
        }

        script.Properties.Add(BuildHelpers.IntProperty("NumberOfKeysNeeded", 1));
        script.Properties.Add(BuildHelpers.BoolProperty("DestroyOnRemove", spec.DestroyOnRemove));
        if (spec.RequiresBondageMode)
        {
            script.Properties.Add(BuildHelpers.BoolProperty("RequiresBondageMode", true));
        }

        script.Properties.Add(BuildHelpers.FloatProperty("KeyBreakChance", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockJamChance", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockAccessDifficulty", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockPickEscapeChance", 0f));
        if (spec.HasGooProtectionQuest)
        {
            script.Properties.Add(BuildHelpers.ObjectProperty("GooProtectionQuest", FormIds.GooProtectionQuest));
        }

        if (spec.IsWarded && kind.WardedLockoutKeywords.Length > 0)
        {
            script.Properties.Add(BuildHelpers.ObjectProperty("WardedMonitor", FormIds.WardedMonitor));
            script.Properties.Add(BuildHelpers.ObjectListProperty("WardedLockoutKeywords", kind.WardedLockoutKeywords));
        }

        inventory.VirtualMachineAdapter = BuildHelpers.Adapter(script);
    }

    private static void BuildRendered(DeviceSpec spec, Armor inventory, Armor rendered)
    {
        var kind = spec.Kind;
        // The armored pieces carry their armor stats here: the game ignores the rating of the slotless inventory record
        // (verified in game), and only slotted worn armor counts. The class and slot keywords let perks that test
        // item keywords or worn keywords (Juggernaut, Agile Defender, Matching Set, Well Fitted, Custom Fit) see the piece. It
        // keeps MagicDisallowEnchanting, so the enchanter lists only the inventory record. The rendered weight is 0 for
        // an armored piece (the inventory record carries the weight) or a Weightless device (both records 0); a plain
        // non-armored device keeps its 5-weight rendered record.
        SetArmorBase(
            rendered,
            $"{spec.EditorIdPrefix}_Rendered",
            name: null,
            description: null,
            value: 275,
            weight: spec.Weightless ? 0f : (spec.Armour is null ? 5f : 0f),
            firstPersonFlags: kind.RenderedSlot,
            armorType: spec.Armour?.Type ?? ArmorType.Clothing,
            armorRating: spec.Armour?.Rating ?? 0f);

        FormKey[] armourKeywords = spec.Armour is { } armour && spec.EnchantSlotKeyword is { } slotKeyword
            // The vanilla Matching Set perks count a material keyword on worn apparel, and the rendered record is the counted
            // armor. The inventory record has none, so the material cannot be double-counted or affect enchanting.
            ? [armour.ClassKeyword, armour.MaterialKeyword, slotKeyword]
            : [];
        SetKeywords(
            rendered,
            [
                GameForms.MagicDisallowEnchanting,
                GameForms.VendorNoSale,
                GameForms.SexLabNoStrip,
                .. armourKeywords,
                .. kind.RenderedKeywords,
                FormIds.DeviceKeyword,
            ]);

        var script = BuildHelpers.Script(kind.RenderScript);
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("UD_DeviceKeyword", kind.DeviousKeyword));
        script.Properties.Add(BuildHelpers.ObjectProperty("RemovalToken", FormIds.RemovalToken));
        script.Properties.Add(BuildHelpers.ObjectProperty("zad_deviceKey", FormIds.SoulKey));
        if (!spec.NoLocks)
        {
            script.Properties.Add(BuildHelpers.IntListProperty("UD_LockList", SoulLock));
            script.Properties.Add(BuildHelpers.StringListProperty("UD_LockNameList", "Soul Lock"));
        }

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

        if (spec.ObeysWardedLockout)
        {
            script.Properties.Add(BuildHelpers.BoolProperty("ObeysWardedLockout", true));
        }

        if (spec.ObeysAutonomousLock)
        {
            script.Properties.Add(BuildHelpers.BoolProperty("ObeysAutonomousLock", true));
        }

        if (spec.IsWarded)
        {
            // The Special menu and its duration picker; the monitor is looked up at runtime, so no link to it.
            script.Properties.Add(BuildHelpers.BoolProperty("HasWardedMenu", true));
            script.Properties.Add(BuildHelpers.ObjectProperty("UD_SpecialMenuInteraction", FormIds.WardedSpecialMsg));
            script.Properties.Add(BuildHelpers.ObjectProperty("UD_SpecialMenuInteractionWH", FormIds.WardedSpecialMsg));
            script.Properties.Add(BuildHelpers.ObjectProperty("WardedLockoutMsg", FormIds.WardedLockoutMsg));
        }

        if (spec.SpecialMenu is { } specialMenu)
        {
            script.Properties.Add(BuildHelpers.ObjectProperty("UD_SpecialMenuInteraction", specialMenu));
            script.Properties.Add(BuildHelpers.ObjectProperty("UD_SpecialMenuInteractionWH", specialMenu));
        }

        if (!spec.KeyUnlockable)
        {
            script.Properties.Add(BuildHelpers.BoolProperty("KeyUnlockable", false));
        }

        if (spec.BondageType is { } bondageType)
        {
            script.Properties.Add(BuildHelpers.StringProperty("BondageType", bondageType));
            if (spec.Nameless)
            {
                script.Properties.Add(BuildHelpers.StringProperty("DisplayName", spec.Name));
            }
        }

        if (spec.TiesArms)
        {
            script.Properties.Add(BuildHelpers.BoolProperty("TiesArms", true));
        }

        // Fixed order: the seals' properties are written in QuestLock order, each flag before its quest.
        foreach (var (questLock, flag, questProperty) in QuestLockProperties)
        {
            if (spec.QuestSeals?.SingleOrDefault(seal => seal.Lock == questLock) is not { } seal)
            {
                continue;
            }

            script.Properties.Add(BuildHelpers.BoolProperty(flag, true));
            if (seal.Quest is { } quest && questProperty is not null)
            {
                script.Properties.Add(BuildHelpers.ObjectProperty(questProperty, quest));
            }
        }

        if (spec.NicoleOnly)
        {
            script.Properties.Add(BuildHelpers.BoolProperty("NicoleOnly", true));
        }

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
        ArmorType armorType = ArmorType.Clothing,
        float armorRating = 0f)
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

        armor.ArmorRating = armorRating;
        armor.Value = value;
        armor.Weight = weight;
        armor.BodyTemplate = new BodyTemplate
        {
            ArmorType = armorType,
            FirstPersonFlags = firstPersonFlags,
        };
        armor.Race = new FormLinkNullable<IRaceGetter>(GameForms.DefaultRace);
        armor.ObjectBounds = new ObjectBounds();
    }

    private static void SetKeywords(Armor armor, params FormKey[] keywords)
    {
        armor.Keywords = new ExtendedList<IFormLinkGetter<IKeywordGetter>>();
        foreach (var keyword in keywords)
        {
            armor.Keywords.Add(new FormLink<IKeywordGetter>(keyword));
        }
    }
}
