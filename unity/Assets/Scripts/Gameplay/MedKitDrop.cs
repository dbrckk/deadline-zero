using System;
using UnityEngine;
using DeadlineZero.Visuals;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Port of godot/scripts/MedKitDrop.gd (DZMedKitDrop): 22 base heal scaled by
    /// MedkitHealMultiplier, 18 s lifetime, 0.35 s spawn grace, 2.8 m pull radius,
    /// 0.85 m collect radius. Collected when the player heals more than 0.
    /// </summary>
    public class MedKitDrop : MonoBehaviour
    {
        public const float COLLECT_RADIUS = 0.85f;
        public const float MAGNET_RADIUS = 2.8f;
        public const float APPROACH_SPEED = 4.2f;
        public const float SPAWN_GRACE = 0.35f;
        public const float DEFAULT_LIFETIME = 18.0f;
        public const int DEFAULT_HEAL_AMOUNT = 22;
        public const float APPEAR_SECONDS = 0.22f;
        public const float ROTATE_SPEED = 1.55f;
        public const float BOB_SPEED = 3.2f;
        public const float BOB_AMPLITUDE = 0.055f;
        public const float HALO_PULSE_BASE = 0.93f;
        public const float HALO_PULSE_RANGE = 0.12f;
        public const float HALO_PULSE_SPEED = 5.2f;
        public const float APPEAR_MIN_SCALE = 0.55f;
        public const float PULL_MIN_DISTANCE = 0.05f;

        private static readonly Vector3 HaloBaseScale = new Vector3(0.82f, 0.014f, 0.82f);

        private Transform _visualRoot;
        private Transform _haloVisual;

        public PlayerController Target { get; private set; }
        public int HealAmount { get; private set; } = DEFAULT_HEAL_AMOUNT;
        public float Lifetime { get; private set; } = DEFAULT_LIFETIME;
        public float Age { get; private set; }
        public bool CombatEnabled { get; private set; } = true;
        public bool Active { get; private set; }

        public event Action<MedKitDrop, int> Collected;
        public event Action<MedKitDrop> Expired;

        public void Setup(PlayerController target, int healAmount, Vector3 position)
        {
            Target = target;
            HealAmount = healAmount;
            Lifetime = DEFAULT_LIFETIME;
            Age = 0f;
            CombatEnabled = true;
            Active = true;
            transform.position = position;
            BuildVisual();
            if (_visualRoot != null)
            {
                _visualRoot.localScale = Vector3.one * APPEAR_MIN_SCALE;
            }
            gameObject.SetActive(true);
        }

        public void SetCombatEnabled(bool enabled)
        {
            CombatEnabled = enabled;
        }

        public void Tick(float delta)
        {
            if (!CombatEnabled || !Active)
            {
                return;
            }
            Age += Mathf.Max(delta, 0f);
            float appear = Mathf.Clamp01(Age / APPEAR_SECONDS);
            if (_visualRoot != null)
            {
                _visualRoot.localScale = Vector3.one * (APPEAR_MIN_SCALE + (1f - APPEAR_MIN_SCALE) * appear);
                _visualRoot.localRotation = Quaternion.Euler(0f, Age * ROTATE_SPEED, 0f);
                _visualRoot.localPosition = new Vector3(0f, Mathf.Sin(Age * BOB_SPEED) * BOB_AMPLITUDE, 0f);
            }
            if (_haloVisual != null)
            {
                float pulse = HALO_PULSE_BASE + (0.5f + 0.5f * Mathf.Sin(Age * HALO_PULSE_SPEED)) * HALO_PULSE_RANGE;
                _haloVisual.localScale = HaloBaseScale * (pulse * (APPEAR_MIN_SCALE + (1f - APPEAR_MIN_SCALE) * appear));
            }
            if (Age >= Lifetime)
            {
                Expire();
                return;
            }
            if (Target == null || Age < SPAWN_GRACE)
            {
                return;
            }
            if (Target.Health <= 0f)
            {
                return;
            }
            Vector3 flatTarget = Target.transform.position;
            flatTarget.y = transform.position.y;
            float distance = Vector3.Distance(transform.position, flatTarget);
            if (distance < MAGNET_RADIUS && distance > PULL_MIN_DISTANCE)
            {
                float pull = Mathf.Clamp01(delta * APPROACH_SPEED);
                transform.position = Vector3.Lerp(transform.position, flatTarget, pull);
                distance = Vector3.Distance(transform.position, flatTarget);
            }
            if (distance <= COLLECT_RADIUS)
            {
                float healedRaw = Target.Heal((float)HealAmount);
                int healed = (int)Math.Round((double)healedRaw, 0, MidpointRounding.AwayFromZero);
                if (healed > 0)
                {
                    Active = false;
                    DzFx.Collect(transform.position + new Vector3(0f, 0.35f, 0f), new Color(0.35f, 1f, 0.55f), 0.9f);
                    Action<MedKitDrop, int> handler = Collected;
                    if (handler != null)
                    {
                        handler(this, healed);
                    }
                    Destroy(gameObject);
                }
            }
        }

        private void Expire()
        {
            if (!Active)
            {
                return;
            }
            Active = false;
            Action<MedKitDrop> handler = Expired;
            if (handler != null)
            {
                handler(this);
            }
            Destroy(gameObject);
        }

        private void Update()
        {
            if (Active)
            {
                Tick(Time.deltaTime);
            }
        }

        private void BuildVisual()
        {
            if (_visualRoot != null)
            {
                return;
            }
            GameObject root = new GameObject("MedKitVisual");
            root.transform.SetParent(transform, false);
            _visualRoot = root.transform;

            Material bodyMaterial = DzGameplayVisuals.Unlit(new Color(0.065f, 0.135f, 0.115f), 0f);
            Material trimMaterial = DzGameplayVisuals.Unlit(new Color(0.66f, 0.92f, 0.79f), 0.48f);
            Material crossMaterial = DzGameplayVisuals.Unlit(new Color(0.46f, 1f, 0.70f), 2.35f);

            GameObject model = DzAssetLibrary.Medkit();
            if (model != null)
            {
                model.transform.SetParent(root.transform, false);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                Transform[] nodes = model.GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < nodes.Length; i++)
                {
                    Transform node = nodes[i];
                    if (node == null)
                    {
                        continue;
                    }
                    Renderer renderer = node.GetComponent<Renderer>();
                    if (renderer == null)
                    {
                        continue;
                    }
                    if (node.name.Contains("Glow"))
                    {
                        renderer.sharedMaterial = crossMaterial;
                    }
                    else if (node.name.Contains("Trim") || node.name.Contains("Band"))
                    {
                        renderer.sharedMaterial = trimMaterial;
                    }
                    else
                    {
                        renderer.sharedMaterial = bodyMaterial;
                    }
                }
            }
            else
            {
                DzGameplayVisuals.Part(
                    "MedKitBody", root.transform, DzGameplayVisuals.Cube,
                    new Vector3(0f, 0.16f, 0f), new Vector3(0.36f, 0.24f, 0.26f), bodyMaterial);
                DzGameplayVisuals.Part(
                    "MedKitBand", root.transform, DzGameplayVisuals.Cube,
                    new Vector3(0f, 0.16f, 0f), new Vector3(0.375f, 0.05f, 0.275f), trimMaterial);
                DzGameplayVisuals.Part(
                    "MedKitCrossLong", root.transform, DzGameplayVisuals.Cube,
                    new Vector3(0f, 0.30f, 0f), new Vector3(0.20f, 0.03f, 0.06f), crossMaterial);
                DzGameplayVisuals.Part(
                    "MedKitCrossShort", root.transform, DzGameplayVisuals.Cube,
                    new Vector3(0f, 0.30f, 0f), new Vector3(0.06f, 0.03f, 0.20f), crossMaterial);
            }

            Material haloMaterial = DzGameplayVisuals.Unlit(new Color(0.18f, 0.92f, 0.58f, 0.72f), 1.65f, true);
            GameObject halo = DzGameplayVisuals.Part(
                "MedKitHalo", transform, DzGameplayVisuals.Cylinder,
                new Vector3(0f, 0.028f, 0f), new Vector3(0.82f, 0.014f, 0.82f), haloMaterial);
            _haloVisual = halo.transform;
        }
    }
}
