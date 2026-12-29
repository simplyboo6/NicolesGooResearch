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
        // The Pet destination has a compass objective: the glow can be around a corner, so the direction must not
        // depend on line of sight. The alias is filled with the runtime mark while the task is active.
        quest.Aliases.Add(new QuestAlias
        {
            ID = 0,
            Name = "PetMark",
            Type = QuestAlias.TypeEnum.Reference,
            Flags = QuestAlias.Flag.Optional,
        });
        quest.Objectives.Add(BuildHelpers.Objective(10, "Reach the mark", 0));

        var script = BuildHelpers.Script("GooBelt_AutonomousMasterScript");
        script.Properties.Add(BuildHelpers.ObjectProperty("ImplantRendered", FormIds.ImplantRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("BeltInventory", FormIds.AutonomousBeltInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("BeltRendered", FormIds.AutonomousBeltRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("PetSuitInventory", FormIds.AutonomousPetSuitInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("PetSuitRendered", FormIds.AutonomousPetSuitRendered));
        script.Properties.Add(BuildHelpers.ObjectProperty("PetMarkBase", FormIds.AutonomousPetMark));
        script.Properties.Add(BuildHelpers.ObjectProperty("Gold", GameForms.Gold));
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
        // The status texts take Remaining (days) and Favor through Message.Show.
        AddMessage(mod, FormIds.AutonomousStatusMsg, "GooBelt_AutonomousStatusMsg", StatusDescription,
            "End contract (early release)", "Spend Favor", "Manage the Master's gear", "(Back)");
        AddMessage(mod, FormIds.AutonomousStatusBackMsg, "GooBelt_AutonomousStatusBackMsg", StatusDescription,
            "Spend Favor", "Manage the Master's gear", "(Back)");
        AddMessage(mod, FormIds.AutonomousSpendMsg, "GooBelt_AutonomousSpendMsg",
            "Favor: %.0f\nRemaining: %.1f days",
            "Remove a day (50 Favor)", "Allow an orgasm (25 Favor)", "(Back)");
        // Each purchase button hides while its piece is worn or its fit is queued, so the menu can be shown again after each pick.
        // Button index 4 is (Back). Hidden buttons are assumed to keep their index in Show's result and a MESG condition is assumed
        // to read a global (both reasoned, unverified in-game); the TESTPLAN checks it.
        var gearMessage = AddMessage(mod, FormIds.AutonomousGearMsg, "GooBelt_AutonomousGearMsg",
            "The Autonomous Master offers more of its steel.",
            "Equip bra (100 Septims)", "Equip posture collar (100 Septims)",
            "Equip arm cuffs (100 Septims)", "Equip leg cuffs (100 Septims)", "(Back)");
        // Two conditions per button, ANDed (the Or flag stays unset: Mutagen's default Condition.Flag is none, i.e. AND): the piece is
        // not worn, and its pending global is 0 (no fit queued). The pending global hides the button the moment it is picked.
        for (var index = 0; index < GearButtonRendered.Length; index++)
        {
            gearMessage.MenuButtons[index].Conditions.Add(
                Conditions.PlayerItemCountCondition(GearButtonRendered[index], CompareOperator.EqualTo, 0));
            gearMessage.MenuButtons[index].Conditions.Add(
                Conditions.GlobalCondition(GearButtonPending[index], CompareOperator.EqualTo, 0));
        }

        foreach (var (key, editorId) in new[]
        {
            (FormIds.AutonomousBraPending, "GooBelt_AutonomousBraPending"),
            (FormIds.AutonomousCollarPending, "GooBelt_AutonomousCollarPending"),
            (FormIds.AutonomousArmCuffsPending, "GooBelt_AutonomousArmCuffsPending"),
            (FormIds.AutonomousLegCuffsPending, "GooBelt_AutonomousLegCuffsPending"),
        })
        {
            var global = new GlobalShort(mod) { EditorID = editorId, Data = 0 };
            global.WithFormKey(key);
            mod.Globals.Add(global);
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

    private const string StatusDescription = "Remaining: %.1f days\nFavor: %.0f";

    // The rendered armor each gear menu button buys, in button order (bra, posture collar, arm cuffs, leg cuffs).
    internal static readonly FormKey[] GearButtonRendered =
    [
        FormIds.AutonomousBraRendered,
        FormIds.AutonomousCollarRendered,
        FormIds.AutonomousArmCuffsRendered,
        FormIds.AutonomousLegCuffsRendered,
    ];

    // The pending global of each gear menu button, in the same order.
    internal static readonly FormKey[] GearButtonPending =
    [
        FormIds.AutonomousBraPending,
        FormIds.AutonomousCollarPending,
        FormIds.AutonomousArmCuffsPending,
        FormIds.AutonomousLegCuffsPending,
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
