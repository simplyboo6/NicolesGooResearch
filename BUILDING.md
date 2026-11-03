# Building GooBelt

The repo contains source and the required runtime assets only. The compiler and
the two Skyrim source projects are fetched outside the repository by
`tools/bootstrap-deps.sh`, pinned to the commits in `tools/deps.lock`.

## Prerequisites

- `git`, `curl`, `7z` or `7zz`, `unzip`
- `mono` and `wine` (for the managed Papyrus compiler and native assembler)
- .NET SDK pinned by `global.json`; `tools/bootstrap-deps.sh --install-dotnet`
  installs it into the dependency directory if needed

On Debian/Ubuntu:

```sh
sudo dpkg --add-architecture i386
sudo apt-get update
sudo apt-get install -y mono-runtime wine wine32:i386 p7zip-full unzip
tools/bootstrap-deps.sh --install-dotnet
```

## Build

```sh
export GOOBELT_SKYRIM_SOURCE="/path/to/Skyrim Special Edition/Data/Skyrim.esm"
tools/bootstrap-deps.sh --pin
tools/build-package.sh 0.3.18
```

`GOOBELT_SKYRIM_SOURCE` is required for the static exterior cell override. If
`assets/ck/GooBelt.ck-edited.esp` exists, `build-package.sh` merges its terrain,
navmesh, and `GooBelt_*` placements after generation; set
`GOOBELT_CK_SOURCE` to point at a different CK-edited donor.

The package is written to `build/GooBelt-Phase2-Test-<version>.zip` and includes the generated
`seq/GooBelt.seq`.
`bootstrap-deps.sh` defaults to a `.goobelt-deps/` cache beside the repo;
`build-package.sh` detects it automatically. Builds are reproducible at the
source/content level; the generated ESP is byte-identical for the same inputs,
while Papyrus emission timestamps and ZIP mtimes can change archive hashes.

Useful variants:

```sh
# Reuse already-compiled PEX files (faster; no compiler check)
SKIP_COMPILE=1 tools/build-package.sh 0.1.17

# Use an isolated dependency checkout
DEPS_DIR=/tmp/goobelt-deps tools/bootstrap-deps.sh --pin
DEPS_DIR=/tmp/goobelt-deps tools/build-package.sh 0.1.17

# Verify an existing dependency checkout
DEPS_DIR=/tmp/goobelt-deps tools/bootstrap-deps.sh --check
```

`build-package.sh` runs the Mutagen generator, compiles Papyrus, renders the
versioned README/test plan from `packaging/`, stages the ESP/PEX and
`assets/textures/`, and
verifies the archive ESP hash and required entries.

Devious Curses is not needed to build this mod. Phase 2 uses it as a soft runtime
visibility dependency through the compile-only `Scripts/Compat/DCursesLib.psc`
stub; Phase 3 will use its runtime API more heavily. Its local archive is kept in
the parent `skyrim_ae/` folder.

## CI

`.github/workflows/build.yml` runs the same bootstrap and build steps on
Ubuntu, with `.NET` installed by `actions/setup-dotnet`, then uploads the ZIP
as a build artifact. External source revisions are pinned by
`tools/deps.lock`; update that file deliberately when moving to newer
UD/DDNG/PAPYRUS revisions.
