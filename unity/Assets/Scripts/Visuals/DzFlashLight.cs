using System.Collections.Generic;
using UnityEngine;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// Pooled short-lived point light flashes for muzzle shots and enemy impacts.
    /// A single hidden runner hosts at most four shadowless point lights and decays their
    /// intensity linearly. No-op when reduced effects are active.
    /// </summary>
    public sealed class DzFlashLight : MonoBehaviour
    {
        private const int PoolSize = 4;

        private sealed class Slot
        {
            public Light Light;
            public float Left;
            public float Duration;
            public float Intensity;
        }

        private static DzFlashLight _instance;
        private readonly List<Slot> _slots = new List<Slot>(PoolSize);

        public static void Flash(Vector3 position, Color color, float intensity, float range, float duration)
        {
            if (intensity <= 0f || duration <= 0f || range <= 0f)
            {
                return;
            }
            if (DzPerformance.EffectsReduced())
            {
                return;
            }
            if (_instance == null)
            {
                GameObject host = new GameObject("DzFlashLightPool");
                DontDestroyOnLoad(host);
                _instance = host.AddComponent<DzFlashLight>();
            }
            _instance.Fire(position, color, intensity, range, duration);
        }

        /// <summary>Probe hook: number of pooled lights created so far.</summary>
        public static int PoolCount
        {
            get { return _instance != null ? _instance._slots.Count : 0; }
        }

        private void Fire(Vector3 position, Color color, float intensity, float range, float duration)
        {
            Slot slot = null;
            for (int i = 0; i < _slots.Count; i++)
            {
                if (_slots[i].Left <= 0f)
                {
                    slot = _slots[i];
                    break;
                }
            }
            if (slot == null && _slots.Count < PoolSize)
            {
                GameObject lightGo = new GameObject("DzFlashLight");
                lightGo.transform.SetParent(transform, false);
                Light light = lightGo.AddComponent<Light>();
                light.type = LightType.Point;
                light.shadows = LightShadows.None;
                light.renderMode = LightRenderMode.ForcePixel;
                slot = new Slot { Light = light };
                _slots.Add(slot);
            }
            if (slot == null)
            {
                float lowest = float.MaxValue;
                for (int i = 0; i < _slots.Count; i++)
                {
                    if (_slots[i].Left < lowest)
                    {
                        lowest = _slots[i].Left;
                        slot = _slots[i];
                    }
                }
            }
            if (slot == null || slot.Light == null)
            {
                return;
            }
            slot.Left = duration;
            slot.Duration = duration;
            slot.Intensity = intensity;
            slot.Light.transform.position = position;
            slot.Light.color = color;
            slot.Light.range = range;
            slot.Light.intensity = intensity;
            slot.Light.enabled = true;
        }

        private void Update()
        {
            float delta = Time.deltaTime;
            for (int i = 0; i < _slots.Count; i++)
            {
                Slot slot = _slots[i];
                if (slot == null || slot.Light == null || slot.Left <= 0f)
                {
                    continue;
                }
                slot.Left = Mathf.Max(0f, slot.Left - delta);
                float t = slot.Duration > 0f ? slot.Left / slot.Duration : 0f;
                slot.Light.intensity = slot.Intensity * t;
                if (slot.Left <= 0f)
                {
                    slot.Light.enabled = false;
                }
            }
        }
    }
}
