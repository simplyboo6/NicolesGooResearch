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

        var codeRecords = records
            .Where(record => record.FormKey.ModKey == GameForms.GooBelt)
            .Where(record => ManualIds.IsCodeOwnedId(record.FormKey.ID))
            .ToList();
        var duplicateEditorIds = codeRecords
            .Where(record => record.EditorID is not null)
            .GroupBy(record => record.EditorID!, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();
        context.Check("code-owned EditorIDs are unique", duplicateEditorIds.Count == 0);
        foreach (var editorId in duplicateEditorIds)
        {
            context.Check($"code-owned EditorID {editorId} is used by more than one record", false);
        }

        var generatedCounts = records
            .GroupBy(record => record.FormKey)
            .ToDictionary(group => group.Key, group => group.Count());
        var notGenerated = FormIds.All
            .Where(key => !generatedCounts.TryGetValue(key, out var count) || count != 1)
            .ToList();
        context.Check("every FormIds entry is generated exactly once", notGenerated.Count == 0);
        foreach (var key in notGenerated)
        {
            context.Check($"FormIds entry {key} is not generated exactly once", false);
        }

        var declared = FormIds.All.ToHashSet();
        var undeclared = codeRecords
            .Where(record => !declared.Contains(record.FormKey))
            .Select(record => record.EditorID)
            .ToList();
        context.Check("code-owned FormIDs are declared in FormIds", undeclared.Count == 0);
        foreach (var editorId in undeclared)
        {
            context.Check($"code-owned FormID not declared in FormIds for {editorId}", false);
        }

        var duplicateDeclared = FormIds.All
            .GroupBy(key => key)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();
        context.Check("FormIds declares each FormID once", duplicateDeclared.Count == 0);
        foreach (var duplicate in duplicateDeclared)
        {
            context.Check($"FormIds declares {duplicate} more than once", false);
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

        foreach (var (editorId, expectedKey) in new[]
        {
            (ManualIds.JournalRefEditorId, ManualIds.JournalRef),
            (ManualIds.NicoleRefEditorId, ManualIds.NicoleRef),
        })
        {
            context.Check(
                $"manual FormID persisted for {editorId}",
                namedRecords.TryGetValue(editorId, out var matches)
                && matches.Count == 1
                && matches[0].FormKey == expectedKey);
        }

        var nextFormId = ((IModGetter)mod).NextFormID;
        var maxUsed = records
            .Where(record => record.FormKey.ModKey == GameForms.GooBelt)
            .Select(record => record.FormKey.ID & 0x00FFFFFFu)
            .Aggregate(0u, Math.Max);
        context.Check("NextFormID is above every used FormID", nextFormId > maxUsed);
        context.Check("NextFormID reserves the manual range", nextFormId >= ManualIds.NewRecordStart);
    }
}
