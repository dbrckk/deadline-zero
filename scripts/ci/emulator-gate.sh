#!/usr/bin/env bash
# Reference-emulator gate: G-01 fresh install and G-02 cold start (3 launches).
set -uo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
OUT="$ROOT/gate-out"
APK="$ROOT/apk/app.apk"
PKG="com.deadlinezero.game"
ACT="com.deadlinezero.game/com.unity3d.player.UnityPlayerGameActivity"
FAIL=0
mkdir -p "$OUT"
cd "$ROOT"

adb wait-for-device
adb shell input keyevent KEYCODE_WAKEUP || true
adb shell wm dismiss-keyguard || true
adb shell settings put secure immersive_mode_confirmations confirmed || true
if [ -n "${DZ_WM_SIZE:-}" ]; then adb shell wm size "$DZ_WM_SIZE" || true; fi
if [ -n "${DZ_WM_DENSITY:-}" ]; then adb shell wm density "$DZ_WM_DENSITY" || true; fi

RAW_SIZE="$(adb shell wm size | tr -d '\r')"
SIZE="$(printf '%s\n' "$RAW_SIZE" | awk -F': ' '/Physical size|Override size/{last=$2} END{print last}')"
W="${SIZE%x*}"; H="${SIZE#*x}"
case "$W" in ''|*[!0-9]*) W=1080 ;; esac
case "$H" in ''|*[!0-9]*) H=2400 ;; esac
HOME_MIN=$((W * H * 8 / 100))
echo "device_size=${W}x${H} home_min_bytes=$HOME_MIN"

{
  echo "timestamp_utc=$(date -u +%FT%TZ)"
  echo "runner=$RUNNER_NAME"
  echo "reference=emulator"
  echo "model=$(adb shell getprop ro.product.model | tr -d '\r')"
  echo "api=$(adb shell getprop ro.build.version.sdk | tr -d '\r')"
  echo "abi=$(adb shell getprop ro.product.cpu.abi | tr -d '\r')"
  echo "qemu=$(adb shell getprop ro.kernel.qemu | tr -d '\r')"
  echo "fingerprint=$(adb shell getprop ro.build.fingerprint | tr -d '\r')"
  echo "wm_size=$(adb shell wm size | tr -d '\r')"
  echo "wm_density=$(adb shell wm density | tr -d '\r')"
  echo "apk_sha256=$(sha256sum "$APK" | awk '{print $1}')"
} > "$OUT/device-info.txt" 2>&1 || FAIL=1

echo "--- G-01 fresh install"
adb uninstall "$PKG" > "$OUT/uninstall.txt" 2>&1 || true
if ! timeout 240 adb install -t "$APK" > "$OUT/install.txt" 2>&1; then
  echo "INSTALL_FAILED"; tail -n 20 "$OUT/install.txt"; FAIL=1
fi
if ! grep -q '^Success' "$OUT/install.txt" 2>/dev/null; then
  echo "FRESH_INSTALL_NOT_SUCCESS"; exit 1
fi
echo "G01_FRESH_INSTALL_OK" | tee -a "$OUT/gate.txt"

echo "--- warm-up launch after fresh install"
adb shell am start -W -n "$ACT" > "$OUT/warmup.txt" 2>&1 || true
WBYTES=0
for n in $(seq 1 60); do
  FOCUS=$(adb shell dumpsys window 2>/dev/null | tr -d '\r' | grep -m1 'mCurrentFocus' || true)
  adb shell screencap -p /sdcard/dz-warmup.png >/dev/null 2>&1 || true
  adb pull /sdcard/dz-warmup.png "$OUT/warmup.png" >/dev/null 2>&1 || true
  WBYTES=$(stat -c %s "$OUT/warmup.png" 2>/dev/null || echo 0)
  if printf '%s' "$FOCUS" | grep -q 'com.deadlinezero.game' && [ "$WBYTES" -ge "$HOME_MIN" ]; then break; fi
  sleep 0.5
done
echo "warmup_bytes=$WBYTES" | tee -a "$OUT/gate.txt"
adb shell am force-stop "$PKG" || true
sleep 2

echo "--- G-02 cold starts"
: > "$OUT/cold-starts.txt"
for i in 1 2 3; do
  adb shell am force-stop "$PKG" || true
  sleep 2
  T0=$(date +%s%3N)
  adb shell am start -W -n "$ACT" > "$OUT/am-start-$i.txt" 2>&1 || true
  ELAPSED=999999
  OK=0
  BYTES=0
  FOCUS=""
  for n in $(seq 1 60); do
    FOCUS=$(adb shell dumpsys window 2>/dev/null | tr -d '\r' | grep -m1 'mCurrentFocus' || true)
    adb shell screencap -p /sdcard/dz-gate-$i.png >/dev/null 2>&1 || true
    adb pull /sdcard/dz-gate-$i.png "$OUT/cold-start-$i.png" >/dev/null 2>&1 || true
    BYTES=$(stat -c %s "$OUT/cold-start-$i.png" 2>/dev/null || echo 0)
    if printf '%s' "$FOCUS" | grep -q 'com.deadlinezero.game' && [ "$BYTES" -ge "$HOME_MIN" ]; then
      T1=$(date +%s%3N)
      ELAPSED=$((T1 - T0)); OK=1; break
    fi
    sleep 0.5
  done
  echo "cold_start_${i}_ms=$ELAPSED ok=$OK bytes=$BYTES focus=$FOCUS" | tee -a "$OUT/cold-starts.txt"
  [ "$OK" -eq 1 ] || FAIL=1
done

MED=$(awk -F'[= ]' '/cold_start_.*_ms/{print $2}' "$OUT/cold-starts.txt" | sort -n | sed -n '2p')
[ -n "$MED" ] || MED=999999
MAX=$(awk -F'[= ]' '/cold_start_.*_ms/{if($2>m)m=$2} END{print (m?m:999999)}' "$OUT/cold-starts.txt")
echo "g02_median_ms=$MED g02_max_ms=$MAX"
if [ "$MED" -le 8000 ] && [ "$MAX" -le 8000 ] && [ "$FAIL" -eq 0 ]; then
  echo "GATE_G02_PASS median=${MED}ms max=${MAX}ms" | tee -a "$OUT/gate.txt"
  echo "GATE_PARTIAL_OK G01_G02"
else
  echo "GATE_G02_FAIL median=${MED}ms max=${MAX}ms fail=${FAIL}" | tee -a "$OUT/gate.txt"
  echo "GATE_PARTIAL_FAIL G02"
fi
