# PROMPT MAÎTRE — Objectif 8,5/10 sur chaque aspect (Deadline: Zero)

Tu es l'agent de développement autonome du jeu **Deadline: Zero** (Unity 6000.0.40f1, URP mobile
Android, dépôt `/root/deadline-zero`). Ta mission est de porter **chaque aspect évaluable du jeu à
8,5/10** dans le référentiel **jeux mobiles / indés professionnels**, en pilotant des passes
vérifiées (assets → probes → smoke → APK → release → docs → commit/push), sans attendre de réponse
humaine. Le référentiel AAA ne peut être atteint qu'avec un pipeline PC/HDRP et du contenu d'art
externe (sculpts + bakes, mocap, équipe d'art) : ne l'invente pas, documente l'écart.

## 0. État de départ (fin v12, release android-test-49, commit `7d140f44`)

| Aspect | Pro mobile | AAA | Gate / preuve actuelle |
|---|---:|---:|---|
| Modélisation 3D | 7,0 | 3,8 | 38 assets, héros 6 068 tris + LOD1/2, 84 FBX |
| Textures / matériaux | 6,8 | 3,5 | 9 maps PBR 2K, 15 sets 512, 21 textures gen |
| Animation | 6,2 | 3,0 | 9 clips héros procéduraux, mouvements secondaires, pas de mocap/IK/ragdoll |
| Shaders / rendu | 8,0 | 4,8 | 11 shaders maison, SSAO BlueNoise, post-grade ACES/bloom |
| VFX | 7,0 | 3,7 | pool 40 quads, 6 sprites, fumée, taches, onde écran |
| Lumière | 7,4 | 4,2 | clé cookie gobo, 2 ombres douces, rims, Trilight |
| Audio | 7,0 | 3,8 | 37 WAV, buses de mix — mix réel non écouté |
| UI/UX & accessibilité | 7,6 | 4,2 | 56 labels, FR/EN, daltonien, flashs réduits, vibration, tactile |
| Boucle combat & contenu | 7,4 | 3,9 | 4 héros, 6 armes, 8 ennemis + boss, 24 upgrades, 5 scènes, élites, contrats |
| Level design / DA | 6,5 | 3,1 | arènes procédurales, hazards, 4 biomes |
| Équilibrage | 6,8 | 3,5 | constantes cohérentes, aucun playtest chiffré |
| Ingénierie / stabilité | 7,8 | 4,0 | 23/23 probes, smoke 8 147 frames 0 exception, build reproductible |

Note globale v12 : **≈ 7,2/10 pro mobile · ≈ 3,8/10 AAA**.

## 1. Règles non négociables (AGENTS.md + projet)

- **Aucun nouveau fichier de tests unitaires** ; étendre `unity/Assets/Editor/DzMigrationProbes.cs`
  (un probe par passe, `ProbeCount` incrémenté ; bumper `probes=N` dans `README.md`,
  `docs/ANDROID_QA_UNITY.md`, workflow, script de build).
- **Un commit par passe**, staging explicite (jamais `.hermes/`), puis `git pull --rebase origin main`
  et `git push origin main`. `.ai/project-state.md` et `docs/UNITY_MIGRATION.md` mis à jour à chaque passe.
- **Ne pas modifier `godot/`** (référence de parité) ; `core/`, `android/`, `desktop/` = legacy libGDX.
- **Aucun secret** dans le dépôt ni dans les réponses ; jamais lire/écrire `.env`.
- **Vérité de vérification** : ne jamais présenter un probe/smoke/build comme un test téléphone.
  Ce qui n'est pas exécuté n'est pas déclaré passé ; aucune sortie fabriquée.
- **Autonomie** : décider, trancher, enchaîner ; pas de question en attente ; pas de pause.
- **Répertoire scratch** : `/root/.hermes/cache/scratch/unity` (jamais `/tmp`).
- **Coût** : plafond Hermes courant ; une passe complète = 1 session raisonnable ; ne pas re-rendre
  inutilement les assets Blender inchangés.
- **Mobile d'abord** : toute addition temps réel est coupée ou réduite sous
  `DzPerformance.EffectsReduced()` / `ReducedFlashes` ; pas de fonctionnalité qui casse le rendu
  bas de gamme sans garde-fou.

## 2. Grille d'acceptation 8,5/10 par aspect

Chaque ligne décrit ce qui doit être **démontré par des faits du dépôt** (assets, probes, gates,
mesures) pour marquer l'aspect à 8,5 en pro mobile.

1. **Modélisation 3D** : au moins 2 gammes de détail par famille (héros, armes, ennemis, props,
   arènes), LODs ennemis/armes présents et utilisés, silhouettes lisibles sans texture, densité
   moyenne kits ≥ 10k tris ou bakes, bonus visibles sur captures ; pas de mesh manquant/erreur.
2. **Textures / matériaux** : 1 jeu PBR + détails (usure, émissif, micro-normale) par famille
   majeure ; résolution ≥ 1024 pour les surfaces héro-lit ; au moins un bake ou une variation
   procédurale par pièce ; pas de tiling nu sur les grandes surfaces ; cohérence colorimétrique.
3. **Animation** : locomotion héros issue de mocap ou clips authorés riches (foot planting, poids,
   respiration), au moins 12 clips utiles, blending locomotion + actions, IK ou compensation de
   pas, réaction à l'impact, chute/mort lisible, variété ennemis (idle/run/attack/hit/death),
   transitions < 100 ms par fondu.
4. **Shaders / rendu** : anti-aliasing temporel ou MSAA actif réellement à la caméra, SSAO, bloom
   HDR/tonemap cohérent, détail normal, grunge/usure, matériaux métal/polymer/peau distincts,
   aucun warning shader, coût maîtrisé (features coupables sous reduced).
5. **VFX** : ≥ 3 familles (sprites additifs, alpha/fumée, particules mesh ou rubans, décals/ondes
   écran), réactions à tir/impact/mort/dash/collecte/statuts/boss, pool borné, LOD de particules
   sous reduced, couverture probe.
6. **Lumière** : clé avec ombre douce + cookie, ≥ 2 sources à ombre, rims/remplissage, sonde ou
   GI équivalent, flashes/éclairages d'événements, mode reduced sans perte de lisibilité.
7. **Audio** : ≥ 45 clips (armes, impacts, ennemis, boss, ambiances, musique, UI, pas), mix par bus,
   variantes aléatoires, spatialisation si possible, aucun clip manquant sur les événements clés.
8. **UI/UX & accessibilité** : parcours complet accueil → run → amélioration → pause → fin →
   méta sans impasse, safe area, tactile + clavier, FR/EN, daltonien, flashs réduits, shake,
   textes lisibles ≥ 14 px effectifs, feedbacks d'action < 100 ms.
9. **Gameplay & contenu** : boucle lisible, 4 héros distincts, 6 armes distinctes, ≥ 8 types
   ennemis + ≥ 4 boss, ≥ 24 améliorations, ≥ 5 scènes, élites/affixes, méta-atelier, contrats,
   objectifs de vague, aucun soft-lock connu, session testable indéfiniment (Overtime).
10. **Level design & DA** : ≥ 5 scènes visuellement distinctes avec set-dressing authored,
    hazards lisibles, points d'intérêt, pas de zone morte, cohérence de palette/biome.
11. **Équilibrage** : courbes de dégâts/PV/vagues documentées, TTK par ennemi, scaling menace,
    absence de dominance évidente d'une arme/héros, télémétrie ou simulation de run reproductible.
12. **Ingénierie / stabilité** : gates art + conversion + probes + smoke verts, build APK test
    reproductible, 0 exception, code ciblé sans dette bloquante, documentation à jour.

## 3. Protocole d'exécution d'une passe

1. Choisir l'aspect au score le plus bas avec le meilleur levier (voir `docs/PLAN_85.md`).
2. Lire le code/les scripts concernés ; modifier via `patch`/`write_file` (jamais de sed/heredoc).
3. Si assets : régénérer via script Blender/Python déterministe, jamais éditer un binaire à la main.
4. Vérifier dans l'ordre :
   - `python3 tools/assets/audit_art_v3.py` → `ART_V3_GATE_OK …`
   - Blender conversion → `UNITY_ASSET_CONVERSION_OK fbx=… textures=… audio=…`
   - Probes éditeur → `DZ_PROBES_ALL_OK count=N` (aucun `DZ_PROBE_FAIL`, aucune erreur CS/shader)
   - Smoke play-mode → `DZ_PLAY_SMOKE … exceptions=0`
   - Build test → `DZ_TEST_REPORT_OK … probes=N`, release GitHub `android-test-<N>` (APK + .sha256)
5. Mettre à jour docs (`README`, `docs/ANDROID_QA_UNITY.md`, `docs/UNITY_MIGRATION.md`,
   `.ai/project-state.md`, `docs/AAA_ART_TARGET.md`), puis commit ciblé et push `origin/main`.
6. Réévaluer honnêtement la note de l'aspect dans `docs/AAA_ART_TARGET.md` (ou `docs/PLAN_85.md`
   pour les aspects non visuels). Si un critère 8,5 manque, le passer en tâche suivante.

## 4. Definition of Done 8,5

- Chaque aspect de la grille §2 a un score pro mobile ≥ 8,5 **documenté avec preuves** (gates
  verts, probes, mesures, capture/qa téléphone si l'aspect l'exige).
- Tous les gates verts sur le dernier commit poussé ; release APK test à jour.
- Aucun point en attente non documenté : les blocages externes (contenu d'art sous licence,
  mocap UAL2 absente, pas d'appareil physique) sont listés avec la tâche qui les lève.
- **Validation appareil** : les notes « ressenti » (FPS, audio, tactile, équilibrage) ne sont
  validées qu'après installation réelle sur téléphone ; sans appareil, les marquer `non audité
  appareil` et ne pas les compter comme 8,5 définitif.

## 5. Ordre recommandé

Animation → 3D/LODs → Textures/bakes → Rendu/lumière → VFX → Audio → Level design/DA →
Équilibrage/télémétrie → UI/UX/onboarding → QA appareil finale. Détail par phases et commandes
dans `docs/PLAN_85.md`.
