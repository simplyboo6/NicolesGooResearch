# Interior cell, faction ownership, bed, doors, and moving the journal/Nicole

This guide assumes you have completed `docs/ck-farmhouse-exterior.md` (shell placed, exterior door
placed and saved) and that you have never used Creation Kit (CK). It builds the interior, gives it
to Nicole through a faction, adds a reachable double bed, links the load doors both ways, and moves
`GooBelt_JournalRef` and `GooBelt_NicoleRef` inside **without changing their FormIDs**.

Edit the tracked manual source `assets/ck/GooBelt.esp` and rebuild; never edit
`build/GooBelt.esp`. New CK records use FormIDs `>= 0x1000`. Legacy refs `0x82E`-`0x833` keep
their IDs and the two required refs must keep theirs.

> The plan uses `Farmhouse01Snow` for the exterior (snowy, matching Yngol Barrow) with the
> **Loreius Farm interior layout** copied into a new cell. The interior does not have to match the
> exterior footprint; Bethesda interiors routinely do not, and a mismatch is invisible in game.

## What this pass produces

| Item | Value |
|---|---|
| Interior cell | EditorID `GooBeltNicoleHouseInterior`, name `Nicole's House` |
| Layout | a copy of the vanilla Loreius Farm interior, cleaned up |
| Owner | code-owned faction `GooBelt_NicoleHouseFaction` (`0x000854`), with Nicole as a member |
| Bed | a double bed owned by the faction, reachable and on navmesh |
| Doors | exterior door ⇄ interior door, teleport set in both directions, both persistent |
| Journal | `GooBelt_JournalRef` (`00000832`) moved inside, persistent, on the table |
| Nicole | `GooBelt_NicoleRef` (`00000833`) moved inside, persistent, **initially disabled** |

## 1. Use the code-owned faction

The house is owned through a faction rather than directly by Nicole so the player can later be
welcomed by membership as the relationship grows. Nicole's membership is code-owned (tracked as a
TODO in `TODO.md`); do not add her through the CK Factions tab, which crashed during this pass.

The faction is code-owned at FormID `0x000854` so code gets a typed `FormKey` instead of a
load-order-dependent lookup. The manual source already carries a stub with the same EditorID and
FormID; Mutagen overwrites it in the build. **Do not create a new faction** — a CK-created faction
would get a `>= 0x1000` FormID and would not match the code-owned record.

1. **Object Window → Character → Faction**, select `GooBelt_NicoleHouseFaction`
   (`Nicole's Household`) and confirm the EditorID and name.
2. Confirm **Can Be Owner** is ticked, or CK will not list the faction in the Owner dropdown.
   Leave the other behaviour flags at their defaults — no vendor/merchant data and no crime-faction
   behaviour. Keep its single rank (rank 0) and leave the rank name empty.
3. Save (`Ctrl+S`).

If the faction does not appear in the picker, save and reopen the plugin. If it is missing from
the source entirely, run `dotnet run --project tools/GooBelt.Records -- --add-source-stubs`, which
also sets `Can Be Owner`.

## 2. Create the interior cell

1. **Cell View** → right-click in the cell list → **New**.
2. EditorID `GooBeltNicoleHouseInterior`, Name `Nicole's House`.
3. In the Cell dialog:
   - **Lighting Template**: the same value as the Loreius Farm interior cell (open that cell and
     read the field if you do not already know it). Without a lighting template the room is black.
   - **Image Space** and **Acoustic Space**: same values as the Loreius interior.
   - **Location**: none. Do not inherit Loreius Farm's location; a location record ties the cell
     to a named place and its crime/ownership context and map markers.
   - **Ownership**: Owner = `GooBelt_NicoleHouseFaction`, rank 0.
   - Do not set a cell template, and do not tick **Public Area** for now (it changes trespass
     behaviour; decide that in playtest).
4. OK, then double-click the new cell in Cell View to load it in the Render Window.

## 3. Copy the Loreius Farm interior

1. Find the vanilla cell: `Ctrl+F`, search `Loreius`, select a result, press `Ctrl+L` to load its
   parent cell. Its interior EditorID is normally `LoreiusFarm`; confirm in Cell View.
2. Open the Loreius interior in the Render Window, click in the view, and press `Ctrl+C`.
3. Select your new cell in Cell View, click in the Render Window, press `Ctrl+V`. Every interior
   cell shares the same local origin, so the pasted layout lands in the correct relative position.
4. Clean-up pass — this is the part that decides whether the cell works:
   - change every ref whose **Owner** is a vanilla faction or NPC to
     `GooBelt_NicoleHouseFaction`;
   - delete refs tied to vanilla quests or scripts (vendor chests, safes, alias-bound furniture);
     keep ordinary furniture, lights, and clutter;
   - inspect pasted refs for **Enable Parent** and **Linked Ref** fields pointing at refs that
     stayed behind in Loreius Farm — clear or re-point them, or the object will not appear;
   - keep the room markers/portals or delete them; a single-room house works with none.
5. Check the lighting: if the room is black, the lighting template or the pasted lights are wrong.
   If it is blown out, the pasted light refs double up with the template.

## 4. The double bed

1. If the copied interior already has a double bed, keep it. If it only has singles, delete the
   unwanted bed ref and copy a **double bed ref** from a vanilla interior that has one (an inn's
   double room, or Breezehome's bedroom).
2. `F` to drop it onto the floor, then align it with the floor and walls.
3. Set the bed's **Owner** to `GooBelt_NicoleHouseFaction` (the same value as the cell).
4. Leave clear floor space in front of it and make sure the bed sits on navmesh; a bed with no
   navmesh under the pillow side is a bed Nicole will never use.

Nicole's movement is driven by one code-owned package, a vanilla sandbox with a 256-unit radius
around her editor location (see `Records/Npcs.cs`). Where you place `GooBelt_NicoleRef` is
therefore her sandbox centre. Putting her near the bed is the cheapest way to make her use it.

## 5. Doors and linking

1. Place the interior door reference just inside the wall you want arrivals to appear against.
2. In the door's reference dialog tick **Persistent Reference**.
3. Select the **exterior** door, open its reference dialog, find the **Teleport** section, tick
   **Teleport**, and set the destination to the interior door.
4. Select the **interior** door and set its teleport destination back to the exterior door. Each
   side stores its own destination, so confirm both.
5. Rotate the interior door so the player arrives facing into the room.
6. After navmesh is finalized, a correctly linked load door shows a green portal triangle
   underneath. `Ctrl+P` toggles portal mode if you want to inspect the link. No portal almost
   always means one side has no navmesh.

## 6. Move the journal and Nicole inside (FormID-safe)

Both refs must keep their FormIDs. A normal paste creates a **new** reference with a new FormID,
which fails the build ("appears 2 times" or "must keep FormID"). Use CK's move-paste:

1. In the exterior cell, select `GooBelt_JournalRef` (`Ctrl+F` finds it by EditorID).
2. `Ctrl+C`.
3. Switch to the interior cell.
4. Press **`Ctrl+M`** — "move clipboard references, does not create a copy (same FormID)".
   `Ctrl+Shift+M` does the same and keeps the original coordinates; you will reposition anyway.
5. Double-click the moved ref and **confirm the FormID reads `00000832`**. If it does not, stop and
   `Ctrl+Z` — do not save.
6. Tick **Persistent Reference** if it lost the flag, then place it on the table or desk with the
   numeric position fields or `F`.
7. Repeat for `GooBelt_NicoleRef`: `Ctrl+C` in the exterior cell, `Ctrl+M` in the interior cell,
   confirm FormID `00000833`, tick **Persistent Reference**, keep **Initially Disabled** ticked,
   and place her near the bed.

Notes:

- The quest aliases and the stage-20/40 marker are bound to these refs by FormKey, so the marker
  follows the journal automatically. No code change is needed for the move.
- Nicole is enabled by the quest controller at stage 40. If she is not initially disabled, the
  verifier fails.
- If `Ctrl+M` ever produces a new FormID, the fallback is xEdit: open the plugin, find the
  reference, change its **Cell** field to `GooBeltNicoleHouseInterior` (the ref then lives in that cell's
  group), keep the FormID, adjust the position, and save. Reopen CK afterwards.

## 7. Interior navmesh

The new cell has no navmesh, and NPCs cannot walk without it.

1. Select the cell and press `Ctrl+E` for navmesh mode.
2. `Shift+C` hides everything but the navmesh.
3. Right-drag in the Render Window to draw the first quad, then use `V` (vertices), `T`
   (triangles), and `G` (edges).
4. Cover the whole walkable floor, including the strip in front of the bed and the door. `F` drops
   selected vertices to the floor, `R` deletes, `Q` merges vertices, `S` flips an edge.
5. `Ctrl+F` **Check Navmeshes** and fix the reported errors, `Ctrl+2` **Find Cover Edges**,
   `Ctrl+1` **Finalize Current Cell's Navmeshes**.
6. `Ctrl+E` to leave navmesh mode, then `Ctrl+S`.

If the room is a mess to draw by hand, the navmesh toolbar's **Open Navmesh Generation Dialog** can
produce a starting mesh for the cell; review and fix it by hand, then finalize and check.

## 8. Save, verify, build, playtest

- `Ctrl+S`, commit `assets/ck/GooBelt.esp`.
- `dotnet run --project tools/GooBelt.Records -- --verify-source`.
- `tools/build-package.sh <version>`, then read the manifest.

In game:

- use `coc GooBeltNicoleHouseInterior` for a fast entry while iterating;
- the door works both ways and the arrival faces into the room;
- the journal is readable on the table and the quest marker points inside;
- Nicole walks the room, sits, and can path to the door and back outside;
- a follower can follow you in and out;
- the room is lit like the vanilla house it was copied from;
- expected with faction ownership: the player is trespassing when alone in the house, and Nicole's
  containers show a steal prompt. Both are intended until she welcomes the player.

## 9. Deliberately deferred

- **Sleeping in the bed.** Nicole's packages are code-owned: `Records/Npcs.cs` clears her package
  list and adds the vanilla sandbox package (`0x0009361E`). CK cannot change that. Playtest first
  — the sandbox may already use the bed now that her spawn is in the house. If she ignores it, the
  fix is a code-owned Sleep package in that list, not a CK edit.
- **The welcome as the relationship grows.** The faction is code-owned at `0x000854` with a source
  stub, the same pattern as the `GooBelt_Nicole`/`GooBelt_Journal` stubs, so code can use a typed
  `FormKey` and CK can still author ownership. Nicole's rank-0 membership is a code TODO because
  the CK Factions tab crashed when adding her. Decide when the welcome is built, together with
  whether "relationship" means a `REL` record and `SetRelationshipRank`, a faction rank, or quest
  stages. All are listed in `TODO.md`.

## Reference

Render Window and navmesh keys are listed in `docs/ck-farmhouse-exterior.md`. Key points repeated
here because they are easy to get wrong:

- `Ctrl+C` then `Ctrl+M` to move a reference to another cell and keep its FormID;
- `Ctrl+V` and `Ctrl+D` create new references with new FormIDs;
- `F` drops refs and navmesh vertices onto the floor;
- `Ctrl+1` finalizes navmesh, `Ctrl+F` checks it;
- `Ctrl+S` saves the active plugin.
