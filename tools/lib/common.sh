#!/bin/bash
# Shared helpers for the tools/*.sh scripts. Source this file; do not execute it.
#
# Callers set SCRIPT_DIR and ROOT first, then:
#   source "$SCRIPT_DIR/lib/common.sh"
# It changes no shell options; the caller decides on set -e.

fail() {
    echo "error: $*" >&2
    exit 1
}

# True when "$1" is a dotnet that satisfies global.json. The check runs from the repo
# root so global.json's rollForward rule decides whether the SDK is acceptable.
has_sdk() {
    (cd "$ROOT" && "$1" --version >/dev/null 2>&1)
}

# Resolves the dotnet executable into DOTNET; returns 1 when none is usable. Order:
# $DOTNET (default "dotnet") on PATH, DEPS_DIR/dotnet, tools/deps/dotnet, ~/.dotnet.
locate_dotnet() {
    local requested=${DOTNET:-dotnet}
    local resolved candidate
    resolved=$(command -v "$requested" 2>/dev/null || true)
    if [[ -n "$resolved" ]] && has_sdk "$resolved"; then
        DOTNET=$resolved
        return 0
    fi
    for candidate in "${DEPS_DIR:+$DEPS_DIR/dotnet/dotnet}" "$ROOT/tools/deps/dotnet/dotnet" "$HOME/.dotnet/dotnet"; do
        if [[ -n "$candidate" && -x "$candidate" ]] && has_sdk "$candidate"; then
            DOTNET=$candidate
            return 0
        fi
    done
    return 1
}

find_dotnet() {
    locate_dotnet || fail "dotnet not found (install the .NET SDK, run tools/bootstrap-deps.sh --install-dotnet, or set DOTNET)"
}

# The pinned checkouts live in tools/deps by default; bootstrap creates them there.
# Exports the paths the generator and compile-papyrus.sh read, unless already set.
setup_deps_env() {
    if [[ -z "${DEPS_DIR:-}" && -d "$ROOT/tools/deps/PAPYRUS" ]]; then
        DEPS_DIR="$ROOT/tools/deps"
    fi
    if [[ -n "${DEPS_DIR:-}" ]]; then
        export PAPYRUS_DIR=${PAPYRUS_DIR:-"$DEPS_DIR/PAPYRUS"}
        export UD_SRC_DIR=${UD_SRC_DIR:-"$DEPS_DIR/UnforgivingDevices/Scripts/Source"}
        export GOOBELT_DD_SOURCE=${GOOBELT_DD_SOURCE:-"$DEPS_DIR/DeviousDevicesNG/Devious Devices - Expansion.esm"}
    fi
}

# Fails unless every checkout under DEPS_DIR is at its tools/deps.lock pin. Offline:
# bootstrap-deps.sh --check only reads the local checkouts. Skipped when no DEPS_DIR is
# in use (the caller supplied PAPYRUS_DIR/UD_SRC_DIR directly).
check_deps_pinned() {
    [[ -n "${DEPS_DIR:-}" ]] || return 0
    DEPS_DIR="$DEPS_DIR" "$ROOT/tools/bootstrap-deps.sh" --check >/dev/null \
        || fail "dependencies under $DEPS_DIR do not match tools/deps.lock (run tools/bootstrap-deps.sh --pin)"
}
