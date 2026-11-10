#!/bin/bash
# Local Papyrus compile loop for this repo.
#
# The bundled PapyrusCompiler.exe is managed .NET and runs under Mono, but its
# assembly step shells out to the native PapyrusAssembler.exe, which Mono cannot
# execute. So: compile with Mono (it always reports "Assembly failed" and exits
# non-zero), then assemble each emitted .pas with Wine. CI remains the
# authoritative gate; this exists to catch errors locally first.
#
# Both stages run one process per script, PAPYRUS_JOBS at a time (default: nproc).
# Measured with 27 scripts: the compiler's own "-all" mode takes ~400 s under Mono
# (it is ~40x slower than one process per script, which takes ~2.7 s each), so we
# invoke it per file instead. The .pas output is identical to "-all" apart from
# the .compileTime line. Each Mono process peaks at roughly 0.4-0.7 GB RSS, so on
# a small-memory machine lower PAPYRUS_JOBS.
#
# Builds are incremental: a script is only recompiled when its inputs changed or
# its PEX no longer matches the one recorded in $OUT_DIR/.papyrus-build.sha256.
# See "Work out which scripts need building" below for what counts as an input.
#
# Environment knobs: SRC_DIR, OUT_DIR, PAPYRUS_DIR, UD_SRC_DIR, COMPAT_DIR,
# WINEPREFIX (default $HOME/.wine-papyrus), PAPYRUS_JOBS (parallel jobs, min 1),
# PAPYRUS_FORCE=1 (ignore the recorded hashes and recompile every script).
set -euo pipefail

SCRIPT_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
ROOT=$(cd "$SCRIPT_DIR/.." && pwd -P)

SRC_DIR=${SRC_DIR:-"$ROOT/Scripts/Source"}
OUT_DIR=${OUT_DIR:-"$ROOT/Scripts"}
PAPYRUS_DIR=${PAPYRUS_DIR:-"$ROOT/tools/deps/PAPYRUS"}
# The pinned UD sources under tools/deps are the default: $PAPYRUS_DIR/SRC_UD is a
# stripped snapshot, so our scripts type-check against the full pinned tree. Set
# UD_SRC_DIR explicitly to compile against a live sibling clone instead.
UD_SRC_DIR=${UD_SRC_DIR:-"$ROOT/tools/deps/UnforgivingDevices/Scripts/Source"}
# Compile-only signature stubs for optional soft dependencies.
COMPAT_DIR=${COMPAT_DIR:-"$ROOT/Scripts/Compat"}

fail() {
    echo "error: $*" >&2
    exit 1
}

# Resolve to absolute paths: the compile and assemble jobs change directory, so a
# relative value would break. A missing directory is left as given so the
# existence checks below can report it.
abs_dir() {
    (cd "$1" 2>/dev/null && pwd -P) || echo "$1"
}
SRC_DIR=$(abs_dir "$SRC_DIR")
PAPYRUS_DIR=$(abs_dir "$PAPYRUS_DIR")
UD_SRC_DIR=$(abs_dir "$UD_SRC_DIR")
COMPAT_DIR=$(abs_dir "$COMPAT_DIR")
mkdir -p "$OUT_DIR"
OUT_DIR=$(abs_dir "$OUT_DIR")

PAPYRUS_JOBS=${PAPYRUS_JOBS:-$(nproc)}
[[ "$PAPYRUS_JOBS" =~ ^[0-9]+$ ]] && (( PAPYRUS_JOBS >= 1 )) || PAPYRUS_JOBS=1

command -v mono >/dev/null 2>&1 || fail "mono not found on PATH (install mono-runtime)"
command -v wine >/dev/null 2>&1 || fail "wine not found on PATH (install wine/wine64)"

COMPILER="$PAPYRUS_DIR/PapyrusCompiler.exe"
ASSEMBLER="$PAPYRUS_DIR/PapyrusAssembler.exe"
FLAGS="$PAPYRUS_DIR/Flags.flg"
WINE_PREFIX=${WINEPREFIX:-$HOME/.wine-papyrus}

[[ -f "$COMPILER" ]] || fail "$COMPILER missing; run tools/bootstrap-deps.sh (fetches the pinned PAPYRUS checkout, or set PAPYRUS_DIR)"
[[ -f "$ASSEMBLER" ]] || fail "$ASSEMBLER missing; run tools/bootstrap-deps.sh (fetches the pinned PAPYRUS checkout, or set PAPYRUS_DIR)"
[[ -f "$FLAGS" ]] || fail "$FLAGS missing; run tools/bootstrap-deps.sh (fetches the pinned PAPYRUS checkout, or set PAPYRUS_DIR)"
[[ -d "$SRC_DIR" ]] || fail "source directory not found: $SRC_DIR"
[[ -d "$UD_SRC_DIR" ]] || fail "UD source directory not found: $UD_SRC_DIR; run tools/bootstrap-deps.sh (fetches the pinned UnforgivingDevices sources, or set UD_SRC_DIR)"

shopt -s nullglob
SOURCES=("$SRC_DIR"/*.psc)
shopt -u nullglob
(( ${#SOURCES[@]} > 0 )) || fail "no .psc files in $SRC_DIR"

# Based on $PAPYRUS_DIR/BUILD_SINGLE.bat. The live UD sources replace PAPYRUS's
# stripped SRC_UD snapshot; SRC_DD is PAPYRUS's DD base (not DDNG's dist source).
INCLUDE_CANDIDATES=(
    "$SRC_DIR"
    "$COMPAT_DIR"
    "$PAPYRUS_DIR/SRC"
    "$UD_SRC_DIR"
    "$PAPYRUS_DIR/SRC_SLAL"
    "$PAPYRUS_DIR/SRC_SLR"
    "$PAPYRUS_DIR/SRC_SSPP"
    "$PAPYRUS_DIR/SRC_MME"
    "$PAPYRUS_DIR/SRC_OTHER"
    "$PAPYRUS_DIR/SRC_LAL"
    "$PAPYRUS_DIR/SRC_LLOTHER"
    "$PAPYRUS_DIR/SRC_ZAZ"
    "$PAPYRUS_DIR/SRC_PO3"
    "$PAPYRUS_DIR/SRC_DD"
    "$PAPYRUS_DIR/SRC_SKYUI"
    "$PAPYRUS_DIR/SRC_UIEXT"
    "$PAPYRUS_DIR/SRC_PAPUTIL"
    "$PAPYRUS_DIR/SRC_SXL"
    "$PAPYRUS_DIR/SRC_MFG"
    "$PAPYRUS_DIR/SRC_RM"
    "$PAPYRUS_DIR/SRC_FNIS"
    "$PAPYRUS_DIR/SRC_SLA"
    "$PAPYRUS_DIR/SRC_IWW"
    "$PAPYRUS_DIR/SRC_XPMSE"
    "$PAPYRUS_DIR/SRC_ST"
)

INCLUDES=""
for dir in "${INCLUDE_CANDIDATES[@]}"; do
    [[ -d "$dir" ]] || continue
    if [[ -z "$INCLUDES" ]]; then
        INCLUDES="$dir"
    else
        INCLUDES="$INCLUDES;$dir"
    fi
done

PAS_DIR=$(mktemp -d)
trap 'rm -rf "$PAS_DIR"' EXIT

# The compiler is run from SRC_DIR with just the script's file name, one process
# per script. Its exit status is deliberately ignored: under Mono it cannot
# launch the native assembler and therefore always fails at the assembly stage.
# Real compile errors are detected below by the absence of a .pas for a .psc.
compile_one() {
    local name=$1
    cd "$SRC_DIR"
    mono "$COMPILER" "$name.psc" -o="$PAS_DIR" -i="$INCLUDES" -optimize -f="$FLAGS" \
        >"$PAS_DIR/$name.compile.log" 2>&1 || true
}

# The assembler derives the object name from the file name, so run it from the
# directory holding the .pas and pass only the basename. Success needs both the
# .pex and the "Assembly succeeded" message; the exit status is not reliable.
assemble_one() {
    local name=$1
    cd "$PAS_DIR"
    WINEPREFIX="$WINE_PREFIX" WINEDEBUG=-all WINEDLLOVERRIDES="mscoree,mshtml=" \
        wine "$ASSEMBLER" "$name" >"$PAS_DIR/$name.asm.log" 2>&1 || true
}
export -f compile_one assemble_one
export COMPILER SRC_DIR PAS_DIR INCLUDES FLAGS ASSEMBLER WINE_PREFIX

NAMES=()
for src in "${SOURCES[@]}"; do
    NAMES+=("$(basename "$src" .psc)")
done

# A renamed or deleted script would otherwise leave its old PEX in OUT_DIR,
# which a locally assembled package would ship. Only prune the canonical output
# directory: a user-supplied OUT_DIR may contain other mods' PEX files.
if [[ "$SRC_DIR" -ef "$ROOT/Scripts/Source" && "$OUT_DIR" -ef "$ROOT/Scripts" ]]; then
    shopt -s nullglob
    for pex in "$OUT_DIR"/*.pex; do
        name=$(basename "$pex" .pex)
        [[ -f "$SRC_DIR/$name.psc" ]] || rm -f "$pex"
    done
    shopt -u nullglob
fi

# Work out which scripts need building. Papyrus type-checks a script against every
# script it references, so hashing a source file alone would miss, for example, a
# parent's changed signature breaking its children. A script's input hash therefore
# covers its own source, every local script it transitively references, and the
# toolchain and include directories. References are found by matching identifiers
# against local script names, which can only over-rebuild (a name in a comment
# counts) and never under-rebuild. The identifiers are lower-cased because Papyrus
# is case-insensitive.
sha256_of() {
    sha256sum "$1" | cut -d' ' -f1
}

BUILD_MANIFEST="$OUT_DIR/.papyrus-build.sha256"

# Includes this script, so changing the compiler options below invalidates the
# cache. SRC_DIR is skipped: local sources are tracked per script.
TOOLCHAIN_HASH=$(
    {
        sha256sum "$SCRIPT_DIR/compile-papyrus.sh" "$COMPILER" "$ASSEMBLER" "$FLAGS"
        for dir in "${INCLUDE_CANDIDATES[@]}"; do
            [[ -d "$dir" && ! "$dir" -ef "$SRC_DIR" ]] || continue
            find "$dir" -type f -name '*.psc' -print0 | LC_ALL=C sort -z | xargs -0 -r sha256sum
        done
    } | sha256sum | cut -d' ' -f1
)

LOCAL_SCRIPTS=$(printf '%s\n' "${NAMES[@]}" | tr '[:upper:]' '[:lower:]' | LC_ALL=C sort -u)
declare -A SOURCE_HASHES=() DIRECT_REFS=() INPUT_HASHES=()
for name in "${NAMES[@]}"; do
    SOURCE_HASHES[${name,,}]=$(sha256_of "$SRC_DIR/$name.psc")
    DIRECT_REFS[${name,,}]=$(
        tr -cs 'A-Za-z0-9_' '\n' <"$SRC_DIR/$name.psc" | tr '[:upper:]' '[:lower:]' | LC_ALL=C sort -u |
            LC_ALL=C comm -12 - <(printf '%s\n' "$LOCAL_SCRIPTS")
    )
done

# Prints the input hash for one script: a walk of the reference graph from it.
input_hash() {
    local -A seen=()
    local -a pending=("${1,,}")
    local current ref
    while (( ${#pending[@]} > 0 )); do
        current=${pending[-1]}
        unset 'pending[-1]'
        [[ -z "${seen[$current]:-}" ]] || continue
        seen[$current]=1
        for ref in ${DIRECT_REFS[$current]}; do
            pending+=("$ref")
        done
    done
    {
        echo "$TOOLCHAIN_HASH"
        for ref in "${!seen[@]}"; do
            echo "$ref ${SOURCE_HASHES[$ref]}"
        done | LC_ALL=C sort
    } | sha256sum | cut -d' ' -f1
}

# The PEX hash is part of each manifest line so that a PEX left over from an
# interrupted copy, or replaced by hand, is rebuilt rather than trusted.
STALE=()
for name in "${NAMES[@]}"; do
    INPUT_HASHES[$name]=$(input_hash "$name")
    pex="$OUT_DIR/$name.pex"
    if [[ "${PAPYRUS_FORCE:-}" != 1 && -f "$pex" ]] &&
        grep -qxF -- "${INPUT_HASHES[$name]} $(sha256_of "$pex") $name" "$BUILD_MANIFEST" 2>/dev/null; then
        continue
    fi
    STALE+=("$name")
done

if (( ${#STALE[@]} == 0 )); then
    echo "All ${#NAMES[@]} script(s) up to date in $OUT_DIR"
    exit 0
fi

echo "Compiling ${#STALE[@]} of ${#NAMES[@]} script(s) from $SRC_DIR ($PAPYRUS_JOBS job(s))"
printf '%s\0' "${STALE[@]}" | xargs -0 -n1 -P "$PAPYRUS_JOBS" bash -c 'compile_one "$1"' _

FAILED=()
for name in "${STALE[@]}"; do
    [[ -f "$PAS_DIR/$name.pas" ]] || FAILED+=("$name")
done

if (( ${#FAILED[@]} > 0 )); then
    for name in "${FAILED[@]}"; do
        echo "--- compiler output for $name ---" >&2
        cat "$PAS_DIR/$name.compile.log" >&2
    done
    echo "error: ${#FAILED[@]} script(s) failed to compile: ${FAILED[*]}" >&2
    exit 1
fi

# Assemble the first script on its own before going parallel: on a cold Wine
# prefix (fresh CI runner) the first call creates the prefix and starts the
# wineserver, and concurrent first calls race on that. A serial first call is
# simpler than "wineboot -i" or a persistent "wineserver -p", and leaves no
# wineserver of ours to stop afterwards (so we never touch unrelated Wine).
echo "Assembling ${#STALE[@]} script(s)"
assemble_one "${STALE[0]}"
if (( ${#STALE[@]} > 1 )); then
    printf '%s\0' "${STALE[@]:1}" | xargs -0 -n1 -P "$PAPYRUS_JOBS" bash -c 'assemble_one "$1"' _
fi

ASSEMBLED=0
for name in "${STALE[@]}"; do
    if [[ ! -f "$PAS_DIR/$name.pex" ]] || ! grep -q "Assembly succeeded" "$PAS_DIR/$name.asm.log"; then
        cat "$PAS_DIR/$name.asm.log" >&2
        echo "error: assembly failed for $name" >&2
        exit 1
    fi
    ASSEMBLED=$((ASSEMBLED + 1))
done

cp "$PAS_DIR"/*.pex "$OUT_DIR"/

# Only recorded once every PEX is in place, and replaced atomically, so a failed
# or interrupted build can never mark a script as built.
for name in "${NAMES[@]}"; do
    echo "${INPUT_HASHES[$name]} $(sha256_of "$OUT_DIR/$name.pex") $name"
done >"$BUILD_MANIFEST.tmp"
mv "$BUILD_MANIFEST.tmp" "$BUILD_MANIFEST"

echo "Compiled and assembled $ASSEMBLED script(s) into $OUT_DIR ($(( ${#NAMES[@]} - ASSEMBLED )) unchanged)"
