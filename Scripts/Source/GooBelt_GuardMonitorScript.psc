Scriptname GooBelt_GuardMonitorScript extends Quest

GlobalVariable Property VisibleDD Auto
Quest Property GooProtection Auto
zadLibs Property libs Auto

Bool _loggedMissingMain = False
Int _lastVisible = -1
Bool _pendingStart = False
Int _pendingStage = 10
Int _startAttempts = 0

; Give up on a start that keeps failing rather than re-arming forever.
Int Property StartMaxAttempts = 20 AutoReadOnly

Event OnInit()
    Resume()
EndEvent

; Re-armed on every game load from GooBelt_WardedPlayerAlias: a quest that is start-game enabled and RunOnce does not
; run OnInit again on load, and its update registration is not durable.
Function Resume()
    UpdateVisibility()
    if GooProtection && GooProtection.GetStage() >= 10
        UnregisterForUpdate()
        return
    endif
    UnregisterForUpdate()
    if _pendingStart
        RegisterForSingleUpdate(0.25)
    else
        RegisterForSingleUpdate(2.0)
    endif
    Debug.Trace("GooBelt: guard monitor resumed; pending=" + _pendingStart + " attempts=" + _startAttempts)
EndFunction

Event OnUpdate()
    ; Start() initializes the quest asynchronously and resets stage 0, so the
    ; requested entry stage must be applied on a later update.
    if _pendingStart
        if !GooProtection
            _pendingStart = False
        elseif GooProtection.IsRunning()
            ApplyMainStage(_pendingStage)
            _pendingStart = False
            _startAttempts = 0
            return
        else
            _startAttempts += 1
            if _startAttempts > StartMaxAttempts
                _pendingStart = False
                Debug.Trace("GooBelt: Goo Protection did not start after " + StartMaxAttempts + " attempts; giving up")
            else
                Bool loc_started = GooProtection.Start()
                Debug.Trace("GooBelt: Goo Protection start attempt=" + loc_started + " (" + _startAttempts \
                    + "/" + StartMaxAttempts + ") targetStage=" + _pendingStage)
                ; Keep the guard's visibility sample alive through a long start retry.
                UpdateVisibility()
                UnregisterForUpdate()
                RegisterForSingleUpdate(0.5)
                return
            endif
        endif
    endif

    UpdateVisibility()
    if GooProtection && GooProtection.GetStage() >= 10
        return
    endif
    UnregisterForUpdate()
    RegisterForSingleUpdate(2.0)
EndEvent

Function UpdateVisibility()
    if !VisibleDD
        return
    endif

    if !GooProtection
        if !_loggedMissingMain
            Debug.Trace("GooBelt: guard monitor has no GooProtection quest")
            _loggedMissingMain = True
        endif
        return
    endif

    if GooProtection.GetStage() >= 10
        VisibleDD.SetValue(0)
        return
    endif

    Actor loc_player = Game.GetPlayer()
    if !loc_player
        VisibleDD.SetValue(0)
        return
    endif

    Int loc_visible = HasVisibleDevice(loc_player) as Int
    VisibleDD.SetValue(loc_visible)
    if loc_visible != _lastVisible
        _lastVisible = loc_visible
        Debug.Trace("GooBelt: guard visibility=" + loc_visible + " stage=" + GooProtection.GetStage())
    endif
EndFunction

Bool Function HasVisibleDevice(Actor akActor)
    ; Devious Curses has the authoritative clothing-aware visibility logic.
    if Game.GetModByName(GooBelt_FormIds.DeviousCursesPlugin()) != 255
        return DCursesLib.NumDevicesVisible(akActor) > 0
    endif

    ; Conservative fallback: exposed DD categories only; plugs and piercings
    ; are treated as hidden by clothing.
    if !libs
        return False
    endif

    return libs.GetWornRenderedDeviceByKeyword(akActor, libs.zad_DeviousBelt) != None \
        || libs.GetWornRenderedDeviceByKeyword(akActor, libs.zad_DeviousCollar) != None \
        || libs.GetWornRenderedDeviceByKeyword(akActor, libs.zad_DeviousGag) != None \
        || libs.GetWornRenderedDeviceByKeyword(akActor, libs.zad_DeviousHeavyBondage) != None \
        || libs.GetWornRenderedDeviceByKeyword(akActor, libs.zad_DeviousArmbinder) != None \
        || libs.GetWornRenderedDeviceByKeyword(akActor, libs.zad_DeviousYoke) != None \
        || libs.GetWornRenderedDeviceByKeyword(akActor, libs.zad_DeviousStraitJacket) != None \
        || libs.GetWornRenderedDeviceByKeyword(akActor, libs.zad_DeviousSuit) != None \
        || libs.GetWornRenderedDeviceByKeyword(akActor, libs.zad_DeviousBoots) != None \
        || libs.GetWornRenderedDeviceByKeyword(akActor, libs.zad_DeviousGloves) != None
EndFunction

Function StartMainQuest()
    StartMainQuestAt(10)
EndFunction

Function StartWylandriahEntry()
    StartMainQuestAt(20)
EndFunction

Function StartMainQuestAt(Int aiStage)
    if !GooProtection
        Debug.Trace("GooBelt: cannot start Goo Protection (quest property missing)")
        return
    endif

    if GooProtection.IsRunning()
        ApplyMainStage(aiStage)
        return
    endif

    ; Do not call Start() inside the dialogue fragment: Skyrim can reject it while dialogue is still active. Queue it
    ; and let OnUpdate retry after the conversation has closed.
    if _pendingStart && aiStage < _pendingStage
        return
    endif

    _pendingStage = aiStage
    if !_pendingStart
        _pendingStart = True
        _startAttempts = 0
        Debug.Trace("GooBelt: queued Goo Protection start at stage " + aiStage)
    endif
    UnregisterForUpdate()
    RegisterForSingleUpdate(0.25)
EndFunction

Function ApplyMainStage(Int aiStage)
    if aiStage <= 10
        if GooProtection.GetStage() >= 20
            return
        endif

        if GooProtection.GetStage() < 10
            GooProtection.SetStage(10)
        endif
        GooProtection.SetObjectiveDisplayed(10, True)
    else
        if GooProtection.GetStage() < 20
            GooProtection.SetStage(20)
        endif

        GooProtection.SetObjectiveCompleted(10, True)
        if GooProtection.GetStage() >= 30
            GooProtection.SetObjectiveCompleted(20, True)
        else
            GooProtection.SetObjectiveDisplayed(20, True)
        endif
    endif

    if VisibleDD
        VisibleDD.SetValue(0)
    endif
    Debug.Trace("GooBelt: Goo Protection entered at stage=" + GooProtection.GetStage())
EndFunction
