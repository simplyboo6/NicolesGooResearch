using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

internal static class Packages
{
    /// <summary>
    /// Builds Nicole's 24-hour routine from concrete vanilla packages so the procedure trees
    /// (travel, sandbox, eat, sleep) are engine-authored. The forge and smelter packages use
    /// the SandboxWorking template; the inside packages target the house interior cell.
    /// </summary>
    public static IReadOnlyList<FormKey> BuildNicolePackages(SkyrimMod mod, SkyrimMod skyrim)
    {
        var forge = FindReference(mod, ManualIds.ForgeRefEditorId);
        var smelter = FindReference(mod, ManualIds.SmelterRefEditorId);
        var interior = FindInteriorCell(mod);

        var workForge = Copy(
            mod,
            skyrim,
            GameForms.NicoleWorkPackageSource,
            FormIds.NicoleWorkForgePackage,
            "GooBelt_NicoleWorkForgePackage");
        Configure(workForge, hour: 8, durationMinutes: 360);
        SetReferenceLocation(workForge, forge.FormKey, radius: 600);
        mod.Packages.Add(workForge);

        var workSmelter = Copy(
            mod,
            skyrim,
            GameForms.NicoleWorkPackageSource,
            FormIds.NicoleWorkSmelterPackage,
            "GooBelt_NicoleWorkSmelterPackage");
        Configure(workSmelter, hour: 14, durationMinutes: 360);
        SetReferenceLocation(workSmelter, smelter.FormKey, radius: 600);
        mod.Packages.Add(workSmelter);

        var relax = Copy(
            mod,
            skyrim,
            GameForms.NicoleEatPackageSource,
            FormIds.NicoleRelaxPackage,
            "GooBelt_NicoleRelaxPackage");
        Configure(relax, hour: 20, durationMinutes: 240);
        SetCellLocation(relax, interior.FormKey, radius: 500);
        mod.Packages.Add(relax);

        var sleep = Copy(
            mod,
            skyrim,
            GameForms.NicoleSleepPackageSource,
            FormIds.NicoleSleepPackage,
            "GooBelt_NicoleSleepPackage");
        Configure(sleep, hour: 0, durationMinutes: 480);
        SetCellLocation(sleep, interior.FormKey, radius: 500);
        // Alvor's vanilla sleep package locks the house door; Nicole must not lock the player out.
        SetBool(sleep, index: 13, value: false); // Warn Before Locking?
        SetBool(sleep, index: 15, value: false); // Lock Doors?
        mod.Packages.Add(sleep);

        return
        [
            workForge.FormKey,
            workSmelter.FormKey,
            relax.FormKey,
            sleep.FormKey,
        ];
    }

    /// <summary>
    /// Nicole's Elope forcegreet: vanilla's post-wedding forcegreet (07D3A8: MustComplete, OncePerDay, the forcegreet template, the player as
    /// target) pointed at our own topic and gated on the marriage state alone (the copy's own condition tested a vanilla stage).
    /// </summary>
    public static Package BuildElopeForcegreet(SkyrimMod mod, SkyrimMod skyrim, FormKey topic, Condition stateCondition)
    {
        var package = Copy(mod, skyrim, GameForms.MarriageForcegreetPackageSource, FormIds.ElopePackage, "GooBelt_NicoleElopeForcegreetPackage");
        package.OwnerQuest = new FormLinkNullable<IQuestGetter>(FormIds.NicoleMarriageQuest);
        package.Conditions.Clear();
        package.Conditions.Add(stateCondition);
        if (!package.Data.TryGetValue(ForcegreetTopicIndex, out var data) || data is not PackageDataTopic topics)
        {
            throw new InvalidDataException($"Package {package.EditorID} has no topic data at index {ForcegreetTopicIndex}.");
        }

        topics.Topics.Clear();
        topics.Topics.Add(new TopicReference { Reference = new FormLink<IDialogTopicGetter>(topic) });
        mod.Packages.Add(package);
        return package;
    }

    // The forcegreet package's topic data entry (verified by --dump on 07D3A8: data[7] is its one PackageDataTopic).
    private const sbyte ForcegreetTopicIndex = 7;

    private static Package Copy(
        SkyrimMod mod,
        SkyrimMod skyrim,
        FormKey sourceKey,
        FormKey targetKey,
        string editorId)
    {
        var source = skyrim.Packages.SingleOrDefault(package => package.FormKey == sourceKey)
            ?? throw new InvalidDataException($"Vanilla package source {sourceKey} is missing.");
        var package = source.DeepCopy();
        package.WithFormKey(targetKey);
        package.EditorID = editorId;
        // The vanilla sources are service packages; Nicole must not become a vendor.
        package.Flags &= ~Package.Flag.OffersServices;
        return package;
    }

    private static void Configure(Package package, sbyte hour, int durationMinutes)
    {
        package.ScheduleHour = hour;
        package.ScheduleMinute = -1;
        package.ScheduleDurationInMinutes = durationMinutes;
    }

    private static void SetReferenceLocation(Package package, FormKey reference, uint radius, sbyte index = 0) =>
        SetLocation(
            package,
            new LocationTarget { Link = new FormLink<IPlacedGetter>(reference) },
            radius,
            index);

    private static void SetCellLocation(Package package, FormKey cell, uint radius) =>
        SetLocation(
            package,
            new LocationCell { Link = new FormLink<ICellGetter>(cell) },
            radius);

    private static void SetLocation(Package package, ALocationTarget target, uint radius, sbyte index = 0)
    {
        if (!package.Data.TryGetValue(index, out var data) || data is not PackageDataLocation location)
        {
            throw new InvalidDataException(
                $"Package {package.EditorID} has no location data at index {index}.");
        }

        location.Location.Target = target;
        location.Location.Radius = radius;
    }

    private static void SetBool(Package package, int index, bool value)
    {
        if (!package.Data.TryGetValue((sbyte)index, out var data) || data is not PackageDataBool boolean)
        {
            throw new InvalidDataException(
                $"Package {package.EditorID} has no bool data at index {index}.");
        }

        boolean.Data = value;
    }

    private static IPlacedGetter FindReference(SkyrimMod mod, string editorId) =>
        ManualSource.AllCells(mod)
            .SelectMany(cell => cell.Persistent.Concat(cell.Temporary))
            .SingleOrDefault(reference => reference.EditorID == editorId)
        ?? throw new InvalidDataException($"Manual source is missing the {editorId} reference.");

    private static ICellGetter FindInteriorCell(SkyrimMod mod) =>
        ManualSource.AllCells(mod)
            .SingleOrDefault(cell => cell.EditorID == ManualIds.HouseInteriorEditorId
                && cell.Flags.HasFlag(Cell.Flag.IsInteriorCell))
        ?? throw new InvalidDataException(
            $"Manual source is missing the {ManualIds.HouseInteriorEditorId} interior cell.");
}
