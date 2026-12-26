#!/usr/bin/env bash
set -euo pipefail
APK="${1:-unity/build/Android/deadline-zero-unity-debug.apk}"
REPORT="${2:-unity/build/Android/unity-ci-report.txt}"
test -s "$APK" || { echo "MISSING_APK $APK"; exit 1; }
test -s "$REPORT" || { echo "MISSING_REPORT $REPORT"; exit 1; }
grep -q 'DZ_CI_REPORT_OK' "$REPORT"
grep -qE 'probes=[0-9]+' "$REPORT"
echo "DZ_APK_BYTES=$(stat -c%s "$APK")"
echo "DZ_APK_SHA256=$(sha256sum "$APK" | awk '{print $1}')"
echo "DZ_CI_ARTIFACT_OK"
