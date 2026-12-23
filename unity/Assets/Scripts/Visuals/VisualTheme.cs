using System;
using System.Collections.Generic;
using UnityEngine;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// One stage palette. Values are ported 1:1 from godot/scripts/VisualTheme.gd (DZVisualTheme.THEMES).
    /// </summary>
    public sealed class SectorTheme
    {
        public string StageId;

        public Color KeyColor;
        public float KeyEnergy;
        public Vector3 KeyRot;

        public Color FillColor;
        public float FillEnergy;
        public float FillRange;
        public float FillY;

        public Color RimLeft;
        public Color RimRight;
        public float RimEnergy;
        public float RimRange;

        public Color Ambient;
        public float AmbientEnergy;

        public Color Background;
        public Color FogColor;
        public float FogDensity;

        public Color SunSky;
        public Color SunHorizon;

        public Color FloorCenter;
        public Color FloorPerimeter;

        public Color Accent;
        public Color Hazard;

        public Color PostTint;
        public float Vignette;
        public float Grain;

        public Color MotesColor;
        public string MotesKind;

        public int WeatherMode;
        public float WeatherIntensity;
        public float WeatherSpeed;

        public float PuddleAmount;
        public float Wetness;

        public SectorTheme Clone()
        {
            return (SectorTheme)MemberwiseClone();
        }
    }

    /// <summary>
    /// Port of godot/scripts/VisualTheme.gd. All four sector themes with exact colours,
    /// energies, fog, grading, weather and floor parameters.
    /// </summary>
    public static class VisualTheme
    {
        public const int WeatherDust = 0;
        public const int WeatherEmbers = 1;
        public const int WeatherSpores = 2;
        public const int WeatherRain = 3;

        public static readonly string[] StageIds =
        {
            "quarantine_yard",
            "cinder_foundry",
            "reactor_core",
            "drowned_relay"
        };

        public static readonly SectorTheme QuarantineYard = new SectorTheme
        {
            StageId = "quarantine_yard",
            KeyColor = new Color(0.800f, 0.910f, 1.0f),
            KeyEnergy = 1.80f,
            KeyRot = new Vector3(-56.0f, -30.0f, 0.0f),
            FillColor = new Color(0.240f, 0.580f, 0.760f),
            FillEnergy = 1.05f,
            FillRange = 26.0f,
            FillY = 8.0f,
            RimLeft = new Color(1.0f, 0.640f, 0.270f),
            RimRight = new Color(0.360f, 0.830f, 0.970f),
            RimEnergy = 2.8f,
            RimRange = 16.0f,
            Ambient = new Color(0.170f, 0.230f, 0.275f),
            AmbientEnergy = 0.82f,
            Background = new Color(0.016f, 0.026f, 0.038f),
            FogColor = new Color(0.115f, 0.215f, 0.265f),
            FogDensity = 0.0072f,
            SunSky = new Color(0.075f, 0.118f, 0.158f),
            SunHorizon = new Color(0.185f, 0.265f, 0.305f),
            FloorCenter = new Color(0.085f, 0.098f, 0.112f),
            FloorPerimeter = new Color(0.045f, 0.055f, 0.070f),
            Accent = new Color(0.184f, 0.820f, 1.0f),
            Hazard = new Color(1.0f, 0.56f, 0.16f),
            PostTint = new Color(0.975f, 1.0f, 1.025f),
            Vignette = 0.23f,
            Grain = 0.012f,
            MotesColor = new Color(0.62f, 0.78f, 0.88f, 0.22f),
            MotesKind = "dust",
            WeatherMode = 0,
            WeatherIntensity = 0.34f,
            WeatherSpeed = 0.45f,
            PuddleAmount = 0.20f,
            Wetness = 0.24f
        };

        public static readonly SectorTheme CinderFoundry = new SectorTheme
        {
            StageId = "cinder_foundry",
            KeyColor = new Color(1.0f, 0.850f, 0.690f),
            KeyEnergy = 1.85f,
            KeyRot = new Vector3(-54.0f, -24.0f, 0.0f),
            FillColor = new Color(0.610f, 0.270f, 0.120f),
            FillEnergy = 1.35f,
            FillRange = 26.0f,
            FillY = 8.0f,
            RimLeft = new Color(1.0f, 0.460f, 0.160f),
            RimRight = new Color(1.0f, 0.280f, 0.130f),
            RimEnergy = 3.15f,
            RimRange = 16.0f,
            Ambient = new Color(0.215f, 0.170f, 0.138f),
            AmbientEnergy = 0.82f,
            Background = new Color(0.028f, 0.017f, 0.012f),
            FogColor = new Color(0.198f, 0.115f, 0.078f),
            FogDensity = 0.0120f,
            SunSky = new Color(0.090f, 0.048f, 0.032f),
            SunHorizon = new Color(0.285f, 0.132f, 0.062f),
            FloorCenter = new Color(0.125f, 0.092f, 0.072f),
            FloorPerimeter = new Color(0.135f, 0.065f, 0.042f),
            Accent = new Color(1.0f, 0.561f, 0.161f),
            Hazard = new Color(1.0f, 0.42f, 0.08f),
            PostTint = new Color(1.05f, 1.0f, 0.94f),
            Vignette = 0.24f,
            Grain = 0.014f,
            MotesColor = new Color(1.0f, 0.45f, 0.16f, 0.30f),
            MotesKind = "embers",
            WeatherMode = 1,
            WeatherIntensity = 0.48f,
            WeatherSpeed = 0.62f,
            PuddleAmount = 0.06f,
            Wetness = 0.12f
        };

        public static readonly SectorTheme ReactorCore = new SectorTheme
        {
            StageId = "reactor_core",
            KeyColor = new Color(0.780f, 1.0f, 0.910f),
            KeyEnergy = 1.80f,
            KeyRot = new Vector3(-58.0f, -22.0f, 0.0f),
            FillColor = new Color(0.170f, 0.550f, 0.405f),
            FillEnergy = 1.28f,
            FillRange = 26.0f,
            FillY = 8.0f,
            RimLeft = new Color(0.380f, 1.0f, 0.700f),
            RimRight = new Color(1.0f, 0.370f, 0.840f),
            RimEnergy = 3.0f,
            RimRange = 16.0f,
            Ambient = new Color(0.155f, 0.225f, 0.190f),
            AmbientEnergy = 0.82f,
            Background = new Color(0.012f, 0.028f, 0.021f),
            FogColor = new Color(0.092f, 0.195f, 0.152f),
            FogDensity = 0.0110f,
            SunSky = new Color(0.050f, 0.090f, 0.072f),
            SunHorizon = new Color(0.118f, 0.235f, 0.185f),
            FloorCenter = new Color(0.068f, 0.112f, 0.088f),
            FloorPerimeter = new Color(0.050f, 0.124f, 0.090f),
            Accent = new Color(0.302f, 1.0f, 0.690f),
            Hazard = new Color(0.34f, 1.0f, 0.60f),
            PostTint = new Color(0.975f, 1.045f, 1.005f),
            Vignette = 0.23f,
            Grain = 0.013f,
            MotesColor = new Color(0.35f, 0.95f, 0.68f, 0.25f),
            MotesKind = "spores",
            WeatherMode = 2,
            WeatherIntensity = 0.40f,
            WeatherSpeed = 0.38f,
            PuddleAmount = 0.16f,
            Wetness = 0.30f
        };

        public static readonly SectorTheme DrownedRelay = new SectorTheme
        {
            StageId = "drowned_relay",
            KeyColor = new Color(0.800f, 0.860f, 1.0f),
            KeyEnergy = 1.85f,
            KeyRot = new Vector3(-60.0f, -26.0f, 0.0f),
            FillColor = new Color(0.270f, 0.390f, 0.780f),
            FillEnergy = 1.45f,
            FillRange = 26.0f,
            FillY = 8.0f,
            RimLeft = new Color(0.650f, 0.580f, 1.0f),
            RimRight = new Color(0.560f, 0.980f, 1.0f),
            RimEnergy = 3.25f,
            RimRange = 16.0f,
            Ambient = new Color(0.165f, 0.190f, 0.295f),
            AmbientEnergy = 0.80f,
            Background = new Color(0.014f, 0.021f, 0.042f),
            FogColor = new Color(0.092f, 0.130f, 0.270f),
            FogDensity = 0.0100f,
            SunSky = new Color(0.060f, 0.075f, 0.140f),
            SunHorizon = new Color(0.132f, 0.165f, 0.305f),
            FloorCenter = new Color(0.080f, 0.100f, 0.175f),
            FloorPerimeter = new Color(0.046f, 0.062f, 0.135f),
            Accent = new Color(0.518f, 0.580f, 1.0f),
            Hazard = new Color(0.52f, 0.72f, 1.0f),
            PostTint = new Color(0.965f, 1.005f, 1.06f),
            Vignette = 0.25f,
            Grain = 0.015f,
            MotesColor = new Color(0.58f, 0.66f, 1.0f, 0.28f),
            MotesKind = "rain",
            WeatherMode = 3,
            WeatherIntensity = 0.56f,
            WeatherSpeed = 1.05f,
            PuddleAmount = 0.34f,
            Wetness = 0.55f
        };

        private static readonly Dictionary<string, SectorTheme> ThemeMap =
            new Dictionary<string, SectorTheme>(StringComparer.Ordinal)
            {
                { "quarantine_yard", QuarantineYard },
                { "cinder_foundry", CinderFoundry },
                { "reactor_core", ReactorCore },
                { "drowned_relay", DrownedRelay }
            };

        public static IReadOnlyDictionary<string, SectorTheme> All
        {
            get { return ThemeMap; }
        }

        public static bool HasTheme(string stageId)
        {
            return stageId != null && ThemeMap.ContainsKey(stageId);
        }

        /// <summary>Returns a defensive copy of the theme, falling back to Quarantine Yard.</summary>
        public static SectorTheme Theme(string stageId)
        {
            SectorTheme theme;
            if (stageId != null && ThemeMap.TryGetValue(stageId, out theme))
            {
                return theme.Clone();
            }
            return QuarantineYard.Clone();
        }

        public static Color ColorFromHex(string html)
        {
            Color parsed;
            if (!string.IsNullOrEmpty(html) && ColorUtility.TryParseHtmlString(html, out parsed))
            {
                return parsed;
            }
            return Color.white;
        }
    }
}
