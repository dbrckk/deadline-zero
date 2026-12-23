using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Port of godot/scripts/PulseSkill.gd (DZPulseSkill).
    /// Cooldown-gated area shockwave: 12 s cooldown, 4.2 m radius, 26 base damage, 0.85 s stagger.
    /// Scaling factors are floored at 0.5 (maxf(scale, 0.5) in the Godot source).
    /// </summary>
    public class PulseSkill
    {
        public const float COOLDOWN = 12f;
        public const float RADIUS = 4.2f;
        public const float BASE_DAMAGE = 26f;
        public const float STAGGER = 0.85f;

        public float CooldownLeft { get; private set; }

        /// <summary>Player position captured by the last successful trigger.</summary>
        public Vector3 LastPosition { get; private set; }

        public bool Ready => CooldownLeft <= 0f;

        /// <summary>
        /// Fires the pulse when ready. Mirrors the Godot dictionary return:
        /// returns false (radius = 0, damage = 0) while cooling down; otherwise starts the
        /// cooldown and returns the scaled radius/damage (stagger is the STAGGER constant,
        /// position is stored in LastPosition).
        /// </summary>
        public bool Trigger(Vector3 playerPosition, out float radius, out float damage)
        {
            return Trigger(playerPosition, 1f, 1f, out radius, out damage);
        }

        public bool Trigger(Vector3 playerPosition, float damageScale, float radiusScale, out float radius, out float damage)
        {
            if (!Ready)
            {
                radius = 0f;
                damage = 0f;
                return false;
            }

            CooldownLeft = COOLDOWN;
            radius = RADIUS * Mathf.Max(radiusScale, 0.5f);
            damage = BASE_DAMAGE * Mathf.Max(damageScale, 0.5f);
            LastPosition = playerPosition;
            return true;
        }

        public void Tick(float delta)
        {
            CooldownLeft = Mathf.Max(0f, CooldownLeft - delta);
        }
    }
}
