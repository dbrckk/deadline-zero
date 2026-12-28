# PLAN D'EXÉCUTION — viser 8,5/10 par aspect (pro mobile)

Prompt maître associé : `docs/PROMPT_85_ALL.md`. Chaque phase = une passe vérifiée (gate art →
conversion → probes → smoke → APK test → release → docs → commit/push). Les scores sont mis à jour
dans `docs/AAA_ART_TARGET.md` (aspects présentation) et dans ce fichier (tous aspects).

## État des phases

| Phase | Aspect(s) | Cible | Score départ | Statut | Preuve / release |
|---|---|---|---:|---|---|
| P0 | Prompt + plan | — | — | fait | `docs/PROMPT_85_ALL.md`, `docs/PLAN_85.md` |
| P1 | Shaders/rendu + VFX (v13) | 8,5 | 8,0 / 7,0 | fait | TAA + post URP, rim shadow, éclats 3D — release `android-test-50` (APK 71 767 475 o, sha256 `e0dafb6a…9fbb`, probes 24/24, smoke 9490 frames 0 exception) |
| P2 | Animation (v14) | 8,5 | 6,2 | partiel | v14 : port d'arme asymétrique + foot roll, palier Walk_Gun, aim offset, recul additif — reste mocap/IK/ragdoll |
| P3 | 3D (v17) | 8,5 | 7,0 | partiel | v17 : LODs armure héros câblés (DzGearLod 0/1/2) + 6 armes enrichies (laser/batterie/viseur), budget tris OK — reste LODs ennemis/armes, sculpt/détail poussé |
| P4 | Textures/matériaux (v16) | 8,5 | 6,8 | partiel | v16 : sets gear 1024 px (15 maps) + rayures/éclats déterministes + `_MicroStrength` 0,32 — reste bakes uniques, émissifs dédiés, variations par héros |
| P5 | Lumière (v17) | 8,5 | 7,4 | à faire | 3e ombre, shafts volumétriques, sondes |
| P6 | VFX authored (v18) | 8,5 | 7,0 | à faire | rubans projectiles, débris, décals, VFX boss |
| P7 | Audio (v19) | 8,5 | 7,0 | à faire | ≥ 45 clips, variantes, mix, pas/ennemis |
| P8 | Level design/DA (v15) | 8,5 | 6,5 | partiel | v15 : set-dressing signature par secteur (20/16/20/20 props), probe `stage_identity` 4/4, couloir central 9 m libre — reste points d'intérêt/lisibilité hazards |
| P9 | Équilibrage/télémétrie (v21) | 8,5 | 6,8 | à faire | simulation de run, courbes documentées |
| P10 | UI/UX/onboarding (v22) | 8,5 | 7,6 | à faire | tutoriel, safe area, lisibilité |
| P11 | QA appareil + notation finale | 8,5 | — | bloqué hôte | nécessite téléphone USB ou CI émulateur |

## Détail des phases

### P1 — Rendu & VFX (v13)
- **TAA** : helper `CameraRig.ApplyAntiAliasing` (TAA haute qualité, SMAA si flashs réduits) +
  `allowMSAA`/`HDR` caméra ; probe vérifiant le composant `UniversalAdditionalCameraData`.
- **Ombre rim** : première rim light en ombre douce (coupée sous `EffectsReduced`).
- **Éclats 3D** : pool borné de cubes additifs projetés à la mort des ennemis (physique simple,
  rebond sol, fondu), compteur `DzFx.DebrisActiveCount`.
- Gate : probe v13 (`taa=1 shards=N rim_shadow=soft`), smoke 0 exception, build + release.
- Cible après P1 : rendu ≈ 8,4–8,5, VFX ≈ 7,5.

### P2 — Animation (v14)
- Tenter l'acquisition UAL2 CC0 (source absente du disque) ; sinon enrichir les clips procéduraux
  (poids, foot planting, contre-rotation, armes à deux mains, variantes).
- IK procédurale pieds/mains ou ragdoll léger à la mort ; blending locomotion idle↔run↔strafe.
- Gate : probe clips/compteurs, smoke.

### P3 — 3D (v17 partiel)
- Détail armes + LODs armes ; LODs ennemis (décimation Blender) câblés dans `DzAssetLibrary`.
- Set-dressing authored par arène (crates, conduites, bornes) ; budget tri maîtrisé.
- Gate : `ART_V3_GATE_OK` mis à jour, audit tris, probe LOD.
- **Fait v17** : `DzGearLod` (nouveau composant) bascule les renderers d'armure héros LOD0/1/2
  à 15 / 21,5 m ; `DzAssetLibrary.SurvivorV2ArmorLod` charge les FBX `_lod1/_lod2` existants,
  `MountHeroGear` les lie aux os (4 héros) ; `add_weapon_details` ajoute laser gauche + lentille,
  batterie droite + sangles, viseur de secours (6 armes, tris 4624–5892, budget 4200–7000) ;
  `VisualV17Probe` vérifie tris 2512/1400/488 et bascule 0/1/2.
  Reste : LODs ennemis et armes, détail sculpté, set-dressing avancé.

### P4 — Textures / matériaux (v16 partiel)
- Bakes cycles AO/courbure ou masques procéduraux par kit, sets 1024 pour héros/armes, émissifs
  dédiés, variations de palette par héros/ennemi.
- Gate : `ART_V3_GATE_OK textures=…`, conversion, probe textures.
- **Fait v16** : `tools/textures/generate_gear_textures.py` génère les 5 sets
  (`gear_metal`, `gear_polymer`, `gear_rubber`, `enemy_armor`, `boss_metal`) en 1024 px
  (15 maps albedo/normal/ORM), avec rayures directionnelles + éclats de peinture déterministes
  sur metal/boss/enemy et échelle panneaux/rivets normalisée ; `DZCharacterFinish._MicroStrength`
  passe à 0,32 ; `MaterialsV16Probe` vérifie 15 maps 1024 et la force micro.
  Reste : bakes uniques par pièce, émissifs dédiés, variations de palette héros/ennemi.

### P5 — Lumière (v17)
- 3e source à ombre, shafts volumétriques (quads additifs ou post), sondes de réflexion/lumière
  runtime, réglage des thèmes ; garde-fous reduced.
- Gate : probe lighting étendue, smoke.

### P6 — VFX authored (v18)
- Rubans projectiles/dash, particules mesh, décals persistants, VFX de boss scénarisés.
- Gate : probe VFX, smoke.

### P7 — Audio (v19)
- Générer/authored ≥ 8 clips manquants (pas, attaques ennemies, morts, variantes d'impact),
  randomisation de hauteur, mix par bus, hook événements restants.
- Gate : `audio=` dans conversion, probe `CombatAudio` + smoke.

### P8 — Level design / DA (v15 partiel)
- Placement authored de props/landmarks par scène, points d'intérêt, variations de palette,
  lisibilité hazards.
- Gate : probe positions/props, smoke.
- **Fait v15** : `ArenaBuilder.BuildStageSignatureDressing` ajoute 4 signatures distinctes
  (checkpoint `quarantine_yard` : caisses/cônes/barrières ; fonderie `cinder_foundry` :
  racks à conduites/fûts ; réacteur `reactor_core` : piliers/boîtiers/trappes/bornes ;
  `drowned_relay` : caisses/palettes/cloisons/sacs) sur 8 ancres fixes hors couloir central ;
  `StageIdentityProbe` vérifie ≥ 12 props/secteur, jetons exclusifs et rayon ≥ 9 m.
  Reste : points d'intérêt scénarisés (cover, verticalité), lisibilité des hazards.

### P9 — Équilibrage / télémétrie (v21)
- Simulateur de run headless (bot) pour mesurer TTK, temps de survie, dominance d'arme ;
  ajuster constantes, documenter courbes.
- Gate : sortie simulation reproductible dans les probes, doc chiffrée.

### P10 — UI/UX / onboarding (v22)
- Tutoriel contextuel 3 étapes, safe area, tailles de texte, raccourcis, états vides.
- Gate : probe UI, smoke (labels + textes).

### P11 — QA appareil + notation finale
- Installer l'APK sur téléphone USB (`adb`), capturer 720×1280 et 1080×1920, mesurer FPS
  (`dumpsys gfxinfo`), vérifier audio/tactile, puis figer la notation 8,5 ou lister les écarts.
- Bloqué sur l'hôte actuel : pas de `/dev/kvm`, pas d'appareil connecté, CI Unity en 401.

## Boucle d'exécution
Chaque passe suit : implémentation → `audit_art_v3.py` (si assets) → conversion Blender → probes
`DzMigrationProbes.RunAll` → smoke `DzPlaySmoke.Run` → build `DzAndroidBuild.BuildTest` →
release `android-test-<N>` → docs → commit ciblé → `git push origin main`.
