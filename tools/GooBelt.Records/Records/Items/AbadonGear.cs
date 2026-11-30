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

    private static DeviceKind AbadonKind(string script, FormKey device, FormKey slotKeyword) => new(
        script,
        device,
        (BipedObjectFlag)0,
        [device, .. AbadonGearKeywords(), slotKeyword],
        [],
        "GooBelt_AbadonEquipScript");

    private static readonly DeviceKind AbadonSteelBelt = AbadonKind(
        "GooBelt_AbadonBeltRenderScript", GameForms.ZadDeviousBelt, GameForms.ZadDeviousBelt);
    private static readonly DeviceKind AbadonSteelBra = AbadonKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadDeviousBra, GameForms.ZadDeviousBra);
    private static readonly DeviceKind AbadonSteelCollar = AbadonKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadDeviousCollar, GameForms.ZadDeviousCollar);
    private static readonly DeviceKind AbadonSteelArmCuffs = AbadonKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadDeviousArmCuffs, GameForms.ZadDeviousArmCuffs);
    private static readonly DeviceKind AbadonSteelLegCuffs = AbadonKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadDeviousLegCuffs, GameForms.ZadDeviousLegCuffs);
    private static readonly DeviceKind AbadonGenitalPiercing = AbadonKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadPiercingsVaginal, GameForms.ZadPiercingsVaginal);
    private static readonly DeviceKind AbadonNipplePiercing = AbadonKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadPiercingsNipple, GameForms.ZadPiercingsNipple);
    private static readonly DeviceKind AbadonPlugVaginal = AbadonKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadPlugVaginal, GameForms.ZadPlugVaginal);
    private static readonly DeviceKind AbadonPlugAnal = AbadonKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadPlugAnal, GameForms.ZadPlugAnal);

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
            GameForms.GenitalPiercingInventory, GameForms.GenitalPiercingRendered);
        BuildAbadonSteelPart(mod, sources, AbadonNipplePiercing, FormIds.AbadonNipplePiercingInventory,
            FormIds.AbadonNipplePiercingRendered, "GooBelt_AbadonNipplePiercing", "Abadon Master's Nipple Piercings",
            GameForms.NipplePiercingInventory, GameForms.NipplePiercingRendered);

        BuildAbadonSteelPart(mod, sources, AbadonPlugVaginal, FormIds.AbadonPlugVaginalInventory,
            FormIds.AbadonPlugVaginalRendered, "GooBelt_AbadonPlugVaginal", "Abadon Master's Vaginal Plug",
            GameForms.IronPlugVaginalInventory, GameForms.IronPlugVaginalInventory);
        BuildAbadonSteelPart(mod, sources, AbadonPlugAnal, FormIds.AbadonPlugAnalInventory,
            FormIds.AbadonPlugAnalRendered, "GooBelt_AbadonPlugAnal", "Abadon Master's Anal Plug",
            GameForms.IronPlugAnalInventory, GameForms.IronPlugAnalInventory);
    }

    private static void BuildAbadonSteelPart(
        SkyrimMod mod, SourceMods sources, DeviceKind kind, FormKey inventoryKey, FormKey renderedKey,
        string editorPrefix, string name, FormKey sourceInventory, FormKey sourceRendered)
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
    }
}
