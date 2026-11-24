using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's ring's UD Special menu (docs/spec/quests/nicoles-ring.md "The ring"): one button that opens the control menu of her devices, and Back.
internal static class RingMenu
{
    // UD hides a conditional button while currentDeviceMenu_switch1 is false; GooBelt_RingRenderScript sets it once the controls are unlocked.
    public const int DevicesSwitch = 1;

    public static void Build(SkyrimMod mod)
    {
        var special = new Message(FormIds.RingSpecialMsg, mod.SkyrimRelease);
        mod.Messages.Add(special);
        special.EditorID = "GooBelt_RingSpecialMsg";
        special.Description = "The ring is warm, and listens.";
        special.Flags = Message.Flag.MessageBox;
        // GooBelt_RingRenderScript resolves the button by index: keep this order.
        special.MenuButtons.Add(WardedMenu.Button("Nicole's devices", DevicesSwitch));
        special.MenuButtons.Add(WardedMenu.Button("(Back)", null));
    }
}
