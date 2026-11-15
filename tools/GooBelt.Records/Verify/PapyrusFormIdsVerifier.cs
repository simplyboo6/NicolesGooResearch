using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using System.Text;

namespace GooBelt.Records;

/// <summary>Fails when Scripts/Source/GooBelt_FormIds.psc is stale or exports an ID the generated mod lacks.</summary>
internal static class PapyrusFormIdsVerifier
{
    public static void Verify(VerificationContext context, string repoRoot)
    {
        var path = Path.Combine(repoRoot, PapyrusFormIds.RelativePath);
        var committed = File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : null;
        context.Check(
            $"{PapyrusFormIds.RelativePath} matches Papyrus/PapyrusFormIds.cs "
            + "(fix: dotnet run --project tools/GooBelt.Records -- --write-papyrus-ids)",
            committed == PapyrusFormIds.Render());

        var existing = context.Mod.EnumerateMajorRecords().Select(record => record.FormKey).ToHashSet();
        foreach (var key in PapyrusFormIds.AllKeys().Where(key => key.ModKey == GameForms.GooBelt).Distinct())
        {
            context.Check($"Papyrus-exported {key} exists in the generated mod", existing.Contains(key));
        }
    }
}
