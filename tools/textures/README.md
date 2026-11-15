# Warded texture tooling

- `generate-warded-textures.py`: procedurally generates the nine Warded DDS files in
  `assets/textures/goobelt/warded1/` (needs ImageMagick 7 and DD's `_go` meshes for UV layout only).
- `export-uv-template.py`: dumps a DD mesh's UV islands (PPM and JSON); used by the generator.
- `extract-skyrim-font-glyphs.py`: saves the game's Daedric font outlines from `Skyrim - Interface.bsa`.
- `daedric-glyphs.json`: those outlines. `warded-materials.json`: per-island material levels.
  `warded-rune-layout.json`: where each engraved word sits on the outer shell islands.

Regenerate (DD's meshes come from an installed Devious Devices, not this repo):

    python3 -I tools/textures/generate-warded-textures.py --dd-meshes <DD's meshes/devious/devices>

The committed DDS files are authoritative (AGENTS.md "Durable gotchas"); regenerating rewrites all nine.

Determinism: the generator's pixels (before DDS compression) are identical on every run. ImageMagick's
DDS encoder is not deterministic when multithreaded (the same pixels gave different bytes run to run),
so `write_dds` runs `magick -limit thread 1`; with that, two runs on the same ImageMagick version are
byte-identical (checked on ImageMagick 7.1.1-43 Q16). Byte-identity with the committed DDS files is not
guaranteed: they were encoded before that pin and, on that version, four of the fifteen files match
byte for byte; the rest differ only in a few DXT blocks (decoded channels differ by up to about 60 on the
diffuse and 35 on the normal maps, with a mean difference under 0.001 levels). Treat the committed files as the
authoritative copies and a regenerate as a visual-equivalence change, not a no-op diff.
