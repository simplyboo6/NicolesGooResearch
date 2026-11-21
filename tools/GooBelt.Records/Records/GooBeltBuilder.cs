using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal sealed record BuildResult(SkyrimMod Mod, uint NextFormId);

internal sealed class BuildOptions
{
    public required string SkyrimSource { get; init; }
    public required string DeviousExpansionSource { get; init; }
    public required string CkSource { get; init; }

    public static BuildOptions FromEnvironment()
    {
        var ckSource = Environment.GetEnvironmentVariable("GOOBELT_CK_SOURCE");
        return new BuildOptions
        {
            SkyrimSource = Path.GetFullPath(GameForms.SkyrimSource),
            DeviousExpansionSource = Path.GetFullPath(GameForms.DeviousExpansionSource),
            CkSource = Path.GetFullPath(string.IsNullOrWhiteSpace(ckSource)
                ? Path.Combine("assets", "ck", "GooBelt.esp")
                : ckSource),
        };
    }
}

internal sealed class SourceMods
{
    public SourceMods(BuildOptions options)
    {
        Skyrim = Load(
            options.SkyrimSource,
            "Skyrim.esm not found for code record sources: {0}. " +
            "Set GOOBELT_SKYRIM_SOURCE to the game's Data/Skyrim.esm, or copy it to " +
            "tools/deps/Skyrim.esm; the build expects tools/bootstrap-deps.sh to have run.");
        var expansion = Load(
            options.DeviousExpansionSource,
            "DD Expansion source not found: {0}. " +
            "Run tools/bootstrap-deps.sh to fetch the pinned DeviousDevicesNG checkout.");
        DeviousExpansionArmature = expansion.ArmorAddons.Single(addon => addon.FormKey == GameForms.BeltLatexBlackArmature);
        DeviousExpansionBraArmature = expansion.ArmorAddons.Single(addon => addon.FormKey == GameForms.BraLatexBlackArmature);
        DeviousExpansionCollarArmature = expansion.ArmorAddons.Single(addon => addon.FormKey == GameForms.CollarLatexBlackArmature);
        DeviousExpansionArmCuffsArmature = expansion.ArmorAddons.Single(addon => addon.FormKey == GameForms.ArmCuffsLatexBlackArmature);
        DeviousExpansionLegCuffsArmature = expansion.ArmorAddons.Single(addon => addon.FormKey == GameForms.LegCuffsLatexBlackArmature);
        DeviousExpansionBeltInventory = expansion.Armors.Single(armor => armor.FormKey == GameForms.BeltLatexBlackInventory);
        DeviousExpansionBraInventory = expansion.Armors.Single(armor => armor.FormKey == GameForms.BraLatexBlackInventory);
        DeviousExpansionCollarInventory = expansion.Armors.Single(armor => armor.FormKey == GameForms.CollarLatexBlackInventory);
        DeviousExpansionArmCuffsInventory = expansion.Armors.Single(armor => armor.FormKey == GameForms.ArmCuffsLatexBlackInventory);
        DeviousExpansionLegCuffsInventory = expansion.Armors.Single(armor => armor.FormKey == GameForms.LegCuffsLatexBlackInventory);

        _expansion = expansion;
        Armor Inventory(FormKey key) => ExpansionArmor(key);
        SoulGooBeltInventory = Inventory(GameForms.SoulGooBeltInventorySource);
        SoulGooCatsuitInventory = Inventory(GameForms.SoulGooCatsuitInventorySource);
        SoulGooGlovesInventory = Inventory(GameForms.SoulGooGlovesInventorySource);
        SoulGooBootsInventory = Inventory(GameForms.SoulGooBootsInventorySource);
        SoulGooHoodInventory = Inventory(GameForms.SoulGooHoodInventorySource);
        SoulGooGagInventory = Inventory(GameForms.SoulGooGagInventorySource);
        SoulGooArmbinderInventory = Inventory(GameForms.SoulGooArmbinderInventorySource);
        SoulGooBoxbinderInventory = Inventory(GameForms.SoulGooBoxbinderInventorySource);
        SoulGooButterflyInventory = Inventory(GameForms.SoulGooButterflyInventorySource);
    }

    private readonly SkyrimMod _expansion;

    public SkyrimMod Skyrim { get; }

    // An inventory ARMO of DD Expansion, read at build time for its world model; never linked.
    public Armor ExpansionArmor(FormKey key) => _expansion.Armors.Single(armor => armor.FormKey == key);
    // An ArmorAddon of DD Expansion, read at build time to be copied; never linked.
    public ArmorAddon ExpansionArmature(FormKey key) => _expansion.ArmorAddons.Single(addon => addon.FormKey == key);
    public ArmorAddon DeviousExpansionArmature { get; }
    public ArmorAddon DeviousExpansionBraArmature { get; }
    public ArmorAddon DeviousExpansionCollarArmature { get; }
    public ArmorAddon DeviousExpansionArmCuffsArmature { get; }
    public ArmorAddon DeviousExpansionLegCuffsArmature { get; }
    // Build-time sources for the ARMO world model and its alternate textures; never linked.
    public Armor DeviousExpansionBeltInventory { get; }
    public Armor DeviousExpansionBraInventory { get; }
    public Armor DeviousExpansionCollarInventory { get; }
    public Armor DeviousExpansionArmCuffsInventory { get; }
    public Armor DeviousExpansionLegCuffsInventory { get; }
    // Black Soul-Goo set (docs/spec/devices/soul-goo.md "Soul-Goo set"): inventory ARMOs for the world model.
    public Armor SoulGooBeltInventory { get; }
    public Armor SoulGooCatsuitInventory { get; }
    public Armor SoulGooGlovesInventory { get; }
    public Armor SoulGooBootsInventory { get; }
    public Armor SoulGooHoodInventory { get; }
    // Bondage mode: the panel gag's world model source.
    public Armor SoulGooGagInventory { get; }
    // Bondage mode: the arm restraints' world model sources.
    public Armor SoulGooArmbinderInventory { get; }
    public Armor SoulGooBoxbinderInventory { get; }
    public Armor SoulGooButterflyInventory { get; }

    private static SkyrimMod Load(string path, string errorFormat)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(string.Format(errorFormat, path));
        }

        return SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE);
    }
}

internal sealed class BuildContext(SkyrimMod mod, BuildOptions options, SourceMods sources)
{
    public SkyrimMod Mod { get; } = mod;
    public BuildOptions Options { get; } = options;
    public SourceMods Sources { get; } = sources;
}

internal static class GooBeltBuilder
{
    public static BuildResult Build()
    {
        var options = BuildOptions.FromEnvironment();
        var sources = new SourceMods(options);
        var mod = new SkyrimMod(GameForms.GooBelt, SkyrimRelease.SkyrimSE);
        var context = new BuildContext(mod, options, sources);

        var keywords = Items.BuildKeywords(context.Mod);
        var soulKey = Items.BuildSoulKey(context.Mod);
        var belts = Items.BuildBelts(context.Mod, keywords, soulKey, context.Sources);
        var bra = Items.BuildGooSteelBra(context.Mod, keywords, soulKey, context.Sources);
        Quests.BuildInitQuest(context.Mod, keywords.RemovalToken.FormKey);
        var globals = Quests.BuildGlobals(context.Mod);
        Items.BuildBeltRecipe(context.Mod, belts.GooResistantInventory);
        Items.BuildBraRecipe(context.Mod, bra.Inventory);
        Items.BuildLatexAssets(context.Mod, context.Sources.DeviousExpansionArmature, belts);
        Items.BuildBraLatexAssets(context.Mod, context.Sources.DeviousExpansionBraArmature, bra);
        Items.BuildWardedSet(context.Mod, keywords, soulKey, context.Sources);
        Items.BuildSoulGooHoodArmatures(context.Mod, context.Sources);
        Items.BuildSoulGooSet(context.Mod, keywords, soulKey, context.Sources);
        Items.BuildArmouredSoulGoo(context.Mod, keywords, soulKey, context.Sources);
        Items.BuildSoulGooGag(context.Mod, keywords, soulKey, context.Sources);
        Items.BuildSoulGooRestraints(context.Mod, keywords, soulKey, context.Sources);
        Items.BuildBondageColours(context.Mod, keywords, soulKey, context.Sources);
        Items.BuildNicoleDevices(context.Mod, keywords, soulKey);
        Items.BuildWardedRecipes(context.Mod);
        Items.BuildSoulGooBeltRecipe(context.Mod);
        Items.BuildSoulGooBeltColourRecipes(context.Mod);
        Items.BuildArmouredSoulGooRecipes(context.Mod);
        Items.BuildJournal(context.Mod);
        Factions.BuildNicoleHouseFaction(context.Mod);
        var main = Quests.BuildMainQuest(context.Mod, belts, soulKey);
        var evolution = Quests.BuildEvolutionQuest(context.Mod, globals);
        var pureGoo = Quests.BuildPureGooBeltQuest(context.Mod, globals);
        var suitState = PureGooSuit.BuildCompanionState(context.Mod);
        var (suitFollow, suitWait) = PureGooSuit.BuildPackages(context.Mod, context.Sources.Skyrim);
        var pureGooSuit = PureGooSuit.BuildQuest(context.Mod, suitState, suitFollow, suitWait);
        var trapped = Quests.BuildTrappedInWardsQuest(context.Mod);
        Evolution.BuildAnalysisSpell(context.Mod, context.Sources.Skyrim);
        var monitor = Quests.BuildGuardMonitor(context.Mod, globals, main);
        Quests.BuildWardedMonitor(context.Mod);
        Quests.BuildSoulGooMonitor(context.Mod);
        Quests.BuildBondageMonitor(context.Mod);
        BondageCombat.Build(context.Mod);
        WardedMenu.Build(context.Mod);

        var manual = ManualSource.Load(context.Options.CkSource);
        ManualSource.Apply(context.Mod, manual);
        var nicole = context.Mod.Npcs.Single(npc => npc.FormKey == FormIds.Nicole);
        Npcs.BuildVoiceType(context.Mod);
        Npcs.ApplyProfile(context.Mod, context.Sources.Skyrim, nicole);
        Npcs.BuildEmptyOutfit(context.Mod);
        Dialogue.Build(context.Mod, context.Sources.Skyrim, monitor, main, evolution, pureGoo, pureGooSuit, trapped, nicole, globals.VisibleDd, globals.BraRecipeUnlocked);

        VoiceMoods.Apply(context.Mod, VerifyPaths.RepoRoot());

        var refs = ManualSource.ResolveRequiredRefs(context.Mod);
        ManualSource.InjectBindings(context.Mod, main);
        Quests.BindShackRefs(main, evolution, pureGoo, pureGooSuit, trapped, refs.JournalRef, refs.NicoleRef);

        // TES4's record FormID is always 0.  ModHeader.FormID is not the next
        // form ID; setting it to 0x80E made CK report a header/form-count mismatch.
        context.Mod.ModHeader.FormID = 0;
        var nextFormId = ManualSource.NextFormId(manual, context.Mod);
        ((IMod)context.Mod).NextFormID = nextFormId;
        return new BuildResult(context.Mod, nextFormId);
    }
}
