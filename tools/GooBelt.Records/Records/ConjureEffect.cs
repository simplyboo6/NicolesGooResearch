using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

/// <summary>
/// The visible conjuration pulse for a scripted gear fit (docs/spec/conventions.md "Scripted conjuration effect").
/// A harmless Script-archetype effect with no script, copying a vanilla conjuration hit visual, delivered directly
/// to the target actor so Spell.Cast(player, player) always renders on the player.
/// </summary>
internal static class ConjureEffect
{
    public static Spell Build(SkyrimMod mod, SkyrimMod skyrim)
    {
        var source = skyrim.MagicEffects.SingleOrDefault(effect => effect.FormKey == GameForms.ConjureVisualEffectSource)
            ?? throw new InvalidDataException($"Vanilla magic effect {GameForms.ConjureVisualEffectSource} is missing.");
        var effect = source.DeepCopy();
        effect.WithFormKey(FormIds.ConjureEffect);
        effect.EditorID = "GooBelt_ConjureEffect";
        effect.Name = "Conjure Gear";
        effect.Description = "A harmless conjuration flash.";
        effect.VirtualMachineAdapter = null;
        effect.Keywords = new ExtendedList<IFormLinkGetter<IKeywordGetter>>();
        effect.Archetype = new MagicEffectArchetype { Type = MagicEffectArchetype.TypeEnum.Script };
        effect.Flags = MagicEffect.Flag.NoMagnitude | MagicEffect.Flag.NoArea | MagicEffect.Flag.FXPersist | MagicEffect.Flag.HideInUI;
        effect.CastType = CastType.FireAndForget;
        effect.TargetType = TargetType.TargetActor;
        effect.Projectile.SetToNull();
        effect.BaseCost = 0f;
        effect.ResistValue = ActorValue.None;
        effect.MagicSkill = ActorValue.None;
        effect.MinimumSkillLevel = 0;
        effect.CounterEffects.Clear();
        mod.MagicEffects.Add(effect);

        var spell = mod.Spells.AddNew().WithFormKey(FormIds.ConjureSpell);
        spell.EditorID = "GooBelt_ConjureSpell";
        spell.Name = "Conjure Gear";
        spell.ObjectBounds = new ObjectBounds();
        spell.BaseCost = 0;
        spell.Type = SpellType.Spell;
        spell.CastType = CastType.FireAndForget;
        spell.TargetType = TargetType.TargetActor;
        spell.ChargeTime = 0f;
        spell.CastDuration = 0f;
        spell.Range = 0f;
        spell.Flags = SpellDataFlag.ManualCostCalc;
        spell.Effects.Add(new Effect
        {
            BaseEffect = new FormLinkNullable<IMagicEffectGetter>(effect.FormKey),
            Data = new EffectData { Magnitude = 0f, Area = 0, Duration = 2 },
        });
        return spell;
    }
}
