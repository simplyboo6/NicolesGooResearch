using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Dwemer Implant's Special menu and its strength picker (docs/spec/devices/implant.md "Controls").
internal static class ImplantMenu
{
    // UD shows a conditional button while the matching UDCustomDeviceMain.currentDeviceMenu_switchN flag is true; the
    // script sets them in onDeviceMenuInitPost. Set strength is hidden while the Autonomous Master owns the implant, and the
    // Autonomous Master entry is switch 6 because it is hidden while a belt seals the implant unless early release applies.
    public const int OffSwitch = 1;
    public const int ManualSwitch = 2;
    public const int AutoReliefSwitch = 3;
    public const int AutoShockSwitch = 4;
    public const int DenialSwitch = 5;
    public const int AutonomousSwitch = 6;

    // The Master picks the strength while its contract runs, so the picker is hidden then. The AM script's conditional
    // ActiveState property is the condition; the implant has only UD's switches 1-6, all already used.
    private static MessageButton StrengthButton()
    {
        var button = new MessageButton { Text = "Set strength" };
        var data = new GetVMQuestVariableConditionData
        {
            RunOnType = Condition.RunOnType.Subject,
            VariableName = "::ActiveState_var",
        };
        data.Quest = new FormLinkOrIndex<IQuestGetter>(data, FormIds.AutonomousMasterQuest);
        button.Conditions.Add(new ConditionFloat
        {
            CompareOperator = CompareOperator.EqualTo,
            ComparisonValue = 0f,
            Data = data,
        });
        // A chastity belt seals the implant's strength control too: hide Set strength whenever any DD belt is worn.
        button.Conditions.Add(Conditions.PlayerWearsKeywordCondition(GameForms.ZadDeviousBelt, CompareOperator.EqualTo, 0));
        return button;
    }

    public static void Build(SkyrimMod mod)
    {
        // The scripts resolve buttons by absolute index (GooBelt_ImplantRenderScript's Menu constants): keep this order.
        var special = new Message(FormIds.ImplantSpecialMsg, mod.SkyrimRelease);
        mod.Messages.Add(special);
        special.EditorID = "GooBelt_ImplantSpecialMsg";
        special.Description = "The implant waits for a command.";
        special.Flags = Message.Flag.MessageBox;
        special.MenuButtons.Add(WardedMenu.Button("Off", OffSwitch));
        special.MenuButtons.Add(WardedMenu.Button("Manual", ManualSwitch));
        special.MenuButtons.Add(WardedMenu.Button("Auto relief", AutoReliefSwitch));
        special.MenuButtons.Add(WardedMenu.Button("Auto shock", AutoShockSwitch));
        special.MenuButtons.Add(WardedMenu.Button("Denial", DenialSwitch));
        special.MenuButtons.Add(StrengthButton());
        special.MenuButtons.Add(WardedMenu.Button("Autonomous Master", AutonomousSwitch));
        special.MenuButtons.Add(WardedMenu.Button("(Back)", null));

        var strength = new Message(FormIds.ImplantStrengthMsg, mod.SkyrimRelease);
        mod.Messages.Add(strength);
        strength.EditorID = "GooBelt_ImplantStrengthMsg";
        strength.Description = "How strongly should the implant hum?";
        strength.Flags = Message.Flag.MessageBox;
        foreach (var text in new[] { "Very weak", "Weak", "Vibrating", "Strong", "Very strong", "(Back)" })
        {
            strength.MenuButtons.Add(WardedMenu.Button(text, null));
        }
    }
}
