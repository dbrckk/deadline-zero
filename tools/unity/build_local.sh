#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
UNITY_VERSION="${UNITY_VERSION:-6000.0.40f1}"
SCRATCH="${DZ_SCRATCH:-/opt/data/cache/scratch/unity}"
BUILD_METHOD="${DZ_BUILD_METHOD:-DeadlineZero.EditorTools.DzAndroidBuild.BuildCi}"
mkdir -p "$SCRATCH"

if [ -n "${UNITY_BIN:-}" ]; then
  BIN="$UNITY_BIN"
elif [ -x "$HOME/Unity/Hub/Editor/${UNITY_VERSION}/Editor/Unity" ]; then
  BIN="$HOME/Unity/Hub/Editor/${UNITY_VERSION}/Editor/Unity"
elif [ -x "/opt/data/tools/unity/Unity-${UNITY_VERSION}/Editor/Unity" ]; then
  BIN="/opt/data/tools/unity/Unity-${UNITY_VERSION}/Editor/Unity"
else
  echo "UNITY_EDITOR_NOT_FOUND: installez Unity ${UNITY_VERSION} ou exportez UNITY_BIN" >&2
  exit 2
fi

echo "UNITY_BIN=$BIN"
"$BIN" -version
"$BIN" -batchmode -nographics -quit \
  -projectPath "$ROOT/unity" \
  -executeMethod "$BUILD_METHOD" \
  -logFile "$SCRATCH/BuildCi.log"

if [ "$BUILD_METHOD" = "DeadlineZero.EditorTools.DzAndroidBuild.BuildTest" ]; then
  APK="$ROOT/unity/build/Android/deadline-zero-unity-test.apk"
  REPORT="$ROOT/unity/build/Android/unity-ci-report-test.txt"
  test -s "$APK"
  test -s "$REPORT"
  echo "DZ_TEST_REPORT_CONTENT=$(cat "$REPORT")"
  echo "DZ_TEST_APK_OK $APK"
  exit 0
fi

APK="$ROOT/unity/build/Android/deadline-zero-unity-debug.apk"
REPORT="$ROOT/unity/build/Android/unity-ci-report.txt"
test -s "$APK"
test -s "$REPORT"
bash "$ROOT/tools/unity/verify_unity_ci.sh" "$APK" "$REPORT"
