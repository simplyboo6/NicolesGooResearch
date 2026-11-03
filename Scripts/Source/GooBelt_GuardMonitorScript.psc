Scriptname GooBelt_GuardMonitorScript extends Quest

GlobalVariable Property VisibleDD Auto
Quest Property GooProtection Auto
zadLibs Property libs Auto

Bool _loggedMissingMain = False
Int _lastVisible = -1
Bool _pendingStart = False

Event OnInit()
    RegisterForSingleUpdate(2.0)
EndEvent

Event OnUpdate()
    ; Start() initializes the quest asynchronously and resets stage 0, so stage 10
    ; must be applied on a later update rather than immediately after Start().
    if _pendingStart
        if !GooProtection
            _pendingStart = False
        elseif GooProtection.IsRunning()
            if GooProtection.GetStage() < 10
                GooProtection.SetStage(10)
            endif
            GooProtection.SetObjectiveDisplayed(10, True)
            if VisibleDD
                VisibleDD.SetValue(0)
            endif
            _pendingStart = False
            Debug.Trace("GooBelt: guard comment started Goo Protection stage=" + GooProtection.GetStage())
            return
        else
            Bool started = GooProtection.Start()
            Debug.Trace("GooBelt: Goo Protection start attempt=" + started)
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
    if !GooProtection
        Debug.Trace("GooBelt: cannot start Goo Protection (quest property missing)")
        return
    endif

    ; The main quest is deliberately not Start Game Enabled. Start() resets the
    ; stage asynchronously, so finish the stage/objective on the next update.
    if GooProtection.IsRunning()
        if GooProtection.GetStage() < 10
            GooProtection.SetStage(10)
        endif
        GooProtection.SetObjectiveDisplayed(10, True)
        if VisibleDD
            VisibleDD.SetValue(0)
        endif
        Debug.Trace("GooBelt: guard comment started Goo Protection stage=" + GooProtection.GetStage())
        return
    endif

    ; Do not call Start() inside the dialogue fragment: Skyrim can reject it
    ; while dialogue is still active. Queue it and let OnUpdate retry after the
    ; conversation has closed.
    if !_pendingStart
        _pendingStart = True
        Debug.Trace("GooBelt: queued Goo Protection start")
    endif
    RegisterForSingleUpdate(0.25)
EndFunction
