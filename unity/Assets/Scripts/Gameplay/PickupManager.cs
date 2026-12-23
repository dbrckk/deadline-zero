using System;
using System.Collections.Generic;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Port of Main.gd pickup orchestration: XP orb pool + magnet collection,
    /// medkit drop rules, field cache schedule (14 s first, every 30 s, max 3, 2 s retry
    /// when one is already active) and field cache collect effects.
    /// </summary>
    public class PickupManager : MonoBehaviour
    {
        public const float FIELD_CACHE_FIRST = 14f;
        public const float FIELD_CACHE_INTERVAL = 30f;
        public const int FIELD_CACHE_MAX_SPAWNS = 3;
        public const float FIELD_CACHE_RETRY_SECONDS = 2.0f;
        public const float FIELD_CACHE_MIN_DISTANCE = 3.4f;
        public const float FIELD_CACHE_MAX_DISTANCE = 6.2f;
        public const float FIELD_CACHE_HEAL_RATIO = 0.16f;
        public const float FIELD_CACHE_INVULNERABILITY_SECONDS = 0.35f;
        public const float SPAWN_ARENA_HALF_EXTENT = 34f;

        public const float PICKUP_GROUND_Y = 0.02f;
        public const float XP_ORB_HEIGHT_OFFSET = 0.18f;
        public const int XP_ORB_POOL_SIZE = 64;

        public const int MEDKIT_MIN_XP_VALUE = 5;
        public const int MEDKIT_MAX_XP_VALUE_EXCLUSIVE = 30;
        public const float MEDKIT_HEALTH_RATIO_LIMIT = 0.78f;
        public const float MEDKIT_HEAL_BASE = 22f;

        private readonly List<XpOrb> _orbPool = new List<XpOrb>(XP_ORB_POOL_SIZE);
        private readonly List<MedKitDrop> _activeMedKits = new List<MedKitDrop>();
        private readonly List<FieldCache> _activeCaches = new List<FieldCache>();

        private PlayerController _player;
        private RunSession _session;
        private System.Random _rng;
        private float _fieldCacheClock = FIELD_CACHE_FIRST;
        private int _fieldCacheSpawned;

        public PlayerController Player
        {
            get { return _player; }
        }

        public RunSession Session
        {
            get { return _session; }
        }

        public float FieldCacheClock
        {
            get { return _fieldCacheClock; }
        }

        public int FieldCacheSpawnedCount
        {
            get { return _fieldCacheSpawned; }
        }

        public int ActiveMedKitCount
        {
            get
            {
                PruneMedKits();
                return _activeMedKits.Count;
            }
        }

        public int ActiveFieldCacheCount
        {
            get
            {
                PruneCaches();
                return _activeCaches.Count;
            }
        }

        public bool HasActiveFieldCache
        {
            get { return ActiveFieldCacheCount > 0; }
        }

        public bool CanSpawnMoreFieldCaches
        {
            get { return _fieldCacheSpawned < FIELD_CACHE_MAX_SPAWNS; }
        }

        /// <summary>Raised when an XP orb is collected (value after XpGainMultiplier).</summary>
        public event Action<int> XpCollected;

        /// <summary>Raised when a medkit is collected.</summary>
        public event Action<int> MedKitCollected;

        /// <summary>Raised when a field cache is collected: healed amount + world position.</summary>
        public event Action<int, Vector3> FieldCacheCollected;

        public event Action<XpOrb> XpOrbSpawned;
        public event Action<MedKitDrop> MedKitSpawned;
        public event Action<FieldCache> FieldCacheSpawned;

        public void Initialize(PlayerController player, RunSession session, System.Random rng = null)
        {
            if (_session != null)
            {
                _session.EnemyKilled -= OnEnemyKilled;
            }
            _player = player;
            _session = session;
            _rng = rng ?? new System.Random();
            if (_session != null)
            {
                _session.EnemyKilled += OnEnemyKilled;
            }
            _fieldCacheClock = FIELD_CACHE_FIRST;
            _fieldCacheSpawned = 0;
            ClearActivePickups();
        }

        private void OnDestroy()
        {
            if (_session != null)
            {
                _session.EnemyKilled -= OnEnemyKilled;
            }
        }

        private void Update()
        {
            if (_session == null || _session.GameOver || _session.Paused)
            {
                return;
            }
            Tick(Time.deltaTime);
        }

        /// <summary>Advances the field cache schedule (called by Update while the run is live).</summary>
        public void Tick(float delta)
        {
            UpdateFieldCache(delta);
        }

        /// <summary>Main._update_field_cache.</summary>
        public void UpdateFieldCache(float delta)
        {
            if (_session != null && _session.GameOver)
            {
                return;
            }
            if (_player == null || _player.Health <= 0f)
            {
                return;
            }
            if ((_session != null && _session.StageBossSpawned) || _fieldCacheSpawned >= FIELD_CACHE_MAX_SPAWNS)
            {
                return;
            }
            _fieldCacheClock -= Mathf.Max(delta, 0f);
            if (_fieldCacheClock > 0f)
            {
                return;
            }
            if (HasActiveFieldCache)
            {
                _fieldCacheClock = FIELD_CACHE_RETRY_SECONDS;
                return;
            }
            SpawnFieldCache();
            _fieldCacheClock = FIELD_CACHE_INTERVAL;
        }

        private void OnEnemyKilled(int xpValue, Vector3 at)
        {
            if (_session != null && _session.GameOver)
            {
                return;
            }
            SpawnXpOrb(xpValue, at + new Vector3(0f, XP_ORB_HEIGHT_OFFSET, 0f));
            MaybeSpawnMedKit(xpValue, at);
        }

        /// <summary>Main._on_enemy_died XP orb spawn using the pooled orb list.</summary>
        public XpOrb SpawnXpOrb(int amount, Vector3 position)
        {
            XpOrb orb = null;
            for (int i = 0; i < _orbPool.Count; i++)
            {
                XpOrb candidate = _orbPool[i];
                if (candidate != null && !candidate.Active)
                {
                    orb = candidate;
                    break;
                }
            }
            if (orb == null)
            {
                if (_orbPool.Count < XP_ORB_POOL_SIZE)
                {
                    GameObject host = new GameObject("XpOrb_" + _orbPool.Count);
                    host.transform.SetParent(transform, false);
                    orb = host.AddComponent<XpOrb>();
                    orb.Collected += OnXpOrbCollected;
                    _orbPool.Add(orb);
                }
                else
                {
                    orb = _orbPool[0];
                    for (int i = 1; i < _orbPool.Count; i++)
                    {
                        XpOrb candidate = _orbPool[i];
                        if (candidate != null && candidate.Age > orb.Age)
                        {
                            orb = candidate;
                        }
                    }
                    orb.DeactivateForPool();
                }
            }
            orb.Launch(amount, _player, position);
            Action<XpOrb> handler = XpOrbSpawned;
            if (handler != null)
            {
                handler(orb);
            }
            return orb;
        }

        private void OnXpOrbCollected(XpOrb orb, int amount)
        {
            if (orb != null)
            {
                orb.DeactivateForPool();
            }
            int gained = amount;
            if (_session != null)
            {
                gained = _session.CollectXp(amount);
            }
            Action<int> handler = XpCollected;
            if (handler != null)
            {
                handler(gained);
            }
        }

        /// <summary>Main._maybe_spawn_medkit gating: health 0–78%, xp 5–29, no active medkit.</summary>
        public MedKitDrop MaybeSpawnMedKit(int xpValue, Vector3 at)
        {
            if (_session != null && _session.GameOver)
            {
                return null;
            }
            if (_player == null)
            {
                return null;
            }
            if (_player.Health <= 0f || _player.Health >= _player.MaxHealth * MEDKIT_HEALTH_RATIO_LIMIT)
            {
                return null;
            }
            if (xpValue < MEDKIT_MIN_XP_VALUE || xpValue >= MEDKIT_MAX_XP_VALUE_EXCLUSIVE)
            {
                return null;
            }
            PruneMedKits();
            if (_activeMedKits.Count > 0)
            {
                return null;
            }
            int healAmount = RoundAway(MEDKIT_HEAL_BASE * _player.MedkitHealMultiplier);
            GameObject host = new GameObject("MedKitDrop");
            MedKitDrop kit = host.AddComponent<MedKitDrop>();
            kit.Collected += OnMedKitCollected;
            kit.Expired += OnMedKitExpired;
            kit.Setup(_player, healAmount, new Vector3(at.x, PICKUP_GROUND_Y, at.z));
            _activeMedKits.Add(kit);
            Action<MedKitDrop> handler = MedKitSpawned;
            if (handler != null)
            {
                handler(kit);
            }
            return kit;
        }

        private void OnMedKitCollected(MedKitDrop drop, int healed)
        {
            if (drop != null)
            {
                _activeMedKits.Remove(drop);
            }
            if (healed <= 0)
            {
                return;
            }
            Action<int> handler = MedKitCollected;
            if (handler != null)
            {
                handler(healed);
            }
        }

        private void OnMedKitExpired(MedKitDrop drop)
        {
            if (drop != null)
            {
                _activeMedKits.Remove(drop);
            }
        }

        /// <summary>Main._spawn_field_cache: random 3.4–6.2 m offset clamped to ±34 m.</summary>
        public FieldCache SpawnFieldCache()
        {
            if (_player == null)
            {
                return null;
            }
            double angle = NextDouble() * Math.PI * 2.0;
            double distance = FIELD_CACHE_MIN_DISTANCE + NextDouble() * (FIELD_CACHE_MAX_DISTANCE - FIELD_CACHE_MIN_DISTANCE);
            Vector3 offset = new Vector3(
                Mathf.Cos((float)angle) * (float)distance,
                0f,
                Mathf.Sin((float)angle) * (float)distance);
            Vector3 at = ClampSpawnPosition(_player.transform.position + offset);
            GameObject host = new GameObject("FieldCache");
            FieldCache cache = host.AddComponent<FieldCache>();
            cache.Collected += OnFieldCacheCollected;
            cache.Expired += OnFieldCacheExpired;
            cache.Setup(_player, new Vector3(at.x, PICKUP_GROUND_Y, at.z));
            _activeCaches.Add(cache);
            _fieldCacheSpawned += 1;
            Action<FieldCache> handler = FieldCacheSpawned;
            if (handler != null)
            {
                handler(cache);
            }
            return cache;
        }

        /// <summary>Main._on_field_cache_collected: heal 16% max HP, 0.35 s invuln, 7.5 s overdrive.</summary>
        private void OnFieldCacheCollected(FieldCache cache)
        {
            Vector3 at = cache != null ? cache.Position : Vector3.zero;
            if (cache != null)
            {
                _activeCaches.Remove(cache);
            }
            int healed = 0;
            if (_player != null)
            {
                healed = RoundAway(_player.Heal(_player.MaxHealth * FIELD_CACHE_HEAL_RATIO));
                _player.GrantInvulnerability(FIELD_CACHE_INVULNERABILITY_SECONDS);
                if (_session != null)
                {
                    _session.ActivateFieldCacheOverdrive();
                }
            }
            Action<int, Vector3> handler = FieldCacheCollected;
            if (handler != null)
            {
                handler(healed, at);
            }
        }

        private void OnFieldCacheExpired(FieldCache cache)
        {
            if (cache != null)
            {
                _activeCaches.Remove(cache);
            }
        }

        public static Vector3 ClampSpawnPosition(Vector3 position)
        {
            return new Vector3(
                Mathf.Clamp(position.x, -SPAWN_ARENA_HALF_EXTENT, SPAWN_ARENA_HALF_EXTENT),
                position.y,
                Mathf.Clamp(position.z, -SPAWN_ARENA_HALF_EXTENT, SPAWN_ARENA_HALF_EXTENT));
        }

        /// <summary>Deactivates pooled orbs and removes live medkits/caches (run restart/cleanup).</summary>
        public void ClearActivePickups()
        {
            for (int i = 0; i < _orbPool.Count; i++)
            {
                if (_orbPool[i] != null)
                {
                    _orbPool[i].DeactivateForPool();
                }
            }
            for (int i = 0; i < _activeMedKits.Count; i++)
            {
                if (_activeMedKits[i] != null)
                {
                    Destroy(_activeMedKits[i].gameObject);
                }
            }
            _activeMedKits.Clear();
            for (int i = 0; i < _activeCaches.Count; i++)
            {
                if (_activeCaches[i] != null)
                {
                    Destroy(_activeCaches[i].gameObject);
                }
            }
            _activeCaches.Clear();
        }

        private void PruneMedKits()
        {
            for (int i = _activeMedKits.Count - 1; i >= 0; i--)
            {
                if (_activeMedKits[i] == null || !_activeMedKits[i].Active)
                {
                    _activeMedKits.RemoveAt(i);
                }
            }
        }

        private void PruneCaches()
        {
            for (int i = _activeCaches.Count - 1; i >= 0; i--)
            {
                if (_activeCaches[i] == null || !_activeCaches[i].Active)
                {
                    _activeCaches.RemoveAt(i);
                }
            }
        }

        private double NextDouble()
        {
            if (_rng == null)
            {
                _rng = new System.Random();
            }
            return _rng.NextDouble();
        }

        private static int RoundAway(float value)
        {
            return (int)Math.Round((double)value, 0, MidpointRounding.AwayFromZero);
        }
    }
}
