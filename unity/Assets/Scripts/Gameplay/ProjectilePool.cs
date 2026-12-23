using System;
using System.Collections.Generic;
using DeadlineZero.Data;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>World-space impact/feedback payload for VFX, audio and HUD listeners.</summary>
    public struct ProjectileImpactEvent
    {
        /// <summary>Primary position (impact point, splash enemy, chain endpoint or blast center).</summary>
        public Vector3 Position;

        /// <summary>Chain origin (arc link) — zero for other kinds.</summary>
        public Vector3 Origin;

        public bool Critical;

        /// <summary>"hit", "splash-blast", "splash-hit" or "arc-link".</summary>
        public string Kind;

        public string Profile;
        public Color Color;
        public float Scale;
    }

    /// <summary>
    /// Pooled allied/hostile projectile runtime ported from Projectile.gd and EnemyProjectile.gd.
    /// 64 allied slots, 24 hostile slots (plan Phase 5.2). All simulation shares one Tick loop.
    /// </summary>
    public class ProjectilePool : MonoBehaviour
    {
        public const int ALLIED_POOL_SIZE = 64;
        public const int HOSTILE_POOL_SIZE = 24;

        public const float PROJECTILE_LIFETIME = 1.8f;
        public const float PROJECTILE_RADIUS = 0.34f;
        public const float CRITICAL_DAMAGE_MULT = 1.75f;
        public const float HIT_HEIGHT_OFFSET = 0.55f;
        public const float CHAIN_RADIUS = 3.8f;
        public const float CHAIN_HEIGHT_OFFSET = 0.62f;
        public const float CHAIN_FIRST_FALLOFF = 0.56f;
        public const float CHAIN_NEXT_FALLOFF = 0.38f;
        public const float BURN_DURATION = 2.0f;
        public const float ARC_SHOCK_DURATION = 0.24f;
        public const float SPLASH_FX_SCALE = 0.72f;
        public const float CHAIN_FX_SCALE = 0.78f;
        public const float CORE_DIAMETER_FACTOR = 1.64f;
        public const float TRAIL_WIDTH_FACTOR = 0.72f;
        public const float TRAIL_BEHIND_FACTOR = 0.52f;
        public const float CRITICAL_FX_SCALE = 1.70f;
        public const float SPLASH_HIT_HEIGHT = 0.45f;
        public const float COLLISION_EPSILON = 0.000001f;
        public static readonly Vector3 NoHitPosition = new Vector3(0f, -9999f, 0f);

        private static ProjectilePool _instance;

        private class AlliedSlot
        {
            public int Index;
            public bool Active;
            public float Age;
            public Vector3 Position;
            public Vector3 Velocity;
            public float Damage;
            public float Lifetime;
            public float Radius;
            public float CriticalChance;
            public float TrailLength;
            public float TrailWidth;
            public float CoreRadius;
            public float ImpactScale;
            public Color Tint;
            public string Profile;
            public int PierceRemaining;
            public int ChainTargets;
            public float SplashRadius;
            public float SplashDamageRatio;
            public float BurnRatio;
            public float SlowMultiplier;
            public float SlowDuration;
            public float GiantSlayerMultiplier;
            public bool SpawnSecondaryFx;
            public bool CombatEnabled;
            public long Sequence;
            public GameObject Root;
            public Transform RootTransform;
            public Transform CoreTransform;
            public Transform TrailTransform;
            public Transform FlameTransform;
            public Transform ArcTransform;
            public Transform SparkTransformA;
            public Transform SparkTransformB;
            public MeshRenderer CoreRenderer;
            public MeshRenderer TrailRenderer;
            public MeshRenderer FlameRenderer;
            public MeshRenderer ArcRenderer;
            public MeshRenderer SparkRendererA;
            public MeshRenderer SparkRendererB;
            public readonly HashSet<IEnemyTarget> HitEnemies = new HashSet<IEnemyTarget>();
        }

        private AlliedSlot[] _allied;
        private EnemyProjectile[] _hostiles;
        private long _sequence;
        private readonly List<IEnemyTarget> _candidateScratch = new List<IEnemyTarget>(128);
        private readonly List<IEnemyTarget> _hitScratch = new List<IEnemyTarget>(32);
        private readonly List<IEnemyTarget> _secondaryScratch = new List<IEnemyTarget>(32);
        private Comparison<IEnemyTarget> _hitComparison;
        private Comparison<IEnemyTarget> _secondaryComparison;
        private Vector3 _sortFrom;
        private Vector3 _sortTo;
        private float _sortRadius;
        private Vector3 _secondaryOrigin;

        /// <summary>Raised for every allied hit, splash, splash-hit and arc link.</summary>
        public event Action<ProjectileImpactEvent> Impact;

        /// <summary>Raised when a hostile bolt reaches the player.</summary>
        public event Action<EnemyProjectile, Vector3> HostileImpact;

        public static ProjectilePool Instance
        {
            get { return _instance; }
        }

        public int ActiveAlliedCount
        {
            get
            {
                int count = 0;
                if (_allied != null)
                {
                    for (int i = 0; i < _allied.Length; i++)
                    {
                        if (_allied[i].Active)
                        {
                            count++;
                        }
                    }
                }
                return count;
            }
        }

        public int ActiveHostileCount
        {
            get
            {
                int count = 0;
                if (_hostiles != null)
                {
                    for (int i = 0; i < _hostiles.Length; i++)
                    {
                        EnemyProjectile projectile = _hostiles[i];
                        if (projectile != null && projectile.Active)
                        {
                            count++;
                        }
                    }
                }
                return count;
            }
        }

        /// <summary>Hostile bolt color used by the pool: orange (1.0, 0.30, 0.08) or colorblind amber.</summary>
        public static Color HostileBoltColor()
        {
            return DzAccessibility.HostileBoltColor();
        }

        /// <summary>Returns the active pool, creating a scene object on demand.</summary>
        public static ProjectilePool Ensure()
        {
            if (_instance != null)
            {
                return _instance;
            }
            ProjectilePool existing = FindFirstObjectByType<ProjectilePool>();
            if (existing != null)
            {
                _instance = existing;
                return existing;
            }
            GameObject host = new GameObject("ProjectilePool");
            ProjectilePool created = host.AddComponent<ProjectilePool>();
            if (_instance == null)
            {
                _instance = created;
            }
            // Edit-mode probes / batchmode do not invoke Awake on AddComponent; init is idempotent.
            created.InitializeSlots();
            return created;
        }

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
            }
            InitializeSlots();
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        private void InitializeSlots()
        {
            if (_allied != null)
            {
                return;
            }
            _allied = new AlliedSlot[ALLIED_POOL_SIZE];
            for (int i = 0; i < _allied.Length; i++)
            {
                AlliedSlot slot = new AlliedSlot();
                slot.Index = i;
                slot.Profile = WeaponController.PROFILE_VANGUARD;
                slot.SlowMultiplier = 1f;
                slot.GiantSlayerMultiplier = 1f;
                slot.TrailLength = 0.55f;
                slot.CoreRadius = 0.11f;
                slot.TrailWidth = 0.062f;
                slot.ImpactScale = 1f;
                slot.Radius = PROJECTILE_RADIUS;
                slot.Lifetime = PROJECTILE_LIFETIME;
                slot.CombatEnabled = true;
                _allied[i] = slot;
            }
            _hostiles = new EnemyProjectile[HOSTILE_POOL_SIZE];
            _hitComparison = CompareSweptHits;
            _secondaryComparison = CompareSecondaryDistance;
        }

        private void Update()
        {
            Tick(Time.deltaTime);
        }

        /// <summary>Advances every active allied/hostile projectile (called by Unity Update).</summary>
        public void Tick(float delta)
        {
            if (delta <= 0f)
            {
                return;
            }
            if (_allied == null)
            {
                InitializeSlots();
            }
            for (int i = 0; i < _allied.Length; i++)
            {
                AlliedSlot slot = _allied[i];
                if (slot.Active)
                {
                    TickAlliedSlot(slot, delta);
                }
            }
            for (int i = 0; i < _hostiles.Length; i++)
            {
                EnemyProjectile projectile = _hostiles[i];
                if (projectile != null && projectile.Active)
                {
                    if (!projectile.Tick(delta))
                    {
                        projectile.Deactivate();
                    }
                }
            }
        }

        /// <summary>
        /// Spawns one allied projectile. Profile defaults (rail pierce 2, inferno splash/burn,
        /// cryo slow, arc chain 2) are applied first, then the player's additive bonuses, exactly
        /// as Projectile.gd _apply_profile followed by Player.gd _fire_at.
        /// </summary>
        public int SpawnAllied(
            Vector3 origin,
            Vector3 direction,
            float speed,
            float damage,
            Color tint,
            string profile,
            int pierceAdd = 0,
            int chainAdd = 0,
            float criticalChance = 0f,
            float burnRatioAdd = 0f,
            float slowRatio = 0f,
            float slowDurationBonus = 0f,
            float giantSlayerMultiplier = 1f,
            float splashRadiusBonus = 0f,
            float splashRatioBonus = 0f,
            bool spawnSecondaryFx = true)
        {
            if (direction.sqrMagnitude < COLLISION_EPSILON)
            {
                return -1;
            }
            if (_allied == null)
            {
                InitializeSlots();
            }
            string requestedProfile = string.IsNullOrEmpty(profile) ? WeaponController.PROFILE_VANGUARD : profile;
            WeaponProfileDef feedback = WeaponProfiles.Profile(requestedProfile);
            string canonicalProfile = string.IsNullOrEmpty(feedback.Id) ? requestedProfile : feedback.Id;

            AlliedSlot slot = GetFreeAlliedSlot();
            slot.Active = true;
            slot.Age = 0f;
            slot.Position = origin;
            slot.Velocity = direction.normalized * speed;
            slot.Damage = damage;
            slot.Lifetime = PROJECTILE_LIFETIME;
            slot.Radius = PROJECTILE_RADIUS;
            slot.Tint = tint;
            slot.Profile = canonicalProfile;
            slot.Sequence = ++_sequence;
            slot.CombatEnabled = true;
            slot.SpawnSecondaryFx = spawnSecondaryFx;
            slot.CriticalChance = criticalChance;
            slot.GiantSlayerMultiplier = giantSlayerMultiplier;
            slot.HitEnemies.Clear();

            float projectileScale = feedback.ProjectileScale <= 0f ? 1f : feedback.ProjectileScale;
            slot.TrailLength = feedback.TrailLength > 0f ? feedback.TrailLength : 0.55f;
            slot.ImpactScale = feedback.ImpactWeight > 0f ? feedback.ImpactWeight : 1f;
            slot.CoreRadius = 0.11f * projectileScale;
            slot.TrailWidth = 0.062f * projectileScale;
            slot.PierceRemaining = WeaponController.ProtocolPierceBudget(canonicalProfile);
            slot.ChainTargets = 0;
            slot.SplashRadius = 0f;
            slot.SplashDamageRatio = 0f;
            slot.BurnRatio = 0f;
            slot.SlowMultiplier = 1f;
            slot.SlowDuration = 0f;

            switch (canonicalProfile)
            {
                case WeaponController.PROFILE_SCATTER:
                    slot.TrailWidth *= 1.40f;
                    break;
                case WeaponController.PROFILE_RAIL:
                    slot.TrailWidth *= 0.64f;
                    slot.PierceRemaining = WeaponController.PROTOCOL_RAIL_PIERCE;
                    break;
                case WeaponController.PROFILE_INFERNO:
                    slot.TrailWidth *= 1.24f;
                    slot.SplashRadius = WeaponController.PROTOCOL_INFERNO_SPLASH_RADIUS;
                    slot.SplashDamageRatio = WeaponController.PROTOCOL_INFERNO_SPLASH_RATIO;
                    slot.BurnRatio = WeaponController.PROTOCOL_INFERNO_BURN_RATIO;
                    break;
                case WeaponController.PROFILE_CRYO:
                    slot.TrailWidth *= 1.18f;
                    Vector2 slow = WeaponController.ProtocolSlow(WeaponController.PROFILE_CRYO);
                    slot.SlowMultiplier = slow.x;
                    slot.SlowDuration = slow.y;
                    break;
                case WeaponController.PROFILE_ARC:
                    slot.TrailWidth *= 0.82f;
                    slot.ChainTargets = WeaponController.PROTOCOL_ARC_CHAIN_TARGETS;
                    break;
            }

            slot.PierceRemaining += pierceAdd;
            slot.ChainTargets += chainAdd;
            slot.BurnRatio += burnRatioAdd;
            if (slowRatio > 0f)
            {
                slot.SlowMultiplier = Mathf.Min(slot.SlowMultiplier, 1f - slowRatio);
                slot.SlowDuration = Mathf.Max(slot.SlowDuration, WeaponController.SLOW_BONUS_BASE_DURATION + slowDurationBonus);
            }
            if (splashRatioBonus > 0f)
            {
                slot.SplashRadius = Mathf.Max(slot.SplashRadius, WeaponController.SPLASH_BONUS_BASE_RADIUS + splashRadiusBonus);
                slot.SplashDamageRatio += splashRatioBonus;
            }

            EnsureAlliedVisual(slot);
            ConfigureAlliedVisual(slot);
            if (slot.Root != null)
            {
                slot.Root.SetActive(true);
            }
            slot.RootTransform.position = origin;
            if (slot.Velocity.sqrMagnitude > 0.01f)
            {
                slot.RootTransform.rotation = Quaternion.LookRotation(slot.Velocity.normalized, Vector3.up);
            }
            return slot.Index;
        }

        /// <summary>
        /// Spawns (or recycles) a hostile bolt using EnemyProjectile.configure semantics.
        /// Direction comes from origin → targetPosition (planar), default speed 8.6 m/s.
        /// </summary>
        public int SpawnHostile(Vector3 origin, Vector3 targetPosition, PlayerController target, float damage, float speed = EnemyProjectile.DEFAULT_SPEED)
        {
            if (_hostiles == null)
            {
                InitializeSlots();
            }
            int index = -1;
            for (int i = 0; i < _hostiles.Length; i++)
            {
                if (_hostiles[i] == null || !_hostiles[i].Active)
                {
                    index = i;
                    break;
                }
            }
            if (index < 0)
            {
                index = 0;
            }
            EnemyProjectile projectile = _hostiles[index];
            if (projectile == null)
            {
                GameObject host = new GameObject("HostileProjectile_" + index);
                host.transform.SetParent(transform, false);
                projectile = host.AddComponent<EnemyProjectile>();
                projectile.Impacted += OnHostileImpacted;
                _hostiles[index] = projectile;
            }
            projectile.Launch(origin, targetPosition, target, damage, speed);
            return index;
        }

        private void OnHostileImpacted(EnemyProjectile projectile, Vector3 position)
        {
            Action<EnemyProjectile, Vector3> handler = HostileImpact;
            if (handler != null)
            {
                handler(projectile, position);
            }
        }

        private AlliedSlot GetFreeAlliedSlot()
        {
            for (int i = 0; i < _allied.Length; i++)
            {
                if (!_allied[i].Active)
                {
                    return _allied[i];
                }
            }
            // Pool exhausted: recycle the oldest active projectile so firing never blocks.
            AlliedSlot oldest = _allied[0];
            for (int i = 1; i < _allied.Length; i++)
            {
                if (_allied[i].Sequence < oldest.Sequence)
                {
                    oldest = _allied[i];
                }
            }
            ReleaseAllied(oldest);
            return oldest;
        }

        private void ReleaseAllied(AlliedSlot slot)
        {
            slot.Active = false;
            slot.HitEnemies.Clear();
            if (slot.Root != null && slot.Root.activeSelf)
            {
                slot.Root.SetActive(false);
            }
        }

        private void TickAlliedSlot(AlliedSlot slot, float delta)
        {
            if (!slot.CombatEnabled)
            {
                return;
            }
            slot.Age += delta;
            Vector3 from = slot.Position;
            Vector3 to = from + slot.Velocity * delta;
            slot.Position = to;
            slot.RootTransform.position = to;

            CollectHitCandidates(slot, from, to);
            for (int i = 0; i < _hitScratch.Count; i++)
            {
                IEnemyTarget enemy = _hitScratch[i];
                if (enemy == null || enemy.Dead || slot.HitEnemies.Contains(enemy))
                {
                    continue;
                }
                bool critical = UnityEngine.Random.value < slot.CriticalChance;
                float dealtDamage = slot.Damage * (critical ? CRITICAL_DAMAGE_MULT : 1f);
                Vector3 impactPoint = SweptContactPoint(from, to, enemy, slot.Radius);
                slot.HitEnemies.Add(enemy);

                float hitDamage = dealtDamage;
                if (slot.GiantSlayerMultiplier != 1f && DzEnemyKinds.IsGiant(enemy.Kind))
                {
                    hitDamage *= slot.GiantSlayerMultiplier;
                }
                enemy.TakeDamage(hitDamage, critical, false, impactPoint);
                ApplyProtocolHit(slot, enemy, hitDamage);
                RaiseImpact(new ProjectileImpactEvent
                {
                    Position = impactPoint,
                    Critical = critical,
                    Kind = "hit",
                    Profile = slot.Profile,
                    Color = critical ? new Color(1f, 0.76f, 0.18f) : slot.Tint,
                    Scale = (critical ? CRITICAL_FX_SCALE : 1f) * slot.ImpactScale
                });
                if (slot.PierceRemaining > 0)
                {
                    slot.PierceRemaining -= 1;
                    continue;
                }
                ReleaseAllied(slot);
                return;
            }
            if (slot.Age >= slot.Lifetime)
            {
                ReleaseAllied(slot);
            }
        }

        private void CollectHitCandidates(AlliedSlot slot, Vector3 from, Vector3 to)
        {
            _hitScratch.Clear();
            Vector3 segment = to - from;
            segment.y = 0f;
            float travel = segment.magnitude;
            Vector3 midpoint = Vector3.Lerp(from, to, 0.5f);
            float queryRadius = Mathf.Max(slot.Radius, DzEnemyKinds.MAX_PROJECTILE_HIT_RADIUS) + travel * 0.5f;

            EnemyRegistry.Query(midpoint, queryRadius, _candidateScratch);
            for (int i = 0; i < _candidateScratch.Count; i++)
            {
                IEnemyTarget enemy = _candidateScratch[i];
                if (enemy == null || enemy.Dead || slot.HitEnemies.Contains(enemy))
                {
                    continue;
                }
                Vector3 offset = enemy.Position - from;
                offset.y = 0f;
                float t = 0f;
                if (segment.sqrMagnitude > COLLISION_EPSILON)
                {
                    t = Mathf.Clamp(Vector3.Dot(offset, segment) / segment.sqrMagnitude, 0f, 1f);
                }
                Vector3 closest = from + segment * t;
                Vector3 miss = enemy.Position - closest;
                miss.y = 0f;
                float effectiveRadius = Mathf.Max(slot.Radius, enemy.HitRadius);
                if (miss.sqrMagnitude <= effectiveRadius * effectiveRadius)
                {
                    _hitScratch.Add(enemy);
                }
            }

            if (_hitScratch.Count > 1)
            {
                _sortFrom = from;
                _sortTo = to;
                _sortRadius = slot.Radius;
                _hitScratch.Sort(_hitComparison);
            }
        }

        private int CompareSweptHits(IEnemyTarget a, IEnemyTarget b)
        {
            float aFraction = SweptEntryFraction(_sortFrom, _sortTo, a, _sortRadius);
            float bFraction = SweptEntryFraction(_sortFrom, _sortTo, b, _sortRadius);
            if (Mathf.Approximately(aFraction, bFraction))
            {
                return a.GetHashCode().CompareTo(b.GetHashCode());
            }
            return aFraction < bFraction ? -1 : 1;
        }

        private int CompareSecondaryDistance(IEnemyTarget a, IEnemyTarget b)
        {
            float aDistance = (a.Position - _secondaryOrigin).sqrMagnitude;
            float bDistance = (b.Position - _secondaryOrigin).sqrMagnitude;
            if (Mathf.Approximately(aDistance, bDistance))
            {
                return a.GetHashCode().CompareTo(b.GetHashCode());
            }
            return aDistance < bDistance ? -1 : 1;
        }

        /// <summary>Earliest 2D segment/silhouette intersection in [0, 1]; starting inside yields 0.</summary>
        public static float SweptEntryFraction(Vector3 from, Vector3 to, IEnemyTarget enemy, float radius)
        {
            Vector2 center = new Vector2(enemy.Position.x, enemy.Position.z);
            Vector2 origin = new Vector2(from.x, from.z);
            Vector2 travel = new Vector2(to.x - from.x, to.z - from.z);
            float effectiveRadius = Mathf.Max(radius, enemy.HitRadius);
            float a = travel.sqrMagnitude;
            if (a <= COLLISION_EPSILON)
            {
                return 0f;
            }
            Vector2 offset = origin - center;
            float b = 2f * Vector2.Dot(offset, travel);
            float c = offset.sqrMagnitude - effectiveRadius * effectiveRadius;
            if (c <= 0f)
            {
                return 0f;
            }
            float discriminant = b * b - 4f * a * c;
            return Mathf.Clamp((-b - Mathf.Sqrt(Mathf.Max(discriminant, 0f))) / (2f * a), 0f, 1f);
        }

        public static Vector3 SweptContactPoint(Vector3 from, Vector3 to, IEnemyTarget enemy, float radius)
        {
            Vector3 contact = Vector3.Lerp(from, to, SweptEntryFraction(from, to, enemy, radius));
            contact.y = enemy.Position.y + HIT_HEIGHT_OFFSET;
            return contact;
        }

        private void ApplyProtocolHit(AlliedSlot slot, IEnemyTarget primary, float dealtDamage)
        {
            if (primary == null || primary.Dead)
            {
                return;
            }
            if (slot.Profile == WeaponController.PROFILE_ARC)
            {
                primary.ApplyShock(ARC_SHOCK_DURATION);
            }
            if (slot.BurnRatio > 0f)
            {
                primary.ApplyBurn(dealtDamage * slot.BurnRatio, BURN_DURATION);
            }
            if (slot.SlowMultiplier < 1f && slot.SlowDuration > 0f)
            {
                primary.ApplySlow(slot.SlowMultiplier, slot.SlowDuration);
            }
            if (slot.ChainTargets > 0)
            {
                ApplyChain(slot, primary, dealtDamage);
            }
            if (slot.SplashRadius > 0f)
            {
                ApplySplash(slot, primary, dealtDamage * slot.SplashDamageRatio, slot.SplashRadius);
            }
        }

        private void ApplySplash(AlliedSlot slot, IEnemyTarget primary, float splashDamage, float rangeRadius)
        {
            if (rangeRadius <= 0f || primary == null)
            {
                return;
            }
            if (slot.SpawnSecondaryFx)
            {
                RaiseImpact(new ProjectileImpactEvent
                {
                    Position = primary.Position,
                    Kind = "splash-blast",
                    Profile = slot.Profile,
                    Color = new Color(1f, 0.24f, 0.035f),
                    Scale = rangeRadius
                });
            }
            EnemyRegistry.Query(primary.Position, rangeRadius, _secondaryScratch);
            for (int i = 0; i < _secondaryScratch.Count; i++)
            {
                IEnemyTarget enemy = _secondaryScratch[i];
                if (enemy == null || enemy.Dead || ReferenceEquals(enemy, primary))
                {
                    continue;
                }
                Vector3 offset = enemy.Position - primary.Position;
                offset.y = 0f;
                if (offset.sqrMagnitude > rangeRadius * rangeRadius)
                {
                    continue;
                }
                enemy.TakeDamage(splashDamage, false, false, NoHitPosition);
                if (slot.SpawnSecondaryFx)
                {
                    RaiseImpact(new ProjectileImpactEvent
                    {
                        Position = enemy.Position + new Vector3(0f, SPLASH_HIT_HEIGHT, 0f),
                        Kind = "splash-hit",
                        Profile = slot.Profile,
                        Color = new Color(1f, 0.24f, 0.035f),
                        Scale = SPLASH_FX_SCALE
                    });
                }
            }
        }

        private void ApplyChain(AlliedSlot slot, IEnemyTarget primary, float dealtDamage)
        {
            if (slot.ChainTargets <= 0 || primary == null)
            {
                return;
            }
            EnemyRegistry.Query(primary.Position, CHAIN_RADIUS, _secondaryScratch);
            for (int i = _secondaryScratch.Count - 1; i >= 0; i--)
            {
                IEnemyTarget enemy = _secondaryScratch[i];
                if (enemy == null || enemy.Dead || ReferenceEquals(enemy, primary))
                {
                    _secondaryScratch.RemoveAt(i);
                    continue;
                }
                Vector3 offset = enemy.Position - primary.Position;
                offset.y = 0f;
                if (offset.sqrMagnitude > CHAIN_RADIUS * CHAIN_RADIUS)
                {
                    _secondaryScratch.RemoveAt(i);
                }
            }
            _secondaryOrigin = primary.Position;
            if (_secondaryScratch.Count > 1)
            {
                _secondaryScratch.Sort(_secondaryComparison);
            }
            int count = Mathf.Min(slot.ChainTargets, _secondaryScratch.Count);
            Vector3 chainOrigin = primary.Position + new Vector3(0f, CHAIN_HEIGHT_OFFSET, 0f);
            for (int i = 0; i < count; i++)
            {
                IEnemyTarget chained = _secondaryScratch[i];
                Vector3 endpoint = chained.Position + new Vector3(0f, CHAIN_HEIGHT_OFFSET, 0f);
                float falloff = i == 0 ? CHAIN_FIRST_FALLOFF : CHAIN_NEXT_FALLOFF;
                chained.TakeDamage(dealtDamage * falloff, false, false, NoHitPosition);
                if (slot.SpawnSecondaryFx)
                {
                    RaiseImpact(new ProjectileImpactEvent
                    {
                        Position = endpoint,
                        Origin = chainOrigin,
                        Kind = "arc-link",
                        Profile = slot.Profile,
                        Color = new Color(0.64f, 0.42f, 1f),
                        Scale = CHAIN_FX_SCALE
                    });
                }
            }
        }

        private void RaiseImpact(ProjectileImpactEvent impact)
        {
            Action<ProjectileImpactEvent> handler = Impact;
            if (handler != null)
            {
                handler(impact);
            }
        }

        private void EnsureAlliedVisual(AlliedSlot slot)
        {
            if (slot.Root != null)
            {
                return;
            }
            GameObject root = new GameObject("AlliedProjectile_" + slot.Index);
            root.transform.SetParent(transform, false);
            slot.Root = root;
            slot.RootTransform = root.transform;

            Material coreMaterial = DzGameplayVisuals.Unlit(slot.Tint, 3.8f);
            GameObject corePart = DzGameplayVisuals.Part(
                "ProjectileCore", root.transform, DzGameplayVisuals.Sphere, Vector3.zero, Vector3.one, coreMaterial);
            slot.CoreTransform = corePart.transform;
            slot.CoreRenderer = corePart.GetComponent<MeshRenderer>();

            Material trailMaterial = DzGameplayVisuals.Unlit(new Color(slot.Tint.r * 0.86f, slot.Tint.g * 0.86f, slot.Tint.b * 0.86f, 0.92f), 2.35f, true);
            GameObject trailPart = DzGameplayVisuals.Part(
                "ProjectileTrail", root.transform, DzGameplayVisuals.Cube, Vector3.zero, Vector3.one, trailMaterial);
            slot.TrailTransform = trailPart.transform;
            slot.TrailRenderer = trailPart.GetComponent<MeshRenderer>();

            Material flameMaterial = DzGameplayVisuals.Unlit(slot.Tint, 3.8f);
            GameObject flamePart = DzGameplayVisuals.Part(
                "ProjectileFlame", root.transform, DzGameplayVisuals.Sphere, Vector3.zero, Vector3.one, flameMaterial);
            slot.FlameTransform = flamePart.transform;
            slot.FlameRenderer = flamePart.GetComponent<MeshRenderer>();

            Material arcMaterial = DzGameplayVisuals.Unlit(new Color(0.58f, 0.36f, 1f), 2.8f, true);
            GameObject arcPart = DzGameplayVisuals.Part(
                "ProjectileArcAccent", root.transform, DzGameplayVisuals.Sphere, Vector3.zero, Vector3.one, arcMaterial);
            slot.ArcTransform = arcPart.transform;
            slot.ArcRenderer = arcPart.GetComponent<MeshRenderer>();

            GameObject sparkA = DzGameplayVisuals.Part(
                "ProjectileSparkL", root.transform, DzGameplayVisuals.Cube, Vector3.zero, Vector3.one, coreMaterial);
            slot.SparkTransformA = sparkA.transform;
            slot.SparkRendererA = sparkA.GetComponent<MeshRenderer>();
            GameObject sparkB = DzGameplayVisuals.Part(
                "ProjectileSparkR", root.transform, DzGameplayVisuals.Cube, Vector3.zero, Vector3.one, coreMaterial);
            slot.SparkTransformB = sparkB.transform;
            slot.SparkRendererB = sparkB.GetComponent<MeshRenderer>();
        }

        private static void ConfigureAlliedVisual(AlliedSlot slot)
        {
            float coreDiameter = CORE_DIAMETER_FACTOR * slot.CoreRadius;
            Vector3 coreScale = new Vector3(coreDiameter, coreDiameter, coreDiameter);
            Quaternion coreRotation = Quaternion.identity;
            bool cryo = slot.Profile == WeaponController.PROFILE_CRYO;
            bool scatter = slot.Profile == WeaponController.PROFILE_SCATTER;
            bool arc = slot.Profile == WeaponController.PROFILE_ARC;
            bool inferno = slot.Profile == WeaponController.PROFILE_INFERNO;

            if (cryo)
            {
                coreScale = new Vector3(coreDiameter * 0.62f, coreDiameter * 1.55f, coreDiameter * 0.62f);
                coreRotation = Quaternion.Euler(0f, 0f, 45f);
            }
            if (slot.CoreTransform != null)
            {
                slot.CoreTransform.localPosition = Vector3.zero;
                slot.CoreTransform.localScale = coreScale;
                slot.CoreTransform.localRotation = coreRotation;
            }
            if (slot.CoreRenderer != null && slot.CoreRenderer.sharedMaterial != null)
            {
                slot.CoreRenderer.sharedMaterial.color = slot.Tint;
                slot.CoreRenderer.sharedMaterial.SetColor("_BaseColor", slot.Tint);
                slot.CoreRenderer.sharedMaterial.SetColor("_EmissionColor", slot.Tint * 3.8f);
            }

            if (slot.TrailTransform != null)
            {
                slot.TrailTransform.localPosition = new Vector3(0f, 0f, -slot.TrailLength * TRAIL_BEHIND_FACTOR);
                slot.TrailTransform.localScale = new Vector3(slot.TrailWidth, slot.TrailWidth * TRAIL_WIDTH_FACTOR, slot.TrailLength);
            }
            if (slot.TrailRenderer != null && slot.TrailRenderer.sharedMaterial != null)
            {
                Color trailColor = new Color(slot.Tint.r * 0.86f, slot.Tint.g * 0.86f, slot.Tint.b * 0.86f, 0.92f);
                slot.TrailRenderer.sharedMaterial.color = trailColor;
                slot.TrailRenderer.sharedMaterial.SetColor("_BaseColor", trailColor);
            }

            if (slot.FlameTransform != null)
            {
                DzGameplayVisuals.SetActive(slot.FlameTransform.gameObject, inferno);
                if (inferno)
                {
                    float flameDiameter = 1.16f * slot.CoreRadius;
                    slot.FlameTransform.localPosition = Vector3.zero;
                    slot.FlameTransform.localScale = new Vector3(flameDiameter * 0.72f, flameDiameter * 0.72f, flameDiameter * 1.42f);
                    if (slot.FlameRenderer != null && slot.FlameRenderer.sharedMaterial != null)
                    {
                        slot.FlameRenderer.sharedMaterial.color = slot.Tint;
                        slot.FlameRenderer.sharedMaterial.SetColor("_BaseColor", slot.Tint);
                        slot.FlameRenderer.sharedMaterial.SetColor("_EmissionColor", slot.Tint * 3.8f);
                    }
                }
            }
            if (slot.ArcTransform != null)
            {
                DzGameplayVisuals.SetActive(slot.ArcTransform.gameObject, arc);
                if (arc)
                {
                    float arcDiameter = slot.CoreRadius * 2.9f;
                    slot.ArcTransform.localPosition = Vector3.zero;
                    slot.ArcTransform.localScale = new Vector3(arcDiameter, arcDiameter, arcDiameter);
                }
            }
            if (slot.SparkTransformA != null && slot.SparkTransformB != null)
            {
                DzGameplayVisuals.SetActive(slot.SparkTransformA.gameObject, scatter);
                DzGameplayVisuals.SetActive(slot.SparkTransformB.gameObject, scatter);
                if (scatter)
                {
                    Vector3 sparkScale = new Vector3(0.025f, 0.025f, slot.TrailLength * 0.62f);
                    float sparkZ = -slot.TrailLength * 0.30f;
                    slot.SparkTransformA.localPosition = new Vector3(-0.10f, 0f, sparkZ);
                    slot.SparkTransformA.localScale = sparkScale;
                    slot.SparkTransformB.localPosition = new Vector3(0.10f, 0f, sparkZ);
                    slot.SparkTransformB.localScale = sparkScale;
                    if (slot.SparkRendererA != null && slot.SparkRendererA.sharedMaterial != null)
                    {
                        slot.SparkRendererA.sharedMaterial.color = slot.Tint;
                    }
                }
            }
        }
    }
}
