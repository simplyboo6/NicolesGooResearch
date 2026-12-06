using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

internal static class Npcs
{
    // An outfit with no items: The Pure Goo Belt quest sets it on Nicole to take her mage robes away (the outfit's items
    // are what Skyrim re-equips on a reload, so the robes cannot return).
    public static Outfit BuildEmptyOutfit(SkyrimMod mod)
    {
        var outfit = mod.Outfits.AddNew().WithFormKey(FormIds.NicoleEmptyOutfit);
        outfit.EditorID = "GooBelt_NicoleEmptyOutfit";
        outfit.Items = new ExtendedList<IFormLinkGetter<IOutfitTargetGetter>>();
        return outfit;
    }

    // Nicole's own voice type. The EditorID is also the folder under Sound/Voice/GooBelt.esp/ that holds her .fuz files, so the
    // name is part of the file layout (Voice/VoiceManifest.cs).
    public static VoiceType BuildVoiceType(SkyrimMod mod)
    {
        var voiceType = mod.VoiceTypes.AddNew().WithFormKey(FormIds.NicoleVoiceType);
        voiceType.EditorID = VoiceManifest.NicoleVoiceTypeEditorId;
        voiceType.Flags = VoiceType.Flag.Female;
        return voiceType;
    }

    // Sun Fire, Vampire's Bane and the Turn Undead spells are deliberately absent: their effects only
    // work on undead, but the combat AI selects spells without checking that, so it casts them at living
    // targets (and Dwemer) where they do nothing. NicoleVerifier keeps them out of Spells.
    public static readonly FormKey[] UndeadOnlySpells =
    [
        GameForms.SpellTurnUndead,
        GameForms.SpellTurnGreaterUndead,
        GameForms.SpellRepelUndead,
        GameForms.SpellSunFire,
        GameForms.SpellVampiresBane,
    ];

    public static readonly FormKey[] Spells =
    [
        GameForms.SpellOakflesh,
        GameForms.SpellStoneflesh,
        GameForms.SpellIronflesh,
        GameForms.SpellEbonyflesh,
        GameForms.SpellParalyze,
        GameForms.SpellConjureFamiliar,
        GameForms.SpellConjureFlameAtronach,
        GameForms.SpellConjureFrostAtronach,
        GameForms.SpellConjureStormAtronach,
        GameForms.SpellConjureDremoraLord,
        GameForms.SpellRaiseZombie,
        GameForms.SpellReanimateCorpse,
        GameForms.SpellRevenant,
        GameForms.SpellDreadZombie,
        GameForms.SpellHealing,
        GameForms.SpellFastHealing,
        GameForms.SpellCloseWounds,
        GameForms.SpellGrandHealing,
        GameForms.SpellLesserWard,
        GameForms.SpellSteadfastWard,
        GameForms.SpellGreaterWard,
        GameForms.SpellPoisonRune,
        GameForms.SpellAshShell,
        GameForms.SpellConjureSeeker,
        GameForms.SpellConjureAshSpawn,
    ];

    public static readonly FormKey[] Perks =
    [
        GameForms.PerkAlterationNovice,
        GameForms.PerkAlterationApprentice,
        GameForms.PerkAlterationAdept,
        GameForms.PerkAlterationExpert,
        GameForms.PerkAlterationDualCasting,
        GameForms.PerkMageArmor30,
        GameForms.PerkMageArmor50,
        GameForms.PerkMagicResistance30,
        GameForms.PerkMagicResistance50,
        GameForms.PerkStability,
        GameForms.PerkConjurationNovice,
        GameForms.PerkConjurationApprentice,
        GameForms.PerkConjurationAdept,
        GameForms.PerkConjurationExpert,
        GameForms.PerkConjurationDualCasting,
        GameForms.PerkAtromancy,
        GameForms.PerkElementalPotency,
        GameForms.PerkNecromancy,
        GameForms.PerkDarkSouls,
        GameForms.PerkRestorationNovice,
        GameForms.PerkRestorationApprentice,
        GameForms.PerkRestorationAdept,
        GameForms.PerkRestorationExpert,
        GameForms.PerkRestorationDualCasting,
        GameForms.PerkRecovery30,
        GameForms.PerkRecovery50,
        GameForms.PerkRegeneration,
        GameForms.PerkRespite,
        GameForms.PerkWardAbsorb,
    ];

    public static void ApplyProfile(SkyrimMod mod, SkyrimMod skyrim, Npc nicole)
    {        // Appearance (head parts, morphs, tints, exported face), race, height and weight come from
        // the CK source, which has no template. The voice is set below.
        // Everything below is gameplay data owned by the generator.
        nicole.Name = "Nicole";
        nicole.ShortName = "Nicole";
        nicole.Configuration.Flags |= NpcConfiguration.Flag.Female
            | NpcConfiguration.Flag.Essential
            | NpcConfiguration.Flag.Unique
            | NpcConfiguration.Flag.AutoCalcStats;
        nicole.Configuration.Level = new PcLevelMult { LevelMult = 1.0f };
        nicole.Configuration.CalcMinLevel = 10;
        nicole.Configuration.CalcMaxLevel = 50;
        nicole.Configuration.HealthOffset = 50;
        nicole.Configuration.MagickaOffset = 500;
        nicole.Configuration.StaminaOffset = 0;
        nicole.DefaultOutfit = new FormLinkNullable<IOutfitGetter>(GameForms.MageRobesOutfit);
        nicole.Voice = new FormLinkNullable<IVoiceTypeGetter>(FormIds.NicoleVoiceType);
        nicole.ObjectBounds = new ObjectBounds();
        nicole.AIData = new AIData
        {
            Aggression = Aggression.Unaggressive,
            Confidence = Confidence.Brave,
            Assistance = Assistance.HelpsFriendsAndAllies,
            Mood = Mood.Neutral,
        };
        var sourceClass = skyrim.Classes.Single(record => record.FormKey == GameForms.NicoleClassSource);
        var nicoleClass = sourceClass.DeepCopy();
        nicoleClass.WithFormKey(FormIds.NicoleClass);
        nicoleClass.EditorID = "GooBelt_NicoleClass";
        nicoleClass.Name = "Goo Researcher";
        nicoleClass.SkillWeights.Clear();
        foreach (var skill in Enum.GetValues<Skill>())
        {
            nicoleClass.SkillWeights[skill] = skill is Skill.Alteration or Skill.Conjuration or Skill.Restoration
                ? (byte)3
                : (byte)0;
        }

        nicoleClass.StatWeights.Clear();
        foreach (var stat in Enum.GetValues<BasicStat>())
        {
            nicoleClass.StatWeights[stat] = stat switch
            {
                BasicStat.Health => (byte)2,
                BasicStat.Magicka => (byte)4,
                _ => (byte)0,
            };
        }

        nicoleClass.BleedoutDefault = 0.1f;
        nicoleClass.VoicePoints = 0;
        nicoleClass.MaxTrainingLevel = 0;
        nicoleClass.Teaches = null;
        mod.Classes.Add(nicoleClass);

        var sourceCombatStyle = skyrim.CombatStyles.Single(record => record.FormKey == GameForms.NicoleCombatStyleSource);
        var nicoleCombatStyle = sourceCombatStyle.DeepCopy();
        nicoleCombatStyle.WithFormKey(FormIds.NicoleCombatStyle);
        nicoleCombatStyle.EditorID = "GooBelt_NicoleCombatStyle";
        mod.CombatStyles.Add(nicoleCombatStyle);

        nicole.Class = new FormLink<IClassGetter>(nicoleClass.FormKey);
        nicole.CombatStyle = new FormLinkNullable<ICombatStyleGetter>(nicoleCombatStyle.FormKey);

        nicole.ActorEffect = new ExtendedList<IFormLinkGetter<ISpellRecordGetter>>();
        foreach (var spell in Spells)
        {
            nicole.ActorEffect.Add(new FormLink<ISpellRecordGetter>(spell));
        }

        nicole.Perks = new ExtendedList<PerkPlacement>();
        foreach (var perk in Perks)
        {
            nicole.Perks.Add(new PerkPlacement
            {
                Perk = new FormLink<IPerkGetter>(perk),
                Rank = 1,
            });
        }

        AddCodeOwnedFactions(nicole);

        nicole.Packages.Clear();
        foreach (var package in Packages.BuildNicolePackages(mod, skyrim))
        {
            nicole.Packages.Add(new FormLink<IPackageGetter>(package));
        }
    }

    private static void AddCodeOwnedFactions(Npc nicole)
    {
        // Mutagen generates Npc.Factions with an init-only setter. The backing list is
        // mutable, so we add to it directly and remove any stale code-owned entries.
        // The house faction is her home; zadDisableDialogueFaction makes Devious Interests skip her gag
        // dialogue without making her a follower (docs/spec/npcs-and-places.md "Gag speak").
        FormKey[] codeOwned = [FormIds.NicoleHouseFaction, GameForms.ZadDisableDialogueFaction];
        var source = nicole.DeepCopy();
        var factions = source.Factions ?? new ExtendedList<RankPlacement>();
        foreach (var stale in factions
            .Where(entry => codeOwned.Contains(entry.Faction.FormKey))
            .ToList())
        {
            factions.Remove(stale);
        }

        foreach (var faction in codeOwned)
        {
            factions.Add(new RankPlacement
            {
                Faction = new FormLink<IFactionGetter>(faction),
                Rank = 0,
            });
        }

        // Npc.Factions has an init-only setter. Write through reflection so the build's
        // Mutagen record contains the code-owned membership.
        typeof(Npc)
            .GetField("_Factions", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(nicole, factions);
    }
}
