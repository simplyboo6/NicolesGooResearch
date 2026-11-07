#!/bin/bash
# Build a complete MO2-ready GooBelt archive from the generated ESP, compiled PEX,
# packaging templates and loose textures.
#
# Usage: tools/build-package.sh <version>
#   e.g. tools/build-package.sh 0.1.17
#
# Optional environment:
#   OUTPUT=...          Output zip path (default: build/GooBelt-Phase2-Test-<version>.zip)
#   SKIP_COMPILE=1      Reuse existing Scripts/*.pex instead of running the compiler
#   NO_PACKAGE=1        Generate + compile + verify only; skip staging and the ZIP
#   TEXTURE_SOURCE=...  Texture root (default: assets/textures)
#   MESH_SOURCE=...     Mesh root (default: assets/meshes)
#   DOTNET=...          dotnet executable (default: dotnet, then DEPS_DIR/dotnet, ~/.dotnet)
set -euo pipefail

SCRIPT_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
ROOT=$(cd "$SCRIPT_DIR/.." && pwd -P)

VERSION=${1:-}
if [[ -z "$VERSION" ]]; then
    echo "usage: $0 <version>" >&2
    exit 2
fi
if [[ ! "$VERSION" =~ ^[0-9A-Za-z._-]+$ ]]; then
    echo "error: version may contain only letters, digits, dot, underscore and hyphen" >&2
    exit 2
fi

OUTPUT=$(realpath -m -- "${OUTPUT:-"$ROOT/build/GooBelt-Phase2-Test-$VERSION.zip"}")
TEXTURE_SOURCE=${TEXTURE_SOURCE:-"$ROOT/assets/textures"}
MESH_SOURCE=${MESH_SOURCE:-"$ROOT/assets/meshes"}
TEMPLATE_DIR="$ROOT/packaging"
DOTNET=${DOTNET:-dotnet}
SEVEN_ZIP=${SEVEN_ZIP:-7z}
if ! command -v "$SEVEN_ZIP" >/dev/null 2>&1 && [[ "$SEVEN_ZIP" == "7z" ]] && command -v 7zz >/dev/null 2>&1; then
    SEVEN_ZIP=7zz
fi

# The pinned checkouts live in tools/deps by default; bootstrap creates them there.
if [[ -z "${DEPS_DIR:-}" && -d "$ROOT/tools/deps/PAPYRUS" ]]; then
    DEPS_DIR="$ROOT/tools/deps"
fi
if [[ -n "${DEPS_DIR:-}" ]]; then
    export PAPYRUS_DIR=${PAPYRUS_DIR:-"$DEPS_DIR/PAPYRUS"}
    export UD_SRC_DIR=${UD_SRC_DIR:-"$DEPS_DIR/UnforgivingDevices/Scripts/Source"}
    export GOOBELT_DD_SOURCE=${GOOBELT_DD_SOURCE:-"$DEPS_DIR/DeviousDevicesNG/Devious Devices - Expansion.esm"}
fi
mkdir -p "$ROOT/build"
if [[ -z "${GOOBELT_CK_SOURCE:-}" ]]; then
    export GOOBELT_CK_SOURCE="$ROOT/assets/ck/GooBelt.esp"
fi
[[ -f "$GOOBELT_CK_SOURCE" ]] || {
    echo "error: manual CK source not found: $GOOBELT_CK_SOURCE" >&2
    echo "Run: dotnet run --project tools/GooBelt.Records -- --bootstrap-source build/GooBelt.esp assets/ck/GooBelt.esp" >&2
    exit 1
}
STAGE=""
TMP_ZIP="${OUTPUT}.tmp.$$"
GEN_LOG=$(mktemp)
trap 'if [[ -n "$STAGE" ]]; then rm -rf "$STAGE"; fi; rm -f "$TMP_ZIP" "$GEN_LOG"' EXIT

fail() {
    echo "error: $*" >&2
    exit 1
}

command -v sha256sum >/dev/null 2>&1 || fail "sha256sum not found"
if [[ "${NO_PACKAGE:-0}" != "1" ]]; then
    command -v "$SEVEN_ZIP" >/dev/null 2>&1 || fail "$SEVEN_ZIP not found (install 7-Zip)"
    command -v unzip >/dev/null 2>&1 || fail "unzip not found"
fi

if ! command -v "$DOTNET" >/dev/null 2>&1; then
    if [[ -n "${DEPS_DIR:-}" && -x "$DEPS_DIR/dotnet/dotnet" ]]; then
        DOTNET="$DEPS_DIR/dotnet/dotnet"
    elif [[ -x "$HOME/.dotnet/dotnet" ]]; then
        DOTNET="$HOME/.dotnet/dotnet"
    else
        fail "dotnet not found (install the .NET SDK, run tools/bootstrap-deps.sh --install-dotnet, or set DOTNET)"
    fi
fi

if [[ "${NO_PACKAGE:-0}" != "1" ]]; then
    for file in "$TEMPLATE_DIR/README.txt" "$TEMPLATE_DIR/TESTPLAN.txt"; do
        [[ -f "$file" ]] || fail "missing packaging template: $file"
    done
    for file in \
        belt_latex_d.dds belt_latex_n.dds belt_latex_em.dds \
        bra_latex_d.dds bra_latex_n.dds bra_latex_em.dds \
        zad_chitin_e_001.dds; do
        [[ -f "$TEXTURE_SOURCE/goobelt/latex_2/$file" ]] || fail "missing texture: $TEXTURE_SOURCE/goobelt/latex_2/$file"
    done
    [[ -f "$MESH_SOURCE/goobelt/beltPadded_go_black.nif" ]] || fail "missing mesh: $MESH_SOURCE/goobelt/beltPadded_go_black.nif"
    [[ -f "$MESH_SOURCE/goobelt/braPadded_go_black.nif" ]] || fail "missing mesh: $MESH_SOURCE/goobelt/braPadded_go_black.nif"
    for file in \
        belt_wards_d.dds belt_wards_n.dds belt_wards_em.dds \
        bra_wards_d.dds bra_wards_n.dds bra_wards_em.dds \
        collar_ward_d.dds collar_ward_n.dds collar_ward_em.dds; do
        [[ -f "$TEXTURE_SOURCE/goobelt/warded1/$file" ]] || fail "missing texture: $TEXTURE_SOURCE/goobelt/warded1/$file"
    done
    for file in beltPadded_go_warded.nif braPadded_go_warded.nif collarPadded_go_warded.nif; do
        [[ -f "$MESH_SOURCE/goobelt/$file" ]] || fail "missing mesh: $MESH_SOURCE/goobelt/$file"
    done
fi

# Nicole has no template, so the game needs her CK-exported face files; without them she renders
# with a dark face. See docs/ck-nicole-appearance-template.md.
FACE_GEOM="meshes/actors/character/facegendata/facegeom/GooBelt.esp/00000811.nif"
FACE_TINT="textures/actors/character/facegendata/facetint/GooBelt.esp/00000811.dds"
[[ -f "$MESH_SOURCE/${FACE_GEOM#meshes/}" ]] || fail "missing Nicole face mesh: $MESH_SOURCE/${FACE_GEOM#meshes/} (see docs/ck-nicole-appearance-template.md)"
[[ -f "$TEXTURE_SOURCE/${FACE_TINT#textures/}" ]] || fail "missing Nicole face tint: $TEXTURE_SOURCE/${FACE_TINT#textures/} (see docs/ck-nicole-appearance-template.md)"

cd "$ROOT"

echo "Generating ESP..."
"$DOTNET" restore "$ROOT/tools/GooBelt.Records/GooBelt.Records.csproj" --locked-mode
"$DOTNET" run --project "$ROOT/tools/GooBelt.Records" --no-restore | tee "$GEN_LOG"
[[ -f "$ROOT/build/GooBelt.esp" ]] || fail "generator did not write build/GooBelt.esp"
VERIFIER_LINE=$(grep -E '^(PASS|FAILED):' "$GEN_LOG" | tail -n 1)
[[ "$VERIFIER_LINE" == PASS:* ]] || fail "generator did not report PASS"

if [[ "${SKIP_COMPILE:-0}" != "1" ]]; then
    echo "Compiling Papyrus..."
    "$ROOT/tools/compile-papyrus.sh"
else
    echo "Skipping Papyrus compile (SKIP_COMPILE=1)"
fi
# Derive the packaged PEX list from the sources so adding a script cannot
# silently leave it out of the archive.
shopt -s nullglob
PAPYRUS_SOURCES=("$ROOT/Scripts/Source"/*.psc)
shopt -u nullglob
(( ${#PAPYRUS_SOURCES[@]} > 0 )) || fail "no Papyrus sources in Scripts/Source"
PEX_FILES=()
for source in "${PAPYRUS_SOURCES[@]}"; do
    PEX_FILES+=("$(basename "$source" .psc).pex")
done
mapfile -t PEX_FILES < <(printf '%s\n' "${PEX_FILES[@]}" | sort)
for file in "${PEX_FILES[@]}"; do
    [[ -f "$ROOT/Scripts/$file" ]] || fail "missing compiled script: Scripts/$file"
done

if [[ "${NO_PACKAGE:-0}" == "1" ]]; then
    ESP_HASH=$(sha256sum "$ROOT/build/GooBelt.esp" | awk '{print $1}')
    echo
    echo "=== GooBelt check manifest ==="
    echo "Version:  $VERSION"
    echo "Verifier: $VERIFIER_LINE"
    echo "Source:   $GOOBELT_CK_SOURCE"
    echo "Scripts:  ${#PEX_FILES[@]} PEX"
    printf '          %s\n' "${PEX_FILES[@]}"
    echo "ESP:      $ESP_HASH  build/GooBelt.esp"
    echo "Package:  skipped (NO_PACKAGE=1)"
    exit 0
fi

STAGE=$(mktemp -d "$ROOT/build/package.XXXXXX")
mkdir -p "$STAGE/GooBelt/Scripts" "$STAGE/GooBelt/meshes" "$STAGE/GooBelt/textures"
cp "$ROOT/build/GooBelt.esp" "$STAGE/GooBelt/GooBelt.esp"
for file in "${PEX_FILES[@]}"; do
    cp "$ROOT/Scripts/$file" "$STAGE/GooBelt/Scripts/"
done
[[ -f "$ROOT/build/seq/GooBelt.seq" ]] || fail "generator did not write build/seq/GooBelt.seq"
mkdir -p "$STAGE/GooBelt/seq"
cp "$ROOT/build/seq/GooBelt.seq" "$STAGE/GooBelt/seq/"
mkdir -p "$STAGE/GooBelt/docs"
cp "$ROOT/docs/manual-ck-residue.md" "$STAGE/GooBelt/docs/"
cp "$ROOT/docs/manual-shack-placement.md" "$STAGE/GooBelt/docs/"
cp -R "$MESH_SOURCE/." "$STAGE/GooBelt/meshes/"
cp -R "$TEXTURE_SOURCE/." "$STAGE/GooBelt/textures/"
for path in 'textures\goobelt\latex_2\belt_latex_d.dds' 'textures\goobelt\latex_2\belt_latex_n.dds' 'textures\goobelt\latex_2\belt_latex_em.dds' 'textures\goobelt\latex_2\zad_chitin_e_001.dds'; do
    LC_ALL=C grep -a -q -F "$path" "$STAGE/GooBelt/meshes/goobelt/beltPadded_go_black.nif" || fail "ground mesh is missing $path"
done
for path in 'textures\goobelt\latex_2\bra_latex_d.dds' 'textures\goobelt\latex_2\bra_latex_n.dds' 'textures\goobelt\latex_2\bra_latex_em.dds' 'textures\goobelt\latex_2\zad_chitin_e_001.dds'; do
    LC_ALL=C grep -a -q -F "$path" "$STAGE/GooBelt/meshes/goobelt/braPadded_go_black.nif" || fail "bra ground mesh is missing $path"
done
for path in 'textures\goobelt\warded1\belt_wards_d.dds' 'textures\goobelt\warded1\belt_wards_n.dds' 'textures\goobelt\warded1\belt_wards_em.dds' 'textures\goobelt\latex_2\zad_chitin_e_001.dds'; do
    LC_ALL=C grep -a -q -F "$path" "$STAGE/GooBelt/meshes/goobelt/beltPadded_go_warded.nif" || fail "warded belt ground mesh is missing $path"
done
for path in 'textures\goobelt\warded1\bra_wards_d.dds' 'textures\goobelt\warded1\bra_wards_n.dds' 'textures\goobelt\warded1\bra_wards_em.dds' 'textures\goobelt\latex_2\zad_chitin_e_001.dds'; do
    LC_ALL=C grep -a -q -F "$path" "$STAGE/GooBelt/meshes/goobelt/braPadded_go_warded.nif" || fail "warded bra ground mesh is missing $path"
done
for path in 'textures\goobelt\warded1\collar_ward_d.dds' 'textures\goobelt\warded1\collar_ward_n.dds' 'textures\goobelt\warded1\collar_ward_em.dds' 'textures\goobelt\latex_2\zad_chitin_e_001.dds'; do
    LC_ALL=C grep -a -q -F "$path" "$STAGE/GooBelt/meshes/goobelt/collarPadded_go_warded.nif" || fail "collar ground mesh is missing $path"
done
sed "s/@VERSION@/$VERSION/g" "$TEMPLATE_DIR/README.txt" > "$STAGE/GooBelt/README.txt"
sed "s/@VERSION@/$VERSION/g" "$TEMPLATE_DIR/TESTPLAN.txt" > "$STAGE/GooBelt/TESTPLAN.txt"

mkdir -p "$(dirname "$OUTPUT")"
rm -f "$TMP_ZIP"
(cd "$STAGE/GooBelt" && "$SEVEN_ZIP" a -tzip "$TMP_ZIP" . >/dev/null)

expected_esp=$(sha256sum "$STAGE/GooBelt/GooBelt.esp" | awk '{print $1}')
actual_esp=$(unzip -p "$TMP_ZIP" GooBelt.esp | sha256sum | awk '{print $1}')
[[ "$expected_esp" == "$actual_esp" ]] || fail "archive ESP hash does not match generated ESP"

EXPECTED_ENTRIES=(
    "GooBelt.esp"
    "README.txt"
    "TESTPLAN.txt"
    "meshes/goobelt/beltPadded_go_black.nif"
    "textures/goobelt/latex_2/belt_latex_d.dds"
    "textures/goobelt/latex_2/belt_latex_n.dds"
    "textures/goobelt/latex_2/belt_latex_em.dds"
    "textures/goobelt/latex_2/zad_chitin_e_001.dds"
    "meshes/goobelt/beltPadded_go_warded.nif"
    "meshes/goobelt/braPadded_go_warded.nif"
    "meshes/goobelt/collarPadded_go_warded.nif"
    "textures/goobelt/warded1/belt_wards_d.dds"
    "textures/goobelt/warded1/belt_wards_n.dds"
    "textures/goobelt/warded1/belt_wards_em.dds"
    "textures/goobelt/warded1/bra_wards_d.dds"
    "textures/goobelt/warded1/bra_wards_n.dds"
    "textures/goobelt/warded1/bra_wards_em.dds"
    "textures/goobelt/warded1/collar_ward_d.dds"
    "textures/goobelt/warded1/collar_ward_n.dds"
    "textures/goobelt/warded1/collar_ward_em.dds"
    "$FACE_GEOM"
    "$FACE_TINT"
    "seq/GooBelt.seq"
    "docs/manual-ck-residue.md"
    "docs/manual-shack-placement.md"
)
for file in "${PEX_FILES[@]}"; do
    EXPECTED_ENTRIES+=("Scripts/$file")
done
while IFS= read -r file; do
    EXPECTED_ENTRIES+=("meshes/${file#"$MESH_SOURCE/"}")
done < <(find "$MESH_SOURCE" -type f | LC_ALL=C sort)
while IFS= read -r file; do
    EXPECTED_ENTRIES+=("textures/${file#"$TEXTURE_SOURCE/"}")
done < <(find "$TEXTURE_SOURCE" -type f | LC_ALL=C sort)
ARCHIVE_ENTRIES=$(unzip -Z1 "$TMP_ZIP")
for entry in "${EXPECTED_ENTRIES[@]}"; do
    grep -Fxq "$entry" <<<"$ARCHIVE_ENTRIES" || fail "archive is missing $entry"
done

mv "$TMP_ZIP" "$OUTPUT"
ESP_HASH=$expected_esp
ZIP_HASH=$(sha256sum "$OUTPUT" | awk '{print $1}')
trap - EXIT
rm -rf "$STAGE" "$GEN_LOG"
echo
echo "=== GooBelt build manifest ==="
echo "Version:  $VERSION"
echo "Verifier: $VERIFIER_LINE"
echo "Source:   $GOOBELT_CK_SOURCE"
echo "Scripts:  ${#PEX_FILES[@]} PEX"
echo "ESP:      $ESP_HASH  build/GooBelt.esp"
echo "ZIP:      $ZIP_HASH  $OUTPUT"
echo "Archive:  ESP, SEQ, README, TESTPLAN, 2 docs, assets, PEX:"
printf '          %s\n' "${PEX_FILES[@]}"
