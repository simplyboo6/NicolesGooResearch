# Workspace notes

Snapshot of the workspace-level notes for `/home/author/projects/skyrim_ae` (the parent is not
a git repo). When this project moves to another PC, place a copy of this file in the new parent
folder **as `AGENTS.md`** so sessions starting there load it.

Live MO2 instance: `/mnt/NVME2/skyrim_se_adult_new`. Use its SSEEdit installation
(`/mnt/NVME2/skyrim_se_adult_new/SSEEdit 4.1.5f/`), not `/usr/bin/xedit`; do not inspect
`/mnt/Disky`.

## Repositories

| Repo | What it is |
|---|---|
| `UnforgivingDevices` | Main UD Papyrus mod (`Scripts/Source/*.psc`), ESP, and assets |
| `UnforgivingDevicesNative` | `UDNative` SKSE C++ DLL used by UD's Papyrus scripts |
| `DeviousDevicesNG` | Devious Devices NG: C++ plugin, framework ESP/ESM, and Papyrus sources |
| `PAPYRUS` | Papyrus compiler/assembler used by UD and this mod |
| `IHateMyKite.github.io` | Generated NaturalDocs site (**do not hand-edit `Documentation/`**) |
| `Mutagen-docs` | Sparse clone of Mutagen's documentation branch |
| `GooBelt` | This independent mod; see its `AGENTS.md`, `PLAN.md`, and `TODO.md` |

`DeviousCurses_0.9.0.1.7z` and `DeviousCurses_extracted/` also live in the parent folder.

Sibling mod/build repos track `main`; `Mutagen-docs` tracks `docs`; `GooBelt` uses feature branches.

## Toolchain

- C++ SKSE plugins are Windows-native (MSVC/clang-cl). CI is authoritative; they are not built
  locally from Linux.
- The Papyrus front-end (`PapyrusCompiler.exe`) is managed .NET and runs under Mono; the native
  assembler (`PapyrusAssembler.exe`) runs under Wine.
- Mutagen is native Linux and is used for all record generation and read-back verification.
- `GooBelt` records are generated locally; Proton/MO2 is used for GUI tools and play-testing.

## Sibling repo notes

- `UnforgivingDevicesNative`: add every new `.cpp` to `source_files` in `CMakeLists.txt`; use the
  `release` preset (post-build steps copy from `build/release/`). There is no CI.
- `DeviousDevicesNG`: use the documented build presets; its `ctest` target is not a working gate
  because the test source expects Catch2 v2 while vcpkg ships v3. `PluginDeployTarget` copies the
  built DLL into `$PluginDeployTarget/SKSE/Plugins`.
- Papyrus sources: UD compiles `Scripts/Source` (keep it flat); DDNG compiles
  `dist/scripts/source` through `IHateMyKite/PapyrusSourcesDD`. Delete stale gitignored `.pex`
  files when renaming scripts.
- Releases: DDNG publishes nightly dated tags; UD publishes on every push to `main`. UD's CI
  ships the committed `UDNative` DLL, so a native change only ships after the rebuilt DLL is
  committed.
- The generated docs site is built manually from `docs/BUILDDOCU.bat`; don't hand-edit its
  generated tree.

## External docs

- Mod documentation (often stale): https://ihatemykite.github.io/Documentation/index.html
- Each repo's `.github/workflows/` is the authoritative build recipe.

## Local Mutagen docs

- `../Mutagen-docs` is a sparse clone of Mutagen's `docs` branch.
- High-value topics: `docs/plugins/AssetLink.md` (raw model paths),
  `docs/plugins/FormKey-Allocation-and-Persistence.md`, `docs/plugins/Create,-Duplicate,-and-Override.md`,
  `docs/linkcache/ModContexts.md`, `docs/loadorder/Winning-Overrides.md`,
  `docs/plugins/Binary-Exporting.md`, and `docs/Big-Cheat-Sheet.md`.
- Generated Mutagen code/XML remains authoritative for exact fields.
