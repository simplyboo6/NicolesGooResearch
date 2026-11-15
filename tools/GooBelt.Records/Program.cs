using GooBelt.Records;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

if (args.Length > 0 && (args[0] == "--help" || args[0] == "-h"))
{
    PrintUsage(Console.Out);
    return 0;
}

if (args.Length >= 1 && args[0] == "--bootstrap-source")
{
    if (args.Length > 3)
    {
        PrintUsage(Console.Error);
        return 2;
    }

    var fullPath = args.Length >= 2 ? Path.GetFullPath(args[1]) : DefaultOutputPath();
    var sourcePath = args.Length >= 3 ? Path.GetFullPath(args[2]) : DefaultManualSourcePath();
    try
    {
        ManualSource.Bootstrap(fullPath, sourcePath);
        Console.WriteLine($"Wrote manual source: {sourcePath}");
        return 0;
    }
    catch (Exception ex) when (ex is FileNotFoundException or InvalidDataException or InvalidOperationException)
    {
        Console.Error.WriteLine($"error: {ex.Message}");
        return 1;
    }
}

if (args.Length >= 1 && args[0] == "--add-source-stubs")
{
    if (args.Length > 2)
    {
        PrintUsage(Console.Error);
        return 2;
    }

    var sourcePath = args.Length == 2 ? Path.GetFullPath(args[1]) : DefaultManualSourcePath();
    try
    {
        ManualSource.EnsureStubs(sourcePath);
        Console.WriteLine($"Source stubs present: {sourcePath}");
        return 0;
    }
    catch (Exception ex) when (ex is FileNotFoundException or InvalidDataException or InvalidOperationException)
    {
        Console.Error.WriteLine($"error: {ex.Message}");
        return 1;
    }
}

if (args.Length >= 1 && args[0] == "--prune-test-overrides")
{
    if (args.Length > 2)
    {
        PrintUsage(Console.Error);
        return 2;
    }

    var sourcePath = args.Length == 2 ? Path.GetFullPath(args[1]) : DefaultManualSourcePath();
    try
    {
        ManualSource.PruneTestOverrides(sourcePath);
        return 0;
    }
    catch (Exception ex) when (ex is FileNotFoundException or InvalidDataException or InvalidOperationException)
    {
        Console.Error.WriteLine($"error: {ex.Message}");
        return 1;
    }
}

if (args.Length >= 1 && args[0] == "--repair-house-marker")
{
    if (args.Length > 2)
    {
        PrintUsage(Console.Error);
        return 2;
    }

    var sourcePath = args.Length == 2 ? Path.GetFullPath(args[1]) : DefaultManualSourcePath();
    try
    {
        ManualSource.RepairHouseMarker(sourcePath);
        return 0;
    }
    catch (Exception ex) when (ex is FileNotFoundException or InvalidDataException or InvalidOperationException)
    {
        Console.Error.WriteLine($"error: {ex.Message}");
        return 1;
    }
}

if (args.Length >= 1 && args[0] == "--verify-source")
{
    if (args.Length > 2)
    {
        PrintUsage(Console.Error);
        return 2;
    }

    var sourcePath = args.Length == 2 ? Path.GetFullPath(args[1]) : DefaultManualSourcePath();
    try
    {
        ManualSource.Load(sourcePath);
        Console.WriteLine($"PASS: manual source verified ({sourcePath})");
        return 0;
    }
    catch (Exception ex) when (ex is FileNotFoundException or InvalidDataException)
    {
        Console.Error.WriteLine($"error: {ex.Message}");
        return 1;
    }
}

if (args.Length >= 1 && args[0] == "--write-papyrus-ids")
{
    if (args.Length > 2)
    {
        PrintUsage(Console.Error);
        return 2;
    }

    var idsPath = args.Length == 2 ? Path.GetFullPath(args[1]) : DefaultPapyrusIdsPath();
    File.WriteAllText(idsPath, PapyrusFormIds.Render());
    Console.WriteLine($"Wrote Papyrus FormIDs: {idsPath}");
    return 0;
}

if (args.Length >= 1 && args[0] == "--dump")
{
    if (args.Length > 2)
    {
        PrintUsage(Console.Error);
        return 2;
    }

    var dumpPath = args.Length == 2 ? Path.GetFullPath(args[1]) : DefaultOutputPath();
    if (!File.Exists(dumpPath))
    {
        Console.Error.WriteLine($"error: plugin not found: {dumpPath}");
        return 1;
    }

    Dump.Run(dumpPath, null);
    return 0;
}

if (args.Length >= 1 && args[0] == "--dump-area")
{
    if (args.Length != 2 && args.Length != 3)
    {
        PrintUsage(Console.Error);
        return 2;
    }

    if (!Dump.TryParseAreas(args[1], out var areas, out var areaError))
    {
        Console.Error.WriteLine($"error: {areaError}");
        return 2;
    }

    var dumpPath = args.Length == 3 ? Path.GetFullPath(args[2]) : DefaultOutputPath();
    if (!File.Exists(dumpPath))
    {
        Console.Error.WriteLine($"error: plugin not found: {dumpPath}");
        return 1;
    }

    Dump.Run(dumpPath, areas);
    return 0;
}

if (args.Length >= 1 && args[0] == "--verify")
{
    if (args.Length > 2)
    {
        PrintUsage(Console.Error);
        return 2;
    }

    var verifyPath = args.Length == 2 ? Path.GetFullPath(args[1]) : DefaultOutputPath();
    if (!File.Exists(verifyPath))
    {
        Console.Error.WriteLine($"error: plugin not found: {verifyPath}");
        return 1;
    }

    return VerifyAndReport(verifyPath);
}

if (args.Length == 0)
{
    return Build(null);
}

if (args.Length == 2 && args[0] == "--output")
{
    return Build(args[1]);
}

PrintUsage(Console.Error);
return 2;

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

    try
    {
        var result = GooBeltBuilder.Build();
        result.Mod.BeginWrite.ToPath(output).WithLoadOrder(loadOrder).Write();
        HeaderFix.FixRecordCount(output);
        HeaderFix.FixNextFormId(output, result.NextFormId);
        SeqFile.Write(result.Mod, output);
        return VerifyAndReport(output);
    }
    catch (Exception ex) when (ex is FileNotFoundException or InvalidDataException or InvalidOperationException)
    {
        Console.Error.WriteLine($"error: {ex.Message}");
        return 1;
    }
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
    Path.GetFullPath(Path.Combine(ContentVerifier.RepoRoot(), PapyrusFormIds.RelativePath));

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
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --help");
}
