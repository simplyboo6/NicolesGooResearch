using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's device controls (docs/spec/quests/nicoles-ring.md "Device controls"): the main menu and one message box per group. MESG text cannot
// show a current value and a button cannot be greyed, so GooBelt_NicoleMarriageScript shows the new value in a notification after each
// change, and "Collar (sealed)" is a normal button that earns Nicole's collar line. The scripts resolve buttons by index (their Main*
// constants and each Pick* function): keep the order.
internal static class NicoleControlsMenu
{
    internal const string MainTitle = "Nicole's devices. What should she wear?";
    internal const string CollarButton = "Collar (sealed)";
    internal const string DoneButton = "Done";
    internal const string BackButton = "(Back)";

    // The main menu's group buttons, in the script's Main* order, then the collar and Done.
    internal static readonly string[] MainButtons =
        ["Belt", "Bra", "Arm cuffs", "Leg cuffs", "Catsuit", "Gloves", "Boots", "Hood", "Wards", CollarButton, DoneButton];

    // EditorID suffix, record, prompt and choices (each group menu ends with Back) in the script's Pick* order.
    internal static readonly (string Name, FormKey Key, string Prompt, string[] Choices)[] Groups =
    [
        ("Belt", FormIds.ControlsBeltMsg, "Which belt?", ["Warded", "Goo-Steel", "Soul-Goo", "None", BackButton]),
        ("Bra", FormIds.ControlsBraMsg, "Which bra?", ["Warded", "Goo-Steel", "None", BackButton]),
        ("ArmCuffs", FormIds.ControlsArmCuffsMsg, "Arm cuffs?", ["On", "Off", BackButton]),
        ("LegCuffs", FormIds.ControlsLegCuffsMsg, "Leg cuffs?", ["On", "Off", BackButton]),
        ("Catsuit", FormIds.ControlsCatsuitMsg, "Which catsuit?", ["Black", "Red", "Off", BackButton]),
        ("Gloves", FormIds.ControlsGlovesMsg, "Which gloves?", ["Black", "Red", "Off", BackButton]),
        ("Boots", FormIds.ControlsBootsMsg, "Which boots?", ["Black", "Red", "Off", BackButton]),
        ("Hood", FormIds.ControlsHoodMsg, "The hood?", ["Nicole chooses", "On", "Off", BackButton]),
        ("Wards", FormIds.ControlsWardsMsg, "The wards? The collar stays on either way.", ["On", "Off", BackButton]),
    ];

    public static void Build(SkyrimMod mod)
    {
        AddMessage(mod, FormIds.ControlsMainMsg, "GooBelt_ControlsMainMsg", MainTitle, MainButtons);
        foreach (var (name, key, prompt, choices) in Groups)
        {
            AddMessage(mod, key, $"GooBelt_Controls{name}Msg", prompt, choices);
        }
    }

    private static void AddMessage(SkyrimMod mod, FormKey key, string editorId, string text, string[] buttons)
    {
        var message = new Message(key, mod.SkyrimRelease);
        mod.Messages.Add(message);
        message.EditorID = editorId;
        message.Description = text;
        message.Flags = Message.Flag.MessageBox;
        foreach (var button in buttons)
        {
            message.MenuButtons.Add(WardedMenu.Button(button, null));
        }
    }
}
