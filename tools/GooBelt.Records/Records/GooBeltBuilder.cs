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
    public required string DeviousIntegrationSource { get; init; }
    public required string DeviousAssetsSource { get; init; }
    public required string CkSource { get; init; }

    public static BuildOptions FromEnvironment()
    {
        var ckSource = Environment.GetEnvironmentVariable("GOOBELT_CK_SOURCE");
        return new BuildOptions
        {
            SkyrimSource = Path.GetFullPath(GameForms.SkyrimSource),
            DeviousExpansionSource = Path.GetFullPath(GameForms.DeviousExpansionSource),
            DeviousIntegrationSource = Path.GetFullPath(GameForms.DeviousIntegrationSource),
            DeviousAssetsSource = Path.GetFullPath(GameForms.DeviousAssetsSource),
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
        _expansion = Load(
            options.DeviousExpansionSource,
            "DD Expansion source not found: {0}. " +
            "Run tools/bootstrap-deps.sh to fetch the pinned DeviousDevicesNG checkout.");
        _integration = Load(options.DeviousIntegrationSource,
            "DD Integration source not found: {0}. Run tools/bootstrap-deps.sh --refresh.");
        _assets = Load(options.DeviousAssetsSource,
            "DD Assets source not found: {0}. Run tools/bootstrap-deps.sh --refresh.");
    }

    private readonly SkyrimMod _expansion;
    private readonly SkyrimMod _integration;
    private readonly SkyrimMod _assets;

    public SkyrimMod Skyrim { get; }

    // An inventory ARMO of DD Expansion, read at build time for its world model; never linked.
    public Armor ExpansionArmor(FormKey key) => _expansion.Armors.Single(armor => armor.FormKey == key);
    // An ArmorAddon of DD Expansion, read at build time to be copied; never linked.
    public ArmorAddon ExpansionArmature(FormKey key) => _expansion.ArmorAddons.Single(addon => addon.FormKey == key);
    public Armor IntegrationArmor(FormKey key) => _integration.Armors.Single(armor => armor.FormKey == key);
    public Armor AssetsArmor(FormKey key) => _assets.Armors.Single(armor => armor.FormKey == key);
    // An ArmorAddon of DD Assets, read at build time to be copied; never linked.
    public ArmorAddon AssetsArmature(FormKey key) => _assets.ArmorAddons.Single(addon => addon.FormKey == key);

    private static SkyrimMod Load(string path, string errorFormat)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(string.Format(errorFormat, path));
        }

        return SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE);
    }
}

internal static class GooBeltBuilder
{
    public static BuildResult Build()
    {
        var options = BuildOptions.FromEnvironment();
        var sources = new SourceMods(options);
        var mod = new SkyrimMod(GameForms.GooBelt, SkyrimRelease.SkyrimSE);

        Items.BuildKeywords(mod);
        Items.BuildSoulKey(mod);
        var belts = Items.BuildBelts(mod, sources);
        var bra = Items.BuildGooSteelBra(mod, sources);
        Quests.BuildInitQuest(mod, FormIds.RemovalToken);
        var globals = Quests.BuildGlobals(mod);
        Items.BuildBeltRecipe(mod, belts.GooResistantInventory);
        Items.BuildBraRecipe(mod, bra.Inventory);
        Items.BuildLatexAssets(mod, sources.ExpansionArmature(GameForms.BeltLatexBlackArmature), belts);
        Items.BuildBraLatexAssets(mod, sources.ExpansionArmature(GameForms.BraLatexBlackArmature), bra);
        Items.BuildWardedSet(mod, sources);
        Items.BuildAutonomousBelt(mod, sources);
        Items.BuildAutonomousPetSuit(mod, sources);
        Items.BuildAutonomousPetMark(mod);
        Items.BuildSoulGooHoodArmatures(mod, sources);
        Items.BuildSoulGooSet(mod, sources);
        Items.BuildArmouredSoulGoo(mod, sources);
        Items.BuildSoulGooRestraints(mod, sources);
        Items.BuildBondageColours(mod, sources);
        Items.BuildBondageGags(mod, sources);
        Items.BuildNicoleDevices(mod);
        Items.BuildNicoleRing(mod);
        Items.BuildImplant(mod);
        Items.BuildWardedRecipes(mod);
        Items.BuildSoulGooBeltRecipe(mod);
        Items.BuildSoulGooBeltColourRecipes(mod);
        Items.BuildArmouredSoulGooRecipes(mod);
        Items.BuildJournal(mod);
        Factions.BuildNicoleHouseFaction(mod);
        var main = Quests.BuildMainQuest(mod, belts);
        var evolution = Quests.BuildEvolutionQuest(mod, globals);
        var pureGoo = Quests.BuildPureGooBeltQuest(mod, globals);
        var suitState = PureGooSuit.BuildCompanionState(mod);
        var (suitFollow, suitWait) = PureGooSuit.BuildPackages(mod, sources.Skyrim);
        var pureGooSuit = PureGooSuit.BuildQuest(mod, suitState, suitFollow, suitWait);
        var dwemer = DwemerControl.BuildRecords(mod, sources);
        var trapped = Quests.BuildTrappedInWardsQuest(mod);
        Evolution.BuildAnalysisSpell(mod, sources.Skyrim);
        ConjureEffect.Build(mod, sources.Skyrim);
        var monitor = Quests.BuildGuardMonitor(mod, globals, main);
        Quests.BuildWardedMonitor(mod);
        Quests.BuildSoulGooMonitor(mod);
        Quests.BuildBondageMonitor(mod);
        BondageCombat.Build(mod);
        WardedMenu.Build(mod);
        ImplantMenu.Build(mod);
        AutonomousMaster.Build(mod);
        Mcm.Build(mod);
        NicoleControlsMenu.Build(mod);

        var manual = ManualSource.Load(options.CkSource);
        ManualSource.Apply(mod, manual);
        var nicole = mod.Npcs.Single(npc => npc.FormKey == FormIds.Nicole);
        Npcs.BuildVoiceType(mod);
        Npcs.ApplyProfile(mod, sources.Skyrim, nicole);
        Npcs.BuildEmptyOutfit(mod);
        Dialogue.Build(mod, sources.Skyrim, monitor, main, evolution, pureGoo, pureGooSuit, trapped, nicole, globals.VisibleDd, globals.BraRecipeUnlocked);
        Dialogue.BuildDwemerControl(mod, dwemer.Manager, dwemer.Visible, nicole);

        VoiceMoods.Apply(mod, VerifyPaths.RepoRoot());

        var refs = ManualSource.ResolveRequiredRefs(mod);
        ManualSource.InjectBindings(mod, main);
        Quests.BindShackRefs(main, evolution, pureGoo, pureGooSuit, trapped, dwemer.Visible, refs.JournalRef, refs.NicoleRef);

        // TES4's record FormID is always 0.  ModHeader.FormID is not the next
        // form ID; setting it to 0x80E made CK report a header/form-count mismatch.
        mod.ModHeader.FormID = 0;
        var nextFormId = ManualSource.NextFormId(manual, mod);
        ((IMod)mod).NextFormID = nextFormId;
        return new BuildResult(mod, nextFormId);
    }
}
