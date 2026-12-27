using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using DeadlineZero.Data;
using DeadlineZero.Visuals;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeadlineZero.Gameplay
{
    public struct EnemyHitReaction
    {
        public string Id;
        public float Punch;
        public float Flash;
        public float Duration;
        public float Recoil;
    }

    /// <summary>
    /// Port of godot/scripts/Enemy.gd (DZEnemy) for Unity URP.
    /// Behaviour is a 1:1 port of the Godot archetypes: pursuit + spatial separation and melee
    /// standoff, charger/harrier/elite/brute/boss telegraphed attacks, regenerator pulses,
    /// status effects (slow/burn/shock), hit flash + dissolve, death flow and the three boss
    /// phases with variant-specific signature rings/sigils. Presentation uses shared materials
    /// plus MaterialPropertyBlocks only (no per-instance material leaks).
    /// </summary>
    public sealed class Enemy : MonoBehaviour, IEnemyTarget
    {
        // --- Signals (Godot: died, impact, health_changed, boss_phase_changed) ---
        public event Action<int, Vector3> Died;
        public event Action<Vector3, bool, bool, bool> Impact;
        public event Action<float, float> HealthChanged;
        public event Action<int, Vector3> BossPhaseChanged;

        // Presentation / gameplay hooks for the run layer.
        public event Action<string, float> CueRequested;
        public event Action<Vector3, float> AttackImpact;
        public event Action<Enemy, Vector3, float> HarrierShot;
        public event Action<Vector3, float, float, float> BossAftershockScheduled;

        public const float ArenaHalfExtent = EnemyCatalog.ArenaHalfExtent;
        public const float BossArenaHalfExtent = EnemyCatalog.BossArenaHalfExtent;
        public const float MaxProjectileHitRadius = EnemyCatalog.MaxProjectileHitRadius;
        public const int MaxDamageNumbers = 18;
        public const float BruteSlamWindup = EnemyCatalog.BruteSlamWindup;
        public const float BruteSlamCooldown = EnemyCatalog.BruteSlamCooldown;
        public const float BruteSlamRadius = EnemyCatalog.BruteSlamRadius;
        public const float BruteSlamRecovery = EnemyCatalog.BruteSlamRecovery;
        public const float DeathDuration = 0.62f;
        public const float DissolveDelay = 0.16f;
        public const float DissolveDuration = 0.44f;
        public const float DissolveMax = 0.97f;
        public const float ChargeSpeed = 9.4f;
        public const float BurnTickInterval = 0.25f;

        /// <summary>Effects that must outlive the enemy (telegraphs, damage numbers, warnings).</summary>
        public static Transform SharedEffectsRoot;

        private static readonly List<Enemy> LiveEnemies = new List<Enemy>();
        private static int _damageNumberCount;
        private static readonly Dictionary<string, Mesh> RingMeshCache = new Dictionary<string, Mesh>();
        private static readonly Dictionary<string, Mesh> BuiltinMeshCache = new Dictionary<string, Mesh>();

        public static int LiveCount
        {
            get { return LiveEnemies.Count; }
        }

        public static IReadOnlyList<Enemy> Live
        {
            get { return LiveEnemies; }
        }

        public static int ActiveDamageNumbers
        {
            get { return _damageNumberCount; }
        }

        /// <summary>Godot _freeze_combat equivalent for the enemy group.</summary>
        public static void FreezeAllCombat()
        {
            for (int i = LiveEnemies.Count - 1; i >= 0; i--)
            {
                Enemy enemy = LiveEnemies[i];
                if (enemy != null)
                {
                    enemy.SetCombatEnabled(false);
                }
            }
        }

        public static void ResetStaticState()
        {
            LiveEnemies.Clear();
            EnemyRegistry.Clear();
            _damageNumberCount = 0;
        }

        // --- Runtime configuration ---
        public string Kind { get; private set; } = EnemyCatalog.Shambler;
        public string Variant { get; private set; } = "";
        public string EliteAffix { get; private set; } = "";
        public float MaxHealth { get; private set; } = 60f;
        public float Health { get; private set; } = 60f;
        public float MoveSpeed { get; private set; } = 2.1f;
        public float ContactDamage { get; private set; } = 8f;
        public int XpValue { get; private set; } = 2;
        public bool Dead { get; private set; }
        public bool BountyTarget { get; private set; }
        public bool SpawnSecondaryFx = true;
        public bool CombatEnabled { get; private set; } = true;

        public float AttackCooldown { get; private set; }
        public float AttackWindup { get; private set; }
        public Vector3 AttackTargetPosition { get; private set; }
        public float EliteBurstClock { get; private set; } = 2.4f;
        public float BossSlamClock { get; private set; } = 3.6f;
        public int BossPhase { get; private set; } = 1;
        public float BossPresenceClock { get; private set; }
        public string CurrentAnim { get; private set; } = "";
        public float SlowMultiplier { get; private set; } = 1f;
        public float SlowLeft { get; private set; }
        public float BurnDps { get; private set; }
        public float BurnLeft { get; private set; }
        public float BurnTickAccumulator { get; private set; }
        public float ShockLeft { get; private set; }
        public float SpecialClock { get; private set; } = 1.8f;
        public float RecoveryLeft { get; private set; }
        public float RegenerationClock { get; private set; } = 1f;
        public float RegenerationWindup { get; private set; }
        public string PendingSpecial { get; private set; } = "";
        public bool ChargeActive { get; private set; }
        public Vector3 ChargeDirection { get; private set; }
        public float ChargeLeft { get; private set; }
        public bool ChargeHit { get; private set; }
        public Vector3 Velocity { get { return _velocity; } }
        public Transform Target { get; private set; }
        public Vector3 Position { get { return transform.position; } }

        /// <summary>IEnemyTarget: true while windups/regeneration/shock root the enemy for aim leading.</summary>
        public bool ImmobilizedForAim
        {
            get { return AttackWindup > 0f || RegenerationWindup > 0f || ShockLeft > 0f; }
        }

        /// <summary>IEnemyTarget: shootable silhouette radius (Enemy.gd projectile_hit_radius).</summary>
        public float HitRadius
        {
            get { return EnemyCatalog.ProjectileHitRadius(Kind); }
        }

        private bool _autoTick = true;
        public bool AutoTick
        {
            get { return _autoTick; }
            set { _autoTick = value; }
        }

        private bool _initialized;
        private Vector3 _velocity;
        private SpatialHash<Enemy> _spatialIndex;
        private readonly List<Enemy> _separationCandidates = new List<Enemy>();

        // Target damage dispatch (interface / reflection fallback mirroring has_method("take_damage")).
        private IDamageableTarget _targetInterface;
        private MethodInfo _targetDamageTwo;
        private MethodInfo _targetDamageOne;
        private MonoBehaviour _targetBehaviour;

        // Visual state.
        private Transform _visualRoot;
        private Transform _authoredVisual;
        private DzEnemyAnimator _animator;
        private readonly List<Renderer> _authoredSkinMeshes = new List<Renderer>();
        private MaterialPropertyBlock _skinMpb;
        private float _skinFlash;
        private Vector3 _skinContactPosition;
        private float _flinch;
        private Quaternion _flinchBaseRotation = Quaternion.identity;
        private float _animHoldLeft;
        private float _hitAnimCooldown;
        private float _statusFxClock;
        private Vector3 _hitImpulse;

        private Transform _enemyArmorRoot;
        private readonly List<Renderer> _enemyArmorPieces = new List<Renderer>();

        private Transform _contactShadow;
        private MaterialPropertyBlock _shadowMpb;

        private MeshRenderer _hitFlashRenderer;
        private MaterialPropertyBlock _hitFlashMpb;

        private MeshRenderer _telegraphRenderer;
        private readonly List<MeshRenderer> _telegraphRenderers = new List<MeshRenderer>();
        private MaterialPropertyBlock _telegraphMpb;
        private GameObject _telegraphRoot;
        private GameObject _telegraphLane;
        private Coroutine _telegraphRoutine;

        private GameObject _regenerationVisual;
        private MeshRenderer _regenerationRenderer;
        private MaterialPropertyBlock _regenerationMpb;
        private Coroutine _regenerationRoutine;

        private Transform _bossAuraRoot;
        private Transform _bossAuraInner;
        private Transform _bossAuraOuter;
        private MeshRenderer _bossAuraInnerRenderer;
        private MeshRenderer _bossAuraOuterRenderer;
        private readonly List<Renderer> _bossAuraTicks = new List<Renderer>();
        private MaterialPropertyBlock _bossAuraInnerMpb;
        private MaterialPropertyBlock _bossAuraOuterMpb;
        private MaterialPropertyBlock _bossAuraTickMpb;

        private Vector3 _visualRestScale = Vector3.one;
        private Vector3 _visualRestPosition = Vector3.zero;
        private Coroutine _hitReactionRoutine;
        private Coroutine _spawnRevealRoutine;
        private readonly List<GameObject> _activeNumbers = new List<GameObject>();
        private readonly List<GameObject> _activeWarnings = new List<GameObject>();
        private Coroutine _deathDissolveRoutine;

        private static readonly Vector3 DefaultHitPosition = new Vector3(0f, -9999f, 0f);

        // ---------------------------------------------------------------------------------
        //  Configuration (Enemy.gd configure + _ready)
        // ---------------------------------------------------------------------------------

        public void Configure(string enemyKind, float difficulty, Transform chaseTarget, string variantId = "", int threatLevel = 0, string affixId = "", bool bountyTarget = false)
        {
            if (_initialized)
            {
                ClearBuiltVisualObjects();
            }
            ResetRuntimeState();

            Kind = string.IsNullOrEmpty(enemyKind) ? EnemyCatalog.Shambler : enemyKind;
            Variant = variantId ?? "";
            EliteAffix = Kind == EnemyCatalog.Elite ? (affixId ?? "") : "";
            Target = chaseTarget;
            BountyTarget = bountyTarget;
            ResolveTargetDamage();

            EnemyStats stats = EnemyCatalog.Configure(Kind, difficulty, Variant, threatLevel, EliteAffix);
            MaxHealth = stats.MaxHealth;
            Health = stats.MaxHealth;
            MoveSpeed = stats.MoveSpeed;
            ContactDamage = stats.ContactDamage;
            XpValue = stats.XpValue;

            if (!LiveEnemies.Contains(this))
            {
                LiveEnemies.Add(this);
            }
            EnemyRegistry.Register(this);
            _initialized = true;
            HealthChanged?.Invoke(Health, MaxHealth);

            BuildVisual();
            CacheAuthoredSkinMeshes();
            _hitImpulse = Vector3.zero;
            if (_authoredVisual != null)
            {
                _visualRestScale = _authoredVisual.localScale;
                _visualRestPosition = _authoredVisual.localPosition;
            }
            else if (_visualRoot != null)
            {
                _visualRestScale = _visualRoot.localScale;
                _visualRestPosition = _visualRoot.localPosition;
            }
            BuildContactShadow();
            BuildHitFlash();
            ApplyMobileShadowBudget();
            PlaySpawnReveal();
            if (Kind == EnemyCatalog.Boss || Kind == EnemyCatalog.Elite || Kind == EnemyCatalog.Brute)
            {
                PlayCue("enemy_growl", -9.5f);
            }
        }

        private void ResetRuntimeState()
        {
            Dead = false;
            CombatEnabled = true;
            AttackCooldown = 0f;
            AttackWindup = 0f;
            AttackTargetPosition = Vector3.zero;
            EliteBurstClock = 2.4f;
            BossSlamClock = 3.6f;
            BossPhase = 1;
            BossPresenceClock = 0f;
            CurrentAnim = "";
            SlowMultiplier = 1f;
            SlowLeft = 0f;
            BurnDps = 0f;
            BurnLeft = 0f;
            BurnTickAccumulator = 0f;
            ShockLeft = 0f;
            SpecialClock = 1.8f;
            RecoveryLeft = 0f;
            RegenerationClock = 1f;
            RegenerationWindup = 0f;
            PendingSpecial = "";
            ChargeActive = false;
            ChargeDirection = Vector3.zero;
            ChargeLeft = 0f;
            ChargeHit = false;
            _velocity = Vector3.zero;
            _skinFlash = 0f;
            _skinContactPosition = DefaultHitPosition;
            _skinMpb = null;
            _hitReactionRoutine = null;
            _spawnRevealRoutine = null;
            _telegraphRoutine = null;
            _regenerationRoutine = null;
            _deathDissolveRoutine = null;
            _telegraphRoot = null;
            _telegraphLane = null;
            _telegraphRenderer = null;
            _telegraphRenderers.Clear();
            _regenerationVisual = null;
            _regenerationRenderer = null;
            _bossAuraRoot = null;
            _bossAuraInner = null;
            _bossAuraOuter = null;
            _bossAuraInnerRenderer = null;
            _bossAuraOuterRenderer = null;
            _bossAuraTicks.Clear();
            _bossAuraInnerMpb = null;
            _bossAuraOuterMpb = null;
            _bossAuraTickMpb = null;
            _hitFlashRenderer = null;
            _contactShadow = null;
            _enemyArmorRoot = null;
            _enemyArmorPieces.Clear();
            _authoredSkinMeshes.Clear();
            _visualRoot = null;
            _authoredVisual = null;
            _animator = null;
            _activeNumbers.Clear();
            _activeWarnings.Clear();
        }

        private void ClearBuiltVisualObjects()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform child = transform.GetChild(i);
                if (child != null)
                {
                    Destroy(child.gameObject);
                }
            }
            if (_telegraphRoot != null) Destroy(_telegraphRoot);
            if (_telegraphLane != null) Destroy(_telegraphLane);
            _telegraphRoot = null;
            _telegraphLane = null;
            _telegraphRenderer = null;
            _telegraphRenderers.Clear();
            _telegraphRoutine = null;
            _telegraphMpb = null;
            _bossAuraRoot = null;
            _bossAuraInner = null;
            _bossAuraOuter = null;
            _bossAuraInnerRenderer = null;
            _bossAuraOuterRenderer = null;
            _bossAuraTicks.Clear();
            _bossAuraInnerMpb = null;
            _bossAuraOuterMpb = null;
            _bossAuraTickMpb = null;
            _hitFlashRenderer = null;
            _hitFlashMpb = null;
            _contactShadow = null;
            _shadowMpb = null;
            _regenerationVisual = null;
            _regenerationRenderer = null;
            _regenerationMpb = null;
            _regenerationRoutine = null;
        }

        public void SetBountyTarget(bool value)
        {
            BountyTarget = value;
        }

        public void SetSpatialIndex(SpatialHash<Enemy> index)
        {
            _spatialIndex = index;
        }

        private void ResolveTargetDamage()
        {
            _targetInterface = null;
            _targetDamageTwo = null;
            _targetDamageOne = null;
            _targetBehaviour = null;
            if (Target == null)
            {
                return;
            }
            _targetInterface = Target.GetComponentInParent<IDamageableTarget>();
            if (_targetInterface != null)
            {
                return;
            }
            MonoBehaviour[] behaviours = Target.GetComponentsInParent<MonoBehaviour>(true);
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour behaviour = behaviours[i];
                if (behaviour == null)
                {
                    continue;
                }
                MethodInfo[] methods = behaviour.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance);
                for (int m = 0; m < methods.Length; m++)
                {
                    MethodInfo method = methods[m];
                    if (method.Name != "TakeDamage")
                    {
                        continue;
                    }
                    ParameterInfo[] parameters = method.GetParameters();
                    if (parameters.Length == 2 && parameters[0].ParameterType == typeof(float))
                    {
                        _targetBehaviour = behaviour;
                        _targetDamageTwo = method;
                        return;
                    }
                    if (parameters.Length == 1 && parameters[0].ParameterType == typeof(float) && _targetDamageOne == null)
                    {
                        _targetBehaviour = behaviour;
                        _targetDamageOne = method;
                    }
                }
                if (_targetDamageTwo != null)
                {
                    return;
                }
            }
        }

        private bool CanStrikeTarget
        {
            get
            {
                return Target != null && (_targetInterface != null || _targetDamageTwo != null || _targetDamageOne != null);
            }
        }

        private Vector3 TargetPosition
        {
            get
            {
                if (Target == null)
                {
                    return Vector3.zero;
                }
                if (_targetInterface != null)
                {
                    return _targetInterface.TargetPosition;
                }
                return Target.position;
            }
        }

        // ---------------------------------------------------------------------------------
        //  Lifecycle
        // ---------------------------------------------------------------------------------

        private void FixedUpdate()
        {
            if (!_autoTick)
            {
                return;
            }
            Tick(Time.fixedDeltaTime);
        }

        private void OnDestroy()
        {
            RemoveFromLive();
            CleanupTransientOwnedObjects();
        }

        private void RemoveFromLive()
        {
            LiveEnemies.Remove(this);
            EnemyRegistry.Unregister(this);
        }

        private void CleanupTransientOwnedObjects()
        {
            for (int i = 0; i < _activeNumbers.Count; i++)
            {
                if (_activeNumbers[i] != null)
                {
                    Destroy(_activeNumbers[i]);
                    _damageNumberCount = Mathf.Max(0, _damageNumberCount - 1);
                }
            }
            _activeNumbers.Clear();
            for (int i = 0; i < _activeWarnings.Count; i++)
            {
                if (_activeWarnings[i] != null)
                {
                    Destroy(_activeWarnings[i]);
                }
            }
            _activeWarnings.Clear();
            if (_telegraphRoot != null) Destroy(_telegraphRoot);
            if (_telegraphLane != null) Destroy(_telegraphLane);
            _telegraphRoot = null;
            _telegraphLane = null;
        }

        public void SetCombatEnabled(bool enabled)
        {
            CombatEnabled = enabled;
            if (enabled)
            {
                return;
            }
            if (_animator != null)
            {
                _animator.SetSpeed(1f);
            }
            _velocity = Vector3.zero;
            AttackWindup = 0f;
            PendingSpecial = "";
            RecoveryLeft = 0f;
            ChargeActive = false;
            ChargeLeft = 0f;
            ChargeHit = false;
            RegenerationWindup = 0f;
            DestroyRegenerationVisual();
            DestroyTelegraphVisual();
        }

        // ---------------------------------------------------------------------------------
        //  Physics tick (Enemy.gd _physics_process)
        // ---------------------------------------------------------------------------------

        public void Tick(float delta)
        {
            if (_hitAnimCooldown > 0f)
            {
                _hitAnimCooldown = Mathf.Max(0f, _hitAnimCooldown - Mathf.Max(delta, 0f));
            }
            if (_animHoldLeft > 0f)
            {
                _animHoldLeft = Mathf.Max(0f, _animHoldLeft - Mathf.Max(delta, 0f));
            }
            if (_flinch > 0f || _hitImpulse.sqrMagnitude > 0.000001f)
            {
                _flinch = Mathf.Max(0f, _flinch - Mathf.Max(delta, 0f) * 7f);
                _hitImpulse = Vector3.Lerp(_hitImpulse, Vector3.zero, 1f - Mathf.Exp(-Mathf.Max(delta, 0f) * 16f));
                if (_hitImpulse.sqrMagnitude < 0.000002f)
                {
                    _hitImpulse = Vector3.zero;
                }
                if (_authoredVisual != null)
                {
                    _authoredVisual.localRotation = _flinchBaseRotation * Quaternion.Euler(-5f * _flinch, 0f, 0f);
                    _authoredVisual.localPosition = _visualRestPosition + _hitImpulse;
                }
            }
            if (Dead)
            {
                return;
            }
            if (!CombatEnabled)
            {
                _velocity = Vector3.zero;
                return;
            }
            ProcessStatusEffects(delta);
            bool shockWasActive = ShockLeft > 0f;
            ShockLeft = Mathf.Max(0f, ShockLeft - Mathf.Max(delta, 0f));
            if ((ShockLeft > 0f || BurnLeft > 0f) && !Dead)
            {
                _statusFxClock -= Mathf.Max(delta, 0f);
                if (_statusFxClock <= 0f)
                {
                    _statusFxClock = DzPerformance.EffectsReduced() ? 0.30f : 0.16f;
                    Vector3 statusAt = transform.position + new Vector3(
                        UnityEngine.Random.Range(-0.24f, 0.24f),
                        UnityEngine.Random.Range(0.32f, 0.95f),
                        UnityEngine.Random.Range(-0.24f, 0.24f));
                    if (ShockLeft > 0f)
                    {
                        DzFx.Shock(statusAt, new Color(0.62f, 0.88f, 1f), 0.85f);
                    }
                    else
                    {
                        DzFx.Ember(statusAt, new Color(1f, 0.42f, 0.12f), 0.85f);
                    }
                }
            }
            if (Dead || Target == null)
            {
                return;
            }
            // Freeze the entire final shocked frame, even if the timer crosses zero.
            if (shockWasActive)
            {
                _velocity = Vector3.zero;
                if (_animator != null)
                {
                    _animator.SetSpeed(0f);
                }
                return;
            }
            UpdateEnemyArmorLod();
            if (Kind == EnemyCatalog.Boss)
            {
                UpdateBossPhase();
                UpdateBossPresence(delta);
            }
            AttackCooldown = Mathf.Max(0f, AttackCooldown - delta);
            EliteBurstClock = Mathf.Max(0f, EliteBurstClock - delta);
            BossSlamClock = Mathf.Max(0f, BossSlamClock - delta);
            SpecialClock = Mathf.Max(0f, SpecialClock - delta);
            RegenerationClock = Mathf.Max(0f, RegenerationClock - delta);
            RecoveryLeft = Mathf.Max(0f, RecoveryLeft - Mathf.Max(delta, 0f));
            SlowLeft = Mathf.Max(0f, SlowLeft - delta);
            if (SlowLeft <= 0f)
            {
                SlowMultiplier = 1f;
            }
            if (ChargeActive)
            {
                ProcessCharge(delta);
                return;
            }
            if (RegenerationWindup > 0f)
            {
                ProcessRegeneration(delta);
                return;
            }
            if (RecoveryLeft > 0f)
            {
                _velocity = Vector3.zero;
                return;
            }
            Vector3 deltaPos = TargetPosition - transform.position;
            deltaPos.y = 0f;
            float distance = deltaPos.magnitude;

            if (Kind == EnemyCatalog.Regenerator && RegenerationClock <= 0f && Health < MaxHealth)
            {
                BeginRegeneration();
                RegenerationClock = 1f;
                return;
            }

            if (AttackWindup > 0f)
            {
                _velocity = Vector3.zero;
                if (Kind != EnemyCatalog.Charger && _animator != null && _animator.HasClip(DzEnemyAnimator.Punch))
                {
                    PlayAuthored(DzEnemyAnimator.Punch);
                }
                AttackWindup = Mathf.Max(0f, AttackWindup - delta);
                if (AttackWindup <= 0f)
                {
                    ResolveTelegraphedAttack();
                }
                return;
            }

            if (Kind == EnemyCatalog.Charger && SpecialClock <= 0f && distance > 2.2f && distance < 7.2f)
            {
                PendingSpecial = "charge";
                BeginTelegraphedAttack(0.52f, TargetPosition);
                SpecialClock = 3.4f;
                return;
            }
            if (Kind == EnemyCatalog.Harrier && SpecialClock <= 0f && distance >= 3.5f && distance <= 8.5f)
            {
                PendingSpecial = "harrier_shot";
                BeginTelegraphedAttack(0.42f, TargetPosition);
                SpecialClock = 2.6f;
                return;
            }
            if (Kind == EnemyCatalog.Elite && EliteBurstClock <= 0f && distance < 5.2f)
            {
                BeginTelegraphedAttack(0.46f, TargetPosition);
                EliteBurstClock = 3.0f;
                return;
            }
            if (Kind == EnemyCatalog.Brute && SpecialClock <= 0f && distance < 3.2f)
            {
                PendingSpecial = "brute_slam";
                BeginTelegraphedAttack(BruteSlamWindup, TargetPosition);
                SpecialClock = BruteSlamCooldown;
                PlayCue("enemy_growl", -6f);
                return;
            }
            if (Kind == EnemyCatalog.Boss && BossSlamClock <= 0f && distance < 4.6f)
            {
                BeginTelegraphedAttack(BossSlamWindup(), TargetPosition);
                PlayCue("boss_slam", -2f);
                BossSlamClock = BossSlamCooldown();
                return;
            }

            if (distance > 0.05f)
            {
                Vector3 movementDirection = deltaPos.normalized;
                float movementSpeedScale = 1f;
                if (Kind == EnemyCatalog.Harrier)
                {
                    if (distance < 4.4f)
                    {
                        movementDirection = -movementDirection;
                    }
                    else if (distance <= 6.6f)
                    {
                        movementDirection = new Vector3(-movementDirection.z, 0f, movementDirection.x);
                    }
                }

                float separationRadius = EnemyCatalog.SeparationRadius(Kind);
                List<Enemy> neighbors = NearbyEnemiesForSeparation(separationRadius);
                Vector3 separation = SeparationVector(neighbors, separationRadius);
                if (separation.sqrMagnitude > 0.001f)
                {
                    float separationWeight = EnemyCatalog.SeparationWeight(Kind);
                    movementDirection = (movementDirection + separation * separationWeight).normalized;
                }

                if (Kind != EnemyCatalog.Harrier)
                {
                    float standoff = EnemyCatalog.MeleeStandoff(Kind);
                    Vector3 outward = transform.position - TargetPosition;
                    outward.y = 0f;
                    if (outward.sqrMagnitude > 0.001f)
                    {
                        Vector3 radial = outward.normalized;
                        Vector3 tangent = new Vector3(-radial.z, 0f, radial.x);
                        if ((GetInstanceID() & 1) == 0)
                        {
                            tangent = -tangent;
                        }
                        if (distance < standoff)
                        {
                            float penetration = Mathf.Clamp01((standoff - distance) / Mathf.Max(standoff, 0.01f));
                            movementDirection = (radial * (1.42f + penetration * 1.05f)
                                + tangent * 0.58f
                                + separation * 0.72f).normalized;
                            movementSpeedScale = Mathf.Lerp(0.44f, 0.90f, penetration);
                        }
                        else if (distance < standoff + 0.62f)
                        {
                            float settle = 1f - Mathf.Clamp01((distance - standoff) / 0.62f);
                            movementDirection = (movementDirection + tangent * settle * 0.24f + separation * settle * 0.32f).normalized;
                            movementSpeedScale = Mathf.Lerp(0.70f, 1.0f, 1.0f - settle);
                        }
                    }
                }

                _velocity = movementDirection * MoveSpeed * SlowMultiplier * movementSpeedScale;
                transform.position = transform.position + _velocity * delta;
                ConstrainToArena();
                UpdateLocomotionFacing(delta);
            }
            UpdateAuthoredAnimation(distance);
            if (distance < EnemyCatalog.ContactAttackRange(Kind) && AttackCooldown <= 0f && CanStrikeTarget)
            {
                StrikeTarget(ContactDamage, transform.position);
                AttackCooldown = 0.72f;
            }
        }

        private void StrikeTarget(float amount, Vector3 sourcePosition)
        {
            if (Target == null)
            {
                return;
            }
            if (_targetInterface != null)
            {
                _targetInterface.TakeDamage(amount, sourcePosition);
                return;
            }
            if (_targetDamageTwo != null && _targetBehaviour != null)
            {
                _targetDamageTwo.Invoke(_targetBehaviour, new object[] { amount, sourcePosition });
                return;
            }
            if (_targetDamageOne != null && _targetBehaviour != null)
            {
                _targetDamageOne.Invoke(_targetBehaviour, new object[] { amount });
                return;
            }
            Target.SendMessage("TakeDamage", amount, SendMessageOptions.DontRequireReceiver);
        }

        private List<Enemy> NearbyEnemiesForSeparation(float radius)
        {
            if (_spatialIndex != null)
            {
                _spatialIndex.QueryInto(transform.position, radius, _separationCandidates);
            }
            else
            {
                _separationCandidates.Clear();
                for (int i = 0; i < LiveEnemies.Count; i++)
                {
                    _separationCandidates.Add(LiveEnemies[i]);
                }
            }
            return _separationCandidates;
        }

        /// <summary>Port of Enemy.separation_vector: inverse-pressure push with deterministic de-overlap.</summary>
        public Vector3 SeparationVector(IList<Enemy> neighbors, float radius)
        {
            if (radius <= 0f || neighbors == null)
            {
                return Vector3.zero;
            }
            Vector3 separation = Vector3.zero;
            int contributions = 0;
            for (int i = 0; i < neighbors.Count; i++)
            {
                Enemy other = neighbors[i];
                if (other == null || other == this || other.Dead)
                {
                    continue;
                }
                Vector3 away = transform.position - other.transform.position;
                away.y = 0f;
                float distanceSq = away.sqrMagnitude;
                if (distanceSq >= radius * radius)
                {
                    continue;
                }
                if (distanceSq < 0.0004f)
                {
                    long idSum = (long)GetInstanceID() + other.GetInstanceID();
                    int phaseIndex = (int)(((idSum % 16) + 16) % 16);
                    float phase = (float)phaseIndex / 16f * Mathf.PI * 2f;
                    away = new Vector3(Mathf.Cos(phase), 0f, Mathf.Sin(phase));
                    distanceSq = 0.0004f;
                }
                float distance = Mathf.Sqrt(distanceSq);
                float pressure = Mathf.Clamp01((radius - distance) / radius);
                separation += away / distance * pressure * pressure;
                contributions++;
            }
            if (contributions == 0 || separation.sqrMagnitude < 0.0001f)
            {
                return Vector3.zero;
            }
            return separation.normalized;
        }

        private void UpdateLocomotionFacing(float delta)
        {
            if (Dead || AttackWindup > 0f || ChargeActive || _velocity.sqrMagnitude <= 0.01f)
            {
                return;
            }
            float desiredYaw = Mathf.Atan2(-_velocity.x, -_velocity.z) * Mathf.Rad2Deg;
            float turnRate = EnemyCatalog.TurnRate(Kind);
            float blend = 1f - Mathf.Exp(-Mathf.Max(delta, 0f) * turnRate);
            float currentYaw = transform.eulerAngles.y;
            float nextYaw = Mathf.LerpAngle(currentYaw, desiredYaw, blend);
            transform.rotation = Quaternion.Euler(0f, nextYaw, 0f);
        }

        private void ConstrainToArena()
        {
            Vector3 position = transform.position;
            float clampedX = Mathf.Clamp(position.x, -ArenaHalfExtent, ArenaHalfExtent);
            float clampedZ = Mathf.Clamp(position.z, -ArenaHalfExtent, ArenaHalfExtent);
            if (!Mathf.Approximately(clampedX, position.x))
            {
                _velocity.x = 0f;
            }
            if (!Mathf.Approximately(clampedZ, position.z))
            {
                _velocity.z = 0f;
            }
            position.x = clampedX;
            position.z = clampedZ;
            transform.position = position;
        }

        public float ProjectileHitRadius()
        {
            return EnemyCatalog.ProjectileHitRadius(Kind);
        }

        // ---------------------------------------------------------------------------------
        //  Telegraphed attacks
        // ---------------------------------------------------------------------------------

        private void BeginTelegraphedAttack(float duration, Vector3 targetPosition)
        {
            AttackWindup = duration;
            Vector3 target = targetPosition;
            target.y = transform.position.y;
            AttackTargetPosition = target;
            Vector3 aimDelta = AttackTargetPosition - transform.position;
            if (aimDelta.sqrMagnitude > 0.0025f)
            {
                FacePoint(AttackTargetPosition);
            }
            _velocity = Vector3.zero;
            float telegraphRadius = Kind == EnemyCatalog.Boss
                ? 1.75f
                : (PendingSpecial == "brute_slam" ? BruteSlamRadius : 1.05f);
            ShowTelegraph(telegraphRadius, duration);
            if (_animator != null && _animator.HasClip(DzEnemyAnimator.IdleAttack))
            {
                PlayAuthored(DzEnemyAnimator.IdleAttack);
            }
        }

        private void FacePoint(Vector3 point)
        {
            Vector3 flat = point - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude > 0.000001f)
            {
                // Imported actors look along -Z (Godot look_at convention, shared with PlayerController).
                float yaw = Mathf.Atan2(-flat.x, -flat.z) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            }
        }

        private void ResolveTelegraphedAttack()
        {
            if (Target == null)
            {
                return;
            }
            if (PendingSpecial == "charge")
            {
                Vector3 direction = AttackTargetPosition - transform.position;
                direction.y = 0f;
                if (direction.sqrMagnitude < 0.001f)
                {
                    direction = transform.forward;
                }
                ChargeDirection = direction.normalized;
                ChargeLeft = Mathf.Clamp(direction.magnitude / ChargeSpeed, 0.28f, 0.72f);
                ChargeActive = true;
                ChargeHit = false;
                PlayCue("enemy_charge", -4f);
                PendingSpecial = "";
                return;
            }
            if (PendingSpecial == "harrier_shot")
            {
                HarrierShot?.Invoke(this, AttackTargetPosition, ContactDamage * 0.88f);
                PendingSpecial = "";
                AttackCooldown = 0.95f;
                return;
            }
            if (PendingSpecial == "brute_slam")
            {
                Vector3 slamPoint = Vector3.Lerp(transform.position, AttackTargetPosition, 0.58f);
                slamPoint.y = 0.05f;
                if (Target != null && Vector3.Distance(TargetPosition, slamPoint) <= BruteSlamRadius && CanStrikeTarget)
                {
                    StrikeTarget(ContactDamage, slamPoint);
                }
                SpawnAttackImpact(slamPoint, BruteSlamRadius * 0.72f);
                RecoveryLeft = BruteSlamRecovery;
                AttackCooldown = 1.05f;
                PendingSpecial = "";
                return;
            }
            float radius = Kind == EnemyCatalog.Boss ? 1.95f : 1.18f;
            float damage = ContactDamage * (Kind == EnemyCatalog.Boss ? 1.35f : 0.82f);
            Vector3 impactPoint = Vector3.Lerp(transform.position, AttackTargetPosition, 0.58f);
            impactPoint.y = 0.05f;
            if (Target != null && Vector3.Distance(TargetPosition, impactPoint) <= radius && CanStrikeTarget)
            {
                StrikeTarget(damage, impactPoint);
            }
            SpawnAttackImpact(impactPoint, radius);
            if (Kind == EnemyCatalog.Boss && BossPhase >= 2)
            {
                ScheduleBossAftershocks(impactPoint);
            }
            AttackCooldown = Kind == EnemyCatalog.Boss ? 0.88f : 0.64f;
        }

        private void ProcessCharge(float delta)
        {
            ChargeLeft = Mathf.Max(0f, ChargeLeft - delta);
            _velocity = ChargeDirection * ChargeSpeed;
            transform.position = transform.position + _velocity * delta;
            ConstrainToArena();
            if (_velocity.sqrMagnitude > 0.01f)
            {
                Vector3 flat = new Vector3(_velocity.x, 0f, _velocity.z);
                if (flat.sqrMagnitude > 0.000001f)
                {
                    float yaw = Mathf.Atan2(-flat.x, -flat.z) * Mathf.Rad2Deg;
                    transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                }
            }
            UpdateAuthoredAnimation(8.0f);
            if (!ChargeHit && Target != null)
            {
                Vector3 targetOffset = TargetPosition - transform.position;
                targetOffset.y = 0f;
                if (targetOffset.magnitude <= 1.0f && CanStrikeTarget)
                {
                    StrikeTarget(ContactDamage * 1.30f, transform.position);
                    ChargeHit = true;
                    SpawnAttackImpact(transform.position + new Vector3(0f, 0.05f, 0f), 1.05f);
                }
            }
            if (ChargeLeft <= 0f)
            {
                ChargeActive = false;
                _velocity = Vector3.zero;
                AttackCooldown = 0.80f;
            }
        }

        private void SpawnAttackImpact(Vector3 at, float radius)
        {
            if (!SpawnSecondaryFx)
            {
                return;
            }
            AttackImpact?.Invoke(at, radius);
        }

        // ---------------------------------------------------------------------------------
        //  Boss phases, headings and aftershocks
        // ---------------------------------------------------------------------------------

        private float BossSlamWindup()
        {
            return EnemyCatalog.BossSlamWindup(EnemyCatalog.BossSlamWindupBase(BossPhase), Variant);
        }

        private float BossSlamCooldown()
        {
            return EnemyCatalog.BossSlamCooldown(EnemyCatalog.BossSlamCooldownBase(BossPhase), Variant);
        }

        private void UpdateBossPhase()
        {
            if (Kind != EnemyCatalog.Boss || MaxHealth <= 0f)
            {
                return;
            }
            float ratio = Mathf.Clamp01(Health / MaxHealth);
            int nextPhase = ratio <= 0.30f ? 3 : (ratio <= 0.65f ? 2 : 1);
            if (nextPhase != BossPhase)
            {
                BossPhase = nextPhase;
                PlayCue("boss_roar", -3f);
                RefreshBossPresenceStyle();
                BossPhaseChanged?.Invoke(BossPhase, transform.position + new Vector3(0f, 0.78f, 0f));
                // Phase break: readable 0.72 s recovery + telegraphed ring the player can dash out of.
                RecoveryLeft = Mathf.Max(RecoveryLeft, 0.72f);
                AttackCooldown = Mathf.Max(AttackCooldown, 1.05f);
                ShowBossAftershock(transform.position, 3.35f, 0.72f, 0.52f);
                Vector3 phaseAt = transform.position + new Vector3(0f, 0.75f, 0f);
                DzFlashLight.Flash(phaseAt, BossPhase == 2 ? new Color(1f, 0.44f, 0.16f) : new Color(1f, 0.20f, 0.22f),
                    3.2f, 9.5f, 0.24f);
                DzFx.Impact(phaseAt, BossPhase == 2 ? new Color(1f, 0.42f, 0.14f) : new Color(1f, 0.18f, 0.20f), 2.2f, true);
            }
            else
            {
                BossPhase = nextPhase;
            }
            MoveSpeed = EnemyCatalog.BossPhaseSpeed(BossPhase);
            ContactDamage = EnemyCatalog.BossPhaseContactDamage(BossPhase);
            ApplyBossVariantModifiers();
        }

        private void ApplyBossVariantModifiers()
        {
            if (Kind != EnemyCatalog.Boss)
            {
                return;
            }
            EnemyStats stats = new EnemyStats
            {
                Kind = EnemyCatalog.Boss,
                MoveSpeed = MoveSpeed,
                ContactDamage = ContactDamage
            };
            EnemyCatalog.ApplyBossVariantModifiers(stats, EnemyCatalog.Boss, Variant);
            MoveSpeed = stats.MoveSpeed;
            ContactDamage = stats.ContactDamage;
        }

        private void ScheduleBossAftershocks(Vector3 at)
        {
            int count = EnemyCatalog.BossAftershockCount(BossPhase, Variant);
            float radiusScale = EnemyCatalog.BossAftershockRadiusScale(Variant);
            float damageMultiplier = EnemyCatalog.BossAftershockDamageScale(Variant);

            if (Variant == "cinder_foundry")
            {
                // Forge line: four crossing fire rings around the locked target point.
                Vector3[] offsets =
                {
                    new Vector3(2.1f, 0f, 0f), new Vector3(-2.1f, 0f, 0f),
                    new Vector3(0f, 0f, 2.1f), new Vector3(0f, 0f, -2.1f)
                };
                for (int i = 0; i < offsets.Length; i++)
                {
                    ShowBossAftershock(at + offsets[i], 1.9f, 0.46f + 0.06f * i, 0.34f * damageMultiplier);
                }
                return;
            }
            if (Variant == "reactor_core")
            {
                // Toxic purge: three closing rings on the boss.
                for (int i = 0; i < 3; i++)
                {
                    ShowBossAftershock(at, (1.25f + 0.70f * i) * radiusScale,
                        0.36f + 0.27f * i, (0.30f - 0.04f * i) * damageMultiplier);
                }
                return;
            }
            if (Variant == "drowned_relay")
            {
                if (Target != null)
                {
                    Vector3 lastPos = TargetPosition;
                    lastPos.y = 0f;
                    lastPos.x = Mathf.Clamp(lastPos.x, -BossArenaHalfExtent, BossArenaHalfExtent);
                    lastPos.z = Mathf.Clamp(lastPos.z, -BossArenaHalfExtent, BossArenaHalfExtent);
                    ShowBossAftershock(lastPos, 2.35f * radiusScale, 0.55f, 0.34f * damageMultiplier);
                }
                for (int index = 0; index < count; index++)
                {
                    float delay = BossPhase >= 3 ? 0.30f + index * 0.28f : 0.36f;
                    float radius = (2.50f + index * 0.66f) * radiusScale;
                    ShowBossAftershock(at, radius, delay, (index == 0 ? 0.38f : 0.30f) * damageMultiplier);
                }
                return;
            }
            for (int index = 0; index < count; index++)
            {
                float delay = BossPhase >= 3 ? 0.30f + index * 0.28f : 0.36f;
                float radius = (2.50f + index * 0.66f) * radiusScale;
                float damageScale = (index == 0 ? 0.42f : 0.32f) * damageMultiplier;
                ShowBossAftershock(at, radius, delay, damageScale);
            }
            if (Variant == "quarantine_yard" && BossPhase >= 3)
            {
                ShowBossAftershock(at + new Vector3(1.9f, 0f, 0f), 2.4f, 0.46f, 0.28f);
            }
        }

        private void ShowBossAftershock(Vector3 at, float radius, float delay, float damageScale)
        {
            float damage = ContactDamage * damageScale;
            BossAftershockScheduled?.Invoke(at, radius, delay, damageScale);
            if (delay <= 0f)
            {
                ResolveBossAftershock(at, radius, damage);
                return;
            }
            Transform parent = EffectParent();
            GameObject warning = CreateOverlayObject("BossAftershockWarning", RingMesh(radius, true), parent, out MeshRenderer renderer);
            if (warning == null)
            {
                ResolveBossAftershock(at, radius, damage);
                return;
            }
            warning.transform.position = at + new Vector3(0f, 0.040f, 0f);
            warning.transform.localScale = new Vector3(0.58f, 1f, 0.58f);
            MaterialPropertyBlock mpb = new MaterialPropertyBlock();
            ApplyOverlayColor(renderer, mpb, new Color(1f, 0.10f, 0.025f, 0.30f), 2.0f);
            _activeWarnings.Add(warning);
            StartCoroutine(AftershockRoutine(warning, renderer, mpb, at, radius, delay, damage));
        }

        private IEnumerator AftershockRoutine(GameObject warning, MeshRenderer renderer, MaterialPropertyBlock mpb, Vector3 at, float radius, float delay, float damage)
        {
            float elapsed = 0f;
            while (elapsed < delay && warning != null)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / delay);
                if (warning != null)
                {
                    warning.transform.localScale = new Vector3(
                        Mathf.Lerp(0.58f, 1f, EaseOutQuad(t)), 1f, Mathf.Lerp(0.58f, 1f, EaseOutQuad(t)));
                }
                if (renderer != null)
                {
                    float e = EaseInExpo(t);
                    Color color = new Color(Mathf.Lerp(1f, 1f, e), Mathf.Lerp(0.10f, 0.045f, e), Mathf.Lerp(0.025f, 0.006f, e), Mathf.Lerp(0.30f, 0.82f, e));
                    ApplyOverlayColor(renderer, mpb, color, Mathf.Lerp(2.0f, 5.2f, e));
                }
                yield return null;
            }
            _activeWarnings.Remove(warning);
            if (warning != null)
            {
                Destroy(warning);
            }
            ResolveBossAftershock(at, radius, damage);
        }

        private void ResolveBossAftershock(Vector3 at, float radius, float damage)
        {
            if (Target != null && CanStrikeTarget)
            {
                Vector3 flatDelta = TargetPosition - at;
                flatDelta.y = 0f;
                if (flatDelta.magnitude <= radius)
                {
                    StrikeTarget(damage, at);
                }
            }
            SpawnAttackImpact(at, radius * 0.72f);
        }

        private void BuildBossPresence()
        {
            GameObject auraRoot = new GameObject("BossThreatAura");
            auraRoot.transform.SetParent(transform, false);
            auraRoot.transform.localPosition = new Vector3(0f, 0.032f, 0f);
            _bossAuraRoot = auraRoot.transform;
            _bossAuraInnerMpb = new MaterialPropertyBlock();
            _bossAuraOuterMpb = new MaterialPropertyBlock();
            _bossAuraTickMpb = new MaterialPropertyBlock();

            GameObject inner = CreateOverlayObject("BossAuraInner", RingMesh(1.20f, true), _bossAuraRoot, out _bossAuraInnerRenderer);
            GameObject outer = CreateOverlayObject("BossAuraOuter", RingMesh(1.68f, true), _bossAuraRoot, out _bossAuraOuterRenderer);
            _bossAuraInner = inner.transform;
            _bossAuraOuter = outer.transform;

            Mesh tickMesh = BuiltinMesh("Cube.fbx");
            for (int index = 0; index < 4; index++)
            {
                GameObject tickObject = CreateMeshObject("BossAuraTick_" + index, tickMesh, _bossAuraRoot, out MeshRenderer tickRenderer);
                float angle = (float)index * Mathf.PI * 0.5f;
                tickObject.transform.localPosition = new Vector3(Mathf.Sin(angle) * 1.68f, 0.006f, Mathf.Cos(angle) * 1.68f);
                tickObject.transform.localRotation = Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f);
                tickObject.transform.localScale = new Vector3(0.080f, 0.018f, 0.36f);
                _bossAuraTicks.Add(tickRenderer);
            }
            RefreshBossPresenceStyle();
        }

        private void RefreshBossPresenceStyle()
        {
            if (_bossAuraInnerRenderer == null || _bossAuraOuterRenderer == null)
            {
                return;
            }
            Color phaseColor = EnemyCatalog.BossPhaseColor(Variant, BossPhase);
            Color innerColor = phaseColor;
            innerColor.a = 0.78f;
            ApplyOverlayColor(_bossAuraInnerRenderer, _bossAuraInnerMpb, innerColor, 2.8f + BossPhase * 0.55f);
            for (int i = 0; i < _bossAuraTicks.Count; i++)
            {
                if (_bossAuraTicks[i] != null)
                {
                    ApplyOverlayColor(_bossAuraTicks[i], _bossAuraTickMpb, innerColor, 2.8f + BossPhase * 0.55f);
                }
            }
            Color outerColor = Color.Lerp(phaseColor, Color.white, 0.12f);
            outerColor.a = 0.32f;
            ApplyOverlayColor(_bossAuraOuterRenderer, _bossAuraOuterMpb, outerColor, 1.25f + BossPhase * 0.38f);
        }

        private void UpdateBossPresence(float delta)
        {
            if (_bossAuraRoot == null)
            {
                return;
            }
            BossPresenceClock += Mathf.Max(delta, 0f);
            float degrees = delta * (0.42f + BossPhase * 0.10f) * Mathf.Rad2Deg;
            _bossAuraRoot.localRotation = _bossAuraRoot.localRotation * Quaternion.Euler(0f, degrees, 0f);
            float pulse = 0.5f + 0.5f * Mathf.Sin(BossPresenceClock * (2.8f + BossPhase * 0.35f));
            if (_bossAuraInner != null)
            {
                _bossAuraInner.localScale = Vector3.one * (0.96f + pulse * 0.075f);
                Color innerColor = EnemyCatalog.BossPhaseColor(Variant, BossPhase);
                innerColor.a = 0.78f;
                ApplyOverlayColor(_bossAuraInnerRenderer, _bossAuraInnerMpb, innerColor, 2.8f + BossPhase * 0.55f + pulse * 0.55f);
            }
            if (_bossAuraOuter != null)
            {
                _bossAuraOuter.localScale = Vector3.one * (1.035f - pulse * 0.035f);
                Color outerColor = Color.Lerp(EnemyCatalog.BossPhaseColor(Variant, BossPhase), Color.white, 0.12f);
                outerColor.a = 0.32f;
                ApplyOverlayColor(_bossAuraOuterRenderer, _bossAuraOuterMpb, outerColor, 1.25f + BossPhase * 0.38f + pulse * 0.22f);
            }
        }

        // ---------------------------------------------------------------------------------
        //  Telegraphs
        // ---------------------------------------------------------------------------------

        private void ShowTelegraph(float radius, float duration)
        {
            DestroyTelegraphVisual();
            _telegraphMpb = new MaterialPropertyBlock();
            _telegraphRenderers.Clear();
            Transform parent = EffectParent();
            bool boss = Kind == EnemyCatalog.Boss;
            _telegraphRoot = CreateOverlayObject("AttackTelegraphRing", RingMesh(radius, boss), parent, out _telegraphRenderer);
            _telegraphRenderers.Add(_telegraphRenderer);
            _telegraphRoot.transform.position = Vector3.Lerp(transform.position, AttackTargetPosition, 0.58f) + new Vector3(0f, 0.035f, 0f);
            _telegraphRoot.transform.localScale = new Vector3(0.42f, 1f, 0.42f);
            Color primary = DzAccessibility.DangerAlbedoAlpha(0.42f);
            for (int i = 0; i < _telegraphRenderers.Count; i++)
            {
                ApplyOverlayColor(_telegraphRenderers[i], _telegraphMpb, primary, 1.7f);
            }

            if (PendingSpecial == "charge" || PendingSpecial == "harrier_shot")
            {
                AddDirectionalTelegraphLane();
            }

            // Threat class changes the ring language: normal 4 ticks, elite 6, boss 8 + inner ring.
            int tickCount = boss ? 8 : (Kind == EnemyCatalog.Elite ? 6 : 4);
            Mesh tickMesh = BuiltinMesh("Cube.fbx");
            for (int tickIndex = 0; tickIndex < tickCount; tickIndex++)
            {
                float angle = Mathf.PI * 2f * tickIndex / tickCount;
                GameObject tickObject = CreateMeshObject("TelegraphTick_" + tickIndex, tickMesh, _telegraphRoot.transform, out MeshRenderer tickRenderer);
                tickObject.transform.localPosition = new Vector3(Mathf.Cos(angle) * radius * 0.72f, 0f, Mathf.Sin(angle) * radius * 0.72f);
                tickObject.transform.localRotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
                tickObject.transform.localScale = new Vector3(radius * 0.24f, 0.012f, Mathf.Max(0.035f, radius * 0.045f));
                ApplyOverlayColor(tickRenderer, _telegraphMpb, primary, 1.7f);
                _telegraphRenderers.Add(tickRenderer);
            }

            if (boss)
            {
                GameObject innerRing = CreateOverlayObject("TelegraphInnerRing", RingMesh(radius * 0.48f, true), _telegraphRoot.transform, out MeshRenderer innerRenderer);
                innerRing.transform.localPosition = Vector3.zero;
                ApplyOverlayColor(innerRenderer, _telegraphMpb, primary, 1.7f);
                _telegraphRenderers.Add(innerRenderer);
            }

            _telegraphRoutine = StartCoroutine(TelegraphRoutine(_telegraphRoot, duration, boss, Kind == EnemyCatalog.Elite));
        }

        private IEnumerator TelegraphRoutine(GameObject root, float duration, bool boss, bool elite)
        {
            float rotateTarget = boss ? Mathf.PI * 0.25f : (elite ? Mathf.PI / 6f : 0f);
            Color primary = DzAccessibility.DangerAlbedoAlpha(0.42f);
            Color hot = DzAccessibility.DangerHot();
            Color hotFinal = new Color(hot.r, hot.g, hot.b, boss ? 0.92f : 0.78f);
            float elapsed = 0f;
            while (elapsed < duration && root != null)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float e = EaseOutQuad(t);
                if (root != null)
                {
                    float scale = Mathf.Lerp(0.42f, 1f, e);
                    root.transform.localScale = new Vector3(scale, 1f, scale);
                    root.transform.localRotation = Quaternion.Euler(0f, rotateTarget * Mathf.Rad2Deg * e, 0f);
                }
                float tt = EaseInExpo(t);
                Color color = Color.Lerp(primary, hotFinal, tt);
                float energy = Mathf.Lerp(1.7f, boss ? 5.8f : 4.6f, tt);
                for (int i = 0; i < _telegraphRenderers.Count; i++)
                {
                    if (_telegraphRenderers[i] != null)
                    {
                        ApplyOverlayColor(_telegraphRenderers[i], _telegraphMpb, color, energy);
                    }
                }
                yield return null;
            }
            DestroyTelegraphVisual();
        }

        private void AddDirectionalTelegraphLane()
        {
            if (_telegraphRoot == null)
            {
                return;
            }
            Vector3 delta = AttackTargetPosition - transform.position;
            delta.y = 0f;
            float distance = delta.magnitude;
            if (distance < 0.25f)
            {
                return;
            }
            Transform parent = EffectParent();
            bool charge = PendingSpecial == "charge";
            float width = charge ? 0.30f : 0.11f;
            _telegraphLane = CreateMeshObject(charge ? "ChargeLane" : "HarrierAimLane", BuiltinMesh("Cube.fbx"), parent, out MeshRenderer laneRenderer);
            _telegraphLane.transform.position = Vector3.Lerp(transform.position, AttackTargetPosition, 0.5f) + new Vector3(0f, 0.006f, 0f);
            _telegraphLane.transform.localRotation = Quaternion.Euler(0f, Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg, 0f);
            _telegraphLane.transform.localScale = new Vector3(width, 0.014f, distance);
            ApplyOverlayColor(laneRenderer, _telegraphMpb, new Color(0.70f, 0.09f, 0.025f, 0.62f), 1.45f);
        }

        private void DestroyTelegraphVisual()
        {
            if (_telegraphRoutine != null)
            {
                StopCoroutine(_telegraphRoutine);
                _telegraphRoutine = null;
            }
            if (_telegraphRoot != null)
            {
                Destroy(_telegraphRoot);
                _telegraphRoot = null;
            }
            if (_telegraphLane != null)
            {
                Destroy(_telegraphLane);
                _telegraphLane = null;
            }
            _telegraphRenderer = null;
            _telegraphRenderers.Clear();
            _telegraphMpb = null;
        }

        // ---------------------------------------------------------------------------------
        //  Regeneration (regenerator archetype)
        // ---------------------------------------------------------------------------------

        private void BeginRegeneration()
        {
            if (Dead || !CombatEnabled || Health <= 0f || Health >= MaxHealth)
            {
                return;
            }
            RegenerationWindup = 0.42f;
            PlayAuthored(DzEnemyAnimator.Idle);
            DestroyRegenerationVisual();
            _regenerationVisual = CreateOverlayObject("RegenerationPulse", BuiltinMesh("Cylinder.fbx"), transform, out _regenerationRenderer);
            _regenerationVisual.transform.localPosition = new Vector3(0f, 0.035f, 0f);
            _regenerationVisual.transform.localScale = new Vector3(1.76f * 0.48f, 0.011f, 1.76f * 0.48f);
            _regenerationMpb = new MaterialPropertyBlock();
            ApplyOverlayColor(_regenerationRenderer, _regenerationMpb, new Color(0.12f, 1f, 0.42f, 0.18f), 1.8f);
            _regenerationRoutine = StartCoroutine(RegenerationRoutine(RegenerationWindup));
        }

        private IEnumerator RegenerationRoutine(float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration && _regenerationVisual != null)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float scale = Mathf.Lerp(0.48f, 1.18f, EaseOutQuad(t));
                if (_regenerationVisual != null)
                {
                    _regenerationVisual.transform.localScale = new Vector3(1.76f * scale, 0.011f, 1.76f * scale);
                }
                if (_regenerationRenderer != null)
                {
                    ApplyOverlayColor(_regenerationRenderer, _regenerationMpb, new Color(0.12f, 1f, 0.42f, 0.18f), Mathf.Lerp(1.8f, 4.0f, EaseInExpo(t)));
                }
                yield return null;
            }
            _regenerationRoutine = null;
        }

        private void ProcessRegeneration(float delta)
        {
            if (RegenerationWindup <= 0f)
            {
                return;
            }
            RegenerationWindup = Mathf.Max(0f, RegenerationWindup - delta);
            _velocity = Vector3.zero;
            if (RegenerationWindup > 0f)
            {
                return;
            }
            Regenerate();
            DestroyRegenerationVisual();
        }

        private void Regenerate()
        {
            if (Dead || Health <= 0f || Health >= MaxHealth)
            {
                return;
            }
            float healed = Mathf.Min(MaxHealth * 0.035f, MaxHealth - Health);
            Health += healed;
            HealthChanged?.Invoke(Health, MaxHealth);
        }

        private void DestroyRegenerationVisual()
        {
            if (_regenerationRoutine != null)
            {
                StopCoroutine(_regenerationRoutine);
                _regenerationRoutine = null;
            }
            if (_regenerationVisual != null)
            {
                Destroy(_regenerationVisual);
                _regenerationVisual = null;
            }
            _regenerationRenderer = null;
            _regenerationMpb = null;
        }

        // ---------------------------------------------------------------------------------
        //  Status effects and damage
        // ---------------------------------------------------------------------------------

        public void ApplySlow(float multiplier, float duration)
        {
            SlowMultiplier = Mathf.Min(SlowMultiplier, Mathf.Clamp(multiplier, 0.30f, 1.0f));
            SlowLeft = Mathf.Max(SlowLeft, Mathf.Max(0f, duration));
        }

        public void ApplyBurn(float dps, float duration)
        {
            if (Dead || dps <= 0f || duration <= 0f)
            {
                return;
            }
            BurnDps = Mathf.Max(BurnDps, dps);
            BurnLeft = Mathf.Max(BurnLeft, duration);
        }

        public void ApplyShock(float duration)
        {
            if (Dead || duration <= 0f)
            {
                return;
            }
            float resistance = EnemyCatalog.ShockResistance(Kind);
            ShockLeft = Mathf.Max(ShockLeft, duration * resistance);
            _velocity = Vector3.zero;
        }

        /// <summary>
        /// Additive knockback hook (not present in Enemy.gd). Pushes the body horizontally by
        /// <paramref name="distance"/> along a flat direction and keeps it inside the arena.
        /// </summary>
        public void ApplyKnockback(Vector3 direction, float distance)
        {
            if (Dead || distance <= 0f)
            {
                return;
            }
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f)
            {
                return;
            }
            transform.position = transform.position + direction.normalized * distance;
            ConstrainToArena();
        }

        private void ProcessStatusEffects(float delta)
        {
            if (Dead || BurnLeft <= 0f || BurnDps <= 0f)
            {
                return;
            }
            float activeDelta = Mathf.Min(Mathf.Max(delta, 0f), BurnLeft);
            BurnLeft = Mathf.Max(0f, BurnLeft - Mathf.Max(delta, 0f));
            BurnTickAccumulator += activeDelta;

            while (BurnTickAccumulator >= BurnTickInterval && !Dead)
            {
                BurnTickAccumulator -= BurnTickInterval;
                TakeDamage(BurnDps * BurnTickInterval, false, true);
            }
            if (BurnLeft <= 0f)
            {
                if (BurnTickAccumulator > 0f && !Dead)
                {
                    TakeDamage(BurnDps * BurnTickAccumulator, false, true);
                }
                BurnTickAccumulator = 0f;
                BurnDps = 0f;
            }
        }

        public void TakeDamage(float amount, bool critical, bool damageOverTime, Vector3 hitPosition)
        {
            TakeDamageInternal(amount, critical, damageOverTime, hitPosition);
        }

        public void TakeDamage(float amount, bool critical = false, bool damageOverTime = false)
        {
            TakeDamageInternal(amount, critical, damageOverTime, DefaultHitPosition);
        }

        private void TakeDamageInternal(float amount, bool critical, bool damageOverTime, Vector3 hitPosition)
        {
            if (Dead)
            {
                return;
            }
            Health -= amount;
            HealthChanged?.Invoke(Mathf.Max(0f, Health), MaxHealth);
            bool killed = Health <= 0f;
            // Damage-over-time ticks are silent until the lethal tick so no hit-stop/HUD/audio spam.
            if (!damageOverTime || killed)
            {
                Vector3 at = transform.position + new Vector3(0f, 0.72f, 0f);
                Impact?.Invoke(at, critical, killed, Kind == EnemyCatalog.Boss);
                SpawnDamageNumber(amount, critical, killed);
                PlayHitReaction(critical, killed, hitPosition);
                if (!killed)
                {
                    _flinch = 1f;
                    if (!damageOverTime && _hitAnimCooldown <= 0f
                        && (Kind == EnemyCatalog.Brute || Kind == EnemyCatalog.Elite || Kind == EnemyCatalog.Boss))
                    {
                        _hitAnimCooldown = 1.6f;
                        _animHoldLeft = 0.16f;
                    }
                }
                Vector3 flashAt = hitPosition.y > -1000f ? hitPosition : transform.position + new Vector3(0f, 0.72f, 0f);
                DzFlashLight.Flash(flashAt, new Color(1f, 0.62f, 0.25f), killed ? 2.2f : 1.4f, killed ? 6f : 4.5f, killed ? 0.12f : 0.06f);
                DzFx.Impact(flashAt, killed ? new Color(1f, 0.62f, 0.30f) : new Color(1f, 0.74f, 0.42f),
                    Kind == EnemyCatalog.Boss ? 1.6f : 1f, killed);
                if (_authoredVisual != null)
                {
                    Vector3 away = hitPosition.y > -1000f ? transform.position - hitPosition : transform.forward;
                    away.y = 0f;
                    if (away.sqrMagnitude > 0.0001f)
                    {
                        Vector3 localAway = transform.InverseTransformDirection(away.normalized);
                        _hitImpulse = Vector3.ClampMagnitude(_hitImpulse + localAway * (killed ? 0.20f : 0.09f), 0.26f);
                    }
                }
            }
            if (killed)
            {
                Dead = true;
                _velocity = Vector3.zero;
                // Detach from live indexing immediately; visuals and death tween keep running.
                RemoveFromLive();
                Died?.Invoke(XpValue, transform.position);
                if (_animator != null && _animator.HasClip(DzEnemyAnimator.Death))
                {
                    _animator.SetSpeed(1f);
                    _animator.Play(DzEnemyAnimator.Death, 0.12f);
                    BeginDeathDissolve();
                    StartCoroutine(DestroyAfter(DeathDuration));
                }
                else
                {
                    Destroy(gameObject);
                }
            }
        }

        private IEnumerator DestroyAfter(float delay)
        {
            yield return new WaitForSeconds(delay);
            Destroy(gameObject);
        }

        private void BeginDeathDissolve()
        {
            if (_authoredVisual == null)
            {
                return;
            }
            if (_deathDissolveRoutine != null)
            {
                StopCoroutine(_deathDissolveRoutine);
            }
            _deathDissolveRoutine = StartCoroutine(DeathDissolveRoutine());
        }

        private IEnumerator DeathDissolveRoutine()
        {
            // Preserve the first 0.16 s of rigged death, then dissolve over the last 0.44 s.
            yield return new WaitForSeconds(DissolveDelay);
            float elapsed = 0f;
            while (elapsed < DissolveDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / DissolveDuration);
                SetDeathDissolve(Mathf.Lerp(0f, DissolveMax, t));
                SetDeathShadowOpacity(1f - t);
                yield return null;
            }
            SetDeathDissolve(DissolveMax);
            SetDeathShadowOpacity(0f);
            _deathDissolveRoutine = null;
        }

        private void SetDeathShadowOpacity(float opacity)
        {
            float clamped = Mathf.Clamp01(opacity);
            if (_contactShadow == null)
            {
                return;
            }
            MeshRenderer renderer = _contactShadow.GetComponent<MeshRenderer>();
            if (renderer == null)
            {
                return;
            }
            if (_shadowMpb == null)
            {
                _shadowMpb = new MaterialPropertyBlock();
            }
            _shadowMpb.SetColor("_Color", new Color(1f, 1f, 1f, clamped));
            _shadowMpb.SetFloat("death_shadow_opacity", clamped);
            _shadowMpb.SetFloat("_DeathShadowOpacity", clamped);
            renderer.SetPropertyBlock(_shadowMpb);
        }

        private void SetHitSkinFlash(float value)
        {
            _skinFlash = Mathf.Clamp(value, 0f, 1.30f);
            if (_skinMpb == null)
            {
                return;
            }
            _skinMpb.SetFloat("hit_skin_flash", _skinFlash);
            _skinMpb.SetFloat("_HitSkinFlash", _skinFlash);
            for (int i = 0; i < _authoredSkinMeshes.Count; i++)
            {
                if (_authoredSkinMeshes[i] != null)
                {
                    _authoredSkinMeshes[i].SetPropertyBlock(_skinMpb);
                }
            }
        }

        private void SetHitSkinContact(Vector3 at)
        {
            _skinContactPosition = at;
            if (_skinMpb == null)
            {
                return;
            }
            Vector4 vector = new Vector4(at.x, at.y, at.z, 0f);
            _skinMpb.SetVector("hit_world_position", vector);
            _skinMpb.SetVector("_HitWorldPosition", vector);
            for (int i = 0; i < _authoredSkinMeshes.Count; i++)
            {
                if (_authoredSkinMeshes[i] != null)
                {
                    _authoredSkinMeshes[i].SetPropertyBlock(_skinMpb);
                }
            }
        }

        private void SetDeathDissolve(float progress)
        {
            float clamped = Mathf.Clamp(progress, 0f, DissolveMax);
            if (_skinMpb == null)
            {
                return;
            }
            _skinMpb.SetFloat("death_dissolve", clamped);
            _skinMpb.SetFloat("_DeathDissolve", clamped);
            for (int i = 0; i < _authoredSkinMeshes.Count; i++)
            {
                if (_authoredSkinMeshes[i] != null)
                {
                    _authoredSkinMeshes[i].SetPropertyBlock(_skinMpb);
                }
            }
        }

        // ---------------------------------------------------------------------------------
        //  Hit reaction, hit flash and damage numbers
        // ---------------------------------------------------------------------------------

        public EnemyHitReaction HitReactionProfile()
        {
            if (Kind == EnemyCatalog.Boss)
            {
                return new EnemyHitReaction { Id = "boss_hit", Punch = 1.035f, Flash = 5.0f, Duration = 0.13f, Recoil = 0.025f };
            }
            if (Kind == EnemyCatalog.Elite)
            {
                return new EnemyHitReaction { Id = "elite_hit", Punch = 1.075f, Flash = 6.2f, Duration = 0.12f, Recoil = 0.055f };
            }
            return new EnemyHitReaction { Id = "normal_hit", Punch = 1.10f, Flash = 7.0f, Duration = 0.10f, Recoil = 0.085f };
        }

        private void PlayHitReaction(bool critical, bool killed, Vector3 hitPosition)
        {
            if (_visualRoot == null)
            {
                return;
            }
            EnemyHitReaction profile = HitReactionProfile();
            if (_hitReactionRoutine != null)
            {
                StopCoroutine(_hitReactionRoutine);
                _hitReactionRoutine = null;
            }
            if (_spawnRevealRoutine != null)
            {
                StopCoroutine(_spawnRevealRoutine);
                _spawnRevealRoutine = null;
            }
            _visualRoot.localScale = _visualRestScale;
            _visualRoot.localPosition = _visualRestPosition;

            Vector3 baseScale = _visualRestScale;
            Vector3 basePosition = _visualRestPosition;
            float punch = profile.Punch * (critical ? 1.035f : 1f);
            float duration = profile.Duration;
            Vector3 recoilDirection = Vector3.zero;
            if (Target != null)
            {
                recoilDirection = transform.position - TargetPosition;
                recoilDirection.y = 0f;
                if (recoilDirection.sqrMagnitude > 0.001f)
                {
                    recoilDirection = recoilDirection.normalized * profile.Recoil;
                }
            }
            if (_hitFlashRenderer != null)
            {
                _hitFlashRenderer.enabled = true;
                ApplyHitFlash(profile.Flash * (critical ? 1.18f : 1f), critical ? 0.30f : 0.20f);
            }
            float skinFlash = critical ? 1.10f : (killed ? 0.82f : 0.52f);
            Vector3 skinImpact = hitPosition.y > -1000f ? hitPosition : transform.position + new Vector3(0f, 0.72f, 0f);
            SetHitSkinContact(skinImpact);
            SetHitSkinFlash(skinFlash);
            _hitReactionRoutine = StartCoroutine(HitReactionRoutine(baseScale, basePosition, punch, duration, recoilDirection, skinFlash, critical, killed));
        }

        private IEnumerator HitReactionRoutine(Vector3 baseScale, Vector3 basePosition, float punch, float duration, Vector3 recoilDirection, float skinFlash, bool critical, bool killed)
        {
            float phaseOne = Mathf.Max(duration, 0.0001f);
            float punchWindow = phaseOne * 0.34f;
            float phaseTwo = phaseOne * 0.66f;
            float elapsed = 0f;
            while (elapsed < phaseOne)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / phaseOne);
                if (_visualRoot != null)
                {
                    float punchT = Mathf.Clamp01(elapsed / punchWindow);
                    float eased = EaseOutQuad(punchT);
                    _visualRoot.localScale = Vector3.LerpUnclamped(baseScale, baseScale * punch, eased);
                    _visualRoot.localPosition = Vector3.LerpUnclamped(basePosition, basePosition + recoilDirection, eased);
                }
                SetHitSkinFlash(Mathf.Lerp(skinFlash, 0f, t));
                if (_hitFlashRenderer != null)
                {
                    float flash = HitReactionProfile().Flash * (critical ? 1.18f : 1f);
                    ApplyHitFlash(Mathf.Lerp(flash, 0f, t), Mathf.Lerp(critical ? 0.30f : 0.20f, 0f, t));
                }
                yield return null;
            }
            Vector3 finalScale = baseScale * (killed ? 1.04f : 1f);
            elapsed = 0f;
            while (elapsed < phaseTwo)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / phaseTwo);
                if (_visualRoot != null)
                {
                    _visualRoot.localScale = Vector3.LerpUnclamped(baseScale * punch, finalScale, EaseBackOut(t));
                    _visualRoot.localPosition = Vector3.LerpUnclamped(basePosition + recoilDirection, basePosition, EaseOutQuad(t));
                }
                yield return null;
            }
            if (_visualRoot != null)
            {
                _visualRoot.localScale = finalScale;
                _visualRoot.localPosition = basePosition;
            }
            SetHitSkinFlash(0f);
            if (_hitFlashRenderer != null)
            {
                _hitFlashRenderer.enabled = false;
            }
            _hitReactionRoutine = null;
        }

        private void BuildHitFlash()
        {
            float scaleFactor = EnemyCatalog.HitFlashScale(Kind);
            GameObject flash = CreateMeshObject("HitFlash", BuiltinMesh("Cylinder.fbx"), transform, out _hitFlashRenderer);
            flash.transform.localPosition = new Vector3(0f, 0.66f * scaleFactor, 0f);
            flash.transform.localScale = new Vector3(0.98f * scaleFactor, 0.64f * scaleFactor, 0.98f * scaleFactor);
            _hitFlashMpb = new MaterialPropertyBlock();
            ApplyHitFlash(0f, 0f);
            _hitFlashRenderer.enabled = false;
        }

        private void ApplyHitFlash(float flash, float alpha)
        {
            if (_hitFlashRenderer == null)
            {
                return;
            }
            if (_hitFlashMpb == null)
            {
                _hitFlashMpb = new MaterialPropertyBlock();
            }
            Color albedo = new Color(1f, 0.86f, 0.58f);
            Color emission = new Color(1f, 0.58f, 0.16f);
            float blend = Mathf.Clamp01(flash / 7f);
            Color color = Color.Lerp(albedo, emission, blend);
            float boost = 1f + flash * 0.35f;
            color.r *= boost;
            color.g *= boost;
            color.b *= boost;
            color.a = Mathf.Clamp01(alpha);
            _hitFlashMpb.SetColor("_Color", color);
            _hitFlashMpb.SetFloat("hit_flash_emission", flash);
            _hitFlashRenderer.SetPropertyBlock(_hitFlashMpb);
        }

        private void SpawnDamageNumber(float amount, bool critical, bool killed)
        {
            if (!isActiveAndEnabled)
            {
                return;
            }
            if (_damageNumberCount >= MaxDamageNumbers && !critical && !killed)
            {
                return;
            }
            Transform parent = EffectParent();
            GameObject numberObject = new GameObject("DamageNumber");
            if (parent != null)
            {
                numberObject.transform.SetParent(parent, false);
            }
            numberObject.transform.position = transform.position + new Vector3(0f, 1.28f, 0f);
            TextMesh textMesh = numberObject.AddComponent<TextMesh>();
            Font font = LoadBuiltinFont();
            if (font != null)
            {
                textMesh.font = font;
            }
            textMesh.text = Mathf.RoundToInt(amount).ToString();
            textMesh.fontSize = critical ? 52 : (killed ? 44 : 34);
            textMesh.characterSize = (critical ? 0.0074f : (killed ? 0.0069f : 0.0062f)) * 10f;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
            textMesh.color = critical
                ? new Color(1f, 0.72f, 0.12f, 1f)
                : (killed ? new Color(1f, 0.42f, 0.16f, 1f) : new Color(0.92f, 0.97f, 1f, 1f));
            MeshRenderer renderer = numberObject.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
            _damageNumberCount++;
            _activeNumbers.Add(numberObject);
            StartCoroutine(DamageNumberRoutine(numberObject, textMesh, critical, killed));
        }

        private IEnumerator DamageNumberRoutine(GameObject numberObject, TextMesh textMesh, bool critical, bool killed)
        {
            float rise = critical ? 0.96f : (killed ? 0.78f : 0.66f);
            Vector3 start = numberObject.transform.position;
            Color baseColor = textMesh.color;
            const float life = 0.76f;
            const float fadeDelay = 0.18f;
            const float riseDuration = 0.58f;
            float elapsed = 0f;
            while (elapsed < life && numberObject != null)
            {
                elapsed += Time.deltaTime;
                if (numberObject != null)
                {
                    float riseT = Mathf.Clamp01(elapsed / riseDuration);
                    numberObject.transform.position = start + Vector3.up * (rise * EaseOutQuad(riseT));
                    float alpha = 1f;
                    if (elapsed > fadeDelay)
                    {
                        alpha = 1f - Mathf.Clamp01((elapsed - fadeDelay) / riseDuration);
                    }
                    Color color = baseColor;
                    color.a = alpha;
                    if (textMesh != null)
                    {
                        textMesh.color = color;
                    }
                    Camera mainCamera = Camera.main;
                    if (mainCamera != null)
                    {
                        numberObject.transform.rotation = mainCamera.transform.rotation;
                    }
                }
                yield return null;
            }
            _activeNumbers.Remove(numberObject);
            if (numberObject != null)
            {
                Destroy(numberObject);
            }
            _damageNumberCount = Mathf.Max(0, _damageNumberCount - 1);
        }

        // ---------------------------------------------------------------------------------
        //  Visual construction
        // ---------------------------------------------------------------------------------

        private void BuildVisual()
        {
            GameObject visualObject = DzAssetLibrary.Enemy(Kind, GetInstanceID(), Variant);
            if (visualObject != null)
            {
                visualObject.name = "Visual";
                float scaleFactor = EnemyCatalog.VisualScale(Kind, Variant);
                visualObject.transform.localScale = Vector3.one * scaleFactor;
                visualObject.transform.SetParent(transform, false);
                _visualRoot = visualObject.transform;
                _authoredVisual = visualObject.transform;
                _flinch = 0f;
                _flinchBaseRotation = _authoredVisual.localRotation;
                _animator = DzAssetLibrary.AnimationPlayer(visualObject, Kind);
                PlayAuthored(Kind == EnemyCatalog.Runner ? DzEnemyAnimator.RunArms : DzEnemyAnimator.Walk);
                AddArchetypeSignature();
                MountEnemyArmor();
                return;
            }

            // Primitive fallback mirroring Enemy.gd _build_visual fallback block.
            GameObject root = new GameObject("Visual");
            root.transform.SetParent(transform, false);
            _visualRoot = root.transform;

            Color bodyColor = new Color(0.26f, 0.58f, 0.32f);
            switch (Kind)
            {
                case EnemyCatalog.Runner:
                    bodyColor = new Color(0.55f, 0.85f, 0.24f);
                    root.transform.localScale = new Vector3(0.88f, 0.92f, 0.88f);
                    break;
                case EnemyCatalog.Brute:
                    bodyColor = new Color(0.58f, 0.16f, 0.12f);
                    root.transform.localScale = new Vector3(1.28f, 1.22f, 1.28f);
                    break;
                case EnemyCatalog.Elite:
                    bodyColor = new Color(0.58f, 0.20f, 0.78f);
                    root.transform.localScale = new Vector3(1.18f, 1.24f, 1.18f);
                    break;
            }
            Material bodyMaterial = DzAssetLibrary.FallbackMaterial(bodyColor);

            GameObject body = CreateMeshObject("Body", BuiltinMesh("Capsule.fbx"), root.transform, out MeshRenderer unusedBodyRenderer);
            body.transform.localPosition = new Vector3(0f, 0.66f, 0f);
            body.transform.localScale = new Vector3(0.68f, 0.625f, 0.68f);
            unusedBodyRenderer.sharedMaterial = bodyMaterial;

            GameObject head = CreateMeshObject("Head", BuiltinMesh("Sphere.fbx"), root.transform, out MeshRenderer headRenderer);
            head.transform.localPosition = new Vector3(0f, 1.48f, 0f);
            head.transform.localScale = new Vector3(0.54f, 0.54f, 0.54f);
            headRenderer.sharedMaterial = bodyMaterial;

            GameObject eye = CreateMeshObject("Eye", BuiltinMesh("Cube.fbx"), root.transform, out MeshRenderer eyeRenderer);
            eye.transform.localPosition = new Vector3(0f, 1.5f, -0.25f);
            eye.transform.localScale = new Vector3(0.34f, 0.06f, 0.05f);
            eyeRenderer.sharedMaterial = DzAssetLibrary.SignatureMaterial(new Color(1f, 0.16f, 0.08f), 3.0f);
            eyeRenderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        private void CacheAuthoredSkinMeshes()
        {
            _authoredSkinMeshes.Clear();
            _skinMpb = null;
            if (_authoredVisual == null)
            {
                return;
            }
            Renderer[] renderers = _authoredVisual.GetComponentsInChildren<Renderer>(true);
            _skinMpb = new MaterialPropertyBlock();
            if (renderers.Length > 0 && renderers[0] != null)
            {
                renderers[0].GetPropertyBlock(_skinMpb);
            }
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    _authoredSkinMeshes.Add(renderers[i]);
                }
            }
        }

        private void AddArchetypeSignature()
        {
            if (_authoredVisual == null)
            {
                return;
            }
            Color accent = EnemyCatalog.ArchetypeAccent(Kind, Variant, EliteAffix, BountyTarget);
            string signatureKey = "";
            switch (Kind)
            {
                case EnemyCatalog.Runner: signatureKey = "enemy_runner_blades"; break;
                case EnemyCatalog.Brute: signatureKey = "enemy_brute_shoulders"; break;
                case EnemyCatalog.Charger: signatureKey = "enemy_charger_ram"; break;
                case EnemyCatalog.Harrier: signatureKey = "enemy_harrier_wings"; break;
                case EnemyCatalog.Elite: signatureKey = "enemy_elite_crown"; break;
                case EnemyCatalog.Regenerator: signatureKey = "enemy_regenerator_sacs"; break;
                case EnemyCatalog.Boss: signatureKey = "boss_frame"; break;
            }
            if (signatureKey == "")
            {
                AddEyeBeacon(accent, new Vector3(0f, 1.62f, -0.28f), 0.055f);
                return;
            }
            AttachSignatureGlb(signatureKey, accent, Kind == EnemyCatalog.Boss ? 2.1f : 1.85f);
            if (Kind == EnemyCatalog.Boss)
            {
                string sigilKey = "boss_sigil_quarantine";
                switch (Variant)
                {
                    case "cinder_foundry": sigilKey = "boss_sigil_cinder"; break;
                    case "reactor_core": sigilKey = "boss_sigil_reactor"; break;
                    case "drowned_relay": sigilKey = "boss_sigil_drowned"; break;
                    default: sigilKey = "boss_sigil_quarantine"; break;
                }
                AttachSignatureGlb(sigilKey, accent, 2.3f);
                BuildBossPresence();
            }
        }

        private void AttachSignatureGlb(string key, Color accent, float energy)
        {
            GameObject signature = DzAssetLibrary.EnemySignature(key);
            if (signature == null)
            {
                return;
            }
            string metalFinish = key.StartsWith("boss", StringComparison.Ordinal) ? "boss_metal" : "signature_metal";
            Material metalMaterial = DzAssetLibrary.ProductionMaterial(metalFinish);
            Material glowMaterial = DzAssetLibrary.SignatureMaterial(accent, energy);
            Renderer[] renderers = signature.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }
                bool isGlow = false;
                Material[] materials = renderer.sharedMaterials;
                for (int m = 0; m < materials.Length; m++)
                {
                    if (materials[m] != null && materials[m].name.ToLowerInvariant().Contains("glow"))
                    {
                        isGlow = true;
                        break;
                    }
                }
                renderer.sharedMaterial = isGlow ? glowMaterial : metalMaterial;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }

            Transform signatureRoot = signature.transform;
            if (signatureRoot.GetComponent<Renderer>() != null)
            {
                signatureRoot.SetParent(transform, false);
                return;
            }
            List<Transform> children = new List<Transform>();
            for (int i = 0; i < signatureRoot.childCount; i++)
            {
                children.Add(signatureRoot.GetChild(i));
            }
            for (int i = 0; i < children.Count; i++)
            {
                children[i].SetParent(transform, false);
            }
            Destroy(signature);
        }

        private void AddEyeBeacon(Color color, Vector3 at, float size)
        {
            GameObject beacon = CreateMeshObject("SignatureBeacon", BuiltinMesh("Sphere.fbx"), transform, out MeshRenderer renderer);
            beacon.transform.localPosition = at;
            beacon.transform.localScale = new Vector3(size * 2f, size * 2f, size * 2f);
            renderer.sharedMaterial = DzAssetLibrary.SignatureMaterial(color, 3.2f);
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private void MountEnemyArmor()
        {
            if (_authoredVisual == null)
            {
                return;
            }
            GameObject armor = DzAssetLibrary.EnemyArmor(Kind);
            if (armor == null)
            {
                return;
            }
            armor.name = "EnemyArmor";
            _enemyArmorRoot = armor.transform;
            armor.transform.SetParent(_authoredVisual, false);

            Color accent = EnemyCatalog.ArchetypeAccent(Kind, Variant, EliteAffix, BountyTarget);
            Material armorMaterial = DzAssetLibrary.ProductionMaterial("signature_metal");
            Material glowMaterial = DzAssetLibrary.SignatureMaterial(accent, 1.65f);
            Renderer[] renderers = armor.GetComponentsInChildren<Renderer>(true);
            _enemyArmorPieces.Clear();
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }
                Material[] materials = renderer.sharedMaterials;
                for (int m = 0; m < materials.Length; m++)
                {
                    Material source = materials[m];
                    string sourceName = source != null ? source.name.ToLowerInvariant() : "";
                    if (sourceName.Contains("glow"))
                    {
                        materials[m] = glowMaterial;
                    }
                    else if (sourceName.Contains("enemy_armor"))
                    {
                        materials[m] = armorMaterial;
                    }
                }
                renderer.sharedMaterials = materials;
                _enemyArmorPieces.Add(renderer);
            }
            DzAssetLibrary.BindBoneExtras(armor, _authoredVisual.gameObject);
        }

        private void UpdateEnemyArmorLod()
        {
            if (_enemyArmorPieces.Count == 0 || Target == null)
            {
                return;
            }
            float lodSq = DzPerformance.EffectsReduced() ? 144f : 400f;
            Vector3 targetPosition = TargetPosition;
            bool visibleNow = Kind == EnemyCatalog.Boss || (targetPosition - transform.position).sqrMagnitude < lodSq;
            for (int i = 0; i < _enemyArmorPieces.Count; i++)
            {
                Renderer piece = _enemyArmorPieces[i];
                if (piece != null && piece.enabled != visibleNow)
                {
                    piece.enabled = visibleNow;
                }
            }
        }

        private void ApplyMobileShadowBudget()
        {
            bool keepBodyShadows = Kind == EnemyCatalog.Boss || Kind == EnemyCatalog.Elite;
            Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }
                bool isBody = _authoredVisual != null
                    && (renderer.transform == _authoredVisual || renderer.transform.IsChildOf(_authoredVisual));
                if (!(keepBodyShadows && isBody))
                {
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                }
            }
        }

        private void BuildContactShadow()
        {
            GameObject shadow = CreateMeshObject("EnemyContactShadow", BuiltinMesh("Quad.fbx"), transform, out MeshRenderer renderer);
            _contactShadow = shadow.transform;
            float radius = EnemyCatalog.ContactShadowRadius(Kind);
            shadow.transform.localPosition = new Vector3(0f, 0.012f, 0f);
            shadow.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            shadow.transform.localScale = new Vector3(radius * 2f, radius * 2f, 1f);
            renderer.sharedMaterial = DzAssetLibrary.ContactShadowMaterial();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            SetDeathShadowOpacity(1f);
        }

        private void PlaySpawnReveal()
        {
            if (_visualRoot == null || _contactShadow == null)
            {
                return;
            }
            if (_spawnRevealRoutine != null)
            {
                StopCoroutine(_spawnRevealRoutine);
                _spawnRevealRoutine = null;
            }
            bool boss = Kind == EnemyCatalog.Boss;
            float duration = boss ? 0.30f : 0.18f;
            float visualDrop = boss ? -0.12f : -0.075f;
            float shadowStart = boss ? 0.46f : 0.62f;
            Vector3 finalVisualPosition = _visualRestPosition;
            Vector3 finalShadowScale = _contactShadow.localScale;
            _spawnRevealRoutine = StartCoroutine(SpawnRevealRoutine(duration, finalVisualPosition, finalShadowScale, visualDrop, shadowStart));
        }

        private IEnumerator SpawnRevealRoutine(float duration, Vector3 finalVisualPosition, Vector3 finalShadowScale, float visualDrop, float shadowStart)
        {
            if (_visualRoot != null)
            {
                _visualRoot.localPosition = finalVisualPosition + new Vector3(0f, visualDrop, 0f);
            }
            if (_contactShadow != null)
            {
                _contactShadow.localScale = finalShadowScale * shadowStart;
            }
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                if (_visualRoot != null)
                {
                    _visualRoot.localPosition = Vector3.LerpUnclamped(
                        finalVisualPosition + new Vector3(0f, visualDrop, 0f), finalVisualPosition, EaseBackOut(t));
                }
                if (_contactShadow != null)
                {
                    _contactShadow.localScale = Vector3.LerpUnclamped(finalShadowScale * shadowStart, finalShadowScale, EaseOutQuad(t));
                }
                yield return null;
            }
            if (_visualRoot != null)
            {
                _visualRoot.localPosition = finalVisualPosition;
            }
            if (_contactShadow != null)
            {
                _contactShadow.localScale = finalShadowScale;
            }
            _spawnRevealRoutine = null;
        }

        // ---------------------------------------------------------------------------------
        //  Animation
        // ---------------------------------------------------------------------------------

        private float MeleeAttackAnimationRange()
        {
            return EnemyCatalog.ContactAttackRange(Kind) + 0.08f;
        }

        private void UpdateAuthoredAnimation(float distance)
        {
            if (_animator == null || Dead)
            {
                return;
            }
            if (ChargeActive && _animator.HasClip(DzEnemyAnimator.RunAttack))
            {
                PlayAuthored(DzEnemyAnimator.RunAttack);
                return;
            }
            if (_animHoldLeft > 0f && _animator.HasClip(DzEnemyAnimator.HitReact))
            {
                PlayAuthored(DzEnemyAnimator.HitReact);
                return;
            }
            if (Kind != EnemyCatalog.Harrier && distance <= MeleeAttackAnimationRange() && _animator.HasClip(DzEnemyAnimator.IdleAttack))
            {
                PlayAuthored(DzEnemyAnimator.IdleAttack);
                return;
            }
            if ((Kind == EnemyCatalog.Runner || Kind == EnemyCatalog.Elite || Kind == EnemyCatalog.Boss)
                && _animator.HasClip(DzEnemyAnimator.RunArms))
            {
                PlayAuthored(DzEnemyAnimator.RunArms);
            }
            else
            {
                PlayAuthored(DzEnemyAnimator.Walk);
            }

            // Slow / standoff movement slows the imported legs; heavy archetypes keep a slower gait.
            float planarSpeed = new Vector2(_velocity.x, _velocity.z).magnitude;
            float pace = Mathf.Clamp(planarSpeed / Mathf.Max(MoveSpeed, 0.01f), 0.40f, 1.16f);
            pace *= EnemyCatalog.AnimationPaceMultiplier(Kind);
            _animator.SetSpeed(DzEnemyAnimator.MoveTowards(_animator.Speed, pace, 0.22f));
        }

        private void PlayAuthored(string name)
        {
            if (_animator == null || !_animator.HasClip(name))
            {
                return;
            }
            if (name != DzEnemyAnimator.RunArms && name != DzEnemyAnimator.Walk)
            {
                _animator.SetSpeed(1f);
            }
            if (CurrentAnim == name)
            {
                return;
            }
            CurrentAnim = name;
            float fade = (name == DzEnemyAnimator.IdleAttack || name == DzEnemyAnimator.HitReact) ? 0.08f : 0.12f;
            _animator.Play(name, fade);
        }

        // ---------------------------------------------------------------------------------
        //  Audio cues
        // ---------------------------------------------------------------------------------

        private void PlayCue(string key, float volumeDb)
        {
            CueRequested?.Invoke(key, volumeDb);
        }

        // ---------------------------------------------------------------------------------
        //  Helpers: overlays, meshes, math
        // ---------------------------------------------------------------------------------

        private Transform EffectParent()
        {
            if (SharedEffectsRoot != null)
            {
                return SharedEffectsRoot;
            }
            return transform.parent != null ? transform.parent : transform;
        }

        private static GameObject CreateMeshObject(string name, Mesh mesh, Transform parent, out MeshRenderer renderer)
        {
            GameObject go = new GameObject(name);
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
            }
            MeshFilter filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = DzAssetLibrary.UnlitTransparent();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return go;
        }

        private static GameObject CreateOverlayObject(string name, Mesh mesh, Transform parent, out MeshRenderer renderer)
        {
            GameObject go = new GameObject(name);
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
            }
            MeshFilter filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = DzAssetLibrary.UnlitTransparent();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return go;
        }

        private static void ApplyOverlayColor(Renderer renderer, MaterialPropertyBlock mpb, Color color, float energy)
        {
            if (renderer == null)
            {
                return;
            }
            if (mpb == null)
            {
                return;
            }
            float boost = Mathf.Max(1f, energy * 0.6f);
            Color boosted = new Color(color.r * boost, color.g * boost, color.b * boost, color.a);
            mpb.SetColor("_Color", boosted);
            mpb.SetFloat("overlay_energy", energy);
            renderer.SetPropertyBlock(mpb);
        }

        private static Font LoadBuiltinFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }
            return font;
        }

        private static float EaseOutQuad(float t)
        {
            float inv = 1f - Mathf.Clamp01(t);
            return 1f - inv * inv;
        }

        private static float EaseInExpo(float t)
        {
            float clamped = Mathf.Clamp01(t);
            return clamped <= 0f ? 0f : Mathf.Pow(2f, 10f * (clamped - 1f));
        }

        private static float EaseBackOut(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float x = Mathf.Clamp01(t) - 1f;
            return 1f + c3 * x * x * x + c1 * x * x;
        }

        private static Mesh BuiltinMesh(string builtinName)
        {
            Mesh cached;
            if (BuiltinMeshCache.TryGetValue(builtinName, out cached) && cached != null)
            {
                return cached;
            }
            Mesh mesh = Resources.GetBuiltinResource<Mesh>(builtinName);
            if (mesh == null)
            {
                PrimitiveType type = PrimitiveType.Cube;
                if (builtinName.StartsWith("Sphere")) type = PrimitiveType.Sphere;
                else if (builtinName.StartsWith("Capsule")) type = PrimitiveType.Capsule;
                else if (builtinName.StartsWith("Cylinder")) type = PrimitiveType.Cylinder;
                else if (builtinName.StartsWith("Quad")) type = PrimitiveType.Quad;
                else if (builtinName.StartsWith("Plane")) type = PrimitiveType.Plane;
                GameObject temp = GameObject.CreatePrimitive(type);
                mesh = temp.GetComponent<MeshFilter>() != null ? temp.GetComponent<MeshFilter>().sharedMesh : null;
                Destroy(temp);
            }
            if (mesh != null)
            {
                BuiltinMeshCache[builtinName] = mesh;
            }
            return mesh;
        }

        private static Mesh RingMesh(float radius, bool boss)
        {
            string key = radius.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture) + "|" + (boss ? "boss" : "normal");
            Mesh cached;
            if (RingMeshCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            int segments = boss ? 40 : 32;
            float inner = radius * (boss ? 0.82f : 0.86f);
            float outer = radius;
            int vertexCount = (segments + 1) * 2;
            Vector3[] vertices = new Vector3[vertexCount];
            Vector3[] normals = new Vector3[vertexCount];
            int[] triangles = new int[segments * 6];
            for (int i = 0; i <= segments; i++)
            {
                float angle = Mathf.PI * 2f * i / segments;
                float cos = Mathf.Cos(angle);
                float sin = Mathf.Sin(angle);
                vertices[i * 2] = new Vector3(cos * inner, 0f, sin * inner);
                vertices[i * 2 + 1] = new Vector3(cos * outer, 0f, sin * outer);
                normals[i * 2] = Vector3.up;
                normals[i * 2 + 1] = Vector3.up;
            }
            int triangle = 0;
            for (int i = 0; i < segments; i++)
            {
                int a = i * 2;
                int b = i * 2 + 1;
                int c = (i + 1) * 2;
                int d = (i + 1) * 2 + 1;
                triangles[triangle++] = a;
                triangles[triangle++] = c;
                triangles[triangle++] = b;
                triangles[triangle++] = c;
                triangles[triangle++] = d;
                triangles[triangle++] = b;
            }
            Mesh mesh = new Mesh();
            mesh.name = "DZ_TelegraphRing";
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            RingMeshCache[key] = mesh;
            return mesh;
        }
    }
}
