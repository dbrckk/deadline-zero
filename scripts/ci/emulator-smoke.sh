#!/usr/bin/env bash
# CI emulator smoke for the QA x86_64+ARM64 build (source 78284743dd0b).
# Supplementary evidence only: this is an emulator, not a physical Android phone.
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

RAW_SIZE="$(adb shell wm size | tr -d '\r')"
SIZE="$(printf '%s\n' "$RAW_SIZE" | awk -F': ' '/Physical size|Override size/{last=$2} END{print last}')"
W="${SIZE%x*}"
H="${SIZE#*x}"
case "$W" in ''|*[!0-9]*) W=1080 ;; esac
case "$H" in ''|*[!0-9]*) H=2400 ;; esac

TAP_X=$((W / 2))
TAP_Y=$((H * 95 / 100))
CLING_X=$((W * 926 / 1080))
CLING_Y=$((H * 627 / 2400))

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
  echo "wm_density=$(adb shell wm density | tr -d '\r')"
  echo "tap_deploy=${TAP_X}x${TAP_Y}"
  echo "apk_sha256=$(sha256sum "$APK" | awk '{print $1}')"
  echo "physical_device=false"
} > "$OUT/device-info.txt" 2>&1 || FAIL=1

if ! timeout 180 adb install -r -t "$APK" > "$OUT/install.txt" 2>&1; then
  echo "INSTALL_FAILED"
  tail -n 20 "$OUT/install.txt"
  FAIL=1
fi
if ! grep -q '^Success' "$OUT/install.txt" 2>/dev/null; then
  echo "INSTALL_NOT_SUCCESS"
  exit 1
fi

timeout 20 adb shell pm path "$PKG" > "$OUT/package-path.txt" 2>&1 || true
# Stop the heavy background Google apps for the duration of the test. This is
# only am force-stop (no package-state change, no GMS disable) so the framework
# stays stable while Unity gets the ARM-translation CPU budget.
for p in \
  com.google.android.apps.messaging \
  com.google.android.googlequicksearchbox \
  com.google.android.apps.wellbeing \
  com.google.android.apps.photos \
  com.google.android.youtube \
  com.google.android.apps.youtube.music \
  com.google.android.apps.maps \
  com.google.android.gm \
  com.android.chrome; do
  timeout 15 adb shell am force-stop "$p" >/dev/null 2>&1 || true
done
adb logcat -c || true
timeout 20 adb shell am force-stop "$PKG" || true
LOGCAT_FILTER=(Unity:V AndroidRuntime:E DEBUG:F libc:F '*:S')
# Capture the live stream so the cause survives a frozen adb/screencap later.
( timeout 1050 adb logcat -v threadtime "${LOGCAT_FILTER[@]}" > "$OUT/logcat-live.txt" 2>&1 ) &
LOGCAT_PID=$!
timeout 180 adb shell am start -W -n "$ACT" > "$OUT/launch.txt" 2>&1
rc=$?
echo "AM_START_RC=$rc" >> "$OUT/launch.txt"
if [ "$rc" -ne 0 ]; then
  echo "LAUNCH_FAILED"
  tail -n 20 "$OUT/launch.txt"
  FAIL=1
fi

for _ in $(seq 1 60); do
  if timeout 15 adb shell dumpsys window 2>/dev/null | grep -q 'mCurrentFocus=.*com.deadlinezero.game'; then
    break
  fi
  sleep 5
done
sleep 20
timeout 30 adb exec-out screencap -p > "$OUT/launch-state.png" || FAIL=1
timeout 30 adb shell uiautomator dump /sdcard/ui-launch.xml > "$OUT/ui-launch-dump.txt" 2>&1 || true
timeout 20 adb pull /sdcard/ui-launch.xml "$OUT/ui-launch.xml" >/dev/null 2>&1 || true

# Android 15 shows a one-time "Viewing full screen / Got it" immersive cling over
# the first launch. Read the real button bounds from the uiautomator dump instead of
# hardcoding coordinates (the 720x1600 @ 280 dpi layout moves it).
CLING_XY="$(python3 - "$OUT/ui-launch.xml" <<'PY'
import re, sys
try:
    text = open(sys.argv[1], encoding="utf-8", errors="replace").read()
except OSError:
    sys.exit(0)
m = re.search(r'resource-id="android:id/ok".*?bounds="\[(\d+),(\d+)\]\[(\d+),(\d+)\]"', text)
if m:
    x1, y1, x2, y2 = map(int, m.groups())
    print(f"{(x1 + x2) // 2} {(y1 + y2) // 2}")
PY
)"
if grep -q 'android:id/immersive_cling_title' "$OUT/ui-launch.xml" 2>/dev/null; then
  if [ -n "$CLING_XY" ]; then
    set -- $CLING_XY
    CLING_X="$1"
    CLING_Y="$2"
  fi
  echo "cling_tap=${CLING_X}x${CLING_Y}" > "$OUT/cling.txt"
  timeout 20 adb shell input tap "$CLING_X" "$CLING_Y" || FAIL=1
  sleep 20
else
  sleep 15
fi

: > "$OUT/timeline.txt"
capture_timeout()
{
  local path="$1"
  local seconds="$2"
  timeout "$seconds" adb exec-out screencap -p > "$path"
  local rc=$?
  if [ "$rc" -ne 0 ]; then
    echo "screencap_$(basename "$path")_rc=$rc at_utc=$(date -u +%FT%TZ)" >> "$OUT/timeline.txt"
    : > "$path"
    return 1
  fi
  return 0
}

# The ARM64 APK runs through the x86_64 emulator's ARM translation layer, which is
# slow on the first scene. Wait for the home screen to actually render (the
# near-black loading frame compresses to ~15 kB; the populated home screen is >100 kB
# at 1080x2400; the 720x1600 equivalent threshold is ~45 kB).
THRESHOLD=45000
[ "$W" -gt 800 ] && THRESHOLD=100000
HOME_OK=0
for i in $(seq 1 12); do
  FOCUS="$(timeout 12 adb shell dumpsys window 2>/dev/null | grep -m1 'mCurrentFocus' | tr -d '\r')"
  echo "home_wait_${i}_focus=$FOCUS" >> "$OUT/timeline.txt"
  if ! printf '%s' "$FOCUS" | grep -q 'com.deadlinezero.game'; then
    sleep 15
    continue
  fi
  capture_timeout "$OUT/home-wait-$i.png" 30 || true
  size=$(stat -c%s "$OUT/home-wait-$i.png" 2>/dev/null || echo 0)
  echo "home_wait_${i}_size=$size" >> "$OUT/timeline.txt"
  if [ "$size" -gt "$THRESHOLD" ]; then
    HOME_OK=1
    cp "$OUT/home-wait-$i.png" "$OUT/home.png"
    break
  fi
  sleep 15
done
echo "home_ok=$HOME_OK at_utc=$(date -u +%FT%TZ)" >> "$OUT/timeline.txt"

HOST_MON_PID=""
if [ "$HOME_OK" -eq 1 ]; then
  free -m > "$OUT/host-mem-before.txt" 2>&1 || true
  nproc >> "$OUT/host-mem-before.txt" 2>&1 || true
  ps -eo pid,rss,comm --sort=-rss | head -n 15 > "$OUT/host-ps-before.txt" 2>&1 || true
  timeout 20 adb shell dumpsys meminfo "$PKG" > "$OUT/meminfo-before.txt" 2>&1 || true
  EMU_PID="$(pgrep -f 'qemu-system-x86_64' | head -n 1 || true)"
  echo "emu_pid=$EMU_PID" >> "$OUT/host-mem-before.txt"
  : > "$OUT/host-monitor.txt"
  ( while true; do
      stamp="$(date -u +%T)"
      memline="$(free -m | awk 'NR==2{print $3"/"$2}')"
      if [ -n "$EMU_PID" ] && kill -0 "$EMU_PID" 2>/dev/null; then
        rssline="$(ps -o rss= -p "$EMU_PID" 2>/dev/null | tr -d ' ')"
        echo "$stamp host_used_mb=$memline emu_rss_kb=$rssline" >> "$OUT/host-monitor.txt"
      else
        echo "$stamp emulator_process_gone" >> "$OUT/host-monitor.txt"
        break
      fi
      sleep 2
    done ) &
  HOST_MON_PID=$!
  timeout 20 adb shell input tap "$TAP_X" "$TAP_Y" || FAIL=1
  echo "deploy_tap_utc=$(date -u +%FT%TZ) xy=${TAP_X},${TAP_Y}" >> "$OUT/timeline.txt"
  sleep 30
  capture_timeout "$OUT/run-30.png" 30 || FAIL=1
  timeout 10 adb shell pidof "$PKG" > "$OUT/pid-after-30.txt" 2>&1 || true
  sleep 30
  capture_timeout "$OUT/run-60.png" 30 || FAIL=1
  timeout 10 adb shell pidof "$PKG" > "$OUT/pid-after-60.txt" 2>&1 || true
  sleep 30
  capture_timeout "$OUT/run-90.png" 30 || FAIL=1
  timeout 10 adb shell pidof "$PKG" > "$OUT/pid-after-90.txt" 2>&1 || true
  cp "$OUT/run-90.png" "$OUT/run.png"
else
  echo "HOME_NOT_RENDERED" >> "$OUT/timeline.txt"
  FAIL=1
fi

if [ -n "$HOST_MON_PID" ]; then kill "$HOST_MON_PID" >/dev/null 2>&1 || true; fi
free -m > "$OUT/host-mem-after.txt" 2>&1 || true
ps -eo pid,rss,comm --sort=-rss | head -n 15 > "$OUT/host-ps-after.txt" 2>&1 || true
sudo dmesg 2>/dev/null | tail -n 250 > "$OUT/host-dmesg.txt" || true
ls -laR /tmp/android-runner > "$OUT/host-android-runner-files.txt" 2>&1 || true
mkdir -p "$OUT/host-android-runner" && cp -a /tmp/android-runner/. "$OUT/host-android-runner/" 2>/dev/null || true

timeout 25 adb shell dumpsys gfxinfo "$PKG" > "$OUT/gfxinfo.txt" 2>&1 || true
timeout 30 adb logcat -d -v threadtime "${LOGCAT_FILTER[@]}" > "$OUT/logcat-home.txt" 2>&1 || true
kill "$LOGCAT_PID" >/dev/null 2>&1 || true
timeout 20 adb shell dumpsys window > "$OUT/window.txt" 2>&1 || true
timeout 30 adb shell uiautomator dump /sdcard/ui-home.xml > "$OUT/ui-dump.txt" 2>&1 || true
timeout 20 adb pull /sdcard/ui-home.xml "$OUT/ui-home.xml" >/dev/null 2>&1 || true
timeout 25 adb shell dumpsys package "$PKG" > "$OUT/package.txt" 2>&1 || true
timeout 25 adb shell dumpsys activity lastanr > "$OUT/lastanr.txt" 2>&1 || true

if cat "$OUT/logcat-live.txt" "$OUT/logcat-home.txt" 2>/dev/null | grep -E 'FATAL EXCEPTION| E AndroidRuntime|Fatal signal|UnityException|NullReferenceException|DllNotFoundException|Can.t add component because class|ANR in com.deadlinezero.game'; then
  echo "FATAL_IN_LOGCAT"
  FAIL=1
fi
if grep -q 'com.deadlinezero.game' "$OUT/lastanr.txt" 2>/dev/null; then
  echo "ANR_FOR_APP"
  FAIL=1
fi

if [ "$FAIL" -ne 0 ]; then
  echo "EMULATOR_SMOKE_FAIL"
  exit 1
fi
echo "EMULATOR_SMOKE_OK"
