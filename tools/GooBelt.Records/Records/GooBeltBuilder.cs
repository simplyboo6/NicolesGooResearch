using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal sealed record BuildResult(SkyrimMod Mod, uint? DonorRecordCount);

internal sealed class BuildOptions
{
    public required string SkyrimSource { get; init; }
    public required string DeviousExpansionSource { get; init; }
    public string? CkSource { get; init; }

    public static BuildOptions FromEnvironment()
    {
        var ckSource = Environment.GetEnvironmentVariable("GOOBELT_CK_SOURCE");
        return new BuildOptions
        {
            SkyrimSource = Path.GetFullPath(GameForms.SkyrimSource),
            DeviousExpansionSource = Path.GetFullPath(GameForms.DeviousExpansionSource),
            CkSource = string.IsNullOrWhiteSpace(ckSource) ? null : Path.GetFullPath(ckSource),
        };
    }
}

internal sealed class SourceMods
{
    public SourceMods(BuildOptions options)
    {
        Skyrim = Load(
            options.SkyrimSource,
            "Skyrim.esm not found for static shack placement: {0}. " +
            "Set GOOBELT_SKYRIM_SOURCE to the game's Data/Skyrim.esm.");
        var expansion = Load(options.DeviousExpansionSource, "DD Expansion source not found: {0}");
        DeviousExpansionArmature = expansion.ArmorAddons.Single(addon => addon.FormKey == GameForms.BeltLatexBlackArmature);
    }

    public SkyrimMod Skyrim { get; }
    public ArmorAddon DeviousExpansionArmature { get; }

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
        var belts = Items.BuildBelts(context.Mod, keywords, soulKey);
        Quests.BuildInitQuest(context.Mod, keywords.RemovalToken.FormKey);
        var globals = Quests.BuildGlobals(context.Mod);
        Items.BuildBeltRecipe(context.Mod, belts.GooResistantInventory);
        Items.BuildLatexAssets(context.Mod, context.Sources.DeviousExpansionArmature, belts);
        var journal = Items.BuildJournal(context.Mod);
        var nicole = Npcs.BuildNicole(context.Mod);
        var main = Quests.BuildMainQuest(context.Mod, belts, soulKey);
        var monitor = Quests.BuildGuardMonitor(context.Mod, globals, main);
        var shack = World.BuildStaticShack(context.Mod, context.Sources.Skyrim, journal, nicole, main, belts);
        Quests.BindShackRefs(main, shack);
        Dialogue.Build(context.Mod, monitor, main, nicole, globals.VisibleDd);
        Npcs.BuildProfile(context.Mod, context.Sources.Skyrim, nicole);

        // TES4's record FormID is always 0.  ModHeader.FormID is not the next
        // form ID; setting it to 0x80E made CK report a header/form-count mismatch.
        context.Mod.ModHeader.FormID = 0;
        uint? donorRecordCount = null;
        if (context.Options.CkSource is not null)
        {
            donorRecordCount = CkMerge.Apply(context.Mod, context.Options.CkSource);
        }

        // Leave HEDR.NumRecords to Mutagen's writer; HeaderFix restores the
        // CK-saved count when a donor is present, otherwise adds TES4.
        ((IMod)context.Mod).NextFormID = FormIds.NextFree;
        return new BuildResult(context.Mod, donorRecordCount);
    }
}
