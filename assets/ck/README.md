# CK manual source

`GooBelt.esp` is the tracked, CK-editable manual source. It uses the **same ModKey as the
generated output**, which keeps any future CK-exported asset paths aligned with the final plugin.
Nicole has no template; her CK-exported face files are tracked under `assets/meshes` and `assets/textures` (see `docs/ck-nicole-face.md`).

It contains:

- the Tamriel worldspace override and the grid 37,10 exterior cell with terrain, updated navmesh,
  and placed references, including the `Farmhouse01Snow` shell, exterior door, and moved scene
  refs (including the rocks);
- `GooBeltNicoleHouseInterior` with the Loreius Farm layout, interior door, furniture, lighting,
  clutter, and updated navmesh;
- `GooBelt_NicoleHouseLocation` LCTN (source-owned, manual FormID) — both the exterior and interior
  cells link it;
- `GooBelt_NicoleHouseMapMarker`, a placed reference using the vanilla `MapMarker`
  (`Skyrim.esm:0x00000010`) — bound as the location's `WorldLocationMarkerRef`;
- new records created in Creation Kit;
- `GooBelt_Nicole` NPC — has no template (her face is
  exported from CK and copied into `assets/`); Mutagen applies gameplay fields after the merge;
- `GooBelt_Journal` BOOK (placeholder only; Mutagen owns the real text, model, inventory
  art, and recipe gate);
- `GooBelt_NicoleHouseFaction` FACTION (placeholder only; Mutagen owns the faction record
  including `Can Be Owner`, and code uses its typed FormKey for the stage-50 welcome. Nicole's
  membership is code-owned rather than authored here).

The build copies the source worldspaces and the `GooBeltNicoleHouseInterior` cell, copies the
source NPC, skips the source journal and faction stubs, injects the code-owned scripts and quest
bindings, and resolves the required references by EditorID. There are no per-item names or coordinates in code.

## Editing

Edit this file directly in CK and save it in place. The final `build/GooBelt.esp` is generated and
must not be edited. After saving, rebuild normally.

The source currently needs only `Skyrim.esm` loaded. It is self-contained enough for CK because
the scene stubs are local records. The build only accepts masters already in `GameForms.Masters`
(Skyrim, SexLab, DD Assets, DD Integration, UD); if a new asset master is needed, add it there
and update the packaging docs before using it in the source.

FormID rules:

- code-owned records stay below `0x1000`;
- new records created in CK use `>= 0x1000`;
- the legacy placed refs (`GooBelt_JournalRef`, `GooBelt_NicoleRef`, `GooBeltNicoleHouseInterior`, `GooBelt_NicoleHouseMapMarker`, `GooBelt_Forge`, `GooBelt_Smelter`) keep their IDs for save stability.

Do not delete and recreate `GooBelt_NicoleRef` or `GooBelt_JournalRef`; move them instead.
Keep both persistent and keep Nicole initially disabled. Do not run a FormID compaction or
reindex.

## Tooling

- Rebuild: `tools/build-package.sh <version>` (`BUILDING.md`).
- Validate the source: `dotnet run --project tools/GooBelt.Records -- --verify-source assets/ck/GooBelt.esp`.
- Ensure the code-owned stubs exist: `--add-source-stubs`. Idempotent; it inserts a missing
  `GooBelt_NicoleHouseFaction`, ensures the stub is `Can Be Owner`, and leaves other manual edits
  untouched.
- Prune saved test overrides: `--prune-test-overrides` removes saved non-house interior-cell
  overrides from the manual source.
- Repair the house marker: `--repair-house-marker` binds the location's marker ref to the source
  map marker and removes a moved override of the vanilla XMarker `0x000FB1D0`.
- Recreate the source from a full output: `--bootstrap-source <full-plugin> <source>`. This is
  destructive bootstrap/recovery tooling; it only copies the known scene and stubs, so do not run
  it after making manual interior or decoration edits.

CK how-to (placement, navmesh, interior, map marker, FormID-safe moves):
`docs/ck-reference.md`. Nicole's face export: `docs/ck-nicole-face.md`.
