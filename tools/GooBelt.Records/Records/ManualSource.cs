using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

internal sealed record ManualRefs(FormKey JournalRef, FormKey NicoleRef);

/// <summary>
/// The tracked CK-authored plugin. It uses the same ModKey as the generated output so local
/// FormKeys resolve directly. The source carries the world scene and three code-visible stubs
/// (GooBelt_Nicole 0x811, GooBelt_Journal 0x810, GooBelt_NicoleHouseFaction 0x854). The build
/// copies the world scene and NPC, but skips the journal and faction stubs because Mutagen owns
/// those records.
/// </summary>
internal static class ManualSource
{
    public static SkyrimMod Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"Manual CK source not found: {path}. Run --bootstrap-source first.", path);
        }

        var source = SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE);
        Validate(source);
        return source;
    }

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
        foreach (var cell in AllCells(full).Where(cell => cell.Flags.HasFlag(Cell.Flag.IsInteriorCell)))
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
        Write(source, [GameForms.Skyrim], outputPath);
        HeaderFix.FixRecordCount(outputPath);
        HeaderFix.FixNextFormId(outputPath, nextFormId);

        var written = SkyrimMod.CreateFromBinary(outputPath, SkyrimRelease.SkyrimSE);
        Validate(written);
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

        var maxLocalId = records
            .Where(record => record.FormKey.ModKey == GameForms.GooBelt)
            .Select(record => record.FormKey.ID)
            .Aggregate(0u, Math.Max);
        var nextFormId = Math.Max(
            ManualIds.NewRecordStart,
            Math.Max(((IModGetter)source).NextFormID, maxLocalId + 1u));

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
            Validate(source);
            return;
        }

        // Validate the candidate before writing so a rejected source is never mutated on disk.
        ((IMod)source).NextFormID = nextFormId;
        Validate(source);

        var masters = source.ModHeader.MasterReferences.Select(reference => reference.Master).ToList();
        Write(source, masters, path);
        HeaderFix.FixRecordCount(path);
        HeaderFix.FixNextFormId(path, nextFormId);
        Validate(SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE));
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
            Validate(source);
            Console.WriteLine("No unexpected interior overrides found.");
            return;
        }

        var maxLocalId = source.EnumerateMajorRecords()
            .Where(record => record.FormKey.ModKey == GameForms.GooBelt)
            .Select(record => record.FormKey.ID)
            .Aggregate(0u, Math.Max);
        var nextFormId = Math.Max(
            ManualIds.NewRecordStart,
            Math.Max(((IModGetter)source).NextFormID, maxLocalId + 1u));
        ((IMod)source).NextFormID = nextFormId;

        // Validate the candidate before writing so a rejected source is never mutated on disk.
        Validate(source);

        var masters = source.ModHeader.MasterReferences.Select(reference => reference.Master).ToList();
        Write(source, masters, path);
        HeaderFix.FixRecordCount(path);
        HeaderFix.FixNextFormId(path, nextFormId);
        Validate(SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE));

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

        var mapMarkers = AllMutableCells(source)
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
        foreach (var cell in AllMutableCells(source))
        {
            foreach (var reference in cell.Persistent
                .Where(reference => reference.FormKey == vanillaXMarker)
                .ToList())
            {
                cell.Persistent.Remove(reference);
                removed++;
            }
        }

        var maxLocalId = source.EnumerateMajorRecords()
            .Where(record => record.FormKey.ModKey == GameForms.GooBelt)
            .Select(record => record.FormKey.ID)
            .Aggregate(0u, Math.Max);
        var nextFormId = Math.Max(
            ManualIds.NewRecordStart,
            Math.Max(((IModGetter)source).NextFormID, maxLocalId + 1u));
        ((IMod)source).NextFormID = nextFormId;

        Validate(source);

        var masters = source.ModHeader.MasterReferences.Select(reference => reference.Master).ToList();
        Write(source, masters, path);
        HeaderFix.FixRecordCount(path);
        HeaderFix.FixNextFormId(path, nextFormId);
        Validate(SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE));

        Console.WriteLine(
            $"Bound {Locations.NicoleHouseEditorId} marker to {ManualIds.MapMarkerRefEditorId}; set its map marker flags to none (starts undiscovered); removed {removed} vanilla XMarker override(s).");
    }

    public static void Apply(SkyrimMod target, SkyrimMod source)
    {
        Validate(source);
        foreach (var world in source.Worldspaces)
        {
            target.Worldspaces.Add(world.DeepCopy());
        }

        foreach (var cell in AllCells(source).Where(cell =>
                     cell.Flags.HasFlag(Cell.Flag.IsInteriorCell)
                     && cell.EditorID == ManualIds.HouseInteriorEditorId))
        {
            target.Cells.AddInteriorCell(cell.DeepCopy());
        }

        foreach (var record in source.EnumerateMajorRecords())
        {
            if (record is IWorldspaceGetter or ICellGetter or IPlacedGetter or ILandscapeGetter or INavigationMeshGetter)
            {
                continue;
            }

            // The journal and the house faction are generated by Mutagen; their source copies
            // exist only so CK can display and reference them.
            if (record.FormKey == FormIds.Journal || record.FormKey == FormIds.NicoleHouseFaction)
            {
                continue;
            }

            target.GetTopLevelGroup(record.GetType()).AddUntyped((IMajorRecord)record.DeepCopy());
        }
    }

    public static ManualRefs ResolveRequiredRefs(SkyrimMod mod)
    {
        var journal = FindSingle<IPlacedObjectGetter>(mod, ManualIds.JournalRefEditorId);
        var nicole = FindSingle<IPlacedNpcGetter>(mod, ManualIds.NicoleRefEditorId);
        if (journal.FormKey != ManualIds.JournalRef)
        {
            throw new InvalidDataException(
                $"{ManualIds.JournalRefEditorId} must keep FormID {ManualIds.JournalRef}; found {journal.FormKey}.");
        }

        if (nicole.FormKey != ManualIds.NicoleRef)
        {
            throw new InvalidDataException(
                $"{ManualIds.NicoleRefEditorId} must keep FormID {ManualIds.NicoleRef}; found {nicole.FormKey}.");
        }

        var cells = AllMutableCells(mod);
        var interior = cells.SingleOrDefault(cell =>
            cell.EditorID == ManualIds.HouseInteriorEditorId
            && cell.Flags.HasFlag(Cell.Flag.IsInteriorCell))
            ?? throw new InvalidDataException($"Manual source is missing the {ManualIds.HouseInteriorEditorId} interior cell.");
        if (!interior.Persistent.Any(refr => refr.FormKey == journal.FormKey)
            || !interior.Persistent.Any(refr => refr.FormKey == nicole.FormKey))
        {
            throw new InvalidDataException(
                $"Required {ManualIds.JournalRefEditorId}/{ManualIds.NicoleRefEditorId} refs must be persistent in {ManualIds.HouseInteriorEditorId}.");
        }

        if ((nicole.MajorRecordFlagsRaw & 0x800) == 0)
        {
            throw new InvalidDataException("GooBelt_NicoleRef must stay initially disabled.");
        }

        return new ManualRefs(journal.FormKey, nicole.FormKey);
    }

    public static void InjectBindings(SkyrimMod mod, Quest main)
    {
        var journal = FindMutable<PlacedObject>(mod, ManualIds.JournalRefEditorId);
        var journalAdapter = BuildHelpers.Adapter("GooBelt_JournalScript");
        journal.VirtualMachineAdapter = journalAdapter;
        var journalScript = journalAdapter.Scripts.Single(script => script.Name == "GooBelt_JournalScript");
        journalScript.Properties.Add(BuildHelpers.ObjectProperty("GooProtection", main.FormKey));

        var nicole = FindMutable<PlacedNpc>(mod, ManualIds.NicoleRefEditorId);
        var nicoleAdapter = BuildHelpers.Adapter("GooBelt_NicoleScript");
        nicole.VirtualMachineAdapter = nicoleAdapter;
        var nicoleScript = nicoleAdapter.Scripts.Single(script => script.Name == "GooBelt_NicoleScript");
        nicoleScript.Properties.Add(BuildHelpers.ObjectProperty("GooProtection", main.FormKey));
    }

    public static uint NextFormId(SkyrimMod source, SkyrimMod target) =>
        Math.Max(
            ((IModGetter)source).NextFormID,
            target.EnumerateMajorRecords()
                .Where(record => record.FormKey.ModKey == GameForms.GooBelt)
                .Select(record => record.FormKey.ID & 0x00FFFFFFu)
                .Aggregate(0u, Math.Max) + 1u);

    public static void Write(SkyrimMod mod, IEnumerable<ModKey> masters, string path)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (directory is not null)
        {
            Directory.CreateDirectory(directory);
        }

        if (!string.Equals(Path.GetFileName(path), mod.ModKey.FileName, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Manual source filename must match its ModKey ({mod.ModKey.FileName}): {path}");
        }

        var loadOrder = new LoadOrder<IModListingGetter<ISkyrimModGetter>>();
        foreach (var master in masters)
        {
            loadOrder.Add(new ModListing<ISkyrimModGetter>(
                master,
                new SkyrimMod(master, SkyrimRelease.SkyrimSE),
                true,
                string.Empty));
        }

        mod.BeginWrite.ToPath(path).WithLoadOrder(loadOrder).Write();
    }

    public static IReadOnlyList<ICellGetter> AllCells(SkyrimMod mod)
    {
        var cells = new Dictionary<FormKey, ICellGetter>();
        foreach (var world in mod.Worldspaces)
        {
            foreach (var cell in world.SubCells.SelectMany(block => block.Items).SelectMany(subBlock => subBlock.Items))
            {
                cells[cell.FormKey] = cell;
            }
        }

        foreach (var cell in mod.EnumerateMajorRecords<ICellGetter>())
        {
            cells[cell.FormKey] = cell;
        }

        return cells.Values.ToList();
    }

    public static IReadOnlyList<Cell> AllMutableCells(SkyrimMod mod)
    {
        var cells = new Dictionary<FormKey, Cell>();
        foreach (var world in mod.Worldspaces)
        {
            foreach (var cell in world.SubCells.SelectMany(block => block.Items).SelectMany(subBlock => subBlock.Items))
            {
                cells[cell.FormKey] = cell;
            }
        }

        foreach (var cell in mod.EnumerateMajorRecords<ICellGetter>().OfType<Cell>())
        {
            cells[cell.FormKey] = cell;
        }

        return cells.Values.ToList();
    }

    private static T FindSingle<T>(SkyrimMod mod, string editorId)
        where T : class, IPlacedGetter
    {
        var matches = AllCells(mod)
            .SelectMany(cell => cell.Persistent.Concat(cell.Temporary))
            .OfType<T>()
            .Where(reference => reference.EditorID == editorId)
            .GroupBy(reference => reference.FormKey)
            .Select(group => group.First())
            .ToList();
        return matches.Count switch
        {
            1 => matches[0],
            0 => throw new InvalidDataException($"Required manual reference {editorId} is missing."),
            _ => throw new InvalidDataException($"Required manual reference {editorId} appears {matches.Count} times."),
        };
    }

    private static T FindMutable<T>(SkyrimMod mod, string editorId)
        where T : class, IPlaced
    {
        var matches = AllMutableCells(mod)
            .SelectMany(cell => cell.Persistent.Concat(cell.Temporary))
            .OfType<T>()
            .Where(reference => reference.EditorID == editorId)
            .GroupBy(reference => reference.FormKey)
            .Select(group => group.First())
            .ToList();
        return matches.Count switch
        {
            1 => matches[0],
            0 => throw new InvalidDataException($"Required manual reference {editorId} is missing."),
            _ => throw new InvalidDataException($"Required manual reference {editorId} appears {matches.Count} times."),
        };
    }

    private static void StripCodeVmads(SkyrimMod mod)
    {
        foreach (var placed in AllMutableCells(mod).SelectMany(cell => cell.Persistent.Concat(cell.Temporary)))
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

    private static void Validate(SkyrimMod source)
    {
        if (source.ModKey != GameForms.GooBelt)
        {
            throw new InvalidDataException(
                $"Manual source ModKey must be {GameForms.GooBelt}; found {source.ModKey}.");
        }

        var masterKeys = source.ModHeader.MasterReferences.Select(reference => reference.Master).ToList();
        if (masterKeys.Any(master => !GameForms.Masters.Contains(master)))
        {
            throw new InvalidDataException(
                $"Manual source references unsupported masters: {string.Join(", ", masterKeys.Except(GameForms.Masters))}");
        }

        var records = source.EnumerateMajorRecords().ToList();
        var duplicateFormKeys = records.GroupBy(record => record.FormKey).Where(group => group.Count() > 1).ToList();
        if (duplicateFormKeys.Count > 0)
        {
            throw new InvalidDataException($"Manual source has duplicate FormKeys: {duplicateFormKeys[0].Key}");
        }

        var duplicateEditorIds = records
            .Where(record => record.EditorID is not null)
            .GroupBy(record => record.EditorID!, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .ToList();
        if (duplicateEditorIds.Count > 0)
        {
            throw new InvalidDataException($"Manual source has duplicate EditorIDs: {duplicateEditorIds[0].Key}");
        }

        foreach (var record in records.Where(record => record.FormKey.ModKey == GameForms.GooBelt))
        {
            var id = record.FormKey.ID;
            var allowed = record.FormKey == FormIds.Journal
                || record.FormKey == FormIds.Nicole
                || record.FormKey == FormIds.NicoleHouseFaction
                || ManualIds.IsLegacyRef(id)
                || id >= ManualIds.NewRecordStart;
            if (!allowed)
            {
                throw new InvalidDataException(
                    $"Manual source contains code-owned record {record.EditorID} at {record.FormKey}.");
            }
        }

        var cells = AllCells(source);
        var houseCell = cells.SingleOrDefault(cell => cell.FormKey == GameForms.HouseCell)
            ?? throw new InvalidDataException("Manual source is missing the grid 37,10 house cell.");

        var interiorCells = cells.Where(cell => cell.Flags.HasFlag(Cell.Flag.IsInteriorCell)).ToList();
        var unexpectedInteriors = interiorCells
            .Where(cell => cell.EditorID != ManualIds.HouseInteriorEditorId)
            .ToList();
        if (unexpectedInteriors.Count > 0)
        {
            throw new InvalidDataException(
                $"Manual source contains unexpected interior cell overrides: {string.Join(", ", unexpectedInteriors.Select(cell => cell.EditorID ?? cell.FormKey.ToString()))}.");
        }

        var houseInterior = interiorCells.SingleOrDefault(cell => cell.EditorID == ManualIds.HouseInteriorEditorId)
            ?? throw new InvalidDataException($"Manual source is missing the {ManualIds.HouseInteriorEditorId} interior cell.");
        if (houseInterior.Owner.FormKeyNullable != FormIds.NicoleHouseFaction)
        {
            throw new InvalidDataException(
                $"{ManualIds.HouseInteriorEditorId} must be owned by {Factions.NicoleHouseEditorId}; found {houseInterior.Owner.FormKeyNullable?.ToString() ?? "none"}.");
        }

        if (houseInterior.FactionRank != 0)
        {
            throw new InvalidDataException(
                $"{ManualIds.HouseInteriorEditorId} must use faction rank 0; found {houseInterior.FactionRank?.ToString() ?? "none"}.");
        }

        // The location is authored in the source and linked from the exterior and interior
        // cells, so both links are part of the source contract now.
        var houseLocation = source.Locations.SingleOrDefault(location =>
            location.EditorID == Locations.NicoleHouseEditorId)
            ?? throw new InvalidDataException(
                $"Manual source is missing the {Locations.NicoleHouseEditorId} location record.");
        if (houseInterior.Location.FormKeyNullable != houseLocation.FormKey)
        {
            throw new InvalidDataException(
                $"{ManualIds.HouseInteriorEditorId} must link {Locations.NicoleHouseEditorId}; found {houseInterior.Location.FormKeyNullable?.ToString() ?? "none"}.");
        }

        if (houseCell.Location.FormKeyNullable != houseLocation.FormKey)
        {
            throw new InvalidDataException(
                $"The grid 37,10 house cell must link {Locations.NicoleHouseEditorId}; found {houseCell.Location.FormKeyNullable?.ToString() ?? "none"}.");
        }

        if (houseInterior.NavigationMeshes.Count == 0)
        {
            throw new InvalidDataException($"{ManualIds.HouseInteriorEditorId} must have interior navmesh.");
        }

        var nicoleStub = source.Npcs.FirstOrDefault(npc => npc.FormKey == FormIds.Nicole && npc.EditorID == "GooBelt_Nicole")
            ?? throw new InvalidDataException("Manual source is missing the GooBelt_Nicole stub.");
        // A template would make the engine ignore her exported face files.
        if (!nicoleStub.Template.IsNull || nicoleStub.Configuration.TemplateFlags != 0)
        {
            throw new InvalidDataException("GooBelt_Nicole must not use a template; her face is exported from CK.");
        }

        if (!source.Books.Any(book => book.FormKey == FormIds.Journal && book.EditorID == "GooBelt_Journal"))
        {
            throw new InvalidDataException("Manual source is missing the GooBelt_Journal stub.");
        }

        if (!source.Factions.Any(faction =>
                faction.FormKey == FormIds.NicoleHouseFaction
                && faction.EditorID == Factions.NicoleHouseEditorId
                && faction.Flags.HasFlag(Factions.NicoleHouseOwnerFlag)))
        {
            throw new InvalidDataException(
                $"Manual source is missing a valid {Factions.NicoleHouseEditorId} stub (faction at {FormIds.NicoleHouseFaction} with Can Be Owner).");
        }

        if (((IModGetter)source).NextFormID < ManualIds.NewRecordStart)
        {
            throw new InvalidDataException(
                $"Manual source NextFormID {((IModGetter)source).NextFormID} is below the reserved manual range {ManualIds.NewRecordStart}.");
        }

        var maxLocalId = records
            .Where(record => record.FormKey.ModKey == GameForms.GooBelt)
            .Select(record => record.FormKey.ID)
            .Aggregate(0u, Math.Max);
        if (((IModGetter)source).NextFormID <= maxLocalId)
        {
            throw new InvalidDataException(
                $"Manual source NextFormID {((IModGetter)source).NextFormID} is not above {maxLocalId}.");
        }

        _ = ResolveRequiredRefs(source);
    }
}
