using System.Collections.Generic;
using System.Globalization;
using DeadlineZero.Gameplay;
using UnityEngine;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// World-space impact burst ported from godot/scripts/ImpactFx.gd: a bright core, an expanding
    /// shock ring and a short directional flare. It uses built-in meshes and cached unlit emission
    /// materials so combat feedback works even before any authored VFX prefab is loaded.
    /// </summary>
    public sealed class DzImpactFx : MonoBehaviour
    {
        private static readonly Dictionary<string, Material> MaterialCache = new Dictionary<string, Material>();

        private float _age;
        private float _life = 0.20f;
        private float _scaleBoost = 1f;
        private Transform _ring;
        private Transform _flare;
        private Vector3 _ringBaseScale;
        private Vector3 _flareBaseScale;

        public static DzImpactFx Spawn(Transform parent, Vector3 position, Color color, float scaleBoost = 1f, float life = 0.20f)
        {
            GameObject host = new GameObject("DzImpactFx");
            if (parent != null)
            {
                host.transform.SetParent(parent, false);
            }
            host.transform.position = position;
            DzImpactFx fx = host.AddComponent<DzImpactFx>();
            fx.Build(color, Mathf.Max(scaleBoost, 0.1f), Mathf.Max(life, 0.05f));
            return fx;
        }

        private void Build(Color color, float scaleBoost, float life)
        {
            _scaleBoost = scaleBoost;
            _life = life;

            Material coreMaterial = MaterialFor(color, 4.2f);
            DzGameplayVisuals.Part(
                "ImpactCore",
                transform,
                DzGameplayVisuals.Sphere,
                Vector3.zero,
                new Vector3(0.40f, 0.40f, 0.40f),
                coreMaterial);

            Material ringMaterial = MaterialFor(Color.Lerp(color, Color.white, 0.18f), 3.4f);
            GameObject ring = DzGameplayVisuals.Part(
                "ImpactRing",
                transform,
                DzGameplayVisuals.Cylinder,
                new Vector3(0f, 0.02f, 0f),
                new Vector3(0.78f, 0.025f, 0.78f),
                ringMaterial);
            _ring = ring.transform;
            _ringBaseScale = _ring.localScale;

            Material flareMaterial = MaterialFor(Color.Lerp(color, Color.white, 0.24f), 5.6f);
            GameObject flare = DzGameplayVisuals.Part(
                "ImpactFlare",
                transform,
                DzGameplayVisuals.Quad,
                new Vector3(0f, 0.55f, 0f),
                new Vector3(0.62f, 0.22f, 1f),
                flareMaterial,
                Quaternion.Euler(90f, 0f, 0f));
            _flare = flare.transform;
            _flareBaseScale = _flare.localScale;
        }

        private void Update()
        {
            _age += Time.deltaTime;
            float t = Mathf.Clamp01(_age / _life);
            float rootScale = Mathf.Lerp(0.50f, 2.45f * _scaleBoost, t);
            transform.localScale = Vector3.one * rootScale;

            if (_ring != null)
            {
                float ringScale = Mathf.Lerp(0.70f, 1.62f, t);
                _ring.localScale = new Vector3(
                    _ringBaseScale.x * ringScale,
                    _ringBaseScale.y,
                    _ringBaseScale.z * ringScale);
            }
            if (_flare != null)
            {
                float flareT = Mathf.Min(1f, t * 1.70f);
                _flare.localScale = new Vector3(
                    _flareBaseScale.x * Mathf.Lerp(0.58f, 2.05f * _scaleBoost, flareT),
                    _flareBaseScale.y * Mathf.Lerp(0.74f, 1.28f * _scaleBoost, flareT),
                    _flareBaseScale.z);
            }
            if (_age >= _life)
            {
                Destroy(gameObject);
            }
        }

        private static Material MaterialFor(Color color, float energy)
        {
            string key = string.Format(
                CultureInfo.InvariantCulture,
                "{0:0.000}:{1:0.000}:{2:0.000}:{3:0.000}:{4:0.0}",
                color.r,
                color.g,
                color.b,
                color.a,
                energy);
            Material material;
            if (MaterialCache.TryGetValue(key, out material) && material != null)
            {
                return material;
            }
            material = DzGameplayVisuals.Unlit(color, energy);
            MaterialCache[key] = material;
            return material;
        }
    }
}
