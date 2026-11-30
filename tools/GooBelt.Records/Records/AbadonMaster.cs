using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Abadon Master controller quest and its text-only menus (docs/spec/devices/abadon-master.md).
internal static class AbadonMaster
{
    public static void Build(SkyrimMod mod)
    {
        var quest = BuildHelpers.NewQuest(
            mod,
            FormIds.AbadonMasterQuest,
            "GooBelt_AbadonMasterQuest",
            name: "Abadon Master",
            type: Quest.TypeEnum.None,
            flags: Quest.Flag.StartGameEnabled,
            priority: 0,
            nextAliasId: 1);

        var script = BuildHelpers.Script("GooBelt_AbadonMasterScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("ImplantRendered", FormIds.ImplantRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("BeltInventory", FormIds.AbadonBeltInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("BeltRendered", FormIds.AbadonBeltRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("PetSuitInventory", FormIds.AbadonPetSuitInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("PetSuitRendered", FormIds.AbadonPetSuitRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("PetMarkBase", FormIds.AbadonPetMark));
        script.Properties.Add(BuildHelpers.ObjectProperty("TermsMsg", FormIds.AbadonTermsMsg));
        script.Properties.Add(BuildHelpers.ObjectProperty("StrictnessMsg", FormIds.AbadonStrictnessMsg));
        script.Properties.Add(BuildHelpers.ObjectProperty("ConfinementMsg", FormIds.AbadonConfinementMsg));
        script.Properties.Add(BuildHelpers.ObjectProperty("BeltChoiceMsg", FormIds.AbadonBeltChoiceMsg));
        script.Properties.Add(BuildHelpers.ObjectProperty("ConfirmMsg", FormIds.AbadonConfirmMsg));
        script.Properties.Add(BuildHelpers.ObjectProperty("StatusMsg", FormIds.AbadonStatusMsg));
        quest.VirtualMachineAdapter = BuildHelpers.QuestAdapter(script);

        AddMessage(mod, FormIds.AbadonTermsMsg, "GooBelt_AbadonTermsMsg",
            "The Abadon Master offers a contract. Will you allow early release?",
            "Allow early release", "No early release", "(Back)");
        AddMessage(mod, FormIds.AbadonStrictnessMsg, "GooBelt_AbadonStrictnessMsg",
            "How strict should the Master be?",
            "Lenient", "Standard", "Strict", "Merciless", "(Back)");
        AddMessage(mod, FormIds.AbadonConfinementMsg, "GooBelt_AbadonConfinementMsg",
            "Where will you serve?",
            "Anywhere", "Fence", "Hold", "Cell", "(Back)");
        AddMessage(mod, FormIds.AbadonBeltChoiceMsg, "GooBelt_AbadonBeltChoiceMsg",
            "Will you wear the Master's belt?",
            "Wear the belt", "No belt", "(Back)");
        AddMessage(mod, FormIds.AbadonConfirmMsg, "GooBelt_AbadonConfirmMsg",
            "Seal the contract?",
            "Seal", "(Back)", "Cancel");
        AddMessage(mod, FormIds.AbadonStatusMsg, "GooBelt_AbadonStatusMsg",
            "The Master's terms hold you.",
            "End contract (early release)", "Manage the Master's gear", "(Back)");
        AddMessage(mod, FormIds.AbadonStatusBackMsg, "GooBelt_AbadonStatusBackMsg",
            "The Master's terms hold you.",
            "Manage the Master's gear", "(Back)");
        AddMessage(mod, FormIds.AbadonGearMsg, "GooBelt_AbadonGearMsg",
            "The Abadon Master offers more of its steel.",
            "Equip bra (100 Septims)", "Equip posture collar (100 Septims)",
            "Equip arm cuffs (100 Septims)", "Equip leg cuffs (100 Septims)", "(Back)");
        AddMessage(mod, FormIds.McmRemoveImplantMsg, "GooBelt_McmRemoveImplantMsg",
            "Remove the Dwemer Implant? It will be destroyed.",
            "Remove", "(Back)");
        AddMessage(mod, FormIds.McmRemoveAbadonGearMsg, "GooBelt_McmRemoveAbadonGearMsg",
            "Remove this Abadon Master's item? It will be destroyed.",
            "Remove", "(Back)");
    }

    private static void AddMessage(SkyrimMod mod, Mutagen.Bethesda.Plugins.FormKey key, string editorId,
        string description, params string[] buttons)
    {
        var message = new Message(key, mod.SkyrimRelease) { EditorID = editorId, Description = description };
        message.Flags = Message.Flag.MessageBox;
        foreach (var text in buttons)
        {
            message.MenuButtons.Add(WardedMenu.Button(text, null));
        }

        mod.Messages.Add(message);
    }
}
