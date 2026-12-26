using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace DeadlineZero.Visuals
{
    /// <summary>Logs per-frame avg/p95 frame time every 10 seconds in development builds for Android QA.</summary>
    public sealed class DzPerfProbe : MonoBehaviour
    {
        private const float WARMUP_SECONDS = 1f;
        private const float WINDOW_SECONDS = 10f;
        private const int MAX_SAMPLES = 4096;

        private readonly List<float> _samples = new List<float>(1024);
        private float _window;
        private bool _warmed;

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            _window += dt;
            if (!_warmed)
            {
                if (_window < WARMUP_SECONDS)
                {
                    return;
                }
                _warmed = true;
                _window = 0f;
            }
            if (_samples.Count < MAX_SAMPLES)
            {
                _samples.Add(dt * 1000f);
            }
            if (_window < WINDOW_SECONDS)
            {
                return;
            }
            if (_samples.Count > 0)
            {
                _samples.Sort();
                int index = Mathf.Clamp(Mathf.CeilToInt(_samples.Count * 0.95f) - 1, 0, _samples.Count - 1);
                float p95 = _samples[index];
                float avg = 0f;
                for (int i = 0; i < _samples.Count; i++)
                {
                    avg += _samples[i];
                }
                avg /= _samples.Count;
                Debug.Log(string.Format(
                    CultureInfo.InvariantCulture,
                    "DZ_PERF window_s=10 samples={0} avg_ms={1:0.00} p95_ms={2:0.00}",
                    _samples.Count, avg, p95));
            }
            _samples.Clear();
            _window = 0f;
        }
    }
}
