Scriptname GooBelt_InitScript extends Quest

Keyword Property RemovalToken Auto

Bool _loggedMissingUd = False

Event OnInit()
    RegisterForSingleUpdate(5.0)
EndEvent

Event OnUpdate()
    EnsureRegistered()
    RegisterForSingleUpdateGameTime(0.5)
EndEvent

Function EnsureRegistered()
    if !RemovalToken
        return
    endif

    UDCustomDeviceMain loc_ud = Game.GetFormFromFile(0x0015E73C, "UnforgivingDevices.esp") as UDCustomDeviceMain
    if !loc_ud || !loc_ud.UD_QuestKeywords
        if !_loggedMissingUd
            Debug.Trace("GooBelt: UD not ready for token registration")
            _loggedMissingUd = True
        endif
        return
    endif

    if !loc_ud.UD_QuestKeywords.HasForm(RemovalToken)
        Keyword[] loc_tokens = new Keyword[1]
        loc_tokens[0] = RemovalToken
        loc_ud.InjectQuestKeywords(loc_tokens)
        Debug.Trace("GooBelt: registered removal token with UD")
    endif
EndFunction
