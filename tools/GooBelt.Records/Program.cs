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

    Dump.Run(dumpPath);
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

    var result = GooBeltBuilder.Build();
    result.Mod.BeginWrite.ToPath(output).WithLoadOrder(loadOrder).Write();
    HeaderFix.FixRecordCount(output, result.DonorRecordCount);
    SeqFile.Write(result.Mod, output);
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

static void PrintUsage(TextWriter writer)
{
    writer.WriteLine("Usage:");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records [--output <path>]");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --verify [<plugin>]");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --dump [<plugin>]");
    writer.WriteLine("  dotnet run --project tools/GooBelt.Records -- --help");
}
