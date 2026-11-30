Scriptname GooBelt_AutonomousPiercingRenderScript extends UD_CustomPiercing_RenderScript
{An Autonomous Master piercing (genital or nipple): a real UD vibrating piercing that only the contract drives. UD owns the
 widget, sound and rates; the Master calls AutonomousVibrate/AutonomousStopVibration. The device never vibrates on its own
 (canVibrate is permanently False) and cannot be removed except by our scripted removal or UD's own "Unlock all".}

Keyword Property RemovalToken Auto
; Bound by the record. No key route exists, so only our scripted removals and UD's "Unlock all" take the piercing off.
Bool Property KeyUnlockable = False Auto
; Bound by the record: the piercing belongs to the Autonomous Master's gear.
Bool Property ObeysAutonomousLock = False Auto

; --- Driver API for the Autonomous Master ---

; Keeps the piercing vibrating at aiStrength (0 stops it); safe to call every tick. See GooBelt_Utils.AutonomousVibrateDevice.
Function AutonomousVibrate(Int aiStrength)
    GooBelt_Utils.AutonomousVibrateDevice(self, aiStrength)
EndFunction

Function AutonomousStopVibration()
    GooBelt_Utils.AutonomousStopDevice(self)
EndFunction

; --- Never vibrates on its own ---

; False blocks every UD autonomous start: startVibFunction, the activatable-vibrator lists, zadlibs_UDPatch.VibrateEffect and the
; vibrator menu buttons. The Master starts the vibration through vibrate() directly.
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
    ; UD_Patcher.patchPiercing would randomize the values the record sets.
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

; --- Inescapable: no durability, no struggling ---

Function decreaseDurabilityAndCheckUnlock(float afValue, float afCondMult = 1.0, Bool abCheckCondition = True)
    ; Weapon hits and scripted wear must not unlock the piercing.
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

; The menu hooks run after UD set its switches: take away the vibrator buttons and the key route, so no dead button shows.
Function HideDeviceMenuEntries()
    UDCDmain.currentDeviceMenu_allowSpecialMenu = False
    UDCDmain.currentDeviceMenu_switch1 = False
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

bool Function struggleMinigame(int aiType = -1, Bool abSilent = False)
    return False
EndFunction

bool Function struggleMinigameWH(Actor akHelper, int aiType = -1)
    return False
EndFunction
