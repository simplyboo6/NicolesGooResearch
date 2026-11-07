Scriptname GooBelt_EquipScript extends UD_CustomDevice_EquipScript

GooBelt_QuestController Property GooProtectionQuest Auto
; Set only on Warded inventory records. The keywords are the device types whose presence under
; the piece adds to the lockout; the collar has none and so never starts one.
GooBelt_WardedMonitorScript Property WardedMonitor Auto
Keyword[] Property WardedLockoutKeywords Auto

Actor _lastUnequipActor = None

Event OnEquipped(Actor akActor)
    parent.OnEquipped(akActor)
    if GooProtectionQuest
        GooProtectionQuest.NotifyBeltEquipped(akActor)
    endif
EndEvent

Event OnUnequipped(Actor akActor)
    _lastUnequipActor = akActor
    parent.OnUnequipped(akActor)
    _lastUnequipActor = None
EndEvent

Function DeviceMenu(Int msgChoice = 0)
    ; UD's DeviceMenu always resolves the player's device. When the same belt is
    ; also worn by an NPC, its OnUnequipped event would otherwise open a second
    ; player menu. Only the player's unequip should open the menu.
    if _lastUnequipActor && _lastUnequipActor != UDmain.Player
        Debug.Trace("GooBelt: suppressed player menu for non-player wearer " + _lastUnequipActor)
        return
    endif

    parent.DeviceMenu(msgChoice)
EndFunction

Event LockDevice(Actor akActor, Bool abUseMutex = True)
    ; Records why lockout counting does or does not run; a None property means this item instance
    ; was created before the properties existed.
    Int loc_keywordCount = -1
    if WardedLockoutKeywords
        loc_keywordCount = WardedLockoutKeywords.Length
    endif
    Debug.Trace("GooBelt: LockDevice " + deviceName + " on " + akActor + " monitor=" + WardedMonitor + " keywords=" + loc_keywordCount + " rendered=" + akActor.GetItemCount(deviceRendered))

    ; Count before the parent equips the rendered device: the Warded belt and bra carry the very
    ; keywords being counted. A rendered device already present means the parent will abort.
    Int loc_blocked = 0
    if WardedMonitor && WardedLockoutKeywords && akActor.GetItemCount(deviceRendered) == 0
        loc_blocked = CountBlockedDevices(akActor)
    endif

    parent.LockDevice(akActor, abUseMutex)

    if loc_blocked > 0 && akActor.GetItemCount(deviceRendered) > 0
        WardedMonitor.ExtendLockout(akActor, loc_blocked)
    endif
EndEvent

Int Function CountBlockedDevices(Actor akActor)
    ; A device with two of the keywords (DD's Plug (Pair)) is one device, so de-duplicate by armor.
    Armor[] loc_seen = new Armor[8]
    Int loc_count = 0
    Int loc_index = 0
    while loc_index < WardedLockoutKeywords.Length
        Keyword loc_keyword = WardedLockoutKeywords[loc_index]
        if loc_keyword && akActor.WornHasKeyword(loc_keyword)
            Armor loc_device = libs.GetWornDeviceFuzzyMatch(akActor, loc_keyword)
            if !loc_device
                ; Cannot de-duplicate without the device, so count the keyword once.
                loc_count += 1
                Debug.Trace("GooBelt: lockout keyword " + loc_keyword + " worn but no device found; counted 1")
            elseif loc_seen.Find(loc_device) >= 0
                Debug.Trace("GooBelt: lockout keyword " + loc_keyword + " matched " + loc_device + " already counted")
            else
                loc_seen[loc_count] = loc_device
                loc_count += 1
                Debug.Trace("GooBelt: lockout keyword " + loc_keyword + " matched " + loc_device + "; counted")
            endif
        else
            Debug.Trace("GooBelt: lockout keyword " + loc_keyword + " not worn on " + akActor)
        endif
        loc_index += 1
    endwhile
    Debug.Trace("GooBelt: " + deviceName + " on " + akActor + " covers " + loc_count + " blocked device(s)")
    return loc_count
EndFunction
