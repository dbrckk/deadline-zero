# Deadline: Zero — Unity 6 migration

Godot (`godot/`) remains the working reference implementation while the Unity 6
URP project in `unity/` is migrated. Do not delete or modify `godot/` until the
owner validates the Unity parity checklist.

## Environment requirement

Unity Editor 6000.0.40f1 LTS + Android Build Support (SDK/NDK/OpenJDK) must be
installed and licensed by the owner. This container does not ship Unity, and no
license secret is stored in the repository. Set:

```bash
export UNITY_VERSION=6000.0.40f1
export UNITY_BIN=/opt/data/tools/unity/Unity-$UNITY_VERSION/Editor/Unity
export DZ_SCRATCH=/opt/data/cache/scratch/unity
mkdir -p "$DZ_SCRATCH"
```

Check installation:

```bash
test -x "$UNITY_BIN" && "$UNITY_BIN" -version
```

## GitHub Actions (no local Unity required)

`.github/workflows/unity-android-build.yml` runs GameCI `unity-builder@v4` on
GitHub-hosted runners with Unity 6000.0.40f1. Add **one** of these secret sets
in repository Settings → Secrets and variables → Actions:

- `UNITY_LICENSE` (`.ulf` license file content), or
- `UNITY_EMAIL` + `UNITY_PASSWORD` for GameCI personal-license activation.

Without those secrets the workflow exits with `UNITY_LICENSE_SECRET_MISSING` and
does not attempt any license bypass. Once configured, run:

```bash
gh workflow run unity-android-build.yml -R dbrckk/deadline-zero
```

The APK is uploaded as artifact `unity-android-debug-<sha>`; the build script is
`unity/Assets/Editor/DzAndroidBuild.cs` and targets `com.deadlinezero.game`,
minSdk 26, targetSdk 36, arm64-v8a, portrait 720×1280.

## Local asset conversion (does not need Unity)

```bash
LD_LIBRARY_PATH=/opt/data/tools/blender/libs/usr/lib/x86_64-linux-gnu:/opt/data/tools/blender \
  /opt/data/tools/blender/blender -b --factory-startup \
  -P tools/unity/convert_assets_to_fbx.py
```

Expected: `UNITY_ASSET_CONVERSION_OK fbx=83 textures=48 audio=37`.

## Migration probes

`unity/Assets/Editor/DzMigrationProbes.cs` contains batchmode acceptance probes
(no new unit test files; repository `AGENTS.md` policy):

```bash
"$UNITY_BIN" -batchmode -nographics -quit -projectPath "$PWD/unity" \
  -executeMethod DeadlineZero.EditorTools.DzMigrationProbes.ImportProbe \
  -logFile "$DZ_SCRATCH/ImportProbe.log"
grep -E 'DZ_PROBE_(OK|FAIL)' "$DZ_SCRATCH/ImportProbe.log" | tail -1
```

## Source mapping

See `../.hermes/plans/2026-12-23_203556-unity-full-migration.md` (ignored local
plan) and the table below for the mapping of Godot scripts to Unity C# scripts.

| Godot | Unity |
| --- | --- |
| `godot/scripts/Main.gd` | `GameRoot`, `RunSession`, `SpawnDirector`, `ArenaBuilder` |
| `godot/scripts/Player.gd` | `PlayerController`, `TouchInput`, `DzAnimator` |
| `godot/scripts/Enemy.gd` | `Enemy`, `EnemyCatalog`, `DzEnemyAnimator` |
| `godot/scripts/Home.gd` | `HomeScreenController`, `HomeScreenBuilder`, `HomeDiorama` |
| `godot/scripts/Hud.gd` | `HudController`, `HudBuilder` |
| `godot/scripts/*.gd` catalogs | `unity/Assets/Scripts/Data/*.cs` |
| `godot/shaders/*.gdshader` | `unity/Assets/Shaders/DZ*.shader` |


## Verification status (current)

- **Asset conversion (verified locally)**: `UNITY_ASSET_CONVERSION_OK fbx=83 textures=48 audio=37`
  via `tools/unity/convert_assets_to_fbx.py`; FBX live under `unity/Assets/Resources/Art/Converted`,
  textures under `Assets/Resources/Art/Textures`, WAV under `Assets/Resources/Audio/Authored`.
- **C# runtime static compile (verified offline, not a Unity Editor run)**: all runtime scripts
  (`Core`, `Data`, `Gameplay`, `Visuals`, `UI`, `Audio`, including `GameRoot`) compile with
  0 errors against Unity 2021.3 module reference DLLs extracted from NuGet `UnityEngine.Modules`
  plus compile-only TMP/URP stubs (`DzPostGradeFeature.cs` RenderGraph pass excluded from that
  offline check). This catches type/syntax errors but does not replace a Unity Editor import.
- **Unity Editor / Android build (not yet run locally)**: this environment has no Unity Editor,
  no Android SDK/NDK for Unity and no Unity license. The GitHub Actions workflow
  `.github/workflows/unity-android-build.yml` is ready (GameCI `unity-builder@v4`, Unity
  6000.0.40f1, Android debug APK). A push attempt stopped at the deliberate guard:
  `UNITY_LICENSE_SECRET_MISSING`. Add `UNITY_LICENSE` (or `UNITY_EMAIL` + `UNITY_PASSWORD`)
  in repository secrets, then dispatch the workflow or run it locally with Unity installed.
- **What still needs a real Unity/Android pass**: URP 17 shader/feature compile, TMP Essentials
  import, FBX animation/orientation, actual rendering/audio on emulator/device, APK size and
  FPS/thermal validation. Do not treat the offline compile as parity approval.

## Cutover gate

Keep `godot/` until: 4 sectors completable in Unity Android APK, no crashes on
emulator, 60 FPS target on a real device, screenshots approved, save/profile
round-trip verified, and audio mix validated. Only then decide (with owner)
whether to archive or remove Godot.
