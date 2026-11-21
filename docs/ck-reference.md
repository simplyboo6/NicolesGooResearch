# Creation Kit reference

Reusable CK how-to for the manual source `assets/ck/GooBelt.esp`. The farmhouse, its interior, the
map marker and the navmesh are built; this file keeps what is worth reusing when they are edited.
Source layout, stubs and tooling flags: `assets/ck/README.md`. Nicole's face export:
`docs/ck-nicole-face.md`.

## Rules for every CK session

- Edit `assets/ck/GooBelt.esp` directly and rebuild; never edit `build/GooBelt.esp`. Only
  `Skyrim.esm` is needed as a master; the build rejects any master not in `GameForms.Masters`.
- **File → Data...**, tick `Skyrim.esm`, select `GooBelt.esp`, **Set as Active File**. Save only
  `GooBelt.esp`; decline if CK offers to save `Skyrim.esm`.
- After each save, `git status` and `git diff --stat`: only `assets/ck/GooBelt.esp` changes.
- New CK records land at FormIDs `>= 0x1000`. Do not compact or reindex.
- Do not delete the grid 37,10 cell (`0000B474`), its landscape or all of its navmesh; the verifier
  checks that the cell exists and has both.
- Do not delete or recreate `GooBelt_JournalRef` or `GooBelt_NicoleRef`;
  move them with `Ctrl+M` (below). Keep both persistent, and keep Nicole initially disabled (the
  verifier fails otherwise; the quest controller enables her at stage 50).
- Validate: `dotnet run --project tools/GooBelt.Records -- --verify-source`, then build once
  (`BUILDING.md`).

## Keys

Render Window (default mapping):

| Key | Action |
|---|---|
| left-click drag | move on the X/Y plane |
| hold `Z` / `X` / `C` | constrain movement or rotation to the Z / X / Y axis |
| right-click drag | rotate |
| `E` / `W` / `2` | translation / rotation / scale gizmo |
| `G` | toggle gizmo between world and local |
| `F` | drop selection to the ground |
| `Q` / `Ctrl+Q` / `Shift+Q` | grid snap / rotation snap / reference snap |
| `T` / `Shift+F` / `C` | top view / center camera / cycle views |
| `1` / `Alt+1` | cycle visibility (normal, transparent, hidden) / unhide all |
| `Ctrl+C` / `Ctrl+V` | copy / paste (paste creates a **new** reference and FormID) |
| `Ctrl+M` / `Ctrl+Shift+M` | move the copied reference keeping its FormID / same, keeping coordinates |
| `Ctrl+D` | duplicate (new FormID) |
| `Delete`, `Ctrl+Z` / `Ctrl+Y` | delete, undo / redo |
| `Ctrl+F` / `F3` | find / find next |
| `Ctrl+L` | load the selected object's parent cell |
| `Ctrl+S` | save the active plugin |

Navmesh mode: `Ctrl+E` enter/leave, `Shift+C` navmesh only, `T`/`V`/`G` triangles/vertices/edges,
`A` create triangle, `R` delete, `F` drop vertices, `Q` merge vertices, `S` flip edge, `Ctrl+F` check,
`Ctrl+1` finalize cell, `Ctrl+2` find cover edges, `Ctrl+P` portal mode.

## Placing the exterior

The farmhouse is the static `Farmhouse01Snow` (Object Window, WorldObjects, Static, filter
`farmhouse`) in the Tamriel grid 37,10 cell (Cell View, worldspace `Tamriel`). Do not scale it
(`S`): scaling breaks collision and navmesh. On sloped ground pick a flatter spot, flatten the
terrain (`H`) under the footprint, or hide the gap with `Rock`/`Cliff` statics; terrain edits are
saved in the source and copied by the build. The door is a separate record: find the base vanilla
pairs with the building (right-click the static, **Use Info**, open a reference, `Ctrl+L`, read the
door's Base Object), place the same base in our cell, tick **Persistent Reference**, and set its
Teleport to the interior door. The forge, smelter, enchanting table and desk are CK-owned scene
content: freely movable, FormIDs unchanged, not verifier-required.

## Faction ownership

The house is owned through `GooBelt_NicoleHouseFaction` ("Nicole's Household") rather than
by Nicole, so the player can be welcomed by membership. The faction is code-owned so code has a typed
`FormKey`; the source carries a stub with the same EditorID and FormID that Mutagen overwrites. Do not
create a new faction in CK (it would get `>= 0x1000`), and do not add Nicole through the CK Factions
tab (it crashed CK); her rank-0 membership is added in code (`Records/Npcs.cs` `AddHouseFactionRank`).
In the faction dialog, **Can Be Owner** must be ticked or CK does not list it in the Owner dropdown;
leave the other flags default with a single empty-named rank 0. If it is missing from the picker,
save and reopen, or run `--add-source-stubs`. Set the owner (rank 0) on the interior cell, the bed
and every pasted ref that had a vanilla owner. Expected in game: the player is trespassing alone in
the house and Nicole's containers show a steal prompt, until the stage-50 welcome adds the player.

## The interior (`GooBeltNicoleHouseInterior`, "Nicole's House")

- Cell View, right-click, **New**. Lighting Template, Image Space and Acoustic Space copy the Loreius
  Farm interior (without a lighting template the room is black). Location
  `GooBelt_NicoleHouseLocation` (source-owned; never a vanilla location). Owner = the faction, rank 0.
  No cell template; leave **Public Area** off.
- Layout: copy the vanilla Loreius Farm interior (`Ctrl+F` `Loreius`, `Ctrl+L`, select all,
  `Ctrl+C`; in the new cell `Ctrl+V`; interiors share one local origin). Clean up: re-owner refs to the
  faction, delete refs tied to vanilla quests/scripts (vendor chests, safes, alias-bound furniture), and
  clear or re-point **Enable Parent** and **Linked Ref** fields that point at refs left in Loreius.
- Double bed: keep one if the copy has one, otherwise copy a double bed ref from a vanilla interior.
  `F` to drop it, owner = the faction, clear floor space in front, and navmesh under the pillow side or
  Nicole never uses it. Her four code-owned packages (`Records/Packages.cs`) drive her movement; the
  sleep package targets the interior cell, and `GooBelt_NicoleRef`'s placement only sets her spawn.
- Doors: interior door persistent, just inside the wall, rotated so arrivals face the room. Each door
  stores its own teleport destination, so set exterior to interior and interior to exterior. A correctly
  linked load door shows a green portal triangle once navmesh is finalized (`Ctrl+P`); no portal almost
  always means one side has no navmesh.
- In game: `coc GooBeltNicoleHouseInterior` for a fast entry while iterating.

## Moving the journal and Nicole (FormID-safe)

A normal paste creates a new reference and fails the build ("appears 2 times" or "must keep
FormID"). Use move-paste:

1. Select the ref in the exterior cell (`Ctrl+F` finds it by EditorID) and `Ctrl+C`.
2. Switch to the interior cell and press **`Ctrl+M`** ("move clipboard references, does not create a
   copy"; `Ctrl+Shift+M` keeps the coordinates).
3. Double-click the moved ref and confirm the FormID is unchanged from before the move
   (Nicole). If not, `Ctrl+Z` and do not save.
4. Tick **Persistent Reference** if it lost the flag; for Nicole keep **Initially Disabled**.

Quest aliases and the quest marker are bound to these refs by FormKey, so the marker follows the
journal and no code change is needed. Never use `Ctrl+M` on a vanilla XMarker or another vanilla
persistent reference: it moves the original record and can break other cells and quests. If `Ctrl+M`
ever yields a new FormID, the fallback is xEdit: change the reference's **Cell** field to the target
cell, keep the FormID, adjust the position, save, and reopen CK.

## Navmesh

Prefer no exterior navmesh edit: adjust placements, or add `L_NAVCUT` collision primitives around
obstructions. Where an edit is needed (exterior cell under the new building, or the new interior):

1. Select the cell, `Ctrl+E`, `Shift+C` to see only navmesh.
2. Exterior: delete triangles inside the building footprint only (`R`), keeping vertices along the
   cell borders aligned with the neighboring cells; add a walkable strip from the existing path to the
   threshold (`V` vertices, select three or four, `A`; `F` drops them). Interior: draw the first quad
   with a right-drag, then `V`/`T`/`G`; cover the whole walkable floor, including the strip in front of
   the bed and the door.
3. `Ctrl+F` Check Navmeshes and fix the reports, `Ctrl+2` Find Cover Edges, `Ctrl+1` Finalize Current
   Cell's Navmeshes, `Ctrl+E` to leave, `Ctrl+S`.

Never use **Finalize Full Worldspace** on Tamriel, nor **Remove Cell Navmeshes** unless rebuilding the
cell from scratch. The navmesh toolbar's **Open Navmesh Generation Dialog** can generate a starting
mesh to review and fix by hand. xEdit can repair deleted navmesh but cannot generate a usable
replacement. Sources: [CK navmesh](https://skyrimck.uesp.net/wiki/Category:Navmesh),
[NAVCUT](https://skyrimck.uesp.net/wiki/NAVCUT).

## Map marker

`GooBelt_NicoleHouseMapMarker` is one placed reference that provides both the map waypoint and the
fast-travel destination:

| Property | Value |
|---|---|
| Base object | vanilla `MapMarker` (`Skyrim.esm:0x00000010`) |
| EditorID / map name | `GooBelt_NicoleHouseMapMarker` / `Nicole's Farmhouse` |
| Marker type | `Farm` |
| Flags | `None` (0): starts undiscovered; discovering it enables fast travel, like vanilla markers |
| Persistent / initially disabled | yes / no |

It sits on flat ground just outside the exterior door, between the forge and the smelter, further
from the house than the door's arrival point, and not inside a station, the house or a rock (`T` for
a top-down view, `F` to drop it). The location `GooBelt_NicoleHouseLocation` is source-owned (manual
FormID), both cells link it, and its `WorldLocationMarkerRef` is bound to the marker; do not
create a second Location or marker. Do not move the exterior door or change its teleport destination
when adjusting the marker.

### Repair

If the location's marker link regresses, run
`dotnet run --project tools/GooBelt.Records -- --repair-house-marker`. It binds the location to
`GooBelt_NicoleHouseMapMarker` and removes a moved override of the vanilla XMarker
`Skyrim.esm:0x000FB1D0` from the source. The marker record must still be the single placed reference
with that EditorID, persistent, with the `MapMarker` data, the name `Nicole's Farmhouse`, type `Farm`
and flags `None`; the repair also clears the flags. Inspect it after a build with
`dotnet run --project tools/GooBelt.Records -- --dump build/GooBelt.esp` (base `00000010:Skyrim.esm`,
persistent flag, position).

The marker starts undiscovered, so it is not on the map until the player discovers the farmhouse
(the "Discovered: Nicole's Farmhouse" notification); fast travel is available once the player has
discovered the marker. If it never appears after discovery, check the source binding
(`--repair-house-marker`), the type, and that the saved source was rebuilt into the output.

## In-game checklist

The open farmhouse checks live in the "Open work" section of `PLAN.md`; in short: the house sits on the ground, nothing floats,
the doors work both ways, the journal is readable and its quest marker points inside, Nicole paths
through the door and uses the bed, followers can enter and leave, the room is lit like the vanilla
house, and **Nicole's Farmhouse** is absent from the map at the start, appears once discovered, and then fast travel arrives outside the door.
