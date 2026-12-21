#!/usr/bin/env bash
# Verify the exact Godot Play AAB identity, manifest, ABI and signature.
# Usage: verify_play_aab.sh <bundle.aab> <expected_version_code> <expected_version_name>
set -euo pipefail
AAB="${1:?usage: verify_play_aab.sh <bundle.aab> <version_code> <version_name>}"
VERSION_CODE="${2:?missing version code}"
VERSION_NAME="${3:?missing version name}"
BUNDLETOOL_JAR="${BUNDLETOOL_JAR:-/tmp/bundletool.jar}"
OUT_DIR="$(dirname "$AAB")"
mkdir -p "$OUT_DIR"

if [[ ! -s "$BUNDLETOOL_JAR" ]]; then
  curl -fsSL -o "$BUNDLETOOL_JAR" \
    "https://github.com/google/bundletool/releases/download/1.18.1/bundletool-all-1.18.1.jar"
fi

unzip -l "$AAB" > "$OUT_DIR/aab-contents.txt"
grep -q 'base/lib/arm64-v8a/' "$OUT_DIR/aab-contents.txt"
! grep -q 'base/lib/x86_64/' "$OUT_DIR/aab-contents.txt"
! grep -q 'base/lib/armeabi-v7a/' "$OUT_DIR/aab-contents.txt"

java -jar "$BUNDLETOOL_JAR" dump manifest --bundle "$AAB" > "$OUT_DIR/merged-manifest.xml"
for needle in \
  'package="com.deadlinezero.game"' \
  'android:targetSdkVersion="36"' \
  'android:minSdkVersion="26"' \
  "android:versionCode=\"${VERSION_CODE}\"" \
  "android:versionName=\"${VERSION_NAME}\""; do
  if ! grep -Fq "$needle" "$OUT_DIR/merged-manifest.xml"; then
    echo "PLAY_AAB_VERIFY_FAIL missing manifest token: $needle" >&2
    exit 1
  fi
done

jarsigner -verify "$AAB" > "$OUT_DIR/jarsigner-verify.txt"
grep -q 'jar verified' "$OUT_DIR/jarsigner-verify.txt"
keytool -printcert -jarfile "$AAB" > "$OUT_DIR/aab-certificate.txt"
grep -q 'SHA256:' "$OUT_DIR/aab-certificate.txt"

python3 - "$OUT_DIR/merged-manifest.xml" "$OUT_DIR/permissions.txt" <<'PY'
import xml.etree.ElementTree as ET
import sys

android_ns = "{http://schemas.android.com/apk/res/android}"
root = ET.parse(sys.argv[1]).getroot()
perms = sorted({
    element.get(android_ns + "name")
    for tag in ("uses-permission", "uses-permission-sdk-23")
    for element in root.findall(tag)
    if element.get(android_ns + "name")
})
open(sys.argv[2], "w", encoding="utf-8").write("\n".join(perms) + ("\n" if perms else ""))
print("AAB_PERMISSIONS " + (", ".join(perms) if perms else "none"))
PY

echo "PLAY_AAB_VERIFY_OK package=com.deadlinezero.game versionCode=${VERSION_CODE} versionName=${VERSION_NAME} targetSdk=36 minSdk=26 abi=arm64-v8a"
