using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Autonomous Master contract (docs/spec/devices/autonomous-master.md). Expectations are written out independently of the builder.
internal static class AutonomousMasterVerifier
{
    private static readonly FormKey BeltInventory = new(GameForms.GooBelt, 0xAFA);
    private static readonly FormKey BeltRendered = new(GameForms.GooBelt, 0xAFB);
    private static readonly FormKey QuestKey = new(GameForms.GooBelt, 0xAFC);
    private static readonly FormKey Terms = new(GameForms.GooBelt, 0xAFD);
    private static readonly FormKey Strictness = new(GameForms.GooBelt, 0xAFE);
    private static readonly FormKey Confinement = new(GameForms.GooBelt, 0xAFF);
    private static readonly FormKey Confirm = new(GameForms.GooBelt, 0xB01);
    private static readonly FormKey Status = new(GameForms.GooBelt, 0xB02);
    private static readonly FormKey PetSuitInventory = new(GameForms.GooBelt, 0xB03);
    private static readonly FormKey PetSuitRendered = new(GameForms.GooBelt, 0xB04);
    private static readonly FormKey PetMark = new(GameForms.GooBelt, 0xB05);
    private static readonly FormKey GearMsg = new(GameForms.GooBelt, 0xB16);
    private static readonly FormKey StatusBack = new(GameForms.GooBelt, 0xB17);
    private static readonly FormKey McmRemoveImplant = new(GameForms.GooBelt, 0xB18);
    private static readonly FormKey McmRemoveGear = new(GameForms.GooBelt, 0xB19);
    private static readonly FormKey SpendMsg = new(GameForms.GooBelt, 0xB1B);
    private static readonly FormKey BraFittedMsg = new(GameForms.GooBelt, 0xB1D);

    private static readonly (string Label, FormKey Inventory, FormKey Rendered, string RenderScript,
        FormKey DeviceKeyword, BipedObjectFlag Slot)[] Gear =
    [
        ("belt", FormIds.AutonomousBeltInventory, FormIds.AutonomousBeltRendered, "GooBelt_AutonomousBeltRenderScript", GameForms.ZadDeviousBelt, (BipedObjectFlag)0x80000),
        ("bra", FormIds.AutonomousBraInventory, FormIds.AutonomousBraRendered, "GooBelt_DeviceRenderScript", GameForms.ZadDeviousBra, (BipedObjectFlag)0x04000000),
        ("collar", FormIds.AutonomousCollarInventory, FormIds.AutonomousCollarRendered, "GooBelt_DeviceRenderScript", GameForms.ZadDeviousCollar, (BipedObjectFlag)0x8000),
        ("arm cuffs", FormIds.AutonomousArmCuffsInventory, FormIds.AutonomousArmCuffsRendered, "GooBelt_DeviceRenderScript", GameForms.ZadDeviousArmCuffs, (BipedObjectFlag)0x20000000),
        ("leg cuffs", FormIds.AutonomousLegCuffsInventory, FormIds.AutonomousLegCuffsRendered, "GooBelt_DeviceRenderScript", GameForms.ZadDeviousLegCuffs, (BipedObjectFlag)0x00800000),
        ("genital piercing", FormIds.AutonomousGenitalPiercingInventory, FormIds.AutonomousGenitalPiercingRendered, "GooBelt_AutonomousPiercingRenderScript", GameForms.ZadPiercingsVaginal, (BipedObjectFlag)0x00100000),
        ("nipple piercings", FormIds.AutonomousNipplePiercingInventory, FormIds.AutonomousNipplePiercingRendered, "GooBelt_AutonomousPiercingRenderScript", GameForms.ZadPiercingsNipple, (BipedObjectFlag)0x00200000),
        ("vaginal plug", FormIds.AutonomousPlugVaginalInventory, FormIds.AutonomousPlugVaginalRendered, "GooBelt_AutonomousPlugRenderScript", GameForms.ZadPlugVaginal, (BipedObjectFlag)0x08000000),
        ("anal plug", FormIds.AutonomousPlugAnalInventory, FormIds.AutonomousPlugAnalRendered, "GooBelt_AutonomousPlugRenderScript", GameForms.ZadPlugAnal, (BipedObjectFlag)0x00040000),
    ];

    public static void Verify(VerificationContext context, string repoRoot)
    {
        var mod = context.Mod;
        var quest = mod.Quests.SingleOrDefault(candidate => candidate.FormKey == QuestKey);
        context.Check("the Autonomous Master controller quest exists at 000AFC as a start-game-enabled Type None quest with the Pet mark alias and objective",
            quest?.EditorID == "GooBelt_AutonomousMasterQuest" && quest.Flags.HasFlag(Quest.Flag.StartGameEnabled)
            && quest.Type == Quest.TypeEnum.None && quest.Stages.Count == 0 && quest.Objectives.Count == 1
            && quest.Aliases.Count == 1 && quest.NextAliasID == 1
            && quest.Aliases[0].ID == 0 && quest.Aliases[0].Name == "PetMark"
            && quest.Aliases[0].Type == QuestAlias.TypeEnum.Reference
            && quest.Aliases[0].Flags == QuestAlias.Flag.Optional
            && quest.Objectives[0].Index == 10 && quest.Objectives[0].DisplayText?.String == "Reach the mark"
            && quest.Objectives[0].Targets.Count == 1 && quest.Objectives[0].Targets[0].AliasID == 0);
        var script = quest?.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_AutonomousMasterScript");
        context.Check("the controller carries GooBelt_AutonomousMasterScript and links the belt, pet suit, mark, implant and the contract messages",
            script is not null
            && context.ObjectProperty(script, "ImplantRendered") == FormIds.ImplantRendered
            && context.ObjectProperty(script, "BeltInventory") == BeltInventory
            && context.ObjectProperty(script, "BeltRendered") == BeltRendered
            && context.ObjectProperty(script, "PetSuitInventory") == PetSuitInventory
            && context.ObjectProperty(script, "PetSuitRendered") == PetSuitRendered
            && context.ObjectProperty(script, "PetMarkBase") == PetMark
            && context.ObjectProperty(script, "Gold") == GameForms.Gold
            && context.ObjectProperty(script, "TermsMsg") == Terms
            && context.ObjectProperty(script, "StrictnessMsg") == Strictness
            && context.ObjectProperty(script, "ConfinementMsg") == Confinement
            && context.ObjectProperty(script, "ConfirmMsg") == Confirm
            && context.ObjectProperty(script, "StatusMsg") == Status);

        VerifyMessages(context);
        VerifyGear(context, mod);
        VerifyNoGooText(context, mod);
        VerifyBelt(context, mod);
        VerifyPetSuit(context, mod);
        VerifyMark(context, mod);
        VerifySource(context, repoRoot);
    }

    private static void VerifyMessages(VerificationContext context)
    {
        VerifyMessage(context, Terms, "GooBelt_AutonomousTermsMsg",
            ["Allow early release", "No early release", "(Back)"]);
        VerifyMessage(context, Strictness, "GooBelt_AutonomousStrictnessMsg",
            ["Lenient", "Standard", "Strict", "Merciless", "(Back)"]);
        VerifyMessage(context, Confinement, "GooBelt_AutonomousConfinementMsg",
            ["Anywhere", "Fence", "Hold", "Cell", "(Back)"]);
        VerifyMessage(context, Confirm, "GooBelt_AutonomousConfirmMsg",
            ["Seal", "(Back)", "Cancel"]);
        const string StatusText = "Remaining: %.1f days\nFavor: %.0f";
        VerifyMessage(context, Status, "GooBelt_AutonomousStatusMsg",
            ["End contract (early release)", "Spend Favor", "Manage the Master's gear", "(Back)"], StatusText);
        VerifyMessage(context, StatusBack, "GooBelt_AutonomousStatusBackMsg",
            ["Spend Favor", "Manage the Master's gear", "(Back)"], StatusText);
        VerifyMessage(context, SpendMsg, "GooBelt_AutonomousSpendMsg",
            ["Remove a day (50 Favor)", "Allow an orgasm (25 Favor)", "(Back)"], "Favor: %.0f\nRemaining: %.1f days");
        // Each of the four purchase buttons hides while its piece is worn (GetItemCount(rendered) == 0 on the player) or its fit is
        // queued (GetGlobalValue(pending) == 0), both ANDed. (Back) has none.
        VerifyMessage(context, GearMsg, "GooBelt_AutonomousGearMsg",
            ["Equip bra (100 Septims)", "Equip posture collar (100 Septims)",
             "Equip arm cuffs (100 Septims)", "Equip leg cuffs (100 Septims)", "(Back)"],
            hideWhenWorn: [FormIds.AutonomousBraRendered, FormIds.AutonomousCollarRendered,
                FormIds.AutonomousArmCuffsRendered, FormIds.AutonomousLegCuffsRendered],
            hideWhenPending: [FormIds.AutonomousBraPending, FormIds.AutonomousCollarPending,
                FormIds.AutonomousArmCuffsPending, FormIds.AutonomousLegCuffsPending]);
        VerifyPendingGlobals(context);
        VerifyMessage(context, BraFittedMsg, "GooBelt_AutonomousBraFittedMsg", ["OK"],
            "The bra squeezes tightly around your chest. You feel a sharp stinging from your nipples as they're pulled into the bra, locking them in place.");
        VerifyMessage(context, McmRemoveImplant, "GooBelt_McmRemoveImplantMsg", ["Remove", "(Back)"]);
        VerifyMessage(context, McmRemoveGear, "GooBelt_McmRemoveAutonomousGearMsg", ["Remove", "(Back)"]);
    }

    private static void VerifyMessage(VerificationContext context, FormKey key, string editorId, string[] buttons,
        string? description = null, FormKey[]? hideWhenWorn = null, FormKey[]? hideWhenPending = null)
    {
        hideWhenWorn ??= [];
        hideWhenPending ??= [];
        var message = context.Mod.Messages.SingleOrDefault(candidate => candidate.FormKey == key);
        if (message is null)
        {
            context.Check($"{editorId} exists as an unconditioned message box with {buttons.Length} buttons", false);
            return;
        }

        context.Check($"{editorId} exists as a message box with {buttons.Length} buttons" + (description is null ? "" : " and the expected text"),
            message.EditorID == editorId && message.Flags.HasFlag(Message.Flag.MessageBox)
            && message.MenuButtons.Select(button => button.Text?.String).SequenceEqual(buttons)
            && (description is null || message.Description?.String == description));
        for (var index = 0; index < buttons.Length; index++)
        {
            var conditions = message.MenuButtons[index].Conditions;
            var expected = index < hideWhenWorn.Length ? hideWhenWorn[index] : (FormKey?)null;
            if (expected is null)
            {
                context.Check($"{editorId} button \"{buttons[index]}\" is unconditioned", conditions.Count == 0);
                continue;
            }

            var pending = index < hideWhenPending.Length ? hideWhenPending[index] : (FormKey?)null;
            context.Check($"{editorId} button \"{buttons[index]}\" has exactly two ANDed conditions: {expected.Value.ID:X6} is not worn (GetItemCount == 0 on the player) and {pending?.ID:X6} is 0 (GetGlobalValue == 0)",
                conditions.Count == (pending is null ? 1 : 2)
                && conditions[0] is ConditionFloat condition
                && !condition.Flags.HasFlag(Condition.Flag.OR)
                && condition.CompareOperator == CompareOperator.EqualTo && condition.ComparisonValue == 0f
                && condition.Data is GetItemCountConditionData data
                && data.RunOnType == Condition.RunOnType.Reference && data.Reference.FormKey == GameForms.PlayerRef
                && data.ItemOrList.Link.FormKey == expected.Value
                && (pending is null
                    || (conditions[1] is ConditionFloat second
                        && !second.Flags.HasFlag(Condition.Flag.OR)
                        && second.CompareOperator == CompareOperator.EqualTo && second.ComparisonValue == 0f
                        && second.Data is GetGlobalValueConditionData globalData
                        && globalData.Global.Link.FormKey == pending.Value)));
        }
    }

    private static void VerifyPendingGlobals(VerificationContext context)
    {
        var expected = new[]
        {
            (FormIds.AutonomousBraPending, "GooBelt_AutonomousBraPending"),
            (FormIds.AutonomousCollarPending, "GooBelt_AutonomousCollarPending"),
            (FormIds.AutonomousArmCuffsPending, "GooBelt_AutonomousArmCuffsPending"),
            (FormIds.AutonomousLegCuffsPending, "GooBelt_AutonomousLegCuffsPending"),
        };
        context.Check("the four Autonomous gear pending globals exist as short globals with value 0",
            expected.All(entry => context.Mod.Globals.SingleOrDefault(global => global.FormKey == entry.Item1) is IGlobalShortGetter { Data: 0 } found
                && found.EditorID == entry.Item2));
    }

    private static void VerifyGear(VerificationContext context, SkyrimMod mod)
    {
        foreach (var (label, inventoryKey, renderedKey, renderScriptName, deviceKeyword, slot) in Gear)
        {
            var inventory = mod.Armors.SingleOrDefault(armor => armor.FormKey == inventoryKey);
            var rendered = mod.Armors.SingleOrDefault(armor => armor.FormKey == renderedKey);
            context.Check($"the Autonomous {label} pair exists at {inventoryKey.ID:X6}/{renderedKey.ID:X6}",
                inventory is not null && rendered is not null);
            if (inventory is null || rendered is null)
            {
                continue;
            }

            var equip = context.Script(inventory, "GooBelt_AutonomousEquipScript");
            var render = context.Script(rendered, renderScriptName);
            context.Check($"the Autonomous {label} uses the Autonomous equip script and {renderScriptName}",
                equip is not null && render is not null);
            context.Check($"the Autonomous {label} is sealed with ObeysAutonomousLock",
                render is not null && context.BoolProperty(render, "ObeysAutonomousLock") == true);
            if (render is not null && renderScriptName is "GooBelt_AutonomousPlugRenderScript" or "GooBelt_AutonomousPiercingRenderScript")
            {
                // UD drives these as vibrators: a positive strength, never a forever duration (-1 starts a vibrator that ignores
                // canVibrate and that UD never turns off), edging mode 0 and, on a plug, no deflate drift.
                context.Check($"the Autonomous {label} is a UD vibrator with strength {Items.AutonomousVibStrength}, a positive or default duration and edging mode 0",
                    context.IntProperty(render, "UD_VibStrength") == Items.AutonomousVibStrength
                    && context.IntProperty(render, "UD_EdgingMode") == 0
                    && (!render.Properties.Any(property => property.Name == "UD_VibDuration")
                        || context.IntProperty(render, "UD_VibDuration") > 0));
                if (renderScriptName == "GooBelt_AutonomousPlugRenderScript")
                {
                    context.Check($"the Autonomous {label} has no deflate drift (UD_DeflateRate 0)",
                        render.Properties.OfType<ScriptFloatProperty>().Any(property => property.Name == "UD_DeflateRate" && property.Data == 0f));
                }
            }
            context.Check($"the Autonomous {label} renders in the expected body slot",
                rendered.BodyTemplate?.FirstPersonFlags == slot);
            if (renderedKey == FormIds.AutonomousNipplePiercingRendered)
            {
                // DD NG's Jeweled Rings (Nipples) (Soulgem): the inventory model, the rendered slot and the addon all come from it.
                context.Check("the Autonomous nipple piercings use DD NG's zadNG_RingsNSoulAA armature (Expansion 0xA10075) alone",
                    rendered.Armature.Select(link => link.FormKey).SequenceEqual([GameForms.RingsNipplePiercingAddon]));
            }

            if (renderedKey == FormIds.AutonomousBraRendered)
            {
                // The addon claims slots 51 and 56 so it covers the nipple piercings (slot 51); the ARMO keeps only 56 (checked above), as
                // ARMO slots drive equip conflicts and would unequip the piercings.
                var addon = mod.ArmorAddons.SingleOrDefault(candidate => candidate.FormKey == FormIds.AutonomousBraArmature);
                context.Check("the Autonomous bra links only its own ArmorAddon copy, which claims exactly slots 51 and 56",
                    addon is not null && rendered.Armature.Select(link => link.FormKey).SequenceEqual([FormIds.AutonomousBraArmature])
                    && addon.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x04200000);
            }
            foreach (var keyword in new[]
            {
                deviceKeyword, GameForms.ZadLockable, GameForms.ZadQuestItem,
                GameForms.UdUnforgivingDevice, FormIds.AutonomousGearKeyword,
            })
            {
                context.Check($"the Autonomous {label} carries {keyword.ID:X6}", context.HasKeyword(rendered, keyword));
            }
        }
    }

    // The Master's steel set is not goo-related: no player-facing name or description of its items may mention goo.
    private static void VerifyNoGooText(VerificationContext context, SkyrimMod mod)
    {
        var keys = Gear.SelectMany(gear => new[] { gear.Inventory, gear.Rendered })
            .Concat([BeltInventory, BeltRendered, PetSuitInventory, PetSuitRendered])
            .ToHashSet();
        var armors = mod.Armors.Where(armor => keys.Contains(armor.FormKey)).ToList();
        context.Check("every Autonomous item record exists to be checked for goo wording", armors.Count == keys.Count);
        context.Check("no Autonomous item record's name or description mentions goo",
            armors.All(armor => armor.Name?.String?.Contains("goo", StringComparison.OrdinalIgnoreCase) != true
                && armor.Description?.String?.Contains("goo", StringComparison.OrdinalIgnoreCase) != true));
        var mark = mod.Activators.SingleOrDefault(activator => activator.FormKey == PetMark);
        context.Check("the Autonomous pet mark's name does not mention goo",
            mark is not null && mark.Name?.String?.Contains("goo", StringComparison.OrdinalIgnoreCase) != true);
    }

    private static void VerifyBelt(VerificationContext context, SkyrimMod mod)
    {
        var inventory = mod.Armors.SingleOrDefault(armor => armor.FormKey == BeltInventory);
        var rendered = mod.Armors.SingleOrDefault(armor => armor.FormKey == BeltRendered);
        context.Check("the Autonomous belt records exist at 000AFA and 000AFB",
            inventory?.EditorID == "GooBelt_AutonomousBelt_Inventory" && rendered?.EditorID == "GooBelt_AutonomousBelt_Rendered");
        if (inventory is null || rendered is null)
        {
            return;
        }

        FormKey[] required =
        [
            GameForms.ZadDeviousBelt, GameForms.ZadLockable, GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice, FormIds.AutonomousGearKeyword,
        ];
        context.Check("the Autonomous belt rendered record carries the belt/lockable/quest/UD/AM keywords",
            required.All(key => context.HasKeyword(rendered, key)));
        context.Check("the Autonomous belt renders in slot 49 with the Steel belt's ArmorAddon",
            rendered.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x80000
            && rendered.Armature.Count > 0);
        var equip = context.Script(inventory, "GooBelt_AutonomousEquipScript");
        context.Check("the Autonomous belt inventory uses the Autonomous equip script, destroys on removal and links the pair",
            equip is not null && context.BoolProperty(equip, "DestroyOnRemove") == true
            && context.ObjectProperty(equip, "deviceInventory") == BeltInventory
            && context.ObjectProperty(equip, "deviceRendered") == BeltRendered);
        var render = context.Script(rendered, "GooBelt_AutonomousBeltRenderScript");
        context.Check("the Autonomous belt rendered uses the AM belt script, has no UD locks, no Warded wiring and refuses every key",
            render is not null
            && render.Properties.All(property => property.Name is not ("UD_LockList" or "UD_LockNameList" or "WardedMonitor"
                or "WardedLockoutKeywords" or "ObeysWardedLockout" or "HasWardedMenu"))
            && context.BoolProperty(render, "KeyUnlockable") == false
            && context.BoolProperty(render, "ObeysAutonomousLock") == true);
        context.Check("the Autonomous belt rendered record does not carry zad_PermitAnal (the anal plug is a separate device)",
            !context.HasKeyword(rendered, GameForms.ZadPermitAnal));
        context.Check("the Autonomous belt records carry the engine Quest Item flag",
            (inventory.MajorRecordFlagsRaw & Items.QuestItemFlag) != 0 && (rendered.MajorRecordFlagsRaw & Items.QuestItemFlag) != 0);
    }

    private static void VerifyPetSuit(VerificationContext context, SkyrimMod mod)
    {
        var inventory = mod.Armors.SingleOrDefault(armor => armor.FormKey == PetSuitInventory);
        var rendered = mod.Armors.SingleOrDefault(armor => armor.FormKey == PetSuitRendered);
        context.Check("the Autonomous pet suit records exist at 000B03 and 000B04",
            inventory?.EditorID == "GooBelt_AutonomousPetSuit_Inventory" && rendered?.EditorID == "GooBelt_AutonomousPetSuit_Rendered");
        if (inventory is null || rendered is null)
        {
            return;
        }

        var equip = context.Script(inventory, "GooBelt_EquipScript");
        var render = context.Script(rendered, "GooBelt_AutonomousPetSuitRenderScript");
        if (equip is null || render is null)
        {
            context.Check("the pet suit carry both of our scripts", false);
            return;
        }

        context.Check("the pet suit keeps DD's ArmorAddon and source slow-effect enchantment",
            rendered.Armature.Any(link => link.FormKey == new FormKey(GameForms.DeviousExpansion, 0x04A780))
            && rendered.ObjectEffect?.FormKey == new FormKey(GameForms.DeviousExpansion, 0x06020736));
        context.Check("the pet suit pair is rebound to our equip/render scripts, destroys on removal and refuses every key",
            context.BoolProperty(equip, "DestroyOnRemove") == true
            && context.ObjectProperty(equip, "deviceInventory") == PetSuitInventory
            && context.ObjectProperty(equip, "deviceRendered") == PetSuitRendered
            && context.ObjectProperty(equip, "zad_DeviousDevice") == context.ObjectProperty(render, "UD_DeviceKeyword")
            && context.BoolProperty(render, "KeyUnlockable") == false
            && render.Properties.All(property => property.Name is not ("UD_LockList" or "UD_LockNameList"
                or "ObeysWardedLockout" or "WardedMonitor" or "WardedLockoutKeywords")));
        context.Check("the pet suit carries our device keyword and the engine Quest Item flag",
            context.HasKeyword(inventory, FormIds.DeviceKeyword) && context.HasKeyword(rendered, FormIds.DeviceKeyword)
            && (inventory.MajorRecordFlagsRaw & Items.QuestItemFlag) != 0
            && (rendered.MajorRecordFlagsRaw & Items.QuestItemFlag) != 0);
    }

    private static void VerifyMark(VerificationContext context, SkyrimMod mod)
    {
        var mark = mod.Activators.SingleOrDefault(activator => activator.FormKey == PetMark);
        context.Check("the Autonomous pet mark exists at 000B05 with a bright vanilla glow model and non-zero bounds",
            mark?.EditorID == "GooBelt_AutonomousPetMark"
            && mark.Model?.File.GivenPath == "Effects\\FXGlowFillRoundXBrt.nif"
            && mark.ObjectBounds is { First: var first, Second: var second }
            && first.X < 0 && first.Y < 0 && first.Z < 0
            && second.X > 0 && second.Y > 0 && second.Z > 0);
    }

    // The text from the signature to its end keyword, or "" when the signature is missing.
    private static string FunctionBody(string source, string signature, string end = "EndFunction")
    {
        var start = source.IndexOf(signature, StringComparison.Ordinal);
        if (start < 0)
        {
            return "";
        }

        var stop = source.IndexOf(end, start, StringComparison.Ordinal);
        return stop < 0 ? "" : source[start..stop];
    }

    private static void VerifySource(VerificationContext context, string repoRoot)
    {
        var controller = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_AutonomousMasterScript.psc");
        var belt = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_AutonomousBeltRenderScript.psc");
        var pet = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_AutonomousPetSuitRenderScript.psc");
        var device = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_DeviceRenderScript.psc");
        context.Check("the Autonomous Master script sources exist",
            File.Exists(controller) && File.Exists(belt) && File.Exists(pet));
        if (!File.Exists(controller) || !File.Exists(belt) || !File.Exists(pet))
        {
            return;
        }

        var source = File.ReadAllText(controller);
        var utilsSource = File.ReadAllText(Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_Utils.psc"));
        var gearMenu = source.IndexOf("Function ManageAutonomousGear()", StringComparison.Ordinal);
        var gearMenuBody = gearMenu < 0 ? "" : source[gearMenu..source.IndexOf("EndFunction", gearMenu, StringComparison.Ordinal)];
        context.Check("the gear menu loops until Back, acts only on the four purchase buttons and has no all-worn early exit",
            gearMenuBody.Length > 0 && gearMenuBody.Contains("while IsActive()", StringComparison.Ordinal)
            && gearMenuBody.Contains("loc_pick >= 0 && loc_pick < 4", StringComparison.Ordinal)
            && !gearMenuBody.Contains("You wear all of the Master's steel.", StringComparison.Ordinal));
        context.Check("the Spend Favor and status menus loop until Back",
            FunctionBody(source, "Function SpendFavor()").Contains("while IsActive()", StringComparison.Ordinal)
            && FunctionBody(source, "Bool Function OpenStatus()").Contains("while IsActive()", StringComparison.Ordinal));
        var statusBody = FunctionBody(source, "Bool Function OpenStatus()");
        context.Check("OpenStatus returns True only on the End contract branch (a gear pick no longer closes the chain)",
            statusBody.Split("return True").Length - 1 == 1
            && statusBody.Contains("Complete(True, False)\n            return True", StringComparison.Ordinal)
            && statusBody.Contains("ManageAutonomousGear()\n", StringComparison.Ordinal)
            && !statusBody.Contains("return ManageAutonomousGear()", StringComparison.Ordinal));
        var registerBody = FunctionBody(source, "Function RegisterUDEvents()");
        context.Check("the gear fit mod event is registered by RegisterUDEvents, which OnInit and OnLoadReset both call",
            registerBody.Contains("RegisterForModEvent(FitGearEventName, \"OnFitGearEvent\")", StringComparison.Ordinal)
            && FunctionBody(source, "Event OnInit()", "EndEvent").Contains("RegisterUDEvents()", StringComparison.Ordinal)
            && FunctionBody(source, "Function OnLoadReset()").Contains("RegisterUDEvents()", StringComparison.Ordinal)
            && source.Contains("Event OnFitGearEvent(", StringComparison.Ordinal));
        context.Check("the gear fit state (queue, busy flag, pending globals) is cleared at contract start, contract end and load",
            FunctionBody(source, "Function CompleteInternal(Bool abEarly, Bool abDebug)").Contains("ClearGearFitState(", StringComparison.Ordinal)
            && FunctionBody(source, "Function OnLoadReset()").Contains("ClearGearFitState(", StringComparison.Ordinal)
            && FunctionBody(source, "Bool Function StartContract(Int aiEarly, Int aiStrict, Int aiConfine)").Contains("ClearGearFitState(", StringComparison.Ordinal));
        var startBody = FunctionBody(source, "Bool Function StartContract(Int aiEarly, Int aiStrict, Int aiConfine)");
        var queueBody = FunctionBody(source, "Function FitQueuedGear(Actor akPlayer, Int aiWhich)");
        var petStartBody = FunctionBody(source, "Bool Function StartPet(");
        context.Check("the conjuration equip effect plays once on a contract start that fitted new gear, an optional gear fit and a Pet start, through GooBelt's conjuration spell",
            source.Split("CastConjureEffect(", StringSplitOptions.None).Length - 1 == 3
            && startBody.Contains("Bool loc_newGear = !loc_hadBelt", StringComparison.Ordinal)
            && startBody.Contains("if loc_newGear\n        GooBelt_Utils.CastConjureEffect(loc_player)", StringComparison.Ordinal)
            && queueBody.Contains("GooBelt_Utils.CastConjureEffect(akPlayer)\n            if PayGear", StringComparison.Ordinal)
            && petStartBody.Contains("GooBelt_Utils.CastConjureEffect(akPlayer)\n    Debug.Trace(\"GooBelt Autonomous Master: Pet mark placed at ", StringComparison.Ordinal)
            && !FunctionBody(source, "Bool Function FitMandatoryGear(Actor akPlayer)").Contains("CastConjureEffect(", StringComparison.Ordinal)
            && utilsSource.Contains("Spell Function ConjureSpell()", StringComparison.Ordinal)
            && utilsSource.Contains("loc_spell.Cast(akActor, akActor)", StringComparison.Ordinal));
        var instructionBody = FunctionBody(source, "String Function DirectiveInstruction(Int aiDirective)");
        var directiveNames = System.Text.RegularExpressions.Regex
            .Matches(source, @"^Int Property (Directive\w+) = \d+ AutoReadOnly", System.Text.RegularExpressions.RegexOptions.Multiline)
            .Select(match => match.Groups[1].Value)
            .Where(name => name != "DirectiveNone")
            .ToList();
        context.Check("DirectiveInstruction has an explicit case for every Directive* constant (DirectiveNone excepted), traces the fallback and Pet is the only place that states the time limit",
            directiveNames.Count >= 6
            && directiveNames.All(name => instructionBody.Contains($"aiDirective == {name}", StringComparison.Ordinal))
            && instructionBody.Contains("Debug.Trace(", StringComparison.Ordinal)
            && !instructionBody.Contains("return \"obey.\"", StringComparison.Ordinal)
            && !FunctionBody(source, "Bool Function StartPet(").Contains("Notification(", StringComparison.Ordinal));
        var petBody = FunctionBody(source, "Bool Function StartPet(");
        context.Check("StartPet returns a Bool, traces each bail-out/rejection/placement, tries 2,400-4,000 first and falls back to shorter safe-location rings, snaps with PO3 and never requires HasLOS",
            petBody.Split("Debug.Trace(").Length - 1 == 8
            && petBody.Split("return False").Length - 1 == 4
            && petBody.Contains("return True", StringComparison.Ordinal)
            && petBody.Contains("PetMarkBase is not set", StringComparison.Ordinal)
            && petBody.Contains("no reachable mark placed", StringComparison.Ordinal)
            && source.Contains("Int Property PetFallbackAttempts = 4 AutoReadOnly", StringComparison.Ordinal)
            && source.Contains("Float Property PetDistanceMin = 2400.0 AutoReadOnly", StringComparison.Ordinal)
            && source.Contains("Float Property PetDistanceMax = 4000.0 AutoReadOnly", StringComparison.Ordinal)
            && source.Contains("Float Property PetReachMin = 2000.0 AutoReadOnly", StringComparison.Ordinal)
            && source.Contains("Float Property PetReachMax = 4800.0 AutoReadOnly", StringComparison.Ordinal)
            && petBody.Contains("while loc_tier < 3 && !loc_mark", StringComparison.Ordinal)
            && petBody.Contains("loc_min = 1800.0", StringComparison.Ordinal)
            && petBody.Contains("loc_min = 1200.0", StringComparison.Ordinal)
            && petBody.Contains("loc_reach >= loc_reachMin && loc_reach <= loc_reachMax", StringComparison.Ordinal)
            && petBody.Contains("falling back to shorter range tier", StringComparison.Ordinal)
            && petBody.Contains("Pet mark candidate rejected (", StringComparison.Ordinal)
            && petBody.Contains("loc_reason", StringComparison.Ordinal)
            && petBody.Contains("loc_requested = loc_distance", StringComparison.Ordinal)
            && source.Contains("Float Property PetMarkScale = 2.5 AutoReadOnly", StringComparison.Ordinal)
            && petBody.Contains("akPlayer.GetAngleZ() + Utility.RandomFloat(-60.0, 60.0)", StringComparison.Ordinal)
            && petBody.Contains("Math.Sin(loc_angle) * loc_distance", StringComparison.Ordinal)
            && petBody.Contains("Math.Cos(loc_angle) * loc_distance", StringComparison.Ordinal)
            && petBody.Contains("zadNativeFunctions.PluginInstalled(GooBelt_Utils.Po3PluginName())", StringComparison.Ordinal)
            && petBody.Contains("PO3_SKSEFunctions.MoveToNearestNavmeshLocation(loc_candidate)", StringComparison.Ordinal)
            && petBody.Contains("loc_candidate.SetScale(PetMarkScale)", StringComparison.Ordinal)
            && petBody.Contains("loc_candidate.GetParentCell() == loc_playerCell", StringComparison.Ordinal)
            && petBody.Contains("loc_candidate.GetCurrentLocation()", StringComparison.Ordinal)
            && petBody.Contains("loc_markLocation == loc_playerLocation", StringComparison.Ordinal)
            && petBody.Contains("akPlayer.GetDistance(loc_candidate)", StringComparison.Ordinal)
            && petBody.Contains("StorageUtil.SetFloatValue(akPlayer, K(\"PetMarkX\"), loc_mark.GetPositionX())", StringComparison.Ordinal)
            && petBody.Contains("not snapped to the navmesh", StringComparison.Ordinal)
            && !petBody.Contains("HasLOS(", StringComparison.Ordinal)
            && source.Contains("aiDirective == DirectivePet && !StartPet(akPlayer)", StringComparison.Ordinal));
        context.Check("the Pet mark is a compass objective: alias 0/objective 10 shown with the task, cleared with the mark and restored on load",
            source.Contains("Function ShowPetMarkObjective(ObjectReference akMark)", StringComparison.Ordinal)
            && source.Contains("GetAlias(0) as ReferenceAlias", StringComparison.Ordinal)
            && source.Contains("loc_alias.ForceRefTo(akMark)", StringComparison.Ordinal)
            && source.Contains("SetObjectiveDisplayed(10, True)", StringComparison.Ordinal)
            && source.Contains("Function ClearPetMarkObjective()", StringComparison.Ordinal)
            && source.Contains("loc_alias.Clear()", StringComparison.Ordinal)
            && source.Contains("SetObjectiveDisplayed(10, False)", StringComparison.Ordinal)
            && source.Contains("Function RefreshPetMarkObjective()", StringComparison.Ordinal)
            && FunctionBody(source, "Bool Function StartPet(").Contains("ShowPetMarkObjective(loc_mark)", StringComparison.Ordinal)
            && FunctionBody(source, "Function RemoveMark()").Contains("ClearPetMarkObjective()", StringComparison.Ordinal)
            && FunctionBody(source, "Bool Function StartContract(Int aiEarly, Int aiStrict, Int aiConfine)").Contains("ClearPetMarkObjective()", StringComparison.Ordinal)
            && FunctionBody(source, "Function OnLoadReset()").Contains("RefreshPetMarkObjective()", StringComparison.Ordinal));
        context.Check("the Pet timer starts after the instruction and progress uses the stored mark coordinates",
            FunctionBody(source, "Bool Function StartDirectiveKind(Actor akPlayer, Int aiDirective)").Contains("StorageUtil.SetFloatValue(akPlayer, K(\"PetRemaining\"), PetTimeoutSeconds)", StringComparison.Ordinal)
            && FunctionBody(source, "Bool Function StartDirectiveKind(Actor akPlayer, Int aiDirective)").Contains("K(\"PetStartedReal\")", StringComparison.Ordinal)
            && FunctionBody(source, "Float Function PetDistance(Actor akPlayer)").Contains("K(\"PetMarkX\")", StringComparison.Ordinal)
            && FunctionBody(source, "Function UpdatePet(Actor akPlayer, Float afRealDelta)").Contains("PetDistance(akPlayer) <= PetSuccessRadius", StringComparison.Ordinal)
            && FunctionBody(source, "Function SucceedPet(Actor akPlayer)").Contains("Debug.Trace(\"GooBelt Autonomous Master: Pet succeeded", StringComparison.Ordinal)
            && FunctionBody(source, "Function AbortPet(Actor akPlayer, Bool abLinger, String asReason = \"ended\")").Contains("Debug.Trace(\"GooBelt Autonomous Master: Pet ", StringComparison.Ordinal)
            && FunctionBody(source, "Function UpdatePet(Actor akPlayer, Float afRealDelta)").Contains("failed: time expired", StringComparison.Ordinal)
            && FunctionBody(source, "Function UpdatePet(Actor akPlayer, Float afRealDelta)").Contains("failed: left the safe location or cell", StringComparison.Ordinal)
            && FunctionBody(source, "String Function DirectiveInstruction(Int aiDirective)").Contains("crawl to the mark within ", StringComparison.Ordinal)
            && !source.Contains("glowing mark", StringComparison.Ordinal));
        context.Check("Pet suit removal falls back to direct force removal, retries a failed linger and cleans orphaned suits",
            source.Contains("Bool Function RemovePetSuit()", StringComparison.Ordinal)
            && source.Contains("GooBelt_Utils.ForceRemoveOwnedDevice(loc_player, PetSuitInventory, PetSuitRendered,", StringComparison.Ordinal)
            && utilsSource.Contains("Bool Function ForceRemoveOwnedDevice(Actor akActor, Armor akInventory, Armor akRendered, String asLabel) Global", StringComparison.Ordinal)
            && source.Contains("Bool Function PetSuitPresent(Actor akPlayer)", StringComparison.Ordinal)
            && source.Contains("Function CleanupOrphanPetSuit(Actor akPlayer)", StringComparison.Ordinal)
            && FunctionBody(source, "Function TickInternal(").Contains("CleanupOrphanPetSuit(loc_player)", StringComparison.Ordinal)
            && FunctionBody(source, "Function TickPetLinger(Actor akPlayer, Float afRealDelta)").Contains("if RemovePetSuit()", StringComparison.Ordinal)
            && FunctionBody(source, "Function TickPetLinger(Actor akPlayer, Float afRealDelta)").Contains("StorageUtil.SetFloatValue(akPlayer, K(\"PetLingerRemaining\"), 1.0)", StringComparison.Ordinal)
            && FunctionBody(source, "Function RemovePetDevices()").Contains("RemovePetSuit()\n    RemoveMark()", StringComparison.Ordinal)
            && FunctionBody(source, "Bool Function RemovePetSuit()").Contains("GooBelt_Utils.ForceRemoveOwnedDevice", StringComparison.Ordinal)
            && !FunctionBody(source, "Bool Function RemovePetSuit()").Contains("RemoveDeviceWithRetries", StringComparison.Ordinal)
            && utilsSource.Contains("Int loc_pass = 0", StringComparison.Ordinal)
            && utilsSource.Contains("while loc_pass < 2", StringComparison.Ordinal)
            && utilsSource.Contains("force-removing residual", StringComparison.Ordinal));
        var contractFlowBody = FunctionBody(source, "Function BeginContractFlow()");
        context.Check("Seal checks blockers before mutating state, shows a blocking popup and exits without reopening the menu chain",
            source.Contains("String Function SealBlockReason(Actor akPlayer)", StringComparison.Ordinal)
            && contractFlowBody.Contains("String loc_block = SealBlockReason(loc_player)", StringComparison.Ordinal)
            && contractFlowBody.Contains("Debug.MessageBox(loc_block)", StringComparison.Ordinal)
            && contractFlowBody.Contains("loc_cancel = True", StringComparison.Ordinal)
            && !System.Text.RegularExpressions.Regex.IsMatch(contractFlowBody, @"if \(!loc_sealed\)\s*\n\s*loc_step = 2")
            && FunctionBody(source, "Bool Function StartContract(Int aiEarly, Int aiStrict, Int aiConfine)").Contains("String loc_block = SealBlockReason(loc_player)", StringComparison.Ordinal)
            && source.Contains("The Autonomous Master cannot fit its belt while another belt, plug or piercing is worn.", StringComparison.Ordinal));
        context.Check("Pet allows body suits and catsuits and refuses only danger, unsafe locations, existing pet suits, heavy bondage or an occupied pet-suit slot",
            source.Contains("String Function PetBlockReason(Actor akPlayer)", StringComparison.Ordinal)
            && source.Contains("zad_DeviousHeavyBondage", StringComparison.Ordinal)
            && source.Contains("PetSuitRendered.GetSlotMask()", StringComparison.Ordinal)
            && !source.Contains("zad_DeviousSuit", StringComparison.Ordinal)
            && FunctionBody(source, "Bool Function CanStartPet(Actor akPlayer)").Contains("PetBlockReason(akPlayer) == \"\"", StringComparison.Ordinal));
        context.Check("the bra text is a popup (AutonomousBraFittedMsgId), not a notification",
            source.Contains("AutonomousBraFittedMsgId()", StringComparison.Ordinal)
            && !source.Contains("Notification(\"The bra squeezes", StringComparison.Ordinal));
        context.Check("Composure fails on SprintStart (registered with the directive and again on load) and on a sprint seen by the tick",
            source.Contains("RegisterForAnimationEvent(akPlayer, \"SprintStart\")", StringComparison.Ordinal)
            && source.Contains("Event OnAnimationEvent(ObjectReference akSource, String asEventName)", StringComparison.Ordinal)
            && source.Contains("UnregisterForAnimationEvent(akPlayer, \"SprintStart\")", StringComparison.Ordinal)
            && source.Contains("loc_directive == DirectiveComposure && akPlayer.IsSprinting()", StringComparison.Ordinal)
            && source.Contains("WatchSprint(loc_player)", StringComparison.Ordinal));
        var equipScriptPath = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_AutonomousEquipScript.psc");
        var equipSource = File.Exists(equipScriptPath) ? File.ReadAllText(equipScriptPath) : "";
        context.Check("the Autonomous equip script offers the confirmed removal only outside a contract and otherwise uses UD's menu",
            equipSource.Contains("Function DeviceMenu(Int msgChoice = 0)", StringComparison.Ordinal)
            && equipSource.Contains("!(loc_ab && loc_ab.IsActive())", StringComparison.Ordinal)
            && equipSource.Contains("deviceRendered.HasKeyword(GooBelt_Utils.AutonomousGearKeyword())", StringComparison.Ordinal)
            && equipSource.Contains("McmRemoveAutonomousGearMsgId()", StringComparison.Ordinal)
            && equipSource.Contains("GooBelt_Utils.EnqueueRemoval(deviceInventory, deviceRendered)", StringComparison.Ordinal)
            && equipSource.Contains("parent.DeviceMenu(msgChoice)", StringComparison.Ordinal));
        context.Check("a scripted removal stops when a newer copy of the device was locked, and one MCM click queues one removal",
            utilsSource.Contains("UD_CustomDevice_RenderScript Function LiveUdDevice(", StringComparison.Ordinal)
            && utilsSource.Contains("loc_replaced = loc_original && loc_live && loc_live != loc_original", StringComparison.Ordinal)
            && utilsSource.Contains("FormListAdd(loc_player, RemovalInventoryKey(), akInventory, False)", StringComparison.Ordinal)
            && utilsSource.Contains("FormListAdd(loc_player, RemovalRenderedKey(), akRendered, False)", StringComparison.Ordinal));
        context.Check("the Master refuses to start a contract or fit a piece while an Autonomous removal is queued or running",
            source.Contains("Bool Function GearRemovalPending(Actor akPlayer)", StringComparison.Ordinal)
            && source.Contains("The Master's gear is still being removed.", StringComparison.Ordinal)
            && source.Contains("GooBelt_Utils.IsDeviceRemovalInProgress(akPlayer, loc_inventory[loc_index])", StringComparison.Ordinal)
            && source.Split("GearRemovalPending(").Length - 1 >= 4);
        var mcmSource = File.ReadAllText(Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_MCMConfigScript.psc"));
        var mcmGear = mcmSource.IndexOf("Function RemoveAutonomousGear(", StringComparison.Ordinal);
        context.Check("the MCM queues an Autonomous gear removal without refusing during a contract, including the Pet suit force-removal path",
            mcmGear >= 0
            && !mcmSource[mcmGear..mcmSource.IndexOf("EndFunction", mcmGear, StringComparison.Ordinal)].Contains("IsActive()", StringComparison.Ordinal)
            && !mcmSource.Contains("The contract must end before the Master's gear", StringComparison.Ordinal)
            && mcmSource.Contains("_oidAutonomousRemovePetSuit", StringComparison.Ordinal)
            && mcmSource.Contains("AutonomousPetSuitInventory()", StringComparison.Ordinal)
            && FunctionBody(source, "Function RemoveAutonomousGear(Armor akInventory, Armor akRendered, String asLabel)").Contains("akInventory == PetSuitInventory", StringComparison.Ordinal)
            && FunctionBody(source, "Function RemoveAutonomousGear(Armor akInventory, Armor akRendered, String asLabel)").Contains("loc_removed = RemovePetSuit()", StringComparison.Ordinal));
        context.Check("the controller is a Conditional Quest script so the Set strength MESG can read ActiveState",
            source.Contains("Scriptname GooBelt_AutonomousMasterScript extends Quest Conditional", StringComparison.Ordinal)
            && source.Contains("Bool Property ActiveState Auto Conditional", StringComparison.Ordinal));
        context.Check("the controller has the four strictness levels, four confinement levels and six directives",
            source.Contains("StrictnessMerciless", StringComparison.Ordinal)
            && source.Contains("ConfinementCell", StringComparison.Ordinal)
            && source.Contains("DirectivePet", StringComparison.Ordinal)
            && source.Contains("DirectiveAttention", StringComparison.Ordinal));
        context.Check("the controller gates danger, checks the safe Pet locations and keeps the sentence clock outside them",
            source.Contains("Function InDanger", StringComparison.Ordinal)
            && source.Contains("LocTypeDungeon", StringComparison.Ordinal)
            && source.Contains("LocTypeCity", StringComparison.Ordinal)
            && source.Contains("LocTypePlayerHouse", StringComparison.Ordinal));
        context.Check("the controller prevents orgasms, pays kept/full-set Favor and grants release credits",
            source.Contains("ReassertPrevention", StringComparison.Ordinal)
            && source.Contains("AwardKeptGear", StringComparison.Ordinal)
            && source.Contains("CheckSteelSetFavor", StringComparison.Ordinal)
            && source.Contains("ReleaseCredits", StringComparison.Ordinal));
        context.Check("no Demerits key remains: a failure takes Favor (RemoveFavor, which may go negative) instead of extending the sentence",
            !source.Contains("\"Demerits\"", StringComparison.Ordinal)
            && !source.Contains("DemeritDays", StringComparison.Ordinal)
            && FunctionBody(source, "Function RemoveFavor(").Contains("Favor\"), 0.0) - afAmount", StringComparison.Ordinal)
            && FunctionBody(source, "Function FailDirective(").Contains("RemoveFavor(akPlayer, FavorPerDay * FailureFavorDays(loc_strict))", StringComparison.Ordinal)
            && !FunctionBody(source, "Function FailDirective(").Contains("AddSentenceDays", StringComparison.Ordinal)
            && !FunctionBody(source, "Function AbortPet(").Contains("AddSentenceDays", StringComparison.Ordinal));
        var damageBody = FunctionBody(source, "Function DamagePunishmentHealth(");
        context.Check("a punishment shock damages 15% of max Health, clamped so Health never falls below 10% of max, and not when dead or bleeding out",
            source.Contains("Float Property PunishmentHealthDamage = 0.15 AutoReadOnly", StringComparison.Ordinal)
            && source.Contains("Float Property PunishmentHealthFloor = 0.10 AutoReadOnly", StringComparison.Ordinal)
            && damageBody.Contains("akPlayer.IsDead() || akPlayer.IsBleedingOut()", StringComparison.Ordinal)
            && damageBody.Contains("loc_current - PunishmentHealthFloor * loc_max", StringComparison.Ordinal)
            && damageBody.Contains("loc_current / loc_percent", StringComparison.Ordinal)
            && damageBody.Contains("if loc_room < loc_amount", StringComparison.Ordinal)
            && damageBody.Contains("if loc_amount > 0.0", StringComparison.Ordinal)
            && damageBody.Contains("DamageActorValue(\"Health\", loc_amount)", StringComparison.Ordinal)
            && FunctionBody(source, "Function ApplyDiscipline(").Contains("DamagePunishmentHealth(loc_player)", StringComparison.Ordinal)
            && source.Split("DamageActorValue(").Length - 1 == 1);
        var rewardBody = FunctionBody(source, "Function TryReward()");
        context.Check("the controller implements Pet, its linger and a player-level/days gold reward with no forced orgasm; the only health damage is the clamped punishment shock",
            source.Contains("Function StartPet", StringComparison.Ordinal)
            && source.Contains("AutonomousPetLingerMinutes", StringComparison.Ordinal)
            && source.Contains("Float Property RewardBaseGold = 75.0 AutoReadOnly", StringComparison.Ordinal)
            && source.Contains("Float Property RewardGoldPerLevel = 15.0 AutoReadOnly", StringComparison.Ordinal)
            && source.Contains("Float Property RewardGoldPerDay = 100.0 AutoReadOnly", StringComparison.Ordinal)
            && rewardBody.Contains("loc_player.GetLevel()", StringComparison.Ordinal)
            && rewardBody.Contains("AddItem(loc_gold", StringComparison.Ordinal)
            && rewardBody.Contains("GetFormFromFile(0x0000000F", StringComparison.Ordinal)
            && !source.Contains("ForceOrgasm", StringComparison.Ordinal)
            && !source.Contains("damageAV(\"Health\"", StringComparison.OrdinalIgnoreCase));
        var completeDebugBody = FunctionBody(source, "Function CompleteDebug()");
        context.Check("the debug Complete credits the unserved remainder to ServedDays before completing",
            completeDebugBody.Contains("K(\"RemainingDays\")", StringComparison.Ordinal)
            && completeDebugBody.Contains("K(\"ServedDays\")", StringComparison.Ordinal)
            && completeDebugBody.Contains("loc_remaining", StringComparison.Ordinal));
        context.Check("the controller's state keys are under GooBelt.Autonomous",
            source.Contains("GooBelt_Utils.AutonomousKey", StringComparison.Ordinal));
        var beltSource = File.ReadAllText(belt);
        context.Check("the belt script is only a belt: it keeps the shock and none of the old built-in plug emulation",
            beltSource.Contains("Function PlugShock", StringComparison.Ordinal)
            && beltSource.Contains("String Function ShockKey", StringComparison.Ordinal)
            && !beltSource.Contains("dd-plug-", StringComparison.Ordinal)
            && !beltSource.Contains("SetPlugVibration", StringComparison.Ordinal)
            && !beltSource.Contains("SetPlugInflation", StringComparison.Ordinal));
        VerifyDriverSource(context, repoRoot);
        context.Check("the pet suit script preserves the source slow effect by not adding a speed effect",
            !File.ReadAllText(pet).Contains("SpeedMult", StringComparison.Ordinal));
        context.Check("the controller uses the Autonomous Steel gear path and no No-belt state",
            source.Contains("FitMandatoryGear", StringComparison.Ordinal)
            && source.Contains("ManageAutonomousGear", StringComparison.Ordinal)
            && source.Contains("AwardKeptGear", StringComparison.Ordinal)
            && !source.Contains("BeltChoiceMsg", StringComparison.Ordinal)
            && !source.Contains("BeltOption", StringComparison.Ordinal));
        context.Check("the contract cooldown, Pet safety abort, gear retry and denial re-roll are present",
            source.Contains("ShockCooldownRemaining", StringComparison.Ordinal)
            && !source.Contains("ShockNext", StringComparison.Ordinal)
            && source.Contains("DirectivePet && InDanger", StringComparison.Ordinal)
            && source.Contains("MandatoryGearRetryRemaining", StringComparison.Ordinal)
            && source.Contains("TeasePulse(akPlayer)", StringComparison.Ordinal)
            && source.Contains("loc_hadBelt", StringComparison.Ordinal));
        int loc_delta = source.IndexOf("Float loc_realDelta", StringComparison.Ordinal);
        int loc_manage = source.IndexOf("ManageOrgasmControl(loc_player, loc_realDelta)", StringComparison.Ordinal);
        context.Check("the orgasm-control cooldown runs after the real delta is computed and guarded",
            loc_delta >= 0 && loc_manage > loc_delta
            && source.Contains("loc_realDelta > 10.0", StringComparison.Ordinal));
        context.Check("every fit waits on UD's device-locked event: the controller registers it on init and on every load and feeds one fit list",
            source.Contains("RegisterForModEvent(LockedEventName, \"OnUDDeviceLocked\")", StringComparison.Ordinal)
            && source.Contains("StorageUtil.FormListAdd(self, FitKey, akRendered, False)", StringComparison.Ordinal)
            && !source.Contains("\"GooBelt.Autonomous.PetFit\"", StringComparison.Ordinal)
            && !source.Contains("\"GooBelt.Autonomous.BeltFit\"", StringComparison.Ordinal)
            && !source.Contains("\"GooBelt.Autonomous.GearFit\"", StringComparison.Ordinal));
        context.Check("Favor is contract-only and spent manually: no automatic conversion, a gear cap, a paid release that keeps the credit count",
            !source.Contains("ConvertFavor", StringComparison.Ordinal)
            && source.Contains("Float Function GearFavorCap()", StringComparison.Ordinal)
            && source.Contains("K(\"SentenceDays\")", StringComparison.Ordinal)
            && source.Contains("Float Property OrgasmFavorCost = 25.0 AutoReadOnly", StringComparison.Ordinal)
            && source.Contains("K(\"ReleasePaid\"), 0) == 0", StringComparison.Ordinal)
            && source.Contains("Function SpendFavor()", StringComparison.Ordinal));
        context.Check("a Favor-bought day is credited to ServedDays as well as removed from RemainingDays",
            FunctionBody(source, "Function RemoveDayForFavor(").Contains("K(\"RemainingDays\")", StringComparison.Ordinal)
            && FunctionBody(source, "Function RemoveDayForFavor(").Contains("K(\"ServedDays\")", StringComparison.Ordinal)
            && FunctionBody(source, "Function RemoveDayForFavor(").Contains("loc_removed", StringComparison.Ordinal));
        context.Check("the Pet suit fit re-checks completion, including a completing menu thread",
            source.Contains("if loc_fit && (!IsActive() || _completing)", StringComparison.Ordinal));
        var tickBody = FunctionBody(source, "Function TickInternal(");
        var debugBody = FunctionBody(source, "Function ProcessDebugAction(");
        context.Check("debug task triggers are queued by the MCM and run on the ticker, never in the MCM thread",
            source.Contains("K(\"DebugAction\")", StringComparison.Ordinal)
            && source.Contains("Function QueueDebugTask(Int aiMenuIndex)", StringComparison.Ordinal)
            && source.Contains("Function QueueDebugCancel()", StringComparison.Ordinal)
            && source.Contains("Function ProcessDebugAction(Actor akPlayer)", StringComparison.Ordinal)
            && tickBody.Contains("ProcessDebugAction(loc_player)", StringComparison.Ordinal)
            && source.Contains("Function DebugCancelCurrentTask(Actor akPlayer)", StringComparison.Ordinal)
            && source.Contains("Bool Function StartDirectiveKind(Actor akPlayer, Int aiDirective)", StringComparison.Ordinal)
            && FunctionBody(source, "Function StartDirective(Actor akPlayer)").Contains("StartDirectiveKind(akPlayer, loc_pick)", StringComparison.Ordinal));
        context.Check("a queued debug action can start any directive, a random one, denial or a credit-free release, and clears on load",
            debugBody.Contains("DebugActionCancel", StringComparison.Ordinal)
            && debugBody.Contains("DebugActionDenial", StringComparison.Ordinal)
            && debugBody.Contains("DebugActionRelease", StringComparison.Ordinal)
            && debugBody.Contains("StartDirectiveKind(akPlayer, loc_action - 1)", StringComparison.Ordinal)
            && debugBody.Contains("StartDenial(akPlayer)", StringComparison.Ordinal)
            && debugBody.Contains("if loc_action == DebugActionEnd", StringComparison.Ordinal)
            && debugBody.Contains("if loc_action == DebugActionComplete", StringComparison.Ordinal)
            && source.Contains("Function QueueDebugEnd()", StringComparison.Ordinal)
            && source.Contains("Function QueueDebugComplete()", StringComparison.Ordinal)
            && source.Contains("Int Function PendingDebugAction() Global", StringComparison.Ordinal)
            && source.Contains("Bool Function HasActiveEvent()", StringComparison.Ordinal)
            && source.Contains("StorageUtil.SetIntValue(akPlayer, K(\"ReleasePaid\"), 1)", StringComparison.Ordinal)
            && FunctionBody(source, "Function OnLoadReset(").Contains("K(\"DebugAction\"), 0", StringComparison.Ordinal));
        context.Check("debug starts respect the danger gate for directives and denial but allow a release",
            debugBody.Contains("if InDanger(akPlayer)", StringComparison.Ordinal)
            && debugBody.Contains("The Master cannot set a task here.", StringComparison.Ordinal)
            && debugBody.Contains("The Master cannot deny you here.", StringComparison.Ordinal)
            && debugBody.IndexOf("DebugActionRelease", StringComparison.Ordinal) is var releaseAt
            && releaseAt >= 0
            && debugBody.IndexOf("if InDanger(akPlayer)", StringComparison.Ordinal) < releaseAt);
        context.Check("a debug Confine trigger needs an interior cell and is refused before the current event is cancelled",
            debugBody.Contains("loc_action - 1 == DirectiveConfine", StringComparison.Ordinal)
            && debugBody.Contains("The Master cannot confine you here.", StringComparison.Ordinal)
            && debugBody.IndexOf("loc_action - 1 == DirectiveConfine", StringComparison.Ordinal) is var confineAt
            && confineAt >= 0
            && confineAt < debugBody.LastIndexOf("DebugCancelCurrentTask(akPlayer)", StringComparison.Ordinal));
        context.Check("a debug Pet trigger reports its pre-start conflict and does not cancel the current event",
            debugBody.Contains("loc_action - 1 == DirectivePet", StringComparison.Ordinal)
            && debugBody.Contains("PetBlockReason(akPlayer)", StringComparison.Ordinal)
            && debugBody.Contains("The Master cannot start a pet task:", StringComparison.Ordinal)
            && debugBody.IndexOf("loc_action - 1 == DirectivePet", StringComparison.Ordinal) is var petAt
            && petAt >= 0
            && petAt < debugBody.LastIndexOf("DebugCancelCurrentTask(akPlayer)", StringComparison.Ordinal));
    }

    // The plug and piercing scripts are the only thing between UD's vibrator and the contract: UD must never start them itself, and the
    // Master must never use a call that blocks or leaves a forever vibrator.
    private static void VerifyDriverSource(VerificationContext context, string repoRoot)
    {
        var plug = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_AutonomousPlugRenderScript.psc");
        var piercing = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_AutonomousPiercingRenderScript.psc");
        var utils = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_Utils.psc");
        context.Check("the Autonomous plug and piercing script sources exist", File.Exists(plug) && File.Exists(piercing) && File.Exists(utils));
        if (!File.Exists(plug) || !File.Exists(piercing) || !File.Exists(utils))
        {
            return;
        }

        var plugSource = File.ReadAllText(plug);
        var piercingSource = File.ReadAllText(piercing);
        foreach (var (name, source) in new[] { ("plug", plugSource), ("piercing", piercingSource) })
        {
            context.Check($"the Autonomous {name} script never lets UD start it: canVibrate and canBeActivated return False, the icon is shown in InitPostPost",
                ReturnsFalse(source, "Bool Function canVibrate()")
                && ReturnsFalse(source, "Bool Function canBeActivated()")
                && source.Contains("Function InitPostPost()", StringComparison.Ordinal)
                && source.Contains("StatusEffect_SetVisible(VibrationEffectSlot)", StringComparison.Ordinal));
            context.Check($"the Autonomous {name} script never uses a forever duration or a blocking stop",
                !source.Contains("ForceDuration(-1)", StringComparison.Ordinal)
                && !source.Contains("stopVibratingAndWait", StringComparison.Ordinal)
                && !File.ReadAllText(utils).Contains("stopVibratingAndWait(", StringComparison.Ordinal));
        }

        context.Check("the Autonomous plug script steps its inflation level and resets it on removal",
            plugSource.Contains("Function SetInflationLevel", StringComparison.Ordinal)
            && plugSource.Contains("Function OnRemoveDevicePre", StringComparison.Ordinal));
        context.Check("the Autonomous plug's SetInflationLevel has the raise-only parameter",
            plugSource.Contains("Function SetInflationLevel(Int aiTarget, Bool abRaiseOnly = False)", StringComparison.Ordinal));
        context.Check("both Autonomous device scripts hide the struggle button",
            plugSource.Contains("currentDeviceMenu_allowstruggling = False", StringComparison.Ordinal)
            && piercingSource.Contains("currentDeviceMenu_allowstruggling = False", StringComparison.Ordinal));
    }

    private static bool ReturnsFalse(string source, string signature)
    {
        var start = source.IndexOf(signature, StringComparison.Ordinal);
        if (start < 0)
        {
            return false;
        }

        var end = source.IndexOf("EndFunction", start, StringComparison.Ordinal);
        return end > start && source[start..end].Contains("return False", StringComparison.Ordinal);
    }
}
