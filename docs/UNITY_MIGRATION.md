# Deadline: Zero — Unity 6 migration

Godot (`godot/`) remains the working reference implementation while the Unity 6
URP project in `unity/` is migrated. Do not delete or modify `godot/` until the
owner validates the Unity parity checklist.

## Using Unity without a local Unity install (GitHub Actions + GameCI v6)

GitHub Actions builds with `game-ci/unity-builder@v6.0.1` and Unity 6000.0.40f1.
Unity Personal seats activate in CI from the Unity account credentials; no
machine-bound `.ulf` file is needed for this ephemeral runner. Store only these
two repository secrets (never paste them into chat, files or commits):

- `UNITY_EMAIL` — the email used to sign in at `https://id.unity.com`.
- `UNITY_PASSWORD` — that Unity account's password.

Commands (from a machine where `gh auth status` is logged in):

```bash
gh secret set UNITY_EMAIL -R dbrckk/deadline-zero
gh secret set UNITY_PASSWORD -R dbrckk/deadline-zero
gh secret list -R dbrckk/deadline-zero
```

If the account was created with Google sign-in, Unity ID may have no password of
its own: open `https://id.unity.com` (or `https://login.unity.com`), sign in,
then go to Account Settings → Security and set/reset a Unity ID password. Use
that Unity ID password for `UNITY_PASSWORD`, not the Google password.

If the account has 2FA or Unity triggers a new-device email challenge, headless
GameCI activation cannot answer it (run error `Invalid Credential` / `143.002`).
Use a dedicated CI Unity account with email/password and no 2FA, or a Pro/floating
licence; do not weaken the main account's security.

Trigger and inspect the real Unity build:

```bash
gh workflow run unity-android-build.yml --ref feat/unity-migration
gh run watch <RUN_ID>
gh run download <RUN_ID> -R dbrckk/deadline-zero -n unity-android-debug-<HEAD_SHA> -D /tmp/dz-unity-ci
bash tools/unity/verify_unity_ci.sh /tmp/dz-unity-ci/unity/build/Android/deadline-zero-unity-debug.apk /tmp/dz-unity-ci/unity/build/Android/unity-ci-report.txt
```

The workflow stops with `UNITY_CREDENTIALS_SECRET_MISSING` when the two secrets
are missing. It never uploads credentials to artifacts; never store them in the
repository. `BuildCi` runs `DzProjectSetup.Run`, all five migration probes and
the APK build inside the same Unity process. The manual emulator job installs
the APK and checks logcat + screenshot. CircleCI is not used as the primary path
because it requires the same account credentials and the repository already uses
GitHub Actions; `game-ci/unity@2` with a CircleCI `unity` context is only a fallback.

If you have a local Unity install instead, set:

```bash
export UNITY_VERSION=6000.0.40f1
export UNITY_BIN=/opt/data/tools/unity/Unity-$UNITY_VERSION/Editor/Unity
export DZ_SCRATCH=/opt/data/cache/scratch/unity
mkdir -p "$DZ_SCRATCH"
test -x "$UNITY_BIN" && "$UNITY_BIN" -version
```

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
