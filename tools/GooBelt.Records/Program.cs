using GooBelt.Records;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

var output = ResolveOutput(args);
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

var mod = RecordBuilder.Build();
mod.BeginWrite.ToPath(output).WithLoadOrder(loadOrder).Write();
HeaderFix.FixRecordCount(output, Environment.GetEnvironmentVariable("GOOBELT_CK_SOURCE"));
SeqFile.Write(mod, output);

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

static string ResolveOutput(string[] arguments)
{
    if (arguments.Length == 0)
    {
        return Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "build", "GooBelt.esp"));
    }

    if (arguments.Length == 2 && arguments[0] == "--output")
    {
        return Path.GetFullPath(arguments[1]);
    }

    Console.Error.WriteLine("Usage: dotnet run --project tools/GooBelt.Records [--output <path>]");
    Environment.Exit(2);
    return string.Empty;
}
