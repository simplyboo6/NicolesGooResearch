using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Warded devices' UD Special menu and its lockout duration picker (docs/spec/devices/warded.md "Warded Special menu (start or extend the lockout)").
internal static class WardedMenu
{
    // UD hides a conditional button while the matching UDCustomDeviceMain.currentDeviceMenu_switchN flag is false.
    // Switches 1 to 5 are ours: Engage, Release bondage mode, Extend, Release arms and Start lockout; the scripts set
    // them in onDeviceMenuInitPost.
    public const int EngageSwitch = 1;
    public const int ReleaseBondageSwitch = 2;
    public const int ExtendSwitch = 3;
    public const int ReleaseArmsSwitch = 4;
    public const int StartLockoutSwitch = 5;
    // The arm restraints' own menu uses switch 1 for its single button.
    public const int RestraintReleaseSwitch = 1;

    public static string SwitchVariable(int number) => $"::currentDeviceMenu_switch{number}_var";

    public static void Build(SkyrimMod mod)
    {
        var special = new Message(FormIds.WardedSpecialMsg, mod.SkyrimRelease);
        mod.Messages.Add(special);
        special.EditorID = "GooBelt_WardedSpecialMsg";
        special.Description = "The runes stir, waiting for a command.";
        special.Flags = Message.Flag.MessageBox;
        // The scripts resolve buttons by index (GooBelt_DeviceRenderScript's Menu constants): keep this order.
        special.MenuButtons.Add(Button("Engage bondage mode", EngageSwitch));
        special.MenuButtons.Add(Button("Release bondage mode", ReleaseBondageSwitch));
        special.MenuButtons.Add(Button("Release your arms for an hour", ReleaseArmsSwitch));
        special.MenuButtons.Add(Button("Extend the ward lockout", ExtendSwitch));
        special.MenuButtons.Add(Button("Start a ward lockout", StartLockoutSwitch));
        special.MenuButtons.Add(Button("(Back)", null));

        // The arm restraints' own Special menu (GooBelt_BondageRenderScript).
        var restraint = new Message(FormIds.BondageSpecialMsg, mod.SkyrimRelease);
        mod.Messages.Add(restraint);
        restraint.EditorID = "GooBelt_BondageSpecialMsg";
        restraint.Description = "The goo holds fast, waiting for a command.";
        restraint.Flags = Message.Flag.MessageBox;
        restraint.MenuButtons.Add(Button("Release your arms for an hour", RestraintReleaseSwitch));
        restraint.MenuButtons.Add(Button("(Back)", null));

        var lockout = new Message(FormIds.WardedLockoutMsg, mod.SkyrimRelease);
        mod.Messages.Add(lockout);
        lockout.EditorID = "GooBelt_WardedLockoutMsg";
        lockout.Description = "How long should the wards hold you?";
        lockout.Flags = Message.Flag.MessageBox;
        foreach (var text in new[] { "Up to a day", "One to three days", "Three to seven days", "One to two weeks", "(Back)" })
        {
            lockout.MenuButtons.Add(Button(text, null));
        }
    }

    // Encoded exactly like UD's own conditional buttons (UD_DefaultCustomPanelGag_SpecialInteractionMsg):
    // GetVMQuestVariable on the subject, UDCustomDeviceMain, EqualTo 1, no flags.
    internal static MessageButton Button(string text, int? switchNumber)
    {
        var button = new MessageButton { Text = text };
        if (switchNumber is { } number)
        {
            var data = new GetVMQuestVariableConditionData
            {
                RunOnType = Condition.RunOnType.Subject,
                VariableName = SwitchVariable(number),
            };
            data.Quest = new FormLinkOrIndex<IQuestGetter>(data, GameForms.UdCustomDeviceQuest);
            button.Conditions.Add(new ConditionFloat
            {
                CompareOperator = CompareOperator.EqualTo,
                ComparisonValue = 1f,
                Data = data,
            });
        }

        return button;
    }
}
