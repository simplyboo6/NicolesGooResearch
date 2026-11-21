#!/bin/bash
# Build a complete MO2-ready Nicole's Goo Research archive from the generated ESP, compiled PEX,
# packaging templates and loose textures.
#
# Usage: tools/build-package.sh <version>
#   e.g. tools/build-package.sh 0.1.17
#
# Optional environment:
#   OUTPUT=...          Output zip path (default: build/NicolesGooResearch-<version>.zip)
#   SKIP_COMPILE=1      Reuse existing Scripts/*.pex instead of running the compiler
#                       (only together with NO_PACKAGE=1; a package always compiles)
#   NO_PACKAGE=1        Generate + compile + verify only; skip staging and the ZIP
#   TEXTURE_SOURCE=...  Texture root (default: assets/textures)
#   MESH_SOURCE=...     Mesh root (default: assets/meshes)
#   SOUND_SOURCE=...    Sound root, staged as Sound/ (default: assets/sound)
#   DOTNET=...          dotnet executable (default: dotnet, then DEPS_DIR/dotnet, ~/.dotnet)
set -euo pipefail

SCRIPT_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
ROOT=$(cd "$SCRIPT_DIR/.." && pwd -P)
source "$SCRIPT_DIR/lib/common.sh"

VERSION=${1:-}
if [[ -z "$VERSION" ]]; then
    echo "usage: $0 <version>" >&2
    exit 2
fi
if [[ ! "$VERSION" =~ ^[0-9A-Za-z._-]+$ ]]; then
    echo "error: version may contain only letters, digits, dot, underscore and hyphen" >&2
    exit 2
fi

if [[ "${SKIP_COMPILE:-0}" == "1" && "${NO_PACKAGE:-0}" != "1" ]]; then
    echo "error: SKIP_COMPILE=1 is only allowed with NO_PACKAGE=1; a package must ship freshly compiled scripts" >&2
    exit 2
fi

OUTPUT=$(realpath -m -- "${OUTPUT:-"$ROOT/build/NicolesGooResearch-$VERSION.zip"}")
TEXTURE_SOURCE=${TEXTURE_SOURCE:-"$ROOT/assets/textures"}
MESH_SOURCE=${MESH_SOURCE:-"$ROOT/assets/meshes"}
SOUND_SOURCE=${SOUND_SOURCE:-"$ROOT/assets/sound"}
FACE_GEOM="meshes/actors/character/facegendata/facegeom/GooBelt.esp/00000811.nif"
FACE_TINT="textures/actors/character/facegendata/facetint/GooBelt.esp/00000811.dds"
TEMPLATE_DIR="$ROOT/packaging"
# The hand-listed Warded textures: checked in the sources and again in the archive.
WARDED_TEXTURES=(
    goobelt/warded1/belt_wards_d.dds goobelt/warded1/belt_wards_n.dds goobelt/warded1/belt_wards_em.dds
    goobelt/warded1/bra_wards_d.dds goobelt/warded1/bra_wards_n.dds goobelt/warded1/bra_wards_em.dds
    goobelt/warded1/collar_ward_d.dds goobelt/warded1/collar_ward_n.dds goobelt/warded1/collar_ward_em.dds
    goobelt/warded1/armcuffs_ward_d.dds goobelt/warded1/armcuffs_ward_n.dds goobelt/warded1/armcuffs_ward_em.dds
    goobelt/warded1/legcuffs_ward_d.dds goobelt/warded1/legcuffs_ward_n.dds goobelt/warded1/legcuffs_ward_em.dds
)
SEVEN_ZIP=${SEVEN_ZIP:-7z}
if ! command -v "$SEVEN_ZIP" >/dev/null 2>&1 && [[ "$SEVEN_ZIP" == "7z" ]] && command -v 7zz >/dev/null 2>&1; then
    SEVEN_ZIP=7zz
fi

setup_deps_env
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

command -v sha256sum >/dev/null 2>&1 || fail "sha256sum not found"
if [[ "${NO_PACKAGE:-0}" != "1" ]]; then
    command -v "$SEVEN_ZIP" >/dev/null 2>&1 || fail "$SEVEN_ZIP not found (install 7-Zip)"
    command -v unzip >/dev/null 2>&1 || fail "unzip not found"
fi

find_dotnet

if [[ "${NO_PACKAGE:-0}" != "1" ]]; then
    for file in "$TEMPLATE_DIR/README.txt" "$TEMPLATE_DIR/TESTPLAN.txt"; do
        [[ -f "$file" ]] || fail "missing packaging template: $file"
    done
    for file in "${WARDED_TEXTURES[@]}"; do
        [[ -f "$TEXTURE_SOURCE/$file" ]] || fail "missing texture: $TEXTURE_SOURCE/$file"
    done
    # Nicole's generated voice (tools/generate-voice.sh); an archive without it would play her silent.
    [[ -d "$SOUND_SOURCE" ]] || fail "missing sound directory: $SOUND_SOURCE (run tools/generate-voice.sh)"
    [[ -n "$(find "$SOUND_SOURCE" -type f -name '*.fuz' -print -quit)" ]] || fail "no .fuz voice files under $SOUND_SOURCE (run tools/generate-voice.sh)"
    # The whole sound tree is staged but only .fuz files are verified, so a stray file would ship unchecked.
    stray=$(find "$SOUND_SOURCE" -type f ! -name '*.fuz')
    [[ -z "$stray" ]] || fail "non-.fuz files under $SOUND_SOURCE (remove them):"$'\n'"$stray"
    # Nicole has no template, so the game needs her CK-exported face files; without them she
    # renders with a dark face. See docs/ck-nicole-face.md.
    [[ -f "$MESH_SOURCE/${FACE_GEOM#meshes/}" ]] || fail "missing Nicole face mesh: $MESH_SOURCE/${FACE_GEOM#meshes/} (see docs/ck-nicole-face.md)"
    [[ -f "$TEXTURE_SOURCE/${FACE_TINT#textures/}" ]] || fail "missing Nicole face tint: $TEXTURE_SOURCE/${FACE_TINT#textures/} (see docs/ck-nicole-face.md)"
fi

cd "$ROOT"

check_deps_pinned

# Remove the previous outputs so the existence checks below cannot pass on leftovers.
rm -f "$ROOT/build/GooBelt.esp" "$ROOT/build/seq/GooBelt.seq"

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
mkdir -p "$STAGE/GooBelt/Scripts" "$STAGE/GooBelt/meshes" "$STAGE/GooBelt/textures" "$STAGE/GooBelt/Sound"
cp "$ROOT/build/GooBelt.esp" "$STAGE/GooBelt/GooBelt.esp"
for file in "${PEX_FILES[@]}"; do
    cp "$ROOT/Scripts/$file" "$STAGE/GooBelt/Scripts/"
done
[[ -f "$ROOT/build/seq/GooBelt.seq" ]] || fail "generator did not write build/seq/GooBelt.seq"
mkdir -p "$STAGE/GooBelt/seq"
cp "$ROOT/build/seq/GooBelt.seq" "$STAGE/GooBelt/seq/"
cp -R "$MESH_SOURCE/." "$STAGE/GooBelt/meshes/"
cp -R "$TEXTURE_SOURCE/." "$STAGE/GooBelt/textures/"
cp -R "$SOUND_SOURCE/." "$STAGE/GooBelt/Sound/"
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
    "$FACE_GEOM"
    "$FACE_TINT"
    "seq/GooBelt.seq"
)
for file in "${WARDED_TEXTURES[@]}"; do
    EXPECTED_ENTRIES+=("textures/$file")
done
for file in "${PEX_FILES[@]}"; do
    EXPECTED_ENTRIES+=("Scripts/$file")
done
while IFS= read -r file; do
    EXPECTED_ENTRIES+=("meshes/${file#"$MESH_SOURCE/"}")
done < <(find "$MESH_SOURCE" -type f | LC_ALL=C sort)
while IFS= read -r file; do
    EXPECTED_ENTRIES+=("textures/${file#"$TEXTURE_SOURCE/"}")
done < <(find "$TEXTURE_SOURCE" -type f | LC_ALL=C sort)
VOICE_FILES=0
while IFS= read -r file; do
    EXPECTED_ENTRIES+=("Sound/${file#"$SOUND_SOURCE/"}")
    VOICE_FILES=$((VOICE_FILES + 1))
done < <(find "$SOUND_SOURCE" -type f -name '*.fuz' | LC_ALL=C sort)
ARCHIVE_ENTRIES=$(unzip -Z1 "$TMP_ZIP")
for entry in "${EXPECTED_ENTRIES[@]}"; do
    grep -Fxq "$entry" <<<"$ARCHIVE_ENTRIES" || fail "archive is missing $entry"
done

# Every staged file must be in the archive with identical content, and the archive must hold
# nothing else (directory entries are ignored; only files are compared).
mkdir "$STAGE/unzipped"
unzip -q "$TMP_ZIP" -d "$STAGE/unzipped"
hash_tree() {
    (cd "$1" && find . -type f -print0 | LC_ALL=C sort -z | xargs -0 -r sha256sum)
}
diff <(hash_tree "$STAGE/GooBelt") <(hash_tree "$STAGE/unzipped") >/dev/null \
    || fail "archive contents differ from the staged files (missing, extra or changed entries)"
ARCHIVE_FILES=$(unzip -Z1 "$TMP_ZIP" | grep -vc '/$' || true)
STAGED_FILES=$(find "$STAGE/GooBelt" -type f | wc -l)
[[ "$ARCHIVE_FILES" == "$STAGED_FILES" ]] || fail "archive has $ARCHIVE_FILES file entries, expected $STAGED_FILES"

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
echo "Voice:    voice files: $VOICE_FILES"
echo "ESP:      $ESP_HASH  build/GooBelt.esp"
echo "ZIP:      $ZIP_HASH  $OUTPUT"
echo "Archive:  ESP, SEQ, README, TESTPLAN, assets, PEX:"
printf '          %s\n' "${PEX_FILES[@]}"
