using System.Text;

namespace GooBelt.Records;

/// <summary>Fails when native/src/ArmoredPairs.generated.h is stale.</summary>
internal static class NativePairsVerifier
{
    public static void Verify(VerificationContext context, string repoRoot)
    {
        var path = Path.Combine(repoRoot, ArmoredPairsHeader.RelativePath);
        var committed = File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : null;
        context.Check(
            $"{ArmoredPairsHeader.RelativePath} matches Native/ArmoredPairsHeader.cs "
            + "(fix: dotnet run --project tools/GooBelt.Records -- --write-native-pairs)",
            committed == ArmoredPairsHeader.Render());

        var existing = context.Mod.Armors.Select(armor => armor.FormKey).ToHashSet();
        var pairs = ArmoredPairsHeader.Pairs().ToList();
        context.Check("the native pair table has 24 pairs", pairs.Count == 24);
        foreach (var (name, inventory, rendered) in pairs)
        {
            context.Check($"{name}: both native pair records exist in the generated mod",
                existing.Contains(new Mutagen.Bethesda.Plugins.FormKey(GameForms.GooBelt, inventory))
                && existing.Contains(new Mutagen.Bethesda.Plugins.FormKey(GameForms.GooBelt, rendered)));
        }
    }
}
