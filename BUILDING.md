# Building Nicole's Goo Research (GooBelt.esp)

The repo contains source and the required runtime assets only. The compiler and
the two Skyrim source projects are fetched into `tools/deps/` by
`tools/bootstrap-deps.sh`, pinned to the commits in `tools/deps.lock`. Only
`Skyrim.esm` stays external.

## Prerequisites

- `git`, `curl`, `7z` or `7zz`, `unzip`, `xmllint` (`libxml2-utils`; validates the FOMOD XML)
- `mono` and `wine` (for the managed Papyrus compiler and native assembler)
- .NET SDK pinned by `global.json`; `tools/bootstrap-deps.sh --install-dotnet`
  installs it into `tools/deps/dotnet` when the default `DEPS_DIR` is used

On Debian/Ubuntu:

```sh
sudo dpkg --add-architecture i386
sudo apt-get update
sudo apt-get install -y mono-runtime wine wine32:i386 p7zip-full unzip libxml2-utils
tools/bootstrap-deps.sh --install-dotnet
```

## Build

```sh
export GOOBELT_SKYRIM_SOURCE="/path/to/Skyrim Special Edition/Data/Skyrim.esm"
tools/bootstrap-deps.sh --pin
tools/build-package.sh <version>
```

`GOOBELT_SKYRIM_SOURCE` is required for source records copied by the generator
(class and combat style records). Instead of the environment variable you can copy
the game's `Skyrim.esm` to `tools/deps/Skyrim.esm`; the generator prefers the
environment variable, then that copy, then `../Skyrim.esm`.

For the fast inner loop while editing records or the verifier, use
`tools/quick-check.sh` (build + regenerate + verify; no Papyrus compile or packaging).
`tools/quick-check.sh --verify-only` checks the existing ESP when only verifier code changed.
`dotnet run --project tools/GooBelt.Records -- --write-papyrus-ids` regenerates
`Scripts/Source/GooBelt_FormIds.psc` from `Papyrus/PapyrusFormIds.cs` (the verifier fails when it is stale).
`NO_PACKAGE=1 tools/build-package.sh <version>` runs the full generate + Papyrus compile +
verify gate without staging or zipping.
`GooBelt_FormIds.psc` also carries the 24 armored Soul-Goo inventory FormIDs (`ArmoredSoulGooInventory`) the tempering script uses;
the DLL needs no generated header, since Papyrus passes it the forms.

### SKSE plugin (optional tempering)

`native/` builds `GooBeltNative.dll`, the SKSE plugin (Papyrus natives only: `GooBeltNative.psc` ships in the core, the DLL in the option) of the "Tempering support" installer option (selected by default; it ships beside
`GooBelt - Tempering.esp` in the archive folder "30 Tempering"). It is cross-built on Linux with clang-cl, lld-link and the
MSVC CRT and Windows SDK unpacked by xwin, with CommonLibSSE-GG from vcpkg (pinned in `native/vcpkg*.json`).

- Prerequisites: LLVM 19 (`clang-cl` comes from the `clang-tools-19` package, which apt.llvm.org's `llvm.sh 19` does not install by default; `clang-cl`, `lld-link`, `llvm-rc`, `llvm-lib`, `llvm-mt`, `llvm-readobj`, by default in
  `/usr/lib/llvm-19/bin`; `GOOBELT_LLVM_BIN` overrides), `cmake`, `ninja`, `curl` and `git`.
- `tools/build-native.sh --setup` once: downloads xwin, unpacks the SDK (accepting Microsoft's license) and bootstraps vcpkg
  into `$HOME/.cache/goobelt-native` (`GOOBELT_NATIVE_CACHE`). It is idempotent and quick on a warm cache.
- `tools/build-native.sh` configures and builds `build/native/GooBeltNative.dll`, then checks that it exports the SKSE entry points
  and imports only Windows and Visual C++ redistributable DLLs. `tools/build-package.sh` (not `NO_PACKAGE=1`) runs it and stages
  the DLL; it stops with a pointer to `--setup` when the cache is missing.
- Build-time dependencies (none is installed by players; the DLL imports only Windows and Visual C++ redistributable DLLs):

  | Dependency | Version | Role |
  | --- | --- | --- |
  | CommonLibSSE-GG (vcpkg port `commonlibsse-gg`, from the `naitro2010/skyrim-vcpkg-ports` registry) | port `vcpkg_9_22_2026_12` (CommonLibSSE 4.40.0 per its `CMakeLists.txt`; the port's `vcpkg.json` says 4.39.3), registry baseline `2630ab53da47eac8adf3d8b52d77d74586cb4cfe`, features off, VR off | C++ library of reverse-engineered Skyrim engine types and the SKSE plugin interface. It resolves game addresses through Address Library IDs, so one DLL runs on SE and AE. Statically linked. |
  | vcpkg | tool and default-registry baseline `fc6345e114c2e2c4f9714037340ccb08326b3e8c` (`native/vcpkg-configuration.json`; `VCPKG_COMMIT` in `tools/build-native.sh`) | Dependency resolution and build |
  | spdlog, fmt | 1.16.0, 12.1.0 | Logging and formatting (static libraries) |
  | DirectXTK (overlay port `native/vcpkg-ports/directxtk`, SimpleMath only), DirectXMath | 2025-10-27, 2025-04-03 | Math types CommonLibSSE needs (DirectXTK static; DirectXMath header-only) |
  | xbyak, nlohmann-json, toml11, simpleini, rapidcsv | 7.28, 3.12.0, 4.4.0, 4.25, 8.90 | CommonLibSSE-GG's header-only dependencies |
  | xwin | 0.10.0 (`XWIN_VERSION`) | Unpacks the MSVC CRT 14.44.17.14 and Windows SDK 10.0.26100 into `winsysroot` |
  | LLVM (`clang-cl`, `lld-link`) | 19 (19.1.7 locally) | Compiler and linker |
  | CMake, Ninja | 3.31.6, 1.12.1 locally (CMake 3.21 minimum) | Build |

  License texts of the statically linked libraries are in `native/THIRD-PARTY-NOTICES.txt`, which `tools/build-package.sh` stages beside the DLL
  (`30 Tempering/SKSE/Plugins/GooBeltNative-THIRD-PARTY-NOTICES.txt`) and checks against the installed vcpkg ports. It is committed rather than generated
  because the CommonLibSSE-GG port ships no `copyright` file (its MIT text comes from the upstream `LICENSE`) and a warm vcpkg binary cache keeps no source tree to
  read it from. Update it whenever a version above or the port set changes; the package build fails when a port has no entry.
- CI (`.github/workflows/build.yml`) installs LLVM 19 (including `clang-tools-19`) from apt.llvm.org, caches the tool cache and runs `--setup` before the package build.

`tools/compile-papyrus.sh` compiles and assembles one script per process, `PAPYRUS_JOBS` at a
time (default `nproc`, minimum 1). The Papyrus step takes about 10-15 s on a 12-core machine
(the compiler's own `-all` mode took ~400 s under Mono). Mono always exits non-zero (it cannot
launch the native assembler), so success is a written `.pas`/PEX; the script checks outputs. Each Mono process peaks at roughly
0.4-0.7 GB RSS, so lower `PAPYRUS_JOBS` on a small-memory machine. The first script is assembled
serially so a cold Wine prefix (a fresh CI runner, or a new `WINEPREFIX`) is created before the
parallel jobs start; expect that first run to take a few seconds longer.

Compiles are incremental. `Scripts/.papyrus-build.sha256` records an input hash and a PEX hash per
script, and a script is rebuilt only if either has changed. The input hash covers the script's
source, every local script it transitively references (so editing a parent also rebuilds its
children), the compiler, assembler and flags, `tools/compile-papyrus.sh` itself, and all `.psc`
files in the include directories. `PAPYRUS_FORCE=1` recompiles everything. CI starts from a clean
checkout, so it always does a full compile.

`assets/ck/GooBelt.esp` is the CK-editable manual source, with the same ModKey
as the output. It holds the world scene, the interior, decoration, and three
code-visible stubs (`GooBelt_Nicole`, `GooBelt_Journal`,
`GooBelt_NicoleHouseFaction`). The build copies the world, cells, placed refs,
and new records generically, copies the source NPC, skips the source journal and
faction stubs, applies Nicole's gameplay fields, and injects code bindings.
Set `GOOBELT_CK_SOURCE` to override the source path.

Validate the source with
`dotnet run --project tools/GooBelt.Records -- --verify-source`. Insert or repair the code-owned
stub with `--add-source-stubs`, including `Can Be Owner`. Recreate it from a full output with
`--bootstrap-source <full-plugin> <source>`; that is a destructive
bootstrap/recovery step, not routine editing. See `assets/ck/README.md`.

Manual-source merge caveats: the source needs only `Skyrim.esm`; keep it named `GooBelt.esp` in
its own directory (Mutagen refuses a filename that does not match its ModKey).
`EnumerateMajorRecords()` also yields nested placed refs, landscape and navmesh, so a generic
copier must skip `IPlacedGetter`/`ILandscapeGetter`/`INavigationMeshGetter` and worldspaces/cells
before `GetTopLevelGroup`. `ManualSource.Apply` copies only the `GooBeltNicoleHouseInterior`
interior cell; the generator copies the source NPC, skips the source journal and faction stubs,
and injects VMAD. The verifier requires only the journal and Nicole refs plus structural checks;
the forge, smelter, enchanting table and desk are CK-owned scene content.

The package is written to `build/NicolesGooResearch-<version>.zip` and includes the generated
`seq/GooBelt.seq`.
`bootstrap-deps.sh` fetches the pinned checkouts into `tools/deps/` and
`build-package.sh` detects them automatically. `--check` validates an existing
checkout without network access; `--refresh` (or `--refresh=PAPYRUS`) removes one
or all checkouts and re-fetches them, which is how a changed pin in
`tools/deps.lock` gets its new sparse scope. Builds are reproducible at the
source/content level; the generated ESP is byte-identical for the same inputs,
while Papyrus emission timestamps and ZIP mtimes can change archive hashes.

Useful variants:

```sh
# Fast records loop: build + regenerate + verify (no Papyrus compile or package)
tools/quick-check.sh

# Verifier only, against the current build/GooBelt.esp
tools/quick-check.sh --verify-only

# Full generate + Papyrus compile + verify, without packaging
NO_PACKAGE=1 tools/build-package.sh <version>

# Reuse already-compiled PEX files (faster; no compiler check). Only allowed together with
# NO_PACKAGE=1: a package always compiles, so it cannot ship stale PEX files.
SKIP_COMPILE=1 NO_PACKAGE=1 tools/build-package.sh <version>

# Use an isolated dependency checkout
DEPS_DIR=/tmp/goobelt-deps tools/bootstrap-deps.sh --pin
DEPS_DIR=/tmp/goobelt-deps tools/build-package.sh <version>

# Verify an existing dependency checkout
DEPS_DIR=/tmp/goobelt-deps tools/bootstrap-deps.sh --check
```

`build-package.sh` runs the Mutagen generator, compiles Papyrus, renders the
versioned README/test plan from `packaging/`, stages the ESP, PEX, the generated SEQ, `assets/meshes/`
(Nicole's face NIF) and `assets/textures/`, and verifies the archive ESP hash and required entries. `NO_PACKAGE=1` stops after the verifier and
Papyrus compile; it does not render the templates, stage the assets, or write a ZIP.

Devious Curses is not needed to build this mod. The Goo Protection quest and the Warded set use it as a soft runtime
dependency (visibility and the Warded ward charm) through the compile-only
`Scripts/Compat/DCursesLib.psc` stub and runtime form lookups; the Warded set already uses its runtime API.
Its local archive is kept in the parent `skyrim_ae/` folder.

`Dawnguard.esm`, `HearthFires.esm` and `Dragonborn.esm` are masters of the generated plugin (the Dawnguard commentary,
Nicole's Dragonborn spells and the marriage topics she overrides), listed right after `Skyrim.esm` in load order
(`GameForms.Masters`, which also fixes the SEQ master index). The generator only writes their FormKeys (the HearthFires
topic headers and conditions are written out in `Records/NicoleMarriageOverrides.cs`) and needs none of the files on
disk, so CI needs nothing extra.

## Environment variables

Every knob the scripts read; all are optional unless noted.

| Variable | Read by | Meaning |
| --- | --- | --- |
| `GOOBELT_SKYRIM_SOURCE` | generator, `generate-voice.sh` | Path to the game's `Data/Skyrim.esm` (required unless `tools/deps/Skyrim.esm` or `../Skyrim.esm` exists) |
| `GOOBELT_DD_SOURCE` | generator | Devious Devices `Devious Devices - Expansion.esm` (default: the pinned `tools/deps/DeviousDevicesNG` checkout) |
| `GOOBELT_CK_SOURCE` | generator | CK-editable manual source plugin (default `assets/ck/GooBelt.esp`) |
| `GOOBELT_SKYRIM_LIPGEN` | `generate-voice.sh`, `generate.py` | The game's `Tools/LipGen/LipGenerator` directory (default: derived from `GOOBELT_SKYRIM_SOURCE`) |
| `DOTNET` | build scripts | dotnet executable (default `dotnet` on `PATH`, then `DEPS_DIR/dotnet`, `tools/deps/dotnet`, `~/.dotnet`); must satisfy `global.json` |
| `DOTNET_VERSION` | `bootstrap-deps.sh` | SDK version to install (default: read from `global.json`) |
| `DEPS_DIR` | build scripts, `bootstrap-deps.sh` | Dependency checkout directory (default `tools/deps`) |
| `PAPYRUS_DIR` | `compile-papyrus.sh` | PAPYRUS checkout (default `DEPS_DIR/PAPYRUS`) |
| `UD_SRC_DIR` | `compile-papyrus.sh` | Unforgiving Devices script sources (default `DEPS_DIR/UnforgivingDevices/Scripts/Source`) |
| `SRC_DIR` | `compile-papyrus.sh` | Our script sources (default `Scripts/Source`) |
| `OUT_DIR` | `compile-papyrus.sh` | PEX output directory (default `Scripts`) |
| `COMPAT_DIR` | `compile-papyrus.sh` | Compile-only soft-dependency stubs (default `Scripts/Compat`) |
| `WINEPREFIX` | `compile-papyrus.sh`, `generate.py` | Wine prefix (defaults `~/.wine-papyrus` for Papyrus, `~/.wine-goobelt-voice` for voice) |
| `PAPYRUS_JOBS` | `compile-papyrus.sh` | Parallel compile jobs (default `nproc`) |
| `PAPYRUS_FORCE` | `compile-papyrus.sh` | `1` recompiles every script |
| `NO_PACKAGE` | `build-package.sh` | `1` stops after generate, compile and verify |
| `SKIP_COMPILE` | `build-package.sh` | `1` reuses existing PEX files; only allowed with `NO_PACKAGE=1` |
| `OUTPUT` | `build-package.sh` | Output zip path (default `build/NicolesGooResearch-<version>.zip`) |
| `SEVEN_ZIP` | `build-package.sh`, `bootstrap-deps.sh` | 7-Zip binary (default `7z`, then `7zz`) |
| `TEXTURE_SOURCE` | `build-package.sh` | Texture root (default `assets/textures`) |
| `MESH_SOURCE` | `build-package.sh` | Mesh root (default `assets/meshes`) |
| `SOUND_SOURCE` | `build-package.sh` | Sound root, staged as `Sound/` (default `assets/sound`) |
| `SKIP_MANIFEST` | `generate-voice.sh` | `1` skips the voice manifest rebuild |

## Voice generation (local only)

Nicole's lines are synthetic voice acting, generated locally (GPU plus wine) and committed as `.fuz` files under
`assets/sound/voice/GooBelt.esp/GooBelt_NicoleVoice/`; never on CI. The committed files are authoritative, and
`build-package.sh` stages `Sound/` and counts the voice files. The verifier fails on missing, stale or orphan audio, on
mood-mapping problems and on a spoken INFO with no speaker. Detail: `tools/voice/README.md`.

```sh
tools/voice/setup.sh [--download-models]   # venv and (optionally) the pinned models; generate.py creates the wine prefix ~/.wine-goobelt-voice on first use
export GOOBELT_SKYRIM_SOURCE="/path/to/Skyrim Special Edition/Data/Skyrim.esm"   # or GOOBELT_SKYRIM_LIPGEN=<game>/Tools/LipGen
tools/generate-voice.sh                    # manifest, then generate missing/stale lines
tools/generate-voice.sh check              # missing/stale/orphan report, no GPU
```

- `GOOBELT_SKYRIM_SOURCE` (or `GOOBELT_SKYRIM_LIPGEN`) finds the Bethesda LipGen and xWMAEncode tools in your own game
  install (`<game>/Tools/LipGen`); they are never copied into the repo.
- Reroll a line that sounds wrong: `tools/generate-voice.sh --reroll <file>.fuz` (bumps its seed), listen via
  `build/voice/index.html`, then commit `seeds.json`, `state.json` and the `.fuz`.
- Nicole's lines for other mods' dialogue (Unforgiving Devices, Devious Lore, SexLab Romance, NFF) are listed in
  `tools/voice/external-lines.tsv`, generated by the same command into `assets/voice-packs/<pack>/sound/voice/` and
  packaged as the FOMOD step "Nicole's voice for other mods" (Unforgiving Devices in the core install). `check` lists a
  recording that failed its guards as a warning; `build-package.sh` verifies each pack's file count and folder.
- Edit a mood: change the mood column in `tools/voice/nicole-moods.tsv` (moods are defined in `tools/voice/voices/nicole.json`),
  then run `tools/generate-voice.sh` and `tools/quick-check.sh` (the mood also sets the response's Emotion in the ESP).
  When a response text changes, update its row and re-check the mood.

## CI

`.github/workflows/build.yml` runs the same bootstrap and build steps on
Ubuntu, with `.NET` installed by `actions/setup-dotnet`, then uploads the ZIP
as a build artifact. The pinned checkouts are fetched into the workspace at
`tools/deps` (there is no separate cache).

The package job needs the game's `Skyrim.esm`, which hosted runners do not have,
so it uses a self-hosted Linux x64 runner with Docker installed and the master at
`/opt/Skyrim.esm`. The job runs in an Ubuntu 22.04 container; the workflow mounts
the master read-only and sets `GOOBELT_SKYRIM_SOURCE` to it. The workflow checks
the path up front and fails fast when it is wrong. If the file is missing on the
host, Docker creates a directory at that path instead: remove that directory
before placing the file.

The native toolchain cache (about 3 GB) is `/opt/goobelt-native-cache` on the runner
host, which Docker creates on the first run and every branch shares. Nothing
expires it; delete the directory to force a clean toolchain setup.

To release, publish a release on GitHub with a new `v<major>.<minor>.<patch>` tag
(`v0.3.227` builds version `0.3.227`). That starts the build, and a second job on a
GitHub-hosted runner then attaches the ZIP to the release. Saving a draft does not
start a build. See `AGENTS.md` "Before any public release" first.

External source revisions are pinned by `tools/deps.lock`; update that file
deliberately when moving to newer UD/DDNG/PAPYRUS revisions, then run
`tools/bootstrap-deps.sh --refresh` locally.
