using System.Text;
using GooBelt.Records;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

// Each command's argument counts include the flag itself. The shared error handling lives in Run below.
var commands = new Command[]
{
    new(["--help", "-h"], int.MaxValue, _ =>
    {
        PrintUsage(Console.Out);
        return 0;
    }),
    new(["--bootstrap-source"], 3, commandArgs =>
    {
        var fullPath = commandArgs.Length >= 2 ? Path.GetFullPath(commandArgs[1]) : DefaultOutputPath();
        var sourcePath = commandArgs.Length >= 3 ? Path.GetFullPath(commandArgs[2]) : DefaultManualSourcePath();
        ManualSourceRepair.Bootstrap(fullPath, sourcePath);
        Console.WriteLine($"Wrote manual source: {sourcePath}");
        return 0;
    }),
    new(["--add-source-stubs"], 2, commandArgs =>
    {
        var sourcePath = SourcePathArgument(commandArgs);
        ManualSourceRepair.EnsureStubs(sourcePath);
        Console.WriteLine($"Source stubs present: {sourcePath}");
        return 0;
    }),
    new(["--prune-test-overrides"], 2, commandArgs =>
    {
        ManualSourceRepair.PruneTestOverrides(SourcePathArgument(commandArgs));
        return 0;
    }),
    new(["--repair-house-marker"], 2, commandArgs =>
    {
        ManualSourceRepair.RepairHouseMarker(SourcePathArgument(commandArgs));
        return 0;
    }),
    new(["--verify-source"], 2, commandArgs =>
    {
        var sourcePath = SourcePathArgument(commandArgs);
        ManualSource.Load(sourcePath);
        Console.WriteLine($"PASS: manual source verified ({sourcePath})");
        return 0;
    }),
    new(["--write-papyrus-ids"], 2, commandArgs =>
    {
        var idsPath = commandArgs.Length == 2 ? Path.GetFullPath(commandArgs[1]) : DefaultPapyrusIdsPath();
        File.WriteAllText(idsPath, PapyrusFormIds.Render());
        Console.WriteLine($"Wrote Papyrus FormIDs: {idsPath}");
        return 0;
    }),
    new(["--write-native-pairs"], 2, commandArgs =>
    {
        var pairsPath = commandArgs.Length == 2 ? Path.GetFullPath(commandArgs[1]) : DefaultNativePairsPath();
        File.WriteAllText(pairsPath, ArmoredPairsHeader.Render());
        Console.WriteLine($"Wrote native armored pairs: {pairsPath}");
        return 0;
    }),
    new(["--write-voice-manifest"], 2, commandArgs =>
    {
        var manifestPath = commandArgs.Length == 2 ? Path.GetFullPath(commandArgs[1]) : DefaultVoiceManifestPath();
        var directory = Path.GetDirectoryName(manifestPath);
        if (directory is not null)
        {
            Directory.CreateDirectory(directory);
        }

        var rendered = VoiceManifest.Render(GooBeltBuilder.Build().Mod, VerifyPaths.RepoRoot());
        File.WriteAllText(manifestPath, rendered, new UTF8Encoding(false));
        Console.WriteLine($"Wrote voice manifest: {manifestPath}");
        return 0;
    }),
    new(["--dump"], 2, commandArgs =>
    {
        var dumpPath = commandArgs.Length == 2 ? Path.GetFullPath(commandArgs[1]) : DefaultOutputPath();
        if (!PluginExists(dumpPath))
        {
            return 1;
        }

        Dump.Run(dumpPath, null);
        return 0;
    }),
    // The area list is mandatory, so this is the one command with a minimum argument count.
    new(["--dump-area"], 3, commandArgs =>
    {
        if (!Dump.TryParseAreas(commandArgs[1], out var areas, out var areaError))
        {
            Console.Error.WriteLine($"error: {areaError}");
            return 2;
        }

        var dumpPath = commandArgs.Length == 3 ? Path.GetFullPath(commandArgs[2]) : DefaultOutputPath();
        if (!PluginExists(dumpPath))
        {
            return 1;
        }

        Dump.Run(dumpPath, areas);
        return 0;
    }, MinArgs: 2),
    new(["--verify"], 2, commandArgs =>
    {
        var verifyPath = commandArgs.Length == 2 ? Path.GetFullPath(commandArgs[1]) : DefaultOutputPath();
        return PluginExists(verifyPath) ? VerifyAndReport(verifyPath) : 1;
    }),
    // The build, with an optional output path; the invocation without arguments (below) builds to the default one.
    new(["--output"], 2, commandArgs => Build(commandArgs[1]), MinArgs: 2),
};

if (args.Length == 0)
{
    return Run(new Command([], 0, _ => Build(null), MinArgs: 0), args);
}

var command = commands.FirstOrDefault(candidate => candidate.Flags.Contains(args[0]));
if (command is null)
{
    PrintUsage(Console.Error);
    return 2;
}

return Run(command, args);

static int Run(Command command, string[] args)
{
    if (args.Length < command.MinArgs || args.Length > command.MaxArgs)
    {
        PrintUsage(Console.Error);
        return 2;
    }

    try
    {
        return command.Handler(args);
    }
    catch (Exception ex) when (ex is FileNotFoundException or InvalidDataException or InvalidOperationException)
    {
        Console.Error.WriteLine($"error: {ex.Message}");
        return 1;
    }
}

static bool PluginExists(string path)
{
    if (File.Exists(path))
    {
        return true;
    }

    Console.Error.WriteLine($"error: plugin not found: {path}");
    return false;
}

static string SourcePathArgument(string[] commandArgs) =>
    commandArgs.Length == 2 ? Path.GetFullPath(commandArgs[1]) : DefaultManualSourcePath();

static int Build(string? outputArgument)
{
    var output = outputArgument is null
        ? DefaultOutputPath()
        : Path.GetFullPath(outputArgument);
    var outputDirectory = Path.GetDirectoryName(output);
    if (outputDirectory is not null)
    {
        Directory.CreateDirectory(outputDirectory);
    }

    var loadOrder = new LoadOrder<IModListingGetter<ISkyrimModGetter>>();
    foreach (var master in GameForms.Masters)
    {
        loadOrder.Add(new ModListing<ISkyrimModGetter>(master, new SkyrimMod(master, SkyrimRelease.SkyrimSE), true, string.Empty));
    }

    var result = GooBeltBuilder.Build();
    result.Mod.BeginWrite.ToPath(output).WithLoadOrder(loadOrder).Write();
    HeaderFix.FixRecordCount(output);
    HeaderFix.FixNextFormId(output, result.NextFormId);
    SeqFile.Write(result.Mod, output);
    KsHairPatch.Write(output);
    TemperingPatch.Write(output);
    return VerifyAndReport(output);
}

static int VerifyAndReport(string output)
{
    var (checks, failures) = EspVerifier.Verify(output);
    if (failures.Count > 0)
    {
        Console.Error.WriteLine($"FAILED: {failures.Count} of {checks} checks failed for {output}");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"  - {failure}");
        }

        return 1;
    }

    Console.WriteLine($"PASS: {checks} checks ({output})");
    return 0;
}

static string DefaultOutputPath() =>
    Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "build", "GooBelt.esp"));

static string DefaultPapyrusIdsPath() =>
    Path.GetFullPath(Path.Combine(VerifyPaths.RepoRoot(), PapyrusFormIds.RelativePath));

static string DefaultNativePairsPath() =>
    Path.GetFullPath(Path.Combine(VerifyPaths.RepoRoot(), ArmoredPairsHeader.RelativePath));

static string DefaultVoiceManifestPath() =>
    Path.GetFullPath(Path.Combine(VerifyPaths.RepoRoot(), VoiceManifest.ManifestRelativePath));

static string DefaultManualSourcePath() =>
    Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "assets", "ck", "GooBelt.esp"));

static void PrintUsage(TextWriter writer)
{
    writer.WriteLine("Usage:");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records [--output <path>]");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --verify [<plugin>]");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --dump [<plugin>]");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --dump-area <area[,area...]> [<plugin>]");
    writer.WriteLine("    areas: quests, armors, armor-addons, textures, dialogue, npcs, factions,");
    writer.WriteLine("           voice-types, packages, locations, cells, globals, all");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --bootstrap-source [<full-plugin>] [<source>]");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --add-source-stubs [<source>]");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --prune-test-overrides [<source>]");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --repair-house-marker [<source>]");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --verify-source [<source>]");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --write-papyrus-ids [<path>]");
    writer.WriteLine("    writes Scripts/Source/GooBelt_FormIds.psc (default) from Papyrus/PapyrusFormIds.cs");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --write-native-pairs [<path>]");
    writer.WriteLine("    writes native/src/ArmoredPairs.generated.h (default): the armored Soul-Goo inventory/rendered FormID pairs");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --write-voice-manifest [<path>]");
    writer.WriteLine("    writes tools/voice/lines.json (default): Nicole's spoken lines and their voice file names");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --help");
}

internal sealed record Command(string[] Flags, int MaxArgs, Func<string[], int> Handler, int MinArgs = 1);
