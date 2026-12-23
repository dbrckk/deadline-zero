using System;
using System.Collections.Generic;
using DeadlineZero.Data;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Upgrade offer runtime ported from UpgradeCatalog.gd + Main.gd upgrade offer flow:
    /// 21 standard upgrades + 3 evolutions (catalog total 24), weighted 3-choice rolls,
    /// stacking limits, evolution requirements and effective mods applied to player/weapon.
    /// Reroll token ownership stays in RunSession (one token per run).
    /// </summary>
    public class UpgradeRuntime
    {
        public const int OFFER_COUNT = 3;
        public const int ROLL_ATTEMPTS = 4;
        public const string BOOSTED_SUFFIX = " • BOOSTED";

        public static readonly int StandardUpgradeCount;
        public static readonly int EvolutionCount;
        public static readonly int TotalUpgradeCount;

        public PlayerController Player { get; set; }

        /// <summary>Deterministic RNG injected by GameRoot/RunSession for reproducible rolls.</summary>
        public System.Random Rng { get; set; }

        /// <summary>Raised after a catalog upgrade has been applied to the player/weapon.</summary>
        public event Action<string, bool> UpgradeApplied;

        static UpgradeRuntime()
        {
            int standard = 0;
            int evolutions = 0;
            foreach (KeyValuePair<string, UpgradeDef> pair in UpgradeCatalog.UPGRADES)
            {
                if (pair.Value.IsEvolution)
                {
                    evolutions++;
                }
                else
                {
                    standard++;
                }
            }
            StandardUpgradeCount = standard;
            EvolutionCount = evolutions;
            TotalUpgradeCount = standard + evolutions;
        }

        public UpgradeRuntime(PlayerController player = null, System.Random rng = null)
        {
            Player = player;
            Rng = rng ?? new System.Random();
        }

        /// <summary>Rolls 3 unique upgrade ids (avoids repeating <paramref name="previousIds"/> up to 4 tries).</summary>
        public List<string> RollIds(int level, int count = OFFER_COUNT, IList<string> previousIds = null)
        {
            List<string> chosen = new List<string>();
            IDictionary<string, int> stacks = StacksOf(Player);
            string affinity = AffinityOf(Player);
            for (int attempt = 0; attempt < ROLL_ATTEMPTS; attempt++)
            {
                chosen = UpgradeCatalog.RollChoices(level, Random01, stacks, affinity, count);
                if (previousIds == null || previousIds.Count == 0 || !SameSequence(chosen, previousIds) || attempt == ROLL_ATTEMPTS - 1)
                {
                    break;
                }
            }
            return chosen;
        }

        /// <summary>Rolls presentation objects for the HUD upgrade panel (boosted family suffix included).</summary>
        public List<UpgradePresentation> RollChoices(int level, int count = OFFER_COUNT, IList<string> previousIds = null)
        {
            List<string> ids = RollIds(level, count, previousIds);
            return Presentations(ids);
        }

        /// <summary>Main._populate_upgrade_offer: converts ids into presentation dictionaries.</summary>
        public List<UpgradePresentation> Presentations(IList<string> ids)
        {
            List<UpgradePresentation> result = new List<UpgradePresentation>();
            string affinity = AffinityOf(Player);
            for (int i = 0; i < ids.Count; i++)
            {
                UpgradePresentation item = Presentation(ids[i], affinity);
                if (item != null)
                {
                    result.Add(item);
                }
            }
            return result;
        }

        /// <summary>UpgradeCatalog.Presentation with the HUD "BOOSTED" family suffix applied.</summary>
        public UpgradePresentation Presentation(string id, string affinity = null)
        {
            UpgradePresentation item = UpgradeCatalog.Presentation(id, affinity ?? AffinityOf(Player));
            if (item != null && item.Boosted)
            {
                item.Family = item.Family + BOOSTED_SUFFIX;
            }
            return item;
        }

        /// <summary>Applies a catalog upgrade through PlayerController (stacks stay on the player).</summary>
        public bool ApplyUpgrade(string id)
        {
            return ApplyUpgrade(Player, id);
        }

        public bool ApplyUpgrade(PlayerController player, string id)
        {
            if (player == null || string.IsNullOrEmpty(id) || !player.CanApplyUpgrade(id))
            {
                return false;
            }
            if (!player.ApplyUpgrade(id))
            {
                return false;
            }
            Action<string, bool> handler = UpgradeApplied;
            if (handler != null)
            {
                handler(id, UpgradeCatalog.IsEvolution(id));
            }
            return true;
        }

        public bool CanApply(string id)
        {
            return CanApply(Player, id);
        }

        public bool CanApply(PlayerController player, string id)
        {
            return player != null && !string.IsNullOrEmpty(id) && player.CanApplyUpgrade(id);
        }

        public int StackCount(string id)
        {
            return StackCount(Player, id);
        }

        public int StackCount(PlayerController player, string id)
        {
            if (player == null || player.UpgradeStacks == null || id == null)
            {
                return 0;
            }
            int value;
            return player.UpgradeStacks.TryGetValue(id, out value) ? value : 0;
        }

        public static int MaxStacks(string id)
        {
            UpgradeDef entry = UpgradeCatalog.Entry(id);
            return entry != null ? entry.MaxStacks : 0;
        }

        public static bool IsEvolution(string id)
        {
            return UpgradeCatalog.IsEvolution(id);
        }

        /// <summary>True once the evolution's required upgrades are maxed (multishot 2 + pierce 3, etc.).</summary>
        public bool EvolutionReady(string id)
        {
            return EvolutionReady(Player, id);
        }

        public bool EvolutionReady(PlayerController player, string id)
        {
            if (player == null || !UpgradeCatalog.IsEvolution(id))
            {
                return false;
            }
            return UpgradeCatalog.RequirementsMet(id, player.UpgradeStacks);
        }

        public Dictionary<string, float> EffectiveMods(string id)
        {
            return UpgradeCatalog.EffectiveMods(id, AffinityOf(Player));
        }

        /// <summary>All evolution ids currently eligible for this player (up to 3).</summary>
        public List<string> EligibleEvolutions(PlayerController player)
        {
            List<string> result = new List<string>();
            if (player == null)
            {
                return result;
            }
            foreach (KeyValuePair<string, UpgradeDef> pair in UpgradeCatalog.UPGRADES)
            {
                if (!pair.Value.IsEvolution)
                {
                    continue;
                }
                int owned = StackCount(player, pair.Key);
                if (owned >= pair.Value.MaxStacks)
                {
                    continue;
                }
                if (UpgradeCatalog.RequirementsMet(pair.Key, player.UpgradeStacks))
                {
                    result.Add(pair.Key);
                }
            }
            return result;
        }

        public float Random01()
        {
            if (Rng == null)
            {
                Rng = new System.Random();
            }
            return (float)Rng.NextDouble();
        }

        private static IDictionary<string, int> StacksOf(PlayerController player)
        {
            return player != null ? (IDictionary<string, int>)player.UpgradeStacks : null;
        }

        private static string AffinityOf(PlayerController player)
        {
            return player != null ? player.WeaponAffinity : "";
        }

        private static bool SameSequence(IList<string> a, IList<string> b)
        {
            if (a == null || b == null || a.Count != b.Count)
            {
                return false;
            }
            for (int i = 0; i < a.Count; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
