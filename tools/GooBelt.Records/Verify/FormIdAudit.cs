using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class FormIdAudit
{
    public static void Verify(VerificationContext context)
    {
        var mod = context.Mod;
        var records = mod.EnumerateMajorRecords().ToList();
        var namedRecords = records
            .Where(record => record.EditorID is not null)
            .GroupBy(record => record.EditorID!, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.ToList(), StringComparer.Ordinal);

        foreach (var (editorId, expectedId) in FormIdManifest.Expected)
        {
            context.Check(
                $"FormID persisted for {editorId}",
                namedRecords.TryGetValue(editorId, out var matches)
                && matches.Count == 1
                && matches[0].FormKey.ID == expectedId);
        }

        var ownedEditorIds = namedRecords.Keys
            .Where(editorId => editorId.StartsWith("GooBelt_", StringComparison.Ordinal) || editorId == "GooProtection")
            .ToList();
        context.Check("FormID manifest covers every owned record", ownedEditorIds.Count == FormIdManifest.Expected.Count);
        foreach (var editorId in ownedEditorIds.Where(editorId => !FormIdManifest.Expected.ContainsKey(editorId)))
        {
            context.Check($"FormID manifest missing {editorId}", false);
        }

        var outOfRange = ownedEditorIds
            .SelectMany(editorId => namedRecords[editorId])
            .Where(record => !IsDeclaredFormId(record.FormKey.ID))
            .Select(record => record.EditorID)
            .ToList();
        context.Check("owned FormIDs are in declared ranges", outOfRange.Count == 0);
        foreach (var editorId in outOfRange)
        {
            context.Check($"owned FormID out of range for {editorId}", false);
        }

        var duplicateFormKeys = records
            .GroupBy(record => record.FormKey)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();
        context.Check("FormKeys are unique", duplicateFormKeys.Count == 0);
        foreach (var duplicate in duplicateFormKeys)
        {
            context.Check($"duplicate FormKey {duplicate}", false);
        }

        context.Check("NextFormID is reserved correctly", ((IModGetter)mod).NextFormID == FormIds.NextFree);
    }

    private static bool IsDeclaredFormId(uint id) =>
        id is >= FormIds.Phase1Start and <= FormIds.Phase1End
        || id is >= FormIds.Phase2Start and <= FormIds.Phase2End
        || id == FormIds.NicoleClass.ID
        || id == FormIds.NicoleCombatStyle.ID;
}
