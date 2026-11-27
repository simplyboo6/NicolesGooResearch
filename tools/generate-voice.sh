#!/bin/bash
# Regenerates the voice manifest from the records tool, then runs the voice pipeline.
#
# Usage:
#   tools/generate-voice.sh [generate.py arguments]
#   tools/generate-voice.sh check            List missing/stale/orphan/guard-failed lines (no GPU, no wine).
#                                            Includes the lines for other mods (tools/voice/external-lines.tsv); an
#                                            external recording that failed its guards is a warning, not a failure.
#   tools/generate-voice.sh pack-manifest    Expected .fuz count per external voice pack (used by build-package.sh).
#   tools/generate-voice.sh --dry-run        Show what would be generated.
#   tools/generate-voice.sh --reroll FILE    Move FILE's seed past its recorded attempts and regenerate it.
#   tools/generate-voice.sh accept --only FILE   Ship a listened-to external take that failed its guards (encodes its kept wav).
#   tools/generate-voice.sh design --mood M Design mood M's anchor (--all-moods for every mood without one).
#
# The manifest rebuild is skipped for check, pack-manifest, --dry-run and design (no side effects; they use the committed
# tools/voice/lines.json). SKIP_MANIFEST=1 skips it for any command.
# Exit status: 1 if any line written in a run failed its pitch/speaker guards (the line is still written).
# Needs tools/voice/setup.sh run once, wine, and the game's Creation Kit LipGen tools
# (GOOBELT_SKYRIM_SOURCE or GOOBELT_SKYRIM_LIPGEN; see tools/voice/README.md).
set -euo pipefail

SCRIPT_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
ROOT=$(cd "$SCRIPT_DIR/.." && pwd -P)
PYTHON="$ROOT/tools/voice/.venv/bin/python"
source "$SCRIPT_DIR/lib/common.sh"

if [[ "${1:-}" == "--help" || "${1:-}" == "-h" ]]; then
    # Print the leading comment block only (up to the first non-comment line).
    sed -n '2,/^[^#]/{/^#/s/^# \{0,1\}//p}' "${BASH_SOURCE[0]}"
    exit 0
fi

if [[ ! -x "$PYTHON" ]]; then
    echo "error: tools/voice/.venv not found; run tools/voice/setup.sh first" >&2
    exit 1
fi

# Wine and the Bethesda tools are only needed when audio is actually encoded.
needs_tools=1
rebuild_manifest=1
for arg in "$@"; do
    case "$arg" in
        check|pack-manifest|design|--dry-run) needs_tools=0; rebuild_manifest=0 ;;
        accept) rebuild_manifest=0 ;;
    esac
done
if [[ "$needs_tools" == 1 ]]; then
    if ! command -v wine >/dev/null 2>&1; then
        echo "error: wine not found; install it to run xWMAEncode.exe and LipGenerator.exe" >&2
        exit 1
    fi
    lipgen=${GOOBELT_SKYRIM_LIPGEN:-}
    if [[ -z "$lipgen" && -n "${GOOBELT_SKYRIM_SOURCE:-}" ]]; then
        # GOOBELT_SKYRIM_SOURCE is <game>/Data/Skyrim.esm.
        lipgen="$(dirname "$(dirname "$GOOBELT_SKYRIM_SOURCE")")/Tools/LipGen/LipGenerator"
    fi
    if [[ -z "$lipgen" || ! -f "$lipgen/LipGenerator.exe" || ! -f "$lipgen/xWMAEncode.exe" ]]; then
        echo "error: LipGenerator.exe / xWMAEncode.exe not found${lipgen:+ in $lipgen}; set GOOBELT_SKYRIM_SOURCE (the game's Data/Skyrim.esm) or GOOBELT_SKYRIM_LIPGEN (the game's Tools/LipGen/LipGenerator directory) and install the Creation Kit tools" >&2
        exit 1
    fi
    export GOOBELT_SKYRIM_LIPGEN="$lipgen"
fi

if [[ "${SKIP_MANIFEST:-0}" != 1 && "$rebuild_manifest" == 1 ]]; then
    find_dotnet
    setup_deps_env
    echo "Building records tool and writing the voice manifest..."
    "$DOTNET" build "$ROOT/tools/GooBelt.Records/GooBelt.Records.csproj" --nologo -v:minimal -p:RestoreLockedMode=true
    "$DOTNET" run --project "$ROOT/tools/GooBelt.Records" --no-build -- --write-voice-manifest
fi

cd "$ROOT"
exec "$PYTHON" tools/voice/generate.py "$@"
