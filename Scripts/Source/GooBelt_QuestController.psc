Scriptname GooBelt_QuestController extends Quest

GlobalVariable Property BeltRecipeUnlocked Auto
GlobalVariable Property BraRecipeUnlocked Auto
Key Property SoulKey Auto
Ingredient Property ConcentratedGoo Auto
MiscObject Property BlackSoulGem Auto
MiscObject Property Gold Auto
Armor Property GooBeltInventory Auto
Faction Property NicoleHouseFaction Auto
ObjectReference Property NicoleRef Auto
; Goo Evolution decides, a game day after it completes, when Nicole's robes-stage set changes to the Warded belt, bra, collar and cuffs
; below.
GooBelt_EvolutionQuestScript Property GooEvolution Auto
; The Pure Goo Belt quest changes Nicole from stage 60: her mage robes go (the empty outfit) and she wears the Warded
; set with the unarmored Black Soul-Goo pieces.
GooBelt_PureGooBeltQuestScript Property PureGoo Auto
Outfit Property NicoleEmptyOutfit Auto
; The Pure Goo Suit quest changes her again from its stage 70: the Light Red armored catsuit, gloves and ballet boots replace the
; Black ones.
GooBelt_PureGooSuitQuestScript Property PureGooSuit Auto

; UD's main script: Nicole's devices come off through UD's authorized unlock (GooBelt_Utils.RemoveDeviceWithRetries), the
; same path as the player's spare suit, so DD does not log an unauthorized quest-item removal.
UDCustomDeviceMain Property UDCDmain Auto
; Rendered devices UD finished locking on Nicole (UDEvent_DeviceLocked), as a StorageUtil form list on this quest.
String Property LockedDevicesKey = "GooBelt_NicoleUDLocked" AutoReadOnly
String Property LockedEventName = "UDEvent_DeviceLocked" AutoReadOnly
Int Property MaxTrackedDevices = 16 AutoReadOnly

; Nicole wears her own devices, never the player-facing ones: UD lists every device registered on an actor, and
; its menu let the player unlock her Warded cuffs. Each is a quest-unique inventory + rendered pair (GooBelt_NicoleScript's set).
; GooBeltInventory above is only the player's own belt (IsWearingGooBelt).
Armor Property NicoleGooSteelBeltInventory Auto
Armor Property NicoleGooSteelBeltRendered Auto
Armor Property NicoleWardedBeltInventory Auto
Armor Property NicoleWardedBeltRendered Auto
Armor Property NicoleWardedBraInventory Auto
Armor Property NicoleWardedBraRendered Auto
Armor Property NicoleWardedCollarInventory Auto
Armor Property NicoleWardedCollarRendered Auto
Armor Property NicoleWardedArmCuffsInventory Auto
Armor Property NicoleWardedArmCuffsRendered Auto
Armor Property NicoleWardedLegCuffsInventory Auto
Armor Property NicoleWardedLegCuffsRendered Auto
Armor Property NicoleBlackCatsuitInventory Auto
Armor Property NicoleBlackCatsuitRendered Auto
Armor Property NicoleBlackGlovesInventory Auto
Armor Property NicoleBlackGlovesRendered Auto
Armor Property NicoleBlackBootsInventory Auto
Armor Property NicoleBlackBootsRendered Auto
Armor Property NicoleBlackHoodInventory Auto
Armor Property NicoleBlackHoodRendered Auto
Armor Property NicoleRedCatsuitInventory Auto
Armor Property NicoleRedCatsuitRendered Auto
Armor Property NicoleRedGlovesInventory Auto
Armor Property NicoleRedGlovesRendered Auto
Armor Property NicoleRedBootsInventory Auto
Armor Property NicoleRedBootsRendered Auto

; Nicole's ring: the marriage quest holds the controls-unlocked flag. Once it is set, EquipNicoleSet wears the stored choices
; (GooBelt_Utils.RingCtlKey, one integer per group on Nicole) instead of the stage-based set.
GooBelt_NicoleMarriageScript Property NicoleMarriage Auto
; The cosmetic Soul-Goo belt and the Goo-Steel bra she can be set to wear (Nicole's device controls); the other pieces are above.
Armor Property NicoleSoulGooBeltInventory Auto
Armor Property NicoleSoulGooBeltRendered Auto
Armor Property NicoleSoulGooBeltRedInventory Auto
Armor Property NicoleSoulGooBeltRedRendered Auto
Armor Property NicoleSoulGooBeltWhiteInventory Auto
Armor Property NicoleSoulGooBeltWhiteRendered Auto
Armor Property NicoleGooSteelBraInventory Auto
Armor Property NicoleGooSteelBraRendered Auto
; The Light armored Soul-Goo pieces her chosen set wears, one per color (the Light Red catsuit, gloves and boots are the NicoleRed* ones above).
Armor Property NicoleLightBlackCatsuitInventory Auto
Armor Property NicoleLightBlackCatsuitRendered Auto
Armor Property NicoleLightBlackGlovesInventory Auto
Armor Property NicoleLightBlackGlovesRendered Auto
Armor Property NicoleLightBlackBootsInventory Auto
Armor Property NicoleLightBlackBootsRendered Auto
Armor Property NicoleLightBlackHoodInventory Auto
Armor Property NicoleLightBlackHoodRendered Auto
Armor Property NicoleLightWhiteCatsuitInventory Auto
Armor Property NicoleLightWhiteCatsuitRendered Auto
Armor Property NicoleLightWhiteGlovesInventory Auto
Armor Property NicoleLightWhiteGlovesRendered Auto
Armor Property NicoleLightWhiteBootsInventory Auto
Armor Property NicoleLightWhiteBootsRendered Auto
Armor Property NicoleLightWhiteHoodInventory Auto
Armor Property NicoleLightWhiteHoodRendered Auto
Armor Property NicoleLightRedHoodInventory Auto
Armor Property NicoleLightRedHoodRendered Auto
; Her large ball gag per color (bondage mode): Nicole-only records. Her arm restraints are the player's own records (GooBelt_Utils.BondageRestraintInventory).
Armor Property NicoleBlackGagInventory Auto
Armor Property NicoleBlackGagRendered Auto
Armor Property NicoleRedGagInventory Auto
Armor Property NicoleRedGagRendered Auto
Armor Property NicoleWhiteGagInventory Auto
Armor Property NicoleWhiteGagRendered Auto

; The groups of her device controls. Values: Belt 0 none, 1 Warded, 2 Goo-Steel, 3 Soul-Goo; Bra 0 none, 1 Warded, 2 Goo-Steel;
; ArmCuffs and LegCuffs 0 off, 1 on; Catsuit, Gloves and Boots 0 off, 1 on (builds before the Color group stored 1 Black, 2 Red: any
; value above 1 reads as on); Color 1 Black, 2 Red, 3 White (the color of the catsuit, gloves, boots and hood); Hood 0 Nicole chooses, 1 on,
; 2 off; Wards 0 off, 1 on (the protection watcher's flag, GooBelt_Utils.NicoleWardsKey); Bondage 0 off (the default), 1 on (the large ball gag in the Color
; and, out of combat, an arm restraint in it).
String Property GroupBelt = "Belt" AutoReadOnly
String Property GroupBra = "Bra" AutoReadOnly
String Property GroupArmCuffs = "ArmCuffs" AutoReadOnly
String Property GroupLegCuffs = "LegCuffs" AutoReadOnly
String Property GroupCatsuit = "Catsuit" AutoReadOnly
String Property GroupGloves = "Gloves" AutoReadOnly
String Property GroupBoots = "Boots" AutoReadOnly
String Property GroupHood = "Hood" AutoReadOnly
String Property GroupColor = "Color" AutoReadOnly
String Property GroupWards = "Wards" AutoReadOnly
String Property GroupBondage = "Bondage" AutoReadOnly

; Her remembered arm restraint kind (GooBelt_FormIds: 0 armbinder, 1 boxbinder, 2 butterfly, 3 the invisible binding) and the Color (1 to 3) it was picked
; for, on Nicole, so a re-apply does not swap kinds. Cleared when Bondage goes off and on a divorce.
String Property NicoleBondageKindKey = "GooBelt_NicoleBondageKind" AutoReadOnly
String Property NicoleBondageColorKey = "GooBelt_NicoleBondageColor" AutoReadOnly

; Set on Nicole once her outfit is the empty one, so SetOutfit is not repeated on every EquipNicoleSet.
String Property NicoleSoulGooOutfitKey = "GooBelt_NicoleSoulGooOutfit" AutoReadOnly

; Game time, stored on the player, at which Nicole returns to the farmhouse.
String Property NicoleReturnTimeKey = "GooBelt_NicoleReturnTime" AutoReadOnly

; Set on Nicole (1) once ApplyNicoleBondage has replaced any large ball gag she wore from before the gags were shared with the player (a copy
; still carrying the old Nicole-only script). A one-time migration: nothing clears it.
String Property NicoleGagRefitKey = "GooBelt_NicoleGagRefit" AutoReadOnly

; Set on Nicole (1) plus the inventory item while WearNicolePiece skips a piece because another device holds its slot; only so the
; skip is traced once.
String Property NicoleSlotSkippedKey = "GooBelt_NicoleSlotSkipped" AutoReadOnly

; True while EquipNicoleSet runs, so overlapping callers do not race over the same equips.
Bool _equippingNicoleSet = False

; True while SetNicoleHood runs. An authorized removal is slow, so it holds the same exclusion as EquipNicoleSet.
Bool _settingNicoleHood = False

; Set when EquipNicoleSet or SetNicoleHood arrived during a SetNicoleHood run; that run then re-applies her whole set at the end.
Bool _nicoleRefreshPending = False

; Set when EquipNicoleSet arrived during an EquipNicoleSet run (for example the ring menu changing her choices); that run then
; runs the set once more from fresh state at the end, so the change is not lost.
Bool _nicoleEquipPending = False

; Set when SetNicoleHood arrived during an EquipNicoleSet run (combat started or ended mid-run); the chosen-set run then applies
; the hood and bondage once more at its end, otherwise it skips that second walk because it already applied both.
Bool _nicoleHoodPending = False

; True while Nicole is in combat (or within CombatHoodLingerSeconds after it) in the Soul-Goo or Red outfit: her hood is on for it.
; Reset when she loads (ResetNicoleCombatHood).
Bool _nicoleCombatHood = False

; True while Nicole is in combat (or within CombatHoodLingerSeconds after it) with Bondage on: her arms are free and her gag is off for it. Shares
; the hood's timer and is reset with it.
Bool _nicoleCombatArms = False

; Real seconds her hood stays on after combat ends; the quest's one OnUpdate also serves the queued dialogue notice.
Float Property CombatHoodLingerSeconds = 10.0 AutoReadOnly
; A notification raised by a dialogue fragment is lost while the Dialogue Menu is open, so it is queued and shown after
; the menu closes (the same rule Goo Evolution and the Pure Goo quests use).
Float Property NoticeDelaySeconds = 1.0 AutoReadOnly
Float Property NoticeMaxWaitSeconds = 30.0 AutoReadOnly
Float Property NoticePollSeconds = 0.5 AutoReadOnly

; Real time the queued notice may be shown, and its text; 0.0 when none is pending.
Float _noticeAt = 0.0
String _noticeText = ""
; Real time the combat hood comes off; 0.0 when no linger is pending. Shares the quest's one update with the notice.
Float _hoodLingerAt = 0.0

Int Property KeyPrice = 500 AutoReadOnly

Function JournalRead()
    UnlockBeltRecipe()

    if IsCompleted() || !IsRunning()
        return
    endif

    Int loc_stage = GetStage()
    if loc_stage >= 30
        ; Reading later only ensures the recipe is unlocked. Do not reset the
        ; stage, objectives, or the Nicole return timer.
        return
    endif

    SetStage(30)
    if loc_stage < 20
        ; The player skipped the guard and Wylandriah conversations entirely.
        SetObjectiveCompleted(10, True)
        SetObjectiveDisplayed(10, False)
        SetObjectiveCompleted(20, True)
        SetObjectiveDisplayed(20, False)
    else
        SetObjectiveCompleted(20, True)
    endif
    SetObjectiveDisplayed(30, True)
    Debug.Trace("GooBelt: journal advanced Goo Protection to stage 30")

    Actor loc_player = Game.GetPlayer()
    if loc_player && IsWearingGooBelt(loc_player)
        NotifyBeltEquipped(loc_player)
    endif
EndFunction

Function UnlockBeltRecipe()
    if BeltRecipeUnlocked && BeltRecipeUnlocked.GetValue() < 1
        BeltRecipeUnlocked.SetValue(1)
        Debug.Notification("Nicole's notes have unlocked the Goo-Steel Chastity Belt recipe.")
    endif
EndFunction

Function UnlockBraRecipe()
    if BraRecipeUnlocked && BraRecipeUnlocked.GetValue() < 1
        BraRecipeUnlocked.SetValue(1)
        QueueNotice("Nicole's instructions have unlocked the Goo-Steel Chastity Bra recipe.")
    endif
EndFunction

Bool Function IsWearingGooBelt(Actor akActor)
    return akActor && GooBeltInventory && akActor.IsEquipped(GooBeltInventory)
EndFunction

Function NotifyBeltEquipped(Actor akActor)
    if akActor != Game.GetPlayer()
        return
    endif

    if GetStage() < 30 || GetStage() >= 40
        return
    endif

    ; The deadline is stored before the stage change: the game can save between any two lines, and a stage-40 save without
    ; a deadline (the old ordering) now returns Nicole on the next load rather than stranding the quest.
    Float loc_days = GooBelt_Utils.NicoleReturnDays()
    StorageUtil.SetFloatValue(akActor, NicoleReturnTimeKey, Utility.GetCurrentGameTime() + loc_days)
    SetStage(40)
    SetObjectiveCompleted(30, True)
    SetObjectiveDisplayed(40, True)
    UnregisterForUpdateGameTime()
    RegisterForSingleUpdateGameTime(loc_days * 24.0)
    Debug.Trace("GooBelt: belt equipped; Nicole returns after " + loc_days + " game days")
EndFunction

; Nicole's return is waited for on game time: one wake at the return time, not a poll. A time change (or a wake that
; lands early) arms the wake again for what is left.
Function CheckNicoleReturn()
    if GetStage() != 40
        return
    endif

    Actor loc_player = Game.GetPlayer()
    if !loc_player || !NicoleRef
        ; Not resolvable right now: look again in a game hour rather than ending the wait.
        Debug.Trace("GooBelt: Nicole's return check found no player or Nicole reference; trying again in one game hour")
        UnregisterForUpdateGameTime()
        RegisterForSingleUpdateGameTime(1.0)
        return
    endif

    Float loc_returnTime = StorageUtil.GetFloatValue(loc_player, NicoleReturnTimeKey)
    Float loc_now = Utility.GetCurrentGameTime()
    if loc_returnTime > 0.0 && loc_now < loc_returnTime
        Float loc_hours = (loc_returnTime - loc_now) * 24.0
        if loc_hours < GooBelt_Utils.MinRearmHours()
            loc_hours = GooBelt_Utils.MinRearmHours()
        endif
        UnregisterForUpdateGameTime()
        RegisterForSingleUpdateGameTime(loc_hours)
        return
    endif

    NicoleRef.Enable()
    SetStage(50)
    WelcomePlayerToHouse()
    SetObjectiveCompleted(40, True)
    SetObjectiveDisplayed(50, True)
    Debug.Notification("Nicole has returned to the farmhouse.")
    Debug.Trace("GooBelt: Nicole returned after the configured delay")
EndFunction

Event OnUpdateGameTime()
    CheckNicoleReturn()
EndEvent

; Called from GooBelt_WardedPlayerAlias on init and load: a game-time update is not a durable state, so a stage-40 save is
; re-checked after every load. A save with no stored deadline (the old SetStage-before-timestamp window) falls through to
; CheckNicoleReturn returning her at once, which is better than a permanent soft-lock.
Function ResumeNicoleReturn()
    ; Real time restarts with the game session, so a notice or hood deadline saved in the previous one is meaningless.
    ; Rebase a pending notice so it still shows once, and drop the hood deadline (her load handler re-applies the current
    ; combat state and the set from fresh state).
    if _noticeText != ""
        _noticeAt = Utility.GetCurrentRealTime() + NoticeDelaySeconds
    else
        _noticeAt = 0.0
    endif
    _hoodLingerAt = 0.0
    ResetNicoleCombatHood()
    ScheduleNextWake()
    if IsRunning() && GetStage() == 40
        CheckNicoleReturn()
    endif
EndFunction

Function NicoleFeedGoo()
    if GetStage() != 50
        return
    endif

    Actor loc_player = Game.GetPlayer()
    if !loc_player || !ConcentratedGoo
        Debug.Trace("GooBelt: cannot force-feed the goo (player or ingredient missing)")
        return
    endif

    loc_player.AddItem(ConcentratedGoo, 1, true)
    loc_player.EquipItem(ConcentratedGoo)
    SetStage(60)
    SetObjectiveCompleted(50, True)
    SetObjectiveDisplayed(60, True)
    SetStage(65)
    SetObjectiveCompleted(60, True)
    SetObjectiveDisplayed(65, True)
    Debug.Trace("GooBelt: Nicole force-fed the player the concentrated black goo")
EndFunction

; The TIF_GooBelt_NicoleLater dialogue fragment calls this when the player defers the goo test; it only traces.
Function NicoleLater()
    if GetStage() != 50
        return
    endif

    Debug.Trace("GooBelt: player deferred the goo test")
EndFunction

Function NicoleTestComplete()
    if GetStage() != 65
        return
    endif

    SetStage(70)
    SetObjectiveCompleted(65, True)
    SetObjectiveDisplayed(70, True)
    EquipNicoleSet()
    Debug.Trace("GooBelt: goo test complete; key purchase unlocked")
EndFunction

Function WelcomePlayerToHouse()
    if GetStage() < 50 || !NicoleHouseFaction
        return
    endif

    Actor loc_player = Game.GetPlayer()
    if !loc_player || loc_player.IsInFaction(NicoleHouseFaction)
        return
    endif

    loc_player.AddToFaction(NicoleHouseFaction)
    loc_player.SetFactionRank(NicoleHouseFaction, 0)
    Debug.Trace("GooBelt: welcomed the player into Nicole's household")
EndFunction

Bool Function IsWardedSetDue()
    return GooEvolution && GooEvolution.WardedSetDue()
EndFunction

; True once The Pure Goo Belt has reached stage 60 and Nicole wears the Soul-Goo outfit.
Bool Function IsSoulGooOutfitDue()
    return PureGoo && PureGoo.GetStage() >= 60
EndFunction

; True once The Pure Goo Suit has reached stage 70 and Nicole wears the Red outfit instead of the Black one.
Bool Function IsRedOutfitDue()
    return PureGooSuit && PureGooSuit.GetStage() >= 70
EndFunction

; True from the moment the quests put Nicole's Warded collar on her: every set from the Warded one on includes it
; (EquipNicoleWardedSet), so this is the protection watcher's activation test (GooBelt_NicoleScript).
Bool Function IsNicoleCollarDue()
    return IsWardedSetDue() || IsSoulGooOutfitDue() || IsRedOutfitDue()
EndFunction

; True while EquipNicoleSet or SetNicoleHood runs on some thread, so the watcher does not mistake the devices they lock for foreign ones.
Bool Function IsNicoleSetBusy()
    return _equippingNicoleSet || _settingNicoleHood
EndFunction

; Goo Evolution's load handler calls this (its player alias is the one that sees every load) so Nicole's watcher re-registers
; its mod events, which are not saved.
Function NicoleWatcherLoaded()
    GooBelt_NicoleScript loc_nicole = NicoleRef as GooBelt_NicoleScript
    if loc_nicole
        loc_nicole.WatcherLoaded()
    endif
EndFunction

; True while The Pure Goo Suit has Nicole follow or wait, or while she is in combat in the Soul-Goo or Red outfit (and for
; CombatHoodLingerSeconds after it): her hood is on for exactly that time.
Bool Function IsHoodDue()
    if AreNicoleControlsUnlocked()
        ; The hood choice overrides the combat and adventure rule; "Nicole chooses" (0) keeps it.
        Int loc_hood = GetNicoleChoice(GroupHood)
        if loc_hood == 1
            return True
        elseif loc_hood == 2
            return False
        endif
    endif
    if _nicoleCombatHood && (IsSoulGooOutfitDue() || IsRedOutfitDue())
        return True
    endif
    return PureGooSuit && PureGooSuit.IsRunning() && PureGooSuit.GetCompanionState() > 0
EndFunction

; GooBelt_NicoleScript.OnCombatStateChanged calls this. She puts the hood on when combat starts; when it ends the hood stays for
; CombatHoodLingerSeconds and OnUpdate then takes it off unless she is back in combat or the adventure still needs it. The hood
; only belongs to the Soul-Goo and Red outfits, so it does nothing before them. Each hood change is a UD lock or unlock and takes
; a moment (SetNicoleHood).
Function SetNicoleInCombat(Bool abInCombat)
    Bool loc_hoodStage = IsSoulGooOutfitDue() || IsRedOutfitDue()
    Bool loc_bound = IsNicoleBondageOn()
    if !loc_hoodStage && !loc_bound
        return
    endif

    if abInCombat
        _hoodLingerAt = 0.0
        _nicoleCombatHood = loc_hoodStage
        ; Her arm restraint and her gag come off for the fight (SetNicoleHood applies it).
        _nicoleCombatArms = loc_bound
        if loc_bound
            ReleaseNicoleBondageForCombat()
        endif
        SetNicoleHood()
        ScheduleNextWake()
    else
        _hoodLingerAt = Utility.GetCurrentRealTime() + CombatHoodLingerSeconds
        ScheduleNextWake()
    endif
EndFunction

; Takes off the one arm restraint she wears, then her gag in any color, at once and ahead of everything else in the combat start: no wait for UD to
; idle, and whether or not a set or hood run is in progress (that run then respects _nicoleCombatArms, which is already set, and the refresh it
; queues finds her arms and mouth free). The recovery counter keeps the theft recovery out while UD moves the devices.
Function ReleaseNicoleBondageForCombat()
    Actor loc_nicole = NicoleRef as Actor
    if !loc_nicole
        return
    endif
    Int loc_kind = GooBelt_Utils.WornArmRestraintKind(loc_nicole)
    Int loc_gagColor = GooBelt_Utils.WornBondageGagColor(loc_nicole)
    if loc_kind < 0 && loc_gagColor < 0
        return
    endif
    Float loc_start = Utility.GetCurrentRealTime()
    StorageUtil.AdjustIntValue(loc_nicole, GooBelt_Utils.NicoleBeltRecoveryKey(), 1)
    if loc_kind >= 0
        Int loc_color = 0
        while loc_color < GooBelt_FormIds.BondageColourCount()
            Armor loc_rendered = GooBelt_Utils.BondageRestraintRendered(loc_kind, loc_color)
            if loc_rendered && loc_nicole.GetItemCount(loc_rendered) > 0
                WearNicolePiece(loc_nicole, GooBelt_Utils.BondageRestraintInventory(loc_kind, loc_color), loc_rendered, False)
            endif
            loc_color = GooBelt_Utils.NextRestraintColor(loc_kind, loc_color)
        endwhile
    endif
    RemoveNicoleGags(loc_nicole)
    StorageUtil.AdjustIntValue(loc_nicole, GooBelt_Utils.NicoleBeltRecoveryKey(), -1)
    Debug.Trace("GooBelt: combat release of arm restraint kind " + loc_kind + " and gag color " + loc_gagColor + " took " \
        + (Utility.GetCurrentRealTime() - loc_start) + " s")
EndFunction

; One update serves the queued notice and the hood linger, whichever comes first.
Event OnUpdate()
    Float loc_now = Utility.GetCurrentRealTime()
    if _noticeAt > 0.0 && loc_now >= _noticeAt
        String loc_text = _noticeText
        _noticeAt = 0.0
        _noticeText = ""
        if loc_text != ""
            GooBelt_Utils.WaitForDialogueClosed(NoticeMaxWaitSeconds, NoticePollSeconds)
            Debug.Notification(loc_text)
        endif
        loc_now = Utility.GetCurrentRealTime()
    endif

    ; The linger after combat is over: clear the flags unless she is fighting again, then re-apply from fresh state.
    if _hoodLingerAt > 0.0 && loc_now >= _hoodLingerAt
        Actor loc_nicole = NicoleRef as Actor
        if loc_nicole && loc_nicole.IsInCombat()
            ; Still fighting: the combat-end event arms a fresh linger.
            _hoodLingerAt = 0.0
        else
            _hoodLingerAt = 0.0
            _nicoleCombatHood = False
            ; Her gag and arms are put back by the same apply that takes the hood off.
            _nicoleCombatArms = False
            SetNicoleHood()
        endif
    endif
    ScheduleNextWake()
EndEvent

; A dialogue fragment cannot show a notification (the menu is still open), so it queues the text; OnUpdate shows it after
; the menu has closed.
Function QueueNotice(String asText)
    if asText == ""
        return
    endif
    _noticeText = asText
    _noticeAt = Utility.GetCurrentRealTime() + NoticeDelaySeconds
    ScheduleNextWake()
EndFunction

; Arms the quest's single update for whichever of the notice and hood linger comes first; cancels it when neither is due.
Function ScheduleNextWake()
    Float loc_now = Utility.GetCurrentRealTime()
    Float loc_delay = -1.0
    if _noticeAt > 0.0
        loc_delay = _noticeAt - loc_now
    endif
    if _hoodLingerAt > 0.0
        Float loc_hood = _hoodLingerAt - loc_now
        if loc_delay < 0.0 || loc_hood < loc_delay
            loc_delay = loc_hood
        endif
    endif
    UnregisterForUpdate()
    if loc_delay < 0.0
        return
    endif
    if loc_delay < 0.1
        loc_delay = 0.1
    endif
    RegisterForSingleUpdate(loc_delay)
EndFunction

; True while Nicole's combat state is set (hood on and/or bondage released for the fight).
Bool Function IsNicoleCombatFreed()
    return _nicoleCombatHood || _nicoleCombatArms
EndFunction

; Nicole's load handler calls this before EquipNicoleSet: the flag and its timer do not describe the new session, so it is only
; kept while she really is in combat.
Function ResetNicoleCombatHood()
    Actor loc_nicole = NicoleRef as Actor
    if (_nicoleCombatHood || _nicoleCombatArms) && !(loc_nicole && loc_nicole.IsInCombat())
        _hoodLingerAt = 0.0
        _nicoleCombatHood = False
        _nicoleCombatArms = False
        ScheduleNextWake()
    endif
EndFunction

; True for the pieces Nicole should be wearing now, so a stolen one is pulled back and a belt or bra she has swapped out is not.
; In her robes she wears a belt and a bra at every stage (DD NG's hider keeps them from drawing over the robes): the Goo-Steel belt and
; bra from Goo Protection stage 70, then the five Warded pieces (belt, bra, collar, both cuffs) in the Warded stage. In the Soul-Goo
; outfit that is seven pieces (three Soul-Goo, four Warded: no bra, as she says), and her Soul-Goo hood only while the adventure needs it
; or she is in combat. In the Red outfit the three Soul-Goo pieces are the Light Red ones, not the Black ones. Only her own devices count; the
; player-facing ones are never hers.
Bool Function IsNicoleSetPiece(Form akItem)
    if AreNicoleControlsUnlocked()
        return IsChosenNicolePiece(akItem)
    endif
    if IsSoulGooOutfitDue() || IsRedOutfitDue()
        if akItem == NicoleWardedBeltInventory || akItem == NicoleWardedBeltRendered \
            || akItem == NicoleWardedCollarInventory || akItem == NicoleWardedCollarRendered \
            || akItem == NicoleWardedArmCuffsInventory || akItem == NicoleWardedArmCuffsRendered \
            || akItem == NicoleWardedLegCuffsInventory || akItem == NicoleWardedLegCuffsRendered
            return True
        endif
        if IsHoodDue()
            if IsRedOutfitDue()
                if akItem == NicoleLightRedHoodInventory || akItem == NicoleLightRedHoodRendered
                    return True
                endif
            elseif akItem == NicoleBlackHoodInventory || akItem == NicoleBlackHoodRendered
                return True
            endif
        endif
        if IsRedOutfitDue()
            return akItem == NicoleRedCatsuitInventory || akItem == NicoleRedCatsuitRendered \
                || akItem == NicoleRedGlovesInventory || akItem == NicoleRedGlovesRendered \
                || akItem == NicoleRedBootsInventory || akItem == NicoleRedBootsRendered
        endif
        return akItem == NicoleBlackCatsuitInventory || akItem == NicoleBlackCatsuitRendered \
            || akItem == NicoleBlackGlovesInventory || akItem == NicoleBlackGlovesRendered \
            || akItem == NicoleBlackBootsInventory || akItem == NicoleBlackBootsRendered
    endif
    if IsWardedSetDue()
        return akItem == NicoleWardedBeltInventory || akItem == NicoleWardedBeltRendered \
            || akItem == NicoleWardedBraInventory || akItem == NicoleWardedBraRendered \
            || akItem == NicoleWardedCollarInventory || akItem == NicoleWardedCollarRendered \
            || akItem == NicoleWardedArmCuffsInventory || akItem == NicoleWardedArmCuffsRendered \
            || akItem == NicoleWardedLegCuffsInventory || akItem == NicoleWardedLegCuffsRendered
    endif
    if GetStage() >= 70
        return akItem == NicoleGooSteelBeltInventory || akItem == NicoleGooSteelBeltRendered \
            || akItem == NicoleGooSteelBraInventory || akItem == NicoleGooSteelBraRendered
    endif
    return False
EndFunction

; Once her device controls are unlocked: true for the pieces her stored choices put on her (the Warded collar always), and for her hood
; while IsHoodDue says so. The suit pieces are the Light armored ones of the chosen Color; the old unarmored Black pieces are never hers then.
Bool Function IsChosenNicolePiece(Form akItem)
    if akItem == NicoleWardedCollarInventory || akItem == NicoleWardedCollarRendered
        return True
    endif
    Int loc_belt = GetNicoleChoice(GroupBelt)
    if (loc_belt == 1 && (akItem == NicoleWardedBeltInventory || akItem == NicoleWardedBeltRendered)) \
        || (loc_belt == 2 && (akItem == NicoleGooSteelBeltInventory || akItem == NicoleGooSteelBeltRendered)) \
        || (loc_belt == 3 && IsColorPiece(akItem, GetNicoleChoice(GroupColor), NicoleSoulGooBeltInventory, NicoleSoulGooBeltRendered, \
            NicoleSoulGooBeltRedInventory, NicoleSoulGooBeltRedRendered, NicoleSoulGooBeltWhiteInventory, NicoleSoulGooBeltWhiteRendered))
        return True
    endif
    Int loc_bra = GetNicoleChoice(GroupBra)
    if (loc_bra == 1 && (akItem == NicoleWardedBraInventory || akItem == NicoleWardedBraRendered)) \
        || (loc_bra == 2 && (akItem == NicoleGooSteelBraInventory || akItem == NicoleGooSteelBraRendered))
        return True
    endif
    if GetNicoleChoice(GroupArmCuffs) == 1 && (akItem == NicoleWardedArmCuffsInventory || akItem == NicoleWardedArmCuffsRendered)
        return True
    endif
    if GetNicoleChoice(GroupLegCuffs) == 1 && (akItem == NicoleWardedLegCuffsInventory || akItem == NicoleWardedLegCuffsRendered)
        return True
    endif
    Int loc_color = GetNicoleChoice(GroupColor)
    if GetNicoleChoice(GroupCatsuit) == 1 && IsColorPiece(akItem, loc_color, NicoleLightBlackCatsuitInventory, NicoleLightBlackCatsuitRendered, \
        NicoleRedCatsuitInventory, NicoleRedCatsuitRendered, NicoleLightWhiteCatsuitInventory, NicoleLightWhiteCatsuitRendered)
        return True
    endif
    if GetNicoleChoice(GroupGloves) == 1 && IsColorPiece(akItem, loc_color, NicoleLightBlackGlovesInventory, NicoleLightBlackGlovesRendered, \
        NicoleRedGlovesInventory, NicoleRedGlovesRendered, NicoleLightWhiteGlovesInventory, NicoleLightWhiteGlovesRendered)
        return True
    endif
    if GetNicoleChoice(GroupBoots) == 1 && IsColorPiece(akItem, loc_color, NicoleLightBlackBootsInventory, NicoleLightBlackBootsRendered, \
        NicoleRedBootsInventory, NicoleRedBootsRendered, NicoleLightWhiteBootsInventory, NicoleLightWhiteBootsRendered)
        return True
    endif
    if IsNicoleBondageOn() && IsNicoleBondagePiece(akItem, loc_color)
        return True
    endif
    return IsHoodDue() && IsColorPiece(akItem, loc_color, NicoleLightBlackHoodInventory, NicoleLightBlackHoodRendered, \
        NicoleLightRedHoodInventory, NicoleLightRedHoodRendered, NicoleLightWhiteHoodInventory, NicoleLightWhiteHoodRendered)
EndFunction

; True once her controls are unlocked and her Bondage choice is on.
Bool Function IsNicoleBondageOn()
    return AreNicoleControlsUnlocked() && GetNicoleChoice(GroupBondage) == 1
EndFunction

; True for her gag in the Color aiColor, and for the arm restraint she wears now (the remembered kind in that Color); neither counts while her
; gag and arms are off for combat.
Bool Function IsNicoleBondagePiece(Form akItem, Int aiColor)
    if _nicoleCombatArms
        return False
    endif
    if IsColorPiece(akItem, aiColor, NicoleBlackGagInventory, NicoleBlackGagRendered, NicoleRedGagInventory, NicoleRedGagRendered, \
        NicoleWhiteGagInventory, NicoleWhiteGagRendered)
        return True
    endif
    Actor loc_nicole = NicoleRef as Actor
    if !loc_nicole
        return False
    endif
    Int loc_kind = StorageUtil.GetIntValue(loc_nicole, NicoleBondageKindKey, -1)
    if loc_kind < 0
        return False
    endif
    Int loc_color = NicoleRestraintColor(loc_kind, aiColor)
    return akItem == GooBelt_Utils.BondageRestraintInventory(loc_kind, loc_color) || akItem == GooBelt_Utils.BondageRestraintRendered(loc_kind, loc_color)
EndFunction

; The arm restraint color index (GooBelt_Utils.BondageRestraintRendered: 0 black, 1 red, 2 white) of her Color (1 Black, 2 Red, 3 White); the invisible binding has one.
Int Function NicoleRestraintColor(Int aiKind, Int aiColor)
    if aiKind == GooBelt_FormIds.BondageBindingKind() || aiColor < 2
        return 0
    endif
    return aiColor - 1
EndFunction

; True when akItem is the inventory or rendered armor of the color aiColor (1 Black, 2 Red, 3 White) of one suit piece.
Bool Function IsColorPiece(Form akItem, Int aiColor, Armor akBlackInventory, Armor akBlackRendered, Armor akRedInventory, Armor akRedRendered, \
    Armor akWhiteInventory, Armor akWhiteRendered)
    if aiColor == 2
        return akItem == akRedInventory || akItem == akRedRendered
    elseif aiColor == 3
        return akItem == akWhiteInventory || akItem == akWhiteRendered
    endif
    return akItem == akBlackInventory || akItem == akBlackRendered
EndFunction

; True once the "I really love the ring" conversation has unlocked her device controls (and a divorce has not locked them again).
Bool Function AreNicoleControlsUnlocked()
    return NicoleMarriage && NicoleMarriage.AreControlsUnlocked()
EndFunction

; One group of her controls: the stored integer, or the stage-based default while none is stored (before the controls unlock, and after a
; divorce clears them).
Int Function GetNicoleChoice(String asGroup)
    Actor loc_nicole = NicoleRef as Actor
    if !loc_nicole
        return DefaultNicoleChoice(asGroup)
    endif
    String loc_key = GooBelt_Utils.RingCtlKey(asGroup)
    if asGroup == GroupColor && !StorageUtil.HasIntValue(loc_nicole, loc_key) && MigrateNicoleColor(loc_nicole)
        ; A save from before the Color group: the color came from the old per-piece choices.
        return StorageUtil.GetIntValue(loc_nicole, loc_key, 0)
    endif
    if StorageUtil.HasIntValue(loc_nicole, loc_key)
        Int loc_value = StorageUtil.GetIntValue(loc_nicole, loc_key, 0)
        if loc_value > 1 && (asGroup == GroupCatsuit || asGroup == GroupGloves || asGroup == GroupBoots)
            return 1
        endif
        return loc_value
    endif
    return DefaultNicoleChoice(asGroup)
EndFunction

; Builds before the Color group stored the catsuit, gloves and boots as 0 off, 1 Black, 2 Red. While the Color key is unset and any of them is
; stored, Color becomes Red if any was Red, else Black, and the three become plain on/off. True when it migrated.
Bool Function MigrateNicoleColor(Actor akNicole)
    String loc_catsuit = GooBelt_Utils.RingCtlKey(GroupCatsuit)
    String loc_gloves = GooBelt_Utils.RingCtlKey(GroupGloves)
    String loc_boots = GooBelt_Utils.RingCtlKey(GroupBoots)
    Bool loc_hasCatsuit = StorageUtil.HasIntValue(akNicole, loc_catsuit)
    Bool loc_hasGloves = StorageUtil.HasIntValue(akNicole, loc_gloves)
    Bool loc_hasBoots = StorageUtil.HasIntValue(akNicole, loc_boots)
    if !loc_hasCatsuit && !loc_hasGloves && !loc_hasBoots
        return False
    endif
    Int loc_color = 1
    if StorageUtil.GetIntValue(akNicole, loc_catsuit, 0) == 2 || StorageUtil.GetIntValue(akNicole, loc_gloves, 0) == 2 \
        || StorageUtil.GetIntValue(akNicole, loc_boots, 0) == 2
        loc_color = 2
    endif
    StorageUtil.SetIntValue(akNicole, GooBelt_Utils.RingCtlKey(GroupColor), loc_color)
    if loc_hasCatsuit && StorageUtil.GetIntValue(akNicole, loc_catsuit, 0) > 1
        StorageUtil.SetIntValue(akNicole, loc_catsuit, 1)
    endif
    if loc_hasGloves && StorageUtil.GetIntValue(akNicole, loc_gloves, 0) > 1
        StorageUtil.SetIntValue(akNicole, loc_gloves, 1)
    endif
    if loc_hasBoots && StorageUtil.GetIntValue(akNicole, loc_boots, 0) > 1
        StorageUtil.SetIntValue(akNicole, loc_boots, 1)
    endif
    return True
EndFunction

; The divorce: forgets every stored choice (the stage-based set applies again) and turns the wards back on.
Function ClearNicoleChoices()
    Actor loc_nicole = NicoleRef as Actor
    if !loc_nicole
        return
    endif
    StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.RingCtlKey(GroupBelt))
    StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.RingCtlKey(GroupBra))
    StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.RingCtlKey(GroupArmCuffs))
    StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.RingCtlKey(GroupLegCuffs))
    StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.RingCtlKey(GroupCatsuit))
    StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.RingCtlKey(GroupGloves))
    StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.RingCtlKey(GroupBoots))
    StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.RingCtlKey(GroupHood))
    StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.RingCtlKey(GroupColor))
    StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.RingCtlKey(GroupBondage))
    StorageUtil.UnsetIntValue(loc_nicole, NicoleBondageKindKey)
    StorageUtil.UnsetIntValue(loc_nicole, NicoleBondageColorKey)
    StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.NicoleWardsKey())
    StorageUtil.SetIntValue(loc_nicole, GooBelt_Utils.NicoleWardsKey(), 1)
EndFunction

Function SetNicoleChoice(String asGroup, Int aiValue)
    Actor loc_nicole = NicoleRef as Actor
    if loc_nicole
        StorageUtil.SetIntValue(loc_nicole, GooBelt_Utils.RingCtlKey(asGroup), aiValue)
    endif
EndFunction

; Her current stage-based set as a choice: the Warded belt from the Warded stage on and the Goo-Steel belt from Goo Protection stage 70
; before that; the bra likewise, except that the Soul-Goo and Red outfits have none (as she says), the cuffs once her collar is on, the catsuit, gloves and boots on in the Color Red once the Red outfit is due (else Black), "Nicole chooses" for the hood and the wards on.
Int Function DefaultNicoleChoice(String asGroup)
    if asGroup == GroupBelt
        if IsNicoleCollarDue()
            return 1
        elseif GetStage() >= 70
            return 2
        endif
        return 0
    elseif asGroup == GroupBra
        if IsSoulGooOutfitDue() || IsRedOutfitDue()
            return 0
        elseif IsWardedSetDue()
            return 1
        elseif GetStage() >= 70
            return 2
        endif
        return 0
    elseif asGroup == GroupArmCuffs || asGroup == GroupLegCuffs
        if IsNicoleCollarDue()
            return 1
        endif
        return 0
    elseif asGroup == GroupCatsuit || asGroup == GroupGloves || asGroup == GroupBoots
        return 1
    elseif asGroup == GroupColor
        if IsRedOutfitDue()
            return 2
        endif
        return 1
    elseif asGroup == GroupWards
        return 1
    endif
    return 0
EndFunction

; The marriage quest calls this when the controls unlock: writes today's set as the choices.
Function StoreDefaultNicoleChoices()
    ; The Color first: GetNicoleChoice would otherwise derive it from the suit keys.
    SetNicoleChoice(GroupColor, DefaultNicoleChoice(GroupColor))
    SetNicoleChoice(GroupBelt, DefaultNicoleChoice(GroupBelt))
    SetNicoleChoice(GroupBra, DefaultNicoleChoice(GroupBra))
    SetNicoleChoice(GroupArmCuffs, DefaultNicoleChoice(GroupArmCuffs))
    SetNicoleChoice(GroupLegCuffs, DefaultNicoleChoice(GroupLegCuffs))
    SetNicoleChoice(GroupCatsuit, DefaultNicoleChoice(GroupCatsuit))
    SetNicoleChoice(GroupGloves, DefaultNicoleChoice(GroupGloves))
    SetNicoleChoice(GroupBoots, DefaultNicoleChoice(GroupBoots))
    SetNicoleChoice(GroupHood, DefaultNicoleChoice(GroupHood))
    SetNicoleChoice(GroupWards, DefaultNicoleChoice(GroupWards))
EndFunction

; Puts Nicole in whichever set she should wear: from stage 70 the Goo-Steel belt and bra (under her robes, where DD NG's hider
; keeps them from drawing), then the Warded belt, bra, collar and both cuffs once the Goo Evolution quest says so (the Goo-Steel
; belt and bra come off first), then the same without the bra (she leaves it off, as she says) and with the three Soul-Goo pieces
; (the hood only while The Pure Goo Suit has her follow or wait) once The Pure Goo Belt reaches stage 60, then the same with the Light Red armored pieces in place of the Black
; ones once The Pure Goo Suit reaches stage 70. All of them are her own devices. Safe to call repeatedly.
Function EquipNicoleSet()
    Actor loc_nicole = NicoleRef as Actor
    if !loc_nicole || !NicoleGooSteelBeltInventory
        Debug.Trace("GooBelt: cannot equip Nicole's set (Nicole or belt missing)")
        return
    endif

    ; OnLoad, OnItemRemoved, the game-time timer and the load handler can all get here on separate
    ; threads; a second run would race the first over the same equips.
    if _equippingNicoleSet
        Debug.Trace("GooBelt: Nicole's set is already being equipped; it will run again when this run finishes")
        _nicoleEquipPending = True
        return
    endif
    if _settingNicoleHood
        ; Her hood is mid-removal; SetNicoleHood runs the set again when it finishes.
        _nicoleRefreshPending = True
        return
    endif
    _equippingNicoleSet = True

    ; RemoveItem (and the unequip it triggers) fires OnItemRemoved on Nicole's script;
    ; AddItem fires OnItemAdded. This counter stops the recovery handler from re-entering
    ; while the set is restored. A counter, not a flag: overlapping threads each hold one count.
    StorageUtil.AdjustIntValue(loc_nicole, GooBelt_Utils.NicoleBeltRecoveryKey(), 1)

    Bool loc_chosenSet = AreNicoleControlsUnlocked()
    if loc_chosenSet
        EquipNicoleChosenSet(loc_nicole)
    elseif IsSoulGooOutfitDue() || IsRedOutfitDue()
        ; The robes are the NPC's default outfit, which Skyrim re-equips, so an empty outfit replaces it (once).
        if NicoleEmptyOutfit && StorageUtil.GetIntValue(loc_nicole, NicoleSoulGooOutfitKey, 0) == 0
            loc_nicole.SetOutfit(NicoleEmptyOutfit, False)
            StorageUtil.SetIntValue(loc_nicole, NicoleSoulGooOutfitKey, 1)
        endif
        ; The Goo-Steel belt and bra must be gone first: while they are on, their keywords would make the Warded belt and bra
        ; count them as blocked devices and start a lockout on Nicole.
        WearNicolePiece(loc_nicole, NicoleGooSteelBeltInventory, NicoleGooSteelBeltRendered, False)
        WearNicolePiece(loc_nicole, NicoleGooSteelBraInventory, NicoleGooSteelBraRendered, False)
        ; Pieces only the chosen set wears (after a divorce) come off too, the belt before the Warded belt locks.
        RemoveNicoleSoulGooBelts(loc_nicole)
        RemoveNicoleChosenOnlySuit(loc_nicole)
        RemoveNicoleBondage(loc_nicole)
        EquipNicoleWardedSet(loc_nicole, False)
        ; In the Red outfit the Black pieces come off and the Light Red ones go on.
        Bool loc_redDue = IsRedOutfitDue()
        WearNicolePiece(loc_nicole, NicoleBlackCatsuitInventory, NicoleBlackCatsuitRendered, !loc_redDue)
        WearNicolePiece(loc_nicole, NicoleBlackGlovesInventory, NicoleBlackGlovesRendered, !loc_redDue)
        WearNicolePiece(loc_nicole, NicoleBlackBootsInventory, NicoleBlackBootsRendered, !loc_redDue)
        if loc_redDue
            ForceRemoveStuckPiece(loc_nicole, NicoleBlackCatsuitInventory, NicoleBlackCatsuitRendered)
            WearNicolePiece(loc_nicole, NicoleRedCatsuitInventory, NicoleRedCatsuitRendered, True)
            WearNicolePiece(loc_nicole, NicoleRedGlovesInventory, NicoleRedGlovesRendered, True)
            WearNicolePiece(loc_nicole, NicoleRedBootsInventory, NicoleRedBootsRendered, True)
        endif
        if loc_redDue
            WearNicolePiece(loc_nicole, NicoleBlackHoodInventory, NicoleBlackHoodRendered, False)
            WearNicolePiece(loc_nicole, NicoleLightRedHoodInventory, NicoleLightRedHoodRendered, IsHoodDue())
        else
            WearNicolePiece(loc_nicole, NicoleBlackHoodInventory, NicoleBlackHoodRendered, IsHoodDue())
        endif
    elseif IsWardedSetDue()
        ; In her robes she wears the Warded belt, bra, collar and cuffs; the Goo-Steel belt and bra come off first (see above).
        WearNicolePiece(loc_nicole, NicoleGooSteelBeltInventory, NicoleGooSteelBeltRendered, False)
        WearNicolePiece(loc_nicole, NicoleGooSteelBraInventory, NicoleGooSteelBraRendered, False)
        RemoveNicoleSoulGooBelts(loc_nicole)
        RemoveNicoleChosenOnlySuit(loc_nicole)
        RemoveNicoleBondage(loc_nicole)
        EquipNicoleWardedSet(loc_nicole, True)
    elseif GetStage() >= 70
        ; Before the Warded set she wears the Goo-Steel belt and bra under her robes. Other belts and bras (a Warded or Soul-Goo
        ; one from a divorce) come off before they lock.
        RemoveNicoleSoulGooBelts(loc_nicole)
        WearNicolePiece(loc_nicole, NicoleWardedBeltInventory, NicoleWardedBeltRendered, False)
        WearNicolePiece(loc_nicole, NicoleWardedBraInventory, NicoleWardedBraRendered, False)
        RemoveNicoleChosenOnlySuit(loc_nicole)
        RemoveNicoleBondage(loc_nicole)
        WearNicolePiece(loc_nicole, NicoleGooSteelBeltInventory, NicoleGooSteelBeltRendered, True)
        WearNicolePiece(loc_nicole, NicoleGooSteelBraInventory, NicoleGooSteelBraRendered, True)
    endif

    StorageUtil.AdjustIntValue(loc_nicole, GooBelt_Utils.NicoleBeltRecoveryKey(), -1)
    ; The chosen set already applied the hood and bondage from the current state, so it only needs them again when a SetNicoleHood
    ; call arrived mid-run (and returned early). The stage-based sets always run it, as before.
    Bool loc_hoodAgain = !loc_chosenSet || _nicoleHoodPending
    _nicoleHoodPending = False
    _equippingNicoleSet = False

    ; SetNicoleHood calls that arrived during the run returned early, so the hood is applied again from fresh state now.
    if loc_hoodAgain
        SetNicoleHood()
    endif

    ; A call that arrived mid-run was dropped by the guard above; run once more from fresh state.
    if _nicoleEquipPending
        _nicoleEquipPending = False
        EquipNicoleSet()
    endif
EndFunction

; Wears exactly the stored choices of her device controls, and always the Warded collar. Each group takes its other pieces off first
; (they share slots: belt 49, bra 56, catsuit 32/34/38, gloves 33, boots 37), and a removed piece is destroyed by WearNicolePiece. A catsuit
; set to off leaves her outfit empty, so the engine and NFF dress her in her best armor. Called by EquipNicoleSet, which holds the guards.
Function EquipNicoleChosenSet(Actor akNicole)
    if (IsSoulGooOutfitDue() || IsRedOutfitDue()) && NicoleEmptyOutfit && StorageUtil.GetIntValue(akNicole, NicoleSoulGooOutfitKey, 0) == 0
        akNicole.SetOutfit(NicoleEmptyOutfit, False)
        StorageUtil.SetIntValue(akNicole, NicoleSoulGooOutfitKey, 1)
    endif
    ; The belt group goes first: a Goo-Steel piece left on while the Warded one locks would count as a blocked device.
    ; Choice 3 is "a Soul-Goo belt", worn in her Color (Black, Red or White). Every other belt comes off before the chosen one goes on, so two belts
    ; never share the slot: the Soul-Goo belts first unless one is chosen, then the Warded and Goo-Steel pair, then the chosen Soul-Goo belt.
    Int loc_belt = GetNicoleChoice(GroupBelt)
    if loc_belt != 3
        RemoveNicoleSoulGooBelts(akNicole)
    endif
    WearNicoleChoice(akNicole, loc_belt, NicoleWardedBeltInventory, NicoleWardedBeltRendered, \
        NicoleGooSteelBeltInventory, NicoleGooSteelBeltRendered, None, None)
    if loc_belt == 3
        WearNicoleChoice(akNicole, GetNicoleChoice(GroupColor), NicoleSoulGooBeltInventory, NicoleSoulGooBeltRendered, \
            NicoleSoulGooBeltRedInventory, NicoleSoulGooBeltRedRendered, NicoleSoulGooBeltWhiteInventory, NicoleSoulGooBeltWhiteRendered)
    endif
    WearNicoleChoice(akNicole, GetNicoleChoice(GroupBra), NicoleWardedBraInventory, NicoleWardedBraRendered, \
        NicoleGooSteelBraInventory, NicoleGooSteelBraRendered, None, None)
    WearNicolePiece(akNicole, NicoleWardedCollarInventory, NicoleWardedCollarRendered, True)
    WearNicolePiece(akNicole, NicoleWardedArmCuffsInventory, NicoleWardedArmCuffsRendered, GetNicoleChoice(GroupArmCuffs) == 1)
    WearNicolePiece(akNicole, NicoleWardedLegCuffsInventory, NicoleWardedLegCuffsRendered, GetNicoleChoice(GroupLegCuffs) == 1)
    ; The suit is the Light armored pieces of the chosen Color; the old unarmored Black ones come off first, then the other colors' (WearNicoleChoice).
    Int loc_color = GetNicoleChoice(GroupColor)
    WearNicolePiece(akNicole, NicoleBlackCatsuitInventory, NicoleBlackCatsuitRendered, False)
    ForceRemoveStuckPiece(akNicole, NicoleBlackCatsuitInventory, NicoleBlackCatsuitRendered)
    WearNicoleChoice(akNicole, ColorIfOn(GroupCatsuit, loc_color), NicoleLightBlackCatsuitInventory, NicoleLightBlackCatsuitRendered, \
        NicoleRedCatsuitInventory, NicoleRedCatsuitRendered, NicoleLightWhiteCatsuitInventory, NicoleLightWhiteCatsuitRendered)
    WearNicolePiece(akNicole, NicoleBlackGlovesInventory, NicoleBlackGlovesRendered, False)
    WearNicoleChoice(akNicole, ColorIfOn(GroupGloves, loc_color), NicoleLightBlackGlovesInventory, NicoleLightBlackGlovesRendered, \
        NicoleRedGlovesInventory, NicoleRedGlovesRendered, NicoleLightWhiteGlovesInventory, NicoleLightWhiteGlovesRendered)
    WearNicolePiece(akNicole, NicoleBlackBootsInventory, NicoleBlackBootsRendered, False)
    WearNicoleChoice(akNicole, ColorIfOn(GroupBoots, loc_color), NicoleLightBlackBootsInventory, NicoleLightBlackBootsRendered, \
        NicoleRedBootsInventory, NicoleRedBootsRendered, NicoleLightWhiteBootsInventory, NicoleLightWhiteBootsRendered)
    ApplyNicoleHood(akNicole)
    ApplyNicoleBondage(akNicole)
EndFunction

; The color (1 to 3) when the piece group is on, else 0 (none): the choice WearNicoleChoice takes for a suit piece.
Int Function ColorIfOn(String asGroup, Int aiColor)
    if GetNicoleChoice(asGroup) == 1
        return aiColor
    endif
    return 0
EndFunction

; Her hood. Before the controls unlock it is the old unarmored Black hood while IsHoodDue says so. Once they unlock it is the chosen Color's
; Light armored hood while IsHoodDue says so, with the old Black hood and the other colors' hoods taken off first.
Function ApplyNicoleHood(Actor akNicole)
    if !AreNicoleControlsUnlocked()
        ; The Red outfit wears the Light Red hood; the Black hood belongs to the Black Soul-Goo outfit only.
        if IsRedOutfitDue()
            WearNicolePiece(akNicole, NicoleBlackHoodInventory, NicoleBlackHoodRendered, False)
            WearNicolePiece(akNicole, NicoleLightRedHoodInventory, NicoleLightRedHoodRendered, IsHoodDue())
        else
            WearNicolePiece(akNicole, NicoleLightRedHoodInventory, NicoleLightRedHoodRendered, False)
            WearNicolePiece(akNicole, NicoleBlackHoodInventory, NicoleBlackHoodRendered, IsHoodDue())
        endif
        return
    endif
    WearNicolePiece(akNicole, NicoleBlackHoodInventory, NicoleBlackHoodRendered, False)
    Int loc_color = 0
    if IsHoodDue()
        loc_color = GetNicoleChoice(GroupColor)
    endif
    WearNicoleChoice(akNicole, loc_color, NicoleLightBlackHoodInventory, NicoleLightBlackHoodRendered, \
        NicoleLightRedHoodInventory, NicoleLightRedHoodRendered, NicoleLightWhiteHoodInventory, NicoleLightWhiteHoodRendered)
EndFunction

; Takes off her Soul-Goo belt in every color.
Function RemoveNicoleSoulGooBelts(Actor akNicole)
    WearNicolePiece(akNicole, NicoleSoulGooBeltInventory, NicoleSoulGooBeltRendered, False)
    WearNicolePiece(akNicole, NicoleSoulGooBeltRedInventory, NicoleSoulGooBeltRedRendered, False)
    WearNicolePiece(akNicole, NicoleSoulGooBeltWhiteInventory, NicoleSoulGooBeltWhiteRendered, False)
EndFunction

; Takes off every suit piece only the chosen set or the Red outfit wears (the Light Black and White pieces, the Light Red hood), so a divorce hands her back to
; the stage-based set. The Red branch re-wears its own Light Red hood afterwards; the Light Red catsuit, gloves and boots are the stage-based Red
; outfit's own pieces and stay in its branch.
Function RemoveNicoleChosenOnlySuit(Actor akNicole)
    WearNicolePiece(akNicole, NicoleLightBlackCatsuitInventory, NicoleLightBlackCatsuitRendered, False)
    WearNicolePiece(akNicole, NicoleLightBlackGlovesInventory, NicoleLightBlackGlovesRendered, False)
    WearNicolePiece(akNicole, NicoleLightBlackBootsInventory, NicoleLightBlackBootsRendered, False)
    WearNicolePiece(akNicole, NicoleLightBlackHoodInventory, NicoleLightBlackHoodRendered, False)
    WearNicolePiece(akNicole, NicoleLightWhiteCatsuitInventory, NicoleLightWhiteCatsuitRendered, False)
    WearNicolePiece(akNicole, NicoleLightWhiteGlovesInventory, NicoleLightWhiteGlovesRendered, False)
    WearNicolePiece(akNicole, NicoleLightWhiteBootsInventory, NicoleLightWhiteBootsRendered, False)
    WearNicolePiece(akNicole, NicoleLightWhiteHoodInventory, NicoleLightWhiteHoodRendered, False)
    WearNicolePiece(akNicole, NicoleLightRedHoodInventory, NicoleLightRedHoodRendered, False)
EndFunction

; Bondage mode (spec "Bondage"). Off, her gags and arm restraints come off and the remembered kind is forgotten, so turning it on again picks anew. On, she
; wears the large ball gag in her Color (the other colors' come off first) and, unless her gag and arms are free for combat, an arm restraint in it: the invisible
; binding while her Warded arm cuffs are on, else a random one of the three. The kind is picked once and remembered, and picked again only when
; the cuffs choice or the Color changes. Called from the chosen set and from SetNicoleHood, which hold the guards and the recovery counter.
Function ApplyNicoleBondage(Actor akNicole)
    if !IsNicoleBondageOn()
        RemoveNicoleBondage(akNicole)
        StorageUtil.UnsetIntValue(akNicole, NicoleBondageKindKey)
        StorageUtil.UnsetIntValue(akNicole, NicoleBondageColorKey)
        return
    endif
    WaitForNicoleUdIdle(akNicole)
    Int loc_color = GetNicoleChoice(GroupColor)
    if loc_color < 1 || loc_color > 3
        loc_color = 1
    endif
    if _nicoleCombatArms
        ; Her hands and mouth are free for the fight; the gag and arms are put back once the linger after combat ends.
        RemoveNicoleRestraints(akNicole, -1, -1)
        RemoveNicoleGags(akNicole)
        return
    endif
    if StorageUtil.GetIntValue(akNicole, NicoleGagRefitKey, 0) == 0
        ; A gag from before the gags were shared with the player still carries the Nicole-only script: it comes off once, so a fresh copy
        ; is locked in its place.
        RemoveNicoleGags(akNicole)
        StorageUtil.SetIntValue(akNicole, NicoleGagRefitKey, 1)
    endif
    ; The gag before the arms; authorized around the lock like the restraints (GooBelt_EquipScript refuses the bondage items otherwise).
    WearNicoleChoice(akNicole, loc_color, NicoleBlackGagInventory, NicoleBlackGagRendered, NicoleRedGagInventory, NicoleRedGagRendered, \
        NicoleWhiteGagInventory, NicoleWhiteGagRendered, GooBelt_Utils.BondageEquipAuthorizedKey())
    if _nicoleCombatArms
        ; Combat started during the slow lock above; the refresh that follows leaves her mouth and arms free.
        return
    endif
    Int loc_kind = PickNicoleRestraintKind(akNicole, loc_color)
    Int loc_restraintColor = NicoleRestraintColor(loc_kind, loc_color)
    RemoveNicoleRestraints(akNicole, loc_kind, loc_restraintColor)
    if _nicoleCombatArms
        ; Combat started during the slow removals above; the refresh that follows leaves her arms free.
        return
    endif
    ; Authorized around the lock like the player's bondage mode: GooBelt_EquipScript refuses the restraints otherwise.
    WearNicolePiece(akNicole, GooBelt_Utils.BondageRestraintInventory(loc_kind, loc_restraintColor), \
        GooBelt_Utils.BondageRestraintRendered(loc_kind, loc_restraintColor), True, GooBelt_Utils.BondageEquipAuthorizedKey())
EndFunction

; Her arm restraint kind: the remembered one while it still fits (the binding exactly while her arm cuffs are on, and the same Color), else a new pick, which is remembered.
Int Function PickNicoleRestraintKind(Actor akNicole, Int aiColor)
    Int loc_bindingKind = GooBelt_FormIds.BondageBindingKind()
    Bool loc_cuffs = GetNicoleChoice(GroupArmCuffs) == 1
    Int loc_kind = StorageUtil.GetIntValue(akNicole, NicoleBondageKindKey, -1)
    if loc_kind < 0 || (loc_kind == loc_bindingKind) != loc_cuffs || StorageUtil.GetIntValue(akNicole, NicoleBondageColorKey, 0) != aiColor
        if loc_cuffs
            loc_kind = loc_bindingKind
        else
            loc_kind = Utility.RandomInt(0, loc_bindingKind - 1)
        endif
        StorageUtil.SetIntValue(akNicole, NicoleBondageKindKey, loc_kind)
        StorageUtil.SetIntValue(akNicole, NicoleBondageColorKey, aiColor)
    endif
    return loc_kind
EndFunction

; Takes every arm restraint off her except the kind and color index given (-1 for none). UD removals are slow, so callers hold the guards.
Function RemoveNicoleRestraints(Actor akNicole, Int aiKeepKind, Int aiKeepColor)
    Int loc_kind = 0
    while loc_kind < GooBelt_FormIds.BondageRestraintCount()
        Int loc_color = 0
        while loc_color < GooBelt_FormIds.BondageColourCount()
            if loc_kind != aiKeepKind || loc_color != aiKeepColor
                WearNicolePiece(akNicole, GooBelt_Utils.BondageRestraintInventory(loc_kind, loc_color), \
                    GooBelt_Utils.BondageRestraintRendered(loc_kind, loc_color), False)
            endif
            loc_color = GooBelt_Utils.NextRestraintColor(loc_kind, loc_color)
        endwhile
        loc_kind += 1
    endwhile
EndFunction

; Takes off her large ball gags and every arm restraint, so a divorce hands her back to the stage-based set.
Function RemoveNicoleBondage(Actor akNicole)
    RemoveNicoleRestraints(akNicole, -1, -1)
    RemoveNicoleGags(akNicole)
EndFunction

; Takes her large ball gag off in every color (the removal of a piece she does not wear is a no-op).
Function RemoveNicoleGags(Actor akNicole)
    WearNicolePiece(akNicole, NicoleBlackGagInventory, NicoleBlackGagRendered, False)
    WearNicolePiece(akNicole, NicoleRedGagInventory, NicoleRedGagRendered, False)
    WearNicolePiece(akNicole, NicoleWhiteGagInventory, NicoleWhiteGagRendered, False)
EndFunction

; Waits (up to the device timeout) until UD is no longer locking or unlocking her devices, before the arms are touched.
Function WaitForNicoleUdIdle(Actor akNicole)
    GooBelt_NicoleScript loc_script = akNicole as GooBelt_NicoleScript
    Float loc_waited = 0.0
    while loc_script && loc_script.IsUdBusy(None, None) && loc_waited < GooBelt_Utils.DeviceTimeoutSeconds()
        Utility.Wait(GooBelt_Utils.DevicePollSeconds())
        loc_waited += GooBelt_Utils.DevicePollSeconds()
    endwhile
EndFunction

; One group of up to three alternatives that share a slot: the choice (1 to 3, 0 for none) is the one worn; the others come off first. A
; non-empty asEquipFlagKey is passed to the lock (see WearNicolePiece).
Function WearNicoleChoice(Actor akNicole, Int aiChoice, Armor akInventory1, Armor akRendered1, Armor akInventory2, Armor akRendered2, \
    Armor akInventory3, Armor akRendered3, String asEquipFlagKey = "")
    if aiChoice != 1
        WearNicolePiece(akNicole, akInventory1, akRendered1, False)
    endif
    if aiChoice != 2
        WearNicolePiece(akNicole, akInventory2, akRendered2, False)
    endif
    if aiChoice != 3
        WearNicolePiece(akNicole, akInventory3, akRendered3, False)
    endif
    if aiChoice == 1
        WearNicolePiece(akNicole, akInventory1, akRendered1, True, asEquipFlagKey)
    elseif aiChoice == 2
        WearNicolePiece(akNicole, akInventory2, akRendered2, True, asEquipFlagKey)
    elseif aiChoice == 3
        WearNicolePiece(akNicole, akInventory3, akRendered3, True, asEquipFlagKey)
    endif
EndFunction

; The Pure Goo Suit calls this whenever Nicole's companion state changes: the hood goes on for the adventure and off again when
; she goes home. It re-reads IsHoodDue, so it needs no argument. The combat handler uses it too, which also frees her arms and mouth for a fight
; and puts the gag and arms back afterward (ApplyNicoleBondage). While EquipNicoleSet runs it returns at once: that run
; applies the hood itself and re-applies it when it ends. The recovery counter keeps the recovery handler out of the equips.
Function SetNicoleHood()
    Actor loc_nicole = NicoleRef as Actor
    if !loc_nicole || !NicoleBlackHoodInventory
        return
    endif
    if _equippingNicoleSet
        _nicoleHoodPending = True
        return
    endif
    if _settingNicoleHood
        ; Another call arrived during the (slow) removal: run again from fresh state when it ends.
        _nicoleRefreshPending = True
        return
    endif
    _settingNicoleHood = True

    StorageUtil.AdjustIntValue(loc_nicole, GooBelt_Utils.NicoleBeltRecoveryKey(), 1)
    ; The arms and gag first: a fight needs her hands, and the hood can wait.
    if IsNicoleBondageOn()
        ApplyNicoleBondage(loc_nicole)
    endif
    ApplyNicoleHood(loc_nicole)
    StorageUtil.AdjustIntValue(loc_nicole, GooBelt_Utils.NicoleBeltRecoveryKey(), -1)

    _settingNicoleHood = False
    if _nicoleRefreshPending
        _nicoleRefreshPending = False
        ; EquipNicoleSet applies the hood itself at its end.
        EquipNicoleSet()
    endif
EndFunction

; Wears the Warded belt, collar and both cuffs, and the bra when abWithBra (the Warded stage; the Soul-Goo and Red outfits leave it
; off, so it comes off if she has it).
Function EquipNicoleWardedSet(Actor akNicole, Bool abWithBra)
    WearNicolePiece(akNicole, NicoleWardedBeltInventory, NicoleWardedBeltRendered, True)
    WearNicolePiece(akNicole, NicoleWardedBraInventory, NicoleWardedBraRendered, abWithBra)
    WearNicolePiece(akNicole, NicoleWardedCollarInventory, NicoleWardedCollarRendered, True)
    WearNicolePiece(akNicole, NicoleWardedArmCuffsInventory, NicoleWardedArmCuffsRendered, True)
    WearNicolePiece(akNicole, NicoleWardedLegCuffsInventory, NicoleWardedLegCuffsRendered, True)
EndFunction

; UD sends this once it has set a device up. Mod event registrations are not saved, so WearNicolePiece registers before
; every lock; only Nicole's devices are kept.
Event OnNicoleDeviceLocked(String asSource, Form akWearer, Form akInventory, Form akRendered)
    GooBelt_Utils.TrackLockedDevice(self, LockedDevicesKey, akWearer, akRendered, MaxTrackedDevices, NicoleRef)
EndEvent

; Edge-case fallback: the Black Soul-Goo catsuit normally comes off through UD, but if UD leaves it worn (seen 2026-12-29:
; the unlock never reached UD's unlockDevice and the Red catsuit lock then failed on the old rendered record), remove the
; leftover copies and UD entry directly before the replacement catsuit is fitted.
Function ForceRemoveStuckPiece(Actor akNicole, Armor akInventory, Armor akRendered)
    if !akNicole || !akInventory || !akRendered
        return
    endif
    Int loc_inventory = akNicole.GetItemCount(akInventory)
    Int loc_rendered = akNicole.GetItemCount(akRendered)
    if loc_inventory == 0 && loc_rendered == 0
        return
    endif
    Debug.Trace("GooBelt: force-removing stuck " + akInventory + " from Nicole")
    GooBelt_Utils.SetIgnoreUnequip(akNicole, akInventory)
    UD_CustomDevice_RenderScript loc_device = GooBelt_Utils.FindUdDevice(akNicole, UDCDmain, akInventory, akRendered)
    if loc_device
        loc_device.removeDevice(akNicole)
        if UDCDmain.isRegistered(akNicole)
            UDCDmain.getNPCSlot(akNicole).unregisterDevice(loc_device)
        endif
    endif
    if loc_rendered > 0
        akNicole.UnequipItem(akRendered, False, True)
        akNicole.RemoveItem(akRendered, loc_rendered, True)
    endif
    if loc_inventory > 0
        akNicole.RemoveItem(akInventory, loc_inventory, True)
    endif
    GooBelt_Utils.ClearIgnoreUnequip(akNicole, akInventory)
EndFunction

; Locks the inventory item and its rendered device on her through DD's lock flow (so UD registers the device and the authorized
; removal finds it), or (abWear False) takes both away through UD's authorized unlock with our removal token, like the player's
; spare suit; DD refuses a plain RemoveItem of a quest item. Wearing skips a piece whose DD slot a foreign device holds (traced once);
; the removal only ever names pieces of ours, so nothing here takes another mod's device off her. Both wait for UD, so callers hold _equippingNicoleSet or
; _settingNicoleHood and the recovery counter across it: OnItemRemoved theft recovery and a second EquipNicoleSet stay out
; while UD moves her devices. A non-empty asEquipFlagKey names the integer on her that is set across the lock (the arm restraints'
; bondage authorization, GooBelt_Utils.BondageEquipAuthorizedKey, for the gags and the arm restraints).
Function WearNicolePiece(Actor akNicole, Armor akInventory, Armor akRendered, Bool abWear, String asEquipFlagKey = "")
    if !akInventory
        return
    endif

    if !abWear
        if !GooBelt_Utils.RemoveDeviceWithRetries(akNicole, UDCDmain, akInventory, akRendered, None, True, True, \
            GooBelt_Utils.MaxRemoveAttempts(), GooBelt_Utils.DeviceTimeoutSeconds(), GooBelt_Utils.DevicePollSeconds(), \
            GooBelt_Utils.RemoveSettleSeconds(), "Nicole's set", True)
            Debug.Trace("GooBelt: Nicole's set could not remove " + akInventory + " through UD; she keeps it")
        endif
        return
    endif

    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !akRendered || !loc_libs
        Debug.Trace("GooBelt: cannot lock " + akInventory + " on Nicole (rendered device or zadLibs missing)")
        return
    endif

    if akNicole.GetItemCount(akRendered) > 0
        if UDCDmain && !GooBelt_Utils.FindUdDevice(akNicole, UDCDmain, akInventory, akRendered)
            ; UD has no device script for it (e.g. it was worn without DD's lock flow), so UD cannot unlock it later.
            Debug.Trace("GooBelt: Nicole wears " + akRendered + " but UD has no device script for it; not re-locked")
        else
            if !akNicole.IsEquipped(akRendered)
                akNicole.EquipItem(akRendered, True, True)
            endif
            ; The rendered copy can stay worn while only the inventory item was taken; the theft recovery pulls the
            ; inventory item back and DD/UD keep both equipped, as UD's own trade handler does
            ; (UD_CustomDevice_EquipScript.psc:127-134).
            if UDCDmain && akNicole.GetItemCount(akInventory) > 0 && !akNicole.IsEquipped(akInventory)
                ; The rendered copy is already worn, so UD's LockDevice sees it in the inventory and aborts with an
                ; "already in inventory" warning (UD_CustomDevice_EquipScript.psc:670-674). UD's trade handler suppresses
                ; that OnEquipped with UD_ignoreEvent 0x111 (:132-137); do the same and keep any existing bits.
                String loc_ignoreKey = "UD_ignoreEvent" + akInventory
                Int loc_ignore = StorageUtil.GetIntValue(akNicole, loc_ignoreKey, 0)
                StorageUtil.SetIntValue(akNicole, loc_ignoreKey, Math.LogicalOr(loc_ignore, 0x111))
                akNicole.EquipItem(akInventory, False, True)
                if loc_ignore == 0
                    StorageUtil.UnsetIntValue(akNicole, loc_ignoreKey)
                else
                    StorageUtil.SetIntValue(akNicole, loc_ignoreKey, loc_ignore)
                endif
            endif
        endif
        return
    endif

    ; A device the player (or another mod) put on her holds this piece's DD slot: it stays, the piece is skipped and no lock is
    ; tried (a lock DD refuses would only time out). The skip is traced once per piece and the stamp cleared when the slot is
    ; free again, so every later refresh (load, combat end, her ring) fits the piece into the gap as soon as the foreign device
    ; is gone. Only the slot's DD keyword is compared; a foreign device on another keyword (a blindfold under her hood, say) is
    ; no conflict for DD and the lock goes ahead.
    Keyword loc_slot = loc_libs.GetDeviceKeyword(akInventory)
    Armor loc_holder = None
    if loc_slot
        loc_holder = zadNativeFunctions.GetWornDevice(akNicole, loc_slot)
    endif
    String loc_skipKey = NicoleSlotSkippedKey + akInventory
    if loc_holder && loc_holder != akInventory && !loc_holder.HasKeyword(GooBelt_Utils.DeviceKeyword())
        if StorageUtil.GetIntValue(akNicole, loc_skipKey, 0) == 0
            StorageUtil.SetIntValue(akNicole, loc_skipKey, 1)
            Debug.Trace("GooBelt: Nicole's set skips " + akInventory + "; " + loc_holder + " holds its slot (keyword " + loc_slot + ") and stays")
        endif
        return
    endif
    StorageUtil.UnsetIntValue(akNicole, loc_skipKey)

    RegisterForModEvent(LockedEventName, "OnNicoleDeviceLocked")
    Int loc_attempt = 0
    while loc_attempt < GooBelt_Utils.MaxRemoveAttempts()
        loc_attempt += 1
        if GooBelt_Utils.FitDeviceAndWait(self, LockedDevicesKey, akNicole, loc_libs, akInventory, akRendered, None, \
            asEquipFlagKey, GooBelt_Utils.DeviceTimeoutSeconds(), GooBelt_Utils.DevicePollSeconds(), "Nicole's set")
            return
        endif
        Debug.Trace("GooBelt: Nicole's set lock attempt " + loc_attempt + "/" + GooBelt_Utils.MaxRemoveAttempts() \
            + " failed for " + akInventory)
    endwhile
EndFunction

Function TryBuySoulKey(Actor akSpeaker)
    if GetStage() < 70
        return
    endif

    Actor loc_player = Game.GetPlayer()
    if !loc_player || !SoulKey || !BlackSoulGem || !Gold
        Debug.Trace("GooBelt: Soul Key sale properties missing")
        return
    endif

    if !NicoleRef || akSpeaker != NicoleRef
        return
    endif

    if loc_player.GetItemCount(BlackSoulGem) < 1 || loc_player.GetItemCount(Gold) < KeyPrice
        QueueNotice("Nicole needs one filled Black Soul Gem and " + KeyPrice + " septims.")
        return
    endif

    loc_player.RemoveItem(BlackSoulGem, 1)
    loc_player.RemoveItem(Gold, KeyPrice)
    loc_player.AddItem(SoulKey, 1)
    Debug.Trace("GooBelt: sold Soul Key for one filled Black Soul Gem and " + KeyPrice + " septims")
    QueueNotice("Nicole hands you a Soul Key.")

    if GetStage() == 70
        SetStage(100)
        SetObjectiveCompleted(70, True)
    endif
EndFunction
