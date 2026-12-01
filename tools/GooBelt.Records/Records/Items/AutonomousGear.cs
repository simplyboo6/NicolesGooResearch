using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Autonomous Master's summoned Steel set, separate plugs and piercings. The records are built from DD's own Steel,
// Iron Plug and piercing records; no DD asset is copied or shipped.
internal static partial class Items
{
    private static FormKey[] AutonomousGearKeywords() =>
    [
        GameForms.ZadLockable,
        GameForms.ZadQuestItem,
        GameForms.UdUnforgivingDevice,
        FormIds.AutonomousGearKeyword,
    ];

    private static DeviceKind AutonomousKind(string script, FormKey device) => new(
        script,
        device,
        (BipedObjectFlag)0,
        [device, .. AutonomousGearKeywords()],
        [],
        "GooBelt_AutonomousEquipScript");

    private static readonly DeviceKind AutonomousSteelBelt = AutonomousKind(
        "GooBelt_AutonomousBeltRenderScript", GameForms.ZadDeviousBelt);
    private static readonly DeviceKind AutonomousSteelBra = AutonomousKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadDeviousBra);
    private static readonly DeviceKind AutonomousSteelCollar = AutonomousKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadDeviousCollar);
    private static readonly DeviceKind AutonomousSteelArmCuffs = AutonomousKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadDeviousArmCuffs);
    private static readonly DeviceKind AutonomousSteelLegCuffs = AutonomousKind(
        "GooBelt_DeviceRenderScript", GameForms.ZadDeviousLegCuffs);
    private static readonly DeviceKind AutonomousGenitalPiercing = AutonomousKind(
        "GooBelt_AutonomousPiercingRenderScript", GameForms.ZadPiercingsVaginal);
    private static readonly DeviceKind AutonomousNipplePiercing = AutonomousKind(
        "GooBelt_AutonomousPiercingRenderScript", GameForms.ZadPiercingsNipple);
    private static readonly DeviceKind AutonomousPlugVaginal = AutonomousKind(
        "GooBelt_AutonomousPlugRenderScript", GameForms.ZadPlugVaginal);
    private static readonly DeviceKind AutonomousPlugAnal = AutonomousKind(
        "GooBelt_AutonomousPlugRenderScript", GameForms.ZadPlugAnal);

    // The strength every Autonomous plug and piercing vibrates at before the Master forces its own (UD_VibStrength is UD's base value).
    internal const int AutonomousVibStrength = 40;

    private static DeviceSpec AutonomousSpec(
        string prefix, string name, FormKey inventory, FormKey rendered, DeviceKind kind) => new(
        EditorIdPrefix: prefix,
        Name: name,
        Description: "A steel device the Autonomous Master can lock on its servant.",
        InventoryKey: inventory,
        RenderedKey: rendered,
        Kind: kind,
        TextureSetKey: null,
        HasGooProtectionQuest: false,
        ObeysWardedLockout: false,
        NoLocks: true,
        DestroyOnRemove: true,
        KeyUnlockable: false,
        ObeysAutonomousLock: true);

    public static void BuildAutonomousGear(SkyrimMod mod, SourceMods sources)
    {
        BuildAutonomousSteelPart(mod, sources, AutonomousSteelBra, FormIds.AutonomousBraInventory, FormIds.AutonomousBraRendered,
            "GooBelt_AutonomousBra", "Autonomous Master's Steel Bra", GameForms.SteelBraInventory, GameForms.SteelBraRendered,
            ownArmature: FormIds.AutonomousBraArmature);
        BuildAutonomousSteelPart(mod, sources, AutonomousSteelCollar, FormIds.AutonomousCollarInventory, FormIds.AutonomousCollarRendered,
            "GooBelt_AutonomousCollar", "Autonomous Master's Posture Collar", GameForms.SteelCollarPostureInventory,
            GameForms.SteelCollarPostureRendered);
        BuildAutonomousSteelPart(mod, sources, AutonomousSteelArmCuffs, FormIds.AutonomousArmCuffsInventory, FormIds.AutonomousArmCuffsRendered,
            "GooBelt_AutonomousArmCuffs", "Autonomous Master's Steel Cuffs (Arms)", GameForms.SteelArmCuffsInventory,
            GameForms.SteelArmCuffsRendered);
        BuildAutonomousSteelPart(mod, sources, AutonomousSteelLegCuffs, FormIds.AutonomousLegCuffsInventory, FormIds.AutonomousLegCuffsRendered,
            "GooBelt_AutonomousLegCuffs", "Autonomous Master's Steel Cuffs (Legs)", GameForms.SteelLegCuffsInventory,
            GameForms.SteelLegCuffsRendered);

        BuildAutonomousSteelPart(mod, sources, AutonomousGenitalPiercing, FormIds.AutonomousGenitalPiercingInventory,
            FormIds.AutonomousGenitalPiercingRendered, "GooBelt_AutonomousGenitalPiercing", "Autonomous Master's Genital Piercing",
            GameForms.GenitalPiercingInventory, GameForms.GenitalPiercingRendered, vibrates: true);
        BuildAutonomousSteelPart(mod, sources, AutonomousNipplePiercing, FormIds.AutonomousNipplePiercingInventory,
            FormIds.AutonomousNipplePiercingRendered, "GooBelt_AutonomousNipplePiercing", "Autonomous Master's Nipple Piercings",
            GameForms.RingsNipplePiercingInventory, GameForms.RingsNipplePiercingRendered, vibrates: true,
            armatureOverride: GameForms.RingsNipplePiercingAddon);

        BuildAutonomousSteelPart(mod, sources, AutonomousPlugVaginal, FormIds.AutonomousPlugVaginalInventory,
            FormIds.AutonomousPlugVaginalRendered, "GooBelt_AutonomousPlugVaginal", "Autonomous Master's Vaginal Plug",
            GameForms.IronPlugVaginal, GameForms.IronPlugVaginal, vibrates: true, inflates: true);
        BuildAutonomousSteelPart(mod, sources, AutonomousPlugAnal, FormIds.AutonomousPlugAnalInventory,
            FormIds.AutonomousPlugAnalRendered, "GooBelt_AutonomousPlugAnal", "Autonomous Master's Anal Plug",
            GameForms.IronPlugAnal, GameForms.IronPlugAnal, vibrates: true, inflates: true);
    }

    // The DD record a part is modeled on: Assets, Integration or Expansion.
    private static Armor SourceArmor(SourceMods sources, FormKey key)
    {
        if (key.ModKey == GameForms.DeviousAssets)
        {
            return sources.AssetsArmor(key);
        }

        return key.ModKey == GameForms.DeviousExpansion ? sources.ExpansionArmor(key) : sources.IntegrationArmor(key);
    }

    private static void BuildAutonomousSteelPart(
        SkyrimMod mod, SourceMods sources, DeviceKind kind, FormKey inventoryKey, FormKey renderedKey,
        string editorPrefix, string name, FormKey sourceInventory, FormKey sourceRendered, bool vibrates = false,
        bool inflates = false, FormKey? armatureOverride = null, FormKey? ownArmature = null)
    {
        var spec = AutonomousSpec(editorPrefix, name, inventoryKey, renderedKey, kind);
        var inventorySource = SourceArmor(sources, sourceInventory);
        var device = BuildDevice(mod, spec, inventorySource);
        var rendered = SourceArmor(sources, sourceRendered);
        // The ARMO keeps DD's own slot mask: it drives equip conflicts, while the addon's slots only affect rendering.
        device.Rendered.BodyTemplate = rendered.BodyTemplate?.DeepCopy() ?? device.Rendered.BodyTemplate;
        if (ownArmature is { } armatureKey)
        {
            // A copy of DD's addon with slot 51 added (0x200000): an addon that also claims slot 51 masks the nipple piercing
            // addon there, as DD's Black Lustrous bra addon (Expansion 0x0012D3, slots 51 and 56) does.
            var source = sources.AssetsArmature(rendered.Armature.Single().FormKey);
            if (source.FormKey != GameForms.SteelBraAddon)
            {
                throw new InvalidOperationException($"the Steel bra links {source.FormKey}, expected {GameForms.SteelBraAddon}");
            }

            var copy = CopyArmature(mod, source, armatureKey, editorPrefix + "AA", (BipedObjectFlag)0x200000, (BipedObjectFlag)0);
            device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(copy.FormKey));
        }
        else if (armatureOverride is { } addon)
        {
            device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(addon));
        }
        else
        {
            foreach (var armature in rendered.Armature)
            {
                device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(armature.FormKey));
            }
        }

        if (vibrates)
        {
            // The Master drives these as UD vibrators. UD_VibDuration stays unbound (UD's positive default): -1 would make UD start
            // a forever vibrator that ignores canVibrate. Edging mode 0 and no UD_Shocking keep the denial latch in the Master's hands.
            var script = device.Rendered.VirtualMachineAdapter!.Scripts.Single();
            script.Properties.Add(BuildHelpers.IntProperty("UD_VibStrength", AutonomousVibStrength));
            script.Properties.Add(BuildHelpers.IntProperty("UD_EdgingMode", 0));
            if (inflates)
            {
                // No drift: UD's deflate tick would otherwise undo the level the Master sets.
                script.Properties.Add(BuildHelpers.FloatProperty("UD_DeflateRate", 0f));
            }
        }
    }
}
