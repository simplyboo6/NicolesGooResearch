using System.Text.RegularExpressions;

namespace GooBelt.Records;

// MCM text and Papyrus display text (AGENTS.md "Papyrus interns strings case-insensitively"):
// - every string the MCM shows is a $GooBelt_ translation key defined in assets/interface/translations/GooBelt_ENGLISH.txt;
// - no player-visible Papyrus literal is a single identifier-like word, which the VM could display in another script's casing.
internal static partial class McmTextVerifier
{
    // Functions in Scripts/Source/GooBelt_*.psc that return a single identifier-like literal that is never shown to the player.
    // Each is a StorageUtil key (or a flag name) used only for storage lookups; do not add display helpers here.
    private static readonly HashSet<string> NonDisplayReturns =
    [
        // MCM removal queue, StorageUtil list keys.
        "RemovalInventoryKey", "RemovalRenderedKey",
        // GooBelt_Utils StorageUtil keys (per-player state, never displayed).
        "RemovalAuthorizedKey", "BondageActiveKey", "BondageEquipAuthorizedKey", "EvolutionLockedKey", "PureGooLockedKey",
        "PureGooSuitLockedKey", "SkipLockoutCountKey", "WardedLockUntilKey", "WardedLockHeldDaysKey", "LockedDevicesKey",
        "RepairingKey", "JailStripAtKey", "NicoleWardsKey", "NicoleBeltRecoveryKey", "PlayerGooCausedKey",
        // UD's own StorageUtil flag name that UD reads to block slot updates.
        "UdBlockSlotUpdateKey",
    ];

    public static void Verify(VerificationContext context, string repoRoot)
    {
        var translationPath = Path.Combine(repoRoot, "assets", "interface", "translations", "GooBelt_ENGLISH.txt");
        var mcmPath = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_MCMConfigScript.psc");
        context.Check("the MCM translation source and config script exist", File.Exists(translationPath) && File.Exists(mcmPath));
        if (File.Exists(translationPath) && File.Exists(mcmPath))
        {
            VerifyTranslations(context, File.ReadAllLines(translationPath), File.ReadAllLines(mcmPath));
        }

        VerifyDisplayLiterals(context, Path.Combine(repoRoot, "Scripts", "Source"));
    }

    private static void VerifyTranslations(VerificationContext context, string[] translationLines, string[] mcmLines)
    {
        var entries = new List<(string Key, string Text)>();
        var malformed = new List<string>();
        foreach (var line in translationLines)
        {
            if (line.Length == 0 || line[0] == ';')
            {
                continue;
            }

            var tab = line.IndexOf('\t');
            if (tab <= 1 || line[0] != '$' || tab == line.Length - 1 || string.IsNullOrWhiteSpace(line[(tab + 1)..]))
            {
                malformed.Add(line);
                continue;
            }

            entries.Add((line[..tab], line[(tab + 1)..]));
        }

        context.Check($"every translation line is $KEY<TAB>non-empty text: {string.Join(" | ", malformed)}", malformed.Count == 0);
        var duplicates = entries.GroupBy(entry => entry.Key, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1).Select(group => group.Key).ToList();
        context.Check($"no translation key is duplicated: {string.Join(", ", duplicates)}", duplicates.Count == 0);
        var lowercase = entries.Where(entry => char.IsLower(entry.Text[0])).Select(entry => entry.Key).ToList();
        context.Check($"no translation text starts with a lowercase letter: {string.Join(", ", lowercase)}", lowercase.Count == 0);

        var used = new List<string>();
        var plain = new List<string>();
        foreach (var literal in DisplayLiterals(mcmLines))
        {
            if (literal.StartsWith('$'))
            {
                used.Add(literal);
            }
            else
            {
                plain.Add(literal);
            }
        }

        context.Check($"every MCM display string is a $ translation key: {string.Join(" | ", plain)}", plain.Count == 0);
        var defined = entries.Select(entry => entry.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var undefined = used.Where(key => !defined.Contains(key)).Distinct().ToList();
        context.Check($"every MCM key is defined in the translation file: {string.Join(", ", undefined)}", undefined.Count == 0);
        var usedSet = used.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var dead = entries.Select(entry => entry.Key).Where(key => !usedSet.Contains(key)).ToList();
        context.Check($"every translation key is used by the MCM (no dead keys): {string.Join(", ", dead)}", dead.Count == 0);
    }

    // The literals the MCM shows: page names, option labels, constant option values, slider formats and the strength names.
    private static IEnumerable<string> DisplayLiterals(string[] lines)
    {
        var function = "";
        foreach (var raw in lines)
        {
            var functionMatch = FunctionName().Match(raw);
            if (functionMatch.Success)
            {
                function = functionMatch.Groups[1].Value;
            }

            var line = raw.Trim();
            if (line.StartsWith(';'))
            {
                continue;
            }

            var inStrengthHelper = function is "StrengthOptions" or "StrengthLabel" or "TaskOptions" or "RemovalValue";
            var isDisplayCall = DisplayCall().IsMatch(line) || PageAssignment().IsMatch(line) || PageCompare().IsMatch(line);
            if (!isDisplayCall && !inStrengthHelper)
            {
                continue;
            }

            // Config keys passed to GooBelt_Utils.* are not shown; drop those calls before reading the literals.
            var scrubbed = UtilsCall().Replace(line, "");
            var literals = StringLiteral().Matches(scrubbed).Select(match => match.Groups[1].Value).ToList();
            if (line.Contains("SetSliderDefault(", StringComparison.Ordinal) && !line.StartsWith("Function", StringComparison.Ordinal))
            {
                // SetSliderDefault(option, "ConfigKey", default, "format"): only the format is shown.
                literals = literals.Count > 0 ? [literals[^1]] : literals;
            }

            foreach (var literal in literals)
            {
                yield return literal;
            }
        }
    }

    private static void VerifyDisplayLiterals(VerificationContext context, string sourceDirectory)
    {
        var offenders = new List<string>();
        foreach (var path in Directory.GetFiles(sourceDirectory, "GooBelt_*.psc").OrderBy(file => file, StringComparer.Ordinal))
        {
            var function = "";
            var lineNumber = 0;
            foreach (var line in File.ReadAllLines(path))
            {
                lineNumber++;
                var functionMatch = FunctionName().Match(line);
                if (functionMatch.Success)
                {
                    function = functionMatch.Groups[1].Value;
                }

                var returned = ReturnedWord().Match(line);
                if (returned.Success && !NonDisplayReturns.Contains(function))
                {
                    offenders.Add($"{Path.GetFileName(path)}:{lineNumber} {function} returns \"{returned.Groups[1].Value}\"");
                }

                var shown = ShownWord().Match(line);
                if (shown.Success)
                {
                    offenders.Add($"{Path.GetFileName(path)}:{lineNumber} shows \"{shown.Groups[2].Value}\"");
                }
            }
        }

        context.Check(
            "no Papyrus display literal is a single identifier-like word (it could show in another script's casing): "
            + string.Join("; ", offenders),
            offenders.Count == 0);
    }

    [GeneratedRegex(@"^\s*(?:\w+(?:\[\])?\s+)?Function\s+(\w+)", RegexOptions.IgnoreCase)]
    private static partial Regex FunctionName();

    [GeneratedRegex(@"\b(?:AddHeaderOption|AddTextOption|AddToggleOption|AddSliderOption|AddMenuOption|SetTextOptionValue|SetSliderOptionValue|SetSliderDefault|SetInfoText|ShowMessage|AddRemovalAction|MarkOptionInProgress)\(")]
    private static partial Regex DisplayCall();

    [GeneratedRegex(@"^Pages\[\d+\]\s*=")]
    private static partial Regex PageAssignment();

    [GeneratedRegex(@"\ba_page\s*==")]
    private static partial Regex PageCompare();

    [GeneratedRegex(@"GooBelt_Utils\.\w+\((?:[^()]|\([^()]*\))*\)")]
    private static partial Regex UtilsCall();

    [GeneratedRegex("\"([^\"]*)\"")]
    private static partial Regex StringLiteral();

    [GeneratedRegex(@"^\s*return\s+""([A-Za-z_][A-Za-z0-9_]*)""\s*$")]
    private static partial Regex ReturnedWord();

    [GeneratedRegex(@"Debug\.(Notification|MessageBox)\(""([A-Za-z_][A-Za-z0-9_]*)""")]
    private static partial Regex ShownWord();
}
