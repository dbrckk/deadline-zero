using DeadlineZero.Data;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Weapon stat block, target leading and volley firing ported from Player.gd
    /// (weapon fields, _apply_weapon_profile_data, _shot_interval/_shot_damage,
    /// _predicted_shot_direction, _fire_at) and Projectile.gd protocol payload defaults.
    /// Stat mutation is driven by PlayerController.ConfigureLoadout / ApplyUpgrade.
    /// </summary>
    public class WeaponController
    {
        public const string PROFILE_VANGUARD = "vanguard";
        public const string PROFILE_SCATTER = "scatter";
        public const string PROFILE_RAIL = "rail";
        public const string PROFILE_INFERNO = "inferno";
        public const string PROFILE_CRYO = "cryo";
        public const string PROFILE_ARC = "arc";

        public static readonly string[] ProfileIds =
        {
            PROFILE_VANGUARD,
            PROFILE_SCATTER,
            PROFILE_RAIL,
            PROFILE_INFERNO,
            PROFILE_CRYO,
            PROFILE_ARC
        };

        public const float BASE_DAMAGE = 26f;
        public const float BASE_FIRE_INTERVAL = 0.34f;
        public const float BASE_PROJECTILE_SPEED = 19f;
        public const int BASE_MULTISHOT = 1;
        public const float BASE_SPREAD_DEGREES = 7f;
        public const float BASE_CRITICAL_CHANCE = 0.08f;
        public const int MAX_MULTISHOT = 5;
        public const float MIN_CATALOG_FIRE_INTERVAL = 0.07f;
        public const float MAX_SLOW_RATIO = 0.6f;
        public const float MAX_CRITICAL_CHANCE = 0.75f;
        public const float BASE_MUZZLE_FORWARD_OFFSET = 0.12f;

        public const float OVERDRIVE_FIRE_INTERVAL_MULT = 0.84f;
        public const float OVERDRIVE_DAMAGE_MULT = 1.12f;
        public const float AIM_LEAD_MAX_SECONDS = 0.42f;
        public const float AIM_LEAD_MAX_DISTANCE = 1.8f;
        public const float CRITICAL_DAMAGE_MULT = 1.75f;

        public const int PROTOCOL_RAIL_PIERCE = 2;
        public const float PROTOCOL_INFERNO_SPLASH_RADIUS = 1.85f;
        public const int PROTOCOL_ARC_CHAIN_TARGETS = 2;
        public const float PROTOCOL_CRYO_SLOW_MULTIPLIER = 0.62f;
        public const float PROTOCOL_CRYO_SLOW_DURATION = 1.6f;
        public const float PROTOCOL_INFERNO_BURN_RATIO = 0.16f;
        public const float PROTOCOL_INFERNO_SPLASH_RATIO = 0.45f;

        public const float SLOW_BONUS_BASE_DURATION = 1.6f;
        public const float SPLASH_BONUS_BASE_RADIUS = 1.8f;
        public const float DEFAULT_PROJECTILE_RADIUS = 0.34f;

        private static readonly Color OverdriveShotTint = new Color(1f, 0.78f, 0.26f);
        private static readonly Color EvolutionShotTint = new Color(1f, 0.82f, 0.32f);

        public string ProfileId { get; private set; } = PROFILE_VANGUARD;
        public Color Tint { get; private set; } = new Color(0.18f, 0.90f, 1f);

        /// <summary>Base weapon damage (weapon_damage in Player.gd).</summary>
        public float Damage { get; private set; } = BASE_DAMAGE;

        public float FireInterval { get; private set; } = BASE_FIRE_INTERVAL;
        public float ProjectileSpeed { get; private set; } = BASE_PROJECTILE_SPEED;
        public int Multishot { get; private set; } = BASE_MULTISHOT;
        public float SpreadDegrees { get; private set; } = BASE_SPREAD_DEGREES;

        public int BonusPierce { get; private set; }
        public int BonusChainTargets { get; private set; }
        public float BurnRatio { get; private set; }
        public float SlowRatio { get; private set; }
        public float SlowDurationBonus { get; private set; }
        public float SplashRadiusBonus { get; private set; }
        public float SplashRatioBonus { get; private set; }
        public float GiantSlayerMultiplier { get; private set; } = 1f;
        public float CriticalChance { get; private set; } = BASE_CRITICAL_CHANCE;

        /// <summary>Countdown until the next auto-fire volley (fire_clock).</summary>
        public float FireClock { get; set; }

        public bool OverdriveActive { get; set; }
        public bool EvolutionActive { get; set; }

        public float ShotInterval
        {
            get { return FireInterval * (OverdriveActive ? OVERDRIVE_FIRE_INTERVAL_MULT : 1f); }
        }

        public float ShotDamage
        {
            get { return Damage * (OverdriveActive ? OVERDRIVE_DAMAGE_MULT : 1f); }
        }

        public Color ShotTint
        {
            get
            {
                Color tint = Tint;
                if (OverdriveActive)
                {
                    tint = Color.Lerp(tint, OverdriveShotTint, 0.62f);
                }
                else if (EvolutionActive)
                {
                    tint = Color.Lerp(tint, EvolutionShotTint, 0.35f);
                }
                return tint;
            }
        }

        public void ResetBase()
        {
            ProfileId = PROFILE_VANGUARD;
            Tint = new Color(0.18f, 0.90f, 1f);
            Damage = BASE_DAMAGE;
            FireInterval = BASE_FIRE_INTERVAL;
            ProjectileSpeed = BASE_PROJECTILE_SPEED;
            Multishot = BASE_MULTISHOT;
            SpreadDegrees = BASE_SPREAD_DEGREES;
            BonusPierce = 0;
            BonusChainTargets = 0;
            BurnRatio = 0f;
            SlowRatio = 0f;
            SlowDurationBonus = 0f;
            SplashRadiusBonus = 0f;
            SplashRatioBonus = 0f;
            GiantSlayerMultiplier = 1f;
            CriticalChance = BASE_CRITICAL_CHANCE;
            FireClock = 0f;
            OverdriveActive = false;
            EvolutionActive = false;
        }

        public void Tick(float delta)
        {
            FireClock -= delta;
        }

        /// <summary>Player._apply_weapon_profile_data — applied once during ConfigureLoadout.</summary>
        public void ApplyProfileData(string profileId, WeaponProfileDef data)
        {
            if (data == null)
            {
                return;
            }
            ProfileId = profileId;
            Tint = data.Tint;

            Damage *= data.DamageMultiplier;
            ProjectileSpeed *= data.ProjectileSpeedMultiplier;

            float intervalMultiplier = data.FireIntervalMultiplier;
            FireInterval *= intervalMultiplier;
            if (data.FireIntervalFloor.HasValue)
            {
                FireInterval = Mathf.Max(data.FireIntervalFloor.Value, FireInterval);
            }
            if (data.FireIntervalCap.HasValue)
            {
                FireInterval = Mathf.Min(data.FireIntervalCap.Value, FireInterval);
            }

            if (data.MultishotSet.HasValue)
            {
                Multishot = (int)data.MultishotSet.Value;
            }
            else if (data.MultishotAdd.HasValue)
            {
                float cap = data.MultishotCap.HasValue ? data.MultishotCap.Value : MAX_MULTISHOT;
                Multishot = Mathf.Min(Multishot + (int)data.MultishotAdd.Value, (int)cap);
            }

            if (data.SpreadSet.HasValue)
            {
                SpreadDegrees = data.SpreadSet.Value;
            }
            if (data.SpreadMin.HasValue)
            {
                SpreadDegrees = Mathf.Max(SpreadDegrees, data.SpreadMin.Value);
            }
            if (data.SpreadMax.HasValue)
            {
                SpreadDegrees = Mathf.Min(SpreadDegrees, data.SpreadMax.Value);
            }
        }

        /// <summary>Hero damage/fire-rate modifiers (HeroDef.DamageMult / FireIntervalMult).</summary>
        public void ApplyHeroModifiers(float damageMult, float fireIntervalMult)
        {
            Damage *= damageMult;
            FireInterval *= fireIntervalMult;
        }

        /// <summary>Weapon mastery bonuses at loadout level 5.</summary>
        public void ApplyMastery(MasteryDef bonus)
        {
            if (bonus == null)
            {
                return;
            }
            Damage *= bonus.BonusValue("damage_mult", 1f);
            ProjectileSpeed *= bonus.BonusValue("projectile_speed_mult", 1f);
            Multishot = Mathf.Min(MAX_MULTISHOT, Multishot + bonus.BonusInt("multishot_add", 0));
            BonusPierce += bonus.BonusInt("pierce_add", 0);
            BonusChainTargets += bonus.BonusInt("chain_add", 0);
            BurnRatio += bonus.BonusValue("burn_add", 0f);
            SlowRatio = Mathf.Min(MAX_SLOW_RATIO, SlowRatio + bonus.BonusValue("slow_add", 0f));
            SlowDurationBonus += bonus.BonusValue("slow_duration_add", 0f);
            SplashRadiusBonus += bonus.BonusValue("splash_radius_add", 0f);
        }

        /// <summary>
        /// Applies one effective catalog mod key. Returns true when the key belongs to the weapon;
        /// false lets PlayerController apply the survival/utility keys.
        /// </summary>
        public bool ApplyCatalogMod(string key, float value)
        {
            switch (key)
            {
                case "damage_mult":
                    Damage *= value;
                    return true;
                case "fire_interval_mult":
                    FireInterval = Mathf.Max(MIN_CATALOG_FIRE_INTERVAL, FireInterval * value);
                    return true;
                case "multishot_add":
                    Multishot = Mathf.Min(MAX_MULTISHOT, Multishot + (int)value);
                    return true;
                case "pierce_add":
                    BonusPierce += (int)value;
                    return true;
                case "projectile_speed_mult":
                    ProjectileSpeed *= value;
                    return true;
                case "burn_add":
                    BurnRatio += value;
                    return true;
                case "slow_add":
                    SlowRatio = Mathf.Min(MAX_SLOW_RATIO, SlowRatio + value);
                    return true;
                case "slow_duration_add":
                    SlowDurationBonus += value;
                    return true;
                case "chain_add":
                    BonusChainTargets += (int)value;
                    return true;
                case "splash_radius_add":
                    SplashRadiusBonus += value;
                    return true;
                case "splash_ratio_add":
                    SplashRatioBonus += value;
                    return true;
                case "crit_add":
                    CriticalChance = Mathf.Min(MAX_CRITICAL_CHANCE, CriticalChance + value);
                    return true;
                case "giant_add":
                    GiantSlayerMultiplier += value;
                    return true;
                default:
                    return false;
            }
        }

        public void MultiplyDamage(float multiplier)
        {
            Damage *= multiplier;
        }

        public void ScaleFireInterval(float floor, float multiplier)
        {
            FireInterval = Mathf.Max(floor, FireInterval * multiplier);
        }

        public void MultiplyProjectileSpeed(float multiplier)
        {
            ProjectileSpeed *= multiplier;
        }

        public void AddMultishot(int amount, int cap = MAX_MULTISHOT)
        {
            Multishot = Mathf.Min(Multishot + amount, cap);
        }

        /// <summary>Projectile.gd protocol pierce budget (2 for rail, else 0).</summary>
        public static int ProtocolPierceBudget(string profile)
        {
            return profile == PROFILE_RAIL ? PROTOCOL_RAIL_PIERCE : 0;
        }

        /// <summary>Projectile.gd protocol splash radius (1.85 for inferno, else 0).</summary>
        public static float ProtocolSplashRadius(string profile)
        {
            return profile == PROFILE_INFERNO ? PROTOCOL_INFERNO_SPLASH_RADIUS : 0f;
        }

        /// <summary>Projectile.gd protocol chain targets (2 for arc, else 0).</summary>
        public static int ProtocolChainTargets(string profile)
        {
            return profile == PROFILE_ARC ? PROTOCOL_ARC_CHAIN_TARGETS : 0;
        }

        /// <summary>Projectile.gd protocol slow: (multiplier, duration) — cryo (0.62, 1.6), else (1, 0).</summary>
        public static Vector2 ProtocolSlow(string profile)
        {
            return profile == PROFILE_CRYO
                ? new Vector2(PROTOCOL_CRYO_SLOW_MULTIPLIER, PROTOCOL_CRYO_SLOW_DURATION)
                : new Vector2(1f, 0f);
        }

        /// <summary>
        /// Player._predicted_shot_direction: two cheap flight-time estimates, no physics query.
        /// Aim origin is the shared barrel base (before the 0.12 forward offset).
        /// </summary>
        public Vector3 PredictedShotDirection(IEnemyTarget enemy, Vector3 muzzleBasePosition)
        {
            if (enemy == null)
            {
                return Vector3.zero;
            }
            Vector3 offset = enemy.Position - muzzleBasePosition;
            offset.y = 0f;
            if (offset.sqrMagnitude <= 0.0001f)
            {
                return Vector3.zero;
            }

            Vector3 targetVelocity = enemy.Velocity;
            targetVelocity.y = 0f;
            if (!enemy.CombatEnabled || enemy.ImmobilizedForAim)
            {
                targetVelocity = Vector3.zero;
            }

            float shotSpeed = Mathf.Max(ProjectileSpeed, 0.01f);
            float travelTime = Mathf.Min(offset.magnitude / shotSpeed, AIM_LEAD_MAX_SECONDS);
            travelTime = Mathf.Min((offset + targetVelocity * travelTime).magnitude / shotSpeed, AIM_LEAD_MAX_SECONDS);
            Vector3 lead = Vector3.ClampMagnitude(targetVelocity * travelTime, AIM_LEAD_MAX_DISTANCE);
            return (offset + lead).normalized;
        }

        /// <summary>
        /// Player._fire_at projectile creation loop. Each pellet starts at the same barrel base
        /// plus its own 0.12 forward offset. Returns the number of projectiles requested.
        /// </summary>
        public int FireVolley(ProjectilePool pool, Vector3 muzzleBasePosition, Vector3 baseDirection)
        {
            if (pool == null || baseDirection.sqrMagnitude < 0.0001f)
            {
                return 0;
            }
            Color tint = ShotTint;
            int count = Mathf.Max(1, Multishot);
            int spawned = 0;
            for (int i = 0; i < count; i++)
            {
                float offset = (float)i - (float)(count - 1) * 0.5f;
                Vector3 direction = Quaternion.AngleAxis(offset * SpreadDegrees, Vector3.up) * baseDirection;
                Vector3 origin = muzzleBasePosition + direction * BASE_MUZZLE_FORWARD_OFFSET;
                pool.SpawnAllied(
                    origin,
                    direction,
                    ProjectileSpeed,
                    ShotDamage,
                    tint,
                    ProfileId,
                    BonusPierce,
                    BonusChainTargets,
                    CriticalChance,
                    BurnRatio,
                    SlowRatio,
                    SlowDurationBonus,
                    GiantSlayerMultiplier,
                    SplashRadiusBonus,
                    SplashRatioBonus);
                spawned++;
            }
            return spawned;
        }
    }
}
