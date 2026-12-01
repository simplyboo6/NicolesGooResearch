using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Warded Special menu (docs/spec/devices/warded.md "Warded Special menu (start or extend the lockout)"). Expectations are written out independently of the builder.
internal static class WardedMenuVerifier
{
    private static readonly string[] WardedRendered =
    [
        "GooBelt_WardedBelt_Rendered", "GooBelt_WardedBra_Rendered", "GooBelt_WardedCollar_Rendered",
        "GooBelt_WardedArmCuffs_Rendered", "GooBelt_WardedLegCuffs_Rendered",
    ];

    private static readonly string[] MenuProperties =
        ["HasWardedMenu", "UD_SpecialMenuInteraction", "UD_SpecialMenuInteractionWH", "WardedLockoutMsg"];

    public static void Verify(VerificationContext context)
    {
        var mod = context.Mod;
        var special = mod.Messages.SingleOrDefault(message => message.EditorID == "GooBelt_WardedSpecialMsg");
        context.Check("Warded special MESG exists at 0008A9", special?.FormKey == FormIds.WardedSpecialMsg);
        if (special is not null)
        {
            context.Check("Warded special MESG is a message box with seven buttons (the gag and arms releases included)",
                special.Flags.HasFlag(Message.Flag.MessageBox) && special.MenuButtons.Count == 7);
            context.Check("Warded special MESG has text", !string.IsNullOrWhiteSpace(special.Description.String));
            // Button order is the script's Menu constants (GooBelt_DeviceRenderScript): engage, release bondage mode,
            // remove gag, release arms, extend, start lockout; each shown by its own UD switch.
            (string Text, int Switch)[] buttons =
            [
                ("Engage bondage mode", 1),
                ("Release bondage mode", 2),
                ("Remove gag for an hour", 6),
                ("Release arm bindings for an hour", 4),
                ("Extend the ward lockout", 3),
                ("Start a ward lockout", 5),
            ];
            for (var index = 0; index < buttons.Length; index++)
            {
                var button = special.MenuButtons.ElementAtOrDefault(index);
                var (text, switchNumber) = buttons[index];
                context.Check($"Warded special MESG button {index} is {text}, conditioned only on UD's switch{switchNumber} quest variable",
                    button?.Text.String == text
                    && button.Conditions.Count == 1
                    && button.Conditions[0] is ConditionFloat condition
                    && condition.CompareOperator == CompareOperator.EqualTo
                    && condition.ComparisonValue == 1f
                    && condition.Flags == 0
                    && condition.Data is GetVMQuestVariableConditionData data
                    && data.RunOnType == Condition.RunOnType.Subject
                    && data.Quest.Link.FormKey == GameForms.UdCustomDeviceQuest
                    && data.VariableName == $"::currentDeviceMenu_switch{switchNumber}_var");
            }

            var back = special.MenuButtons.ElementAtOrDefault(6);
            context.Check("Warded special MESG last button is (Back) with no conditions",
                back?.Text.String == "(Back)" && back.Conditions.Count == 0);
        }

        var lockout = mod.Messages.SingleOrDefault(message => message.EditorID == "GooBelt_WardedLockoutMsg");
        context.Check("Warded lockout MESG exists at 0008AA", lockout?.FormKey == FormIds.WardedLockoutMsg);
        if (lockout is not null)
        {
            context.Check("Warded lockout MESG is a message box with text",
                lockout.Flags.HasFlag(Message.Flag.MessageBox) && !string.IsNullOrWhiteSpace(lockout.Description.String));
            context.Check("Warded lockout MESG has the five duration buttons, none conditioned",
                lockout.MenuButtons.Select(button => button.Text.String).SequenceEqual(
                    ["Up to a day", "One to three days", "Three to seven days", "One to two weeks", "(Back)"])
                && lockout.MenuButtons.All(button => button.Conditions.Count == 0));
        }

        context.Check("twenty-five message records (the Warded menu, the restraints' menu, the lockout picker, the seven device-control menus, the main one doubling as the ring's Special menu, the implant's two, the MCM's two ring confirmations and the Autonomous Master's seven; NicoleMarriageVerifier pins the seven, ImplantVerifier the two and McmVerifier the two)", mod.Messages.Count == 25);

        foreach (var armor in mod.Armors)
        {
            var script = armor.VirtualMachineAdapter?.Scripts
                .FirstOrDefault(candidate => candidate.Properties.Any(property => MenuProperties.Contains(property.Name)));
            if (armor.EditorID is "GooBelt_SoulGooBinding_Rendered" or "GooBelt_NicoleRing_Rendered" or "GooBelt_Implant_Rendered"
                || (armor.EditorID is { } editorId && System.Text.RegularExpressions.Regex.IsMatch(editorId, "^GooBelt_SoulGoo(Red|White)?(Armbinder|Boxbinder|Butterfly)_Rendered$|^GooBelt_SoulGoo(Black|Red|White)Gag_Rendered$")))
            {
                // The restraints and the large ball gags use the shared bondage menu, the ring and the implant their own;
                // BondageVerifier, NicoleMarriageVerifier and ImplantVerifier check them.
                continue;
            }

            if (!WardedRendered.Contains(armor.EditorID))
            {
                context.Check($"{armor.EditorID} sets no Warded menu property", script is null);
                continue;
            }

            context.Check($"{armor.EditorID} has the Warded menu",
                script is not null
                && context.BoolProperty(script, "HasWardedMenu") == true
                && context.ObjectProperty(script, "UD_SpecialMenuInteraction") == FormIds.WardedSpecialMsg
                && context.ObjectProperty(script, "UD_SpecialMenuInteractionWH") == FormIds.WardedSpecialMsg
                && context.ObjectProperty(script, "WardedLockoutMsg") == FormIds.WardedLockoutMsg);
        }
    }
}
