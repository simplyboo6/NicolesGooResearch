using System.Text;

namespace GooBelt.Records;

/// <summary>
/// The data rules of tools/voice/external-lines.tsv, the Nicole lines voiced for other mods' dialogue: the columns and
/// the voice path rule, one mood per INFO, one mood per InvisibleContinue chain, copies that match their source's mood
/// and text, and moods defined in nicole.json. The audio itself is checked by `tools/generate-voice.sh check`
/// (a guard-failed line is a warning there, not a failure).
/// </summary>
internal static class ExternalVoiceVerifier
{
    public const string RelativePath = "tools/voice/external-lines.tsv";

    private const string VoiceType = "GooBelt_NicoleVoice";
    private const int MaxListed = 20;

    private static readonly string[] Columns =
    [
        "plugin", "voice_path", "info_formkey", "response_no", "chain_id", "mood", "text", "tts_text", "source_of_audio", "notes",
    ];

    private sealed record Row(int LineNumber, Dictionary<string, string> Cells)
    {
        public string this[string column] => Cells[column];
    }

    public static void Verify(VerificationContext context, string repoRoot, Dictionary<string, MoodDefinition> moods)
    {
        var path = Path.Combine(repoRoot, RelativePath);
        if (!File.Exists(path))
        {
            context.Check($"{RelativePath} exists", false);
            return;
        }

        var lines = File.ReadAllLines(path, Encoding.UTF8);
        var headerOk = lines.Length > 0 && lines[0] == string.Join('\t', Columns);
        context.Check($"{RelativePath} has the header {string.Join("<TAB>", Columns)}", headerOk);
        if (!headerOk)
        {
            return;
        }

        var rows = new List<Row>();
        var badShape = new List<string>();
        for (var index = 1; index < lines.Length; index++)
        {
            if (lines[index].Length == 0)
            {
                continue;
            }

            var cells = lines[index].Split('\t');
            if (cells.Length != Columns.Length)
            {
                badShape.Add($"line {index + 1}");
                continue;
            }

            rows.Add(new Row(index + 1, Columns.Zip(cells).ToDictionary(pair => pair.First, pair => pair.Second)));
        }

        Report(context, $"{RelativePath} rows have {Columns.Length} columns", badShape, "fix the row");
        context.Check($"{RelativePath} has rows", rows.Count > 0);

        var byPath = rows.GroupBy(row => row["voice_path"]).ToList();
        Report(context, "external voice paths are unique", byPath.Where(group => group.Count() > 1).Select(group => group.Key).ToList(), "remove the duplicate row");

        // Sound/Voice/<defining plugin>/GooBelt_NicoleVoice/<name>_<INFO id as 8 hex digits>_<response number>.fuz
        var badPath = rows.Where(row => !PathMatchesInfo(row)).Select(row => $"line {row.LineNumber}").ToList();
        Report(context, "external voice paths follow the rule (plugin folder, voice type, INFO id, response number)", badPath, "correct voice_path");

        var undefined = rows.Where(row => !moods.ContainsKey(row["mood"])).Select(row => $"line {row.LineNumber} '{row["mood"]}'").ToList();
        Report(context, "external line moods are defined in nicole.json", undefined, "use a mood from nicole.json");

        var mixedInfo = rows.GroupBy(row => row["info_formkey"]).Where(group => group.Select(row => row["mood"]).Distinct().Count() > 1)
            .Select(group => group.Key).ToList();
        Report(context, "every external INFO has one mood", mixedInfo, "give all responses of the INFO one mood");

        var mixedChain = rows.Where(row => row["chain_id"].Length > 0).GroupBy(row => row["chain_id"])
            .Where(group => group.Select(row => row["mood"]).Distinct().Count() > 1).Select(group => group.Key).ToList();
        Report(context, "every external InvisibleContinue chain has one mood", mixedChain, "give the chain one mood");

        var recordings = byPath.ToDictionary(group => group.Key, group => group.First());
        var badCopies = new List<string>();
        foreach (var row in rows.Where(row => row["source_of_audio"].Length > 0))
        {
            if (!recordings.TryGetValue(row["source_of_audio"], out var source)
                || source["source_of_audio"].Length > 0
                || source["plugin"] != row["plugin"]
                || source["mood"] != row["mood"]
                || source["tts_text"] != row["tts_text"])
            {
                badCopies.Add($"line {row.LineNumber}");
            }
        }

        Report(
            context,
            "external copies name a recording of the same plugin with the same mood and tts_text",
            badCopies,
            "a copy's source must be a recording (no source itself) in the same pack");
        context.Check("external lines have non-empty tts_text", rows.All(row => row["tts_text"].Length > 0));
    }

    private static bool PathMatchesInfo(Row row)
    {
        var parts = row["voice_path"].Split('/');
        var keyParts = row["info_formkey"].Split(':');
        if (parts.Length != 5 || keyParts.Length != 2 || keyParts[0].Length != 6)
        {
            return false;
        }

        var name = parts[4];
        var suffix = $"_{keyParts[0].ToLowerInvariant().PadLeft(8, '0')}_{row["response_no"]}.fuz";
        return parts[0] == "Sound" && parts[1] == "Voice"
            && parts[2] == row["plugin"] && parts[2] == keyParts[1] && parts[3] == VoiceType
            && name.EndsWith(suffix, StringComparison.Ordinal) && name == name.ToLowerInvariant();
    }

    private static void Report(VerificationContext context, string what, List<string> names, string fix)
    {
        var listed = string.Join(", ", names.Take(MaxListed));
        var more = names.Count > MaxListed ? $", and {names.Count - MaxListed} more" : string.Empty;
        context.Check(names.Count == 0 ? what : $"{what}: {names.Count}: {listed}{more} ({fix})", names.Count == 0);
    }
}
