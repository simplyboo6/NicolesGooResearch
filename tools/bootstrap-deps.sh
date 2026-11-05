#!/bin/bash
# Fetch the external sources that are not committed to this repo.
#
# The build uses three projects from GitHub: PAPYRUS (compiler),
# UnforgivingDevices (script APIs) and DeviousDevicesNG (source records). They are
# pinned in tools/deps.lock and fetched into this repository under tools/deps;
# no binaries are added to the repo. Only Skyrim.esm stays external.
#
# Each checkout is a partial clone limited by the sparse patterns in the lock, so
# only the files the build reads are downloaded.
#
# Usage: tools/bootstrap-deps.sh [--pin] [--check] [--refresh[=NAME]] [--install-dotnet]
#
# Environment:
#   DEPS_DIR=...        Where to put the three checkouts (default: tools/deps)
#   DOTNET=...          Existing dotnet executable
#   DOTNET_VERSION=...  SDK version for --install-dotnet (default: 10.0.403)
set -euo pipefail

SCRIPT_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
ROOT=$(cd "$SCRIPT_DIR/.." && pwd -P)
LOCK="$ROOT/tools/deps.lock"
DEFAULT_DEPS_DIR="$ROOT/tools/deps"
DEPS_DIR=${DEPS_DIR:-"$DEFAULT_DEPS_DIR"}
DOTNET_VERSION=${DOTNET_VERSION:-10.0.403}
PIN=0
CHECK=0
REFRESH=0
REFRESH_NAME=""
INSTALL_DOTNET=0

usage() {
    echo "usage: $0 [--pin] [--check] [--refresh[=NAME]] [--install-dotnet]" >&2
}

fail() {
    echo "error: $*" >&2
    exit 1
}

for argument in "$@"; do
    case "$argument" in
        --pin) PIN=1 ;;
        --check) CHECK=1 ;;
        --refresh) REFRESH=1 ;;
        --refresh=*)
            REFRESH=1
            REFRESH_NAME=${argument#--refresh=}
            [[ -n "$REFRESH_NAME" ]] || fail "--refresh= needs a dependency name"
            ;;
        --install-dotnet) INSTALL_DOTNET=1 ;;
        -h|--help) usage; exit 0 ;;
        *) usage; fail "unknown argument: $argument" ;;
    esac
done

[[ "$REFRESH" == "1" && "$CHECK" == "1" ]] && fail "--refresh cannot be combined with --check"

# The paths each checkout must contain, declared once for the fetcher and --check.
# Directory entries must be non-empty: an empty sparse match would silently compile
# against nothing. --check asserts these without touching the network.
required_paths() {
    case "$1" in
        PAPYRUS)
            printf '%s\n' PapyrusCompiler.exe PapyrusAssembler.exe Flags.flg SRC
            ;;
        UnforgivingDevices)
            printf '%s\n' Scripts/Source
            ;;
        DeviousDevicesNG)
            printf '%s\n' 'Devious Devices - Expansion.esm'
            ;;
        *)
            return 1
            ;;
    esac
}

verify_dep_paths() {
    local name=$1
    local dest=$2
    local path
    # An unknown name would otherwise yield no paths and pass vacuously.
    required_paths "$name" >/dev/null || fail "$name: no required-path list for this dependency (see $LOCK)"
    while IFS= read -r path; do
        if [[ -d "$dest/$path" ]]; then
            [[ -n "$(ls -A "$dest/$path")" ]] || fail "$name: $path is empty in $dest"
        else
            [[ -f "$dest/$path" ]] || fail "$name: missing $path in $dest"
        fi
    done < <(required_paths "$name")
}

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
    for candidate in "$DEPS_DIR/dotnet/dotnet" "$HOME/.dotnet/dotnet"; do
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

if [[ "$REFRESH" == "1" ]]; then
    # Delete the pinned checkouts before the fetch loop so a changed pin or sparse
    # scope is re-applied from scratch; DEPS_DIR may also hold the SDK, so remove
    # only the directories named by the lock.
    removed=0
    while IFS='|' read -r name _ || [[ -n "$name" ]]; do
        [[ -z "$name" || "$name" == \#* ]] && continue
        if [[ -z "$REFRESH_NAME" || "$name" == "$REFRESH_NAME" ]]; then
            echo "Refreshing $name: removing $DEPS_DIR/$name"
            rm -rf "${DEPS_DIR:?}/$name"
            removed=$((removed + 1))
        fi
    done < "$LOCK"
    (( removed > 0 )) || fail "unknown dependency for --refresh: $REFRESH_NAME (see $LOCK)"
fi

check_dep() {
    local name=$1
    local url=$2
    local sha=$3
    local sparse=$4
    local dest="$DEPS_DIR/$name"
    local -a patterns=()
    IFS=';' read -r -a patterns <<<"$sparse"

    if [[ "$CHECK" == "1" ]]; then
        [[ -d "$dest/.git" ]] || fail "missing $name at $dest"
        [[ -z "$(git -C "$dest" status --porcelain)" ]] || fail "$name has local changes"
        local actual
        actual=$(git -C "$dest" rev-parse HEAD)
        [[ "$actual" == "$sha" ]] || fail "$name is at $actual, expected $sha"
        verify_dep_paths "$name" "$dest"
        echo "$name: $actual"
        return
    fi

    local created=0
    if [[ ! -d "$dest/.git" ]]; then
        echo "Cloning $name into $dest"
        # A blobless partial clone keeps the fetch to trees plus the sparse files;
        # servers without partial-clone support reject --filter, so retry plainly.
        if ! git clone --filter=blob:none --no-checkout --sparse "$url" "$dest"; then
            rm -rf "$dest"
            git clone --no-checkout --sparse "$url" "$dest"
        fi
        created=1
    fi

    if [[ "$created" == "1" || "$PIN" == "1" ]]; then
        if [[ "$created" == "0" && "$PIN" == "1" && -n "$(git -C "$dest" status --porcelain)" ]]; then
            fail "$name has local changes; commit/stash them or use a clean DEPS_DIR"
        fi
        # The sparse scope must be set before the first checkout: the clone has no
        # worktree, and checking out first would materialise every path. --no-cone
        # keeps the lock's patterns literal instead of cone directory expansion.
        git -C "$dest" sparse-checkout set --no-cone "${patterns[@]}"
        # Some servers refuse fetching a bare SHA, so fall back to a full ref fetch.
        # With --filter=blob:none that still downloads commits and trees only.
        git -C "$dest" fetch --depth 1 origin "$sha" 2>/dev/null || git -C "$dest" fetch origin
        git -C "$dest" checkout --detach "$sha" >/dev/null 2>&1 \
            || fail "$name: cannot check out $sha from $url (check $LOCK)"
    else
        local actual
        actual=$(git -C "$dest" rev-parse HEAD)
        if [[ "$actual" != "$sha" ]]; then
            echo "warning: $name is at $actual, lock expects $sha (use --pin to enforce)" >&2
        fi
    fi

    verify_dep_paths "$name" "$dest"
    echo "$name: $(git -C "$dest" rev-parse HEAD)"
}

while IFS='|' read -r name url sha sparse || [[ -n "$name" ]]; do
    [[ -z "$name" || "$name" == \#* ]] && continue
    [[ -n "$sparse" ]] || fail "$name: lock entry has no sparse-pattern column (see $LOCK)"
    check_dep "$name" "$url" "$sha" "$sparse"
done < "$LOCK"

if [[ "$CHECK" == "1" ]]; then
    echo "Dependencies OK under $DEPS_DIR"
else
    echo "Dependencies ready under $DEPS_DIR"
    if [[ "$DEPS_DIR" == "$DEFAULT_DEPS_DIR" ]]; then
        echo "tools/build-package.sh picks up $DEPS_DIR automatically"
    else
        echo "Use DEPS_DIR=$DEPS_DIR when running tools/build-package.sh"
    fi
fi
