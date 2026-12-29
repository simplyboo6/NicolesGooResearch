# Textures

## Goo-Steel belt and bra (current shipped base)

The mod ships no copies of DD's Lustrous Black maps, no `latex_2` folder and no ground NIFs.
`GooBelt_LatexBlackTS` and `GooBelt_BraLatexBlackTS` name DD's own files,
exactly as DD's records do (belt TS `000D62`, bra TS `05862A`):

- Belt: `devious\devices\Naaitsab\lustrous\beltPadded_ls_black_d.dds`, `beltPadded_ls_n.dds`,
  `beltPadded_ls_em.dds`; environment `devious\cubemaps\zad_chitin_e.dds`.
- Bra: `braPadded_ls_black_d.dds`, `braPadded_ls_n.dds`, `braPadded_ls_em.dds`, same environment.

The mod therefore requires an installed Devious Devices that contains
`textures\devious\devices\Naaitsab\lustrous\`. It never replaces DD's own TextureSets, so DD's items
are unaffected; do not repoint our records at edits of those shared files, which would retexture
every DD Lustrous Black item. Ground and inventory models: each ARMO points at DD's `*_go.nif` and
copies DD's alternate-texture entries (`docs/mutagen-notes.md`).

## Warded set

Entirely procedural, from `tools/textures/generate-warded-textures.py` (rune layout
`tools/textures/warded-rune-layout.json`, island materials `tools/textures/warded-materials.json`, Daedric
outlines `tools/textures/daedric-glyphs.json`, extracted by `tools/textures/extract-skyrim-font-glyphs.py`; UVs
from DD's `_go` meshes via `tools/textures/export-uv-template.py`; see `tools/textures/README.md`).
The nine DDS files under `goobelt\warded1\` are committed and authoritative; regenerating rewrites
all of them. Runes go on the outer shell islands only.

DD's padded UVs have outer-shell islands and inner-padding islands: the large textured atlas
panels face the body (inner padding), and the sparse black islands are the visible outer shell
(found with `tools/textures/export-uv-template.py`). On DD's atlases the outer shell is a
constant (diffuse 0, specular 255, environment about 74, flat normal); inner padding is diffuse
about 16, specular 33, environment about 12; metal parts are diffuse above about 25.
`tools/textures/warded-materials.json` records the levels per island; the generator rasterizes
in Python because ImageMagick's policy blocks `@file` input. DD's `_go` ground meshes share the
worn belt, bra and collar UV islands, so the generator reads them for UVs; they ship in DD 5.2
but not in the DD NG mod alone. ImageMagick's multithreaded DDS encoder is nondeterministic;
`write_dds` passes `-limit thread 1`, which is byte-stable.

## Assumption

The belt is **female-only by design** (user decision 2026-11-02). The rendered model uses DD
Expansion's `zadx_chastitybelt_Padded_ls_BlackAA` (`058633`), which has only a female worn model, so
male wearers will not render the belt. Do not change this without an explicit request; the
alternatives are DD's unisex ebonite belt (`A20020`) or a custom ArmorAddon with both genders.

## Verified asset facts

- Rendered model: `Meshes/Devious/Devices/beltPadded_1.nif` (same padded mesh as the steel belt).
- ArmorAddon `zadx_chastitybelt_Padded_ls_BlackAA` (`058633:Devious Devices - Expansion.esm`)
  has an empty `SkinTexture`; its alternate texture names/indexes are `beltPadded:1` (index 1) and
  `beltPadded:2` (index 0), both at TextureSet `000D62` (`zadx_chastitybelt_ls_blackTS`). Setting
  only `SkinTexture` will not work.
- TextureSet `000D62` raw paths are relative to `Data\Textures` with **no** `textures\` prefix:
  diffuse `...\beltPadded_ls_black_d.dds`, normal `...\beltPadded_ls_n.dds`, environment mask
  (TX02) `...\beltPadded_ls_em.dds`, environment (TX05) `devious\cubemaps\zad_chitin_e.dds`.
- Base DD files: 1024x1024, 11 mips, diffuse/emissive DXT1, normal DXT5. "Devious Devices
  upscaled" replaces the diffuse with 2048x2048 DXT5.
- The normal map is tangent-space **DirectX** (green/Y inverted; flat = 128,128,255), DXT5, and its
  alpha is the gloss/specular mask.
- The NIF default texture paths *do* include `textures\` (`textures\devious\devices\beltPadded_d.dds`);
  that is normal for NIF `BSShaderTextureSet` paths. TextureSet paths do not.

## What a custom texture needs

Target 2048x2048 (matches the upscaled setup):

| Map | Format | Color space | Mipmaps | Notes |
| --- | --- | --- | --- | --- |
| Diffuse/albedo | BC1 if opaque, BC3/BC7 for quality | sRGB | 12 | no baked lighting |
| Normal + gloss | BC3/DXT5 (safe) or BC7 | linear | 12 | DirectX Y-; alpha = gloss/spec |
| Environment | reuse `zad_chitin_e.dds` | linear/sRGB | as supplied | cubemap; drives the shine |
| Environment mask (optional) | BC1/BC4 | linear | 12 | only if using `_em` |

Latex look: near-black diffuse, smooth normal with seams/creases only, high gloss in the normal
alpha, and the chitin cubemap for reflections. Do not bake highlights into the diffuse.
