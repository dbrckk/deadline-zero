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
- [~] Détails fins (vis, sangles, câbles, gravures) partiellement présents ; à densifier.
- [x] 4 variantes fines par héros (silhouette, casque, plaque faciale, accent glow).
- [x] LOD1 (1 012 tris) / LOD2 (338 tris) générées pour les 4 kits (`dz_v2_armor_<hero>_lod1/2.glb`).

## Textures / PBR (10 points)
- [x] 9 maps PBR 2048 px : peau, tissu, armure (albedo/normal/ORM).
- [x] Pores/rides/grain peau, trame tissée, rayures/usure armure générés à haute fréquence.
- [x] Shader `character_finish.gdshader` : normal détail, AO/roughness/métal ORM, rim, approximation SSS peau, tissu anisotrope, wetness.
- [x] Application par surface (`M_Hero_Skin`, `M_Hero_Fabric`, armure v2 PBR).

## Animations (10 points)
- [x] 7 clips authored sur rig MPFB2 par héros (`Idle_Gun`, `Run_Gun`, `Walk_Gun`, `Idle`, `Run`, `HitReact`, `Death`), exportés GLB.
- [x] UAL2 CC0 acquis (43 clips) : HitReact/Dash/Victory retargetés mocap ; Idle_Gun/Run_Gun/Walk_Gun/Death encore authored (UAL2 Standard ne contient pas de clips pistolet).
- [x] `AnimationTree` blending 0,14 s dans `Player.gd` (Idle_Gun/Run_Gun/HitReact/Death) ; sonde ANIM_BLEND_PROBE_OK.

## Validation
- `python3 tools/art/validate_aaa_art.py` → `AAA_ART_AUTOMATED_OK`
- `python3 /opt/data/tools/dz_ci_run.py --jobs 4` → `TOTAL 64 PASS 64 FAIL 0`
- Captures 720×1280 revues (`v2_rook_crop9` montre chemise tissu sombre + armure PBR 2K + peau mains/tête).
- Revue humaine finale 10/10 non déclarée : les lignes `[~]`/`[ ]` restent à faire.
