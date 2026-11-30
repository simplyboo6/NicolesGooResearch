Scriptname GooBelt_AutonomousBeltRenderScript extends GooBelt_DeviceRenderScript
{The Autonomous Master's belt, mandatory for the contract. A real DD belt that seals the wearer and gives the Master its discipline
 shock when the implant cannot. The plugs and piercings are separate UD devices (GooBelt_AutonomousPlugRenderScript and
 GooBelt_AutonomousPiercingRenderScript); the belt itself never vibrates or inflates anything.}

String Function ShockKey() Global
    return "GooBelt.Autonomous.BeltShock"
EndFunction

Function PlugShock()
    Actor loc_wearer = GetWearer()
    if !loc_wearer || !libs
        return
    endif
    libs.shockeffect.RemoteCast(loc_wearer, loc_wearer, loc_wearer)
    if !OrgasmSystem.HaveOrgasmChange(loc_wearer, ShockKey())
        OrgasmSystem.AddOrgasmChange(loc_wearer, ShockKey(), 0x80004, 0x200, -2.0)
    else
        OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, ShockKey(), 1, -2.0, 1)
        OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, ShockKey(), 7, 0.0, 1)
    endif
    OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, ShockKey(), 9, -(35.0 / 8.0), 1)
EndFunction

; Drops the discipline shock's timed change early.
Function StopBeltShock()
    Actor loc_wearer = GetWearer()
    if loc_wearer
        OrgasmSystem.RemoveOrgasmChange(loc_wearer, ShockKey())
    endif
EndFunction

Function onRemoveDevicePost(Actor akActor)
    StopBeltShock()
    parent.onRemoveDevicePost(akActor)
EndFunction
