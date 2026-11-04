Scriptname GooBelt_GuardMonitorScript extends Quest

GlobalVariable Property VisibleDD Auto
Quest Property GooProtection Auto
zadLibs Property libs Auto

Bool _loggedMissingMain = False
Int _lastVisible = -1
Bool _pendingStart = False
Int _pendingStage = 10

Event OnInit()
    RegisterForSingleUpdate(2.0)
EndEvent

Event OnUpdate()
    ; Start() initializes the quest asynchronously and resets stage 0, so the
    ; requested entry stage must be applied on a later update.
    if _pendingStart
        if !GooProtection
            _pendingStart = False
        elseif GooProtection.IsRunning()
            ApplyMainStage(_pendingStage)
            _pendingStart = False
            return
        else
            Bool started = GooProtection.Start()
            Debug.Trace("GooBelt: Goo Protection start attempt=" + started + " targetStage=" + _pendingStage)
            RegisterForSingleUpdate(0.5)
            return
        endif
    endif

    UpdateVisibility()
    if GooProtection && GooProtection.GetStage() >= 10
        return
    endif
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

    Actor player = Game.GetPlayer()
    if !player
        VisibleDD.SetValue(0)
        return
    endif

    Int visible = HasVisibleDevice(player) as Int
    VisibleDD.SetValue(visible)
    if visible != _lastVisible
        _lastVisible = visible
        Debug.Trace("GooBelt: guard visibility=" + visible + " stage=" + GooProtection.GetStage())
    endif
EndFunction

Bool Function HasVisibleDevice(Actor akActor)
    ; Devious Curses has the authoritative clothing-aware visibility logic.
    if Game.GetModByName("Devious Curses.esp") != 255
        Int visibleCount = DCursesLib.NumDevicesVisible(akActor)
        Debug.Trace("GooBelt: DCursesLib visible devices=" + visibleCount)
        return visibleCount > 0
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

    ; Do not call Start() inside the dialogue fragment: Skyrim can reject it
    ; while dialogue is still active. Queue it and let OnUpdate retry after the
    ; conversation has closed.
    if _pendingStart && aiStage < _pendingStage
        return
    endif

    _pendingStage = aiStage
    if !_pendingStart
        _pendingStart = True
        Debug.Trace("GooBelt: queued Goo Protection start at stage " + aiStage)
    endif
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
