using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

/// <summary>One row of tools/voice/nicole-moods.tsv: the mood of one Nicole response, with the text it was written for.</summary>
internal sealed record MoodRow(int LineNumber, string InfoEditorId, int ResponseNumber, string Mood, string Text);

/// <summary>A mood from tools/voice/voices/nicole.json: its facial emotion and the anchor clip the pipeline voices it from.</summary>
internal sealed record MoodDefinition(Emotion Emotion, uint EmotionValue, string AnchorSha256);

/// <summary>
/// Each Nicole response has a mood that picks the anchor clip it is voiced from (tools/voice) and the in-game Emotion and
/// EmotionValue of the response (facial expression). The mapping is the hand-edited tools/voice/nicole-moods.tsv; the mood
/// definitions are in tools/voice/voices/nicole.json.
/// </summary>
internal static class VoiceMoods
{
    public const string MappingRelativePath = "tools/voice/nicole-moods.tsv";
    public const string DefinitionsRelativePath = "tools/voice/voices/nicole.json";
    private const string TsvHeader = "info_editor_id\tresponse\tmood\ttext";
    private const int TsvColumns = 4;

    private static readonly JsonSerializerOptions ReadOptions = new() { PropertyNameCaseInsensitive = true };

    private sealed record DefinitionsFile(Dictionary<string, DefinitionEntry>? Moods, [property: JsonPropertyName("clone")] CloneEntry? CloneModel);

    private sealed record CloneEntry(string? Revision);

    // The anchor hash is empty until the design subcommand has made the mood's anchor.
    private sealed record DefinitionEntry(string Emotion, uint EmotionValue, string? AnchorSha256);

    public static List<MoodRow> LoadRows(string repoRoot)
    {
        var path = Path.Combine(repoRoot, MappingRelativePath);
        if (!File.Exists(path))
        {
            throw new InvalidDataException($"{MappingRelativePath} not found.");
        }

        var rows = new List<MoodRow>();
        var headerSeen = false;
        var lineNumber = 0;
        foreach (var line in File.ReadLines(path, Encoding.UTF8))
        {
            lineNumber++;
            if (line.Length == 0 || line.StartsWith('#') || string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (!headerSeen)
            {
                headerSeen = line == TsvHeader;
                if (!headerSeen)
                {
                    throw new InvalidDataException($"{MappingRelativePath}:{lineNumber}: the first row must be the header '{TsvHeader.Replace("\t", "<TAB>")}'.");
                }

                continue;
            }

            var columns = line.Split('\t');
            if (columns.Length != TsvColumns
                || !int.TryParse(columns[1], NumberStyles.None, CultureInfo.InvariantCulture, out var response))
            {
                throw new InvalidDataException(
                    $"{MappingRelativePath}:{lineNumber}: expected {TsvColumns} tab-separated columns with a numeric response number.");
            }

            rows.Add(new MoodRow(lineNumber, columns[0], response, columns[2], columns[3]));
        }

        if (!headerSeen)
        {
            throw new InvalidDataException($"{MappingRelativePath} has no header row.");
        }

        return rows;
    }

    private static DefinitionsFile LoadFile(string repoRoot)
    {
        var path = Path.Combine(repoRoot, DefinitionsRelativePath);
        if (!File.Exists(path))
        {
            throw new InvalidDataException($"{DefinitionsRelativePath} not found.");
        }

        return JsonSerializer.Deserialize<DefinitionsFile>(File.ReadAllText(path, Encoding.UTF8), ReadOptions)
            ?? throw new InvalidDataException($"{DefinitionsRelativePath} is not a JSON object.");
    }

    /// <summary>The Base model revision the pipeline clones with (clone.revision); a line made with another one is stale.</summary>
    public static string LoadCloneRevision(string repoRoot) =>
        LoadFile(repoRoot).CloneModel?.Revision
        ?? throw new InvalidDataException($"{DefinitionsRelativePath} has no clone.revision.");

    public static Dictionary<string, MoodDefinition> LoadDefinitions(string repoRoot)
    {
        var file = LoadFile(repoRoot);
        var definitions = new Dictionary<string, MoodDefinition>(StringComparer.Ordinal);
        foreach (var (name, entry) in file.Moods ?? [])
        {
            if (!Enum.TryParse<Emotion>(entry.Emotion, out var emotion) || !Enum.IsDefined(emotion))
            {
                throw new InvalidDataException($"{DefinitionsRelativePath}: mood '{name}' has the unknown emotion '{entry.Emotion}'.");
            }

            if (entry.EmotionValue > 100)
            {
                throw new InvalidDataException($"{DefinitionsRelativePath}: mood '{name}' has emotionValue {entry.EmotionValue}; it must be 0-100.");
            }

            definitions[name] = new MoodDefinition(emotion, entry.EmotionValue, entry.AnchorSha256 ?? string.Empty);
        }

        return definitions;
    }

    /// <summary>The first row of each (INFO EditorID, response number); duplicates are reported by VoiceVerifier.</summary>
    public static Dictionary<(string InfoEditorId, int ResponseNumber), MoodRow> ByResponse(IEnumerable<MoodRow> rows)
    {
        var byResponse = new Dictionary<(string, int), MoodRow>();
        foreach (var row in rows)
        {
            byResponse.TryAdd((row.InfoEditorId, row.ResponseNumber), row);
        }

        return byResponse;
    }

    /// <summary>
    /// Sets Emotion and EmotionValue on every Nicole response from its mood. A response with no row or an undefined mood is
    /// left at its default; VoiceVerifier reports it.
    /// </summary>
    public static void Apply(SkyrimMod mod, string repoRoot)
    {
        var rows = ByResponse(LoadRows(repoRoot));
        var definitions = LoadDefinitions(repoRoot);
        foreach (var info in mod.DialogTopics.SelectMany(topic => topic.Responses))
        {
            if (VoiceManifest.Classify(info) != Speaker.Nicole)
            {
                continue;
            }

            foreach (var response in info.Responses.Where(response => !string.IsNullOrWhiteSpace(response.Text.String)))
            {
                if (rows.TryGetValue((info.EditorID ?? string.Empty, response.ResponseNumber), out var row)
                    && definitions.TryGetValue(row.Mood, out var mood))
                {
                    response.Emotion = mood.Emotion;
                    response.EmotionValue = mood.EmotionValue;
                }
            }
        }
    }
}
