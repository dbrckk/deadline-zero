using System;
using System.Collections.Generic;
using DeadlineZero.Data;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>Escalation profile computed by <see cref="RunDirector.Profile"/>.</summary>
    public struct DirectorProfile
    {
        public string Phase;
        public float SpawnInterval;
        public int BatchSize;
        public float Difficulty;
        public int MaxEnemies;
    }

    /// <summary>One timed escalation phase from godot/scripts/RunDirector.gd PHASES.</summary>
    public struct DirectorPhase
    {
        public float Start;
        public string Name;
        public float Interval;
        public int Batch;
        public int MaxEnemies;
    }

    /// <summary>
    /// Port of godot/scripts/RunDirector.gd (DZRunDirector).
    /// Time/level driven escalation: BREACH, SURGE, PRESSURE, OVERRUN and EXTINCTION phases,
    /// stage max-enemy gates, per-stage difficulty and enemy draw bias.
    /// </summary>
    public sealed class RunDirector
    {
        public const float MinimumSpawnInterval = 0.22f;
        public const float MaximumIntervalReduction = 0.09f;

        public static readonly DirectorPhase[] Phases =
        {
            new DirectorPhase { Start = 0f, Name = "BREACH", Interval = 0.82f, Batch = 1, MaxEnemies = 78 },
            new DirectorPhase { Start = 45f, Name = "SURGE", Interval = 0.68f, Batch = 2, MaxEnemies = 88 },
            new DirectorPhase { Start = 90f, Name = "PRESSURE", Interval = 0.54f, Batch = 3, MaxEnemies = 98 },
            new DirectorPhase { Start = 150f, Name = "OVERRUN", Interval = 0.40f, Batch = 4, MaxEnemies = 110 },
            new DirectorPhase { Start = 225f, Name = "EXTINCTION", Interval = 0.31f, Batch = 5, MaxEnemies = 118 }
        };

        public static readonly string[] PhaseNames = { "BREACH", "SURGE", "PRESSURE", "OVERRUN", "EXTINCTION" };

        /// <summary>Enemy draw order matching RunDirector.gd ENEMY_DRAW_ORDER.</summary>
        public static readonly string[] EnemyDrawOrder =
        {
            "shambler", "runner", "charger", "harrier", "regenerator", "brute", "elite"
        };

        private static readonly string[] OpeningRosterOrder =
        {
            "shambler", "runner", "shambler", "shambler",
            "runner", "shambler", "shambler", "shambler"
        };

        private readonly Dictionary<string, float> _drawWeights = new Dictionary<string, float>(StringComparer.Ordinal);
        private float _drawElapsed = -1f;
        private int _drawLevel = -1;
        private float _drawTotal;
        private StageDef _stage;

        public StageDef Stage
        {
            get { return _stage; }
        }

        /// <summary>Clones the stage definition (godot stage.duplicate(true)).</summary>
        public void ConfigureStage(StageDef stageData)
        {
            _stage = stageData != null ? stageData.Clone() : null;
            _drawElapsed = -1f;
        }

        /// <summary>1-based phase index by name; unknown names fall back to 1 (BREACH).</summary>
        public static int PhaseIndex(string phaseName)
        {
            for (int i = 0; i < Phases.Length; i++)
            {
                if (Phases[i].Name == phaseName)
                {
                    return i + 1;
                }
            }
            return 1;
        }

        public static DirectorPhase PhaseFor(string phaseName)
        {
            for (int i = 0; i < Phases.Length; i++)
            {
                if (Phases[i].Name == phaseName)
                {
                    return Phases[i];
                }
            }
            return Phases[0];
        }

        public string[] OpeningRoster()
        {
            return (string[])OpeningRosterOrder.Clone();
        }

        public DirectorProfile Profile(float elapsed, int level)
        {
            DirectorPhase phase = Phases[0];
            for (int i = 0; i < Phases.Length; i++)
            {
                if (elapsed >= Phases[i].Start)
                {
                    phase = Phases[i];
                }
                else
                {
                    break;
                }
            }
            float phaseAge = Mathf.Max(0f, elapsed - phase.Start);
            float interval = Mathf.Max(MinimumSpawnInterval, phase.Interval - Mathf.Min(MaximumIntervalReduction, phaseAge * 0.0009f));
            float difficulty = 1.0f + elapsed / 210.0f + (float)Mathf.Max(level - 1, 0) * 0.035f;
            int maxForPhase = phase.MaxEnemies;
            if (_stage != null)
            {
                float stageDifficulty = _stage.DifficultyMultiplier;
                difficulty *= stageDifficulty;
                if (_stage.MaxEnemies > 0)
                {
                    maxForPhase = Mathf.Min(maxForPhase, _stage.MaxEnemies);
                }
            }
            DirectorProfile profile = new DirectorProfile();
            profile.Phase = phase.Name;
            profile.SpawnInterval = interval;
            profile.BatchSize = phase.Batch;
            profile.Difficulty = difficulty;
            profile.MaxEnemies = maxForPhase;
            return profile;
        }

        /// <summary>
        /// Weighted draw using a caller-owned RNG (System.Random stands in for the Godot
        /// RandomNumberGenerator; draw weights and thresholds are identical).
        /// </summary>
        public string ChooseEnemy(float elapsed, int level, System.Random rng)
        {
            if (elapsed != _drawElapsed || level != _drawLevel)
            {
                BuildWeights(elapsed, level);
                _drawTotal = 0f;
                for (int i = 0; i < EnemyDrawOrder.Length; i++)
                {
                    float weight;
                    if (_drawWeights.TryGetValue(EnemyDrawOrder[i], out weight))
                    {
                        _drawTotal += weight;
                    }
                }
                _drawElapsed = elapsed;
                _drawLevel = level;
            }
            float roll = (float)(rng != null ? rng.NextDouble() : 0.0) * _drawTotal;
            float cursor = 0f;
            for (int i = 0; i < EnemyDrawOrder.Length; i++)
            {
                string kind = EnemyDrawOrder[i];
                float weight;
                cursor += _drawWeights.TryGetValue(kind, out weight) ? weight : 0f;
                if (roll <= cursor)
                {
                    return kind;
                }
            }
            return "shambler";
        }

        public string[] EnemySequence(float elapsed, int level, int seedValue, int count)
        {
            System.Random rng = new System.Random(seedValue);
            int safeCount = Mathf.Max(count, 0);
            string[] result = new string[safeCount];
            for (int i = 0; i < safeCount; i++)
            {
                result[i] = ChooseEnemy(elapsed, level, rng);
            }
            return result;
        }

        public Dictionary<string, float> Weights(float elapsed, int level)
        {
            BuildWeights(elapsed, level);
            return new Dictionary<string, float>(_drawWeights, StringComparer.Ordinal);
        }

        private void BuildWeights(float elapsed, int level)
        {
            _drawWeights["shambler"] = 1.0f;
            _drawWeights["runner"] = 0f;
            _drawWeights["charger"] = 0f;
            _drawWeights["harrier"] = 0f;
            _drawWeights["regenerator"] = 0f;
            _drawWeights["brute"] = 0f;
            _drawWeights["elite"] = 0f;

            if (elapsed >= 25f) _drawWeights["runner"] = 0.38f;
            if (elapsed >= 45f) _drawWeights["charger"] = 0.22f;
            if (elapsed >= 65f) _drawWeights["harrier"] = 0.18f;
            if (elapsed >= 82f) _drawWeights["regenerator"] = 0.14f;
            if (elapsed >= 100f) _drawWeights["brute"] = 0.12f;
            if (elapsed >= 125f) _drawWeights["elite"] = 0.08f;

            float escalation = Mathf.Clamp((elapsed - 90f) / 180f, 0f, 1f)
                + Mathf.Clamp((float)Mathf.Max(level - 4, 0) * 0.035f, 0f, 0.18f);
            _drawWeights["shambler"] = Mathf.Max(0.48f, 1f - escalation * 0.42f);
            _drawWeights["charger"] += escalation * 0.08f;
            _drawWeights["harrier"] += escalation * 0.07f;
            _drawWeights["brute"] += escalation * 0.06f;
            _drawWeights["elite"] += escalation * 0.04f;

            if (_stage != null && _stage.EnemyBias != null)
            {
                foreach (KeyValuePair<string, float> pair in _stage.EnemyBias)
                {
                    float current;
                    if (_drawWeights.TryGetValue(pair.Key, out current))
                    {
                        _drawWeights[pair.Key] = current * Mathf.Max(0f, pair.Value);
                    }
                }
            }
        }
    }
}
