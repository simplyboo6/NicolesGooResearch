Scriptname GooBeltNative Hidden
{Natives of the optional SKSE plugin GooBeltNative.dll ("30 Tempering" in the installer). Call them only when
 SKSE.GetPluginVersion("GooBeltNative") > 0; without the DLL they are unbound.}

; The ExtraHealth (temper) of akItem's worn entry in akActor's inventory: 1.0 when it has none, -1.0 when it is not worn
; or an argument is None.
Float Function GetWornTemper(Actor akActor, Armor akItem) Global Native

; Copies akInventory's worn temper onto akRendered's worn entry (removing it for 1.0). True only when the value changed,
; and then the caller must unequip and re-equip akRendered for the engine to count it. Never equips anything itself.
Bool Function CopyWornTemper(Actor akActor, Armor akInventory, Armor akRendered) Global Native

; Writes afHealth as akItem's worn temper (removing it for 1.0). True only when the value changed; for a rendered copy the
; caller must then unequip and re-equip it. Never equips anything itself.
Bool Function SetWornTemper(Actor akActor, Armor akItem, Float afHealth) Global Native

; The highest temper over all of akItem's entries in akActor's inventory, worn or not: 1.0 when none has one, -1.0 when an
; argument is None.
Float Function GetMaxTemper(Actor akActor, Armor akItem) Global Native

; Keeps the aiKeep best copies of akItem in akActor's inventory and removes the rest (the quiet way: nothing is moved or
; dropped). Best is enchanted first, then the higher temper, then the worn copy. Rescans after each removal; at most 16 are
; removed per call. True when it removed anything. A copy with no extra data is taken first; which copy the engine takes
; when no extra list is named is reasoned, unverified. The caller sets UD's ignore flag first when DD would re-equip.
Bool Function RemoveWeakestCopies(Actor akActor, Armor akItem, Int aiKeep) Global Native

; The plugin's native interface version (2: RemoveWeakestCopies counts stacked copies and logs only listed removals).
Int Function GetVersion() Global Native
