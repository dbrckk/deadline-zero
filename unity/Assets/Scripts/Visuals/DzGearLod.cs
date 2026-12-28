using UnityEngine;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// v17: distance-switched renderer sets for the bone-bound v2 armor kit (LOD0/LOD1/LOD2).
    /// Renderers are collected before BindBoneExtras reparents pieces onto skeleton bones.
    /// </summary>
    public sealed class DzGearLod : MonoBehaviour
    {
        public const float DefaultLod1Distance = 15.0f;
        public const float DefaultLod2Distance = 21.5f;

        public float Lod1Distance { get; private set; } = DefaultLod1Distance;
        public float Lod2Distance { get; private set; } = DefaultLod2Distance;
        public int CurrentLod { get; private set; } = -1;

        private Renderer[] _lod0;
        private Renderer[] _lod1;
        private Renderer[] _lod2;
        private float _nextCheck;

        public void Configure(Renderer[] lod0, Renderer[] lod1, Renderer[] lod2,
            float lod1Distance = DefaultLod1Distance, float lod2Distance = DefaultLod2Distance)
        {
            _lod0 = lod0;
            _lod1 = lod1;
            _lod2 = lod2;
            Lod1Distance = lod1Distance;
            Lod2Distance = lod2Distance;
            Apply(0);
        }

        /// <summary>Applies the LOD tier for an explicit camera distance (also used by probes).</summary>
        public void ApplyForDistance(float distance)
        {
            int level = 0;
            if (_lod2 != null && _lod2.Length > 0 && distance >= Lod2Distance)
            {
                level = 2;
            }
            else if (_lod1 != null && _lod1.Length > 0 && distance >= Lod1Distance)
            {
                level = 1;
            }
            Apply(level);
        }

        private void Apply(int level)
        {
            if (level == 2 && (_lod2 == null || _lod2.Length == 0))
            {
                level = (_lod1 != null && _lod1.Length > 0) ? 1 : 0;
            }
            if (level == 1 && (_lod1 == null || _lod1.Length == 0))
            {
                level = 0;
            }
            SetEnabled(_lod0, level == 0);
            SetEnabled(_lod1, level == 1);
            SetEnabled(_lod2, level == 2);
            CurrentLod = level;
        }

        private static void SetEnabled(Renderer[] renderers, bool enabled)
        {
            if (renderers == null)
            {
                return;
            }
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].enabled = enabled;
                }
            }
        }

        private void Update()
        {
            if (Time.unscaledTime < _nextCheck)
            {
                return;
            }
            _nextCheck = Time.unscaledTime + 0.15f;
            Camera cam = Camera.main;
            if (cam == null)
            {
                return;
            }
            ApplyForDistance(Vector3.Distance(cam.transform.position, transform.position));
        }
    }
}
