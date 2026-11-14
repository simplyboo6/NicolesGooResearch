using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Warded devices' UD Special menu and its lockout duration picker (docs/SPEC.md 5.1.5).
internal static class WardedMenu
{
    // UD hides a conditional button while the matching UDCustomDeviceMain.currentDeviceMenu_switchN flag is false.
    // Switch 3 is ours for Extend; the scripts set it in onDeviceMenuInitPost.
    public const int ExtendSwitch = 3;

    public static string SwitchVariable(int number) => $"::currentDeviceMenu_switch{number}_var";

    public static void Build(SkyrimMod mod)
    {
        var special = new Message(FormIds.WardedSpecialMsg, mod.SkyrimRelease);
        mod.Messages.Add(special);
        special.EditorID = "GooBelt_WardedSpecialMsg";
        special.Description = "The runes stir, waiting for a command.";
        special.Flags = Message.Flag.MessageBox;
        // Batch B inserts the bondage buttons before Extend; the script resolves buttons by constants.
        special.MenuButtons.Add(Button("Extend the ward lockout", ExtendSwitch));
        special.MenuButtons.Add(Button("(Back)", null));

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
    private static MessageButton Button(string text, int? switchNumber)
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
