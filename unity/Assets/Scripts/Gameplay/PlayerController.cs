using System;
using System.Collections.Generic;
using DeadlineZero.Data;
using DeadlineZero.Visuals;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Port of godot/scripts/Player.gd (DZPlayer): survivor movement, dash, auto-fire,
    /// loadout/masteries, upgrades, health/damage/death events and pulse hook.
    /// URP visuals are code-built placeholders; animation is exposed through AnimationRequested.
    /// </summary>
    public class PlayerController : MonoBehaviour, IDamageableTarget
    {
        public const float DEFAULT_HERO_MAX_HEALTH = 110f;
        public const float DEFAULT_MOVE_SPEED = 6.2f;
        public const float MOVE_ACCELERATION = 46f;
        public const float MOVE_DECELERATION = 62f;
        public const float MOVE_TURN_ACCELERATION = 78f;
        public const float MOVE_LEAN_ROLL_DEGREES = 4.2f;
        public const float MOVE_LEAN_PITCH_DEGREES = 2.4f;
        public const float COMBAT_TURN_RESPONSE = 17f;
        public const float LOCOMOTION_TURN_RESPONSE = 10f;
        public const float TARGET_REFRESH_INTERVAL = 0.08f;
        public const float TARGET_SWITCH_RATIO = 0.78f;
        public const float TARGET_ACQUIRE_RADIUS = 18f;
        public const float ARENA_HALF_EXTENT = 30f;

        public const float DASH_COOLDOWN_SECONDS = 2.2f;
        public const float DASH_DURATION_SECONDS = 0.16f;
        public const float DASH_SPEED = 18f;
        public const float DASH_INVULNERABILITY_SECONDS = 0.24f;
        public const float DASH_END_SPEED_MULTIPLIER = 1.05f;
        public const float DASH_SHOCK_RADIUS = 2.4f;
        public const float DASH_SHOCK_HIT_HEIGHT = 0.70f;
        public const float DASH_ACTION_LOCK = 0.26f;
        public const float VICTORY_ACTION_LOCK = 2.4f;

        public const float DAMAGE_INVULNERABILITY_SECONDS = 0.18f;
        public const float SECOND_WIND_HEAL_RATIO = 0.38f;
        public const float SECOND_WIND_INVULNERABILITY = 1.25f;
        public const float SECOND_WIND_RADIUS = 4.2f;
        public const float SECOND_WIND_DAMAGE = 22f;
        public const float SECOND_WIND_SHOCK = 1.35f;

        public const float HIT_REACTION_SECONDS = 0.12f;
        public const float HIT_FLASH_SECONDS = 0.12f;
        public const float REGEN_TICK_SECONDS = 0.25f;
        public const float BASE_XP_MAGNET_RADIUS = 5f;
        public const float RUN_ANIM_SPEED_THRESHOLD = 0.28f;
        public const float LEAN_RESPONSE = 12f;

        public const float MIN_DAMAGE_TAKEN_MULT = 0.55f;
        public const float MIN_DASH_COOLDOWN_MULT = 0.45f;
        public const float HERO_LEVEL_HEALTH_STEP = 0.08f;
        public const float WEAPON_LEVEL_DAMAGE_STEP = 0.08f;
        public const float EVOLUTION_ACCENT_BLEND = 0.28f;

        public const float PULSE_LEVEL_DAMAGE_STEP = 0.20f;
        public const float PULSE_LEVEL_RADIUS_STEP = 0.025f;
        public const float PULSE_OVERDRIVE_TICK_MULT = 1.30f;

        public static readonly Vector3 DEFAULT_MUZZLE_LOCAL = new Vector3(0.33f, 0.98f, -0.90f);
        public static readonly Vector3 NO_DAMAGE_SOURCE = new Vector3(0f, -9999f, 0f);
        private static readonly Color BodyBaseColor = new Color(0.10f, 0.20f, 0.25f);
        private static readonly Color EvolutionAccent = new Color(1f, 0.84f, 0.36f);
        private static readonly Color OverdriveAuraColor = new Color(1f, 0.78f, 0.26f, 0.30f);
        private static readonly Color HitFlashColor = new Color(1f, 0.25f, 0.15f);

        private readonly Dictionary<string, int> _upgradeStacks = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<string, bool> _appliedProtocols = new Dictionary<string, bool>(StringComparer.Ordinal);
        private readonly List<IEnemyTarget> _pulseScratch = new List<IEnemyTarget>(64);

        private TouchInput _touchInput;
        private Transform _visualRoot;
        private Transform _weaponHolder;
        private string _weaponHolderProfile = "";
        private GameObject _overdriveAura;
        private Light _heroFillLight;
        private Material _bodyMaterial;
        private DzEnemyAnimator _animator;
        private string _builtHeroId = "";
        private float _leanPitch;
        private float _leanRoll;
        private float _recoil;
        private float _regenAccumulator;
        private float _hitFlashLeft;
        private IEnemyTarget _currentTarget;
        private IEnemyTarget _nearestThreat;
        private float _targetRefreshClock;

        /// <summary>Shared barrel base in local space (Godot muzzle_local).</summary>
        public Vector3 MuzzleLocal = DEFAULT_MUZZLE_LOCAL;

        public WeaponController Weapon { get; private set; }
        public PulseSkill Pulse { get; private set; }

        /// <summary>Run level (Main.level), drives pulse scaling. Set by RunSession.</summary>
        public int Level { get; set; } = 1;

        public string HeroId { get; private set; } = "rook";
        public Color HeroAccent { get; private set; } = new Color(0.18f, 0.90f, 1f);
        public bool HeroMasteryUnlocked { get; private set; }
        public string HeroMasteryTitle { get; private set; } = "";
        public bool WeaponMasteryUnlocked { get; private set; }
        public string WeaponMasteryTitle { get; private set; } = "";
        public bool EvolutionActive { get; private set; }
        public string EvolutionTitle { get; private set; } = "";
        public string WeaponAffinity { get; private set; } = "";

        public float MaxHealth { get; private set; } = DEFAULT_HERO_MAX_HEALTH;
        public float Health { get; private set; } = DEFAULT_HERO_MAX_HEALTH;
        private float _stepDustDistance;

        public float MoveSpeed { get; private set; } = DEFAULT_MOVE_SPEED;
        public float Invulnerability { get; set; }
        public int ReviveCharges { get; private set; }
        public Vector3 LastDamageSource { get; private set; } = NO_DAMAGE_SOURCE;

        public bool CombatEnabled { get; private set; } = true;
        public bool OverdriveActive { get; private set; }
        public bool ReducedFlashes { get; private set; }

        public float DashCooldown { get; private set; }
        public float DashTimeLeft { get; private set; }
        public Vector3 DashDirection { get; private set; }
        public float DashCooldownMultiplier { get; private set; } = 1f;
        public bool DashReady
        {
            get { return DashCooldown <= 0f; }
        }
        public bool IsDashing
        {
            get { return DashTimeLeft > 0f; }
        }

        public float DashShockDamage { get; private set; }
        public float DashShockStun { get; private set; }
        public float HealOnKill { get; private set; }
        public float MedkitHealMultiplier { get; private set; } = 1f;
        public float DamageTakenMultiplier { get; private set; } = 1f;
        public float HealthRegenPerSecond { get; private set; }
        public float XpGainMultiplier { get; private set; } = 1f;
        public float XpMagnetMultiplier { get; private set; } = 1f;

        public Vector3 Velocity { get; private set; }
        public Vector2 LastMoveInput { get; private set; }
        public Vector2 TouchMove { get; private set; }

        public float ActionAnimLock { get; private set; }
        public string CurrentAnimation { get; private set; } = "";
        public float AnimationSpeedScale { get; set; } = 1f;
        public float HitReactionLeft { get; private set; }
        public float HitFlashLeft
        {
            get { return _hitFlashLeft; }
        }

        public IEnemyTarget CurrentTarget
        {
            get { return _currentTarget; }
        }

        public IEnemyTarget NearestThreat
        {
            get { return _nearestThreat; }
        }

        public Dictionary<string, int> UpgradeStacks
        {
            get { return _upgradeStacks; }
        }

        public IDictionary<string, bool> AppliedProtocols
        {
            get { return _appliedProtocols; }
        }

        public float WeaponDamage
        {
            get { return Weapon != null ? Weapon.Damage : 0f; }
        }

        public float FireInterval
        {
            get { return Weapon != null ? Weapon.FireInterval : 0f; }
        }

        public string WeaponProfile
        {
            get { return Weapon != null ? Weapon.ProfileId : WeaponController.PROFILE_VANGUARD; }
        }

        public Color WeaponTint
        {
            get { return Weapon != null ? Weapon.Tint : Color.white; }
        }

        public int Multishot
        {
            get { return Weapon != null ? Weapon.Multishot : 1; }
        }

        public float SpreadDegrees
        {
            get { return Weapon != null ? Weapon.SpreadDegrees : 0f; }
        }

        public float PulseCooldownLeft
        {
            get { return Pulse != null ? Pulse.CooldownLeft : 0f; }
        }

        public bool PulseReady
        {
            get { return Pulse != null && Pulse.Ready; }
        }

        /// <summary>Optional explicit projectile pool; otherwise ProjectilePool.Ensure() is used.</summary>
        public ProjectilePool Pool { get; set; }

        public event Action<float, float> HealthChanged;
        public event Action<float, Vector3> Damaged;
        public event Action Died;
        public event Action<Vector3> SecondWindTriggered;
        public event Action<string> AnimationRequested;
        public event Action<Vector3> DashStarted;
        public event Action<Vector3> DashShockTriggered;
        public event Action<bool> OverdriveChanged;
        public event Action ShotFired;
        public event Action<Vector3, float, float, int> PulseTriggered;

        /// <summary>IDamageableTarget: world position used by enemy telegraphed attacks.</summary>
        public Vector3 TargetPosition
        {
            get { return transform.position; }
        }

        private void Awake()
        {
            Weapon = new WeaponController();
            Pulse = new PulseSkill();
            ConfigureLoadout("rook", "vanguard", 0, 0, null);
            BuildVisual();
        }

        private void OnDestroy()
        {
            if (_touchInput != null)
            {
                _touchInput.DashRequested -= OnTouchDashRequested;
                _touchInput.PulseRequested -= OnTouchPulseRequested;
            }
        }

        /// <summary>Wires TouchInput dash/pulse events; stick movement is read from TouchInput.Move.</summary>
        public void AttachTouchInput(TouchInput input)
        {
            if (_touchInput == input)
            {
                return;
            }
            if (_touchInput != null)
            {
                _touchInput.DashRequested -= OnTouchDashRequested;
                _touchInput.PulseRequested -= OnTouchPulseRequested;
            }
            _touchInput = input;
            if (_touchInput != null)
            {
                _touchInput.DashRequested += OnTouchDashRequested;
                _touchInput.PulseRequested += OnTouchPulseRequested;
            }
        }

        private void OnTouchDashRequested(Vector2 direction)
        {
            RequestDash(direction);
        }

        private void OnTouchPulseRequested()
        {
            int affected;
            TryTriggerPulse(out affected);
        }

        /// <summary>Player.configure_loadout — hero/weapon levels, workshop ranks and masteries.</summary>
        public void ConfigureLoadout(
            string heroChoice,
            string weaponChoice,
            int heroLevel,
            int weaponLevel,
            IDictionary<string, int> workshop = null)
        {
            if (Weapon == null)
            {
                Weapon = new WeaponController();
            }
            if (Pulse == null)
            {
                Pulse = new PulseSkill();
            }
            Weapon.ResetBase();
            HeroDef hero = LoadoutCatalog.Hero(heroChoice);
            WeaponDef weapon = LoadoutCatalog.Weapon(weaponChoice);

            HeroId = LoadoutCatalog.HasHero(heroChoice) ? heroChoice : "rook";
            HeroAccent = hero.Accent;
            OverdriveActive = false;
            EvolutionActive = false;
            EvolutionTitle = "";
            _upgradeStacks.Clear();
            _appliedProtocols.Clear();
            ReviveCharges = 0;
            DamageTakenMultiplier = 1f;
            HealthRegenPerSecond = 0f;
            XpGainMultiplier = 1f;
            XpMagnetMultiplier = 1f;
            _regenAccumulator = 0f;
            HitReactionLeft = 0f;
            _hitFlashLeft = 0f;
            Invulnerability = 0f;
            DashCooldown = 0f;
            DashTimeLeft = 0f;
            DashDirection = Vector3.zero;
            Velocity = Vector3.zero;

            int platingRank = Mathf.Clamp(GetWorkshopRank(workshop, "plating"), 0, WorkshopCatalog.MAX_RANK);
            MaxHealth = hero.MaxHealth * (1f + HERO_LEVEL_HEALTH_STEP * heroLevel)
                + WorkshopCatalog.PLATING_HP_PER_RANK * platingRank;
            Health = MaxHealth;
            MoveSpeed = hero.MoveSpeed;
            Weapon.ApplyHeroModifiers(hero.DamageMult, hero.FireIntervalMult);

            DashCooldownMultiplier = 1f;
            HealOnKill = 0f;
            MedkitHealMultiplier = 1f;
            DashShockDamage = 0f;
            DashShockStun = 0f;
            HeroMasteryUnlocked = false;
            HeroMasteryTitle = "";
            WeaponMasteryUnlocked = false;
            WeaponMasteryTitle = "";

            Weapon.ApplyProfileData(weapon.Profile, WeaponProfiles.Profile(weapon.Profile));
            WeaponAffinity = weapon.Affinity;
            Weapon.MultiplyDamage(1f + WEAPON_LEVEL_DAMAGE_STEP * weaponLevel);
            if (weaponLevel >= LoadoutCatalog.MAX_LEVEL)
            {
                WeaponMasteryUnlocked = true;
                WeaponMasteryTitle = weapon.Mastery != null ? weapon.Mastery.Title : "";
                Weapon.ApplyMastery(weapon.Mastery);
            }

            int ballisticsRank = Mathf.Clamp(GetWorkshopRank(workshop, "ballistics"), 0, WorkshopCatalog.MAX_RANK);
            Weapon.MultiplyDamage(1f + WorkshopCatalog.BALLISTICS_DAMAGE_PER_RANK * ballisticsRank);

            if (heroLevel >= LoadoutCatalog.MAX_LEVEL && hero.Mastery != null)
            {
                HeroMasteryUnlocked = true;
                HeroMasteryTitle = hero.Mastery.Title;
                MasteryDef bonus = hero.Mastery;
                MaxHealth *= bonus.BonusValue("max_health_mult", 1f);
                MaxHealth += bonus.BonusValue("max_health_add", 0f);
                Health = MaxHealth;
                MoveSpeed *= bonus.BonusValue("move_speed_mult", 1f);
                Weapon.ApplyHeroModifiers(
                    bonus.BonusValue("damage_mult", 1f),
                    bonus.BonusValue("fire_interval_mult", 1f));
                Weapon.MultiplyProjectileSpeed(bonus.BonusValue("projectile_speed_mult", 1f));
                DashCooldownMultiplier *= bonus.BonusValue("dash_cooldown_mult", 1f);
                HeroAccent = Color.Lerp(HeroAccent, EvolutionAccent, EVOLUTION_ACCENT_BLEND);
            }
            if (_visualRoot != null && _builtHeroId != HeroId)
            {
                if (_overdriveAura != null)
                {
                    if (Application.isPlaying) Destroy(_overdriveAura); else DestroyImmediate(_overdriveAura);
                    _overdriveAura = null;
                }
                if (Application.isPlaying) Destroy(_visualRoot.gameObject); else DestroyImmediate(_visualRoot.gameObject);
                _visualRoot = null;
                _weaponHolder = null;
                _weaponHolderProfile = "";
                _recoil = 0f;
                _animator = null;
                _bodyMaterial = null;
                BuildVisual();
            }
            RefreshOverdriveVisual();
            RaiseHealthChanged();
        }

        private static int GetWorkshopRank(IDictionary<string, int> workshop, string key)
        {
            if (workshop == null)
            {
                return 0;
            }
            int value;
            return workshop.TryGetValue(key, out value) ? value : 0;
        }

        /// <summary>Player.can_apply_upgrade.</summary>
        public bool CanApplyUpgrade(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return false;
            }
            if (Weapon != null && id == "multishot" && Weapon.ProfileId == WeaponController.PROFILE_RAIL)
            {
                return false;
            }
            if (UpgradeCatalog.HasUpgrade(id))
            {
                if (UpgradeCatalog.IsEvolution(id) && !UpgradeCatalog.RequirementsMet(id, _upgradeStacks))
                {
                    return false;
                }
                int owned = _upgradeStacks.ContainsKey(id) ? _upgradeStacks[id] : 0;
                UpgradeDef entry = UpgradeCatalog.Entry(id);
                return owned < (entry != null ? entry.MaxStacks : 0);
            }
            if (!id.EndsWith("_protocol", StringComparison.Ordinal))
            {
                return true;
            }
            return _appliedProtocols.Count == 0;
        }

        /// <summary>Player.apply_upgrade — applies catalog mods plus legacy/protocol upgrades.</summary>
        public bool ApplyUpgrade(string id)
        {
            if (!CanApplyUpgrade(id))
            {
                return false;
            }
            if (UpgradeCatalog.HasUpgrade(id))
            {
                ApplyCatalogUpgrade(id);
                int current = _upgradeStacks.ContainsKey(id) ? _upgradeStacks[id] : 0;
                _upgradeStacks[id] = current + 1;
                if (UpgradeCatalog.IsEvolution(id))
                {
                    EvolutionActive = true;
                    UpgradeDef entry = UpgradeCatalog.Entry(id);
                    EvolutionTitle = entry != null ? entry.Title : id;
                }
                RefreshEvolutionStyle();
                return true;
            }
            if (id.EndsWith("_protocol", StringComparison.Ordinal))
            {
                if (_appliedProtocols.ContainsKey(id))
                {
                    return false;
                }
                _appliedProtocols[id] = true;
            }
            switch (id)
            {
                case "damage":
                    Weapon.MultiplyDamage(1.25f);
                    break;
                case "rate":
                    Weapon.ScaleFireInterval(0.10f, 0.82f);
                    break;
                case "speed":
                    MoveSpeed *= 1.14f;
                    break;
                case "health":
                    MaxHealth += 30f;
                    Health = Mathf.Min(MaxHealth, Health + 30f);
                    RaiseHealthChanged();
                    break;
                case "projectile":
                    Weapon.MultiplyProjectileSpeed(1.20f);
                    break;
                case "multishot":
                    Weapon.AddMultishot(1, 5);
                    break;
                case "berserker":
                    Weapon.MultiplyDamage(1.45f);
                    MaxHealth = Mathf.Max(40f, MaxHealth * 0.85f);
                    Health = Mathf.Min(Health, MaxHealth);
                    RaiseHealthChanged();
                    break;
                case "overclock":
                    Weapon.ScaleFireInterval(0.09f, 0.72f);
                    Weapon.MultiplyDamage(0.90f);
                    break;
                case "fortress":
                    MaxHealth += 55f;
                    Health = Mathf.Min(MaxHealth, Health + 55f);
                    MoveSpeed *= 0.94f;
                    RaiseHealthChanged();
                    break;
                case "scatter_protocol":
                    Weapon.ApplyProfileData("scatter", WeaponProfiles.Profile("scatter"));
                    break;
                case "rail_protocol":
                    Weapon.ApplyProfileData("rail", WeaponProfiles.Profile("rail"));
                    break;
                case "inferno_protocol":
                    Weapon.ApplyProfileData("inferno", WeaponProfiles.Profile("inferno"));
                    break;
                case "cryo_protocol":
                    Weapon.ApplyProfileData("cryo", WeaponProfiles.Profile("cryo"));
                    break;
                case "arc_protocol":
                    Weapon.ApplyProfileData("arc", WeaponProfiles.Profile("arc"));
                    break;
            }
            RefreshWeaponVisual();
            return true;
        }

        /// <summary>Player._apply_catalog_upgrade using effective mods for the weapon affinity.</summary>
        public void ApplyCatalogUpgrade(string id)
        {
            Dictionary<string, float> mods = UpgradeCatalog.EffectiveMods(id, WeaponAffinity);
            bool healthChangedNow = false;
            foreach (KeyValuePair<string, float> pair in mods)
            {
                string key = pair.Key;
                float value = pair.Value;
                if (Weapon.ApplyCatalogMod(key, value))
                {
                    continue;
                }
                switch (key)
                {
                    case "max_health_add":
                        MaxHealth += value;
                        Health = Mathf.Min(MaxHealth, Health + value);
                        healthChangedNow = true;
                        break;
                    case "move_mult":
                        MoveSpeed *= value;
                        break;
                    case "damage_taken_mult":
                        DamageTakenMultiplier = Mathf.Max(MIN_DAMAGE_TAKEN_MULT, DamageTakenMultiplier * value);
                        break;
                    case "regen_per_second_add":
                        HealthRegenPerSecond += value;
                        break;
                    case "xp_gain_mult":
                        XpGainMultiplier *= value;
                        break;
                    case "xp_magnet_mult":
                        XpMagnetMultiplier *= value;
                        break;
                    case "dash_cooldown_mult":
                        DashCooldownMultiplier = Mathf.Max(MIN_DASH_COOLDOWN_MULT, DashCooldownMultiplier * value);
                        break;
                    case "heal_on_kill_add":
                        HealOnKill += value;
                        break;
                    case "medkit_heal_mult":
                        MedkitHealMultiplier *= value;
                        break;
                    case "dash_shock_damage_add":
                        DashShockDamage += value;
                        break;
                    case "dash_shock_stun_add":
                        DashShockStun += value;
                        break;
                    case "revive_charges_add":
                        ReviveCharges += (int)value;
                        break;
                }
            }
            if (healthChangedNow)
            {
                RaiseHealthChanged();
            }
        }

        /// <summary>Weapon mastery aura/tint hook (Player._refresh_evolution_style).</summary>
        private void RefreshEvolutionStyle()
        {
            if (Weapon != null)
            {
                Weapon.EvolutionActive = EvolutionActive;
            }
            RefreshOverdriveVisual();
        }

        public void SetReducedFlashes(bool enabled)
        {
            ReducedFlashes = enabled;
        }

        public void SetTouchMove(Vector2 value)
        {
            TouchMove = Vector2.ClampMagnitude(value, 1f);
        }

        /// <summary>Player.request_dash — 2.2 s cooldown, 0.16 s dash, 18 m/s, 0.24 s invulnerability.</summary>
        public bool RequestDash(Vector2 inputDir = default(Vector2))
        {
            if (!CombatEnabled || Health <= 0f || DashTimeLeft > 0f || DashCooldown > 0f)
            {
                return false;
            }
            Vector2 dashInput = inputDir;
            if (dashInput.sqrMagnitude <= 0.02f)
            {
                dashInput = TouchMove.sqrMagnitude > 0.02f ? TouchMove : LastMoveInput;
            }
            Vector3 direction;
            if (dashInput.sqrMagnitude > 0.02f)
            {
                direction = new Vector3(dashInput.x, 0f, dashInput.y).normalized;
            }
            else
            {
                direction = -transform.forward;
                direction.y = 0f;
                if (direction.sqrMagnitude < 0.01f)
                {
                    direction = new Vector3(0f, 0f, -1f);
                }
                direction = direction.normalized;
            }
            DashDirection = direction;
            DashTimeLeft = DASH_DURATION_SECONDS;
            DashCooldown = DASH_COOLDOWN_SECONDS * DashCooldownMultiplier;
            Invulnerability = Mathf.Max(Invulnerability, DASH_INVULNERABILITY_SECONDS);
            DzFx.DashBurst(transform.position, HeroAccent, 1.1f);
            Action<Vector3> started = DashStarted;
            if (started != null)
            {
                started(DashDirection);
            }
            ActionAnimLock = DASH_ACTION_LOCK;
            PlayAnimation("Dash", 0.06f);
            return true;
        }

        /// <summary>Player.set_overdrive — kill-chain overdrive (fire interval x0.84, damage x1.12).</summary>
        public void SetOverdrive(bool enabled)
        {
            if (enabled == OverdriveActive)
            {
                return;
            }
            OverdriveActive = enabled;
            if (Weapon != null)
            {
                Weapon.OverdriveActive = enabled;
                if (enabled)
                {
                    Weapon.FireClock = Mathf.Min(Weapon.FireClock, Weapon.ShotInterval);
                }
            }
            RefreshOverdriveVisual();
            Action<bool> handler = OverdriveChanged;
            if (handler != null)
            {
                handler(enabled);
            }
        }

        private void RefreshOverdriveVisual()
        {
            if (_overdriveAura != null)
            {
                DzGameplayVisuals.SetActive(_overdriveAura, OverdriveActive);
            }
        }

        public void SetCombatEnabled(bool enabled)
        {
            CombatEnabled = enabled;
            if (enabled)
            {
                return;
            }
            Velocity = Vector3.zero;
            TouchMove = Vector2.zero;
            DashTimeLeft = 0f;
            SetOverdrive(false);
            if (Weapon != null)
            {
                Weapon.FireClock = Mathf.Max(Weapon.FireClock, Weapon.FireInterval);
            }
            _currentTarget = null;
            _nearestThreat = null;
            _targetRefreshClock = 0f;
            _leanPitch = 0f;
            _leanRoll = 0f;
            if (_visualRoot != null)
            {
                _visualRoot.localRotation = Quaternion.identity;
            }
        }

        public void TakeDamage(float amount)
        {
            TakeDamage(amount, NO_DAMAGE_SOURCE);
        }

        /// <summary>Player.take_damage with Second Wind revive (38% HP, 1.25 s invuln, 4.2 m stun pulse).</summary>
        public void TakeDamage(float amount, Vector3 sourcePosition)
        {
            if (Invulnerability > 0f || Health <= 0f)
            {
                return;
            }
            float applied = amount * DamageTakenMultiplier;
            Health = Mathf.Max(0f, Health - applied);
            Invulnerability = DAMAGE_INVULNERABILITY_SECONDS;
            LastDamageSource = sourcePosition;
            RaiseHealthChanged();
            Action<float, Vector3> damaged = Damaged;
            if (damaged != null)
            {
                damaged(applied, sourcePosition);
            }
            _hitFlashLeft = HIT_FLASH_SECONDS;
            if (Health <= 0f && ReviveCharges > 0)
            {
                ReviveCharges -= 1;
                Health = Mathf.Max(1f, MaxHealth * SECOND_WIND_HEAL_RATIO);
                Invulnerability = SECOND_WIND_INVULNERABILITY;
                HitReactionLeft = 0f;
                RaiseHealthChanged();
                PlayAnimation("Idle_Gun");
                ApplySecondWindPulse(transform.position);
                Action<Vector3> handler = SecondWindTriggered;
                if (handler != null)
                {
                    handler(transform.position);
                }
                return;
            }
            if (Health <= 0f)
            {
                HitReactionLeft = 0f;
                PlayAnimation("Death", 0.12f);
                Action died = Died;
                if (died != null)
                {
                    died();
                }
            }
            else
            {
                HitReactionLeft = HIT_REACTION_SECONDS;
                PlayAnimation("HitReact", 0.05f);
            }
        }

        private void ApplySecondWindPulse(Vector3 at)
        {
            EnemyRegistry.Query(at, SECOND_WIND_RADIUS, _pulseScratch);
            for (int i = 0; i < _pulseScratch.Count; i++)
            {
                IEnemyTarget enemy = _pulseScratch[i];
                if (enemy == null || enemy.Dead)
                {
                    continue;
                }
                enemy.ApplyShock(SECOND_WIND_SHOCK);
                enemy.TakeDamage(SECOND_WIND_DAMAGE, false, false, at);
            }
        }

        public float Heal(float amount)
        {
            if (Health <= 0f || amount <= 0f)
            {
                return 0f;
            }
            float before = Health;
            Health = Mathf.Min(MaxHealth, Health + amount);
            if (Health > before)
            {
                RaiseHealthChanged();
            }
            return Health - before;
        }

        public void HealFull()
        {
            Health = MaxHealth;
            RaiseHealthChanged();
        }

        public void GrantInvulnerability(float seconds)
        {
            Invulnerability = Mathf.Max(Invulnerability, seconds);
        }

        public float XpMagnetRadius()
        {
            return BASE_XP_MAGNET_RADIUS * XpMagnetMultiplier;
        }

        /// <summary>
        /// Main._trigger_pulse hook: level scales damage (+20%/level) and radius (+2.5%/level),
        /// stagger 0.85 s, cooldown 12 s (PulseSkill owns the cooldown/formulas).
        /// </summary>
        public bool TryTriggerPulse()
        {
            int affected;
            return TryTriggerPulse(out affected);
        }

        public bool TryTriggerPulse(out int affected)
        {
            affected = 0;
            if (Pulse == null || Health <= 0f)
            {
                return false;
            }
            float rankScale = Mathf.Max(Level - 1, 0);
            float radius;
            float damage;
            if (!Pulse.Trigger(
                transform.position,
                1f + PULSE_LEVEL_DAMAGE_STEP * rankScale,
                1f + PULSE_LEVEL_RADIUS_STEP * rankScale,
                out radius,
                out damage))
            {
                return false;
            }
            Vector3 origin = transform.position;
            EnemyRegistry.Query(origin, radius, _pulseScratch);
            for (int i = 0; i < _pulseScratch.Count; i++)
            {
                IEnemyTarget enemy = _pulseScratch[i];
                if (enemy == null || enemy.Dead)
                {
                    continue;
                }
                enemy.ApplyShock(PulseSkill.STAGGER);
                enemy.TakeDamage(damage, false, false, NO_DAMAGE_SOURCE);
                affected++;
            }
            Action<Vector3, float, float, int> handler = PulseTriggered;
            if (handler != null)
            {
                handler(origin, radius, damage, affected);
            }
            return true;
        }

        private void RaiseHealthChanged()
        {
            Action<float, float> handler = HealthChanged;
            if (handler != null)
            {
                handler(Health, MaxHealth);
            }
        }

        private void Update()
        {
            float delta = Time.deltaTime;
            TickHitFlash(delta);
            if (!CombatEnabled || Health <= 0f)
            {
                Velocity = Vector3.zero;
                TouchMove = Vector2.zero;
                return;
            }

            Invulnerability = Mathf.Max(0f, Invulnerability - delta);
            TickRegeneration(delta);
            ActionAnimLock = Mathf.Max(0f, ActionAnimLock - delta);
            DashCooldown = Mathf.Max(0f, DashCooldown - delta);
            HitReactionLeft = Mathf.Max(0f, HitReactionLeft - delta);
            if (Weapon != null)
            {
                Weapon.Tick(delta);
            }
            if (Pulse != null)
            {
                Pulse.Tick(delta * (OverdriveActive ? PULSE_OVERDRIVE_TICK_MULT : 1f));
            }
            _targetRefreshClock = Mathf.Max(0f, _targetRefreshClock - delta);

            Vector2 input = ReadMoveInput();
            LastMoveInput = input;

            bool dashEnded = false;
            if (DashTimeLeft > 0f)
            {
                DashTimeLeft = Mathf.Max(0f, DashTimeLeft - delta);
                Velocity = DashDirection * DASH_SPEED;
                dashEnded = DashTimeLeft <= 0f;
            }
            else
            {
                Velocity = SmoothedMovementVelocity(input, delta);
            }

            transform.position = transform.position + Velocity * delta;
            if (dashEnded)
            {
                Velocity = DashDirection * MoveSpeed * DASH_END_SPEED_MULTIPLIER;
                TriggerDashImpactShock();
            }
            ConstrainToArena();
            UpdateMovementLean(delta);
            UpdateFootstepDust(delta);
            if (HitReactionLeft <= 0f)
            {
                UpdateAuthoredAnimation();
            }

            IEnemyTarget target = CombatTarget();
            UpdateCombatFacing(target, delta);
            if (_animator != null)
            {
                _animator.SetAimTarget(target != null && !target.Dead,
                    target != null ? target.Position + Vector3.up * 1.15f : transform.position + transform.forward * 4f);
            }
            if (target != null && Weapon != null && Weapon.FireClock <= 0f)
            {
                FireAt(target);
                Weapon.FireClock = Weapon.ShotInterval;
            }
        }

        private Vector2 ReadMoveInput()
        {
            Vector2 input = Vector2.zero;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                input.x -= 1f;
            }
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                input.x += 1f;
            }
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                input.y -= 1f;
            }
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                input.y += 1f;
            }
            Vector2 touch = TouchMove;
            if (_touchInput != null && _touchInput.Move.sqrMagnitude > touch.sqrMagnitude)
            {
                touch = _touchInput.Move;
            }
            if (touch.sqrMagnitude > input.sqrMagnitude)
            {
                input = touch;
            }
            if (input.sqrMagnitude > 1f)
            {
                input = input.normalized;
            }
            return input;
        }

        private Vector3 SmoothedMovementVelocity(Vector2 input, float delta)
        {
            Vector2 desired = new Vector2(input.x, input.y) * MoveSpeed;
            Vector2 current = new Vector2(Velocity.x, Velocity.z);
            float rate = MOVE_ACCELERATION;
            if (input.sqrMagnitude <= 0.0001f)
            {
                rate = MOVE_DECELERATION;
            }
            else if (current.sqrMagnitude > 0.0001f && Vector2.Dot(current, desired) < 0f)
            {
                rate = MOVE_TURN_ACCELERATION;
            }
            Vector2 next = Vector2.MoveTowards(current, desired, rate * Mathf.Max(delta, 0f));
            return new Vector3(next.x, 0f, next.y);
        }

        private Vector2 MovementLeanTarget()
        {
            if (MoveSpeed <= 0.001f || Velocity.sqrMagnitude <= 0.0025f)
            {
                return Vector2.zero;
            }
            Vector3 localVelocity = transform.InverseTransformDirection(new Vector3(Velocity.x, 0f, Velocity.z));
            float strafe = Mathf.Clamp(localVelocity.x / MoveSpeed, -1f, 1f);
            float forward = Mathf.Clamp(-localVelocity.z / MoveSpeed, -1f, 1f);
            return new Vector2(
                forward * MOVE_LEAN_PITCH_DEGREES,
                -strafe * MOVE_LEAN_ROLL_DEGREES);
        }

        private void UpdateFootstepDust(float delta)
        {
            float planarSpeed = new Vector2(Velocity.x, Velocity.z).magnitude;
            if (planarSpeed > MoveSpeed * 0.35f && DashTimeLeft <= 0f)
            {
                _stepDustDistance += planarSpeed * Mathf.Max(delta, 0f);
                if (_stepDustDistance >= 1.45f)
                {
                    _stepDustDistance = 0f;
                    float side = UnityEngine.Random.value < 0.5f ? -0.16f : 0.16f;
                    Vector3 position = transform.position + transform.right * side + new Vector3(0f, 0.06f, 0f);
                    DzFx.Puff(position, new Color(0.55f, 0.57f, 0.60f, 0.30f), 0.55f);
                }
            }
            else if (planarSpeed <= 0.05f)
            {
                _stepDustDistance = Mathf.Max(0f, _stepDustDistance - Mathf.Max(delta, 0f) * 0.5f);
            }
        }

        private void UpdateMovementLean(float delta)
        {
            if (_visualRoot == null)
            {
                return;
            }
            Vector2 lean = MovementLeanTarget();
            float blend = 1f - Mathf.Exp(-Mathf.Max(delta, 0f) * LEAN_RESPONSE);
            _recoil = Mathf.Max(0f, _recoil - Mathf.Max(delta, 0f) * 8f);
            _leanPitch = Mathf.LerpAngle(_leanPitch, lean.x, blend);
            _leanRoll = Mathf.LerpAngle(_leanRoll, lean.y, blend);
            _visualRoot.localRotation = Quaternion.Euler(_leanPitch - 2.2f * _recoil, 0f, _leanRoll);
            _visualRoot.localPosition = new Vector3(0f, 0f, -0.035f * _recoil);
        }

        private void ConstrainToArena()
        {
            Vector3 position = transform.position;
            float clampedX = Mathf.Clamp(position.x, -ARENA_HALF_EXTENT, ARENA_HALF_EXTENT);
            float clampedZ = Mathf.Clamp(position.z, -ARENA_HALF_EXTENT, ARENA_HALF_EXTENT);
            if (!Mathf.Approximately(clampedX, position.x))
            {
                Velocity = new Vector3(0f, Velocity.y, Velocity.z);
            }
            if (!Mathf.Approximately(clampedZ, position.z))
            {
                Velocity = new Vector3(Velocity.x, Velocity.y, 0f);
            }
            transform.position = new Vector3(clampedX, position.y, clampedZ);
        }

        private void UpdateCombatFacing(IEnemyTarget target, float delta)
        {
            Vector3 direction = Vector3.zero;
            float response = COMBAT_TURN_RESPONSE;
            if (target != null && !target.Dead)
            {
                direction = target.Position - transform.position;
            }
            else if (Velocity.sqrMagnitude > 0.16f)
            {
                direction = new Vector3(Velocity.x, 0f, Velocity.z);
                response = LOCOMOTION_TURN_RESPONSE;
            }
            direction.y = 0f;
            if (direction.sqrMagnitude <= 0.0001f)
            {
                return;
            }
            float desiredYaw = Mathf.Atan2(-direction.x, -direction.z) * Mathf.Rad2Deg;
            float alpha = 1f - Mathf.Exp(-Mathf.Max(delta, 0f) * response);
            float currentYaw = transform.eulerAngles.y;
            float yaw = Mathf.LerpAngle(currentYaw, desiredYaw, alpha);
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        private void TickRegeneration(float delta)
        {
            if (HealthRegenPerSecond <= 0f || Health <= 0f || Health >= MaxHealth)
            {
                return;
            }
            _regenAccumulator += Mathf.Max(delta, 0f);
            if (_regenAccumulator < REGEN_TICK_SECONDS)
            {
                return;
            }
            _regenAccumulator -= REGEN_TICK_SECONDS;
            Health = Mathf.Min(MaxHealth, Health + HealthRegenPerSecond * REGEN_TICK_SECONDS);
            RaiseHealthChanged();
        }

        private void TickHitFlash(float delta)
        {
            if (_hitFlashLeft <= 0f)
            {
                return;
            }
            _hitFlashLeft = Mathf.Max(0f, _hitFlashLeft - delta);
            if (_bodyMaterial == null)
            {
                return;
            }
            float blend = Mathf.Clamp01(_hitFlashLeft / HIT_FLASH_SECONDS) * 0.85f;
            Color color = Color.Lerp(BodyBaseColor, HitFlashColor, blend);
            _bodyMaterial.color = color;
            if (_bodyMaterial.HasProperty("_BaseColor"))
            {
                _bodyMaterial.SetColor("_BaseColor", color);
            }
        }

        /// <summary>Player._combat_target: 80 ms refresh, 18 m acquire, 0.78 switch ratio.</summary>
        private IEnemyTarget CombatTarget()
        {
            float maxTargetD2 = TARGET_ACQUIRE_RADIUS * TARGET_ACQUIRE_RADIUS;
            if (_currentTarget != null && (_currentTarget.Dead ||
                (transform.position - _currentTarget.Position).sqrMagnitude > maxTargetD2))
            {
                _currentTarget = null;
                _targetRefreshClock = 0f;
            }
            if (_nearestThreat != null && (_nearestThreat.Dead ||
                (transform.position - _nearestThreat.Position).sqrMagnitude > maxTargetD2))
            {
                _nearestThreat = null;
                _targetRefreshClock = 0f;
            }
            if (_targetRefreshClock > 0f)
            {
                return _currentTarget;
            }
            _targetRefreshClock = TARGET_REFRESH_INTERVAL;
            IEnemyTarget nearest = EnemyRegistry.FindNearest(transform.position, TARGET_ACQUIRE_RADIUS);
            _nearestThreat = nearest;
            if (nearest == null)
            {
                _currentTarget = null;
                return null;
            }
            if (_currentTarget == null)
            {
                _currentTarget = nearest;
                return _currentTarget;
            }
            if (ReferenceEquals(nearest, _currentTarget))
            {
                return _currentTarget;
            }
            float currentD2 = (transform.position - _currentTarget.Position).sqrMagnitude;
            float nearestD2 = (transform.position - nearest.Position).sqrMagnitude;
            float switchThreshold = currentD2 * TARGET_SWITCH_RATIO * TARGET_SWITCH_RATIO;
            if (nearestD2 < switchThreshold)
            {
                _currentTarget = nearest;
            }
            return _currentTarget;
        }

        public Vector3 MuzzleWorldPosition()
        {
            return transform.TransformPoint(MuzzleLocal);
        }

        private void FireAt(IEnemyTarget enemy)
        {
            Vector3 muzzleBase = MuzzleWorldPosition();
            Vector3 baseDirection = Weapon.PredictedShotDirection(enemy, muzzleBase);
            if (baseDirection.sqrMagnitude < 0.01f)
            {
                return;
            }
            Action shot = ShotFired;
            if (shot != null)
            {
                shot();
            }
            _recoil = 1f;
            DzFlashLight.Flash(muzzleBase, new Color(1f, 0.78f, 0.36f), 2.0f, 6f, 0.07f);
            DzFx.Muzzle(muzzleBase, baseDirection, new Color(1f, 0.80f, 0.42f), 1f);
            if (_animator != null)
            {
                _animator.PulseRecoil(1f);
            }
            ProjectilePool pool = Pool != null ? Pool : ProjectilePool.Ensure();
            Weapon.FireVolley(pool, muzzleBase, baseDirection);
        }

        private void TriggerDashImpactShock()
        {
            if (DashShockDamage <= 0f && DashShockStun <= 0f)
            {
                return;
            }
            EnemyRegistry.Query(transform.position, DASH_SHOCK_RADIUS, _pulseScratch);
            for (int i = 0; i < _pulseScratch.Count; i++)
            {
                IEnemyTarget enemy = _pulseScratch[i];
                if (enemy == null || enemy.Dead)
                {
                    continue;
                }
                Vector3 deltaPos = enemy.Position - transform.position;
                deltaPos.y = 0f;
                if (deltaPos.sqrMagnitude > DASH_SHOCK_RADIUS * DASH_SHOCK_RADIUS)
                {
                    continue;
                }
                if (DashShockDamage > 0f)
                {
                    enemy.TakeDamage(DashShockDamage, false, false, enemy.Position + new Vector3(0f, DASH_SHOCK_HIT_HEIGHT, 0f));
                }
                if (DashShockStun > 0f && !enemy.Dead)
                {
                    enemy.ApplyShock(DashShockStun);
                }
            }
            Action<Vector3> handler = DashShockTriggered;
            if (handler != null)
            {
                handler(transform.position);
            }
        }

        private void PlayAnimation(string clipName, float fade = 0.10f)
        {
            if (clipName != "Run_Gun" && clipName != "Walk_Gun" && clipName != "Dash")
            {
                AnimationSpeedScale = 1f;
            }
            if (CurrentAnimation == clipName)
            {
                return;
            }
            CurrentAnimation = clipName;
            if (_animator != null)
            {
                _animator.Play(clipName, fade);
                _animator.SetSpeed(AnimationSpeedScale);
            }
            Action<string> handler = AnimationRequested;
            if (handler != null)
            {
                handler(clipName);
            }
        }

        /// <summary>Player.play_victory_animation hook (2.4 s action clip lock).</summary>
        public void PlayVictoryAnimation()
        {
            ActionAnimLock = VICTORY_ACTION_LOCK;
            PlayAnimation("Victory", 0.15f);
        }

        private void UpdateAuthoredAnimation()
        {
            if (ActionAnimLock > 0f)
            {
                return;
            }
            float planarSpeed = new Vector2(Velocity.x, Velocity.z).magnitude;
            if (planarSpeed <= RUN_ANIM_SPEED_THRESHOLD)
            {
                PlayAnimation("Idle_Gun", 0.14f);
                AnimationSpeedScale = 1f;
                return;
            }
            if (planarSpeed < MoveSpeed * 0.52f)
            {
                // v14: mid-speed tier uses the authored Walk_Gun cycle (less foot sliding).
                PlayAnimation("Walk_Gun", 0.14f);
                float walkFraction = Mathf.Clamp01(planarSpeed / Mathf.Max(MoveSpeed * 0.52f, 0.01f));
                float desiredWalk = Mathf.Lerp(0.82f, 1.18f, walkFraction);
                AnimationSpeedScale = Mathf.MoveTowards(AnimationSpeedScale, desiredWalk, 0.18f);
                return;
            }
            PlayAnimation("Run_Gun", 0.14f);
            float fraction = Mathf.Clamp01(planarSpeed / Mathf.Max(MoveSpeed, 0.01f));
            float desiredRate = Mathf.Lerp(0.70f, 1.12f, fraction);
            AnimationSpeedScale = Mathf.MoveTowards(AnimationSpeedScale, desiredRate, 0.18f);
        }

        private void BuildVisual()
        {
            if (_visualRoot != null)
            {
                return;
            }
            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(transform, false);
            _visualRoot = visual.transform;
            _builtHeroId = HeroId;

            GameObject survivor = DzAssetLibrary.SurvivorV2(HeroId);
            if (survivor != null)
            {
                survivor.transform.SetParent(visual.transform, false);
                survivor.transform.localPosition = Vector3.zero;
                survivor.transform.localRotation = Quaternion.identity;
                _animator = survivor.GetComponent<DzEnemyAnimator>();
                if (_animator == null)
                {
                    _animator = survivor.AddComponent<DzEnemyAnimator>();
                }
                _animator.Bind(survivor, DzAssetLibrary.SurvivorV2Clips(HeroId));
                _animator.SecondaryMotion = true;
                _animator.Play("Idle_Gun");
                DzAssetLibrary.MountHeroGear(survivor, HeroId);
                RefreshWeaponVisual();
            }
            else
            {
                Material bodyMaterial = DzGameplayVisuals.Unlit(BodyBaseColor, 0f);
                _bodyMaterial = bodyMaterial;
                DzGameplayVisuals.Part(
                    "Body", visual.transform, DzGameplayVisuals.Capsule,
                    new Vector3(0f, 0.70f, 0f), new Vector3(0.68f, 0.64f, 0.68f), bodyMaterial);

                Material visorMaterial = DzGameplayVisuals.Unlit(new Color(0.05f, 0.85f, 1f), 4.0f);
                DzGameplayVisuals.Part(
                    "Visor", visual.transform, DzGameplayVisuals.Cube,
                    new Vector3(0f, 1.34f, -0.30f), new Vector3(0.44f, 0.16f, 0.08f), visorMaterial);

                DzGameplayVisuals.Part(
                    "Gun", visual.transform, DzGameplayVisuals.Cube,
                    new Vector3(0.42f, 0.88f, -0.38f), new Vector3(0.15f, 0.14f, 0.95f), bodyMaterial,
                    Quaternion.Euler(-8f, 0f, 0f));
            }

            Material auraMaterial = DzAssetLibrary.AuraMaterial(OverdriveAuraColor, 1.9f, 2.6f, 0.8f, 2.4f, 2.0f);
            _overdriveAura = DzGameplayVisuals.Part(
                "OverdriveAura", transform, DzGameplayVisuals.Sphere,
                new Vector3(0f, 0.45f, 0f), new Vector3(1.7f, 0.28f, 1.7f), auraMaterial);
            _overdriveAura.SetActive(false);

            if (!DzPerformance.EffectsReduced() && _heroFillLight == null)
            {
                GameObject fillGo = new GameObject("HeroFillLight");
                fillGo.transform.SetParent(transform, false);
                fillGo.transform.localPosition = new Vector3(0f, 1.45f, -0.35f);
                Light fill = fillGo.AddComponent<Light>();
                fill.type = LightType.Point;
                fill.range = 4.4f;
                fill.intensity = 1.15f;
                fill.color = new Color(0.78f, 0.88f, 1.0f);
                fill.shadows = LightShadows.None;
                _heroFillLight = fill;
            }
        }

        private void RefreshWeaponVisual()
        {
            if (_visualRoot == null || Weapon == null)
            {
                return;
            }
            string profile = Weapon.ProfileId;
            if (_weaponHolder != null && _weaponHolderProfile == profile)
            {
                return;
            }
            if (_weaponHolder != null)
            {
                _weaponHolder.gameObject.SetActive(false);
                if (Application.isPlaying)
                {
                    Destroy(_weaponHolder.gameObject);
                }
                else
                {
                    DestroyImmediate(_weaponHolder.gameObject);
                }
                _weaponHolder = null;
            }
            GameObject holder = DzAssetLibrary.MountWeapon(_visualRoot.gameObject, MuzzleLocal, profile);
            _weaponHolder = holder != null ? holder.transform : null;
            _weaponHolderProfile = profile;
        }

        /// <summary>Main._on_enemy_impact style hook used by the player's shot VFX.</summary>
        public Transform VisualRoot
        {
            get { return _visualRoot; }
        }

        public float HitFlashNormalized
        {
            get { return Mathf.Clamp01(_hitFlashLeft / HIT_FLASH_SECONDS); }
        }
    }
}
