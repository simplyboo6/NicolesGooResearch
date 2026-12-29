using System.Text;
using Mutagen.Bethesda.Plugins;

namespace GooBelt.Records;

/// <summary>
/// The FormIDs Papyrus looks up at runtime, rendered as Scripts/Source/GooBelt_FormIds.psc so the scripts never
/// hard-code a number the generator owns. Regenerate with <c>--write-papyrus-ids</c>; PapyrusFormIdsVerifier fails
/// when the committed file differs from <see cref="Render"/>.
/// </summary>
internal static class PapyrusFormIds
{
    internal const string RelativePath = "Scripts/Source/GooBelt_FormIds.psc";

    internal sealed record Entry(string Name, FormKey Key, string Comment);

    // Papyrus function name per plugin file the entries refer to, in emission order.
    internal static readonly (string Name, ModKey Plugin)[] Plugins =
    [
        ("GooBeltPlugin", GameForms.GooBelt),
        ("DeviousIntegrationPlugin", GameForms.DeviousIntegration),
        ("UnforgivingDevicesPlugin", GameForms.UnforgivingDevices),
        ("SkyrimPlugin", GameForms.Skyrim),
        ("DeviousCursesPlugin", GameForms.DeviousCurses),
    ];

    // The explicit export list: add an entry here and regenerate to expose another ID to Papyrus.
    internal static readonly Entry[] Entries =
    [
        new("DdLibsId", GameForms.DdLibsQuest, "Devious Devices' zadLibs quest."),
        new("UdMainId", GameForms.UdCustomDeviceQuest, "Unforgiving Devices' UDCustomDeviceMain quest."),
        new("ConcentratedGooId", GameForms.ConcentratedGoo, "Unforgiving Devices' Concentrated Black Goo ingredient."),
        new("UdEvolveExplosionSpellId", GameForms.UdEvolveExplosionSpell, "Unforgiving Devices' evolution hit-effect spell, the conjuration effect around a wearer whose device evolves."),
        new("WardedMonitorId", FormIds.WardedMonitor, "The Warded monitor quest."),
        new("GuardMonitorId", FormIds.GuardMonitor, "The guard monitor quest."),
        new("GooProtectionQuestId", FormIds.GooProtectionQuest, "The Goo Protection quest."),
        new("WardedBeltInventoryId", FormIds.WardedBeltInventory, "The Warded belt's inventory item."),
        new("WardedBraInventoryId", FormIds.WardedBraInventory, "The Warded bra's inventory item."),
        new("WardedCollarInventoryId", FormIds.WardedCollarInventory, "The Warded collar's inventory item."),
        new("WardedArmCuffsInventoryId", FormIds.WardedArmCuffsInventory, "The Warded arm cuffs' inventory item."),
        new("WardedLegCuffsInventoryId", FormIds.WardedLegCuffsInventory, "The Warded leg cuffs' inventory item."),
        new("BondageMonitorId", FormIds.BondageMonitor, "The bondage monitor quest."),
        new("BondageCombatAbilityId", FormIds.BondageCombatAbility, "The hidden combat ability of the bondage monitor."),
        new("SoulGooMonitorId", FormIds.SoulGooMonitor, "The Soul-Goo monitor quest."),
        new("DeviceKeywordId", FormIds.DeviceKeyword, "On every rendered and inventory record of ours."),
        new("ArmorCuirassId", GameForms.ArmorCuirass, "Skyrim.esm ArmorCuirass keyword."),
        new("LocTypeDungeonId", GameForms.LocTypeDungeon, "Skyrim.esm LocTypeDungeon keyword."),
        new("LocTypeCityId", GameForms.LocTypeCity, "Skyrim.esm LocTypeCity keyword."),
        new("LocTypeTownId", GameForms.LocTypeTown, "Skyrim.esm LocTypeTown keyword."),
        new("LocTypeInnId", GameForms.LocTypeInn, "Skyrim.esm LocTypeInn keyword."),
        new("LocTypeDwellingId", GameForms.LocTypeDwelling, "Skyrim.esm LocTypeDwelling keyword."),
        new("LocTypeHouseId", GameForms.LocTypeHouse, "Skyrim.esm LocTypeHouse keyword."),
        new("LocTypePlayerHouseId", GameForms.LocTypePlayerHouse, "Skyrim.esm LocTypePlayerHouse keyword."),
        new("LocTypeFalmerHiveId", GameForms.LocTypeFalmerHive, "Skyrim.esm LocTypeFalmerHive keyword."),
        new("LocTypeWarlockLairId", GameForms.LocTypeWarlockLair, "Skyrim.esm LocTypeWarlockLair keyword."),
        new("LocTypeVampireLairId", GameForms.LocTypeVampireLair, "Skyrim.esm LocTypeVampireLair keyword."),
        new("DcWardCharmId", GameForms.DcWardCharm, "Devious Curses' ward charm; resolved at runtime, never a master."),
        new("ImplantInventoryId", FormIds.ImplantInventory, "The Dwemer Implant's inventory item."),
        new("ImplantRenderedId", FormIds.ImplantRendered, "The Dwemer Implant's rendered device."),
        new("AutonomousMasterId", FormIds.AutonomousMasterQuest, "The Autonomous Master controller quest."),
        new("AutonomousBeltInventoryId", FormIds.AutonomousBeltInventory, "The Autonomous Master's belt inventory item."),
        new("AutonomousBeltRenderedId", FormIds.AutonomousBeltRendered, "The Autonomous Master's belt rendered device."),
        new("AutonomousPetSuitInventoryId", FormIds.AutonomousPetSuitInventory, "The Autonomous Master's Pet suit inventory item."),
        new("AutonomousPetSuitRenderedId", FormIds.AutonomousPetSuitRendered, "The Autonomous Master's Pet suit rendered device."),
        new("AutonomousPetMarkId", FormIds.AutonomousPetMark, "The Autonomous Master's Pet destination mark."),
        new("AutonomousBraInventoryId", FormIds.AutonomousBraInventory, "The Autonomous Master's Steel Bra inventory item."),
        new("AutonomousBraRenderedId", FormIds.AutonomousBraRendered, "The Autonomous Master's Steel Bra rendered device."),
        new("AutonomousCollarInventoryId", FormIds.AutonomousCollarInventory, "The Autonomous Master's posture collar inventory item."),
        new("AutonomousCollarRenderedId", FormIds.AutonomousCollarRendered, "The Autonomous Master's posture collar rendered device."),
        new("AutonomousArmCuffsInventoryId", FormIds.AutonomousArmCuffsInventory, "The Autonomous Master's arm cuffs inventory item."),
        new("AutonomousArmCuffsRenderedId", FormIds.AutonomousArmCuffsRendered, "The Autonomous Master's arm cuffs rendered device."),
        new("AutonomousLegCuffsInventoryId", FormIds.AutonomousLegCuffsInventory, "The Autonomous Master's leg cuffs inventory item."),
        new("AutonomousLegCuffsRenderedId", FormIds.AutonomousLegCuffsRendered, "The Autonomous Master's leg cuffs rendered device."),
        new("AutonomousGenitalPiercingInventoryId", FormIds.AutonomousGenitalPiercingInventory, "The Autonomous Master's genital piercing inventory item."),
        new("AutonomousGenitalPiercingRenderedId", FormIds.AutonomousGenitalPiercingRendered, "The Autonomous Master's genital piercing rendered device."),
        new("AutonomousNipplePiercingInventoryId", FormIds.AutonomousNipplePiercingInventory, "The Autonomous Master's nipple piercings inventory item."),
        new("AutonomousNipplePiercingRenderedId", FormIds.AutonomousNipplePiercingRendered, "The Autonomous Master's nipple piercings rendered device."),
        new("AutonomousPlugVaginalInventoryId", FormIds.AutonomousPlugVaginalInventory, "The Autonomous Master's vaginal plug inventory item."),
        new("AutonomousPlugVaginalRenderedId", FormIds.AutonomousPlugVaginalRendered, "The Autonomous Master's vaginal plug rendered device."),
        new("AutonomousPlugAnalInventoryId", FormIds.AutonomousPlugAnalInventory, "The Autonomous Master's anal plug inventory item."),
        new("AutonomousPlugAnalRenderedId", FormIds.AutonomousPlugAnalRendered, "The Autonomous Master's anal plug rendered device."),
        new("AutonomousGearKeywordId", FormIds.AutonomousGearKeyword, "Marks the Autonomous Master's summoned gear."),
        new("AutonomousGearMsgId", FormIds.AutonomousGearMsg, "The Autonomous Master optional gear menu."),
        new("AutonomousSpendMsgId", FormIds.AutonomousSpendMsg, "The Autonomous Master Favor spending menu."),
        new("AutonomousStatusBackMsgId", FormIds.AutonomousStatusBackMsg, "The active-contract status with only Back."),
        new("AutonomousBraFittedMsgId", FormIds.AutonomousBraFittedMsg, "The popup shown when the Autonomous Master's bra is fitted."),
        new("AutonomousBraPendingId", FormIds.AutonomousBraPending, "Set while the Autonomous Master's bra fit is queued; hides its gear menu button."),
        new("AutonomousCollarPendingId", FormIds.AutonomousCollarPending, "Set while the Autonomous Master's posture collar fit is queued; hides its gear menu button."),
        new("AutonomousArmCuffsPendingId", FormIds.AutonomousArmCuffsPending, "Set while the Autonomous Master's arm cuffs fit is queued; hides its gear menu button."),
        new("AutonomousLegCuffsPendingId", FormIds.AutonomousLegCuffsPending, "Set while the Autonomous Master's leg cuffs fit is queued; hides its gear menu button."),
        new("McmRemoveImplantMsgId", FormIds.McmRemoveImplantMsg, "The MCM Dwemer Implant removal confirmation."),
        new("McmRemoveAutonomousGearMsgId", FormIds.McmRemoveAutonomousGearMsg, "The MCM Autonomous gear removal confirmation."),
        new("DwemerControlMonitorId", FormIds.DwemerControlMonitor, "The hidden Dwemer Control manager quest."),
        new("DwemerControlQuestId", FormIds.DwemerControlQuest, "The visible Dwemer Control quest."),
        new("DwemerImplantFoundId", FormIds.DwemerImplantFound, "The Dwemer Implant found global."),
        new("DwemerImplantWellnessHealthId", FormIds.DwemerImplantWellnessHealthAbility, "The Dwemer Implant's Fortify Health ability."),
        new("DwemerImplantWellnessMagickaId", FormIds.DwemerImplantWellnessMagickaAbility, "The Dwemer Implant's Fortify Magicka ability."),
        new("DwemerImplantWellnessStaminaId", FormIds.DwemerImplantWellnessStaminaAbility, "The Dwemer Implant's Fortify Stamina ability."),
        new("AlftandChestId", GameForms.AlftandAnimonculoryChest, "The Alftand Animonculory chest in Skyrim.esm."),
        new("AlftandAnimonculoryDoorId", GameForms.AlftandAnimonculoryDoor, "The Alftand Animonculory door back to the Glacial Ruins."),
        new("AlftandLocationId", GameForms.AlftandLocation, "Alftand's location in Skyrim.esm."),
        new("AlftandMapMarkerId", GameForms.AlftandMapMarker, "Alftand's surface map marker in Skyrim.esm."),
    ];

    // Nicole's own Soul-Goo renders by piece kind (0 catsuit, 1 gloves, 2 boots, 3 hood) and whether Red; she has no Red hood.
    // They are in none of the Soul-Goo rendered lists (those hold the player-facing pieces), so the monitor looks them up here.
    private static readonly (int Kind, bool Red, NicolePiece Piece)[] NicoleSoulGoo =
    [
        (0, false, NicolePiece.BlackCatsuit),
        (1, false, NicolePiece.BlackGloves),
        (2, false, NicolePiece.BlackBoots),
        (3, false, NicolePiece.BlackHood),
        (0, true, NicolePiece.RedCatsuit),
        (1, true, NicolePiece.RedGloves),
        (2, true, NicolePiece.RedBoots),
    ];

    /// <summary>Every (kind, color, rendered) of BondageRestraint with the FormKey the builder creates for it.</summary>
    internal static IEnumerable<(int Kind, int Colour, bool Rendered, FormKey Key)> RestraintTable()
    {
        var kinds = Enum.GetValues<BondageKind>();
        foreach (var rendered in new[] { false, true })
        {
            foreach (var kind in kinds)
            {
                foreach (var colour in Enum.GetValues<ArmourColour>())
                {
                    var key = rendered ? BondageColours.RenderedKey(colour, kind) : BondageColours.InventoryKey(colour, kind);
                    yield return ((int)kind, (int)colour, rendered, key);
                }
            }

            // The binding has no color: the color argument is ignored.
            yield return (kinds.Length, -1, rendered, rendered ? FormIds.SoulGooBindingRendered : FormIds.SoulGooBindingInventory);
        }
    }

    internal static IEnumerable<FormKey> AllKeys() =>
        Entries.Select(entry => entry.Key)
            .Concat(RestraintTable().Select(row => row.Key))
            .Concat(BondageGags.All.SelectMany(gag => new[] { BondageGags.InventoryKey(gag), BondageGags.RenderedKey(gag) }))
            .Concat(NicoleSoulGoo.Select(row => FormIds.NicoleRendered(row.Piece)))
            .Concat(ArmouredPieces().SelectMany(piece => new[] { piece.Inventory, piece.Rendered }));

    // The 24 armored Soul-Goo pieces in ArmouredSoulGoo.All order. Papyrus derives the inventory FormIDs from the first one and the
    // index, so the table must be contiguous: an inventory armor then its rendered armor, two IDs apart.
    private static List<(FormKey Inventory, FormKey Rendered)> ArmouredPieces()
    {
        var pieces = ArmouredSoulGoo.All()
            .Select(piece => (
                FormIds.ArmouredInventory(piece.Class, piece.Colour, piece.Piece),
                FormIds.ArmouredRendered(piece.Class, piece.Colour, piece.Piece)))
            .ToList();
        for (var index = 0; index < pieces.Count; index++)
        {
            if (pieces[index].Item1.ID != pieces[0].Item1.ID + 2u * (uint)index
                || pieces[index].Item2.ID != pieces[index].Item1.ID + 1u)
            {
                throw new InvalidOperationException("The armored Soul-Goo FormIDs are not contiguous pairs; fix ArmoredSoulGooInventory.");
            }
        }

        return pieces;
    }

    private static string Hex(FormKey key) => $"0x{key.ID & 0xFFFFFF:X}";

    internal static string Render()
    {
        var text = new StringBuilder();
        void Line(string line) => text.Append(line).Append('\n');

        Line("; GENERATED by tools/GooBelt.Records (--write-papyrus-ids) from Papyrus/PapyrusFormIds.cs. Do not edit.");
        Line("Scriptname GooBelt_FormIds Hidden");
        Line("");
        foreach (var (name, plugin) in Plugins)
        {
            Line($"String Function {name}() Global");
            Line($"    return \"{plugin.FileName}\"");
            Line("EndFunction");
            Line("");
        }

        foreach (var entry in Entries)
        {
            Line($"; {entry.Comment} [{entry.Key.ModKey.FileName}]");
            Line($"Int Function {entry.Name}() Global");
            Line($"    return {Hex(entry.Key)}");
            Line("EndFunction");
            Line("");
        }

        var kinds = Enum.GetValues<BondageKind>().Length;
        Line("; The arm restraints of bondage mode by kind: 0 armbinder, 1 boxbinder, 2 butterfly, 3 the invisible binding.");
        Line("Int Function BondageRestraintCount() Global");
        Line($"    return {kinds + 1}");
        Line("EndFunction");
        Line("");
        Line("Int Function BondageBindingKind() Global");
        Line($"    return {kinds}");
        Line("EndFunction");
        Line("");
        Line("; The colors of the arm restraints: 0 black (also with no catsuit), 1 red, 2 white. The binding has no color.");
        Line("Int Function BondageColourCount() Global");
        Line($"    return {Enum.GetValues<ArmourColour>().Length}");
        Line("EndFunction");
        Line("");
        Line("; The restraint's FormID by kind, color and record (inventory or rendered); 0 when out of range. The binding");
        Line("; ignores the color.");
        Line("Int Function BondageRestraint(Int aiKind, Int aiColour, Bool abRendered) Global");
        var first = true;
        foreach (var (kind, colour, rendered, key) in RestraintTable())
        {
            var condition = $"aiKind == {kind}"
                + (colour >= 0 ? $" && aiColour == {colour}" : string.Empty)
                + (rendered ? " && abRendered" : " && !abRendered");
            Line($"    {(first ? "if" : "elseif")} {condition}");
            Line($"        return {Hex(key)}");
            first = false;
        }

        Line("    endif");
        Line("    return 0");
        Line("EndFunction");
        Line("");
        Line("; The large ball gags of bondage mode by color (0 black, 1 red, 2 white) and record (inventory or rendered); 0 when out of range.");
        Line("Int Function BondageGag(Int aiColour, Bool abRendered) Global");
        first = true;
        foreach (var gag in BondageGags.All)
        {
            Line($"    {(first ? "if" : "elseif")} aiColour == {(int)gag.Colour}");
            Line($"        if abRendered");
            Line($"            return {Hex(BondageGags.RenderedKey(gag))}");
            Line("        endif");
            Line($"        return {Hex(BondageGags.InventoryKey(gag))}");
            first = false;
        }

        Line("    endif");
        Line("    return 0");
        Line("EndFunction");
        Line("");
        Line("; Nicole's own Soul-Goo rendered record by piece kind (0 catsuit, 1 gloves, 2 boots, 3 hood) and whether it is the");
        Line("; Red one (she has no Red hood); 0 when there is none.");
        Line("Int Function NicoleSoulGooRendered(Int aiKind, Bool abRed) Global");
        first = true;
        foreach (var (kind, red, piece) in NicoleSoulGoo)
        {
            Line($"    {(first ? "if" : "elseif")} aiKind == {kind} && {(red ? "abRed" : "!abRed")}");
            Line($"        return {Hex(FormIds.NicoleRendered(piece))}");
            first = false;
        }

        Line("    endif");
        Line("    return 0");
        Line("EndFunction");
        var armoured = ArmouredPieces();
        Line("");
        Line("; The armored Soul-Goo pieces: how many, and each one's inventory item by index 0 to ArmoredSoulGooCount() - 1 (Heavy then");
        Line("; Light; Black, Red, White; catsuit, gloves, boots, hood). The rendered copy is zadNativeFunctions.GetRenderDevice of it.");
        Line("Int Function ArmoredSoulGooCount() Global");
        Line($"    return {armoured.Count}");
        Line("EndFunction");
        Line("");
        Line("Int Function ArmoredSoulGooInventory(Int aiIndex) Global");
        Line("    if aiIndex < 0 || aiIndex >= ArmoredSoulGooCount()");
        Line("        return 0");
        Line("    endif");
        Line($"    return {Hex(armoured[0].Inventory)} + 2 * aiIndex");
        Line("EndFunction");
        return text.ToString();
    }
}
