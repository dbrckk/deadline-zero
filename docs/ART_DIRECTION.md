# Direction artistique — DEADLINE ZERO

Document de référence pour toutes les passes 3D, textures, shaders, lumière, VFX et audio.
Un rendu réel 720×1280 est la seule preuve d'acceptation ; un test source vert ne suffit pas.

## Style

Industriel horrifique ancré, nuit humide, machines utilisées. Référence mentale : aliénation
industrielle et survie sci-fi des années 80–90. Pas de dessin animé, pas de néon cyberpunk
générique. Chaque surface raconte un usage : poussière dans les creux, peinture écaillée sur
les arêtes, rouille sous les boulons, suie au-dessus des cheminées, flaques dans les creux.

## Règles de matière

1. **Aucun aplat** : chaque grande surface combine albedo + normal + roughness/AO/métal, ou un
   shader de détail multi-échelle. Les couleurs unies opaques sont réservées aux petites pièces
   usinées et aux lentilles émissives.
2. **Valeurs** : albedo métal sombre `0.03–0.14`, métal peint `0.10–0.22`, accent peint
   `0.25–0.50` ; jamais de surface opaque au-dessus de `0.72` de luminance. Pas de noir `#000`.
3. **Rugosité variée** : métal brossé `0.28–0.45`, peinture usée `0.50–0.72`, béton/caoutchouc
   `0.78–0.95`, flaque `0.06–0.18`. Les arêtes métalliques accrochent la lumière.
4. **Émission focalisée** : une seule zone émissive principale par objet (lentille, gueule de
   four, noyau, visière, bobine), énergie `1.4–2.6` en jeu, seuil de bloom ≥ `1.0`.
5. **Détail construit** : boulons, brides, soudures, câbles, grilles, charnières, joints,
   rivets, tuyaux, pattes de fixation, panneaux découpés. Aucun cylindre nu à bouts plats.
6. **Ancrage** : base élargie + boulonnerie + ombre de contact ; rien ne flotte, ne coupe le sol
   ou ne traverse un mur.

## Palettes et lumière par secteur

Valeurs de référence dans `godot/scripts/VisualTheme.gd`.

| Secteur | Ambiance | Clé | Remplissage | Rim L/R | Accent UI | Sol centre / périphérie | Brouillard |
|---|---|---|---|---|---|---|---|
| `quarantine_yard` | nuit froide bleu-vert, béton humide, sodium ambre | `#B9D9F2` 1.25 | `#2E7FA8` 0.95 | `#FF9A3C` / `#4FC3E8` 2.4 | `#2FD1FF` | `#141C22` / `#0A1016` | `#18303A` 0.0085 |
| `cinder_foundry` | chaleur basse, suie, fonte orange sur acier noir | `#FFD2A6` 1.35 | `#8A3A18` 1.15 | `#FF6A22` / `#FF3D1C` 3.0 | `#FF8F29` | `#1E1611` / `#24100A` | `#2A160E` 0.012 |
| `reactor_core` | vert malade, profondeur humide, contraste magenta/violet | `#B8FFE0` 1.15 | `#1F7A58` 1.10 | `#53FFA8` / `#FF4FCB` 2.6 | `#4DFFB0` | `#0E1E16` / `#0C2418` | `#102A20` 0.014 |
| `drowned_relay` | nuit indigo, pluie fine, acier trempé, cyan pâle | `#B9C9FF` 1.20 | `#3048A8` 1.05 | `#8C7BFF` / `#7DE8FF` 2.7 | `#8494FF` | `#141930` / `#0B0F24` | `#121A3A` 0.015 |

Réglages communs : Filmic, exposition 1.0, contraste 1.06, saturation 1.04, glow intensité 0.52,
strength 0.90, bloom 0.06, seuil 1.0, additif. Plafond lumières dynamiques : 8.

## Règles audio

Chaque son est construit en couches : transient + corps + texture + queue, puis mixé/masterisé
(EQ, compression, saturation douce, stéréo, limiteur). Aucun clip au-dessus de -1 dBFS.
Musique : -16 LUFS intégré, true peak ≤ -1 dBTP, deux couches calées au sample. SFX mono 48 kHz
16 bits. Les tirs varient en pitch (±3 %) et en voix round-robin (≥ 3). Les instruments mélodiques
viennent d'un soundfont échantillonné (GeneralUser GS) et/ou de sources CC0, jamais d'oscillateurs
nus.

## Budgets et nommage

- Ennemi standard ≤ 9 000 tris, élite ≤ 14 000, boss ≤ 30 000, survivant ≤ 22 000, prop
  environnement ≤ 12 000, hero prop ≤ 32 000.
- Textures accessoires ≤ 1k, sol/héros/boss ≤ 2k. Matériaux nommés `M_<Finish>` dans les GLB,
  mappés vers un cache partagé dans `DZAssetLibrary`.
- Hooks de nœuds : `*Glow*`, `VentGrate`, `VentCore`, `MuzzleSocket`, nœuds signature.

## Anti-exemples (refusés en revue)

- Boîte/cylindre/sphère/tore nus visibles en jeu.
- Aplat plastique sans variation de rugosité, noir plat, couleur opaque > 0.72.
- Bloom qui blanchit un texte ou mange une silhouette.
- Prop flottant, traversant le sol ou coupé par le cadrage.
- Son sinusoïdal nu, boucle de 12 s répétée sans arrangement, niveaux sans headroom.
