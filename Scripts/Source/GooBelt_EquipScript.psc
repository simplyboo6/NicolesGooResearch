Scriptname GooBelt_EquipScript extends UD_CustomDevice_EquipScript

GooBelt_QuestController Property GooProtectionQuest Auto
; Set only on Warded inventory records. The keywords are the device types whose presence under
; the piece adds to the lockout; the collar and cuffs have none and so never start one.
GooBelt_WardedMonitorScript Property WardedMonitor Auto
Keyword[] Property WardedLockoutKeywords Auto

; Player form flag set by Goo Evolution to the Warded belt's inventory item just before it locks the
; belt over the plugs and piercing. Keyed to the device so no other LockDevice can consume it.
String Property SkipLockoutKey = "GooBelt_SkipLockoutCount" AutoReadOnly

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
    ; Only this device consumes the flag, and only when the parent will really equip it (rendered device
    ; absent). A LockDevice that aborts, or one for another device (DD re-equipping the evolving belt
    ; during its removal), leaves it for the real lock.
    if deviceInventory && StorageUtil.GetFormValue(akActor, SkipLockoutKey) == deviceInventory && akActor.GetItemCount(deviceRendered) == 0
        ; Set by Goo Evolution while it locks the Warded belt over the plugs and piercing; never a lockout.
        Debug.Trace("GooBelt: LockDevice " + deviceName + " on " + akActor + " skips lockout counting (evolution lock)")
        StorageUtil.UnSetFormValue(akActor, SkipLockoutKey)
    elseif WardedMonitor && WardedLockoutKeywords && akActor.GetItemCount(deviceRendered) == 0
        loc_blocked = CountBlockedDevices(akActor)
    endif

    parent.LockDevice(akActor, abUseMutex)

    if loc_blocked > 0 && akActor.GetItemCount(deviceRendered) > 0
        WardedMonitor.ExtendLockout(akActor, loc_blocked)
    endif
EndEvent

; GooBelt_DeviceKeyword, resolved at runtime: an item that existed in a save before this keyword was a
; property would not have it filled.
Keyword Function GetOurKeyword()
    return Game.GetFormFromFile(0x000801, "GooBelt.esp") as Keyword
EndFunction

; Our own devices (Goo-Steel, Warded and Soul-Goo) do not refuse each other because of the keywords they
; carry; the Soul-Goo catsuit carries belt, bra, plug and piercing keywords for its blocking. A device that
; is not ours is refused as normal. Returns True when the device must be refused.
Bool Function CheckConflict(Actor akActor)
    Keyword loc_ours = GetOurKeyword()
    if !loc_ours || !deviceRendered || !deviceRendered.HasKeyword(loc_ours)
        return parent.CheckConflict(akActor)
    endif

    Armor[] loc_seen = new Armor[32]
    Int loc_seenCount = 0
    Int loc_slot = 30
    while loc_slot <= 61
        Armor loc_worn = akActor.GetWornForm(Armor.GetMaskForSlot(loc_slot)) as Armor
        if loc_worn && loc_seen.Find(loc_worn) < 0
            loc_seen[loc_seenCount] = loc_worn
            loc_seenCount += 1
            if loc_worn.HasKeyword(zad_DeviousDevice)
                if !loc_worn.HasKeyword(loc_ours)
                    ; Another mod's device of this type: the normal refusal.
                    return parent.CheckConflict(akActor)
                endif
                ; Slot 49: one of our belts is already worn, so a second belt (Soul-Goo against
                ; Goo-Steel, Warded or evolving) is refused. The catsuit has the belt keyword but not the slot.
                if zad_DeviousDevice == libs.zad_DeviousBelt && Math.LogicalAnd(loc_worn.GetSlotMask(), 0x80000) != 0
                    Debug.Trace("GooBelt: CheckConflict refuses " + deviceName + ": our belt " + loc_worn + " is already worn")
                    return True
                endif
            endif
        endif
        loc_slot += 1
    endwhile

    Debug.Trace("GooBelt: CheckConflict allows " + deviceName + " over our own devices")
    return False
EndFunction

; The Soul-Goo catsuit occupies slot 58, the harness and corset slot. Another mod's device already there is not
; ours to push off, and the catsuit's own harness and corset keywords must not be allowed to close over it. UD
; refuses on any filter result of 1 or more and also unequips the item on 2, for silent and non-silent locks
; alike (UD_CustomDevice_EquipScript.psc:715-725), so 2 refuses both.
int Function OnEquippedFilter(actor akActor, bool silent=false)
    Keyword loc_ours = GetOurKeyword()
    if loc_ours && deviceRendered && deviceRendered.HasKeyword(loc_ours) && Math.LogicalAnd(deviceRendered.GetSlotMask(), 0x10000000) != 0
        Armor loc_worn = akActor.GetWornForm(0x10000000) as Armor
        if loc_worn && !loc_worn.HasKeyword(loc_ours)
            String loc_name = loc_worn.GetName()
            if loc_name == ""
                loc_name = "harness"
            endif
            if !silent
                libs.NotifyActor("The Soul-Goo cannot close over the " + loc_name + ".", akActor, True)
            endif
            Debug.Trace("GooBelt: OnEquippedFilter refuses " + deviceName + ": slot 58 holds " + loc_worn)
            return 2
        endif
    endif
    return parent.OnEquippedFilter(akActor, silent)
EndFunction

Int Function CountBlockedDevices(Actor akActor)
    ; Our own devices are never counted: the Soul-Goo catsuit carries plug and piercing keywords. A device
    ; with two of the keywords (DD's Plug (Pair)) is one device, so de-duplicate by armor.
    Keyword loc_ours = GetOurKeyword()
    Armor[] loc_seen = new Armor[32]
    Int loc_count = 0
    Int loc_index = 0
    while loc_index < WardedLockoutKeywords.Length
        Keyword loc_keyword = WardedLockoutKeywords[loc_index]
        if loc_keyword && akActor.WornHasKeyword(loc_keyword)
            Int loc_matched = 0
            Int loc_slot = 30
            while loc_slot <= 61
                Armor loc_worn = akActor.GetWornForm(Armor.GetMaskForSlot(loc_slot)) as Armor
                if loc_worn && loc_worn.HasKeyword(loc_keyword)
                    if loc_ours && loc_worn.HasKeyword(loc_ours)
                        Debug.Trace("GooBelt: lockout keyword " + loc_keyword + " matched " + loc_worn + " but it is ours; not counted")
                    elseif loc_seen.Find(loc_worn) >= 0
                        Debug.Trace("GooBelt: lockout keyword " + loc_keyword + " matched " + loc_worn + " already counted")
                    else
                        loc_seen[loc_count] = loc_worn
                        loc_count += 1
                        loc_matched += 1
                        Debug.Trace("GooBelt: lockout keyword " + loc_keyword + " matched " + loc_worn + "; counted")
                    endif
                endif
                loc_slot += 1
            endwhile
            if loc_matched == 0
                Debug.Trace("GooBelt: lockout keyword " + loc_keyword + " worn on " + akActor + " only by devices already counted or ours")
            endif
        else
            Debug.Trace("GooBelt: lockout keyword " + loc_keyword + " not worn on " + akActor)
        endif
        loc_index += 1
    endwhile
    Debug.Trace("GooBelt: " + deviceName + " on " + akActor + " covers " + loc_count + " blocked device(s)")
    return loc_count
EndFunction
