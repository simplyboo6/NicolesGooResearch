using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Noggog;

// Phase 0 proof: create throwaway ESPs, write them, read them back, and fail if
// any field did not survive the round trip. The second mod also proves that an
// explicit master reference and a FormLink into an ESM survive.
var espPath = Path.Combine(Path.GetTempPath(), "GooBeltMutagenSpike.esp");
var masterEspPath = Path.Combine(Path.GetTempPath(), "GooBeltMutagenSpikeMaster.esp");
var checks = new List<(string Name, bool Passed)>();

try
{
    var mod = new SkyrimMod(ModKey.FromNameAndExtension("GooBeltMutagenSpike.esp"), SkyrimRelease.SkyrimSE);

    var workbench = mod.Keywords.AddNew();
    workbench.EditorID = "GooBeltSpikeForgeKeyword";
    workbench.Color = System.Drawing.Color.Black;

    var armor = mod.Armors.AddNew();
    armor.EditorID = "GooBeltSpikeArmor";
    armor.Name = "Goo Resistant Chastity Belt (spike)";
    armor.Description = "Spike record for the Mutagen round-trip check.";
    armor.ArmorRating = 12f;
    armor.Value = 500;
    armor.Weight = 4f;
    armor.BodyTemplate = new BodyTemplate
    {
        ArmorType = ArmorType.HeavyArmor,
        FirstPersonFlags = BipedObjectFlag.Body,
    };
    armor.WorldModel = new GenderedItem<ArmorModel?>(new ArmorModel(), new ArmorModel());
    armor.ObjectBounds = new ObjectBounds();
    armor.Keywords = new ExtendedList<IFormLinkGetter<IKeywordGetter>>
    {
        new FormLink<IKeywordGetter>(workbench.FormKey),
    };

    var cobj = mod.ConstructibleObjects.AddNew();
    cobj.EditorID = "GooBeltSpikeRecipe";
    cobj.WorkbenchKeyword = new FormLinkNullable<IKeywordGetter>(workbench.FormKey);
    cobj.CreatedObject = new FormLinkNullable<IConstructibleGetter>(armor.FormKey);
    cobj.CreatedObjectCount = 1;
    cobj.Items = new ExtendedList<ContainerEntry>
    {
        new()
        {
            Item = new ContainerItem
            {
                Item = new FormLink<IItemGetter>(armor.FormKey),
                Count = 1,
            },
        },
    };

    mod.WriteToBinary(espPath);

    var read = SkyrimMod.CreateFromBinary(espPath, SkyrimRelease.SkyrimSE);
    var readArmor = read.Armors.Single(a => a.EditorID == "GooBeltSpikeArmor");
    var readCobj = read.ConstructibleObjects.Single(c => c.EditorID == "GooBeltSpikeRecipe");
    var readKeyword = read.Keywords.Single(k => k.EditorID == "GooBeltSpikeForgeKeyword");

    checks.Add(("armor name", readArmor.Name?.String == armor.Name?.String));
    checks.Add(("armor rating", readArmor.ArmorRating == armor.ArmorRating));
    checks.Add(("armor keyword", readArmor.Keywords!.Single().FormKey == workbench.FormKey));
    checks.Add(("cobj created object", readCobj.CreatedObject.FormKey == armor.FormKey));
    checks.Add(("cobj workbench", readCobj.WorkbenchKeyword.FormKey == workbench.FormKey));
    checks.Add(("cobj item count", readCobj.Items!.Single().Item.Count == 1));
    checks.Add(("keyword editor id", readKeyword.EditorID == workbench.EditorID));
    checks.Add(("header form version", read.ModHeader.Stats.Version == 1.71f));

    var ddAssets = ModKey.FromNameAndExtension("Devious Devices - Assets.esm");
    var beltKeyword = new FormKey(ddAssets, 0x00003330);
    var masterMod = new SkyrimMod(ModKey.FromNameAndExtension("GooBeltMutagenSpikeMaster.esp"), SkyrimRelease.SkyrimSE);
    masterMod.ModHeader.MasterReferences.Add(new MasterReference { Master = ddAssets });
    var masterArmor = masterMod.Armors.AddNew();
    masterArmor.EditorID = "GooBeltSpikeMasterArmor";
    masterArmor.Keywords = new ExtendedList<IFormLinkGetter<IKeywordGetter>>
    {
        new FormLink<IKeywordGetter>(beltKeyword),
    };
    masterMod.WriteToBinary(masterEspPath);

    var readMaster = SkyrimMod.CreateFromBinary(masterEspPath, SkyrimRelease.SkyrimSE);
    checks.Add(("master reference", readMaster.ModHeader.MasterReferences.Single().Master == ddAssets));
    checks.Add(("master form link", readMaster.Armors.Single().Keywords!.Single().FormKey == beltKeyword));

    var failures = checks.Where(c => !c.Passed).Select(c => c.Name).ToArray();
    Console.WriteLine($"Wrote and re-read {espPath} and {masterEspPath}");
    if (failures.Length > 0)
    {
        Console.Error.WriteLine($"FAILED checks: {string.Join(", ", failures)}");
        return 1;
    }

    Console.WriteLine($"All {checks.Count} round-trip checks passed");
    return 0;
}
finally
{
    File.Delete(espPath);
    File.Delete(masterEspPath);
}
