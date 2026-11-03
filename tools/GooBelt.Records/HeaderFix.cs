using System.Buffers.Binary;

namespace GooBelt.Records;

internal static class HeaderFix
{
    // Mutagen can leave HEDR.NumRecords out of sync after adding a cell override
    // and nested placed references. CK reports that as a form-count mismatch.
    public static void FixRecordCount(string path, string? donorPath = null)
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

        uint count;
        if (!string.IsNullOrWhiteSpace(donorPath) && File.Exists(donorPath))
        {
            var donor = File.ReadAllBytes(donorPath);
            var donorTes4Size = BinaryPrimitives.ReadUInt32LittleEndian(donor.AsSpan(4, 4));
            var donorEnd = 24 + (int)donorTes4Size;
            var donorPos = 24;
            var donorHedR = -1;
            while (donorPos + 6 <= donorEnd)
            {
                if (donor.AsSpan(donorPos, 4).SequenceEqual("HEDR"u8))
                {
                    donorHedR = donorPos + 6;
                    break;
                }
                donorPos += 6 + BinaryPrimitives.ReadUInt16LittleEndian(donor.AsSpan(donorPos + 4, 2));
            }
            count = donorHedR >= 0
                ? BinaryPrimitives.ReadUInt32LittleEndian(donor.AsSpan(donorHedR + 4, 4))
                : BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(hedRData + 4, 4)) + 1;
        }
        else
        {
            // CK counts the TES4 record in "Forms loaded"; Mutagen omits it.
            count = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(hedRData + 4, 4)) + 1;
        }
        BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(hedRData + 4, 4), count);
        File.WriteAllBytes(path, bytes);
    }
}
