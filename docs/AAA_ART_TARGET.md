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
