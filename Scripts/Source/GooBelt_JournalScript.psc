Scriptname GooBelt_JournalScript extends ObjectReference

GooBelt_QuestController Property GooProtection Auto

Bool _loggedMissingQuest = False
Int _startAttempts = 0
Bool _pendingStart = False
Int Property StartMaxAttempts = 20 AutoReadOnly

Event OnRead()
    if !GooProtection
        LogMissingQuest()
        return
    endif

    ; Unlock the recipe on read even if the quest cannot be started yet.
    GooProtection.JournalRead()

    if GooProtection.IsRunning() || GooProtection.IsCompleted()
        return
    endif

    if !_pendingStart
        _pendingStart = True
        _startAttempts = 0
    endif

    if !GooProtection.IsStarting()
        AttemptStart()
    endif
    UnregisterForUpdate()
    RegisterForSingleUpdate(0.25)
EndEvent

Event OnUpdate()
    if !_pendingStart
        return
    endif

    if !GooProtection
        LogMissingQuest()
        _pendingStart = False
        return
    endif

    ; Start() initializes the quest asynchronously and resets it to stage 0,
    ; so the shortcut stage must be applied on a later update.
    if GooProtection.IsRunning() || GooProtection.IsCompleted()
        _pendingStart = False
        GooProtection.JournalRead()
        return
    endif

    if GooProtection.IsStarting()
        ; Count these waits too, so a quest that never leaves IsStarting cannot re-arm forever.
        _startAttempts += 1
        if _startAttempts >= StartMaxAttempts
            _pendingStart = False
            Debug.Trace("GooBelt: Goo Protection was still starting after the journal read; giving up")
            return
        endif
        RegisterForSingleUpdate(0.5)
        return
    endif

    ; Give up after roughly ten seconds of rejected start attempts.
    _startAttempts += 1
    if _startAttempts >= StartMaxAttempts
        _pendingStart = False
        Debug.Trace("GooBelt: Goo Protection did not start after the journal read")
        return
    endif

    AttemptStart()
    RegisterForSingleUpdate(0.5)
EndEvent

Function AttemptStart()
    Bool loc_started = GooProtection.Start()
    Debug.Trace("GooBelt: journal start attempt=" + loc_started + " attempts=" + _startAttempts)
EndFunction

Function LogMissingQuest()
    if !_loggedMissingQuest
        _loggedMissingQuest = True
        Debug.Trace("GooBelt: journal has no Goo Protection quest")
    endif
EndFunction
