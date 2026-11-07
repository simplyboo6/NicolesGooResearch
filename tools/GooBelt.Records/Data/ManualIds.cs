using Mutagen.Bethesda.Plugins;

namespace GooBelt.Records;

/// <summary>
/// FormID ownership for records authored in the tracked manual CK source.
/// Legacy scene references keep their existing IDs for save compatibility; anything new
/// created in Creation Kit must use the reserved manual range.
/// </summary>
internal static class ManualIds
{
    public const uint LegacyRefStart = 0x00082E;
    public const uint LegacyRefEnd = 0x000833;
    public const uint NewRecordStart = 0x00001000;

    public const string JournalRefEditorId = "GooBelt_JournalRef";
    public const string NicoleRefEditorId = "GooBelt_NicoleRef";
    public const string HouseInteriorEditorId = "GooBeltNicoleHouseInterior";
    public const string MapMarkerRefEditorId = "GooBelt_NicoleHouseMapMarker";
    public const string ForgeRefEditorId = "GooBelt_Forge";
    public const string SmelterRefEditorId = "GooBelt_Smelter";

    public static readonly FormKey JournalRef = Id(0x000832);
    public static readonly FormKey NicoleRef = Id(0x000833);

    public static bool IsLegacyRef(uint id) => id is >= LegacyRefStart and <= LegacyRefEnd;

    public static bool IsCodeOwnedId(uint id) => id < NewRecordStart && !IsLegacyRef(id);

    private static FormKey Id(uint id) => new(GameForms.GooBelt, id);
}
