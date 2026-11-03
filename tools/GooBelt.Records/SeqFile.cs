using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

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
