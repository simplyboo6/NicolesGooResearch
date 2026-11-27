# T-probe 2 (native): does a temper value on the worn rendered copy raise the counted armor?

Historical. This describes the 0.3.159 probe build (`native/src/TemperProbe.cpp`, since removed). The `gbtemper` console command and the
`BetaComment` takeover no longer exist: since 0.3.160 `GooBeltNative.dll` is the optional tempering plugin
(`native/src/Tempering.cpp`, `docs/spec/devices/soul-goo.md` "Tempering (optional)"), which applies what this probe found. The
install steps, commands and the zip below no longer apply (`tools/build-native.sh` no longer builds `GooBeltNativeProbe.zip`).

`build/native/GooBeltNativeProbe.zip` (built by `tools/build-native.sh`) holds one file,
`SKSE/Plugins/GooBeltNative.dll`. It adds one console command, `gbtemper`, and nothing else: no hooks, no Papyrus,
no record changes. Source: `native/src/TemperProbe.cpp`.

## Install

1. MO2: Install a mod from archive, pick `build/native/GooBeltNativeProbe.zip`, name it `GooBelt Native Probe`, and
   enable it. MO2 may warn that the archive has no `Data` folder; the `SKSE` folder is already at the data root, so
   accept it as is.
2. Needs SKSE and Address Library All in One (both installed). Remove or disable the mod after the probe.
3. Make a save before `gbtemper apply`: it changes the worn item and unequips and re-equips a DD rendered device.

## Run

Wear an armored Soul-Goo piece (for example the Heavy Black Catsuit); it is not tempered, so use `seed`. Open the console (`~`) with nothing selected:

The recipes for tempering the armored pieces are gone, so nothing can be tempered at the forge; `seed` fakes it.
Sequence: `gbtemper read` -> note the armor figure in the inventory menu -> `gbtemper seed 1.5` -> `gbtemper apply`
-> wait about 4 s -> `gbtemper read` and check the inventory menu again.

1. `gbtemper read` (or `gbtemper`). Writes one line per worn GooBelt.esp armor, then the armor figures:
   - `XXXXXXXX 'name' slotless|slotted slots=... type=... piece=... keywords=[...] base=... itemArmorValue=... worn ExtraHealth=... temperFactor=... otherLists=[...]`
     (`temperFactor` is the ExtraTextDisplayData value Scrab's Papyrus Extender `GetTemperFactor` reads, `none` when absent)
   - `[read] DamageResist=... CalcArmorRating=... runtime armorRating=...`
2. `gbtemper seed 1.5` (value 1.0-2.0, default 1.5) writes that ExtraHealth onto each worn slotless GooBelt.esp
   inventory item that pairs with a worn slotted rendered piece, simulating the forge, then reads (`[after seed]`).
   It does not touch rendered items. Re-run it to change the value.
3. Close the menu, then `gbtemper apply`. It logs the same as `read`, then:
   - `inv -> rendered (piece): wrote ExtraHealth=..., worn list now reads ...` per pair
   - `[after write]` and `[after WornArmorChanged]` armor figures
   - after about 0.5 s: `UnequipObject returned ...`, `[after unequip]`
   - after about 1.5 s: `re-equipping the copy with ExtraHealth=...`
   - after about 3.5 s: the item lines again and `[after re-equip]`
4. Wait about 4 s, run `gbtemper read`, open the inventory menu once more and note its armor figure.

## What to look for

- **Can native code read the temper?** The slotless item's `worn ExtraHealth` is a number above 1.0 (for example
  1.1000 for Fine) when tempered, `none` when not. `none` on a tempered item means the temper lives somewhere else.
- **Does the rendered copy's value count?** Compare `DamageResist` and the inventory menu figure across `before write`,
  `after write`, `after WornArmorChanged` and `after re-equip`. A rise at `after write` or `after WornArmorChanged`
  means no re-equip is needed; a rise only at `after re-equip` means the rendered item must be re-equipped after a
  write; no rise anywhere means the rendered item's health does not feed the counted armor.
- `itemArmorValue` is the engine's per-item armor figure (the item card's number); on the slotted item it shows
  whether the engine applies the written health to that item at all.
- Whether UD or DD reacts to the unequip (a message, the device re-locking, a second re-equip): note it.

## Where the log is

`GooBeltNative.log` in the SKSE log folder of the Proton prefix:
`<SteamLibrary>/steamapps/compatdata/489830/pfx/drive_c/users/steamuser/Documents/My Games/Skyrim Special Edition/SKSE/GooBeltNative.log`.
Its first lines show the plugin version and `Installed console command gbtemper in place of BetaComment.`; if
that line is missing, check `skse64.log` in the same folder for the load result.
