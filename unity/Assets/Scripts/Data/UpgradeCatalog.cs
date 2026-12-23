using System;
using System.Collections.Generic;
using DeadlineZero.Core;

namespace DeadlineZero.Data
{
    /// <summary>Combat upgrade catalog ported from godot/scripts/UpgradeCatalog.gd (DZUpgradeCatalog).</summary>
    public static class UpgradeCatalog
    {
        public static readonly Dictionary<string, float> RARITY_WEIGHT = new Dictionary<string, float>(StringComparer.Ordinal)
        {
            { "common", 100f },
            { "rare", 42f },
            { "epic", 14f }
        };

        public static readonly Dictionary<string, UpgradeDef> UPGRADES = BuildUpgrades();

        public static Dictionary<string, UpgradeDef> Upgrades
        {
            get { return UPGRADES; }
        }

        private static UpgradeDef Make(
            string id, string title, string detail, string family, string rarity, int maxStacks,
            Dictionary<string, float> mods, string kind = "", Dictionary<string, int> requires = null)
        {
            return new UpgradeDef
            {
                Id = id,
                Title = title,
                Detail = detail,
                Family = family,
                Rarity = rarity,
                MaxStacks = maxStacks,
                Mods = mods ?? new Dictionary<string, float>(StringComparer.Ordinal),
                Kind = kind ?? "",
                Requires = requires ?? new Dictionary<string, int>(StringComparer.Ordinal)
            };
        }

        private static Dictionary<string, float> Mods(params object[] pairs)
        {
            Dictionary<string, float> mods = new Dictionary<string, float>(StringComparer.Ordinal);
            for (int i = 0; i + 1 < pairs.Length; i += 2)
            {
                mods[(string)pairs[i]] = Convert.ToSingle(pairs[i + 1]);
            }
            return mods;
        }

        private static Dictionary<string, int> Reqs(params object[] pairs)
        {
            Dictionary<string, int> requires = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i + 1 < pairs.Length; i += 2)
            {
                requires[(string)pairs[i]] = Convert.ToInt32(pairs[i + 1]);
            }
            return requires;
        }

        private static Dictionary<string, UpgradeDef> BuildUpgrades()
        {
            Dictionary<string, UpgradeDef> upgrades = new Dictionary<string, UpgradeDef>(StringComparer.Ordinal);

            upgrades["damage"] = Make(
                "damage", "HEAVY ROUNDS", "Damage +18%", "OFFENSE",
                "common", 5, Mods("damage_mult", 1.18f));
            upgrades["rate"] = Make(
                "rate", "RAPID FIRE", "Fire rate +12%", "CADENCE",
                "common", 5, Mods("fire_interval_mult", 0.88f));
            upgrades["multishot"] = Make(
                "multishot", "SPLIT BARREL", "+1 projectile", "BARRAGE",
                "rare", 2, Mods("multishot_add", 1));
            upgrades["pierce"] = Make(
                "pierce", "AP ROUNDS", "+1 pierced enemy", "BARRAGE",
                "rare", 3, Mods("pierce_add", 1));
            upgrades["incendiary"] = Make(
                "incendiary", "INCENDIARY", "Hits burn for 12% damage/s", "ELEMENTAL",
                "rare", 2, Mods("burn_add", 0.12f));
            upgrades["cryo"] = Make(
                "cryo", "CRYO COATING", "Hits slow enemies", "ELEMENTAL",
                "rare", 2, Mods("slow_add", 0.15f, "slow_duration_add", 0.4f));
            upgrades["chain"] = Make(
                "chain", "ARC CONDUIT", "+1 chained target", "ELEMENTAL",
                "epic", 2, Mods("chain_add", 1));
            upgrades["splash"] = Make(
                "splash", "FRAG ROUNDS", "Hits deal 20% splash damage", "BARRAGE",
                "epic", 2, Mods("splash_radius_add", 0.75f, "splash_ratio_add", 0.20f));
            upgrades["crit"] = Make(
                "crit", "WEAK POINT", "+6% critical chance", "PRECISION",
                "common", 4, Mods("crit_add", 0.06f));
            upgrades["giant"] = Make(
                "giant", "GIANT SLAYER", "+20% damage to elites and bosses", "OFFENSE",
                "rare", 2, Mods("giant_add", 0.20f));
            upgrades["vitality"] = Make(
                "vitality", "PLATE CARRIER", "+25 max HP and heal 25", "SURVIVAL",
                "common", 4, Mods("max_health_add", 25f));
            upgrades["fleet"] = Make(
                "fleet", "LIGHT BOOTS", "+8% move speed", "MOBILITY",
                "common", 3, Mods("move_mult", 1.08f));
            upgrades["armor"] = Make(
                "armor", "HARDENED PLATING", "Take 8% less damage", "SURVIVAL",
                "rare", 3, Mods("damage_taken_mult", 0.92f));
            upgrades["regen"] = Make(
                "regen", "NANO REPAIR", "Regenerate 1.5 HP/s", "SURVIVAL",
                "rare", 3, Mods("regen_per_second_add", 1.5f));
            upgrades["xp_gain"] = Make(
                "xp_gain", "DATA FILTER", "XP gain +15%", "UTILITY",
                "common", 3, Mods("xp_gain_mult", 1.15f));
            upgrades["magnet"] = Make(
                "magnet", "SALVAGE MAGNET", "Pickup range +25%", "UTILITY",
                "common", 3, Mods("xp_magnet_mult", 1.25f));
            upgrades["dash_servo"] = Make(
                "dash_servo", "SERVO SPRINT", "Dash cooldown -15%", "MOBILITY",
                "common", 3, Mods("dash_cooldown_mult", 0.85f));
            upgrades["siphon"] = Make(
                "siphon", "SALVAGE SIPHON", "Heal 1 HP per kill", "SURVIVAL",
                "rare", 3, Mods("heal_on_kill_add", 1f));
            upgrades["field_medic"] = Make(
                "field_medic", "TRAUMA KIT", "Medkits heal +30%", "UTILITY",
                "rare", 2, Mods("medkit_heal_mult", 1.30f));
            upgrades["shock_dash"] = Make(
                "shock_dash", "SHOCKWAVE DRIVE", "Dash ends in a stunning blast", "MOBILITY",
                "epic", 2, Mods("dash_shock_damage_add", 16f, "dash_shock_stun_add", 0.55f));
            upgrades["second_wind"] = Make(
                "second_wind", "SECOND WIND", "Survive one lethal hit: restore 38% HP and stun enemies nearby", "SURVIVAL",
                "epic", 1, Mods("revive_charges_add", 1));
            upgrades["storm_cyclone"] = Make(
                "storm_cyclone", "CYCLONE BREACH",
                "EVOLUTION // AP Rounds + Split Barrel maxed: +2 pierce, +30% damage, +15% projectile speed",
                "EVOLUTION", "epic", 1,
                Mods("damage_mult", 1.30f, "pierce_add", 2, "projectile_speed_mult", 1.15f),
                "evolution", Reqs("multishot", 2, "pierce", 3));
            upgrades["absolute_zero"] = Make(
                "absolute_zero", "ABSOLUTE ZERO",
                "EVOLUTION // Incendiary + Cryo maxed: burning frost bursts, stronger slow and splash",
                "EVOLUTION", "epic", 1,
                Mods("burn_add", 0.20f, "slow_add", 0.10f, "slow_duration_add", 0.6f,
                    "splash_ratio_add", 0.15f, "splash_radius_add", 0.4f),
                "evolution", Reqs("incendiary", 2, "cryo", 2));
            upgrades["arc_breaker"] = Make(
                "arc_breaker", "ARC BREAKER",
                "EVOLUTION // Shockwave Drive + Servo Sprint maxed: dash blast hits harder and recharges faster",
                "EVOLUTION", "epic", 1,
                Mods("dash_shock_damage_add", 24f, "dash_shock_stun_add", 0.4f, "dash_cooldown_mult", 0.80f),
                "evolution", Reqs("shock_dash", 2, "dash_servo", 3));

            return upgrades;
        }

        public static bool HasUpgrade(string id)
        {
            return id != null && UPGRADES.ContainsKey(id);
        }

        public static UpgradeDef Entry(string id)
        {
            UpgradeDef data;
            if (id == null || !UPGRADES.TryGetValue(id, out data))
            {
                return null;
            }
            return data.Clone();
        }

        public static Dictionary<string, float> EffectiveMods(string id, string affinity)
        {
            Dictionary<string, float> result = new Dictionary<string, float>(StringComparer.Ordinal);
            UpgradeDef data;
            if (id == null || !UPGRADES.TryGetValue(id, out data))
            {
                return result;
            }
            foreach (KeyValuePair<string, float> pair in data.Mods)
            {
                result[pair.Key] = pair.Value;
            }
            if (string.IsNullOrEmpty(affinity) || data.Family != affinity)
            {
                return result;
            }
            List<string> keys = new List<string>(result.Keys);
            for (int i = 0; i < keys.Count; i++)
            {
                string key = keys[i];
                if (key == "pierce_add" || key == "multishot_add" || key == "chain_add")
                {
                    continue;
                }
                float value = result[key];
                if (key == "fire_interval_mult")
                {
                    result[key] = 1.0f - (1.0f - value) * 1.25f;
                }
                else if (key.EndsWith("_mult", StringComparison.Ordinal))
                {
                    result[key] = 1.0f + (value - 1.0f) * 1.25f;
                }
                else
                {
                    result[key] = value * 1.25f;
                }
            }
            return result;
        }

        public static UpgradePresentation Presentation(string id, string affinity)
        {
            UpgradeDef data = Entry(id);
            if (data == null)
            {
                return null;
            }
            UpgradePresentation presentation = new UpgradePresentation();
            presentation.Id = id;
            presentation.Title = DzLocale.T(data.Title);
            presentation.Detail = DzLocale.T(data.Detail);
            presentation.Family = DzLocale.T(data.Family);
            presentation.Rarity = data.Rarity;
            presentation.MaxStacks = data.MaxStacks;
            presentation.Mods = data.Mods;
            presentation.Kind = data.Kind;
            presentation.Requires = data.Requires;
            presentation.Boosted = !string.IsNullOrEmpty(affinity) && data.Family == affinity;
            presentation.Evolution = IsEvolution(id);
            return presentation;
        }

        public static bool IsEvolution(string id)
        {
            UpgradeDef data;
            if (id == null || !UPGRADES.TryGetValue(id, out data))
            {
                return false;
            }
            return data.Kind == "evolution";
        }

        public static bool RequirementsMet(string id, IDictionary<string, int> stacks)
        {
            UpgradeDef data;
            if (id == null || !UPGRADES.TryGetValue(id, out data))
            {
                return true;
            }
            foreach (KeyValuePair<string, int> requirement in data.Requires)
            {
                int have = 0;
                if (stacks != null && stacks.ContainsKey(requirement.Key))
                {
                    have = stacks[requirement.Key];
                }
                if (have < requirement.Value)
                {
                    return false;
                }
            }
            return true;
        }

        public static List<string> RollChoices(
            int level,
            System.Random rng,
            IDictionary<string, int> stacks,
            string affinity,
            int count = 3)
        {
            if (rng == null)
            {
                rng = new System.Random();
            }
            return RollChoices(level, (System.Func<float>)(() => (float)rng.NextDouble()), stacks, affinity, count);
        }

        public static List<string> RollChoices(
            int level,
            System.Func<float> random01,
            IDictionary<string, int> stacks,
            string affinity,
            int count = 3)
        {
            if (random01 == null)
            {
                System.Random fallbackRng = new System.Random();
                random01 = () => (float)fallbackRng.NextDouble();
            }
            List<string> ids = new List<string>();
            List<float> weights = new List<float>();
            foreach (KeyValuePair<string, UpgradeDef> pair in UPGRADES)
            {
                string id = pair.Key;
                UpgradeDef data = pair.Value;
                int owned = 0;
                if (stacks != null && stacks.ContainsKey(id))
                {
                    owned = stacks[id];
                }
                if (owned >= data.MaxStacks)
                {
                    continue;
                }
                if (IsEvolution(id))
                {
                    if (!RequirementsMet(id, stacks))
                    {
                        continue;
                    }
                    ids.Add(id);
                    weights.Add(10000f);
                    continue;
                }
                string rarity = data.Rarity;
                float weight = RARITY_WEIGHT[rarity];
                if (level >= 6)
                {
                    weight *= rarity == "rare" ? 1.3f : (rarity == "epic" ? 1.6f : 1.0f);
                }
                if (!string.IsNullOrEmpty(affinity) && data.Family == affinity)
                {
                    weight *= 1.25f;
                }
                ids.Add(id);
                weights.Add(weight);
            }

            List<string> chosen = new List<string>();
            while (chosen.Count < count && ids.Count > 0)
            {
                float total = 0f;
                for (int i = 0; i < weights.Count; i++)
                {
                    total += weights[i];
                }
                float roll = random01() * total;
                float cursor = 0f;
                for (int i = 0; i < ids.Count; i++)
                {
                    cursor += weights[i];
                    if (roll <= cursor)
                    {
                        chosen.Add(ids[i]);
                        ids.RemoveAt(i);
                        weights.RemoveAt(i);
                        break;
                    }
                }
            }
            return chosen;
        }
    }
}
