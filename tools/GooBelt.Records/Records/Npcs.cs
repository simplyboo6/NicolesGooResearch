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

    public static readonly FormKey[] Spells =
    [
        GameForms.Key(GameForms.Skyrim, 0x0005AD5C), // Oakflesh
        GameForms.Key(GameForms.Skyrim, 0x0005AD5D), // Stoneflesh
        GameForms.Key(GameForms.Skyrim, 0x00051B16), // Ironflesh
        GameForms.Key(GameForms.Skyrim, 0x0005AD5E), // Ebonyflesh
        GameForms.Key(GameForms.Skyrim, 0x0005AD5F), // Paralyze
        GameForms.Key(GameForms.Skyrim, 0x000640B6), // Conjure Familiar
        GameForms.Key(GameForms.Skyrim, 0x000204C3), // Conjure Flame Atronach
        GameForms.Key(GameForms.Skyrim, 0x000204C4), // Conjure Frost Atronach
        GameForms.Key(GameForms.Skyrim, 0x000204C5), // Conjure Storm Atronach
        GameForms.Key(GameForms.Skyrim, 0x0010DDEC), // Conjure Dremora Lord
        GameForms.Key(GameForms.Skyrim, 0x0007E8E1), // Raise Zombie
        GameForms.Key(GameForms.Skyrim, 0x00065BD7), // Reanimate Corpse
        GameForms.Key(GameForms.Skyrim, 0x00096D94), // Revenant
        GameForms.Key(GameForms.Skyrim, 0x00096D95), // Dread Zombie
        GameForms.Key(GameForms.Skyrim, 0x00012FCC), // Healing
        GameForms.Key(GameForms.Skyrim, 0x0002F3B8), // Fast Healing
        GameForms.Key(GameForms.Skyrim, 0x000B62EF), // Close Wounds
        GameForms.Key(GameForms.Skyrim, 0x000B62EE), // Grand Healing
        GameForms.Key(GameForms.Skyrim, 0x00013018), // Lesser Ward
        GameForms.Key(GameForms.Skyrim, 0x000211F1), // Steadfast Ward
        GameForms.Key(GameForms.Skyrim, 0x000211F0), // Greater Ward
        GameForms.Key(GameForms.Skyrim, 0x0005DD5D), // Turn Undead
        GameForms.Key(GameForms.Skyrim, 0x0005DD5E), // Turn Greater Undead
        GameForms.Key(GameForms.Skyrim, 0x0005DD60), // Repel Undead
        GameForms.Key(GameForms.Dawnguard, 0x00003F52), // Sun Fire (DLC1SunFire)
        GameForms.Key(GameForms.Dawnguard, 0x000038B6), // Vampire's Bane (DLC1VampiresBane)
        GameForms.Key(GameForms.Dragonborn, 0x0001D74B), // Poison Rune (DLC2PoisonRune)
        GameForms.Key(GameForms.Dragonborn, 0x00017731), // Ash Shell (DLC2AshShell)
        GameForms.Key(GameForms.Dragonborn, 0x00033C66), // Conjure Seeker (DLC2ConjureSeeker)
        GameForms.Key(GameForms.Dragonborn, 0x0001CDF6), // Conjure Ash Spawn (DLC2ConjureAshSpawn)
    ];

    public static readonly FormKey[] Perks =
    [
        GameForms.Key(GameForms.Skyrim, 0x000F2CA6), // Alteration Novice
        GameForms.Key(GameForms.Skyrim, 0x000C44B7), // Alteration Apprentice
        GameForms.Key(GameForms.Skyrim, 0x000C44B8), // Alteration Adept
        GameForms.Key(GameForms.Skyrim, 0x000C44B9), // Alteration Expert
        GameForms.Key(GameForms.Skyrim, 0x000153CD), // Alteration Dual Casting
        GameForms.Key(GameForms.Skyrim, 0x000D7999), // Mage Armor 30
        GameForms.Key(GameForms.Skyrim, 0x000D799A), // Mage Armor 50
        GameForms.Key(GameForms.Skyrim, 0x00053128), // Magic Resistance 30
        GameForms.Key(GameForms.Skyrim, 0x00053129), // Magic Resistance 50
        GameForms.Key(GameForms.Skyrim, 0x000581FC), // Stability
        GameForms.Key(GameForms.Skyrim, 0x000F2CA7), // Conjuration Novice
        GameForms.Key(GameForms.Skyrim, 0x000C44BB), // Conjuration Apprentice
        GameForms.Key(GameForms.Skyrim, 0x000C44BC), // Conjuration Adept
        GameForms.Key(GameForms.Skyrim, 0x000C44BD), // Conjuration Expert
        GameForms.Key(GameForms.Skyrim, 0x000153CE), // Conjuration Dual Casting
        GameForms.Key(GameForms.Skyrim, 0x000CB419), // Atromancy
        GameForms.Key(GameForms.Skyrim, 0x000CB41A), // Elemental Potency
        GameForms.Key(GameForms.Skyrim, 0x000581DD), // Necromancy
        GameForms.Key(GameForms.Skyrim, 0x000581DE), // Dark Souls
        GameForms.Key(GameForms.Skyrim, 0x000F2CAA), // Restoration Novice
        GameForms.Key(GameForms.Skyrim, 0x000C44C7), // Restoration Apprentice
        GameForms.Key(GameForms.Skyrim, 0x000C44C8), // Restoration Adept
        GameForms.Key(GameForms.Skyrim, 0x000C44C9), // Restoration Expert
        GameForms.Key(GameForms.Skyrim, 0x000153D1), // Restoration Dual Casting
        GameForms.Key(GameForms.Skyrim, 0x000581F4), // Recovery 30
        GameForms.Key(GameForms.Skyrim, 0x000581F5), // Recovery 50
        GameForms.Key(GameForms.Skyrim, 0x000581F8), // Regeneration
        GameForms.Key(GameForms.Skyrim, 0x000581F9), // Respite
        GameForms.Key(GameForms.Skyrim, 0x00068BCC), // Ward Absorb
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
        nicole.Voice = new FormLinkNullable<IVoiceTypeGetter>(GameForms.NicoleVoice);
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
