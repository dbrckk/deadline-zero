# Godot native 3D — physical Android performance evidence

This procedure covers the **native Godot** Android builds: the `com.deadlinezero.game` Play release/test build and the diagnostic `com.deadlinezero.godot` debug APK. It is **not** the older libGDX app. Run on actual hardware; emulator success cannot certify mobile GPU, touch, battery, or thermal performance.

## Play release build (`com.deadlinezero.game`)

For the exact Play submission, install the AAB from **Google Play internal testing** on a real phone. Release builds do not emit `DZ_PERF` records (they are emitted only by `OS.is_debug_build()`), so use the script in release mode:

```sh
DZ_PACKAGE=com.deadlinezero.game DZ_SKIP_INSTALL=1 DZ_RELEASE_QA=1 \
  bash tools/android/godot_capture_physical_qa.sh '' build/godot-physical-qa/play-release
```

The script launches the already-installed Play build, records logcat while **you play**, takes a real screenshot, collects device/thermal/battery diagnostics, and performs the crash/ANR scan without the debug `DZ_PERF` perf gate. Run the manual checks in `docs/ANDROID_LIFECYCLE_QA.md` (local progress persistence, force-stop/relaunch, background/foreground, process death, settings, portrait lock) and record device model/API/OS, commit SHA, package, versionCode, screenshot and logcat outcome. A green crash scan is not Play certification and does not replace manual touch/thermal/readability review.

## Recommended one-command debug physical run

From a PC with Bash, Python 3 and Android Platform Tools, connect **one authorized physical phone** with USB debugging. Download the native **Godot Android First Playable** debug APK from GitHub Actions and run this command from the repository root:

```sh
bash tools/android/godot_capture_physical_qa.sh /path/to/deadline-zero-godot-debug.apk
```

If you know the source commit from the APK's GitHub Actions run, prefix the command with `DZ_APK_COMMIT=<40-character-commit-SHA>`; otherwise the report marks APK source provenance **UNVERIFIED**, rather than misidentifying your local checkout as the build source. Use `DZ_PACKAGE=com.deadlinezero.godot` (the default) and omit `DZ_RELEASE_QA` to enable the debug `DZ_PERF` gate.

The script installs the APK, launches the real Godot activity, records logcat while **you play**, then stops on **Enter**. It saves a physical screenshot, Android version/model, APK SHA-256, start/end timestamps, thermal-service diagnostics (when accessible), and the fail-closed `godot-physical-qa.json` performance/crash result under `build/godot-physical-qa/<timestamp>/`. If there are multiple connected devices, select the intended one with `ANDROID_SERIAL`.

The analyzer defaults to six valid snapshots, 33.33 ms p95 per window, at most 5% intervals above 33.33 ms, and at least 25 reported FPS. For a 60 FPS target use `DZ_MAX_P95_MS=16.67 DZ_MIN_FPS=55` in front of the command, and agree on a suitable hitch criterion separately.

**Privacy:** logcat and thermal-service outputs may contain personal or device-sensitive data. They stay local; review and redact before sharing. The script intentionally clears the connected test device's prior log buffer. It does not claim to measure hardware thermal throttling or validate touchscreen comfort automatically.

## Manual fallback and troubleshooting

Build/download the native Godot Android debug APK using the **Godot Android First Playable** GitHub Actions workflow. On a PC with Android Platform Tools and Python 3, connect an authorized Android phone with USB debugging enabled.

```sh
adb devices -l
adb install -r deadline-zero-godot-debug.apk
adb logcat -c
adb shell am force-stop com.deadlinezero.godot
adb shell am start -W -a android.intent.action.MAIN -p com.deadlinezero.godot
adb logcat -v threadtime > godot-physical-run.log
```

For the Play-installed build, replace the package with `com.deadlinezero.game` and skip `adb install`:

```sh
adb shell pm path com.deadlinezero.game
adb logcat -c
adb shell am force-stop com.deadlinezero.game
adb shell am start -W -a android.intent.action.MAIN -p com.deadlinezero.game
adb logcat -v threadtime > play-release-logcat.txt
```

Play manually for **at least 2–5 minutes**, including a wave under pressure, boss combat where feasible, level-up selection, and movement/aiming in live combat. Press **Ctrl+C** to end the log capture. `adb logcat -c` deliberately clears the device's log buffer before this session, so do not use it if other device logs must be preserved.

Then retain identifying evidence, a real screenshot and a machine-readable native performance gate for the **debug** APK:

```sh
adb shell getprop ro.product.model
adb shell getprop ro.build.version.release
adb shell getprop ro.build.version.sdk
adb exec-out screencap -p > godot-physical-run.png
python3 tools/android/scan_runtime_log.py godot-physical-run.log \
  --package com.deadlinezero.godot --godot-perf \
  --min-perf-snapshots 6 --max-p95-ms 33.33 \
  --max-hitch-pct 5 --min-fps 25 \
  --json-out godot-physical-qa.json
```

Run the Python command from the repository root; it **exits with code 1** on a process crash/ANR, missing or malformed `DZ_PERF` records, or a frame-budget failure. The given limits are provisional **30 FPS-class diagnostic gates** only. For a 60 FPS-class device use an explicitly agreed tighter budget (for example `--max-p95-ms 16.67 --min-fps 55`), but do not equate a green threshold check with release approval.

## Interpreting the result

- `godot_perf.snapshots`: valid debug readings, emitted about every five game-time seconds; at least six are required above.
- `worst_window_p95_ms`: worst **per-window p95** from a rolling 240-frame ring, not a pooled full-session percentile.
- `worst_window_hitch_pct`: largest fraction of sampled intervals above 33.333 ms in any reported window.
- `lowest_reported_fps`: lowest Godot engine FPS readout in the captured snapshots.
- `peak_enemy_count`: peak observed on-screen gameplay pressure proxy; include the actual scenario when filing a finding.
- `peak_godot_static_memory_mb`: Godot's static-memory metric; **not** Android system PSS or thermal load.

Godot discards frame intervals above 250 ms to avoid measuring resumed-app lifecycle gaps as normal frame pacing. Capture a **separate log for background/foreground and force-stop/relaunch testing** to retain those diagnostic events.

Attach the JSON (debug), relevant (potentially sensitive) log lines, PNG, actual device model/API/OS, package/versionCode, APK/AAB SHA-256, commit SHA, measured session duration and human observations to the release issue. Avoid publishing unfiltered personal-device logcat publicly. Log parsing does **not** replace touch comfort, thermal throttling, sustained play, crash-free lifecycle, privacy or Play Store sign-off.

An offline saved log can be reanalyzed without a device using the same Python command. This path uses only free Android Platform Tools and Python standard library.
