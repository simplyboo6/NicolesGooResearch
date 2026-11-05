using System.Buffers.Binary;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class HeaderFix
{
    // HEDR.NumRecords counts every record (excluding TES4) plus every group, recursively.
    // Mutagen can leave this stale after adding nested worldspace/cell records, and copying a
    // source plugin's count is wrong because the merged file has different contents.
    public static void FixRecordCount(string path)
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

        var count = CountRecordsAndGroups(path);
        BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(hedRData + 4, 4), count);
        File.WriteAllBytes(path, bytes);
    }

    public static uint CountRecordsAndGroups(string path)
    {
        var bytes = File.ReadAllBytes(path);
        var start = 24 + (int)BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(4, 4));
        return CountRange(bytes, start, bytes.Length);
    }

    public static void FixNextFormId(string path, uint nextFormId)
    {
        var bytes = File.ReadAllBytes(path);
        var tes4Size = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(4, 4));
        var headerEnd = 24 + (int)tes4Size;
        var pos = 24;
        while (pos + 6 <= headerEnd)
        {
            var sig = bytes.AsSpan(pos, 4);
            var size = BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(pos + 4, 2));
            if (sig.SequenceEqual("HEDR"u8))
            {
                BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(pos + 6 + 8, 4), nextFormId);
                File.WriteAllBytes(path, bytes);
                return;
            }

            pos += 6 + size;
        }

        throw new InvalidDataException("HEDR subrecord not found");
    }

    public static uint ReadNextFormId(string path)
    {
        var bytes = File.ReadAllBytes(path);
        var tes4Size = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(4, 4));
        var headerEnd = 24 + (int)tes4Size;
        var pos = 24;
        while (pos + 6 <= headerEnd)
        {
            var sig = bytes.AsSpan(pos, 4);
            var size = BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(pos + 4, 2));
            if (sig.SequenceEqual("HEDR"u8))
            {
                return BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(pos + 6 + 8, 4));
            }

            pos += 6 + size;
        }

        throw new InvalidDataException("HEDR subrecord not found");
    }

    public static uint ReadRecordCount(string path)
    {
        var bytes = File.ReadAllBytes(path);
        var tes4Size = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(4, 4));
        var headerEnd = 24 + (int)tes4Size;
        var pos = 24;
        while (pos + 6 <= headerEnd)
        {
            var sig = bytes.AsSpan(pos, 4);
            var size = BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(pos + 4, 2));
            if (sig.SequenceEqual("HEDR"u8))
            {
                return BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(pos + 6 + 4, 4));
            }

            pos += 6 + size;
        }

        throw new InvalidDataException("HEDR subrecord not found");
    }

    private static uint CountRange(byte[] data, int start, int end)
    {
        uint count = 0;
        var position = start;
        while (position + 24 <= end)
        {
            var signature = data.AsSpan(position, 4);
            var size = (int)BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(position + 4, 4));
            count++;
            if (signature.SequenceEqual("GRUP"u8))
            {
                count += CountRange(data, position + 24, position + size);
                position += size;
            }
            else
            {
                position += 24 + size;
            }
        }

        return count;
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
