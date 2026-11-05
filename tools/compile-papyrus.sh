#!/bin/bash
# Local Papyrus compile loop for this repo.
#
# The bundled PapyrusCompiler.exe is managed .NET and runs under Mono, but its
# assembly step shells out to the native PapyrusAssembler.exe, which Mono cannot
# execute. So: compile with Mono (it always reports "Assembly failed" and exits
# non-zero), then assemble each emitted .pas with Wine. CI remains the
# authoritative gate; this exists to catch errors locally first.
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

command -v mono >/dev/null 2>&1 || fail "mono not found on PATH (install mono-runtime)"
command -v wine >/dev/null 2>&1 || fail "wine not found on PATH (install wine/wine64)"

COMPILER="$PAPYRUS_DIR/PapyrusCompiler.exe"
ASSEMBLER="$PAPYRUS_DIR/PapyrusAssembler.exe"
FLAGS="$PAPYRUS_DIR/Flags.flg"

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
LOG_FILE="$PAS_DIR/compiler.log"
trap 'rm -rf "$PAS_DIR"' EXIT

echo "Compiling ${#SOURCES[@]} script(s) from $SRC_DIR"
# Deliberately ignore the compiler's exit status: under Mono it cannot launch
# the native assembler and therefore always fails at the assembly stage. Real
# compile errors are detected below by the absence of a .pas for a .psc.
mono "$COMPILER" "$SRC_DIR" -o="$PAS_DIR" -all -i="$INCLUDES" -optimize -f="$FLAGS" \
    >"$LOG_FILE" 2>&1 || true

FAILED=()
for src in "${SOURCES[@]}"; do
    name=$(basename "$src" .psc)
    [[ -f "$PAS_DIR/$name.pas" ]] || FAILED+=("$name")
done

if (( ${#FAILED[@]} > 0 )); then
    cat "$LOG_FILE" >&2
    echo "error: ${#FAILED[@]} script(s) failed to compile: ${FAILED[*]}" >&2
    exit 1
fi

# The assembler derives the object name from the file name, so run it from the
# directory holding the .pas and pass only the basename.
ASSEMBLED=0
shopt -s nullglob
PAS_FILES=("$PAS_DIR"/*.pas)
shopt -u nullglob
for pas in "${PAS_FILES[@]}"; do
    name=$(basename "$pas" .pas)
    OUTPUT=$(cd "$PAS_DIR" && WINEPREFIX="${WINEPREFIX:-$HOME/.wine-papyrus}" \
        WINEDEBUG=-all WINEDLLOVERRIDES="mscoree,mshtml=" \
        wine "$ASSEMBLER" "$name" 2>&1) || true
    if [[ ! -f "$PAS_DIR/$name.pex" ]] || [[ "$OUTPUT" != *"Assembly succeeded"* ]]; then
        echo "$OUTPUT" >&2
        echo "error: assembly failed for $name" >&2
        exit 1
    fi
    ASSEMBLED=$((ASSEMBLED + 1))
done

mkdir -p "$OUT_DIR"
cp "$PAS_DIR"/*.pex "$OUT_DIR"/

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

echo "Compiled and assembled $ASSEMBLED script(s) into $OUT_DIR"
