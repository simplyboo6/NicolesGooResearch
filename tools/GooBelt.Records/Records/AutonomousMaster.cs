using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Autonomous Master controller quest and its text-only menus (docs/spec/devices/autonomous-master.md).
internal static class AutonomousMaster
{
    public static void Build(SkyrimMod mod)
    {
        var quest = BuildHelpers.NewQuest(
            mod,
            FormIds.AutonomousMasterQuest,
            "GooBelt_AutonomousMasterQuest",
            name: "Autonomous Master",
            type: Quest.TypeEnum.None,
            flags: Quest.Flag.StartGameEnabled,
            priority: 0,
            nextAliasId: 1);

        var script = BuildHelpers.Script("GooBelt_AutonomousMasterScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("ImplantRendered", FormIds.ImplantRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("BeltInventory", FormIds.AutonomousBeltInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("BeltRendered", FormIds.AutonomousBeltRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("PetSuitInventory", FormIds.AutonomousPetSuitInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("PetSuitRendered", FormIds.AutonomousPetSuitRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("PetMarkBase", FormIds.AutonomousPetMark));
        script.Properties.Add(BuildHelpers.ObjectProperty("TermsMsg", FormIds.AutonomousTermsMsg));
        script.Properties.Add(BuildHelpers.ObjectProperty("StrictnessMsg", FormIds.AutonomousStrictnessMsg));
        script.Properties.Add(BuildHelpers.ObjectProperty("ConfinementMsg", FormIds.AutonomousConfinementMsg));
        script.Properties.Add(BuildHelpers.ObjectProperty("ConfirmMsg", FormIds.AutonomousConfirmMsg));
        script.Properties.Add(BuildHelpers.ObjectProperty("StatusMsg", FormIds.AutonomousStatusMsg));
        quest.VirtualMachineAdapter = BuildHelpers.QuestAdapter(script);

        AddMessage(mod, FormIds.AutonomousTermsMsg, "GooBelt_AutonomousTermsMsg",
            "The Autonomous Master offers a contract. Will you allow early release?",
            "Allow early release", "No early release", "(Back)");
        AddMessage(mod, FormIds.AutonomousStrictnessMsg, "GooBelt_AutonomousStrictnessMsg",
            "How strict should the Master be?",
            "Lenient", "Standard", "Strict", "Merciless", "(Back)");
        AddMessage(mod, FormIds.AutonomousConfinementMsg, "GooBelt_AutonomousConfinementMsg",
            "Where will you serve?",
            "Anywhere", "Fence", "Hold", "Cell", "(Back)");
        AddMessage(mod, FormIds.AutonomousConfirmMsg, "GooBelt_AutonomousConfirmMsg",
            "Seal the contract?",
            "Seal", "(Back)", "Cancel");
        // The status texts take Remaining (days), Favor and Demerits through Message.Show.
        AddMessage(mod, FormIds.AutonomousStatusMsg, "GooBelt_AutonomousStatusMsg", StatusDescription,
            "End contract (early release)", "Spend Favor", "Manage the Master's gear", "(Back)");
        AddMessage(mod, FormIds.AutonomousStatusBackMsg, "GooBelt_AutonomousStatusBackMsg", StatusDescription,
            "Spend Favor", "Manage the Master's gear", "(Back)");
        AddMessage(mod, FormIds.AutonomousSpendMsg, "GooBelt_AutonomousSpendMsg",
            "Favor: %.0f\nRemaining: %.1f days",
            "Remove a day (50 Favor)", "Allow an orgasm (25 Favor)", "(Back)");
        // Each purchase button hides while its piece is worn, so the menu can stay open for several purchases. Button index 4 is
        // (Back). Hidden buttons are assumed to keep their index in Show's result (reasoned, unverified in-game); the TESTPLAN checks it.
        var gearMessage = AddMessage(mod, FormIds.AutonomousGearMsg, "GooBelt_AutonomousGearMsg",
            "The Autonomous Master offers more of its steel.",
            "Equip bra (100 Septims)", "Equip posture collar (100 Septims)",
            "Equip arm cuffs (100 Septims)", "Equip leg cuffs (100 Septims)", "(Back)");
        for (var index = 0; index < GearButtonRendered.Length; index++)
        {
            gearMessage.MenuButtons[index].Conditions.Add(
                Conditions.PlayerItemCountCondition(GearButtonRendered[index], CompareOperator.EqualTo, 0));
        }
        // A blocking popup shown with Message.Show after the bra is fitted, so it cannot stack under a menu.
        AddMessage(mod, FormIds.AutonomousBraFittedMsg, "GooBelt_AutonomousBraFittedMsg", BraFittedText, "OK");
        AddMessage(mod, FormIds.McmRemoveImplantMsg, "GooBelt_McmRemoveImplantMsg",
            "Remove the Dwemer Implant? It will be destroyed.",
            "Remove", "(Back)");
        AddMessage(mod, FormIds.McmRemoveAutonomousGearMsg, "GooBelt_McmRemoveAutonomousGearMsg",
            "Remove this item from the Autonomous Master's set? It will be destroyed.",
            "Remove", "(Back)");
    }

    internal const string BraFittedText = "The bra squeezes tightly around your chest. You feel a sharp stinging from your nipples as they're pulled into the bra, locking them in place.";

    private const string StatusDescription = "Remaining: %.1f days\nFavor: %.0f\nDemerits: %.0f";

    // The rendered armor each gear menu button buys, in button order (bra, posture collar, arm cuffs, leg cuffs).
    internal static readonly FormKey[] GearButtonRendered =
    [
        FormIds.AutonomousBraRendered,
        FormIds.AutonomousCollarRendered,
        FormIds.AutonomousArmCuffsRendered,
        FormIds.AutonomousLegCuffsRendered,
    ];

    private static Message AddMessage(SkyrimMod mod, Mutagen.Bethesda.Plugins.FormKey key, string editorId,
        string description, params string[] buttons)
    {
        var message = new Message(key, mod.SkyrimRelease) { EditorID = editorId, Description = description };
        message.Flags = Message.Flag.MessageBox;
        foreach (var text in buttons)
        {
            message.MenuButtons.Add(WardedMenu.Button(text, null));
        }

        mod.Messages.Add(message);
        return message;
    }
}
