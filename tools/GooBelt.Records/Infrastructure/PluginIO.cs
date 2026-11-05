using System.Buffers.Binary;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class CkMerge
{
    // Merge the CK-authored cell back into a freshly generated plugin:
    // terrain, navmeshes, and the placement of the GooBelt placed references.
    public static uint? Apply(SkyrimMod mod, string donorPath)
    {
        if (!File.Exists(donorPath))
        {
            return null;
        }

        var donor = SkyrimMod.CreateFromBinary(donorPath, SkyrimRelease.SkyrimSE);
        var donorCell = donor.EnumerateMajorRecords<ICellGetter>()
            .FirstOrDefault(cell => cell.FormKey == GameForms.ShackCell);
        var targetCell = mod.Worldspaces
            .SelectMany(world => world.SubCells)
            .SelectMany(block => block.Items)
            .SelectMany(subBlock => subBlock.Items)
            .FirstOrDefault(cell => cell.FormKey == GameForms.ShackCell);
        if (donorCell is null || targetCell is null)
        {
            return null;
        }

        if (donorCell.Landscape is not null)
        {
            targetCell.Landscape = donorCell.Landscape.DeepCopy();
        }

        targetCell.NavigationMeshes.Clear();
        foreach (var navmesh in donorCell.NavigationMeshes)
        {
            targetCell.NavigationMeshes.Add(navmesh.DeepCopy());
        }

        var donorRefs = donorCell.Temporary
            .Concat(donorCell.Persistent)
            .OfType<IPlacedGetter>()
            .Where(reference => reference.EditorID?.StartsWith("GooBelt_", StringComparison.Ordinal) == true)
            .GroupBy(reference => reference.EditorID!)
            .ToDictionary(group => group.Key, group => group.First());

        foreach (var targetRef in targetCell.Temporary.Concat(targetCell.Persistent).OfType<IPlaced>())
        {
            if (targetRef.EditorID is null ||
                !donorRefs.TryGetValue(targetRef.EditorID, out var donorRef) ||
                donorRef.Placement is null)
            {
                continue;
            }

            targetRef.Placement = new Placement
            {
                Position = donorRef.Placement.Position,
                Rotation = donorRef.Placement.Rotation,
            };
            targetRef.Scale = donorRef.Scale;
        }

        return donor.ModHeader.Stats.NumRecords;
    }
}

internal static class HeaderFix
{
    // Mutagen can leave HEDR.NumRecords out of sync after adding a cell override
    // and nested placed references. CK reports that as a form-count mismatch.
    public static void FixRecordCount(string path, uint? donorRecordCount = null)
    {
        var bytes = File.ReadAllBytes(path);
        if (bytes.Length < 24 || bytes[0] != (byte)'T' || bytes[1] != (byte)'E' ||
            bytes[2] != (byte)'S' || bytes[3] != (byte)'4')
        {
            throw new InvalidDataException($"Not a TES4 plugin: {path}");
        }

        var tes4Size = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(4, 4));
        var headerEnd = 24 + (int)tes4Size;
        var pos = 24;
        var hedRData = -1;
        while (pos + 6 <= headerEnd)
        {
            var sig = bytes.AsSpan(pos, 4);
            var subSize = BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(pos + 4, 2));
            if (sig.SequenceEqual("HEDR"u8))
            {
                hedRData = pos + 6;
                break;
            }
            pos += 6 + subSize;
        }
        if (hedRData < 0 || hedRData + 12 > headerEnd)
        {
            throw new InvalidDataException("HEDR subrecord not found");
        }

        // CK counts the TES4 record in "Forms loaded"; Mutagen omits it.
        var count = donorRecordCount
            ?? BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(hedRData + 4, 4)) + 1;
        BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(hedRData + 4, 4), count);
        File.WriteAllBytes(path, bytes);
    }
}

internal static class SeqFile
{
    // Skyrim's SEQ file is a flat array of little-endian FormIDs for every
    // Start Game Enabled quest. Own records use the plugin's master count as
    // the high byte, not a runtime load-order index.
    public static void Write(SkyrimMod mod, string espPath)
    {
        var outputDirectory = Path.GetDirectoryName(Path.GetFullPath(espPath))
            ?? throw new InvalidOperationException("ESP output has no directory");
        var seqDirectory = Path.Combine(outputDirectory, "seq");
        Directory.CreateDirectory(seqDirectory);

        var masterCount = checked((byte)GameForms.Masters.Count);
        var path = Path.Combine(seqDirectory, "GooBelt.seq");
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);
        foreach (var quest in mod.Quests.Where(quest => quest.Flags.HasFlag(Quest.Flag.StartGameEnabled)))
        {
            var id = ((uint)masterCount << 24) | (quest.FormKey.ID & 0x00FFFFFFu);
            writer.Write(id);
        }
    }
}
