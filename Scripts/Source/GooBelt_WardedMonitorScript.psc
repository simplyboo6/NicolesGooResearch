Scriptname GooBelt_WardedMonitorScript extends Quest
{Grants the player a quest-flagged Warding Charm while any Warded piece is locked on.}

ReferenceAlias Property WardCharmAlias Auto
Armor Property WardedBeltRendered Auto
Armor Property WardedBraRendered Auto
Armor Property WardedCollarRendered Auto
Armor Property WardedArmCuffsRendered Auto
Armor Property WardedLegCuffsRendered Auto
; Covered devices are put back (docs/spec/devices/warded.md "Covered devices are put back"): the Goo Evolution belt,
; the Goo-Steel belt and bra, the Soul-Goo belt and the Soul-Goo catsuits are covers too.
zadLibs Property libs Auto
Armor Property EvolvingBeltRendered Auto
Armor Property GooSteelBeltRendered Auto
Armor Property GooSteelBraRendered Auto
Armor Property SoulGooBeltRendered Auto
; Every rendered Soul-Goo catsuit: the Black one first, then the armoured Heavy and Light ones.
FormList Property SoulGooCatsuitList Auto
; On every rendered and inventory record of ours, so our own devices are never treated as removed plugs.
Keyword Property GooBeltDeviceKeyword Auto
; Trapped in Wards (docs/spec/quests/trapped-in-wards.md "Trapped in Wards quest"): once Goo Evolution is complete,
; the player's first lockout is held until Nicole is asked about it.
Quest Property GooEvolution Auto
Quest Property TrappedInWards Auto
; Mirrors the player's WardedLockUntilKey for dialogue conditions, which cannot read StorageUtil.
GlobalVariable Property LockUntilPlayer Auto

; Devious Curses' native activation check looks for exactly this form, so a real charm has to be
; in the player's inventory. We resolve it at runtime so the plugin never depends on Devious Curses.
String Property DcPlugin = "Devious Curses.esp" AutoReadOnly
Int Property DcCharmFormId = 0x845 AutoReadOnly

; Per-device lockout roll, in game days. Only four devices can ever count (belt: anal plug, vaginal
; plug, vaginal piercing; bra: nipple piercing), so the longest possible lockout is 4 x 3.5 = 14
; days without needing a hard limit.
String Property LockoutStartMessage = "The goo fiercely reacts to the devices it's meant to protect you from and has blocked the locks to protect you." AutoReadOnly
Float Property LockoutMinDaysPerDevice = 1.0 AutoReadOnly
Float Property LockoutMaxDaysPerDevice = 3.5 AutoReadOnly
; One in-game month: no lockout, however it is extended or released, runs longer than this from now.
Float Property MaxLockoutDays = 30.0 AutoReadOnly
String Property LockoutCappedMessage = "The wards can hold you no longer than a month." AutoReadOnly
; Shortest re-arm, so an update that fires a hair early does not spin.
Float Property MinRearmHours = 0.02 AutoReadOnly

; Real seconds. The settle lets UD finish destroying or moving the removed device; the timeout bounds the
; wait for the re-lock to report the rendered device equipped.
Float Property RelockSettleSeconds = 0.5 AutoReadOnly
; Longest wait for UD to report that it finished removing the old device (UDEvent_DeviceUnlocked). Plain DD
; devices that UD does not manage never send it, so this bounds the wait.
Float Property RelockUnlockedTimeoutSeconds = 10.0 AutoReadOnly
Float Property RelockTimeoutSeconds = 15.0 AutoReadOnly
Float Property RelockPollSeconds = 0.5 AutoReadOnly
; The most that can be covered at once: belt (2 plugs, 1 piercing) or bra (1 piercing), with headroom.
Int Property MaxQueued = 8 AutoReadOnly
String Property QueuedRenderedKey = "GooBelt_RelockRendered" AutoReadOnly
String Property QueuedInventoryKey = "GooBelt_RelockInventory" AutoReadOnly
; Rendered devices UD has finished unlocking on the player. A StorageUtil list rather than an array member,
; for the same old-save reason as the queue.
String Property UnlockedRenderedKey = "GooBelt_RelockUnlocked" AutoReadOnly
; Oldest entries are dropped past this, since unlocks of devices we never re-lock also arrive.
Int Property MaxUnlockedTracked = 16 AutoReadOnly
String Property UnlockedEventName = "UDEvent_DeviceUnlocked" AutoReadOnly
String Property Po3Plugin = "po3_PapyrusExtender.dll" AutoReadOnly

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
Bool _loggedNoPo3 = False

; Re-lock queue: two StorageUtil form lists on this quest, kept at the same index. They are not script-level arrays
; because an array member added after a save was made cannot be created on that save's existing instance
; ("Cannot create an array into a non-array variable", seen in game on 0.3.69). _generation changes on every load,
; so a thread that was in flight when the save was made can tell it is stale and stops.
Bool _relocking = False
Int _generation = 0
; The rendered device being re-locked now, so a removal event it causes is not queued again.
Armor _activeRendered = None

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
    Float loc_now = Utility.GetCurrentGameTime()
    Float loc_until = StorageUtil.GetFloatValue(akActor, GooBelt_Utils.WardedLockUntilKey(), 0.0)
    Float loc_roll = Utility.RandomFloat(LockoutMinDaysPerDevice, LockoutMaxDaysPerDevice)
    Bool loc_player = akActor == Game.GetPlayer()

    if loc_player && ShouldHold()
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

; Whether the Special menu may offer the wearer a manual extension. It is earned: hidden until Nicole has
; released the first held lockout (Trapped in Wards stage 20), and again whenever new rolls are held for her.
Bool Function CanExtendManually()
    return TrappedInWards && TrappedInWards.GetStage() >= 20 && !ShouldHold()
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
    Float loc_cap = afNow + MaxLockoutDays
    if afUntil <= loc_cap
        return afUntil
    endif
    NotifyCapped(akActor, afUntil - loc_cap)
    return loc_cap
EndFunction

Function NotifyCapped(Actor akActor, Float afCutDays)
    Debug.Trace("GooBelt: lockout on " + akActor + " capped at " + MaxLockoutDays + " day(s), cut " + afCutDays \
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
    Float loc_room = MaxLockoutDays - loc_remaining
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
; the Soul-Goo belt and the Soul-Goo catsuit) that anything but a debug path removes (e.g. the Devious Curses Magic
; Key) is locked back on as a fresh copy of the same inventory item. UD aborts a
; lock when the wearer already wears a device with the new device's keyword (UD_CustomDevice_EquipScript
; LockDevice, CheckConflict), and our covers carry those keywords, so the conflicting keyword is stripped from the
; cover for the duration of the lock and always restored. This never touches the Warded lockout or the charm.

; Fills any cover property that is None (a save from before 0.3.67 keeps the old property set). Idempotent and
; cheap, so it is called from the load path and before every cover lookup.
Function EnsureCoverForms()
    if !WardedBeltRendered
        WardedBeltRendered = GooBelt_Utils.GooBeltArmor(GooBelt_FormIds.WardedBeltRenderedId())
        Debug.Trace("GooBelt: healed WardedBeltRendered=" + WardedBeltRendered)
    endif
    if !WardedBraRendered
        WardedBraRendered = GooBelt_Utils.GooBeltArmor(GooBelt_FormIds.WardedBraRenderedId())
        Debug.Trace("GooBelt: healed WardedBraRendered=" + WardedBraRendered)
    endif
    if !EvolvingBeltRendered
        EvolvingBeltRendered = GooBelt_Utils.GooBeltArmor(GooBelt_FormIds.EvolvingBeltRenderedId())
        Debug.Trace("GooBelt: healed EvolvingBeltRendered=" + EvolvingBeltRendered)
    endif
    if !SoulGooCatsuitList
        SoulGooCatsuitList = GooBelt_Utils.GooBeltFormList(GooBelt_FormIds.SoulGooCatsuitListId())
        Debug.Trace("GooBelt: healed SoulGooCatsuitList=" + SoulGooCatsuitList)
    endif
    if !GooSteelBeltRendered
        GooSteelBeltRendered = GooBelt_Utils.GooBeltArmor(GooBelt_FormIds.GooSteelBeltRenderedId())
        Debug.Trace("GooBelt: healed GooSteelBeltRendered=" + GooSteelBeltRendered)
    endif
    if !GooSteelBraRendered
        GooSteelBraRendered = GooBelt_Utils.GooBeltArmor(GooBelt_FormIds.GooSteelBraRenderedId())
        Debug.Trace("GooBelt: healed GooSteelBraRendered=" + GooSteelBraRendered)
    endif
    if !SoulGooBeltRendered
        SoulGooBeltRendered = GooBelt_Utils.GooBeltArmor(GooBelt_FormIds.SoulGooBeltRenderedId())
        Debug.Trace("GooBelt: healed SoulGooBeltRendered=" + SoulGooBeltRendered)
    endif
    if !GooBeltDeviceKeyword
        GooBeltDeviceKeyword = GooBelt_Utils.DeviceKeyword()
        Debug.Trace("GooBelt: healed GooBeltDeviceKeyword=" + GooBeltDeviceKeyword)
    endif
    if !libs
        libs = GooBelt_Utils.DdLibs()
        Debug.Trace("GooBelt: healed libs=" + libs)
    endif
EndFunction

; PUT-BACK COVERS: the covers whose worn state makes a removed plug or piercing be put back. The members are the Warded
; belt, Goo Evolution belt, Goo-Steel belt, Soul-Goo belt, Warded bra, Goo-Steel bra and every Soul-Goo catsuit.
; GooBelt_SoulGooMonitorScript has a separate lock-suppression cover list (IsSuppressionCover) that differs on purpose:
; it has no Goo-Steel pieces or Soul-Goo belt. See docs/spec/devices/warded.md "Covered devices are put back" and
; docs/spec/devices/soul-goo.md "Covered devices".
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
        return WardedBraRendered
    elseif aiIndex == 5
        return GooSteelBraRendered
    elseif aiIndex >= 6 && SoulGooCatsuitList
        return SoulGooCatsuitList.GetAt(aiIndex - 6) as Armor
    endif
    return None
EndFunction

Int Function PutBackCoverCount()
    if !SoulGooCatsuitList
        return 6
    endif
    return 6 + SoulGooCatsuitList.GetSize()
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

Bool Function HasPo3()
    if zadNativeFunctions.PluginInstalled(Po3Plugin)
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
EndFunction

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
    ; The alias is unfiltered, so most removals are not devices. Our own devices exit first, before any healing.
    if GooBeltDeviceKeyword && loc_rendered.HasKeyword(GooBeltDeviceKeyword)
        return
    endif
    EnsureCoverForms()
    if !libs
        Debug.Trace("GooBelt: zadLibs unavailable; covered devices are not put back")
        return
    endif
    if loc_rendered.HasKeyword(GooBeltDeviceKeyword) || loc_rendered.HasKeyword(libs.zad_InventoryDevice)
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
    ; quest-keyword
    ; list is not needed here) is only removed by the mod that owns it: the DC Magic Key and DD's generic removals skip
    ; both keywords. That mod then stops tracking it, so a fresh copy would be an orphan that only its finished quest
    ; could
    ; take off again.
    if loc_inventory.HasKeyword(libs.zad_QuestItem) || loc_rendered.HasKeyword(libs.zad_QuestItem) \
        || loc_inventory.HasKeyword(libs.zad_BlockGeneric) || loc_rendered.HasKeyword(libs.zad_BlockGeneric)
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
    ; Every worn cover that carries a keyword the device has loses it, or UD refuses the lock. Fourteen covers (seven
    ; catsuits) at four keywords each is at most 56 pairs in theory, but a device carries one or two blockable keywords
    ; and
    ; the player wears one catsuit and few other covers together, so 16 is ample.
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
        elseif SoulGooCatsuitList && SoulGooCatsuitList.HasForm(loc_covers[0])
            loc_coverName = "catsuit"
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
    EnsureCoverForms()
    _generation += 1
    _relocking = False
    _activeRendered = None
    StorageUtil.FormListClear(self, QueuedRenderedKey)
    StorageUtil.FormListClear(self, QueuedInventoryKey)
    StorageUtil.FormListClear(self, UnlockedRenderedKey)

    if !libs || !zadNativeFunctions.PluginInstalled(Po3Plugin)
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
    RestoreKeyword(WardedBraRendered, libs.zad_DeviousPiercingsNipple)
    RestoreKeyword(GooSteelBraRendered, libs.zad_DeviousPiercingsNipple)
    Int loc_catsuit = 0
    while SoulGooCatsuitList && loc_catsuit < SoulGooCatsuitList.GetSize()
        Armor loc_catsuitRendered = SoulGooCatsuitList.GetAt(loc_catsuit) as Armor
        RestoreKeyword(loc_catsuitRendered, libs.zad_DeviousPlugAnal)
        RestoreKeyword(loc_catsuitRendered, libs.zad_DeviousPlugVaginal)
        RestoreKeyword(loc_catsuitRendered, libs.zad_DeviousPiercingsVaginal)
        RestoreKeyword(loc_catsuitRendered, libs.zad_DeviousPiercingsNipple)
        loc_catsuit += 1
    endwhile
EndFunction
