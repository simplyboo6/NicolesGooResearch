Scriptname GooBelt_CuffsRenderScript extends GooBelt_DeviceRenderScript
; Serves both the Warded arm cuffs and leg cuffs. UD_CustomArmCuffs/LegCuffs_RenderScript are not used because
; they add tie-up behaviour these inert cuffs must not have.

Function InitPost()
    parent.InitPost()
    UD_DeviceType = "Cuffs"
EndFunction
