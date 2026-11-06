using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class Factions
{
    public const string NicoleHouseEditorId = "GooBelt_NicoleHouseFaction";

    // CK only lists a faction in the Owner dropdown when Can Be Owner is ticked. It is a required
    // flag for the house cell and furniture ownership, not a default.
    public static readonly Faction.FactionFlag NicoleHouseOwnerFlag = Faction.FactionFlag.CanBeOwner;

    // Code owns the faction record so the welcome mechanic can use a typed FormKey instead of
    // looking the record up by load-order-dependent local ID. The manual source carries a stub at
    // the same FormKey so CK can author ownership and membership against it.
    public static Faction BuildNicoleHouseFaction(SkyrimMod mod)
    {
        var faction = mod.Factions.AddNew().WithFormKey(FormIds.NicoleHouseFaction);
        faction.EditorID = NicoleHouseEditorId;
        faction.Name = "Nicole's Household";
        faction.Flags = NicoleHouseOwnerFlag;
        faction.Ranks.Add(new Rank { Number = 0 });
        return faction;
    }
}
