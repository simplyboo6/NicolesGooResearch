using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The optional "GooBelt - KS Hair.esp": a records-only patch whose single record overrides Nicole with the KS Hairdos hair
// "0Nomi" in place of her vanilla hair. KS Hairdo's.esp is never read: the hair is referenced by FormKey only.
internal static class KsHairPatch
{
    public static string PathBeside(string mainPluginPath) =>
        Path.Combine(Path.GetDirectoryName(Path.GetFullPath(mainPluginPath)) ?? string.Empty, GameForms.KsHairPatch.FileName);

    // The only appearance change the patch makes. Shared with the verifier so it compares against the same swap.
    public static void SwapHair(INpc nicole)
    {
        var matches = nicole.HeadParts
            .Select((part, index) => (part, index))
            .Where(entry => entry.part.FormKey == GameForms.NicoleVanillaHair)
            .ToList();
        if (matches.Count != 1)
        {
            throw new InvalidOperationException(
                $"Nicole has {matches.Count} head parts equal to {GameForms.NicoleVanillaHair}, expected exactly 1");
        }

        nicole.HeadParts[matches[0].index] = new FormLink<IHeadPartGetter>(GameForms.NicoleKsHair);
    }

    // Builds the patch from the main plugin as written to disk (after its header fixes), so it reflects exactly what ships.
    public static void Write(string mainPluginPath)
    {
        var main = SkyrimMod.CreateFromBinary(mainPluginPath, SkyrimRelease.SkyrimSE);
        var builtNicole = main.Npcs.SingleOrDefault(npc => npc.FormKey == FormIds.Nicole)
            ?? throw new InvalidOperationException($"Nicole ({FormIds.Nicole}) is missing from {mainPluginPath}");

        var patch = new SkyrimMod(GameForms.KsHairPatch, SkyrimRelease.SkyrimSE);
        var nicole = patch.Npcs.GetOrAddAsOverride(builtNicole);
        SwapHair(nicole);

        // Stub mods give Mutagen the master order: the shared masters, then the main plugin, then KS Hairdos (last two in the file).
        var loadOrder = new LoadOrder<IModListingGetter<ISkyrimModGetter>>();
        foreach (var master in GameForms.Masters.Append(GameForms.GooBelt).Append(GameForms.KsHairdos))
        {
            loadOrder.Add(new ModListing<ISkyrimModGetter>(master, new SkyrimMod(master, SkyrimRelease.SkyrimSE), true, string.Empty));
        }

        var path = PathBeside(mainPluginPath);
        patch.BeginWrite.ToPath(path).WithLoadOrder(loadOrder).Write();
        // A records-only override adds no FormIDs, so HEDR.NextObjectID needs no fix; the record count is cheap to keep honest.
        HeaderFix.FixRecordCount(path);
    }
}
