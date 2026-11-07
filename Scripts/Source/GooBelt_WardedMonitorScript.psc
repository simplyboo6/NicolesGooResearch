Scriptname GooBelt_WardedMonitorScript extends Quest
{Grants the player a quest-flagged Warding Charm while any Warded piece is locked on.}

ReferenceAlias Property WardCharmAlias Auto
Armor Property WardedBeltRendered Auto
Armor Property WardedBraRendered Auto
Armor Property WardedCollarRendered Auto

; Devious Curses' native activation check looks for exactly this form, so a real charm has to be
; in the player's inventory. We resolve it at runtime so the plugin never depends on Devious Curses.
String Property DcPlugin = "Devious Curses.esp" AutoReadOnly
Int Property DcCharmFormId = 0x845 AutoReadOnly

; Game days, per wearer, after which the Warded pieces stop refusing removal minigames.
String Property LockUntilKey = "GooBelt_WardedLockUntil" AutoReadOnly
; Per-device lockout roll, in game days. Only four devices can ever count (belt: anal plug, vaginal
; plug, vaginal piercing; bra: nipple piercing), so the longest possible lockout is 4 x 3.5 = 14
; days without needing a hard limit.
Float Property LockoutMinDaysPerDevice = 1.0 AutoReadOnly
Float Property LockoutMaxDaysPerDevice = 3.5 AutoReadOnly
; Shortest re-arm, so an update that fires a hair early does not spin.
Float Property MinRearmHours = 0.02 AutoReadOnly

; Persisted with the save: the player's expiry notification has not been shown yet.
Bool _expiryPending = False
Bool _busy = False
Bool _dirty = False
; Explicit charm state. Inferring it from the reference (parent cell, IsDeleted) does not work: an
; inventoried reference is not detected. While warded the player holds their own charms plus
; exactly one granted by us.
Bool _charmGranted = False
; Our own RemoveItem calls whose remove events have not arrived yet. Events are delivered later,
; so a counter is needed rather than a flag.
Int _ignoreRemovals = 0
Bool _loggedNoDc = False

MiscObject Function GetCharm()
    if Game.GetModByName(DcPlugin) == 255
        if !_loggedNoDc
            _loggedNoDc = True
            Debug.Trace("GooBelt: Devious Curses not loaded; Warded charm is disabled")
        endif
        return None
    endif

    MiscObject loc_charm = Game.GetFormFromFile(DcCharmFormId, DcPlugin) as MiscObject
    if !loc_charm && !_loggedNoDc
        _loggedNoDc = True
        Debug.Trace("GooBelt: Warding Charm form not found in " + DcPlugin)
    endif
    return loc_charm
EndFunction

Bool Function IsWardedRendered(Form akItem)
    return akItem && (akItem == WardedBeltRendered || akItem == WardedBraRendered || akItem == WardedCollarRendered)
EndFunction

; Rendered devices are in the inventory exactly while they are locked. The inventory item can
; be transiently unequipped by UD's menu, so equipped state is not used.
Bool Function IsWarded()
    Actor loc_player = Game.GetPlayer()
    return loc_player.GetItemCount(WardedBeltRendered) > 0 \
        || loc_player.GetItemCount(WardedBraRendered) > 0 \
        || loc_player.GetItemCount(WardedCollarRendered) > 0
EndFunction

; Idempotent. Papyrus lets other threads run during latent calls, so a call that arrives while
; one is in progress only asks the running loop to go round again.
Function Refresh()
    _dirty = True
    if _busy
        return
    endif

    _busy = True
    while _dirty
        _dirty = False
        RefreshOnce()
    endwhile
    _busy = False
EndFunction

; Called on game load only. These flags live in the save: if a thread is lost mid-refresh or a
; removal event never arrives, they stay set and silently disable the ward. Resetting costs at
; worst one spurious regrant and message.
Function ResetTransientState()
    _busy = False
    _dirty = False
    _ignoreRemovals = 0
EndFunction

Function RefreshOnce()
    MiscObject loc_charm = GetCharm()
    if !loc_charm
        return
    endif

    Bool loc_warded = IsWarded()
    Int loc_count = Game.GetPlayer().GetItemCount(loc_charm)
    Debug.Trace("GooBelt: refresh warded=" + loc_warded + " granted=" + _charmGranted + " charms=" + loc_count)
    if loc_warded && (!_charmGranted || loc_count == 0)
        GrantCharm(loc_charm)
    elseif !loc_warded && _charmGranted
        TakeBackCharm(loc_charm)
    endif
EndFunction

Function GrantCharm(MiscObject akCharm)
    ; Cleared without deleting: any earlier charm still in the inventory is now a plain charm that
    ; stands in for the player's own one that Devious Curses consumed, so the count stays right.
    WardCharmAlias.Clear()

    Actor loc_player = Game.GetPlayer()
    ObjectReference loc_ref = loc_player.PlaceAtMe(akCharm, 1, True, False)
    WardCharmAlias.ForceRefTo(loc_ref)
    ; Passing the reference moves this exact charm, so the alias's quest-object flag applies to it.
    loc_player.AddItem(loc_ref, 1, True)
    _charmGranted = True
    Debug.Trace("GooBelt: granted ward charm " + loc_ref + ", charms=" + loc_player.GetItemCount(akCharm))
EndFunction

Function TakeBackCharm(MiscObject akCharm)
    Actor loc_player = Game.GetPlayer()
    Int loc_before = loc_player.GetItemCount(akCharm)
    ObjectReference loc_ref = WardCharmAlias.GetReference()
    if loc_ref
        ; Counted before removing: the remove event is delivered later and must not look like DC's.
        _ignoreRemovals += 1
        loc_player.RemoveItem(loc_ref, 1, True)
        if loc_player.GetItemCount(akCharm) >= loc_before
            ; The reference was stale, so nothing was removed and no event will come.
            _ignoreRemovals -= 1
            if loc_before > 0
                _ignoreRemovals += 1
                loc_player.RemoveItem(akCharm, 1, True)
            endif
        endif
    endif

    WardCharmAlias.Clear()
    _charmGranted = False
    Debug.Trace("GooBelt: took back ward charm, charms " + loc_before + " -> " + loc_player.GetItemCount(akCharm) + ", ignoring=" + _ignoreRemovals)
EndFunction

; Devious Curses consumes a charm with an engine RemoveItem that has no destination; there is
; no event from it, so this is inferred from the removal.
Function OnCharmRemoved(ObjectReference akItemRef, ObjectReference akDestContainer)
    MiscObject loc_charm = GetCharm()
    Int loc_count = 0
    if loc_charm
        loc_count = Game.GetPlayer().GetItemCount(loc_charm)
    endif
    String loc_state = "charms=" + loc_count + " granted=" + _charmGranted + " ignoring=" + _ignoreRemovals

    if _ignoreRemovals > 0
        _ignoreRemovals -= 1
        Debug.Trace("GooBelt: ignoring our own charm removal; " + loc_state)
        return
    endif

    if !IsWarded()
        Debug.Trace("GooBelt: charm removed while not warded; " + loc_state)
        return
    endif

    if akDestContainer || (akItemRef && akItemRef != WardCharmAlias.GetReference())
        ; Something moved a charm somewhere; the player's own charm was dropped or traded.
        Debug.Trace("GooBelt: charm transferred to " + akDestContainer + ", ref " + akItemRef + "; resyncing; " + loc_state)
        Refresh()
        return
    endif

    ; DC consumed one. Regranting whichever charm it took keeps the count right.
    Debug.Trace("GooBelt: DC consumed a charm; re-granting; " + loc_state)
    _charmGranted = False
    Refresh()
    Debug.Notification("The runes flare, and the charm reforms.")
EndFunction

; Global so the render scripts can call it without a quest reference. The literal must match
; LockUntilKey, which a global cannot read.
Bool Function IsSealed(Actor akActor) Global
    return akActor && StorageUtil.GetFloatValue(akActor, "GooBelt_WardedLockUntil", 0.0) > Utility.GetCurrentGameTime()
EndFunction

; Called once per Warded equip with the number of blocked devices beneath it. The duration is
; rolled once for the equip and scaled by that count, and added after any lockout already running.
Function ExtendLockout(Actor akActor, Int aiCount)
    Float loc_now = Utility.GetCurrentGameTime()
    Float loc_until = StorageUtil.GetFloatValue(akActor, LockUntilKey, 0.0)
    ; Read before updating: a lockout only begins when none was active.
    Bool loc_began = loc_until <= loc_now
    if loc_until < loc_now
        loc_until = loc_now
    endif

    Float loc_roll = Utility.RandomFloat(LockoutMinDaysPerDevice, LockoutMaxDaysPerDevice)
    loc_until += loc_roll * aiCount
    StorageUtil.SetFloatValue(akActor, LockUntilKey, loc_until)
    Debug.Trace("GooBelt: lockout on " + akActor + " extended by " + (loc_roll * aiCount) + " day(s) (roll " + loc_roll + " x " + aiCount + "), until " + loc_until)

    if akActor == Game.GetPlayer()
        _expiryPending = True
        ArmExpiry(loc_until)
        if loc_began
            ; After the state is saved and the timer armed, so the popup cannot delay or lose them.
            Debug.MessageBox("The goo fiercely reacts to the devices it's meant to protect you from and has blocked the locks to protect you.")
        endif
    endif
EndFunction

Function ArmExpiry(Float afUntil)
    Float loc_hours = (afUntil - Utility.GetCurrentGameTime()) * 24.0
    if loc_hours < MinRearmHours
        loc_hours = MinRearmHours
    endif
    RegisterForSingleUpdateGameTime(loc_hours)
EndFunction

; Re-arms, or fires immediately when the lockout ended while the game was not running.
Function ResumePending()
    if _expiryPending
        CheckExpiry()
    endif
EndFunction

Event OnUpdateGameTime()
    if _expiryPending
        CheckExpiry()
    endif
EndEvent

Function CheckExpiry()
    Float loc_until = StorageUtil.GetFloatValue(Game.GetPlayer(), LockUntilKey, 0.0)
    if loc_until > Utility.GetCurrentGameTime()
        ArmExpiry(loc_until)
        return
    endif

    _expiryPending = False
    if IsWarded()
        Debug.Notification("The warded device has regained its normal state and can be unlocked")
    else
        ; Nothing is worn any more (e.g. UD maintenance removed it), so there is nothing to announce.
        Debug.Trace("GooBelt: lockout expired with no Warded piece worn; no notification")
    endif
EndFunction
