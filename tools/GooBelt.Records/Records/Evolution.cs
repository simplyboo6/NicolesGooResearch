using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

/// <summary>
/// Records for the Goo Evolution analysis scene (docs/spec/quests/goo-evolution.md "Goo Evolution quest"): the spell Nicole casts at the
/// player while she studies the evolved belt.
/// </summary>
internal static class Evolution
{
    /// <summary>
    /// A magic effect with the Script archetype and no script (so it does nothing), whose casting and
    /// hit visuals are copied from a harmless Restoration effect, plus a spell that carries it with
    /// magnitude 0. Both deliver straight to the target actor (Spell.Cast(source, target) applies the
    /// effect to the target without needing a projectile, which the effect no longer has).
    /// </summary>
    public static Spell BuildAnalysisSpell(SkyrimMod mod, SkyrimMod skyrim)
    {
        var source = skyrim.MagicEffects.SingleOrDefault(effect => effect.FormKey == GameForms.AnalysisVisualEffectSource)
            ?? throw new InvalidDataException($"Vanilla magic effect {GameForms.AnalysisVisualEffectSource} is missing.");
        var effect = source.DeepCopy();
        effect.WithFormKey(FormIds.AnalysisEffect);
        effect.EditorID = "GooBelt_AnalysisEffect";
        effect.Name = "Goo Analysis";
        effect.Description = "A harmless pulse of magic that reveals nothing but looks impressive.";
        // The source's script and keywords would make it count as a healing effect; this one does nothing.
        effect.VirtualMachineAdapter = null;
        effect.Keywords = new ExtendedList<IFormLinkGetter<IKeywordGetter>>();
        effect.Archetype = new MagicEffectArchetype { Type = MagicEffectArchetype.TypeEnum.Script };
        effect.Flags &= ~MagicEffect.Flag.Detrimental;
        effect.Flags |= MagicEffect.Flag.NoMagnitude | MagicEffect.Flag.NoDuration | MagicEffect.Flag.NoArea;
        // Delivered directly to the target actor so no projectile is needed; the hit shader and hit art
        // copied from the source are what the player sees.
        effect.CastType = CastType.FireAndForget;
        effect.TargetType = TargetType.TargetActor;
        effect.Projectile.SetToNull();
        effect.BaseCost = 0f;
        effect.ResistValue = ActorValue.None;
        effect.MagicSkill = ActorValue.None;
        effect.MinimumSkillLevel = 0;
        effect.CounterEffects.Clear();
        mod.MagicEffects.Add(effect);

        var spell = mod.Spells.AddNew().WithFormKey(FormIds.AnalysisSpell);
        spell.EditorID = "GooBelt_AnalysisSpell";
        spell.Name = "Goo Analysis";
        spell.ObjectBounds = new ObjectBounds();
        spell.BaseCost = 0;
        spell.Type = SpellType.Spell;
        spell.CastType = CastType.FireAndForget;
        spell.TargetType = TargetType.TargetActor;
        spell.ChargeTime = 0.5f;
        spell.CastDuration = 0.5f;
        spell.Range = 0f;
        spell.Flags = SpellDataFlag.ManualCostCalc;
        spell.Effects.Add(new Effect
        {
            BaseEffect = new FormLinkNullable<IMagicEffectGetter>(effect.FormKey),
            Data = new EffectData { Magnitude = 0f, Area = 0, Duration = 0 },
        });
        return spell;
    }
}
