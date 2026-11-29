using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The slotless Goo Vibrating Implant (docs/spec/devices/implant.md): a permanent UD device with no Soul Lock, no Warded seal
// and no key route, removed only by an authorized script (an MCM is planned). Its render script refuses option changes while
// a chastity belt is worn. Both records carry the engine Quest Item flag so the vanilla jail does not strip it.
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
                GameForms.ZadQuestItem,
                FormIds.RemovalToken,
            ]);

        // Permanent, and quest-flagged so the vanilla jail cannot strip it.
        inventory.MajorRecordFlagsRaw |= QuestItemFlag;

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
                GameForms.ZadQuestItem,
                GameForms.UdUnforgivingDevice,
            ]);

        rendered.MajorRecordFlagsRaw |= QuestItemFlag;

        var renderScript = BuildHelpers.Script("GooBelt_ImplantRenderScript");
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("UD_DeviceKeyword", FormIds.DeviousImplant));
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("UD_SpecialMenuInteraction", FormIds.ImplantSpecialMsg));
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("UD_SpecialMenuInteractionWH", FormIds.ImplantSpecialMsg));
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("StrengthMenu", FormIds.ImplantStrengthMsg));
        // Permanent: only an authorized removal (a future MCM) can take it off, so the key route is refused.
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("RemovalToken", FormIds.RemovalToken));
        renderScript.Properties.Add(BuildHelpers.BoolProperty("KeyUnlockable", false));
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
