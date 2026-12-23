using System.Collections.Generic;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Minimal enemy contract consumed by the ported player/weapon/projectile code.
    /// Mirrors the subset of godot/scripts/Enemy.gd that Player.gd, Projectile.gd and
    /// SectorHazard.gd depend on. Enemy.cs (Phase 6) implements this interface and
    /// registers itself in <see cref="EnemyRegistry"/> while alive.
    /// </summary>
    public interface IEnemyTarget
    {
        Vector3 Position { get; }

        /// <summary>Current planar velocity (used for aim leading).</summary>
        Vector3 Velocity { get; }

        string Kind { get; }

        bool Dead { get; }

        bool CombatEnabled { get; }

        /// <summary>
        /// True while windups/regeneration/shock root the enemy for aim-leading purposes
        /// (attack_windup, regeneration_windup, shock_left in Enemy.gd).
        /// </summary>
        bool ImmobilizedForAim { get; }

        /// <summary>Enemy.projectile_hit_radius(): shootable silhouette radius.</summary>
        float HitRadius { get; }

        void TakeDamage(float amount, bool critical, bool damageOverTime, Vector3 hitPosition);

        void ApplyShock(float duration);

        void ApplyBurn(float dps, float duration);

        void ApplySlow(float multiplier, float duration);
    }

    /// <summary>
    /// Damageable actor contract consumed by enemy melee/attack resolution
    /// (Enemy.gd: target.has_method("take_damage") / target is DZPlayer).
    /// Implemented by PlayerController.
    /// </summary>
    public interface IDamageableTarget
    {
        Vector3 TargetPosition { get; }

        void TakeDamage(float amount, Vector3 sourcePosition);
    }

    /// <summary>Constants shared with Enemy.gd (MAX_PROJECTILE_HIT_RADIUS and giant-slayer kinds).</summary>
    public static class DzEnemyKinds
    {
        public const float MAX_PROJECTILE_HIT_RADIUS = 0.82f;

        public static bool IsGiant(string kind)
        {
            return kind == "brute" || kind == "elite" || kind == "boss";
        }
    }

    /// <summary>
    /// Lightweight registry replacing Godot's "enemies" group + Main.query_enemies_near.
    /// A spatial hash can replace the linear scan later without changing callers.
    /// </summary>
    public static class EnemyRegistry
    {
        private static readonly List<IEnemyTarget> Targets = new List<IEnemyTarget>(160);

        public static int Count
        {
            get { return Targets.Count; }
        }

        public static IList<IEnemyTarget> All
        {
            get { return Targets; }
        }

        public static void Register(IEnemyTarget target)
        {
            if (target == null)
            {
                return;
            }
            if (!Targets.Contains(target))
            {
                Targets.Add(target);
            }
        }

        public static void Unregister(IEnemyTarget target)
        {
            if (target != null)
            {
                Targets.Remove(target);
            }
        }

        public static void Clear()
        {
            Targets.Clear();
        }

        /// <summary>The nearest live enemy within <paramref name="radius"/> (Player._nearest_enemy).</summary>
        public static IEnemyTarget FindNearest(Vector3 position, float radius)
        {
            IEnemyTarget best = null;
            float bestD2 = radius * radius;
            for (int i = 0; i < Targets.Count; i++)
            {
                IEnemyTarget enemy = Targets[i];
                if (enemy == null || enemy.Dead)
                {
                    continue;
                }
                float d2 = (enemy.Position - position).sqrMagnitude;
                if (d2 <= bestD2)
                {
                    bestD2 = d2;
                    best = enemy;
                }
            }
            return best;
        }

        /// <summary>Fills <paramref name="results"/> with every live enemy inside the sphere.</summary>
        public static void Query(Vector3 position, float radius, List<IEnemyTarget> results)
        {
            results.Clear();
            float radiusSq = radius * radius;
            for (int i = 0; i < Targets.Count; i++)
            {
                IEnemyTarget enemy = Targets[i];
                if (enemy == null || enemy.Dead)
                {
                    continue;
                }
                if ((enemy.Position - position).sqrMagnitude <= radiusSq)
                {
                    results.Add(enemy);
                }
            }
        }

        /// <summary>Non-allocating query helper (reuses a caller list, never clears it).</summary>
        public static void QueryInto(Vector3 position, float radius, List<IEnemyTarget> results)
        {
            float radiusSq = radius * radius;
            for (int i = 0; i < Targets.Count; i++)
            {
                IEnemyTarget enemy = Targets[i];
                if (enemy == null || enemy.Dead)
                {
                    continue;
                }
                if ((enemy.Position - position).sqrMagnitude <= radiusSq)
                {
                    results.Add(enemy);
                }
            }
        }
    }
}
