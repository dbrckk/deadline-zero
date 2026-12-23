using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Port of godot/scripts/CombatFeel.gd (DZCombatFeel).
    /// Hit-freeze, camera-kick, impact FOV pulse and damage camera-kick formulas.
    /// </summary>
    public static class DzCombatFeel
    {
        public const float DEFAULT_HIT_FREEZE = 0.022f;
        public const float CRITICAL_HIT_FREEZE = 0.038f;
        public const float KILL_HIT_FREEZE = 0.030f;
        public const float BOSS_HIT_FREEZE = 0.044f;

        public static float HitFreezeSeconds(bool critical, bool killed, bool boss)
        {
            if (boss)
            {
                return BOSS_HIT_FREEZE;
            }
            if (critical)
            {
                return CRITICAL_HIT_FREEZE;
            }
            if (killed)
            {
                return KILL_HIT_FREEZE;
            }
            return DEFAULT_HIT_FREEZE;
        }

        public static float CameraKick(bool critical, bool killed, bool boss)
        {
            float kick = 0.055f;
            if (killed)
            {
                kick += 0.025f;
            }
            if (critical)
            {
                kick += 0.035f;
            }
            if (boss)
            {
                kick += 0.050f;
            }
            return Mathf.Min(kick, 0.16f);
        }

        public static float ImpactFovPulse(bool critical, bool killed, bool boss)
        {
            float pulse = 0.0f;
            if (critical)
            {
                pulse += 0.48f;
            }
            if (killed)
            {
                pulse += 0.62f;
            }
            if (boss)
            {
                pulse += 0.46f;
            }
            return Mathf.Min(pulse, 1.30f);
        }

        public static float DamageReceivedCameraKick(float damage, float maxHealth)
        {
            if (damage <= 0.0f || maxHealth <= 0.0f)
            {
                return 0.0f;
            }
            float severity = Mathf.Clamp(damage / maxHealth, 0.0f, 0.35f);
            return Mathf.Clamp(0.045f + severity * 0.22f, 0.045f, 0.115f);
        }

        public static float UnscaledDelta(float scaledDelta, float timeScale)
        {
            if (scaledDelta <= 0.0f)
            {
                return 0.0f;
            }
            return scaledDelta / Mathf.Max(timeScale, 0.01f);
        }
    }
}
