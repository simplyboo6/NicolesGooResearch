Scriptname GooBelt_BondageMonitorScript extends Quest
{Bondage mode monitor (batch A): owns the Soul-Goo panel gag's plug for the player. The goo takes the plug out when combat starts and puts it back once combat has ended; a plug the wearer took out by hand comes back an hour later, but only once combat has also ended. The loop runs only while the player wears the gag.}

Armor Property GagRendered Auto
Armor Property GagInventory Auto

; Real seconds between checks.
Float Property TickSeconds = 1.0 AutoReadOnly
; Real seconds the player must be out of combat before the plug goes back in.
Float Property CombatEndDelaySeconds = 5.0 AutoReadOnly
; Game hours before a plug the wearer removed by hand is put back.
Float Property PlugReturnHours = 1.0 AutoReadOnly

; State is StorageUtil on the player (no script-level arrays: they cannot be created on an old save's instance).
; PlugOutKey: 0 none, 1 the wearer removed it by hand, 2 the goo removed it for combat. PlugReturnAtKey: game days.
String Property PlugOutKey = "GooBelt_GagPlugOut" AutoReadOnly
String Property PlugReturnAtKey = "GooBelt_GagPlugReturnAt" AutoReadOnly
Int Property PlugOutNone = 0 AutoReadOnly
Int Property PlugOutManual = 1 AutoReadOnly
Int Property PlugOutCombat = 2 AutoReadOnly

; True while a tick is scheduled, so a second start does not stack a second loop.
Bool _running = False
; Real time the player was last seen in combat; Utility.GetCurrentRealTime restarts with every game session.
Float _lastCombatAt = 0.0

; Runs at startup and on every game load (from the alias).
Function Setup()
    _running = False
    ; A load is not a fight just ended: do not make the plug wait for a stopwatch that was not running.
    _lastCombatAt = Utility.GetCurrentRealTime() - CombatEndDelaySeconds
    Wake()
EndFunction

; Idempotent: starts the loop when the player wears the gag, otherwise stops it and forgets the plug state. Called
; when the gag locks, when it is removed and on load.
Function Wake()
    if !WearsGag()
        _running = False
        UnregisterForUpdate()
        ClearPlugState()
        return
    endif
    if _running
        return
    endif
    _running = True
    RegisterForSingleUpdate(TickSeconds)
EndFunction

Bool Function WearsGag()
    return GagRendered && Game.GetPlayer().GetItemCount(GagRendered) > 0
EndFunction

; Called by the gag when the wearer takes the plug out through the menu: it returns an hour from now.
Function RecordManualRemoval()
    StorageUtil.SetIntValue(Game.GetPlayer(), PlugOutKey, PlugOutManual)
    StorageUtil.SetFloatValue(Game.GetPlayer(), PlugReturnAtKey, Utility.GetCurrentGameTime() + PlugReturnHours / 24.0)
EndFunction

Function ClearPlugState()
    StorageUtil.UnsetIntValue(Game.GetPlayer(), PlugOutKey)
    StorageUtil.UnsetFloatValue(Game.GetPlayer(), PlugReturnAtKey)
EndFunction

; Game days when a manually removed plug returns, or 0 when none is waiting on a timer.
Float Function PlugReturnAt()
    Actor loc_player = Game.GetPlayer()
    if StorageUtil.GetIntValue(loc_player, PlugOutKey, PlugOutNone) != PlugOutManual
        return 0.0
    endif
    return StorageUtil.GetFloatValue(loc_player, PlugReturnAtKey, 0.0)
EndFunction

Event OnUpdate()
    if !WearsGag()
        ; Removed (or never worn): stop until the gag locks again.
        _running = False
        ClearPlugState()
        return
    endif

    Actor loc_player = Game.GetPlayer()
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    Bool loc_plugged = GooBelt_Utils.GagPlugged(loc_player)
    Int loc_state = StorageUtil.GetIntValue(loc_player, PlugOutKey, PlugOutNone)
    Float loc_realNow = Utility.GetCurrentRealTime()

    if loc_player.IsInCombat()
        _lastCombatAt = loc_realNow
        if loc_plugged && loc_libs
            loc_libs.UnPlugPanelGag(loc_player)
            ; A manual removal keeps its own timer.
            if loc_state != PlugOutManual
                StorageUtil.SetIntValue(loc_player, PlugOutKey, PlugOutCombat)
            endif
        endif
    elseif loc_plugged
        ; Whatever took the plug out has put it back, so nothing is waiting.
        if loc_state != PlugOutNone
            ClearPlugState()
        endif
    elseif loc_libs
        if loc_state == PlugOutNone
            ; Something else took the plug out; treat it like the wearer's own removal.
            RecordManualRemoval()
            loc_state = PlugOutManual
        endif
        Bool loc_hourPassed = Utility.GetCurrentGameTime() >= StorageUtil.GetFloatValue(loc_player, PlugReturnAtKey, 0.0)
        Bool loc_combatOver = loc_realNow - _lastCombatAt >= CombatEndDelaySeconds
        ; Sleeping or waiting past the hour puts it back on the first tick after.
        if loc_combatOver && (loc_state == PlugOutCombat || loc_hourPassed)
            loc_libs.PlugPanelgag(loc_player)
            ClearPlugState()
        endif
    endif

    RegisterForSingleUpdate(TickSeconds)
EndEvent
