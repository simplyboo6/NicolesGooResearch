# CK manual source

`GooBelt.esp` is the tracked, CK-editable manual source. It uses the **same ModKey as the
generated output**, which keeps CK-exported facegen paths under `FaceGeom/GooBelt.esp` /
`FaceTint/GooBelt.esp` matching the final plugin.

It contains only:

- the Tamriel worldspace override and the grid 37,10 exterior cell with terrain, navmesh, and
  placed references;
- future interior cells, doors, furniture, lighting, clutter, and their navmesh;
- new records created in Creation Kit;
- `GooBelt_Nicole` NPC `0x811` (the source owns appearance/Traits/template; Mutagen applies
  gameplay fields after the merge);
- `GooBelt_Journal` BOOK `0x810` (placeholder only; Mutagen owns the real text, model, inventory
  art, and recipe gate).

The build copies world/cell/ref/new records generically, copies the source NPC, skips the source
journal stub, injects the code-owned scripts and quest bindings, and resolves the required
references by EditorID. There are no per-item names or coordinates in code.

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
- existing placed refs `0x814`-`0x833` keep their IDs for save stability.

Do not delete and recreate `GooBelt_NicoleRef` or `GooBelt_JournalRef`; move them instead.
Keep both persistent and keep Nicole initially disabled. Do not run a FormID compaction or
reindex.

## Tooling

- Rebuild: `tools/build-package.sh <version>`.
- Validate the source: `dotnet run --project tools/GooBelt.Records -- --verify-source`.
- Recreate the source from a full output: `--bootstrap-source <full-plugin> <source>`. This is
  destructive bootstrap/recovery tooling; it only copies the known scene and stubs, so do not run
  it after making manual interior or decoration edits.

`0.3.31` was built from this source with verifier **PASS 536**. The headless spike artifacts are
under `build/manual-source-spike/`. CK/xEdit smoke-open of this source is still pending.
