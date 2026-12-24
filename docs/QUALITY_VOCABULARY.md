# Vocabulaire qualité — DEADLINE ZERO

Document de travail pour toutes les passes 3D, textures, shaders, lumière, gameplay et game feel.
Chaque revue doit nommer les défauts et les réussites avec ces termes, puis vérifier le résultat
sur un rendu réel 720×1280 (pas seulement sur un test source).

## 1. Forme & éléments 3D

- **Silhouette lisible** : le sujet se reconnaît en moins d’une seconde à la distance de jeu, même
  sans couleur. Un ennemi, un boss, une arme ou un prop doit avoir une forme dominante unique.
- **Masse / contre-forme** : grandes masses d’abord, détails ensuite ; une forme secondaire doit
  casser ou équilibrer la masse principale (épaulette, canon, ventilation, pylône).
- **Ancrage** : tout élément a une base, un contact ou une ombre de contact crédible. Rien ne
  flotte, ne traverse le sol ou ne paraît posé « devant » la scène.
- **Lecture à 6 m** : détail utile à l’écran de jeu, pas seulement en gros plan. Si un détail
  disparaît à 360×640, il n’est pas prioritaire.
- **Landmark de secteur** : un élément vertical ou lumineux identifiable par manche (cheminée,
  colonne, pylône, réacteur) qui donne une direction et une identité sans gêner la lecture du combat.
- **Diorama de camp** : le briefing montre le vrai survivant 3D équipé (kit de héros + arme) dans
  un `SubViewport` de 160 px, sur un plateau métallique propre à deux niveaux, anneau d’accent,
  ombre de contact, key light + rim light teintés par le secteur, sans shadow map ni nouvelle
  passe de rendu ; léger balayage 3/4 pour lire kit et arme, mise à jour au changement de
  héros/arme/niveau et à la sélection de secteur.
- **Accent focal** : une seule zone saturée/lumineuse par objet (lentille, bouche, joint, noyau) ;
  le reste sert de valeur sombre ou neutre.
- **Budget mobile** : pas de nouveau matériau par instance, pas de shadow-caster inutile, pas de
  particules ou lumières ajoutées sans plafond explicite.
- **Kit de héros** : un accessoire porté (dos/épaules) qui donne une silhouette propre au
  survivant indépendamment de la couleur — mât unique, ailette asymétrique, réservoirs bas ou
  lames en V — monté sur une embase lisible, à l’écart du crâne, avec émission secondaire.

## 2. Textures & matériaux

- **Micro-variation** : bruit fin, grain, taches ou rainures qui empêchent une surface de lire comme
  un aplat plastique.
- **Usure dirigée** : salissure et éclats placés selon un usage (bas des murs, arêtes de métal,
  zones de passage), jamais un bruit uniforme sans intention.
- **Échelle de rugosité** : contraste entre zones mates et zones légèrement polies ; la lumière doit
  accrocher une arête ou une flaque, pas tout le panneau.
- **Contraste de valeur** : regrouper les détails sombres, garder une valeur claire ou un accent
  pour la lecture ; éviter le « gris partout ».
- **Matériau partagé** : même aspect = même ressource et même shader ; les variantes passent par
  des paramètres/uniformes ou des clés de cache, jamais par une copie par prop.
- **PBR cohérent** : albedo, normal, roughness/métallic et AO racontent la même matière ; pas de
  métal brillant sans reflet ni de tissu mat avec un pic spéculaire dur.

## 3. Shaders & lumière

- **Clé froide** : une directionnelle principale légèrement froide, avec une ombre lisible mais
  bornée ; elle sculpte les volumes.
- **Remplissage** : lumière ambiante ou omni douce qui décolle les acteurs du sol sans laver les
  noirs.
- **Rim de secteur** : lumière de contour colorée par la manche ; elle donne l’identité sans
  remplacer la clé.
- **Accent de secteur (`ui_accent`)** : couleur unique par manche, déclinée dans le HUD, les cartes
  du camp, le briefing, les bordures et les rappels au sol.
- **Brouillard de profondeur** : brume légère qui sépare le premier plan de la périphérie et
  soutient l’ambiance ; jamais un voile qui baisse le contraste des combattants.
- **Bloom maîtrisé** : halo court sur les émissions fortes, seuil haut, intensité basse ; le bloom
  ne doit ni blanchir les textes ni manger les silhouettes.
- **Pool de lumière** : tache additive au sol, sans ombre, pour situer une source ou une zone
  dangereuse.
- **Noir utile** : les zones sombres gardent une variation et une texture ; un noir plat est un
  défaut, sauf pour une découpe volontaire.
- **Lisibilité projectile** : le projectile et sa traînée se distinguent du sol, des ennemis et des
  autres projectiles à la vitesse de jeu.

## 4. Gameplay

- **Boucle courte** : 20–40 secondes de combat lisible, puis une récompense ou une montée de
  pression ; une manche complète doit avoir un début, une escalade et un boss.
- **Télégraphe** : toute attaque dangereuse annonce sa zone et son timing avant l’impact ; la
  géométrie de la zone reste fixe après le lancement pour qu’un déplacement latéral soit juste.
- **Zone dangereuse télégraphiée** : un danger environnemental montre d’abord sa zone exacte
  (anneau + couronne de tirets clairs tournants + disque) pendant au moins 1,2 s, puis éclate
  brièvement avec une colonne bornée ; couleur et forme la distinguent du décor passif.
- **Récompense lisible** : le joueur voit immédiatement ce qu’il a gagné (XP, scrap, choix
  d’amélioration, déblocage) et pourquoi cela compte.
- **Pickup lisible** : un objet ramassable a une forme, une couleur et un halo qui disent sa
  fonction en moins d’une seconde ; il glisse vers le joueur quand il est proche et ne se
  consume pas à pleine santé.
- **Choix significatif** : trois options distinctes en famille et en effet, avec un coût ou un
  arbitrage ; pas trois variantes du même chiffre.
- **Montée de pression** : densité, vitesse, élites et palette évoluent avec le temps ; les
  nouvelles menaces sont introduites avant d’être combinées.
- **Roster lisible** : chaque archétype a un comportement, une couleur et une silhouette
  reconnaissables ; le joueur peut anticiper sans lire l’interface.
- **Objectif de manche** : survivre jusqu’au boss, le tuer, sécuriser le secteur ; l’objectif et
  le temps restant sont compréhensibles depuis le camp et le HUD.
- **Palier de menace lisible** : le HUD nomme la phase courante (`THREAT PHASE 05 // EXTINCTION`)
  et bascule en `BOSS CONTACT // <nom>` quand le boss arrive ; le pulse de changement de phase
  signale l’escalade sans voler le focus du combat.
- **Renfort de phase** : chaque transition de boss (II, III) ajoute une petite escouade propre au
  secteur (coureurs, chargeurs, harriers, régénérateurs), plafonnée par le budget d’ennemis et
  annoncée par le burst de phase ; jamais un mur d’adds sans signal.
- **Surge de secteur** : avant le boss, une escouade de trois archétypes signature du trait de
  manche (28 s puis toutes les 46 s) entre par les bords, plafonnée par `max_enemies` ; le bandeau
  annonce `SECTOR SURGE // <trait>` + `SURGE INBOUND // PRIORITY PACK` pendant 2,4 s avec corne
  montante dédiée (`ui_surge.wav`) et micro-kick. Une vague thématique annoncée, jamais un spawn silencieux.
- **Beat de victoire** : à la mort du boss, le combat se fige 1,05 s avant l’écran de résultat ;
  le bandeau passe en `THREAT NEUTRALIZED // PRESSURE DROPPING` / `PRESSURE RELIEF`, la musique
  redescend, la caméra s’incline brièvement vers le point de mort pour laisser jouer burst et
  dissolution, puis la modale de résultat arrive. Jamais de résultat qui coupe l’impact final.
- **Maîtrise d’arme** : au niveau maximal, l’arme gagne un nom de maîtrise, un bonus
  comportemental clair (percement, pellet, chaîne, gel, blast) affiché au camp et un accent
  émissif renforcé en jeu ; ce n’est pas un simple +chiffre.
- **Record de manche** : le camp persiste le meilleur résultat par secteur (clear le plus
  rapide, sinon run avec le plus de kills) et l’affiche sur la carte (`BEST CLEAR 01:35 · 44 KILLS`) ;
  un nouveau record allume une ligne `NEW BEST` ambre agrandie sur le résultat. Un run sans
  kill ni victoire ne crée pas de record et une défaite n’efface jamais un clear.
- **Déblocage de secteur** : au premier clear, le résultat ajoute une ligne cyan
  `NEXT SECTOR UNLOCKED // <titre>` sous le record, sans remplacer la récompense ; le clear du
  dernier secteur affiche `CAMPAIGN COMPLETE // ALL SECTORS SECURED` en vert menthe.

## 5. Game feel

- **Hit-stop** : gel de quelques centièmes de seconde à l’impact, proportionnel à la force du coup ;
  jamais sur les tirs sans impact.
- **Recul d’arme** : translation/rotation courte et retour amorti, propre à chaque arme ; le canon
  arrière ne traverse pas le corps.
- **Flash de bouche** : éclair court, directionnel, avec taille et teinte propres au protocole ;
  option « flash réduit » respectée.
- **Impact confirm** : anneau, cœur, éclat billboard et étincelles partagent la teinte de l’arme et
  la position exacte du contact ; le kill ajoute une burst plus large.
- **Chaîne de kills** : retour bref et cumulatif quand les éliminations s’enchaînent
  (`KILL CHAIN xN`), avec un pulse plus fort aux paliers ; il récompense le rythme sans bloquer
  l’écran ni demander une lecture précise.
- **Contraste de mouvement** : accélération lissée, inclinaison légère, look-ahead de caméra borné,
  kick de caméra désactivable ; le mouvement doit être lisible, pas tremblant.
- **Dash directionnel** : une ruée courte avec i-frames brèves, cooldown lisible par un anneau
  extérieur, burst au sol et 2–3 traînées parallèles placées derrière l’axe du mouvement ;
  déclenchée par double-tap dans la zone de déplacement (ou Espace), jamais par un drag normal.
- **Audio / vibration** : chaque événement important a un signal sonore court et un retour haptique
  optionnel ; jamais un son continu qui masque les menaces. **Cue dédié** : un dash et un soin
  ont leur propre timbre (whoosh descendant, chime montant), pas un cue de XP réutilisé.
- **Cue de danger** : un télégraphe environnemental a son propre son d’alerte (double bip court)
  et un impact distinct (grondement grave), positionnel et borné ; un palier de chaîne a son
  ping dédié, et une corne montante pour la surge de secteur. Jamais un cue d’XP réutilisé pour un danger.
- **Feedback négatif** : dégâts reçus = vignette brève, secousse proportionnelle, jauge de vie
  immédiatement lisible ; pas de clignotement agressif quand « flash réduit » est actif.

## 6. Anti-vocabulaire (à refuser en revue)

- Aplat plastique sans variation de rugosité.
- Prop ou accessoire flottant, traversant le corps ou coupé par le cadrage de jeu.
- Bloom qui blanchit une surface ou un texte ; émission saturée sans forme lisible.
- Objet ajouté sans intention de silhouette, de valeur ou de lecture.
- Nouvelle lumière/particule sans budget ou sans test de rendu.
- Choix d’amélioration qui ne change pas le comportement ou ne se voit pas.
- HUD surchargé qui masque la zone de combat ou dépasse 720 px de large.
- Régression silencieuse : test source vert mais capture réelle illisible.

## 7. Checklist de revue

1. `git diff` : périmètre court, aucun fichier généré ajouté.
2. Import Godot : `Godot --headless --path godot --editor --quit`.
3. Tests ciblés puis suite complète : `python3 /opt/data/tools/dz_ci_run.py --jobs 4`.
4. Sondes jetables dans `/opt/data/cache/scratch/` si le comportement n’est pas couvert ; aucun
   nouveau fichier de test unitaire dans le dépôt.
5. Rendu réel 720×1280 via `/opt/data/tools/xrun.sh` ; inspection visuelle de l’image (pas
   seulement des métriques).
6. Vérifier au moins un cas calme, un cas de pression, un boss et un écran de camp.
7. Mettre à jour `.ai/project-state.md` / `.ai/session-state.json` si l’état change.

## 8. Emploi actuel

- [x] Accents de secteur `ui_accent` : camp, HUD, barre d’XP, bordure de briefing.
- [x] Teintes de sol par secteur : centre et périphérie du shader de sol.
- [x] Bloom bas et seuil haut pour les émissions de combat.
- [x] Chaîne de kills HUD avec pulse aux paliers (`KILL CHAIN xN`).
- [x] Quatre améliorations de manche utilitaires : armure, régénération, gain d’XP, aimant.
- [x] Pools de lumière et lampes périphériques teintés par l'accent de manche (cyan, ambre, vert).
- [x] Ennemis Reactor Core décalés vers magenta/violet avec rim renforcé pour éviter le vert-sur-vert.
- [x] Accents d'armure et émission d'arête du survivant renforcés pour la silhouette.
- [x] Medkit 3D partagé (croix émissive, halo, caisse PBR) lâché par les gros ennemis quand le survivant est blessé, avec soin +22 HP, toast HUD et flash vert de la barre de vie.
- [x] Sous-titre de phase dans le bandeau de manche (`THREAT PHASE 0N // …`, `BOSS CONTACT // …`) avec pulse au changement et teinte d'accent de secteur.
- [x] Dash directionnel : double-tap gauche ou Espace, 3,3 m, 0,24 s d'invulnérabilité, cooldown 2,2 s, anneau prêt + burst + trois traînées orientées, aide de contrôle mise à jour.
- [x] Quatre kits de héros montés : mât Rook, ailette unique Vesper, doubles réservoirs Anvil, lames en V Wraith — ancrage visible, tête dégagée, accent parcimonieux.
- [x] Landmarks de secteur : quatre fours à cheminées texturés PBR pour Cinder Foundry, quatre spires à anneaux + globe pour Reactor Core, placés sur les flancs hors couloir central, matériaux partagés, émissions pulsées et sans shadow-caster.
- [x] Renforts de phase de boss par secteur : 1 add en phase II, 2 en phase III, archétypes propres à la manche, limités par `max_enemies`.
- [x] Maîtrise d'arme au niveau 5 : Vanguard Apex (percement), Scatter Storm (pellet), Rail Lance (percement+vitesse), Inferno Core (brûlure+blast), Cryo Shatter (gel), Arc Tempest (chaîne+dégâts), affichée sur les cartes du camp et dans le briefing.
- [x] Cues audio dédiés `ui_dash.wav` (whoosh descendant) et `ui_medkit.wav` (chime montant), pack original généré porté à 19 WAV.
- [x] Vents de secteur télégraphiés : `SlagVent` (Cinder, braise), `CoolantVent` (Reactor, menthe) et `BrineVent` (Drowned Relay, bleu pâle) — 4 par manche avancée, cycle 6,4 s décalé, alerte 1,25 s avec anneau + 8 tirets tournants, éruption 0,32 s, rayon 1,7 m, dégâts 12×difficulté, désactivés en fin de manche.
- [x] Quatrième secteur Drowned Relay : palette indigo/bleu nuit, quatre `TideRelayTower` PBR (`factory_wall`) avec mât, antenne/disque, balises et aiguille lumineuse ; ennemis non-boss cobalt/violet séparés du sol ; boss `ABYSSAL WARDEN` (échelle 1,90, ailerons + orbes, aura indigo, 3e onde de choc en phase III, 1 harrier puis elite+harrier en renfort) ; 4 cartes de manche au camp sans troncature.
- [x] Records persistants par secteur (`best_runs`) : clear le plus rapide ou run avec plus de kills, assainissement des sauvegardes, ligne `BEST …` sur les 4 cartes du camp, ligne `NEW BEST` ambre agrandie sur le résultat, défaite sans kill ignorée.
- [x] Cues de danger/chaîne : `ui_hazard_warning.wav` (double bip), `ui_hazard_blast.wav` (grondement grave), `ui_chain.wav` (ping métallique de palier) ; pack porté à 22 WAV, routés en 3D pour les vents et en UI pour la chaîne.
- [x] Quatre améliorations de mobilité/survie : `SERVO SPRINT` (cooldown dash -15 %), `SALVAGE SIPHON` (+1 PV par kill), `TRAUMA KIT` (medkits +30 %), `SHOCKWAVE DRIVE` (blast étourdissant en fin de dash, 16 dégâts + 0,55 s) — 20 entrées au catalogue, glyphes et couleurs propres vérifiés à 720×1280.
- [x] Landmarks Quarantine Yard : quatre `QuarantineCheckpoint` PBR (`factory_wall`) avec bunker blindé, bande de danger ambre, mât, deux projecteurs cyan + deux balises de toit et pointe de signal ; HUD/noms hors compteurs du test d'environnement, aucun shadow-caster, matériaux partagés.
- [x] Surges de secteur : 28 s puis toutes les 46 s avant le boss, 3 ennemis signature par manche (`runner/charger/harrier`, `charger/charger/brute`, `regenerator/regenerator/harrier`, `elite/harrier/charger`), bandeau `SECTOR SURGE // <trait>` + sous-titre `SURGE INBOUND // PRIORITY PACK` 2,4 s, corne montante dédiée `ui_surge.wav` (pack 34 WAV) et micro-kick, plafond `max_enemies` respecté.
- [x] Déblocage de secteur sur le résultat : `NEXT SECTOR UNLOCKED // CINDER FOUNDRY`, `REACTOR CORE`, `DROWNED RELAY`, puis `CAMPAIGN COMPLETE // ALL SECTORS SECURED` ; ligne cyan/menthe 15 px coexistante avec `NEW BEST` ambre sans chevauchement.
- [x] Diorama de camp : cadre 160×160 PBR-adjacent (plateau 2 niveaux, contact shadow, anneau fin, key/rim lights secteur), vrai `DZPlayer` configuré (kit + arme + maîtrise), balayage 3/4, mise à jour au changement de loadout/stage ; aucun shadow-caster dans le SubViewport.
- [x] Beat de victoire : 1,05 s de combat figé après la mort du boss (joueur/ennemis/projectiles/dangers), bandeau `THREAT NEUTRALIZED // PRESSURE DROPPING` + `PRESSURE RELIEF`, relief timer ≥ 1,95 s, focus caméra doux (0,56 vers le point de mort, FOV +3,4°), HUD mis à jour, puis résultat/déblocage/record ; `current_boss` libéré géré proprement.


## 9. Forme primitive interdite
Un mesh visible en jeu ne peut pas être un BoxMesh/CylinderMesh/SphereMesh/TorusMesh/CapsuleMesh/PlaneMesh/QuadMesh nu.
Les primitives sont réservées aux particules, décalques de VFX au sol, HUD et hitboxes invisibles.
Un asset travaillé = silhouette + biseaux + panneaux + fixations + matière PBR + accent émissif unique.

## 10. Mix audio
Chaque son a transient + corps + texture + queue. Aucun clip au-dessus de -1 dBFS.
Musique : -16 LUFS intégré, deux couches calées au sample. SFX : mono, 48 kHz, 16 bits.
Les bruits de tir varient en pitch (±3 %) et en voix (round-robin ≥ 3).


## 11. Pass amélioration globale (2026-12-20)
- [x] Camp densifié : diorama 208 px, ligne `SECTORS x/4 · BEST CLEAR mm:ss · TOTAL KILLS n`, panneau de briefing extensible avec rappel de contrôle, bouton `SETTINGS` ouvrant les réglages audio/confort persistants (`DZGameSettings`), fond animé par shader `home_backdrop.gdshader` teinté par le secteur.
- [x] Ambiance de camp : boucle d'ambiance 24 s du secteur sélectionné (`CampAmbience`, bus SFX à -14 dB) + clic UI sur onglets/cartes/upgrade/déploiement (`CampUiPlayer`, bus UI).
- [x] Lisibilité pause/camp : bouton réglages compact en engrenage, CTA `DEPLOY` accentué, numérotation `01–04` des secteurs et résumé de build courant (arme + améliorations empilées) affiché dans le panneau pause.
- [x] Sortie de manche : bouton `ABANDON RUN` dans la pause avec confirmation par second tap, retour au camp sans récompense.
- [x] Codex de camp : quatrième onglet `CODEX` listant les trois évolutions (prérequis dérivés du catalogue + effet) et les six maîtrises d'arme au niveau 5, avec note de forge et CTA `DEPLOY` conservé.
- [x] Évolutions de build : recettes à deux améliorations maxées — `storm_cyclone` (`multishot` 2 + `pierce` 3 → +2 percement, +30 % dégâts, +15 % vitesse projectile), `absolute_zero` (`incendiary` 2 + `cryo` 2 → brûlure +20 %, ralentissement +10 %, durée +0,6 s, éclats +15 %/rayon +0,4 m), `arc_breaker` (`shock_dash` 2 + `dash_servo` 3 → blast dash +24 dégâts, +0,4 s d'étourdissement, cooldown ×0,80). Poids de tirage prioritaire dès que les prérequis sont réunis, une seule application, famille HUD `EVOLUTION`.
- [x] Grade de secteur dérivé du record : `S` si clear ≤ `boss_at + 60 s`, `A` si ≤ `boss_at + 180 s`, `B` sinon ; affiché sur la carte du camp (`CLEARED · RANK x`) et sur le résumé de résultat (`• RANK x`), sans changement de schéma de sauvegarde.
- [x] Enchaînement direct : bouton `DEPLOY NEXT` dans le résultat uniquement après un premier clear (hors `CAMPAIGN COMPLETE`), qui sauvegarde le secteur suivant et relance `Main.tscn` via `DZRunSession.begin()`.
- [x] Annonces de rythme : `BOSS INBOUND // PREPARE` dans les 30 s avant l'apparition du boss, `SURGE INBOUND // PREPARE` dans les 8 s avant une surge, sans pulsation par seconde.
- [x] Nettoyage : suppression des constructeurs primitifs morts de `Main.gd` (panneaux de sol, pylônes, seams, lanes, beacons, anciens landmarks) ; `Main.gd` passe d'environ 2 480 à 1 872 lignes.
- [x] Atelier de camp (WORKSHOP) : trois améliorations permanentes achetables au scrap — `BULWARK PLATING` (+8 PV max par rang), `MATCH-GRADE BALLISTICS` (+4 % dégâts arme par rang), `SALVAGE PROTOCOL` (+10 % scrap de manche par rang), 3 rangs chacune (120/240/360 scrap), sauvegarde `workshop_levels` assainie, application au joueur via `DZRunSession.workshop_levels`, attribution de scrap dans `DZMetaProgression.grant_run`, onglet dédié avec cartes de rang et retour de statut.

- [x] Overdrive de chaîne : à partir de 5 kills enchaînés, cadence ×0,84 et dégâts ×1,12 tant que la chaîne tient ; libellé HUD `OVERDRIVE xN` ambre/rouge, marqueur joueur or (priorité pression de mêlée conservée).
- [x] Brute : ground pound télégraphié (anneau 1,52 m, windup 0,74 s, dégâts contact ×1,0) suivi d'une récupération de 0,95 s sans déplacement.
- [x] HUD boss : ghost bar de dégâts (0,14 s de retard puis 0,42 s de convergence) et repères de phase à 65 % / 30 %.
- [x] Sol : sceau de confinement procédural central (anneaux fins, 6 rayons, arcs de portes) sans mesh ni draw call supplémentaire.
- [x] État critique : vignette rouge respirante sous 30 % de PV, désactivée en mode reduced flashes ; le panneau HUD `CRITICAL INTEGRITY` reste la source d'alerte.

- [x] Dégâts directionnels : la source est transmise par les mêlées, charges, projectiles, hazards et slams (option `source_position` sur `take_damage`) ; un arc rouge à contour sombre et cœur clair apparaît du côté de l'attaquant, s'estompe en 0,5 s, respecte `reduced_flashes` et se vide à la fin de la run.
- [x] Évolution : bannière centrée `EVOLUTION ONLINE // <nom>` avec le détail des effets pendant 1,6 s, son `level_up` dédié, masquée si le choix d'amélioration se rouvre ou au game over.

- [x] Maîtrise de héros : atteindre le niveau 5 débloque une maîtrise nommée et un bonus réel appliqué au chargement — ROOK `FIELD COMMAND` (cadence +10 %, +20 PV max), VESPER `OVERCLOCKED TRIGGER` (cadence +8 %, vitesse projectile +12 %), ANVIL `SIEGE PLATFORM` (+14 % dégâts, +15 PV max), WRAITH `PHANTOM STEP` (recharge dash -25 %, vitesse +8 %) ; la carte camp affiche `MASTERED` avec PV/vitesse effectifs, le briefing la ligne `HERO MASTERY`, et l'accent du survivant se dore légèrement.

- [x] Reroll d'amélioration : chaque run accorde un reroll unique (`REROLL // 1 LEFT` dans le panneau de choix) ; il retire les 3 cartes courantes sans consommer le niveau, en tire 3 nouvelles (jamais la même combinaison), se désactive à 0 (`NONE LEFT`) et se réinitialise au run suivant ; le choix reste en pause.

- [x] `SECOND WIND` (épique, 1 stack) : survit à un coup létal, restaure 38 % des PV, accorde 1,25 s d'invulnérabilité et déclenche une impulsion de stun 4,2 m / 22 dégâts ; bannière `EMERGENCY PROTOCOL // SECOND WIND`, son `level_up` grave, ImpactFx ambre et kick caméra borné.
- [x] Phase break de boss : au passage en phase II/III, le boss subit 0,72 s de récupération (immobile) et déclenche une onde télégraphiée 3,35 m / délai 0,72 s / dégâts 52 % via le helper aftershock existant ; le joueur peut l'esquiver au dash.

- [x] Météo de secteur dans `post_grade.gdshader` : poussière (Quarantine), braises (Cinder), spores (Reactor), pluie fine (Drowned Relay), pilotée par `VisualTheme` (`weather_mode`, `weather_intensity`, `weather_speed`, `weather_color`) ; masque central pondéré, intensité bornée, aucun draw call ni texture supplémentaire.
- [x] Pression de boss : `PostGrade.set_boss_pressure(phase)` teinte les bords en phase II/III (pulsation désactivée en reduced flashes) et `Main` élève progressivement le pitch de la couche pression (`1.0 + 0.055 × (phase-1)`), sans nouveau WAV.
- [x] Aura d'évolution : `Player.evolution_active` / `evolution_title` ; après une évolution, émission d'arme 2.75, émission d'arête renforcée et marqueur au sol doré (priorité pression de mêlée conservée).

- [x] Contrat quotidien offline : un objectif déterministe par date locale (`DZDailyContract`, 4 contrats : clear, 60 kills, niveau 8, boss), progression persistée dans `daily_contract` (assainie, reset au changement de jour), récompense scrap unique, ligne `DAILY CONTRACT` dans le briefing du camp.
- [x] Onboarding premier run : `tutorial_seen` dans le profil, hint contextuel 6 s (`DRAG LEFT TO MOVE • AUTO-FIRE LOCKS THE NEAREST THREAT • DOUBLE-TAP DASH`) affiché via `Hud.show_tutorial_hint`, marqué vu à la fin du premier run ; le hint standard reste affiché aux runs suivants.
- [x] Codex héros : section `HERO MASTERY CODEX` ajoutée avant le codex maîtrise d'arme, listant les quatre maîtrises de héros.

- [x] Paliers de menace par secteur : `DZThreatTierCatalog` (STANDARD x1.0 / VETERAN x1.28 dégâts subis +35 % scrap / NIGHTMARE x1.60 +80 % scrap) ; `threat_unlocked` et `selected_threat` assainis dans le profil ; clear à un palier débloque le suivant ; `RunSession.threat_level` multiplie `difficulty_multiplier` et la santé ennemie, ajoute +14 % de dégâts de contact par palier, et `MetaProgression.grant_run` applique le multiplicateur de scrap ; bouton `THREAT TIER // ...` dans le briefing du camp ; le résumé de run affiche le palier et `THREAT TIER UNLOCKED`.

- [x] Milestones de carrière : `DZMilestoneCatalog` (7 objectifs persistants dérivés du profil : first_clear, two_sectors, all_sectors, hero_mastery, weapon_mastery, rank_s, workshop_rank), récompenses scrap uniques versées automatiquement lors du règlement de run ou des achats au camp, `milestones` assaini dans le profil, onglet **MEDALS** listant les cartes `SECURED`/`LOCKED`, ligne `CAREER MILESTONE` dans le résultat de run.

- [x] Field Cache : jusqu'à 3 caisses authored (`DZFieldCache`, GLB `industrial_crate`) apparaissent avant le boss (première à 14 s puis toutes les 30 s, durée 24 s) ; collecte à 1,35 m : +16 % PV max, invulnérabilité 0,35 s, overdrive 7,5 s (`kill_chain` ≥ 5), ImpactFx cyan, bannière `SUPPLY DROP // FIELD CACHE`, cues `medkit` + `chain` ; gelées par `_freeze_combat`.

- [x] Interface française (noyau) : `DZLocale` + réglage `language` (`en`/`fr`) dans `DZGameSettings`, bouton `LANGUAGE` dans les réglages du camp avec rechargement immédiat ; traduction des onglets, boutons, briefings, HUD, pause, résultat, panneau d'amélioration et contrôles de confort ; les catalogues de secteurs, héros/armes, améliorations et atelier passent aussi par `DZLocale` (98 entrées FR_CATALOG) ; contrats quotidiens et jalons de carrière également traduits (titres, détails, statuts).

- [x] Mode daltonien : réglage `colorblind_safe` (camp + pause, persisté dans `DZGameSettings`), bascule les teintes de dégâts/PV critiques/phase de boss/arc directionnel du rouge-vert vers ambre/bleu à fort contraste ; le HUD et `PostGrade`/`post_grade.gdshader` reçoivent l'état au chargement du run.

- [x] Texte agrandi : réglage `large_text` (réglages du camp, libellé `TEXTE AGRANDI`, persisté) ; `DZTextScale.apply(hud, true)` augmente de 14 % les polices des labels/boutons du HUD en run ; le camp garde sa mise en page compacte pour éviter tout débordement des 6 onglets.

- [x] Refonte personnages v2 (armures authored liées au squelette) : `DZAssetLibrary.bind_bone_extras` convertit les extras `dz_bone` en `BoneAttachment3D` et transforme chaque pièce dans l'espace de repos de l'os ; l'armure survivant (16 pièces) suit enfin les animations ; deux kits ennemis authored (`dz_enemy_armor_basic.glb`, `dz_enemy_armor_chubby.glb`, 13 pièces chacun, 3296 tris, générés par `tools/blender/build_enemy_armor.py`) habillent les infectés (casque, plaque de torse, sac de confinement, épaulières, brassards, grèves, bottes) avec matériau `signature_metal` + accents par archétype. Sonde `ARMOR_BIND_PROBE_OK survivor=16 enemy=13` ; capture Quarantine revue.

- [x] Traînée de projectile v2 : shader spatial `projectile_trail.gdshader` (additif, fondu le long de la traînée et vers les bords, cœur plus dense) partagé/caché par profil+teinte ; même mesh BoxMesh et même draw call, aucun matériau par instance.
- [x] Éclairage de phase de boss : `LightingDirector.set_boss_phase` pousse les 4 lumières pratiques et les 2 rims vers l'ambre/rouge avec pulsation bornée (statique en reduced flashes), sans nouvelle lumière ; reset en fin de boss/run.
- [x] LOD performance armure ennemie : les 13 pièces authored par ennemi sont masquées au-delà de 20 m du joueur (boss toujours visibles), contrôle dans `Enemy._physics_process`.

- [x] Sol vivant : `floor_arena.gdshader` ajoute des ondulations de pluie procédurales dans les flaques (expansion, fondu, rugosité et émission modulées) et une respiration lente du sceau de confinement ; zéro texture/draw call supplémentaire, tokens PBR existants conservés.

- [x] Overdrive v2 : `OverdriveAura` (14 particules dorées montantes, un seul GPUParticles3D émettant uniquement pendant l'overdrive, sans lumière ni ombre) + post-grade `overdrive` (bord doré pulsé, saturation +8 %, pulsation statique en reduced flashes) synchronisé par `Main._sync_overdrive` et coupé en fin de run.

- [x] Mode performance : réglage `performance_mode` (camp, libellé `MODE PERFORMANCE`), `DZPerformance.low_effects` ; réduit les motes ambiantes 32→16, coupe les étincelles `ImpactSparks` des impacts, divise par deux l'intensité météo et rapproche le LOD armure ennemie de 20 m à 12 m ; aucun changement de gameplay.

- [x] Montée de niveau : `LevelUpBurst` (ImpactFx cyan, scale 1.65) déclenché au centre du survivant en même temps que le cue `level_up`, avant l'ouverture du panneau d'amélioration ; aucune lumière ni particule persistante supplémentaire.

- [x] Optimisation armure ennemie : les sangles/visières partagent le matériau `M_Enemy_Armor` (fin du matériau séparé `M_Enemy_Strap`) ; chaque pièce rigide n'a plus que 2 surfaces de rendu (armure + glow) au lieu de 3, soit ~33 % de draw calls d'armure en moins par ennemi, à géométrie et LOD inchangés (3296 tris).

- [x] Traînée de projectile ennemi (Harrier) : matériau standard remplacé par `projectile_trail.gdshader` partagé en bleu additif (énergie 3,6), même mesh/cache/draw call, halo et cœur inchangés ; aucune lumière par projectile.

- [x] Teinte des projectiles de puissance : en overdrive, les projectiles mélangent la teinte de l'arme vers l'or (62 %) ; avec une évolution active (hors overdrive), mélange doré à 35 % ; les variantes restent dans le cache de matériaux par teinte et les effets de flash/impact suivent le profil.

- [x] Lisibilité Drowned Relay : key/fill/rim relevés (1.68/1.30/3.1), saturation post-grade de base 1.07, émission du marqueur joueur 2.15 (2.35 en évolution) ; capture comparée avant/après, accents ennemis et position du joueur plus lisibles.

- [x] Orage de Drowned Relay : éclairs lointains rares et brefs dans `post_grade.gdshader` (créneaux déterministes, désactivés par `reduced_flashes` via `low_health_pulse`), ondulations de flaques renforcées (0.16 / émission 0.18) ; zéro lumière ou draw call ajouté.

- [x] Palette daltonienne complète : `DZAccessibility` centralise danger ambre (1.0, 0.62, 0.08) / cœur bleu clair (0.78, 0.94, 1.0) ; appliquée aux télégraphes ennemis (`Enemy._show_telegraph`), aux hazards (`SectorHazard` accent/colonne/éruption) et aux bolts Harrier (`EnemyProjectile` cœur/halo/trail, cache invalidé au changement de mode) ; mode normal strictement inchangé.

- [x] Spectacle boss : `BossPhaseBreakBurst` (ImpactFx ambre en phase II, rouge en phase III, échelle 2,05/2,35, décalé de -0,45 m) + kick caméra 0,10–0,19 et FOV pulse 0,55–0,85 borné par `camera_shake_enabled`, sans nouvelle lumière.
- [x] Kill-chain : pitch du cue `chain` progressif `clampf(0.92 + 0.012 × kills, 0.92, 1.34)` à chaque palier de 5 kills (1,04 à 10, plafond 1,34 à 35+).

- [x] Localisation FR résiduelle : cartes secteurs/héros/armes/atelier, statuts, effets d'atelier et messages de menace/jalon traduits via `DZLocale` ; fiche Play française `play/store/LISTING_FR.md` alignée sur le runtime (aucun claim interdit) ; mode anglais par défaut inchangé.

- [x] Qualité adaptative runtime : `DZPerformance.auto_low_effects` s'active après 2 fenêtres lentes consécutives (> 23,8 ms de moyenne sur 4 s, deltas > 0,5 s ignorés) ; applique immédiatement motes 16, météo ×0,5 (`PostGrade.set_weather_scale`) et LOD armure/étincelles via `effects_reduced()` ; toast `ADAPTIVE QUALITY // PERFORMANCE MODE` ; manuel `performance_mode` prioritaire.

- [x] Bloom léger : `post_grade.gdshader` échantillonne le mip 4 de l'écran, extrait les hautes lumières (> 0,52) et ajoute un halo contenu (`bloom_strength` 0,16, 0 en mode performance/adaptatif) ; aucun render pass ni texture supplémentaire.

- [x] Toasts localisés : `DZThreatTierCatalog.tier` traduit titre/détail (STANDARD/VÉTÉRAN/CAUCHEMAR), toast `THREAT TIER // ...` affiché au démarrage d'une run Veteran/Nightmare, toast de qualité adaptative et libellé `ADAPTIVE QUALITY` passés par `DZLocale`.

- [x] Signatures de boss data-driven : `StageCatalog` porte titre/détail localisés (`CONTAINMENT BREAK`, `FORGE LINE`, `TOXIC PURGE`, `ABYSSAL PULL`), annonce HUD au spawn ; patterns d'aftershock distincts (croix 4 flammes Chanter, 3 vagues Reactor, frappe dernière position Drowned, anneau croisé Quarantine phase III).
- [x] Événement Elite Bounty : un élite doré par run à 62 % du timer boss, soin 18 % + ImpactFx or + Field Cache garanti à sa mort ; toast localisé.
- [x] Audio adaptatif : battement santé basse sous 30 % PV (`ui_hit_player` pitch 0.62–0.66, -13 dB, 1.15 s) et lift de volume musique +1.2 dB par phase de boss.

- [x] QA Android physique : protocole `docs/ANDROID_PERFORMANCE_QA.md` (4 secteurs × Performance ON/OFF, boss phase III, Elite Bounty, critères p95 < 33/40 ms, captures `performance-probe.json`/`graphics-profile-matrix.json`/`performance-stress.json`) ; toujours bloqué par l'absence de téléphone réel et des secrets Play.

- [x] Pipeline personnages v2 : `tools/blender/import_character_v2.py` valide 13 os + budget tris par rôle et exporte GLB (`CHARACTER_V2_OK role=survivor tris=9458 bones=13` sur la référence Quaternius) ; hooks `DZAssetLibrary.survivor_v2`/`enemy_v2` avec fallback strict ; shader `character_finish.gdshader` (PBR + rim 0,22, sans lumière) ; contrat `docs/CHARACTER_V2_CONTRACT.md` et `docs/ART_PIPELINE_V2.md` ; sources artistiques v2 encore en attente.

- [x] Audio v2 : trois cues authored ajoutés au générateur déterministe (`impact_armor_heavy.wav` 0,34 s, `ui_bounty_claimed.wav` 0,70 s, `boss_phase_break.wav` 0,95 s) → pack 37 WAV 48 kHz ; branchés dans `CombatAudio.EXTRA_PATHS` (impact boss blindé, prime Elite, phase break) ; vols de voix et limites -1 dBFS conservés, mode performance non affecté.

- [x] Personnage base gratuit : MPFB2 (MakeHuman) installé via extension Blender ; `tools/blender/generate_mpfb_character.py` génère `art_sources/characters_v2/survivor_rook.blend` (21 120 tris, rig `game_engine`, 13 os renommés Quaternius) puis `dz_rook_v2.glb` validé `CHARACTER_V2_OK` — pipeline 100 % gratuit, assets CC0, code GPLv3.

- [x] Survivant v2 activé : `retarget_v2_animations.py` copie les 20 actions Quaternius (dont `Idle_Gun`, `Run_Gun`, `HitReact`) sur le rig MPFB2 ; `Player._build_visual` utilise `DZAssetLibrary.survivor_v2` avec garde-fou anti-T-pose ; base MPFB teintée sombre (0.26/0.32/0.38), V2_RIG_PROBE_OK bones=53 anims=20, V2_PLAYER_PROBE_OK, capture 720×1280 revue.

- [x] Compétence active PULSE : `DZPulseSkill` (cooldown 12 s, rayon 4,2 m, 26 dégâts, shock 0,85 s), bouton HUD `PULSE // READY` / `PULSE // Ns`, touche Q, burst cyan + cue audio, appliquée aux ennemis dans le rayon ; sonde PULSE_SKILL_PROBE_OK.

- [x] Affixes d'élite : `DZEliteAffixCatalog` (Volatile ×1.10 vitesse/×1.15 dégâts, Armored ×0.90/×0.95, Frigid ×0.95/×1.0), teinte d'armure/signature dédiée, toast limité à 1/8 s, Elite Bounty prioritaire ; sonde ELITE_AFFIX_PROBE_OK.

- [x] Casque Rook v2 niveau supérieur : détail arrière authored (`RearCrest`, `OccipitalPlate`, `NapeGuard`, `RearTempleL/R`, `RearVent` + glow, `NapeBolt`) visible caméra troisième personne ; kit 4410 tris / 16 pièces, capture 720×1280 revue.

- [x] Personnages v2 niveau supérieur : 4 survivants MPFB2 distincts (presets genre/muscle/poids/taille/proportions) exportés en GLB ; animations natives MPFB2 (`Idle_Gun`, `Run_Gun`, `Walk_Gun`, `Idle`, `Run`, `HitReact`, `Death`) générées par `animate_v2_character.py` ; textures PBR procédurales peau (1024) et tissu (512) avec shader `character_finish.gdshader` ; kits d'armure complets authored dans l'espace MPFB2 (`dz_v2_armor_*` 2 560 tris/12 pièces + casques `dz_v2_helmet_*` 1 202 tris) remplaçant les kits Quaternius sur les héros v2 ; capture 720×1280 revue.

- [x] Sculpture visage/tête dédiée : 6 cibles de modelage MPFB2 par héros (crâne, menton, pommettes, nez, tempes) + plaques faciales authored distinctes dans `build_v2_headgear.py` (Rook respirateur double filtre, Vesper visière + ailettes de joues, Anvil grille de mâchoire à 4 fentes, Wraith masque + doubles filtres/yeux) ; 1 378–1 610 tris par casque, 4 variantes exportées.

- [x] Combinaison v2 : surfaces MPFB2 séparées en `M_Hero_Skin` (tête, mains, doigts, cou) et `M_Hero_Fabric` (corps) dans `generate_mpfb_character.py` ; `DZAssetLibrary.survivor_v2` applique peau PBR ou tissu PBR par surface ; capture 720×1280 revue (silhouette blindée sombre cohérente, mains/tête en peau).

- [x] Passe AAA textures/PBR : 9 maps 2048 px (peau, tissu, armure) générées par `tools/textures/generate_character_textures.py` ; shader `character_finish.gdshader` enrichi (normal détail ×4, SSS peau, wetness, anisotropie tissu) ; matériau armure PBR v2 partagé ; gate `tools/art/validate_aaa_art.py` → AAA_ART_AUTOMATED_OK ; grille `docs/AAA_ART_TARGET.md` (10/10 non déclaré, lignes restantes tracées).

- [x] Passe AAA suite : `AnimationTree` 4 états avec crossfade 0,14 s dans `Player.gd` ; LOD1/LOD2 d'armure générées (1 012 / 338 tris) ; cibles faciales supplémentaires sourcils/yeux/lèvres par héros ; gate AAA étendu aux LOD ; ANIM_BLEND_PROBE_OK.

- [x] Mocap CC0 UAL2 acquis (browser guidé, SHA 4008ea20…, 43 clips) et retargeté sur les 4 rigs MPFB2 : HitReact (Hit_Knockback), Dash (Shield_Dash), Victory (Yes) ; les GLB v2 exportent désormais 9 clips ; peaux MakeHuman CC0 2K par héros intégrées.

- [x] Game feel animation : `Dash` (mocap UAL2) déclenché au dash avec verrou 0,26 s, `Victory` joué au beat de victoire boss (verrou 2,4 s), états/transitions AnimationTree étendus ; onboarding hint élargi (664 px) et raccourci pour supprimer la coupure à droite.

## Passe mobile-performance / contraste / mix audio (2026-12-23)
- **Rendu mobile** : bascule du renderer Android vers `gl_compatibility`, MSAA 0, FXAA off, scaling 3D 1.0 par défaut (dégradé automatiquement à 0.75 après 4 s sous 46 FPS), ombre directionnelle orthogonale unique 1024 px, 2 lumières pratiques au lieu de 4 ; en mode performance/auto : ombres directionnelles coupées, pratiques masquées, weather ×0.45, 12 particules.
- **Cadrage** : caméra gameplay `H 16.0 / trail 11.4 / FOV 56` et révélation boss `18.2 / 12.8` pour lire les personnages 20 % plus grands.
- **Post / lumière** : aberration réduite 0.35 → 0.07, grain ×0.75, vignette basse, bloom 0.15, courbe contraste + saturation 1.14, brumes et palettes de secteur éclaircies sans laver les noirs ; shader de sol : contraste dalles/graisse renforcé, reflets puddle et normale 0.55, teintes centre/pourtour resserrées.
- **Lisibilité combat** : rim ennemi renforcé (0.20 → 0.46 boss), ombre de contact 0.38, textes PV blancs outline 3 px, bolts hostiles orange chaud (ambre en mode daltonien) pour ne plus être confondus avec le feu cyan allié.
- **Audio** : musique de run −20 → −4 dB (le fichier −16 LUFS était à ~−40 LUFS inaudible), ambiances −12 → −3 dB, étages de pression recalibrés (+17 dB), reverb courte sur les impacts, timbres UI en notes échantillonnées GeneralUser GS + clics CC0 au lieu de pings sinus.

## Passe confort de jeu / lisibilité tactique (2026-12-23, suite)
- **PULSE** : dégâts et rayon évoluent avec le niveau (`+20 %` dégâts et `+2,5 %` rayon par niveau au-dessus de 1) ; le temps de recharge s'écoule `1,30×` plus vite pendant l'OVERDRIVE ; bouton HUD élargi 108×46 avec glyphe `◈`, états hover/pressed et barre de cooldown 3 px intégrée.
- **Camp** : panneau `FIELD INTEL // SECTOR PROTOCOL` ajouté sous le briefing (signature du boss, règle OVERDRIVE, contrôles) ; il absorbe l'espace vide entre le briefing et DEPLOY et reste masqué hors onglet STAGES.
- Docs et capture de contrôle : panneau sans débordement, trois lignes lisibles.

## Passe contrôles mobiles / lisibilité HUD (2026-12-24)
- [x] Barre d'actions pouce en bas à droite : bouton `DASH` (92×58) et bouton `PULSE` (158×58), marges safe-area, barres de recharge intégrées, états prêt/recharge lisibles ; plus aucun débordement à 720 px ni en français.
- [x] `PULSE` déplacé du coin haut droit (qui coupait 21 px hors viewport) vers la zone naturelle du pouce droit ; `DASH` déclenche le vrai `request_dash` (direction de déplacement/facing) et reste bloqué en pause.
- [x] HUD vital : texte PV blanc sur pastille sombre (contraste stable sur barre pleine ou vide), en-tête et statuts agrandis, phase de manche plus lisible ; panneau vital contient toujours ≤ 94 px.
- [x] Toast affixe/évolution compacté (560×64) avec titre/détail plus contrastés ; la ligne CONTROLS du camp mentionne le bouton DASH et reste dans le panneau FIELD INTEL.
- [x] Robustesse ciblage : un ennemi libéré entre deux ticks ne peut plus être passé à `_pressure_target` (erreur de script éliminée sur la capture de pression).
- Vérifié : 64/64 tests headless, `DASH_UI_PROBE_OK`, `DZ_FR_ACTION_UI_OK`, `GODOT_PRESSURE_FRAME_OK 720x1280`, `DZ_HOME_CAPTURE_OK 720x1280` ; captures revues (HUD haut, boutons bas, camp).

## Passe parité Unity 6 (2026-12-24)
- [x] `unity/` devient la cible active sur `main` ; `godot/` reste la référence vérifiée jusqu'à validation de l'APK Unity.
- [x] Port C# du HUD mobile : rangée d'actions pouce en bas à droite (DASH 92×58 + PULSE 158×58, gap 8, marges bas safe-area, barres de recharge 4 px), bouton DASH relié à `PlayerController.RequestDash`, `SetDashState` et `DashRequested`.
- [x] Santé : pastille sombre derrière `HP n / max` (136×18), barre 20 px, polices vitales 13/12/17, phase de manche 12, toast évolution compact 560×64.
- [x] Textes contrôles Unity alignés sur Godot (`DASH button or double-tap`) et traduits dans `DzLocale.FR_CATALOG`.
- Vérifié : compilation statique C# complète 0 erreur / 2 avertissements ; build Unity réel toujours bloqué par `Invalid Credential` (143.002) faute de compte Unity ID valide ; aucun APK Unity produit.

## Passe VFX d'impact Unity (2026-12-24)
- [x] `Assets/Scripts/Visuals/DzImpactFx.cs` : port du `ImpactFx.gd` de Godot (noyau émissif, anneau de choc qui s'étend, flare orienté) avec meshes Unity intégrés et matériaux unlit mis en cache ; durée 0,20 s, échelle pilotée par `scale_boost`.
- [x] Branché dans `GameRoot` sur les moments lisibles au combat : kill (orange, cuivre pour un boss), changement de phase du boss (orange/rouge), PULSE (cyan, + toast `PULSE / THREAT STAGGERED // n / CONTAINMENT TOOL` et cue `ui_bounty_claimed`), prime d'élite (ambre), montée de niveau (cyan).
- [x] Aucune nouvelle animation lourde ni dépendance externe : les effets restent compatibles avec le budget mobile et `DzPerformance`.
- Vérifié : compilation statique C# complète 0 erreur / 2 avertissements ; pas de rendu Unity possible tant que l'activation du compte Unity ID échoue (`Invalid Credential` 143.002).

## Passe parité Zombie Waves — build self-hosted, Overtime et probe perf (2026-12-24)
- [x] Chaîne de build alternative sans GameCI : `tools/unity/build_local.sh` (Unity Hub local licencié) et `.github/workflows/unity-android-selfhosted.yml` (runner `[self-hosted, linux, x64, unity-6000]`, APK + smoke émulateur) ; syntaxe bash/YAML vérifiée, run réel `À VÉRIFIER` faute d'Unity ici.
- [x] Mode **Overtime** : 5e carte Home (`∞ · OVERTIME`), arène Quarantine Yard, `Endless=true`, boss toutes les 65 s, difficulté +12 %/cycle, HUD `OVERTIME // CYCLE n` + `NEXT BOSS`, toast de cycle, résultat `OVERTIME TERMINATED` avec meilleur temps/kills et `DEPLOY NEXT` masqué ; sauvegarde `BestRuns["overtime"]` sans toucher aux 4 secteurs de campagne ni aux paliers de menace.
- [x] Sonde jetable `OVERTIME_CATALOG_SAVE_PROBE_OK` (catalogues, `MetaProgression.GrantRun`, round-trip JSON, FR) ; compilation statique Unity 0 erreur / 2 avertissements ; tests Godot 64/64.
- [x] `DzPerfProbe` attaché en build debug (`DZ_PERF window_s=10 ... p95_ms=...`) pour la QA Android ; `docs/ANDROID_QA_UNITY.md` et `docs/ZOMBIE_WAVES_PARITY_SCORECARD.md` créés avec les gates restants marqués `À VÉRIFIER`.
