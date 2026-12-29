using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using static GooBelt.Records.BuildHelpers;

namespace GooBelt.Records;

// Dwemer Control (docs/spec/quests/dwemer-control.md): the hidden manager that seeds the Alftand chest and handles the
// acquisition, the visible quest that only the post-suit research question starts, and the implant's wellness abilities.
internal sealed record DwemerControlQuests(Quest Manager, Quest Visible);

internal static class DwemerControl
{
    internal const string MonitorEditorId = "GooBelt_DwemerControlMonitor";
    internal const string QuestEditorId = "GooBelt_DwemerControl";

    public static DwemerControlQuests BuildRecords(SkyrimMod mod, SourceMods sources)
    {
        BuildGlobals(mod);
        BuildMessages(mod);
        BuildWellnessAbilities(mod, sources);
        var visible = BuildVisibleQuest(mod);
        var manager = BuildManagerQuest(mod);
        return new(manager, visible);
    }

    private static void BuildGlobals(SkyrimMod mod)
    {
        var found = new GlobalInt(mod) { EditorID = "GooBelt_DwemerImplantFound", Data = 0 };
        found.WithFormKey(FormIds.DwemerImplantFound);
        mod.Globals.Add(found);

        var discussed = new GlobalInt(mod) { EditorID = "GooBelt_DwemerImplantDiscussed", Data = 0 };
        discussed.WithFormKey(FormIds.DwemerImplantDiscussed);
        mod.Globals.Add(discussed);
    }

    private static void BuildMessages(SkyrimMod mod)
    {
        AddMessage(mod, FormIds.DwemerImplantPierceMsg, "GooBelt_DwemerImplantPierceMsg",
            "You feel something pierce your skin and see a spider crawling underneath the skin of your arm. It disappears into your chest, and sharp pains shoot down your chest before an electrical jolt in your pelvis.");
        AddMessage(mod, FormIds.DwemerImplantErrorMsg, "GooBelt_DwemerImplantErrorMsg",
            "ERROR. UNEXPECTED BIOLOGY FOUND. ADAPTING... NON-SNOW ELF BIOLOGY FOUND. SAFETIES INITIALIZED. POWER REALLOCATED.");
        AddMessage(mod, FormIds.DwemerImplantWellnessMsg, "GooBelt_DwemerImplantWellnessMsg",
            "You feel a sense of wellness, as if you are healthier, can run farther, and have magical power welling up inside you.");
    }

    private static void AddMessage(SkyrimMod mod, FormKey key, string editorId, string text)
    {
        var message = new Message(key, mod.SkyrimRelease) { EditorID = editorId };
        message.Description = text;
        message.Flags = Message.Flag.MessageBox;
        message.MenuButtons.Add(new MessageButton { Text = "OK" });
        mod.Messages.Add(message);
    }

    private static void BuildWellnessAbilities(SkyrimMod mod, SourceMods sources)
    {
        CopyFortify(mod, sources.Skyrim, GameForms.EnchFortifyHealthConstantSelf, FormIds.DwemerImplantFortifyHealth,
            "GooBelt_DwemerImplantFortifyHealth", "Fortify Health", "Increases Health by 50 points.");
        CopyFortify(mod, sources.Skyrim, GameForms.EnchFortifyMagickaConstantSelf, FormIds.DwemerImplantFortifyMagicka,
            "GooBelt_DwemerImplantFortifyMagicka", "Fortify Magicka", "Increases Magicka by 50 points.");
        CopyFortify(mod, sources.Skyrim, GameForms.EnchFortifyStaminaConstantSelf, FormIds.DwemerImplantFortifyStamina,
            "GooBelt_DwemerImplantFortifyStamina", "Fortify Stamina", "Increases Stamina by 50 points.");

        AddWellnessAbility(mod, FormIds.DwemerImplantWellnessHealthAbility,
            "GooBelt_DwemerImplantWellnessHealth", FormIds.DwemerImplantFortifyHealth);
        AddWellnessAbility(mod, FormIds.DwemerImplantWellnessMagickaAbility,
            "GooBelt_DwemerImplantWellnessMagicka", FormIds.DwemerImplantFortifyMagicka);
        AddWellnessAbility(mod, FormIds.DwemerImplantWellnessStaminaAbility,
            "GooBelt_DwemerImplantWellnessStamina", FormIds.DwemerImplantFortifyStamina);
    }

    // One constant ability per Fortify effect, all named for the Active Effects source. The render script adds them to
    // the wearer and removes them when the implant leaves (docs/spec/devices/implant.md "Wellness").
    private static void AddWellnessAbility(SkyrimMod mod, FormKey key, string editorId, FormKey effect)
    {
        var spell = mod.Spells.AddNew().WithFormKey(key);
        spell.EditorID = editorId;
        spell.Name = "Dwemer Implant";
        spell.ObjectBounds = new ObjectBounds();
        spell.BaseCost = 0;
        spell.Type = SpellType.Ability;
        spell.CastType = CastType.ConstantEffect;
        spell.TargetType = TargetType.Self;
        spell.ChargeTime = 0f;
        spell.CastDuration = 0f;
        spell.Range = 0f;
        spell.Flags = SpellDataFlag.ManualCostCalc;
        spell.Effects.Add(FortifyEffect(effect));
    }

    private static void CopyFortify(SkyrimMod mod, SkyrimMod skyrim, FormKey sourceKey, FormKey key, string editorId,
        string name, string description)
    {
        // The vanilla constant-self Fortify MGEFs are PeakValueModifier for Health, Magicka and Stamina; the copy keeps
        // its archetype, cast type, target, flags and visuals, and only changes the identity and text.
        var effect = skyrim.MagicEffects.Single(candidate => candidate.FormKey == sourceKey).DeepCopy();
        effect.WithFormKey(key);
        effect.EditorID = editorId;
        effect.Name = name;
        effect.Description = description;
        effect.MagicSkill = ActorValue.None;
        effect.ResistValue = ActorValue.None;
        mod.MagicEffects.Add(effect);
    }

    private static Effect FortifyEffect(FormKey effect) => new()
    {
        BaseEffect = new FormLinkNullable<IMagicEffectGetter>(effect),
        Data = new EffectData { Magnitude = 50f, Area = 0, Duration = 0 },
    };

    private static Quest BuildVisibleQuest(SkyrimMod mod)
    {
        var quest = NewQuest(
            mod, FormIds.DwemerControlQuest, QuestEditorId, name: "Dwemer Control",
            description: "Nicole's old tome points to Alftand. Perhaps there is something there that will settle her research.",
            type: Quest.TypeEnum.SideQuest, flags: 0, priority: 50, nextAliasId: 3);

        quest.Stages.Add(Stage(10, "Nicole's old tome points to Alftand. She thinks the Dwemer may have tried other things to control the Snow Elves."));
        quest.Stages.Add(Stage(20, "I found a strange Dwemer device in a chest. It's under my skin now. Nicole might know something."));
        quest.Stages.Add(Stage(100, "Nicole thinks the device was an attempt to control the Snow Elves. The device is part of me now.", complete: true));

        quest.Objectives.Add(Objective(10, "Search the Alftand Animonculory for anything unusual", 2));
        quest.Objectives.Add(Objective(11, "Search the Alftand Animonculory for anything unusual", 1));
        quest.Objectives.Add(Objective(20, "Talk to Nicole", 0));

        quest.Aliases.Add(NicoleAlias(0));
        // The chest objective target is filled by the manager while its cell is loaded; a temp forced alias stays empty
        // outside the cell. The door objective target is the persistent door and never changes.
        var chest = new QuestAlias
        {
            ID = 1,
            Name = "Chest",
            Type = QuestAlias.TypeEnum.Reference,
            Flags = QuestAlias.Flag.Optional,
        };
        quest.Aliases.Add(chest);
        var alftand = ForcedReference(2, "Alftand", GameForms.AlftandAnimonculoryDoor);
        alftand.Flags = QuestAlias.Flag.Optional;
        quest.Aliases.Add(alftand);
        return quest;
    }

    private static Quest BuildManagerQuest(SkyrimMod mod)
    {
        var quest = NewQuest(
            mod, FormIds.DwemerControlMonitor, MonitorEditorId,
            type: Quest.TypeEnum.None, flags: Quest.Flag.StartGameEnabled | Quest.Flag.RunOnce, priority: 0, nextAliasId: 2);

        var script = Script("GooBelt_DwemerControlMonitorScript");
        script.Properties.Add(ObjectProperty("ImplantInventory", FormIds.ImplantInventory));
        script.Properties.Add(ObjectProperty("ImplantRendered", FormIds.ImplantRendered));
        script.Properties.Add(ObjectProperty("PierceMsg", FormIds.DwemerImplantPierceMsg));
        script.Properties.Add(ObjectProperty("ErrorMsg", FormIds.DwemerImplantErrorMsg));
        script.Properties.Add(ObjectProperty("WellnessMsg", FormIds.DwemerImplantWellnessMsg));
        script.Properties.Add(ObjectProperty("DwemerImplantFound", FormIds.DwemerImplantFound));
        script.Properties.Add(ObjectProperty("DwemerControl", FormIds.DwemerControlQuest));
        script.Properties.Add(ObjectProperty("libs", GameForms.DdLibsQuest));
        script.Properties.Add(AliasProperty(FormIds.DwemerControlMonitor, "ChestAlias", 1));
        var adapter = QuestAdapter(script);
        adapter.Aliases.Add(AliasScript(FormIds.DwemerControlMonitor, "Player", 0, "GooBelt_DwemerControlPlayerAlias"));
        quest.VirtualMachineAdapter = adapter;

        var player = ForcedReference(0, "Player", GameForms.PlayerRef);
        player.Flags = QuestAlias.Flag.Optional;
        quest.Aliases.Add(player);
        var chest = new QuestAlias
        {
            ID = 1,
            Name = "Chest",
            Type = QuestAlias.TypeEnum.Reference,
            Flags = QuestAlias.Flag.Optional,
        };
        quest.Aliases.Add(chest);
        return quest;
    }
}
