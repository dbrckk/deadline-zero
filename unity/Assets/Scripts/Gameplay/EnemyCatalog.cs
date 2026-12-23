using System;
using DeadlineZero.Data;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>Base enemy stats returned by <see cref="EnemyCatalog.Configure"/>.</summary>
    public sealed class EnemyStats
    {
        public string Kind;
        public float MaxHealth;
        public float MoveSpeed;
        public float ContactDamage;
        public int XpValue;

        public EnemyStats Clone()
        {
            return (EnemyStats)MemberwiseClone();
        }
    }

    /// <summary>
    /// Port of the configure()/archetype stat block in godot/scripts/Enemy.gd (DZEnemy).
    /// Base HP, movement, contact damage, XP, boss variant modifiers, threat +14% damage per
    /// level and elite affix speed/damage multipliers. Every table here is a 1:1 port of the
    /// Godot constants; the Enemy runtime reads these helpers instead of duplicating numbers.
    /// </summary>
    public static class EnemyCatalog
    {
        public const float ThreatDamagePerLevel = 0.14f;

        public const string Shambler = "shambler";
        public const string Runner = "runner";
        public const string Brute = "brute";
        public const string Elite = "elite";
        public const string Charger = "charger";
        public const string Harrier = "harrier";
        public const string Regenerator = "regenerator";
        public const string Boss = "boss";

        /// <summary>All eight archetypes (seven regular kinds plus the boss).</summary>
        public static readonly string[] Kinds =
        {
            Shambler, Runner, Brute, Elite, Charger, Harrier, Regenerator, Boss
        };

        /// <summary>Weighted draw order used by RunDirector (godot ENEMY_DRAW_ORDER).</summary>
        public static readonly string[] DrawOrder =
        {
            Shambler, Runner, Charger, Harrier, Regenerator, Brute, Elite
        };

        /// <summary>Stage ids that own a boss variant (quarantine_yard is the unmodified default).</summary>
        public static readonly string[] BossVariants =
        {
            "quarantine_yard", "cinder_foundry", "reactor_core", "drowned_relay"
        };

        public const float BaseBossHealth = 1450f;
        public const float RunnerSpeed = 3.7f;
        public const float BruteSlamWindup = 0.74f;
        public const float BruteSlamCooldown = 4.2f;
        public const float BruteSlamRadius = 1.52f;
        public const float BruteSlamRecovery = 0.95f;
        public const float MaxProjectileHitRadius = 0.82f;
        public const float ArenaHalfExtent = 34f;
        public const float BossArenaHalfExtent = 34f;

        /// <summary>Base archetype stats at difficulty 1.0 (before boss variant, affix and threat).</summary>
        public static EnemyStats BaseStats(string kind)
        {
            EnemyStats stats = new EnemyStats { Kind = kind ?? Shambler };
            switch (kind)
            {
                case Boss:
                    stats.MaxHealth = 1450f;
                    stats.MoveSpeed = 1.38f;
                    stats.ContactDamage = 24f;
                    stats.XpValue = 35;
                    break;
                case Runner:
                    stats.MaxHealth = 42f;
                    stats.MoveSpeed = 3.7f;
                    stats.ContactDamage = 6f;
                    stats.XpValue = 2;
                    break;
                case Brute:
                    stats.MaxHealth = 150f;
                    stats.MoveSpeed = 1.45f;
                    stats.ContactDamage = 15f;
                    stats.XpValue = 5;
                    break;
                case Elite:
                    stats.MaxHealth = 300f;
                    stats.MoveSpeed = 2.0f;
                    stats.ContactDamage = 18f;
                    stats.XpValue = 8;
                    break;
                case Charger:
                    stats.MaxHealth = 105f;
                    stats.MoveSpeed = 2.35f;
                    stats.ContactDamage = 13f;
                    stats.XpValue = 4;
                    break;
                case Harrier:
                    stats.MaxHealth = 74f;
                    stats.MoveSpeed = 2.75f;
                    stats.ContactDamage = 9f;
                    stats.XpValue = 4;
                    break;
                case Regenerator:
                    stats.MaxHealth = 128f;
                    stats.MoveSpeed = 1.72f;
                    stats.ContactDamage = 10f;
                    stats.XpValue = 5;
                    break;
                default:
                    stats.Kind = Shambler;
                    stats.MaxHealth = 68f;
                    stats.MoveSpeed = 2.15f;
                    stats.ContactDamage = 8f;
                    stats.XpValue = 2;
                    break;
            }
            return stats;
        }

        /// <summary>
        /// Full port of DZEnemy.configure(): base stats * difficulty, boss variant modifiers,
        /// elite affix speed/damage, then threat level contact damage (+14% per level).
        /// </summary>
        public static EnemyStats Configure(string kind, float difficulty, string variantId = "", int threatLevel = 0, string affixId = "")
        {
            string resolvedKind = string.IsNullOrEmpty(kind) ? Shambler : kind;
            EnemyStats stats = BaseStats(resolvedKind);
            stats.MaxHealth *= difficulty;
            ApplyBossVariantModifiers(stats, resolvedKind, variantId ?? "");
            ApplyEliteAffix(stats, resolvedKind, affixId ?? "");
            stats.ContactDamage *= 1f + ThreatDamagePerLevel * Mathf.Max(threatLevel, 0);
            return stats;
        }

        /// <summary>Boss variant speed/damage modifiers (Enemy.gd _apply_boss_variant_modifiers).</summary>
        public static void ApplyBossVariantModifiers(EnemyStats stats, string kind, string variant)
        {
            if (stats == null || kind != Boss)
            {
                return;
            }
            switch (variant)
            {
                case "cinder_foundry":
                    stats.MoveSpeed *= 0.94f;
                    stats.ContactDamage *= 1.16f;
                    break;
                case "reactor_core":
                    stats.MoveSpeed *= 1.10f;
                    stats.ContactDamage *= 0.94f;
                    break;
                case "drowned_relay":
                    stats.MoveSpeed *= 1.08f;
                    stats.ContactDamage *= 0.94f;
                    break;
            }
        }

        /// <summary>Elite affix speed/damage multipliers (Enemy.gd _apply_elite_affix).</summary>
        public static void ApplyEliteAffix(EnemyStats stats, string kind, string affixId)
        {
            if (stats == null || kind != Elite || string.IsNullOrEmpty(affixId))
            {
                return;
            }
            EliteAffixDef data = EliteAffixCatalog.Affix(affixId);
            if (data == null)
            {
                return;
            }
            stats.MoveSpeed *= data.Speed;
            stats.ContactDamage *= data.Damage;
        }

        // --- Boss phase tables (Enemy.gd _update_boss_phase, _boss_slam_windup/_cooldown) ---

        public static float BossPhaseSpeed(int phase)
        {
            switch (phase)
            {
                case 2: return 1.55f;
                case 3: return 1.76f;
                default: return 1.38f;
            }
        }

        public static float BossPhaseContactDamage(int phase)
        {
            switch (phase)
            {
                case 2: return 27f;
                case 3: return 31f;
                default: return 24f;
            }
        }

        public static float BossSlamWindupBase(int phase)
        {
            switch (phase)
            {
                case 2: return 0.56f;
                case 3: return 0.44f;
                default: return 0.68f;
            }
        }

        public static float BossSlamCooldownBase(int phase)
        {
            switch (phase)
            {
                case 2: return 3.4f;
                case 3: return 2.8f;
                default: return 4.1f;
            }
        }

        public static float BossSlamWindup(float baseWindup, string variant)
        {
            switch (variant)
            {
                case "cinder_foundry":
                    return baseWindup * 0.88f;
                case "reactor_core":
                    return baseWindup * 1.06f;
                case "drowned_relay":
                    return baseWindup * 1.10f;
                default:
                    return baseWindup;
            }
        }

        public static float BossSlamCooldown(float baseCooldown, string variant)
        {
            switch (variant)
            {
                case "cinder_foundry":
                    return baseCooldown * 0.86f;
                case "reactor_core":
                    return baseCooldown * 1.08f;
                case "drowned_relay":
                    return baseCooldown * 1.12f;
                default:
                    return baseCooldown;
            }
        }

        public static int BossAftershockCount(int phase, string variant)
        {
            int count = phase >= 3 ? 2 : (phase >= 2 ? 1 : 0);
            if (variant == "reactor_core" && count > 0)
            {
                count += 1;
            }
            if (variant == "drowned_relay" && phase >= 3)
            {
                count += 1;
            }
            return count;
        }

        public static float BossAftershockRadiusScale(string variant)
        {
            switch (variant)
            {
                case "cinder_foundry":
                    return 1.16f;
                case "reactor_core":
                    return 0.82f;
                case "drowned_relay":
                    return 0.92f;
                default:
                    return 1f;
            }
        }

        public static float BossAftershockDamageScale(string variant)
        {
            switch (variant)
            {
                case "cinder_foundry":
                    return 1.08f;
                case "reactor_core":
                    return 0.82f;
                case "drowned_relay":
                    return 1.25f;
                default:
                    return 1f;
            }
        }

        // --- Presentation tables (Enemy.gd _build_visual / _build_hit_flash / _build_contact_shadow) ---

        public static float VisualScale(string kind, string variant = "")
        {
            switch (kind)
            {
                case Runner:
                    return 0.86f;
                case Brute:
                    return 1.22f;
                case Elite:
                    return 1.15f;
                case Charger:
                    return 1.18f;
                case Harrier:
                    return 0.94f;
                case Regenerator:
                    return 1.10f;
                case Boss:
                    float extra = 0f;
                    if (variant == "cinder_foundry") extra = 0.12f;
                    else if (variant == "reactor_core") extra = 0.04f;
                    else if (variant == "drowned_relay") extra = 0.08f;
                    return 1.82f + extra;
                default:
                    return 1f;
            }
        }

        public static float ContactShadowRadius(string kind)
        {
            switch (kind)
            {
                case Runner: return 0.36f;
                case Charger: return 0.50f;
                case Harrier: return 0.40f;
                case Regenerator: return 0.47f;
                case Brute: return 0.58f;
                case Elite: return 0.54f;
                case Boss: return 0.90f;
                default: return 0.42f;
            }
        }

        public static float HitFlashScale(string kind)
        {
            if (kind == Boss) return 1.84f;
            if (kind == Elite || kind == Brute || kind == Charger) return 1.18f;
            return 1f;
        }

        public static float MeleeStandoff(string kind)
        {
            switch (kind)
            {
                case Boss: return 1.82f;
                case Brute: return 1.42f;
                case Charger: return 1.28f;
                case Elite: return 1.22f;
                case Regenerator: return 1.16f;
                default: return 1.08f;
            }
        }

        public static float ContactAttackRange(string kind)
        {
            return MeleeStandoff(kind) + (kind == Boss || kind == Brute ? 0.24f : 0.20f);
        }

        public static float ProjectileHitRadius(string kind)
        {
            switch (kind)
            {
                case Boss: return MaxProjectileHitRadius;
                case Brute: return 0.56f;
                case Charger: return 0.51f;
                case Elite: return 0.48f;
                case Regenerator: return 0.43f;
                case Runner:
                case Harrier:
                    return 0.32f;
                default:
                    return 0.34f;
            }
        }

        public static float SeparationRadius(string kind)
        {
            return (kind == Boss || kind == Brute || kind == Charger) ? 2.05f : 1.62f;
        }

        public static float SeparationWeight(string kind)
        {
            if (kind == Boss) return 0.88f;
            if (kind == Harrier) return 1.62f;
            return 1.56f;
        }

        public static float TurnRate(string kind)
        {
            if (kind == Runner || kind == Harrier) return 13f;
            if (kind == Brute || kind == Elite) return 6.8f;
            if (kind == Boss) return 5.4f;
            return 9f;
        }

        public static float AnimationPaceMultiplier(string kind)
        {
            if (kind == Boss) return 0.82f;
            if (kind == Brute) return 0.90f;
            return 1f;
        }

        public static float ShockResistance(string kind)
        {
            if (kind == Boss) return 0.45f;
            if (kind == Elite) return 0.65f;
            return 1f;
        }

        // --- Colors (Enemy.gd _boss_accent_color/_boss_core_color/_boss_phase_color) ---

        public static Color BossAccentColor(string variant)
        {
            switch (variant)
            {
                case "cinder_foundry": return new Color(1f, 0.32f, 0.08f);
                case "reactor_core": return new Color(0.20f, 0.96f, 0.54f);
                case "drowned_relay": return new Color(0.46f, 0.64f, 1f);
                default: return new Color(0.74f, 0.40f, 1f);
            }
        }

        public static Color BossCoreColor(string variant)
        {
            switch (variant)
            {
                case "cinder_foundry": return new Color(1f, 0.22f, 0.025f);
                case "reactor_core": return new Color(0.18f, 0.95f, 0.52f);
                case "drowned_relay": return new Color(0.72f, 0.88f, 1f);
                default: return new Color(0.90f, 0.76f, 1f);
            }
        }

        public static Color BossPhaseColor(string variant, int phase)
        {
            switch (variant)
            {
                case "cinder_foundry":
                    if (phase == 2) return new Color(1f, 0.16f, 0.02f);
                    if (phase >= 3) return new Color(1f, 0.66f, 0.12f);
                    return new Color(1f, 0.40f, 0.04f);
                case "reactor_core":
                    if (phase == 2) return new Color(0.08f, 0.82f, 0.92f);
                    if (phase >= 3) return new Color(0.86f, 0.26f, 1f);
                    return new Color(0.22f, 1f, 0.58f);
                case "drowned_relay":
                    if (phase == 2) return new Color(0.64f, 0.42f, 1f);
                    if (phase >= 3) return new Color(0.86f, 0.92f, 1f);
                    return new Color(0.42f, 0.56f, 1f);
                default:
                    if (phase == 2) return new Color(1f, 0.28f, 0.72f);
                    if (phase >= 3) return new Color(0.96f, 0.96f, 1f);
                    return new Color(0.72f, 0.36f, 1f);
            }
        }

        /// <summary>Archetype accent used by enemy armor, signature glow and the shambler eye beacon.</summary>
        public static Color ArchetypeAccent(string kind, string variant, string eliteAffix, bool bountyTarget)
        {
            Color accent = new Color(0.82f, 0.18f, 0.10f);
            switch (kind)
            {
                case Runner: accent = new Color(0.58f, 1f, 0.18f); break;
                case Brute: accent = new Color(1f, 0.28f, 0.10f); break;
                case Charger: accent = new Color(1f, 0.32f, 0.08f); break;
                case Harrier: accent = new Color(0.12f, 0.82f, 1f); break;
                case Elite: accent = new Color(0.72f, 0.30f, 1f); break;
                case Regenerator: accent = new Color(0.18f, 1f, 0.48f); break;
                case Boss: accent = BossAccentColor(variant); break;
            }
            if (kind == Elite && !string.IsNullOrEmpty(eliteAffix))
            {
                EliteAffixDef affixData = EliteAffixCatalog.Affix(eliteAffix);
                if (affixData != null)
                {
                    accent = affixData.Tint;
                }
            }
            if (bountyTarget)
            {
                accent = new Color(1f, 0.80f, 0.22f);
            }
            return accent;
        }
    }
}
