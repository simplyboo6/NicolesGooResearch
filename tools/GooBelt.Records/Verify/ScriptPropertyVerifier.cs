using System.Text.RegularExpressions;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Cross-checks every property the ESP sets on a GooBelt_* script against the Papyrus source.
// A property the script (or an ancestor) no longer declares is silently dropped by the game, so
// a rename in a .psc would otherwise only show up as dead behavior in game.
internal static partial class ScriptPropertyVerifier
{
    private const string ScriptPrefix = "GooBelt_";

    // Mirrors the import list in tools/compile-papyrus.sh, in the same order (first match wins).
    private static readonly string[] ImportDirectories =
    [
        Path.Combine("Scripts", "Source"),
        Path.Combine("Scripts", "Compat"),
        Path.Combine("tools", "deps", "PAPYRUS", "SRC"),
        Path.Combine("tools", "deps", "UnforgivingDevices", "Scripts", "Source"),
        .. new[]
        {
            "SRC_SLAL", "SRC_SLR", "SRC_SSPP", "SRC_MME", "SRC_OTHER", "SRC_LAL", "SRC_LLOTHER", "SRC_ZAZ",
            "SRC_PO3", "SRC_DD", "SRC_SKYUI", "SRC_UIEXT", "SRC_PAPUTIL", "SRC_SXL", "SRC_MFG", "SRC_RM",
            "SRC_FNIS", "SRC_SLA", "SRC_IWW", "SRC_XPMSE", "SRC_ST",
        }.Select(directory => Path.Combine("tools", "deps", "PAPYRUS", directory)),
    ];

    [GeneratedRegex(@"^\s*scriptname\s+(\w+)(?:\s+extends\s+(\w+))?", RegexOptions.IgnoreCase)]
    private static partial Regex ScriptnameLine();

    // The type may be an array (Keyword[]); flags such as Auto/AutoReadOnly follow the name.
    [GeneratedRegex(@"^\s*\w+(?:\[\])?\s+property\s+(\w+)", RegexOptions.IgnoreCase)]
    private static partial Regex PropertyLine();

    [GeneratedRegex(@";/.*?/;", RegexOptions.Singleline)]
    private static partial Regex BlockComment();

    private sealed record ParsedScript(string? Parent, HashSet<string> Properties);

    public static void Verify(VerificationContext context, string repoRoot)
    {
        if (!Directory.Exists(Path.Combine(repoRoot, "Scripts", "Source")))
        {
            context.Check($"Scripts/Source exists under {repoRoot} (run the verifier from the repo root)", false);
            return;
        }

        var index = BuildIndex(repoRoot);
        var cache = new Dictionary<string, ParsedScript?>(StringComparer.OrdinalIgnoreCase);

        foreach (var record in context.Mod.EnumerateMajorRecords())
        {
            var label = $"{record.EditorID ?? "(no EditorID)"} {record.FormKey.ID:X6}";
            foreach (var (location, script) in EnumerateScripts(record))
            {
                if (!script.Name.StartsWith(ScriptPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var declared = DeclaredProperties(script.Name, index, cache, out var missing);
                if (missing is not null)
                {
                    context.Check($"{label} {location}: source for {missing} (ancestor of {script.Name}) is missing", false);
                    continue;
                }

                foreach (var property in script.Properties)
                {
                    context.Check(
                        $"{label} {location}: script {script.Name} sets property {property.Name} that no source declares",
                        declared.Contains(property.Name));
                }
            }
        }
    }

    private static IEnumerable<(string Location, IScriptEntryGetter Script)> EnumerateScripts(IMajorRecordGetter record)
    {
        IAVirtualMachineAdapterGetter? adapter = record switch
        {
            IQuestGetter quest => quest.VirtualMachineAdapter,
            IHaveVirtualMachineAdapterGetter holder => holder.VirtualMachineAdapter,
            _ => null,
        };
        if (adapter is null)
        {
            yield break;
        }

        foreach (var script in adapter.Scripts)
        {
            yield return ("VMAD", script);
        }

        if (adapter is IQuestAdapterGetter questAdapter)
        {
            foreach (var alias in questAdapter.Aliases)
            {
                foreach (var script in alias.Scripts)
                {
                    yield return ($"alias {alias.Property.Alias}", script);
                }
            }
        }
    }

    private static Dictionary<string, string> BuildIndex(string repoRoot)
    {
        var index = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var relative in ImportDirectories)
        {
            var directory = Path.Combine(repoRoot, relative);
            if (!Directory.Exists(directory))
            {
                continue;
            }

            foreach (var file in Directory.EnumerateFiles(directory, "*.psc"))
            {
                index.TryAdd(Path.GetFileNameWithoutExtension(file), file);
            }
        }

        return index;
    }

    // Walks the extends chain. Sets missing to the first script whose source cannot be found.
    private static HashSet<string> DeclaredProperties(
        string name,
        Dictionary<string, string> index,
        Dictionary<string, ParsedScript?> cache,
        out string? missing)
    {
        var declared = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        missing = null;
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (string? current = name; current is not null; )
        {
            if (!visited.Add(current))
            {
                break;
            }

            if (!cache.TryGetValue(current, out var parsed))
            {
                parsed = index.TryGetValue(current, out var path) ? Parse(path) : null;
                cache[current] = parsed;
            }

            if (parsed is null)
            {
                missing = current;
                return declared;
            }

            declared.UnionWith(parsed.Properties);
            current = parsed.Parent;
        }

        return declared;
    }

    private static ParsedScript Parse(string path)
    {
        var text = BlockComment().Replace(File.ReadAllText(path), string.Empty);
        string? parent = null;
        var properties = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var rawLine in text.Split('\n'))
        {
            var semicolon = rawLine.IndexOf(';');
            var line = semicolon >= 0 ? rawLine[..semicolon] : rawLine;
            var scriptname = ScriptnameLine().Match(line);
            if (scriptname.Success)
            {
                parent = scriptname.Groups[2].Success ? scriptname.Groups[2].Value : null;
                continue;
            }

            var property = PropertyLine().Match(line);
            if (property.Success)
            {
                properties.Add(property.Groups[1].Value);
            }
        }

        return new ParsedScript(parent, properties);
    }
}
