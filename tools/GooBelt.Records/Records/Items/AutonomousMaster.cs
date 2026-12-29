using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

// The Autonomous Master's optional belt and its temporary Pet suit (docs/spec/devices/autonomous-master.md).
internal static partial class Items
{
    internal static readonly DeviceKind AutonomousBeltKind = new(
        "GooBelt_AutonomousBeltRenderScript",
        GameForms.ZadDeviousBelt,
        (BipedObjectFlag)0x80000,
        [
            GameForms.ZadDeviousBelt,
            GameForms.ZadLockable,
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
            FormIds.AutonomousGearKeyword,
        ],
        [],
        "GooBelt_AutonomousEquipScript");

    internal static readonly DeviceSpec AutonomousBeltSpec = new(
        EditorIdPrefix: "GooBelt_AutonomousBelt",
        Name: "Autonomous Master's Belt",
        Description: "A steel belt the Autonomous Master can seal on its servant.",
        InventoryKey: FormIds.AutonomousBeltInventory,
        RenderedKey: FormIds.AutonomousBeltRendered,
        Kind: AutonomousBeltKind,
        TextureSetKey: null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: false,
        NoLocks: true,
        DestroyOnRemove: true,
        KeyUnlockable: false,
        ObeysAutonomousLock: true);

    // The belt is built through the normal factory so it gets the shared keywords, the removal token and the engine
    // Quest Item flag; it reuses the Warded belt's texture and ArmorAddon rather than shipping a second one.
    public static void BuildAutonomousBelt(SkyrimMod mod, SourceMods sources)
    {
        var device = BuildDevice(mod, AutonomousBeltSpec, sources.IntegrationArmor(GameForms.SteelBeltInventory));
        var sourceRendered = sources.AssetsArmor(GameForms.SteelBeltRendered);
        device.Rendered.BodyTemplate = sourceRendered.BodyTemplate?.DeepCopy() ?? device.Rendered.BodyTemplate;
        foreach (var armature in sourceRendered.Armature)
        {
            device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(armature.FormKey));
        }
        BuildAutonomousGear(mod, sources);
    }

    // A deep copy of DD Expansion's Black Leather Pet Suit: the records keep the source look, slots, keywords,
    // ArmorAddon, world model, stats and enchantment (the suit's slow effect), while the pair is rebound to our records
    // and our removal scripts. No second SpeedMult effect is added.
    public static void BuildAutonomousPetSuit(SkyrimMod mod, SourceMods sources)
    {
        var sourceInventory = sources.ExpansionArmor(GameForms.PetSuitBlackInventory);
        var sourceRendered = sources.ExpansionArmor(GameForms.PetSuitBlackRendered);
        var deviceKeyword = SourceDeviceKeyword(sourceInventory);

        var inventory = sourceInventory.DeepCopy().WithFormKey(FormIds.AutonomousPetSuitInventory);
        inventory.EditorID = "GooBelt_AutonomousPetSuit_Inventory";
        inventory.Name = "Autonomous Master's Pet Suit";
        inventory.Description = "A pet suit the Autonomous Master locks on its servant until the lesson is over.";
        AddKeyword(inventory, GameForms.ZadQuestItem);
        AddKeyword(inventory, GameForms.ZadInventoryDevice);
        AddKeyword(inventory, GameForms.UdInventoryDevice);
        AddKeyword(inventory, FormIds.DeviceKeyword);
        inventory.MajorRecordFlagsRaw |= QuestItemFlag;
        inventory.VirtualMachineAdapter = BuildHelpers.Adapter(PetSuitEquipScript(inventory, deviceKeyword));
        mod.Armors.Add(inventory);

        var rendered = sourceRendered.DeepCopy().WithFormKey(FormIds.AutonomousPetSuitRendered);
        rendered.EditorID = "GooBelt_AutonomousPetSuit_Rendered";
        AddKeyword(rendered, GameForms.ZadQuestItem);
        AddKeyword(rendered, GameForms.UdUnforgivingDevice);
        AddKeyword(rendered, FormIds.DeviceKeyword);
        rendered.MajorRecordFlagsRaw |= QuestItemFlag;
        rendered.VirtualMachineAdapter = BuildHelpers.Adapter(PetSuitRenderScript(inventory, deviceKeyword));
        mod.Armors.Add(rendered);
    }

    public static void BuildAutonomousPetMark(SkyrimMod mod)
    {
        var mark = mod.Activators.AddNew().WithFormKey(FormIds.AutonomousPetMark);
        mark.EditorID = "GooBelt_AutonomousPetMark";
        mark.Name = "Autonomous Master's Mark";
        // A bright vanilla glow with explicit bounds: an empty ObjectBounds lets the engine cull the mark at range.
        mark.Model = new Model { File = "Effects\\FXGlowFillRoundXBrt.nif" };
        mark.ObjectBounds = new ObjectBounds
        {
            First = new P3Int16(-128, -128, -128),
            Second = new P3Int16(128, 128, 128),
        };
    }

    private static FormKey SourceDeviceKeyword(Armor sourceInventory)
    {
        var script = sourceInventory.VirtualMachineAdapter?.Scripts
            .FirstOrDefault(candidate => string.Equals(candidate.Name, "zadequipscript", StringComparison.OrdinalIgnoreCase));
        var property = script?.Properties.OfType<ScriptObjectProperty>()
            .FirstOrDefault(candidate => candidate.Name == "zad_DeviousDevice");
        if (property is null)
        {
            throw new InvalidOperationException("DD Expansion's Black Leather Pet Suit has no zad_DeviousDevice property");
        }

        return property.Object.FormKey;
    }

    private static ScriptEntry PetSuitEquipScript(Armor inventory, FormKey deviceKeyword)
    {
        var script = BuildHelpers.Script("GooBelt_EquipScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceRendered", FormIds.AutonomousPetSuitRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("zad_DeviousDevice", deviceKeyword));
        script.Properties.Add(BuildHelpers.ObjectProperty("libs", GameForms.DdLibsQuest));
        script.Properties.Add(BuildHelpers.StringProperty("deviceName", "Autonomous Master's Pet Suit"));
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceKey", FormIds.SoulKey));
        script.Properties.Add(BuildHelpers.IntProperty("NumberOfKeysNeeded", 1));
        script.Properties.Add(BuildHelpers.BoolProperty("DestroyOnRemove", true));
        script.Properties.Add(BuildHelpers.FloatProperty("KeyBreakChance", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockJamChance", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockAccessDifficulty", 0f));
        script.Properties.Add(BuildHelpers.FloatProperty("LockPickEscapeChance", 0f));
        return script;
    }

    private static ScriptEntry PetSuitRenderScript(Armor inventory, FormKey deviceKeyword)
    {
        var script = BuildHelpers.Script("GooBelt_AutonomousPetSuitRenderScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("UD_DeviceKeyword", deviceKeyword));
        script.Properties.Add(BuildHelpers.ObjectProperty("RemovalToken", FormIds.RemovalToken));
        script.Properties.Add(BuildHelpers.ObjectProperty("zad_deviceKey", FormIds.SoulKey));
        script.Properties.Add(BuildHelpers.BoolProperty("KeyUnlockable", false));
        return script;
    }

    private static void AddKeyword(Armor armor, FormKey keyword)
    {
        armor.Keywords ??= new ExtendedList<IFormLinkGetter<IKeywordGetter>>();
        if (!armor.Keywords.Any(link => link.FormKey == keyword))
        {
            armor.Keywords.Add(new FormLink<IKeywordGetter>(keyword));
        }
    }
}
