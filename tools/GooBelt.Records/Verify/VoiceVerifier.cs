using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

/// <summary>
/// Nicole's voice: the voice type, the speaker of every spoken INFO, the committed tools/voice/lines.json, her moods
/// (tools/voice/nicole-moods.tsv against the responses and the built Emotion fields), and the committed
/// audio and tools/voice/state.json against it. The audio check fails until tools/generate-voice.sh has run.
/// </summary>
internal static class VoiceVerifier
{
    private const int MaxListed = 20;
    private const string RegenerateManifest =
        "dotnet run --project tools/GooBelt.Records -- --write-voice-manifest";

    private sealed record ManifestFile(List<ManifestEntry> Lines);

    private sealed record ManifestEntry(string File, string? Plugin, string InfoEditorId, int ResponseNumber, string Mood, string Text, string TextSha256);

    private sealed record StateFile(Dictionary<string, StateEntry> Lines);

    // GuardsOk and Accepted are nullable so an entry written before they existed is reported rather than read as failed.
    private sealed record StateEntry(
        string TextSha256,
        string FuzSha256,
        string? Mood,
        string? AnchorSha256,
        string? BaseRevision,
        bool? GuardsOk,
        bool? Accepted);

    private static readonly JsonSerializerOptions ReadOptions = new() { PropertyNameCaseInsensitive = true };

    public static void Verify(VerificationContext context, string repoRoot)
    {
        VerifyFileNameFunction(context);
        VerifyVoiceType(context);
        VerifySpeakers(context);

        string rendered;
        try
        {
            rendered = VoiceManifest.Render(context.Mod, repoRoot);
        }
        catch (Exception ex) when (ex is InvalidDataException or JsonException)
        {
            context.Check($"voice manifest renders ({ex.Message})", false);
            return;
        }

        var manifestPath = Path.Combine(repoRoot, VoiceManifest.ManifestRelativePath);
        var committed = File.Exists(manifestPath) ? File.ReadAllText(manifestPath, Encoding.UTF8) : null;
        context.Check(
            $"{VoiceManifest.ManifestRelativePath} matches the generated voice manifest (fix: {RegenerateManifest})",
            committed == rendered);

        // The audio is checked against the manifest the records produce, not the committed one, so a stale lines.json
        // is reported once (above) and the audio check still says what the current text needs.
        var manifest = JsonSerializer.Deserialize<ManifestFile>(rendered, ReadOptions)
            ?? throw new InvalidDataException("The rendered voice manifest is not a JSON object.");
        Dictionary<string, MoodDefinition> moods;
        string cloneRevision;
        try
        {
            moods = VoiceMoods.LoadDefinitions(repoRoot);
            cloneRevision = VoiceMoods.LoadCloneRevision(repoRoot);
        }
        catch (Exception ex) when (ex is InvalidDataException or JsonException)
        {
            context.Check($"voice mood definitions load ({ex.Message})", false);
            return;
        }

        VerifyMoods(context, repoRoot, manifest.Lines, moods);
        ExternalVoiceVerifier.Verify(context, repoRoot, moods);
        VerifyAudio(context, repoRoot, manifest.Lines, moods, cloneRevision);
    }

    // Every Nicole response has one row in the TSV, naming a defined mood, written for its current text, and the built
    // response carries that mood's Emotion and EmotionValue.
    private static void VerifyMoods(VerificationContext context, string repoRoot, List<ManifestEntry> lines, Dictionary<string, MoodDefinition> moods)
    {
        List<MoodRow> rows;
        try
        {
            rows = VoiceMoods.LoadRows(repoRoot);
        }
        catch (InvalidDataException ex)
        {
            context.Check($"{VoiceMoods.MappingRelativePath} loads ({ex.Message})", false);
            return;
        }

        var rowsByKey = rows.ToLookup(row => (row.InfoEditorId, row.ResponseNumber));
        var lineKeys = lines.Select(line => (line.InfoEditorId, line.ResponseNumber)).ToHashSet();
        string Where(MoodRow row) => $"{VoiceMoods.MappingRelativePath}:{row.LineNumber} {row.InfoEditorId} {row.ResponseNumber}";

        var missing = new List<string>();
        var duplicated = new List<string>();
        var wrongText = new List<string>();
        foreach (var line in lines)
        {
            var matches = rowsByKey[(line.InfoEditorId, line.ResponseNumber)].ToList();
            if (matches.Count == 0)
            {
                missing.Add($"{line.InfoEditorId} {line.ResponseNumber}");
            }
            else if (matches.Count > 1)
            {
                duplicated.Add($"{line.InfoEditorId} {line.ResponseNumber} (rows {string.Join(", ", matches.Select(row => row.LineNumber))})");
            }
            else if (matches[0].Text != line.Text)
            {
                wrongText.Add(Where(matches[0]));
            }
        }

        var unknown = rows.Where(row => !lineKeys.Contains((row.InfoEditorId, row.ResponseNumber))).Select(Where).ToList();
        var undefined = rows.Where(row => !moods.ContainsKey(row.Mood)).Select(row => $"{Where(row)} mood '{row.Mood}'").ToList();
        Report(context, "Nicole responses with no mood row", missing, $"add a row to {VoiceMoods.MappingRelativePath}");
        Report(context, "Nicole responses with more than one mood row", duplicated, "keep one row");
        Report(context, "mood rows for no Nicole response", unknown, "delete or correct the row");
        Report(context, "mood rows with a mood not defined in nicole.json", undefined, $"use a mood from {VoiceMoods.DefinitionsRelativePath}");
        Report(
            context,
            "mood rows whose text differs from the response text",
            wrongText,
            "update the row's text, then re-check the mood still fits");

        var rowByKey = VoiceMoods.ByResponse(rows);
        var wrongEmotion = new List<string>();
        foreach (var (_, info) in VoiceManifest.AllInfos(context.Mod))
        {
            if (VoiceManifest.Classify(info) != Speaker.Nicole)
            {
                continue;
            }

            foreach (var response in info.Responses.Where(response => !string.IsNullOrWhiteSpace(response.Text.String)))
            {
                if (rowByKey.TryGetValue((info.EditorID ?? string.Empty, response.ResponseNumber), out var row)
                    && moods.TryGetValue(row.Mood, out var mood)
                    && (response.Emotion != mood.Emotion || response.EmotionValue != mood.EmotionValue))
                {
                    wrongEmotion.Add(
                        $"{info.EditorID} {response.ResponseNumber} is {response.Emotion} {response.EmotionValue}, mood '{row.Mood}' wants {mood.Emotion} {mood.EmotionValue}");
                }
            }
        }

        Report(context, "Nicole responses whose Emotion differs from their mood", wrongEmotion, "regenerate the ESP");
        VerifyMoodContinuity(context, rowByKey);
    }

    // Nicole's mood may change only after the player speaks: (1) every response of one INFO shares a mood, and (2) the
    // INFOs chained without player input (an InvisibleContinue INFO and the Nicole INFOs of the topics it links to,
    // transitively) share one mood. Topics outside this plugin (vanilla's) have no INFOs here and are not followed.
    private static void VerifyMoodContinuity(VerificationContext context, Dictionary<(string InfoEditorId, int ResponseNumber), MoodRow> rowByKey)
    {
        var nicoleInfos = VoiceManifest.AllInfos(context.Mod)
            .Where(entry => VoiceManifest.Classify(entry.Info) == Speaker.Nicole)
            .ToList();
        var infosByTopic = nicoleInfos.ToLookup(entry => entry.Topic.FormKey, entry => entry.Info);

        HashSet<string> MoodsOf(IDialogResponsesGetter info) => info.Responses
            .Where(response => !string.IsNullOrWhiteSpace(response.Text.String))
            .Select(response => rowByKey.TryGetValue((info.EditorID ?? string.Empty, response.ResponseNumber), out var row) ? row.Mood : string.Empty)
            .ToHashSet(StringComparer.Ordinal);

        var mixedInfos = nicoleInfos
            .Select(entry => entry.Info)
            .Where(info => MoodsOf(info).Count > 1)
            .Select(info => $"{info.EditorID} ({string.Join(", ", MoodsOf(info).Order(StringComparer.Ordinal))})")
            .ToList();
        Report(context, "Nicole INFOs whose responses use more than one mood", mixedInfos, "give every response of the INFO one mood");

        var mixedChains = new List<string>();
        foreach (var (_, start) in nicoleInfos.Where(entry => (entry.Info.Flags?.Flags ?? 0).HasFlag(DialogResponses.Flag.InvisibleContinue)))
        {
            var chain = new List<IDialogResponsesGetter> { start };
            for (var index = 0; index < chain.Count; index++)
            {
                foreach (var topicLink in chain[index].LinkTo)
                {
                    foreach (var linked in infosByTopic[topicLink.FormKey].Where(candidate => !chain.Contains(candidate)))
                    {
                        chain.Add(linked);
                    }
                }
            }

            var chainMoods = chain.SelectMany(MoodsOf).ToHashSet(StringComparer.Ordinal);
            if (chainMoods.Count > 1)
            {
                mixedChains.Add($"{string.Join(" -> ", chain.Select(info => $"{info.EditorID} [{string.Join("/", MoodsOf(info))}]"))}");
            }
        }

        Report(context, "Nicole InvisibleContinue chains that change mood", mixedChains, "give the whole chain one mood");
    }

    private static void VerifyFileNameFunction(VerificationContext context)
    {
        // Examples from vanilla voice files (74,685 of 74,789 follow this rule).
        (string Quest, string Topic, uint Info, int Response, string Expected)[] cases =
        [
            ("WIDragonKilled", "WIDragonKilledSceneNarration", 0x1, 1, "widragonki_widragonkilleds_00000001_1.fuz"),
            ("DialogueWinterholdCollege", "", 0x036613, 1, "dialoguewinterholdcollege__00036613_1.fuz"),
            ("DLC1DialogueHunterBaseScene9", "", 0x003fb8, 1, "dlc1dialog__00003fb8_1.fuz"),
            ("DialogueFollower", "HirelingIdles", 0x0a1b2c, 2, "dialoguefo_hirelingidles_000a1b2c_2.fuz"),
            ("TG04EECHandler", "TG04EECHellos", 0x1007f0, 1, "tg04eechan_tg04eechellos_001007f0_1.fuz"),
            // A 4-character quest keeps its name and the 30-character topic is cut to 21.
            ("ABCD", "abcdefghijklmnopqrstuvwxyz0123", 0x5, 1, "abcd_abcdefghijklmnopqrstu_00000005_1.fuz"),
            // The master byte of a Dawnguard-style FormID is not part of the name.
            ("DLC1Quest", "Topic", 0x0100F824, 1, "dlc1quest_topic_0000f824_1.fuz"),
        ];
        foreach (var (quest, topic, info, response, expected) in cases)
        {
            context.Check(
                $"voice file name for {quest}/{topic} is {expected}",
                VoiceManifest.FileName(quest, topic, info, response) == expected);
        }
    }

    private static void VerifyVoiceType(VerificationContext context)
    {
        var voiceType = context.Mod.VoiceTypes.SingleOrDefault(candidate => candidate.FormKey == FormIds.NicoleVoiceType);
        context.Check("Nicole's voice type exists", voiceType is not null);
        context.Check(
            "Nicole's voice type EditorID names her voice folder",
            voiceType?.EditorID == VoiceManifest.NicoleVoiceTypeEditorId);
        context.Check("Nicole's voice type has the female flag", voiceType?.Flags.HasFlag(VoiceType.Flag.Female) == true);
        var nicole = context.Mod.Npcs.SingleOrDefault(npc => npc.FormKey == FormIds.Nicole);
        context.Check("Nicole's voice is her own voice type", nicole?.Voice.FormKey == FormIds.NicoleVoiceType);
    }

    // Every spoken line needs an explicit speaker, otherwise it could not be assigned a voice.
    private static void VerifySpeakers(VerificationContext context)
    {
        var unassigned = VoiceManifest.AllInfos(context.Mod)
            .Where(entry => VoiceManifest.IsSpoken(entry.Info) && VoiceManifest.Classify(entry.Info) == Speaker.None)
            .ToList();
        context.Check("every spoken INFO has a GetIsID or faction speaker condition", unassigned.Count == 0);
        foreach (var (_, info) in unassigned)
        {
            context.Check($"spoken INFO {info.EditorID} ({info.FormKey}) has no speaker condition", false);
        }
    }

    private static void VerifyAudio(
        VerificationContext context,
        string repoRoot,
        List<ManifestEntry> lines,
        Dictionary<string, MoodDefinition> moods,
        string cloneRevision)
    {
        const string Fix = "fix: tools/generate-voice.sh";
        var statePath = Path.Combine(repoRoot, VoiceManifest.StateRelativePath);
        StateFile? state;
        try
        {
            state = File.Exists(statePath)
                ? JsonSerializer.Deserialize<StateFile>(File.ReadAllText(statePath, Encoding.UTF8), ReadOptions)
                : null;
        }
        catch (JsonException ex)
        {
            context.Check($"{VoiceManifest.StateRelativePath} parses ({ex.Message})", false);
            return;
        }

        var stateLines = state?.Lines ?? [];
        // A line's file is under the plugin that defines its INFO: ours, or Skyrim.esm for the wedding vow. The orphan check reads each folder
        // the manifest uses.
        string DirectoryOf(ManifestEntry line) =>
            Path.Combine(repoRoot, line.Plugin is null ? VoiceManifest.AudioRelativeDirectory : VoiceManifest.AudioDirectory(ModKey.FromFileName(line.Plugin)));
        var directories = lines.Select(DirectoryOf).Append(Path.Combine(repoRoot, VoiceManifest.AudioRelativeDirectory)).Distinct().ToList();
        var filesByDirectory = directories.ToDictionary(
            directory => directory,
            directory => Directory.Exists(directory)
                ? Directory.EnumerateFiles(directory, "*.fuz").Select(Path.GetFileName).OfType<string>().ToHashSet(StringComparer.Ordinal)
                : []);
        var expected = lines.Select(line => line.File).ToHashSet(StringComparer.Ordinal);
        context.Check("voice manifest file names are unique", expected.Count == lines.Count);

        var missing = new List<string>();
        var stale = new List<string>();
        var badHash = new List<string>();
        var badHeader = new List<string>();
        var guardFailed = new List<string>();
        var guardMissing = new List<string>();
        foreach (var line in lines)
        {
            if (!filesByDirectory[DirectoryOf(line)].Contains(line.File))
            {
                missing.Add(line.File);
                continue;
            }

            // Stale when the text, the mood or the mood's anchor clip changed since the line was generated.
            if (!stateLines.TryGetValue(line.File, out var entry)
                || entry.TextSha256 != line.TextSha256
                || entry.Mood != line.Mood
                || !moods.TryGetValue(line.Mood, out var mood)
                || entry.AnchorSha256 != mood.AnchorSha256
                || entry.BaseRevision != cloneRevision)
            {
                stale.Add(line.File);
                continue;
            }

            if (entry.GuardsOk is null)
            {
                guardMissing.Add(line.File);
            }
            else if (!entry.GuardsOk.Value && entry.Accepted != true)
            {
                guardFailed.Add(line.File);
            }

            var bytes = File.ReadAllBytes(Path.Combine(DirectoryOf(line), line.File));
            if (!bytes.AsSpan().StartsWith("FUZE"u8))
            {
                badHeader.Add(line.File);
            }

            if (Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != entry.FuzSha256)
            {
                badHash.Add(line.File);
            }
        }

        var orphanFiles = filesByDirectory.Values.SelectMany(files => files).Where(file => !expected.Contains(file)).Order(StringComparer.Ordinal).ToList();
        var orphanState = stateLines.Keys.Where(file => !expected.Contains(file)).Order(StringComparer.Ordinal).ToList();

        Report(context, "voice files missing for manifest lines", missing, Fix);
        Report(context, "voice files with no state entry or a stale text, mood, mood anchor or base revision", stale, Fix);
        Report(
            context,
            "voice files that failed their pitch/speaker guards",
            guardFailed,
            "reroll it (tools/generate-voice.sh --reroll FILE) or accept it with \"accepted\": true in state.json");
        Report(context, "state.json entries with no guardsOk", guardMissing, "regenerate or backfill");
        Report(context, "voice files whose sha256 differs from state.json", badHash, Fix);
        Report(context, "voice files that do not start with FUZE", badHeader, Fix);
        Report(context, "voice files not in the manifest", orphanFiles, Fix + " --prune");
        Report(context, "state.json entries not in the manifest", orphanState, Fix + " --prune");
    }

    private static void Report(VerificationContext context, string what, List<string> names, string fix)
    {
        var listed = string.Join(", ", names.Take(MaxListed));
        var more = names.Count > MaxListed ? $", and {names.Count - MaxListed} more" : string.Empty;
        context.Check(names.Count == 0 ? what : $"{what}: {names.Count}: {listed}{more} ({fix})", names.Count == 0);
    }
}
