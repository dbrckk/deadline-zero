# Deadline: Zero — Android QA (Unity target)

This replaces the Godot-only physical QA notes for the Unity release gate. Godot files remain as
the behavioural reference until the Unity APK passes the checks below.

## Environment status in this run

- Unity Editor `6000.0.40f1`: **not installed** in this environment (`UNITY_EDITOR_NOT_FOUND`).
- Self-hosted runner / Android device / emulator / `adb`: **not available** here.
- Consequently every device/APK gate is `À VÉRIFIER` in
  `docs/ZOMBIE_WAVES_PARITY_SCORECARD.md`; do not mark it PASS from static compilation.

## Build and install (run on the licensed Unity machine or self-hosted runner)

```bash
# 1) Local licensed build (Unity Hub signed in, Android Build Support installed)
export UNITY_BIN="$HOME/Unity/Hub/Editor/6000.0.40f1/Editor/Unity"
bash tools/unity/build_local.sh

# Expected markers:
#   UNITY_BIN=...
#   UNITY_ANDROID_BUILD_OK apk=...
#   DZ_CI_REPORT_OK ... probes=16
#   DZ_CI_ARTIFACT_OK

# 2) Install on a USB device or a booted emulator
adb install -r unity/build/Android/deadline-zero-unity-debug.apk
adb shell am force-stop com.deadlinezero.game
adb logcat -c
adb shell monkey -p com.deadlinezero.game -c android.intent.category.LAUNCHER 1
sleep 20
adb logcat -d > /opt/data/cache/scratch/dz_unity_flow_logcat.txt
adb exec-out screencap -p > /opt/data/cache/scratch/dz_unity_home.png
```

Expected: install succeeds, the camp screen renders in portrait, and:

```bash
grep -E "FATAL EXCEPTION|NullReferenceException|UnityException|DllNotFoundException" \
  /opt/data/cache/scratch/dz_unity_flow_logcat.txt && echo FLOW_LOG_FAIL || echo FLOW_LOG_CLEAN
```

must print `FLOW_LOG_CLEAN`.

## Required captures (review with `vision_analyze`)

1. Home / STAGES tab showing the fifth `∞ · OVERTIME` card and a reachable `DEPLOY` button.
2. Combat with 6+ enemies, DASH/PULSE thumb buttons and readable HP pill.
3. An enemy attack telegraph (colorblind mode OFF and ON).
4. Boss phases I / II / III (toast + ImpactFx + music change visible/audible).
5. Upgrade choice (3 cards + reroll) and pendant Overtime `OVERTIME // CYCLE n` HUD.
6. Overtime death result: `OVERTIME TERMINATED`, `BEST // mm:ss · n KILLS`, no `DEPLOY NEXT`.
7. Campaign victory result: `SECTOR CLEARED`, `REDEPLOY`, `RETURN TO CAMP`, `DEPLOY NEXT`.

## Performance probe

Development builds attach `DeadlineZero.Visuals.DzPerfProbe` and log every 10 seconds:

```bash
adb logcat -d -s Unity | grep 'DZ_PERF' | tail -6
```

Example expected shape (values depend on device):

```text
DZ_PERF window_s=10 samples=19 avg_ms=16.40 p95_ms=22.10
```

Gate on a physical device: `p95_ms` ≤ 33.0 during 60 s of combat; no fatal exception; battery and
thermal behaviour acceptable. Emulator software values are recorded as sanity only, not as device
performance proof.

If `p95_ms > 33.0`, tune in this order (and re-measure after each change):

1. `unity/Assets/Settings/DZ_URP_Mobile.asset` — shadows resolution/distance, MSAA, render scale,
   additional lights.
2. `unity/Assets/Scripts/Visuals/DzPerformance.cs` and effect callers (`DzImpactFx`, weather,
   particles) — reduce effects without removing gameplay telegraphs or HUD information.
3. Re-run `bash tools/unity/build_local.sh`, remeasure, and record before/after in this file.

## Overtime QA script

1. Home → `∞ · OVERTIME` → `DEPLOY`.
2. Confirm HUD shows `OVERTIME // CYCLE 1` and `NEXT BOSS // mm:ss` (first boss at 300 s).
3. Kill the boss (or let a build with debug cheats do it if added by the owner); confirm the run
   continues, the toast `OVERTIME CYCLE 1 / THREAT REMAINS // SURVIVE THE NEXT WAVE` appears, and a
   new boss arrives after about 65 s.
4. Die; confirm `OVERTIME TERMINATED`, `BEST // mm:ss · n KILLS`, `DEPLOY NEXT` hidden.
5. `am force-stop` + relaunch; confirm the Overtime card still shows `ENDLESS // BEST ...` and the
   campaign `ClearedStages` count is still out of 4 (Overtime never counts as a cleared sector).

Record results below:

| Date | Device / Android | Build SHA | Flow | p95 ms | Overtime | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| 2026-12-24 | (à exécuter) | | À VÉRIFIER | À VÉRIFIER | À VÉRIFIER | En attente Unity licencié + appareil |
