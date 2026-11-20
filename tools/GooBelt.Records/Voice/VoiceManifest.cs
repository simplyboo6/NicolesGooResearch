using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal enum Speaker { None, Nicole, Other }

/// <summary>
/// The list of Nicole's spoken lines and their voice file names, consumed by the Python pipeline in tools/voice. The
/// committed tools/voice/lines.json must equal <see cref="Render"/>; VoiceVerifier enforces it.
/// </summary>
internal static class VoiceManifest
{
    public const string NicoleVoiceTypeEditorId = "GooBelt_NicoleVoice";
    public const string ManifestRelativePath = "tools/voice/lines.json";
    public const string StateRelativePath = "tools/voice/state.json";
    // Sound/Voice/<plugin that defines the INFO>/<VoiceType EditorID>/, here under the repo's assets folder.
    public static readonly string AudioRelativeDirectory = $"assets/sound/voice/{GameForms.GooBelt.FileName}/{NicoleVoiceTypeEditorId}";
    public const string VoiceName = "nicole";

    // Quests of vanilla topics we override, whose records are not in this mod. The voice file name needs the quest's EditorID.
    private static readonly Dictionary<FormKey, string> VanillaQuestEditorIds = new()
    {
        [GameForms.DialogueFollowerQuest] = "DialogueFollower",
    };

    // The pipeline reads this with a plain JSON parser, so only the layout matters; property order follows the records.
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        // Keep apostrophes and similar readable instead of '.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private sealed record Manifest(string Plugin, IReadOnlyList<ManifestLine> Lines);

    private sealed record ManifestLine(
        string File,
        string VoiceType,
        string Voice,
        string Mood,
        string Info,
        string InfoEditorId,
        string Quest,
        string Topic,
        int ResponseNumber,
        string Text,
        string TextSha256);

    /// <summary>
    /// The voice file name: the quest and topic EditorIDs lowercased and, when together longer than 25 characters, cut to
    /// 10 and the rest of the 25. Proven against 74,685 of 74,789 vanilla files.
    /// </summary>
    public static string FileName(string quest, string topic, uint infoId, int responseNumber)
    {
        quest = quest.ToLowerInvariant();
        topic = topic.ToLowerInvariant();
        if (quest.Length + topic.Length > 25)
        {
            quest = quest[..Math.Min(10, quest.Length)];
            topic = topic[..Math.Min(25 - quest.Length, topic.Length)];
        }

        return $"{quest}_{topic}_{infoId & 0xFFFFFF:x8}_{responseNumber}.fuz";
    }

    /// <summary>
    /// Every INFO speaker is fixed by a GetIsID condition on the subject. A faction-only INFO is another speaker (guards).
    /// </summary>
    /// <remarks>
    /// Assumes every GetIsID condition is non-negated and runs on the Subject (the speaker); the comparison operator, the
    /// comparison value and the run-on target are not read, so a negated or Target-run condition would be misclassified.
    /// </remarks>
    public static Speaker Classify(IDialogResponsesGetter info)
    {
        var speaker = Speaker.None;
        foreach (var condition in info.Conditions)
        {
            if (condition.Data is IGetIsIDConditionDataGetter isId)
            {
                if (isId.Object.Link.FormKey == FormIds.Nicole)
                {
                    return Speaker.Nicole;
                }

                speaker = Speaker.Other;
            }
            else if (condition.Data is IGetInFactionConditionDataGetter)
            {
                speaker = Speaker.Other;
            }
        }

        return speaker;
    }

    public static bool IsSpoken(IDialogResponsesGetter info) =>
        info.Responses.Any(response => !string.IsNullOrWhiteSpace(response.Text.String));

    /// <summary>Every INFO in the mod, with the topic that holds it.</summary>
    public static IEnumerable<(IDialogTopicGetter Topic, IDialogResponsesGetter Info)> AllInfos(ISkyrimModGetter mod) =>
        mod.DialogTopics.SelectMany(topic => topic.Responses.Select(info => (topic, info)));

    public static string QuestEditorId(ISkyrimModGetter mod, IDialogTopicGetter topic)
    {
        var questKey = topic.Quest.FormKeyNullable;
        if (questKey is null)
        {
            return string.Empty;
        }

        var quest = mod.Quests.FirstOrDefault(candidate => candidate.FormKey == questKey.Value);
        if (quest is not null)
        {
            return quest.EditorID ?? string.Empty;
        }

        return VanillaQuestEditorIds.TryGetValue(questKey.Value, out var editorId)
            ? editorId
            : throw new InvalidDataException(
                $"Topic {topic.EditorID} ({topic.FormKey}) belongs to quest {questKey}, whose EditorID is unknown; add it to VoiceManifest.VanillaQuestEditorIds.");
    }

    public static string Render(ISkyrimModGetter mod, string repoRoot)
    {
        var moods = VoiceMoods.ByResponse(VoiceMoods.LoadRows(repoRoot));
        var lines = new List<ManifestLine>();
        foreach (var (topic, info) in AllInfos(mod))
        {
            if (Classify(info) != Speaker.Nicole)
            {
                continue;
            }

            var quest = QuestEditorId(mod, topic);
            var topicEditorId = topic.EditorID ?? string.Empty;
            foreach (var response in info.Responses.Where(response => !string.IsNullOrWhiteSpace(response.Text.String)))
            {
                var text = response.Text.String!;
                // A line with no row has no mood; VoiceVerifier reports it.
                var mood = moods.TryGetValue((info.EditorID ?? string.Empty, response.ResponseNumber), out var row) ? row.Mood : string.Empty;
                lines.Add(new ManifestLine(
                    FileName(quest, topicEditorId, info.FormKey.ID, response.ResponseNumber),
                    NicoleVoiceTypeEditorId,
                    VoiceName,
                    mood,
                    $"{info.FormKey.ID & 0xFFFFFF:X8}",
                    info.EditorID ?? string.Empty,
                    quest,
                    topicEditorId,
                    response.ResponseNumber,
                    text,
                    Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant()));
            }
        }

        lines.Sort((left, right) => string.CompareOrdinal(left.File, right.File));
        var json = JsonSerializer.Serialize(new Manifest(GameForms.GooBelt.FileName, lines), JsonOptions);
        return json.ReplaceLineEndings("\n") + "\n";
    }
}
