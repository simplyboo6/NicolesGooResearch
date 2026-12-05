using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's ring (docs/spec/quests/nicoles-ring.md "The ring"): a sealed DD/UD pair with no body slot, locked on the player after the wedding. It
// goes through DeviceFactory like every device; only the kind differs (no slot, no type keyword on the armor).
internal static class NicoleRing
{
    // The vanilla gold ring's world model (JewelryRingGold, Skyrim.esm MOD2). Raw path relative to Data\Meshes.
    internal const string ModelPath = "Armor\\AmuletsandRings\\GoldRingGO.nif";

    // Slot 0 (empty biped flags: every modder slot is claimed somewhere). The device type is GooBelt_DeviousRing, which is only the
    // zad_DeviousDevice property: a real zad_Devious* type keyword would block or swap real devices.
    internal static readonly DeviceKind Kind = new(
        "GooBelt_RingRenderScript",
        FormIds.DeviousRing,
        (BipedObjectFlag)0,
        // No zad_Lockable: the ring is a UD device and non-removable, but must not count as a DD lockable
        // restraint for DD/UD and other mods' checks.
        [
            GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice,
        ],
        []);

    internal static readonly DeviceSpec Spec = new(
        EditorIdPrefix: "GooBelt_NicoleRing",
        Name: "Nicole's Ring",
        Description: "Bound to the wards in Nicole's collar. It's impossible to remove.",
        InventoryKey: FormIds.NicoleRingInventory,
        RenderedKey: FormIds.NicoleRingRendered,
        Kind: Kind,
        TextureSetKey: null,
        HasGooProtectionQuest: false,
        // It never obeys or starts a Warded lockout: it has no key route at all.
        ObeysWardedLockout: false,
        NoLocks: true,
        KeyUnlockable: false,
        SpecialMenu: FormIds.ControlsMainMsg,
        Weightless: true);
}

internal static partial class Items
{
    public static void BuildNicoleRing(SkyrimMod mod)
    {
        var device = BuildDevice(mod, NicoleRing.Spec, null);

        // The ARMA has no model (the ring is invisible when worn) and no biped flags.
        var armature = mod.ArmorAddons.AddNew().WithFormKey(FormIds.NicoleRingArmature);
        armature.EditorID = "GooBelt_NicoleRing_Armature";
        armature.BodyTemplate = new BodyTemplate { ArmorType = ArmorType.Clothing, FirstPersonFlags = (BipedObjectFlag)0 };
        armature.Race = new FormLinkNullable<IRaceGetter>(GameForms.DefaultRace);
        device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(armature.FormKey));

        // Inventory preview and dropped item; the rendered record shares the ground model like the other devices.
        device.Inventory.WorldModel = RingWorldModel();
        device.Rendered.WorldModel = RingWorldModel();

        // The Special menu button reads the controls-unlocked flag from the marriage quest.
        var script = device.Rendered.VirtualMachineAdapter!.Scripts.Single();
        script.Properties.Add(BuildHelpers.ObjectProperty("Marriage", FormIds.NicoleMarriageQuest));
    }

    private static GenderedItem<ArmorModel?> RingWorldModel() =>
        new(new ArmorModel { Model = new Model { File = NicoleRing.ModelPath } }, new ArmorModel { Model = new Model { File = NicoleRing.ModelPath } });
}
