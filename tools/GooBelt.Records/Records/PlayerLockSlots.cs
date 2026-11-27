using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Quest-object aliases that hold the player's locked devices (GooBelt_PlayerLockScript). The vanilla
// jail strip confiscates everything that is not a quest object. DD allows one device per type keyword, so one pair
// (inventory item and rendered item) per keyword covers every device the player can wear. Append only: alias IDs follow the order.
internal static class PlayerLockSlots
{
    // The aliases are the only ones of GooBelt_PlayerLocks, so IDs run on from 0.
    internal const uint FirstAliasId = 0;

    // The slot name (alias names GooBelt_PlayerLock_<Slot>_Inv and _Rend, script properties Lock<Slot>Inv and Lock<Slot>Rend) and the
    // DD device type keyword that selects it. The ring has no real type keyword (see NicoleRing).
    internal static readonly (string Slot, FormKey Keyword)[] Slots =
    [
        ("Belt", GameForms.ZadDeviousBelt),
        ("Bra", GameForms.ZadDeviousBra),
        ("Collar", GameForms.ZadDeviousCollar),
        ("ArmCuffs", GameForms.ZadDeviousArmCuffs),
        ("LegCuffs", GameForms.ZadDeviousLegCuffs),
        ("Suit", GameForms.ZadDeviousSuit),
        ("Gloves", GameForms.ZadDeviousGloves),
        ("Boots", GameForms.ZadDeviousBoots),
        ("Hood", GameForms.ZadDeviousHood),
        ("Gag", GameForms.ZadDeviousGag),
        ("HeavyBondage", GameForms.ZadDeviousHeavyBondage),
        ("Ring", FormIds.DeviousRing),
    ];

    internal static uint InventoryAliasId(int slot) => FirstAliasId + (uint)(slot * 2);

    internal static uint RenderedAliasId(int slot) => InventoryAliasId(slot) + 1;

    internal static uint NextAliasId => FirstAliasId + (uint)(Slots.Length * 2);

    internal static string AliasName(string slot, bool rendered) => $"GooBelt_PlayerLock_{slot}_{(rendered ? "Rend" : "Inv")}";

    internal static string PropertyName(string slot, bool rendered) => $"Lock{slot}{(rendered ? "Rend" : "Inv")}";

    internal static QuestAlias.Flag AliasFlags => QuestAlias.Flag.Optional | QuestAlias.Flag.QuestObject;
}
