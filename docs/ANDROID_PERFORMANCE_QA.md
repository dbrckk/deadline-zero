# Android physical performance QA protocol

This protocol covers the checks that cannot be validated in the headless/Xvfb
container (real Vulkan/GLES driver, thermal throttling, touch feel and haptics).
It is an owner-run checklist; do not mark it passed until the evidence files
exist on a physical device.

## Target device and build

- Device: portrait Android phone, ARM64, Android 10+ (minSdk 26, targetSdk 36).
- Build: the exact AAB tested by `tools/android/verify_play_aab.sh`
  (`com.deadlinezero.game`, `versionCode=1`, `versionName=0.1.0`, `arm64-v8a`).
- Orientation: portrait locked; test 720×1280 and 1080×1920 logical sizes.

## Runs

For each sector (`quarantine_yard`, `cinder_foundry`, `reactor_core`,
`drowned_relay`), play until the boss spawns, then through phase III:

1. Camp → start run with Performance OFF, port 60 fps cap.
2. Repeat the same sector with Performance ON (`performance_mode`).
3. Trigger Elite Bounty, a Field Cache, an overdrive chain and one upgrade reroll.
4. Force low health (< 30% HP) and verify the low-health audio pulse and
   colorblind-safe telegraph palette if the toggle is enabled.

## Capture commands

```bash
# From the repository root, with adb pointing at the physical device.
bash tools/android/godot_capture_physical_qa.sh
```

Expected evidence files (exported from the device under the script's output
directory):

- `performance-probe.json` — frame-time samples for each sector/mode.
- `graphics-profile-matrix.json` — renderer/vendor/GLES/Vulkan profile.
- `performance-stress.json` — boss phase III + dense horde stress run.

## Acceptance criteria

- p95 frame time < 33 ms in Performance ON; < 40 ms in Performance OFF on the
  target device (no sustained thermal throttling > 15% from start to end).
- No visual clipping of HUD, toasts or boss health bar at 720×1280 and 1080×1920.
- No shader compilation error; adaptive quality engages only after sustained
  slow frames (> 23.8 ms average over two 4 s windows) and never flickers back.
- Boss aftershocks are escapable: dash can clear every ring (delays >= 0.42 s,
  radii <= 2.4 m); no unavoidable double-hit in phase III.
- Elite Bounty grants heal + resupply exactly once; no duplicate Field Cache.
- Haptics fire on impacts/boss phase break when enabled; low-health audio does
  not stack or continue after pause/game over.
- Frame drops during screenshots/recording are expected; judge gameplay only.

## Known blockers in this environment

- No physical Android device: thermal, touch, Vulkan/GLES and true FPS numbers
  cannot be produced here.
- Play signing keys (`PLAY_UPLOAD_KEYSTORE_BASE64`, `PLAY_UPLOAD_KEY_ALIAS`,
  `PLAY_UPLOAD_KEY_PASSWORD`), Play Console account actions and closed testing
  remain owner steps; see `play/store/RELEASE_READINESS.md` and
  `play/store/PLAY_CONSOLE.md`.
