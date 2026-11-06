# Moving Nicole's Shack in Creation Kit

This guide assumes you have never used Creation Kit (CK). It covers moving the shack, its
furniture, Nicole, the journal, and the objective marker, plus rebuilding the exterior navmesh.

> **Superseded for the farmhouse conversion.** The modular shack has been replaced by
> `Farmhouse01Snow` with the Loreius Farm interior; use `docs/ck-farmhouse-exterior.md` and
> `docs/ck-farmhouse-interior.md` for that work. This document is retained for the shack-era steps
> and background.

Edit the partial manual source `assets/ck/GooBelt.esp` directly in CK and rebuild. The build
merges that source into the generated ESP. The source contains the manual scene plus three
code-visible stubs (`GooBelt_Nicole` 0x811, `GooBelt_Journal` 0x810,
`GooBelt_NicoleHouseFaction` 0x854); the source NPC supplies appearance/template data and the
journal and faction stubs are replaced by the Mutagen records. Insert or repair the code-owned
stub, including `Can Be Owner`, with `--add-source-stubs`. Everything else in the scene is copied
generically. See
`assets/ck/README.md`.

## Before you start

- Make a backup copy of `assets/ck/GooBelt.esp` and a save you can return to.
- Put the source file in a development MO2 mod or the CK Data folder as `GooBelt.esp`; do not
  edit the generated `build/GooBelt.esp`.
- Use the same mod setup/load order you play with.
- Keep `Skyrim.esm` **read-only**. Only save the source `GooBelt.esp`.
- The shack is in the wilderness exterior cell **grid 37,10** (`0000B474`), just northwest of **Yngol Barrow**. It has no EditorID; find it by FormID or grid coordinates. It is a real cell override, not a runtime-spawned object.

> **Conflict warning:** `GooBelt.esp` overrides `YngolBarrowExterior`. If another mod also
> edits that cell, you will need to resolve the conflict in xEdit/CK.

## The objects and their EditorIDs

You do not need to remember FormIDs while working; search for the EditorID in the Cell View or
click the object in the Render Window.

| EditorID | What it is | Starting position |
|---|---|---|
| `GooBelt_ShackPart_*` | modular shack shell (walls/roof/frames/door) | around `(153600, 43008, -13900)` |
| `GooBelt_Forge` | forge | `(153750, 43100, -13900)` |
| `GooBelt_Smelter` | smelter | `(153450, 43100, -13900)` |
| `GooBelt_EnchantingTable` | enchanting table | `(153750, 42800, -13900)` |
| `GooBelt_Desk` | desk | `(153500, 42800, -13900)` |
| `GooBelt_JournalRef` | Nicole's journal | `(153500, 42800, -13825)` |
| `GooBelt_NicoleRef` | Nicole | `(153650, 43100, -13900)` |

The positions in the table are the original generated baseline; read the current values from
the reference dialog. Nicole starts **initially disabled** and is enabled by the quest at
stage 40. Keep that flag when moving her. Her source NPC record owns appearance, Trait, and
template data; code applies her gameplay fields after the merge.

## Open the plugin

1. Launch Creation Kit from the same MO2/Proton setup you use for Skyrim.
2. If the **Data** window does not open by itself, click **File → Data...** in the CK menu bar.
3. In the **Data** window, make sure `Skyrim.esm` is loaded. The source needs no code masters;
   add any asset masters only if the scene uses them.
4. Select the source `GooBelt.esp`, click **Set as Active File**, then click **OK** and wait for
   CK to load.

If CK asks about backup files or missing assets, read the message. Missing assets from other
mods are usually warnings; do not let CK overwrite `Skyrim.esm`.

## Find the cell and the objects

1. Open **Cell View** (`World > Cell View` if it is not already open).
2. In the **Cell View** window, change the **Worldspace** selector from **Interiors** to
   **Tamriel**. Exterior cells are not in the interior-cell list.
3. Find the wilderness cell at **grid 37,10** (FormID `0000B474`). It has no EditorID, so
   select it by cell coordinates or FormID. Do not use the interior cell `YngolBarrow01`.
4. The cell appears in the **Render Window**.
5. Select the `GooBelt_ShackPart_*` shell pieces by clicking them in the Render Window. If
   objects overlap, use the Cell View list or hide other objects temporarily.
6. Use the reference dialog to read or type exact position/rotation values.

## Move and rotate an object

1. Click an object to select it.
2. Left-click drag to move it on the horizontal plane, or hold `Z` while dragging to move it
   vertically. (Or type the position in the reference dialog.)
3. Right-click drag to rotate it, or press `W` for the rotation gizmo.
4. `Ctrl+Z` undoes the last change.
5. Keep the door facing the approach path, and keep furniture from overlapping the walls.

Move the shack first, then the forge, smelter, enchanting table, desk, journal, Nicole, and
finally `GooBelt_JournalRef`. The stage-20 quest marker follows the journal; there is no
separate marker reference.

## Rebuild the exterior navmesh

Moving an exterior building usually breaks the navmesh under/around it. Back up the ESP before
editing navmesh.

1. Select the **grid 37,10** cell.
2. Press `Ctrl+E` to enter navmesh editing mode.
3. Press `Shift+C` to hide everything except navmesh, so you can see the triangles.
4. Use `T` to select triangles, `V` for vertices, and `G` for edges.
5. Delete triangles that are inside the shack or under furniture with `R`.
6. Around the door and walkable areas, add vertices with `V`, then select three or four
   vertices and press `A` to create triangles.
7. Press `F` to drop selected vertices to the ground if they are floating.
8. Press `Ctrl+1` to **Finalize Cell Navmeshes** for the loaded cell.
9. Press `Ctrl+2` to **Find Cover Edges** for the cell.
10. Press `Ctrl+F` to **Check Navmeshes** and fix any reported errors.
11. Press `Ctrl+E` to leave navmesh mode.
12. Save `GooBelt.esp` with `Ctrl+S`.
13. Close and reopen CK; check the log for broken navmesh bounds or linked-triangle errors.

Useful navmesh shortcuts:

| Key | Action |
|---|---|
| `Ctrl+E` | enter/leave navmesh editing |
| `Shift+C` | show only navmesh |
| `T` / `V` / `G` | select triangles / vertices / edges |
| `R` | delete selected triangles/vertices |
| `A` | create triangle/quad from selected vertices |
| `F` | drop selected vertices to the ground |
| `Ctrl+1` | Finalize Cell Navmeshes |
| `Ctrl+2` | Find Cover Edges |
| `Ctrl+F` | Check Navmeshes |

Do **not** use **Finalize Full Worldspace** on Tamriel. It is for small/new worldspaces and can
cause compatibility problems in a shared worldspace. Do not use **Remove Cell Navmeshes**
unless you intend to rebuild the whole loaded cell's navmesh from scratch.

If the cell has no usable navmesh after major edits, use the Navmesh toolbar's **Open Navmesh
Generation Dialog**, generate for the cell, then review and fix the result by hand. Always run
**Finalize Cell Navmeshes** and **Check Navmeshes** afterward.

## Saving and keeping your CK changes

- Edit `assets/ck/GooBelt.esp` directly in CK, save it in place, then rebuild.
- The build copies every world/cell/placed ref/new record from the source, copies the source
  NPC, and skips the source journal and faction stubs.
- Do not save into `build/GooBelt.esp`; it is generated and will be overwritten.
- Do not delete/recreate `GooBelt_NicoleRef` or `GooBelt_JournalRef`; move them so their FormIDs
  stay stable. Keep both persistent.
- New records use FormIDs `>= 0x1000`. Do not run a FormID compaction/reindex unless you intend
  to break save compatibility.
- Validate the source with
  `dotnet run --project tools/GooBelt.Records -- --verify-source`, then run
  `tools/build-package.sh <version>`.

When baking the final package, the generator requires the game master:

```bash
export GOOBELT_SKYRIM_SOURCE="/path/to/Skyrim Special Edition/Data/Skyrim.esm"
tools/build-package.sh 0.3.31
```

## Final checks

- Shack sits on the ground, not floating.
- Door faces the approach path.
- Forge, smelter, enchanting table, and desk do not overlap walls.
- Journal is on the desk and reachable.
- Nicole is on the floor and still initially disabled.
- The stage-20 objective follows the journal on the desk.
- Walk around the shack and through the door in-game; if NPCs cannot path, return to the
  navmesh steps.
