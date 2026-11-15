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

        var codeRecords = records
            .Where(record => record.FormKey.ModKey == GameForms.GooBelt)
            .Where(record => ManualIds.IsCodeOwnedId(record.FormKey.ID))
            .ToList();
        var codeEditorIds = codeRecords
            .Where(record => record.EditorID is not null)
            .Select(record => record.EditorID!)
            .Distinct(StringComparer.Ordinal)
            .ToList();
        context.Check("FormID manifest covers every code-owned record", codeEditorIds.Count == FormIdManifest.Expected.Count);
        foreach (var editorId in codeEditorIds.Where(editorId => !FormIdManifest.Expected.ContainsKey(editorId)))
        {
            context.Check($"FormID manifest missing {editorId}", false);
        }

        var outOfRange = codeRecords
            .Where(record => !IsDeclaredFormId(record.FormKey.ID))
            .Select(record => record.EditorID)
            .ToList();
        context.Check("code-owned FormIDs are in declared ranges", outOfRange.Count == 0);
        foreach (var editorId in outOfRange)
        {
            context.Check($"code-owned FormID out of range for {editorId}", false);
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

    private static bool IsDeclaredFormId(uint id) =>
        id is >= FormIds.GooSteelStart and <= FormIds.GooSteelEnd
        || id is >= FormIds.GooProtectionStart and <= FormIds.GooProtectionEnd
        || id is >= FormIds.EvolutionStart and <= FormIds.EvolutionEnd
        || id is >= FormIds.SoulGooStart and <= FormIds.SoulGooEnd
        || id is >= FormIds.WardedMenuStart and <= FormIds.WardedMenuEnd
        || id is >= FormIds.BondageStart and <= FormIds.BondageEnd
        || id is >= FormIds.ArmouredStart and <= FormIds.ArmouredEnd
        || id is >= FormIds.BondageColourStart and <= FormIds.BondageColourEnd
        || id is >= FormIds.PureGooStart and <= FormIds.PureGooEnd
        || id is >= FormIds.HoodArmatureStart and <= FormIds.HoodArmatureEnd
        || id is >= FormIds.GagSpeakStart and <= FormIds.GagSpeakEnd
        || id == FormIds.NicoleClass.ID
        || id == FormIds.NicoleCombatStyle.ID;
}
