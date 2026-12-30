#!/bin/bash
# Builds the optional SKSE plugin (native/; the armored Soul-Goo tempering sync) into build/native/GooBeltNative.dll on Linux: clang-cl and lld-link
# against the MSVC CRT and Windows SDK unpacked by xwin, with CommonLibSSE-GG from vcpkg. Runs the same way on an
# Ubuntu CI runner with LLVM installed.
#
# Usage:
#   tools/build-native.sh --setup     Download xwin, splat the SDK (accepts the Microsoft license) and bootstrap vcpkg.
#   tools/build-native.sh             Configure and build build/native/GooBeltNative.dll, then check its exports and imports.
#
# Environment:
#   GOOBELT_NATIVE_CACHE  Tool cache (default: $HOME/.cache/goobelt-native): xwin, the splatted SDK, vcpkg and its
#                         binary cache. Nothing in it is committed.
#   GOOBELT_LLVM_BIN      LLVM tool directory (default: /usr/lib/llvm-19/bin).
#   BUILD_DIR             CMake build directory (default: build/native/cmake).
set -euo pipefail

SCRIPT_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
ROOT=$(cd "$SCRIPT_DIR/.." && pwd -P)
source "$SCRIPT_DIR/lib/common.sh"

export GOOBELT_NATIVE_CACHE=${GOOBELT_NATIVE_CACHE:-"$HOME/.cache/goobelt-native"}
export GOOBELT_LLVM_BIN=${GOOBELT_LLVM_BIN:-/usr/lib/llvm-19/bin}
CACHE=$GOOBELT_NATIVE_CACHE
OUT_DIR="$ROOT/build/native"
BUILD_DIR=${BUILD_DIR:-"$OUT_DIR/cmake"}
PLUGIN=GooBeltNative
TRIPLET=x64-windows-static-md-xwin

# Pinned tool versions. The vcpkg commit only selects the vcpkg tool and its scripts; package versions come from the
# baselines in native/vcpkg-configuration.json.
XWIN_VERSION=0.10.0
VCPKG_COMMIT=fc6345e114c2e2c4f9714037340ccb08326b3e8c

# System DLLs the plugin may import: Windows itself plus the Visual C++ 2015-2022 redistributable, which SKSE needs too.
ALLOWED_IMPORTS='^(kernel32|user32|advapi32|ole32|oleaut32|shell32|version|dbghelp|bcrypt|d3d11|dxgi|d3dcompiler_47|ws2_32|vcruntime140|vcruntime140_1|msvcp140|api-ms-win-crt-[a-z]+-l1-[0-9]+-[0-9]+)\.dll$'

usage() {
    echo "usage: $0 [--setup]" >&2
}

setup() {
    mkdir -p "$CACHE/bin" "$CACHE/download"
    if [[ ! -x "$CACHE/bin/xwin" ]] || [[ "$("$CACHE/bin/xwin" --version)" != "xwin $XWIN_VERSION" ]]; then
        local name="xwin-$XWIN_VERSION-x86_64-unknown-linux-musl"
        curl -fsSL -o "$CACHE/download/$name.tar.gz" \
            "https://github.com/Jake-Shadle/xwin/releases/download/$XWIN_VERSION/$name.tar.gz"
        tar -xzf "$CACHE/download/$name.tar.gz" -C "$CACHE/download"
        install -m 755 "$CACHE/download/$name/xwin" "$CACHE/bin/xwin"
    fi
    if [[ ! -d "$CACHE/winsysroot/VC/Tools/MSVC" ]]; then
        # The winsysroot layout lets clang-cl and lld-link find everything with one /winsysroot flag; MS arch names
        # (x64) are what that layout expects. Symlinks stay on for the SDK's mixed-case include names.
        # Splat beside the final path and move it, so an interrupted run is not mistaken for a finished SDK. The unpack
        # directory goes too because splat moves files out of it.
        rm -rf "$CACHE/winsysroot" "$CACHE/winsysroot.tmp" "$CACHE/xwin-cache/unpack"
        "$CACHE/bin/xwin" --accept-license --cache-dir "$CACHE/xwin-cache" --http-retry 3 \
            splat --use-winsysroot-style --preserve-ms-arch-notation --output "$CACHE/winsysroot.tmp"
        mv "$CACHE/winsysroot.tmp" "$CACHE/winsysroot"
    fi
    # The commit check makes a persistent cache follow a changed pin.
    if [[ ! -x "$CACHE/vcpkg/vcpkg" ]] || [[ "$(git -C "$CACHE/vcpkg" rev-parse HEAD)" != "$VCPKG_COMMIT" ]]; then
        if [[ ! -d "$CACHE/vcpkg/.git" ]]; then
            git clone https://github.com/microsoft/vcpkg.git "$CACHE/vcpkg"
        fi
        git -C "$CACHE/vcpkg" cat-file -e "$VCPKG_COMMIT^{commit}" 2>/dev/null || git -C "$CACHE/vcpkg" fetch --quiet origin
        git -C "$CACHE/vcpkg" checkout --quiet "$VCPKG_COMMIT"
        "$CACHE/vcpkg/bootstrap-vcpkg.sh" -disableMetrics
    fi
    link_sdk_lib_aliases
}

# CommonLibSSE links Advapi32.lib, Dbghelp.lib, Ole32.lib and Version.lib by those spellings. xwin's case symlinks
# cover the SDK's own spelling plus all-lower and all-upper case, not these, and lld-link is case-sensitive here.
link_sdk_lib_aliases() {
    local dir name target
    for dir in "$CACHE/winsysroot/Windows Kits/10/Lib/"*/um/x64; do
        for name in Advapi32 Dbghelp Ole32 Version; do
            target="${name,,}.lib"
            if [[ -e "$dir/$target" && ! -e "$dir/$name.lib" ]]; then
                ln -s "$target" "$dir/$name.lib"
            fi
        done
    done
}

check_dll() {
    local dll=$1 readobj="$GOOBELT_LLVM_BIN/llvm-readobj" exports imports bad
    exports=$("$readobj" --coff-exports "$dll" | awk '/Name:/ {print $2}')
    for symbol in SKSEPlugin_Version SKSEPlugin_Query SKSEPlugin_Load; do
        grep -qx "$symbol" <<<"$exports" || fail "$dll does not export $symbol"
    done
    imports=$("$readobj" --coff-imports "$dll" | awk '/Name:/ && /\.dll$/ {print tolower($2)}' | sort -u)
    bad=$(grep -Evx "$ALLOWED_IMPORTS" <<<"$imports" || true)
    [[ -z "$bad" ]] || fail "$dll imports unexpected DLLs: $bad"
    echo "Exports: $(tr '\n' ' ' <<<"$exports")"
    echo "Imports: $(tr '\n' ' ' <<<"$imports")"
}

case "${1:-}" in
    "")
        ;;
    --setup)
        setup
        exit 0
        ;;
    --help|-h)
        usage
        exit 0
        ;;
    *)
        usage
        exit 2
        ;;
esac

[[ -x "$CACHE/vcpkg/vcpkg" && -d "$CACHE/winsysroot/VC/Tools/MSVC" ]] || fail "tool cache $CACHE is not set up; run $0 --setup"
for tool in clang-cl lld-link llvm-lib llvm-rc llvm-mt llvm-readobj; do
    [[ -x "$GOOBELT_LLVM_BIN/$tool" ]] || fail "$GOOBELT_LLVM_BIN/$tool not found (set GOOBELT_LLVM_BIN)"
done
link_sdk_lib_aliases
command -v cmake >/dev/null 2>&1 || fail "cmake not found"
command -v ninja >/dev/null 2>&1 || fail "ninja not found"

export VCPKG_ROOT="$CACHE/vcpkg"
export VCPKG_DEFAULT_BINARY_CACHE="$CACHE/vcpkg-archives"
export VCPKG_DISABLE_METRICS=1
mkdir -p "$VCPKG_DEFAULT_BINARY_CACHE" "$OUT_DIR"

# VCPKG_APPLOCAL_DEPS runs a PowerShell DLL-copy step after each link; the plugin links static libraries only.
cmake -S "$ROOT/native" -B "$BUILD_DIR" -G Ninja \
    -DCMAKE_BUILD_TYPE=Release \
    -DCMAKE_TOOLCHAIN_FILE="$VCPKG_ROOT/scripts/buildsystems/vcpkg.cmake" \
    -DVCPKG_CHAINLOAD_TOOLCHAIN_FILE="$ROOT/native/cmake/clang-cl-xwin.cmake" \
    -DVCPKG_TARGET_TRIPLET="$TRIPLET" \
    -DVCPKG_HOST_TRIPLET=x64-linux \
    -DVCPKG_INSTALLED_DIR="$OUT_DIR/vcpkg_installed" \
    -DVCPKG_APPLOCAL_DEPS=OFF
cmake --build "$BUILD_DIR"

cp "$BUILD_DIR/$PLUGIN.dll" "$OUT_DIR/$PLUGIN.dll"
check_dll "$OUT_DIR/$PLUGIN.dll"

echo "DLL: build/native/$PLUGIN.dll sha256 $(sha256sum "$OUT_DIR/$PLUGIN.dll" | awk '{print $1}')"
