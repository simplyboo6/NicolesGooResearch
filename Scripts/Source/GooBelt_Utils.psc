Scriptname GooBelt_Utils Hidden
; Global helpers and form lookups shared by our scripts. Form IDs must match tools/GooBelt.Records/Data/FormIds.cs.
; Globals cannot read AutoReadOnly properties, so the constants are functions. Lookups are resolved at runtime
; rather than held in properties: a property added after a save was made is not filled on that save's instance.

zadLibs Function DdLibs() Global
    return Game.GetFormFromFile(0xF624, "Devious Devices - Integration.esm") as zadLibs
EndFunction

UDCustomDeviceMain Function UdMain() Global
    return Game.GetFormFromFile(0x15E73C, "UnforgivingDevices.esp") as UDCustomDeviceMain
EndFunction

GooBelt_WardedMonitorScript Function WardedMonitor() Global
    return Game.GetFormFromFile(0x86B, "GooBelt.esp") as GooBelt_WardedMonitorScript
EndFunction

GooBelt_BondageMonitorScript Function BondageMonitor() Global
    return Game.GetFormFromFile(0x8AD, "GooBelt.esp") as GooBelt_BondageMonitorScript
EndFunction

; The panel gag's plug test, the same as UD's isPlugged: a faction rank of 0 means the plug is out.
Bool Function GagPlugged(Actor akActor) Global
    UDCustomDeviceMain loc_main = UdMain()
    return loc_main && akActor.GetFactionRank(loc_main.zadGagPanelFaction) != 0
EndFunction

; True while the player's bondage mode is on. The literal must match GooBelt_BondageMonitorScript.ActiveKey.
Bool Function IsBondageActive(Actor akActor) Global
    return akActor && StorageUtil.GetIntValue(akActor, "GooBelt_BondageActive", 0) == 1
EndFunction

; The arm restraints of bondage mode by kind: 0 armbinder, 1 boxbinder, 2 butterfly, 3 the invisible binding.
Int Function BondageRestraintCount() Global
    return 4
EndFunction

Int Function BondageBindingKind() Global
    return 3
EndFunction

Armor Function BondageRestraintRendered(Int aiKind) Global
    if aiKind == 0
        return GooBeltArmor(0x8AF)
    elseif aiKind == 1
        return GooBeltArmor(0x8B1)
    elseif aiKind == 2
        return GooBeltArmor(0x8B3)
    elseif aiKind == 3
        return GooBeltArmor(0x8B5)
    endif
    return None
EndFunction

Armor Function BondageRestraintInventory(Int aiKind) Global
    if aiKind == 0
        return GooBeltArmor(0x8AE)
    elseif aiKind == 1
        return GooBeltArmor(0x8B0)
    elseif aiKind == 2
        return GooBeltArmor(0x8B2)
    elseif aiKind == 3
        return GooBeltArmor(0x8B4)
    endif
    return None
EndFunction

; The kind of the arm restraint the actor wears, or -1 when none.
Int Function WornArmRestraintKind(Actor akActor) Global
    Int loc_kind = 0
    while loc_kind < BondageRestraintCount()
        Armor loc_rendered = BondageRestraintRendered(loc_kind)
        if loc_rendered && akActor.GetItemCount(loc_rendered) > 0
            return loc_kind
        endif
        loc_kind += 1
    endwhile
    return -1
EndFunction

; The Warded arm cuffs' rendered record (GooBelt_WardedArmCuffs_Rendered).
Int Function WardedArmCuffsRenderedId() Global
    return 0x86D
EndFunction

Bool Function WearsWardedArmCuffs(Actor akActor) Global
    Armor loc_cuffs = GooBeltArmor(WardedArmCuffsRenderedId())
    return loc_cuffs && akActor.GetItemCount(loc_cuffs) > 0
EndFunction

; On every rendered and inventory record of ours, so our own devices can be told apart from other mods'.
Keyword Function DeviceKeyword() Global
    return Game.GetFormFromFile(0x801, "GooBelt.esp") as Keyword
EndFunction

Armor Function GooBeltArmor(Int aiFormId) Global
    return Game.GetFormFromFile(aiFormId, "GooBelt.esp") as Armor
EndFunction

Int Function WardedBeltRenderedId() Global
    return 0x806
EndFunction

Int Function WardedBraRenderedId() Global
    return 0x808
EndFunction

Int Function EvolvingBeltRenderedId() Global
    return 0x87D
EndFunction

Int Function SoulGooCatsuitRenderedId() Global
    return 0x8A1
EndFunction

Int Function SoulGooGlovesRenderedId() Global
    return 0x8A3
EndFunction

Int Function SoulGooBootsRenderedId() Global
    return 0x8A5
EndFunction

Int Function SoulGooHoodRenderedId() Global
    return 0x8A7
EndFunction

; The plugs and piercings a cover makes inaccessible.
Keyword[] Function BlockableKeywords(zadLibs akLibs) Global
    Keyword[] loc_keywords = new Keyword[4]
    loc_keywords[0] = akLibs.zad_DeviousPlugAnal
    loc_keywords[1] = akLibs.zad_DeviousPlugVaginal
    loc_keywords[2] = akLibs.zad_DeviousPiercingsVaginal
    loc_keywords[3] = akLibs.zad_DeviousPiercingsNipple
    return loc_keywords
EndFunction

; None entries are skipped, since a keyword property can be unfilled.
Bool Function HasAnyKeyword(Form akForm, Keyword[] akKeywords) Global
    Int loc_index = 0
    while loc_index < akKeywords.Length
        if akKeywords[loc_index] && akForm.HasKeyword(akKeywords[loc_index])
            return True
        endif
        loc_index += 1
    endwhile
    return False
EndFunction
