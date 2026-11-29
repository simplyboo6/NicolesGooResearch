using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Goo Vibrating Implant's Special menu and its strength picker (docs/spec/devices/implant.md "Controls").
internal static class ImplantMenu
{
    // UD shows a conditional button while the matching UDCustomDeviceMain.currentDeviceMenu_switchN flag is true; the
    // script sets them in onDeviceMenuInitPost. The two unconditional buttons and (Back) follow the five switched ones.
    public const int OffSwitch = 1;
    public const int ManualSwitch = 2;
    public const int AutoReliefSwitch = 3;
    public const int AutoShockSwitch = 4;
    public const int DenialSwitch = 5;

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
        special.MenuButtons.Add(WardedMenu.Button("Set strength", null));
        special.MenuButtons.Add(WardedMenu.Button("Remove implant", null));
        special.MenuButtons.Add(WardedMenu.Button("(Back)", null));

        var strength = new Message(FormIds.ImplantStrengthMsg, mod.SkyrimRelease);
        mod.Messages.Add(strength);
        strength.EditorID = "GooBelt_ImplantStrengthMsg";
        strength.Description = "How strongly should the implant hum?";
        strength.Flags = Message.Flag.MessageBox;
        foreach (var text in new[] { "1", "2", "3", "4", "5", "(Back)" })
        {
            strength.MenuButtons.Add(WardedMenu.Button(text, null));
        }
    }
}
