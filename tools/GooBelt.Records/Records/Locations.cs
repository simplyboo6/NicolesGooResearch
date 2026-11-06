using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class Locations
{
    public const string NicoleHouseEditorId = "GooBelt_NicoleHouseLocation";

    // The exterior door is already placed and code-owned scene content; reusing it keeps
    // the code-owned record at one FormID while giving the location a fast-travel marker.
    private static PlacedObject FindExteriorDoor(SkyrimMod mod)
    {
        var interior = ManualSource.AllCells(mod).SingleOrDefault(cell =>
            cell.EditorID == ManualIds.HouseInteriorEditorId
            && cell.Flags.HasFlag(Cell.Flag.IsInteriorCell));
        var interiorDoor = interior?.Persistent
            .OfType<PlacedObject>()
            .FirstOrDefault(reference => reference.TeleportDestination is not null);

        // The exterior door is the placed object that teleports back into the interior door.
        return ManualSource.AllCells(mod)
            .SelectMany(cell => cell.Persistent.Concat(cell.Temporary))
            .OfType<PlacedObject>()
            .SingleOrDefault(reference =>
                reference.FormKey != interiorDoor?.FormKey
                && reference.TeleportDestination?.Door.FormKeyNullable == interiorDoor?.FormKey)
            ?? throw new InvalidDataException("Manual source is missing the exterior house door.");
    }

    // Adds the code-owned house location and points it at the exterior door as the fast-
    // travel marker. The location record itself is added in the target plugin, so CK does
    // not need to author it.
    public static void BuildNicoleHouseLocation(SkyrimMod mod)
    {
        var exteriorDoor = FindExteriorDoor(mod);
        var location = mod.Locations.AddNew().WithFormKey(FormIds.NicoleHouseLocation);
        location.EditorID = NicoleHouseEditorId;
        location.Name = "Nicole's House";
        location.WorldLocationMarkerRef = new FormLinkNullable<IPlacedSimpleGetter>(exteriorDoor.FormKey);

        var interior = ManualSource.AllMutableCells(mod).SingleOrDefault(cell =>
            cell.EditorID == ManualIds.HouseInteriorEditorId
            && cell.Flags.HasFlag(Cell.Flag.IsInteriorCell))
            ?? throw new InvalidDataException($"Manual source is missing the {ManualIds.HouseInteriorEditorId} interior cell.");

        interior.Location = new FormLinkNullable<ILocationGetter>(location.FormKey);
    }
}
