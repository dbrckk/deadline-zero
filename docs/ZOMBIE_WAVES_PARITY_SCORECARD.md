# Deadline: Zero — Zombie Waves parity scorecard (Unity target)

Status values: `PASS` = actually executed and evidenced here; `FAIL` = executed and failed;
`À VÉRIFIER` = not executable in the current environment (no Unity Editor / licensed runner / Android device).
Never replace `À VÉRIFIER` with a guess.

Planning date: 2026-12-24. Starting branch: `main`.

## Gate target

Weighted average ≥ 8.0/10 and no axis below 7.5/10. A gate is closed only when its evidence
column contains a real command output, an APK artifact or a reviewed capture.

| Axe | Gate minimal | Statut | Preuve | Note /10 |
| --- | --- | --- | --- | --- |
| Boucle | 4 secteurs terminables (victoire + défaite + rejouer + secteur suivant) et Overtime infini jouable | À VÉRIFIER (code + sonde logique OK, run APK non exécuté) | `OVERTIME_CATALOG_SAVE_PROBE_OK`; captures/flow APK à produire via Task 1.3 et Task 2.5 | — |
| Contenu / rejouabilité | 4 survivants, 6 armes, 21+3 améliorations, 4 boss 3 phases, 8 archétypes, Elite Bounty, Field Cache, Overtime avec cycles de boss et scaling | À VÉRIFIER (catalogues portés, Overtime codé) | `OVERTIME_CATALOG_SAVE_PROBE_OK`; `grep`/revue captures à faire | — |
| Game feel | Dash/Pulse, hit feedback, kill-chain/overdrive, télégraphes, phases de boss et ImpactFx visibles et lisibles à 720×1280 | À VÉRIFIER | `DzImpactFx.cs` + hooks `GameRoot` présents ; captures Unity à revoir | — |
| Direction artistique | Aucun mesh primitif de gameplay visible comme personnage/décor ; armures authored visibles ; silhouettes alliées/ennemies lisibles | À VÉRIFIER | captures 720×1280 des 4 secteurs + boss à produire | — |
| Audio | 37 WAV chargés, musique de run, cues de combat, alerte basse santé, montée de boss, pas de coupure/erreur audio dans logcat | À VÉRIFIER (fichiers audio et logique portés) | `DzAudioDirector` : `UpdateLowHealthAudio`, `OnBossPhaseChanged` ; logcat APK à collecter | — |
| UX mobile | HUD portrait sans chevauchement, safe area, boutons pouce DASH/PULSE, texte agrandi, mode daltonien, pause et résultat accessibles | À VÉRIFIER | HUD DASH/PULSE et carte Overtime codés ; captures APK à revoir | — |
| Technique / mobile | APK debug installable, cold start ≤ 8 s, pas de crash 60 s de jeu, p95 frame ≤ 33 ms sur appareil physique, pas de chauffe critique | À VÉRIFIER (pas d'APK possible ici : Unity/Android absents) | `DzPerfProbe.cs` branché en build debug ; rapport `DZ_PERF` à obtenir avec Task 3.1/4.1 | — |
| Identité | Signature containment horrifique cohérente, aucune référence ou asset Zombie Waves | PASS (revue dépôt) | Aucun asset/texte Zombie Waves ajouté ; Overtime utilise l'arène Quarantine Yard et les assets internes | — |

## Evidence already executed in this environment

| Commande | Sortie attendue | Résultat |
| --- | --- | --- |
| `bash -n tools/unity/build_local.sh && echo BUILD_SCRIPT_SYNTAX_OK` | `BUILD_SCRIPT_SYNTAX_OK` | `BUILD_SCRIPT_SYNTAX_OK` |
| `python3 - <<'PY' ... yaml.safe_load(...) ... PY` | `SELFHOSTED_YAML_OK` | `SELFHOSTED_YAML_OK` |
| `dotnet build Full.csproj -v:minimal --nologo` (compilation statique Unity, hors éditeur) | `Build succeeded.` / `0 Error(s)` | `Build succeeded.`, `0 Error(s)`, 2 avertissements préexistants |
| Sonde jetable `/opt/data/cache/scratch/dz_overtime_probe` (catalogues Overtime + `MetaProgression.GrantRun` + save/load JSON, stubs UnityEngine minimaux) | `OVERTIME_CATALOG_SAVE_PROBE_OK` | `OVERTIME_CATALOG_SAVE_PROBE_OK` |
| `python3 /opt/data/tools/dz_ci_run.py --jobs 4` (référence Godot inchangée) | `TOTAL 64 PASS 64 FAIL 0` | `TOTAL 64  PASS 64  FAIL 0` |

## Blocked gates (owner actions)

1. **Unity Editor licencié** : aucun binaire Unity dans cet environnement et GameCI renvoie
   `Invalid Credential` (`143.002`). Installer Unity `6000.0.40f1` + Android Build Support,
   connecter Unity Hub, enregistrer le runner self-hosted (`linux`, `x64`, `unity-6000`), puis
   lancer `Unity Android Self-Hosted Build`.
2. **APK + appareil Android** : aucun `adb`/émulateur/appareil ici. Exécuter `tools/unity/build_local.sh`
   ou le workflow self-hosted, puis `adb install` et les captures listées dans
   `docs/ANDROID_QA_UNITY.md`.
3. **Secrets Play** : `PLAY_UPLOAD_KEYSTORE_BASE64`, `PLAY_UPLOAD_KEY_ALIAS`,
   `PLAY_UPLOAD_KEY_PASSWORD` absents ; release Play non exécutée.

## Overtime implementation notes

- `unity/Assets/Scripts/Data/StageCatalog.cs` : `EndlessId = "overtime"`, `SelectableIds` (5 cartes),
  entrée `overtime` clonée de `quarantine_yard` avec `Endless = true`, `BossAt = 300`, `Reward = 0`,
  `EndlessCycle` de boss toutes les 65 s et scaling de difficulté +12 % par cycle.
- `unity/Assets/Scripts/Gameplay/SpawnDirector.cs` : boucle infinie sans `FinishRun`, toast de cycle,
  HUD `OVERTIME // CYCLE n`, prochain boss en compte à rebours.
- `unity/Assets/Scripts/Core/GameRoot.cs` : `OnBossDefeated` n'arme pas la victoire de secteur en Overtime.
- `unity/Assets/Scripts/Data/MetaProgression.cs` + `DzSaveProfile.cs` : Overtime ne remplit pas
  `ClearedStages`, ne débloque pas de palier de menace, conserve `BestRuns["overtime"]` au save/load.
- `unity/Assets/Scripts/UI/HomeTabsController.cs` : 5e carte `∞ · OVERTIME` avec meilleur temps/kills.
- `unity/Assets/Scripts/UI/RunEndController.cs` + `HudController.cs` : titre `OVERTIME TERMINATED`,
  ligne `BEST // mm:ss · n KILLS`, `DEPLOY NEXT` masqué.
