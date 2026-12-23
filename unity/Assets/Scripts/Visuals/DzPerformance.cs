namespace DeadlineZero.Visuals
{
    /// <summary>
    /// Port of godot/scripts/Performance.gd (DZPerformance).
    /// Global runtime quality flags: manual low-effects mode OR adaptive auto low-effects.
    /// </summary>
    public static class DzPerformance
    {
        public static bool LowEffects { get; set; }
        public static bool AutoLowEffects { get; set; }

        public static bool EffectsReduced()
        {
            return LowEffects || AutoLowEffects;
        }
    }
}
