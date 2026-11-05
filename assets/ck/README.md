# CK-edited donor plugin

`GooBelt.ck-edited.esp` is the Creation Kit-authored source for the static
`YngolBarrowExterior` / grid 37,10 shack cell. It contains:

- the leveled terrain `Landscape`;
- both navmesh records;
- the final positions/rotations of every `GooBelt_*` placed reference.

`tools/build-package.sh` merges this cell data into the freshly generated
`build/GooBelt.esp` using `tools/GooBelt.Records/Infrastructure/PluginIO.cs`. Without this donor,
the generated plugin has the shack refs but no terrain or navmesh edits.

To update it, save the edited plugin from CK over this file, then rebuild.
Keep the generated ESP out of source control; this donor is the tracked source.
