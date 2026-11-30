using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Abadon Master's summoned Steel set, separate plugs and piercings. The records are built from DD's own Steel,
// Iron Plug and piercing records; no DD asset is copied or shipped.
internal static partial class Items
{
    private static FormKey[] AbadonGearKeywords() =>
    [
        GameForms.ZadLockable,
        GameForms.ZadQuestItem,
        GameForms.UdUnforgivingDevice,
        FormIds.AbadonGearKeyword,
    ];

    private static DeviceKind AbadonKind(string script, FormKey device) => new(
        script,
        device,
        (BipedObjectFlag)0,
        [device, .. AbadonGearKeywords()],
        [],
        "GooBelt_AbadonEquipScript");

    private static readonly DeviceKind AbadonSteelBelt = AbadonKind(
        "GooBelt_AbadonBeltRenderScript", GameForms.ZadDeviousBelt);
    private static readonly DeviceKind AbadonSteelBra = AbadonKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadDeviousBra);
    private static readonly DeviceKind AbadonSteelCollar = AbadonKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadDeviousCollar);
    private static readonly DeviceKind AbadonSteelArmCuffs = AbadonKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadDeviousArmCuffs);
    private static readonly DeviceKind AbadonSteelLegCuffs = AbadonKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadDeviousLegCuffs);
    private static readonly DeviceKind AbadonGenitalPiercing = AbadonKind(
        "GooBelt_AbadonPiercingRenderScript", GameForms.ZadPiercingsVaginal);
    private static readonly DeviceKind AbadonNipplePiercing = AbadonKind(
        "GooBelt_AbadonPiercingRenderScript", GameForms.ZadPiercingsNipple);
    private static readonly DeviceKind AbadonPlugVaginal = AbadonKind(
        "GooBelt_AbadonPlugRenderScript", GameForms.ZadPlugVaginal);
    private static readonly DeviceKind AbadonPlugAnal = AbadonKind(
        "GooBelt_AbadonPlugRenderScript", GameForms.ZadPlugAnal);

    // The strength every Abadon plug and piercing vibrates at before the Master forces its own (UD_VibStrength is UD's base value).
    internal const int AbadonVibStrength = 40;

    private static DeviceSpec AbadonSpec(
        string prefix, string name, FormKey inventory, FormKey rendered, DeviceKind kind) => new(
        EditorIdPrefix: prefix,
        Name: name,
        Description: "A steel device the Abadon Master can lock on its servant.",
        InventoryKey: inventory,
        RenderedKey: rendered,
        Kind: kind,
        TextureSetKey: null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: false,
        NoLocks: true,
        DestroyOnRemove: true,
        KeyUnlockable: false,
        ObeysAbadonLock: true);

    public static void BuildAbadonGear(SkyrimMod mod, SourceMods sources)
    {
        BuildAbadonSteelPart(mod, sources, AbadonSteelBra, FormIds.AbadonBraInventory, FormIds.AbadonBraRendered,
            "GooBelt_AbadonBra", "Abadon Master's Steel Bra", GameForms.SteelBraInventory, GameForms.SteelBraRendered);
        BuildAbadonSteelPart(mod, sources, AbadonSteelCollar, FormIds.AbadonCollarInventory, FormIds.AbadonCollarRendered,
            "GooBelt_AbadonCollar", "Abadon Master's Posture Collar", GameForms.SteelCollarPostureInventory,
            GameForms.SteelCollarPostureRendered);
        BuildAbadonSteelPart(mod, sources, AbadonSteelArmCuffs, FormIds.AbadonArmCuffsInventory, FormIds.AbadonArmCuffsRendered,
            "GooBelt_AbadonArmCuffs", "Abadon Master's Steel Cuffs (Arms)", GameForms.SteelArmCuffsInventory,
            GameForms.SteelArmCuffsRendered);
        BuildAbadonSteelPart(mod, sources, AbadonSteelLegCuffs, FormIds.AbadonLegCuffsInventory, FormIds.AbadonLegCuffsRendered,
            "GooBelt_AbadonLegCuffs", "Abadon Master's Steel Cuffs (Legs)", GameForms.SteelLegCuffsInventory,
            GameForms.SteelLegCuffsRendered);

        BuildAbadonSteelPart(mod, sources, AbadonGenitalPiercing, FormIds.AbadonGenitalPiercingInventory,
            FormIds.AbadonGenitalPiercingRendered, "GooBelt_AbadonGenitalPiercing", "Abadon Master's Genital Piercing",
            GameForms.GenitalPiercingInventory, GameForms.GenitalPiercingRendered, vibrates: true);
        BuildAbadonSteelPart(mod, sources, AbadonNipplePiercing, FormIds.AbadonNipplePiercingInventory,
            FormIds.AbadonNipplePiercingRendered, "GooBelt_AbadonNipplePiercing", "Abadon Master's Nipple Piercings",
            GameForms.NipplePiercingInventory, GameForms.NipplePiercingRendered, vibrates: true);

        BuildAbadonSteelPart(mod, sources, AbadonPlugVaginal, FormIds.AbadonPlugVaginalInventory,
            FormIds.AbadonPlugVaginalRendered, "GooBelt_AbadonPlugVaginal", "Abadon Master's Vaginal Plug",
            GameForms.IronPlugVaginal, GameForms.IronPlugVaginal, vibrates: true, inflates: true);
        BuildAbadonSteelPart(mod, sources, AbadonPlugAnal, FormIds.AbadonPlugAnalInventory,
            FormIds.AbadonPlugAnalRendered, "GooBelt_AbadonPlugAnal", "Abadon Master's Anal Plug",
            GameForms.IronPlugAnal, GameForms.IronPlugAnal, vibrates: true, inflates: true);
    }

    private static void BuildAbadonSteelPart(
        SkyrimMod mod, SourceMods sources, DeviceKind kind, FormKey inventoryKey, FormKey renderedKey,
        string editorPrefix, string name, FormKey sourceInventory, FormKey sourceRendered, bool vibrates = false,
        bool inflates = false)
    {
        var spec = AbadonSpec(editorPrefix, name, inventoryKey, renderedKey, kind);
        var inventorySource = sourceInventory.ModKey == GameForms.DeviousAssets
            ? sources.AssetsArmor(sourceInventory)
            : sources.IntegrationArmor(sourceInventory);
        var device = BuildDevice(mod, spec, inventorySource);
        var rendered = sources.AssetsArmor(sourceRendered);
        device.Rendered.BodyTemplate = rendered.BodyTemplate?.DeepCopy() ?? device.Rendered.BodyTemplate;
        foreach (var armature in rendered.Armature)
        {
            device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(armature.FormKey));
        }

        if (vibrates)
        {
            // The Master drives these as UD vibrators. UD_VibDuration stays unbound (UD's positive default): -1 would make UD start
            // a forever vibrator that ignores canVibrate. Edging mode 0 and no UD_Shocking keep the denial latch in the Master's hands.
            var script = device.Rendered.VirtualMachineAdapter!.Scripts.Single();
            script.Properties.Add(BuildHelpers.IntProperty("UD_VibStrength", AbadonVibStrength));
            script.Properties.Add(BuildHelpers.IntProperty("UD_EdgingMode", 0));
            if (inflates)
            {
                // No drift: UD's deflate tick would otherwise undo the level the Master sets.
                script.Properties.Add(BuildHelpers.FloatProperty("UD_DeflateRate", 0f));
            }
        }
    }
}
