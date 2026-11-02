# AGENTS.md

> Snapshot of the workspace-level AGENTS.md (the parent workspace is not a git repo, so this copy lives in-repo). When this project moves to another PC, place a copy of this file next to the cloned sibling repos' parent folder so sessions starting there resolve it; keep it in sync with the live workspace.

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

## Builds are Windows-only — there is no runnable build/test gate on Linux

- Both C++ plugins: CommonLibSSE-based, C++23, vcpkg manifests, MSVC + Ninja (DeviousDevicesNG also offers clang-cl presets). All presets assume Windows (VCPKG_ROOT set; x64-windows-skse triplet for DeviousDevicesNG, x64-windows-static-md for UnforgivingDevicesNative). Both pull CommonLibSSE via the additional vcpkg registry naitro2010/skyrim-vcpkg-ports (same baseline 2630ab53 in both vcpkg-configuration.json files).
- CI gates exist for DeviousDevicesNG (C++ and Papyrus jobs, both on windows-2022) and UnforgivingDevices Papyrus (windows-latest). UnforgivingDevicesNative has NO CI at all — the shipped DLL is the one committed under SKSE/plugins/.
- Papyrus compiles are likewise Windows bat-file driven and CI-run; there is no local compiler available here.
- Therefore: verification on this machine means confirming changes against how CI invokes things (paths, include lists, CMake source lists) — not running builds.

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
