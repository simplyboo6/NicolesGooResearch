#!/bin/bash
# Fast inner-loop check: build the records tool, regenerate the ESP, and run the
# verifier. Does not compile Papyrus, stage a package, or create a ZIP.
#
# Usage:
#   tools/quick-check.sh                 Build + regenerate + verify.
#   tools/quick-check.sh --verify-only   Verify the existing build/GooBelt.esp.
#
# Use --verify-only when only verifier code changed; record changes need a
# regeneration to reach the ESP.
set -euo pipefail

SCRIPT_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
ROOT=$(cd "$SCRIPT_DIR/.." && pwd -P)
DOTNET=${DOTNET:-dotnet}
MODE=generate

usage() {
    echo "usage: $0 [--verify-only]" >&2
}

case "${1:-}" in
    "")
        ;;
    --verify-only|-v)
        MODE=verify
        ;;
    --help|-h)
        usage
        exit 0
        ;;
    *)
        echo "error: unknown argument: $1" >&2
        usage
        exit 2
        ;;
esac
if [[ $# -gt 1 ]]; then
    echo "error: too many arguments" >&2
    usage
    exit 2
fi

if ! command -v "$DOTNET" >/dev/null 2>&1; then
    if [[ -x "$HOME/.dotnet/dotnet" ]]; then
        DOTNET="$HOME/.dotnet/dotnet"
    else
        echo "error: dotnet not found (install the .NET SDK, run tools/bootstrap-deps.sh --install-dotnet, or set DOTNET)" >&2
        exit 1
    fi
fi

cd "$ROOT"

echo "Building records tool..."
"$DOTNET" build "$ROOT/tools/GooBelt.Records/GooBelt.Records.csproj" --nologo -v:minimal

if [[ "$MODE" == "verify" ]]; then
    [[ -f "$ROOT/build/GooBelt.esp" ]] || {
        echo "error: build/GooBelt.esp not found; run without --verify-only first" >&2
        exit 1
    }
    echo "Verifying existing ESP..."
    "$DOTNET" run --project "$ROOT/tools/GooBelt.Records" --no-build -- --verify "$ROOT/build/GooBelt.esp"
else
    echo "Regenerating ESP and running verifier..."
    "$DOTNET" run --project "$ROOT/tools/GooBelt.Records" --no-build --
fi
