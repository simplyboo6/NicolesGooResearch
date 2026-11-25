using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's Ring batch B5 (docs/spec/quests/nicoles-ring.md "Device controls"): the control menus, the bark topics, the script wiring and the
// scripts' source. Literal IDs, button texts and lines, independent of the builder. The two new Nicole-only pieces are covered by
// SuitDevicesVerifier (the same flags and keywords as the other thirteen) and EvolutionVerifier (the controller links their pairs).
internal static partial class NicoleMarriageVerifier
{
    // The main menu: one button per group, the sealed collar (a normal button) and Done.
    private static readonly string[] ControlsMainButtons =
        ["Belt", "Bra", "Cuffs", "Catsuit", "Gloves", "Boots", "Hood", "Wards", "Collar (sealed)", "Done"];

    // Group menus in FormID order from 000A8B (000A8E is retired): EditorID, choices (each ends with Back).
    private static readonly (uint Id, string EditorId, string[] Buttons)[] ControlsGroups =
    [
        (0xA8B, "GooBelt_ControlsBeltMsg", ["Warded", "Goo-Steel", "Soul-Goo", "None", "(Back)"]),
        (0xA8C, "GooBelt_ControlsBraMsg", ["Warded", "Goo-Steel", "None", "(Back)"]),
        (0xA8D, "GooBelt_ControlsCuffsMsg", ["Both", "Arms only", "Legs only", "None", "(Back)"]),
        (0xA8F, "GooBelt_ControlsCatsuitMsg", ["Black", "Red", "Off", "(Back)"]),
        (0xA90, "GooBelt_ControlsGlovesMsg", ["Black", "Red", "Off", "(Back)"]),
        (0xA91, "GooBelt_ControlsBootsMsg", ["Black", "Red", "Off", "(Back)"]),
        (0xA92, "GooBelt_ControlsHoodMsg", ["Nicole chooses", "On", "Off", "(Back)"]),
        (0xA93, "GooBelt_ControlsWardsMsg", ["On", "Off", "(Back)"]),
    ];

    // Property name on the marriage script, topic ID, topic and INFO EditorID stem, line (spec "Barks"). The INFO is the topic + 1.
    private static readonly (string Property, uint Topic, string Name, string Line)[] ControlsBarks =
    [
        ("BarkApplying", 0xA94, "Applying", "Hold on. One piece at a time."),
        ("BarkBusy", 0xA96, "Busy", "I'm still being fitted. Give me a moment."),
        ("BarkOff", 0xA98, "Off", "I'll find something else to wear. Or not."),
        ("BarkWardsOff", 0xA9A, "WardsOff", "The wards are down. Other people's toys can reach me now. Be sure that's what you want."),
        ("BarkWardsOn", 0xA9C, "WardsOn", "Wards restored. Nothing gets locked on me unless you say so."),
        ("BarkHood", 0xA9E, "Hood", "I'll decide when I need the hood. I usually do."),
        ("BarkCollar", 0xAA0, "Collar", "Not the collar. Never the collar."),
    ];

    private static void VerifyControls(VerificationContext context, Quest quest, FormKey nicole, string repoRoot)
    {
        VerifyControlsMenus(context);
        VerifyControlsBarks(context, quest, nicole);
        VerifyControlsWiring(context, quest);
        VerifyControlsScriptSources(context, repoRoot);
    }

    private static void VerifyControlsMenus(VerificationContext context)
    {
        var mod = context.Mod;
        var main = mod.Messages.SingleOrDefault(message => message.FormKey == new FormKey(GooBelt, 0xA8A));
        context.Check("the controls main MESG is GooBelt_ControlsMainMsg at 000A8A with text",
            main is not null && main.EditorID == "GooBelt_ControlsMainMsg" && !string.IsNullOrWhiteSpace(main.Description.String));
        context.Check("the main menu is a message box with 10 buttons: eight groups (arm and leg cuffs merged), \"Collar (sealed)\" at index 9 and \"Done\" last, none conditioned",
            main is not null && main.Flags.HasFlag(Message.Flag.MessageBox)
            && main.MenuButtons.Select(button => button.Text.String).SequenceEqual(ControlsMainButtons)
            && main.MenuButtons.All(button => button.Conditions.Count == 0));
        foreach (var (id, editorId, buttons) in ControlsGroups)
        {
            var menu = mod.Messages.SingleOrDefault(message => message.FormKey == new FormKey(GooBelt, id));
            context.Check($"{editorId} at {id:X6} is a message box with text and the buttons {string.Join(", ", buttons)}",
                menu is not null && menu.EditorID == editorId && menu.Flags.HasFlag(Message.Flag.MessageBox) && !string.IsNullOrWhiteSpace(menu.Description.String)
                && menu.MenuButtons.Select(button => button.Text.String).SequenceEqual(buttons)
                && menu.MenuButtons.All(button => button.Conditions.Count == 0));
        }

        context.Check("thirteen message records (the Warded menu, the restraints' menu, the lockout picker, the ring's menu, the controls main menu and eight group menus)",
            mod.Messages.Count == 13);
    }

    private static void VerifyControlsBarks(VerificationContext context, Quest quest, FormKey nicole)
    {
        var mod = context.Mod;
        foreach (var (property, topicId, name, line) in ControlsBarks)
        {
            var topic = mod.DialogTopics.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, topicId));
            context.Check($"{property}: topic {topicId:X6} GooBelt_NicoleControls{name}Topic is a Miscellaneous topic of the marriage quest",
                topic?.EditorID == $"GooBelt_NicoleControls{name}Topic" && topic.Category == DialogTopic.CategoryEnum.Misc
                && topic.Quest.FormKeyNullable == quest.FormKey && topic.Branch.IsNull);
            var info = topic?.Responses.SingleOrDefault();
            context.Check($"{property}: one INFO {topicId + 1:X6} GooBelt_NicoleControls{name}Info, GetIsID Nicole only, saying \"{line}\"",
                info is not null && info.FormKey == new FormKey(GooBelt, topicId + 1) && info.EditorID == $"GooBelt_NicoleControls{name}Info"
                && info.Conditions.Select(condition => Describe(condition, nicole)).SequenceEqual([IsNicole])
                && info.Responses.Select(response => response.Text.String).SequenceEqual([line])
                && info.LinkTo.Count == 0);
        }
    }

    private static void VerifyControlsWiring(VerificationContext context, Quest quest)
    {
        var mod = context.Mod;
        var marriage = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_NicoleMarriageScript");
        context.Check("the marriage script links the controls main menu, the eight group menus and the seven bark topics",
            marriage is not null && context.ObjectProperty(marriage, "ControlsMainMsg") == new FormKey(GooBelt, 0xA8A)
            && ControlsGroups.All(group => context.ObjectProperty(marriage, group.EditorId.Replace("GooBelt_", string.Empty)) == new FormKey(GooBelt, group.Id))
            && ControlsBarks.All(bark => context.ObjectProperty(marriage, bark.Property) == new FormKey(GooBelt, bark.Topic)));

        var main = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooProtection");
        var controller = main?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_QuestController");
        context.Check("the quest controller links the marriage quest as NicoleMarriage and the two new pairs (000A86-000A89)",
            controller is not null && context.ObjectProperty(controller, "NicoleMarriage") == quest.FormKey
            && context.ObjectProperty(controller, "NicoleSoulGooBeltInventory") == new FormKey(GooBelt, 0xA86)
            && context.ObjectProperty(controller, "NicoleSoulGooBeltRendered") == new FormKey(GooBelt, 0xA87)
            && context.ObjectProperty(controller, "NicoleGooSteelBraInventory") == new FormKey(GooBelt, 0xA88)
            && context.ObjectProperty(controller, "NicoleGooSteelBraRendered") == new FormKey(GooBelt, 0xA89));
    }

    private static void VerifyControlsScriptSources(VerificationContext context, string repoRoot)
    {
        string Read(string name)
        {
            var path = Path.Combine(repoRoot, "Scripts", "Source", $"{name}.psc");
            return File.Exists(path) ? File.ReadAllText(path).Replace("\r\n", "\n") : string.Empty;
        }

        var quest = Read("GooBelt_NicoleMarriageScript");
        context.Check("OpenDeviceControls is no longer a stub: it loops the main menu, stores each choice and applies off the menu thread",
            quest.Contains("Bool Function OpenDeviceControls()", StringComparison.Ordinal)
            && quest.Contains("ControlsMainMsg.Show()", StringComparison.Ordinal)
            && quest.Contains("FinishControls()", StringComparison.Ordinal)
            && quest.Contains("RegisterForSingleUpdate(ApplyDelaySeconds)", StringComparison.Ordinal));
        context.Check("Done applies only while Nicole's 3D is loaded and UD is not busy (the busy bark, then a retry from OnUpdate); away, the choice is only stored",
            quest.Contains("loc_nicole.Is3DLoaded()", StringComparison.Ordinal) && quest.Contains("SayBark(BarkBusy)", StringComparison.Ordinal)
            && quest.Contains("RegisterForSingleUpdate(ApplyRetrySeconds)", StringComparison.Ordinal)
            && quest.Contains("if _applyPending\n        ApplyControls()", StringComparison.Ordinal));
        context.Check("the collar button says the collar line and the controls store their defaults when they unlock",
            quest.Contains("SayBark(BarkCollar)", StringComparison.Ordinal) && quest.Contains("loc_controller.StoreDefaultNicoleChoices()", StringComparison.Ordinal));
        context.Check("the marriage script keeps no script-level array (save compatibility)",
            !System.Text.RegularExpressions.Regex.IsMatch(quest, @"^\w+\[\]\s+(?:Property\s+)?\w+", System.Text.RegularExpressions.RegexOptions.Multiline));

        var controller = Read("GooBelt_QuestController");
        context.Check("EquipNicoleSet's first branch is the stored choices once the controls are unlocked (the stage-based set is the fallback)",
            controller.Contains("    if AreNicoleControlsUnlocked()\n        EquipNicoleChosenSet(loc_nicole)\n    elseif IsSoulGooOutfitDue() || IsRedOutfitDue()", StringComparison.Ordinal)
            && controller.Contains("Bool Function AreNicoleControlsUnlocked()", StringComparison.Ordinal)
            && controller.Contains("return NicoleMarriage && NicoleMarriage.AreControlsUnlocked()", StringComparison.Ordinal));
        // A divorce clears the choices and runs the stage-based set, which must take off every belt and bra the chosen branch could have put on.
        var equipSet = controller[controller.IndexOf("Function EquipNicoleSet()", StringComparison.Ordinal)..];
        var redBranch = equipSet.IndexOf("elseif IsSoulGooOutfitDue() || IsRedOutfitDue()", StringComparison.Ordinal);
        var wardedBranch = equipSet.IndexOf("elseif IsWardedSetDue()", StringComparison.Ordinal);
        var stageBranch = equipSet.IndexOf("elseif GetStage() >= 70", StringComparison.Ordinal);
        var stageEnd = equipSet.IndexOf("endif", stageBranch < 0 ? 0 : stageBranch, StringComparison.Ordinal);
        bool Removes(int from, int to, string piece) =>
            from >= 0 && to > from && equipSet[from..to].Contains($"WearNicolePiece(loc_nicole, Nicole{piece}Inventory, Nicole{piece}Rendered, False)", StringComparison.Ordinal);
        context.Check("every stage-based branch of EquipNicoleSet removes the belts and bras only the chosen set can wear (Soul-Goo belt, Goo-Steel belt and bra, plus the Warded belt and bra where it does not relock them)",
            new[] { "GooSteelBelt", "SoulGooBelt", "GooSteelBra", "WardedBra" }.All(piece => Removes(redBranch, wardedBranch, piece))
            && new[] { "GooSteelBelt", "SoulGooBelt", "GooSteelBra", "WardedBelt", "WardedBra" }.All(piece => Removes(wardedBranch, stageBranch, piece))
            && new[] { "GooSteelBelt", "SoulGooBelt", "GooSteelBra" }.All(piece => Removes(stageBranch, stageEnd, piece)));
        context.Check("IsNicoleSetPiece and IsHoodDue follow the stored choices once the controls are unlocked",
            controller.Contains("Bool Function IsNicoleSetPiece(Form akItem)\n    if AreNicoleControlsUnlocked()\n        return IsChosenNicolePiece(akItem)", StringComparison.Ordinal)
            && controller.Contains("Bool Function IsHoodDue()\n    if AreNicoleControlsUnlocked()", StringComparison.Ordinal)
            && controller.Contains("GetNicoleChoice(GroupHood)", StringComparison.Ordinal));
        context.Check("the chosen set always wears the Warded collar and removes the alternatives of each group first",
            controller.Contains("WearNicolePiece(akNicole, NicoleWardedCollarInventory, NicoleWardedCollarRendered, True)", StringComparison.Ordinal)
            && controller.Contains("Function WearNicoleChoice(", StringComparison.Ordinal));
        context.Check("a piece taken off is destroyed: WearNicolePiece removes through RemoveDeviceWithRetries with abDestroy and abCountInventory true",
            controller.Contains("RemoveDeviceWithRetries(akNicole, UDCDmain, akInventory, akRendered, None, True, True, \\", StringComparison.Ordinal));
        context.Check("the Wards group is the watcher's own key and the wards choice keeps no other effect",
            Read("GooBelt_Utils").Contains("String Function RingCtlKey(String asGroup) Global\n    return \"GooBelt_RingCtl_\" + asGroup", StringComparison.Ordinal)
            && Read("GooBelt_Utils").Contains("return \"GooBelt_RingCtl_Wards\"", StringComparison.Ordinal)
            && controller.Contains("String Property GroupWards = \"Wards\" AutoReadOnly", StringComparison.Ordinal));
    }
}
