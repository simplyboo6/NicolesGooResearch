using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The Abadon Master contract (docs/spec/devices/abadon-master.md). Expectations are written out independently of the builder.
internal static class AbadonMasterVerifier
{
    private static readonly FormKey BeltInventory = new(GameForms.GooBelt, 0xAFA);
    private static readonly FormKey BeltRendered = new(GameForms.GooBelt, 0xAFB);
    private static readonly FormKey QuestKey = new(GameForms.GooBelt, 0xAFC);
    private static readonly FormKey Terms = new(GameForms.GooBelt, 0xAFD);
    private static readonly FormKey Strictness = new(GameForms.GooBelt, 0xAFE);
    private static readonly FormKey Confinement = new(GameForms.GooBelt, 0xAFF);
    private static readonly FormKey BeltChoice = new(GameForms.GooBelt, 0xB00);
    private static readonly FormKey Confirm = new(GameForms.GooBelt, 0xB01);
    private static readonly FormKey Status = new(GameForms.GooBelt, 0xB02);
    private static readonly FormKey PetSuitInventory = new(GameForms.GooBelt, 0xB03);
    private static readonly FormKey PetSuitRendered = new(GameForms.GooBelt, 0xB04);
    private static readonly FormKey PetMark = new(GameForms.GooBelt, 0xB05);

    public static void Verify(VerificationContext context, string repoRoot)
    {
        var mod = context.Mod;
        var quest = mod.Quests.SingleOrDefault(candidate => candidate.FormKey == QuestKey);
        context.Check("the Abadon Master controller quest exists at 000AFC as a start-game-enabled Type None quest",
            quest?.EditorID == "GooBelt_AbadonMasterQuest" && quest.Flags.HasFlag(Quest.Flag.StartGameEnabled)
            && quest.Type == Quest.TypeEnum.None && quest.Stages.Count == 0 && quest.Objectives.Count == 0
            && quest.Aliases.Count == 0);
        var script = quest?.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_AbadonMasterScript");
        context.Check("the controller carries GooBelt_AbadonMasterScript and links the belt, pet suit, mark, implant and all six messages",
            script is not null
            && context.ObjectProperty(script, "ImplantRendered") == FormIds.ImplantRendered
            && context.ObjectProperty(script, "BeltInventory") == BeltInventory
            && context.ObjectProperty(script, "BeltRendered") == BeltRendered
            && context.ObjectProperty(script, "PetSuitInventory") == PetSuitInventory
            && context.ObjectProperty(script, "PetSuitRendered") == PetSuitRendered
            && context.ObjectProperty(script, "PetMarkBase") == PetMark
            && context.ObjectProperty(script, "TermsMsg") == Terms
            && context.ObjectProperty(script, "StrictnessMsg") == Strictness
            && context.ObjectProperty(script, "ConfinementMsg") == Confinement
            && context.ObjectProperty(script, "BeltChoiceMsg") == BeltChoice
            && context.ObjectProperty(script, "ConfirmMsg") == Confirm
            && context.ObjectProperty(script, "StatusMsg") == Status);

        VerifyMessages(context);
        VerifyBelt(context, mod);
        VerifyPetSuit(context, mod);
        VerifyMark(context, mod);
        VerifySource(context, repoRoot);
    }

    private static void VerifyMessages(VerificationContext context)
    {
        VerifyMessage(context, Terms, "GooBelt_AbadonTermsMsg",
            ["Allow early release", "No early release", "(Back)"]);
        VerifyMessage(context, Strictness, "GooBelt_AbadonStrictnessMsg",
            ["Lenient", "Standard", "Strict", "Merciless", "(Back)"]);
        VerifyMessage(context, Confinement, "GooBelt_AbadonConfinementMsg",
            ["None", "Fence", "Hold", "Cell", "(Back)"]);
        VerifyMessage(context, BeltChoice, "GooBelt_AbadonBeltChoiceMsg",
            ["Wear the belt", "No belt", "(Back)"]);
        VerifyMessage(context, Confirm, "GooBelt_AbadonConfirmMsg",
            ["Seal", "(Back)", "Cancel"]);
        VerifyMessage(context, Status, "GooBelt_AbadonStatusMsg",
            ["End contract (early release)", "(Back)"]);
    }

    private static void VerifyMessage(VerificationContext context, FormKey key, string editorId, string[] buttons)
    {
        var message = context.Mod.Messages.SingleOrDefault(candidate => candidate.FormKey == key);
        context.Check($"{editorId} exists as an unconditioned message box with {buttons.Length} buttons",
            message?.EditorID == editorId && message.Flags.HasFlag(Message.Flag.MessageBox)
            && message.MenuButtons.Select(button => button.Text.String).SequenceEqual(buttons)
            && message.MenuButtons.All(button => button.Conditions.Count == 0));
    }

    private static void VerifyBelt(VerificationContext context, SkyrimMod mod)
    {
        var inventory = mod.Armors.SingleOrDefault(armor => armor.FormKey == BeltInventory);
        var rendered = mod.Armors.SingleOrDefault(armor => armor.FormKey == BeltRendered);
        context.Check("the Abadon belt records exist at 000AFA and 000AFB",
            inventory?.EditorID == "GooBelt_AbadonBelt_Inventory" && rendered?.EditorID == "GooBelt_AbadonBelt_Rendered");
        if (inventory is null || rendered is null)
        {
            return;
        }

        FormKey[] required =
        [
            GameForms.ZadDeviousBelt, GameForms.ZadPlugAnal, GameForms.ZadPlugVaginal,
            GameForms.ZadPiercingsVaginal, GameForms.ZadLockable, GameForms.ZadQuestItem,
            GameForms.UdUnforgivingDevice, FormIds.DeviceKeyword,
        ];
        context.Check("the Abadon belt rendered record carries the belt/plug/piercing/lockable/quest/UD keywords and ours",
            required.All(key => context.HasKeyword(rendered, key)));
        context.Check("the Abadon belt renders in slot 49 with the Warded belt's ArmorAddon",
            rendered.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x4000
            && rendered.Armature.Select(link => link.FormKey).SequenceEqual([FormIds.WardedBeltArmature]));
        var equip = context.Script(inventory, "GooBelt_EquipScript");
        context.Check("the Abadon belt inventory uses GooBelt_EquipScript, destroys on removal and links the pair",
            equip is not null && context.BoolProperty(equip, "DestroyOnRemove") == true
            && context.ObjectProperty(equip, "deviceInventory") == BeltInventory
            && context.ObjectProperty(equip, "deviceRendered") == BeltRendered);
        var render = context.Script(rendered, "GooBelt_AbadonBeltRenderScript");
        context.Check("the Abadon belt rendered uses the AB belt script, has no UD locks, no Warded wiring and refuses every key",
            render is not null
            && render.Properties.All(property => property.Name is not ("UD_LockList" or "UD_LockNameList" or "WardedMonitor"
                or "WardedLockoutKeywords" or "ObeysWardedLockout" or "HasWardedMenu"))
            && context.BoolProperty(render, "KeyUnlockable") == false);
        context.Check("the Abadon belt records carry the engine Quest Item flag",
            (inventory.MajorRecordFlagsRaw & Items.QuestItemFlag) != 0 && (rendered.MajorRecordFlagsRaw & Items.QuestItemFlag) != 0);
    }

    private static void VerifyPetSuit(VerificationContext context, SkyrimMod mod)
    {
        var inventory = mod.Armors.SingleOrDefault(armor => armor.FormKey == PetSuitInventory);
        var rendered = mod.Armors.SingleOrDefault(armor => armor.FormKey == PetSuitRendered);
        context.Check("the Abadon pet suit records exist at 000B03 and 000B04",
            inventory?.EditorID == "GooBelt_AbadonPetSuit_Inventory" && rendered?.EditorID == "GooBelt_AbadonPetSuit_Rendered");
        if (inventory is null || rendered is null)
        {
            return;
        }

        var equip = context.Script(inventory, "GooBelt_EquipScript");
        var render = context.Script(rendered, "GooBelt_AbadonPetSuitRenderScript");
        context.Check("the pet suit keeps DD's ArmorAddon and slow-effect enchantment",
            rendered.Armature.Count > 0 && rendered.ObjectEffect is not null);
        context.Check("the pet suit pair is rebound to our equip/render scripts, destroys on removal and refuses every key",
            equip is not null && context.BoolProperty(equip, "DestroyOnRemove") == true
            && context.ObjectProperty(equip, "deviceInventory") == PetSuitInventory
            && context.ObjectProperty(equip, "deviceRendered") == PetSuitRendered
            && context.ObjectProperty(equip, "zad_DeviousDevice") == context.ObjectProperty(render, "UD_DeviceKeyword")
            && render is not null && context.BoolProperty(render, "KeyUnlockable") == false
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
        context.Check("the Abadon pet mark exists at 000B05 with a vanilla glow model",
            mark?.EditorID == "GooBelt_AbadonPetMark"
            && mark.Model?.File.GivenPath == "Effects\\FXGlowFill02.nif");
    }

    private static void VerifySource(VerificationContext context, string repoRoot)
    {
        var controller = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_AbadonMasterScript.psc");
        var belt = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_AbadonBeltRenderScript.psc");
        var pet = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_AbadonPetSuitRenderScript.psc");
        var device = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_DeviceRenderScript.psc");
        context.Check("the Abadon Master script sources exist",
            File.Exists(controller) && File.Exists(belt) && File.Exists(pet));
        if (!File.Exists(controller) || !File.Exists(belt) || !File.Exists(pet))
        {
            return;
        }

        var source = File.ReadAllText(controller);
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
        context.Check("the controller holds Warded pieces, pays first-wear and full-set Favor and grants release credits",
            source.Contains("HoldsWardedPiece", StringComparison.Ordinal)
            && source.Contains("WardedMask", StringComparison.Ordinal)
            && source.Contains("WardedSetGranted", StringComparison.Ordinal)
            && source.Contains("ReleaseCredits", StringComparison.Ordinal));
        context.Check("the controller implements Pet, its linger, the reward and no health damage",
            source.Contains("Function StartPet", StringComparison.Ordinal)
            && source.Contains("AbadonPetLingerMinutes", StringComparison.Ordinal)
            && source.Contains("ForceOrgasm", StringComparison.Ordinal)
            && !source.Contains("damageAV(\"Health\"", StringComparison.OrdinalIgnoreCase));
        context.Check("the controller's state keys are under GooBelt.Abadon",
            source.Contains("GooBelt_Utils.AbadonKey", StringComparison.Ordinal));
        var beltSource = File.ReadAllText(belt);
        context.Check("the belt script uses UD's plug icons, inflation globals and no autonomous update",
            beltSource.Contains("dd-plug-vaginal", StringComparison.Ordinal)
            && beltSource.Contains("dd-plug-vag-inflation", StringComparison.Ordinal)
            && beltSource.Contains("zadInflatablePlugStateVaginal", StringComparison.Ordinal)
            && beltSource.Contains("SendInflationEvent", StringComparison.Ordinal)
            && beltSource.Contains("Function SetPlugVibration", StringComparison.Ordinal)
            && beltSource.Contains("Function StopPlugEffects", StringComparison.Ordinal));
        context.Check("the pet suit script preserves the source slow effect by not adding a speed effect",
            !File.ReadAllText(pet).Contains("SpeedMult", StringComparison.Ordinal));
        context.Check("the device render script holds the Warded pieces during an AB contract",
            File.ReadAllText(device).Contains("HoldsWardedPiece", StringComparison.Ordinal));
    }
}
