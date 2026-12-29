Scriptname GooBelt_AutonomousMasterScript extends Quest Conditional
{The player-only Autonomous Master contract (docs/spec/devices/autonomous-master.md). State lives in StorageUtil on the player;
 there are no script-level arrays. The implant's one-second ticker calls Tick().}

Armor Property ImplantRendered Auto
; Read by the implant Special menu's Set strength condition; the Master owns the strength during a contract.
Bool Property ActiveState Auto Conditional
Bool _ticking = False
Bool _completing = False
Armor Property BeltInventory Auto
Armor Property BeltRendered Auto
Armor Property PetSuitInventory Auto
Armor Property PetSuitRendered Auto
MiscObject Property Gold Auto
Activator Property PetMarkBase Auto
Message Property TermsMsg Auto
Message Property StrictnessMsg Auto
Message Property ConfinementMsg Auto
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

; Debug trigger actions queued by the MCM: 1 random, 2..7 the directives, 8 denial, 9 release, 10 cancel.
Int Property DebugActionRandom = 1 AutoReadOnly
Int Property DebugActionDenial = 8 AutoReadOnly
Int Property DebugActionRelease = 9 AutoReadOnly
Int Property DebugActionCancel = 10 AutoReadOnly
Int Property DebugActionEnd = 11 AutoReadOnly
Int Property DebugActionComplete = 12 AutoReadOnly

Float Property MaxSentenceDays = 30.0 AutoReadOnly
Float Property FavorPerDay = 50.0 AutoReadOnly
Float Property OrgasmFavorCost = 25.0 AutoReadOnly
; Completion gold: a UD GOLD+ set at the player's level (75 + 15 * level), plus a day rate, times RewardMult.
Float Property RewardBaseGold = 75.0 AutoReadOnly
Float Property RewardGoldPerLevel = 15.0 AutoReadOnly
Float Property RewardGoldPerDay = 100.0 AutoReadOnly
; Gear Favor is worth at most this share of the contract's rolled sentence, and never more than GearFavorMaxDays.
Float Property GearFavorSentenceShare = 0.5 AutoReadOnly
Float Property GearFavorMaxDays = 3.0 AutoReadOnly
; UD's device-locked event fills this list with every rendered device UD finishes setting up on the player; every fit waits on it.
String Property FitKey = "GooBelt.Autonomous.Fit" AutoReadOnly
String Property LockedEventName = "UDEvent_DeviceLocked" AutoReadOnly
; Wakes the background gear fitter (OnFitGearEvent). Papyrus runs a mod event handler on its own thread (reasoned, unverified in game).
String Property FitGearEventName = "GooBelt_AutonomousFitGear" AutoReadOnly
Float Property FenceRadius = 3000.0 AutoReadOnly
Float Property PetDistanceMin = 2400.0 AutoReadOnly
Float Property PetDistanceMax = 4000.0 AutoReadOnly
Float Property PetReachMin = 2000.0 AutoReadOnly
Float Property PetReachMax = 4800.0 AutoReadOnly
Float Property PetSuccessRadius = 150.0 AutoReadOnly
Float Property PetMarkScale = 2.5 AutoReadOnly
Float Property PetTimeoutSeconds = 180.0 AutoReadOnly
Int Property PetPlacementAttempts = 8 AutoReadOnly
Int Property PetFallbackAttempts = 4 AutoReadOnly
; Each punishment shock (ApplyDiscipline) also damages this share of the player's maximum Health, but never takes Health below
; the floor share, so a punishment cannot kill.
Float Property PunishmentHealthDamage = 0.15 AutoReadOnly
Float Property PunishmentHealthFloor = 0.10 AutoReadOnly

String Function K(String asName) Global
    return GooBelt_Utils.AutonomousKey(asName)
EndFunction

Keyword Function LocKeyword(Int aiId) Global
    return Game.GetFormFromFile(aiId, GooBelt_FormIds.SkyrimPlugin()) as Keyword
EndFunction

Bool Function IsActive()
    return StorageUtil.GetIntValue(Game.GetPlayer(), K("Active"), 0) == 1
EndFunction

Int Function PendingDebugAction() Global
    return StorageUtil.GetIntValue(Game.GetPlayer(), GooBelt_Utils.AutonomousKey("DebugAction"), 0)
EndFunction

; True while a directive, Pet linger, denial or paid release is running. The MCM uses it to label the debug
; task button In Progress instead of Trigger and to enable Cancel only when there is something to cancel.
Bool Function HasActiveEvent()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !IsActive()
        return False
    endif
    if StorageUtil.GetIntValue(loc_player, K("Directive"), DirectiveNone) != DirectiveNone         || StorageUtil.GetFloatValue(loc_player, K("PetLingerRemaining"), 0.0) > 0.0         || StorageUtil.GetIntValue(loc_player, K("DenialActive"), 0) == 1         || StorageUtil.GetIntValue(loc_player, K("ReleaseActive"), 0) == 1
        return True
    endif
    return False
EndFunction

Event OnInit()
    ActiveState = IsActive()
    RegisterUDEvents()
EndEvent

; Mod event registrations are not saved, so this runs on init and from OnLoadReset on every game load.
Function RegisterUDEvents()
    RegisterForModEvent(LockedEventName, "OnUDDeviceLocked")
    RegisterForModEvent(FitGearEventName, "OnFitGearEvent")
EndFunction

; UD sends this once a device is fully initialized, just before InitPostPost. Every fit waits on it (FitKey).
Event OnUDDeviceLocked(String asSource, Form akWearer, Form akInventory, Form akRendered)
    if akWearer == Game.GetPlayer() && akRendered as Armor
        StorageUtil.FormListAdd(self, FitKey, akRendered, False)
    endif
EndEvent

Armor Function ImplantInventoryForm() Global
    return Game.GetFormFromFile(GooBelt_FormIds.ImplantInventoryId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction

Bool Function ImplantRecoveryPending(Actor akPlayer)
    if !akPlayer
        return False
    endif
    if GooBelt_Utils.IsJailStripRecent(akPlayer)
        return True
    endif
    GooBelt_WardedMonitorScript loc_monitor = GooBelt_Utils.WardedMonitor()
    if loc_monitor && loc_monitor.IsRepairPending(akPlayer)
        return True
    endif
    Armor loc_inventory = ImplantInventoryForm()
    return loc_inventory && akPlayer.GetItemCount(loc_inventory) > 0
EndFunction

Bool Function IsCompleted()
    return StorageUtil.GetIntValue(Game.GetPlayer(), K("Completed"), 0) == 1
EndFunction

; The Steel pieces and dependencies are resolved at runtime as a style choice: it keeps the controller VMAD small and
; avoids a long property list. The Autonomous controller does not exist on main saves, so this is not a compatibility path.
Armor Function AutonomousBeltInventory() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousBeltInventoryId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousBeltRendered() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousBeltRenderedId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousPetSuitInventory() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousPetSuitInventoryId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousPetSuitRendered() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousPetSuitRenderedId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousBraInventory() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousBraInventoryId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousBraRendered() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousBraRenderedId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousCollarInventory() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousCollarInventoryId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousCollarRendered() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousCollarRenderedId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousArmCuffsInventory() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousArmCuffsInventoryId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousArmCuffsRendered() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousArmCuffsRenderedId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousLegCuffsInventory() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousLegCuffsInventoryId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousLegCuffsRendered() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousLegCuffsRenderedId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousGenitalPiercingInventory() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousGenitalPiercingInventoryId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousGenitalPiercingRendered() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousGenitalPiercingRenderedId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousNipplePiercingInventory() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousNipplePiercingInventoryId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousNipplePiercingRendered() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousNipplePiercingRenderedId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousPlugVaginalInventory() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousPlugVaginalInventoryId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousPlugVaginalRendered() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousPlugVaginalRenderedId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousPlugAnalInventory() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousPlugAnalInventoryId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction
Armor Function AutonomousPlugAnalRendered() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousPlugAnalRenderedId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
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
    return GooBelt_Utils.RegisteredDevice(GooBelt_Utils.UdMain(), Game.GetPlayer(), ImplantRendered) as GooBelt_ImplantRenderScript
EndFunction

GooBelt_AutonomousBeltRenderScript Function WornBelt()
    ; A belt left over from a completed contract must not drive a new No-belt contract.
    if !IsActive()
        return None
    endif
    return GooBelt_Utils.RegisteredDevice(GooBelt_Utils.UdMain(), Game.GetPlayer(), BeltRendered) as GooBelt_AutonomousBeltRenderScript
EndFunction

; The live UD device of one worn Autonomous plug or piercing, or None. RegisteredDevice avoids UD's error log for a device it has
; not set up yet, and an entry UD marked unlocked or removed is a leftover that a later re-lock sits behind (see
; GooBelt_Utils.FinishUDRemoval).
UD_CustomDevice_RenderScript Function LiveAutonomousDevice(Armor akRendered)
    if !IsActive()
        return None
    endif
    UD_CustomDevice_RenderScript loc_device = GooBelt_Utils.RegisteredDevice(GooBelt_Utils.UdMain(), Game.GetPlayer(), akRendered)
    if !loc_device || loc_device.IsUnlocked || loc_device._isRemoved
        return None
    endif
    return loc_device
EndFunction

GooBelt_AutonomousPlugRenderScript Function WornVaginalPlug()
    return LiveAutonomousDevice(AutonomousPlugVaginalRendered()) as GooBelt_AutonomousPlugRenderScript
EndFunction

GooBelt_AutonomousPlugRenderScript Function WornAnalPlug()
    return LiveAutonomousDevice(AutonomousPlugAnalRendered()) as GooBelt_AutonomousPlugRenderScript
EndFunction

GooBelt_AutonomousPiercingRenderScript Function WornGenitalPiercing()
    return LiveAutonomousDevice(AutonomousGenitalPiercingRendered()) as GooBelt_AutonomousPiercingRenderScript
EndFunction

GooBelt_AutonomousPiercingRenderScript Function WornNipplePiercings()
    return LiveAutonomousDevice(AutonomousNipplePiercingRendered()) as GooBelt_AutonomousPiercingRenderScript
EndFunction

; Keeps every worn Autonomous plug and piercing vibrating at aiStrength (0 stops them). False when none is worn, so the caller can
; fall back to the implant.
Bool Function VibrateAutonomousDevices(Int aiStrength)
    Bool loc_any = False
    GooBelt_AutonomousPlugRenderScript loc_vaginal = WornVaginalPlug()
    if loc_vaginal
        loc_vaginal.AutonomousVibrate(aiStrength)
        loc_any = True
    endif
    GooBelt_AutonomousPlugRenderScript loc_anal = WornAnalPlug()
    if loc_anal
        loc_anal.AutonomousVibrate(aiStrength)
        loc_any = True
    endif
    GooBelt_AutonomousPiercingRenderScript loc_genital = WornGenitalPiercing()
    if loc_genital
        loc_genital.AutonomousVibrate(aiStrength)
        loc_any = True
    endif
    GooBelt_AutonomousPiercingRenderScript loc_nipples = WornNipplePiercings()
    if loc_nipples
        loc_nipples.AutonomousVibrate(aiStrength)
        loc_any = True
    endif
    return loc_any
EndFunction

; Sets both worn plugs to one inflation level (0-5). False when no plug is worn. abRaiseOnly leaves a plug already above aiLevel as it is.
Bool Function InflateAutonomousPlugs(Int aiLevel, Bool abRaiseOnly = False)
    Bool loc_any = False
    GooBelt_AutonomousPlugRenderScript loc_vaginal = WornVaginalPlug()
    if loc_vaginal
        loc_vaginal.SetInflationLevel(aiLevel, abRaiseOnly)
        loc_any = True
    endif
    GooBelt_AutonomousPlugRenderScript loc_anal = WornAnalPlug()
    if loc_anal
        loc_anal.SetInflationLevel(aiLevel, abRaiseOnly)
        loc_any = True
    endif
    return loc_any
EndFunction


; ---------------------------------------------------------------------------------------------------------------------
; Entry and options
; ---------------------------------------------------------------------------------------------------------------------

Function BeginContractFlow()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !ImplantWorn()
        Debug.Notification("The implant must be worn to contract with the Autonomous Master.")
        return
    endif
    if IsActive()
        OpenStatus()
        return
    endif
    if GearRemovalPending(loc_player)
        Debug.Notification("The Master's gear is still being removed.")
        return
    endif
    if IsBeltWorn(loc_player) && !GearWorn(BeltRendered)
        ; The Master seals its own belt; it cannot fit over another one. The Master's own belt left from a past contract is fine.
        Debug.Notification("Take off your chastity belt first; the Autonomous Master fits its own.")
        return
    endif
    if StorageUtil.GetIntValue(loc_player, K("Starting"), 0) == 1
        CleanStarting()
    endif
    StorageUtil.SetIntValue(loc_player, K("Starting"), 1)

    Int loc_early = -1
    Int loc_strict = -1
    Int loc_confine = -1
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
                loc_step = 4
            elseif loc_pick == 1
                loc_confine = ConfinementFence
                loc_step = 4
            elseif loc_pick == 2
                if loc_player.GetCurrentLocation()
                    loc_confine = ConfinementHold
                    loc_step = 4
                else
                    Debug.Notification("The Master needs a named hold for that confinement.")
                endif
            elseif loc_pick == 3
                Cell loc_cell = loc_player.GetParentCell()
                if loc_cell && loc_cell.IsInterior()
                    loc_confine = ConfinementCell
                    loc_step = 4
                else
                    Debug.Notification("Cell confinement needs an interior cell.")
                endif
            else
                loc_step = 1
            endif
        elseif loc_step == 4
            Debug.MessageBox(SummaryText(loc_early, loc_strict, loc_confine))
            Int loc_pick = ConfirmMsg.Show()
            if loc_pick == 0
                String loc_block = SealBlockReason(loc_player)
                if loc_block != ""
                    Debug.MessageBox(loc_block)
                    loc_cancel = True
                else
                    loc_sealed = StartContract(loc_early, loc_strict, loc_confine)
                    if !loc_sealed
                        loc_cancel = True
                    endif
                endif
            elseif loc_pick == 1
                loc_step = 2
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

; The status menu stays up: a Message box closes on every click, so it is shown again after each choice until Back. Returns True
; only when the contract was ended, which closes the whole menu chain.
Bool Function OpenStatus()
    if !IsActive()
        Debug.MessageBox(StatusText())
        return False
    endif
    Actor loc_player = Game.GetPlayer()
    Bool loc_early = StorageUtil.GetIntValue(loc_player, K("EarlyRelease"), 0) == 1
    Message loc_menu = StatusMsg
    if !loc_early
        loc_menu = Game.GetFormFromFile(GooBelt_FormIds.AutonomousStatusBackMsgId(), GooBelt_FormIds.GooBeltPlugin()) as Message
    endif
    if !loc_menu
        Debug.MessageBox(StatusText())
        return False
    endif
    while IsActive()
        Int loc_pick = loc_menu.Show(StorageUtil.GetFloatValue(loc_player, K("RemainingDays"), 0.0), \
            StorageUtil.GetFloatValue(loc_player, K("Favor"), 0.0))
        ; The back variant lacks the End contract button, so its buttons are one step earlier: map both to End 0, Spend 1, Gear 2.
        if !loc_early && loc_pick >= 0
            loc_pick += 1
        endif
        if loc_pick == 0
            Complete(True, False)
            return True
        elseif loc_pick == 1
            SpendFavor()
        elseif loc_pick == 2
            ManageAutonomousGear()
        else
            return False
        endif
    endwhile
    return False
EndFunction

String Function SummaryText(Int aiEarly, Int aiStrict, Int aiConfine)
    String loc_text = "The Autonomous Master's terms:\n"
    loc_text += "Early release:" + YesNo(aiEarly == 1) + "\n"
    loc_text += "Strictness:" + StrictnessName(aiStrict) + "\n"
    loc_text += "Confinement:" + ConfinementName(aiConfine) + "\n"
    return loc_text
EndFunction

String Function StatusText()
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return "The Autonomous Master is silent."
    endif
    if !IsActive()
        if IsCompleted()
            return "The Autonomous Master has released you."
        endif
        return "No contract is active."
    endif
    String loc_text = "Autonomous Master Contract\n"
    loc_text += "Strictness:" + StrictnessName(StorageUtil.GetIntValue(loc_player, K("Strictness"), 0)) + "\n"
    loc_text += "Confinement:" + ConfinementName(StorageUtil.GetIntValue(loc_player, K("Confinement"), 0)) + "\n"
    loc_text += "Remaining: " + FormatDays(StorageUtil.GetFloatValue(loc_player, K("RemainingDays"), 0.0)) + " days\n"
    loc_text += "Served: " + FormatDays(StorageUtil.GetFloatValue(loc_player, K("ServedDays"), 0.0)) + " days\n"
    loc_text += "Favor: " + RoundedFavor(StorageUtil.GetFloatValue(loc_player, K("Favor"), 0.0)) + "\n"
    loc_text += "Release credits: " + StorageUtil.GetIntValue(loc_player, K("ReleaseCredits"), 0) + "\n"
    loc_text += "Pet linger:" + LingerText(StorageUtil.GetFloatValue(loc_player, K("PetLingerRemaining"), 0.0)) + "\n"
    loc_text += "Denial:" + DenialStateText(loc_player) + "\n"
    loc_text += "Early release:" + YesNo(StorageUtil.GetIntValue(loc_player, K("EarlyRelease"), 0) == 1)
    return loc_text
EndFunction


; Display helpers: every literal a helper returns for the player starts with a space (the caller writes the
; label without a trailing space), so it can never equal a script identifier. Papyrus interns strings
; case-insensitively across scripts, so a bare "None" could show in another script's casing (AGENTS.md).
String Function LingerText(Float afSeconds)
    if afSeconds <= 0.0
        return " None"
    endif
    return " " + FormatDays(afSeconds / 60.0) + " min"
EndFunction

String Function DenialStateText(Actor akPlayer)
    if StorageUtil.GetIntValue(akPlayer, K("ReleaseActive"), 0) == 1
        return " Release"
    elseif StorageUtil.GetIntValue(akPlayer, K("DenialActive"), 0) == 1
        return " Denied; waiting for a blocked orgasm"
    endif
    return " None"
EndFunction

String Function ShortStatus()
    if !IsActive()
        return ""
    endif
    Actor loc_player = Game.GetPlayer()
    String loc_text = "AM: " + FormatDays(StorageUtil.GetFloatValue(loc_player, K("RemainingDays"), 0.0)) + " d"
    Int loc_directive = StorageUtil.GetIntValue(loc_player, K("Directive"), 0)
    if loc_directive == DirectivePet
        loc_text += " | Pet"
    elseif loc_directive > 0
        loc_text += " |" + DirectiveName(loc_directive)
    endif
    if StorageUtil.GetIntValue(loc_player, K("DenialActive"), 0) == 1
        loc_text += " | Denied"
    endif
    return loc_text
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Starting, completion and the reward
; ---------------------------------------------------------------------------------------------------------------------

; The seal pre-flight: a blocking device or combat refuses before any contract state changes. The entry flow shows
; this as a blocking popup and exits the menu chain, so a failed Seal never reopens the terms or confinement menus.
String Function SealBlockReason(Actor akPlayer)
    if !akPlayer || !ImplantWorn()
        return "The implant is not worn."
    endif
    if GearRemovalPending(akPlayer)
        return "The Master's gear is still being removed."
    endif
    if !CanFitBelt(akPlayer) && !GearWorn(BeltRendered)
        if akPlayer.IsInCombat()
            return "The Autonomous Master cannot seal a contract in combat."
        endif
        return "The Autonomous Master cannot fit its belt while another belt, plug or piercing is worn. Remove the blocking device first."
    endif
    return ""
EndFunction

Bool Function StartContract(Int aiEarly, Int aiStrict, Int aiConfine)
    Actor loc_player = Game.GetPlayer()
    String loc_block = SealBlockReason(loc_player)
    if loc_block != ""
        Debug.Trace("GooBelt Autonomous Master: contract seal blocked: " + loc_block)
        return False
    endif

    StorageUtil.SetIntValue(loc_player, K("Active"), 0)
    StorageUtil.SetIntValue(loc_player, K("StartFittedBelt"), 0)
    StorageUtil.SetIntValue(loc_player, K("EarlyRelease"), aiEarly)
    StorageUtil.SetIntValue(loc_player, K("Strictness"), aiStrict)
    StorageUtil.SetIntValue(loc_player, K("Confinement"), aiConfine)
    StorageUtil.SetIntValue(loc_player, K("Directive"), DirectiveNone)
    StorageUtil.SetIntValue(loc_player, K("DenialActive"), 0)
    StorageUtil.SetIntValue(loc_player, K("PreventOwned"), 0)
    StorageUtil.SetIntValue(loc_player, K("ReleaseCredits"), 0)
    StorageUtil.SetIntValue(loc_player, K("ReleasePaid"), 0)
    StorageUtil.SetIntValue(loc_player, K("ReleaseProgress"), 0)
    StorageUtil.SetIntValue(loc_player, K("RewardPending"), 0)
    StorageUtil.SetFloatValue(loc_player, K("ServedDays"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("Favor"), 0.0)
    Float loc_sentence = SentenceRoll(aiStrict)
    ; The rolled sentence caps what the Master's gear can pay out in Favor (GearFavorCap).
    StorageUtil.SetFloatValue(loc_player, K("SentenceDays"), loc_sentence)
    StorageUtil.SetFloatValue(loc_player, K("RemainingDays"), loc_sentence)
    StorageUtil.SetFloatValue(loc_player, K("NextIn"), NextDirectiveSeconds(aiStrict))
    StorageUtil.SetFloatValue(loc_player, K("NextDenial"), NextDenialSeconds())
    StorageUtil.SetFloatValue(loc_player, K("ConfinementGrace"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("ConfinementNext"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("PetRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("PetLingerRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("DenialRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("ReleaseRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("TeaseRemaining"), 0.0)
    StorageUtil.SetIntValue(loc_player, K("TeaseStrength"), 0)
    StorageUtil.SetFloatValue(loc_player, K("ShockCooldownRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("MandatoryGearRetryRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("LastTickReal"), Utility.GetCurrentRealTime())
    StorageUtil.SetFloatValue(loc_player, K("LastTickGame"), Utility.GetCurrentGameTime())
    StorageUtil.SetFloatValue(loc_player, K("StartX"), loc_player.GetPositionX())
    StorageUtil.SetFloatValue(loc_player, K("StartY"), loc_player.GetPositionY())
    StorageUtil.SetFloatValue(loc_player, K("StartZ"), loc_player.GetPositionZ())
    StorageUtil.SetFormValue(loc_player, K("StartLocation"), loc_player.GetCurrentLocation())
    StorageUtil.SetFormValue(loc_player, K("StartCell"), loc_player.GetParentCell())
    StorageUtil.SetFormValue(loc_player, K("PetMark"), None)
    StorageUtil.SetFormValue(loc_player, K("PetCell"), None)
    ClearPetMarkObjective()
    StorageUtil.SetFloatValue(loc_player, K("PetMarkX"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("PetMarkY"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("PetMarkZ"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("PetStartedReal"), 0.0)

    GooBelt_ImplantRenderScript loc_implant = WornImplant()
    if loc_implant
        loc_implant.SafeStop()
    endif

    Bool loc_hadBelt = GearWorn(BeltRendered)
    Bool loc_newGear = !loc_hadBelt || !GearWorn(AutonomousPlugVaginalRendered()) \
        || !GearWorn(AutonomousPlugAnalRendered()) || !GearWorn(AutonomousGenitalPiercingRendered())
    ResetGearFlags(loc_player)
    ClearGearFitState(loc_player)
    AwardKeptGear(loc_player)
    ; A pre-existing belt must survive a failed start; only a belt this start fitted is cleaned up.
    StorageUtil.SetIntValue(loc_player, K("StartFittedBelt"), (!loc_hadBelt) as Int)
    if !FitBelt(loc_player)
        CleanStarting()
        Debug.Notification("The Autonomous Master's belt would not settle; the contract was not sealed.")
        return False
    endif
    if !FitMandatoryGear(loc_player)
        CleanStarting()
        Debug.Notification("The Autonomous Master's plugs or piercing would not settle; the contract was not sealed.")
        return False
    endif

    CheckSteelSetFavor(loc_player)
    StorageUtil.SetIntValue(loc_player, K("Starting"), 0)
    StorageUtil.SetIntValue(loc_player, K("StartFittedBelt"), 0)
    StorageUtil.SetIntValue(loc_player, K("Completed"), 0)
    StorageUtil.SetIntValue(loc_player, K("Active"), 1)
    ActiveState = True
    if loc_newGear
        GooBelt_Utils.CastConjureEffect(loc_player)
    endif
    Debug.Notification("The Autonomous Master's terms are sealed.")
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
            GooBelt_Utils.DevicePollSeconds(), GooBelt_Utils.RemoveSettleSeconds(), "Autonomous start cleanup", True)
    endif
    StorageUtil.SetIntValue(loc_player, K("StartFittedBelt"), 0)
EndFunction

Function Complete(Bool abEarly, Bool abDebug)
    if _completing
        return
    endif
    _completing = True
    CompleteInternal(abEarly, abDebug)
    _completing = False
EndFunction

Function CompleteInternal(Bool abEarly, Bool abDebug)
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return
    endif
    StopAllEffects()
    RemovePetDevices()
    ClearGearFitState(loc_player)
    StorageUtil.SetIntValue(loc_player, K("Active"), 0)
    ActiveState = False
    StorageUtil.SetIntValue(loc_player, K("Completed"), 1)
    StorageUtil.SetIntValue(loc_player, K("DenialActive"), 0)
    StorageUtil.SetIntValue(loc_player, K("Directive"), DirectiveNone)
    UnwatchSprint(loc_player)
    StorageUtil.SetIntValue(loc_player, K("ReleaseCredits"), 0)
    StorageUtil.SetIntValue(loc_player, K("ReleasePaid"), 0)
    StorageUtil.SetIntValue(loc_player, K("ReleaseProgress"), 0)
    StorageUtil.SetIntValue(loc_player, K("PreventOwned"), 0)
    ; Favor only exists inside a contract.
    StorageUtil.SetFloatValue(loc_player, K("Favor"), 0.0)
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
        Debug.Notification("The Autonomous Master lets you go early.")
    else
        Debug.Notification("The Autonomous Master's contract is complete.")
    endif
EndFunction

Function EndDebug()
    if !IsActive()
        Debug.Notification("No Autonomous Master contract is active.")
        return
    endif
    Complete(False, True)
EndFunction

Function CompleteDebug()
    if !IsActive()
        Debug.Notification("No Autonomous Master contract is active.")
        return
    endif
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return
    endif
    ; Mimic a natural completion: the unserved remainder counts as served, so the debug button pays the full formula.
    Float loc_remaining = StorageUtil.GetFloatValue(loc_player, K("RemainingDays"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("ServedDays"), StorageUtil.GetFloatValue(loc_player, K("ServedDays"), 0.0) + loc_remaining)
    StorageUtil.SetFloatValue(loc_player, K("RemainingDays"), 0.0)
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
    ; The gold MiscObject is a VMAD property, but a controller instance created before 0.3.200 never picked it up
    ; (AGENTS.md saved-property gotcha), so fall back to the skyrim.esm form the same way GoldCount does.
    Form loc_gold = Gold
    if !loc_gold
        loc_gold = Game.GetFormFromFile(0x0000000F, GooBelt_FormIds.SkyrimPlugin())
    endif
    if !loc_gold
        return
    endif
    StorageUtil.SetIntValue(loc_player, K("RewardPending"), 0)
    Float loc_served = StorageUtil.GetFloatValue(loc_player, K("ServedDays"), 0.0)
    if loc_served < 0.1
        return
    endif
    Int loc_strict = StorageUtil.GetIntValue(loc_player, K("Strictness"), StrictnessStandard)
    Float loc_mult = RewardMult(loc_strict)
    Float loc_level = loc_player.GetLevel() as Float
    Float loc_reward = (RewardBaseGold + RewardGoldPerLevel * loc_level + RewardGoldPerDay * loc_served) * loc_mult
    Int loc_amount = (Math.Floor(loc_reward + 0.5) as Int)
    if loc_amount <= 0
        return
    endif
    loc_player.AddItem(loc_gold, loc_amount, True)
    Debug.Notification("The Autonomous Master pays you " + loc_amount + " Septims.")
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Tick and service
; ---------------------------------------------------------------------------------------------------------------------

Function Tick()
    if _ticking || _completing
        return
    endif
    _ticking = True
    TickInternal()
    _ticking = False
EndFunction

Function TickInternal()
    ; Pay a reward deferred by the menu/death guard even after the contract has gone inactive.
    TryReward()
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        ActiveState = False
        return
    endif
    ; A Pet suit left behind without an active Pet task or linger is orphaned (e.g. a failed linger removal or an old
    ; save): strip it here so the one-second ticker heals the save. During a live Pet the directive is still Pet.
    CleanupOrphanPetSuit(loc_player)
    if !IsActive()
        ActiveState = False
        return
    endif
    ActiveState = True
    if !ImplantWorn()
        if ImplantRecoveryPending(loc_player)
            return
        endif
        Complete(False, True)
        return
    endif
    GooBelt_Utils.CleanupDuplicateUdDevices(loc_player, ImplantInventoryForm())

    Float loc_nowReal = Utility.GetCurrentRealTime()
    Float loc_nowGame = Utility.GetCurrentGameTime()
    Float loc_lastReal = StorageUtil.GetFloatValue(loc_player, K("LastTickReal"), loc_nowReal)
    Float loc_lastGame = StorageUtil.GetFloatValue(loc_player, K("LastTickGame"), loc_nowGame)
    StorageUtil.SetFloatValue(loc_player, K("LastTickReal"), loc_nowReal)
    StorageUtil.SetFloatValue(loc_player, K("LastTickGame"), loc_nowGame)

    if loc_nowReal < loc_lastReal || loc_nowGame < loc_lastGame
        OnLoadReset()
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

    ManageOrgasmControl(loc_player, loc_realDelta)

    Float loc_gearRetry = StorageUtil.GetFloatValue(loc_player, K("MandatoryGearRetryRemaining"), 0.0)
    if loc_gearRetry > 0.0
        loc_gearRetry -= loc_realDelta
        if loc_gearRetry < 0.0
            loc_gearRetry = 0.0
        endif
        StorageUtil.SetFloatValue(loc_player, K("MandatoryGearRetryRemaining"), loc_gearRetry)
    endif
    if loc_gearRetry <= 0.0 && GearWorn(BeltRendered) && (!GearWorn(AutonomousPlugVaginalRendered()) \
        || !GearWorn(AutonomousPlugAnalRendered()) || !GearWorn(AutonomousGenitalPiercingRendered()))
        if !FitMandatoryGear(loc_player)
            StorageUtil.SetFloatValue(loc_player, K("MandatoryGearRetryRemaining"), 10.0)
        endif
    endif

    ; Counted service time: only while the player is actually playing.
    StorageUtil.SetFloatValue(loc_player, K("ServedDays"), StorageUtil.GetFloatValue(loc_player, K("ServedDays"), 0.0) + loc_gameDelta)
    StorageUtil.SetFloatValue(loc_player, K("RemainingDays"), StorageUtil.GetFloatValue(loc_player, K("RemainingDays"), 0.0) - loc_gameDelta)
    if StorageUtil.GetFloatValue(loc_player, K("RemainingDays"), 0.0) <= 0.0
        Complete(False, False)
        return
    endif
    TryReward()

    ProcessDebugAction(loc_player)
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

; While the belt is worn the contract owns the orgasm lock: prevention stays on outside a granted release and the
; Master shocks high progress instead of penalizing the player. OSL Aroused and foreign vibrators therefore cannot finish.
Function ManageOrgasmControl(Actor akPlayer, Float afRealDelta)
    if !akPlayer || !IsActive()
        return
    endif
    Bool loc_release = StorageUtil.GetIntValue(akPlayer, K("ReleaseActive"), 0) == 1
    if loc_release
        return
    endif
    if !GearWorn(BeltRendered)
        return
    endif
    ReassertPrevention(akPlayer)
    Float loc_cooldown = StorageUtil.GetFloatValue(akPlayer, K("ShockCooldownRemaining"), 0.0)
    if loc_cooldown > 0.0
        loc_cooldown -= afRealDelta
        if loc_cooldown < 0.0
            loc_cooldown = 0.0
        endif
        StorageUtil.SetFloatValue(akPlayer, K("ShockCooldownRemaining"), loc_cooldown)
    endif
    Float loc_progress = OrgasmSystem.GetOrgasmProgress(akPlayer, 1)
    if loc_progress >= 0.85 && loc_cooldown <= 0.0
        GooBelt_ImplantRenderScript loc_implant = WornImplant()
        if loc_implant
            loc_implant.AutonomousShock()
        else
            GooBelt_AutonomousBeltRenderScript loc_belt = WornBelt()
            if loc_belt
                loc_belt.PlugShock()
            endif
        endif
        StorageUtil.SetFloatValue(akPlayer, K("ShockCooldownRemaining"), 3.0)
    endif
EndFunction

Function OnLoadReset()
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return
    endif
    RegisterUDEvents()
    ; A load loses any in-flight fit thread, so drop the queue and the hidden-button state instead of resuming it.
    ClearGearFitState(loc_player)
    TryReward()
    StorageUtil.SetFloatValue(loc_player, K("ShockCooldownRemaining"), 0.0)
    ; A queued debug trigger is a menu-session convenience; never replay it after a load.
    StorageUtil.SetIntValue(loc_player, K("DebugAction"), 0)
    _ticking = False
    _completing = False
    ; Real time restarts each session, so drop any running tease/release and keep only the remaining durations.
    if IsActive()
        StopTease(loc_player)
    endif
    if IsActive()
        Bool loc_prevention = StorageUtil.GetIntValue(loc_player, K("DenialActive"), 0) == 1 \
            || StorageUtil.GetIntValue(loc_player, K("ReleaseActive"), 0) == 1
        StorageUtil.SetIntValue(loc_player, K("ReleaseActive"), 0)
        StorageUtil.SetIntValue(loc_player, K("ReleasePaid"), 0)
        StorageUtil.SetFloatValue(loc_player, K("ReleaseRemaining"), 0.0)
        if loc_prevention && StorageUtil.GetIntValue(loc_player, K("PreventOwned"), 0) == 1
            ReassertPrevention(loc_player)
        endif
    endif
    ActiveState = IsActive()
    if IsActive() && StorageUtil.GetIntValue(loc_player, K("Directive"), DirectiveNone) == DirectiveComposure
        WatchSprint(loc_player)
    endif
    if StorageUtil.GetIntValue(loc_player, K("Starting"), 0) == 1
        CleanStarting()
    endif
    if IsActive() && !ImplantWorn()
        if !ImplantRecoveryPending(loc_player)
            Complete(False, True)
        endif
    endif
    GooBelt_Utils.CleanupDuplicateUdDevices(loc_player, ImplantInventoryForm())
    RefreshPetMarkObjective()
EndFunction

; Favor only accumulates; the player spends it from the status menu (SpendFavor).
Function AddFavor(Actor akPlayer, Float afAmount)
    StorageUtil.SetFloatValue(akPlayer, K("Favor"), StorageUtil.GetFloatValue(akPlayer, K("Favor"), 0.0) + afAmount)
EndFunction

; A failure takes Favor. It may go below 0: a negative balance blocks spending (both purchases need Favor >= their cost) and
; later Favor adds on top of it.
Function RemoveFavor(Actor akPlayer, Float afAmount)
    StorageUtil.SetFloatValue(akPlayer, K("Favor"), StorageUtil.GetFloatValue(akPlayer, K("Favor"), 0.0) - afAmount)
EndFunction

; Rounds to the nearest whole number, halves away from zero, so a negative Favor shows as its true value (Math.Floor would
; round -0.5 down to -1).
Int Function RoundedFavor(Float afFavor)
    if afFavor < 0.0
        return -(Math.Floor(-afFavor + 0.5) as Int)
    endif
    return Math.Floor(afFavor + 0.5) as Int
EndFunction

; The most Favor the Master's gear can pay in one contract: min(half the rolled sentence, GearFavorMaxDays) days' worth.
Float Function GearFavorCap()
    Float loc_sentence = StorageUtil.GetFloatValue(Game.GetPlayer(), K("SentenceDays"), 0.0)
    ; Papyrus has no Math.Min.
    Float loc_days = GearFavorSentenceShare * loc_sentence
    if loc_days > GearFavorMaxDays
        loc_days = GearFavorMaxDays
    endif
    return FavorPerDay * loc_days
EndFunction

; A piece's share of the cap; the weights (bra 12, collar 6, arm cuffs 6, leg cuffs 6, full set 10) total 40, so every piece
; together pays exactly the cap. The belt is mandatory and pays nothing.
Float Function GearFavorShare(Float afWeight)
    return GearFavorCap() * afWeight / 40.0
EndFunction

; Orgasm release: a paid one (ReleasePaid) never consumes a release credit.
Function BuyOrgasm(Actor akPlayer)
    if StorageUtil.GetIntValue(akPlayer, K("ReleaseActive"), 0) == 1
        Debug.Notification("You are already allowed to finish.")
        return
    endif
    if StorageUtil.GetIntValue(akPlayer, K("PreventOwned"), 0) != 1
        Debug.Notification("Nothing is stopping you right now.")
        return
    endif
    if StorageUtil.GetFloatValue(akPlayer, K("Favor"), 0.0) < OrgasmFavorCost
        Debug.Notification("You need " + (OrgasmFavorCost as Int) + " Favor to be allowed an orgasm.")
        return
    endif
    ; End a denial without EndDenial's random credit release; the player is paying for this one.
    if StorageUtil.GetIntValue(akPlayer, K("DenialActive"), 0) == 1
        StopTease(akPlayer)
        StorageUtil.SetIntValue(akPlayer, K("DenialActive"), 0)
        StorageUtil.SetFloatValue(akPlayer, K("DenialRemaining"), 0.0)
        StorageUtil.SetFloatValue(akPlayer, K("NextDenial"), NextDenialSeconds())
    endif
    StartRelease(akPlayer)
    if StorageUtil.GetIntValue(akPlayer, K("ReleaseActive"), 0) == 1
        StorageUtil.SetIntValue(akPlayer, K("ReleasePaid"), 1)
        StorageUtil.SetFloatValue(akPlayer, K("Favor"), StorageUtil.GetFloatValue(akPlayer, K("Favor"), 0.0) - OrgasmFavorCost)
    endif
EndFunction

Function RemoveDayForFavor(Actor akPlayer)
    Float loc_favor = StorageUtil.GetFloatValue(akPlayer, K("Favor"), 0.0)
    if loc_favor < FavorPerDay
        Debug.Notification("You need " + (FavorPerDay as Int) + " Favor to remove a day.")
        return
    endif
    StorageUtil.SetFloatValue(akPlayer, K("Favor"), loc_favor - FavorPerDay)
    Float loc_remaining = StorageUtil.GetFloatValue(akPlayer, K("RemainingDays"), 0.0)
    Float loc_removed = 1.0
    if loc_remaining < loc_removed
        loc_removed = loc_remaining
    endif
    ; The normal Tick completes the contract once this reaches 0. A bought day is served time for the completion reward.
    StorageUtil.SetFloatValue(akPlayer, K("RemainingDays"), Clamp(loc_remaining - 1.0, 0.0, MaxSentenceDays))
    StorageUtil.SetFloatValue(akPlayer, K("ServedDays"), StorageUtil.GetFloatValue(akPlayer, K("ServedDays"), 0.0) + loc_removed)
EndFunction

Function SpendFavor()
    Actor loc_player = Game.GetPlayer()
    Message loc_msg = Game.GetFormFromFile(GooBelt_FormIds.AutonomousSpendMsgId(), GooBelt_FormIds.GooBeltPlugin()) as Message
    if !loc_player || !loc_msg
        return
    endif
    while IsActive()
        Int loc_pick = loc_msg.Show(StorageUtil.GetFloatValue(loc_player, K("Favor"), 0.0), \
            StorageUtil.GetFloatValue(loc_player, K("RemainingDays"), 0.0))
        if loc_pick == 0
            RemoveDayForFavor(loc_player)
        elseif loc_pick == 1
            BuyOrgasm(loc_player)
        else
            return
        endif
    endwhile
EndFunction

; Confinement extends the sentence but never past MaxSentenceDays (directive and Pet failures take Favor instead, see RemoveFavor).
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
    if loc_directive == DirectivePet && InDanger(akPlayer)
        AbortPet(akPlayer, False, "aborted: danger")
        return
    endif
    if InDanger(akPlayer)
        return
    endif

    Float loc_grace = StorageUtil.GetFloatValue(akPlayer, K("DirectiveStartGrace"), 0.0)
    if loc_grace > 0.0
        StorageUtil.SetFloatValue(akPlayer, K("DirectiveStartGrace"), loc_grace - afRealDelta)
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

    if loc_directive == DirectiveComposure && akPlayer.IsSprinting()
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
    StartDirectiveKind(akPlayer, loc_pick)
EndFunction

; Sets up an already-chosen directive. False only for a Pet task StartPet refused; every bail-out there has already
; reset the directive and the retry delay, and announcing a cancelled task would mislead the player.
Bool Function StartDirectiveKind(Actor akPlayer, Int aiDirective)
    StorageUtil.SetIntValue(akPlayer, K("Directive"), aiDirective)
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveProgress"), 0.0)
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveX"), akPlayer.GetPositionX())
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveY"), akPlayer.GetPositionY())
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveZ"), akPlayer.GetPositionZ())
    StorageUtil.SetFormValue(akPlayer, K("DirectiveCell"), akPlayer.GetParentCell())
    Float loc_hold = DirectiveHoldSeconds(aiDirective)
    Float loc_deadline = loc_hold + DirectiveGraceSeconds(aiDirective)
    if aiDirective == DirectiveAttention
        loc_deadline = 30.0
    endif
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveDeadline"), loc_deadline)
    if aiDirective == DirectivePet && !StartPet(akPlayer)
        return False
    endif
    Debug.MessageBox("The Autonomous Master: " + DirectiveInstruction(aiDirective))
    if aiDirective == DirectivePet
        ; The clock starts after the instruction popup, so the full three minutes are available to walk.
        StorageUtil.SetFloatValue(akPlayer, K("PetRemaining"), PetTimeoutSeconds)
        StorageUtil.SetFloatValue(akPlayer, K("PetStartedReal"), Utility.GetCurrentRealTime())
        Debug.Trace("GooBelt Autonomous Master: Pet started with " + PetTimeoutSeconds + " s, mark distance " + PetDistance(akPlayer))
    endif
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveStartGrace"), 5.0)
    if aiDirective == DirectiveComposure
        WatchSprint(akPlayer)
    endif
    return True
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
    UnwatchSprint(akPlayer)
    StorageUtil.SetFloatValue(akPlayer, K("NextIn"), NextDirectiveSeconds(loc_strict))
    TeasePulse(akPlayer)
    Debug.Notification("The Master is pleased.")
EndFunction

Function FailDirective(Actor akPlayer)
    Int loc_strict = StorageUtil.GetIntValue(akPlayer, K("Strictness"), StandardStrictness())
    RemoveFavor(akPlayer, FavorPerDay * FailureFavorDays(loc_strict))
    ApplyDiscipline(loc_strict, 0)
    StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
    UnwatchSprint(akPlayer)
    StorageUtil.SetFloatValue(akPlayer, K("NextIn"), NextDirectiveSeconds(loc_strict))
    Debug.Notification("The Master is displeased.")
EndFunction

; Composure fails on the sprint itself: the one-second tick can miss a sprint between samples, so the directive listens for
; the player's SprintStart behavior event while it runs (the event name is the vanilla behavior event; reasoned, unverified
; in game). Animation-event registrations do not survive a load, so OnLoadReset registers again.
Function WatchSprint(Actor akPlayer)
    RegisterForAnimationEvent(akPlayer, "SprintStart")
EndFunction

Function UnwatchSprint(Actor akPlayer)
    UnregisterForAnimationEvent(akPlayer, "SprintStart")
EndFunction

Event OnAnimationEvent(ObjectReference akSource, String asEventName)
    Actor loc_player = Game.GetPlayer()
    if akSource != loc_player || asEventName != "SprintStart"
        return
    endif
    if !IsActive() || StorageUtil.GetIntValue(loc_player, K("Directive"), DirectiveNone) != DirectiveComposure
        ; The directive ended some other way (abort, danger pause, contract end): stop listening.
        UnwatchSprint(loc_player)
        return
    endif
    if StorageUtil.GetFloatValue(loc_player, K("DirectiveStartGrace"), 0.0) > 0.0 || InDanger(loc_player)
        return
    endif
    FailDirective(loc_player)
EndEvent

; ---------------------------------------------------------------------------------------------------------------------
; Debug triggers (MCM only)
; ---------------------------------------------------------------------------------------------------------------------

; The MCM queues an action instead of starting a task itself: its menu thread must not run blocking fits or show task
; popups. The one-second ticker runs the queued action after the MCM closes. Menu index 0..8 -> action index + 1.
Function QueueDebugTask(Int aiMenuIndex)
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !IsActive() || aiMenuIndex < 0 || aiMenuIndex > 8
        return
    endif
    StorageUtil.SetIntValue(loc_player, K("DebugAction"), aiMenuIndex + 1)
EndFunction

Function QueueDebugCancel()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !IsActive()
        return
    endif
    StorageUtil.SetIntValue(loc_player, K("DebugAction"), DebugActionCancel)
EndFunction

Function QueueDebugEnd()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !IsActive()
        return
    endif
    StorageUtil.SetIntValue(loc_player, K("DebugAction"), DebugActionEnd)
EndFunction

Function QueueDebugComplete()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !IsActive()
        return
    endif
    StorageUtil.SetIntValue(loc_player, K("DebugAction"), DebugActionComplete)
EndFunction

; Ends whatever the contract is currently running without a Favor penalty, a credit spend or a Pet linger. The next
; automatic task and denial are pushed out to their normal intervals so a cancelled event does not immediately refire.
Function DebugCancelCurrentTask(Actor akPlayer)
    Int loc_strict = StorageUtil.GetIntValue(akPlayer, K("Strictness"), StandardStrictness())
    if StorageUtil.GetIntValue(akPlayer, K("Directive"), DirectiveNone) == DirectivePet
        AbortPet(akPlayer, False, "cancelled by debug")
    endif
    if StorageUtil.GetFloatValue(akPlayer, K("PetLingerRemaining"), 0.0) > 0.0
        CleanPet(akPlayer)
    endif
    UnwatchSprint(akPlayer)
    StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveProgress"), 0.0)
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveDeadline"), 0.0)
    StorageUtil.SetFloatValue(akPlayer, K("DirectiveStartGrace"), 0.0)
    StopTease(akPlayer)
    StorageUtil.SetIntValue(akPlayer, K("DenialActive"), 0)
    StorageUtil.SetIntValue(akPlayer, K("ReleaseActive"), 0)
    StorageUtil.SetIntValue(akPlayer, K("ReleasePaid"), 0)
    StorageUtil.SetFloatValue(akPlayer, K("DenialRemaining"), 0.0)
    StorageUtil.SetFloatValue(akPlayer, K("ReleaseRemaining"), 0.0)
    StorageUtil.SetFloatValue(akPlayer, K("NextIn"), NextDirectiveSeconds(loc_strict))
    StorageUtil.SetFloatValue(akPlayer, K("NextDenial"), NextDenialSeconds())
EndFunction

; A debug release is free: ReleasePaid keeps a granted orgasm from consuming an earned release credit.
Function StartDebugRelease(Actor akPlayer)
    if StorageUtil.GetIntValue(akPlayer, K("DenialActive"), 0) == 1
        StopTease(akPlayer)
        StorageUtil.SetIntValue(akPlayer, K("DenialActive"), 0)
        StorageUtil.SetFloatValue(akPlayer, K("DenialRemaining"), 0.0)
        StorageUtil.SetFloatValue(akPlayer, K("NextDenial"), NextDenialSeconds())
    endif
    ReassertPrevention(akPlayer)
    StartRelease(akPlayer)
    if StorageUtil.GetIntValue(akPlayer, K("ReleaseActive"), 0) == 1
        StorageUtil.SetIntValue(akPlayer, K("ReleasePaid"), 1)
    endif
EndFunction

Function ProcessDebugAction(Actor akPlayer)
    Int loc_action = StorageUtil.GetIntValue(akPlayer, K("DebugAction"), 0)
    if loc_action == 0
        return
    endif
    StorageUtil.SetIntValue(akPlayer, K("DebugAction"), 0)
    if !akPlayer || !IsActive()
        return
    endif
    if loc_action == DebugActionCancel
        DebugCancelCurrentTask(akPlayer)
        return
    endif
    if loc_action == DebugActionEnd
        EndDebug()
        return
    endif
    if loc_action == DebugActionComplete
        CompleteDebug()
        return
    endif
    ; Refuse before cancelling: a rejected trigger must leave the current event alone.
    if InDanger(akPlayer) && loc_action != DebugActionRelease
        if loc_action == DebugActionDenial
            Debug.Notification("The Master cannot deny you here.")
        else
            Debug.Notification("The Master cannot set a task here.")
        endif
        return
    endif
    ; Confine needs an interior cell, same as the random picker; refuse before cancelling the current event.
    if loc_action >= 2 && loc_action <= 7 && loc_action - 1 == DirectiveConfine
        Cell loc_cell = akPlayer.GetParentCell()
        if !loc_cell || !loc_cell.IsInterior()
            Debug.Notification("The Master cannot confine you here.")
            return
        endif
    endif
    ; Pet has its own pre-start conflicts; report them and leave the current event alone.
    if loc_action >= 2 && loc_action <= 7 && loc_action - 1 == DirectivePet
        String loc_petReason = PetBlockReason(akPlayer)
        if loc_petReason != ""
            Debug.Notification("The Master cannot start a pet task: " + loc_petReason + ".")
            return
        endif
    endif
    DebugCancelCurrentTask(akPlayer)
    if loc_action == DebugActionDenial
        StartDenial(akPlayer)
    elseif loc_action == DebugActionRelease
        StartDebugRelease(akPlayer)
    elseif loc_action == DebugActionRandom
        StartDirective(akPlayer)
    elseif loc_action >= 2 && loc_action <= 7
        if !StartDirectiveKind(akPlayer, loc_action - 1) && loc_action - 1 == DirectivePet
            Debug.Notification("The Master could not set up the pet task; see the log.")
        endif
    endif
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Denial and earned releases
; ---------------------------------------------------------------------------------------------------------------------

Function TickDenial(Actor akPlayer, Float afRealDelta)
    if StorageUtil.GetFloatValue(akPlayer, K("PetLingerRemaining"), 0.0) > 0.0
        if TeaseRunning(akPlayer)
            StopTease(akPlayer)
        endif
        return
    endif
    if StorageUtil.GetIntValue(akPlayer, K("Directive"), DirectiveNone) != DirectiveNone
        if TeaseRunning(akPlayer)
            StopTease(akPlayer)
        endif
        return
    endif
    if StorageUtil.GetIntValue(akPlayer, K("ReleaseActive"), 0) == 1
        UpdateRelease(akPlayer, afRealDelta)
        return
    endif
    if StorageUtil.GetIntValue(akPlayer, K("DenialActive"), 0) == 1
        if InDanger(akPlayer)
            if TeaseRunning(akPlayer)
                StopTease(akPlayer)
            endif
            return
        endif
        ReassertPrevention(akPlayer)
        Float loc_capacity = StorageUtil.GetFloatValue(akPlayer, K("DenialCapacity"), 100.0)
        if loc_capacity <= 0.0
            loc_capacity = 100.0
        endif
        Float loc_raw = OrgasmSystem.GetOrgasmProgress(akPlayer, 0)
        ; The session ends only after a prevented orgasm reaches the capacity. The start baseline prevents a save that
        ; was already near the edge from ending it instantly.
        if loc_raw >= loc_capacity * 0.999 && loc_raw > StorageUtil.GetFloatValue(akPlayer, K("DenialStartProgress"), 0.0)
            StorageUtil.SetIntValue(akPlayer, K("DenialBlocked"), 1)
            Debug.Notification("The Autonomous Master blocks your orgasm.")
            EndDenial(akPlayer)
        elseif !TeaseRunning(akPlayer)
            TeasePulse(akPlayer)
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
    if StorageUtil.GetIntValue(akPlayer, K("PreventOwned"), 0) != 1
        ; Someone else owns the prevent-orgasm bit; do not pretend to deny while they hold it.
        StorageUtil.SetFloatValue(akPlayer, K("NextDenial"), NextDenialSeconds())
        return
    endif
    StorageUtil.SetIntValue(akPlayer, K("DenialActive"), 1)
    StorageUtil.SetIntValue(akPlayer, K("DenialBlocked"), 0)
    StorageUtil.SetFloatValue(akPlayer, K("DenialStartProgress"), OrgasmSystem.GetOrgasmProgress(akPlayer, 0))
    StorageUtil.SetFloatValue(akPlayer, K("DenialCapacity"), OrgasmSystem.GetOrgasmVariable(akPlayer, 5))
    StorageUtil.SetFloatValue(akPlayer, K("DenialRemaining"), 0.0)
    TeasePulse(akPlayer)
    Debug.Notification("The Autonomous Master denies you.")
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
    if StorageUtil.GetIntValue(akPlayer, K("PreventOwned"), 0) != 1
        return
    endif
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
        ; A release the player paid Favor for was never a credit.
        if StorageUtil.GetIntValue(akPlayer, K("ReleasePaid"), 0) == 0
            StorageUtil.SetIntValue(akPlayer, K("ReleaseCredits"), StorageUtil.GetIntValue(akPlayer, K("ReleaseCredits"), 0) - 1)
        endif
        StorageUtil.SetIntValue(akPlayer, K("ReleaseActive"), 0)
        StorageUtil.SetIntValue(akPlayer, K("ReleasePaid"), 0)
        StorageUtil.SetFloatValue(akPlayer, K("ReleaseRemaining"), 0.0)
        StopTease(akPlayer)
        ReassertPrevention(akPlayer)
    elseif loc_left <= 0.0
        StorageUtil.SetIntValue(akPlayer, K("ReleaseActive"), 0)
        StorageUtil.SetIntValue(akPlayer, K("ReleasePaid"), 0)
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
        StorageUtil.SetIntValue(akPlayer, K("PreventOwned"), 1)
    endif
    ; If the bit was already set by someone else, leave ownership at 0; the Master must not clear it.
EndFunction

; Clear the bit only when the Master set it. The implant's own flag can be reset by a recreated instance, so the
; direct OrgasmSystem clear is the authoritative one.
Function ClearPrevention(Actor akPlayer)
    if !akPlayer || StorageUtil.GetIntValue(akPlayer, K("PreventOwned"), 0) != 1
        return
    endif
    Int loc_flags = OrgasmSystem.GetOrgasmFlags(akPlayer)
    OrgasmSystem.SetOrgasmFlags(akPlayer, Math.LogicalAnd(loc_flags, Math.LogicalNot(0x1)))
    GooBelt_ImplantRenderScript loc_implant = WornImplant()
    if loc_implant
        loc_implant.AutonomousClearPreventOrgasm()
    endif
    StorageUtil.SetIntValue(akPlayer, K("PreventOwned"), 0)
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Physical tease through the belt or the implant
; ---------------------------------------------------------------------------------------------------------------------

Bool Function TeaseRunning(Actor akPlayer)
    return StorageUtil.GetFloatValue(akPlayer, K("TeaseRemaining"), 0.0) > 0.0
EndFunction

; The tease strength is remembered so each tick can renew the devices' lease (ServiceTease) and restart one whose loop was still
; winding down or that a jail re-fit replaced.
Function TeasePulse(Actor akPlayer)
    Int loc_strength = Utility.RandomInt(10, 85)
    StorageUtil.SetIntValue(akPlayer, K("TeaseStrength"), loc_strength)
    if VibrateAutonomousDevices(loc_strength)
        InflateAutonomousPlugs(Utility.RandomInt(1, 3), True)
    else
        GooBelt_ImplantRenderScript loc_implant = WornImplant()
        if loc_implant
            loc_implant.AutonomousVibrate(loc_strength)
        endif
    endif
    StorageUtil.SetFloatValue(akPlayer, K("TeaseRemaining"), 2.0)
EndFunction

Function TeaseHigh(Actor akPlayer)
    StorageUtil.SetIntValue(akPlayer, K("TeaseStrength"), 85)
    if VibrateAutonomousDevices(85)
        InflateAutonomousPlugs(5, True)
    else
        GooBelt_ImplantRenderScript loc_implant = WornImplant()
        if loc_implant
            loc_implant.AutonomousVibrate(85)
        endif
    endif
    StorageUtil.SetFloatValue(akPlayer, K("TeaseRemaining"), 20.0)
EndFunction

Function StopTease(Actor akPlayer)
    StorageUtil.SetIntValue(akPlayer, K("TeaseStrength"), 0)
    if VibrateAutonomousDevices(0)
        InflateAutonomousPlugs(0)
    else
        GooBelt_ImplantRenderScript loc_implant = WornImplant()
        if loc_implant
            loc_implant.AutonomousStopVibration()
        endif
    endif
    StorageUtil.SetFloatValue(akPlayer, K("TeaseRemaining"), 0.0)
EndFunction

; Renews the devices' vibration lease while a tease runs (see GooBelt_Utils.AutonomousVibrateDevice).
Function ServiceTease(Actor akPlayer)
    Int loc_strength = StorageUtil.GetIntValue(akPlayer, K("TeaseStrength"), 0)
    if loc_strength > 0
        VibrateAutonomousDevices(loc_strength)
    endif
EndFunction

String Function AfterglowKey() Global
    return "GooBelt.Autonomous.Afterglow"
EndFunction

Function TickTease(Actor akPlayer, Float afRealDelta)
    Float loc_left = StorageUtil.GetFloatValue(akPlayer, K("TeaseRemaining"), 0.0)
    if loc_left <= 0.0
        return
    endif
    loc_left -= afRealDelta
    if loc_left <= 0.0
        ; A denial session stays active with prevention held until the blocked-orgasm latch. Re-roll the pulse so the
        ; wearer does not keep one random strength for the whole session.
        if StorageUtil.GetIntValue(akPlayer, K("DenialActive"), 0) == 1
            TeasePulse(akPlayer)
        else
            StopTease(akPlayer)
        endif
    else
        StorageUtil.SetFloatValue(akPlayer, K("TeaseRemaining"), loc_left)
        ServiceTease(akPlayer)
    endif
EndFunction

; Skipped when the player is dead or bleeding out. The damage is min(15% of max Health, current Health - 10% of max Health), so
; Health stops at the floor; the maximum is current Health divided by GetActorValuePercentage (SKSE's GetActorValueMax is not in the pinned vanilla sources).
Function DamagePunishmentHealth(Actor akPlayer)
    if !akPlayer || akPlayer.IsDead() || akPlayer.IsBleedingOut()
        return
    endif
    Float loc_current = akPlayer.GetActorValue("Health")
    Float loc_percent = akPlayer.GetActorValuePercentage("Health")
    if loc_percent <= 0.0
        return
    endif
    Float loc_max = loc_current / loc_percent
    Float loc_amount = PunishmentHealthDamage * loc_max
    Float loc_room = loc_current - PunishmentHealthFloor * loc_max
    if loc_room < loc_amount
        loc_amount = loc_room
    endif
    if loc_amount > 0.0
        akPlayer.DamageActorValue("Health", loc_amount)
    endif
EndFunction

Function ApplyDiscipline(Int aiStrict, Int aiKind)
    Actor loc_player = Game.GetPlayer()
    GooBelt_AutonomousBeltRenderScript loc_belt = WornBelt()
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
            loc_implant.AutonomousShock()
        endif
        DamagePunishmentHealth(loc_player)
        loc_i += 1
    endwhile
    ; Inflation needs a worn Autonomous plug; without one the shocks still land.
    if loc_inflate
        InflateAutonomousPlugs(Utility.RandomInt(1, 3), True)
    endif
    if loc_player
        Debug.Notification("The Autonomous Master disciplines you.")
    endif
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Pet
; ---------------------------------------------------------------------------------------------------------------------

; The compass objective points at the placed mark so it remains findable around corners and behind terrain.
Function ShowPetMarkObjective(ObjectReference akMark)
    if !akMark
        return
    endif
    ReferenceAlias loc_alias = GetAlias(0) as ReferenceAlias
    if !loc_alias
        Debug.Trace("GooBelt Autonomous Master: Pet mark objective alias is missing")
        return
    endif
    loc_alias.ForceRefTo(akMark)
    SetObjectiveDisplayed(10, True)
EndFunction

Function ClearPetMarkObjective()
    ReferenceAlias loc_alias = GetAlias(0) as ReferenceAlias
    if loc_alias
        loc_alias.Clear()
    endif
    if IsObjectiveDisplayed(10)
        SetObjectiveDisplayed(10, False)
    endif
EndFunction

Function RefreshPetMarkObjective()
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return
    endif
    ObjectReference loc_mark = StorageUtil.GetFormValue(loc_player, K("PetMark")) as ObjectReference
    if StorageUtil.GetIntValue(loc_player, K("Directive"), DirectiveNone) == DirectivePet && loc_mark
        ShowPetMarkObjective(loc_mark)
    else
        ClearPetMarkObjective()
    endif
EndFunction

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

; The pet suit occupies the chest slot (46), so body suits and catsuits (body/forearm/calf slots) are compatible.
; Only real conflicts block Pet. Returns "" when Pet can start; every failure path in StartPet traces this reason.
String Function PetBlockReason(Actor akPlayer)
    if InDanger(akPlayer)
        return "you are in danger"
    endif
    if !IsSafePetLocation(akPlayer)
        return "this is not a safe place"
    endif
    if PetSuitRendered && akPlayer.GetItemCount(PetSuitRendered) > 0
        return "a pet suit is already present"
    endif
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if loc_libs && akPlayer.WornHasKeyword(loc_libs.zad_DeviousHeavyBondage)
        return "heavy bondage is worn"
    endif
    if PetSuitRendered
        Int loc_slot = PetSuitRendered.GetSlotMask()
        if loc_slot != 0 && akPlayer.GetWornForm(loc_slot)
            return "the pet suit's body slot is already in use"
        endif
    endif
    return ""
EndFunction

Bool Function CanStartPet(Actor akPlayer)
    return PetBlockReason(akPlayer) == ""
EndFunction

; Distance to the stored mark coordinates, not GetDistance(mark): a disabled or unloaded reference can report 0 and
; end the task immediately. The coordinates persist with the mark and survive reloads.
Float Function PetDistance(Actor akPlayer)
    if !akPlayer
        return 99999.0
    endif
    Float loc_dx = akPlayer.GetPositionX() - StorageUtil.GetFloatValue(akPlayer, K("PetMarkX"), 0.0)
    Float loc_dy = akPlayer.GetPositionY() - StorageUtil.GetFloatValue(akPlayer, K("PetMarkY"), 0.0)
    Float loc_dz = akPlayer.GetPositionZ() - StorageUtil.GetFloatValue(akPlayer, K("PetMarkZ"), 0.0)
    return Math.Sqrt(loc_dx * loc_dx + loc_dy * loc_dy + loc_dz * loc_dz)
EndFunction

; True only when the mark is placed and the suit is fitted; every False path has already reset the directive and logged why.
; The mark does not need line of sight: the pet suit's force-walk cap (DD NG Movement.afMaxSpeed, 20 units/s) shapes the
; crawl; the doubled 2,400-4,000 range falls back to shorter same-location rings when a city/interior is too small.
Bool Function StartPet(Actor akPlayer)
    if !CanStartPet(akPlayer)
        Debug.Trace("GooBelt Autonomous Master: Pet cancelled, " + PetBlockReason(akPlayer))
        StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
        StorageUtil.SetFloatValue(akPlayer, K("NextIn"), 15.0)
        return False
    endif
    if !PetMarkBase
        Debug.Trace("GooBelt Autonomous Master: Pet cancelled, PetMarkBase is not set")
        StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
        StorageUtil.SetFloatValue(akPlayer, K("NextIn"), 15.0)
        return False
    endif
    Bool loc_po3 = zadNativeFunctions.PluginInstalled(GooBelt_Utils.Po3PluginName())
    if !loc_po3
        Debug.Trace("GooBelt Autonomous Master: Pet mark not snapped to the navmesh; powerofthree's Papyrus Extender not loaded")
    endif
    Location loc_playerLocation = akPlayer.GetCurrentLocation()
    Cell loc_playerCell = akPlayer.GetParentCell()
    ObjectReference loc_mark = None
    Int loc_tier = 0
    Int loc_rejected = 0
    Float loc_requested = 0.0
    while loc_tier < 3 && !loc_mark
        Float loc_min = PetDistanceMin
        Float loc_max = PetDistanceMax
        Float loc_reachMin = PetReachMin
        Float loc_reachMax = PetReachMax
        Int loc_attemptLimit = PetPlacementAttempts
        if loc_tier == 1
            loc_min = 1800.0
            loc_max = 2400.0
            loc_reachMin = 1500.0
            loc_reachMax = 2800.0
            loc_attemptLimit = PetFallbackAttempts
        elseif loc_tier == 2
            loc_min = 1200.0
            loc_max = 1800.0
            loc_reachMin = 1000.0
            loc_reachMax = 2200.0
            loc_attemptLimit = PetFallbackAttempts
        endif
        if loc_tier > 0
            Debug.Trace("GooBelt Autonomous Master: Pet mark falling back to shorter range tier " + loc_tier)
        endif
        Int loc_attempt = 0
        while loc_attempt < loc_attemptLimit && !loc_mark
            ; A forward arc keeps the mark where the player is heading; the crawl is a real walk, not a step.
            Float loc_angle = akPlayer.GetAngleZ() + Utility.RandomFloat(-60.0, 60.0)
            Float loc_distance = Utility.RandomFloat(loc_min, loc_max)
            Float loc_x = akPlayer.GetPositionX() + Math.Sin(loc_angle) * loc_distance
            Float loc_y = akPlayer.GetPositionY() + Math.Cos(loc_angle) * loc_distance
            ObjectReference loc_candidate = akPlayer.PlaceAtMe(PetMarkBase, 1, True, False)
            if loc_candidate
                loc_candidate.SetPosition(loc_x, loc_y, akPlayer.GetPositionZ())
                loc_candidate.SetScale(PetMarkScale)
                Int loc_wait = 0
                while !loc_candidate.Is3DLoaded() && loc_wait < 10
                    Utility.Wait(0.1)
                    loc_wait += 1
                endwhile
                ; Put the mark on walkable ground when PO3 is available. Without it the forward-arc point is still used.
                if loc_po3
                    PO3_SKSEFunctions.MoveToNearestNavmeshLocation(loc_candidate)
                    Utility.Wait(0.1)
                endif
                Float loc_reach = akPlayer.GetDistance(loc_candidate)
                Location loc_markLocation = loc_candidate.GetCurrentLocation()
                ; The mark must be in the same safe location as the player: a forward arc can cross a city boundary
                ; in one exterior cell, and PetTaskSafe would then fail the walk once the player reached it.
                Bool loc_sameCell = loc_candidate.GetParentCell() == loc_playerCell
                Bool loc_sameLocation = loc_markLocation && loc_markLocation == loc_playerLocation
                if loc_sameCell && loc_sameLocation && loc_reach >= loc_reachMin && loc_reach <= loc_reachMax
                    loc_mark = loc_candidate
                    loc_requested = loc_distance
                else
                    loc_rejected += 1
                    String loc_reason = "reach"
                    if !loc_sameCell
                        loc_reason = "cell"
                    elseif !loc_sameLocation
                        loc_reason = "location"
                    endif
                    Debug.Trace("GooBelt Autonomous Master: Pet mark candidate rejected (" + loc_reason + ") reach " + loc_reach + " requested " + loc_distance)
                    loc_candidate.Disable()
                    loc_candidate.Delete()
                endif
            endif
            loc_attempt += 1
        endwhile
        loc_tier += 1
    endwhile
    if !loc_mark
        Debug.Trace("GooBelt Autonomous Master: Pet cancelled, no reachable mark placed in " + PetPlacementAttempts + " primary + " + (2 * PetFallbackAttempts) + " fallback attempts (" + loc_rejected + " rejected)")
        StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
        StorageUtil.SetFloatValue(akPlayer, K("NextIn"), 15.0)
        return False
    endif

    StorageUtil.SetFormValue(akPlayer, K("PetMark"), loc_mark)
    StorageUtil.SetFormValue(akPlayer, K("PetCell"), loc_playerCell)
    StorageUtil.SetFloatValue(akPlayer, K("PetMarkX"), loc_mark.GetPositionX())
    StorageUtil.SetFloatValue(akPlayer, K("PetMarkY"), loc_mark.GetPositionY())
    StorageUtil.SetFloatValue(akPlayer, K("PetMarkZ"), loc_mark.GetPositionZ())
    if !FitPetSuit(akPlayer)
        Debug.Trace("GooBelt Autonomous Master: Pet cancelled, the pet suit could not be fitted")
        CleanPet(akPlayer)
        StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
        StorageUtil.SetFloatValue(akPlayer, K("NextIn"), 15.0)
        return False
    endif
    ShowPetMarkObjective(loc_mark)
    GooBelt_Utils.CastConjureEffect(akPlayer)
    Debug.Trace("GooBelt Autonomous Master: Pet mark placed at " + loc_mark.GetPositionX() + ", " \
        + loc_mark.GetPositionY() + ", " + loc_mark.GetPositionZ() + " requested " + loc_requested \
        + " distance " + PetDistance(akPlayer) + " (rejected " + loc_rejected + ")")
    return True
EndFunction

Function UpdatePet(Actor akPlayer, Float afRealDelta)
    ; TickDirective handles danger before this function; a force-removed suit is the no-penalty abort here.
    if PetSuitRendered && akPlayer.GetItemCount(PetSuitRendered) == 0
        AbortPet(akPlayer, False, "ended: suit was removed")
        return
    endif
    if !PetTaskSafe(akPlayer)
        AbortPet(akPlayer, True, "failed: left the safe location or cell")
        return
    endif
    Float loc_remaining = StorageUtil.GetFloatValue(akPlayer, K("PetRemaining"), 0.0) - afRealDelta
    StorageUtil.SetFloatValue(akPlayer, K("PetRemaining"), loc_remaining)
    ObjectReference loc_mark = StorageUtil.GetFormValue(akPlayer, K("PetMark")) as ObjectReference
    if !loc_mark
        AbortPet(akPlayer, True, "failed: mark missing")
        return
    endif
    if PetDistance(akPlayer) <= PetSuccessRadius
        SucceedPet(akPlayer)
        return
    endif
    if loc_remaining <= 0.0
        AbortPet(akPlayer, True, "failed: time expired")
    endif
EndFunction

Function SucceedPet(Actor akPlayer)
    Float loc_elapsed = Utility.GetCurrentRealTime() - StorageUtil.GetFloatValue(akPlayer, K("PetStartedReal"), 0.0)
    Debug.Trace("GooBelt Autonomous Master: Pet succeeded (elapsed " + loc_elapsed + " s, remaining " \
        + StorageUtil.GetFloatValue(akPlayer, K("PetRemaining"), 0.0) + " s, distance " + PetDistance(akPlayer) + ")")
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
    TeasePulse(akPlayer)
    Debug.Notification("The Master is pleased.")
EndFunction

Function AbortPet(Actor akPlayer, Bool abLinger, String asReason = "ended")
    Float loc_elapsed = 0.0
    Float loc_started = StorageUtil.GetFloatValue(akPlayer, K("PetStartedReal"), 0.0)
    if loc_started > 0.0
        loc_elapsed = Utility.GetCurrentRealTime() - loc_started
    endif
    Debug.Trace("GooBelt Autonomous Master: Pet " + asReason + " (elapsed " + loc_elapsed + " s, remaining " \
        + StorageUtil.GetFloatValue(akPlayer, K("PetRemaining"), 0.0) + " s)")
    RemoveMark()
    if abLinger
        Int loc_strict = StorageUtil.GetIntValue(akPlayer, K("Strictness"), StandardStrictness())
        RemoveFavor(akPlayer, FavorPerDay * FailureFavorDays(loc_strict))
        ApplyDiscipline(loc_strict, 0)
        Float loc_minutes = GooBelt_Utils.ConfigFloat("AutonomousPetLingerMinutes", 3.0)
        StorageUtil.SetFloatValue(akPlayer, K("PetLingerRemaining"), loc_minutes * 60.0)
        StorageUtil.SetIntValue(akPlayer, K("Directive"), DirectiveNone)
        StorageUtil.SetFloatValue(akPlayer, K("NextIn"), NextDirectiveSeconds(loc_strict))
        if loc_minutes <= 0.0
            if !RemovePetSuit()
                StorageUtil.SetFloatValue(akPlayer, K("PetLingerRemaining"), 1.0)
            endif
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
        if RemovePetSuit()
            StorageUtil.SetFloatValue(akPlayer, K("PetLingerRemaining"), 0.0)
            Debug.Notification("The Autonomous Master's pet suit releases you.")
        else
            StorageUtil.SetFloatValue(akPlayer, K("PetLingerRemaining"), 1.0)
            Debug.Trace("GooBelt Autonomous Master: pet suit linger removal failed in danger; retrying")
        endif
        return
    endif
    loc_left -= afRealDelta
    if loc_left <= 0.0
        if RemovePetSuit()
            StorageUtil.SetFloatValue(akPlayer, K("PetLingerRemaining"), 0.0)
            Debug.Notification("The Autonomous Master's pet suit releases you.")
        else
            StorageUtil.SetFloatValue(akPlayer, K("PetLingerRemaining"), 1.0)
            Debug.Trace("GooBelt Autonomous Master: pet suit linger removal failed; retrying")
        endif
    else
        StorageUtil.SetFloatValue(akPlayer, K("PetLingerRemaining"), loc_left)
    endif
EndFunction

Function RemovePetDevices()
    RemovePetSuit()
    RemoveMark()
EndFunction

Bool Function RemovePetSuit()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !PetSuitInventory || !PetSuitRendered
        return False
    endif
    ; UD's authorized unlock never removes this quest-item suit (three retries only delayed the release by a minute); the
    ; same direct force path as the linger/orphan cleanup removes it in a settle pass or two.
    return GooBelt_Utils.ForceRemoveOwnedDevice(loc_player, PetSuitInventory, PetSuitRendered, "Autonomous pet suit")
EndFunction

Bool Function PetSuitPresent(Actor akPlayer)
    if !akPlayer || !PetSuitInventory || !PetSuitRendered
        return False
    endif
    return akPlayer.GetItemCount(PetSuitRendered) > 0 || akPlayer.GetItemCount(PetSuitInventory) > 0
EndFunction

; A Pet suit left behind without an active Pet task or linger (a failed linger removal, force-removal or an old save)
; is stripped by the one-second tick. During a live Pet the directive is still Pet, and during the linger the timer is > 0.
Function CleanupOrphanPetSuit(Actor akPlayer)
    if !PetSuitPresent(akPlayer)
        return
    endif
    if StorageUtil.GetIntValue(akPlayer, K("Directive"), DirectiveNone) == DirectivePet \
        || StorageUtil.GetFloatValue(akPlayer, K("PetLingerRemaining"), 0.0) > 0.0
        return
    endif
    Debug.Trace("GooBelt Autonomous Master: force-removing orphaned pet suit")
    RemovePetSuit()
EndFunction

Function RemoveMark()
    Actor loc_player = Game.GetPlayer()
    ClearPetMarkObjective()
    ObjectReference loc_mark = StorageUtil.GetFormValue(loc_player, K("PetMark")) as ObjectReference
    if loc_mark
        loc_mark.Disable()
        loc_mark.Delete()
    endif
    StorageUtil.SetFormValue(loc_player, K("PetMark"), None)
    StorageUtil.SetFloatValue(loc_player, K("PetRemaining"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("PetMarkX"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("PetMarkY"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("PetMarkZ"), 0.0)
    StorageUtil.SetFloatValue(loc_player, K("PetStartedReal"), 0.0)
EndFunction

Function CleanPet(Actor akPlayer)
    RemoveMark()
    if RemovePetSuit()
        StorageUtil.SetFloatValue(akPlayer, K("PetLingerRemaining"), 0.0)
    else
        StorageUtil.SetFloatValue(akPlayer, K("PetLingerRemaining"), 1.0)
    endif
EndFunction

Bool Function FitPetSuit(Actor akPlayer)
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !loc_libs || !PetSuitInventory || !PetSuitRendered
        return False
    endif
    Bool loc_fit = GooBelt_Utils.FitDeviceAndWait(self, FitKey, akPlayer, loc_libs, \
        PetSuitInventory, PetSuitRendered, None, "", GooBelt_Utils.DeviceTimeoutSeconds(), \
        GooBelt_Utils.DevicePollSeconds(), "Autonomous pet suit")
    if loc_fit && (!IsActive() || _completing)
        RemovePetDevices()
        return False
    endif
    return loc_fit
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Belt
; ---------------------------------------------------------------------------------------------------------------------


Bool Function CanFitBelt(Actor akPlayer)
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !loc_libs || !BeltInventory || !BeltRendered
        return False
    endif
    if akPlayer.IsInCombat() || IsBeltWorn(akPlayer)
        return False
    endif
    Armor loc_anal = loc_libs.GetWornRenderedDeviceByKeyword(akPlayer, loc_libs.zad_DeviousPlugAnal)
    Armor loc_vag = loc_libs.GetWornRenderedDeviceByKeyword(akPlayer, loc_libs.zad_DeviousPlugVaginal)
    Armor loc_pierce = loc_libs.GetWornRenderedDeviceByKeyword(akPlayer, loc_libs.zad_DeviousPiercingsVaginal)
    ; The player may keep the Master's own plugs/piercing between contracts; those do not block the belt.
    return (!loc_anal || loc_anal == AutonomousPlugAnalRendered()) \
        && (!loc_vag || loc_vag == AutonomousPlugVaginalRendered()) \
        && (!loc_pierce || loc_pierce == AutonomousGenitalPiercingRendered())
EndFunction

; True while an Autonomous piece is queued for removal (the MCM and inventory-item queue), being removed (the per-item mark) or
; any scripted removal holds the player's authorization. A fit then would be taken off again by the removal that still runs
; (play-test: the belt fitted by a new contract was removed by the previous belt's retry pass).
Bool Function GearRemovalPending(Actor akPlayer)
    if StorageUtil.FormListCount(akPlayer, GooBelt_Utils.RemovalInventoryKey()) > 0 || GooBelt_Utils.IsRemovalAuthorized(akPlayer)
        return True
    endif
    Armor[] loc_inventory = new Armor[9]
    loc_inventory[0] = AutonomousBeltInventory()
    loc_inventory[1] = AutonomousBraInventory()
    loc_inventory[2] = AutonomousCollarInventory()
    loc_inventory[3] = AutonomousArmCuffsInventory()
    loc_inventory[4] = AutonomousLegCuffsInventory()
    loc_inventory[5] = AutonomousGenitalPiercingInventory()
    loc_inventory[6] = AutonomousNipplePiercingInventory()
    loc_inventory[7] = AutonomousPlugVaginalInventory()
    loc_inventory[8] = AutonomousPlugAnalInventory()
    Int loc_index = 0
    while loc_index < loc_inventory.Length
        if GooBelt_Utils.IsDeviceRemovalInProgress(akPlayer, loc_inventory[loc_index])
            return True
        endif
        loc_index += 1
    endwhile
    return False
EndFunction

Bool Function FitBelt(Actor akPlayer)
    if GearWorn(BeltRendered)
        return True
    endif
    if GearRemovalPending(akPlayer)
        Debug.Trace("GooBelt: Autonomous belt fit skipped: a removal is still running")
        return False
    endif
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !CanFitBelt(akPlayer) || !loc_libs
        return False
    endif
    return GooBelt_Utils.FitDeviceAndWait(self, FitKey, akPlayer, loc_libs, \
        BeltInventory, BeltRendered, None, "", GooBelt_Utils.DeviceTimeoutSeconds(), \
        GooBelt_Utils.DevicePollSeconds(), "Autonomous belt")
EndFunction

Bool Function GearWorn(Armor akRendered)
    return akRendered && Game.GetPlayer().GetItemCount(akRendered) > 0
EndFunction

Bool Function FitGear(Actor akPlayer, Armor akInventory, Armor akRendered, String asLabel)
    if !akPlayer || !akInventory || !akRendered
        return False
    endif
    if GearWorn(akRendered)
        return True
    endif
    if GearRemovalPending(akPlayer)
        ; The background retry tries again on its next pass.
        Debug.Trace("GooBelt: " + asLabel + " fit skipped: a removal is still running")
        return False
    endif
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !loc_libs
        return False
    endif
    return GooBelt_Utils.FitDeviceAndWait(self, FitKey, akPlayer, loc_libs, \
        akInventory, akRendered, None, "", GooBelt_Utils.DeviceTimeoutSeconds(), \
        GooBelt_Utils.DevicePollSeconds(), asLabel)
EndFunction

; Fits the belt's mandatory dependencies after the belt. The Autonomous equip filter allows our own belt plus these pieces;
; foreign plugs or piercings are refused by CanFitBelt before the contract starts.
Bool Function FitMandatoryGear(Actor akPlayer)
    if !GearWorn(BeltRendered)
        return False
    endif
    if !FitGear(akPlayer, AutonomousPlugVaginalInventory(), AutonomousPlugVaginalRendered(), "Autonomous vaginal plug")
        return False
    endif
    if !FitGear(akPlayer, AutonomousPlugAnalInventory(), AutonomousPlugAnalRendered(), "Autonomous anal plug")
        return False
    endif
    if !FitGear(akPlayer, AutonomousGenitalPiercingInventory(), AutonomousGenitalPiercingRendered(), "Autonomous genital piercing")
        return False
    endif
    return True
EndFunction

String Function GearFlag(String asName) Global
    return "GooBelt.Autonomous.Gear." + asName
EndFunction

Bool Function GearFlagSet(Actor akPlayer, String asName) Global
    return StorageUtil.GetIntValue(akPlayer, GearFlag(asName), 0) == 1
EndFunction

Function SetGearFlag(Actor akPlayer, String asName) Global
    StorageUtil.SetIntValue(akPlayer, GearFlag(asName), 1)
EndFunction

Int Function GoldCount(Actor akPlayer) Global
    Form loc_gold = Game.GetFormFromFile(0x0000000F, GooBelt_FormIds.SkyrimPlugin())
    if !loc_gold
        return 0
    endif
    return akPlayer.GetItemCount(loc_gold)
EndFunction

Bool Function PayGear(Actor akPlayer, String asName)
    if GearFlagSet(akPlayer, asName)
        return True
    elseif GoldCount(akPlayer) < 100
        Debug.Notification("The Autonomous Master's gear costs 100 Septims.")
        return False
    endif
    Form loc_gold = Game.GetFormFromFile(0x0000000F, GooBelt_FormIds.SkyrimPlugin())
    akPlayer.RemoveItem(loc_gold, 100, True)
    SetGearFlag(akPlayer, asName)
    return True
EndFunction

Bool Function CanFitAutonomousBra(Actor akPlayer)
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !loc_libs || !akPlayer
        return False
    endif
    Armor loc_bra = loc_libs.GetWornRenderedDeviceByKeyword(akPlayer, loc_libs.zad_DeviousBra)
    Armor loc_nipple = loc_libs.GetWornRenderedDeviceByKeyword(akPlayer, loc_libs.zad_DeviousPiercingsNipple)
    return (!loc_bra || loc_bra == AutonomousBraRendered()) \
        && (!loc_nipple || loc_nipple == AutonomousNipplePiercingRendered())
EndFunction

Bool Function CanFitAutonomousSimple(Actor akPlayer, Keyword akKeyword, Armor akOurs)
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !loc_libs || !akPlayer
        return False
    endif
    Armor loc_worn = loc_libs.GetWornRenderedDeviceByKeyword(akPlayer, akKeyword)
    return !loc_worn || loc_worn == akOurs
EndFunction

; The optional pieces by menu button: 0 bra, 1 posture collar, 2 arm cuffs, 3 leg cuffs.
Armor Function GearInventory(Int aiWhich) Global
    if aiWhich == 0
        return AutonomousBraInventory()
    elseif aiWhich == 1
        return AutonomousCollarInventory()
    elseif aiWhich == 2
        return AutonomousArmCuffsInventory()
    endif
    return AutonomousLegCuffsInventory()
EndFunction

Armor Function GearRendered(Int aiWhich) Global
    if aiWhich == 0
        return AutonomousBraRendered()
    elseif aiWhich == 1
        return AutonomousCollarRendered()
    elseif aiWhich == 2
        return AutonomousArmCuffsRendered()
    endif
    return AutonomousLegCuffsRendered()
EndFunction

; The pending global hides a piece's gear menu button from the pick until its background fit ends (GetFormFromFile, like the other
; Master forms). Zero and the worn check together decide whether the button shows.
GlobalVariable Function GearPendingGlobal(Int aiWhich) Global
    Int loc_id = GooBelt_FormIds.AutonomousLegCuffsPendingId()
    if aiWhich == 0
        loc_id = GooBelt_FormIds.AutonomousBraPendingId()
    elseif aiWhich == 1
        loc_id = GooBelt_FormIds.AutonomousCollarPendingId()
    elseif aiWhich == 2
        loc_id = GooBelt_FormIds.AutonomousArmCuffsPendingId()
    endif
    return Game.GetFormFromFile(loc_id, GooBelt_FormIds.GooBeltPlugin()) as GlobalVariable
EndFunction

Bool Function IsGearPending(Int aiWhich) Global
    GlobalVariable loc_global = GearPendingGlobal(aiWhich)
    return loc_global && loc_global.GetValueInt() == 1
EndFunction

Function SetGearPending(Int aiWhich, Int aiValue) Global
    GlobalVariable loc_global = GearPendingGlobal(aiWhich)
    if loc_global
        loc_global.SetValueInt(aiValue)
    endif
EndFunction

; Contract start and end and every load: no queued fit, no running fitter and no hidden button.
Function ClearGearFitState(Actor akPlayer)
    StorageUtil.IntListClear(akPlayer, K("FitQueue"))
    StorageUtil.SetIntValue(akPlayer, K("FitBusy"), 0)
    Int loc_which = 0
    while loc_which < 4
        SetGearPending(loc_which, 0)
        loc_which += 1
    endwhile
EndFunction

; Checks a menu pick against the contract, the slots and the purse. A refusal shows its notification and returns False.
Bool Function CanQueueGear(Actor akPlayer, Int aiWhich)
    if !akPlayer || !IsActive() || aiWhich < 0 || aiWhich > 3
        return False
    endif
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !loc_libs
        return False
    endif
    Armor loc_rendered = GearRendered(aiWhich)
    Keyword loc_keyword = None
    String loc_name = ""
    String loc_flag = ""
    if aiWhich == 0
        loc_name = "bra"
        loc_flag = "Bra"
        if !CanFitAutonomousBra(akPlayer)
            Debug.Notification("The bra or nipple-piercing slots are occupied.")
            return False
        endif
    elseif aiWhich == 1
        loc_keyword = loc_libs.zad_DeviousCollar
        loc_name = "posture collar"
        loc_flag = "Collar"
    elseif aiWhich == 2
        loc_keyword = loc_libs.zad_DeviousArmCuffs
        loc_name = "arm cuffs"
        loc_flag = "ArmCuffs"
    else
        loc_keyword = loc_libs.zad_DeviousLegCuffs
        loc_name = "leg cuffs"
        loc_flag = "LegCuffs"
    endif
    if IsGearPending(aiWhich)
        return False
    endif
    if GearWorn(loc_rendered)
        Debug.Notification("The Autonomous Master's " + loc_name + " is already worn.")
        return False
    endif
    if loc_keyword && !CanFitAutonomousSimple(akPlayer, loc_keyword, loc_rendered)
        Debug.Notification("That slot is occupied by another device.")
        return False
    endif
    ; Picks made while an earlier fit is still queued each pass this check, so the fit re-checks the purse before it locks.
    if !GearFlagSet(akPlayer, loc_flag) && GoldCount(akPlayer) < 100
        Debug.Notification("The Autonomous Master's " + loc_name + " costs 100 Septims.")
        return False
    endif
    return True
EndFunction

; A gear menu pick: validates, hides the button (pending), shows the bra popup, then queues the fit and returns at once so the
; menu can show again while the background fitter locks the piece. Also the entry for any other caller.
Function FitOptionalGear(Actor akPlayer, Int aiWhich)
    if !CanQueueGear(akPlayer, aiWhich)
        return
    endif
    SetGearPending(aiWhich, 1)
    if aiWhich == 0
        ; A blocking popup, shown here because a Show from the background thread would only appear after the menu is left.
        Message loc_fitted = Game.GetFormFromFile(GooBelt_FormIds.AutonomousBraFittedMsgId(), GooBelt_FormIds.GooBeltPlugin()) as Message
        if loc_fitted
            loc_fitted.Show()
        endif
    endif
    StorageUtil.IntListAdd(akPlayer, K("FitQueue"), aiWhich, True)
    SendModEvent(FitGearEventName)
EndFunction

; Runs on its own thread. One fitter at a time and one piece at a time: FitDeviceAndWait's shared FitKey list is cleared on each
; lock, so overlapping fits would break each other.
Event OnFitGearEvent(String asEventName, String asStrArg, Float afNumArg, Form akSender)
    Actor loc_player = Game.GetPlayer()
    if !loc_player || StorageUtil.GetIntValue(loc_player, K("FitBusy"), 0) == 1
        return
    endif
    StorageUtil.SetIntValue(loc_player, K("FitBusy"), 1)
    while StorageUtil.IntListCount(loc_player, K("FitQueue")) > 0
        Int loc_which = StorageUtil.IntListGet(loc_player, K("FitQueue"), 0)
        StorageUtil.IntListRemoveAt(loc_player, K("FitQueue"), 0)
        FitQueuedGear(loc_player, loc_which)
    endwhile
    StorageUtil.SetIntValue(loc_player, K("FitBusy"), 0)
    ; A pick queued after the last check saw the busy flag and returned, so wake the fitter again for it.
    if StorageUtil.IntListCount(loc_player, K("FitQueue")) > 0
        SendModEvent(FitGearEventName)
    endif
EndEvent

; Fits and pays for one queued piece, then clears its pending global (a worn piece hides its button; a failure shows it again).
Function FitQueuedGear(Actor akPlayer, Int aiWhich)
    Armor loc_rendered = GearRendered(aiWhich)
    String loc_name = ""
    String loc_flag = ""
    if aiWhich == 0
        loc_name = "bra"
        loc_flag = "Bra"
    elseif aiWhich == 1
        loc_name = "posture collar"
        loc_flag = "Collar"
    elseif aiWhich == 2
        loc_name = "arm cuffs"
        loc_flag = "ArmCuffs"
    else
        loc_name = "leg cuffs"
        loc_flag = "LegCuffs"
    endif
    if IsActive() && !GearWorn(loc_rendered)
        if !GearFlagSet(akPlayer, loc_flag) && GoldCount(akPlayer) < 100
            Debug.Notification("The Autonomous Master's " + loc_name + " costs 100 Septims.")
        elseif !FitGear(akPlayer, GearInventory(aiWhich), loc_rendered, "Autonomous " + loc_name)
            Debug.Notification("The Autonomous Master's " + loc_name + " would not settle.")
        else
            GooBelt_Utils.CastConjureEffect(akPlayer)
            if PayGear(akPlayer, loc_flag)
                if aiWhich == 0 && !GearWorn(AutonomousNipplePiercingRendered())
                    FitGear(akPlayer, AutonomousNipplePiercingInventory(), AutonomousNipplePiercingRendered(), "Autonomous nipple piercings")
                endif
                AwardGearFavor(akPlayer, aiWhich)
            endif
        endif
    endif
    SetGearPending(aiWhich, 0)
EndFunction

Function AwardGearFavor(Actor akPlayer, Int aiWhich)
    if aiWhich == 0 && !GearFlagSet(akPlayer, "FavorBra")
        AddFavor(akPlayer, GearFavorShare(12.0))
        SetGearFlag(akPlayer, "FavorBra")
    elseif aiWhich == 1 && !GearFlagSet(akPlayer, "FavorCollar")
        AddFavor(akPlayer, GearFavorShare(6.0))
        SetGearFlag(akPlayer, "FavorCollar")
    elseif aiWhich == 2 && !GearFlagSet(akPlayer, "FavorArmCuffs")
        AddFavor(akPlayer, GearFavorShare(6.0))
        SetGearFlag(akPlayer, "FavorArmCuffs")
    elseif aiWhich == 3 && !GearFlagSet(akPlayer, "FavorLegCuffs")
        AddFavor(akPlayer, GearFavorShare(6.0))
        SetGearFlag(akPlayer, "FavorLegCuffs")
    endif
    CheckSteelSetFavor(akPlayer)
EndFunction

Function CheckSteelSetFavor(Actor akPlayer)
    if GearFlagSet(akPlayer, "FavorFullSet")
        return
    endif
    if GearWorn(BeltRendered) && GearWorn(AutonomousBraRendered()) && GearWorn(AutonomousCollarRendered()) \
        && GearWorn(AutonomousArmCuffsRendered()) && GearWorn(AutonomousLegCuffsRendered())
        AddFavor(akPlayer, GearFavorShare(10.0))
        SetGearFlag(akPlayer, "FavorFullSet")
        Debug.Notification("The Master rewards the full Steel set.")
    endif
EndFunction

Function AwardKeptGear(Actor akPlayer)
    Float loc_points = 0.0
    if GearWorn(AutonomousBraRendered()) && !GearFlagSet(akPlayer, "KeptBra")
        SetGearFlag(akPlayer, "KeptBra")
        SetGearFlag(akPlayer, "FavorBra")
        loc_points += GearFavorShare(12.0)
    endif
    if GearWorn(AutonomousCollarRendered()) && !GearFlagSet(akPlayer, "KeptCollar")
        SetGearFlag(akPlayer, "KeptCollar")
        SetGearFlag(akPlayer, "FavorCollar")
        loc_points += GearFavorShare(6.0)
    endif
    if GearWorn(AutonomousArmCuffsRendered()) && !GearFlagSet(akPlayer, "KeptArmCuffs")
        SetGearFlag(akPlayer, "KeptArmCuffs")
        SetGearFlag(akPlayer, "FavorArmCuffs")
        loc_points += GearFavorShare(6.0)
    endif
    if GearWorn(AutonomousLegCuffsRendered()) && !GearFlagSet(akPlayer, "KeptLegCuffs")
        SetGearFlag(akPlayer, "KeptLegCuffs")
        SetGearFlag(akPlayer, "FavorLegCuffs")
        loc_points += GearFavorShare(6.0)
    endif
    if loc_points > 0.0
        AddFavor(akPlayer, loc_points)
        Debug.MessageBox("The Autonomous Master is pleased you kept their devices and rewards you with " + Math.Floor(loc_points + 0.5) + " Favor.")
    endif
    CheckSteelSetFavor(akPlayer)
EndFunction

; The gear menu stays up: after a pick (queued by FitOptionalGear) it shows again at once, with the picked button hidden by its
; pending global, until Back (button 4) or a negative pick. When every piece is worn or pending only Back remains, and the menu
; is still shown until the player leaves it. Back returns to the status menu.
Function ManageAutonomousGear()
    Message loc_msg = Game.GetFormFromFile(GooBelt_FormIds.AutonomousGearMsgId(), GooBelt_FormIds.GooBeltPlugin()) as Message
    if !loc_msg
        return
    endif
    while IsActive()
        Int loc_pick = loc_msg.Show()
        if loc_pick >= 0 && loc_pick < 4
            FitOptionalGear(Game.GetPlayer(), loc_pick)
        else
            return
        endif
    endwhile
EndFunction

Function ResetGearFlags(Actor akPlayer)
    if !akPlayer
        return
    endif
    String[] loc_flags = new String[10]
    loc_flags[0] = "Bra"
    loc_flags[1] = "Collar"
    loc_flags[2] = "ArmCuffs"
    loc_flags[3] = "LegCuffs"
    loc_flags[4] = "FavorBra"
    loc_flags[5] = "FavorCollar"
    loc_flags[6] = "FavorArmCuffs"
    loc_flags[7] = "FavorLegCuffs"
    loc_flags[8] = "FavorFullSet"
    loc_flags[9] = "KeptBra"
    Int loc_index = 0
    while loc_index < loc_flags.Length
        StorageUtil.UnsetIntValue(akPlayer, GearFlag(loc_flags[loc_index]))
        loc_index += 1
    endwhile
    StorageUtil.UnsetIntValue(akPlayer, GearFlag("KeptCollar"))
    StorageUtil.UnsetIntValue(akPlayer, GearFlag("KeptArmCuffs"))
    StorageUtil.UnsetIntValue(akPlayer, GearFlag("KeptLegCuffs"))
EndFunction

Function RemoveAutonomousGear(Armor akInventory, Armor akRendered, String asLabel)
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !akInventory || !akRendered
        return
    endif
    Bool loc_removed
    if akInventory == PetSuitInventory && akRendered == PetSuitRendered
        ; The Pet suit uses the same force-removal fallback as its linger cleanup, so the MCM cannot leave it stuck.
        loc_removed = RemovePetSuit()
    else
        loc_removed = GooBelt_Utils.RemoveDeviceWithRetries(loc_player, GooBelt_Utils.UdMain(), akInventory, akRendered, \
            None, True, True, GooBelt_Utils.MaxRemoveAttempts(), GooBelt_Utils.DeviceTimeoutSeconds(), \
            GooBelt_Utils.DevicePollSeconds(), GooBelt_Utils.RemoveSettleSeconds(), asLabel, True)
    endif
    if loc_removed
        Debug.Notification(asLabel + " dissolves.")
    else
        Debug.Notification(asLabel + " would not come off.")
    endif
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
        GooBelt_Utils.DevicePollSeconds(), GooBelt_Utils.RemoveSettleSeconds(), "Autonomous belt removal", True)
        Debug.Notification("The Autonomous Master's belt dissolves.")
    else
        Debug.Notification("The Autonomous Master's belt would not come off.")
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
    StorageUtil.SetIntValue(loc_player, K("TeaseStrength"), 0)
    VibrateAutonomousDevices(0)
    InflateAutonomousPlugs(0)
    GooBelt_AutonomousBeltRenderScript loc_belt = WornBelt()
    if loc_belt
        loc_belt.StopBeltShock()
    endif
    GooBelt_ImplantRenderScript loc_implant = WornImplant()
    if loc_implant
        loc_implant.AutonomousStopVibration()
    endif
    if StorageUtil.GetIntValue(loc_player, K("PreventOwned"), 0) == 1
        ClearPrevention(loc_player)
    endif
    OrgasmSystem.RemoveOrgasmChange(loc_player, AfterglowKey())
    StorageUtil.SetIntValue(loc_player, K("PreventOwned"), 0)
    StorageUtil.SetIntValue(loc_player, K("ReleaseActive"), 0)
    StorageUtil.SetIntValue(loc_player, K("ReleasePaid"), 0)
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

; Days of Favor (at FavorPerDay each) a failed directive or Pet task takes: the same worth the old sentence extension had.
Float Function FailureFavorDays(Int aiStrict)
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

; Display helper: leading-space literals, see the note above LingerText.
String Function DirectiveName(Int aiDirective)
    if aiDirective == DirectiveStillness
        return " Stillness"
    elseif aiDirective == DirectiveKneel
        return " Kneel"
    elseif aiDirective == DirectiveComposure
        return " Composure"
    elseif aiDirective == DirectiveConfine
        return " Confine"
    elseif aiDirective == DirectiveAttention
        return " Attention"
    elseif aiDirective == DirectivePet
        return " Pet"
    endif
    return " None"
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
    elseif aiDirective == DirectivePet
        ; StartDirective shows this as the only instruction, so the time limit comes from the same constant that enforces it.
        Int loc_minutes = (PetTimeoutSeconds / 60.0) as Int
        return "crawl to the mark within " + loc_minutes + " minutes."
    endif
    ; DirectiveNone is never shown; any other value means a new directive lacks a case above (the verifier guards this).
    Debug.Trace("GooBelt Autonomous Master: no instruction text for directive " + aiDirective)
    return "heed the Master's command."
EndFunction

String Function StrictnessName(Int aiStrict)
    if aiStrict == StrictnessLenient
        return " Lenient"
    elseif aiStrict == StrictnessStandard
        return " Standard"
    elseif aiStrict == StrictnessStrict
        return " Strict"
    endif
    return " Merciless"
EndFunction

String Function ConfinementName(Int aiConfinement)
    if aiConfinement == ConfinementNone
        return " Anywhere"
    elseif aiConfinement == ConfinementFence
        return " Fence"
    elseif aiConfinement == ConfinementHold
        return " Hold"
    endif
    return " Cell"
EndFunction

String Function YesNo(Bool abValue)
    if abValue
        return " Yes"
    endif
    return " No"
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
