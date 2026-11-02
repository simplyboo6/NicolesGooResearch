#!/bin/bash
# Fetch the external sources that are not committed to this repo.
#
# The build uses three sibling projects from GitHub: PAPYRUS (compiler),
# UnforgivingDevices (script APIs) and DeviousDevicesNG (source records). They are
# pinned in tools/deps.lock and cloned outside this repository; no binaries are
# added to the repo.
#
# Usage: tools/bootstrap-deps.sh [--pin] [--check] [--install-dotnet]
#
# Environment:
#   DEPS_DIR=...        Where to put the three checkouts (default: repo parent)
#   DOTNET=...          Existing dotnet executable
#   DOTNET_VERSION=...  SDK version for --install-dotnet (default: 10.0.403)
set -euo pipefail

SCRIPT_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
ROOT=$(cd "$SCRIPT_DIR/.." && pwd -P)
LOCK="$ROOT/tools/deps.lock"
DEPS_DIR=${DEPS_DIR:-"$(cd "$ROOT/.." && pwd -P)/.goobelt-deps"}
DOTNET_VERSION=${DOTNET_VERSION:-10.0.403}
PIN=0
CHECK=0
INSTALL_DOTNET=0

usage() {
    echo "usage: $0 [--pin] [--check] [--install-dotnet]" >&2
}

fail() {
    echo "error: $*" >&2
    exit 1
}

for argument in "$@"; do
    case "$argument" in
        --pin) PIN=1 ;;
        --check) CHECK=1 ;;
        --install-dotnet) INSTALL_DOTNET=1 ;;
        -h|--help) usage; exit 0 ;;
        *) usage; fail "unknown argument: $argument" ;;
    esac
done

command -v git >/dev/null 2>&1 || fail "git not found; install git"
[[ -f "$LOCK" ]] || fail "missing dependency lock file: $LOCK"

if [[ "$CHECK" == "0" ]]; then
    mkdir -p "$DEPS_DIR"
fi

missing_tools=()
for tool in unzip mono wine; do
    command -v "$tool" >/dev/null 2>&1 || missing_tools+=("$tool")
done
if [[ -n "${SEVEN_ZIP:-}" ]]; then
    command -v "$SEVEN_ZIP" >/dev/null 2>&1 || missing_tools+=("$SEVEN_ZIP")
elif command -v 7z >/dev/null 2>&1; then
    SEVEN_ZIP=7z
elif command -v 7zz >/dev/null 2>&1; then
    SEVEN_ZIP=7zz
else
    missing_tools+=("7z/7zz")
fi

has_sdk() {
    # Let global.json's rollForward rule decide whether this SDK satisfies the repo.
    (cd "$ROOT" && "$1" --version >/dev/null 2>&1)
}

find_dotnet() {
    if [[ -n "${DOTNET:-}" ]] && command -v "$DOTNET" >/dev/null 2>&1 && has_sdk "$DOTNET"; then
        return 0
    fi
    for candidate in "$DEPS_DIR/dotnet/dotnet" "$ROOT/../dotnet/dotnet" "$HOME/.dotnet/dotnet"; do
        if [[ -x "$candidate" ]] && has_sdk "$candidate"; then
            DOTNET="$candidate"
            return 0
        fi
    done
    local command_path
    command_path=$(command -v dotnet 2>/dev/null || true)
    if [[ -n "$command_path" ]] && has_sdk "$command_path"; then
        DOTNET="$command_path"
        return 0
    fi
    return 1
}

install_dotnet() {
    command -v curl >/dev/null 2>&1 || fail "curl not found; install curl or set DOTNET"
    local installer="$DEPS_DIR/dotnet-install.sh"
    echo "Installing .NET SDK $DOTNET_VERSION into $DEPS_DIR/dotnet"
    curl -fsSL https://dot.net/v1/dotnet-install.sh -o "$installer"
    bash "$installer" --version "$DOTNET_VERSION" --install-dir "$DEPS_DIR/dotnet" --no-path
    DOTNET="$DEPS_DIR/dotnet/dotnet"
}

if [[ "$CHECK" == "0" ]]; then
    if (( ${#missing_tools[@]} > 0 )); then
        echo "Missing system tools: ${missing_tools[*]}" >&2
        echo "Install them with your package manager, for example:" >&2
        echo "  sudo dpkg --add-architecture i386 && sudo apt-get update" >&2
        echo "  sudo apt-get install -y mono-runtime wine wine32:i386 p7zip-full unzip" >&2
        exit 1
    fi

    if [[ "$INSTALL_DOTNET" == "1" ]] && ! find_dotnet; then
        install_dotnet
    fi

    if ! find_dotnet; then
        fail "dotnet SDK $DOTNET_VERSION not found; run with --install-dotnet or install the SDK"
    fi
fi

check_dep() {
    local name=$1
    local url=$2
    local sha=$3
    local dest="$DEPS_DIR/$name"

    if [[ "$CHECK" == "1" ]]; then
        [[ -d "$dest/.git" ]] || fail "missing $name at $dest"
        [[ -z "$(git -C "$dest" status --porcelain)" ]] || fail "$name has local changes"
        local actual
        actual=$(git -C "$dest" rev-parse HEAD)
        [[ "$actual" == "$sha" ]] || fail "$name is at $actual, expected $sha"
        echo "$name: $actual"
        return
    fi

    local created=0
    if [[ ! -d "$dest/.git" ]]; then
        echo "Cloning $name into $dest"
        git clone --no-checkout "$url" "$dest"
        created=1
    fi

    if [[ "$created" == "1" || "$PIN" == "1" ]]; then
        if [[ "$created" == "0" && "$PIN" == "1" && -n "$(git -C "$dest" status --porcelain)" ]]; then
            fail "$name has local changes; commit/stash them or use a clean DEPS_DIR"
        fi
        git -C "$dest" fetch --depth 1 origin "$sha" 2>/dev/null || git -C "$dest" fetch origin
        git -C "$dest" checkout --detach "$sha" >/dev/null
    else
        local actual
        actual=$(git -C "$dest" rev-parse HEAD)
        if [[ "$actual" != "$sha" ]]; then
            echo "warning: $name is at $actual, lock expects $sha (use --pin to enforce)" >&2
        fi
    fi

    echo "$name: $(git -C "$dest" rev-parse HEAD)"
}

while IFS='|' read -r name url sha; do
    [[ -z "$name" || "$name" == \#* ]] && continue
    check_dep "$name" "$url" "$sha"
done < "$LOCK"

if [[ "$CHECK" == "1" ]]; then
    echo "Dependencies OK under $DEPS_DIR"
else
    echo "Dependencies ready under $DEPS_DIR"
    echo "Use DEPS_DIR=$DEPS_DIR when running tools/build-package.sh"
fi
