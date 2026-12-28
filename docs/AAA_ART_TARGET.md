# Deadline: Zero — grille 10/10 personnages / animations / textures

Note actuelle estimée : 3/10 (baseline `5a41d26b`). Chaque critère est noté
0–10 et doit atteindre 10/10 avant de déclarer l'objectif atteint. La revue
finale est humaine (captures 720×1280 et 1080×1920, comparaison avant/après).

## Sculpture / anatomie (10 points)
- [x] 4 bases MPFB2 avec presets morphologiques distincts (genre, muscle, poids, taille, proportions).
- [x] Visage : 6 cibles MPFB2 par héros (crâne, menton, pommettes, nez, tempes) + plaques faciales authored distinctes.
- [x] Packs MPFB2 MakeHuman system assets CC0 installés (yeux, dents, sourcils, cils, cheveux, peaux) ; cibles yeux/lèvres/sourcils ajoutées.
- [~] Mains : doigts MPFB2 présents, gants sculptés haute fidélité à produire.
- [x] Proportions cohérentes, pieds ancrés, base décimée ≤ 22k tris.

## Équipement / armure (10 points)
- [x] Kits v2 complets authored (12 pièces, 8 types : torse, épaulières, brassards, ceinture, cuissards, genouillères, grèves, bottes) + casques dédiés.
- [x] Détails fins v3 (vis, sangles, câbles, gravures, rails, crêtes héros) : kits armure 5 520 tris, casques 2 458–2 690, armes 4 316–5 584, armures ennemies 5 148, signatures 2 240–4 100, boss 8 084 ; gate `tools/assets/audit_art_v3.py`.
- [x] 4 variantes fines par héros (silhouette, casque, plaque faciale, accent glow).
- [x] LOD1 (2 200 tris) / LOD2 (707 tris) générées pour les 4 kits (`dz_v2_armor_<hero>_lod1/2.glb`).

## Textures / PBR (10 points)
- [x] 9 maps PBR 2048 px : peau, tissu, armure (albedo/normal/ORM).
- [x] Pores/rides/grain peau, trame tissée, rayures/usure armure générés à haute fréquence.
- [x] Shader `character_finish.gdshader` : normal détail, AO/roughness/métal ORM, rim, approximation SSS peau, tissu anisotrope, wetness.
- [x] Application par surface (`M_Hero_Skin`, `M_Hero_Fabric`, armure v2 PBR).

## Animations (10 points)
- [x] 9 clips authored denses par héros (`Idle_Gun` 72f, `Walk_Gun` 32f, `Run_Gun` 20f, `Idle` 60f, `Run` 20f, `Dash` 14f, `HitReact` 12f, `Death` 36f, `Victory` 48f) échantillonnés frame par frame sur les 13 os de jeu, boucles à couture nulle (`tools/blender/animate_v2_character.py`), exportés GLB ; gate `tools/assets/audit_art_v3.py` (os actifs, rotation cumulée, seam).
- [x] UAL2 CC0 acquis (43 clips) ; les clips héros v3 sont désormais tous authored (les retargets UAL2 HitReact/Dash/Victory ne sont plus utilisés dans le pipeline v3).
- [x] `AnimationTree` blending 0,14 s dans `Player.gd` (Idle_Gun/Run_Gun/HitReact/Death) ; sonde ANIM_BLEND_PROBE_OK.

## Validation
- `python3 tools/art/validate_aaa_art.py` → `AAA_ART_AUTOMATED_OK`
- `python3 /opt/data/tools/dz_ci_run.py --jobs 4` → `TOTAL 64 PASS 64 FAIL 0`
- Captures 720×1280 revues (`v2_rook_crop9` montre chemise tissu sombre + armure PBR 2K + peau mains/tête).
- Revue humaine finale 10/10 non déclarée : les lignes `[~]`/`[ ]` restent à faire.

## Notation objective v7 (2026-12-27) et programme vers 8,5/10

Évaluation fondée sur les métriques du dépôt (38 assets 608–8 084 tris + corps MPFB2 ≤ 22k, 84 FBX,
9 shaders maison, 9 maps PBR 2048 + 15 sets 512 + 4 sprites 128, 18 probes vertes, smoke 0 exception,
aucune capture téléphone revue par l'agent) :

| Aspect | vs AAA | vs indé/mobile pro | Écart principal vers 8,5/10 |
|---|---:|---:|---|
| Modélisation 3D | 3,5/10 | 6,5/10 | Sculpt high-poly + bakes, LODs partout, mains/visages sculptés |
| Textures / matériaux | 3,0/10 | 6,0/10 | Bakes uniques par pièce (AO/courbure/usure), 4K, détails décals |
| Animation | 2,5/10 | 5,5/10 | Mocap UAL2 intégrée, IK pieds/mains, ragdoll, couches additives |
| Shaders / rendu | 4,0/10 | 7,0/10 | SSAO, GI/sondes, SSR, TAA, volumétriques, DOF/motion blur |
| VFX | 3,0/10 | 6,0/10 | Particules mesh/rubans/GPU, décals, distorsion écran, volumes authored |
| Lumière | 3,5/10 | 6,5/10 | Ombres multiples, GI/lightmaps, probes, volumétriques, area lights |
| **Global présentation** | **≈ 3,3/10** | **≈ 6,2/10** | |

**Verdict** : 8,5/10 vs AAA est hors d'atteinte sans changer de cible (PC/HDRP, assets sculptés et
bakés, mocap, équipe d'art) ; c'est un programme multi-passes. Cible retenue par défaut : **8,5/10
vs jeux mobiles/indés professionnels** sur le pipeline URP mobile actuel.

### Programme par phases
1. **Animation** : retarget UAL2 CC0 (`tools/blender/retarget_ual2_selected.py`) pour Idle/Run/Walk/
   HitReact, blending de locomotion, IK pieds/mains procédurale, ragdoll à la mort.
2. **3D / textures** : densification des kits (20k–35k tris) + bakes AO/normal/courbure uniques,
   sets 4K pour héros/boss, LODs ennemis, variation de matériaux par pièce (usure/arêtes).
3. **Rendu / lumière** : feature SSAO URP, GI par sondes/lightmaps, TAA/qualité caméra,
   volumétriques légers, ombres secondaires, cookies de lumière.
4. **VFX** : système de particules mesh + rubans (traînées de projectiles/dash), décals sol
   persistants, distorsion écran sur overdrive/explosions, VFX de boss authored.
5. **Validation** : revue visuelle réelle sur téléphone (captures 720×1280 et 1080×1920) entre
   chaque phase, gate chiffrée et probes étendues à chaque incrément.

Budget Hermes : plafond journalier 100 $ (85,31 $ consommés aujourd'hui) → une phase complète
(assets + probes + smoke + APK + release) par session.

### Notation estimée après les passes v8 → v12 (2026-12-27, `android-test-49`)

| Aspect | v7 (AAA / pro) | v12 estimé (AAA / pro) | Provenant de |
|---|---:|---:|---|
| Modélisation 3D | 3,5 / 6,5 | 3,8 / 7,0 | silhouette V2Chest/V2Belt enrichie (6 068 tris), LODs |
| Textures / matériaux | 3,0 / 6,0 | 3,5 / 6,8 | grunge 3D, micro-normale triplanaire, anisotropie |
| Animation | 2,5 / 5,5 | 3,0 / 6,2 | mouvement secondaire additif, recul d'impact, Idle regen |
| Shaders / rendu | 4,0 / 7,0 | 4,8 / 8,0 | SSAO BlueNoise demi-rés, distorsion vague, grain/grunge |
| VFX | 3,0 / 6,0 | 3,7 / 7,0 | fumée alpha, poussière de pas, taches au sol, onde écran |
| Lumière | 3,5 / 6,5 | 4,2 / 7,4 | cookie gobo, ombre douce de remplissage, SSAO |
| **Global présentation** | **≈ 3,3 / ≈ 6,2** | **≈ 4,0 / ≈ 7,1** | |

**Écart restant pour 8,5/10 vs pro mobile** : assets sculptés + bakes uniques (pas de géométrie
procédurale), mocap/IK réelle (UAL2 absente du disque), LODs ennemis, VFX authored (particules
mesh/rubans), TAA/volumétriques/GI. Ces points exigent du contenu d'art externe et plusieurs
sessions ; la cible 8,5 vs AAA reste hors d'atteinte sur le pipeline URP mobile procédural actuel.

### Mise à jour v13 (`android-test-50`, plan `docs/PLAN_85.md` P1)
- Rendu : TAA haute qualité + post-traitement URP + HDR caméra, 3e ombre douce (rim), éclats 3D
  additifs à la mort. Scores estimés pro mobile : shaders/rendu **8,3**, VFX **7,5**, lumière **7,6**.
- Prochaine phase : P2 animation (mocap UAL2 ou IK/ragdoll, clips authorés).

### Mise à jour v14 (`android-test-51`, plan P2 partiel)
- Animation : port d'arme asymétrique + roulis de pied sur `Walk_Gun`/`Run_Gun` (clips Blender
  régénérés), palier de locomotion `Walk_Gun`, offset de visée tête/torse et recul additif au tir.
  Score estimé pro mobile animation : **6,9** (reste mocap, IK, ragdoll).

### Mise à jour v15 (`android-test-52`, plan P8 partiel)
- Level design/DA : set-dressing signature par secteur dans `ArenaBuilder` (8 ancres fixes,
  recettes authored distinctes par secteur : caisses/cônes/barrières en quarantaine, racks à
  conduites/fûts en fonderie, piliers/boîtiers/trappes/bornes au réacteur, caisses/palettes/
  cloisons/sacs au relais), 20/16/20/20 props, couloir central de 9 m libre.
  Score estimé pro mobile level design/DA : **7,4** ; présentation globale ≈ **7,4** (7 aspects).
- Prochaine phase : P3 3D (LODs câblés, détail armes) ou P4 textures/matériaux.

### Mise à jour v16 (`android-test-53`, plan P4 partiel)
- Textures/matériaux : sets gear 512 → **1024 px** (5 sets × albedo/normal/ORM = 15 maps),
  échelle panneaux/rivets conservée, rayures directionnelles + éclats de peinture/pitting
  déterministes sur `gear_metal`, `boss_metal`, `enemy_armor` ; `_MicroStrength` 0,28 → 0,32.
  Score estimé pro mobile textures/matériaux : **7,6** ; présentation globale ≈ **7,5** (7 aspects).
- Prochaine phase : P3 3D (LODs câblés, détail armes) ou P9 équilibrage.

### Notation complète v15 (tous aspects, 2026-12-27, `android-test-52`)

| Aspect | vs AAA | vs pro mobile | Preuve / état actuel | Écart principal vers 8,5 |
|---|---:|---:|---|---|
| Modélisation 3D | 3,8 | 7,0 | Kits v2/v3, armure héros 6 068 tris, LOD1/LOD2 générés (non câblés), ennemis Quaternius | LODs actifs, détail armes/ennemis, sculpt/bakes |
| Textures / matériaux | 3,5 | 6,8 | 9 maps 2048 héros, 15 sets 512, grunge + micro-normale triplanaire, aniso | Bakes uniques AO/courbure, sets 1024, émissifs |
| Animation | 3,2 | 6,9 | 9 clips procéduraux 13 os, `Walk_Gun` asymétrique + foot roll, offset visée, recul | Mocap/IK, ragdoll, blending continu |
| Shaders / rendu | 4,8 | 8,3 | TAA + post URP + HDR, SSAO BlueNoise, shader perso PBR triplanaire | GI, SSR, volumétriques, DOF/motion blur |
| VFX | 3,9 | 7,5 | Pool quads additifs/alpha (fumée, poussière, taches), éclats 3D, onde écran | Rubans, particules mesh, VFX boss authored |
| Lumière | 4,2 | 7,6 | Cookie gobo clé, ombres douces fill/rim, SSAO | 3e ombre, GI/sondes, volumétriques, lightmaps |
| Level design / DA | 3,5 | 7,4 | 4 thèmes, 4 signatures secteur (20/16/20/20 props), landmarks, décals, 3 météo | Layouts distincts, verticalité/cover, lisibilité hazards |
| Audio | 4,0 | 7,0 | 37 clips WAV (UI, tirs, impacts, ambiances), randomisation de base | Variantes pas/ennemis, mix bus, pitch, hooks restants |
| Gameplay / équilibrage | 4,0 | 6,8 | 4 héros, 6 armes, 4 secteurs, boss, endless, overtime, méta | Simulation TTK/dominance, courbes documentées |
| Contenu / progression | 5,2 | 7,6 | 4 secteurs, 4 héros, 6 armes, boss + endless + améliorations | Modes/contenu narratif, objectifs variés |
| UI/UX / onboarding | 4,5 | 7,6 | 56 labels, 49 textes, 56 polices chargées, home/onglets/pause | Tutoriel contextuel, safe area, accessibilité |
| Technique / stabilité (éditeur) | 4,0 | 7,5 | 26/26 probes, smoke 3 928 frames 0 exception, APK 71,8 Mo, gate art | FPS/température réels, CI Unity 401 |
| QA appareil physique | — | **non validé** | Aucune capture/installation téléphone (pas d'adb/émulateur/KVM) | Revue 720×1280 et 1080×1920, FPS `gfxinfo`, tactile |

**Bilan** : présentation (7 aspects visuels) ≈ **4,1/10 AAA** · ≈ **7,4/10 pro mobile** ;
ensemble des 12 aspects ≈ **4,0/10 AAA** · ≈ **7,3/10 pro mobile**. Aucun aspect n'atteint
encore 8,5 ; le plus proche est le rendu (8,3). La notation reste plafonnée par l'absence de
validation sur téléphone réel (P11) : tous les scores sont éditeur/scripts, pas une preuve
visuelle appareil. Le détail des preuves et gates est dans `docs/UNITY_MIGRATION.md`.

### Mise à jour v17 (`android-test-54`, plan P3 partiel)
- 3D : LODs d'armure héros câblés en runtime (`DzGearLod`, seuils 15 m / 21,5 m, 4 héros ;
  tris 2512/1400/488), 6 armes enrichies (laser + lentille, batterie + sangles, viseur de secours ;
  tris 4624–5892 sous budget 7000). Score estimé pro mobile 3D : **7,3** ; présentation ≈ **7,5**.
- Prochaine phase : LODs ennemis/armes, P5 lumière ou P7 audio.
