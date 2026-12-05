using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's Ring batch B4 (docs/spec/quests/nicoles-ring.md "The ring" and "I really love the ring"): the slotless ring pair, its Special menu, the
// conversation that unlocks the controls and the scripts that lock the ring on. Literal IDs and texts, independent of the builder.
internal static partial class NicoleMarriageVerifier
{
    private static readonly FormKey RingKeyword = new(GooBelt, 0xA7C);
    private static readonly FormKey RingInventory = new(GooBelt, 0xA7D);
    private static readonly FormKey RingRendered = new(GooBelt, 0xA7E);
    private static readonly FormKey RingArmature = new(GooBelt, 0xA7F);
    // The ring's Special menu is the controls main menu itself (GooBelt_ControlsMainMsg); 0x000A80 was its own MESG and stays retired.
    private static readonly FormKey RingMenu = new(GooBelt, 0xA8A);
    private static readonly FormKey RemovalToken = new(GooBelt, 0x800);
    private static readonly FormKey DeviceKeyword = new(GooBelt, 0x801);
    private static readonly FormKey SoulKey = new(GooBelt, 0x802);
    private static readonly ModKey DeviousIntegration = ModKey.FromNameAndExtension("Devious Devices - Integration.esm");
    private static readonly ModKey UnforgivingDevices = ModKey.FromNameAndExtension("UnforgivingDevices.esp");
    private const string RingModel = "Armor\\AmuletsandRings\\GoldRingGO.nif";

    // Conditions of the "I really love the ring." INFO, after the speaker test.
    private static readonly string[] RingLoveConditions =
    [
        IsNicole,
        "GetGlobalValue GooBelt.esp:000ABF >= 3",
        "GetGlobalValue GooBelt.esp:000ABF <= 4",
        "GetItemCount GooBelt.esp:000A7E >= 1" + PlayerRunOn,
        "GetGlobalValue GooBelt.esp:000AC1 == 0",
    ];

    private static readonly string[] RingLoveLines =
    [
        "I'm glad. It isn't just jewelry, though.",
        "It's bound to the ward in my collar. While you wear it, the collar can't be removed. Not by me, not by anyone.",
        "And everything else I wear is yours to decide. The belts, the cuffs, the suit. All of it.",
        "It's how I'm telling you I trust you completely. I know you'll keep me safe.",
    ];

    private static void VerifyRing(VerificationContext context, Quest quest, FormKey nicole, string repoRoot)
    {
        var mod = context.Mod;
        context.Check("keyword 000A7C is GooBelt_DeviousRing",
            mod.Keywords.SingleOrDefault(keyword => keyword.FormKey == RingKeyword)?.EditorID == "GooBelt_DeviousRing");

        var inventory = mod.Armors.SingleOrDefault(armor => armor.FormKey == RingInventory);
        var rendered = mod.Armors.SingleOrDefault(armor => armor.FormKey == RingRendered);
        context.Check("the ring pair exists: 000A7D GooBelt_NicoleRing_Inventory and 000A7E GooBelt_NicoleRing_Rendered",
            inventory?.EditorID == "GooBelt_NicoleRing_Inventory" && rendered?.EditorID == "GooBelt_NicoleRing_Rendered");
        if (inventory is null || rendered is null)
        {
            return;
        }

        context.Check("the ring inventory is named \"Nicole's Ring\" with its description",
            inventory.Name?.String == "Nicole's Ring"
            && inventory.Description?.String == "Bound to the wards in Nicole's collar. It's impossible to remove.");
        context.Check("the ring rendered record is nameless like the other rendered devices", string.IsNullOrEmpty(rendered.Name?.String));
        context.Check("the ring ARMO records have no biped flags",
            inventory.BodyTemplate?.FirstPersonFlags == 0 && rendered.BodyTemplate?.FirstPersonFlags == 0);
        context.Check("the ring never adds to carry weight (both records weigh nothing)",
            inventory.Weight == 0f && rendered.Weight == 0f);
        context.Check($"the ring's world models are the vanilla gold ring {RingModel} on both records",
            new[] { inventory, rendered }.All(armor =>
                armor.WorldModel?.Male?.Model?.File.GivenPath == RingModel && armor.WorldModel?.Female?.Model?.File.GivenPath == RingModel));

        var armature = mod.ArmorAddons.SingleOrDefault(addon => addon.FormKey == RingArmature);
        context.Check("the ring ARMA 000A7F has no biped flags, no model and is the rendered record's only armature",
            armature?.BodyTemplate?.FirstPersonFlags == 0 && armature.WorldModel?.Male is null && armature.WorldModel?.Female is null
            && rendered.Armature.Select(link => link.FormKey).SequenceEqual([RingArmature]));

        FormKey[] inventoryKeywords =
        [
            GameForms.MagicDisallowEnchanting, GameForms.VendorNoSale, GameForms.SexLabNoStrip,
            new(DeviousIntegration, 0x02B5F0), // zad_InventoryDevice
            new(UnforgivingDevices, 0x1553DD), // UD inventory device
            new(DeviousIntegration, 0x05AEA8), // zad_QuestItem
            new(DeviousIntegration, 0x0429FB), RemovalToken, DeviceKeyword,
        ];
        context.Check("the ring inventory keywords are exactly the sealed inventory device set (zad_QuestItem, no type keyword, not GooBelt_DeviousRing)",
            inventory.Keywords?.Select(link => link.FormKey).SequenceEqual(inventoryKeywords) == true
            && !context.HasKeyword(inventory, RingKeyword));
        FormKey[] renderedKeywords =
        [
            GameForms.MagicDisallowEnchanting, GameForms.VendorNoSale, GameForms.SexLabNoStrip,
            new(DeviousIntegration, 0x05AEA8), // zad_QuestItem
            new(UnforgivingDevices, 0x11A352), // UnforgivingDevice
            DeviceKeyword,
        ];
        context.Check("the ring rendered keywords are exactly zad_QuestItem and UnforgivingDevice with the usual three and the device keyword, "
            + "no zad_Lockable, no zad_Devious* type keyword and no GooBelt_DeviousRing",
            rendered.Keywords?.Select(link => link.FormKey).SequenceEqual(renderedKeywords) == true
            && !context.HasKeyword(rendered, RingKeyword));
        context.Check("the ring records carry the engine Quest Item flag so the vanilla jail cannot strip the ring",
            (inventory.MajorRecordFlagsRaw & Items.QuestItemFlag) != 0
            && (rendered.MajorRecordFlagsRaw & Items.QuestItemFlag) != 0);

        VerifyRingScripts(context, inventory, rendered);
        VerifyRingMenu(context);
        VerifyRingTalk(context, quest, nicole);
        VerifyRingScriptSources(context, repoRoot);
        VerifyRingMoods(context, repoRoot);
        VerifyControls(context, quest, nicole, repoRoot);
    }

    private static void VerifyRingScripts(VerificationContext context, Armor inventory, Armor rendered)
    {
        var equip = context.Script(inventory, "GooBelt_EquipScript");
        context.Check("the ring inventory carries GooBelt_EquipScript with zad_DeviousDevice = GooBelt_DeviousRing and the pair linked",
            equip is not null && context.ObjectProperty(equip, "zad_DeviousDevice") == RingKeyword
            && context.ObjectProperty(equip, "deviceInventory") == RingInventory && context.ObjectProperty(equip, "deviceRendered") == RingRendered
            && context.ObjectProperty(equip, "deviceKey") == SoulKey);
        context.Check("the ring inventory sets no Warded, quest or menu wiring",
            equip is not null && !equip.Properties.Any(property => property.Name is "WardedMonitor" or "WardedLockoutKeywords" or "GooProtectionQuest" or "HideOnEquipKeyword"));

        var script = context.Script(rendered, "GooBelt_RingRenderScript");
        context.Check("the ring rendered record carries exactly GooBelt_RingRenderScript", rendered.VirtualMachineAdapter?.Scripts.Count == 1 && script is not null);
        if (script is null)
        {
            return;
        }

        context.Check("the ring render script links the inventory item, UD_DeviceKeyword = GooBelt_DeviousRing, the removal token and the Soul Key",
            context.ObjectProperty(script, "deviceInventory") == RingInventory && context.ObjectProperty(script, "UD_DeviceKeyword") == RingKeyword
            && context.ObjectProperty(script, "RemovalToken") == RemovalToken && context.ObjectProperty(script, "zad_deviceKey") == SoulKey);
        context.Check("the ring is sealed: KeyUnlockable false and no UD_LockList or UD_LockNameList",
            context.BoolProperty(script, "KeyUnlockable") == false
            && !script.Properties.Any(property => property.Name is "UD_LockList" or "UD_LockNameList"));
        context.Check("the ring's Special menu is the controls main menu GooBelt_ControlsMainMsg (000A8A) for the wearer and the helper",
            context.ObjectProperty(script, "UD_SpecialMenuInteraction") == RingMenu && context.ObjectProperty(script, "UD_SpecialMenuInteractionWH") == RingMenu);
        context.Check("the ring links the marriage quest as Marriage",
            context.ObjectProperty(script, "Marriage") == new FormKey(GooBelt, 0xA05));
        context.Check("the ring sets no Warded, quest-lock, Nicole-only or menu-switch property",
            !script.Properties.Any(property => property.Name is "HasWardedMenu" or "WardedLockoutMsg" or "ObeysWardedLockout" or "ObeysEvolutionLock"
                or "ObeysPureGooLock" or "ObeysPureGooSuitLock" or "NicoleOnly" or "TiesArms"));
    }

    private static void VerifyRingMenu(VerificationContext context)
    {
        var menu = context.Mod.Messages.SingleOrDefault(message => message.EditorID == "GooBelt_ControlsMainMsg");
        context.Check("the ring's Special menu record is the controls main MESG at 000A8A, and the retired GooBelt_RingSpecialMsg no longer exists",
            menu?.FormKey == RingMenu && context.Mod.Messages.All(message => message.EditorID != "GooBelt_RingSpecialMsg"));
        if (menu is null)
        {
            return;
        }

        context.Check("the controls main MESG has the eight unconditioned buttons Belt, Bra, Cuffs, Suit, Color, Wards, Bondage, Done",
            menu.MenuButtons.Select(button => button.Text.String).SequenceEqual(["Belt", "Bra", "Cuffs", "Suit", "Color", "Wards", "Bondage", "Done"])
            && menu.MenuButtons.All(button => button.Conditions.Count == 0));
    }

    private static void VerifyRingTalk(VerificationContext context, Quest quest, FormKey nicole)
    {
        var mod = context.Mod;
        var topic = mod.DialogTopics.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, 0xA81));
        var branch = mod.DialogBranches.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, 0xA82));
        context.Check("topic 000A81 \"I really love the ring.\" is a Custom topic of the marriage quest in branch 000A82",
            topic?.EditorID == "GooBelt_NicoleMarriageRingLoveTopic" && topic.Name?.String == "I really love the ring."
            && topic.Quest.FormKeyNullable == quest.FormKey && topic.Subtype == DialogTopic.SubtypeEnum.Custom
            && topic.Branch.FormKeyNullable == new FormKey(GooBelt, 0xA82));
        context.Check("branch 000A82 is a top-level player branch starting at 000A81",
            branch?.Category == DialogBranch.CategoryType.Player && branch.Flags == DialogBranch.Flag.TopLevel
            && branch.StartingTopic.FormKeyNullable == new FormKey(GooBelt, 0xA81) && branch.Quest.FormKey == quest.FormKey);

        var info = topic?.Responses.SingleOrDefault();
        context.Check("\"I really love the ring.\" holds exactly one INFO, 000A83",
            topic?.Responses.Count == 1 && info?.FormKey == new FormKey(GooBelt, 0xA83) && info.EditorID == "GooBelt_NicoleMarriageRingLoveInfo");
        if (info is not null)
        {
            context.Check("the ring INFO has the four lines in order",
                info.Responses.Select(response => response.Text.String).SequenceEqual(RingLoveLines)
                && info.Responses.Select(response => (int)response.ResponseNumber).SequenceEqual([1, 2, 3, 4]));
            context.Check("the ring INFO has exactly the conditions [" + string.Join("; ", RingLoveConditions) + "]",
                info.Conditions.Select(condition => Describe(condition, nicole)).SequenceEqual(RingLoveConditions));
            context.Check("the ring INFO has no link and no goodbye flag, and 000A84 and 000A85 (the removed collar follow-up) no longer exist",
                info.LinkTo.Count == 0 && (info.Flags?.Flags ?? 0) == 0
                && mod.DialogTopics.All(candidate => candidate.FormKey != new FormKey(GooBelt, 0xA84)));
            var adapter = info.VirtualMachineAdapter as IDialogResponsesAdapterGetter;
            var fragment = adapter?.Scripts.SingleOrDefault();
            context.Check("the ring INFO runs TIF_GooBelt_MarriageRingLove at the end of the line with Marriage = the marriage quest",
                fragment?.Name == "TIF_GooBelt_MarriageRingLove" && adapter?.ScriptFragments?.OnEnd?.FragmentName == "Fragment_0"
                && adapter.ScriptFragments.OnBegin is null && fragment.Properties.Count == 1
                && fragment.Properties.OfType<IScriptObjectPropertyGetter>().SingleOrDefault(property => property.Name == "Marriage")?.Object.FormKey == quest.FormKey);
        }
    }

    // Every ring line is warm (the voice manifest's moods): the four lines.
    private static void VerifyRingMoods(VerificationContext context, string repoRoot)
    {
        var path = Path.Combine(repoRoot, "tools", "voice", "nicole-moods.tsv");
        var rows = File.Exists(path)
            ? File.ReadAllLines(path)
                .Select(line => line.Split('\t'))
                .Where(columns => columns.Length == 4 && columns[0] is "GooBelt_NicoleMarriageRingLoveInfo")
                .Select(columns => (columns[0], columns[1], columns[2], columns[3]))
                .ToList()
            : [];
        var expected = RingLoveLines
            .Select((line, index) => ("GooBelt_NicoleMarriageRingLoveInfo", (index + 1).ToString(), "warm", line))
            .ToList();
        context.Check("the voice moods tsv has the ring's four lines, all warm, and no collar answer, with the exact text", rows.SequenceEqual(expected) && !File.ReadAllText(path).Contains("RingCollarInfo", StringComparison.Ordinal));
    }

    // The ring's scripts: the quest script no longer stubs the lock, and shipped content has no placeholder notification.
    private static void VerifyRingScriptSources(VerificationContext context, string repoRoot)
    {
        string Read(string name)
        {
            var path = Path.Combine(repoRoot, "Scripts", "Source", $"{name}.psc");
            return File.Exists(path) ? File.ReadAllText(path).Replace("\r\n", "\n") : string.Empty;
        }

        var quest = Read("GooBelt_NicoleMarriageScript");
        context.Check("RequestRingLock is no longer a stub: it registers the update and LockRing fits the ring through FitDeviceAndWait",
            quest.Contains("RegisterForSingleUpdate(RingLockDelaySeconds)", StringComparison.Ordinal)
            && quest.Contains("GooBelt_Utils.FitDeviceAndWait(self, LockedDevicesKey, loc_player, loc_libs, RingInventory, RingRendered", StringComparison.Ordinal)
            && !quest.Contains("not implemented", StringComparison.OrdinalIgnoreCase) && !quest.Contains("stub", StringComparison.OrdinalIgnoreCase));
        context.Check("the marriage script has exactly one OnUpdate (the wedding poll and the ring lock share it)",
            quest.Split("Event OnUpdate()", StringSplitOptions.None).Length == 2 && quest.Contains("LockRing()", StringComparison.Ordinal));
        context.Check("the ring lock retries on game load while pending and re-hires only after it",
            quest.Contains("if _ringLockPending || _divorcePending\n        RegisterForSingleUpdate(RingLockDelaySeconds)", StringComparison.Ordinal)
            && quest.Contains("RehireAfterWedding()", StringComparison.Ordinal)
            && !quest.Contains("HandleVowsDone()\n    ReapplyNicoleSet()\n    if", StringComparison.Ordinal));
        context.Check("RemoveRing is the authorized, destroying removal for divorce (RemoveDeviceWithRetries with abDestroy and abAuthorize true)",
            quest.Contains("Bool Function RemoveRing()", StringComparison.Ordinal)
            && quest.Contains("RingInventory, RingRendered, None, True, True, \\", StringComparison.Ordinal)
            && quest.Contains("\"Nicole's ring\", True)", StringComparison.Ordinal));
        context.Check("OpenDeviceControls returns True after the menu loop, which closes UD's device menu",
            quest.Contains("    FinishControls()\n    return True\nEndFunction", StringComparison.Ordinal));
        context.Check("the marriage script keeps ControlsUnlocked as a Bool Auto property (save compatibility; SyncGlobals mirrors it)",
            quest.Contains("\nBool Property ControlsUnlocked = False Auto", StringComparison.Ordinal));

        var render = Read("GooBelt_RingRenderScript");
        context.Check("GooBelt_RingRenderScript extends GooBelt_DeviceRenderScript and overrides _specialMenu/_specialMenuWH to show the controls with Marriage.ShowDeviceControls() (no UD special-menu message box, no proccesSpecialMenu), keeps both init-post hooks, and sets switch1 with allowSpecialMenu (UDCDmain.CheckAndDisableSpecialMenu hides Special unless a switch is set)",
            render.Contains("Scriptname GooBelt_RingRenderScript extends GooBelt_DeviceRenderScript", StringComparison.Ordinal)
            && render.Contains("Bool Function _specialMenu()", StringComparison.Ordinal)
            && render.Contains("Bool Function _specialMenuWH(Actor akSource)", StringComparison.Ordinal)
            && render.Split("Marriage.ShowDeviceControls()", StringSplitOptions.None).Length == 3
            && !render.Contains("proccesSpecialMenu", StringComparison.Ordinal)
            && !render.Contains("UD_SpecialMenuInteraction.Show", StringComparison.Ordinal)
            && !render.Contains("ShowMessageBoxMenu", StringComparison.Ordinal)
            && render.Contains("Function onDeviceMenuInitPost(bool[] aControl)", StringComparison.Ordinal)
            && render.Contains("Function onDeviceMenuInitPostWH(bool[] aControl)", StringComparison.Ordinal)
            && render.Contains("Marriage.AreControlsUnlocked()", StringComparison.Ordinal)
            && render.Contains("UDCDmain.currentDeviceMenu_switch1 = True\n    UDCDmain.currentDeviceMenu_allowSpecialMenu = True", StringComparison.Ordinal));
        context.Check("ShowDeviceControls shows the controls main menu with Message.Show and passes the pressed button to OpenDeviceControls",
            quest.Contains("Bool Function ShowDeviceControls()", StringComparison.Ordinal)
            && quest.Contains("return OpenDeviceControls(ControlsMainMsg.Show())", StringComparison.Ordinal));
        var soulGoo = Read("GooBelt_SoulGooRenderScript");
        context.Check("Nicole's gag sets its expression through zadLibs.ApplyGagEffect when the gag finishes locking and on every UD update, for Nicole-only gags on other actors than the player",
            soulGoo.Contains("Function InitPostPost()\n    parent.InitPostPost()\n    ApplyNicoleGagExpression()", StringComparison.Ordinal)
            && soulGoo.Contains("Function OnUpdatePost(Float timePassed)\n    parent.OnUpdatePost(timePassed)\n    ApplyNicoleGagExpression()", StringComparison.Ordinal)
            && soulGoo.Contains("if NicoleOnly && UD_DeviceType == \"Gag\" && loc_wearer && loc_wearer != Game.GetPlayer()\n        libs.ApplyGagEffect(loc_wearer)", StringComparison.Ordinal));
        var fragment = Read("TIF_GooBelt_MarriageRingLove");
        context.Check("TIF_GooBelt_MarriageRingLove.psc extends TopicInfo and sets the controls unlocked flag",
            fragment.Contains("Scriptname TIF_GooBelt_MarriageRingLove extends TopicInfo", StringComparison.Ordinal)
            && fragment.Contains("Marriage.SetControlsUnlocked(True)", StringComparison.Ordinal));
    }
}
