using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DeadlineZero.Core
{
    /// <summary>
    /// Localization table ported from godot/scripts/Locale.gd (English source keys, French translations).
    /// </summary>
    public static class DzLocale
    {
        private static string _language = "en";

        public static string Language
        {
            get { return _language; }
        }

        public static readonly IReadOnlyDictionary<string, string> FR = new Dictionary<string, string>
        {
            { "STAGES", "SECTEURS" },
            { "SURVIVORS", "SURVIVANTS" },
            { "WEAPONS", "ARMES" },
            { "CODEX", "CODEX" },
            { "WORKSHOP", "ATELIER" },
            { "MEDALS", "MÉDAILLES" },
            { "DEPLOY", "DÉPLOYER" },
            { "UPGRADE", "AMÉLIORER" },
            { "UPGRADED", "AMÉLIORÉ" },
            { "SCRAP", "FERRAILLE" },
            { "SETTINGS", "RÉGLAGES" },
            { "FIELD CAMP // STANDING BY", "CAMP AVANCÉ // EN ATTENTE" },
            { "DEPLOYMENT BRIEFING", "BRIEFING DE DÉPLOIEMENT" },
            { "FIELD WORKSHOP", "ATELIER DE TERRAIN" },
            { "PERMANENT ACCOUNT UPGRADES // PURCHASED WITH SCRAP", "AMÉLIORATIONS PERMANENTES // ACHETÉES AVEC DE LA FERRAILLE" },
            { "EVOLUTION CODEX", "CODEX DES ÉVOLUTIONS" },
            { "COMBINE TWO UPGRADE TYPES TO FORGE A LEGENDARY WEAPON PROTOCOL", "COMBINEZ DEUX TYPES D'AMÉLIORATION POUR FORGER UN PROTOCOLE LÉGENDAIRE" },
            { "HERO MASTERY CODEX", "CODEX DES MAÎTRISES DE HÉROS" },
            { "WEAPON MASTERY CODEX", "CODEX DES MAÎTRISES D'ARMES" },
            { "CAREER MILESTONES", "JALONS DE CARRIÈRE" },
            { "PERMANENT ACCOMPLISHMENTS // REWARDS GRANTED AUTOMATICALLY", "SUCCÈS PERMANENTS // RÉCOMPENSES ATTRIBUÉES AUTOMATIQUEMENT" },
            { "SECURED", "OBTENU" },
            { "LOCKED", "VERROUILLÉ" },
            { "THREAT TIER", "NIVEAU DE MENACE" },
            { "STANDARD", "STANDARD" },
            { "VETERAN", "VÉTÉRAN" },
            { "NIGHTMARE", "CAUCHEMAR" },
            { "CLEAR TO UNLOCK", "NETTOYER POUR DÉBLOQUER" },
            { "FIELD SETTINGS", "RÉGLAGES DE TERRAIN" },
            { "MASTER VOLUME", "VOLUME GÉNÉRAL" },
            { "SFX VOLUME", "VOLUME EFFETS" },
            { "MUSIC VOLUME", "VOLUME MUSIQUE" },
            { "COMFORT", "CONFORT" },
            { "HAPTICS", "VIBRATIONS" },
            { "REDUCED FLASHES", "FLASHES RÉDUITS" },
            { "CAMERA SHAKE", "TREMBLEMENT CAMÉRA" },
            { "HIT STOP", "ARRÊT SUR IMPACT" },
            { "COLORBLIND MODE", "MODE DALTONIEN" },
            { "LARGE TEXT", "TEXTE AGRANDI" },
            { "PERFORMANCE MODE", "MODE PERFORMANCE" },
            { "CLOSE", "FERMER" },
            { "LANGUAGE", "LANGUE" },
            { "ENGLISH", "ÉCRAN ANGLAIS" },
            { "FRANÇAIS", "FRANÇAIS" },
            { "SECTORS %d/%d  ·  BEST CLEAR %s  ·  TOTAL KILLS %d", "SECTEURS %d/%d  ·  MEILLEUR TEMPS %s  ·  KILLS TOTAUX %d" },
            { "BOSS  %s  //  ETA %s  //  +%d SCRAP\nSECTOR TRAIT  %s\nTHREAT CAP  %d  //  DIFFICULTY  x%.2f\nLOADOUT  %s%s  //  %s%s%s%s", "BOSS  %s  //  ETA %s  //  +%d FERRAILLE\nTRAIT DU SECTEUR  %s\nPLAFOND MENACE  %d  //  DIFFICULTÉ  x%.2f\nÉQUIPEMENT  %s%s  //  %s%s%s%s" },
            { "DAILY CONTRACT", "CONTRAT QUOTIDIEN" },
            { "HERO MASTERY", "MAÎTRISE HÉROS" },
            { "SYSTEM PAUSED", "SYSTÈME EN PAUSE" },
            { "RESUME", "REPRENDRE" },
            { "ABANDON RUN", "ABANDONNER" },
            { "TAP AGAIN TO ABANDON", "APPUYER POUR ABANDONNER" },
            { "SELECT COMBAT UPGRADE", "CHOISIR UNE AMÉLIORATION" },
            { "CHOOSE ONE // ADAPT THE BUILD", "CHOISISSEZ-EN UNE // ADAPTEZ VOTRE BUILD" },
            { "REROLL", "RELANCER" },
            { "LEFT", "RESTANT" },
            { "NONE LEFT", "AUCUN" },
            { "SURVIVOR // COMBAT LINK", "SURVIVANT // LIAISON COMBAT" },
            { "ONLINE", "EN LIGNE" },
            { "CRITICAL INTEGRITY", "INTÉGRITÉ CRITIQUE" },
            { "SIGNAL LOST", "SIGNAL PERDU" },
            { "SECTOR CLEARED", "SECTEUR NETTOYÉ" },
            { "RUN TERMINATED", "RUN TERMINÉ" },
            { "OVERTIME", "PROLONGATION" },
            { "ENDLESS SIEGE", "SIÈGE SANS FIN" },
            { "OVERTIME TERMINATED", "PROLONGATION TERMINÉE" },
            { "OVERTIME CYCLE %d", "CYCLE DE PROLONGATION %d" },
            { "OVERTIME // CYCLE %d", "PROLONGATION // CYCLE %d" },
            { "THREAT REMAINS // SURVIVE THE NEXT WAVE", "MENACE RESTANTE // SURVIVEZ À LA VAGUE SUIVANTE" },
            { "NEXT BOSS // %02d:%02d", "PROCHAIN BOSS // %02d:%02d" },
            { "BEST // %02d:%02d  ·  %d KILLS", "MEILLEUR // %02d:%02d  ·  %d KILLS" },
            { "ENDLESS // BEST %02d:%02d  ·  %d KILLS", "SANS FIN // MEILLEUR %02d:%02d  ·  %d KILLS" },
            { "ENDLESS", "SANS FIN" },
            { "BOSS WAVE", "VAGUE DE BOSS" },
            { "QUARANTINE LINK // OFFLINE", "LIAISON QUARANTAINE // HORS LIGNE" },
            { "COMBAT LOG SEALED // REDEPLOY WHEN READY", "JOURNAL DE COMBAT SCELLÉ // REDÉPLOYEZ-VOUS" },
            { "REDEPLOY", "REDÉPLOYER" },
            { "RETURN TO CAMP", "RETOUR AU CAMP" },
            { "DEPLOY NEXT", "SECTEUR SUIVANT" },
            { "HP %d / %d", "PV %d / %d" },
            { "LV %d   KILLS %d   THREATS %d   %02d:%02d", "NIV %d   KILLS %d   MENACES %d   %02d:%02d" },
            { "LV %d   KILLS %d", "NIV %d   KILLS %d" },
            { "LEVEL %d   •   KILLS %d   •   %02d:%02d", "NIVEAU %d   •   KILLS %d   •   %02d:%02d" },
            { "LEVEL %d   •   KILLS %d   •   %02d:%02d   •   RANK %s", "NIVEAU %d   •   KILLS %d   •   %02d:%02d   •   RANG %s" },
            { "THREAT LOCK", "VERROU MENACE" },
            { "PHASE I // HUNT", "PHASE I // TRAQUE" },
            { "PHASE II // ENRAGED", "PHASE II // ENRAGÉ" },
            { "PHASE III // EXECUTE", "PHASE III // EXÉCUTION" },
            { "UPGRADE  ·  %d SCRAP", "AMÉLIORER  ·  %d FERRAILLE" },
            { "MASTERED", "MAÎTRISÉ" },
            { "MAX LEVEL", "NIVEAU MAX" },
            { "NOT ENOUGH SCRAP", "FERRAILLE INSUFFISANTE" },
            { "SAVE FAILED", "ÉCHEC SAUVEGARDE" },
            { "EVOLUTION ONLINE", "ÉVOLUTION EN LIGNE" },
            { "ELITE BOUNTY MARKED", "PRIME D'ÉLITE MARQUÉE" },
            { "Destroy the marked elite to claim the field cache.", "Éliminez l'élite marquée pour obtenir le ravitaillement." },
            { "BOUNTY", "PRIME" },
            { "CACHE", "RAVITAILLEMENT" },
            { "FIELD CACHE", "RAVITAILLEMENT DE TERRAIN" },
            { "+%d SCRAP · OVERDRIVE ONLINE", "+%d FERRAILLE · SURCHARGE EN LIGNE" },
            { "BOOSTED", "AMPLIFIÉ" },
            { "BOSS INBOUND // ELIMINATE THE THREAT", "BOSS EN APPROCHE // ÉLIMINEZ LA MENACE" },
            { "THREAT NEUTRALIZED // PRESSURE DROPPING", "MENACE NEUTRALISÉE // PRESSION EN BAISSE" },
            { "SECTOR SURGE // %s", "VAGUE DE SECTEUR // %s" },
            { "BOSS CONTACT // %s", "CONTACT BOSS // %s" },
            { "PRESSURE RELIEF", "RÉPIT DE PRESSION" },
            { "SURGE INBOUND // PRIORITY PACK", "VAGUE EN APPROCHE // GROUPE PRIORITAIRE" },
            { "SURGE INBOUND // PREPARE", "VAGUE EN APPROCHE // PRÉPAREZ-VOUS" },
            { "BOSS INBOUND // PREPARE", "BOSS EN APPROCHE // PRÉPAREZ-VOUS" },
            { "HOSTILE PACK", "GROUPE HOSTILE" },
            { "THREAT", "MENACE" },
            { "THREAT PHASE %02d // %s", "PHASE DE MENACE %02d // %s" },
        };

        public static readonly IReadOnlyDictionary<string, string> FR_CATALOG = new Dictionary<string, string>
        {
            { "QUARANTINE YARD", "COUR DE QUARANTAINE" },
            { "CINDER FOUNDRY", "FONDERIE DE BRAISE" },
            { "REACTOR CORE", "CŒUR DU RÉACTEUR" },
            { "DROWNED RELAY", "RELAIS NOYÉ" },
            { "OVERTIME", "PROLONGATION" },
            { "ENDLESS SIEGE", "SIÈGE SANS FIN" },
            { "BALANCED HORDE", "HORDE ÉQUILIBRÉE" },
            { "HEAVY RUSHER SURGE", "VAGUE DE CHARGES LOURDES" },
            { "TOXIC REGENERATORS", "RÉGÉNÉRATEURS TOXIQUES" },
            { "ELITE WARBANDS", "BANDES D'ÉLITE" },
            { "FORGE TYRANT", "TYRAN DE LA FORGE" },
            { "ZERO CORE", "NOYAU ZÉRO" },
            { "ABYSSAL WARDEN", "GARDIEN ABYSSAL" },
            { "FIELD COMMAND", "COMMANDEMENT TERRAIN" },
            { "OVERCLOCKED TRIGGER", "DÉTENTE SURCHARGÉE" },
            { "SIEGE PLATFORM", "PLATEFORME DE SIÈGE" },
            { "PHANTOM STEP", "PAS FANTÔME" },
            { "+10% fire rate, +20 max health", "+10 % cadence, +20 PV max" },
            { "+8% fire rate, +12% projectile speed", "+8 % cadence, +12 % vitesse projectile" },
            { "+14% damage, +15 max health", "+14 % dégâts, +15 PV max" },
            { "Dash cooldown -25%, move speed +8%", "Recharge dash -25 %, vitesse +8 %" },
            { "FIELD STANDARD", "STANDARD TERRAIN" },
            { "FAST TRIGGER // +6% FIRE RATE", "DÉTENTE RAPIDE // +6 % CADENCE" },
            { "HEAVY ROUNDS // +12% DAMAGE", "BALLES LOURDES // +12 % DÉGÂTS" },
            { "QUICK DRAW // +10% FIRE RATE", "DÉGAIN RAPIDE // +10 % CADENCE" },
            { "Scatter", "DISPERSION" },
            { "VANGUARD APEX", "AVANT-GARDE SUPRÊME" },
            { "SCATTER STORM", "TEMPÊTE DE DISPERSION" },
            { "RAIL LANCE", "LANCE RAIL" },
            { "INFERNO CORE", "CŒUR INFERNO" },
            { "CRYO SHATTER", "BRIS CRYO" },
            { "ARC TEMPEST", "TEMPÊTE D'ARC" },
            { "OFFENSE", "ATTAQUE" },
            { "BARRAGE", "BARRAGE" },
            { "PRECISION", "PRÉCISION" },
            { "ELEMENTAL", "ÉLÉMENTAIRE" },
            { "SURVIVAL", "SURVIE" },
            { "MOBILITY", "MOBILITÉ" },
            { "UTILITY", "UTILITAIRE" },
            { "EVOLUTION", "ÉVOLUTION" },
            { "Piercing shots +1", "Tirs perforants +1" },
            { "One extra pellet", "Un projectile supplémentaire" },
            { "Pierce +1, projectile speed +10%", "Perforation +1, vitesse projectile +10 %" },
            { "Burn +8%, blast radius +30 cm", "Brûlure +8 %, rayon d'explosion +30 cm" },
            { "Slow +8%, freeze +0.4 s", "Ralentissement +8 %, gel +0,4 s" },
            { "Chain +1, damage +8%", "Chaîne +1, dégâts +8 %" },
            { "HEAVY ROUNDS", "BALLES LOURDES" },
            { "RAPID FIRE", "TIR RAPIDE" },
            { "SPLIT BARREL", "CANON DOUBLE" },
            { "AP ROUNDS", "BALLES PERFORANTES" },
            { "INCENDIARY", "INCENDIAIRE" },
            { "CRYO COATING", "REVÊTEMENT CRYO" },
            { "ARC CONDUIT", "CONDUIT ARC" },
            { "FRAG ROUNDS", "BALLES À FRAGMENTATION" },
            { "WEAK POINT", "POINT FAIBLE" },
            { "GIANT SLAYER", "TUEUR DE GÉANTS" },
            { "PLATE CARRIER", "PORTE-PLAQUE" },
            { "LIGHT BOOTS", "BOTTES LÉGÈRES" },
            { "HARDENED PLATING", "BLINDAGE DURCI" },
            { "NANO REPAIR", "NANO-RÉPARATION" },
            { "DATA FILTER", "FILTRE DE DONNÉES" },
            { "SALVAGE MAGNET", "AIMANT DE RÉCUPÉRATION" },
            { "SERVO SPRINT", "SPRINT SERVO" },
            { "SALVAGE SIPHON", "SIPHON DE RÉCUPÉRATION" },
            { "TRAUMA KIT", "TROUSSE DE TRAUMA" },
            { "SHOCKWAVE DRIVE", "MOTEUR À ONDE DE CHOC" },
            { "SECOND WIND", "SECOND SOUFFLE" },
            { "CYCLONE BREACH", "BRÈCHE CYCLONE" },
            { "ABSOLUTE ZERO", "ZÉRO ABSOLU" },
            { "ARC BREAKER", "BRISEUR D'ARC" },
            { "Damage +18%", "Dégâts +18 %" },
            { "Fire rate +12%", "Cadence +12 %" },
            { "+1 projectile", "+1 projectile" },
            { "+1 pierced enemy", "+1 ennemi perforé" },
            { "Hits burn for 12% damage/s", "Les tirs brûlent 12 % des dégâts/s" },
            { "Hits slow enemies", "Les tirs ralentissent les ennemis" },
            { "+1 chained target", "+1 cible en chaîne" },
            { "Hits deal 20% splash damage", "Les tirs infligent 20 % de dégâts de zone" },
            { "+6% critical chance", "+6 % chances de critique" },
            { "+20% damage to elites and bosses", "+20 % dégâts aux élites et boss" },
            { "+25 max HP and heal 25", "+25 PV max et soigne 25" },
            { "+8% move speed", "+8 % vitesse de déplacement" },
            { "Take 8% less damage", "Subir 8 % de dégâts en moins" },
            { "Regenerate 1.5 HP/s", "Régénération 1,5 PV/s" },
            { "XP gain +15%", "Gain d'XP +15 %" },
            { "Pickup range +25%", "Portée de ramassage +25 %" },
            { "Dash cooldown -15%", "Recharge dash -15 %" },
            { "Heal 1 HP per kill", "Soigne 1 PV par ennemi tué" },
            { "Medkits heal +30%", "Soins des trousses +30 %" },
            { "Dash ends in a stunning blast", "Le dash finit par une explosion étourdissante" },
            { "Survive one lethal hit: restore 38% HP and stun enemies nearby", "Survit à un coup létal : restaure 38 % des PV et étourdit les ennemis proches" },
            { "EVOLUTION // AP Rounds + Split Barrel maxed: +2 pierce, +30% damage, +15% projectile speed", "ÉVOLUTION // Balles perforantes + Canon double maxés : +2 perforation, +30 % dégâts, +15 % vitesse projectile" },
            { "EVOLUTION // Incendiary + Cryo maxed: burning frost bursts, stronger slow and splash", "ÉVOLUTION // Incendiaire + Cryo maxés : rafales de givre brûlant, ralentissement et zone renforcés" },
            { "EVOLUTION // Shockwave Drive + Servo Sprint maxed: dash blast hits harder and recharges faster", "ÉVOLUTION // Moteur à onde de choc + Sprint servo maxés : explosion de dash plus forte et recharge plus rapide" },
            { "BULWARK PLATING", "BLINDAGE RENFORCÉ" },
            { "MATCH-GRADE BALLISTICS", "BALISTIQUE HAUT DE GAMME" },
            { "SALVAGE PROTOCOL", "PROTOCOLE DE RÉCUPÉRATION" },
            { "+8 max health per rank", "+8 PV max par rang" },
            { "+4% weapon damage per rank", "+4 % dégâts d'arme par rang" },
            { "+10% scrap earned per rank", "+10 % ferraille gagnée par rang" },
            { "SECTOR SWEEP", "BALAYAGE DE SECTEUR" },
            { "HORDE CONTROL", "CONTRÔLE DE LA HORDE" },
            { "FIELD PROMOTION", "PROMOTION TERRAIN" },
            { "CONTAINMENT PROOF", "PREUVE DE CONFINEMENT" },
            { "Clear any sector", "Nettoyer n'importe quel secteur" },
            { "Eliminate 60 enemies in one run", "Éliminer 60 ennemis en une run" },
            { "Reach level 8 in one run", "Atteindre le niveau 8 en une run" },
            { "Defeat a sector boss", "Vaincre le boss d'un secteur" },
            { "ACTIVE", "ACTIF" },
            { "CLAIMED", "RÉCLAMÉ" },
            { "FIRST CONTACT", "PREMIER CONTACT" },
            { "CONTAINMENT LINE", "LIGNE DE CONFINEMENT" },
            { "APEX SURVIVOR", "SURVIVANT SUPRÊME" },
            { "FORGE MASTER", "MAÎTRE DE LA FORGE" },
            { "PERFECT SWEEP", "BALAYAGE PARFAIT" },
            { "FIELD ENGINEER", "INGÉNIEUR DE TERRAIN" },
            { "Clear two sectors", "Nettoyer deux secteurs" },
            { "Clear all four sectors", "Nettoyer les quatre secteurs" },
            { "Reach hero level 5", "Atteindre le niveau 5 avec un héros" },
            { "Reach weapon level 5", "Atteindre le niveau 5 avec une arme" },
            { "Earn an S rank clear", "Obtenir un rang S" },
            { "Reach workshop rank 2", "Atteindre le rang 2 à l'atelier" },
            { "SELECTED", "SÉLECTIONNÉ" },
            { "UNLOCKED", "DÉBLOQUÉ" },
            { "CLEARED", "NETTOYÉ" },
            { "CLEAR", "NETTOYÉ" },
            { "RUN", "RUN" },
            { "BOSS ETA", "BOSS DANS" },
            { "LOCKED  ·  CLEAR %s FIRST", "VERROUILLÉ  ·  NETTOYER %s D'ABORD" },
            { "UNLOCK %d SCRAP", "DÉBLOQUER %d FERRAILLE" },
            { "BOSS NEUTRALIZED // SECTOR SECURED", "BOSS NEUTRALISÉ // SECTEUR SÉCURISÉ" },
            { "  ·  SELECTED", "  ·  SÉLECTIONNÉ" },
            { "CLEARED  ·  RANK %s  ·  BOSS ETA %s  ·  +%d SCRAP", "NETTOYÉ  ·  RANG %s  ·  BOSS DANS %s  ·  +%d FERRAILLE" },
            { "UNLOCKED  ·  BOSS ETA %s  ·  +%d SCRAP", "DÉBLOQUÉ  ·  BOSS DANS %s  ·  +%d FERRAILLE" },
            { "\nBEST %s  %02d:%02d  ·  %d KILLS", "\nMEILLEUR %s  %02d:%02d  ·  %d KILLS" },
            { "LOCKED  ·  UNLOCK %d SCRAP", "VERROUILLÉ  ·  DÉBLOQUER %d FERRAILLE" },
            { "MAX RANK", "RANG MAX" },
            { "OFFLINE SALVAGE +%d SCRAP", "RÉCUPÉRATION HORS LIGNE +%d FERRAILLE" },
            { "WORKSHOP UPGRADED // %s", "ATELIER AMÉLIORÉ // %s" },
            { "CLEAR SECTOR TO UNLOCK VETERAN THREAT", "NETTOYER LE SECTEUR POUR DÉBLOQUER VÉTÉRAN" },
            { "THREAT TIER  //  %s  ·  +%d%% SCRAP%s", "NIVEAU DE MENACE  //  %s  ·  +%d%% FERRAILLE%s" },
            { "THREAT TIER SET // %s  ·  +%d%% SCRAP", "NIVEAU DE MENACE RÉGLÉ // %s  ·  +%d%% FERRAILLE" },
            { "MILESTONE UNLOCKED // %s  (+%d SCRAP)", "JALON DÉBLOQUÉ // %s  (+%d FERRAILLE)" },
            { "+%d MAX HP", "+%d PV MAX" },
            { "+%d%% WEAPON DAMAGE", "+%d%% DÉGÂTS D'ARME" },
            { "+%d%% SCRAP EARNED", "+%d%% FERRAILLE GAGNÉE" },
            { "ADAPTIVE QUALITY", "QUALITÉ ADAPTATIVE" },
            { "AUTO-ENGAGED  //  EFFECTS REDUCED", "ACTIVÉ AUTOMATIQUEMENT  //  EFFETS RÉDUITS" },
            { "Baseline deployment", "Déploiement standard" },
            { "Enemies +28% durability, scrap +35%", "Ennemis +28 % résistance, ferraille +35 %" },
            { "Enemies +60% durability, scrap +80%", "Ennemis +60 % résistance, ferraille +80 %" },
            { "CONTAINMENT BREAK", "RUPTURE DE CONFINEMENT" },
            { "Revenant Prime chains two crossed rings after every phase.", "Revenant Prime enchaîne deux anneaux croisés après chaque phase." },
            { "FORGE LINE", "LIGNE DE FORGE" },
            { "Forge Tyrant brands a cross of flame around its locked target.", "Le Tyran de la Forge marque une croix de flammes autour de sa cible verrouillée." },
            { "TOXIC PURGE", "PURGE TOXIQUE" },
            { "Zero Core closes three corrosive rings in waves.", "Zero Core referme trois anneaux corrosifs en vagues." },
            { "ABYSSAL PULL", "ATTRACTION ABYSSALE" },
            { "Abyssal Warden strikes the survivor's last position, then the arena center.", "Le Gardien Abyssal frappe la dernière position du survivant, puis le centre de l'arène." },
            { "ELITE BOUNTY", "PRIME D'ÉLITE" },
            { "ELIMINATE THE GOLD-TAGGED ELITE FOR A RESUPPLY", "ÉLIMINEZ L'ÉLITE MARQUÉ D'OR POUR UN RAVITAILLEMENT" },
            { "PRIORITY TARGET", "CIBLE PRIORITAIRE" },
            { "BOUNTY CLAIMED", "PRIME RÉCLAMÉE" },
            { "RESUPPLY SECURED", "RAVITAILLEMENT SÉCURISÉ" },
            { "PULSE", "PULSE" },
            { "PULSE // READY", "PULSE // PRÊTE" },
            { "DASH", "DASH" },
            { "CONTROLS  Drag to move  //  Auto-fire  //  DASH button or double-tap  //  PULSE staggers nearby packs.", "CONTRÔLES  Glisser pour bouger  //  Tir auto  //  Bouton DASH ou double-tap  //  PULSE étourdit les groupes proches." },
            { "THREAT STAGGERED  //  %d", "MENACES ÉTOURDIES  //  %d" },
            { "CONTAINMENT TOOL", "OUTIL DE CONFINEMENT" },
            { "ELITE MODIFIER ACTIVE", "MODIFICATEUR D'ÉLITE ACTIF" },
            { "AFFIX", "AFFIXE" },
        };

        public static void SetLanguage(string value)
        {
            _language = value == "fr" ? "fr" : "en";
        }

        public static string T(string text)
        {
            if (_language != "fr")
            {
                return text;
            }
            if (text == null)
            {
                return null;
            }
            string translated;
            if (FR_CATALOG.TryGetValue(text, out translated))
            {
                return translated;
            }
            if (FR.TryGetValue(text, out translated))
            {
                return translated;
            }
            return text;
        }

        /// <summary>Localizes the format string then applies GDScript-style printf formatting (%s, %d, %02d, %.2f, %%).</summary>
        public static string Format(string format, params object[] args)
        {
            return FormatRaw(T(format), args);
        }

        /// <summary>Applies GDScript-style printf formatting to a raw (not localized) format string.</summary>
        public static string FormatRaw(string format, params object[] args)
        {
            if (format == null)
            {
                return null;
            }
            if (args == null)
            {
                args = new object[0];
            }
            StringBuilder builder = new StringBuilder();
            int argIndex = 0;
            int i = 0;
            while (i < format.Length)
            {
                char c = format[i];
                if (c != '%')
                {
                    builder.Append(c);
                    i++;
                    continue;
                }
                if (i + 1 < format.Length && format[i + 1] == '%')
                {
                    builder.Append('%');
                    i += 2;
                    continue;
                }
                int j = i + 1;
                bool zeroPad = false;
                if (j < format.Length && format[j] == '0')
                {
                    zeroPad = true;
                    j++;
                }
                int widthStart = j;
                while (j < format.Length && format[j] >= '0' && format[j] <= '9')
                {
                    j++;
                }
                int width = 0;
                if (j > widthStart)
                {
                    int.TryParse(
                        format.Substring(widthStart, j - widthStart),
                        NumberStyles.Integer,
                        CultureInfo.InvariantCulture,
                        out width);
                }
                int precision = -1;
                if (j < format.Length && format[j] == '.')
                {
                    j++;
                    int precisionStart = j;
                    while (j < format.Length && format[j] >= '0' && format[j] <= '9')
                    {
                        j++;
                    }
                    precision = 0;
                    if (j > precisionStart)
                    {
                        int.TryParse(
                            format.Substring(precisionStart, j - precisionStart),
                            NumberStyles.Integer,
                            CultureInfo.InvariantCulture,
                            out precision);
                    }
                }
                if (j >= format.Length)
                {
                    builder.Append(format.Substring(i));
                    break;
                }
                char spec = format[j];
                i = j + 1;
                object arg = argIndex < args.Length ? args[argIndex] : null;
                argIndex++;
                switch (spec)
                {
                    case 's':
                        AppendPadded(builder, arg == null ? "" : Convert.ToString(arg, CultureInfo.InvariantCulture), width, zeroPad ? '0' : ' ');
                        break;
                    case 'd':
                    case 'i':
                        AppendInteger(builder, ToLong(arg), width, zeroPad);
                        break;
                    case 'f':
                        AppendPadded(
                            builder,
                            ToDouble(arg).ToString("F" + (precision >= 0 ? precision : 6), CultureInfo.InvariantCulture),
                            width,
                            zeroPad ? '0' : ' ');
                        break;
                    case 'x':
                    case 'X':
                    {
                        long hexValue = ToLong(arg);
                        string hex = ((ulong)hexValue).ToString(spec == 'x' ? "x" : "X", CultureInfo.InvariantCulture);
                        AppendPadded(builder, hex, width, zeroPad ? '0' : ' ');
                        break;
                    }
                    default:
                        builder.Append('%');
                        builder.Append(spec);
                        break;
                }
            }
            return builder.ToString();
        }

        private static void AppendInteger(StringBuilder builder, long value, int width, bool zeroPad)
        {
            string sign = value < 0 ? "-" : "";
            ulong magnitude = value < 0 ? (ulong)(-(value + 1)) + 1UL : (ulong)value;
            string digits = magnitude.ToString(CultureInfo.InvariantCulture);
            int totalLength = sign.Length + digits.Length;
            if (width > totalLength)
            {
                char pad = zeroPad ? '0' : ' ';
                if (pad == '0')
                {
                    digits = new string('0', width - totalLength) + digits;
                }
                else
                {
                    builder.Append(new string(' ', width - totalLength));
                }
            }
            builder.Append(sign);
            builder.Append(digits);
        }

        private static void AppendPadded(StringBuilder builder, string text, int width, char pad)
        {
            if (text == null)
            {
                text = "";
            }
            if (width > text.Length)
            {
                builder.Append(new string(pad, width - text.Length));
            }
            builder.Append(text);
        }

        private static long ToLong(object value)
        {
            if (value == null) return 0L;
            if (value is long) return (long)value;
            if (value is int) return (int)value;
            if (value is short) return (short)value;
            if (value is byte) return (byte)value;
            if (value is sbyte) return (sbyte)value;
            if (value is uint) return (uint)value;
            if (value is ushort) return (ushort)value;
            if (value is ulong) return (long)(ulong)value;
            if (value is float) return (long)(float)value;
            if (value is double) return (long)(double)value;
            if (value is decimal) return (long)(decimal)value;
            if (value is bool) return ((bool)value) ? 1L : 0L;
            long parsed;
            if (long.TryParse(
                Convert.ToString(value, CultureInfo.InvariantCulture),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out parsed))
            {
                return parsed;
            }
            return 0L;
        }

        private static double ToDouble(object value)
        {
            if (value == null) return 0.0;
            if (value is double) return (double)value;
            if (value is float) return (float)value;
            if (value is int) return (int)value;
            if (value is long) return (long)value;
            if (value is decimal) return (double)(decimal)value;
            if (value is bool) return ((bool)value) ? 1.0 : 0.0;
            double parsed;
            if (double.TryParse(
                Convert.ToString(value, CultureInfo.InvariantCulture),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out parsed))
            {
                return parsed;
            }
            return 0.0;
        }
    }
}
