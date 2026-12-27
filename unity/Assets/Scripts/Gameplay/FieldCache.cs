using System;
using UnityEngine;
using DeadlineZero.Visuals;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Port of godot/scripts/FieldCache.gd (DZFieldCache): 24 s supply crate,
    /// 1.35 m collect radius, slow spin and hover. Effects (heal 16% max HP,
    /// 0.35 s invulnerability, 7.5 s overdrive floor) are applied by PickupManager/RunSession.
    /// </summary>
    public class FieldCache : MonoBehaviour
    {
        public const float COLLECT_RADIUS = 1.35f;
        public const float DEFAULT_LIFETIME = 24.0f;
        public const float ROTATE_SPEED = 0.85f;
        public const float BOB_BASE = 0.04f;
        public const float BOB_RANGE = 0.07f;
        public const float BOB_SPEED = 2.2f;
        public const float VISUAL_SCALE = 0.62f;

        private Transform _visualRoot;

        public PlayerController Target { get; private set; }
        public float Lifetime { get; private set; } = DEFAULT_LIFETIME;
        public float Age { get; private set; }
        public float Clock { get; private set; }
        public bool CombatEnabled { get; private set; } = true;
        public bool Active { get; private set; }

        public event Action<FieldCache> Collected;
        public event Action<FieldCache> Expired;

        public Vector3 Position
        {
            get { return transform.position; }
        }

        public void Setup(PlayerController target, Vector3 position)
        {
            Target = target;
            Lifetime = DEFAULT_LIFETIME;
            Age = 0f;
            Clock = 0f;
            CombatEnabled = true;
            Active = true;
            transform.position = position;
            BuildVisual();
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
            Age += delta;
            Clock += delta;
            if (_visualRoot != null)
            {
                _visualRoot.Rotate(0f, delta * ROTATE_SPEED, 0f, Space.World);
                _visualRoot.localPosition = new Vector3(0f, BOB_BASE + BOB_RANGE * (0.5f + 0.5f * Mathf.Sin(Clock * BOB_SPEED)), 0f);
            }
            if (Age >= Lifetime)
            {
                Expire();
                return;
            }
            if (Target == null)
            {
                return;
            }
            if (Target.Health <= 0f)
            {
                return;
            }
            if (Vector3.Distance(Target.transform.position, transform.position) <= COLLECT_RADIUS)
            {
                Active = false;
                DzFx.Collect(transform.position + new Vector3(0f, 0.45f, 0f), new Color(1f, 0.72f, 0.30f), 1.1f);
                Action<FieldCache> handler = Collected;
                if (handler != null)
                {
                    handler(this);
                }
                Destroy(gameObject);
            }
        }

        private void Expire()
        {
            if (!Active)
            {
                return;
            }
            Active = false;
            Action<FieldCache> handler = Expired;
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
            GameObject root = new GameObject("FieldCacheVisual");
            root.transform.SetParent(transform, false);
            root.transform.localScale = Vector3.one * VISUAL_SCALE;
            _visualRoot = root.transform;

            Material crateMaterial = DzGameplayVisuals.Unlit(new Color(0.34f, 0.30f, 0.24f), 0f);
            Material bandMaterial = DzGameplayVisuals.Unlit(new Color(0.24f, 0.86f, 0.98f), 2.2f);
            GameObject model = DzAssetLibrary.FieldCachePickup();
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
                    renderer.sharedMaterial = node.name.Contains("Glow") ? bandMaterial : crateMaterial;
                }
            }
            else
            {
                DzGameplayVisuals.Part(
                    "CrateBody", root.transform, DzGameplayVisuals.Cube,
                    new Vector3(0f, 0.30f, 0f), new Vector3(0.90f, 0.60f, 0.90f), crateMaterial);
                DzGameplayVisuals.Part(
                    "CrateBand", root.transform, DzGameplayVisuals.Cube,
                    new Vector3(0f, 0.30f, 0f), new Vector3(0.94f, 0.12f, 0.94f), bandMaterial);
                DzGameplayVisuals.Part(
                    "CrateLid", root.transform, DzGameplayVisuals.Cube,
                    new Vector3(0f, 0.64f, 0f), new Vector3(0.96f, 0.08f, 0.96f), crateMaterial);
            }
        }
    }
}
