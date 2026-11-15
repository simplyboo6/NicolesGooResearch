Scriptname GooBelt_Utils Hidden
; Global helpers and form lookups shared by our scripts. Form IDs must match tools/GooBelt.Records/Data/FormIds.cs.
; Globals cannot read AutoReadOnly properties, so the constants are functions. Lookups are resolved at runtime
; rather than held in properties: a property added after a save was made is not filled on that save's instance.

zadLibs Function DdLibs() Global
    return Game.GetFormFromFile(0xF624, "Devious Devices - Integration.esm") as zadLibs
EndFunction

UDCustomDeviceMain Function UdMain() Global
    return Game.GetFormFromFile(0x15E73C, "UnforgivingDevices.esp") as UDCustomDeviceMain
EndFunction

GooBelt_WardedMonitorScript Function WardedMonitor() Global
    return Game.GetFormFromFile(0x86B, "GooBelt.esp") as GooBelt_WardedMonitorScript
EndFunction

GooBelt_BondageMonitorScript Function BondageMonitor() Global
    return Game.GetFormFromFile(0x8AD, "GooBelt.esp") as GooBelt_BondageMonitorScript
EndFunction

; The hidden ability the bondage monitor adds to the player to learn when combat starts and ends.
Spell Function BondageCombatAbility() Global
    return Game.GetFormFromFile(0x8B7, "GooBelt.esp") as Spell
EndFunction

GooBelt_SoulGooMonitorScript Function SoulGooMonitor() Global
    return Game.GetFormFromFile(0x8A8, "GooBelt.esp") as GooBelt_SoulGooMonitorScript
EndFunction

; The panel gag's plug test, the same as UD's isPlugged: a faction rank of 0 means the plug is out.
Bool Function GagPlugged(Actor akActor) Global
    UDCustomDeviceMain loc_main = UdMain()
    return loc_main && akActor.GetFactionRank(loc_main.zadGagPanelFaction) != 0
EndFunction

; True while the player's bondage mode is on. The literal must match GooBelt_BondageMonitorScript.ActiveKey.
Bool Function IsBondageActive(Actor akActor) Global
    return akActor && StorageUtil.GetIntValue(akActor, "GooBelt_BondageActive", 0) == 1
EndFunction

; The arm restraints of bondage mode by kind: 0 armbinder, 1 boxbinder, 2 butterfly, 3 the invisible binding.
Int Function BondageRestraintCount() Global
    return 4
EndFunction

Int Function BondageBindingKind() Global
    return 3
EndFunction

; The colours of the arm restraints, taken from the worn Soul-Goo catsuit: 0 black (also with no catsuit), 1 red, 2
; white.
; The binding has no colour and the panel gag exists in black only.
Int Function BondageColourCount() Global
    return 3
EndFunction

; The restraint's FormID: black is the original record, red and white follow from 0x8F4 in the order red armbinder,
; boxbinder, butterfly, white armbinder, boxbinder, butterfly (inventory, then rendered). Add 1 for the rendered record.
Int Function BondageRestraintId(Int aiKind, Int aiColour, Bool abRendered) Global
    Int loc_rendered = 0
    if abRendered
        loc_rendered = 1
    endif
    if aiKind < 0 || aiKind > BondageBindingKind()
        return 0
    endif
    if aiKind == BondageBindingKind()
        return 0x8B4 + loc_rendered
    endif
    if aiColour == 0
        ; Armbinder 0x8AE, boxbinder 0x8B0, butterfly 0x8B2.
        return 0x8AE + aiKind * 2 + loc_rendered
    endif
    return 0x8F4 + (aiColour - 1) * 6 + aiKind * 2 + loc_rendered
EndFunction

Armor Function BondageRestraintRendered(Int aiKind, Int aiColour = 0) Global
    Int loc_id = BondageRestraintId(aiKind, aiColour, True)
    if loc_id == 0
        return None
    endif
    return GooBeltArmor(loc_id)
EndFunction

Armor Function BondageRestraintInventory(Int aiKind, Int aiColour = 0) Global
    Int loc_id = BondageRestraintId(aiKind, aiColour, False)
    if loc_id == 0
        return None
    endif
    return GooBeltArmor(loc_id)
EndFunction

; The kind of the arm restraint the actor wears in any colour, or -1 when none.
Int Function WornArmRestraintKind(Actor akActor) Global
    Int loc_kind = 0
    while loc_kind < BondageRestraintCount()
        Int loc_colour = 0
        while loc_colour < BondageColourCount()
            Armor loc_rendered = BondageRestraintRendered(loc_kind, loc_colour)
            if loc_rendered && akActor.GetItemCount(loc_rendered) > 0
                return loc_kind
            endif
            ; The binding has one colour only.
            if loc_kind == BondageBindingKind()
                loc_colour = BondageColourCount()
            else
                loc_colour += 1
            endif
        endwhile
        loc_kind += 1
    endwhile
    return -1
EndFunction

; True when the actor holds any form of the list (rendered devices are in the inventory exactly while locked). A loop
; over
; the entries, not GetItemCount on the list itself.
Bool Function WearsAnyOf(Actor akActor, FormList akForms) Global
    if !akForms
        return False
    endif
    Int loc_index = akForms.GetSize()
    while loc_index > 0
        loc_index -= 1
        Form loc_form = akForms.GetAt(loc_index)
        if loc_form && akActor.GetItemCount(loc_form) > 0
            return True
        endif
    endwhile
    return False
EndFunction

Int Function BondageCatsuitRedListId() Global
    return 0x900
EndFunction

Int Function BondageCatsuitWhiteListId() Global
    return 0x901
EndFunction

Int Function BondageRestraintListId() Global
    return 0x902
EndFunction

; The inventory form of the heavy bondage the actor wears, or None. UD's own record first (a stale entry is ignored),
; then
; DD's worn-device lookup for devices UD does not manage.
Armor Function WornHeavyBondageInventory(Actor akActor) Global
    UDCustomDeviceMain loc_main = UdMain()
    zadLibs loc_libs = DdLibs()
    if !loc_libs
        return None
    endif
    if loc_main
        UD_CustomDevice_RenderScript loc_device = loc_main.getHeavyBondageDevice(akActor)
        if loc_device && loc_device.deviceInventory && loc_device.deviceRendered \
            && akActor.GetItemCount(loc_device.deviceRendered) > 0
            return loc_device.deviceInventory
        endif
    endif
    return zadNativeFunctions.GetWornDevice(akActor, loc_libs.zad_DeviousHeavyBondage)
EndFunction

; The Warded arm cuffs' rendered record (GooBelt_WardedArmCuffs_Rendered).
Int Function WardedArmCuffsRenderedId() Global
    return 0x86D
EndFunction

Bool Function WearsWardedArmCuffs(Actor akActor) Global
    Armor loc_cuffs = GooBeltArmor(WardedArmCuffsRenderedId())
    return loc_cuffs && akActor.GetItemCount(loc_cuffs) > 0
EndFunction

; On every rendered and inventory record of ours, so our own devices can be told apart from other mods'.
Keyword Function DeviceKeyword() Global
    return Game.GetFormFromFile(0x801, "GooBelt.esp") as Keyword
EndFunction

Armor Function GooBeltArmor(Int aiFormId) Global
    return Game.GetFormFromFile(aiFormId, "GooBelt.esp") as Armor
EndFunction

Int Function WardedBeltRenderedId() Global
    return 0x806
EndFunction

Int Function WardedBraRenderedId() Global
    return 0x808
EndFunction

Int Function EvolvingBeltRenderedId() Global
    return 0x87D
EndFunction

Int Function GooSteelBeltRenderedId() Global
    return 0x804
EndFunction

Int Function GooSteelBraRenderedId() Global
    return 0x858
EndFunction

Int Function SoulGooBeltRenderedId() Global
    return 0x89F
EndFunction

; The form lists of every rendered Soul-Goo piece of a type: the Black piece first, then the armoured ones.
FormList Function GooBeltFormList(Int aiFormId) Global
    return Game.GetFormFromFile(aiFormId, "GooBelt.esp") as FormList
EndFunction

; The six armoured catsuit inventory records, whose ArmorCuirass keyword is hidden around equips.
Int Function SoulGooArmouredCatsuitListId() Global
    return 0x903
EndFunction

; Skyrim.esm ArmorCuirass: Devious Interests unequips an item that carries it at its naked time.
Keyword Function ArmorCuirassKeyword() Global
    return Game.GetFormFromFile(0x6C0EC, "Skyrim.esm") as Keyword
EndFunction

Int Function SoulGooCatsuitListId() Global
    return 0x8F0
EndFunction

Int Function SoulGooGlovesListId() Global
    return 0x8F1
EndFunction

Int Function SoulGooBootsListId() Global
    return 0x8F2
EndFunction

Int Function SoulGooHoodListId() Global
    return 0x8F3
EndFunction

; The plugs and piercings a cover makes inaccessible.
Keyword[] Function BlockableKeywords(zadLibs akLibs) Global
    Keyword[] loc_keywords = new Keyword[4]
    loc_keywords[0] = akLibs.zad_DeviousPlugAnal
    loc_keywords[1] = akLibs.zad_DeviousPlugVaginal
    loc_keywords[2] = akLibs.zad_DeviousPiercingsVaginal
    loc_keywords[3] = akLibs.zad_DeviousPiercingsNipple
    return loc_keywords
EndFunction

; None entries are skipped, since a keyword property can be unfilled.
Bool Function HasAnyKeyword(Form akForm, Keyword[] akKeywords) Global
    Int loc_index = 0
    while loc_index < akKeywords.Length
        if akKeywords[loc_index] && akForm.HasKeyword(akKeywords[loc_index])
            return True
        endif
        loc_index += 1
    endwhile
    return False
EndFunction

; Shared by GooBelt_EvolutionQuestScript and GooBelt_BondageMonitorScript. Each quest keeps its own mod event
; registration (events are per registrant) and passes itself as the owner of the form list its handler fills.

; Records a rendered device UD finished setting up on the player. The oldest entries are dropped past aiMaxTracked, as
; events for devices the quest never waits on also arrive.
Function TrackLockedDevice(Form akOwner, String asKey, Form akWearer, Form akRendered, Int aiMaxTracked) Global
    if akWearer != Game.GetPlayer() || !akRendered
        return
    endif
    if StorageUtil.FormListCount(akOwner, asKey) >= aiMaxTracked
        StorageUtil.FormListShift(akOwner, asKey)
    endif
    StorageUtil.FormListAdd(akOwner, asKey, akRendered, False)
EndFunction

; Waits for akRendered to appear in the owner's list, consumes the entry and returns True; returns False on timeout
; (plain DD devices that UD does not manage never send the event). The list is cleared by the caller before the call
; that
; triggers the event, never between that call and this wait, so a stale event cannot satisfy it.
Bool Function WaitForLockedEvent(Form akOwner, String asKey, Armor akRendered, Float afTimeoutSeconds, \
    Float afPollSeconds) Global
    Float loc_waited = 0.0
    while StorageUtil.FormListFind(akOwner, asKey, akRendered) < 0 && loc_waited < afTimeoutSeconds
        Utility.Wait(afPollSeconds)
        loc_waited += afPollSeconds
    endwhile

    if StorageUtil.FormListFind(akOwner, asKey, akRendered) < 0
        return False
    endif
    StorageUtil.FormListRemove(akOwner, asKey, akRendered, True)
    return True
EndFunction

; Whether the device is worn. With a keyword that is the worn-keyword test (the keyword is only meaningful while no
; other
; device carries it); without one, the rendered device being in the inventory, which is exactly while it is locked.
Bool Function IsDeviceWorn(Actor akActor, Armor akRendered, Keyword akKeyword) Global
    if akKeyword
        return akActor.WornHasKeyword(akKeyword)
    endif
    return akActor.GetItemCount(akRendered) > 0
EndFunction

; True while the device is still on the actor. The inventory item only counts when abCountInventory: a destroyed device
; leaves none, while a kept one is expected to stay in the inventory.
Bool Function IsDevicePresent(Actor akActor, Armor akInventory, Armor akRendered, Keyword akKeyword, \
    Bool abCountInventory) Global
    return IsDeviceWorn(akActor, akRendered, akKeyword) || (abCountInventory && akActor.GetItemCount(akInventory) > 0)
EndFunction

; UD often never runs removeDevice after scripted removals, leaving an entry marked unlocked that a later re-lock sits
; behind (getDeviceByInventory returns the first match). Finish UD's cleanup here. No-op when UD already finished.
Function FinishUDRemoval(Actor akActor, UDCustomDeviceMain akMain, UD_CustomDevice_RenderScript akDevice, \
    String asLabel) Global
    if !akMain || !akDevice.IsUnlocked || akDevice._isRemoved
        return
    endif

    ; UD's removeDevice may already be running; give it a moment before unregistering the entry.
    Float loc_waited = 0.0
    while akDevice._removeDeviceCalled && !akDevice._isRemoved && loc_waited < 2.0
        Utility.Wait(0.1)
        loc_waited += 0.1
    endwhile

    Debug.Trace("GooBelt: " + asLabel + " finishing UD's cleanup of " + akDevice.deviceInventory)
    akDevice.removeDevice(akActor)
    if akMain.isRegistered(akActor)
        akMain.getNPCSlot(akActor).unregisterDevice(akDevice)
    endif
EndFunction

; One removal pass: unlocks a worn device through UD (so the render script runs its own removal) and waits until it is
; gone, then finishes UD's cleanup. The caller guards on IsDevicePresent and owns the authorization flag and any
; retries.
; abDestroy is passed to unlockRestrain and decides whether the inventory item counts as present. The evolution flag
; tells UD to skip the device's unlock rewards. DD can re-equip a device that an earlier removal unequipped as a side
; effect, which lands a moment after, hence the settle pause. A rendered device worn with no inventory item is orphaned
; (UD cannot unlock it, e.g. after another mod re-locked the render alone), so it is unequipped and removed directly;
; what UD and DD do on a directly removed render is reasoned, unverified.
Function RemoveDeviceOnce(Actor akActor, UDCustomDeviceMain akMain, Armor akInventory, Armor akRendered, \
    Keyword akKeyword, Bool abDestroy, Float afTimeoutSeconds, Float afPollSeconds, Float afSettleSeconds, \
    String asLabel) Global
    UD_CustomDevice_RenderScript loc_device = None
    if akActor.GetItemCount(akRendered) > 0 && akActor.GetItemCount(akInventory) == 0
        ; A stale UD entry may still exist; FinishUDRemoval cleans it up once the device is gone.
        if akMain
            loc_device = akMain.getDeviceByInventory(akActor, akInventory)
        endif
        Debug.Trace("GooBelt: " + asLabel + " found orphaned " + akRendered \
            + " with no inventory item; removing it directly")
        akActor.UnequipItem(akRendered, False, True)
        akActor.RemoveItem(akRendered, akActor.GetItemCount(akRendered), True)
    elseif IsDeviceWorn(akActor, akRendered, akKeyword)
        if akMain
            loc_device = akMain.getDeviceByInventory(akActor, akInventory)
        endif

        if loc_device
            loc_device.unlockRestrain(abDestroy, True, True)
        else
            ; No DD fallback: every device passed here is ours and carries zad_QuestItem, which
            ; zadlibs_UDPatch.UnlockDevice refuses.
            Debug.Trace("GooBelt: " + asLabel + " found no UD script for " + akInventory + "; cannot remove it")
        endif
    else
        ; Not worn, but the inventory item is left over.
        Int loc_left = akActor.GetItemCount(akInventory)
        Debug.Trace("GooBelt: " + asLabel + " removing " + loc_left + " leftover " + akInventory \
            + " from the inventory")
        akActor.RemoveItem(akInventory, loc_left, True)
    endif

    Float loc_waited = 0.0
    while IsDevicePresent(akActor, akInventory, akRendered, akKeyword, abDestroy) && loc_waited < afTimeoutSeconds
        Utility.Wait(afPollSeconds)
        loc_waited += afPollSeconds
    endwhile

    Utility.Wait(afSettleSeconds)
    if loc_device && !IsDevicePresent(akActor, akInventory, akRendered, akKeyword, abDestroy)
        FinishUDRemoval(akActor, akMain, loc_device, asLabel)
    endif
EndFunction

; Our own scripted removals (Goo Evolution, the bondage monitor) bypass both lockout seals and a missing key route while
; they hold the player's authorization, read by GooBelt_DeviceRenderScript.IsScriptedRemoval and the Warded monitor. It
; is a count, so overlapping removals by different quests cannot clear each other's: every AuthorizeRemoval needs
; exactly one RevokeRemoval on every path out. Never used for lockout counting.
String Function RemovalAuthorizedKey() Global
    return "GooBelt_RemovalAuthorized"
EndFunction

Function AuthorizeRemoval(Actor akActor) Global
    StorageUtil.AdjustIntValue(akActor, RemovalAuthorizedKey(), 1)
EndFunction

; Floors at 0 (and forgets the key there), so a revoke after a ResetRemoval cannot leave a negative count.
Function RevokeRemoval(Actor akActor) Global
    if StorageUtil.AdjustIntValue(akActor, RemovalAuthorizedKey(), -1) <= 0
        StorageUtil.UnsetIntValue(akActor, RemovalAuthorizedKey())
    endif
EndFunction

; Drops every holder's authorization. Only for recovery from a thread a game load lost mid-removal, which can never
; revoke; the revokes of threads that are still running then find 0 and stay there.
Function ResetRemoval(Actor akActor) Global
    StorageUtil.UnsetIntValue(akActor, RemovalAuthorizedKey())
EndFunction

Bool Function IsRemovalAuthorized(Actor akActor) Global
    return StorageUtil.GetIntValue(akActor, RemovalAuthorizedKey(), 0) > 0
EndFunction

; Locks a device through DD and waits until UD reports akRendered set up; True when the event arrived (the entry is
; consumed). False on timeout, or at once without a rendered device: plain DD devices that UD does not manage never send
; the event, so the caller checks the worn state. The owner's list is cleared before the lock and never between it and
; the wait, so a stale event cannot satisfy it. A non-empty asEquipFlagKey names a player flag set across the lock, and
; cleared only after the wait: the equip event that the lock triggers arrives after LockDevice returns.
Bool Function LockDeviceAndWait(Form akOwner, String asKey, Actor akActor, zadLibs akLibs, Armor akInventory, \
    Armor akRendered, String asEquipFlagKey, Float afTimeoutSeconds, Float afPollSeconds, String asLabel) Global
    StorageUtil.FormListClear(akOwner, asKey)
    if asEquipFlagKey != ""
        StorageUtil.SetIntValue(akActor, asEquipFlagKey, 1)
    endif
    akLibs.LockDevice(akActor, akInventory)

    Bool loc_event = False
    if akRendered
        loc_event = WaitForLockedEvent(akOwner, asKey, akRendered, afTimeoutSeconds, afPollSeconds)
    else
        Debug.Trace("GooBelt: " + asLabel + " has no rendered device for " + akInventory + "; not waiting for UD")
    endif
    if asEquipFlagKey != ""
        StorageUtil.SetIntValue(akActor, asEquipFlagKey, 0)
    endif
    return loc_event
EndFunction

; Shows asPrefix, the minutes until afUntilDays (game days) rounded up, and " minutes."; nothing once it has passed.
Function NotifyMinutesLeft(String asPrefix, Float afUntilDays) Global
    Float loc_remaining = afUntilDays - Utility.GetCurrentGameTime()
    if loc_remaining > 0.0
        Int loc_minutes = Math.Ceiling(loc_remaining * 24.0 * 60.0)
        Debug.Notification(asPrefix + loc_minutes + " minutes.")
    endif
EndFunction
