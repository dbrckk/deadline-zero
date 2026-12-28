#!/usr/bin/env bash
# CI emulator smoke for candidate 58e118b20003. Supplementary evidence only:
# this is an emulator, not a physical Android phone.
set -uo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
OUT="$ROOT/emulator-out"
APK="$ROOT/apk/app.apk"
PKG="com.deadlinezero.game"
ACT="com.deadlinezero.game/com.unity3d.player.UnityPlayerGameActivity"
FAIL=0
mkdir -p "$OUT"
cd "$ROOT"

adb wait-for-device
adb shell input keyevent KEYCODE_WAKEUP || true
adb shell wm dismiss-keyguard || true

{
  echo "timestamp_utc=$(date -u +%FT%TZ)"
  echo "runner=$RUNNER_NAME"
  echo "cwd=$ROOT"
  echo "model=$(adb shell getprop ro.product.model | tr -d '\r')"
  echo "api=$(adb shell getprop ro.build.version.sdk | tr -d '\r')"
  echo "abi=$(adb shell getprop ro.product.cpu.abi | tr -d '\r')"
  echo "qemu=$(adb shell getprop ro.kernel.qemu | tr -d '\r')"
  echo "fingerprint=$(adb shell getprop ro.build.fingerprint | tr -d '\r')"
  echo "wm_size=$(adb shell wm size | tr -d '\r')"
  echo "apk_sha256=$(sha256sum "$APK" | awk '{print $1}')"
  echo "physical_device=false"
} > "$OUT/device-info.txt" 2>&1 || FAIL=1

if ! adb install -r -t "$APK" > "$OUT/install.txt" 2>&1; then
  echo "INSTALL_FAILED"
  tail -n 20 "$OUT/install.txt"
  FAIL=1
fi

adb shell pm path "$PKG" > "$OUT/package-path.txt" 2>&1 || true
adb logcat -c || true
adb shell am force-stop "$PKG" || true
timeout 180 adb shell am start -W -n "$ACT" > "$OUT/launch.txt" 2>&1
rc=$?
echo "AM_START_RC=$rc" >> "$OUT/launch.txt"
if [ "$rc" -ne 0 ]; then
  echo "LAUNCH_FAILED"
  tail -n 20 "$OUT/launch.txt"
  FAIL=1
fi

for _ in $(seq 1 60); do
  if adb shell dumpsys window 2>/dev/null | grep -q 'mCurrentFocus=.*com.deadlinezero.game'; then
    break
  fi
  sleep 5
done
sleep 20
adb exec-out screencap -p > "$OUT/launch-state.png" || FAIL=1
adb shell uiautomator dump /sdcard/ui-launch.xml > "$OUT/ui-launch-dump.txt" 2>&1 || true
adb pull /sdcard/ui-launch.xml "$OUT/ui-launch.xml" >/dev/null 2>&1 || true

# Android 15 shows a one-time "Viewing full screen / Got it" immersive cling over
# the first launch. Dismiss it before capturing the actual app screen.
if grep -q 'android:id/immersive_cling_title' "$OUT/ui-launch.xml" 2>/dev/null; then
  adb shell input tap 926 627 || FAIL=1
  sleep 20
else
  sleep 15
fi

# The ARM64 APK runs through the x86_64 emulator's ARM translation layer, which is
# slow on the first scene. Capture a sequence to catch the first rendered frame.
echo "capture_start_utc=$(date -u +%FT%TZ)" > "$OUT/timeline.txt"
adb exec-out screencap -p > "$OUT/home-30.png" || FAIL=1
sleep 30
adb exec-out screencap -p > "$OUT/home-60.png" || FAIL=1
sleep 30
adb exec-out screencap -p > "$OUT/home-90.png" || FAIL=1
sleep 30
adb exec-out screencap -p > "$OUT/home-120.png" || FAIL=1
echo "capture_end_utc=$(date -u +%FT%TZ)" >> "$OUT/timeline.txt"
cp "$OUT/home-120.png" "$OUT/home.png"
adb shell dumpsys gfxinfo "$PKG" > "$OUT/gfxinfo.txt" 2>&1 || true
adb logcat -d -v threadtime > "$OUT/logcat-home.txt" 2>&1 || true
adb shell dumpsys window > "$OUT/window.txt" 2>&1 || true
adb shell uiautomator dump /sdcard/ui-home.xml > "$OUT/ui-dump.txt" 2>&1 || true
adb pull /sdcard/ui-home.xml "$OUT/ui-home.xml" >/dev/null 2>&1 || true
adb shell dumpsys package "$PKG" > "$OUT/package.txt" 2>&1 || true

adb shell dumpsys activity lastanr > "$OUT/lastanr.txt" 2>&1 || true

if grep -E 'FATAL EXCEPTION| E AndroidRuntime|Fatal signal|UnityException|NullReferenceException|DllNotFoundException|Can.t add component because class|ANR in com.deadlinezero.game' "$OUT/logcat-home.txt"; then
  echo "FATAL_IN_LOGCAT"
  FAIL=1
fi
if grep -q 'com.deadlinezero.game' "$OUT/lastanr.txt"; then
  echo "ANR_FOR_APP"
  FAIL=1
fi

if [ "$FAIL" -ne 0 ]; then
  echo "EMULATOR_SMOKE_FAIL"
  exit 1
fi
echo "EMULATOR_SMOKE_OK"
