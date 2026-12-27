# DEADLINE: ZERO

Portrait Android action-survival roguelite. The active target is the **Unity 6
URP** project under `unity/` (Unity `6000.0.40f1`, package
`com.deadlinezero.game`). The Godot 4.7.2 build under `godot/` is kept as the
verified parity reference until the Unity Android APK passes device validation.
The libGDX modules (`core/`, `android/`, `desktop/`) are historical/legacy.

## Layout

- `unity/` — active Unity 6 URP project: scripts, shaders, converted FBX/textures, authored audio
- `godot/` — parity reference build
- `core/`, `android/`, `desktop/` — legacy libGDX modules
- `docs/` — roadmap, parity scorecard, Android QA protocol, migration notes
- `tools/` — asset conversion, Unity build/verification scripts

## Build

- Unity Android CI: `.github/workflows/unity-android-build.yml` (needs a valid
  Unity ID in the `UNITY_EMAIL` / `UNITY_PASSWORD` repository secrets; see
  `docs/UNITY_MIGRATION.md`).
- Local build: `tools/unity/build_local.sh` (see `docs/UNITY_MIGRATION.md`).
- Editor probes: `DeadlineZero.EditorTools.DzMigrationProbes.RunAll` (`DZ_PROBES_ALL_OK count=25`).

## Status

See `PROJECT_STATUS.txt`, `docs/ROADMAP.md` and `docs/ZOMBIE_WAVES_PARITY_SCORECARD.md`.
