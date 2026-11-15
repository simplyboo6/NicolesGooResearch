using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

/// <summary>
/// The hidden ability the bondage monitor adds to the player while bondage mode is on or the gag is worn. Its one effect
/// carries the condition IsInCombat == 1, so its script's start and finish events are the combat start and end the monitor
/// reacts to without polling (docs/spec/devices/bondage-mode.md "Black Soul-Goo Panel Gag"). Not in any leveled list, recipe or book: only the monitor casts it.
/// </summary>
internal static class BondageCombat
{
    public static void Build(SkyrimMod mod)
    {
        var effect = mod.MagicEffects.AddNew().WithFormKey(FormIds.BondageCombatEffect);
        effect.EditorID = "GooBelt_BondageCombatEffect";
        effect.Archetype = new MagicEffectArchetype { Type = MagicEffectArchetype.TypeEnum.Script };
        effect.Flags = MagicEffect.Flag.HideInUI | MagicEffect.Flag.NoMagnitude | MagicEffect.Flag.NoDuration | MagicEffect.Flag.NoArea;
        effect.CastType = CastType.ConstantEffect;
        effect.TargetType = TargetType.Self;
        effect.BaseCost = 0f;
        effect.ResistValue = ActorValue.None;
        effect.MagicSkill = ActorValue.None;
        effect.MinimumSkillLevel = 0;
        var adapter = new VirtualMachineAdapter { Version = 5, ObjectFormat = 2 };
        adapter.Scripts.Add(BuildHelpers.Script("GooBelt_BondageCombatEffect"));
        effect.VirtualMachineAdapter = adapter;

        var spell = mod.Spells.AddNew().WithFormKey(FormIds.BondageCombatAbility);
        spell.EditorID = "GooBelt_BondageCombatAbility";
        spell.ObjectBounds = new ObjectBounds();
        spell.BaseCost = 0;
        spell.Type = SpellType.Ability;
        spell.CastType = CastType.ConstantEffect;
        spell.TargetType = TargetType.Self;
        spell.ChargeTime = 0f;
        spell.CastDuration = 0f;
        spell.Range = 0f;
        spell.Flags = SpellDataFlag.ManualCostCalc;
        var entry = new Effect
        {
            BaseEffect = new FormLinkNullable<IMagicEffectGetter>(effect.FormKey),
            Data = new EffectData { Magnitude = 0f, Area = 0, Duration = 0 },
        };
        entry.Conditions.Add(new ConditionFloat
        {
            CompareOperator = CompareOperator.EqualTo,
            ComparisonValue = 1f,
            Data = new IsInCombatConditionData { RunOnType = Condition.RunOnType.Subject },
        });
        spell.Effects.Add(entry);
    }
}
