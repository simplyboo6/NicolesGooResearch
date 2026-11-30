using System.Text;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Expectations are written out here rather than read from DeviceCatalog so the verifier
// checks the generated ESP against an independent statement of the intended records.
internal sealed record DeviceExpectation(
    string Label,
    string EditorIdPrefix,
    string Model,
    string[] WorldAlternates,
    FormKey TextureSetId,
    FormKey DeviousKeyword,
    BipedObjectFlag RenderedSlot,
    string RenderScript,
    FormKey[] RenderedKeywords);

internal static class DeviceChecks
{
    // Shared by the bra and collar variants (Goo-Steel and Warded).
    internal static void VerifyDevice(
        VerificationContext context,
        DeviceExpectation expected,
        FormKey? armature,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey)
    {
        var mod = context.Mod;
        var label = expected.Label;
        var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{expected.EditorIdPrefix}_Inventory");
        var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{expected.EditorIdPrefix}_Rendered");
        context.Check($"{label} inventory exists", inventory is not null);
        context.Check($"{label} rendered exists", rendered is not null);
        if (inventory is null || rendered is null)
        {
            return;
        }

        context.Check($"{label} inventory has a name and description", !string.IsNullOrWhiteSpace(inventory.Name?.String) && !string.IsNullOrWhiteSpace(inventory.Description?.String));
        VerifyWorldModel(context, $"{label} inventory", inventory, expected.Model, expected.WorldAlternates, expected.TextureSetId);
        VerifyWorldModel(context, $"{label} rendered", rendered, expected.Model, expected.WorldAlternates, expected.TextureSetId);
        context.Check($"{label} inventory value and weight", inventory.Value == 250 && inventory.Weight == 1.5f);
        context.Check($"{label} rendered value and weight", rendered.Value == 275 && rendered.Weight == 5f);
        context.Check($"{label} inventory body slot", inventory.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0);
        context.Check($"{label} rendered body slot", rendered.BodyTemplate?.FirstPersonFlags == expected.RenderedSlot);
        context.Check($"{label} rendered armature", armature is not null && rendered.Armature is { Count: 1 } && rendered.Armature[0].FormKey == armature.Value);

        foreach (var keyword in InventoryKeywords(removalToken, deviceKeyword))
        {
            context.Check($"{label} inventory keyword {keyword}", context.HasKeyword(inventory, keyword));
        }

        foreach (var keyword in expected.RenderedKeywords.Append(deviceKeyword).ToArray())
        {
            context.Check($"{label} rendered keyword {keyword}", context.HasKeyword(rendered, keyword));
        }

        context.Check($"{label} rendered keyword count", rendered.Keywords?.Count == expected.RenderedKeywords.Append(deviceKeyword).ToArray().Length);
        context.Check($"{label} rendered has no plug or genital-piercing keywords",
            !context.HasKeyword(rendered, GameForms.ZadPlugAnal)
            && !context.HasKeyword(rendered, GameForms.ZadPlugVaginal)
            && !context.HasKeyword(rendered, GameForms.ZadPiercingsVaginal));

        VerifyScripts(
            context,
            label,
            inventory,
            rendered,
            new ScriptExpectation(expected.DeviousKeyword, expected.RenderScript, removalToken, soulKey, inventory.Name?.String, ExpectsGooProtectionQuest: false, ZeroedTuning: true));
    }

    internal static void VerifyVariant(
        VerificationContext context,
        string suffix,
        FormKey? latexArmature,
        FormKey removalToken,
        FormKey deviceKeyword,
        FormKey soulKey,
        FormKey textureSetId,
        bool hasGooProtectionQuest = true)
    {
        var mod = context.Mod;
        var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"GooBelt_{suffix}_Inventory");
        var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"GooBelt_{suffix}_Rendered");

        context.Check($"{suffix}: inventory exists", inventory is not null);
        context.Check($"{suffix}: rendered exists", rendered is not null);
        if (inventory is null || rendered is null)
        {
            return;
        }

        context.Check($"{suffix}: inventory has a name and description", !string.IsNullOrWhiteSpace(inventory.Name?.String) && !string.IsNullOrWhiteSpace(inventory.Description?.String));
        VerifyWorldModel(context, $"{suffix}: inventory", inventory, DdBeltGroundModel, DdBeltWorldAlternates, textureSetId);
        VerifyWorldModel(context, $"{suffix}: rendered", rendered, DdBeltGroundModel, DdBeltWorldAlternates, textureSetId);
        context.Check($"{suffix}: inventory body slot", inventory.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0);
        context.Check($"{suffix}: rendered body slot", rendered.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x80000);
        context.Check($"{suffix}: rendered armature", latexArmature is not null && rendered.Armature is { Count: 1 } && rendered.Armature[0].FormKey == latexArmature.Value);

        foreach (var keyword in InventoryKeywords(removalToken, deviceKeyword))
        {
            context.Check($"{suffix}: inventory keyword {keyword}", context.HasKeyword(inventory, keyword));
        }

        foreach (var keyword in RenderedKeywords(deviceKeyword))
        {
            context.Check($"{suffix}: rendered keyword {keyword}", context.HasKeyword(rendered, keyword));
        }

        // Nipple piercings are deliberately not blocked by the belt; only the bra carries this keyword.
        context.Check($"{suffix}: rendered has no nipple-piercing keyword", !context.HasKeyword(rendered, GameForms.ZadPiercingsNipple));

        VerifyScripts(
            context,
            $"{suffix}:",
            inventory,
            rendered,
            new ScriptExpectation(GameForms.ZadDeviousBelt, "GooBelt_BeltRenderScript", removalToken, soulKey, inventory.Name?.String, hasGooProtectionQuest, ZeroedTuning: true));
    }

    /// <summary>What the inventory (GooBelt_EquipScript) and rendered scripts of one device must link and set.</summary>
    /// <param name="DeviceName">The inventory script's deviceName; the item's name.</param>
    /// <param name="ExpectsGooProtectionQuest">True links the GooProtection quest on the inventory script, false means no link.</param>
    /// <param name="ZeroedTuning">The belt, bra, collar and cuff scripts also zero every key, lock and struggle tuning value.</param>
    internal sealed record ScriptExpectation(
        FormKey DeviousKeyword,
        string RenderScript,
        FormKey RemovalToken,
        FormKey SoulKey,
        string? DeviceName,
        bool ExpectsGooProtectionQuest,
        bool ZeroedTuning);

    /// <summary>
    /// The script checks every device shares. Returns the scripts so a caller can add its own checks; null when missing.
    /// The label is used as a prefix, so it carries its own separator ("Label" or "Suffix:").
    /// </summary>
    internal static (ScriptEntry? Inventory, ScriptEntry? Rendered) VerifyScripts(
        VerificationContext context,
        string label,
        Armor inventory,
        Armor rendered,
        ScriptExpectation expected)
    {
        var inventoryScript = context.Script(inventory, "GooBelt_EquipScript");
        context.Check($"{label} inventory VMAD script", inventoryScript is not null);
        if (inventoryScript is not null)
        {
            context.Check($"{label} deviceInventory link", context.ObjectProperty(inventoryScript, "deviceInventory") == inventory.FormKey);
            context.Check($"{label} deviceRendered link", context.ObjectProperty(inventoryScript, "deviceRendered") == rendered.FormKey);
            context.Check($"{label} zad_DeviousDevice link", context.ObjectProperty(inventoryScript, "zad_DeviousDevice") == expected.DeviousKeyword);
            context.Check($"{label} libs link", context.ObjectProperty(inventoryScript, "libs") == GameForms.DdLibsQuest);
            context.Check($"{label} deviceName", context.StringProperty(inventoryScript, "deviceName") == expected.DeviceName);
            context.Check($"{label} deviceKey link", context.ObjectProperty(inventoryScript, "deviceKey") == expected.SoulKey);
            if (expected.ExpectsGooProtectionQuest)
            {
                context.Check($"{label} GooProtectionQuest link", context.ObjectProperty(inventoryScript, "GooProtectionQuest") == context.Mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection")?.FormKey);
            }
            else
            {
                context.Check($"{label} inventory has no GooProtectionQuest link", context.ObjectProperty(inventoryScript, "GooProtectionQuest") is null);
            }

            context.Check($"{label} NumberOfKeysNeeded", context.IntProperty(inventoryScript, "NumberOfKeysNeeded") == 1);
            context.Check($"{label} DestroyOnRemove", context.BoolProperty(inventoryScript, "DestroyOnRemove") == false);
            if (expected.ZeroedTuning)
            {
                context.Check($"{label} KeyBreakChance", context.FloatProperty(inventoryScript, "KeyBreakChance") == 0f);
                context.Check($"{label} LockJamChance", context.FloatProperty(inventoryScript, "LockJamChance") == 0f);
                context.Check($"{label} LockAccessDifficulty", context.FloatProperty(inventoryScript, "LockAccessDifficulty") == 0f);
                context.Check($"{label} LockPickEscapeChance", context.FloatProperty(inventoryScript, "LockPickEscapeChance") == 0f);
            }
        }

        var renderedScript = context.Script(rendered, expected.RenderScript);
        context.Check($"{label} rendered VMAD script {expected.RenderScript}", renderedScript is not null);
        if (renderedScript is not null)
        {
            context.Check($"{label} rendered deviceInventory link", context.ObjectProperty(renderedScript, "deviceInventory") == inventory.FormKey);
            context.Check($"{label} rendered UD_DeviceKeyword", context.ObjectProperty(renderedScript, "UD_DeviceKeyword") == expected.DeviousKeyword);
            context.Check($"{label} rendered RemovalToken", context.ObjectProperty(renderedScript, "RemovalToken") == expected.RemovalToken);
            context.Check($"{label} rendered zad_deviceKey", context.ObjectProperty(renderedScript, "zad_deviceKey") == expected.SoulKey);
            context.Check($"{label} one Soul Lock", context.IntListProperty(renderedScript, "UD_LockList")?.SequenceEqual([Items.SoulLock]) == true);
            context.Check($"{label} Soul Lock name", context.StringListProperty(renderedScript, "UD_LockNameList")?.SequenceEqual(["Soul Lock"]) == true);
            if (expected.ZeroedTuning)
            {
                context.Check($"{label} UD_Level", context.IntProperty(renderedScript, "UD_Level") == 1);
                context.Check($"{label} UD_Cooldown", context.IntProperty(renderedScript, "UD_Cooldown") == 0);
                context.Check($"{label} UD_CutChance", context.FloatProperty(renderedScript, "UD_CutChance") == 0f);
                context.Check($"{label} UD_ResistPhysical", context.FloatProperty(renderedScript, "UD_ResistPhysical") == 0f);
                context.Check($"{label} UD_ResistMagicka", context.FloatProperty(renderedScript, "UD_ResistMagicka") == 0f);
                context.Check($"{label} UD_base_stat_drain", context.FloatProperty(renderedScript, "UD_base_stat_drain") == 0f);
                context.Check($"{label} UD_durability_damage_base", context.FloatProperty(renderedScript, "UD_durability_damage_base") == 0f);
                context.Check($"{label} UD_StruggleCritChance", context.IntProperty(renderedScript, "UD_StruggleCritChance") == 0);
                context.Check($"{label} UD_StruggleCritDuration", context.FloatProperty(renderedScript, "UD_StruggleCritDuration") == 0f);
                context.Check($"{label} UD_StruggleCritMul", context.FloatProperty(renderedScript, "UD_StruggleCritMul") == 0f);
            }
        }

        return (inventoryScript, renderedScript);
    }

    // DD's own Lustrous inventory ARMOs retexture their _go meshes with world-model alternate
    // textures (MO2S/MO4S); the entries below were read from the DD records, so these are
    // independent of the builder. Each entry is "name@index" and must be on both genders.
    private const string DdBeltGroundModel = @"Devious\Devices\beltPadded_go.nif";
    private static readonly string[] DdBeltWorldAlternates = ["beltPadded002_geo:1@1", "beltPadded002_geo:2@0"];

    private static void VerifyWorldModel(
        VerificationContext context,
        string label,
        Armor armor,
        string path,
        string[] alternates,
        FormKey textureSetId)
    {
        var textureSet = textureSetId;
        foreach (var (gender, model) in new[] { ("male", armor.WorldModel?.Male?.Model), ("female", armor.WorldModel?.Female?.Model) })
        {
            context.Check($"{label} {gender} world model is DD's {path}", model?.File.GivenPath == path);
            context.Check($"{label} {gender} world model alternate textures (name@index)",
                model?.AlternateTextures is not null
                && model.AlternateTextures.Select(texture => $"{texture.Name}@{texture.Index}").OrderBy(entry => entry, StringComparer.Ordinal)
                    .SequenceEqual(alternates.OrderBy(entry => entry, StringComparer.Ordinal)));
            context.Check($"{label} {gender} world model alternates use texture set {textureSetId.ID:X6}",
                model?.AlternateTextures is { Count: > 0 } && model.AlternateTextures.All(texture => texture.NewTexture.FormKey == textureSet));
        }
    }

    // enchantKeywords is set only for the enchantable Soul-Goo inventory items (slot keyword, plus the class keyword on
    // armored pieces), which carry it instead of MagicDisallowEnchanting.
    public static FormKey[] InventoryKeywords(FormKey removalToken, FormKey deviceKeyword, FormKey[]? enchantKeywords = null) =>
    [
        .. enchantKeywords is { Length: > 0 } ? enchantKeywords : [GameForms.MagicDisallowEnchanting],
        GameForms.VendorNoSale,
        GameForms.SexLabNoStrip,
        GameForms.ZadInventoryDevice,
        GameForms.UdInventoryDevice,
        GameForms.ZadQuestItem,
        GameForms.ZadBlockGeneric,
        removalToken,
        deviceKeyword,
    ];

    public static FormKey[] BeltRenderedKeywords() =>
    [
        GameForms.MagicDisallowEnchanting,
        GameForms.VendorNoSale,
        GameForms.SexLabNoStrip,
        GameForms.ZadDeviousBelt,
        GameForms.ZadLockable,
        GameForms.ZadQuestItem,
        GameForms.UdUnforgivingDevice,
        GameForms.ZadPlugAnal,
        GameForms.ZadPlugVaginal,
        GameForms.ZadPiercingsVaginal,
    ];

    private static FormKey[] RenderedKeywords(FormKey deviceKeyword) => [.. BeltRenderedKeywords(), deviceKeyword];

    internal static FormKey[] BraRenderedKeywords() =>
    [
        GameForms.MagicDisallowEnchanting,
        GameForms.VendorNoSale,
        GameForms.SexLabNoStrip,
        GameForms.ZadDeviousBra,
        GameForms.ZadPiercingsNipple,
        GameForms.ZadLockable,
        GameForms.ZadQuestItem,
        GameForms.UdUnforgivingDevice,
    ];

    internal static FormKey[] CuffsRenderedKeywords(FormKey deviousKeyword) =>
    [
        GameForms.MagicDisallowEnchanting,
        GameForms.VendorNoSale,
        GameForms.SexLabNoStrip,
        deviousKeyword,
        GameForms.ZadLockable,
        GameForms.ZadQuestItem,
        GameForms.UdUnforgivingDevice,
    ];

    internal static FormKey[] CollarRenderedKeywords() =>
    [
        GameForms.MagicDisallowEnchanting,
        GameForms.VendorNoSale,
        GameForms.SexLabNoStrip,
        GameForms.ZadDeviousCollar,
        GameForms.ZadLockable,
        GameForms.ZadQuestItem,
        GameForms.UdUnforgivingDevice,
    ];

    // Every player device pair is expected to carry the base-record Quest Item flag. This check only proves the bit is
    // present; the vanilla jail behavior (RemoveAllItems with the default abRemoveQuestItems=false) is a play-test
    // claim in IM14, not something this verifier can prove. Nicole's dedicated pairs are deliberately left unflagged.
    internal static void VerifyQuestItemFlags(VerificationContext context)
    {
        var armors = context.Mod.Armors.ToList();
        var playerDevices = 0;
        var nicoleDevices = 0;
        foreach (var rendered in armors)
        {
            var deviceScript = rendered.VirtualMachineAdapter?.Scripts
                .FirstOrDefault(script => script.Properties.Any(property => property.Name == "UD_DeviceKeyword"));
            if (deviceScript is null)
            {
                continue;
            }

            var inventoryKey = context.ObjectProperty(deviceScript, "deviceInventory");
            var inventory = inventoryKey is { } key ? armors.FirstOrDefault(armor => armor.FormKey == key) : null;
            var label = rendered.EditorID ?? rendered.FormKey.ToString();
            if (context.BoolProperty(deviceScript, "NicoleOnly") == true)
            {
                nicoleDevices++;
                context.Check($"{label} does not carry the engine Quest Item flag", (rendered.MajorRecordFlagsRaw & Items.QuestItemFlag) == 0);
                context.Check($"{label}'s inventory does not carry the engine Quest Item flag",
                    inventory is not null && (inventory.MajorRecordFlagsRaw & Items.QuestItemFlag) == 0);
                continue;
            }

            playerDevices++;
            context.Check($"{label} carries the engine Quest Item flag", (rendered.MajorRecordFlagsRaw & Items.QuestItemFlag) != 0);
            context.Check($"{label}'s inventory carries the engine Quest Item flag",
                inventory is not null && (inventory.MajorRecordFlagsRaw & Items.QuestItemFlag) != 0);
        }
        context.Check("the player device records were found for the jail quest-item check", playerDevices > 0);
        context.Check("Nicole's dedicated device records were found and are unflagged", nicoleDevices > 0);
    }
}
