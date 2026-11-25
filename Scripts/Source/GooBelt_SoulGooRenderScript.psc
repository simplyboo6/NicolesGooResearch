Scriptname GooBelt_SoulGooRenderScript extends GooBelt_DeviceRenderScript
; Serves the Black Soul-Goo catsuit, gloves, boots and hood (the belt uses GooBelt_BeltRenderScript), and Nicole's large ball gags (bondage mode: no
; plug, unlike the player's panel gag, which has GooBelt_SoulGooGagRenderScript).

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
