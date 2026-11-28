Scriptname GooBelt_SoulGooRenderScript extends GooBelt_DeviceRenderScript
; Serves the Black Soul-Goo catsuit, gloves, boots and hood (the belt uses GooBelt_BeltRenderScript). It also still serves a copy of Nicole's
; gag from before the large ball gags were shared with the player (GooBelt_BondageGagRenderScript): see ApplyNicoleGagExpression.

Function InitPost()
    parent.InitPost()
    ; The UD device type follows the primary keyword the ESP sets for each piece.
    if UD_DeviceKeyword == libs.zad_DeviousSuit
        UD_DeviceType = "Suit"
    elseif UD_DeviceKeyword == libs.zad_DeviousGloves
        UD_DeviceType = "Gloves"
    elseif UD_DeviceKeyword == libs.zad_DeviousBoots
        UD_DeviceType = "Boots"
    elseif UD_DeviceKeyword == libs.zad_DeviousHood
        UD_DeviceType = "Hood"
    elseif UD_DeviceKeyword == libs.zad_DeviousGag
        UD_DeviceType = "Gag"
    endif
EndFunction

; LEGACY, for the Nicole-only gag copies old saves still carry with this script (the gags are GooBelt_BondageGagRenderScript now; a one-time
; refit in GooBelt_QuestController replaces them). Nicole's gag: DD NG shows an NPC's gag expression only from its native update, which sets the mouth once every iNPCUpdateTime frames
; (DeviousDevices.ini [GagExpression], default 120) and only while GagExpression.bNPCsEnabled is on (DeviousDevicesNG src/UpdateManager.cpp:92-95,
; src/Expression.cpp:392-424). So the expression is also set here when the gag finishes locking (UD_CustomDevice_RenderScript.psc:1044) and on every
; UD update of the device, the same zadLibs.ApplyGagEffect call DD makes (zadexpressionlibs.psc:266-275). Only her gag does this: the other
; devices of this script have no mouth effect, and the player's own gags are updated by DD every 500 ms.
Function ApplyNicoleGagExpression()
    Actor loc_wearer = GetWearer()
    if NicoleOnly && UD_DeviceType == "Gag" && loc_wearer && loc_wearer != Game.GetPlayer()
        libs.ApplyGagEffect(loc_wearer)
    endif
EndFunction

Function InitPostPost()
    parent.InitPostPost()
    ApplyNicoleGagExpression()
EndFunction

Function OnUpdatePost(Float timePassed)
    parent.OnUpdatePost(timePassed)
    ApplyNicoleGagExpression()
EndFunction
