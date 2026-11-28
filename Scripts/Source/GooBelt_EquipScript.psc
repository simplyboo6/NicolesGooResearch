Scriptname GooBelt_EquipScript extends UD_CustomDevice_EquipScript

GooBelt_QuestController Property GooProtectionQuest Auto
; Set only on Warded inventory records. The keywords are the device types whose presence under
; the piece adds to the lockout; the collar and cuffs have none and so never start one.
GooBelt_WardedMonitorScript Property WardedMonitor Auto
Keyword[] Property WardedLockoutKeywords Auto

; Set only on the bondage mode items (the large ball gags and the arm restraints): they equip only while the monitor
; authorizes it, so they cannot be worn by hand.
Bool Property RequiresBondageMode = False Auto

; DEVIOUS INTERESTS COMPATIBILITY. Set only on the armored Soul-Goo catsuit inventory records, to ArmorCuirass (the
; inventory record and its rendered record both carry that keyword). Devious Interests' naked-time handler
; (din_PlayerScript.psc:65-73, OnObjectEquipped) waits 0.5 s after an equip and unequips the item if its base form
; carries ArmorCuirass, and DD re-equips a quest item, so that loops. When Devious Interests is installed the keyword is
; therefore removed from the base form before every equip and restored by the Soul-Goo monitor 5 s after the last one;
; without it nothing is removed.
Keyword Property HideOnEquipKeyword Auto

Actor _lastUnequipActor = None

; DEVIOUS INTERESTS COMPATIBILITY (see HideOnEquipKeyword). Only with Devious Interests installed: removes
; HideOnEquipKeyword from the inventory record (PO3 form edits last for the session) and (re)starts the monitor's
; restore timer, so it is restored only 5 s after the last of several overlapping equips. Called first in every event
; that equips or lets DD re-equip this device, before any wait: Devious Interests checks 0.5 s after the equip.
Function HideKeywordForEquip()
    if !HideOnEquipKeyword || !deviceInventory
        return
    endif
    GooBelt_SoulGooMonitorScript loc_monitor = GooBelt_Utils.SoulGooMonitor()
    if loc_monitor
        ; The rendered record carries the keyword too (it holds the counted armor rating), and DD equips it as well, so
        ; Devious Interests' handler sees it on that equip.
        loc_monitor.HideCuirassForEquip(deviceInventory, deviceRendered)
    endif
EndFunction

Event OnEquipped(Actor akActor)
    HideKeywordForEquip()
    parent.OnEquipped(akActor)
    if GooProtectionQuest
        GooProtectionQuest.NotifyBeltEquipped(akActor)
    endif
EndEvent

Event OnUnequipped(Actor akActor)
    ; The parent's quest-item handling re-equips the device from here.
    HideKeywordForEquip()
    _lastUnequipActor = akActor
    parent.OnUnequipped(akActor)
    _lastUnequipActor = None
EndEvent

; JAIL. On arrest the jail moves the player's items into the crime faction's chest. For a locked device DD's
; zadEquipScript.OnContainerChanged then runs "switching containers" and calls akNewContainer.RemoveItem(deviceInventory, 1, true)
; with no destination (zadEquipScript.psc:425-427), which destroys the instance in the chest with its temper and enchantment;
; its OnUnequipped "Caught and prevented unauthorized removal" branch then gives the player a new plain copy by EquipItem
; (:281-289). Which of the two runs first is a race (unequipMutex). The device is therefore moved straight back, the way UD
; returns a device (UD_CustomDevice_EquipScript.psc:190-195), and DD's handler never sees the move. Only for the last
; copy of a device on the lock record that the player moves into a non-actor container with no removal authorized
; and no UD ignore flag set; every other case, and an actor as the new container, is left to the parent unchanged.
Event OnContainerChanged(ObjectReference akNewContainer, ObjectReference akOldContainer)
    Actor loc_player = Game.GetPlayer()
    if deviceInventory && akOldContainer == loc_player && akNewContainer && !(akNewContainer as Actor) \
        && loc_player.GetItemCount(deviceInventory) == 0 \
        && StorageUtil.FormListHas(loc_player, GooBelt_Utils.LockedDevicesKey(), deviceInventory) \
        && !GooBelt_Utils.IsRemovalAuthorized(loc_player) \
        && StorageUtil.GetIntValue(loc_player, "UD_ignoreEvent" + deviceInventory, 0) == 0
        Debug.Trace("GooBelt: " + deviceName + " was moved into " + akNewContainer + " while locked on the player; moving it back")
        ; Marks the strip as under way for the bondage monitor's and the temper sync's wait (GooBelt_WardedMonitorScript.IsRepairPending).
        ; Not when the container menu is open: that is the player moving the item by hand, not a jail.
        if !UI.IsMenuOpen("ContainerMenu")
            StorageUtil.SetFloatValue(loc_player, GooBelt_Utils.JailStripAtKey(), Utility.GetCurrentRealTime())
        endif
        akNewContainer.RemoveItem(deviceInventory, 1, True, akOldContainer)
        ; The rendered copies the jail moved with it stay in the chest otherwise and come back on release (a second repair
        ; burst). Destroyed here as DD does; the rendered base has no script. The repair fits a fresh rendered copy.
        Int loc_strays = 0
        if deviceRendered
            loc_strays = akNewContainer.GetItemCount(deviceRendered)
        endif
        if loc_strays > 0
            akNewContainer.RemoveItem(deviceRendered, loc_strays, True)
            Debug.Trace("GooBelt: destroyed " + loc_strays + " rendered cop(ies) of " + deviceName + " left in " + akNewContainer)
        endif
        ; DD's OnUnequipped may have given a fresh copy before the move-back (a race), so the player can now hold two; at this point
        ; any extra beyond one can only be that fresh copy, so the native removes the weakest.
        if loc_player.GetItemCount(deviceInventory) > 1
            if GooBelt_Utils.NativeCopyRankingAvailable()
                GooBelt_Utils.SetIgnoreUnequip(loc_player, deviceInventory)
                Bool loc_trimmed = GooBeltNative.RemoveWeakestCopies(loc_player, deviceInventory, 1)
                Utility.Wait(GooBelt_Utils.RemoveSettleSeconds())
                GooBelt_Utils.ClearIgnoreUnequip(loc_player, deviceInventory)
                Debug.Trace("GooBelt: " + deviceName + " held more than one copy after the move-back; native trim removed=" + loc_trimmed)
            else
                Debug.Trace("GooBelt: " + deviceName + " held more than one copy after the move-back; left as is (no native ranking)")
            endif
        endif
        return
    endif
    parent.OnContainerChanged(akNewContainer, akOldContainer)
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
    ; Records why lockout counting does or does not run; keywords=-1 diagnoses an item instance whose properties were not
    ; filled.
    Int loc_keywordCount = -1
    if WardedLockoutKeywords
        loc_keywordCount = WardedLockoutKeywords.Length
    endif
    ; The parent's LockDevice equips the inventory and rendered devices.
    HideKeywordForEquip()
    Debug.Trace("GooBelt: LockDevice " + deviceName + " on " + akActor + " monitor=" + WardedMonitor + " keywords=" \
        + loc_keywordCount + " rendered=" + akActor.GetItemCount(deviceRendered))

    ; Count before the parent equips the rendered device: the Warded belt and bra carry the very
    ; keywords being counted. A rendered device already present means the parent will abort.
    Int loc_renderedBefore = akActor.GetItemCount(deviceRendered)
    Int loc_blocked = 0
    Bool loc_skipLockout = False
    ; Only this device consumes the flag, and only when the parent will really equip it (rendered device
    ; absent). A LockDevice that aborts, or one for another device (DD re-equipping the evolving belt
    ; during its removal), leaves it for the real lock.
    if deviceInventory && StorageUtil.GetFormValue(akActor, GooBelt_Utils.RepairingKey()) == deviceInventory
        ; Set by GooBelt_WardedMonitorScript while it restores a rendered copy that went missing; never a lockout.
        Debug.Trace("GooBelt: LockDevice " + deviceName + " on " + akActor + " skips lockout counting (repair)")
    elseif deviceInventory && akActor.GetItemCount(deviceRendered) == 0 \
        && StorageUtil.FormListHas(akActor, GooBelt_Utils.LockedDevicesKey(), deviceInventory)
        ; Still on the lock record, so it was never unlocked: the player re-equips one whose rendered copy went missing
        ; (a jail strip) before the repair runs. The lockout it is under stays as it was.
        Debug.Trace("GooBelt: LockDevice " + deviceName + " on " + akActor + " skips lockout counting (re-lock of a lost device)")
    elseif deviceInventory && StorageUtil.GetFormValue(akActor, GooBelt_Utils.SkipLockoutCountKey()) == deviceInventory \
        && akActor.GetItemCount(deviceRendered) == 0
        ; Set by Goo Evolution while it locks the Warded belt over the plugs and piercing; never a lockout.
        Debug.Trace("GooBelt: LockDevice " + deviceName + " on " + akActor + " skips lockout counting (evolution lock)")
        loc_skipLockout = True
    elseif WardedMonitor && WardedLockoutKeywords && akActor.GetItemCount(deviceRendered) == 0
        loc_blocked = CountBlockedDevices(akActor)
    endif

    parent.LockDevice(akActor, abUseMutex)

    ; Consumed only once the lock really fitted the belt: an aborted lock leaves the flag for the real one.
    if loc_skipLockout && akActor.GetItemCount(deviceRendered) > 0
        StorageUtil.UnSetFormValue(akActor, GooBelt_Utils.SkipLockoutCountKey())
    endif

    if loc_blocked > 0 && akActor.GetItemCount(deviceRendered) > 0
        WardedMonitor.ExtendLockout(akActor, loc_blocked)
    endif

    ; The lock record the repair of lost rendered copies relies on (see GooBelt_Utils.LockedDevicesKey).
    if deviceRendered && akActor.GetItemCount(deviceRendered) > 0
        GooBelt_Utils.RecordLockedDevice(akActor, deviceInventory)
    endif

    if akActor == Game.GetPlayer() && deviceRendered
        if loc_renderedBefore > 0
            ; The parent aborted: a rendered copy that came back early (a jail release) was never set up by UD, and the device
            ; stays unlocked and invisible. The repair removes the copies and locks it again.
            GooBelt_WardedMonitorScript loc_monitor = GooBelt_Utils.WardedMonitor()
            if loc_monitor
                Debug.Trace("GooBelt: LockDevice " + deviceName + " found its rendered copy already present; asking for a repair")
                loc_monitor.ScheduleRepair(loc_monitor.RepairDelaySeconds)
            endif
        endif
    endif

EndEvent

; GooBelt_DeviceKeyword, resolved at runtime rather than held in a property.
Keyword Function GetOurKeyword()
    return GooBelt_Utils.DeviceKeyword()
EndFunction

; Fills akWorn with each distinct armor the actor wears in slots 30-61 and returns how many. One scan per caller:
; every GetWornForm and HasKeyword is a native call that costs about a frame from a script.
Int Function CollectWornArmors(Actor akActor, Armor[] akWorn)
    Int loc_count = 0
    Int loc_slot = 30
    while loc_slot <= 61
        Armor loc_armor = akActor.GetWornForm(Armor.GetMaskForSlot(loc_slot)) as Armor
        if loc_armor && akWorn.Find(loc_armor) < 0
            akWorn[loc_count] = loc_armor
            loc_count += 1
        endif
        loc_slot += 1
    endwhile
    return loc_count
EndFunction

; Our own devices (Goo-Steel, Warded and Soul-Goo) do not refuse each other because of the keywords they
; carry. A device that is not ours is refused as normal. Returns True when the device must be refused.
Bool Function CheckConflict(Actor akActor)
    Keyword loc_ours = GetOurKeyword()
    if !loc_ours || !deviceRendered || !deviceRendered.HasKeyword(loc_ours)
        return parent.CheckConflict(akActor)
    endif

    Armor[] loc_worn = new Armor[32]
    Int loc_count = CollectWornArmors(akActor, loc_worn)
    Bool loc_isBelt = zad_DeviousDevice == libs.zad_DeviousBelt
    Int loc_index = 0
    while loc_index < loc_count
        Armor loc_armor = loc_worn[loc_index]
        if loc_armor.HasKeyword(zad_DeviousDevice)
            if !loc_armor.HasKeyword(loc_ours)
                ; Another mod's device of this type: the normal refusal.
                return parent.CheckConflict(akActor)
            endif
            ; Slot 49: one of our belts is already worn, so a second belt (Soul-Goo against
            ; Goo-Steel, Warded or evolving) is refused.
            if loc_isBelt && Math.LogicalAnd(loc_armor.GetSlotMask(), 0x80000) != 0
                Debug.Trace("GooBelt: CheckConflict refuses " + deviceName + ": our belt " + loc_armor \
                    + " is already worn")
                return True
            endif
        endif
        loc_index += 1
    endwhile

    Debug.Trace("GooBelt: CheckConflict allows " + deviceName + " over our own devices")
    return False
EndFunction

; UD refuses on any filter result of 1 or more and also unequips the item on 2, for silent and non-silent locks
; alike (UD_CustomDevice_EquipScript.psc:715-725), so 2 refuses both.
int Function OnEquippedFilter(actor akActor, bool silent=false)
    ; 2 refuses and unequips, for silent and non-silent locks alike (see below).
    if RequiresBondageMode && StorageUtil.GetIntValue(akActor, GooBelt_Utils.BondageEquipAuthorizedKey(), 0) != 1
        if !silent
            Debug.Notification("The goo answers only to the wards.")
        endif
        Debug.Trace("GooBelt: OnEquippedFilter refuses " + deviceName + ": not equipped by bondage mode")
        ; The refusal unequips the item; with bondage mode on, its monitor refits it by its own rules.
        if GooBelt_Utils.IsBondageActive(akActor)
            GooBelt_BondageMonitorScript loc_bondage = GooBelt_Utils.BondageMonitor()
            if loc_bondage
                loc_bondage.NotifyItemChanged(deviceInventory)
            endif
        endif
        return 2
    endif
    return parent.OnEquippedFilter(akActor, silent)
EndFunction

Int Function CountBlockedDevices(Actor akActor)
    ; Cheap exit first: one WornHasKeyword per lockout keyword, and no slot scan when none is worn.
    Bool[] loc_worn = new Bool[8]
    Bool loc_any = False
    Int loc_index = 0
    while loc_index < WardedLockoutKeywords.Length && loc_index < loc_worn.Length
        Keyword loc_keyword = WardedLockoutKeywords[loc_index]
        loc_worn[loc_index] = loc_keyword && akActor.WornHasKeyword(loc_keyword)
        loc_any = loc_any || loc_worn[loc_index]
        loc_index += 1
    endwhile
    if !loc_any
        Debug.Trace("GooBelt: " + deviceName + " on " + akActor \
            + " covers 0 blocked device(s): no lockout keyword worn")
        return 0
    endif

    ; Only DD's canonical plug and piercing slots are scanned (zadLibs.psc GetSlotMaskForDeviceType): 48 anal plug,
    ; 57 vaginal plug, 50 vaginal piercing, 51 nipple piercing. A plug or piercing worn in any other slot is
    ; deliberately not counted. Our own devices are never counted, and an armor with two of the keywords (DD's
    ; Plug (Pair)) is one device.
    Keyword loc_ours = GetOurKeyword()
    Armor[] loc_seen = new Armor[4]
    Int[] loc_slots = new Int[4]
    loc_slots[0] = 48
    loc_slots[1] = 57
    loc_slots[2] = 50
    loc_slots[3] = 51
    Int loc_seenCount = 0
    Int loc_count = 0
    String loc_counted = ""
    Int loc_slotIndex = 0
    while loc_slotIndex < loc_slots.Length
        Armor loc_armor = akActor.GetWornForm(Armor.GetMaskForSlot(loc_slots[loc_slotIndex])) as Armor
        if loc_armor && loc_seen.Find(loc_armor) < 0
            loc_seen[loc_seenCount] = loc_armor
            loc_seenCount += 1
            Bool loc_blocked = False
            Int loc_keywordIndex = 0
            while !loc_blocked && loc_keywordIndex < WardedLockoutKeywords.Length && loc_keywordIndex < loc_worn.Length
                loc_blocked = loc_worn[loc_keywordIndex] \
                    && loc_armor.HasKeyword(WardedLockoutKeywords[loc_keywordIndex])
                loc_keywordIndex += 1
            endwhile
            if loc_blocked && !(loc_ours && loc_armor.HasKeyword(loc_ours))
                loc_count += 1
                loc_counted += " " + loc_armor
            endif
        endif
        loc_slotIndex += 1
    endwhile
    Debug.Trace("GooBelt: " + deviceName + " on " + akActor + " covers " + loc_count + " blocked device(s):" \
        + loc_counted)
    return loc_count
EndFunction
