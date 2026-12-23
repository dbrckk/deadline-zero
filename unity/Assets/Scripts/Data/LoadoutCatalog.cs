using System;
using System.Collections.Generic;
using DeadlineZero.Core;
using UnityEngine;

namespace DeadlineZero.Data
{
    /// <summary>Hero and weapon catalog ported from godot/scripts/LoadoutCatalog.gd (DZLoadoutCatalog).</summary>
    public static class LoadoutCatalog
    {
        public const int MAX_LEVEL = 5;

        public static readonly string[] HeroOrder =
        {
            "rook",
            "vesper",
            "anvil",
            "wraith"
        };

        public static readonly string[] WeaponOrder =
        {
            "vanguard",
            "scatter",
            "rail",
            "inferno",
            "cryo",
            "arc"
        };

        public static readonly Dictionary<string, HeroDef> Heroes = BuildHeroes();
        public static readonly Dictionary<string, WeaponDef> Weapons = BuildWeapons();

        private static Dictionary<string, HeroDef> BuildHeroes()
        {
            Dictionary<string, HeroDef> heroes = new Dictionary<string, HeroDef>(StringComparer.Ordinal);

            heroes["rook"] = new HeroDef
            {
                Id = "rook",
                Title = "ROOK",
                MaxHealth = 110f,
                MoveSpeed = 6.2f,
                UnlockCost = 0,
                Accent = new Color(0.18f, 0.90f, 1f),
                DamageMult = 1f,
                FireIntervalMult = 1f,
                Trait = "FIELD STANDARD",
                Mastery = new MasteryDef
                {
                    Title = "FIELD COMMAND",
                    Detail = "+10% fire rate, +20 max health",
                    Bonus = new Dictionary<string, float>(StringComparer.Ordinal)
                    {
                        { "fire_interval_mult", 0.90f },
                        { "max_health_add", 20f }
                    }
                }
            };

            heroes["vesper"] = new HeroDef
            {
                Id = "vesper",
                Title = "VESPER",
                MaxHealth = 90f,
                MoveSpeed = 6.6f,
                UnlockCost = 180,
                Accent = new Color(1f, 0.62f, 0.18f),
                DamageMult = 1f,
                FireIntervalMult = 0.94f,
                Trait = "FAST TRIGGER // +6% FIRE RATE",
                Mastery = new MasteryDef
                {
                    Title = "OVERCLOCKED TRIGGER",
                    Detail = "+8% fire rate, +12% projectile speed",
                    Bonus = new Dictionary<string, float>(StringComparer.Ordinal)
                    {
                        { "fire_interval_mult", 0.92f },
                        { "projectile_speed_mult", 1.12f }
                    }
                }
            };

            heroes["anvil"] = new HeroDef
            {
                Id = "anvil",
                Title = "ANVIL",
                MaxHealth = 135f,
                MoveSpeed = 5.7f,
                UnlockCost = 260,
                Accent = new Color(0.92f, 0.42f, 0.20f),
                DamageMult = 1.12f,
                FireIntervalMult = 1f,
                Trait = "HEAVY ROUNDS // +12% DAMAGE",
                Mastery = new MasteryDef
                {
                    Title = "SIEGE PLATFORM",
                    Detail = "+14% damage, +15 max health",
                    Bonus = new Dictionary<string, float>(StringComparer.Ordinal)
                    {
                        { "damage_mult", 1.14f },
                        { "max_health_add", 15f }
                    }
                }
            };

            heroes["wraith"] = new HeroDef
            {
                Id = "wraith",
                Title = "WRAITH",
                MaxHealth = 78f,
                MoveSpeed = 7f,
                UnlockCost = 340,
                Accent = new Color(0.40f, 1f, 0.56f),
                DamageMult = 1f,
                FireIntervalMult = 0.90f,
                Trait = "QUICK DRAW // +10% FIRE RATE",
                Mastery = new MasteryDef
                {
                    Title = "PHANTOM STEP",
                    Detail = "Dash cooldown -25%, move speed +8%",
                    Bonus = new Dictionary<string, float>(StringComparer.Ordinal)
                    {
                        { "dash_cooldown_mult", 0.75f },
                        { "move_speed_mult", 1.08f }
                    }
                }
            };

            return heroes;
        }

        private static Dictionary<string, WeaponDef> BuildWeapons()
        {
            Dictionary<string, WeaponDef> weapons = new Dictionary<string, WeaponDef>(StringComparer.Ordinal);

            weapons["vanguard"] = new WeaponDef
            {
                Id = "vanguard",
                Title = "VANGUARD",
                Profile = "vanguard",
                Affinity = "OFFENSE",
                UnlockCost = 0,
                Mastery = new MasteryDef
                {
                    Title = "VANGUARD APEX",
                    Detail = "Piercing shots +1",
                    Bonus = new Dictionary<string, float>(StringComparer.Ordinal)
                    {
                        { "pierce_add", 1f }
                    }
                }
            };

            weapons["scatter"] = new WeaponDef
            {
                Id = "scatter",
                Title = "SCATTER",
                Profile = "scatter",
                Affinity = "BARRAGE",
                UnlockCost = 100,
                Mastery = new MasteryDef
                {
                    Title = "SCATTER STORM",
                    Detail = "One extra pellet",
                    Bonus = new Dictionary<string, float>(StringComparer.Ordinal)
                    {
                        { "multishot_add", 1f }
                    }
                }
            };

            weapons["rail"] = new WeaponDef
            {
                Id = "rail",
                Title = "RAIL",
                Profile = "rail",
                Affinity = "PRECISION",
                UnlockCost = 160,
                Mastery = new MasteryDef
                {
                    Title = "RAIL LANCE",
                    Detail = "Pierce +1, projectile speed +10%",
                    Bonus = new Dictionary<string, float>(StringComparer.Ordinal)
                    {
                        { "pierce_add", 1f },
                        { "projectile_speed_mult", 1.10f }
                    }
                }
            };

            weapons["inferno"] = new WeaponDef
            {
                Id = "inferno",
                Title = "INFERNO",
                Profile = "inferno",
                Affinity = "ELEMENTAL",
                UnlockCost = 220,
                Mastery = new MasteryDef
                {
                    Title = "INFERNO CORE",
                    Detail = "Burn +8%, blast radius +30 cm",
                    Bonus = new Dictionary<string, float>(StringComparer.Ordinal)
                    {
                        { "burn_add", 0.08f },
                        { "splash_radius_add", 0.30f }
                    }
                }
            };

            weapons["cryo"] = new WeaponDef
            {
                Id = "cryo",
                Title = "CRYO",
                Profile = "cryo",
                Affinity = "ELEMENTAL",
                UnlockCost = 220,
                Mastery = new MasteryDef
                {
                    Title = "CRYO SHATTER",
                    Detail = "Slow +8%, freeze +0.4 s",
                    Bonus = new Dictionary<string, float>(StringComparer.Ordinal)
                    {
                        { "slow_add", 0.08f },
                        { "slow_duration_add", 0.4f }
                    }
                }
            };

            weapons["arc"] = new WeaponDef
            {
                Id = "arc",
                Title = "ARC",
                Profile = "arc",
                Affinity = "ELEMENTAL",
                UnlockCost = 280,
                Mastery = new MasteryDef
                {
                    Title = "ARC TEMPEST",
                    Detail = "Chain +1, damage +8%",
                    Bonus = new Dictionary<string, float>(StringComparer.Ordinal)
                    {
                        { "chain_add", 1f },
                        { "damage_mult", 1.08f }
                    }
                }
            };

            return weapons;
        }

        public static string[] HeroIds()
        {
            return (string[])HeroOrder.Clone();
        }

        public static string[] WeaponIds()
        {
            return (string[])WeaponOrder.Clone();
        }

        public static bool HasHero(string id)
        {
            return id != null && Heroes.ContainsKey(id);
        }

        public static bool HasWeapon(string id)
        {
            return id != null && Weapons.ContainsKey(id);
        }

        public static HeroDef Hero(string id)
        {
            string key = HasHero(id) ? id : "rook";
            HeroDef data = Heroes[key].Clone();
            data.Title = DzLocale.T(data.Title);
            data.Trait = DzLocale.T(data.Trait);
            if (data.Mastery != null)
            {
                data.Mastery.Title = DzLocale.T(data.Mastery.Title);
                data.Mastery.Detail = DzLocale.T(data.Mastery.Detail);
            }
            return data;
        }

        public static WeaponDef Weapon(string id)
        {
            string key = HasWeapon(id) ? id : "vanguard";
            WeaponDef data = Weapons[key].Clone();
            data.Title = DzLocale.T(data.Title);
            data.Affinity = DzLocale.T(data.Affinity);
            if (data.Mastery != null)
            {
                data.Mastery.Title = DzLocale.T(data.Mastery.Title);
                data.Mastery.Detail = DzLocale.T(data.Mastery.Detail);
            }
            return data;
        }
    }
}
