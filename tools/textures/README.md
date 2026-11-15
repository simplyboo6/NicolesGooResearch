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
