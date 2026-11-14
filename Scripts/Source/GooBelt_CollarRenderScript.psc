Scriptname GooBelt_CollarRenderScript extends GooBelt_DeviceRenderScript
; The Warded collar's rendered device.

Function InitPost()
    parent.InitPost()
    UD_DeviceType = "Collar"
EndFunction
