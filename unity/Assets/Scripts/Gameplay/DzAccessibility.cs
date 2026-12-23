using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Port of godot/scripts/Accessibility.gd (DZAccessibility).
    /// Colorblind-safe palette overrides for telegraphs, hazards and hostile bolts.
    /// </summary>
    public static class DzAccessibility
    {
        public static bool ColorblindSafe { get; set; }

        public static Color DangerPrimary()
        {
            return ColorblindSafe
                ? new Color(1.0f, 0.62f, 0.08f)
                : new Color(1.0f, 0.22f, 0.025f);
        }

        public static Color DangerHot()
        {
            return ColorblindSafe
                ? new Color(0.78f, 0.94f, 1.0f)
                : new Color(1.0f, 0.075f, 0.006f);
        }

        public static Color DangerAlbedoAlpha(float targetAlpha)
        {
            Color baseColor = DangerPrimary();
            return new Color(baseColor.r, baseColor.g, baseColor.b, targetAlpha);
        }

        public static Color HazardAccent(Color fallback)
        {
            return ColorblindSafe
                ? new Color(1.0f, 0.66f, 0.10f)
                : fallback;
        }

        public static Color HostileBoltColor()
        {
            // Hostile bolts use hot orange so they never read as friendly cyan player fire.
            return ColorblindSafe
                ? new Color(1.0f, 0.82f, 0.24f)
                : new Color(1.0f, 0.30f, 0.08f);
        }
    }
}
