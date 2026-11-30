Scriptname GooBelt_AutonomousPlugRenderScript extends UD_CustomInflatablePlug_RenderScript
{An Autonomous Master plug (vaginal or anal): a real UD inflatable vibrating plug that only the contract drives. UD owns the
 widget, sound and rates; the Master calls AutonomousVibrate/AutonomousStopVibration and SetInflationLevel. The device never vibrates,
 inflates or deflates on its own (canVibrate is permanently False, the pump and drift are off) and cannot be removed except by
 our scripted removal or UD's own "Unlock all". The passive arousing movement of UD's plug (UD_CustomPlug_RenderScript.psc:36-38)
 stays on: the Master's prevent-orgasm flag, not this script, stops the orgasm.}

Keyword Property RemovalToken Auto
; Bound by the record. No key route exists, so only our scripted removals and UD's "Unlock all" take the plug off.
Bool Property KeyUnlockable = False Auto
; Bound by the record: the plug belongs to the Autonomous Master's gear.
Bool Property ObeysAutonomousLock = False Auto

; --- Driver API for the Autonomous Master ---

; Keeps the plug vibrating at aiStrength (0 stops it); safe to call every tick. See GooBelt_Utils.AutonomousVibrateDevice.
Function AutonomousVibrate(Int aiStrength)
    GooBelt_Utils.AutonomousVibrateDevice(self, aiStrength)
EndFunction

Function AutonomousStopVibration()
    GooBelt_Utils.AutonomousStopDevice(self)
EndFunction

; Steps the plug to aiTarget (0-5) one level at a time with UD's own inflate and deflate, so UD keeps its widget, orgasm changes and
; DD inflation event consistent. The guard only bounds the loop should a step ever fail to change the level. Every inflatePlug call
; adds a six-second orgasm change (UD_CustomInflatablePlug_RenderScript.psc:352-424), so repeated tease re-rolls pass abRaiseOnly:
; a target below the current level then does nothing, and only a stop, release or removal deflates.
Function SetInflationLevel(Int aiTarget, Bool abRaiseOnly = False)
    if aiTarget < 0
        aiTarget = 0
    elseif aiTarget > 5
        aiTarget = 5
    endif
    if abRaiseOnly && aiTarget < getPlugInflateLevel()
        return
    endif
    Int loc_guard = 10
    while getPlugInflateLevel() < aiTarget && loc_guard > 0
        inflatePlug(1)
        loc_guard -= 1
    endwhile
    while getPlugInflateLevel() > aiTarget && loc_guard > 0
        deflatePlug(1)
        loc_guard -= 1
    endwhile
EndFunction

; --- Never vibrates or inflates on its own ---

; False blocks every UD autonomous start: startVibFunction, the activatable-vibrator lists, zadlibs_UDPatch.VibrateEffect, the
; inflatable plug's random activateDevice and the vibrator menu buttons. The Master starts the vibration through vibrate() directly.
Bool Function canVibrate()
    return False
EndFunction

Bool Function canBeActivated()
    return False
EndFunction

Function activateDevice()
    ; Modifier outcomes and the debug menu call this directly, bypassing canBeActivated.
EndFunction

Function patchDevice()
    ; UD_Patcher.patchPlug would randomize the values the record sets.
EndFunction

; UD only shows the vibration icon in InitPostPost when canVibrate() is True (UD_CustomVibratorBase_RenderScript.psc:205-215).
Function InitPostPost()
    parent.InitPostPost()
    if WearerIsPlayer()
        UDMain.UDWC.StatusEffect_SetVisible(VibrationEffectSlot)
        UDMain.UDWC.StatusEffect_SetBlink(VibrationEffectSlot, False)
    endif
EndFunction

Function PrintVibMessage_Start()
    ; Silent: the contract's own notifications are the player's feedback.
EndFunction

Function PrintVibMessage_Stop()
EndFunction

; --- Removal ---

Function unlockRestrain(bool abForceDestroy = false, bool abWaitForRemove = True, Bool bEvolution = False)
    Actor loc_wearer = GetWearer()
    Bool loc_scripted = loc_wearer && GooBelt_Utils.IsRemovalAuthorized(loc_wearer)
    ; UD sets this wearer flag around its own debug "Unlock all", which loops until the slot is empty.
    Bool loc_force = GooBelt_Utils.IsUdForcedRemoval(loc_wearer, False)
    if !GooBelt_Utils.UnlockPermitted(self, loc_scripted, False, loc_force, False)
        return
    endif
    if !GooBelt_Utils.PrepareRemovalToken(self, RemovalToken, loc_force)
        return
    endif

    Bool loc_tracked = GooBelt_Utils.BeginTrackedRemoval(self, loc_wearer)
    parent.unlockRestrain(abForceDestroy, abWaitForRemove, bEvolution)
    GooBelt_Utils.EndTrackedRemoval(self, loc_wearer, loc_tracked)
EndFunction

; The plug goes flat before it leaves, so no inflation widget, global or DD inflation state outlives it.
Function OnRemoveDevicePre(Actor akActor)
    SetInflationLevel(0)
    if libs && akActor == Game.GetPlayer()
        Bool loc_anal = UD_DeviceKeyword == libs.zad_DeviousPlugAnal
        if loc_anal
            libs.zadInflatablePlugStateAnal.SetValueInt(0)
        else
            libs.zadInflatablePlugStateVaginal.SetValueInt(0)
        endif
        libs.SendInflationEvent(akActor, !loc_anal, loc_anal, 0)
    endif
    parent.OnRemoveDevicePre(akActor)
EndFunction

; --- Inescapable: no durability, no struggling, no pump ---

Function decreaseDurabilityAndCheckUnlock(float afValue, float afCondMult = 1.0, Bool abCheckCondition = True)
    ; Weapon hits and scripted wear must not unlock the plug.
EndFunction

float Function getDurability()
    return getMaxDurability()
EndFunction

float Function getMaxDurability()
    if UD_Health > 0.0
        return UD_Health
    endif
    return 100.0
EndFunction

float Function getRelativeDurability()
    return 1.0
EndFunction

float Function getCondition()
    return 0.0
EndFunction

float Function getRelativeCondition()
    return 1.0
EndFunction

; The menu hooks run after UD set its switches: take away the pump, the vibrator buttons and the key route, so no dead button shows.
Function HideDeviceMenuEntries()
    UDCDmain.currentDeviceMenu_allowSpecialMenu = False
    UDCDmain.currentDeviceMenu_switch1 = False
    UDCDmain.currentDeviceMenu_switch3 = False
    UDCDmain.currentDeviceMenu_switch4 = False
    UDCDmain.currentDeviceMenu_switch5 = False
    UDCDmain.currentDeviceMenu_allowLockMenu = False
    UDCDmain.currentDeviceMenu_allowkey = False
    UDCDmain.currentDeviceMenu_allowlockpick = False
    UDCDmain.currentDeviceMenu_allowlockrepair = False
    ; No struggle, cut, tighten or repair buttons: every one of them would be a dead end here.
    UDCDmain.currentDeviceMenu_allowstruggling = False
    UDCDmain.currentDeviceMenu_allowUselessStruggling = False
    UDCDmain.currentDeviceMenu_allowcutting = False
    UDCDmain.currentDeviceMenu_allowTighten = False
    UDCDmain.currentDeviceMenu_allowRepair = False
EndFunction

Function onDeviceMenuInitPost(bool[] aControlFilter)
    parent.onDeviceMenuInitPost(aControlFilter)
    HideDeviceMenuEntries()
EndFunction

Function onDeviceMenuInitPostWH(bool[] aControlFilter)
    parent.onDeviceMenuInitPostWH(aControlFilter)
    HideDeviceMenuEntries()
EndFunction

; Also gates NPC auto-unlock, which would otherwise bypass the hidden menu.
Int Function LockMinigameAllowed(Float afAccesibility)
    return 0
EndFunction

bool Function proccesSpecialMenu(int msgChoice)
    return False
EndFunction

bool Function proccesSpecialMenuWH(Actor akSource, int msgChoice)
    return False
EndFunction

bool Function inflateMinigame()
    return False
EndFunction

bool Function deflateMinigame()
    return False
EndFunction

; Refused silently: UD_CustomPlug_RenderScript.psc:73-85 prints the success message even when the forced-out minigame is refused.
bool Function struggleMinigame(int type = -1, Bool abSilent = False)
    return False
EndFunction

bool Function struggleMinigameWH(Actor akHelper, int aiType = -1)
    return False
EndFunction

bool Function forceOutPlugMinigame(Bool abSilent = False)
    return False
EndFunction

Bool Function forceOutPlugMinigameWH(Actor akHelper, Bool abSilent = False)
    return False
EndFunction
