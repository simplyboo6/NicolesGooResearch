using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The slotless Goo Vibrating Implant (docs/spec/devices/implant.md). Unlike every other device of ours it is a plain, freely
// removable DD device: no quest keywords, no Soul Lock, no removal token and no Warded seal. It is installed from the console;
// its own render script refuses removal and option changes while a chastity belt is worn.
internal static partial class Items
{
    // Inventory preview and dropped item only; the worn ARMA has no model.
    internal const string ImplantModelPath = "Armor\\AmuletsandRings\\GoldRingGO.nif";

    public static void BuildImplant(SkyrimMod mod)
    {
        var inventory = mod.Armors.AddNew().WithFormKey(FormIds.ImplantInventory);
        SetArmorBase(
            inventory,
            "GooBelt_Implant_Inventory",
            "Goo Vibrating Implant",
            "A goo implant that hums with soul energy. It can be set to arouse, to force a climax, or to shock.",
            value: 250,
            weight: 0.5f,
            firstPersonFlags: (BipedObjectFlag)0);

        SetKeywords(
            inventory,
            [
                GameForms.MagicDisallowEnchanting,
                GameForms.VendorNoSale,
                GameForms.SexLabNoStrip,
                GameForms.ZadInventoryDevice,
                GameForms.UdInventoryDevice,
            ]);

        var equipScript = BuildHelpers.Script("UD_CustomDevice_EquipScript");
        equipScript.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        equipScript.Properties.Add(BuildHelpers.ObjectProperty("deviceRendered", FormIds.ImplantRendered));
        equipScript.Properties.Add(BuildHelpers.ObjectProperty("zad_DeviousDevice", FormIds.DeviousImplant));
        equipScript.Properties.Add(BuildHelpers.ObjectProperty("libs", GameForms.DdLibsQuest));
        equipScript.Properties.Add(BuildHelpers.StringProperty("deviceName", "Goo Vibrating Implant"));
        inventory.VirtualMachineAdapter = BuildHelpers.Adapter(equipScript);

        var rendered = mod.Armors.AddNew().WithFormKey(FormIds.ImplantRendered);
        SetArmorBase(
            rendered,
            "GooBelt_Implant_Rendered",
            name: null,
            description: null,
            value: 275,
            weight: 0f,
            firstPersonFlags: (BipedObjectFlag)0);

        SetKeywords(
            rendered,
            [
                GameForms.MagicDisallowEnchanting,
                GameForms.VendorNoSale,
                GameForms.SexLabNoStrip,
                GameForms.ZadLockable,
                GameForms.UdUnforgivingDevice,
            ]);

        var renderScript = BuildHelpers.Script("GooBelt_ImplantRenderScript");
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("UD_DeviceKeyword", FormIds.DeviousImplant));
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("UD_SpecialMenuInteraction", FormIds.ImplantSpecialMsg));
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("UD_SpecialMenuInteractionWH", FormIds.ImplantSpecialMsg));
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("StrengthMenu", FormIds.ImplantStrengthMsg));
        rendered.VirtualMachineAdapter = BuildHelpers.Adapter(renderScript);

        // The worn model is invisible: the ARMA has no model and no biped flags.
        var armature = mod.ArmorAddons.AddNew().WithFormKey(FormIds.ImplantArmature);
        armature.EditorID = "GooBelt_Implant_Armature";
        armature.BodyTemplate = new BodyTemplate { ArmorType = ArmorType.Clothing, FirstPersonFlags = (BipedObjectFlag)0 };
        armature.Race = new FormLinkNullable<IRaceGetter>(GameForms.DefaultRace);
        rendered.Armature.Add(new FormLink<IArmorAddonGetter>(armature.FormKey));

        inventory.WorldModel = ImplantWorldModel();
        rendered.WorldModel = ImplantWorldModel();
    }

    private static GenderedItem<ArmorModel?> ImplantWorldModel() =>
        new(
            new ArmorModel { Model = new Model { File = ImplantModelPath } },
            new ArmorModel { Model = new Model { File = ImplantModelPath } });
}
