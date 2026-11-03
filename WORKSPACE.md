# AGENTS.md

> Snapshot of the workspace-level AGENTS.md (the parent workspace is not a git repo, so this copy lives in-repo). When this project moves to another PC, place a copy of this file in the new parent folder **as `AGENTS.md`** (the folder that holds the cloned sibling repos) so sessions starting there load it; keep it in sync with the live workspace.

Multi-repo workspace for Skyrim mod development. The root itself is **not** a git repo — it contains four independent repositories (`IHateMyKite/*` on GitHub). Scope `git` commands per repo (`git -C <repo> ...`); branch is `main` in all of them.

## Repositories

| Repo | What it is |
|---|---|
| `UnforgivingDevices` | Main mod: ~200 Papyrus scripts (`Scripts/Source/*.psc`), ESP, interface/mesh/texture assets |
| `UnforgivingDevicesNative` | SKSE C++ DLL exposing the UD_Native native functions which the mod's Papyrus scripts call |
| `DeviousDevicesNG` | NG rewrite of the Devious Devices framework: `DeviousDevices` C++ DLL + Papyrus sources in `dist/scripts/source` |
| `IHateMyKite.github.io` | GitHub Pages site hosting NaturalDocs-generated script documentation (**generated output** — don't hand-edit `Documentation/`) |
| `GooResistantBelt/` | New independent mod in development (its own future repo): Goo Resistant Chastity Belt on UD+DDNG — see its own `AGENTS.md` and `PLAN.md` |

Relationship: `UnforgivingDevices` (Papyrus) depends on the `UDNative` DLL which lives in `UnforgivingDevicesNative`, and on the Devious Devices framework that `DeviousDevicesNG` provides.

## Toolchain is Windows-native — but local compiles are usually reachable from Linux

- Native-only pieces: the C++ SKSE plugins (MSVC/clang-cl, CI on GitHub Actions Windows: UnforgivingDevices windows-latest, DeviousDevicesNG windows-2022; UnforgivingDevicesNative has no CI) — never locally compiled from Linux. Native PE binaries (`papyrus.exe`, `PapyrusAssembler.exe`) also need Wine.
- The Papyrus COMPILER bundled in `IHateMyKite/PAPYRUS` is managed .NET (`PapyrusCompiler.exe`, `PCompiler.dll`, `Antlr3.Runtime.dll` all carry CLR headers, v2.0.50727 — verified by PE probe), so it should run under Mono on this box (`mono PapyrusCompiler.exe`), Wine+dotnet as fallback. Confirm with a live-run before relying on it.
- Mutagen (C#/.NET) is native on Linux — no Windows needed.
- Therefore: verification here = local compile via Mono/Wine where possible, CI as the authoritative gate; Proton is available on the user's game setup for GUI tools (xEdit/CK) and manual play-testing.

## C++ plugin gotchas

- `UnforgivingDevicesNative`: every new `.cpp` must be added to `source_files` in `CMakeLists.txt`, else you get a link error (this is even commented in the file). `PCH.h` is the required precompiled header.
- `UnforgivingDevicesNative`: the post-build steps hardcode `build/release/` when copying `UDNative.dll`/`.pdb` into `SKSE/plugins/` — build with the `release` preset or `SKSE/plugins` keeps stale binaries. Only the `release` preset exists anyway. The pdb is shipped zipped (UDNativePDB.zip); the raw .pdb copy is gitignored.
- `DeviousDevicesNG`: presets are `build-release-msvc` / `build-debug-clang-cl` etc. CTest presets exist (`tests-unit`/`tests-integration`/`tests-e2e`, all inheriting `tests-all`, bound to the build-debug-msvc configure preset with noTestsAction: error). `BUILD_TESTS` is ON in every configure preset, but `test/DeviousDevices.cpp` is a one-line stub (`#include <catch.hpp>`, a Catch2 v2 header) while vcpkg ships Catch2 v3, so the test target does not compile and there is no working unit-test gate. Local game deployment via the PluginDeployTarget env var copies the DLL — plus the PDB for Debug/RelWithDebInfo — into $PluginDeployTarget/SKSE/Plugins.

## Papyrus compile setup (verified from .bat files and CI)

- `UnforgivingDevices`: `Scripts/BUILD_ALL.bat` / `BUILD_ONE.bat` clone `IHateMyKite/PAPYRUS` into the repo root and run its compiler. Requires git; Windows only. Note CI (build.yml/buildPR.yml) invokes PAPYRUS/PapyrusCompiler directly with an explicit -i= include list — it does not run the .bat files.
- CI's `-i=` include list is the source of truth for which framework source packages are needed: scripts fail to compile without the optional-mod sources (DD, SexLab, PO3, SkyUI, UI Extensions, PapyrusUtil, sla/fnis/xpmse etc.). Only the *sources* are needed to compile, not installed mods.
- `DeviousDevicesNG`: Papyrus sources live under `dist/scripts/source`; compilation uses a **different** source repo, `IHateMyKite/PapyrusSourcesDD` (see `dist/scripts/BUILD_ALL.bat` and the `build-papyrus` CI job).
- Builds compile `-all` over `Scripts/Source`, so no per-script registration is needed — but `Scripts/Source` must stay flat (no subdirectories). Renaming a script leaves a stale gitignored `.pex` in `Scripts/` which a locally assembled FOMOD (mirroring build.yml's robocopy of the working tree) would ship; delete it. Native-backed script functions need the matching C++ registration (`UD_RegisterPapyrus.cpp` / DDNG `src/Papyrus.cpp`).

## Releases

- `DeviousDevicesNG` publishes cron-scheduled nightly releases from CI (dated tags) and composes `dist/` (DLL copied to `dist/SKSE/Plugins`, PEX to `dist/scripts`). Keep `dist/` consistent with what CI expects.
- `UnforgivingDevices` publishes a release on every push to `main` (tag `NB`); its CI assembles the FOMOD by cloning `UnforgivingDevices_FOMOD` and copying the COMMITTED `UnforgivingDevicesNative/SKSE/` tree — no CI builds the native DLL, so a UDNative code change only ships once the rebuilt DLL is committed to that repo.
- `docs/BUILDDOCU.bat` clones PAPYRUS, runs NaturalDocs into PAPYRUS/GeneratedDocu, and copies only its Import folder into the gitignored `docs/Documentation/other/Import`; the published tree under `IHateMyKite.github.io/Documentation` is copied over and committed manually (that repo has no workflows).

## External docs

- Mod documentation (often stale): https://ihatemykite.github.io/Documentation/index.html
- CI workflow files under each repo's `.github/workflows/` are the authoritative build recipes when in doubt.


## Local Mutagen documentation clone

- `../Mutagen-docs` is a sparse clone of the Mutagen `docs` branch (source for
  https://mutagen-modding.github.io/Mutagen/), checked out at the docs source only.
- High-value topics for this workspace:
  - `docs/plugins/AssetLink.md` — `RawPath` vs `DataRelativePath`; model paths are raw MODL
    strings and must not be prefixed with `Meshes/`.
  - `docs/plugins/FormKey-Allocation-and-Persistence.md` — allocator pitfalls; do not assume
    `GetNextFormKey()` is safe after a hand-assigned FormKey.
  - `docs/plugins/Create,-Duplicate,-and-Override.md` — override vs duplicate.
  - `docs/linkcache/ModContexts.md`, `docs/loadorder/Winning-Overrides.md`.
  - `docs/plugins/Binary-Exporting.md`, `docs/plugins/specific/index.md`,
    `docs/game-specific/skyrim/Skyrim-Link-Interfaces.md`.
  - `docs/Big-Cheat-Sheet.md`, `docs/best-practices/*.md`.
- `docs/plugins/specific/index.md` states the generated code is the source of truth; use the
  docs for concepts and the IDE/XML definitions for exact fields.
