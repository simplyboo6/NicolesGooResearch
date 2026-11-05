# Replacing the shack with a snowy farmhouse (exterior)

This guide assumes you have never used Creation Kit (CK). It converts the exterior at the
Yngol Barrow site from the modular `GooBelt_ShackPart_*` shell to the vanilla snowy farmhouse
static `Farmhouse04Snow`, and leaves the interior, ownership, bed, and the journal/Nicole move to
`docs/ck-farmhouse-interior.md`.

Edit the tracked manual source `assets/ck/GooBelt.esp` directly in CK and rebuild. The build
merges that source into the generated ESP: the worldspace, cells, placed references, and navmesh
are copied as authored, the source NPC supplies Nicole's appearance/template data, and the journal
stub is replaced by the Mutagen journal. See `assets/ck/README.md`.

This guide supersedes `docs/manual-shack-placement.md` for the exterior conversion. That document
is retained for the shack-era steps and background.

## What changes

| Change | Detail |
|---|---|
| Deleted refs | the 26 refs whose EditorID starts `GooBelt_ShackPart_` (walls, roof, frames, door) |
| Added refs | `Farmhouse04Snow` static and one exterior door (new CK records, FormIDs `>= 0x1000`) |
| Kept refs | `GooBelt_Forge`, `GooBelt_Smelter`, `GooBelt_EnchantingTable`, `GooBelt_Desk`, `GooBelt_JournalRef`, `GooBelt_NicoleRef` |
| Kept cell | Tamriel grid 37,10 (`0000B474`), including its landscape and navmesh |

## Before you start

- Commit or stash the repo, and keep a save you can return to.
- Make sure the verifier relaxation has landed first. `Verify/ContentVerifier.cs` currently
  asserts that at least **32** placed refs still exist in the legacy range `0x814`-`0x833` — that
  is exactly the 26 shell parts plus the four stations, the journal, and Nicole. Deleting the
  shell before the check is relaxed makes the build fail (safely). This is tracked in `TODO.md`.
- Only `Skyrim.esm` is needed as a master. The build rejects any master that is not already in
  `GameForms.Masters`.
- Do not delete the grid 37,10 cell, its landscape, or all of its navmesh: the verifier checks
  that the cell exists and still has both.
- Do not move `GooBelt_JournalRef` or `GooBelt_NicoleRef` in this pass; the interior guide moves
  them with a FormID-safe method.
- New CK records automatically land at FormIDs `>= 0x1000`. Do not compact or reindex.

## 1. Open the plugin

1. Launch Creation Kit from the same MO2/Proton setup you play with.
2. **File → Data...**, tick `Skyrim.esm`, select the source `GooBelt.esp`, click
   **Set as Active File**, then **OK**.
3. Only save `GooBelt.esp`. If CK offers to save `Skyrim.esm`, decline.
4. After each save, run `git status` and `git diff --stat`: only `assets/ck/GooBelt.esp` should
   change, and only one master should be listed in it.

## 2. Clear the old shell

1. Open **Cell View**, switch **Worldspace** to `Tamriel`, and select the wilderness cell at grid
   **37,10**.
2. Select each `GooBelt_ShackPart_*` ref and press `Delete`. To select several at once, drag a
   selection box on empty space with the left mouse button, then Ctrl-click a ref to remove it from
   the selection again (if your CK build does not marquee-select, delete them one at a time).
   `Ctrl+F` and searching `GooBelt_ShackPart` lists them if you lose one. `Ctrl+Z` undoes a delete.
3. Leave `GooBelt_Forge`, `GooBelt_Smelter`, `GooBelt_EnchantingTable`, `GooBelt_Desk`,
   `GooBelt_JournalRef`, and `GooBelt_NicoleRef` in place for now.

## 3. Place `Farmhouse04Snow`

1. Open the **Object Window** (`View → Object Window`), go to **WorldObjects → Static**, and type
   `farmhouse` in the filter. The snowy variants are the ones with a `Snow` suffix; confirm the
   preview shows the intact building you want before placing it.
2. Drag `Farmhouse04Snow` into the Render Window.
3. Position and rotate it:
   - left-click drag moves it on the horizontal plane;
   - hold `Z` while dragging to move it vertically only (`X` and `C` constrain to the other axes);
   - right-click drag rotates it; `W` toggles the rotation gizmo, `E` the translation gizmo;
   - `Q` toggles grid snap, `Ctrl+Q` toggles rotation snap, `Shift+Q` snaps it to another ref;
   - `F` drops it onto the ground;
   - `T` gives a top-down view and `Shift+F` centres the camera on it.
   For the final alignment, double-click it and type the exact position/rotation values.
4. Do not scale it (`S`). Scaling a building breaks collision and navmesh assumptions.
5. The ground here is sloped. If the base floats or sinks, either pick a flatter spot, flatten the
   ground in the landscape editor (`H`) under the footprint, or hide the gap with `Rock`/`Cliff`
   statics. Terrain edits are saved in the source and copied by the build, so they survive.
6. Face the door opening toward the approach path and leave room for the forge/smelter.

## 4. Add the door

The prefab is only the shell; the door is a separate record and must match the frame.

1. Find the door base that vanilla pairs with this building: select `Farmhouse04Snow` in the
   Object Window, right-click it, and choose **Use Info**. CK lists the references that use the
   static; double-click one and press `Ctrl+L` to load that cell.
2. In that cell, select the building's door and read its **Base Object** in the reference dialog.
3. Drag that same base object from the Object Window into our cell and seat it in the frame.
4. In the door's reference dialog:
   - tick **Persistent Reference**;
   - leave **Teleport** alone until the interior exists (see
     `docs/ck-farmhouse-interior.md`, step 5).
5. Seat it with `F` or the numeric position fields. Check that the door leaf closes into the frame
   and that the handle is on a sensible side.

## 5. Keep the crafting furniture

`GooBelt_Forge`, `GooBelt_Smelter`, `GooBelt_EnchantingTable`, and `GooBelt_Desk` can be moved
freely; their FormIDs do not change, and no code depends on their coordinates. A forge and smelter
outside under a lean-to and the enchanting table and desk inside is the intended layout, but this
pass only has to leave them reachable and not clipping into the new walls.

Do not delete them: the relaxed verifier check will require all four by EditorID.

## 6. Rebuild the exterior navmesh

The vanilla cell already has navmesh, but the new building now sits on top of it.

1. Select the grid 37,10 cell, then press `Ctrl+E` for navmesh mode.
2. `Shift+C` hides everything except navmesh so the triangles are visible.
3. `T` selects triangles, `V` vertices, `G` edges.
4. Delete triangles that are now inside the building footprint with `R`. **Only inside the
   footprint**: vertices along the cell borders must stay aligned with the neighbouring cells, so
   do not tear the mesh away from them.
5. Add a walkable strip from the existing path to the threshold: place vertices with `V`, select
   three or four, and press `A` to create a triangle or quad. `F` drops selected vertices to the
   ground.
6. `Ctrl+1` **Finalize Current Cell's Navmeshes**, `Ctrl+2` **Find Cover Edges**, `Ctrl+F`
   **Check Navmeshes** and fix what it reports.
7. `Ctrl+E` to leave navmesh mode, then `Ctrl+S`.

Do not use **Finalize Full Worldspace** on Tamriel, and do not use **Remove Cell Navmeshes** unless
you intend to rebuild the whole cell's navmesh from scratch. If the result is a mess, the navmesh
toolbar's **Open Navmesh Generation Dialog** can generate a starting mesh for the cell; review and
fix it by hand, then finalize and check again.

## 7. Save, verify, build

- `Ctrl+S`, then commit `assets/ck/GooBelt.esp`.
- Validate the source:
  `dotnet run --project tools/GooBelt.Records -- --verify-source`.
- Build once with `tools/build-package.sh <version>` and read the manifest.
- If the build reports the legacy-reference count, the verifier relaxation has not landed yet.
  Do not work around it by keeping the old shell pieces.

## 8. In-game checkpoint

- Walk to the site: the house sits on the ground, nothing floats, the door threshold is usable.
- The forge, smelter, enchanting table, and desk are reachable and not clipping.
- Nicole still spawns and paths outside until she is moved inside.
- No missing-mesh purple objects and no obvious lighting rot around the building.

## Key reference

Render Window keys used above (default mapping):

| Key | Action |
|---|---|
| left-click drag | move on the X/Y plane |
| hold `Z` / `X` / `C` | constrain movement or rotation to the Z / X / Y axis |
| right-click drag | rotate |
| `E` / `W` / `2` | translation / rotation / scale gizmo |
| `G` | toggle gizmo between world and local |
| `F` | drop selection to the ground |
| `Q` / `Ctrl+Q` / `Shift+Q` | grid snap / rotation snap / reference snap |
| `T` / `Shift+F` / `C` | top view / centre camera / cycle views |
| `1` / `Alt+1` | cycle visibility (normal, transparent, hidden) / unhide all |
| `Ctrl+C` / `Ctrl+V` | copy / paste (paste creates a new reference) |
| `Ctrl+M` / `Ctrl+Shift+M` | move the copied reference, keeping its FormID / same, keeping coordinates |
| `Ctrl+D` | duplicate |
| `Delete` | delete selection |
| `Ctrl+Z` / `Ctrl+Y` | undo / redo |
| `Ctrl+F` / `F3` | find / find next |
| `Ctrl+L` | load the selected object's parent cell |
| `Ctrl+S` | save the active plugin |

Navmesh mode keys: `Ctrl+E` enter/leave, `Shift+C` navmesh only, `T`/`V`/`G` triangles/vertices/
edges, `A` create triangle, `R` delete, `F` drop vertices, `Q` merge vertices, `S` flip edge,
`Ctrl+F` check, `Ctrl+1` finalize cell, `Ctrl+2` find cover edges.
