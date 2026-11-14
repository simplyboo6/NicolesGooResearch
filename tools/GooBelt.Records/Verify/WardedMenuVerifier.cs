using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Warded Special menu (docs/SPEC.md 5.1.5). Expectations are written out independently of the builder.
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
        context.Check("Warded special MESG exists at 0008A9", special?.FormKey == new FormKey(GameForms.GooBelt, 0x0008A9));
        if (special is not null)
        {
            context.Check("Warded special MESG is a message box with two buttons",
                special.Flags.HasFlag(Message.Flag.MessageBox) && special.MenuButtons.Count == 2);
            context.Check("Warded special MESG has text", !string.IsNullOrWhiteSpace(special.Description.String));
            var extend = special.MenuButtons.ElementAtOrDefault(0);
            context.Check("Warded special MESG button 0 is Extend", extend?.Text.String == "Extend the ward lockout");
            context.Check("Extend is conditioned only on UD's switch3 quest variable",
                extend is not null
                && extend.Conditions.Count == 1
                && extend.Conditions[0] is ConditionFloat condition
                && condition.CompareOperator == CompareOperator.EqualTo
                && condition.ComparisonValue == 1f
                && condition.Flags == 0
                && condition.Data is GetVMQuestVariableConditionData data
                && data.RunOnType == Condition.RunOnType.Subject
                && data.Quest.Link.FormKey == new FormKey(GameForms.UnforgivingDevices, 0x15E73C)
                && data.VariableName == "::currentDeviceMenu_switch3_var");
            var back = special.MenuButtons.ElementAtOrDefault(1);
            context.Check("Warded special MESG last button is (Back) with no conditions",
                back?.Text.String == "(Back)" && back.Conditions.Count == 0);
        }

        var lockout = mod.Messages.SingleOrDefault(message => message.EditorID == "GooBelt_WardedLockoutMsg");
        context.Check("Warded lockout MESG exists at 0008AA", lockout?.FormKey == new FormKey(GameForms.GooBelt, 0x0008AA));
        if (lockout is not null)
        {
            context.Check("Warded lockout MESG is a message box with text",
                lockout.Flags.HasFlag(Message.Flag.MessageBox) && !string.IsNullOrWhiteSpace(lockout.Description.String));
            context.Check("Warded lockout MESG has the five duration buttons, none conditioned",
                lockout.MenuButtons.Select(button => button.Text.String).SequenceEqual(
                    ["Up to a day", "One to three days", "Three to seven days", "One to two weeks", "(Back)"])
                && lockout.MenuButtons.All(button => button.Conditions.Count == 0));
        }

        context.Check("two message records", mod.Messages.Count == 2);

        foreach (var armor in mod.Armors)
        {
            var script = armor.VirtualMachineAdapter?.Scripts
                .FirstOrDefault(candidate => candidate.Properties.Any(property => MenuProperties.Contains(property.Name)));
            if (armor.EditorID == "GooBelt_SoulGooGag_Rendered")
            {
                // The panel gag uses UD's own Special menu; BondageVerifier checks it.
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
                && context.ObjectProperty(script, "UD_SpecialMenuInteraction") == new FormKey(GameForms.GooBelt, 0x0008A9)
                && context.ObjectProperty(script, "UD_SpecialMenuInteractionWH") == new FormKey(GameForms.GooBelt, 0x0008A9)
                && context.ObjectProperty(script, "WardedLockoutMsg") == new FormKey(GameForms.GooBelt, 0x0008AA));
        }
    }
}
