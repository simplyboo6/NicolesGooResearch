using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

/// <summary>
/// The one-off commands that repair or recreate the tracked CK-authored plugin (<see cref="ManualSource"/>). The build itself only
/// loads it; these are run by hand (see assets/ck/README.md).
/// </summary>
internal static class ManualSourceRepair
{
    public static void Bootstrap(string fullPluginPath, string outputPath)
    {
        if (!File.Exists(fullPluginPath))
        {
            throw new FileNotFoundException($"Baseline plugin not found: {fullPluginPath}", fullPluginPath);
        }

        var full = SkyrimMod.CreateFromBinary(fullPluginPath, SkyrimRelease.SkyrimSE);
        var source = new SkyrimMod(GameForms.GooBelt, SkyrimRelease.SkyrimSE);
        foreach (var world in full.Worldspaces)
        {
            source.Worldspaces.Add(world.DeepCopy());
        }

        // Copy every manual interior cell; the source validation allows only the house interior,
        // so a baseline with extra cell overrides fails loudly instead of being carried over.
        foreach (var cell in ManualSource.AllCells(full).Where(cell => cell.Flags.HasFlag(Cell.Flag.IsInteriorCell)))
        {
            source.Cells.AddInteriorCell(cell.DeepCopy());
        }

        StripCodeVmads(source);

        var npc = full.Npcs.Single(record => record.FormKey == FormIds.Nicole).DeepCopy();
        // CK needs the stub to be valid without the code-owned class/combat-style records.
        npc.Class = new FormLink<IClassGetter>(GameForms.NicoleClassSource);
        npc.CombatStyle = new FormLinkNullable<ICombatStyleGetter>(GameForms.NicoleCombatStyleSource);
        source.Npcs.Add(npc);
        source.Books.Add(full.Books.Single(record => record.FormKey == FormIds.Journal).DeepCopy());
        // The house location is authored in the source, so recovery bootstrap must carry it
        // (the cell record's location link points at this FormKey).
        foreach (var location in full.Locations)
        {
            source.Locations.Add(location.DeepCopy());
        }

        Factions.BuildNicoleHouseFaction(source);

        source.ModHeader.FormID = 0;
        source.ModHeader.Stats.Version = 1.71f;
        var maxLocalId = source.EnumerateMajorRecords()
            .Where(record => record.FormKey.ModKey == GameForms.GooBelt)
            .Select(record => record.FormKey.ID)
            .Aggregate(0u, Math.Max);
        var nextFormId = Math.Max(ManualIds.NewRecordStart, maxLocalId + 1u);
        ((IMod)source).NextFormID = nextFormId;
        ManualSource.Write(source, [GameForms.Skyrim], outputPath);
        HeaderFix.FixRecordCount(outputPath);
        HeaderFix.FixNextFormId(outputPath, nextFormId);

        var written = SkyrimMod.CreateFromBinary(outputPath, SkyrimRelease.SkyrimSE);
        ManualSource.Validate(written);
    }

    /// <summary>
    /// Adds code-owned stubs that CK must see but Mutagen generates. Existing manual edits are
    /// preserved; only a missing stub is inserted.
    /// </summary>
    public static void EnsureStubs(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Manual CK source not found: {path}", path);
        }

        var source = SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE);
        var records = source.EnumerateMajorRecords().ToList();

        var factionStubs = records
            .Where(record => record.EditorID == Factions.NicoleHouseEditorId)
            .ToList();
        if (factionStubs.Count > 1)
        {
            throw new InvalidDataException(
                $"Manual source has {factionStubs.Count} records with EditorID {Factions.NicoleHouseEditorId}; keep exactly one.");
        }

        if (factionStubs.Count == 1 && factionStubs[0].FormKey != FormIds.NicoleHouseFaction)
        {
            throw new InvalidDataException(
                $"{Factions.NicoleHouseEditorId} must be moved/renumbered to {FormIds.NicoleHouseFaction}; found {factionStubs[0].FormKey}.");
        }

        var factionStub = factionStubs.Count == 1 ? factionStubs[0] as Faction : null;
        if (factionStubs.Count == 1 && factionStub is null)
        {
            throw new InvalidDataException(
                $"{Factions.NicoleHouseEditorId} must be a faction record.");
        }

        if (factionStubs.Count == 0)
        {
            var occupant = records.FirstOrDefault(record => record.FormKey == FormIds.NicoleHouseFaction);
            if (occupant is not null)
            {
                throw new InvalidDataException(
                    $"{FormIds.NicoleHouseFaction} is occupied by another record ({occupant.EditorID ?? "<no EditorID>"}); expected {Factions.NicoleHouseEditorId}.");
            }
        }

        var nextFormId = NextFormId(source, records);

        var changed = false;
        if (factionStub is null)
        {
            Factions.BuildNicoleHouseFaction(source);
            changed = true;
        }
        else if (!factionStub.Flags.HasFlag(Factions.NicoleHouseOwnerFlag))
        {
            factionStub.Flags |= Factions.NicoleHouseOwnerFlag;
            changed = true;
        }

        if (!changed)
        {
            // The correct stub already exists: validate the file as-is without rewriting it, so
            // manual edits and header values are left untouched.
            ManualSource.Validate(source);
            return;
        }

        // Validate the candidate before writing so a rejected source is never mutated on disk.
        ((IMod)source).NextFormID = nextFormId;
        ManualSource.Validate(source);

        SaveValidated(source, path, nextFormId);
    }

    /// <summary>
    /// Removes saved interior cell overrides that are not the house interior. A CK smoke-open
    /// test saves an override of a vanilla test cell, and the source validator rejects it. This
    /// keeps a cleanup step from needing another trip through CK.
    /// </summary>
    public static void PruneTestOverrides(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Manual CK source not found: {path}", path);
        }

        var source = SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE);
        var removed = new List<string>();
        foreach (var block in source.Cells.ToList())
        {
            foreach (var subBlock in block.SubBlocks.ToList())
            {
                foreach (var cell in subBlock.Cells.ToList())
                {
                    if (!cell.Flags.HasFlag(Cell.Flag.IsInteriorCell)
                        || cell.EditorID == ManualIds.HouseInteriorEditorId)
                    {
                        continue;
                    }

                    subBlock.Cells.Remove(cell);
                    removed.Add(cell.EditorID ?? cell.FormKey.ToString());
                }

                if (subBlock.Cells.Count == 0)
                {
                    block.SubBlocks.Remove(subBlock);
                }
            }

            if (block.SubBlocks.Count == 0)
            {
                source.Cells.Remove(block);
            }
        }

        if (removed.Count == 0)
        {
            ManualSource.Validate(source);
            Console.WriteLine("No unexpected interior overrides found.");
            return;
        }

        var nextFormId = NextFormId(source, source.EnumerateMajorRecords());
        ((IMod)source).NextFormID = nextFormId;

        // Validate the candidate before writing so a rejected source is never mutated on disk.
        ManualSource.Validate(source);

        SaveValidated(source, path, nextFormId);

        foreach (var editorId in removed)
        {
            Console.WriteLine($"Removed source interior override: {editorId}");
        }
    }

    /// <summary>
    /// Binds the house location's marker reference to the source map marker, clears its map marker
    /// flags so it starts undiscovered, and removes a moved override of the vanilla XMarker it
    /// previously pointed at. The vanilla reference must stay in Skyrim.esm at its original
    /// placement; the source owns only the new marker ref.
    /// </summary>
    public static void RepairHouseMarker(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Manual CK source not found: {path}", path);
        }

        var source = SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE);
        var locations = source.Locations
            .Where(location => location.EditorID == Locations.NicoleHouseEditorId)
            .ToList();
        if (locations.Count != 1)
        {
            throw new InvalidDataException(
                $"Manual source must contain exactly one {Locations.NicoleHouseEditorId} location; found {locations.Count}.");
        }

        var mapMarkers = ManualSource.AllMutableCells(source)
            .SelectMany(cell => cell.Persistent)
            .OfType<PlacedObject>()
            .Where(reference => reference.EditorID == ManualIds.MapMarkerRefEditorId)
            .ToList();
        if (mapMarkers.Count != 1)
        {
            throw new InvalidDataException(
                $"Manual source must contain exactly one {ManualIds.MapMarkerRefEditorId} reference; found {mapMarkers.Count}.");
        }

        locations[0].WorldLocationMarkerRef =
            new FormLinkNullable<IPlacedSimpleGetter>(mapMarkers[0].FormKey);

        // No Visible or Can Travel To flag: like vanilla markers, it appears on the map and becomes
        // fast-travelable once the player discovers the location.
        var markerData = mapMarkers[0].MapMarker
            ?? throw new InvalidDataException($"{ManualIds.MapMarkerRefEditorId} has no map marker data.");
        markerData.Flags = 0;

        var vanillaXMarker = GameForms.VanillaXMarker;
        var removed = 0;
        foreach (var cell in ManualSource.AllMutableCells(source))
        {
            foreach (var reference in cell.Persistent
                .Where(reference => reference.FormKey == vanillaXMarker)
                .ToList())
            {
                cell.Persistent.Remove(reference);
                removed++;
            }
        }

        var nextFormId = NextFormId(source, source.EnumerateMajorRecords());
        ((IMod)source).NextFormID = nextFormId;

        ManualSource.Validate(source);

        SaveValidated(source, path, nextFormId);

        Console.WriteLine(
            $"Bound {Locations.NicoleHouseEditorId} marker to {ManualIds.MapMarkerRefEditorId}; set its map marker flags to none (starts undiscovered); removed {removed} vanilla XMarker override(s).");
    }

    // The next free FormID: above every local record and the source's own counter, and never inside the manual range.
    private static uint NextFormId(SkyrimMod source, IEnumerable<IMajorRecordGetter> records)
    {
        var maxLocalId = records
            .Where(record => record.FormKey.ModKey == GameForms.GooBelt)
            .Select(record => record.FormKey.ID)
            .Aggregate(0u, Math.Max);
        return Math.Max(
            ManualIds.NewRecordStart,
            Math.Max(((IModGetter)source).NextFormID, maxLocalId + 1u));
    }

    // Writes the repaired source over the original, fixes its header and re-validates what was written.
    private static void SaveValidated(SkyrimMod source, string path, uint nextFormId)
    {
        var masters = source.ModHeader.MasterReferences.Select(reference => reference.Master).ToList();
        ManualSource.Write(source, masters, path);
        HeaderFix.FixRecordCount(path);
        HeaderFix.FixNextFormId(path, nextFormId);
        ManualSource.Validate(SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE));
    }

    private static void StripCodeVmads(SkyrimMod mod)
    {
        foreach (var placed in ManualSource.AllMutableCells(mod).SelectMany(cell => cell.Persistent.Concat(cell.Temporary)))
        {
            if (placed.EditorID is not (ManualIds.JournalRefEditorId or ManualIds.NicoleRefEditorId))
            {
                continue;
            }

            switch (placed)
            {
                case PlacedObject obj:
                    obj.VirtualMachineAdapter = null;
                    break;
                case PlacedNpc npc:
                    npc.VirtualMachineAdapter = null;
                    break;
            }
        }
    }
}
