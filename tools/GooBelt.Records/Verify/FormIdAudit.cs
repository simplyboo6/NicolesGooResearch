using Mutagen.Bethesda.Plugins;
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

        var reusedRetired = records
            .Where(record => record.FormKey.ModKey == GameForms.GooBelt && FormIds.RetiredIds.Contains(record.FormKey.ID))
            .Select(record => record.EditorID ?? record.FormKey.ToString())
            .ToList();
        context.Check("no record uses a retired FormID", reusedRetired.Count == 0);
        foreach (var name in reusedRetired)
        {
            context.Check($"record {name} uses a retired FormID", false);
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

        VerifyDerivedIds(context);

        var nextFormId = ((IModGetter)mod).NextFormID;
        var maxUsed = records
            .Where(record => record.FormKey.ModKey == GameForms.GooBelt)
            .Select(record => record.FormKey.ID & 0x00FFFFFFu)
            .Aggregate(0u, Math.Max);
        context.Check("NextFormID is above every used FormID", nextFormId > maxUsed);
        context.Check("NextFormID reserves the manual range", nextFormId >= ManualIds.NewRecordStart);
    }

    // FormIDs derived from enum order and strides (Data/FormIds.cs) are pinned to literals: the generator and the audit above
    // would agree with each other after a reorder or an inserted member, but saves and the scripts' form lookups would not.
    private static void VerifyDerivedIds(VerificationContext context)
    {
        context.Check("ArmourClass has 2 members (ArmouredIndex stride)", Enum.GetValues<ArmourClass>().Length == 2);
        context.Check("ArmourColour has 3 members (ArmouredIndex and BondageColourIndex stride)", Enum.GetValues<ArmourColour>().Length == 3);
        context.Check("ArmourPiece has 4 members (ArmouredIndex stride)", Enum.GetValues<ArmourPiece>().Length == 4);
        context.Check("BondageKind has 3 members (BondageColourIndex stride)", Enum.GetValues<BondageKind>().Length == 3);
        context.Check("NicolePiece has 29 members (0x000971-0x00098A, then 0x000A86-0x000A89, then 0x000AC2-0x000AD3, then the gags 0x000AD6-0x000ADB, then the Red and White belts 0x000ADC-0x000ADF)", Enum.GetValues<NicolePiece>().Length == 29);

        var pins = new (string Label, FormKey Actual, uint Expected)[]
        {
            ("Heavy Black Catsuit inventory", FormIds.ArmouredInventory(ArmourClass.Heavy, ArmourColour.Black, ArmourPiece.Catsuit), 0x0008C0),
            ("Heavy Black Catsuit rendered", FormIds.ArmouredRendered(ArmourClass.Heavy, ArmourColour.Black, ArmourPiece.Catsuit), 0x0008C1),
            ("Light Red Gloves inventory", FormIds.ArmouredInventory(ArmourClass.Light, ArmourColour.Red, ArmourPiece.Gloves), 0x0008E2),
            ("Light Red Gloves rendered", FormIds.ArmouredRendered(ArmourClass.Light, ArmourColour.Red, ArmourPiece.Gloves), 0x0008E3),
            ("Light White Hood inventory", FormIds.ArmouredInventory(ArmourClass.Light, ArmourColour.White, ArmourPiece.Hood), 0x0008EE),
            ("Light White Hood rendered", FormIds.ArmouredRendered(ArmourClass.Light, ArmourColour.White, ArmourPiece.Hood), 0x0008EF),
            ("Red Armbinder inventory", FormIds.BondageColourInventory(ArmourColour.Red, BondageKind.Armbinder), 0x0008F4),
            ("Red Armbinder rendered", FormIds.BondageColourRendered(ArmourColour.Red, BondageKind.Armbinder), 0x0008F5),
            ("White Butterfly inventory", FormIds.BondageColourInventory(ArmourColour.White, BondageKind.Butterfly), 0x0008FE),
            ("White Butterfly rendered", FormIds.BondageColourRendered(ArmourColour.White, BondageKind.Butterfly), 0x0008FF),
            ("Nicole GooSteelBelt inventory", FormIds.NicoleInventory(NicolePiece.GooSteelBelt), 0x000971),
            ("Nicole GooSteelBelt rendered", FormIds.NicoleRendered(NicolePiece.GooSteelBelt), 0x000972),
            ("Nicole RedBoots inventory", FormIds.NicoleInventory(NicolePiece.RedBoots), 0x000989),
            ("Nicole RedBoots rendered", FormIds.NicoleRendered(NicolePiece.RedBoots), 0x00098A),
            ("Nicole SoulGooBelt inventory", FormIds.NicoleInventory(NicolePiece.SoulGooBelt), 0x000A86),
            ("Nicole SoulGooBelt rendered", FormIds.NicoleRendered(NicolePiece.SoulGooBelt), 0x000A87),
            ("Nicole GooSteelBra inventory", FormIds.NicoleInventory(NicolePiece.GooSteelBra), 0x000A88),
            ("Nicole GooSteelBra rendered", FormIds.NicoleRendered(NicolePiece.GooSteelBra), 0x000A89),
            ("Nicole LightBlackCatsuit inventory", FormIds.NicoleInventory(NicolePiece.LightBlackCatsuit), 0x000AC2),
            ("Nicole LightRedHood rendered", FormIds.NicoleRendered(NicolePiece.LightRedHood), 0x000AD3),
            ("Nicole BlackGag inventory", FormIds.NicoleInventory(NicolePiece.BlackGag), 0x000AD6),
            ("Nicole BlackGag rendered", FormIds.NicoleRendered(NicolePiece.BlackGag), 0x000AD7),
            ("Nicole WhiteGag inventory", FormIds.NicoleInventory(NicolePiece.WhiteGag), 0x000ADA),
            ("Nicole WhiteGag rendered", FormIds.NicoleRendered(NicolePiece.WhiteGag), 0x000ADB),
            ("Nicole SoulGooBeltRed inventory", FormIds.NicoleInventory(NicolePiece.SoulGooBeltRed), 0x000ADC),
            ("Nicole SoulGooBeltRed rendered", FormIds.NicoleRendered(NicolePiece.SoulGooBeltRed), 0x000ADD),
            ("Nicole SoulGooBeltWhite inventory", FormIds.NicoleInventory(NicolePiece.SoulGooBeltWhite), 0x000ADE),
            ("Nicole SoulGooBeltWhite rendered", FormIds.NicoleRendered(NicolePiece.SoulGooBeltWhite), 0x000ADF),
            ("Bondage gag list", FormIds.BondageGagsList, 0x000AF0),
            ("Controls Suit menu", FormIds.ControlsSuitMsg, 0x000AD4),
            ("Controls Color menu", FormIds.ControlsColorMsg, 0x000AD5),
        };
        foreach (var (label, actual, expected) in pins)
        {
            context.Check($"pinned FormID: {label} is {expected:X6}", actual == new FormKey(GameForms.GooBelt, expected));
        }
    }
}
