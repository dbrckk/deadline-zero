using System;
using System.Collections.Generic;
using UnityEngine;

namespace DeadlineZero.Data
{
    /// <summary>Weapon handling profiles ported from godot/scripts/WeaponProfiles.gd (DZWeaponProfiles).</summary>
    public static class WeaponProfiles
    {
        public static readonly Dictionary<string, WeaponProfileDef> Profiles = BuildProfiles();

        private static Dictionary<string, WeaponProfileDef> BuildProfiles()
        {
            Dictionary<string, WeaponProfileDef> profiles = new Dictionary<string, WeaponProfileDef>(StringComparer.Ordinal);

            // Live barrel flash and recoil signature; no additional particles/lights.
            profiles["vanguard"] = new WeaponProfileDef
            {
                Id = "vanguard",
                MuzzleColor = new Color(1f, 0.74f, 0.18f),
                MuzzleSize = 1.00f,
                RecoilKick = 0.085f,
                RecoilRecover = 0.075f,
                FlashDuration = 0.055f,
                Tint = new Color(0.18f, 0.90f, 1f),
                DamageMultiplier = 1f,
                ProjectileSpeedMultiplier = 1f,
                FireIntervalMultiplier = 1f,
                ProjectileScale = 1f,
                TrailLength = 0.72f,
                ImpactWeight = 1.06f
            };

            // Live barrel flash and recoil signature; no additional particles/lights.
            profiles["scatter"] = new WeaponProfileDef
            {
                Id = "scatter",
                MuzzleColor = new Color(1f, 0.50f, 0.12f),
                MuzzleSize = 1.38f,
                RecoilKick = 0.145f,
                RecoilRecover = 0.110f,
                FlashDuration = 0.070f,
                Tint = new Color(1f, 0.56f, 0.18f),
                DamageMultiplier = 0.82f,
                ProjectileSpeedMultiplier = 1f,
                FireIntervalMultiplier = 1f,
                MultishotAdd = 2f,
                MultishotCap = 5f,
                SpreadMin = 11f,
                ProjectileScale = 1.16f,
                TrailLength = 0.42f,
                ImpactWeight = 1.24f
            };

            // Live barrel flash and recoil signature; no additional particles/lights.
            profiles["rail"] = new WeaponProfileDef
            {
                Id = "rail",
                MuzzleColor = new Color(0.76f, 0.57f, 1f),
                MuzzleSize = 0.86f,
                RecoilKick = 0.160f,
                RecoilRecover = 0.145f,
                FlashDuration = 0.050f,
                Tint = new Color(0.72f, 0.58f, 1f),
                DamageMultiplier = 1.50f,
                ProjectileSpeedMultiplier = 1.40f,
                FireIntervalMultiplier = 1.22f,
                FireIntervalCap = 0.80f,
                MultishotSet = 1f,
                SpreadSet = 3f,
                ProjectileScale = 0.78f,
                TrailLength = 1.55f,
                ImpactWeight = 1.42f
            };

            // Live barrel flash and recoil signature; no additional particles/lights.
            profiles["inferno"] = new WeaponProfileDef
            {
                Id = "inferno",
                MuzzleColor = new Color(1f, 0.27f, 0.055f),
                MuzzleSize = 1.22f,
                RecoilKick = 0.110f,
                RecoilRecover = 0.095f,
                FlashDuration = 0.065f,
                Tint = new Color(1f, 0.24f, 0.035f),
                DamageMultiplier = 1.20f,
                ProjectileSpeedMultiplier = 1f,
                FireIntervalMultiplier = 1.08f,
                FireIntervalCap = 0.80f,
                ProjectileScale = 1.10f,
                TrailLength = 0.92f,
                ImpactWeight = 1.30f
            };

            // Live barrel flash and recoil signature; no additional particles/lights.
            profiles["cryo"] = new WeaponProfileDef
            {
                Id = "cryo",
                MuzzleColor = new Color(0.38f, 0.89f, 1f),
                MuzzleSize = 1.02f,
                RecoilKick = 0.072f,
                RecoilRecover = 0.070f,
                FlashDuration = 0.052f,
                Tint = new Color(0.30f, 0.90f, 1f),
                DamageMultiplier = 0.95f,
                ProjectileSpeedMultiplier = 1.12f,
                FireIntervalMultiplier = 0.90f,
                FireIntervalFloor = 0.09f,
                ProjectileScale = 1.08f,
                TrailLength = 1.00f,
                ImpactWeight = 1.30f
            };

            // Live barrel flash and recoil signature; no additional particles/lights.
            profiles["arc"] = new WeaponProfileDef
            {
                Id = "arc",
                MuzzleColor = new Color(0.69f, 0.44f, 1f),
                MuzzleSize = 0.96f,
                RecoilKick = 0.087f,
                RecoilRecover = 0.072f,
                FlashDuration = 0.047f,
                Tint = new Color(0.64f, 0.42f, 1f),
                DamageMultiplier = 0.90f,
                ProjectileSpeedMultiplier = 1f,
                FireIntervalMultiplier = 0.92f,
                FireIntervalFloor = 0.09f,
                MultishotAdd = 1f,
                MultishotCap = 5f,
                SpreadMax = 4f,
                ProjectileScale = 0.92f,
                TrailLength = 1.10f,
                ImpactWeight = 1.28f
            };

            return profiles;
        }

        public static Dictionary<string, WeaponProfileDef> PROFILES
        {
            get { return Profiles; }
        }

        public static WeaponProfileDef Profile(string id)
        {
            string key = (id != null && Profiles.ContainsKey(id)) ? id : "vanguard";
            return Profiles[key].Clone();
        }
    }
}
