using System;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Port of godot/scripts/XpOrb.gd (DZXpOrb): pooled XP orb with tiered visuals,
    /// 5 m magnet radius (scaled by player XpMagnetRadius), forced magnet after 5 s,
    /// 10/14 m/s homing and 0.55 m collection radius.
    /// </summary>
    public class XpOrb : MonoBehaviour
    {
        public const float MAGNET_RADIUS = 5.0f;
        public const float FORCED_MAGNET_AGE = 5.0f;
        public const float MAGNET_SPEED = 10.0f;
        public const float FORCED_MAGNET_SPEED = 14.0f;
        public const float COLLECT_DISTANCE = 0.55f;

        public const int ELITE_XP_AMOUNT = 8;
        public const int BOSS_XP_AMOUNT = 30;

        public const float BASE_HEIGHT = 0.18f;
        public const float BOB_AMPLITUDE = 0.05f;
        public const float BOB_SPEED = 5.0f;
        public const float SPIN_SPEED = 4.0f;
        public const float IDLE_PULSE_BASE = 0.93f;
        public const float IDLE_PULSE_RANGE = 0.10f;
        public const float IDLE_PULSE_SPEED = 6.4f;
        public const float HALO_PULSE_BASE = 0.86f;
        public const float HALO_PULSE_RANGE = 0.14f;
        public const float HALO_PULSE_SPEED = 7.2f;
        public const float MAGNET_BOOST = 1.34f;
        public const float VELOCITY_RESPONSE = 7.0f;
        public const float BOSS_VISUAL_SCALE = 2.0f;
        public const float ELITE_VISUAL_SCALE = 1.32f;
        public const float ORB_RADIUS = 0.12f;
        public const float HALO_BASE_SCALE = 0.82f;

        private static readonly Vector3 OrbBaseScale =
            new Vector3(ORB_RADIUS * 2f, ORB_RADIUS * 2f, ORB_RADIUS * 2f);
        private static readonly Vector3 HaloBaseScale = new Vector3(0.41f, 0.012f, 0.41f);

        private GameObject _visualRoot;
        private Transform _orbVisual;
        private Transform _haloVisual;
        private Material _orbMaterial;
        private Material _haloMaterial;

        public int Amount { get; private set; } = 1;
        public PlayerController Target { get; private set; }
        public Vector3 Velocity { get; private set; }
        public float Age { get; private set; }
        public bool CombatEnabled { get; private set; } = true;
        public string ValueTier { get; private set; } = "standard";
        public float VisualTierScale { get; private set; } = 1f;
        public bool Active { get; private set; }

        public event Action<XpOrb, int> Collected;

        public static string TierForAmount(int xpAmount)
        {
            if (xpAmount >= BOSS_XP_AMOUNT)
            {
                return "boss";
            }
            if (xpAmount >= ELITE_XP_AMOUNT)
            {
                return "elite";
            }
            return "standard";
        }

        public static float TierVisualScale(string tier)
        {
            if (tier == "boss")
            {
                return BOSS_VISUAL_SCALE;
            }
            if (tier == "elite")
            {
                return ELITE_VISUAL_SCALE;
            }
            return 1f;
        }

        public void Launch(int amount, PlayerController target, Vector3 position)
        {
            Amount = amount;
            Target = target;
            Velocity = Vector3.zero;
            Age = 0f;
            CombatEnabled = true;
            ValueTier = TierForAmount(amount);
            VisualTierScale = TierVisualScale(ValueTier);
            Active = true;
            transform.position = position;
            gameObject.SetActive(true);
            EnsureVisual();
            ApplyTierMaterials();
            if (_orbVisual != null)
            {
                _orbVisual.localScale = OrbBaseScale * ((IDLE_PULSE_BASE + IDLE_PULSE_RANGE * 0.5f) * VisualTierScale);
            }
            if (_haloVisual != null)
            {
                _haloVisual.localScale = HaloBaseScale * (HALO_BASE_SCALE * VisualTierScale);
            }
        }

        public void SetCombatEnabled(bool enabled)
        {
            CombatEnabled = enabled;
            if (!enabled)
            {
                Velocity = Vector3.zero;
            }
        }

        /// <summary>Returns the orb to its pool slot (PickupManager).</summary>
        public void DeactivateForPool()
        {
            Active = false;
            Velocity = Vector3.zero;
            if (gameObject.activeSelf)
            {
                gameObject.SetActive(false);
            }
        }

        public void Tick(float delta)
        {
            if (!CombatEnabled || !Active)
            {
                return;
            }
            Age += delta;
            transform.Rotate(0f, delta * SPIN_SPEED, 0f, Space.World);
            Vector3 position = transform.position;
            position.y = BASE_HEIGHT + Mathf.Sin(Age * BOB_SPEED) * BOB_AMPLITUDE;
            transform.position = position;

            float idlePulse = IDLE_PULSE_BASE + (0.5f + 0.5f * Mathf.Sin(Age * IDLE_PULSE_SPEED)) * IDLE_PULSE_RANGE;
            if (_orbVisual != null)
            {
                _orbVisual.localScale = OrbBaseScale * (idlePulse * VisualTierScale);
            }
            if (Target == null)
            {
                return;
            }
            Vector3 flatTarget = Target.transform.position;
            flatTarget.y = transform.position.y;
            float distance = Vector3.Distance(transform.position, flatTarget);
            float magnetRadius = Target.XpMagnetRadius();
            bool forcedMagnet = Age >= FORCED_MAGNET_AGE;
            bool magnetized = distance < magnetRadius || forcedMagnet;
            if (_haloVisual != null)
            {
                float haloPulse = HALO_PULSE_BASE + (0.5f + 0.5f * Mathf.Sin(Age * HALO_PULSE_SPEED)) * HALO_PULSE_RANGE;
                float magnetBoost = magnetized ? MAGNET_BOOST : 1f;
                _haloVisual.localScale = HaloBaseScale * (haloPulse * magnetBoost * VisualTierScale);
            }
            if (magnetized)
            {
                Vector3 direction = (flatTarget - transform.position).normalized;
                float targetSpeed = forcedMagnet ? FORCED_MAGNET_SPEED : MAGNET_SPEED;
                Velocity = Vector3.Lerp(Velocity, direction * targetSpeed, 1f - Mathf.Exp(-delta * VELOCITY_RESPONSE));
                transform.position = transform.position + Velocity * delta;
            }
            if (distance < COLLECT_DISTANCE)
            {
                Collect();
            }
        }

        private void Collect()
        {
            if (!Active)
            {
                return;
            }
            Active = false;
            Action<XpOrb, int> handler = Collected;
            if (handler != null)
            {
                handler(this, Amount);
            }
        }

        private void Update()
        {
            if (Active)
            {
                Tick(Time.deltaTime);
            }
        }

        private void EnsureVisual()
        {
            if (_visualRoot != null)
            {
                return;
            }
            _visualRoot = new GameObject("XpOrbVisualRoot");
            _visualRoot.transform.SetParent(transform, false);

            Color coreColor;
            Color coreEmission;
            Color haloColor;
            Color haloEmission;
            GetTierColors(ValueTier, out coreColor, out coreEmission, out haloColor, out haloEmission);

            _orbMaterial = DzGameplayVisuals.Unlit(coreColor, 3.0f);
            GameObject core = DzGameplayVisuals.Part(
                "XpOrbVisual",
                _visualRoot.transform,
                DzGameplayVisuals.Sphere,
                Vector3.zero,
                new Vector3(ORB_RADIUS * 2f, ORB_RADIUS * 2f, ORB_RADIUS * 2f),
                _orbMaterial);
            _orbVisual = core.transform;

            _haloMaterial = DzGameplayVisuals.Unlit(haloColor, 1.75f, true);
            GameObject halo = DzGameplayVisuals.Part(
                "XpOrbHalo",
                _visualRoot.transform,
                DzGameplayVisuals.Cylinder,
                new Vector3(0f, -0.11f, 0f),
                new Vector3(0.41f, 0.012f, 0.41f),
                _haloMaterial);
            _haloVisual = halo.transform;
        }

        private void ApplyTierMaterials()
        {
            Color coreColor;
            Color coreEmission;
            Color haloColor;
            Color haloEmission;
            GetTierColors(ValueTier, out coreColor, out coreEmission, out haloColor, out haloEmission);
            ApplyColor(_orbMaterial, coreColor, coreEmission, 3.0f);
            ApplyColor(_haloMaterial, haloColor, haloEmission, 1.75f);
        }

        private static void ApplyColor(Material material, Color color, Color emission, float energy)
        {
            if (material == null)
            {
                return;
            }
            material.color = color;
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }
            if (material.HasProperty("_EmissionColor"))
            {
                material.SetColor("_EmissionColor", emission * energy);
            }
        }

        private static void GetTierColors(
            string tier,
            out Color coreColor,
            out Color coreEmission,
            out Color haloColor,
            out Color haloEmission)
        {
            switch (tier)
            {
                case "boss":
                    coreColor = new Color(1f, 0.80f, 0.30f);
                    coreEmission = new Color(1f, 0.52f, 0.10f);
                    haloColor = new Color(1f, 0.65f, 0.12f, 0.66f);
                    haloEmission = new Color(1f, 0.63f, 0.08f);
                    break;
                case "elite":
                    coreColor = new Color(0.38f, 0.82f, 1f);
                    coreEmission = new Color(0.18f, 0.65f, 1f);
                    haloColor = new Color(0.24f, 0.67f, 1f, 0.60f);
                    haloEmission = new Color(0.14f, 0.70f, 1f);
                    break;
                default:
                    coreColor = new Color(0.18f, 0.95f, 0.75f);
                    coreEmission = new Color(0.1f, 1f, 0.7f);
                    haloColor = new Color(0.12f, 0.92f, 0.74f, 0.54f);
                    haloEmission = new Color(0.06f, 1f, 0.68f);
                    break;
            }
        }
    }
}
