Scriptname GooBelt_SoulGooMonitorScript extends Quest
{Covered devices (docs/SPEC.md 5.3): while a Soul-Goo piece, Warded belt/bra or the Goo Evolution belt covers a plug or piercing that is not ours, that device's locks are made inaccessible and it cannot be struggled or cut. The original values are restored when the cover is removed.}

zadLibs Property libs Auto
UDCustomDeviceMain Property UDCDmain Auto
; On every rendered and inventory record of ours, so our own devices are never covered.
Keyword Property GooBeltDeviceKeyword Auto
Armor Property WardedBeltRendered Auto
Armor Property WardedBraRendered Auto
Armor Property EvolvingBeltRendered Auto
Armor Property SoulGooCatsuitRendered Auto
Armor Property SoulGooGlovesRendered Auto
Armor Property SoulGooBootsRendered Auto
Armor Property SoulGooHoodRendered Auto

; Properties added after a save was made are not filled on that save's existing script instance, so EnsureForms
; resolves them itself. Must match tools/GooBelt.Records/Data/FormIds.cs.
String Property GooBeltPlugin = "GooBelt.esp" AutoReadOnly
String Property DdPlugin = "Devious Devices - Integration.esm" AutoReadOnly
Int Property DdLibsFormId = 0xF624 AutoReadOnly
String Property UdPlugin = "UnforgivingDevices.esp" AutoReadOnly
Int Property UdCustomDeviceMainFormId = 0x15E73C AutoReadOnly
Int Property DeviceKeywordFormId = 0x801 AutoReadOnly
Int Property WardedBeltRenderedFormId = 0x806 AutoReadOnly
Int Property WardedBraRenderedFormId = 0x808 AutoReadOnly
Int Property EvolvingBeltRenderedFormId = 0x87D AutoReadOnly
Int Property SoulGooCatsuitRenderedFormId = 0x8A1 AutoReadOnly
Int Property SoulGooGlovesRenderedFormId = 0x8A3 AutoReadOnly
Int Property SoulGooBootsRenderedFormId = 0x8A5 AutoReadOnly
Int Property SoulGooHoodRenderedFormId = 0x8A7 AutoReadOnly

; State is StorageUtil only (no script-level arrays: they cannot be created on an old save's instance).
; The suppressed rendered devices, as a form list on this quest. Per rendered device R, on R itself:
; the original accessibility of each lock, the original durability damage and the original cut chance.
String Property SuppressedKey = "GooBelt_CoverSuppressed" AutoReadOnly
String Property AccessKey = "GooBelt_CoverAccess" AutoReadOnly
String Property DurabilityKey = "GooBelt_CoverDurability" AutoReadOnly
String Property CutKey = "GooBelt_CoverCut" AutoReadOnly
; Real seconds UD gets to finish registering a freshly locked device before it is swept.
Float Property LockedSettleSeconds = 0.5 AutoReadOnly

Bool _busy = False
Bool _dirty = False

Function EnsureForms()
    if !GooBeltDeviceKeyword
        GooBeltDeviceKeyword = Game.GetFormFromFile(DeviceKeywordFormId, GooBeltPlugin) as Keyword
        Debug.Trace("GooBelt: healed GooBeltDeviceKeyword=" + GooBeltDeviceKeyword)
    endif
    if !WardedBeltRendered
        WardedBeltRendered = Game.GetFormFromFile(WardedBeltRenderedFormId, GooBeltPlugin) as Armor
        Debug.Trace("GooBelt: healed WardedBeltRendered=" + WardedBeltRendered)
    endif
    if !WardedBraRendered
        WardedBraRendered = Game.GetFormFromFile(WardedBraRenderedFormId, GooBeltPlugin) as Armor
        Debug.Trace("GooBelt: healed WardedBraRendered=" + WardedBraRendered)
    endif
    if !EvolvingBeltRendered
        EvolvingBeltRendered = Game.GetFormFromFile(EvolvingBeltRenderedFormId, GooBeltPlugin) as Armor
        Debug.Trace("GooBelt: healed EvolvingBeltRendered=" + EvolvingBeltRendered)
    endif
    if !SoulGooCatsuitRendered
        SoulGooCatsuitRendered = Game.GetFormFromFile(SoulGooCatsuitRenderedFormId, GooBeltPlugin) as Armor
        Debug.Trace("GooBelt: healed SoulGooCatsuitRendered=" + SoulGooCatsuitRendered)
    endif
    if !SoulGooGlovesRendered
        SoulGooGlovesRendered = Game.GetFormFromFile(SoulGooGlovesRenderedFormId, GooBeltPlugin) as Armor
    endif
    if !SoulGooBootsRendered
        SoulGooBootsRendered = Game.GetFormFromFile(SoulGooBootsRenderedFormId, GooBeltPlugin) as Armor
    endif
    if !SoulGooHoodRendered
        SoulGooHoodRendered = Game.GetFormFromFile(SoulGooHoodRenderedFormId, GooBeltPlugin) as Armor
    endif
    if !libs
        libs = Game.GetFormFromFile(DdLibsFormId, DdPlugin) as zadLibs
        Debug.Trace("GooBelt: healed libs=" + libs)
    endif
    if !UDCDmain
        UDCDmain = Game.GetFormFromFile(UdCustomDeviceMainFormId, UdPlugin) as UDCustomDeviceMain
        Debug.Trace("GooBelt: healed UDCDmain=" + UDCDmain)
    endif
EndFunction

; Runs at startup and on every game load (from the alias).
Function Setup()
    ; A sweep thread lost to the load would leave these set and disable the monitor.
    _busy = False
    _dirty = False
    EnsureForms()
    RegisterForModEvent("UDEvent_DeviceLocked", "OnUDDeviceLocked")
    RegisterForModEvent("UDEvent_DeviceUnlocked", "OnUDDeviceUnlocked")
    Sweep()
EndFunction

Event OnUDDeviceLocked(String asSource, Form akActor, Form akInventory, Form akRendered)
    if akActor != Game.GetPlayer()
        return
    endif
    if akRendered && StorageUtil.FormListFind(self, SuppressedKey, akRendered) >= 0
        ; A fresh device instance replaced the old one (for example a put-back re-lock), so the saved originals are stale.
        Debug.Trace("GooBelt: cover forgetting stale state of re-locked " + akRendered)
        Forget(akRendered as Armor)
    endif
    Utility.Wait(LockedSettleSeconds)
    Sweep()
EndEvent

Event OnUDDeviceUnlocked(String asSource, Form akActor, Form akInventory, Form akRendered)
    if akActor == Game.GetPlayer()
        Sweep()
    endif
EndEvent

Keyword[] Function GetBlockableKeywords()
    Keyword[] loc_keywords = new Keyword[4]
    loc_keywords[0] = libs.zad_DeviousPlugAnal
    loc_keywords[1] = libs.zad_DeviousPlugVaginal
    loc_keywords[2] = libs.zad_DeviousPiercingsVaginal
    loc_keywords[3] = libs.zad_DeviousPiercingsNipple
    return loc_keywords
EndFunction

; True when a worn cover blocks the keyword. A fixed list per cover rather than HasKeyword, because the Warded monitor
; strips the keyword from a cover with PO3 for the duration of a put-back re-lock.
Bool Function CoverBlocks(Keyword akKeyword)
    Actor loc_player = Game.GetPlayer()
    if SoulGooCatsuitRendered && loc_player.GetItemCount(SoulGooCatsuitRendered) > 0
        return True
    endif
    if akKeyword == libs.zad_DeviousPiercingsNipple
        return WardedBraRendered && loc_player.GetItemCount(WardedBraRendered) > 0
    endif
    return (WardedBeltRendered && loc_player.GetItemCount(WardedBeltRendered) > 0) \
        || (EvolvingBeltRendered && loc_player.GetItemCount(EvolvingBeltRendered) > 0)
EndFunction

Bool Function IsCovered(Armor akRendered)
    if !akRendered || akRendered.HasKeyword(GooBeltDeviceKeyword)
        return False
    endif
    Keyword[] loc_keywords = GetBlockableKeywords()
    Int loc_index = 0
    while loc_index < loc_keywords.Length
        if akRendered.HasKeyword(loc_keywords[loc_index]) && CoverBlocks(loc_keywords[loc_index])
            return True
        endif
        loc_index += 1
    endwhile
    return False
EndFunction

; Idempotent. Concurrent events only ask the running loop to go round again.
Function Sweep()
    _dirty = True
    if _busy
        return
    endif

    _busy = True
    while _dirty
        _dirty = False
        SweepOnce()
    endwhile
    _busy = False
EndFunction

Function SweepOnce()
    EnsureForms()
    if !libs || !UDCDmain
        Debug.Trace("GooBelt: cover sweep skipped; libs=" + libs + " UDCDmain=" + UDCDmain)
        return
    endif

    Actor loc_player = Game.GetPlayer()
    UD_CustomDevice_NPCSlot loc_slot = UDCDmain.getNPCSlot(loc_player)
    if loc_slot
        UD_CustomDevice_RenderScript[] loc_devices = loc_slot.UD_equipedCustomDevices
        Int loc_index = 0
        while loc_devices && loc_index < loc_devices.Length && loc_devices[loc_index]
            SweepDevice(loc_devices[loc_index])
            loc_index += 1
        endwhile
    endif

    ; Devices the player no longer holds are gone; their saved values are never restored.
    Int loc_listed = StorageUtil.FormListCount(self, SuppressedKey)
    while loc_listed > 0
        loc_listed -= 1
        Armor loc_gone = StorageUtil.FormListGet(self, SuppressedKey, loc_listed) as Armor
        if !loc_gone || loc_player.GetItemCount(loc_gone) == 0
            Debug.Trace("GooBelt: cover forgetting removed device " + loc_gone)
            if loc_gone
                Forget(loc_gone)
            else
                StorageUtil.FormListRemoveAt(self, SuppressedKey, loc_listed)
            endif
        endif
    endwhile
EndFunction

Function SweepDevice(UD_CustomDevice_RenderScript akDevice)
    Armor loc_rendered = akDevice.deviceRendered
    if !loc_rendered
        return
    endif
    Bool loc_covered = IsCovered(loc_rendered)
    Bool loc_listed = StorageUtil.FormListFind(self, SuppressedKey, loc_rendered) >= 0

    if loc_covered && !loc_listed
        StorageUtil.IntListClear(loc_rendered, AccessKey)
        Int loc_locks = akDevice.GetLockNumber()
        Int loc_lock = 0
        while loc_lock < loc_locks
            StorageUtil.IntListAdd(loc_rendered, AccessKey, akDevice.GetNthLockAccessibility(loc_lock), True)
            loc_lock += 1
        endwhile
        StorageUtil.SetFloatValue(loc_rendered, DurabilityKey, akDevice.UD_durability_damage_base)
        StorageUtil.SetFloatValue(loc_rendered, CutKey, akDevice.UD_CutChance)
        StorageUtil.FormListAdd(self, SuppressedKey, loc_rendered, False)
        Debug.Trace("GooBelt: cover suppressing " + loc_rendered + ", " + loc_locks + " lock(s)")
        ApplyCover(akDevice, loc_locks)
    elseif loc_covered
        ApplyCover(akDevice, akDevice.GetLockNumber())
    elseif loc_listed
        Int loc_saved = StorageUtil.IntListCount(loc_rendered, AccessKey)
        Int loc_locks = akDevice.GetLockNumber()
        Int loc_lock = 0
        while loc_lock < loc_saved && loc_lock < loc_locks
            ; A delta from the current value (0 after the suppression clamp), so a lock another mod changed is still restored exactly.
            akDevice.UpdateLockAccessibility(loc_lock, StorageUtil.IntListGet(loc_rendered, AccessKey, loc_lock) - akDevice.GetNthLockAccessibility(loc_lock))
            loc_lock += 1
        endwhile
        akDevice.UD_durability_damage_base = StorageUtil.GetFloatValue(loc_rendered, DurabilityKey, akDevice.UD_durability_damage_base)
        akDevice.UD_CutChance = StorageUtil.GetFloatValue(loc_rendered, CutKey, akDevice.UD_CutChance)
        Debug.Trace("GooBelt: cover restored " + loc_rendered)
        Forget(loc_rendered)
    endif
EndFunction

Function ApplyCover(UD_CustomDevice_RenderScript akDevice, Int aiLocks)
    Int loc_lock = 0
    while loc_lock < aiLocks
        akDevice.UpdateLockAccessibility(loc_lock, -100)
        loc_lock += 1
    endwhile
    akDevice.UD_durability_damage_base = 0.0
    akDevice.UD_CutChance = 0.0
EndFunction

; Clears the saved originals and the list entry without touching the device.
Function Forget(Armor akRendered)
    StorageUtil.IntListClear(akRendered, AccessKey)
    StorageUtil.UnsetFloatValue(akRendered, DurabilityKey)
    StorageUtil.UnsetFloatValue(akRendered, CutKey)
    StorageUtil.FormListRemove(self, SuppressedKey, akRendered, True)
EndFunction
