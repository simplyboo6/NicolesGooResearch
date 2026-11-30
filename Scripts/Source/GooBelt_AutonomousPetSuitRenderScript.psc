Scriptname GooBelt_AutonomousPetSuitRenderScript extends GooBelt_DeviceRenderScript
{The Autonomous Master's temporary Pet suit. Its DD Expansion source record carries the suit's slow effect; this script only
 provides the unremovable contract guard, so no second speed effect is added.}

Function InitPost()
    parent.InitPost()
    UD_ActiveEffectName = "Pet Suit"
EndFunction
