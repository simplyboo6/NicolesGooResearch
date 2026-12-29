using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The slotless Dwemer Implant (docs/spec/devices/implant.md): a permanent UD device with no Soul Lock, no Warded seal
// and no key route, removed by the MCM Debug page or an authorized script. Its render script refuses option changes while
// a chastity belt is worn. Both records carry the engine Quest Item flag so the vanilla jail does not strip it.
internal static partial class Items
{
    // Inventory preview/ground and rendered world model: the vanilla Centurion Dynamo Core, unscaled.
    internal const string ImplantModelPath = "Clutter\\Dwemer\\CenturionDynamoCore01.nif";

    public static void BuildImplant(SkyrimMod mod)
    {
        var inventory = mod.Armors.AddNew().WithFormKey(FormIds.ImplantInventory);
        SetArmorBase(
            inventory,
            "GooBelt_Implant_Inventory",
            "Dwemer Implant",
            "A Dwemer centurion core implanted under the skin. It can be set to arouse, to force a climax, or to shock. It fortifies Health, Magicka and Stamina by 50.",
            value: 250,
            weight: 0f,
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
                FormIds.DeviceKeyword,
                FormIds.RemovalToken,
            ]);

        // Permanent, and quest-flagged so the vanilla jail cannot strip it.
        inventory.MajorRecordFlagsRaw |= QuestItemFlag;

        var equipScript = BuildHelpers.Script("GooBelt_EquipScript");
        equipScript.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        equipScript.Properties.Add(BuildHelpers.ObjectProperty("deviceRendered", FormIds.ImplantRendered));
        equipScript.Properties.Add(BuildHelpers.ObjectProperty("zad_DeviousDevice", FormIds.DeviousImplant));
        equipScript.Properties.Add(BuildHelpers.ObjectProperty("libs", GameForms.DdLibsQuest));
        equipScript.Properties.Add(BuildHelpers.StringProperty("deviceName", "Dwemer Implant"));
        inventory.VirtualMachineAdapter = BuildHelpers.Adapter(equipScript);

        var rendered = mod.Armors.AddNew().WithFormKey(FormIds.ImplantRendered);
        // Nameless like every rendered device: a named rendered record appears as a second, non-interactable copy in the
        // player's inventory while it is equipped. The wellness comes from the ability spells the render script adds.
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
                FormIds.DeviceKeyword,
            ]);

        rendered.MajorRecordFlagsRaw |= QuestItemFlag;

        var renderScript = BuildHelpers.Script("GooBelt_ImplantRenderScript");
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("deviceInventory", inventory.FormKey));
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("UD_DeviceKeyword", FormIds.DeviousImplant));
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("UD_SpecialMenuInteraction", FormIds.ImplantSpecialMsg));
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("UD_SpecialMenuInteractionWH", FormIds.ImplantSpecialMsg));
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("StrengthMenu", FormIds.ImplantStrengthMsg));
        // Permanent: only the MCM Debug removal or an authorized script can take it off, so the key route is refused.
        renderScript.Properties.Add(BuildHelpers.ObjectProperty("RemovalToken", FormIds.RemovalToken));
        renderScript.Properties.Add(BuildHelpers.BoolProperty("KeyUnlockable", false));
        rendered.VirtualMachineAdapter = BuildHelpers.Adapter(renderScript);

        // The worn model is invisible; the core is the inventory/ground and rendered world model.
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
