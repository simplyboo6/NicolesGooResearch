Scriptname GooBelt_SoulGooPlayerAlias extends ReferenceAlias
{Re-registers the Soul-Goo monitor's mod events on every game load and sweeps the player's covered devices.}

Event OnInit()
    Setup()
EndEvent

Event OnPlayerLoadGame()
    ; Mod event registrations are not saved, so they are redone on every load.
    Setup()
    RunTemperProbe()
EndEvent

; Marks a device the player equips by hand, which the Soul-Goo blocking then allows.
Event OnObjectEquipped(Form akBaseObject, ObjectReference akReference)
    GooBelt_SoulGooMonitorScript loc_monitor = GetOwningQuest() as GooBelt_SoulGooMonitorScript
    if loc_monitor
        loc_monitor.NoteEquip(akBaseObject)
    endif
EndEvent

Function Setup()
    GooBelt_SoulGooMonitorScript loc_monitor = GetOwningQuest() as GooBelt_SoulGooMonitorScript
    if loc_monitor
        loc_monitor.Setup()
    endif
EndFunction

; DEBUG: T-probe 2 (PLAN.md), remove with GooBelt_TemperProbe. Writes the global's value as the worn health of every worn armored
; Soul-Goo piece and logs the armor rating around it, to learn whether the written health raises the counted rating. An alias is
; used because items have no native object to register for menus.
Float Function TemperProbeValue()
    GlobalVariable loc_probe = Game.GetFormFromFile(GooBelt_FormIds.TemperProbeId(), GooBelt_FormIds.GooBeltPlugin()) as GlobalVariable
    if !loc_probe
        return 0.0
    endif
    return loc_probe.GetValue()
EndFunction

Function RunTemperProbe()
    Float loc_value = TemperProbeValue()
    if loc_value <= 0.0
        return
    endif
    RegisterForMenu("InventoryMenu")
    Actor loc_player = Game.GetPlayer()
    Keyword loc_keyword = GooBelt_Utils.DeviceKeyword()
    Armor[] loc_pieces = new Armor[32]
    Int[] loc_masks = new Int[32]
    Int loc_count = 0
    Int loc_slot = 30
    while loc_slot <= 61
        Int loc_mask = Armor.GetMaskForSlot(loc_slot)
        Armor loc_armor = loc_player.GetWornForm(loc_mask) as Armor
        if loc_armor && loc_armor.GetArmorRating() > 0 && loc_armor.HasKeyword(loc_keyword) && loc_pieces.Find(loc_armor) < 0
            loc_pieces[loc_count] = loc_armor
            loc_masks[loc_count] = loc_armor.GetSlotMask()
            loc_count += 1
        endif
        loc_slot += 1
    endwhile
    Debug.Trace("GooBelt: TEMPER PROBE load: " + loc_count + " armored piece(s) worn, probe value " + loc_value)
    Int loc_index = 0
    while loc_index < loc_count
        Armor loc_piece = loc_pieces[loc_index]
        Int loc_pieceMask = loc_masks[loc_index]
        Debug.Trace("GooBelt: TEMPER PROBE " + loc_piece + " slot=" + loc_pieceMask + " worn-health-before=" \
            + WornObject.GetItemHealthPercent(loc_player, 0, loc_pieceMask) + " DR-before=" + loc_player.GetActorValue("DamageResist") \
            + " base-AR=" + loc_piece.GetArmorRating())
        WornObject.SetItemHealthPercent(loc_player, 0, loc_pieceMask, loc_value)
        Debug.Trace("GooBelt: TEMPER PROBE " + loc_piece + " worn-health-after=" + WornObject.GetItemHealthPercent(loc_player, 0, loc_pieceMask) \
            + " DR-after=" + loc_player.GetActorValue("DamageResist"))
        loc_index += 1
    endwhile
    if loc_count > 0
        Utility.Wait(3.0)
        Debug.Trace("GooBelt: TEMPER PROBE DR+3s=" + loc_player.GetActorValue("DamageResist"))
    endif
EndFunction

Event OnMenuClose(String asMenuName)
    if asMenuName == "InventoryMenu" && TemperProbeValue() > 0.0
        Debug.Trace("GooBelt: TEMPER PROBE DR after inventory menu=" + Game.GetPlayer().GetActorValue("DamageResist"))
    endif
EndEvent
