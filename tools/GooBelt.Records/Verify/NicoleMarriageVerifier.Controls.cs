using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's Ring batch B5 (docs/spec/quests/nicoles-ring.md "Device controls"): the control menus, the bark topics, the script wiring and the
// scripts' source. Literal IDs, button texts and lines, independent of the builder. The two new Nicole-only pieces are covered by
// SuitDevicesVerifier (the same flags and keywords as the other thirteen) and EvolutionVerifier (the controller links their pairs).
internal static partial class NicoleMarriageVerifier
{
    // The main menu: Belt, Bra, Cuffs, Suit and Color open a submenu, Wards and Bondage are toggles, then Done.
    private static readonly string[] ControlsMainButtons = ["Belt", "Bra", "Cuffs", "Suit", "Color", "Wards", "Bondage", "Done"];

    // Submenus: EditorID, choices (each ends with Back). 000A8E, 000A8F-000A91 and 000A93 are retired; Suit and Color sit at 000AD4 and 000AD5.
    private static readonly (uint Id, string EditorId, string[] Buttons)[] ControlsGroups =
    [
        (0xA8B, "GooBelt_ControlsBeltMsg", ["Warded", "Goo-Steel", "Soul-Goo", "None", "(Back)"]),
        (0xA8C, "GooBelt_ControlsBraMsg", ["Warded", "Goo-Steel", "None", "(Back)"]),
        (0xA8D, "GooBelt_ControlsCuffsMsg", ["Both", "Arms only", "Legs only", "None", "(Back)"]),
        (0xAD4, "GooBelt_ControlsSuitMsg", ["Catsuit", "Gloves", "Boots", "Hood", "(Back)"]),
        (0xA92, "GooBelt_ControlsHoodMsg", ["On", "Off", "Nicole chooses", "(Back)"]),
        (0xAD5, "GooBelt_ControlsColorMsg", ["Black", "Red", "White", "(Back)"]),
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
        context.Check("the main menu is a message box with 8 buttons: Belt, Bra, Cuffs, Suit, Color, Wards and Bondage (toggles) and Done last, with no Collar button, none conditioned",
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

        // The retired menus and the collar bark are never reused: nothing in the plugin sits at their FormIDs.
        context.Check("the retired menu and collar bark FormIDs (000A8E-000A91, 000A93, 000AA0, 000AA1) hold no record",
            new uint[] { 0xA8E, 0xA8F, 0xA90, 0xA91, 0xA93, 0xAA0, 0xAA1 }
                .All(id => !mod.EnumerateMajorRecords().Any(record => record.FormKey == new FormKey(GooBelt, id))));
        context.Check("no controls menu has a Collar button and no collar bark topic exists",
            main is not null && main.MenuButtons.All(button => button.Text.String?.Contains("Collar", StringComparison.OrdinalIgnoreCase) != true)
            && mod.DialogTopics.All(topic => topic.EditorID != "GooBelt_NicoleControlsCollarTopic"));
        context.Check("twenty-eight message records (the previous 25 plus the three Dwemer Control acquisition popups)",
            mod.Messages.Count == 28);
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
        context.Check("the marriage script links the controls main menu, the six submenus and the six bark topics",
            marriage is not null && context.ObjectProperty(marriage, "ControlsMainMsg") == new FormKey(GooBelt, 0xA8A)
            && ControlsGroups.All(group => context.ObjectProperty(marriage, group.EditorId.Replace("GooBelt_", string.Empty)) == new FormKey(GooBelt, group.Id))
            && ControlsBarks.All(bark => context.ObjectProperty(marriage, bark.Property) == new FormKey(GooBelt, bark.Topic)));

        var main = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooProtection");
        var controller = main?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_QuestController");
        context.Check("the quest controller links the marriage quest as NicoleMarriage and the two new pairs (000A86-000A89) and her Red and White Soul-Goo belts (000ADC-000ADF)",
            controller is not null && context.ObjectProperty(controller, "NicoleMarriage") == quest.FormKey
            && context.ObjectProperty(controller, "NicoleSoulGooBeltInventory") == new FormKey(GooBelt, 0xA86)
            && context.ObjectProperty(controller, "NicoleSoulGooBeltRendered") == new FormKey(GooBelt, 0xA87)
            && context.ObjectProperty(controller, "NicoleGooSteelBraInventory") == new FormKey(GooBelt, 0xA88)
            && context.ObjectProperty(controller, "NicoleGooSteelBraRendered") == new FormKey(GooBelt, 0xA89)
            && context.ObjectProperty(controller, "NicoleSoulGooBeltRedInventory") == new FormKey(GooBelt, 0xADC)
            && context.ObjectProperty(controller, "NicoleSoulGooBeltRedRendered") == new FormKey(GooBelt, 0xADD)
            && context.ObjectProperty(controller, "NicoleSoulGooBeltWhiteInventory") == new FormKey(GooBelt, 0xADE)
            && context.ObjectProperty(controller, "NicoleSoulGooBeltWhiteRendered") == new FormKey(GooBelt, 0xADF));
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
            quest.Contains("Bool Function OpenDeviceControls(Int aiFirstPick)", StringComparison.Ordinal)
            && quest.Contains("loc_pick = ControlsMainMsg.Show()", StringComparison.Ordinal)
            && quest.Contains("Int loc_pick = aiFirstPick", StringComparison.Ordinal)
            && quest.Contains("FinishControls()", StringComparison.Ordinal)
            && quest.Contains("RegisterForSingleUpdate(ApplyDelaySeconds)", StringComparison.Ordinal));
        context.Check("Done applies only while Nicole's 3D is loaded and UD is not busy (the busy bark, then a retry from OnUpdate); away, the choice is only stored",
            quest.Contains("loc_nicole.Is3DLoaded()", StringComparison.Ordinal) && quest.Contains("SayBark(BarkBusy)", StringComparison.Ordinal)
            && quest.Contains("RegisterForSingleUpdate(ApplyRetrySeconds)", StringComparison.Ordinal)
            && quest.Contains("if _applyPending\n        ApplyControls()", StringComparison.Ordinal));
        context.Check("the controls store their defaults when they unlock and the script has no collar bark or button",
            quest.Contains("loc_controller.StoreDefaultNicoleChoices()", StringComparison.Ordinal)
            && !quest.Contains("BarkCollar", StringComparison.Ordinal) && !quest.Contains("MainCollar", StringComparison.Ordinal));
        context.Check("the main menu loop opens Suit and Color and flips Wards in place; the Suit menu toggles Catsuit, Gloves and Boots and stays open until Back; Color has three colors",
            quest.Contains("elseif loc_pick == MainSuit\n            PickSuit(loc_controller)", StringComparison.Ordinal)
            && quest.Contains("elseif loc_pick == MainColor\n            PickColor(loc_controller)", StringComparison.Ordinal)
            && quest.Contains("elseif loc_pick == MainWards\n            ToggleChoice(loc_controller, loc_controller.GroupWards, \"Wards\")", StringComparison.Ordinal)
            && quest.Contains("while !loc_back\n        Int loc_pick = ControlsSuitMsg.Show()", StringComparison.Ordinal)
            && quest.Contains("ToggleChoice(akController, akController.GroupCatsuit, \"Catsuit\")", StringComparison.Ordinal)
            && quest.Contains("ToggleChoice(akController, akController.GroupGloves, \"Gloves\")", StringComparison.Ordinal)
            && quest.Contains("ToggleChoice(akController, akController.GroupBoots, \"Boots\")", StringComparison.Ordinal)
            && quest.Contains("Choose(akController, akController.GroupColor, \"Color\", \"White\", 3)", StringComparison.Ordinal)
            && quest.Contains("Debug.Notification(asLabel + \": \" + asName + \".\")", StringComparison.Ordinal));
        context.Check("the Bondage toggle sits between Wards and Done: MainBondage is index 6 and the loop flips GroupBondage in place",
            quest.Contains("Int Property MainBondage = 6 AutoReadOnly", StringComparison.Ordinal)
            && quest.Contains("elseif loc_pick == MainBondage\n            ToggleChoice(loc_controller, loc_controller.GroupBondage, \"Bondage\")", StringComparison.Ordinal));
        context.Check("the marriage script keeps no script-level array (save compatibility)",
            !System.Text.RegularExpressions.Regex.IsMatch(quest, @"^\w+\[\]\s+(?:Property\s+)?\w+", System.Text.RegularExpressions.RegexOptions.Multiline));

        var controller = Read("GooBelt_QuestController");
        var utils = Read("GooBelt_Utils");
        context.Check("the Black catsuit fallback force-removes a leftover copy before the replacement catsuit locks",
            controller.Contains("Function ForceRemoveStuckPiece(Actor akNicole, Armor akInventory, Armor akRendered)", StringComparison.Ordinal)
            && controller.Contains("GooBelt_Utils.ForceRemoveOwnedDevice(akNicole, akInventory, akRendered,", StringComparison.Ordinal)
            && utils.Contains("Bool Function ForceRemoveOwnedDevice(Actor akActor, Armor akInventory, Armor akRendered, String asLabel) Global", StringComparison.Ordinal)
            && utils.Contains("SetIgnoreUnequip(akActor, akInventory)", StringComparison.Ordinal)
            && utils.Contains("loc_device.removeDevice(akActor)", StringComparison.Ordinal)
            && utils.Contains("akActor.UnequipItem(akRendered, False, True)", StringComparison.Ordinal)
            && utils.Contains("akActor.RemoveItem(akRendered, loc_rendered, True)", StringComparison.Ordinal)
            && utils.Contains("akActor.RemoveItem(akInventory, loc_inventory, True)", StringComparison.Ordinal)
            && controller.Contains("if loc_redDue\n            ForceRemoveStuckPiece(loc_nicole, NicoleBlackCatsuitInventory, NicoleBlackCatsuitRendered)", StringComparison.Ordinal)
            && controller.Contains("WearNicolePiece(akNicole, NicoleBlackCatsuitInventory, NicoleBlackCatsuitRendered, False)\n    ForceRemoveStuckPiece(akNicole, NicoleBlackCatsuitInventory, NicoleBlackCatsuitRendered)", StringComparison.Ordinal));
        context.Check("EquipNicoleSet's first branch is the stored choices once the controls are unlocked (the stage-based set is the fallback)",
            controller.Contains("    if loc_chosenSet\n        EquipNicoleChosenSet(loc_nicole)\n    elseif IsSoulGooOutfitDue() || IsRedOutfitDue()", StringComparison.Ordinal)
            && controller.Contains("Bool Function AreNicoleControlsUnlocked()", StringComparison.Ordinal)
            && controller.Contains("return NicoleMarriage && NicoleMarriage.AreControlsUnlocked()", StringComparison.Ordinal));
        // A divorce clears the choices and runs the stage-based set, which must take off every belt and bra the chosen branch could have put on.
        var equipSet = controller[controller.IndexOf("Function EquipNicoleSet()", StringComparison.Ordinal)..];
        var redBranch = equipSet.IndexOf("elseif IsSoulGooOutfitDue() || IsRedOutfitDue()", StringComparison.Ordinal);
        var wardedBranch = equipSet.IndexOf("elseif IsWardedSetDue()", StringComparison.Ordinal);
        var stageBranch = equipSet.IndexOf("elseif GetStage() >= 70", StringComparison.Ordinal);
        var stageEnd = equipSet.IndexOf("endif", stageBranch < 0 ? 0 : stageBranch, StringComparison.Ordinal);
        bool Removes(int from, int to, string piece) =>
            from >= 0 && to > from && equipSet[from..to].Contains(
                piece == "SoulGooBelt" ? "RemoveNicoleSoulGooBelts(loc_nicole)" : $"WearNicolePiece(loc_nicole, Nicole{piece}Inventory, Nicole{piece}Rendered, False)",
                StringComparison.Ordinal);
        // The chosen set's suit pieces that no stage-based branch wears: every stage-based branch calls the helper that takes them all off.
        var removeSuit = controller[controller.IndexOf("Function RemoveNicoleChosenOnlySuit(", StringComparison.Ordinal)..];
        removeSuit = removeSuit[..removeSuit.IndexOf("EndFunction", StringComparison.Ordinal)];
        string[] chosenOnlySuit =
        [
            "LightBlackCatsuit", "LightBlackGloves", "LightBlackBoots", "LightBlackHood", "LightWhiteCatsuit", "LightWhiteGloves", "LightWhiteBoots", "LightWhiteHood",
            "LightRedHood",
        ];
        context.Check("RemoveNicoleChosenOnlySuit takes off all nine Light armored pieces only the chosen set wears, and every stage-based branch of EquipNicoleSet calls it",
            chosenOnlySuit.All(piece => removeSuit.Contains($"WearNicolePiece(akNicole, Nicole{piece}Inventory, Nicole{piece}Rendered, False)", StringComparison.Ordinal))
            && redBranch >= 0 && wardedBranch > redBranch && stageBranch > wardedBranch
            && equipSet[redBranch..wardedBranch].Contains("RemoveNicoleChosenOnlySuit(loc_nicole)", StringComparison.Ordinal)
            && equipSet[wardedBranch..stageBranch].Contains("RemoveNicoleChosenOnlySuit(loc_nicole)", StringComparison.Ordinal)
            && equipSet[stageBranch..stageEnd].Contains("RemoveNicoleChosenOnlySuit(loc_nicole)", StringComparison.Ordinal));
        context.Check("every stage-based branch of EquipNicoleSet removes the belts and bras only the chosen set can wear (the Soul-Goo belt everywhere; the Goo-Steel belt and bra before the Warded pair locks; the Warded pair before the Goo-Steel pair locks) and wears the pair of its stage (the Soul-Goo and Red outfits without the bra)",
            new[] { "GooSteelBelt", "SoulGooBelt", "GooSteelBra" }.All(piece => Removes(redBranch, wardedBranch, piece))
            && new[] { "GooSteelBelt", "SoulGooBelt", "GooSteelBra" }.All(piece => Removes(wardedBranch, stageBranch, piece))
            && new[] { "SoulGooBelt", "WardedBelt", "WardedBra" }.All(piece => Removes(stageBranch, stageEnd, piece))
            && equipSet[redBranch..wardedBranch].Contains("EquipNicoleWardedSet(loc_nicole, False)", StringComparison.Ordinal)
            && equipSet[wardedBranch..stageBranch].Contains("EquipNicoleWardedSet(loc_nicole, True)", StringComparison.Ordinal)
            && equipSet[stageBranch..stageEnd].Contains("WearNicolePiece(loc_nicole, NicoleGooSteelBeltInventory, NicoleGooSteelBeltRendered, True)", StringComparison.Ordinal)
            && equipSet[stageBranch..stageEnd].Contains("WearNicolePiece(loc_nicole, NicoleGooSteelBraInventory, NicoleGooSteelBraRendered, True)", StringComparison.Ordinal));
        var removeBelts = controller[controller.IndexOf("Function RemoveNicoleSoulGooBelts(", StringComparison.Ordinal)..];
        removeBelts = removeBelts[..removeBelts.IndexOf("EndFunction", StringComparison.Ordinal)];
        context.Check("her Soul-Goo belt follows her Color: RemoveNicoleSoulGooBelts takes off all three colors, the chosen set takes them off unless the belt choice is 3 and wears the Color's belt after the other belts are off, and IsChosenNicolePiece matches the Color's belt",
            new[] { "SoulGooBelt", "SoulGooBeltRed", "SoulGooBeltWhite" }.All(piece =>
                removeBelts.Contains($"WearNicolePiece(akNicole, Nicole{piece}Inventory, Nicole{piece}Rendered, False)", StringComparison.Ordinal))
            && controller.Contains("    if loc_belt != 3\n        RemoveNicoleSoulGooBelts(akNicole)\n    endif\n    WearNicoleChoice(akNicole, loc_belt, NicoleWardedBeltInventory,", StringComparison.Ordinal)
            && controller.Contains("    if loc_belt == 3\n        WearNicoleChoice(akNicole, GetNicoleChoice(GroupColor), NicoleSoulGooBeltInventory, NicoleSoulGooBeltRendered, \\\n            NicoleSoulGooBeltRedInventory, NicoleSoulGooBeltRedRendered, NicoleSoulGooBeltWhiteInventory, NicoleSoulGooBeltWhiteRendered)", StringComparison.Ordinal)
            && controller.Contains("(loc_belt == 3 && IsColorPiece(akItem, GetNicoleChoice(GroupColor), NicoleSoulGooBeltInventory, NicoleSoulGooBeltRendered, \\\n            NicoleSoulGooBeltRedInventory,", StringComparison.Ordinal));
        context.Check("IsNicoleSetPiece and IsHoodDue follow the stored choices once the controls are unlocked",
            controller.Contains("Bool Function IsNicoleSetPiece(Form akItem)\n    if AreNicoleControlsUnlocked()\n        return IsChosenNicolePiece(akItem)", StringComparison.Ordinal)
            && controller.Contains("Bool Function IsHoodDue()\n    if AreNicoleControlsUnlocked()", StringComparison.Ordinal)
            && controller.Contains("GetNicoleChoice(GroupHood)", StringComparison.Ordinal));
        // Color: one stored integer (1 Black, 2 Red, 3 White) for the suit pieces and the hood; Catsuit, Gloves and Boots are plain on/off.
        var chosenSet = controller[controller.IndexOf("Function EquipNicoleChosenSet(", StringComparison.Ordinal)..];
        chosenSet = chosenSet[..chosenSet.IndexOf("EndFunction", StringComparison.Ordinal)];
        var hoodApply = controller[controller.IndexOf("Function ApplyNicoleHood(", StringComparison.Ordinal)..];
        hoodApply = hoodApply[..hoodApply.IndexOf("EndFunction", StringComparison.Ordinal)];
        context.Check("Color is its own stored group, defaulting to Red once the Red outfit is due (else Black), stored before the suit keys, and cleared with the rest",
            controller.Contains("String Property GroupColor = \"Color\" AutoReadOnly", StringComparison.Ordinal)
            && controller.Contains("elseif asGroup == GroupColor\n        if IsRedOutfitDue()\n            return 2\n        endif\n        return 1", StringComparison.Ordinal)
            && controller.Contains("elseif asGroup == GroupCatsuit || asGroup == GroupGloves || asGroup == GroupBoots\n        return 1", StringComparison.Ordinal)
            && controller.Contains("Function StoreDefaultNicoleChoices()\n    ; The Color first: GetNicoleChoice would otherwise derive it from the suit keys.\n    SetNicoleChoice(GroupColor,", StringComparison.Ordinal)
            && controller.Contains("StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.RingCtlKey(GroupColor))", StringComparison.Ordinal));
        context.Check("a save from before Color migrates: an unset Color with a stored catsuit, gloves or boots becomes Red if any was Red (else Black) and those keys become on/off",
            controller.Contains("asGroup == GroupColor && !StorageUtil.HasIntValue(loc_nicole, loc_key) && MigrateNicoleColor(loc_nicole)", StringComparison.Ordinal)
            && controller.Contains("Bool Function MigrateNicoleColor(Actor akNicole)", StringComparison.Ordinal)
            && controller.Contains("StorageUtil.GetIntValue(akNicole, loc_catsuit, 0) == 2 || StorageUtil.GetIntValue(akNicole, loc_gloves, 0) == 2", StringComparison.Ordinal)
            && controller.Contains("StorageUtil.SetIntValue(akNicole, GooBelt_Utils.RingCtlKey(GroupColor), loc_color)", StringComparison.Ordinal)
            && controller.Contains("if loc_value > 1 && (asGroup == GroupCatsuit || asGroup == GroupGloves || asGroup == GroupBoots)\n            return 1", StringComparison.Ordinal));
        context.Check("the chosen set wears the Color's armored pieces and takes the old unarmored Black pieces and the other colors' pieces off in each slot group, hood included",
            new[] { "Catsuit", "Gloves", "Boots" }.All(piece =>
                chosenSet.Contains($"WearNicolePiece(akNicole, NicoleBlack{piece}Inventory, NicoleBlack{piece}Rendered, False)", StringComparison.Ordinal)
                && chosenSet.Contains($"NicoleLightBlack{piece}Inventory, NicoleLightBlack{piece}Rendered, \\\n        NicoleRed{piece}Inventory, NicoleRed{piece}Rendered, NicoleLightWhite{piece}Inventory, NicoleLightWhite{piece}Rendered)", StringComparison.Ordinal))
            && chosenSet.Contains("ApplyNicoleHood(akNicole)", StringComparison.Ordinal)
            && hoodApply.Contains("WearNicolePiece(akNicole, NicoleBlackHoodInventory, NicoleBlackHoodRendered, False)", StringComparison.Ordinal)
            && hoodApply.Contains("NicoleLightBlackHoodInventory, NicoleLightBlackHoodRendered, \\\n        NicoleLightRedHoodInventory, NicoleLightRedHoodRendered, NicoleLightWhiteHoodInventory, NicoleLightWhiteHoodRendered)", StringComparison.Ordinal)
            && controller.Contains("IsColorPiece(akItem, loc_color, NicoleLightBlackHoodInventory, NicoleLightBlackHoodRendered, \\\n        NicoleLightRedHoodInventory", StringComparison.Ordinal)
            && !chosenSet.Contains("GetNicoleChoice(GroupCatsuit), NicoleBlack", StringComparison.Ordinal));
        context.Check("the stage-based Red outfit uses the Light Red hood, not the Black one, in the set, the hood apply and the set-piece test",
            equipSet.Contains("WearNicolePiece(loc_nicole, NicoleLightRedHoodInventory, NicoleLightRedHoodRendered, IsHoodDue())", StringComparison.Ordinal)
            && hoodApply.Contains("if IsRedOutfitDue()\n            WearNicolePiece(akNicole, NicoleBlackHoodInventory, NicoleBlackHoodRendered, False)\n            WearNicolePiece(akNicole, NicoleLightRedHoodInventory, NicoleLightRedHoodRendered, IsHoodDue())", StringComparison.Ordinal)
            && controller.Contains("if IsRedOutfitDue()\n                if akItem == NicoleLightRedHoodInventory || akItem == NicoleLightRedHoodRendered", StringComparison.Ordinal));
        context.Check("the chosen set always wears the Warded collar and removes the alternatives of each group first",
            controller.Contains("WearNicolePiece(akNicole, NicoleWardedCollarInventory, NicoleWardedCollarRendered, True)", StringComparison.Ordinal)
            && controller.Contains("Function WearNicoleChoice(", StringComparison.Ordinal));
        context.Check("a piece taken off is destroyed: WearNicolePiece removes through RemoveDeviceWithRetries with abDestroy and abCountInventory true",
            controller.Contains("RemoveDeviceWithRetries(akNicole, UDCDmain, akInventory, akRendered, None, True, True, \\", StringComparison.Ordinal));
        VerifyBondageScript(context, controller);
        context.Check("the Wards group is the watcher's own key and the wards choice keeps no other effect",
            Read("GooBelt_Utils").Contains("String Function RingCtlKey(String asGroup) Global\n    return \"GooBelt_RingCtl_\" + asGroup", StringComparison.Ordinal)
            && Read("GooBelt_Utils").Contains("return \"GooBelt_RingCtl_Wards\"", StringComparison.Ordinal)
            && controller.Contains("String Property GroupWards = \"Wards\" AutoReadOnly", StringComparison.Ordinal));
    }

    // Nicole's bondage mode (spec "Bondage"), checked against the controller's text: one marked pattern per behavior so a refactor that drops one fails.
    private static void VerifyBondageScript(VerificationContext context, string controller)
    {
        string Body(string signature)
        {
            var start = controller.IndexOf(signature, StringComparison.Ordinal);
            if (start < 0)
            {
                return string.Empty;
            }

            var end = controller.IndexOf("\nEndFunction", start, StringComparison.Ordinal);
            return end < 0 ? string.Empty : controller[start..end];
        }

        var apply = Body("Function ApplyNicoleBondage(");
        var pick = Body("Int Function PickNicoleRestraintKind(");
        var removeBondage = Body("Function RemoveNicoleBondage(");
        var inCombat = Body("Function SetNicoleInCombat(");
        var clear = Body("Function ClearNicoleChoices(");
        var hood = Body("Function SetNicoleHood(");
        context.Check("Bondage is its own stored group (default off), toggled on the main menu and applied by the chosen set",
            controller.Contains("String Property GroupBondage = \"Bondage\" AutoReadOnly", StringComparison.Ordinal)
            && controller.Contains("    ApplyNicoleHood(akNicole)\n    ApplyNicoleBondage(akNicole)\nEndFunction", StringComparison.Ordinal)
            && !Body("Int Function DefaultNicoleChoice(").Contains("GroupBondage", StringComparison.Ordinal));
        context.Check("Bondage on wears the shared gag in her Color (the other colors' come off first) and locks it and the restraint with the bondage equip authorization, the gag first; off removes both and forgets the kind",
            apply.Contains("if !IsNicoleBondageOn()\n        RemoveNicoleBondage(akNicole)\n        StorageUtil.UnsetIntValue(akNicole, NicoleBondageKindKey)", StringComparison.Ordinal)
            && apply.Contains("WearNicoleChoice(akNicole, loc_color, NicoleBlackGagInventory, NicoleBlackGagRendered, NicoleRedGagInventory, NicoleRedGagRendered, \\\n        NicoleWhiteGagInventory, NicoleWhiteGagRendered, GooBelt_Utils.BondageEquipAuthorizedKey())", StringComparison.Ordinal)
            && apply.Contains("GooBelt_Utils.BondageRestraintRendered(loc_kind, loc_restraintColor), True, GooBelt_Utils.BondageEquipAuthorizedKey())", StringComparison.Ordinal)
            && apply.IndexOf("WearNicoleChoice(akNicole, loc_color, NicoleBlackGagInventory", StringComparison.Ordinal)
                < apply.IndexOf("PickNicoleRestraintKind(akNicole, loc_color)", StringComparison.Ordinal)
            && apply.Contains("RemoveNicoleRestraints(akNicole, loc_kind, loc_restraintColor)", StringComparison.Ordinal));
        context.Check("the restraint kind is the invisible binding while her arm cuffs are on, else a random one of the three, remembered and re-picked only when the cuffs choice or the Color changes",
            pick.Contains("GetNicoleChoice(GroupArmCuffs) == 1", StringComparison.Ordinal)
            && pick.Contains("loc_kind = loc_bindingKind", StringComparison.Ordinal)
            && pick.Contains("Utility.RandomInt(0, loc_bindingKind - 1)", StringComparison.Ordinal)
            && pick.Contains("(loc_kind == loc_bindingKind) != loc_cuffs || StorageUtil.GetIntValue(akNicole, NicoleBondageColorKey, 0) != aiColor", StringComparison.Ordinal)
            && pick.Contains("StorageUtil.SetIntValue(akNicole, NicoleBondageKindKey, loc_kind)", StringComparison.Ordinal));
        context.Check("combat frees her arms, then her gag; the shared timer puts them back, the gag first: one OnUpdate, one flag per purpose, the linger reused",
            inCombat.Contains("_nicoleCombatArms = loc_bound", StringComparison.Ordinal)
            && inCombat.Contains("_hoodLingerAt = Utility.GetCurrentRealTime() + CombatHoodLingerSeconds", StringComparison.Ordinal)
            && inCombat.Contains("ScheduleNextWake()", StringComparison.Ordinal)
            && apply.Contains("if _nicoleCombatArms\n        ; Her hands and mouth are free for the fight; the gag and arms are put back once the linger after combat ends.\n        RemoveNicoleRestraints(akNicole, -1, -1)\n        RemoveNicoleGags(akNicole)\n        return", StringComparison.Ordinal)
            && Body("Function ReleaseNicoleBondageForCombat(").IndexOf("WearNicolePiece(loc_nicole, GooBelt_Utils.BondageRestraintInventory", StringComparison.Ordinal)
                < Body("Function ReleaseNicoleBondageForCombat(").IndexOf("RemoveNicoleGags(loc_nicole)", StringComparison.Ordinal)
            && Body("Function ReleaseNicoleBondageForCombat(").Contains("RemoveNicoleGags(loc_nicole)", StringComparison.Ordinal)
            && controller.Contains("            _nicoleCombatHood = False\n            ; Her gag and arms are put back by the same apply that takes the hood off.\n            _nicoleCombatArms = False\n            SetNicoleHood()", StringComparison.Ordinal)
            && controller.Split("Event OnUpdate()").Length == 2
            && hood.Contains("if IsNicoleBondageOn()\n        ApplyNicoleBondage(loc_nicole)", StringComparison.Ordinal));
        context.Check("the combat apply waits for UD to be idle and runs under SetNicoleHood's guards and recovery counter",
            apply.Contains("WaitForNicoleUdIdle(akNicole)", StringComparison.Ordinal)
            && controller.Contains("loc_script.IsUdBusy(None, None)", StringComparison.Ordinal)
            && hood.Contains("_settingNicoleHood = True", StringComparison.Ordinal) && hood.Contains("NicoleBeltRecoveryKey(), 1)", StringComparison.Ordinal));
        context.Check("a divorce clears the Bondage key and the remembered kind and Color",
            clear.Contains("StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.RingCtlKey(GroupBondage))", StringComparison.Ordinal)
            && clear.Contains("StorageUtil.UnsetIntValue(loc_nicole, NicoleBondageKindKey)", StringComparison.Ordinal)
            && clear.Contains("StorageUtil.UnsetIntValue(loc_nicole, NicoleBondageColorKey)", StringComparison.Ordinal));
        var equipSet = controller[controller.IndexOf("Function EquipNicoleSet()", StringComparison.Ordinal)..];
        equipSet = equipSet[..equipSet.IndexOf("\nEndFunction", StringComparison.Ordinal)];
        context.Check("all three stage-based branches of EquipNicoleSet remove her gags and arm restraints (RemoveNicoleBondage), which takes off three gags and every restraint",
            equipSet.Split("RemoveNicoleBondage(loc_nicole)").Length == 4
            && removeBondage.Contains("RemoveNicoleRestraints(akNicole, -1, -1)", StringComparison.Ordinal)
            && removeBondage.Contains("RemoveNicoleGags(akNicole)", StringComparison.Ordinal)
            && new[] { "Black", "Red", "White" }.All(color => Body("Function RemoveNicoleGags(").Contains($"WearNicolePiece(akNicole, Nicole{color}GagInventory, Nicole{color}GagRendered, False)", StringComparison.Ordinal)));
        context.Check("a one-time refit (GooBelt_NicoleGagRefit on Nicole, cleared nowhere) replaces a gag still carrying the old Nicole-only script before the shared gag is worn",
            controller.Contains("String Property NicoleGagRefitKey = \"GooBelt_NicoleGagRefit\" AutoReadOnly", StringComparison.Ordinal)
            && apply.Contains("if StorageUtil.GetIntValue(akNicole, NicoleGagRefitKey, 0) == 0\n", StringComparison.Ordinal)
            && apply.Contains("StorageUtil.SetIntValue(akNicole, NicoleGagRefitKey, 1)", StringComparison.Ordinal)
            && controller.Split("NicoleGagRefitKey").Length == 4);
        context.Check("her gag and the arm restraint she wears count as her set while Bondage is on, so a stolen piece is pulled back (neither while her gag and arms are off for combat)",
            controller.Contains("    if IsNicoleBondageOn() && IsNicoleBondagePiece(akItem, loc_color)\n        return True", StringComparison.Ordinal)
            && Body("Bool Function IsNicoleBondagePiece(").Contains("if _nicoleCombatArms\n        return False", StringComparison.Ordinal));
        context.Check("WearNicolePiece passes the equip flag key to the lock (the restraints' authorization on Nicole)",
            controller.Contains("Bool abWear, String asEquipFlagKey = \"\")", StringComparison.Ordinal)
            && controller.Contains("asEquipFlagKey, GooBelt_Utils.DeviceTimeoutSeconds()", StringComparison.Ordinal));
        context.Check("the controller adds no script-level array for bondage mode (save compatibility)",
            !System.Text.RegularExpressions.Regex.IsMatch(controller, @"^\w+\[\]\s+(?:Property\s+)?\w+", System.Text.RegularExpressions.RegexOptions.Multiline));
    }
}
