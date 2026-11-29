Scriptname GooBelt_WardedMonitorScript extends Quest
{Grants the player a quest-flagged Warding Charm while any Warded piece is locked on.}

ReferenceAlias Property WardCharmAlias Auto
Armor Property WardedBeltRendered Auto
Armor Property WardedBraRendered Auto
Armor Property WardedCollarRendered Auto
Armor Property WardedArmCuffsRendered Auto
Armor Property WardedLegCuffsRendered Auto
; Covered devices are put back (docs/spec/devices/warded.md "Covered devices are put back"): the Goo Evolution belt,
; the Goo-Steel belt and bra, the Soul-Goo belts (Black, Red, White) and the prototype Soul-Goo belt are covers too.
zadLibs Property libs Auto
Armor Property EvolvingBeltRendered Auto
Armor Property GooSteelBeltRendered Auto
Armor Property GooSteelBraRendered Auto
Armor Property SoulGooBeltRendered Auto
Armor Property PureGooBeltRendered Auto
Armor Property SoulGooBeltRedRendered Auto
Armor Property SoulGooBeltWhiteRendered Auto
; On every rendered and inventory record of ours, so our own devices are never treated as removed plugs.
Keyword Property GooBeltDeviceKeyword Auto
; Trapped in Wards (docs/spec/quests/trapped-in-wards.md "Trapped in Wards quest"): once Goo Evolution is complete,
; the player's first lockout is held until Nicole is asked about it.
Quest Property GooEvolution Auto
Quest Property TrappedInWards Auto
; Mirrors the player's WardedLockUntilKey for dialogue conditions, which cannot read StorageUtil.
GlobalVariable Property LockUntilPlayer Auto

; Per-device lockout roll, in game days. Only four devices can ever count (belt: anal plug, vaginal
; plug, vaginal piercing; bra: nipple piercing), so the longest possible lockout is 4 x 3.5 = 14
; days without needing a hard limit.
String Property LockoutStartMessage = "The goo fiercely reacts to the devices it's meant to protect you from and has blocked the locks to protect you." AutoReadOnly
Float Property LockoutMinDaysPerDevice = 1.0 AutoReadOnly
Float Property LockoutMaxDaysPerDevice = 3.5 AutoReadOnly
; One in-game month: no lockout, however it is extended or released, runs longer than this from now.
Float Property MaxLockoutDays = 30.0 AutoReadOnly
String Property LockoutCappedMessage = "The wards can hold you no longer than a month." AutoReadOnly

; Real seconds. The settle lets UD finish destroying or moving the removed device; the timeout bounds the
; wait for the re-lock to report the rendered device equipped.
Float Property RelockSettleSeconds = 0.5 AutoReadOnly
; Longest wait for UD to report that it finished removing the old device (UDEvent_DeviceUnlocked). Plain DD
; devices that UD does not manage never send it, so this bounds the wait.
Float Property RelockUnlockedTimeoutSeconds = 10.0 AutoReadOnly
Float Property RelockTimeoutSeconds = 15.0 AutoReadOnly
Float Property RelockPollSeconds = 0.5 AutoReadOnly
; REPAIR OF LOST RENDERED COPIES. A vanilla jail strip removes the rendered copies of our quest devices while DD
; re-equips only their inventory items (zadEquipScript.OnUnequipped), leaving them invisible and unlocked. The repair
; re-locks every device in the player's lock record (GooBelt_Utils.LockedDevicesKey) that has its inventory item but
; no rendered copy, without touching the Warded lockout. Real seconds.
Float Property RepairDelaySeconds = 3.0 AutoReadOnly
Float Property RepairLoadDelaySeconds = 8.0 AutoReadOnly
Float Property RepairRetrySeconds = 2.0 AutoReadOnly
; Attempts per device before it is left alone until the next load (a lock DD refuses would otherwise loop).
Int Property MaxRepairAttempts = 3 AutoReadOnly
; Rendered devices UD finished setting up on the player, waited on by a repair re-lock.
String Property RepairLockedKey = "GooBelt_RepairUDLocked" AutoReadOnly
String Property RepairFailKey = "GooBelt_RepairFails" AutoReadOnly
; Set once a repair has been deferred for another mod's device of the same kind, so the trace is not repeated every retry.
String Property RepairDeferredKey = "GooBelt_RepairDeferred" AutoReadOnly
; Integer on the player: absent outside a repair burst; otherwise 1 when bondage mode was on when the burst began (the first
; ScheduleRepair after a strip), 0 when it was off. Cleared when the pass completes. The bondage monitor waits while it is set.
String Property RepairBondageWasActiveKey = "GooBelt_RepairBondageWasActive" AutoReadOnly
; The most that can be covered at once: belt (2 plugs, 1 piercing) or bra (1 piercing), with headroom.
Int Property MaxQueued = 8 AutoReadOnly
String Property QueuedRenderedKey = "GooBelt_RelockRendered" AutoReadOnly
String Property QueuedInventoryKey = "GooBelt_RelockInventory" AutoReadOnly
; Rendered devices UD has finished unlocking on the player. A StorageUtil list rather than an array member, for the same
; reason as the queue.
String Property UnlockedRenderedKey = "GooBelt_RelockUnlocked" AutoReadOnly
; Oldest entries are dropped past this, since unlocks of devices we never re-lock also arrive.
Int Property MaxUnlockedTracked = 16 AutoReadOnly
String Property UnlockedEventName = "UDEvent_DeviceUnlocked" AutoReadOnly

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
; The Devious Curses charm, resolved once per session (GetCharm) because every inventory removal asks for it. Cleared
; on every load (ResetTransientState), so installing or removing Devious Curses between sessions is picked up.
MiscObject _charm = None
Bool _charmResolved = False
Bool _loggedNoPo3 = False

; Re-lock queue: two StorageUtil form lists on this quest, kept at the same index. They are not script-level arrays
; because an array member added after a save was made cannot be created on that save's existing instance
; ("Cannot create an array into a non-array variable", seen in game). _generation changes on every load, so a thread that
; was in flight when the save was made can tell it is stale and stops.
Bool _relocking = False
Bool _repairing = False
Bool _repairDirty = False
Int _generation = 0
; The rendered device being re-locked now, so a removal event it causes is not queued again.
Armor _activeRendered = None

MiscObject Function GetCharm()
    if _charmResolved
        return _charm
    endif

    if Game.GetModByName(GooBelt_FormIds.DeviousCursesPlugin()) == 255
        if !_loggedNoDc
            _loggedNoDc = True
            Debug.Trace("GooBelt: Devious Curses not loaded; Warded charm is disabled")
        endif
        _charmResolved = True
        return None
    endif

    ; Devious Curses' native activation check looks for exactly this form, so a real charm has to be in the
    ; player's inventory. It is resolved at runtime so the plugin never depends on Devious Curses.
    MiscObject loc_charm = Game.GetFormFromFile(GooBelt_FormIds.DcWardCharmId(), \
        GooBelt_FormIds.DeviousCursesPlugin()) as MiscObject
    if !loc_charm && !_loggedNoDc
        _loggedNoDc = True
        Debug.Trace("GooBelt: Warding Charm form not found in " + GooBelt_FormIds.DeviousCursesPlugin())
    endif
    _charm = loc_charm
    _charmResolved = True
    return loc_charm
EndFunction

Bool Function IsWardedRendered(Form akItem)
    return akItem && (akItem == WardedBeltRendered || akItem == WardedBraRendered || akItem == WardedCollarRendered \
        || akItem == WardedArmCuffsRendered || akItem == WardedLegCuffsRendered)
EndFunction

; Rendered devices are in the inventory exactly while they are locked. The inventory item can
; be transiently unequipped by UD's menu, so equipped state is not used.
Bool Function IsWarded()
    Actor loc_player = Game.GetPlayer()
    return loc_player.GetItemCount(WardedBeltRendered) > 0 \
        || loc_player.GetItemCount(WardedBraRendered) > 0 \
        || loc_player.GetItemCount(WardedCollarRendered) > 0 \
        || loc_player.GetItemCount(WardedArmCuffsRendered) > 0 \
        || loc_player.GetItemCount(WardedLegCuffsRendered) > 0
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
    _repairing = False
    _repairDirty = False
    _charm = None
    _charmResolved = False
    ; A save made mid-repair would otherwise leave the lockout-skip key set for a later normal lock.
    StorageUtil.UnSetFormValue(Game.GetPlayer(), GooBelt_Utils.RepairingKey())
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
    Debug.Trace("GooBelt: took back ward charm, charms " + loc_before + " -> " + loc_player.GetItemCount(akCharm) \
        + ", ignoring=" + _ignoreRemovals)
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
        Debug.Trace("GooBelt: charm transferred to " + akDestContainer + ", ref " + akItemRef + "; resyncing; " \
            + loc_state)
        Refresh()
        return
    endif

    ; DC consumed one. Regranting whichever charm it took keeps the count right.
    Debug.Trace("GooBelt: DC consumed a charm; re-granting; " + loc_state)
    _charmGranted = False
    Refresh()
    Debug.Notification("The runes flare, and the charm reforms.")
EndFunction

; Global so the render scripts can call it without a quest reference.
Bool Function IsSealed(Actor akActor) Global
    ; Held days keep everything sealed until the player has talked to Nicole.
    return akActor && (StorageUtil.GetFloatValue(akActor, GooBelt_Utils.WardedLockUntilKey(), 0.0) \
        > Utility.GetCurrentGameTime() \
        || StorageUtil.GetFloatValue(akActor, GooBelt_Utils.WardedLockHeldDaysKey(), 0.0) > 0.0)
EndFunction

; Stores the lockout expiry, and mirrors it for the player so dialogue conditions can read it.
Function SetLockUntil(Actor akActor, Float afUntil)
    StorageUtil.SetFloatValue(akActor, GooBelt_Utils.WardedLockUntilKey(), afUntil)
    if akActor == Game.GetPlayer() && LockUntilPlayer
        LockUntilPlayer.SetValue(afUntil)
    endif
EndFunction

; Called once per Warded equip with the number of blocked devices beneath it. The duration is
; rolled once for the equip and scaled by that count, and added after any lockout already running.
; For the player, once Goo Evolution is complete, the days are held instead (see HoldLockout).
Function ExtendLockout(Actor akActor, Int aiCount)
    ; A repair re-lock restores what was worn; the lockout is neither started nor extended by it.
    If StorageUtil.GetFormValue(akActor, GooBelt_Utils.RepairingKey())
        Debug.Trace("GooBelt: lockout on " + akActor + " not extended during a repair re-lock")
        return
    EndIf
    Float loc_now = Utility.GetCurrentGameTime()
    Float loc_until = StorageUtil.GetFloatValue(akActor, GooBelt_Utils.WardedLockUntilKey(), 0.0)
    Float loc_min = GooBelt_Utils.ConfigFloat("WardedLockoutMinDays", LockoutMinDaysPerDevice)
    Float loc_max = GooBelt_Utils.ConfigFloat("WardedLockoutMaxDays", LockoutMaxDaysPerDevice)
    if loc_min > loc_max
        loc_min = loc_max
    endif
    Float loc_roll = Utility.RandomFloat(loc_min, loc_max)
    Bool loc_isPlayer = akActor == Game.GetPlayer()

    if loc_isPlayer && ShouldHold()
        HoldLockout(akActor, loc_roll, aiCount)
        return
    endif

    ; Read before updating: a lockout only begins when none was active.
    Bool loc_began = loc_until <= loc_now
    if loc_until < loc_now
        loc_until = loc_now
    endif

    loc_until = CapUntil(akActor, loc_until + loc_roll * aiCount, loc_now)
    Debug.Trace("GooBelt: lockout on " + akActor + " extended by " + (loc_roll * aiCount) + " day(s) (roll " \
        + loc_roll + " x " + aiCount + "), until " + loc_until)
    CommitLockout(akActor, loc_until, loc_began)
EndFunction

; Whether Nicole has released the first held lockout (Trapped in Wards stage 20). Her release reply is what unlocks
; bondage mode (the Special menu's "Engage bondage mode" and EngageBondage) and the manual lockout.
Bool Function NicoleReleasedFirstLockout()
    return TrappedInWards && TrappedInWards.GetStage() >= 20
EndFunction

; Whether the Special menu may offer the wearer a manual extension. It is earned: hidden until Nicole has
; released the first held lockout, and again whenever new rolls are held for her.
Bool Function CanExtendManually()
    return NicoleReleasedFirstLockout() && !ShouldHold()
EndFunction

; The player's own choice from the Special menu: rolls between the given days and adds them after any lockout
; already running. Starts a lockout (with its popup) when none was active.
Function ExtendLockoutManually(Actor akActor, Float afMinDays, Float afMaxDays)
    if akActor != Game.GetPlayer() || !CanExtendManually()
        Debug.Trace("GooBelt: refused manual lockout extension on " + akActor)
        return
    endif

    Float loc_now = Utility.GetCurrentGameTime()
    Float loc_until = StorageUtil.GetFloatValue(akActor, GooBelt_Utils.WardedLockUntilKey(), 0.0)
    Bool loc_began = loc_until <= loc_now
    if loc_until < loc_now
        loc_until = loc_now
    endif

    Float loc_base = loc_until
    Float loc_roll = Utility.RandomFloat(afMinDays, afMaxDays)
    loc_until = CapUntil(akActor, loc_until + loc_roll, loc_now)
    Debug.Trace("GooBelt: lockout on " + akActor + " extended manually by " + (loc_until - loc_base) \
        + " day(s) (roll " + loc_roll + " from " + afMinDays + " to " + afMaxDays + "), until " + loc_until)
    CommitLockout(akActor, loc_until, loc_began)

    ; The popup covers a lockout that just began.
    if !loc_began && loc_until > loc_base
        Debug.Notification("The runes tighten; the wards will hold you for about " \
            + DescribeDays(loc_until - loc_base) + " more.")
    endif
EndFunction

; Stores the new expiry and, for the player, arms the timer and shows the popup when a lockout just began.
Function CommitLockout(Actor akActor, Float afUntil, Bool abBegan)
    SetLockUntil(akActor, afUntil)
    if akActor == Game.GetPlayer()
        _expiryPending = True
        ArmExpiry(afUntil)
        if abBegan
            ; After the state is saved and the timer armed, so the popup cannot delay or lose them.
            Debug.MessageBox(LockoutStartMessage)
        endif
    endif
EndFunction

; Clamps an expiry to MaxLockoutDays from now. Only the player is told: others have no UI.
Float Function CapUntil(Actor akActor, Float afUntil, Float afNow)
    Float loc_cap = afNow + GooBelt_Utils.ConfigFloat("WardedLockoutCapDays", MaxLockoutDays)
    if afUntil <= loc_cap
        return afUntil
    endif
    NotifyCapped(akActor, afUntil - loc_cap)
    return loc_cap
EndFunction

Function NotifyCapped(Actor akActor, Float afCutDays)
    Debug.Trace("GooBelt: lockout on " + akActor + " capped at " \
        + GooBelt_Utils.ConfigFloat("WardedLockoutCapDays", MaxLockoutDays) + " day(s), cut " + afCutDays \
        + " day(s)")
    if akActor == Game.GetPlayer()
        Debug.Notification(LockoutCappedMessage)
    endif
EndFunction

; Hours under a day, otherwise days to one decimal.
String Function DescribeDays(Float afDays)
    if afDays < 1.0
        Int loc_hours = (afDays * 24.0 + 0.5) as Int
        if loc_hours <= 1
            return "1 hour"
        endif
        return loc_hours + " hours"
    endif

    Int loc_tenths = (afDays * 10.0 + 0.5) as Int
    if loc_tenths % 10 == 0
        if loc_tenths == 10
            return "1 day"
        endif
        return (loc_tenths / 10) + " days"
    endif
    return (loc_tenths / 10) + "." + (loc_tenths % 10) + " days"
EndFunction

; True while the player's rolls are held: Trapped in Wards is waiting for Nicole (held days already
; stored), or Goo Evolution is complete and Trapped in Wards has never started.
Bool Function ShouldHold()
    if StorageUtil.GetFloatValue(Game.GetPlayer(), GooBelt_Utils.WardedLockHeldDaysKey(), 0.0) > 0.0
        return True
    endif
    return GooEvolution && TrappedInWards && GooEvolution.IsCompleted() && TrappedInWards.GetStage() == 0
EndFunction

; Adds the rolled days to the held total without touching the expiry or arming the timer, and starts
; Trapped in Wards on the first one.
Function HoldLockout(Actor akActor, Float afRoll, Int aiCount)
    Float loc_held = StorageUtil.GetFloatValue(akActor, GooBelt_Utils.WardedLockHeldDaysKey(), 0.0)
    ; A lockout only begins when nothing was sealing the player, running or held. Starting Trapped in
    ; Wards always shows the popup too, even when another lockout was already running.
    Bool loc_began = !IsSealed(akActor)
    ; The running lockout and the held days together stay within the cap.
    Float loc_remaining = StorageUtil.GetFloatValue(akActor, GooBelt_Utils.WardedLockUntilKey(), 0.0) \
        - Utility.GetCurrentGameTime()
    if loc_remaining < 0.0
        loc_remaining = 0.0
    endif
    Float loc_room = GooBelt_Utils.ConfigFloat("WardedLockoutCapDays", MaxLockoutDays) - loc_remaining
    if loc_room < 0.0
        loc_room = 0.0
    endif
    loc_held += afRoll * aiCount
    if loc_held > loc_room
        NotifyCapped(akActor, loc_held - loc_room)
        loc_held = loc_room
    endif
    StorageUtil.SetFloatValue(akActor, GooBelt_Utils.WardedLockHeldDaysKey(), loc_held)
    Debug.Trace("GooBelt: lockout on " + akActor + " held " + (afRoll * aiCount) + " day(s) (roll " + afRoll + " x " \
        + aiCount + "), held total " + loc_held)

    if TrappedInWards.GetStage() == 0
        TrappedInWards.Start()
        TrappedInWards.SetStage(10)
        TrappedInWards.SetObjectiveDisplayed(10, True)
        loc_began = True
    endif
    if loc_began
        Debug.MessageBox(LockoutStartMessage)
    endif
EndFunction

; Nicole's reply to "I, err... did something I shouldn't have...": the held days start counting down now.
Function ReleaseHeldLockout()
    Actor loc_player = Game.GetPlayer()
    Float loc_held = StorageUtil.GetFloatValue(loc_player, GooBelt_Utils.WardedLockHeldDaysKey(), 0.0)
    ; HoldLockout stores 0 days when the cap left no room but still starts Trapped in Wards at stage 10; that quest
    ; must still move on to stage 20, so only the lockout arithmetic is skipped.
    if loc_held <= 0.0 && TrappedInWards.GetStage() != 10
        return
    endif

    if loc_held > 0.0
        Float loc_now = Utility.GetCurrentGameTime()
        Float loc_until = StorageUtil.GetFloatValue(loc_player, GooBelt_Utils.WardedLockUntilKey(), 0.0)
        if loc_until < loc_now
            loc_until = loc_now
        endif

        loc_until = CapUntil(loc_player, loc_until + loc_held, loc_now)
        SetLockUntil(loc_player, loc_until)
        StorageUtil.UnsetFloatValue(loc_player, GooBelt_Utils.WardedLockHeldDaysKey())
        Debug.Trace("GooBelt: lockout on " + loc_player + " extended by " + loc_held \
            + " day(s) (released from hold), until " + loc_until)
        _expiryPending = True
        ArmExpiry(loc_until)
    endif

    if TrappedInWards.GetStage() == 10
        TrappedInWards.SetObjectiveCompleted(10, True)
        TrappedInWards.SetStage(20)
        TrappedInWards.SetObjectiveDisplayed(20, True)
    endif
EndFunction

; Nicole's answer to "How long do you think until the goo relaxes?". Read from the stored expiry, which
; is authoritative; the dialogue condition only uses its mirror.
Function ShowRemainingTime()
    Float loc_remaining = StorageUtil.GetFloatValue(Game.GetPlayer(), GooBelt_Utils.WardedLockUntilKey(), 0.0) \
        - Utility.GetCurrentGameTime()
    if loc_remaining < 1.0
        Debug.MessageBox("Less than a day")
    else
        Int loc_days = Math.Floor(loc_remaining)
        if loc_days == 1
            Debug.MessageBox("1 day")
        else
            Debug.MessageBox(loc_days + " days")
        endif
    endif

    if TrappedInWards.GetStage() == 20
        TrappedInWards.SetObjectiveCompleted(20, True)
        TrappedInWards.SetStage(100)
    endif
EndFunction

Function ArmExpiry(Float afUntil)
    Float loc_hours = (afUntil - Utility.GetCurrentGameTime()) * 24.0
    if loc_hours < GooBelt_Utils.MinRearmHours()
        loc_hours = GooBelt_Utils.MinRearmHours()
    endif
    UnregisterForUpdateGameTime()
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
    ; Held days are not counting down; ReleaseHeldLockout re-arms this.
    if StorageUtil.GetFloatValue(Game.GetPlayer(), GooBelt_Utils.WardedLockHeldDaysKey(), 0.0) > 0.0
        return
    endif

    Float loc_until = StorageUtil.GetFloatValue(Game.GetPlayer(), GooBelt_Utils.WardedLockUntilKey(), 0.0)
    if loc_until > Utility.GetCurrentGameTime()
        ArmExpiry(loc_until)
        return
    endif

    _expiryPending = False
    if IsWarded()
        Debug.Notification("The Warded device has regained its normal state and can be unlocked.")
    else
        ; Nothing is worn any more (e.g. UD maintenance removed it), so there is nothing to announce.
        Debug.Trace("GooBelt: lockout expired with no Warded piece worn; no notification")
    endif
EndFunction

; ---- Covered devices are put back (docs/spec/devices/warded.md "Covered devices are put back") ----
; A plug or piercing under a worn cover (the Warded belt and bra, the Goo Evolution belt, the Goo-Steel belt and bra,
; the Soul-Goo belts and the prototype Soul-Goo belt) that anything but a debug path removes (e.g.
; the Devious Curses Magic Key) is locked back on as a fresh copy of the same inventory item. UD aborts a
; lock when the wearer already wears a device with the new device's keyword (UD_CustomDevice_EquipScript
; LockDevice, CheckConflict), and our covers carry those keywords, so the conflicting keyword is stripped from the
; cover for the duration of the lock and always restored. This never touches the Warded lockout or the charm.

; PUT-BACK COVERS: the covers whose worn state makes a removed plug or piercing be put back. The members are the Warded
; belt, Goo Evolution belt, Goo-Steel belt, Soul-Goo belt, prototype Soul-Goo belt, Warded bra, Goo-Steel bra and the Red
; and White Soul-Goo belts. The Soul-Goo catsuits are not covers (they are not chastity devices). See
; docs/spec/devices/warded.md "Covered devices are put back".
; The i-th put-back cover, or None past the end.
Armor Function PutBackCoverAt(Int aiIndex)
    if aiIndex == 0
        return WardedBeltRendered
    elseif aiIndex == 1
        return EvolvingBeltRendered
    elseif aiIndex == 2
        return GooSteelBeltRendered
    elseif aiIndex == 3
        return SoulGooBeltRendered
    elseif aiIndex == 4
        return PureGooBeltRendered
    elseif aiIndex == 5
        return WardedBraRendered
    elseif aiIndex == 6
        return GooSteelBraRendered
    elseif aiIndex == 7
        return SoulGooBeltRedRendered
    elseif aiIndex == 8
        return SoulGooBeltWhiteRendered
    endif
    return None
EndFunction

; The number of cases in PutBackCoverAt. ResetRelockState's RestoreKeyword list must be edited with it, as it restores
; the keywords of every cover.
Int Function PutBackCoverCount()
    return 9
EndFunction

; True when the cover is worn (rendered devices are in the inventory exactly while locked) and carries the keyword.
Bool Function PutBackCoverBlocks(Armor akCover, Keyword akKeyword)
    return akCover && akCover.HasKeyword(akKeyword) && Game.GetPlayer().GetItemCount(akCover) > 0
EndFunction

; The first worn cover that blocks the keyword, or None.
Armor Function FindPutBackCover(Keyword akKeyword)
    Int loc_index = 0
    while loc_index < PutBackCoverCount()
        Armor loc_cover = PutBackCoverAt(loc_index)
        if PutBackCoverBlocks(loc_cover, akKeyword)
            return loc_cover
        endif
        loc_index += 1
    endwhile
    return None
EndFunction

; True when the removed rendered device carries a keyword that some worn cover blocks.
Bool Function IsPutBackCovered(Armor akRendered)
    if !akRendered || !libs
        return False
    endif
    Keyword[] loc_keywords = GooBelt_Utils.BlockableKeywords(libs)
    Int loc_index = 0
    while loc_index < loc_keywords.Length
        if akRendered.HasKeyword(loc_keywords[loc_index]) && FindPutBackCover(loc_keywords[loc_index])
            return True
        endif
        loc_index += 1
    endwhile
    return False
EndFunction

; True while this monitor is re-locking akRendered: it is queued, or RelockOne is working on it now, and a cover is still
; worn. RelockOne strips the cover's blocked keyword for the duration of the lock (UD refuses a lock when the wearer
; already wears the keyword), so a keyword check alone cannot see the cover then. The Soul-Goo monitor uses this to leave
; the put-back copy alone; if the cover came off mid-re-lock the check fails and the catsuit removes the device as before.
Bool Function IsPutBackPending(Armor akRendered)
    if !akRendered || !IsAnyPutBackCoverWorn()
        return False
    endif
    return _activeRendered == akRendered || StorageUtil.FormListFind(self, QueuedRenderedKey, akRendered) >= 0
EndFunction

; True when any put-back cover's rendered form is in the player's inventory (it is in the inventory exactly while locked).
Bool Function IsAnyPutBackCoverWorn()
    Int loc_index = 0
    while loc_index < PutBackCoverCount()
        Armor loc_cover = PutBackCoverAt(loc_index)
        if loc_cover && Game.GetPlayer().GetItemCount(loc_cover) > 0
            return True
        endif
        loc_index += 1
    endwhile
    return False
EndFunction

Bool Function HasPo3()
    if zadNativeFunctions.PluginInstalled(GooBelt_Utils.Po3PluginName())
        return True
    endif
    if !_loggedNoPo3
        _loggedNoPo3 = True
        Debug.Trace("GooBelt: powerofthree's Papyrus Extender not loaded; covered devices are not put back")
    endif
    return False
EndFunction

; Mod event registrations are not saved, so this runs at startup and on every game load (from the alias Setup).
Function RegisterUnlockEvent()
    RegisterForModEvent(UnlockedEventName, "OnUDDeviceUnlocked")
    RegisterForModEvent("UDEvent_DeviceLocked", "OnUDDeviceLocked")
EndFunction

; UD finished setting up a device. Records ours on the player (the lock record) and lets a repair wait on it.
Event OnUDDeviceLocked(String asSource, Form akWearer, Form akInventory, Form akRendered)
    if akWearer != Game.GetPlayer() || !akRendered
        return
    endif
    Armor loc_rendered = akRendered as Armor
    if loc_rendered && GooBeltDeviceKeyword && loc_rendered.HasKeyword(GooBeltDeviceKeyword)
        GooBelt_Utils.RecordLockedDevice(Game.GetPlayer(), akInventory)
    endif
    GooBelt_Utils.TrackLockedDevice(self, RepairLockedKey, akWearer, akRendered, MaxUnlockedTracked)
EndEvent

; UD sends this at the very end of removing a device, after its onRemoveDevicePost has hidden the per-type HUD icon.
; Re-locking before then lets that late hide overwrite the new device's icon.
Event OnUDDeviceUnlocked(String asSource, Form akWearer, Form akInventory, Form akRendered)
    if akWearer != Game.GetPlayer() || !akRendered
        return
    endif
    if StorageUtil.FormListCount(self, UnlockedRenderedKey) >= MaxUnlockedTracked
        StorageUtil.FormListShift(self, UnlockedRenderedKey)
    endif
    StorageUtil.FormListAdd(self, UnlockedRenderedKey, akRendered, False)
EndEvent

; Called by GooBelt_WardedPlayerAlias for every other item removed from the player. The exemptions are read here,
; at removal time, because the debug paths clear their state once they finish.
Function OnRestraintRemoved(Form akBaseItem)
    Armor loc_rendered = akBaseItem as Armor
    if !loc_rendered || loc_rendered == _activeRendered
        return
    endif
    ; The alias is unfiltered, so most removals are not devices. Our own devices exit first.
    if GooBeltDeviceKeyword && loc_rendered.HasKeyword(GooBeltDeviceKeyword)
        return
    endif
    if !libs
        Debug.Trace("GooBelt: zadLibs unavailable; covered devices are not put back")
        return
    endif
    if loc_rendered.HasKeyword(libs.zad_InventoryDevice)
        return
    endif
    ; Only devious device renders that a cover can block are traced from here on; everything else stays silent.
    Bool loc_blockable = False
    Keyword[] loc_keywords = GooBelt_Utils.BlockableKeywords(libs)
    Int loc_index = 0
    while loc_index < loc_keywords.Length
        if loc_rendered.HasKeyword(loc_keywords[loc_index])
            loc_blockable = True
        endif
        loc_index += 1
    endwhile
    if !loc_blockable
        return
    endif
    if !IsPutBackCovered(loc_rendered)
        Debug.Trace("GooBelt: removed " + loc_rendered + " is not under a worn cover; not put back")
        return
    endif
    if !HasPo3()
        Debug.Trace("GooBelt: removed covered " + loc_rendered + " not put back: Papyrus Extender missing")
        return
    endif

    Actor loc_player = Game.GetPlayer()
    if StorageUtil.GetIntValue(loc_player, GooBelt_Utils.UdBlockSlotUpdateKey(), 0) == 1
        Debug.Trace("GooBelt: covered device " + loc_rendered + " removed by UD Unlock all; not put back")
        return
    endif
    if GooBelt_Utils.IsRemovalAuthorized(loc_player)
        Debug.Trace("GooBelt: covered device " + loc_rendered + " removed by our own script; not put back")
        return
    endif
    ; Heuristic: the MCM's single-device debug unlock runs with the Journal Menu open, and no event tells
    ; us it was a debug removal. A Magic Key or remove-all cast from the Journal Menu would be missed.
    if UI.IsMenuOpen("Journal Menu")
        Debug.Trace("GooBelt: covered device " + loc_rendered \
            + " removed with the Journal Menu open; treated as debug, not put back")
        return
    endif

    Armor loc_inventory = StorageUtil.GetFormValue(loc_rendered, "UD_InventoryDevice") as Armor
    if !loc_inventory
        loc_inventory = zadNativeFunctions.GetInventoryDevice(loc_rendered)
    endif
    if !loc_inventory
        Debug.Trace("GooBelt: no inventory item found for removed covered device " + loc_rendered)
        return
    endif
    ; A quest or generic-blocked device (the DD keywords GooBelt_SoulGooMonitorScript.IsExempt checks; its UD
    ; quest-keyword list is not needed here) is only removed by the mod that owns it: the DC Magic Key and DD's generic
    ; removals skip both keywords. That mod then stops tracking it, so a fresh copy would be an orphan that only its
    ; finished quest could take off again.
    if GooBelt_Utils.IsQuestOrGenericBlocked(libs, loc_inventory, loc_rendered)
        Debug.Trace("GooBelt: covered device " + loc_inventory + " is a quest or generic-blocked device; not put back")
        return
    endif

    if StorageUtil.FormListFind(self, QueuedRenderedKey, loc_rendered) >= 0
        Debug.Trace("GooBelt: covered device " + loc_rendered + " is already queued")
        return
    endif
    if StorageUtil.FormListCount(self, QueuedRenderedKey) >= MaxQueued
        Debug.Trace("GooBelt: re-lock queue full; covered device " + loc_rendered + " not put back")
        return
    endif
    StorageUtil.FormListAdd(self, QueuedRenderedKey, loc_rendered, True)
    StorageUtil.FormListAdd(self, QueuedInventoryKey, loc_inventory, True)
    Debug.Trace("GooBelt: queued covered device " + loc_inventory + " to be put back")
    ProcessRelocks()
EndFunction

; Serial: the Magic Key removes several devices at once, and each re-lock strips and restores cover keywords.
Function ProcessRelocks()
    if _relocking
        return
    endif

    _relocking = True
    Int loc_generation = _generation
    while StorageUtil.FormListCount(self, QueuedRenderedKey) > 0 && loc_generation == _generation
        ; Shift removes and returns the first entry; both lists move together.
        Armor loc_rendered = StorageUtil.FormListShift(self, QueuedRenderedKey) as Armor
        Armor loc_inventory = StorageUtil.FormListShift(self, QueuedInventoryKey) as Armor

        _activeRendered = loc_rendered
        RelockOne(loc_rendered, loc_inventory, loc_generation)
        if loc_generation == _generation
            _activeRendered = None
        endif
    endwhile
    if loc_generation == _generation
        ; Nothing is waiting any more, so leftover unlock events can only be stale.
        StorageUtil.FormListClear(self, UnlockedRenderedKey)
        _relocking = False
    endif
EndFunction

; One attempt per removed device; never retried.
Function RelockOne(Armor akRendered, Armor akInventory, Int aiGeneration)
    Actor loc_player = Game.GetPlayer()
    Float loc_waited = 0.0
    while loc_player.GetItemCount(akRendered) > 0 && loc_waited < RelockTimeoutSeconds
        Utility.Wait(RelockPollSeconds)
        loc_waited += RelockPollSeconds
    endwhile
    ; The event may already have arrived (it can precede the queueing), in which case this does not wait.
    loc_waited = 0.0
    while StorageUtil.FormListFind(self, UnlockedRenderedKey, akRendered) < 0 && loc_waited \
        < RelockUnlockedTimeoutSeconds && aiGeneration == _generation
        Utility.Wait(RelockPollSeconds)
        loc_waited += RelockPollSeconds
    endwhile
    if StorageUtil.FormListFind(self, UnlockedRenderedKey, akRendered) >= 0
        StorageUtil.FormListRemove(self, UnlockedRenderedKey, akRendered, True)
    elseif aiGeneration == _generation
        Debug.Trace("GooBelt: no UD unlock event for " + akRendered + "; putting it back anyway")
    endif
    Utility.Wait(RelockSettleSeconds)

    if aiGeneration != _generation
        return
    endif
    ; Something already put it back (UD maintenance), or the cover was legitimately removed meanwhile.
    if loc_player.GetItemCount(akRendered) > 0 || !IsPutBackCovered(akRendered)
        Debug.Trace("GooBelt: covered device " + akInventory + " no longer needs putting back")
        return
    endif

    Keyword[] loc_keywords = GooBelt_Utils.BlockableKeywords(libs)
    ; Every worn cover that carries a keyword the device has loses it, or UD refuses the lock. Nine covers at four
    ; keywords each is at most 36 pairs in theory, but a device carries one or two blockable keywords and the player
    ; wears few covers together, so 16 is ample.
    Armor[] loc_covers = new Armor[16]
    Keyword[] loc_stripped = new Keyword[16]
    Int loc_count = 0
    Int loc_index = 0
    while loc_index < loc_keywords.Length
        Keyword loc_keyword = loc_keywords[loc_index]
        if akRendered.HasKeyword(loc_keyword)
            Int loc_coverIndex = 0
            while loc_coverIndex < PutBackCoverCount() && loc_count < loc_covers.Length
                Armor loc_cover = PutBackCoverAt(loc_coverIndex)
                if PutBackCoverBlocks(loc_cover, loc_keyword)
                    PO3_SKSEFunctions.RemoveKeywordOnForm(loc_cover, loc_keyword)
                    loc_covers[loc_count] = loc_cover
                    loc_stripped[loc_count] = loc_keyword
                    loc_count += 1
                endif
                loc_coverIndex += 1
            endwhile
        endif
        loc_index += 1
    endwhile

    ; Not forced: force would swap out the worn device with the keyword, which is our cover.
    libs.LockDevice(loc_player, akInventory)
    loc_waited = 0.0
    while loc_player.GetItemCount(akRendered) == 0 && loc_waited < RelockTimeoutSeconds && aiGeneration == _generation
        Utility.Wait(RelockPollSeconds)
        loc_waited += RelockPollSeconds
    endwhile

    ; Always, even when the lock failed.
    loc_index = 0
    while loc_index < loc_count
        RestoreKeyword(loc_covers[loc_index], loc_stripped[loc_index])
        loc_index += 1
    endwhile

    if loc_player.GetItemCount(akRendered) > 0
        String loc_coverName = "belt"
        if loc_covers[0] == WardedBraRendered || loc_covers[0] == GooSteelBraRendered
            loc_coverName = "bra"
        endif
        Debug.Notification("The goo under your " + loc_coverName + " blocks removing the " + akInventory.GetName() \
            + ".")
    else
        Debug.Trace("GooBelt: could not put back " + akInventory)
    endif
EndFunction

Function RestoreKeyword(Armor akCover, Keyword akKeyword)
    if akCover && akKeyword && !akCover.HasKeyword(akKeyword)
        PO3_SKSEFunctions.AddKeywordToForm(akCover, akKeyword)
    endif
EndFunction

; Game load: forget any in-flight re-lock (its thread sees the new generation and stops) and put back every keyword a
; cover could have lost. Form edits made through the extender last for the session, so a save made mid-lock and
; loaded in the same session would otherwise keep the cover stripped (reasoned, unverified).
Function ResetRelockState()
    _generation += 1
    _relocking = False
    _activeRendered = None
    StorageUtil.FormListClear(self, QueuedRenderedKey)
    StorageUtil.FormListClear(self, QueuedInventoryKey)
    StorageUtil.FormListClear(self, UnlockedRenderedKey)

    if !libs || !zadNativeFunctions.PluginInstalled(GooBelt_Utils.Po3PluginName())
        return
    endif
    RestoreKeyword(WardedBeltRendered, libs.zad_DeviousPlugAnal)
    RestoreKeyword(WardedBeltRendered, libs.zad_DeviousPlugVaginal)
    RestoreKeyword(WardedBeltRendered, libs.zad_DeviousPiercingsVaginal)
    RestoreKeyword(EvolvingBeltRendered, libs.zad_DeviousPlugAnal)
    RestoreKeyword(EvolvingBeltRendered, libs.zad_DeviousPlugVaginal)
    RestoreKeyword(EvolvingBeltRendered, libs.zad_DeviousPiercingsVaginal)
    RestoreKeyword(GooSteelBeltRendered, libs.zad_DeviousPlugAnal)
    RestoreKeyword(GooSteelBeltRendered, libs.zad_DeviousPlugVaginal)
    RestoreKeyword(GooSteelBeltRendered, libs.zad_DeviousPiercingsVaginal)
    RestoreKeyword(SoulGooBeltRendered, libs.zad_DeviousPlugAnal)
    RestoreKeyword(SoulGooBeltRendered, libs.zad_DeviousPlugVaginal)
    RestoreKeyword(SoulGooBeltRendered, libs.zad_DeviousPiercingsVaginal)
    RestoreKeyword(PureGooBeltRendered, libs.zad_DeviousPlugAnal)
    RestoreKeyword(PureGooBeltRendered, libs.zad_DeviousPlugVaginal)
    RestoreKeyword(PureGooBeltRendered, libs.zad_DeviousPiercingsVaginal)
    RestoreKeyword(SoulGooBeltRedRendered, libs.zad_DeviousPlugAnal)
    RestoreKeyword(SoulGooBeltRedRendered, libs.zad_DeviousPlugVaginal)
    RestoreKeyword(SoulGooBeltRedRendered, libs.zad_DeviousPiercingsVaginal)
    RestoreKeyword(SoulGooBeltWhiteRendered, libs.zad_DeviousPlugAnal)
    RestoreKeyword(SoulGooBeltWhiteRendered, libs.zad_DeviousPlugVaginal)
    RestoreKeyword(SoulGooBeltWhiteRendered, libs.zad_DeviousPiercingsVaginal)
    RestoreKeyword(WardedBraRendered, libs.zad_DeviousPiercingsNipple)
    RestoreKeyword(GooSteelBraRendered, libs.zad_DeviousPiercingsNipple)
EndFunction

; ---- Repair of lost rendered copies ----

; Called by GooBelt_WardedPlayerAlias for every inventory change of the player. Cheap: no lock record, or an item that
; is not ours, does nothing.
Function NoteDeviceChange(Form akItem)
    Armor loc_armor = akItem as Armor
    if !loc_armor || !GooBeltDeviceKeyword || !loc_armor.HasKeyword(GooBeltDeviceKeyword)
        return
    endif
    ScheduleRepair(RepairDelaySeconds)
EndFunction

; Debounced: each call moves the single update, so a burst of events (a jail strip or release) runs one repair after it.
Function ScheduleRepair(Float afSeconds)
    Actor loc_player = Game.GetPlayer()
    if StorageUtil.FormListCount(loc_player, GooBelt_Utils.LockedDevicesKey()) > 0 || HasWardedInventory()
        ; Only the first call of a burst reads it: later calls come after the strip has already made bondage mode look broken.
        if StorageUtil.GetIntValue(loc_player, RepairBondageWasActiveKey, -1) < 0
            If GooBelt_Utils.IsBondageActive(loc_player)
                StorageUtil.SetIntValue(loc_player, RepairBondageWasActiveKey, 1)
            Else
                StorageUtil.SetIntValue(loc_player, RepairBondageWasActiveKey, 0)
            EndIf
        endif
        RegisterForSingleUpdate(afSeconds)
    endif
EndFunction

; True while the bondage monitor must not judge the player's devices: a repair pass is running, a jail strip is recent
; (GooBelt_Utils.IsJailStripRecent), or a recorded device is held
; without its rendered copy and its repair has attempts left. A scheduled repair alone does not count, so a plain device
; add or remove never holds the monitor back.
Bool Function IsRepairPending(Actor akPlayer)
    If _repairing
        return True
    EndIf
    ; The strip spreads over a few seconds, so the missing copies may not show yet; the stamp covers that gap.
    If GooBelt_Utils.IsJailStripRecent(akPlayer)
        return True
    EndIf
    String loc_key = GooBelt_Utils.LockedDevicesKey()
    Int loc_index = StorageUtil.FormListCount(akPlayer, loc_key)
    While loc_index > 0
        loc_index -= 1
        Armor loc_inventory = StorageUtil.FormListGet(akPlayer, loc_key, loc_index) as Armor
        ; A deferred repair and a removal in progress are not pending: the bondage monitor must keep working.
        If loc_inventory && StorageUtil.GetIntValue(self, RepairDeferredKey + loc_inventory, 0) == 0 \
            && !GooBelt_Utils.IsDeviceRemovalInProgress(akPlayer, loc_inventory) \
            && akPlayer.GetItemCount(loc_inventory) > 0 \
            && StorageUtil.GetIntValue(self, RepairFailKey + loc_inventory, 0) < MaxRepairAttempts
            Armor loc_rendered = zadNativeFunctions.GetRenderDevice(loc_inventory)
            If loc_rendered && akPlayer.GetItemCount(loc_rendered) == 0
                return True
            EndIf
        EndIf
    EndWhile
    return False
EndFunction

; A Warded set locked before the lock record existed has no record to repair from, so any Warded inventory item is a
; reason to look (AdoptUnrecordedWarded).
Bool Function HasWardedInventory()
    Actor loc_player = Game.GetPlayer()
    Int loc_piece = 0
    While loc_piece < 5
        Armor loc_inventory = GooBelt_Utils.WardedInventory(loc_piece)
        If loc_inventory && loc_player.GetItemCount(loc_inventory) > 0
            return True
        EndIf
        loc_piece += 1
    EndWhile
    return False
EndFunction

; Saves from before the lock record existed: a Warded piece the player has locked (its rendered copy is in the inventory, or
; DD keeps its inventory item equipped) but that has no record is added to it, so the repair covers it. The lockout and charm
; state is not consulted: a strip makes Refresh take the charm back, and the lockout may long have run out. Only the Warded
; set is adopted; every other device needs a record.
Function AdoptUnrecordedWarded(Actor akPlayer)
    AdoptWardedPiece(akPlayer, GooBelt_Utils.WardedInventory(0), WardedBeltRendered)
    AdoptWardedPiece(akPlayer, GooBelt_Utils.WardedInventory(1), WardedBraRendered)
    AdoptWardedPiece(akPlayer, GooBelt_Utils.WardedInventory(2), WardedCollarRendered)
    AdoptWardedPiece(akPlayer, GooBelt_Utils.WardedInventory(3), WardedArmCuffsRendered)
    AdoptWardedPiece(akPlayer, GooBelt_Utils.WardedInventory(4), WardedLegCuffsRendered)
EndFunction

Function AdoptWardedPiece(Actor akPlayer, Armor akInventory, Armor akRendered)
    If !akInventory || akPlayer.GetItemCount(akInventory) == 0 \
        || StorageUtil.FormListHas(akPlayer, GooBelt_Utils.LockedDevicesKey(), akInventory)
        return
    EndIf
    If akPlayer.GetItemCount(akRendered) > 0 || akPlayer.IsEquipped(akInventory)
        GooBelt_Utils.RecordLockedDevice(akPlayer, akInventory)
        Debug.Trace("GooBelt: repair adopted " + akInventory + " into the lock record (locked before the record existed)")
    EndIf
EndFunction

Event OnUpdate()
    RepairMissingRenders()
EndEvent

; Papyrus lets other threads run during latent calls, so a call that arrives while a repair runs only asks it to go
; round again, as Refresh does.
Function RepairMissingRenders()
    _repairDirty = True
    if _repairing
        return
    endif

    _repairing = True
    ; A pass that was running when the game was saved resumes on load. It must stop instead of clearing the new
    ; session's burst keys, waking bondage mode or clobbering _repairing.
    Int loc_generation = _generation
    Bool loc_again = False
    While _repairDirty && loc_generation == _generation
        _repairDirty = False
        loc_again = RepairPass(loc_generation)
        If loc_generation != _generation
            return
        EndIf
        If loc_again
            ; A menu, an authorized removal or a loading screen is in the way, or a repair has attempts left: try again shortly.
            RegisterForSingleUpdate(RepairRetrySeconds)
        EndIf
    EndWhile
    If loc_generation != _generation
        return
    EndIf
    If !loc_again
        StorageUtil.UnsetIntValue(Game.GetPlayer(), RepairBondageWasActiveKey)
        ; Everything is back: the strip is over, so the monitor need not wait out the rest of the window.
        StorageUtil.UnsetFloatValue(Game.GetPlayer(), GooBelt_Utils.JailStripAtKey())
    EndIf
    _repairing = False
    If !loc_again
        ; Told once, after every piece is back: the monitor judges the devices only now.
        GooBelt_BondageMonitorScript loc_bondage = GooBelt_Utils.BondageMonitor()
        If loc_bondage
            loc_bondage.Wake()
        EndIf
    EndIf
EndFunction

; Forgets the failure counts of every recorded device. On game load.
Function ResetRepairFailures()
    Actor loc_player = Game.GetPlayer()
    ; A burst that was running when the game was saved or loaded is scheduled again right after.
    StorageUtil.UnsetIntValue(loc_player, RepairBondageWasActiveKey)
    ; Real time restarts with the game, so a stamp from the previous session is meaningless.
    StorageUtil.UnsetFloatValue(loc_player, GooBelt_Utils.JailStripAtKey())
    Int loc_index = StorageUtil.FormListCount(loc_player, GooBelt_Utils.LockedDevicesKey())
    While loc_index > 0
        loc_index -= 1
        Form loc_inventory = StorageUtil.FormListGet(loc_player, GooBelt_Utils.LockedDevicesKey(), loc_index)
        StorageUtil.UnsetIntValue(self, RepairFailKey + loc_inventory)
        ; A removal in progress from the saved session is not one any more.
        GooBelt_Utils.ResetDeviceRemovalInProgress(loc_player, loc_inventory)
    EndWhile
EndFunction

; One pass over the lock record. True when it must run again later because the player cannot be touched now.
Bool Function RepairPass(Int aiGeneration)
    If aiGeneration != _generation
        return False
    EndIf
    Actor loc_player = Game.GetPlayer()
    String loc_key = GooBelt_Utils.LockedDevicesKey()
    if StorageUtil.FormListCount(loc_player, loc_key) == 0 && !HasWardedInventory()
        return False
    endif
    if Utility.IsInMenuMode() || GooBelt_Utils.IsRemovalAuthorized(loc_player) || loc_player.IsDead() \
        || !loc_player.Is3DLoaded()
        return True
    endif

    AdoptUnrecordedWarded(loc_player)

    ; The Warded pieces first, then the other devices, then bondage mode's gag and restraint: the bondage monitor reads the
    ; Warded state, and a bondage item refitted before the belt is back would be judged against a missing belt.
    Bool loc_again = False
    Int loc_phase = 0
    While loc_phase < 3
        Int loc_index = StorageUtil.FormListCount(loc_player, loc_key)
        While loc_index > 0
            loc_index -= 1
            Armor loc_inventory = StorageUtil.FormListGet(loc_player, loc_key, loc_index) as Armor
            If loc_inventory && loc_player.GetItemCount(loc_inventory) > 0
                Armor loc_rendered = zadNativeFunctions.GetRenderDevice(loc_inventory)
                If loc_rendered && RepairPhase(loc_inventory, loc_rendered) == loc_phase \
                    && NeedsRepair(loc_player, loc_inventory, loc_rendered)
                    If aiGeneration != _generation
                        return False
                    EndIf
                    If Utility.IsInMenuMode() || GooBelt_Utils.IsRemovalAuthorized(loc_player)
                        return True
                    EndIf
                    If RepairOne(loc_player, loc_inventory, loc_rendered, aiGeneration)
                        loc_again = True
                    EndIf
                EndIf
            EndIf
        EndWhile
        loc_phase += 1
    EndWhile
    return loc_again
EndFunction

; 0 for a Warded piece, 2 for bondage mode's gag and arm restraints, 1 for every other device: the order of the repair.
Int Function RepairPhase(Armor akInventory, Armor akRendered)
    If akRendered == WardedBeltRendered || akRendered == WardedBraRendered || akRendered == WardedCollarRendered \
        || akRendered == WardedArmCuffsRendered || akRendered == WardedLegCuffsRendered
        return 0
    EndIf
    GooBelt_BondageMonitorScript loc_bondage = GooBelt_Utils.BondageMonitor()
    If loc_bondage && loc_bondage.IsBondageModeItem(akInventory)
        return 2
    EndIf
    return 1
EndFunction

; True when a recorded device the player still has is not properly locked: no rendered copy (a jail strip), copies that
; came back early (a jail release returns the rendered copy while UD never initialised it, or twice), or a rendered copy
; that is not worn or that UD does not hold as a live locked device.
Bool Function NeedsRepair(Actor akPlayer, Armor akInventory, Armor akRendered)
    ; A device being removed on purpose is not lost.
    If GooBelt_Utils.IsDeviceRemovalInProgress(akPlayer, akInventory)
        return False
    EndIf
    Int loc_renderedCount = akPlayer.GetItemCount(akRendered)
    If loc_renderedCount == 0
        return True
    EndIf
    ; Extra inventory copies are not a fault: a spare crafted while one is worn is the player's own.
    If loc_renderedCount > 1
        Debug.Trace("GooBelt: " + akInventory + " has " + loc_renderedCount + " rendered copies; repairing")
        return True
    EndIf
    ; The ring has no body slot, so it is never "worn" by the slot test.
    If akRendered.GetSlotMask() != 0 && !akPlayer.IsEquipped(akRendered)
        Debug.Trace("GooBelt: rendered " + akRendered + " is in the inventory but not worn; repairing")
        return True
    EndIf
    UDCustomDeviceMain loc_main = GooBelt_Utils.UdMain()
    If loc_main
        UD_CustomDevice_RenderScript loc_device = GooBelt_Utils.FindUdDevice(akPlayer, loc_main, akInventory, akRendered)
        If !loc_device || loc_device._isRemoved || loc_device.IsUnlocked
            Debug.Trace("GooBelt: rendered " + akRendered + " is not a live UD device (found=" + loc_device + "); repairing")
            return True
        EndIf
    EndIf
    return False
EndFunction

; Re-locks one device whose rendered copy is missing, so the rendered copy and UD's registration come back. True when the
; attempt failed and another one is allowed.
Bool Function RepairOne(Actor akPlayer, Armor akInventory, Armor akRendered, Int aiGeneration)
    String loc_failKey = RepairFailKey + akInventory
    If StorageUtil.GetIntValue(self, loc_failKey, 0) >= MaxRepairAttempts
        return False
    EndIf
    If aiGeneration != _generation
        return False
    EndIf
    UDCustomDeviceMain loc_main = GooBelt_Utils.UdMain()
    If !libs || !loc_main
        Debug.Trace("GooBelt: repair of " + akInventory + " skipped: zadLibs or UD unavailable")
        return False
    EndIf

    ; The large ball gags and the arm restraints equip only while bondage mode authorizes it.
    ; Looked up by identity: the equip script extends ObjectReference, so it cannot be read from the inventory form.
    Bool loc_bondageItem = False
    GooBelt_BondageMonitorScript loc_bondageMonitor = GooBelt_Utils.BondageMonitor()
    If loc_bondageMonitor
        loc_bondageItem = loc_bondageMonitor.IsBondageModeItem(akInventory)
    EndIf
    ; Bondage mode as it was when the strip began: the live value may already have been changed by the strip itself.
    Int loc_wasActive = StorageUtil.GetIntValue(akPlayer, RepairBondageWasActiveKey, -1)
    Bool loc_bondageActive = loc_wasActive == 1
    If loc_wasActive < 0
        loc_bondageActive = GooBelt_Utils.IsBondageActive(akPlayer)
    EndIf
    If loc_bondageItem && !loc_bondageActive && !GooBelt_Utils.IsBondageActive(akPlayer)
        ; Bondage mode was off before the arrest and is off now, so the item has no business on the player: dropped without a message or a lock.
        GooBelt_Utils.SetIgnoreUnequip(akPlayer, akInventory)
        ; Every rendered copy goes too: an unworn one left loose in the inventory would pass for a worn device.
        Int loc_strayRendered = akPlayer.GetItemCount(akRendered)
        If loc_strayRendered > 0
            akPlayer.RemoveItem(akRendered, loc_strayRendered, True)
        EndIf
        akPlayer.RemoveItem(akInventory, akPlayer.GetItemCount(akInventory), True)
        Utility.Wait(GooBelt_Utils.RemoveSettleSeconds())
        GooBelt_Utils.ClearIgnoreUnequip(akPlayer, akInventory)
        GooBelt_Utils.ForgetLockedDevice(akPlayer, akInventory)
        Debug.Trace("GooBelt: removed stray " + akInventory + " whose rendered copy went missing (bondage mode is off)")
        return False
    EndIf

    ; Do not refit a gag or arm restraint over another mod's device of the same kind: the bondage monitor waits that
    ; device out, and a fit now would take its place and fail (2026-11-28 log: the binding was refitted while another
    ; mod's armbinder was still being removed). Deferring leaves the repair retrying until the device is gone.
    If loc_bondageItem
        Bool loc_foreign = False
        If GooBelt_Utils.IsBondageGagForm(akInventory)
            Armor loc_gag = zadNativeFunctions.GetWornDevice(akPlayer, libs.zad_DeviousGag)
            loc_foreign = akPlayer.WornHasKeyword(libs.zad_DeviousGag) \
                && GooBelt_Utils.WornBondageGagColor(akPlayer) < 0 && loc_gag != None \
                && !loc_gag.HasKeyword(GooBelt_Utils.DeviceKeyword())
        Else
            Armor loc_heavy = GooBelt_Utils.WornHeavyBondageInventory(akPlayer)
            loc_foreign = akPlayer.WornHasKeyword(libs.zad_DeviousHeavyBondage) \
                && GooBelt_Utils.WornArmRestraintKind(akPlayer) < 0 && loc_heavy != None \
                && !loc_heavy.HasKeyword(GooBelt_Utils.DeviceKeyword())
        EndIf
        If loc_foreign
            If StorageUtil.GetIntValue(self, RepairDeferredKey + akInventory, 0) == 0
                StorageUtil.SetIntValue(self, RepairDeferredKey + akInventory, 1)
                Debug.Trace("GooBelt: repair of " + akInventory \
                    + " deferred; another mod's device of the same kind is worn")
            EndIf
            return True
        EndIf
        StorageUtil.UnsetIntValue(self, RepairDeferredKey + akInventory)
    EndIf

    ; The lockout as it stands, so any change is undone below.
    String loc_untilKey = GooBelt_Utils.WardedLockUntilKey()
    String loc_heldKey = GooBelt_Utils.WardedLockHeldDaysKey()
    Float loc_untilBefore = StorageUtil.GetFloatValue(akPlayer, loc_untilKey, 0.0)
    Float loc_heldBefore = StorageUtil.GetFloatValue(akPlayer, loc_heldKey, 0.0)

    ; A stale UD entry (registered, never removed) would sit in front of the new one, so UD is told it is gone.
    UD_CustomDevice_RenderScript loc_stale = GooBelt_Utils.FindUdDevice(akPlayer, loc_main, akInventory, akRendered)
    If loc_stale && !loc_stale._isRemoved
        Debug.Trace("GooBelt: repair cleans up a stale UD entry for " + akInventory)
        loc_stale.removeDevice(akPlayer)
        If loc_main.isRegistered(akPlayer)
            loc_main.getNPCSlot(akPlayer).unregisterDevice(loc_stale)
        EndIf
    EndIf

    StorageUtil.SetFormValue(akPlayer, GooBelt_Utils.RepairingKey(), akInventory)
    ; Copies that came back early (a jail release returns the rendered copy, possibly twice, before UD set it up) are taken
    ; away so exactly one inventory item and one rendered copy remain, and the re-lock below creates the one rendered copy.
    ; The ignore flag stops DD re-equipping the inventory item that goes.
    Int loc_renderedCount = akPlayer.GetItemCount(akRendered)
    Int loc_inventoryCount = akPlayer.GetItemCount(akInventory)
    ; Extra inventory copies go with a double return (more than one rendered copy) or while a jail strip is recent (DD's
    ; fresh copy beside the original); otherwise they are the player's own spare, never removed.
    Int loc_extraInventory = 0
    If loc_inventoryCount > 1 && (loc_renderedCount > 1 || GooBelt_Utils.IsJailStripRecent(akPlayer))
        loc_extraInventory = loc_inventoryCount - 1
    EndIf
    If loc_renderedCount > 0 || loc_extraInventory > 0
        GooBelt_Utils.SetIgnoreUnequip(akPlayer, akInventory)
        If loc_renderedCount > 0
            akPlayer.RemoveItem(akRendered, loc_renderedCount, True)
        EndIf
        If loc_extraInventory > 0
            ; Which copy a plain RemoveItem takes is the engine's choice, so with GooBeltNative.dll the native keeps the best one
            ; (enchanted, then the highest temper, then the worn one) and removes the rest. Without it the engine chooses, and an
            ; armored piece's temper comes back from the actor's record (GooBelt_SoulGooPlayerAlias.SyncTemper), which this path
            ; never clears.
            If GooBelt_Utils.NativeCopyRankingAvailable() && GooBeltNative.RemoveWeakestCopies(akPlayer, akInventory, 1)
                Debug.Trace("GooBelt: repair kept the best copy of " + akInventory + " (native)")
            Else
                akPlayer.RemoveItem(akInventory, loc_extraInventory, True)
            EndIf
        EndIf
        Utility.Wait(GooBelt_Utils.RemoveSettleSeconds())
        GooBelt_Utils.ClearIgnoreUnequip(akPlayer, akInventory)
        Debug.Trace("GooBelt: repair removed " + loc_renderedCount + " early rendered and " + loc_extraInventory \
            + " extra inventory copies of " + akInventory)
    EndIf
    If aiGeneration != _generation
        Debug.Trace("GooBelt: repair of " + akInventory + " abandoned: the pass is stale")
        return False
    EndIf
    ; The inventory item is still equipped, so equipping it again would send no event: it is taken off quietly first.
    If akPlayer.IsEquipped(akInventory)
        GooBelt_Utils.SetIgnoreUnequip(akPlayer, akInventory)
        akPlayer.UnequipItem(akInventory, False, True)
        Float loc_waited = 0.0
        While akPlayer.IsEquipped(akInventory) && loc_waited < GooBelt_Utils.DeviceTimeoutSeconds()
            Utility.Wait(0.1)
            loc_waited += 0.1
        EndWhile
        ; Lets the unequip event run while the ignore flag is still set; the flag is cleared if nothing consumed it.
        Utility.Wait(GooBelt_Utils.RemoveSettleSeconds())
        GooBelt_Utils.ClearIgnoreUnequip(akPlayer, akInventory)
    EndIf

    If aiGeneration != _generation
        Debug.Trace("GooBelt: repair of " + akInventory + " abandoned: the pass is stale")
        return False
    EndIf
    String loc_equipFlag = ""
    If loc_bondageItem
        loc_equipFlag = GooBelt_Utils.BondageEquipAuthorizedKey()
    EndIf
    Bool loc_worn = GooBelt_Utils.FitDeviceAndWait(self, RepairLockedKey, akPlayer, libs, akInventory, akRendered, \
        None, loc_equipFlag, GooBelt_Utils.DeviceTimeoutSeconds(), GooBelt_Utils.DevicePollSeconds(), "repair")
    If aiGeneration != _generation
        Debug.Trace("GooBelt: repair of " + akInventory + " abandoned: the pass is stale")
        return False
    EndIf
    StorageUtil.UnSetFormValue(akPlayer, GooBelt_Utils.RepairingKey())

    Float loc_untilAfter = StorageUtil.GetFloatValue(akPlayer, loc_untilKey, 0.0)
    Float loc_heldAfter = StorageUtil.GetFloatValue(akPlayer, loc_heldKey, 0.0)
    If loc_untilAfter != loc_untilBefore || loc_heldAfter != loc_heldBefore
        SetLockUntil(akPlayer, loc_untilBefore)
        If loc_heldBefore > 0.0
            StorageUtil.SetFloatValue(akPlayer, loc_heldKey, loc_heldBefore)
        Else
            StorageUtil.UnsetFloatValue(akPlayer, loc_heldKey)
        EndIf
        Debug.Trace("GooBelt: repair of " + akInventory + " changed the lockout (ends " + loc_untilAfter + ", held " \
            + loc_heldAfter + "); restored to ends " + loc_untilBefore + ", held " + loc_heldBefore)
    EndIf

    If !loc_worn
        StorageUtil.AdjustIntValue(self, loc_failKey, 1)
        Debug.Trace("GooBelt: repair of " + akInventory + " did not bring its rendered copy back")
        return StorageUtil.GetIntValue(self, loc_failKey, 0) < MaxRepairAttempts
    EndIf
    StorageUtil.UnsetIntValue(self, loc_failKey)
    If loc_bondageItem
        Debug.Trace("GooBelt: repaired " + akInventory + " after its rendered copy went missing (bondage mode; lockout " \
            + "unchanged, ends " + loc_untilBefore + ")")
        ; The bondage monitor is told once, after the whole pass (RepairMissingRenders).
    Else
        Debug.Trace("GooBelt: repaired " + akInventory + " after its rendered copy went missing (lockout unchanged, ends " \
            + loc_untilBefore + ")")
    EndIf
    ; Charm state as for any worn Warded piece; granting it never touches the lockout.
    Refresh()
    return False
EndFunction
