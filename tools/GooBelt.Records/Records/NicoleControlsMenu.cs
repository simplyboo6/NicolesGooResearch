using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's device controls (docs/spec/quests/nicoles-ring.md "Device controls"): the main menu and one message box per submenu. MESG text cannot
// show a current value and a button cannot be greyed, so GooBelt_NicoleMarriageScript shows the new value in a notification after each
// change. The scripts resolve buttons by index (their Main* constants and each Pick* function): keep the order.
internal static class NicoleControlsMenu
{
    internal const string MainTitle = "Nicole's devices. What should she wear?";
    internal const string DoneButton = "Done";
    internal const string BackButton = "(Back)";

    // The main menu's buttons, in the script's Main* order. Belt, Bra, Cuffs, Suit and Color open a submenu; Wards flips on one click. The next
    // round's Bondage toggle goes between Wards and Done (shift MainDone in the script and MainButtons in the verifier with it).
    internal static readonly string[] MainButtons = ["Belt", "Bra", "Cuffs", "Suit", "Color", "Wards", DoneButton];

    // The Suit submenu: three one-click toggles, then the Hood submenu, then Back.
    internal static readonly string[] SuitButtons = ["Catsuit", "Gloves", "Boots", "Hood", BackButton];

    // EditorID suffix, record, prompt and choices (each submenu ends with Back) in the script's Pick* order.
    internal static readonly (string Name, FormKey Key, string Prompt, string[] Choices)[] Groups =
    [
        ("Belt", FormIds.ControlsBeltMsg, "Which belt?", ["Warded", "Goo-Steel", "Soul-Goo", "None", BackButton]),
        ("Bra", FormIds.ControlsBraMsg, "Which bra?", ["Warded", "Goo-Steel", "None", BackButton]),
        ("Cuffs", FormIds.ControlsCuffsMsg, "Which cuffs?", ["Both", "Arms only", "Legs only", "None", BackButton]),
        ("Suit", FormIds.ControlsSuitMsg, "The suit? Each piece switches on or off.", SuitButtons),
        ("Hood", FormIds.ControlsHoodMsg, "The hood?", ["On", "Off", "Nicole chooses", BackButton]),
        ("Color", FormIds.ControlsColorMsg, "Which color?", ["Black", "Red", "White", BackButton]),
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
