#!/bin/bash
# Build a complete MO2-ready Nicole's Goo Research archive from the generated ESP, compiled PEX,
# packaging templates and loose textures.
#
# The archive is a FOMOD installer: fomod/ plus "00 Core" (always installed), "10 KS Hair" (the optional KS Hairdos
# hair: GooBelt - KS Hair.esp and the matching FaceGen files), "30 Tempering" (the optional tempering support:
# GooBelt - Tempering.esp and SKSE/Plugins/GooBeltNative.dll, built by tools/build-native.sh) and the optional voice
# folders: "20 Voice - Core" (Nicole's own lines) plus one folder per external pack (Unforgiving Devices, Devious Lore,
# SexLab Romance, NFF). No voice files are forced into "00 Core".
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
#   VOICE_PACKS_SOURCE=...  Voice pack root (default: assets/voice-packs; one folder per mod, with a sound/ tree)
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
VOICE_PACKS_SOURCE=${VOICE_PACKS_SOURCE:-"$ROOT/assets/voice-packs"}
# SkyUI reads Interface/Translations/<name>_ENGLISH.txt as UTF-16 LE with a BOM and CRLF; the repo keeps UTF-8.
TRANSLATION_SOURCE="$ROOT/assets/interface/translations/GooBelt_ENGLISH.txt"
TRANSLATION_ENTRY="Interface/Translations/GooBelt_ENGLISH.txt"
FACE_GEOM="meshes/actors/character/facegendata/facegeom/GooBelt.esp/00000811.nif"
FACE_TINT="textures/actors/character/facegendata/facetint/GooBelt.esp/00000811.dds"
TEMPLATE_DIR="$ROOT/packaging"
FOMOD_TEMPLATE_DIR="$TEMPLATE_DIR/fomod"
# The KS Hair option's FaceGen files (docs/ck-nicole-face.md "KS Hair look") and its patch plugin.
KS_SOURCE="$ROOT/assets/optional/ks-hair"
KS_ESP_NAME="GooBelt - KS Hair.esp"
CORE_DIR="00 Core"
CORE_VOICE_DIR="20 Voice - Core"
KS_DIR="10 KS Hair"
# The optional tempering support: the recipe plugin and the SKSE plugin that makes tempered armor count.
TEMPER_ESP_NAME="GooBelt - Tempering.esp"
TEMPER_DIR="30 Tempering"
NATIVE_DLL="$ROOT/build/native/GooBeltNative.dll"
NATIVE_DLL_ENTRY="SKSE/Plugins/GooBeltNative.dll"
# License texts of the libraries statically linked into the DLL; shipped beside it (committed, see the port check below).
NATIVE_NOTICES="$ROOT/native/THIRD-PARTY-NOTICES.txt"
NATIVE_NOTICES_ENTRY="SKSE/Plugins/GooBeltNative-THIRD-PARTY-NOTICES.txt"
NATIVE_VCPKG_SHARE="$ROOT/build/native/vcpkg_installed/x64-windows-static-md-xwin/share"
# The hand-listed Warded textures: checked in the sources and again in the archive.
WARDED_TEXTURES=(
    goobelt/warded1/belt_wards_d.dds goobelt/warded1/belt_wards_n.dds goobelt/warded1/belt_wards_em.dds
    goobelt/warded1/bra_wards_d.dds goobelt/warded1/bra_wards_n.dds goobelt/warded1/bra_wards_em.dds
    goobelt/warded1/collar_ward_d.dds goobelt/warded1/collar_ward_n.dds goobelt/warded1/collar_ward_em.dds
    goobelt/warded1/armcuffs_ward_d.dds goobelt/warded1/armcuffs_ward_n.dds goobelt/warded1/armcuffs_ward_em.dds
    goobelt/warded1/legcuffs_ward_d.dds goobelt/warded1/legcuffs_ward_n.dds goobelt/warded1/legcuffs_ward_em.dds
)
# Nicole's voice for other mods' dialogue (tools/voice/external-lines.tsv): pack folder|plugin|FOMOD folder.
# Keep the folders in sync with PACKS in tools/voice/generate.py and the options in packaging/fomod/ModuleConfig.xml.
VOICE_PACKS=(
    "unforgiving-devices|UnforgivingDevices.esp|21 Voice - Unforgiving Devices"
    "devious-lore|Devious Lore.esp|22 Voice - Devious Lore"
    "sexlab-romance|SexLab Romance.esp|23 Voice - SexLab Romance"
    "nff|nwsFollowerFramework.esp|24 Voice - NFF"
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
    for file in "$TEMPLATE_DIR/README.txt" "$TEMPLATE_DIR/TESTPLAN.txt" "$FOMOD_TEMPLATE_DIR/info.xml" "$FOMOD_TEMPLATE_DIR/ModuleConfig.xml"; do
        [[ -f "$file" ]] || fail "missing packaging template: $file"
    done
    [[ -f "$TRANSLATION_SOURCE" ]] || fail "missing MCM translation source: $TRANSLATION_SOURCE"
    for file in "${WARDED_TEXTURES[@]}"; do
        [[ -f "$TEXTURE_SOURCE/$file" ]] || fail "missing texture: $TEXTURE_SOURCE/$file"
    done
    # Nicole's generated voice (tools/generate-voice.sh); an archive without it would play her silent.
    [[ -d "$SOUND_SOURCE" ]] || fail "missing sound directory: $SOUND_SOURCE (run tools/generate-voice.sh)"
    [[ -n "$(find "$SOUND_SOURCE" -type f -name '*.fuz' -print -quit)" ]] || fail "no .fuz voice files under $SOUND_SOURCE (run tools/generate-voice.sh)"
    # The whole sound tree is staged but only .fuz files are verified, so a stray file would ship unchecked.
    stray=$(find "$SOUND_SOURCE" -type f ! -name '*.fuz')
    [[ -z "$stray" ]] || fail "non-.fuz files under $SOUND_SOURCE (remove them):"$'\n'"$stray"
    for entry in "${VOICE_PACKS[@]}"; do
        IFS='|' read -r pack _ _ <<<"$entry"
        [[ -d "$VOICE_PACKS_SOURCE/$pack/sound" ]] || fail "missing voice pack: $VOICE_PACKS_SOURCE/$pack/sound (run tools/generate-voice.sh)"
        stray=$(find "$VOICE_PACKS_SOURCE/$pack" -type f ! -name '*.fuz')
        [[ -z "$stray" ]] || fail "non-.fuz files under $VOICE_PACKS_SOURCE/$pack (remove them):"$'\n'"$stray"
    done
    # Nicole has no template, so the game needs her CK-exported face files; without them she
    # renders with a dark face. See docs/ck-nicole-face.md.
    [[ -f "$MESH_SOURCE/${FACE_GEOM#meshes/}" ]] || fail "missing Nicole face mesh: $MESH_SOURCE/${FACE_GEOM#meshes/} (see docs/ck-nicole-face.md)"
    [[ -f "$TEXTURE_SOURCE/${FACE_TINT#textures/}" ]] || fail "missing Nicole face tint: $TEXTURE_SOURCE/${FACE_TINT#textures/} (see docs/ck-nicole-face.md)"
    # The KS Hair option overwrites those two files with the KS-hair export.
    [[ -f "$KS_SOURCE/$FACE_GEOM" ]] || fail "missing KS Hair face mesh: $KS_SOURCE/$FACE_GEOM (see docs/ck-nicole-face.md)"
    [[ -f "$KS_SOURCE/$FACE_TINT" ]] || fail "missing KS Hair face tint: $KS_SOURCE/$FACE_TINT (see docs/ck-nicole-face.md)"
    command -v xmllint >/dev/null 2>&1 || fail "xmllint not found (install libxml2-utils); it validates the FOMOD XML"
    xmllint --noout "$FOMOD_TEMPLATE_DIR/info.xml" "$FOMOD_TEMPLATE_DIR/ModuleConfig.xml" || fail "invalid FOMOD XML under $FOMOD_TEMPLATE_DIR"
fi

cd "$ROOT"

check_deps_pinned

# The voice audit (no GPU): every voice file is present and current. An external recording that failed its
# guards is a warning, so its pack ships without that line; pack-manifest then gives the expected file counts.
VOICE_CHECK=$(python3 "$ROOT/tools/voice/generate.py" check) || fail "voice check failed (run tools/generate-voice.sh check):"$'\n'"$VOICE_CHECK"
VOICE_NOT_SHIPPED=$(grep -F 'not shipped' <<<"$VOICE_CHECK" || true)
declare -A PACK_EXPECTED
while IFS=$'\t' read -r pack _ count; do
    PACK_EXPECTED[$pack]=$count
done < <(python3 "$ROOT/tools/voice/generate.py" pack-manifest)

# Remove the previous outputs so the existence checks below cannot pass on leftovers. The DLL goes only when it is rebuilt.
if [[ "${NO_PACKAGE:-0}" != "1" ]]; then
    rm -f "$NATIVE_DLL"
fi
rm -f "$ROOT/build/GooBelt.esp" "$ROOT/build/$KS_ESP_NAME" "$ROOT/build/$TEMPER_ESP_NAME" "$ROOT/build/seq/GooBelt.seq"

echo "Generating ESP..."
"$DOTNET" restore "$ROOT/tools/GooBelt.Records/GooBelt.Records.csproj" --locked-mode
"$DOTNET" run --project "$ROOT/tools/GooBelt.Records" --no-restore | tee "$GEN_LOG"
[[ -f "$ROOT/build/GooBelt.esp" ]] || fail "generator did not write build/GooBelt.esp"
[[ -f "$ROOT/build/$KS_ESP_NAME" ]] || fail "generator did not write build/$KS_ESP_NAME"
[[ -f "$ROOT/build/$TEMPER_ESP_NAME" ]] || fail "generator did not write build/$TEMPER_ESP_NAME"
VERIFIER_LINE=$(grep -E '^(PASS|FAILED):' "$GEN_LOG" | tail -n 1)
[[ "$VERIFIER_LINE" == PASS:* ]] || fail "generator did not report PASS"

if [[ "${SKIP_COMPILE:-0}" != "1" ]]; then
    echo "Compiling Papyrus..."
    "$ROOT/tools/compile-papyrus.sh"
else
    echo "Skipping Papyrus compile (SKIP_COMPILE=1)"
fi
if [[ "${NO_PACKAGE:-0}" != "1" ]]; then
    # The tempering option's SKSE plugin; fails with a pointer to --setup when the toolchain cache is missing.
    echo "Building the SKSE plugin..."
    "$ROOT/tools/build-native.sh"
    [[ -f "$NATIVE_DLL" ]] || fail "build-native.sh did not write $NATIVE_DLL"
    # The notices file is committed, so a newly linked vcpkg port without an entry must fail the build.
    [[ -f "$NATIVE_NOTICES" ]] || fail "missing $NATIVE_NOTICES"
    for copyright in "$NATIVE_VCPKG_SHARE"/*/copyright; do
        port=$(basename "$(dirname "$copyright")")
        grep -Fxq "Source: vcpkg share/$port/copyright" "$NATIVE_NOTICES" \
            || fail "native/THIRD-PARTY-NOTICES.txt has no entry for vcpkg port $port"
    done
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
    KS_ESP_HASH=$(sha256sum "$ROOT/build/$KS_ESP_NAME" | awk '{print $1}')
    TEMPER_ESP_HASH=$(sha256sum "$ROOT/build/$TEMPER_ESP_NAME" | awk '{print $1}')
    echo
    echo "=== GooBelt check manifest ==="
    echo "Version:  $VERSION"
    echo "Verifier: $VERIFIER_LINE"
    echo "Source:   $GOOBELT_CK_SOURCE"
    echo "Scripts:  ${#PEX_FILES[@]} PEX"
    printf '          %s\n' "${PEX_FILES[@]}"
    echo "Voice:    check OK; expected external voice files per pack: $(for pack in "${!PACK_EXPECTED[@]}"; do printf '%s=%s ' "$pack" "${PACK_EXPECTED[$pack]}"; done)"
    [[ -z "$VOICE_NOT_SHIPPED" ]] || echo "Voice:    $VOICE_NOT_SHIPPED"
    echo "ESP:      $ESP_HASH  build/GooBelt.esp"
    echo "KS ESP:   $KS_ESP_HASH  build/$KS_ESP_NAME"
    echo "Temper ESP: $TEMPER_ESP_HASH  build/$TEMPER_ESP_NAME"
    echo "Package:  skipped (NO_PACKAGE=1)"
    exit 0
fi

STAGE=$(mktemp -d "$ROOT/build/package.XXXXXX")
PKG="$STAGE/pkg"
CORE="$PKG/$CORE_DIR"
CORE_VOICE="$PKG/$CORE_VOICE_DIR"
KS="$PKG/$KS_DIR"
TEMPER="$PKG/$TEMPER_DIR"
mkdir -p "$CORE/Scripts" "$CORE/meshes" "$CORE/textures" "$CORE_VOICE/Sound" "$PKG/fomod" "$KS" "$TEMPER/SKSE/Plugins"
cp "$ROOT/build/GooBelt.esp" "$CORE/GooBelt.esp"
for file in "${PEX_FILES[@]}"; do
    cp "$ROOT/Scripts/$file" "$CORE/Scripts/"
done
[[ -f "$ROOT/build/seq/GooBelt.seq" ]] || fail "generator did not write build/seq/GooBelt.seq"
mkdir -p "$CORE/seq"
cp "$ROOT/build/seq/GooBelt.seq" "$CORE/seq/"
mkdir -p "$CORE/Interface/Translations"
{ printf '\xff\xfe'; sed 's/$/\r/' "$TRANSLATION_SOURCE" | iconv -f UTF-8 -t UTF-16LE; } > "$CORE/$TRANSLATION_ENTRY"
cp -R "$MESH_SOURCE/." "$CORE/meshes/"
cp -R "$TEXTURE_SOURCE/." "$CORE/textures/"
cp -R "$SOUND_SOURCE/." "$CORE_VOICE/Sound/"
# Each optional external voice pack's sound/ tree is staged as Sound/ of its own FOMOD folder.
for entry in "${VOICE_PACKS[@]}"; do
    IFS='|' read -r pack _ folder <<<"$entry"
    target="$PKG/$folder"
    mkdir -p "$target/Sound"
    cp -R "$VOICE_PACKS_SOURCE/$pack/sound/." "$target/Sound/"
done
sed "s/@VERSION@/$VERSION/g" "$TEMPLATE_DIR/README.txt" > "$CORE/README.txt"
sed "s/@VERSION@/$VERSION/g" "$TEMPLATE_DIR/TESTPLAN.txt" > "$CORE/TESTPLAN.txt"
sed "s/@VERSION@/$VERSION/g" "$FOMOD_TEMPLATE_DIR/info.xml" > "$PKG/fomod/info.xml"
cp "$FOMOD_TEMPLATE_DIR/ModuleConfig.xml" "$PKG/fomod/ModuleConfig.xml"
# The staged FOMOD XML is what ships, so validate it as well.
xmllint --noout "$PKG/fomod/info.xml" "$PKG/fomod/ModuleConfig.xml" || fail "invalid staged FOMOD XML"
cp "$ROOT/build/$KS_ESP_NAME" "$KS/$KS_ESP_NAME"
cp -R "$KS_SOURCE/." "$KS/"
cp "$ROOT/build/$TEMPER_ESP_NAME" "$TEMPER/$TEMPER_ESP_NAME"
cp "$NATIVE_DLL" "$TEMPER/$NATIVE_DLL_ENTRY"
cp "$NATIVE_NOTICES" "$TEMPER/$NATIVE_NOTICES_ENTRY"

mkdir -p "$(dirname "$OUTPUT")"
rm -f "$TMP_ZIP"
(cd "$PKG" && "$SEVEN_ZIP" a -tzip "$TMP_ZIP" . >/dev/null)

expected_esp=$(sha256sum "$ROOT/build/GooBelt.esp" | awk '{print $1}')
actual_esp=$(unzip -p "$TMP_ZIP" "$CORE_DIR/GooBelt.esp" | sha256sum | awk '{print $1}')
[[ "$expected_esp" == "$actual_esp" ]] || fail "archive ESP hash does not match generated ESP"
expected_ks_esp=$(sha256sum "$ROOT/build/$KS_ESP_NAME" | awk '{print $1}')
actual_ks_esp=$(unzip -p "$TMP_ZIP" "$KS_DIR/$KS_ESP_NAME" | sha256sum | awk '{print $1}')
[[ "$expected_ks_esp" == "$actual_ks_esp" ]] || fail "archive KS Hair ESP hash does not match generated ESP"
expected_temper_esp=$(sha256sum "$ROOT/build/$TEMPER_ESP_NAME" | awk '{print $1}')
actual_temper_esp=$(unzip -p "$TMP_ZIP" "$TEMPER_DIR/$TEMPER_ESP_NAME" | sha256sum | awk '{print $1}')
[[ "$expected_temper_esp" == "$actual_temper_esp" ]] || fail "archive Tempering ESP hash does not match generated ESP"
expected_dll=$(sha256sum "$NATIVE_DLL" | awk '{print $1}')
actual_dll=$(unzip -p "$TMP_ZIP" "$TEMPER_DIR/$NATIVE_DLL_ENTRY" | sha256sum | awk '{print $1}')
[[ "$expected_dll" == "$actual_dll" ]] || fail "archive GooBeltNative.dll hash does not match the built DLL"

EXPECTED_ENTRIES=(
    "fomod/info.xml"
    "fomod/ModuleConfig.xml"
    "$CORE_DIR/GooBelt.esp"
    "$CORE_DIR/README.txt"
    "$CORE_DIR/TESTPLAN.txt"
    "$CORE_DIR/$FACE_GEOM"
    "$CORE_DIR/$FACE_TINT"
    "$CORE_DIR/seq/GooBelt.seq"
    "$CORE_DIR/$TRANSLATION_ENTRY"
    "$KS_DIR/$KS_ESP_NAME"
    "$KS_DIR/$FACE_GEOM"
    "$KS_DIR/$FACE_TINT"
    "$TEMPER_DIR/$TEMPER_ESP_NAME"
    "$TEMPER_DIR/$NATIVE_DLL_ENTRY"
    "$TEMPER_DIR/$NATIVE_NOTICES_ENTRY"
)
for file in "${WARDED_TEXTURES[@]}"; do
    EXPECTED_ENTRIES+=("$CORE_DIR/textures/$file")
done
for file in "${PEX_FILES[@]}"; do
    EXPECTED_ENTRIES+=("$CORE_DIR/Scripts/$file")
done
while IFS= read -r file; do
    EXPECTED_ENTRIES+=("$CORE_DIR/meshes/${file#"$MESH_SOURCE/"}")
done < <(find "$MESH_SOURCE" -type f | LC_ALL=C sort)
while IFS= read -r file; do
    EXPECTED_ENTRIES+=("$CORE_DIR/textures/${file#"$TEXTURE_SOURCE/"}")
done < <(find "$TEXTURE_SOURCE" -type f | LC_ALL=C sort)
VOICE_FILES=0
CORE_VOICE_COUNT=0
while IFS= read -r file; do
    EXPECTED_ENTRIES+=("$CORE_VOICE_DIR/Sound/${file#"$SOUND_SOURCE/"}")
    CORE_VOICE_COUNT=$((CORE_VOICE_COUNT + 1))
done < <(find "$SOUND_SOURCE" -type f -name '*.fuz' | LC_ALL=C sort)
VOICE_FILES=$((VOICE_FILES + CORE_VOICE_COUNT))
PACK_SUMMARY="core-voice=$CORE_VOICE_COUNT -> $CORE_VOICE_DIR; "
# Each pack's files must all be in the archive under its own FOMOD folder, and their number must be the
# expected one (every line of the pack except recordings that failed their guards).
for entry in "${VOICE_PACKS[@]}"; do
    IFS='|' read -r pack plugin folder <<<"$entry"
    install_dir="$folder"
    count=0
    while IFS= read -r file; do
        EXPECTED_ENTRIES+=("$install_dir/Sound/${file#"$VOICE_PACKS_SOURCE/$pack/sound/"}")
        count=$((count + 1))
    done < <(find "$VOICE_PACKS_SOURCE/$pack/sound" -type f -name '*.fuz' | LC_ALL=C sort)
    [[ "$count" == "${PACK_EXPECTED[$pack]:-}" ]] || fail "voice pack $pack has $count files, expected ${PACK_EXPECTED[$pack]:-unknown} (run tools/generate-voice.sh)"
    VOICE_FILES=$((VOICE_FILES + count))
    PACK_SUMMARY+="$pack=$count -> $install_dir; "
done
while IFS= read -r file; do
    EXPECTED_ENTRIES+=("$KS_DIR/${file#"$KS_SOURCE/"}")
done < <(find "$KS_SOURCE" -type f | LC_ALL=C sort)
ARCHIVE_ENTRIES=$(unzip -Z1 "$TMP_ZIP")
for entry in "${EXPECTED_ENTRIES[@]}"; do
    grep -Fxq "$entry" <<<"$ARCHIVE_ENTRIES" || fail "archive is missing $entry"
done

# The DLL and the Tempering ESP belong only to the optional folder: never in core or beside another option.
for entry in "$CORE_DIR/$NATIVE_DLL_ENTRY" "$CORE_DIR/$TEMPER_ESP_NAME" "$KS_DIR/$NATIVE_DLL_ENTRY" "$KS_DIR/$TEMPER_ESP_NAME"; do
    ! grep -Fxq "$entry" <<<"$ARCHIVE_ENTRIES" || fail "archive holds $entry outside $TEMPER_DIR"
done
# No voice files may be forced into core; every voice option lives in its own optional folder.
if grep -Eq "^$CORE_DIR/Sound/" <<<"$ARCHIVE_ENTRIES"; then
    fail "archive holds voice files under $CORE_DIR/Sound"
fi
[[ "$(grep -Ec '(^|/)GooBeltNative\.dll$|(^|/)GooBelt - Tempering\.esp$' <<<"$ARCHIVE_ENTRIES")" == "2" ]] \
    || fail "the DLL and the Tempering ESP must each appear exactly once in the archive, under $TEMPER_DIR"

# Every staged file must be in the archive with identical content, and the archive must hold
# nothing else (directory entries are ignored; only files are compared).
mkdir "$STAGE/unzipped"
unzip -q "$TMP_ZIP" -d "$STAGE/unzipped"
hash_tree() {
    (cd "$1" && find . -type f -print0 | LC_ALL=C sort -z | xargs -0 -r sha256sum)
}
diff <(hash_tree "$PKG") <(hash_tree "$STAGE/unzipped") >/dev/null \
    || fail "archive contents differ from the staged files (missing, extra or changed entries)"
ARCHIVE_FILES=$(unzip -Z1 "$TMP_ZIP" | grep -vc '/$' || true)
STAGED_FILES=$(find "$PKG" -type f | wc -l)
[[ "$ARCHIVE_FILES" == "$STAGED_FILES" ]] || fail "archive has $ARCHIVE_FILES file entries, expected $STAGED_FILES"

mv "$TMP_ZIP" "$OUTPUT"
ESP_HASH=$expected_esp
KS_ESP_HASH=$expected_ks_esp
TEMPER_ESP_HASH=$expected_temper_esp
DLL_HASH=$expected_dll
ZIP_HASH=$(sha256sum "$OUTPUT" | awk '{print $1}')
trap - EXIT
rm -rf "$STAGE" "$GEN_LOG"
echo
echo "=== GooBelt build manifest ==="
echo "Version:  $VERSION"
echo "Verifier: $VERIFIER_LINE"
echo "Source:   $GOOBELT_CK_SOURCE"
echo "Scripts:  ${#PEX_FILES[@]} PEX"
echo "Voice:    voice files: $VOICE_FILES (own + packs)"
echo "Packs:    $PACK_SUMMARY"
[[ -z "$VOICE_NOT_SHIPPED" ]] || echo "Voice:    $VOICE_NOT_SHIPPED"
echo "ESP:      $ESP_HASH  build/GooBelt.esp"
echo "KS ESP:   $KS_ESP_HASH  build/$KS_ESP_NAME"
echo "Temper ESP: $TEMPER_ESP_HASH  build/$TEMPER_ESP_NAME ($TEMPER_DIR)"
echo "DLL:      $DLL_HASH  build/native/GooBeltNative.dll ($TEMPER_DIR/$NATIVE_DLL_ENTRY)"
echo "ZIP:      $ZIP_HASH  $OUTPUT"
echo "Archive:  FOMOD, ESPs, DLL, SEQ, README, TESTPLAN, assets, PEX:"
printf '          %s\n' "${PEX_FILES[@]}"
