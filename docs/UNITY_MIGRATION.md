# Deadline: Zero — Unity 6 migration

The Unity 6 URP project in `unity/` is now the active target and lives on
`main`. Godot (`godot/`) is kept as the verified parity reference until the Unity
Android APK passes device validation; do not treat Godot as the release target.
The remaining hard blocker for an APK is a valid Unity ID account: GitHub
Actions reaches Unity activation and returns `Invalid Credential` (`143.002`).
The alternative path is `tools/unity/build_local.sh` on a workstation / self-hosted
runner where Unity Hub is signed in (see `.github/workflows/unity-android-selfhosted.yml`);
no Unity secrets are used by that workflow.

## Using Unity without a local Unity install (GitHub Actions + GameCI v6)

GitHub Actions builds with `game-ci/unity-builder@v6.0.1` and Unity 6000.0.40f1.
Unity Personal seats activate in CI from the Unity account credentials; no
machine-bound `.ulf` file is needed for this ephemeral runner. Store only these
two repository secrets (never paste them into chat, files or commits):

- `UNITY_EMAIL` — the email used to sign in at `https://id.unity.com`.
- `UNITY_PASSWORD` — that Unity ID account's password (not the Google/Gmail password).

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

Diagnostics for `Invalid Credential` (`143.002`): the workflow's secret-check step logs
`UNITY_EMAIL_FORMAT_OK` and `UNITY_CREDENTIALS_PRESENT email_len=.. password_len=..` without
ever printing the values — a trailing newline/space in a pasted secret is the most common
cause. Reset a secret with `gh secret set UNITY_EMAIL -R dbrckk/deadline-zero` (and
`UNITY_PASSWORD`), pasting the value at the prompt. GameCI CLI notes that Unity removed
offline `.alf` → `.ulf` manual activation for Personal seats (`license.unity3d.com/manual`
only serves Enterprise/Industry now), so a free Personal seat must authenticate with a
Unity ID email + password (not a Google/Facebook/Apple social login, no 2FA); a `.ulf`
produced by a signed-in Unity Hub (`UNITY_LICENSE` secret) is the alternative path.

Trigger and inspect the real Unity build:

```bash
gh workflow run unity-android-build.yml --ref main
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
  0 errors against Unity module reference DLLs plus compile-only TMP/URP stubs; latest run after
  the Unity HUD/controls parity pass is 0 errors / 2 warnings. `DzPostGradeFeature.cs` (RenderGraph)
  is excluded from that offline check. This catches type/syntax errors but does not replace a
  Unity Editor import.
- **Unity HUD controls parity (ported, not yet rendered in Unity)**: bottom-right DASH (92×58) and
  PULSE (158×58) thumb buttons with cooldown bars and safe-area margins, HP value dark pill,
  larger vital/phase type, compact evolution toast, onboarding/field-intel control copy. Mirrors
  the verified Godot pass `507a99ba`; runtime appearance still needs a Unity Editor/device run.
- **GameCI v6 Android build (blocked on account, no APK yet)**: workflow uses
  `game-ci/unity-builder@v6.0.1` with Unity `6000.0.40f1` and account activation (`UNITY_EMAIL` +
  `UNITY_PASSWORD`, no `.ulf`). Runs `51475823889`, `51478173016` and `51479307434` reached
  Unity activation and failed with `Invalid Credential` (`code 143.002`) before any APK was
  produced. Add a valid Unity ID email/password (or a dedicated CI Unity account without 2FA)
  to the repository secrets, then dispatch the workflow on `main`.
- **What still needs a real Unity/Android pass**: URP 17 shader/feature compile, TMP Essentials
  import, FBX animation/orientation, actual rendering/audio on emulator/device, APK size and
  FPS/thermal validation. Do not treat the offline compile as parity approval.
- **Gameplay correctness pass (2026-12-26, not yet run in Unity)**: `RunSession` owns
  `Time.timeScale` (frozen-after-first-upgrade fix), per-run RNG seeds, release evolution
  banner, arena Z clamp, app-pause auto-pause + settings flush, per-frame `DZ_PERF` probe,
  HUD text caches, FR combat strings, capped Overtime scrap. Logic verified with a scratch
  .NET harness; `DzMigrationProbes.RunAll` now runs 13 probes (`probes=13`). Still needs a
  licensed Unity Editor / Android device run.
- **Real Unity 6000.0.40f1 Editor run (2026-12-26)**: local Editor installed (`Unity CLI`
  1.4.0, `6000.0.40f1` rev `157d81624ddf`, Android Build Support + SDK/NDK + OpenJDK),
  Unity Personal licence activated through browser OAuth (`unity auth login` → `unity
  license activate --personal --accept-eula`). `bash tools/unity/build_local.sh` passed
  end-to-end: `DZ_SETUP_OK`, `DZ_PROBES_ALL_OK count=13` (ImportProbe 83/48/37, PlayerProbe,
  WeaponProbe, UpgradeRuntimeProbe, PulseProbe, PauseFlowProbe, EndlessRewardProbe
  `overtime_scrap=32`, LocalizationProbe `fr_keys=9`), `UNITY_ANDROID_BUILD_OK`, APK
  78,912,688 bytes, sha256 `7817f0efa6e83758f86ed17422a09d120ea2df2e0d8f0b3d2a18763a0684517c`
  (`unity/build/Android/deadline-zero-unity-debug.apk`), `DZ_CI_ARTIFACT_OK`; aapt badging:
  `com.deadlinezero.game`, minSdk 26, targetSdk 36, versionCode 1, `arm64-v8a` only,
  launchable `com.unity3d.player.UnityPlayerGameActivity`; 0 shader errors.
  Compile/shader blockers found by the first real import and fixed in this pass:
  `unity/Packages/manifest.json` was missing `com.unity.modules.animation` and
  `com.unity.modules.particlesystem` (CS1069 on `AnimationClip`/`Animator`/`ParticleSystem`),
  `Assets/Editor/DzPostGradeFeatureSetup.cs` lacked `using DeadlineZero.Visuals;` (CS0246),
  and the ShadowCaster passes of `DZCharacterFinish`/`DZEnemyGrade`/`DZFloorArena` included
  `Shadows.hlsl` without `CommonMaterial.hlsl` (`LerpWhiteTo` undeclared, 18 shader errors).
  Not yet done: emulator/physical-device smoke (`UNITY_EMULATOR_SMOKE_OK`), in-game visual /
  audio / frame-pacing review, and GitHub-hosted CI activation (still `Invalid Credential`
  401 on the Unity account password path; browser OAuth works locally).
- **Runtime fixes from phone captures (`android-test-38` → `android-test-39`, 2026-12-27)**:
  - TMP: vendored `TMP Essential Resources` into `unity/Assets/TextMesh Pro/` (82 files incl.
    metas; `.gitignore` re-includes them) so `TMP Settings`, LiberationSans SDF and the TMP
    shaders ship in builds — fixes the text-less UI and the `TMP_Settings.defaultFontAsset`
    `NullReferenceException` cascade. `DzTmpSetup` resolves the ugui package through
    `PackageInfo` and fails loudly when TMP assets are absent; `HudStyle.DefaultFont()` now
    returns `UiFactory.FontAsset`.
  - Animations: `DzEnemyAnimator` samples non-legacy clips with `AnimationClipPlayable` +
    `AnimationPlayableOutput` on a controller-less `Animator` (manual `PlayableGraph`,
    `DirectorUpdateMode.Manual`, destroyed in `OnDestroy`) instead of the player-illegal
    `AnimationClip.SampleAnimation`.
  - Pickups: `XpOrb` and `MedKitDrop` keep their authored base part scales
    (`OrbBaseScale` 0.24 m sphere, `HaloBaseScale` (0.41, 0.012, 0.41) / (0.82, 0.014, 0.82))
    instead of overwriting them with `Vector3.one * pulse` — fixes the giant neon tier blobs.
  - Lighting/weather: `LightingDirector._glowBlock` (`MaterialPropertyBlock`) was created in a
    field initializer, which Unity rejects in `AddComponent`, leaving it null and throwing an
    NRE from `Tick` every frame (5300/run in smoke) — now created in `Awake`/lazily.
    `WeatherController` stops its freshly added `ParticleSystem` before setting
    `main.duration` (removes the duration-while-playing assert).
  - Probes now 13 (`TmpFontProbe`, `PickupVisualProbe`, `AnimationSamplerProbe`,
    `HomeDioramaProbe`, `LightingProbe` added; count sourced from
    `DzMigrationProbes.ProbeCount`): `DZ_PROBES_ALL_OK count=13`. New play-mode batchmode
    smoke `DzPlaySmoke` (`-executeMethod DeadlineZero.EditorTools.DzPlaySmoke.Run`, without
    `-quit`): `DZ_PLAY_SMOKE frames=9800 labels=56 labels_with_text=49 labels_with_font=56
    enemies=8 animators=9 exceptions=0`.
  - Phone test build: `DzAndroidBuild.BuildTest()` (`BuildOptions.None`, no Development
    console overlay) via `DZ_BUILD_METHOD=DeadlineZero.EditorTools.DzAndroidBuild.BuildTest
    bash tools/unity/build_local.sh` → `DZ_TEST_REPORT_OK apk=build/Android/
    deadline-zero-unity-test.apk size=751215093 unity=6000.0.40f1 probes=13`; APK
    68,258,679 bytes, sha256 `a7161da458f8f081769b9f05fbba96419fd6df2271b2b2743814bd2f1a8468dd`;
    aapt: `com.deadlinezero.game`, minSdk 26, targetSdk 36, `arm64-v8a`, no
    `application-debuggable`. Published pre-release `android-test-39`
    (`deadline-zero-test-39.apk` + `.sha256`).
  - Remaining: on-device review (texts, animations per archetype/boss, orb sizes, HUD portrait
    readability, arena brightness), emulator smoke, GitHub-hosted CI activation.

## Blender art v3 pass (android-test-40, 2026-12-27)

- **Outillage** : Blender 4.5.18 LTS headless (tarball `download.blender.org` + sha256 épinglé)
  installé en local dans `/opt/blender-4.5.18-linux-x64/` et téléchargé de la même manière par
  `.github/workflows/blender-art-v3.yml` (workflow_dispatch + PR paths, artifacts `v3.json` et
  rendus). Wrapper unique : `bash tools/blender/build_art_v3.sh` (génère armures/casques/armes/
  armures ennemies/signatures, anime les 4 héros, ré-exporte les GLB, restaure les `.blend`
  sources via `git checkout -- art_sources/characters_v2`, lance l'audit).
- **Gate bloquante** : `python3 tools/assets/audit_art_v3.py [--json build/art-audit/v3.json]`
  (stdlib, sans Blender) — budgets triangles + matériaux requis + richesse d'animation des 35
  GLB (`ARMOR`/`HELMET`/`LOD1/2`, 6 armes, 2 armures ennemies, 6 signatures, `boss_frame`,
  4 sigils) et des 9 clips × 4 héros (os actifs > 8°, rotation cumulée en degrés, seam de
  boucle, durée). Sortie : `ART_V3 OK … tris=N` / `ART_V3 HERO <hero> tris=N clips=9` /
  `ART_V3_GATE_OK assets=35 heroes=4`.
- **Modèles v3** : armures survivantes 2 560 → **5 520 tris** (LOD1 2 200, LOD2 707) — plaques
  superposées, harnais, pack dorsal + antenne, câbles, boulons, holster, semelles ; casques
  1 610 → **2 458–2 690** (rails, durites, module arrière, crêtes spécifiques rook/vesper/
  anvil/wraith) ; armes 2 624–4 096 → **4 316–5 584** (rails latéraux, évents, poignée avant,
  clamp de canon, ligne lumineuse, plaques) ; armures ennemies 3 296 → **5 148** (plaques
  costales, harnais, réservoir dorsal, sangles, semelles) ; signatures 1 260–2 056 →
  **2 240–4 100** ; `dz_boss_frame` 4 996 → **8 084** (piles dorsales, nervures, câbles,
  pointes de collier, plaques vertébrales) ; 4 sigils 1 280–1 676 → **2 240–2 984** (couronne
  externe `crown_details`). Hooks, os `dz_bone`, matériaux `M_*` et noms de nœuds conservés.
- **Animations v3** : `tools/blender/animate_v2_character.py` réécrit — 9 clips procéduraux
  denses échantillonnés à **chaque frame** (24 fps) sur les 13 os de jeu ; baseline mesurée
  avant refonte : `Dash`/`HitReact`/`Victory` 0° (clips morts), `Idle_Gun` 24°, `Run_Gun`
  5 os actifs ; après : 13 os actifs par clip, boucles à seam 0, `Death` et `Victory` non
  bouclés (1,46 s / 1,96 s). Les retargets UAL2 ne sont plus enchaînés dans le pipeline v3.
- **Revue** : `tools/blender/render_art_review.py` (Eevee 512 px, 16 échantillons) rend 43
  modèles (actors/weapons/enemies) + 36 poses de clips héros = **79 PNG** dans
  `build/art-review/`.
- **Intégration Unity** : `tools/unity/convert_assets_to_fbx.py` → `UNITY_ASSET_CONVERSION_OK
  fbx=83 textures=37 audio=0` (83 `.fbx` régénérés) ; nouvelle probe `ArtV3Probe`
  (`DzMigrationProbes.ProbeCount = 14`) vérifiant 9 clips × 4 héros (noms + longueur ≥ 0,25 s)
  et 6 modèles v3 instanciables avec tris > 0 → `DZ_PROBE_OK art_v3 heroes=4 clips=36 models=6`,
  `DZ_PROBES_ALL_OK count=14` ; smoke play-mode
  `DZ_PLAY_SMOKE frames=5269 labels=56 labels_with_text=49 labels_with_font=56 enemies=7
  animators=8 exceptions=0` ; build test `DzAndroidBuild.BuildTest()` → `probes=14`
  (pré-release `android-test-40`, APK 68 741 327 octets, sha256
  `646f9d41f0fb62d483513212d92a63c8ca7d1a499f3fb6aa0524f79558270dad`).
- **Reste à valider** : rendu réel sur téléphone (revue utilisateur des captures accueil +
  combat), smoke émulateur/appareil, exécution du workflow GitHub `blender-art-v3.yml`.
- **Passe visuelle v4 (2026-12-27, `android-test-41`)** :
  - Héros équipés en jeu : `DzAssetLibrary.MountHeroGear` monte armure v3 + casque + kit dorsal
    (14 pièces liées via `BindBoneExtras`, `ResolveBoneName("kit")→Torso`), `MountWeapon` cale
    `MuzzleSocket` sur `PlayerController.MuzzleLocal` (holder reconstruit par `RefreshWeaponVisual`
    à chaque changement de profil) ; `HomeDiorama` monte l'équipement, une ombre de contact et
    anime `Idle_Gun` à 0,75×.
  - Matières : `tools/textures/generate_gear_textures.py` (numpy/PIL, seed fixe) génère 15 PNG
    512 px (`gear_metal`, `gear_polymer`, `gear_rubber`, `enemy_armor`, `boss_metal` ×
    albedo/normal/orm) ; `DZCharacterFinish.shader` gagne `_Triplanar`/`_TriScale` (espace objet,
    pour les GLB v3 sans UV) ; `ProductionMaterial` mappe `armor_main`, `gunmetal`, `rubber`,
    `polymer`, `boss_metal`, `signature_metal` + nouveaux `enemy_armor`/`boss_trim` sur ces sets.
  - Rendu : `DZ_URP_Mobile.asset` MSAA 2×, ombres douces, shadowmap 2048, distance 28 (aligné
    dans `DzProjectSetup.cs`) ; `DZPostGrade` : `_FilmCurve` 0,65 (ACES approx), `_BloomThreshold`
    0,58 poussés par `PostGradeController` ; nouveaux `DzContactShadow` (quad blob) et
    `DzFlashLight` (pool de 4 PointLights sans ombre, no-op si `EffectsReduced`) branchés sur
    tir/hit/mort.
  - Meshes : `tools/blender/build_pickups.py` → `pickups/dz_xp_orb.glb` (608 tris, nœuds
    `XpCore`/`XpHalo`), `dz_medkit.glb` (892, `MedkitBody`/`MedkitGlow`), `dz_field_cache.glb`
    (1 176, `CacheBody`/`CacheGlow`) ; `XpOrb`, `MedKitDrop`, `FieldCache` instancient les modèles
    FBX (fallback primitives conservé, `PickupVisualProbe` toujours vert).
  - Animations : `DzEnemyAnimator.Play(name, fade)` fait un vrai crossfade en `ManualSample`
    (`AnimationMixerPlayable` 2 entrées, `IsBlending`/`BlendWeight`, `SampleAt` coupe le fondu) ;
    fades héros `Idle_Gun↔Run_Gun` 0,14, `Run_Gun` 0,10, `Dash` 0,06, `HitReact` 0,05, `Victory`
    0,15, `Death` 0,12 + recul de tir `_recoil` (pitch −2,2°, recul 0,035 m) ; ennemis :
    `PlayAuthored` 0,08/0,12 et flinch −5° dans `Tick`.
  - Validation : `ART_V3_GATE_OK assets=38 heroes=4 textures=15` ; `UNITY_ASSET_CONVERSION_OK
    fbx=84 textures=52 audio=0` ; `DzMigrationProbes.RunAll` (`ProbeCount = 15`,
    `VisualV4Probe`) → `DZ_PROBE_OK visual_v4 urp=ok post=FilmCurve gear=14 crossfade=1
    pickups=3`, `DZ_PROBES_ALL_OK count=15` ; `HomeDioramaProbe` borne haute 2,8 → 3,1 m (le
    casque v3 fait monter l'acteur à ~2,0 m, un mesh helper du corps à −1,0 m) ;
    `DZ_PLAY_SMOKE frames=9632 labels=56 labels_with_text=49 labels_with_font=56 enemies=8
    animators=9 exceptions=0` ; build test `probes=15` → pré-release `android-test-41`
    (APK 71 168 835 o, sha256 `04c376e2c8b083d38c911f3057977974e2cd1838644154e2a9353ef382d7cf18`,
    https://github.com/dbrckk/deadline-zero/releases/tag/android-test-41).
  - Reste : revue visuelle réelle sur téléphone (alignement arme/mains, triplanaire, coût
    MSAA/ombres douces), workflow `blender-art-v3.yml` (jamais exécuté), CI Unity (401).
- **Passe FX & lumière v5 (2026-12-27, `android-test-42`)** :
  - Shaders : nouveau `DZEnergyAura.shader` (additif, bruit procédural objet 2 octaves, fresnel,
    pulsation — sans texture) utilisé pour l'aura d'overdrive du héros via
    `DzAssetLibrary.AuraMaterial` ; nouveau `DZFxBillboard.shader` (additif, `_MainTex` +
    `_Color` par MPB + `_Intensity`) pour les sprites de combat, matérialisés par
    `DzAssetLibrary.FxMaterial`.
  - VFX : `tools/textures/generate_fx_textures.py` génère 4 PNG 128 px (`fx_spark`, `fx_ring`,
    `fx_flare`, `fx_streak`) ; nouveau pool `DzFx` (40 quads partagés, billboard caméra ou
    anneaux au sol, vélocité/gravité/drag/fondu, `EffectsReduced` divise les particules) :
    flash de bouche + étincelles au tir (`PlayerController.FireAt`), anneau + étincelles + flare
    à l'impact et à la mort (`Enemy.TakeDamageInternal`, échelle boss 1,6×), anneau + traînées
    au dash (`DzFx.DashBurst`).
  - Animation ennemie : `DzEnemyAnimator` mappe 6 clips Quaternius supplémentaires (`Run`,
    `Run_Attack`, `Idle`, `Punch`, `HitReact`, `Jump`) ; chargeur → `Run_Attack`, réaction
    `HitReact` (0,16 s, 0,08 s de fondu, cooldown 1,6 s) sur Brute/Elite/Boss touchés.
  - Lumière : `LightingDirector` passe l'ambiance en Trilight (ciel/équateur/sol dérivés du
    thème), respiration de la lumière clé (0,95–1,00, boost +10 %/phase de boss, teinte chaude
    en phase 2/3) et balayage orbital des 2 lumières de contour (±2,4 m / ±1,8 m, coupé si
    `ReducedFlashes`).
  - Validation : `FX_TEXTURES_OK files=4`, `ART_V3_GATE_OK assets=38 heroes=4 textures=19`,
    `UNITY_ASSET_CONVERSION_OK fbx=84 textures=56 audio=0`, `DZ_PROBES_ALL_OK count=16`
    (`visual_v5 aura=fx=1 fx_spawn=10+13+20 enemy_clips=hit+run_attack
    lighting=trilight+rim+key`), smoke `DZ_PLAY_SMOKE frames=8632 labels=56 labels_with_text=49
    labels_with_font=56 enemies=8 animators=9 exceptions=0`, build test `probes=16` →
    pré-release `android-test-42` (APK 71 192 775 o, sha256
    `dd521068f5d79a135f9a6a4513a192bf46b0fe4034318b14ec91058e7280bc5a`,
    https://github.com/dbrckk/deadline-zero/releases/tag/android-test-42).
  - Reste : revue visuelle sur téléphone (lisibilité des sprites additifs, coût du pool, teinte
    Trilight par secteur), workflow `blender-art-v3.yml`, CI Unity (401).
- **Passe finition v6 (2026-12-27, `android-test-43`)** :
  - 3D : `tools/blender/build_v2_armor.py` ajoute des gantelets blindés aux deux avant-bras
    (`GauntletShell`/`GauntletKnuckle`/`GauntletGlow`, joints au nœud `V2BracerL/R`, orientés
    sur l'axe main mesuré du corps `dz_*_v2.glb`) → armure 5 520 → 5 784 tris (budget 6 200).
  - Shader : `DZEnergyAura` gagne `_Wobble` (ondulation sinusoïdale le long des normales en
    espace objet) pour l'aura d'overdrive.
  - VFX : `DzFx.Collect` (anneau + flare + 5 étincelles ascendantes, 2 si `EffectsReduced`)
    branché sur la collecte des orbes XP (cyan, 0,55×), medkits (vert, 0,9×) et caches (ambre,
    1,1×).
  - Animation : pendant `AttackWindup`, Brute/Boss/Harrier/Elite/Regenerator jouent le clip
    `Punch` (crossfade 0,12 s), le chargeur restant sur `Run_Attack` ; retour à `IdleAttack`/`Walk`
    à la résolution.
  - Lumière : `PlayerController.BuildVisual` ajoute `HeroFillLight` (PointLight 4,4 m, 1,15,
    blanc-bleu, sans ombre, omis si `EffectsReduced`) pour détacher le héros du sol.
  - Validation : `ART_V3_GATE_OK assets=38 heroes=4 textures=19` (armures 5 784 tris) ;
    `UNITY_ASSET_CONVERSION_OK fbx=84 textures=56 audio=0` ; `DZ_PROBES_ALL_OK count=17`
    (`visual_v6 aura_wobble=1 collect_fx=7 punch=1`), smoke `DZ_PLAY_SMOKE frames=9575
    labels=56 labels_with_text=49 labels_with_font=56 enemies=8 animators=9 exceptions=0`,
    build test `probes=17` → pré-release `android-test-43` (APK 71 211 287 o, sha256
    `566dee4a35df25c4d7e512a21a26fda7aa47025af318d3d1babcb32a1948bbb9`,
    https://github.com/dbrckk/deadline-zero/releases/tag/android-test-43).
  - Reste : revue visuelle sur téléphone (gantelets, fill light, timings Punch), workflow
    `blender-art-v3.yml`, CI Unity (401).
- **Passe lisibilité combat v7 (2026-12-27, `android-test-44`)** :
  - VFX de statut : `DzFx.Ember` (braise ascendante) et `DzFx.Shock` (flare + 1–2 éclairs
    `fx_streak`) émis toutes les 0,16 s (0,30 s si `EffectsReduced`) sur les ennemis brûlés
    (orange) ou étourdis (cyan), avant le gel de l'étourdissement.
  - VFX + lumière de phase de boss : au passage en phase 2/3, `UpdateBossPhase` déclenche en plus
    `DzFlashLight.Flash` (3,2 / 9,5 m / 0,24 s, orange puis rouge) et `DzFx.Impact` ×2,2 avec
    anneau + étincelles.
  - Validation : `DZ_PROBES_ALL_OK count=18` (`visual_v7 ember=1 shock=+3 boss_phase_fx=1`),
    smoke `DZ_PLAY_SMOKE frames=8846 labels=56 labels_with_text=49 labels_with_font=56 enemies=8
    animators=9 exceptions=0`, build test `probes=18` → pré-release `android-test-44`
    (APK 71 210 699 o, sha256 `e777f3fa6a4222f40ace223c33ac7e6da846aa4e068ef08521beda792cfb7d31`,
    https://github.com/dbrckk/deadline-zero/releases/tag/android-test-44).
  - Reste : revue visuelle sur téléphone (densité des braises/éclairs, lisibilité du burst de
    phase), workflow `blender-art-v3.yml`, CI Unity (401).
- **Passe animation & matière v8 (2026-12-27, `android-test-45`)** :
  - Animation : `DzEnemyAnimator` ajoute `SecondaryMotion` (respiration/bascule additive
    appliquée en `LateUpdate` sur Torso, Head et avant-bras, ~0,5–1,7°), activée sur le héros ;
    les ennemis reçoivent une impulsion visuelle de recul `_hitImpulse` au point d'impact
    (amplitude 0,09–0,20 m, clamp 0,26 m, amortissement 16/s) cumulée au flinch.
  - Matière : `DZCharacterFinish` gagne `_Grunge`/`_GrungeScale` (bruit valeur 3D espace objet
    2 octaves : variation d'albedo ±18 % et de rugosité ±0,12) pour casser l'aspect neuf des
    surfaces.
  - VFX : nouveau sprite `fx_puff.png` (128 px, bruit déterministe) + shader alpha
    `DZFxSmoke.shader` + `DzAssetLibrary.SmokeMaterial` ; `DzFx.Puff` (panaches montants) émis
    à la bouche du canon, au dash (3) et aux morts (3, 1 si `EffectsReduced`).
  - Validation : `FX_TEXTURES_OK files=5`, `ART_V3_GATE_OK assets=38 heroes=4 textures=20`,
    `UNITY_ASSET_CONVERSION_OK fbx=84 textures=57 audio=0`, `DZ_PROBES_ALL_OK count=19`
    (`visual_v8 grunge=1 smoke=1 puff=1 secondary=1`), smoke `DZ_PLAY_SMOKE frames=9292
    labels=56 labels_with_text=49 labels_with_font=56 enemies=8 animators=9 exceptions=0`,
    build test `probes=19` → pré-release `android-test-45` (APK 71 253 901 o, sha256
    `b1079b2da86735c7c414285831b535e52b93e0dfb2c5860933b799782580e019`,
    https://github.com/dbrckk/deadline-zero/releases/tag/android-test-45).
  - Reste : revue visuelle sur téléphone (subtilité de la grunge, densité des panaches, amplitude
    du secondaire), workflow `blender-art-v3.yml`, CI Unity (401).
- **Passe rendu v9 — SSAO URP (2026-12-27, `android-test-46`)** :
  - `unity/Assets/Editor/DzRendererUpgrade.cs` (`AddSsao`) ajoute de façon idempotente la feature
    `ScreenSpaceAmbientOcclusion` sur `DZ_Renderer.asset` via SerializedObject, règle
    `m_Settings` (AOMethod BlueNoise, Downsample 1, Source Depth, NormalSamples Medium,
    Intensity 2, DirectLightingStrength 0,4, Radius 0,4, Samples Medium, Blur Medium,
    Falloff 70) puis appelle `Create()` pour sérialiser le shader SSAO et les 8 textures
    BlueNoise256.
  - Validation : `DZ_PROBES_ALL_OK count=20` (`visual_v9 ssao=1 shader=1 intensity=2
    downsample=1`), smoke `DZ_PLAY_SMOKE frames=9551 labels=56 labels_with_text=49
    labels_with_font=56 enemies=8 animators=9 exceptions=0` (aucune erreur de matériau SSAO),
    build test `probes=20` → pré-release `android-test-46` (APK 71 733 701 o, sha256
    `2e15a5d7e085717d86a667f4d41856a877f8e6670218fb60d7826698e77ad4ee`,
    https://github.com/dbrckk/deadline-zero/releases/tag/android-test-46).
  - Reste : revue visuelle sur téléphone (coût GPU du SSAO demi-résolution, intensité), workflow
    `blender-art-v3.yml`, CI Unity (401).
- **Passe lumière, matière et silhouette v10 (2026-12-27, `android-test-47`)** :
  - Lumière : cookie directionnel `cookie_key.png` (gobo grille 128 px, wrap Repeat) sur la
    lumière clé ; la lumière de remplissage projette désormais une ombre douce (`shadowStrength`
    0,5) et la coupe en mode `EffectsReduced` (2 sources à ombre douce en qualité normale).
  - 3D : `build_v2_armor.py` gagne une silhouette d'antenne dorsale + `AntennaTip` émissif, deux
    ailerons radiateurs et une arête sternale sur `V2Chest`, plus des plaques de hanche sur
    `V2Belt` → 4 héros à 6 068 tris (budget 6 200), LOD1/LOD2 régénérés.
  - Validation : `FX_TEXTURES_OK files=6`, `ART_V3_GATE_OK assets=38 heroes=4 textures=21`,
    `UNITY_ASSET_CONVERSION_OK fbx=84 textures=58 audio=0`, `DZ_PROBES_ALL_OK count=21`
    (`visual_v10 cookie=1 wrap=repeat fill_shadow=soft armor_silhouette=1`), smoke
    `DZ_PLAY_SMOKE frames=9750 labels=56 labels_with_text=49 labels_with_font=56 enemies=8
    animators=9 exceptions=0`, build test `probes=21` → pré-release `android-test-47`.
  - Reste : revue visuelle sur téléphone (lisibilité du gobo, coût de la seconde ombre, tenue des
    nouveaux éléments en mouvement), workflow `blender-art-v3.yml`, CI Unity (401).
- **Passe VFX & présence v11 (2026-12-27, `android-test-48`)** :
  - `DZPostGrade` gagne une distorsion lentille radiale `_WaveStrength`/`_WaveRadius` (anneau
    gaussien, 3,5 % d'écart max, 0→2,4 en 0,75 s) déclenchée par `PostGradeController.PulseWave`
    sur les dégâts ≥ 0,2 (force 0,75) et les phases de boss ≥ 2 (force 0,65), coupée avec
    `ReducedFlashes`.
  - Présence : poussière de pas du héros (`UpdateFootstepDust`, panache toutes les 1,45 m en
    mouvement), clip `Idle` joué par le Regenerator pendant sa canalisation de régénération.
  - Validation : `DZ_PROBES_ALL_OK count=22` (`visual_v11 wave=1 radius=1 footsteps=1
    regen_idle=1`), smoke `DZ_PLAY_SMOKE frames=8882 labels=56 labels_with_text=49
    labels_with_font=56 enemies=8 animators=9 exceptions=0`, build test `probes=22` →
    pré-release `android-test-48` (APK 71 757 115 o, sha256
    `a8f16559c183862862b7cdccce0166aa38a9b83d831787216402e9b82cac87c7`,
    https://github.com/dbrckk/deadline-zero/releases/tag/android-test-48).
  - Reste : revue visuelle sur téléphone (force de la vague, densité de la poussière), workflow
    `blender-art-v3.yml`, CI Unity (401).
- **Passe micro-détail & VFX au sol v12 (2026-12-27, `android-test-49`)** :
  - Matière : `DZCharacterFinish` ajoute une seconde échelle de normale triplanaire
    (`_MicroStrength`, 0,28 par défaut, fréquence `_DetailScale`) pour le détail de proximité des
    kits sans UV ; `QualitySettings.anisotropicFiltering = ForceEnable` dans `GameRoot.Awake`.
  - VFX : `DzFx.Scorch` (2 quadres alpha au sol, 0,75→1,25×, 3,4 s) déclenché à chaque mise à mort
    dans `DzFx.Impact` (via `DZFxSmoke`, mode quad au sol du pool).
  - Validation : `DZ_PROBES_ALL_OK count=23` (`visual_v12 micro_detail=1 anisotropic=force`,
    `visual_v12 scorch=2`), smoke `DZ_PLAY_SMOKE frames=8147 labels=56 labels_with_text=49
    labels_with_font=56 enemies=8 animators=9 exceptions=0`, build test `probes=23` →
    pré-release `android-test-49` (APK 71 761 731 o, sha256
    `6e350be62311761ce19b577574fed242f7be186d95827aa29fbb1d882406e70a`,
    https://github.com/dbrckk/deadline-zero/releases/tag/android-test-49).
  - Reste : revue visuelle sur téléphone (micro-normale trop marquée ?, taches au sol), workflow
    `blender-art-v3.yml`, CI Unity (401).
- **Passe anti-aliasing, ombre rim & éclats 3D v13 (2026-12-27, `android-test-50`)** — phase P1 du
  plan `docs/PLAN_85.md` (prompt maître `docs/PROMPT_85_ALL.md`) :
  - Rendu : `CameraRig.ApplyAntiAliasing(camera, reduced)` active le post-traitement URP, les
    ombres, le TAA haute qualité (SMAA moyen si `EffectsReduced`) ; `GameRoot.CreateCamera` passe
    `allowMSAA` et `allowHDR` à `true`.
  - Lumière : première rim light en ombre douce (`shadowStrength` 0,55), coupée sous
    `EffectsReduced` (3 sources à ombre douce : clé, remplissage, rim gauche).
  - VFX : `DzFx.ShardBurst` / pool `DebrisField` (28 cubes additifs, gravité −14, rebond sol,
    rétrécissement/fondu 0,45–0,75 s, 6 éclats, 2 si réduit) émis à chaque mise à mort.
  - Validation : `DZ_PROBES_ALL_OK count=24` (`visual_v13 taa=1 post=1 shards=6
    rim_shadow=soft`), smoke `DZ_PLAY_SMOKE frames=9490 labels=56 labels_with_text=49
    labels_with_font=56 enemies=8 animators=9 exceptions=0`, build test `probes=24` →
    pré-release `android-test-50` (APK 71 767 475 o, sha256
    `e0dafb6aafd2f89986cba8d1fa45369bde03af2c369abad3a1c7573b62f09fbb`,
    https://github.com/dbrckk/deadline-zero/releases/tag/android-test-50).
  - Reste : revue visuelle sur téléphone (ghosting TAA, coût des 3 ombres, éclats), workflow
    `blender-art-v3.yml`, CI Unity (401).
- **Passe animation v14 (2026-12-27, `android-test-51`)** — phase P2 du plan `docs/PLAN_85.md` :
  - Clips héros (Blender, `animate_v2_character.py`) : `Walk_Gun`/`Run_Gun` passent en port arme
    asymétrique à deux mains (bras support gauche plus haut, bras détente droit resserré, swing
    amorti, flexion de coude différenciée) + roulis talon/pointe des pieds ; 4 GLB héros régénérés
    (`V2_NATIVE_ANIMATIONS_OK clips=9`).
  - Runtime : palier de locomotion intermédiaire `Walk_Gun` sous 52 % de `MoveSpeed` (vitesse
    0,82→1,18), offset de visée additif tête/torse vers la cible (`SetAimTarget`, ±28°, lissé
    9/s), recul additif au tir (`PulseRecoil`, torse/queue/bras, décroissance 7,5/s).
  - Validation : `DZ_PROBES_ALL_OK count=25` (`visual_v14 recoil=1 aim=1 walk_tier=1
    gun_gait=asym`), smoke `DZ_PLAY_SMOKE frames=8026 labels=56 labels_with_text=49
    labels_with_font=56 enemies=8 animators=9 exceptions=0`, build test `probes=25` →
    pré-release `android-test-51` (APK 71 770 231 o, sha256
    `0d8ab30d73d32ed5d2922dc3b4facab065e7de139b0facef96d21557ab5b1aaa`,
    https://github.com/dbrckk/deadline-zero/releases/tag/android-test-51).
  - Reste pour P2 à 8,5 : mocap réelle (UAL2 absente du disque), IK pieds/mains, ragdoll, blending
    de locomotion continu ; revue visuelle téléphone.
- **Passe identité d'arène v15 (2026-12-27, `android-test-52`)** — phase P8 partielle du plan
  `docs/PLAN_85.md` :
  - `ArenaBuilder.BuildStageSignatureDressing()` ajoute un set-dressing signature déterministe par
    secteur sur 8 ancres fixes hors couloir central (rayon ≥ 9 m, compteur
    `ArenaBuilder.StageSignatureCount`), à partir des factories existantes : `quarantine_yard`
    caisses/cônes/barrières (20 props), `cinder_foundry` racks à conduites/caisses/fûts (16),
    `reactor_core` piliers/boîtiers/trappes/bornes (20), `drowned_relay`
    caisses/palettes/cloisons/sacs (20) ; aucun asset régénéré, aucun collider gameplay ajouté.
  - Validation : `ART_V3_GATE_OK assets=38 heroes=4 textures=21`, `DZ_PROBES_ALL_OK count=26`
    (`stage_identity stages=4 counts=20,16,20,20 unique=4 lane_clear=1`), smoke
    `DZ_PLAY_SMOKE frames=3928 labels=56 labels_with_text=49 labels_with_font=56 enemies=7
    animators=8 exceptions=0`, build test `probes=26` → pré-release `android-test-52`
    (APK 71 779 643 o, sha256
    `94a417665cc0de064e473f7ade69caab5abffc1902970417d6e898fde184f338`,
    https://github.com/dbrckk/deadline-zero/releases/tag/android-test-52).
  - Reste pour P8 à 8,5 : points d'intérêt scénarisés (cover, verticalité), lisibilité hazards ;
    revue visuelle téléphone.
- **Passe matières PBR v16 (2026-12-27, `android-test-53`)** — phase P4 partielle du plan
  `docs/PLAN_85.md` :
  - `tools/textures/generate_gear_textures.py` : 5 sets passés de 512 à 1024 px (15 maps
    albedo/normal/ORM), échelle panneaux/rivets normalisée, ajout de rayures directionnelles
    et d'éclats de peinture/pitting déterministes sur `metal`, `boss`, `enemy`.
  - `DZCharacterFinish.shader` : `_MicroStrength` 0,28 → 0,32 ; `DzAssetLibrary.CharacterFinishMaterial`
    applique 0,32 explicitement.
  - Validation : `GEAR_TEXTURES_OK sets=5 files=15`, `UNITY_ASSET_CONVERSION_OK fbx=84
    textures=58 audio=0`, `ART_V3_GATE_OK assets=38 heroes=4 textures=21`,
    `DZ_PROBES_ALL_OK count=27` (`materials_v16 resolution=1024 sets=5 maps=15 micro=0.32`),
    smoke `DZ_PLAY_SMOKE frames=3429 labels=56 labels_with_text=49 labels_with_font=56 enemies=7
    animators=8 exceptions=0`, build test `probes=27` → pré-release `android-test-53`
    (APK 78 019 239 o, sha256
    `a88389127919d325d67dea59cefc906db3463885465e4c3d4fdfb04684066587`,
    https://github.com/dbrckk/deadline-zero/releases/tag/android-test-53).
  - Reste pour P4 à 8,5 : bakes uniques AO/courbure, émissifs dédiés, variations de palette
    par héros/ennemi ; revue visuelle téléphone.
- **Passe 3D & LODs v17 (2026-12-27, `android-test-54`)** — phase P3 partielle du plan
  `docs/PLAN_85.md` :
  - `DzGearLod` (nouveau composant `Visuals/DzGearLod.cs`) : bascule des renderers d'armure
    héros LOD0/LOD1/LOD2 selon la distance caméra (15 m / 21,5 m, contrôle 0,15 s) ;
    `DzAssetLibrary.SurvivorV2ArmorLod` charge les FBX `dz_v2_armor_<hero>_lod1/2` existants et
    `MountHeroGear` les lie aux os pour les 4 héros (renderers collectés avant `BindBoneExtras`).
  - `tools/blender/build_weapons.py` (`add_weapon_details`) : module laser gauche + lentille
    émissive, cellule batterie droite + 2 sangles, viseur de secours replié sur les 6 armes
    (tris : vanguard 4624, scatter 5148, rail 5808, inferno 4928, cryo 5304, arc 5892).
  - Validation : `ART_V3_GATE_OK assets=38 heroes=4 textures=21`,
    `UNITY_ASSET_CONVERSION_OK fbx=84 textures=58 audio=0`, `DZ_PROBES_ALL_OK count=28`
    (`visual_v17 armor_lod=1 tris=2512/1400/488 lod_switch=0/1/2`), smoke
    `DZ_PLAY_SMOKE frames=3592 labels=56 labels_with_text=49 labels_with_font=56 enemies=7
    animators=8 exceptions=0`, build test `probes=28` → pré-release `android-test-54`
    (APK 78 033 723 o, sha256
    `0b7682897ca58f73aef50133e6081e6f0dabe02ce2335f86e47f236ce4bacdf2`,
    https://github.com/dbrckk/deadline-zero/releases/tag/android-test-54).
  - Reste pour P3 à 8,5 : LODs ennemis/armes, détail sculpté, set-dressing avancé ; revue
    visuelle téléphone.

## Overtime + self-hosted status

- `overtime` is the fifth Home stage card: endless Quarantine Yard with a boss every 65 s,
  +12 % enemy difficulty per cycle, best time/kills saved in `BestRuns["overtime"]`, and a
  dedicated `OVERTIME TERMINATED` result panel. It does not count as a cleared campaign sector
  or unlock threat tiers.
- Build path bypassing GameCI: `tools/unity/build_local.sh` and
  `.github/workflows/unity-android-selfhosted.yml`. Syntax checked locally; no APK was produced
  in this environment because no licensed Unity Editor or Android device is installed here.
- Parity scorecard and remaining gates: `docs/ZOMBIE_WAVES_PARITY_SCORECARD.md`; device QA
  protocol: `docs/ANDROID_QA_UNITY.md`.
- Development builds now log `DZ_PERF window_s=10 ... p95_ms=...` from
  `Assets/Scripts/Visuals/DzPerfProbe.cs` (attached in `GameRoot.Awake`).

## Cutover gate

Keep `godot/` until: 4 sectors completable in Unity Android APK, no crashes on
emulator, 60 FPS target on a real device, screenshots approved, save/profile
round-trip verified, and audio mix validated. Only then decide (with owner)
whether to archive or remove Godot.
