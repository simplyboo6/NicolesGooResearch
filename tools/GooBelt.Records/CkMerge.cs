using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class CkMerge
{
    // Merge the CK-authored cell back into a freshly generated plugin:
    // terrain, navmeshes, and the placement of the GooBelt placed references.
    public static uint? Apply(SkyrimMod mod, string donorPath)
    {
        if (!File.Exists(donorPath))
        {
            return null;
        }

        var donor = SkyrimMod.CreateFromBinary(donorPath, SkyrimRelease.SkyrimSE);
        var donorCell = donor.EnumerateMajorRecords<ICellGetter>()
            .FirstOrDefault(cell => cell.FormKey == GameForms.ShackCell);
        var targetCell = mod.Worldspaces
            .SelectMany(world => world.SubCells)
            .SelectMany(block => block.Items)
            .SelectMany(subBlock => subBlock.Items)
            .FirstOrDefault(cell => cell.FormKey == GameForms.ShackCell);
        if (donorCell is null || targetCell is null)
        {
            return null;
        }

        if (donorCell.Landscape is not null)
        {
            targetCell.Landscape = donorCell.Landscape.DeepCopy();
        }

        targetCell.NavigationMeshes.Clear();
        foreach (var navmesh in donorCell.NavigationMeshes)
        {
            targetCell.NavigationMeshes.Add(navmesh.DeepCopy());
        }

        var donorRefs = donorCell.Temporary
            .Concat(donorCell.Persistent)
            .OfType<IPlacedGetter>()
            .Where(reference => reference.EditorID?.StartsWith("GooBelt_", StringComparison.Ordinal) == true)
            .GroupBy(reference => reference.EditorID!)
            .ToDictionary(group => group.Key, group => group.First());

        foreach (var targetRef in targetCell.Temporary.Concat(targetCell.Persistent).OfType<IPlaced>())
        {
            if (targetRef.EditorID is null ||
                !donorRefs.TryGetValue(targetRef.EditorID, out var donorRef))
            {
                continue;
            }

            targetRef.Placement = new Placement
            {
                Position = donorRef.Placement.Position,
                Rotation = donorRef.Placement.Rotation,
            };
            targetRef.Scale = donorRef.Scale;
        }

        return donor.ModHeader.Stats.NumRecords;
    }
}
