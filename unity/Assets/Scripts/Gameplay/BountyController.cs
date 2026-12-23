using System;
using DeadlineZero.Core;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Elite bounty flow ported from godot/scripts/Main.gd (_spawn_elite_bounty,
    /// _on_bounty_enemy_died, elite_bounty_spawned/elite_bounty_target).
    /// A single gold-tagged elite spawns at 62% of the stage boss timer. Killing it heals the
    /// survivor for 18% max HP, spawns the claim burst + cue + toast and requests a field cache
    /// when fewer than 3 have spawned and none is live.
    /// </summary>
    public sealed class BountyController
    {
        public const float BountyAtRatio = 0.62f;
        public const float HealFraction = 0.18f;
        public const int FieldCacheMaxSpawns = 3;
        public const float ClaimBurstRadiusBoost = 1.75f;
        public const float ClaimBurstHeight = 0.55f;
        public const float ClaimCueVolumeDb = -6.5f;

        /// <summary>Spawns a bounty elite (wired by SpawnDirector to SpawnEnemy("elite", true)).</summary>
        public Func<Enemy> SpawnElite;
        /// <summary>Returns true while a field cache is already present in the arena (optional).</summary>
        public Func<bool> HasFieldCache;
        /// <summary>Number of field caches already spawned this run (Main.field_cache_spawned).</summary>
        public int FieldCacheSpawned { get; set; }

        public bool Spawned { get; private set; }
        public Enemy Target { get; private set; }

        public bool Claimed
        {
            get { return Spawned && Target == null; }
        }

        public event Action<Enemy> BountySpawned;
        /// <summary>Fired when the bounty elite dies. GameRoot applies HealFraction to the player.</summary>
        public event Action<Enemy, Vector3> BountyClaimed;
        public event Action<Vector3> RewardBurstRequested;
        public event Action FieldCacheRequested;
        public event Action<string, string, string> ToastRequested;
        public event Action<string, float> CueRequested;

        private Enemy _subscribedEnemy;
        private Action<int, Vector3> _diedHandler;

        public void ResetRun()
        {
            Detach();
            Spawned = false;
            Target = null;
            FieldCacheSpawned = 0;
        }

        /// <summary>
        /// Called every physics tick before the boss spawns. Spawns the bounty elite once
        /// elapsed reaches boss_at * 0.62.
        /// </summary>
        public bool Tick(float elapsed, float bossAt)
        {
            if (Spawned || SpawnElite == null)
            {
                return false;
            }
            if (elapsed < bossAt * BountyAtRatio)
            {
                return false;
            }
            Enemy bounty = SpawnElite();
            if (bounty == null)
            {
                return false;
            }
            Spawned = true;
            Target = bounty;
            Attach(bounty);
            ToastRequested?.Invoke(
                DzLocale.T("ELITE BOUNTY"),
                DzLocale.T("ELIMINATE THE GOLD-TAGGED ELITE FOR A RESUPPLY"),
                DzLocale.T("PRIORITY TARGET"));
            BountySpawned?.Invoke(bounty);
            return true;
        }

        /// <summary>Forwards an enemy death to the bounty flow when it is the current target.</summary>
        public void NotifyEnemyDied(Enemy enemy, Vector3 at)
        {
            HandleBountyDied(enemy, at);
        }

        private void Attach(Enemy enemy)
        {
            Detach();
            if (enemy == null)
            {
                return;
            }
            _subscribedEnemy = enemy;
            Enemy captured = enemy;
            _diedHandler = delegate (int xpValue, Vector3 at)
            {
                HandleBountyDied(captured, at);
            };
            enemy.Died += _diedHandler;
        }

        private void Detach()
        {
            if (_subscribedEnemy != null && _diedHandler != null)
            {
                _subscribedEnemy.Died -= _diedHandler;
            }
            _subscribedEnemy = null;
            _diedHandler = null;
        }

        private void HandleBountyDied(Enemy enemy, Vector3 at)
        {
            if (enemy == null || enemy != Target)
            {
                return;
            }
            Target = null;
            Detach();
            BountyClaimed?.Invoke(enemy, at);
            RewardBurstRequested?.Invoke(at + new Vector3(0f, ClaimBurstHeight, 0f));
            CueRequested?.Invoke("ui_bounty_claimed", ClaimCueVolumeDb);
            ToastRequested?.Invoke(
                DzLocale.T("BOUNTY CLAIMED"),
                DzLocale.T("RESUPPLY SECURED"),
                DzLocale.T("ELITE BOUNTY"));
            if (FieldCacheSpawned < FieldCacheMaxSpawns && (HasFieldCache == null || !HasFieldCache()))
            {
                FieldCacheRequested?.Invoke();
            }
        }
    }
}
