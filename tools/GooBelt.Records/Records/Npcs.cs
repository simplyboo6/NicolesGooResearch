using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

internal static class Npcs
{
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

    public static Npc BuildNicole(SkyrimMod mod)
    {
        var npc = new Npc(mod)
        {
            Packages = new ExtendedList<IFormLinkGetter<IPackageGetter>>(),
        };
        npc.WithFormKey(FormIds.Nicole);
        mod.Npcs.Add(npc);
        npc.EditorID = "GooBelt_Nicole";
        npc.Name = "Nicole";
        npc.ShortName = "Nicole";
        npc.Configuration = new NpcConfiguration
        {
            Flags = NpcConfiguration.Flag.Female
                | NpcConfiguration.Flag.Essential
                | NpcConfiguration.Flag.Unique
                | NpcConfiguration.Flag.UseTemplate
                | NpcConfiguration.Flag.AutoCalcStats,
            TemplateFlags = NpcConfiguration.TemplateFlag.Traits,
            Level = new PcLevelMult { LevelMult = 1.0f },
            CalcMinLevel = 10,
            CalcMaxLevel = 50,
            HealthOffset = 50,
            MagickaOffset = 500,
            StaminaOffset = 0,
        };
        npc.Template = new FormLinkNullable<INpcGetter>(GameForms.NicoleTemplate);
        npc.Race = new FormLink<IRaceGetter>(GameForms.NicoleRace);
        npc.Voice = new FormLinkNullable<IVoiceTypeGetter>(GameForms.NicoleVoice);
        npc.DefaultOutfit = new FormLinkNullable<IOutfitGetter>(GameForms.MageRobesOutfit);
        npc.Height = 1.0f;
        npc.Weight = 1.0f;
        npc.ObjectBounds = new ObjectBounds();
        npc.AIData = new AIData
        {
            Aggression = Aggression.Unaggressive,
            Confidence = Confidence.Brave,
            Assistance = Assistance.HelpsFriendsAndAllies,
            Mood = Mood.Neutral,
        };
        return npc;
    }

    public static void BuildProfile(SkyrimMod mod, SkyrimMod skyrim, Npc nicole)
    {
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

        nicole.ActorEffect ??= new ExtendedList<IFormLinkGetter<ISpellRecordGetter>>();
        nicole.Perks ??= new ExtendedList<PerkPlacement>();

        foreach (var spell in Spells)
        {
            nicole.ActorEffect.Add(new FormLink<ISpellRecordGetter>(spell));
        }

        foreach (var perk in Perks)
        {
            nicole.Perks.Add(new PerkPlacement
            {
                Perk = new FormLink<IPerkGetter>(perk),
                Rank = 1,
            });
        }

        nicole.Packages.Add(new FormLink<IPackageGetter>(GameForms.NicoleSandboxPackage));
    }
}
