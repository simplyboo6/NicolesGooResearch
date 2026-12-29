using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The slotless Dwemer Implant (docs/spec/devices/implant.md). Expectations are written out independently of the builder.
internal static class ImplantVerifier
{
    private static readonly FormKey Inventory = new(GameForms.GooBelt, 0xAF2);
    private static readonly FormKey Rendered = new(GameForms.GooBelt, 0xAF3);
    private static readonly FormKey Armature = new(GameForms.GooBelt, 0xAF4);
    private static readonly FormKey Keyword = new(GameForms.GooBelt, 0xAF1);
    private static readonly FormKey SpecialMenu = new(GameForms.GooBelt, 0xAF5);
    private static readonly FormKey StrengthMenu = new(GameForms.GooBelt, 0xAF6);

    public static void Verify(VerificationContext context, string repoRoot)
    {
        var mod = context.Mod;
        context.Check("the implant's device keyword is GooBelt_DeviousImplant at 000AF1",
            mod.Keywords.SingleOrDefault(keyword => keyword.FormKey == Keyword)?.EditorID == "GooBelt_DeviousImplant");

        var inventory = mod.Armors.SingleOrDefault(armor => armor.FormKey == Inventory);
        var rendered = mod.Armors.SingleOrDefault(armor => armor.FormKey == Rendered);
        context.Check("the implant inventory and rendered records exist at 000AF2 and 000AF3",
            inventory?.EditorID == "GooBelt_Implant_Inventory" && rendered?.EditorID == "GooBelt_Implant_Rendered");
        if (inventory is null || rendered is null)
        {
            return;
        }

        context.Check("the inventory record is named and described and the rendered record is nameless",
            inventory.Name?.String == "Dwemer Implant"
            && !string.IsNullOrWhiteSpace(inventory.Description?.String)
            && string.IsNullOrEmpty(rendered.Name?.String) && rendered.Description is null);
        context.Check("the implant inventory and rendered records have no body slot",
            inventory.BodyTemplate?.FirstPersonFlags == 0 && rendered.BodyTemplate?.FirstPersonFlags == 0);
        context.Check("the implant never adds to carry weight (both records weigh nothing)",
            inventory.Weight == 0f && rendered.Weight == 0f);
        context.Check("neither implant armor carries a constant enchantment; the wellness comes from abilities",
            inventory.ObjectEffect.FormKeyNullable is null && rendered.ObjectEffect.FormKeyNullable is null);
        foreach (var (spellKey, effectKey, actorValue) in new[]
                 {
                     (FormIds.DwemerImplantWellnessHealthAbility, FormIds.DwemerImplantFortifyHealth, ActorValue.Health),
                     (FormIds.DwemerImplantWellnessMagickaAbility, FormIds.DwemerImplantFortifyMagicka, ActorValue.Magicka),
                     (FormIds.DwemerImplantWellnessStaminaAbility, FormIds.DwemerImplantFortifyStamina, ActorValue.Stamina),
                 })
        {
            var spell = mod.Spells.SingleOrDefault(candidate => candidate.FormKey == spellKey);
            context.Check($"the {actorValue} wellness ability is a constant-self Ability named Dwemer Implant with one +50 effect",
                spell is not null
                && spell.Name?.String == "Dwemer Implant"
                && spell.Type == SpellType.Ability
                && spell.CastType == CastType.ConstantEffect
                && spell.TargetType == TargetType.Self
                && spell.Effects.Count == 1
                && spell.Effects[0].Data is { Magnitude: 50f, Area: 0, Duration: 0 }
                && spell.Effects[0].BaseEffect.FormKeyNullable == effectKey);
        }
        foreach (var (key, actorValue) in new[]
                 {
                     (FormIds.DwemerImplantFortifyHealth, ActorValue.Health),
                     (FormIds.DwemerImplantFortifyMagicka, ActorValue.Magicka),
                     (FormIds.DwemerImplantFortifyStamina, ActorValue.Stamina),
                 })
        {
            var fortify = mod.MagicEffects.SingleOrDefault(effect => effect.FormKey == key);
            context.Check($"the {actorValue} Fortify effect is a visible constant-self PeakValueModifier",
                fortify is not null
                && fortify.Name?.String is not null
                && !fortify.Flags.HasFlag(MagicEffect.Flag.HideInUI)
                && fortify.CastType == CastType.ConstantEffect
                && fortify.TargetType == TargetType.Self
                && fortify.Archetype is MagicEffectPeakValueModArchetype
                {
                    Type: MagicEffectArchetype.TypeEnum.PeakValueModifier,
                    ActorValue: var found,
                }
                && found == actorValue);
            context.Check($"the {actorValue} Fortify effect carries no magic skill or resist",
                fortify is not null
                && fortify.MagicSkill == ActorValue.None
                && fortify.ResistValue == ActorValue.None);
        }
        context.Check("the implant world models are the unscaled Centurion Dynamo Core on both records",
            new[] { inventory, rendered }.All(armor =>
                armor.WorldModel?.Male?.Model?.File.GivenPath == Items.ImplantModelPath
                && armor.WorldModel?.Female?.Model?.File.GivenPath == Items.ImplantModelPath));
        context.Check("the implant inventory is playable (it goes into the player's inventory)",
            !inventory.MajorFlags.HasFlag(Armor.MajorFlag.NonPlayable));

        var armature = mod.ArmorAddons.SingleOrDefault(addon => addon.FormKey == Armature);
        context.Check("the implant ARMA 000AF4 has no biped flags, no model and is the rendered record's only armature",
            armature?.BodyTemplate?.FirstPersonFlags == 0 && armature.WorldModel?.Male is null && armature.WorldModel?.Female is null
            && rendered.Armature.Select(link => link.FormKey).SequenceEqual([Armature]));

        FormKey[] inventoryKeywords =
        [
            GameForms.MagicDisallowEnchanting, GameForms.VendorNoSale, GameForms.SexLabNoStrip,
            GameForms.ZadInventoryDevice, GameForms.UdInventoryDevice, GameForms.ZadQuestItem,
            FormIds.DeviceKeyword, FormIds.RemovalToken,
        ];
        context.Check("the implant inventory keywords are exactly the permanent inventory device set",
            inventory.Keywords?.Select(link => link.FormKey).SequenceEqual(inventoryKeywords) == true);

        FormKey[] renderedKeywords =
        [
            GameForms.MagicDisallowEnchanting, GameForms.VendorNoSale, GameForms.SexLabNoStrip,
            GameForms.ZadQuestItem, GameForms.UdUnforgivingDevice, FormIds.DeviceKeyword,
        ];
        context.Check("the implant rendered keywords are exactly the quest-item UD device set",
            rendered.Keywords?.Select(link => link.FormKey).SequenceEqual(renderedKeywords) == true);
        context.Check("the implant carries no zad_Devious type keyword",
            rendered.Keywords?.Any(link => link.FormKey == GameForms.ZadDeviousBelt) != true);
        context.Check("the implant records carry the engine Quest Item flag so the vanilla jail cannot strip them",
            (inventory.MajorRecordFlagsRaw & Items.QuestItemFlag) != 0
            && (rendered.MajorRecordFlagsRaw & Items.QuestItemFlag) != 0);

        var inventoryScript = context.Script(inventory, "GooBelt_EquipScript");
        context.Check("the implant inventory carries the jail-aware GooBelt_EquipScript with the pair and custom device keyword linked",
            inventoryScript is not null
            && context.ObjectProperty(inventoryScript, "deviceInventory") == Inventory
            && context.ObjectProperty(inventoryScript, "deviceRendered") == Rendered
            && context.ObjectProperty(inventoryScript, "zad_DeviousDevice") == Keyword
            && context.ObjectProperty(inventoryScript, "libs") == GameForms.DdLibsQuest
            && context.StringProperty(inventoryScript, "deviceName") == "Dwemer Implant");
        context.Check("the implant inventory sets no key or sealed-device wiring",
            inventoryScript is not null && !inventoryScript.Properties.Any(property =>
                property.Name is "deviceKey" or "GooProtectionQuest" or "WardedMonitor" or "WardedLockoutKeywords"
                    or "ObeysWardedLockout" or "KeyUnlockable" or "RemovalToken" or "UD_LockList" or "UD_LockNameList"));

        var renderScript = context.Script(rendered, "GooBelt_ImplantRenderScript");
        context.Check("the implant rendered record carries GooBelt_ImplantRenderScript",
            rendered.VirtualMachineAdapter?.Scripts.Count == 1 && renderScript is not null);
        if (renderScript is not null)
        {
            context.Check("the implant render script links the inventory, custom UD keyword and both menus",
                context.ObjectProperty(renderScript, "deviceInventory") == Inventory
                && context.ObjectProperty(renderScript, "UD_DeviceKeyword") == Keyword
                && context.ObjectProperty(renderScript, "UD_SpecialMenuInteraction") == SpecialMenu
                && context.ObjectProperty(renderScript, "UD_SpecialMenuInteractionWH") == SpecialMenu
                && context.ObjectProperty(renderScript, "StrengthMenu") == StrengthMenu);
            context.Check("the implant is permanent: no locks, no key route, a removal token and KeyUnlockable false",
                !renderScript.Properties.Any(property => property.Name is
                    "UD_LockList" or "UD_LockNameList" or "zad_deviceKey" or "ObeysWardedLockout"
                    or "HasWardedMenu" or "WardedLockoutMsg" or "ObeysEvolutionLock" or "ObeysPureGooLock"
                    or "ObeysPureGooSuitLock" or "NicoleOnly" or "TiesArms")
                && context.ObjectProperty(renderScript, "RemovalToken") == FormIds.RemovalToken
                && context.BoolProperty(renderScript, "KeyUnlockable") == false);
        }

        VerifySpecialMenu(context);
        VerifyStrengthMenu(context);
        VerifySource(context, repoRoot);
    }

    private static void VerifySpecialMenu(VerificationContext context)
    {
        var menu = context.Mod.Messages.SingleOrDefault(message => message.FormKey == SpecialMenu);
        context.Check("the implant Special MESG exists at 000AF5 as a message box",
            menu?.EditorID == "GooBelt_ImplantSpecialMsg" && menu.Flags.HasFlag(Message.Flag.MessageBox)
            && !string.IsNullOrWhiteSpace(menu.Description.String));
        if (menu is null)
        {
            return;
        }

        (string Text, int? Switch)[] buttons =
        [
            ("Off", 1),
            ("Manual", 2),
            ("Auto relief", 3),
            ("Auto shock", 4),
            ("Denial", 5),
            ("Set strength", -1),
            ("Autonomous Master", 6),
            ("(Back)", null),
        ];
        context.Check("the implant Special MESG has eight buttons in the script's index order (the AM entry at 6, Back at 7)",
            menu.MenuButtons.Count == buttons.Length);
        for (var index = 0; index < buttons.Length; index++)
        {
            var button = menu.MenuButtons.ElementAtOrDefault(index);
            if (button is null)
            {
                context.Check($"implant Special MESG button {index} is missing", false);
                continue;
            }
            var (text, switchNumber) = buttons[index];
            if (switchNumber == -1)
            {
                context.Check($"implant Special MESG button {index} is {text}, hidden while the Autonomous Master owns the strength or a chastity belt is worn",
                    button.Text?.String == text && button.Conditions.Count == 2
                    && button.Conditions[0] is ConditionFloat condition
                    && condition.CompareOperator == CompareOperator.EqualTo && condition.ComparisonValue == 0f
                    && condition.Flags == 0
                    && condition.Data is GetVMQuestVariableConditionData data
                    && data.RunOnType == Condition.RunOnType.Subject
                    && data.Quest.Link.FormKey == FormIds.AutonomousMasterQuest
                    && data.VariableName == "::ActiveState_var"
                    && !condition.Flags.HasFlag(Condition.Flag.OR)
                    && button.Conditions[1] is ConditionFloat beltCondition
                    && beltCondition.CompareOperator == CompareOperator.EqualTo && beltCondition.ComparisonValue == 0f
                    && beltCondition.Flags == 0
                    && beltCondition.Data is WornHasKeywordConditionData beltData
                    && beltData.RunOnType == Condition.RunOnType.Reference
                    && beltData.Reference.FormKey == GameForms.PlayerRef
                    && beltData.Keyword.Link.FormKey == GameForms.ZadDeviousBelt);
            }
            else if (switchNumber is { } number)
            {
                context.Check($"implant Special MESG button {index} is {text} on UD's switch{number}",
                    button.Text?.String == text && button.Conditions.Count == 1
                    && button.Conditions[0] is ConditionFloat condition
                    && condition.CompareOperator == CompareOperator.EqualTo && condition.ComparisonValue == 1f
                    && condition.Flags == 0
                    && condition.Data is GetVMQuestVariableConditionData data
                    && data.RunOnType == Condition.RunOnType.Subject
                    && data.Quest.Link.FormKey == GameForms.UdCustomDeviceQuest
                    && data.VariableName == $"::currentDeviceMenu_switch{number}_var");
            }
            else
            {
                context.Check($"implant Special MESG button {index} is {text} with no condition",
                    button.Text?.String == text && button.Conditions.Count == 0);
            }
        }
    }

    private static void VerifyStrengthMenu(VerificationContext context)
    {
        var menu = context.Mod.Messages.SingleOrDefault(message => message.FormKey == StrengthMenu);
        context.Check("the implant strength MESG exists at 000AF6 as a message box",
            menu?.EditorID == "GooBelt_ImplantStrengthMsg" && menu.Flags.HasFlag(Message.Flag.MessageBox)
            && !string.IsNullOrWhiteSpace(menu.Description.String));
        if (menu is null)
        {
            return;
        }

        context.Check("the implant strength MESG has the text-only strength levels and (Back), all unconditioned",
            menu.MenuButtons.Select(button => button.Text?.String).SequenceEqual(["Very weak", "Weak", "Vibrating", "Strong", "Very strong", "(Back)"])
            && menu.MenuButtons.All(button => button.Conditions.Count == 0));
    }

    private static void VerifySource(VerificationContext context, string repoRoot)
    {
        var path = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_ImplantRenderScript.psc");
        if (!File.Exists(path))
        {
            context.Check("GooBelt_ImplantRenderScript.psc exists", false);
            return;
        }
        var source = File.ReadAllText(path);
        context.Check("GooBelt_ImplantRenderScript extends GooBelt_DeviceRenderScript so it borrows the authorized-removal guard",
            source.Contains("extends GooBelt_DeviceRenderScript", StringComparison.Ordinal));
        context.Check("the implant seals its controls while a belt is worn and leaves only the allowed AM entry",
            source.Contains("WornHasKeyword(libs.zad_DeviousBelt)", StringComparison.Ordinal)
            && source.Contains("currentDeviceMenu_allowSpecialMenu = loc_abEntry", StringComparison.Ordinal)
            && source.Contains("currentDeviceMenu_allowkey = False", StringComparison.Ordinal)
            && source.Contains("ShowsAutonomousEntry", StringComparison.Ordinal)
            && source.Contains("UDMTF.Text(\"Sealed by belt\"", StringComparison.Ordinal)
            && !source.Contains("(sealed by belt)", StringComparison.Ordinal)
            && source.Contains("return AutonomousMaster() && akWearer", StringComparison.Ordinal)
            && !source.Contains("return loc_ab.IsActive()", StringComparison.Ordinal));
        context.Check("Auto relief runs at maximum with orgasm rate only and stops on an orgasm",
            source.Contains("Function StartRelief", StringComparison.Ordinal)
            && source.Contains("StartVibSoundForStrength(85)", StringComparison.Ordinal)
            && source.Contains("OrgasmSystem.GetOrgasmingCount", StringComparison.Ordinal)
            && source.Contains("ReliefResume", StringComparison.Ordinal)
            && source.Contains("ReliefCooldownSeconds", StringComparison.Ordinal)
            && !source.Contains("OrgasmSystem.ForceOrgasm", StringComparison.Ordinal));
        context.Check("Denial always prevents orgasms while active",
            source.Contains("SetPreventOrgasm", StringComparison.Ordinal)
            && source.Contains("OrgasmSystem.SetOrgasmFlags", StringComparison.Ordinal)
            && source.Contains("ClearPreventOrgasm", StringComparison.Ordinal)
            && source.Contains("DenialEdgeProgress", StringComparison.Ordinal)
            && source.Contains("DenialResumeProgress", StringComparison.Ordinal)
            && source.Contains("DenialCooldownSeconds", StringComparison.Ordinal));
        context.Check("the implant uses UD's piercing strength scale and rate formulas",
            source.Contains("Int Function MappedVibStrength", StringComparison.Ordinal)
            && source.Contains("return 40", StringComparison.Ordinal)
            && source.Contains("UDCDmain.UD_ArousalMultiplier", StringComparison.Ordinal)
            && source.Contains("UDCDmain.UD_VibrationMultiplier", StringComparison.Ordinal));
        context.Check("Auto shock uses the 30% orgasm progress trigger and the 3 s visible cadence, and Denial keeps the 90/50 edge cycle",
            source.Contains("ShockOrgasmProgress", StringComparison.Ordinal)
            && source.Contains("ShockVisibleSeconds", StringComparison.Ordinal)
            && source.Contains("DenialEdgeProgress", StringComparison.Ordinal));
        context.Check("Auto shock and the status header read the live framework arousal, not UD's cached OrgasmSystem value",
            source.Contains("Function WornArousal(Actor akActor)", StringComparison.Ordinal)
            && source.Contains("OrgasmSystem.UseArousalFallback()", StringComparison.Ordinal)
            && source.Contains("libs.aroused.GetActorArousal(akActor)", StringComparison.Ordinal)
            && source.Contains("Float loc_arousal = WornArousal(loc_wearer)", StringComparison.Ordinal)
            && source.Contains("Round(WornArousal(loc_wearer))", StringComparison.Ordinal)
            && !source.Contains("Float loc_arousal = OrgasmSystem.GetOrgasmVariable(loc_wearer, 8)", StringComparison.Ordinal));
        context.Check("the special menu shows a dynamic mode/status header",
            source.Contains("_GetSpecialActionsMenuText", StringComparison.Ordinal)
            && source.Contains("ModeName()", StringComparison.Ordinal)
            && source.Contains("ModeState()", StringComparison.Ordinal)
            && source.Contains("GetOrgasmProgress", StringComparison.Ordinal));
        context.Check("the vibration plays DD's matching vibration sound",
            source.Contains("VibrateVeryStrongSound", StringComparison.Ordinal)
            && source.Contains("StartVibSoundForStrength", StringComparison.Ordinal));
        context.Check("the implant's timers survive a game restart and run on the one-second ticker",
            source.Contains("Function ResetAfterLoad", StringComparison.Ordinal)
            && source.Contains("Function FastTick", StringComparison.Ordinal)
            && source.Contains("loc_now < _lastRealTime", StringComparison.Ordinal));
        context.Check("the implant does not stop or overwrite other UD vibrators",
            !source.Contains("libs.SetVibrating", StringComparison.Ordinal)
            && !source.Contains("libs.StopVibrating", StringComparison.Ordinal));
        context.Check("the deliberate implant orgasm boost is a named constant",
            source.Contains("Float Property ImplantOrgasmBoost = 2.0", StringComparison.Ordinal)
            && source.Contains("ImplantOrgasmBoost", StringComparison.Ordinal));
        context.Check("the belt seal hides struggle, cut and escape",
            source.Contains("currentDeviceMenu_allowstruggling = False", StringComparison.Ordinal)
            && source.Contains("currentDeviceMenu_allowcutting = False", StringComparison.Ordinal)
            && source.Contains("currentDeviceMenu_allowEscape = False", StringComparison.Ordinal));
        context.Check("the implant keeps its removal cleanup",
            source.Contains("Function onRemoveDevicePost", StringComparison.Ordinal));
        context.Check("the shock drop is fixed, not scaled by the selected strength",
            !source.Contains("ShockDropBase", StringComparison.Ordinal)
            && !source.Contains("ShockDropPerStrength", StringComparison.Ordinal));
        context.Check("the numeric defaults match the documented contract",
            source.Contains("Float Property ReliefThreshold = 50.0", StringComparison.Ordinal)
            && source.Contains("Float Property ReliefResume = 40.0", StringComparison.Ordinal)
            && source.Contains("Float Property ReliefCooldownSeconds = 30.0", StringComparison.Ordinal)
            && source.Contains("Float Property ShockThreshold = 30.0", StringComparison.Ordinal)
            && source.Contains("Float Property ShockOrgasmProgress = 0.30", StringComparison.Ordinal)
            && source.Contains("Float Property ShockVisibleSeconds = 3.0", StringComparison.Ordinal)
            && source.Contains("Float Property DenialEdgeProgress = 0.90", StringComparison.Ordinal)
            && source.Contains("Float Property DenialResumeProgress = 0.50", StringComparison.Ordinal)
            && source.Contains("Float Property DenialCooldownSeconds = 3.0", StringComparison.Ordinal));
        context.Check("Back leaves UD's device menu open",
            source.Contains("elseif msgChoice == MenuBackIndex\n        return False", StringComparison.Ordinal));
        context.Check("the implant blocks every mode and strength entry while the Master owns it",
            source.Contains("elseif IsAutonomousActive()\n        ; The Master owns the implant", StringComparison.Ordinal));
        context.Check("the Autonomous Master entry exists and delegates to the controller, and stays available under any belt",
            source.Contains("MenuAutonomousIndex", StringComparison.Ordinal)
            && source.Contains("OpenAutonomous()", StringComparison.Ordinal)
            && source.Contains("AutonomousVibrate", StringComparison.Ordinal)
            && source.Contains("AutonomousShock", StringComparison.Ordinal));
        context.Check("the implant's shock effect deals no health damage",
            !source.Contains("damageAV(\"Health\"", StringComparison.OrdinalIgnoreCase));
        context.Check("the render script applies the wellness abilities while worn and removes them when the implant leaves",
            source.Contains("GooBelt_Utils.EnsureDwemerImplantWellness", StringComparison.Ordinal)
            && source.Contains("GooBelt_Utils.RemoveDwemerImplantWellness", StringComparison.Ordinal)
            && source.Contains("Event OnEquipped(Actor akActor)", StringComparison.Ordinal)
            && source.Contains("Event OnContainerChanged(ObjectReference akNewContainer, ObjectReference akOldContainer)", StringComparison.Ordinal));
        var utilsPath = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_Utils.psc");
        var utils = File.Exists(utilsPath) ? File.ReadAllText(utilsPath) : "";
        context.Check("GooBelt_Utils resolves and adds or removes the three wellness abilities at runtime",
            utils.Contains("Function EnsureDwemerImplantWellness(Actor akActor) Global", StringComparison.Ordinal)
            && utils.Contains("Function RemoveDwemerImplantWellness(Actor akActor) Global", StringComparison.Ordinal)
            && utils.Contains("DwemerImplantWellnessHealthId()", StringComparison.Ordinal)
            && utils.Contains("DwemerImplantWellnessMagickaId()", StringComparison.Ordinal)
            && utils.Contains("DwemerImplantWellnessStaminaId()", StringComparison.Ordinal));
        var tickerPath = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_ImplantTickerScript.psc");
        var ticker = File.Exists(tickerPath) ? File.ReadAllText(tickerPath) : "";
        context.Check("the one-second implant ticker reconciles the wellness abilities by the rendered item's equip state",
            ticker.Contains("loc_actor.IsEquipped(ImplantRendered)", StringComparison.Ordinal)
            && ticker.Contains("GooBelt_Utils.EnsureDwemerImplantWellness(loc_actor)", StringComparison.Ordinal)
            && ticker.Contains("GooBelt_Utils.RemoveDwemerImplantWellness(loc_actor)", StringComparison.Ordinal));
    }
}
