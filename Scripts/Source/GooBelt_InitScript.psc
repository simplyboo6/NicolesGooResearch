Scriptname GooBelt_InitScript extends Quest

Keyword Property RemovalToken Auto
GlobalVariable Property DwemerImplantFound Auto

Bool _loggedMissingUd = False

Event OnInit()
    RegisterForSingleUpdate(5.0)
EndEvent

Event OnUpdate()
    EnsureRegistered()
EndEvent

; Debug-only install path for the slotless Dwemer Implant (docs/spec/devices/implant.md): cqf GooBelt_InitQuest InstallImplant.
Function InstallImplant()
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return
    endif

    Armor loc_inventory = Game.GetFormFromFile(GooBelt_FormIds.ImplantInventoryId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
    Armor loc_rendered = Game.GetFormFromFile(GooBelt_FormIds.ImplantRenderedId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
    if !loc_inventory
        Debug.Notification("The Dwemer Implant records are missing.")
        return
    endif
    if loc_rendered && loc_player.GetItemCount(loc_rendered) > 0
        Debug.Notification("The Dwemer Implant is already installed.")
        return
    endif

    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !loc_libs
        Debug.Notification("Devious Devices is not ready.")
        return
    endif
    loc_libs.LockDevice(loc_player, loc_inventory)
    ; A property added after a save was made can be None on that save's Init quest instance; resolve it at runtime then.
    GlobalVariable loc_found = DwemerImplantFound
    if !loc_found
        loc_found = GooBelt_Utils.DwemerImplantFound()
    endif
    if loc_found
        loc_found.SetValue(1)
    endif
    Debug.Notification("The Dwemer Implant settles into place.")
EndFunction

Function EnsureRegistered()
    if !RemovalToken
        return
    endif

    UDCustomDeviceMain loc_ud = GooBelt_Utils.UdMain()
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
