Scriptname GooBelt_AbadonMasterScript extends Quest
{The player-only Abadon Master contract (docs/spec/devices/abadon-master.md). State lives in StorageUtil on the player;
 there are no script-level arrays. The implant's one-second ticker calls Tick().}

Armor Property ImplantRendered Auto
; Read by the implant Special menu's Set strength condition; the Master owns the strength during a contract.
Bool Property ActiveState Auto Conditional
Armor Property BeltInventory Auto
Armor Property BeltRendered Auto
Armor Property PetSuitInventory Auto
Armor Property PetSuitRendered Auto
Activator Property PetMarkBase Auto
Message Property TermsMsg Auto
Message Property StrictnessMsg Auto
Message Property ConfinementMsg Auto
Message Property BeltChoiceMsg Auto
Message Property ConfirmMsg Auto
Message Property StatusMsg Auto

Int Property StrictnessLenient = 0 AutoReadOnly
Int Property StrictnessStandard = 1 AutoReadOnly
Int Property StrictnessStrict = 2 AutoReadOnly
Int Property StrictnessMerciless = 3 AutoReadOnly

Int Property ConfinementNone = 0 AutoReadOnly
Int Property ConfinementFence = 1 AutoReadOnly
Int Property ConfinementHold = 2 AutoReadOnly
Int Property ConfinementCell = 3 AutoReadOnly

Int Property DirectiveNone = 0 AutoReadOnly
Int Property DirectiveStillness = 1 AutoReadOnly
Int Property DirectiveKneel = 2 AutoReadOnly
Int Property DirectiveComposure = 3 AutoReadOnly
Int Property DirectiveConfine = 4 AutoReadOnly
Int Property DirectiveAttention = 5 AutoReadOnly
Int Property DirectivePet = 6 AutoReadOnly

Float Property MaxSentenceDays = 30.0 AutoReadOnly
Float Property FavorPerDay = 50.0 AutoReadOnly
Float Property FenceRadius = 3000.0 AutoReadOnly
Float Property PetDistanceMin = 800.0 AutoReadOnly
Float Property PetDistanceMax = 1500.0 AutoReadOnly
Float Property PetSuccessRadius = 150.0 AutoReadOnly
Float Property PetTimeoutSeconds = 180.0 AutoReadOnly
Int Property PetPlacementAttempts = 8 AutoReadOnly

String Function K(String asName) Global
    return GooBelt_Utils.AbadonKey(asName)
EndFunction

Keyword Function LocKeyword(Int aiId) Global
    return Game.GetFormFromFile(aiId, GooBelt_FormIds.SkyrimPlugin()) as Keyword
EndFunction

Bool Function IsActive()
    return StorageUtil.GetIntValue(Game.GetPlayer(), K("Active"), 0) == 1
EndFunction

Event OnInit()
    ActiveState = IsActive()
EndEvent

Bool Function IsCompleted()
    return StorageUtil.GetIntValue(Game.GetPlayer(), K("Completed"), 0) == 1
EndFunction

Bool Function CanShowEarlyReleaseEntry()
    return IsActive() && StorageUtil.GetIntValue(Game.GetPlayer(), K("EarlyRelease"), 0) == 1
EndFunction

Bool Function IsBeltWorn(Actor akActor)
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    return akActor && loc_libs && akActor.WornHasKeyword(loc_libs.zad_DeviousBelt)
EndFunction

Bool Function ImplantWorn()
    Actor loc_player = Game.GetPlayer()
    return loc_player && ImplantRendered && loc_player.GetItemCount(ImplantRendered) > 0
EndFunction

GooBelt_ImplantRenderScript Function WornImplant()
    UDCustomDeviceMain loc_ud = GooBelt_Utils.UdMain()
    Actor loc_player = Game.GetPlayer()
    if !loc_ud || !loc_player || !ImplantRendered
        return None
    endif
    return loc_ud.getDeviceScriptByRender(loc_player, ImplantRendered) as GooBelt_ImplantRenderScript
EndFunction

GooBelt_AbadonBeltRenderScript Function WornBelt()
    UDCustomDeviceMain loc_ud = GooBelt_Utils.UdMain()
    Actor loc_player = Game.GetPlayer()
    if !loc_ud || !loc_player || !BeltRendered
        return None
    endif
    ; A belt left over from a completed contract must not drive a new No-belt contract.
    if !IsActive() || StorageUtil.GetIntValue(loc_player, K("BeltOption"), 0) != 1
        return None
    endif
    return loc_ud.getDeviceScriptByRender(loc_player, BeltRendered) as GooBelt_AbadonBeltRenderScript
EndFunction

Bool Function HoldsWardedPiece(Form akInventory)
    if !IsActive() || !akInventory
        return False
    endif
    Int loc_piece = 0
    while loc_piece < 5
        if akInventory == GooBelt_Utils.WardedInventory(loc_piece)
            return True
        endif
        loc_piece += 1
    endwhile
    return False
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Entry and options
; ---------------------------------------------------------------------------------------------------------------------

Function BeginContractFlow()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !ImplantWorn()
        Debug.Notification("The implant must be worn to contract with the Abadon Master.")
        return
    endif
    if IsActive()
        OpenStatus()
        return
    endif
    if BeltRendered && loc_player.GetItemCount(BeltRendered) > 0
        Debug.Notification("Remove the Master's old belt before starting a new contract.")
        return
    endif
    if StorageUtil.GetIntValue(loc_player, K("Starting"), 0) == 1
        CleanStarting()
    endif
    StorageUtil.SetIntValue(loc_player, K("Starting"), 1)

    Int loc_early = -1
    Int loc_strict = -1
    Int loc_confine = -1
    Int loc_belt = -1
    Int loc_step = 0
    Bool loc_cancel = False
    Bool loc_sealed = False
    while loc_step >= 0 && !loc_cancel && !loc_sealed
        if loc_step == 0
            Int loc_pick = TermsMsg.Show()
            if loc_pick == 0
                loc_early = 1
                loc_step = 1
            elseif loc_pick == 1
                loc_early = 0
                loc_step = 1
            else
                loc_cancel = True
            endif
        elseif loc_step == 1
            Int loc_pick = StrictnessMsg.Show()
            if loc_pick >= 0 && loc_pick <= 3
                loc_strict = loc_pick
                loc_step = 2
            else
                loc_step = 0
            endif
        elseif loc_step == 2
            Int loc_pick = ConfinementMsg.Show()
            if loc_pick == 0
                loc_confine = ConfinementNone
                loc_step = 3
            elseif loc_pick == 1
                loc_confine = ConfinementFence
                loc_step = 3
            elseif loc_pick == 2
                if loc_player.GetCurrentLocation()
                    loc_confine = ConfinementHold
                    loc_step = 3
                else
                    Debug.Notification("The Master needs a named hold for that confinement.")
                endif
            elseif loc_pick == 3
                Cell loc_cell = loc_player.GetParentCell()
                if loc_cell && loc_cell.IsInterior()
                    loc_confine = ConfinementCell
                    loc_step = 3
                else
                    Debug.Notification("Cell confinement needs an interior cell.")
                endif
            else
                loc_step = 1
            endif
        elseif loc_step == 3
            Int loc_pick = BeltChoiceMsg.Show()
            if loc_pick == 0
                if CanFitBelt(loc_player)
                    loc_belt = 1
                    loc_step = 4
                else
                    Debug.Notification("The Master's belt cannot be fitted while another belt, plug, piercing or combat holds you.")
                endif
            elseif loc_pick == 1
                loc_belt = 0
                loc_step = 4
            else
                loc_step = 2
            endif
        elseif loc_step == 4
            Debug.MessageBox(SummaryText(loc_early, loc_strict, loc_confine, loc_belt))
            Int loc_pick = ConfirmMsg.Show()
            if loc_pick == 0
                loc_sealed = StartContract(loc_early, loc_strict, loc_confine, loc_belt)
                if !loc_sealed
                    loc_step = 3
                endif
            elseif loc_pick == 1
                loc_step = 3
            else
                loc_cancel = True
            endif
        else
            loc_cancel = True
        endif
    endwhile

    if !loc_sealed
        CleanStarting()
        if !loc_cancel
            Debug.Notification("The contract was not sealed.")
        endif
    endif
EndFunction

Function OpenStatus()
    if !IsActive()
        Debug.MessageBox(StatusText())
        return
    endif
    if StorageUtil.GetIntValue(Game.GetPlayer(), K("EarlyRelease"), 0) != 1
        Debug.MessageBox(StatusText())
        return
    endif
    if StatusMsg && StatusMsg.Show() == 0
        Complete(True, False)
    endif
EndFunction

String Function SummaryText(Int aiEarly, Int aiStrict, Int aiConfine, Int aiBelt)
    String loc_text = "The Abadon Master's terms:\n"
    loc_text += "Early release: " + YesNo(aiEarly == 1) + "\n"
    loc_text += "Strictness: " + StrictnessName(aiStrict) + "\n"
    loc_text += "Confinement: " + ConfinementName(aiConfine) + "\n"
    loc_text += "Belt: " + YesNo(aiBelt == 1)
    return loc_text
EndFunction

String Function StatusText()
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return "The Abadon Master is silent."
    endif
    if !IsActive()
        if IsCompleted()
            return "The Abadon Master has released you."
        endif
        return "No contract is active."
    endif
    String loc_text = "Abadon Master contract\n"
    loc_text += "Strictness: " + StrictnessName(StorageUtil.GetIntValue(loc_player, K("Strictness"), 0)) + "\n"
    loc_text += "Confinement: " + ConfinementName(StorageUtil.GetIntValue(loc_player, K("Confinement"), 0)) + "\n"
    loc_text += "Belt: " + YesNo(StorageUtil.GetIntValue(loc_player, K("BeltOption"), 0) == 1) + "\n"
    loc_text += "Remaining: " + FormatDays(StorageUtil.GetFloatValue(loc_player, K("RemainingDays"), 0.0)) + " days\n"
    loc_text += "Served: " + FormatDays(StorageUtil.GetFloatValue(loc_player, K("ServedDays"), 0.0)) + " days\n"
    loc_text += "Favor: " + Math.Floor(StorageUtil.GetFloatValue(loc_player, K("Favor"), 0.0)) + "\n"
    loc_text += "Demerits: " + StorageUtil.GetIntValue(loc_player, K("Demerits"), 0) + "\n"
    loc_text += "Release credits: " + StorageUtil.GetIntValue(loc_player, K("ReleaseCredits"), 0) + "\n"
    loc_text += "Warded credits: " + WardedCount(StorageUtil.GetIntValue(loc_player, K("WardedMask"), 0)) + "/5\n"
    loc_text += "Pet linger: " + LingerText(StorageUtil.GetFloatValue(loc_player, K("PetLingerRemaining"), 0.0)) + "\n"
    loc_text += "Denial: " + DenialStateText(loc_player) + "\n"
    loc_text += "Early release: " + YesNo(StorageUtil.GetIntValue(loc_player, K("EarlyRelease"), 0) == 1)
    return loc_text
EndFunction

Int Function WardedCount(Int aiMask)
    Int loc_count = 0
    Int loc_piece = 0
    while loc_piece < 5
        if Math.LogicalAnd(aiMask, Math.Pow(2.0, loc_piece) as Int) != 0
            loc_count += 1
        endif
        loc_piece += 1
    endwhile
    return loc_count
EndFunction

String Function LingerText(Float afSeconds)
    if afSeconds <= 0.0
        return "none"
    endif
    return FormatDays(afSeconds / 60.0) + " min"
EndFunction

String Function DenialStateText(Actor akPlayer)
    if StorageUtil.GetIntValue(akPlayer, K("ReleaseActive"), 0) == 1
        return "release"
    elseif StorageUtil.GetIntValue(akPlayer, K("DenialActive"), 0) == 1
        return "denied (" + Math.Floor(StorageUtil.GetFloatValue(akPlayer, K("DenialRemaining"), 0.0)) + " s left)"
    endif
    return "none"
EndFunction

String Function ShortStatus()
    if !IsActive()
        return ""
    endif
    Actor loc_player = Game.GetPlayer()
    String loc_text = "AB: " + FormatDays(StorageUtil.GetFloatValue(loc_player, K("RemainingDays"), 0.0)) + " d"
    Int loc_directive = StorageUtil.GetIntValue(loc_player, K("Directive"), 0)
    if loc_directive == DirectivePet
        loc_text += " | Pet"
    elseif loc_directive > 0
        loc_text += " | " + DirectiveName(loc_directive)
    endif
    if StorageUtil.GetIntValue(loc_player, K("DenialActive"), 0) == 1
        loc_text += " | Denied"
    endif
    return loc_text
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Starting, completion and the reward
; ---------------------------------------------------------------------------------------------------------------------

Bool Function StartContract(Int aiEarly, Int aiStrict, Int aiConfine, Int aiBelt)
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !ImplantWorn()
        Debug.Notification("The implant is not worn.")
        return False
    endif
    ; A completed Master's belt must be removed before a new contract, so it cannot drive a No-belt contract.
    if BeltRendered && loc_player.GetItemCount(BeltRendered) > 0
        Debug.Notification("The Master's old belt must be removed before a new contract.")
        return False
    endif
    if aiBelt == 1 && !CanFitBelt(loc_player)
        return False
    endif

    StorageUtil.SetIntValue(loc_player, K("Active"), 0)
    StorageUtil.SetIntValue(loc_player, K("StartFittedBelt"), 0)
    StorageUtil.SetIntValue(loc_player, K("EarlyRelease"), aiEarly)
    StorageUtil.SetIntValue(loc_player, K("Strictness"), aiStrict)
    StorageUtil.SetIntValue(loc_player, K("Confinement"), aiConfine)
    StorageUtil.SetIntValue(loc_player, K("BeltOption"), aiBelt)
    StorageUtil.SetIntValue(loc_player, K("Directive"), DirectiveNone)
    StorageUtil.SetIntValue(loc_player, K("DenialActive"), 0)
    StorageUtil.SetIntValue(loc_player, K("WardedMask"), 0)
    StorageUtil.SetIntValue(loc_player, K("WardedSetGranted"), 0)
    StorageUtil.SetIntValue(loc_player, K("PreventOwned"), 0)
    StorageUtil.SetIntValue(loc_player, K("ReleaseCredits"), 0)
    StorageUtil.SetIntValue(loc_player, K("ReleaseProgress"), 0)
    StorageUtil.SetIntValue(loc_player, K("Demerits"), 0)
    StorageUtil.SetIntValue(loc_player, K("RewardPending"), 0)
    StorageUtil.SetFloatValue(loc_player, K("ServedDays"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("Favor"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("RemainingDays"), SentenceRoll(aiStrict))
    StorageUtil.SetFloatValue(loc_player, K("NextIn"), NextDirectiveSeconds(aiStrict))
    StorageUtil.SetFloatValue(loc_player, K("NextDenial"), NextDenialSeconds())
    StorageUtil.SetFloatValue(loc_player, K("ConfinementGrace"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("ConfinementNext"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("PetRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("PetLingerRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("DenialRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("ReleaseRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("TeaseRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("LastTickReal"), Utility.GetCurrentRealTime())
    StorageUtil.SetFloatValue(loc_player, K("LastTickGame"), Utility.GetCurrentGameTime())
    StorageUtil.SetFloatValue(loc_player, K("StartX"), loc_player.GetPositionX())
    StorageUtil.SetFloatValue(loc_player, K("StartY"), loc_player.GetPositionY())
    StorageUtil.SetFloatValue(loc_player, K("StartZ"), loc_player.GetPositionZ())
    StorageUtil.SetFormValue(loc_player, K("StartLocation"), loc_player.GetCurrentLocation())
    StorageUtil.SetFormValue(loc_player, K("StartCell"), loc_player.GetParentCell())
    StorageUtil.SetFormValue(loc_player, K("PetSuit"), None)
    StorageUtil.SetFormValue(loc_player, K("PetMark"), None)
    StorageUtil.SetFormValue(loc_player, K("PetCell"), None)

    GooBelt_ImplantRenderScript loc_implant = WornImplant()
    if loc_implant
        loc_implant.SafeStop()
    endif

    if aiBelt == 1
        StorageUtil.SetIntValue(loc_player, K("StartFittedBelt"), 1)
        if !FitBelt(loc_player)
            CleanStarting()
            Debug.Notification("The Master's belt would not settle; the contract was not sealed.")
            return False
        endif
    endif

    StorageUtil.SetIntValue(loc_player, K("Starting"), 0)
    StorageUtil.SetIntValue(loc_player, K("StartFittedBelt"), 0)
    StorageUtil.SetIntValue(loc_player, K("Completed"), 0)
    StorageUtil.SetIntValue(loc_player, K("Active"), 1)
    ActiveState = True
    Debug.Notification("The Abadon Master's terms are sealed.")
    return True
EndFunction

Function CleanStarting()
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return
    endif
    StorageUtil.SetIntValue(loc_player, K("Starting"), 0)
    ; Only remove a belt this start fitted; a completed Master's belt belongs to the previous contract.
    if StorageUtil.GetIntValue(loc_player, K("StartFittedBelt"), 0) == 1 && BeltInventory && BeltRendered
        GooBelt_Utils.RemoveDeviceWithRetries(loc_player, GooBelt_Utils.UdMain(), BeltInventory, BeltRendered, \
            None, True, False, GooBelt_Utils.MaxRemoveAttempts(), GooBelt_Utils.DeviceTimeoutSeconds(), \
            GooBelt_Utils.DevicePollSeconds(), GooBelt_Utils.RemoveSettleSeconds(), "Abadon start cleanup", True)
    endif
    StorageUtil.SetIntValue(loc_player, K("StartFittedBelt"), 0)
EndFunction

Function Complete(Bool abEarly, Bool abDebug)
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return
    endif
    StopAllEffects()
    RemovePetDevices()
    StorageUtil.SetIntValue(loc_player, K("Active"), 0)
    ActiveState = False
    StorageUtil.SetIntValue(loc_player, K("Completed"), 1)
    StorageUtil.SetIntValue(loc_player, K("DenialActive"), 0)
    StorageUtil.SetIntValue(loc_player, K("Directive"), DirectiveNone)
    StorageUtil.SetIntValue(loc_player, K("ReleaseCredits"), 0)
    StorageUtil.SetIntValue(loc_player, K("ReleaseProgress"), 0)
    StorageUtil.SetIntValue(loc_player, K("WardedMask"), 0)
    StorageUtil.SetIntValue(loc_player, K("PreventOwned"), 0)
    StorageUtil.SetFloatValue(loc_player, K("PetRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("PetLingerRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("DenialRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("ReleaseRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("TeaseRemaining"), 0.0)

    GooBelt_ImplantRenderScript loc_implant = WornImplant()
    if loc_implant
        loc_implant.SafeStop()
    endif

    if !abDebug
        StorageUtil.SetIntValue(loc_player, K("RewardPending"), 1)
        TryReward()
    else
        StorageUtil.SetIntValue(loc_player, K("RewardPending"), 0)
    endif
    if abEarly
        Debug.Notification("The Abadon Master lets you go early.")
    else
        Debug.Notification("The Abadon Master's contract is complete.")
    endif
EndFunction

Function EndDebug()
    if !IsActive()
        Debug.Notification("No Abadon Master contract is active.")
        return
    endif
    Complete(False, True)
EndFunction

Function CompleteDebug()
    if !IsActive()
        Debug.Notification("No Abadon Master contract is active.")
        return
    endif
    StorageUtil.SetFloatValue(Game.GetPlayer(), K("RemainingDays"), 0.0)
    Complete(False, False)
EndFunction

Function TryReward()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || StorageUtil.GetIntValue(loc_player, K("RewardPending"), 0) != 1
        return
    endif
    if loc_player.IsDead() || Utility.IsInMenuMode()
        return
    endif
    StorageUtil.SetIntValue(loc_player, K("RewardPending"), 0)
    Float loc_served = StorageUtil.GetFloatValue(loc_player, K("ServedDays"), 0.0)
    if loc_served < 0.1
        return
    endif
    Int loc_strict = StorageUtil.GetIntValue(loc_player, K("Strictness"), StrictnessStandard)
    Float loc_mult = RewardMult(loc_strict)
    Float loc_seconds = Clamp(10.0 + 5.0 * loc_served * loc_mult, 10.0, 60.0)
    Float loc_arousal = (5.0 + 2.0 * loc_served) * loc_mult
    Float loc_orgasm = (10.0 + 4.0 * loc_served) * loc_mult
    OrgasmSystem.ForceOrgasm(loc_player)
    String loc_key = "GooBelt.Abadon.Afterglow"
    OrgasmSystem.RemoveOrgasmChange(loc_player, loc_key)
    Int loc_flags = 0x04 + (Math.Floor(loc_seconds) as Int) * 0x10000
    OrgasmSystem.AddOrgasmChange(loc_player, loc_key, loc_flags, 0x200, loc_orgasm)
    OrgasmSystem.UpdateOrgasmChangeVar(loc_player, loc_key, 9, loc_arousal, 1)
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Tick and service
; ---------------------------------------------------------------------------------------------------------------------

Function Tick()
    ; Pay a reward deferred by the menu/death guard even after the contract has gone inactive.
    TryReward()
    Actor loc_player = Game.GetPlayer()
    if !IsActive() || !loc_player
        ActiveState = False
        return
    endif
    ActiveState = True
    if !ImplantWorn()
        Complete(False, True)
        return
    endif

    Float loc_nowReal = Utility.GetCurrentRealTime()
    Float loc_nowGame = Utility.GetCurrentGameTime()
    Float loc_lastReal = StorageUtil.GetFloatValue(loc_player, K("LastTickReal"), loc_nowReal)
    Float loc_lastGame = StorageUtil.GetFloatValue(loc_player, K("LastTickGame"), loc_nowGame)
    StorageUtil.SetFloatValue(loc_player, K("LastTickReal"), loc_nowReal)
    StorageUtil.SetFloatValue(loc_player, K("LastTickGame"), loc_nowGame)

    if loc_nowReal < loc_lastReal || loc_nowGame < loc_lastGame
        OnLoadReset(loc_nowReal, loc_nowGame)
        return
    endif

    Float loc_realDelta = loc_nowReal - loc_lastReal
    Float loc_gameDelta = loc_nowGame - loc_lastGame
    if loc_player.IsDead()
        Complete(False, True)
        return
    endif
    if Utility.IsInMenuMode() || loc_player.GetSleepState() != 0 || !loc_player.Is3DLoaded() \
        || loc_realDelta <= 0.0 || loc_realDelta > 10.0 || loc_gameDelta <= 0.0 || loc_gameDelta > 0.01
        return
    endif
    UDCustomDeviceMain loc_ud = GooBelt_Utils.UdMain()
    if loc_ud && loc_ud.actorInMinigame(loc_player)
        return
    endif

    ; Counted service time: only while the player is actually playing.
    StorageUtil.SetFloatValue(loc_player, K("ServedDays"), StorageUtil.GetFloatValue(loc_player, K("ServedDays"), 0.0) + loc_gameDelta)
    StorageUtil.SetFloatValue(loc_player, K("RemainingDays"), StorageUtil.GetFloatValue(loc_player, K("RemainingDays"), 0.0) - loc_gameDelta)
    ConvertFavor(loc_player)
    UpdateWardedBonuses(loc_player)
    if StorageUtil.GetFloatValue(loc_player, K("RemainingDays"), 0.0) <= 0.0
        Complete(False, False)
        return
    endif
    TryReward()

    TickConfinement(loc_player, loc_realDelta)
    TickTease(loc_player, loc_realDelta)
    TickPetLinger(loc_player, loc_realDelta)
    if IsActive()
        TickDirective(loc_player, loc_realDelta)
    endif
    if IsActive()
        TickDenial(loc_player, loc_realDelta)
    endif
EndFunction

Function OnLoadReset(Float afNowReal, Float afNowGame)
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return
    endif
    TryReward()
    ; Real time restarts each session, so drop any running tease/release and keep only the remaining durations.
    StopTease(loc_player)
    StorageUtil.SetIntValue(loc_player, K("ReleaseActive"), 0)
    StorageUtil.SetFloatValue(loc_player, K("ReleaseRemaining"), 0.0)
    Bool loc_prevention = StorageUtil.GetIntValue(loc_player, K("DenialActive"), 0) == 1 \
        || StorageUtil.GetIntValue(loc_player, K("ReleaseActive"), 0) == 1
    if loc_prevention
        ReassertPrevention(loc_player)
    endif
    ActiveState = IsActive()
    if StorageUtil.GetIntValue(loc_player, K("Starting"), 0) == 1
        CleanStarting()
    endif
    if IsActive() && !ImplantWorn()
        Complete(False, True)
    endif
EndFunction

Function ConvertFavor(Actor akPlayer)
    Float loc_favor = StorageUtil.GetFloatValue(akPlayer, K("Favor"), 0.0)
    Float loc_remaining = StorageUtil.GetFloatValue(akPlayer, K("RemainingDays"), 0.0)
    while loc_favor >= FavorPerDay && loc_remaining > 0.0
        loc_favor -= FavorPerDay
        loc_remaining -= 1.0
    endwhile
    StorageUtil.SetFloatValue(akPlayer, K("Favor"), loc_favor)
    StorageUtil.SetFloatValue(akPlayer, K("RemainingDays"), loc_remaining)
EndFunction

Function AddFavor(Actor akPlayer, Float afAmount)
    StorageUtil.SetFloatValue(akPlayer, K("Favor"), StorageUtil.GetFloatValue(akPlayer, K("Favor"), 0.0) + afAmount)
    ConvertFavor(akPlayer)
EndFunction

; Demerits and confinement extend the sentence but never past MaxSentenceDays.
Function AddSentenceDays(Actor akPlayer, Float afDays)
    Float loc_days = StorageUtil.GetFloatValue(akPlayer, K("RemainingDays"), 0.0) + afDays
    StorageUtil.SetFloatValue(akPlayer, K("RemainingDays"), Clamp(loc_days, 0.0, MaxSentenceDays))
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Confinement
; ---------------------------------------------------------------------------------------------------------------------

Bool Function InConfinement(Actor akPlayer)
    Int loc_level = StorageUtil.GetIntValue(akPlayer, K("Confinement"), ConfinementNone)
    if loc_level == ConfinementNone
        return True
    elseif loc_level == ConfinementFence
        Float loc_dx = akPlayer.GetPositionX() - StorageUtil.GetFloatValue(akPlayer, K("StartX"), akPlayer.GetPositionX())
        Float loc_dy = akPlayer.GetPositionY() - StorageUtil.GetFloatValue(akPlayer, K("StartY"), akPlayer.GetPositionY())
        Float loc_dz = akPlayer.GetPositionZ() - StorageUtil.GetFloatValue(akPlayer, K("StartZ"), akPlayer.GetPositionZ())
        return Math.Sqrt(loc_dx * loc_dx + loc_dy * loc_dy + loc_dz * loc_dz) <= FenceRadius
    elseif loc_level == ConfinementHold
        Location loc_now = akPlayer.GetCurrentLocation()
        Location loc_start = StorageUtil.GetFormValue(akPlayer, K("StartLocation")) as Location
        return loc_now && loc_start && loc_now.HasCommonParent(loc_start)
    elseif loc_level == ConfinementCell
        Cell loc_cell = StorageUtil.GetFormValue(akPlayer, K("StartCell")) as Cell
        return loc_cell && akPlayer.GetParentCell() == loc_cell
    endif
    return True
EndFunction

Function TickConfinement(Actor akPlayer, Float afRealDelta)
    if StorageUtil.GetIntValue(akPlayer, K("Confinement"), ConfinementNone) == ConfinementNone
        return
    endif
    if InConfinement(akPlayer)
        StorageUtil.SetIntValue(akPlayer, K("ConfineWarned"), 0)
        StorageUtil.SetFloatValue(akPlayer, K("ConfinementGrace"), 0.0)
        StorageUtil.SetFloatValue(akPlayer, K("ConfinementNext"), 0.0)
        return
    endif
    if StorageUtil.GetIntValue(akPlayer, K("ConfineWarned"), 0) == 0
        StorageUtil.SetIntValue(akPlayer, K("ConfineWarned"), 1)
        StorageUtil.SetFloatValue(akPlayer, K("ConfinementGrace"), GraceSeconds(StorageUtil.GetIntValue(akPlayer, K("Strictness"), StandardStrictness())))
        StorageUtil.SetFloatValue(akPlayer, K("ConfinementNext"), 0.0)
        Debug.Notification("You have left the Master's confinement.")
        return
    endif
    Float loc_grace = StorageUtil.GetFloatValue(akPlayer, K("ConfinementGrace"), 0.0) - afRealDelta
    StorageUtil.SetFloatValue(akPlayer, K("ConfinementGrace"), loc_grace)
    if loc_grace > 0.0
        return
    endif
    Float loc_next = StorageUtil.GetFloatValue(akPlayer, K("ConfinementNext"), 0.0) - afRealDelta
    if loc_next > 0.0
        StorageUtil.SetFloatValue(akPlayer, K("ConfinementNext"), loc_next)
        return
    endif
    Int loc_strict = StorageUtil.GetIntValue(akPlayer, K("Strictness"), StandardStrictness())
    Float loc_extension = ConfinementExtension(loc_strict)
    AddSentenceDays(akPlayer, loc_extension)
    StorageUtil.SetFloatValue(akPlayer, K("ConfinementNext"), ExtendIntervalSeconds(loc_strict))
    ApplyDiscipline(loc_strict, 1)
    Debug.Notification("The Master extends your sentence for leaving.")
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Directives
; ---------------------------------------------------------------------------------------------------------------------

Function TickDirective(Actor akPlayer, Float afRealDelta)
    if StorageUtil.GetFloatValue(akPlayer, K("PetLingerRemaining"), 0.0) > 0.0
        return
    endif
    Int loc_directive = StorageUtil.GetIntValue(akPlayer, K("Directive"), DirectiveNone)
    if loc_directive == DirectiveNone
        Float loc_next = StorageUtil.GetFloatValue(akPlayer, K("NextIn"), 0.0) - afRealDelta
        if loc_next > 0.0
            StorageUtil.SetFloatValue(akPlayer, K("NextIn"), loc_next)
            return
        endif
        StartDirective(akPlayer)
        return
    endif
    if InDanger(akPlayer)
        return
    endif

    if loc_directive == DirectivePet
        UpdatePet(akPlayer, afRealDelta)
        return
    endif

    Float loc_deadline = StorageUtil.GetFloatValue(akPlayer, K("DirectiveDeadline"), 0.0) - afRealDelta
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveDeadline"), loc_deadline)
    if loc_deadline <= 0.0
        FailDirective(akPlayer)
        return
    endif

    Bool loc_held = DirectiveHeld(akPlayer, loc_directive)
    Float loc_progress = StorageUtil.GetFloatValue(akPlayer, K("DirectiveProgress"), 0.0)
    if loc_held
        loc_progress += afRealDelta
        StorageUtil.SetFloatValue(akPlayer, K("DirectiveProgress"), loc_progress)
        if loc_progress >= DirectiveHoldSeconds(loc_directive)
            SucceedDirective(akPlayer)
        endif
    else
        StorageUtil.SetFloatValue(akPlayer, K("DirectiveProgress"), 0.0)
    endif
EndFunction

Function StartDirective(Actor akPlayer)
    if InDanger(akPlayer)
        StorageUtil.SetFloatValue(akPlayer, K("NextIn"), 15.0)
        return
    endif
    Int loc_attempt = 0
    Int loc_pick = DirectiveNone
    while loc_attempt < 8 && loc_pick == DirectiveNone
        Int loc_candidate = Utility.RandomInt(1, 6)
        if loc_candidate == DirectiveConfine
            Cell loc_cell = akPlayer.GetParentCell()
            if loc_cell && loc_cell.IsInterior()
                loc_pick = loc_candidate
            endif
        elseif loc_candidate == DirectivePet
            if CanStartPet(akPlayer)
                loc_pick = loc_candidate
            endif
        else
            loc_pick = loc_candidate
        endif
        loc_attempt += 1
    endwhile
    if loc_pick == DirectiveNone
        StorageUtil.SetFloatValue(akPlayer, K("NextIn"), 15.0)
        return
    endif

    StorageUtil.SetIntValue(akPlayer, K("Directive"), loc_pick)
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveProgress"), 0.0)
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveX"), akPlayer.GetPositionX())
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveY"), akPlayer.GetPositionY())
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveZ"), akPlayer.GetPositionZ())
    StorageUtil.SetFormValue(akPlayer, K("DirectiveCell"), akPlayer.GetParentCell())
    Float loc_hold = DirectiveHoldSeconds(loc_pick)
    Float loc_deadline = loc_hold + DirectiveGraceSeconds(loc_pick)
    if loc_pick == DirectiveAttention
        loc_deadline = 30.0
    endif
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveDeadline"), loc_deadline)
    if loc_pick == DirectivePet
        StartPet(akPlayer)
    else
        Debug.Notification("The Abadon Master: " + DirectiveInstruction(loc_pick))
    endif
EndFunction

Bool Function DirectiveHeld(Actor akPlayer, Int aiDirective)
    if aiDirective == DirectiveStillness || aiDirective == DirectiveAttention
        Float loc_dx = akPlayer.GetPositionX() - StorageUtil.GetFloatValue(akPlayer, K("DirectiveX"), akPlayer.GetPositionX())
        Float loc_dy = akPlayer.GetPositionY() - StorageUtil.GetFloatValue(akPlayer, K("DirectiveY"), akPlayer.GetPositionY())
        Float loc_dz = akPlayer.GetPositionZ() - StorageUtil.GetFloatValue(akPlayer, K("DirectiveZ"), akPlayer.GetPositionZ())
        return Math.Sqrt(loc_dx * loc_dx + loc_dy * loc_dy + loc_dz * loc_dz) < 40.0 && !akPlayer.IsSprinting()
    elseif aiDirective == DirectiveKneel
        return akPlayer.IsSneaking()
    elseif aiDirective == DirectiveComposure
        return !akPlayer.IsSprinting()
    elseif aiDirective == DirectiveConfine
        Cell loc_cell = StorageUtil.GetFormValue(akPlayer, K("DirectiveCell")) as Cell
        return loc_cell && akPlayer.GetParentCell() == loc_cell
    endif
    return False
EndFunction

Function SucceedDirective(Actor akPlayer)
    Int loc_strict = StorageUtil.GetIntValue(akPlayer, K("Strictness"), StandardStrictness())
    AddFavor(akPlayer, SuccessFavor(loc_strict))
    Int loc_progress = StorageUtil.GetIntValue(akPlayer, K("ReleaseProgress"), 0) + 1
    if loc_progress >= ReleaseCadence(loc_strict)
        loc_progress = 0
        StorageUtil.SetIntValue(akPlayer, K("ReleaseCredits"), StorageUtil.GetIntValue(akPlayer, K("ReleaseCredits"), 0) + 1)
        Debug.Notification("The Master grants a release credit.")
    endif
    StorageUtil.SetIntValue(akPlayer, K("ReleaseProgress"), loc_progress)
    StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
    StorageUtil.SetFloatValue(akPlayer, K("NextIn"), NextDirectiveSeconds(loc_strict))
    TeasePulse(akPlayer, False)
    Debug.Notification("The Master is pleased.")
EndFunction

Function FailDirective(Actor akPlayer)
    Int loc_strict = StorageUtil.GetIntValue(akPlayer, K("Strictness"), StandardStrictness())
    StorageUtil.SetIntValue(akPlayer, K("Demerits"), StorageUtil.GetIntValue(akPlayer, K("Demerits"), 0) + 1)
    AddSentenceDays(akPlayer, DemeritDays(loc_strict))
    ApplyDiscipline(loc_strict, 0)
    StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
    StorageUtil.SetFloatValue(akPlayer, K("NextIn"), NextDirectiveSeconds(loc_strict))
    Debug.Notification("The Master is displeased.")
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Denial and earned releases
; ---------------------------------------------------------------------------------------------------------------------

Function TickDenial(Actor akPlayer, Float afRealDelta)
    if StorageUtil.GetFloatValue(akPlayer, K("PetLingerRemaining"), 0.0) > 0.0
        StopTease(akPlayer)
        return
    endif
    if StorageUtil.GetIntValue(akPlayer, K("Directive"), DirectiveNone) != DirectiveNone
        StopTease(akPlayer)
        return
    endif
    if StorageUtil.GetIntValue(akPlayer, K("ReleaseActive"), 0) == 1
        UpdateRelease(akPlayer, afRealDelta)
        return
    endif
    if StorageUtil.GetIntValue(akPlayer, K("DenialActive"), 0) == 1
        if InDanger(akPlayer)
            StopTease(akPlayer)
            return
        endif
        Float loc_left = StorageUtil.GetFloatValue(akPlayer, K("DenialRemaining"), 0.0) - afRealDelta
        StorageUtil.SetFloatValue(akPlayer, K("DenialRemaining"), loc_left)
        if loc_left <= 0.0
            EndDenial(akPlayer)
        else
            TeasePulse(akPlayer, True)
        endif
        return
    endif
    if InDanger(akPlayer)
        return
    endif
    Float loc_next = StorageUtil.GetFloatValue(akPlayer, K("NextDenial"), 0.0) - afRealDelta
    if loc_next > 0.0
        StorageUtil.SetFloatValue(akPlayer, K("NextDenial"), loc_next)
        return
    endif
    StartDenial(akPlayer)
EndFunction

Function StartDenial(Actor akPlayer)
    ReassertPrevention(akPlayer)
    StorageUtil.SetIntValue(akPlayer, K("DenialActive"), 1)
    StorageUtil.SetFloatValue(akPlayer, K("DenialRemaining"), Utility.RandomFloat(30.0, 60.0))
    TeasePulse(akPlayer, True)
    Debug.Notification("The Abadon Master denies you.")
EndFunction

Function EndDenial(Actor akPlayer)
    StopTease(akPlayer)
    StorageUtil.SetIntValue(akPlayer, K("DenialActive"), 0)
    StorageUtil.SetFloatValue(akPlayer, K("DenialRemaining"), 0.0)
    StorageUtil.SetFloatValue(akPlayer, K("NextDenial"), NextDenialSeconds())
    Int loc_credits = StorageUtil.GetIntValue(akPlayer, K("ReleaseCredits"), 0)
    if loc_credits > 0 && Utility.RandomInt(0, 1) == 1
        StartRelease(akPlayer)
    endif
EndFunction

Function StartRelease(Actor akPlayer)
    ClearPrevention(akPlayer)
    StorageUtil.SetIntValue(akPlayer, K("ReleaseActive"), 1)
    StorageUtil.SetFloatValue(akPlayer, K("ReleaseRemaining"), 20.0)
    StorageUtil.SetIntValue(akPlayer, K("ReleaseOrgasmStart"), OrgasmSystem.GetOrgasmingCount(akPlayer))
    TeaseHigh(akPlayer)
    Debug.Notification("The Master grants you release.")
EndFunction

Function UpdateRelease(Actor akPlayer, Float afRealDelta)
    Float loc_left = StorageUtil.GetFloatValue(akPlayer, K("ReleaseRemaining"), 0.0) - afRealDelta
    StorageUtil.SetFloatValue(akPlayer, K("ReleaseRemaining"), loc_left)
    Int loc_start = StorageUtil.GetIntValue(akPlayer, K("ReleaseOrgasmStart"), 0)
    if OrgasmSystem.GetOrgasmingCount(akPlayer) > loc_start
        StorageUtil.SetIntValue(akPlayer, K("ReleaseCredits"), StorageUtil.GetIntValue(akPlayer, K("ReleaseCredits"), 0) - 1)
        StorageUtil.SetIntValue(akPlayer, K("ReleaseActive"), 0)
        StorageUtil.SetFloatValue(akPlayer, K("ReleaseRemaining"), 0.0)
        StopTease(akPlayer)
        ReassertPrevention(akPlayer)
    elseif loc_left <= 0.0
        StorageUtil.SetIntValue(akPlayer, K("ReleaseActive"), 0)
        StorageUtil.SetFloatValue(akPlayer, K("ReleaseRemaining"), 0.0)
        StopTease(akPlayer)
        ReassertPrevention(akPlayer)
    endif
EndFunction

Function ReassertPrevention(Actor akPlayer)
    if !akPlayer
        return
    endif
    Int loc_flags = OrgasmSystem.GetOrgasmFlags(akPlayer)
    if Math.LogicalAnd(loc_flags, 0x1) == 0
        OrgasmSystem.SetOrgasmFlags(akPlayer, Math.LogicalOr(loc_flags, 0x1))
    endif
    StorageUtil.SetIntValue(akPlayer, K("PreventOwned"), 1)
EndFunction

; Clear the bit directly as well as through the implant: an implant script instance recreated on a load may not own the bit
; it set before the load.
Function ClearPrevention(Actor akPlayer)
    if !akPlayer
        return
    endif
    Int loc_flags = OrgasmSystem.GetOrgasmFlags(akPlayer)
    OrgasmSystem.SetOrgasmFlags(akPlayer, Math.LogicalAnd(loc_flags, Math.LogicalNot(0x1)))
    GooBelt_ImplantRenderScript loc_implant = WornImplant()
    if loc_implant
        loc_implant.AbadonClearPreventOrgasm()
    endif
    StorageUtil.SetIntValue(akPlayer, K("PreventOwned"), 0)
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Physical tease through the belt or the implant
; ---------------------------------------------------------------------------------------------------------------------

Function TeasePulse(Actor akPlayer, Bool abStrong)
    GooBelt_AbadonBeltRenderScript loc_belt = WornBelt()
    if loc_belt
        loc_belt.SetPlugVibration(Utility.RandomInt(10, 85))
        loc_belt.SetPlugInflation(Utility.RandomInt(1, 3))
    else
        GooBelt_ImplantRenderScript loc_implant = WornImplant()
        if loc_implant
            loc_implant.AbadonVibrate(Utility.RandomInt(10, 85))
        endif
    endif
    StorageUtil.SetFloatValue(akPlayer, K("TeaseRemaining"), 2.0)
EndFunction

Function TeaseHigh(Actor akPlayer)
    GooBelt_AbadonBeltRenderScript loc_belt = WornBelt()
    if loc_belt
        loc_belt.SetPlugVibration(85)
        loc_belt.SetPlugInflation(5)
    else
        GooBelt_ImplantRenderScript loc_implant = WornImplant()
        if loc_implant
            loc_implant.AbadonVibrate(85)
        endif
    endif
    StorageUtil.SetFloatValue(akPlayer, K("TeaseRemaining"), 20.0)
EndFunction

Function StopTease(Actor akPlayer)
    GooBelt_AbadonBeltRenderScript loc_belt = WornBelt()
    if loc_belt
        loc_belt.StopPlugEffects()
    else
        GooBelt_ImplantRenderScript loc_implant = WornImplant()
        if loc_implant
            loc_implant.AbadonStopVibration()
        endif
    endif
    StorageUtil.SetFloatValue(akPlayer, K("TeaseRemaining"), 0.0)
EndFunction

Function TickTease(Actor akPlayer, Float afRealDelta)
    Float loc_left = StorageUtil.GetFloatValue(akPlayer, K("TeaseRemaining"), 0.0)
    if loc_left <= 0.0
        return
    endif
    loc_left -= afRealDelta
    if loc_left <= 0.0
        StopTease(akPlayer)
    else
        StorageUtil.SetFloatValue(akPlayer, K("TeaseRemaining"), loc_left)
    endif
EndFunction

Function ApplyDiscipline(Int aiStrict, Int aiKind)
    Actor loc_player = Game.GetPlayer()
    GooBelt_AbadonBeltRenderScript loc_belt = WornBelt()
    GooBelt_ImplantRenderScript loc_implant = WornImplant()
    Int loc_shocks = 0
    Bool loc_inflate = False
    if aiKind == 1
        ; Confinement: no discipline at Lenient, one shock from Standard, and inflation only at Merciless.
        if aiStrict == StrictnessStandard || aiStrict == StrictnessStrict
            loc_shocks = 1
        elseif aiStrict == StrictnessMerciless
            loc_shocks = 1
            loc_inflate = True
        endif
    else
        ; Directive and Pet ordinary failures: one shock at every level, plus inflation from Strict.
        loc_shocks = 1
        if aiStrict == StrictnessStrict
            loc_inflate = True
        elseif aiStrict == StrictnessMerciless
            loc_shocks = 2
            loc_inflate = True
        endif
    endif
    Int loc_i = 0
    while loc_i < loc_shocks
        if loc_belt
            loc_belt.PlugShock()
        elseif loc_implant
            loc_implant.AbadonShock()
        endif
        loc_i += 1
    endwhile
    ; Inflation needs the belt's built-in plugs; without the belt the shocks still land.
    if loc_inflate && loc_belt
        loc_belt.SetPlugInflation(Utility.RandomInt(1, 3))
    endif
    if loc_player
        Debug.Notification("The Abadon Master disciplines you.")
    endif
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Pet
; ---------------------------------------------------------------------------------------------------------------------

Bool Function IsSafePetLocation(Actor akPlayer)
    Location loc_now = akPlayer.GetCurrentLocation()
    return loc_now && (loc_now.HasKeyword(LocKeyword(GooBelt_FormIds.LocTypeCityId())) \
        || loc_now.HasKeyword(LocKeyword(GooBelt_FormIds.LocTypeTownId())) \
        || loc_now.HasKeyword(LocKeyword(GooBelt_FormIds.LocTypeInnId())) \
        || loc_now.HasKeyword(LocKeyword(GooBelt_FormIds.LocTypeDwellingId())) \
        || loc_now.HasKeyword(LocKeyword(GooBelt_FormIds.LocTypeHouseId())) \
        || loc_now.HasKeyword(LocKeyword(GooBelt_FormIds.LocTypePlayerHouseId())))
EndFunction

; The in-task check: the suit itself is heavy bondage, so it deliberately does not test the pre-start conflicts.
Bool Function PetTaskSafe(Actor akPlayer)
    if InDanger(akPlayer) || !IsSafePetLocation(akPlayer)
        return False
    endif
    Cell loc_petCell = StorageUtil.GetFormValue(akPlayer, K("PetCell")) as Cell
    return loc_petCell && akPlayer.GetParentCell() == loc_petCell
EndFunction

Bool Function CanStartPet(Actor akPlayer)
    if InDanger(akPlayer) || !IsSafePetLocation(akPlayer)
        return False
    endif
    if PetSuitRendered && akPlayer.GetItemCount(PetSuitRendered) > 0
        return False
    endif
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    return !loc_libs || (!akPlayer.WornHasKeyword(loc_libs.zad_DeviousHeavyBondage) \
        && !akPlayer.WornHasKeyword(loc_libs.zad_DeviousSuit))
EndFunction

Function StartPet(Actor akPlayer)
    if !CanStartPet(akPlayer)
        StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
        StorageUtil.SetFloatValue(akPlayer, K("NextIn"), 15.0)
        return
    endif
    ObjectReference loc_mark = None
    Int loc_attempt = 0
    while loc_attempt < PetPlacementAttempts && !loc_mark
        Float loc_angle = Utility.RandomFloat(0.0, 360.0)
        Float loc_distance = Utility.RandomFloat(PetDistanceMin, PetDistanceMax)
        Float loc_x = akPlayer.GetPositionX() + Math.Cos(loc_angle) * loc_distance
        Float loc_y = akPlayer.GetPositionY() + Math.Sin(loc_angle) * loc_distance
        ObjectReference loc_candidate = akPlayer.PlaceAtMe(PetMarkBase, 1, True, False)
        if loc_candidate
            loc_candidate.SetPosition(loc_x, loc_y, akPlayer.GetPositionZ())
            if akPlayer.HasLOS(loc_candidate)
                loc_mark = loc_candidate
            else
                loc_candidate.Disable()
                loc_candidate.Delete()
            endif
        endif
        loc_attempt += 1
    endwhile
    if !loc_mark
        StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
        StorageUtil.SetFloatValue(akPlayer, K("NextIn"), 15.0)
        return
    endif

    StorageUtil.SetFormValue(akPlayer, K("PetMark"), loc_mark)
    StorageUtil.SetFormValue(akPlayer, K("PetCell"), akPlayer.GetParentCell())
    StorageUtil.SetFloatValue(akPlayer, K("PetRemaining"), PetTimeoutSeconds)
    if !FitPetSuit(akPlayer)
        CleanPet(akPlayer)
        StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
        StorageUtil.SetFloatValue(akPlayer, K("NextIn"), 15.0)
        return
    endif
    Debug.Notification("The Abadon Master: reach the mark within three minutes.")
EndFunction

Function UpdatePet(Actor akPlayer, Float afRealDelta)
    ; Genuine danger is the only no-demerit abort; losing the suit, mark or safe cell is an ordinary failure.
    if InDanger(akPlayer)
        AbortPet(akPlayer, False)
        return
    endif
    if PetSuitRendered && akPlayer.GetItemCount(PetSuitRendered) == 0
        AbortPet(akPlayer, False)
        return
    endif
    if !PetTaskSafe(akPlayer)
        AbortPet(akPlayer, True)
        return
    endif
    Float loc_remaining = StorageUtil.GetFloatValue(akPlayer, K("PetRemaining"), 0.0) - afRealDelta
    StorageUtil.SetFloatValue(akPlayer, K("PetRemaining"), loc_remaining)
    ObjectReference loc_mark = StorageUtil.GetFormValue(akPlayer, K("PetMark")) as ObjectReference
    if !loc_mark
        AbortPet(akPlayer, True)
        return
    endif
    if akPlayer.GetDistance(loc_mark) <= PetSuccessRadius
        SucceedPet(akPlayer)
        return
    endif
    if loc_remaining <= 0.0
        AbortPet(akPlayer, True)
    endif
EndFunction

Function SucceedPet(Actor akPlayer)
    RemovePetDevices()
    AddFavor(akPlayer, 8.0)
    Int loc_strict = StorageUtil.GetIntValue(akPlayer, K("Strictness"), StandardStrictness())
    Int loc_progress = StorageUtil.GetIntValue(akPlayer, K("ReleaseProgress"), 0) + 1
    if loc_progress >= ReleaseCadence(loc_strict)
        loc_progress = 0
        StorageUtil.SetIntValue(akPlayer, K("ReleaseCredits"), StorageUtil.GetIntValue(akPlayer, K("ReleaseCredits"), 0) + 1)
    endif
    StorageUtil.SetIntValue(akPlayer, K("ReleaseProgress"), loc_progress)
    StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
    StorageUtil.SetFloatValue(akPlayer, K("NextIn"), NextDirectiveSeconds(loc_strict))
    TeasePulse(akPlayer, False)
    Debug.Notification("The Master is pleased.")
EndFunction

Function AbortPet(Actor akPlayer, Bool abLinger)
    RemoveMark()
    if abLinger
        Int loc_strict = StorageUtil.GetIntValue(akPlayer, K("Strictness"), StandardStrictness())
        StorageUtil.SetIntValue(akPlayer, K("Demerits"), StorageUtil.GetIntValue(akPlayer, K("Demerits"), 0) + 1)
        AddSentenceDays(akPlayer, DemeritDays(loc_strict))
        ApplyDiscipline(loc_strict, 0)
        Float loc_minutes = GooBelt_Utils.ConfigFloat("AbadonPetLingerMinutes", 3.0)
        StorageUtil.SetFloatValue(akPlayer, K("PetLingerRemaining"), loc_minutes * 60.0)
        StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
        StorageUtil.SetFloatValue(akPlayer, K("NextIn"), NextDirectiveSeconds(loc_strict))
        if loc_minutes <= 0.0
            RemovePetSuit()
        else
            Debug.Notification("The Master leaves the pet suit on for a while.")
        endif
    else
        RemovePetDevices()
        StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
        StorageUtil.SetFloatValue(akPlayer, K("NextIn"), 15.0)
    endif
EndFunction

Function TickPetLinger(Actor akPlayer, Float afRealDelta)
    Float loc_left = StorageUtil.GetFloatValue(akPlayer, K("PetLingerRemaining"), 0.0)
    if loc_left <= 0.0
        return
    endif
    if InDanger(akPlayer)
        StorageUtil.SetFloatValue(akPlayer, K("PetLingerRemaining"), 0.0)
        RemovePetSuit()
        Debug.Notification("The Master's pet suit releases you.")
        return
    endif
    loc_left -= afRealDelta
    if loc_left <= 0.0
        StorageUtil.SetFloatValue(akPlayer, K("PetLingerRemaining"), 0.0)
        RemovePetSuit()
        Debug.Notification("The Master's pet suit releases you.")
    else
        StorageUtil.SetFloatValue(akPlayer, K("PetLingerRemaining"), loc_left)
    endif
EndFunction

Function RemovePetDevices()
    RemoveMark()
    RemovePetSuit()
EndFunction

Function RemovePetSuit()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !PetSuitInventory || !PetSuitRendered
        return
    endif
    GooBelt_Utils.RemoveDeviceWithRetries(loc_player, GooBelt_Utils.UdMain(), PetSuitInventory, PetSuitRendered, \
        None, True, False, GooBelt_Utils.MaxRemoveAttempts(), GooBelt_Utils.DeviceTimeoutSeconds(), \
        GooBelt_Utils.DevicePollSeconds(), GooBelt_Utils.RemoveSettleSeconds(), "Abadon pet suit", True)
    StorageUtil.SetFormValue(loc_player, K("PetSuit"), None)
EndFunction

Function RemoveMark()
    Actor loc_player = Game.GetPlayer()
    ObjectReference loc_mark = StorageUtil.GetFormValue(loc_player, K("PetMark")) as ObjectReference
    if loc_mark
        loc_mark.Disable()
        loc_mark.Delete()
    endif
    StorageUtil.SetFormValue(loc_player, K("PetMark"), None)
    StorageUtil.SetFloatValue(loc_player, K("PetRemaining"), 0.0)
EndFunction

Function CleanPet(Actor akPlayer)
    RemovePetDevices()
    StorageUtil.SetFloatValue(akPlayer, K("PetLingerRemaining"), 0.0)
EndFunction

Bool Function FitPetSuit(Actor akPlayer)
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !loc_libs || !PetSuitInventory || !PetSuitRendered
        return False
    endif
    Bool loc_fit = GooBelt_Utils.FitDeviceAndWait(self, "GooBelt.Abadon.PetFit", akPlayer, loc_libs, \
        PetSuitInventory, PetSuitRendered, None, "", GooBelt_Utils.DeviceTimeoutSeconds(), \
        GooBelt_Utils.DevicePollSeconds(), "Abadon pet suit")
    if loc_fit
        StorageUtil.SetFormValue(akPlayer, K("PetSuit"), PetSuitRendered)
    endif
    return loc_fit
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Warded bonuses and belt
; ---------------------------------------------------------------------------------------------------------------------

Function UpdateWardedBonuses(Actor akPlayer)
    Int loc_mask = StorageUtil.GetIntValue(akPlayer, K("WardedMask"), 0)
    Int loc_piece = 0
    while loc_piece < 5
        Bool loc_worn = False
        if loc_piece == 0 && StorageUtil.GetIntValue(akPlayer, K("BeltOption"), 0) == 1
            loc_worn = BeltRendered && akPlayer.GetItemCount(BeltRendered) > 0
        else
            Armor loc_inventory = GooBelt_Utils.WardedInventory(loc_piece)
            loc_worn = loc_inventory && akPlayer.GetItemCount(loc_inventory) > 0
        endif
        if loc_worn
            Int loc_bit = Math.Pow(2.0, loc_piece) as Int
            if Math.LogicalAnd(loc_mask, loc_bit) == 0
                loc_mask = Math.LogicalOr(loc_mask, loc_bit)
                AddFavor(akPlayer, 8.0)
                Debug.Notification("The Master credits a Warded piece.")
            endif
        endif
        loc_piece += 1
    endwhile
    StorageUtil.SetIntValue(akPlayer, K("WardedMask"), loc_mask)
    if loc_mask == 31 && StorageUtil.GetIntValue(akPlayer, K("WardedSetGranted"), 0) == 0
        StorageUtil.SetIntValue(akPlayer, K("WardedSetGranted"), 1)
        AddFavor(akPlayer, 10.0)
        Debug.Notification("The Master credits the full Warded set.")
    endif
EndFunction

Bool Function CanFitBelt(Actor akPlayer)
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !loc_libs || !BeltInventory || !BeltRendered
        return False
    endif
    if akPlayer.IsInCombat() || IsBeltWorn(akPlayer)
        return False
    endif
    return !akPlayer.WornHasKeyword(loc_libs.zad_DeviousPlugAnal) \
        && !akPlayer.WornHasKeyword(loc_libs.zad_DeviousPlugVaginal) \
        && !akPlayer.WornHasKeyword(loc_libs.zad_DeviousPiercingsVaginal)
EndFunction

Bool Function FitBelt(Actor akPlayer)
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !CanFitBelt(akPlayer) || !loc_libs
        return False
    endif
    return GooBelt_Utils.FitDeviceAndWait(self, "GooBelt.Abadon.BeltFit", akPlayer, loc_libs, \
        BeltInventory, BeltRendered, None, "", GooBelt_Utils.DeviceTimeoutSeconds(), \
        GooBelt_Utils.DevicePollSeconds(), "Abadon belt")
EndFunction

Function RemoveMasterBelt()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !BeltInventory || !BeltRendered
        return
    endif
    if IsActive()
        Debug.Notification("The contract must end before the Master's belt can be removed.")
        return
    endif
    if GooBelt_Utils.RemoveDeviceWithRetries(loc_player, GooBelt_Utils.UdMain(), BeltInventory, BeltRendered, \
        None, True, False, GooBelt_Utils.MaxRemoveAttempts(), GooBelt_Utils.DeviceTimeoutSeconds(), \
        GooBelt_Utils.DevicePollSeconds(), GooBelt_Utils.RemoveSettleSeconds(), "Abadon belt removal", True)
        Debug.Notification("The Master's belt dissolves.")
    else
        Debug.Notification("The Master's belt would not come off.")
    endif
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Safety and small helpers
; ---------------------------------------------------------------------------------------------------------------------

Bool Function InDanger(Actor akPlayer)
    if akPlayer.IsInCombat()
        return True
    endif
    Location loc_now = akPlayer.GetCurrentLocation()
    if !loc_now
        return False
    endif
    return loc_now.HasKeyword(LocKeyword(GooBelt_FormIds.LocTypeDungeonId())) \
        || loc_now.HasKeyword(LocKeyword(GooBelt_FormIds.LocTypeFalmerHiveId())) \
        || loc_now.HasKeyword(LocKeyword(GooBelt_FormIds.LocTypeWarlockLairId())) \
        || loc_now.HasKeyword(LocKeyword(GooBelt_FormIds.LocTypeVampireLairId()))
EndFunction

Function StopAllEffects()
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return
    endif
    GooBelt_AbadonBeltRenderScript loc_belt = WornBelt()
    if loc_belt
        loc_belt.StopPlugEffects()
    endif
    GooBelt_ImplantRenderScript loc_implant = WornImplant()
    if loc_implant
        loc_implant.AbadonStopVibration()
    endif
    if StorageUtil.GetIntValue(loc_player, K("PreventOwned"), 0) == 1
        ClearPrevention(loc_player)
    endif
    OrgasmSystem.RemoveOrgasmChange(loc_player, "GooBelt.Abadon.Afterglow")
    StorageUtil.SetIntValue(loc_player, K("PreventOwned"), 0)
    StorageUtil.SetIntValue(loc_player, K("ReleaseActive"), 0)
    StorageUtil.SetFloatValue(loc_player, K("DenialRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("ReleaseRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("TeaseRemaining"), 0.0)
EndFunction

Float Function SentenceRoll(Int aiStrict)
    if aiStrict == StrictnessLenient
        return Utility.RandomFloat(1.0, 4.0)
    elseif aiStrict == StrictnessStandard
        return Utility.RandomFloat(1.0, 7.0)
    elseif aiStrict == StrictnessStrict
        return Utility.RandomFloat(2.0, 9.0)
    endif
    return Utility.RandomFloat(3.0, 10.0)
EndFunction

Float Function NextDirectiveSeconds(Int aiStrict)
    if aiStrict == StrictnessLenient
        return Utility.RandomFloat(5.0, 8.0) * 60.0
    elseif aiStrict == StrictnessStandard
        return Utility.RandomFloat(3.0, 6.0) * 60.0
    elseif aiStrict == StrictnessStrict
        return Utility.RandomFloat(2.0, 4.0) * 60.0
    endif
    return Utility.RandomFloat(1.0, 2.0) * 60.0
EndFunction

Float Function NextDenialSeconds()
    return Utility.RandomFloat(4.0, 8.0) * 60.0
EndFunction

Float Function SuccessFavor(Int aiStrict)
    if aiStrict == StrictnessLenient
        return 6.0
    elseif aiStrict == StrictnessStandard
        return 5.0
    elseif aiStrict == StrictnessStrict
        return 4.0
    endif
    return 3.0
EndFunction

Float Function DemeritDays(Int aiStrict)
    if aiStrict == StrictnessLenient
        return 0.10
    elseif aiStrict == StrictnessStandard
        return 0.25
    elseif aiStrict == StrictnessStrict
        return 0.50
    endif
    return 1.0
EndFunction

Int Function ReleaseCadence(Int aiStrict)
    if aiStrict == StrictnessLenient
        return 2
    elseif aiStrict == StrictnessStandard
        return 3
    elseif aiStrict == StrictnessStrict
        return 4
    endif
    return 5
EndFunction

Float Function RewardMult(Int aiStrict)
    if aiStrict == StrictnessLenient
        return 0.8
    elseif aiStrict == StrictnessStandard
        return 1.0
    elseif aiStrict == StrictnessStrict
        return 1.25
    endif
    return 1.5
EndFunction

Float Function GraceSeconds(Int aiStrict)
    if aiStrict == StrictnessLenient
        return 60.0
    elseif aiStrict == StrictnessStandard
        return 30.0
    elseif aiStrict == StrictnessStrict
        return 15.0
    endif
    return 10.0
EndFunction

Float Function ConfinementExtension(Int aiStrict)
    if aiStrict == StrictnessLenient
        return 0.05
    elseif aiStrict == StrictnessStandard
        return 0.10
    elseif aiStrict == StrictnessStrict
        return 0.25
    endif
    return 0.50
EndFunction

Float Function ExtendIntervalSeconds(Int aiStrict)
    if aiStrict == StrictnessLenient
        return 30.0
    elseif aiStrict == StrictnessStandard
        return 20.0
    endif
    return 10.0
EndFunction

Int Function StandardStrictness()
    return StrictnessStandard
EndFunction

Float Function DirectiveHoldSeconds(Int aiDirective)
    if aiDirective == DirectiveStillness
        return 20.0
    elseif aiDirective == DirectiveKneel
        return 15.0
    elseif aiDirective == DirectiveComposure
        return 60.0
    elseif aiDirective == DirectiveConfine
        return 90.0
    elseif aiDirective == DirectiveAttention
        return 10.0
    endif
    return PetTimeoutSeconds
EndFunction

Float Function DirectiveGraceSeconds(Int aiDirective)
    if aiDirective == DirectiveAttention
        return 20.0
    endif
    return 30.0
EndFunction

String Function DirectiveName(Int aiDirective)
    if aiDirective == DirectiveStillness
        return "Stillness"
    elseif aiDirective == DirectiveKneel
        return "Kneel"
    elseif aiDirective == DirectiveComposure
        return "Composure"
    elseif aiDirective == DirectiveConfine
        return "Confine"
    elseif aiDirective == DirectiveAttention
        return "Attention"
    elseif aiDirective == DirectivePet
        return "Pet"
    endif
    return "None"
EndFunction

String Function DirectiveInstruction(Int aiDirective)
    if aiDirective == DirectiveStillness
        return "remain still."
    elseif aiDirective == DirectiveKneel
        return "kneel."
    elseif aiDirective == DirectiveComposure
        return "do not run."
    elseif aiDirective == DirectiveConfine
        return "stay in this room."
    elseif aiDirective == DirectiveAttention
        return "stand still and attend."
    endif
    return "obey."
EndFunction

String Function StrictnessName(Int aiStrict)
    if aiStrict == StrictnessLenient
        return "Lenient"
    elseif aiStrict == StrictnessStandard
        return "Standard"
    elseif aiStrict == StrictnessStrict
        return "Strict"
    endif
    return "Merciless"
EndFunction

String Function ConfinementName(Int aiConfinement)
    if aiConfinement == ConfinementNone
        return "None"
    elseif aiConfinement == ConfinementFence
        return "Fence"
    elseif aiConfinement == ConfinementHold
        return "Hold"
    endif
    return "Cell"
EndFunction

String Function YesNo(Bool abValue)
    if abValue
        return "yes"
    endif
    return "no"
EndFunction

Float Function FormatDays(Float afDays)
    return Math.Floor(afDays * 10.0) / 10.0
EndFunction

Float Function Clamp(Float afValue, Float afMin, Float afMax)
    if afValue < afMin
        return afMin
    elseif afValue > afMax
        return afMax
    endif
    return afValue
EndFunction
