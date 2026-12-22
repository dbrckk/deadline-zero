# Sources 3D gratuites et création maison (Deadline: Zero)

Objectif : produire un look professionnel sans budget payant, avec des licences
compatibles avec un jeu Android commercial (CC0 prioritaire ; CC-BY accepté
uniquement avec attribution tracée dans `godot/assets/third_party/ASSET_SOURCES.md`).

## 1. Créer nos propres personnages : MPFB2 (MakeHuman) — recommandé

- **MPFB2** : générateur humain gratuit et open source pour Blender 4.2+,
  développé par la MakeHuman Community.
- **Code** : GPLv3 ; **assets intégrés** : CC0 1.0 ; les personnages générés
  peuvent être utilisés commercialement, y compris dans un jeu fermé.
- **Ce que ça produit** : corps humain paramétrique (âge, poids, muscles,
  morphologie), rig jeu (`game_engine`), poids de skin, matériaux peau/yeux de
  base ; on ajoute ensuite nos armures hard-surface et nos shaders.
- **Installation gratuite dans cet environnement** (déjà faite) :
  - dépôt source cloné dans `/opt/data/tools/mpfb2` (tag `v2.0.18`) ;
  - build de l'extension :
    ```bash
    export LD_LIBRARY_PATH=/opt/data/tools/blender/libs/usr/lib/x86_64-linux-gnu:/opt/data/tools/blender
    /opt/data/tools/blender/blender --command extension build \
      --source-dir /opt/data/tools/mpfb2/src/mpfb \
      --output-dir /opt/data/cache/scratch
    /opt/data/tools/blender/blender --command extension install-file -r user_default -e \
      /opt/data/cache/scratch/mpfb-2.0.18.zip
    ```
- **Génération d'un personnage de base** :
  ```bash
  cd /opt/data/projects/deadline-zero
  export LD_LIBRARY_PATH=/opt/data/tools/blender/libs/usr/lib/x86_64-linux-gnu:/opt/data/tools/blender
  /opt/data/tools/blender/blender -b -P tools/blender/generate_mpfb_character.py
  # Attendu : MPFB_CHARACTER_OK source=art_sources/characters_v2/survivor_rook.blend tris=21120 bones=53
  /opt/data/tools/blender/blender -b --factory-startup -P tools/blender/import_character_v2.py -- \
    --source art_sources/characters_v2/survivor_rook.blend \
    --output godot/assets/generated/actors/dz_rook_v2.glb --role survivor
  # Attendu : CHARACTER_V2_OK role=survivor tris=21120 bones=13
  ```
- Le script renomme les 13 os du rig `game_engine` vers les noms Quaternius
  (`Hips`, `Torso`, `Head`, `UpperArm.L/R`, `LowerArm.L/R`, `UpperLeg.L/R`,
  `LowerLeg.L/R`, `Foot.L/R`) pour rester compatible avec nos animations et
  nos armures `dz_bone`.
- **Packs d'assets MPFB optionnels** (gratuits) :
  - MakeHuman system assets :
    `https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html`
    (skins, yeux, dents, proxies) ;
  - autres packs : `https://static.makehumancommunity.org/assets/assetpacks/` ;
  - vérifier les licences CC0 / CC-BY de chaque pack avant import.

## 2. Modèles gratuits prêts à l'emploi (CC0 vérifiés)

| Source | Licence | Usage recommandé | Remarques |
| --- | --- | --- | --- |
| **Quaternius** (`quaternius.com`) | CC0 pour les packs historiques ; nouveaux packs sous licence Quaternius gratuite commerciale | Personnages de base **Universal Base Characters** (6 modèles riggés, ~13k tris, 20 coiffures, godot/unreal inclus), monstres, props | Téléchargement gratuit sur `quaternius.com/packs/...` ou `quaternius.itch.io` ; toujours vérifier la licence du pack téléchargé |
| **Kenney** (`kenney.nl`) | CC0 | Props, véhicules, kits UI/audio, personnages animés simples | Idéal pour prototypes et props ; style low-poly |
| **KayKit** (`kaylousberg.itch.io`) | CC0 (packs gratuits) | Personnages riggés, donjons, ville, 161 animations gratuites | Style stylisé ; vérifier la licence du pack |
| **Poly Haven** (`polyhaven.com`) | CC0 | Modèles scannés/photoréalistes, textures PBR, HDRI | Déjà utilisé pour nos PBR ; API publique |
| **ambientCG** (`ambientcg.com`) | CC0 | Textures PBR et quelques modèles | Déjà référencé dans `asset_manifest.json` |
| **Poly Pizza** (`poly.pizza`) | Par modèle : CC0 ou CC-BY | Modèles low-poly variés, API gratuite | Vérifier la licence modèle par modèle ; crédit si CC-BY |
| **OpenGameArt** (`opengameart.org`) | Par asset : CC0, CC-BY, CC-BY-SA, GPL | Variety communautaire | Éviter GPL/SA pour ne pas contaminer le jeu ; préférer CC0 |
| **Sketchfab** | Par modèle : CC0, CC-BY, parfois NC | Modèles détaillés | Compte requis ; **exclure NC**, tracer licence + auteur dans `ASSET_SOURCES.md` |

### Règles d'import dans le dépôt
1. Aucun asset sans licence vérifiée ; ajouter l'entrée correspondante dans
   `godot/assets/asset_manifest.json` et `godot/assets/third_party/ASSET_SOURCES.md`.
2. Respecter `docs/CHARACTER_V2_CONTRACT.md` (13 os, budgets 9k/14k/22k/30k
   tris, matériaux `M_*` partagés, textures ≤ 2K).
3. Valider avec le script de rôle :
   ```bash
   /opt/data/tools/blender/blender -b --factory-startup -P tools/blender/import_character_v2.py -- \
     --source <source.blend|.gltf|.glb> --output godot/assets/generated/... --role survivor
   ```
4. Ne jamais utiliser de primitives brutes comme substitut de personnage ; le
   fallback runtime reste les GLTF Quaternius actuels tant qu'un asset v2 n'est
   pas validé et activé.

## 3. État actuel dans le dépôt

- `art_sources/characters_v2/survivor_rook.blend` : base humaine générée
  gratuitement avec MPFB2 (`MPFB_CHARACTER_OK ... tris=21120 bones=53`).
- `godot/assets/generated/actors/dz_rook_v2.glb` : GLB validé
  (`CHARACTER_V2_OK role=survivor tris=21120 bones=13`), chargé en priorité par
  `DZAssetLibrary.survivor_v2("rook")` ; le jeu conserve le fallback Quaternius
  tant que l'activation runtime/animations n'est pas validée visuellement.
- - Animations : `tools/blender/retarget_v2_animations.py` copie les 20 actions
  Quaternius (`Idle_Gun`, `Run_Gun`, `HitReact`, etc.) sur le rig v2 ; le GLB
  exporte 20 clips et `Player.gd` active v2 pour Rook avec garde-fou anti-T-pose.
- Variations : `generate_mpfb_character.py -- --hero <rook|vesper|anvil|wraith>`
  applique des presets morphologiques (genre, muscle, poids, taille, proportions)
  et produit 4 bases distinctes.
- Textures : `tools/textures/generate_character_textures.py` génère les maps PBR
  peau (1024) et tissu (512), appliquées via `character_finish.gdshader`.
- Armures v2 : `build_v2_armor.py` et `build_v2_headgear.py` créent les kits
  complets dans l'espace MPFB2 (torse, épaulières, brassards, jambières, bottes,
  casque) ; `animate_v2_character.py` remplace le retarget Quaternius par des
  clips authored sur le rig MPFB2 (`Idle_Gun`, `Run_Gun`, `HitReact`, `Death`).
