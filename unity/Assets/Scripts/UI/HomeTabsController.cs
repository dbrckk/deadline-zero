using System;
using System.Collections.Generic;
using DeadlineZero.Core;
using DeadlineZero.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeadlineZero.UI
{
    /// <summary>References to the camp settings overlay built by HomeTabsController.</summary>
    public sealed class HomeSettingsView
    {
        public RectTransform Root;
        public RectTransform Panel;
        public TextMeshProUGUI TitleLabel;
        public DzButton LanguageButton;
        public DzButton CloseButton;
        public readonly Dictionary<string, Slider> Sliders = new Dictionary<string, Slider>(StringComparer.Ordinal);
        public readonly Dictionary<string, Toggle> Toggles = new Dictionary<string, Toggle>(StringComparer.Ordinal);
        public readonly Dictionary<string, TextMeshProUGUI> Labels = new Dictionary<string, TextMeshProUGUI>(StringComparer.Ordinal);

        public void SetVisible(bool visible)
        {
            if (Root != null)
            {
                Root.gameObject.SetActive(visible);
            }
        }
    }

    /// <summary>
    /// Tab bar, tab card layouts (stages/heroes/weapons/codex/workshop/medals) and the settings overlay.
    /// Ported 1:1 from godot/scripts/Home.gd content builders.
    /// </summary>
    public static class HomeTabsController
    {
        public static readonly string[] TAB_IDS =
        {
            "stages", "heroes", "weapons", "codex", "workshop", "medals"
        };

        public static readonly string[] TAB_KEYS =
        {
            "STAGES", "SURVIVORS", "WEAPONS", "CODEX", "WORKSHOP", "MEDALS"
        };

        private const float CardListWidth = 680f;

        private static float HeadingHeight
        {
            get { return UiFactory.LargeText ? 62f : 52f; }
        }

        public static bool IsValidTab(string tabId)
        {
            return Array.IndexOf(TAB_IDS, tabId) >= 0;
        }

        public static Dictionary<string, DzButton> BuildTabBar(RectTransform tabsRow, Action<string> onSelect)
        {
            Dictionary<string, DzButton> buttons = new Dictionary<string, DzButton>(StringComparer.Ordinal);
            for (int i = 0; i < TAB_IDS.Length; i++)
            {
                string tabId = TAB_IDS[i];
                string label = DzLocale.T(TAB_KEYS[i]);
                string captured = tabId;
                DzButton button = UiFactory.CreateButton(
                    tabsRow,
                    "Tab_" + tabId,
                    label,
                    15,
                    UiFactory.TABS_HEIGHT,
                    UiFactory.AccentCyan,
                    false,
                    () =>
                    {
                        if (onSelect != null)
                        {
                            onSelect(captured);
                        }
                    },
                    6f,
                    6f);
                button.Layout.minWidth = 0f;
                button.Layout.preferredWidth = 0f;
                button.Layout.flexibleWidth = 1f;
                button.Layout.minHeight = UiFactory.TABS_HEIGHT;
                button.Layout.preferredHeight = UiFactory.TABS_HEIGHT;
                button.Layout.flexibleHeight = 0f;
                buttons[tabId] = button;
            }
            return buttons;
        }

        /// <summary>Rebuilds card content for the active tab and returns the total preferred content height.</summary>
        public static float BuildCards(RectTransform cardList, string tabId, SaveProfileData profile, HomeScreenActions actions)
        {
            if (cardList == null || profile == null)
            {
                return 0f;
            }
            switch (tabId)
            {
                case "stages":
                    return BuildStageCards(cardList, profile, actions);
                case "heroes":
                    return BuildHeroCards(cardList, profile, actions);
                case "weapons":
                    return BuildWeaponCards(cardList, profile, actions);
                case "codex":
                    return BuildCodexCards(cardList, profile);
                case "workshop":
                    return BuildWorkshopCards(cardList, profile, actions);
                case "medals":
                    return BuildMilestoneCards(cardList, profile);
                default:
                    return 0f;
            }
        }

        private static void Track(ref float total, ref int count, float height)
        {
            if (count > 0)
            {
                total += UiFactory.CARD_SPACING;
            }
            total += height;
            count++;
        }

        private static RectTransform CreateHeading(
            Transform parent,
            string title,
            string subtitle,
            Color titleColor,
            Color subtitleColor,
            int titleSize,
            int subtitleSize)
        {
            RectTransform heading = UiFactory.CreateRect("Heading", parent);
            UiFactory.AddVerticalLayout(heading, 2f, TextAnchor.UpperLeft, true, false, true, true);
            UiFactory.SetLayoutElement(
                heading,
                minHeight: HeadingHeight,
                preferredHeight: HeadingHeight,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
            UiFactory.CreateLabel(heading, "Title", title, titleSize, titleColor, TextAlignmentOptions.TopLeft, false);
            UiFactory.CreateLabel(heading, "Subtitle", subtitle, subtitleSize, subtitleColor, TextAlignmentOptions.TopLeft, false);
            return heading;
        }

        private static float BuildStageCards(RectTransform cardList, SaveProfileData profile, HomeScreenActions actions)
        {
            float total = 0f;
            int count = 0;
            string[] ordered = StageCatalog.SelectableIds;
            List<string> cleared = profile.ClearedStages ?? new List<string>();
            for (int index = 0; index < ordered.Length; index++)
            {
                string stageKey = ordered[index];
                StageDef data = StageCatalog.Stage(stageKey);
                bool endless = stageKey == StageCatalog.EndlessId;
                bool unlocked = endless || StageCatalog.IsUnlocked(stageKey, cleared);
                bool selected = profile.SelectedStage == stageKey;
                string title = endless
                    ? DzLocale.FormatRaw(
                        "∞  ·  %s%s",
                        data.Title,
                        selected ? DzLocale.T("  ·  SELECTED") : "")
                    : DzLocale.FormatRaw(
                        "%02d  ·  %s%s",
                        index + 1,
                        data.Title,
                        selected ? DzLocale.T("  ·  SELECTED") : "");
                string detail;
                if (endless)
                {
                    BestRunRecord bestEntry = null;
                    if (profile.BestRuns != null)
                    {
                        profile.BestRuns.TryGetValue(stageKey, out bestEntry);
                    }
                    if (bestEntry != null)
                    {
                        int bestSeconds = Math.Max(0, RoundAway(bestEntry.TimeSec));
                        detail = DzLocale.FormatRaw(
                            "ENDLESS // BEST %02d:%02d  ·  %d KILLS\n%s",
                            bestSeconds / 60,
                            bestSeconds % 60,
                            bestEntry.Kills,
                            DzLocale.T(data.Trait));
                    }
                    else
                    {
                        detail = DzLocale.T("ENDLESS SIEGE") + "  ·  " + DzLocale.T("BOSS WAVE");
                    }
                }
                else if (!unlocked)
                {
                    string previousTitle = "";
                    if (index > 0)
                    {
                        previousTitle = StageCatalog.Stage(ordered[index - 1]).Title;
                    }
                    detail = DzLocale.Format("LOCKED  ·  CLEAR %s FIRST", previousTitle);
                }
                else if (cleared.Contains(stageKey))
                {
                    BestRunRecord bestEntry = null;
                    if (profile.BestRuns != null)
                    {
                        profile.BestRuns.TryGetValue(stageKey, out bestEntry);
                    }
                    float bestTime = bestEntry != null && bestEntry.Won ? bestEntry.TimeSec : 0f;
                    string rank = StageCatalog.ClearRank(stageKey, bestTime);
                    detail = DzLocale.Format(
                        "CLEARED  ·  RANK %s  ·  BOSS ETA %s  ·  +%d SCRAP",
                        rank,
                        TimeText(data.BossAt),
                        data.Reward);
                }
                else
                {
                    detail = DzLocale.Format(
                        "UNLOCKED  ·  BOSS ETA %s  ·  +%d SCRAP",
                        TimeText(data.BossAt),
                        data.Reward);
                }
                if (!endless && unlocked && profile.BestRuns != null)
                {
                    BestRunRecord best;
                    if (profile.BestRuns.TryGetValue(stageKey, out best) && best != null)
                    {
                        int bestSeconds = Math.Max(0, RoundAway(best.TimeSec));
                        string qualifier = best.Won ? "CLEAR" : "RUN";
                        detail += DzLocale.Format(
                            "\nBEST %s  %02d:%02d  ·  %d KILLS",
                            qualifier,
                            bestSeconds / 60,
                            bestSeconds % 60,
                            best.Kills);
                    }
                }
                Color accent = data.UiAccent;
                string captured = stageKey;
                UiFactory.CreateCardButton(
                    cardList,
                    "StageCard_" + stageKey,
                    title + "\n" + detail,
                    accent,
                    selected,
                    !unlocked,
                    96f,
                    () =>
                    {
                        if (actions != null && actions.SelectStage != null)
                        {
                            actions.SelectStage(captured);
                        }
                    });
                Track(ref total, ref count, 96f);
            }
            return total;
        }

        private static float BuildHeroCards(RectTransform cardList, SaveProfileData profile, HomeScreenActions actions)
        {
            float total = 0f;
            int count = 0;
            List<string> unlockedHeroes = profile.UnlockedHeroes ?? new List<string>();
            Dictionary<string, int> heroLevels = profile.HeroLevels ?? new Dictionary<string, int>(StringComparer.Ordinal);
            Dictionary<string, int> workshopLevels = profile.WorkshopLevels ?? new Dictionary<string, int>(StringComparer.Ordinal);
            string[] heroIds = LoadoutCatalog.HeroIds();
            for (int i = 0; i < heroIds.Length; i++)
            {
                string heroKey = heroIds[i];
                HeroDef data = LoadoutCatalog.Hero(heroKey);
                bool unlocked = unlockedHeroes.Contains(heroKey);
                bool selected = profile.SelectedHero == heroKey;
                string title = data.Title + (selected ? DzLocale.T("  ·  SELECTED") : "");
                string detail;
                if (unlocked)
                {
                    int heroLevel = GetLevel(heroLevels, heroKey);
                    string traitText = string.IsNullOrEmpty(data.Trait) ? "FIELD STANDARD" : data.Trait;
                    int platingRank = Clamp(GetLevel(workshopLevels, "plating"), 0, WorkshopCatalog.MAX_RANK);
                    float effectiveHp = data.MaxHealth * (1f + 0.08f * (float)heroLevel);
                    effectiveHp += WorkshopCatalog.PLATING_HP_PER_RANK * (float)platingRank;
                    float effectiveSpeed = data.MoveSpeed;
                    if (heroLevel >= LoadoutCatalog.MAX_LEVEL)
                    {
                        traitText += "  ·  MASTERED";
                        MasteryDef mastery = data.Mastery;
                        float healthMult = mastery != null ? mastery.BonusValue("max_health_mult", 1f) : 1f;
                        float healthAdd = mastery != null ? mastery.BonusValue("max_health_add", 0f) : 0f;
                        float speedMult = mastery != null ? mastery.BonusValue("move_speed_mult", 1f) : 1f;
                        effectiveHp *= healthMult;
                        effectiveHp += healthAdd;
                        effectiveSpeed *= speedMult;
                    }
                    detail = DzLocale.FormatRaw(
                        "LV %d  ·  HP %d  ·  SPD %.1f\n%s",
                        heroLevel,
                        RoundAway(effectiveHp),
                        effectiveSpeed,
                        traitText);
                }
                else
                {
                    detail = DzLocale.Format("LOCKED  ·  UNLOCK %d SCRAP", data.UnlockCost);
                }
                Color accent = data.Accent;
                string captured = heroKey;
                UiFactory.CreateCardButton(
                    cardList,
                    "HeroCard_" + heroKey,
                    title + "\n" + detail,
                    accent,
                    selected,
                    !unlocked,
                    96f,
                    () =>
                    {
                        if (actions != null && actions.ChooseLoadout != null)
                        {
                            actions.ChooseLoadout("hero", captured);
                        }
                    });
                Track(ref total, ref count, 96f);
            }
            return total;
        }

        private static float BuildWeaponCards(RectTransform cardList, SaveProfileData profile, HomeScreenActions actions)
        {
            float total = 0f;
            int count = 0;
            List<string> unlockedWeapons = profile.UnlockedWeapons ?? new List<string>();
            Dictionary<string, int> weaponLevels = profile.WeaponLevels ?? new Dictionary<string, int>(StringComparer.Ordinal);
            string[] weaponIds = LoadoutCatalog.WeaponIds();
            for (int i = 0; i < weaponIds.Length; i++)
            {
                string weaponKey = weaponIds[i];
                WeaponDef data = LoadoutCatalog.Weapon(weaponKey);
                bool unlocked = unlockedWeapons.Contains(weaponKey);
                bool selected = profile.SelectedWeapon == weaponKey;
                string title = data.Title + (selected ? DzLocale.T("  ·  SELECTED") : "");
                string detail;
                if (unlocked)
                {
                    int weaponLevel = GetLevel(weaponLevels, weaponKey);
                    if (weaponLevel >= LoadoutCatalog.MAX_LEVEL)
                    {
                        MasteryDef mastery = data.Mastery;
                        string masteryTitle = mastery != null && !string.IsNullOrEmpty(mastery.Title) ? mastery.Title : "MASTERED";
                        string masteryDetail = mastery != null ? mastery.Detail : "";
                        detail = DzLocale.FormatRaw(
                            "%s  ·  LV %d  ·  MASTERED\n%s // %s",
                            data.Affinity,
                            weaponLevel,
                            masteryTitle,
                            masteryDetail);
                    }
                    else
                    {
                        detail = DzLocale.FormatRaw("%s  ·  LV %d", data.Affinity, weaponLevel);
                    }
                }
                else
                {
                    detail = DzLocale.Format("LOCKED  ·  UNLOCK %d SCRAP", data.UnlockCost);
                }
                WeaponProfileDef weaponData = WeaponProfiles.Profile(data.Profile);
                Color accent = weaponData != null ? weaponData.Tint : UiFactory.AccentCyan;
                string captured = weaponKey;
                UiFactory.CreateCardButton(
                    cardList,
                    "WeaponCard_" + weaponKey,
                    title + "\n" + detail,
                    accent,
                    selected,
                    !unlocked,
                    84f,
                    () =>
                    {
                        if (actions != null && actions.ChooseLoadout != null)
                        {
                            actions.ChooseLoadout("weapon", captured);
                        }
                    });
                Track(ref total, ref count, 84f);
            }
            return total;
        }

        private static float BuildWorkshopCards(RectTransform cardList, SaveProfileData profile, HomeScreenActions actions)
        {
            float total = 0f;
            int count = 0;
            CreateHeading(
                cardList,
                DzLocale.T("FIELD WORKSHOP"),
                DzLocale.T("PERMANENT ACCOUNT UPGRADES // PURCHASED WITH SCRAP"),
                UiFactory.HeadingCyan,
                UiFactory.HeadingMuted,
                22,
                12);
            Track(ref total, ref count, HeadingHeight);

            Dictionary<string, int> levels = profile.WorkshopLevels ?? new Dictionary<string, int>(StringComparer.Ordinal);
            string[] ids = WorkshopCatalog.Ids();
            for (int i = 0; i < ids.Length; i++)
            {
                string id = ids[i];
                WorkshopUpgradeDef data = WorkshopCatalog.Entry(id);
                int level = Clamp(GetLevel(levels, id), 0, WorkshopCatalog.MAX_RANK);
                string cardTitle = DzLocale.FormatRaw(
                    "%s  ·  RANK %d/%d",
                    data.Title,
                    level,
                    WorkshopCatalog.MAX_RANK);
                string costLine = level < WorkshopCatalog.MAX_RANK
                    ? DzLocale.Format("UPGRADE  ·  %d SCRAP", WorkshopCatalog.Cost(level))
                    : DzLocale.T("MAX RANK");
                string detail = DzLocale.FormatRaw(
                    "%s\nCURRENT EFFECT  %s  ·  %s",
                    data.Detail,
                    WorkshopCatalog.EffectText(id, level),
                    costLine);
                Color accent = data.HasAccent ? data.Accent : UiFactory.AccentCyan;
                string captured = id;
                UiFactory.CreateCardButton(
                    cardList,
                    "WorkshopCard_" + id,
                    cardTitle + "\n" + detail,
                    accent,
                    level > 0,
                    false,
                    104f,
                    () =>
                    {
                        if (actions != null && actions.BuyWorkshop != null)
                        {
                            actions.BuyWorkshop(captured);
                        }
                    });
                Track(ref total, ref count, 104f);
            }
            return total;
        }

        private static float BuildCodexCards(RectTransform cardList, SaveProfileData profile)
        {
            float total = 0f;
            int count = 0;
            CreateHeading(
                cardList,
                DzLocale.T("EVOLUTION CODEX"),
                DzLocale.T("COMBINE TWO UPGRADE TYPES TO FORGE A LEGENDARY WEAPON PROTOCOL"),
                UiFactory.HeadingGold,
                UiFactory.HeadingMuted,
                22,
                12);
            Track(ref total, ref count, HeadingHeight);

            Color accent = UiFactory.CodexAccent;
            foreach (KeyValuePair<string, UpgradeDef> pair in UpgradeCatalog.UPGRADES)
            {
                string id = pair.Key;
                if (!UpgradeCatalog.IsEvolution(id))
                {
                    continue;
                }
                UpgradeDef data = pair.Value;
                List<string> requirements = new List<string>();
                if (data.Requires != null)
                {
                    foreach (KeyValuePair<string, int> requirementPair in data.Requires)
                    {
                        string requirementTitle = requirementPair.Key;
                        int stacks = requirementPair.Value;
                        UpgradeDef requirement;
                        if (UpgradeCatalog.UPGRADES.TryGetValue(requirementPair.Key, out requirement) && requirement != null)
                        {
                            requirementTitle = requirement.Title;
                            stacks = requirement.MaxStacks;
                        }
                        requirements.Add(DzLocale.FormatRaw("%s  x%d", requirementTitle, stacks));
                    }
                }
                string effectText = data.Detail ?? "";
                effectText = effectText.Replace("EVOLUTION // ", "");
                int marker = effectText.IndexOf("maxed: ", StringComparison.Ordinal);
                if (marker >= 0)
                {
                    effectText = effectText.Substring(marker + 7);
                }
                string detail = DzLocale.FormatRaw(
                    "REQUIRES  %s\nEFFECT  %s",
                    string.Join("  +  ", requirements.ToArray()),
                    effectText);
                CreateCodexCard(cardList, data.Title, detail, accent);
                Track(ref total, ref count, 124f);
            }

            const string fieldNote = "FIELD NOTE\nReach LV 5 with any weapon, max both required upgrades, then take the glowing EVOLUTION card at the next level-up.\nReach LV 5 with a hero or weapon to unlock its permanent MASTERY bonus shown on cards and in the briefing.";
            float noteHeight = CreateWrappedPanel(
                cardList,
                "FieldNote",
                fieldNote,
                new Color(0.028f, 0.040f, 0.050f, 0.96f),
                new Color(0.34f, 0.72f, 0.86f, 0.30f),
                1,
                10,
                14f,
                14f,
                8f,
                8f,
                3,
                new Color(0.64f, 0.82f, 0.90f, 1f),
                13);
            Track(ref total, ref count, noteHeight);

            TextMeshProUGUI heroHeading = UiFactory.CreateLabel(
                cardList,
                "HeroMasteryHeading",
                DzLocale.T("HERO MASTERY CODEX"),
                16,
                new Color(0.42f, 0.82f, 0.94f, 1f),
                TextAlignmentOptions.Left,
                false);
            float heroHeadingHeight = LabelHeight(heroHeading, CardListWidth);
            UiFactory.SetLayoutElement(
                heroHeading.rectTransform,
                minHeight: heroHeadingHeight,
                preferredHeight: heroHeadingHeight,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
            Track(ref total, ref count, heroHeadingHeight);

            List<string> heroRows = new List<string>();
            string[] heroIds = LoadoutCatalog.HeroIds();
            for (int i = 0; i < heroIds.Length; i++)
            {
                HeroDef heroData = LoadoutCatalog.Hero(heroIds[i]);
                MasteryDef heroMastery = heroData.Mastery;
                string masteryTitle = heroMastery != null && !string.IsNullOrEmpty(heroMastery.Title)
                    ? heroMastery.Title
                    : "MASTERY";
                string masteryDetail = heroMastery != null ? heroMastery.Detail : "";
                heroRows.Add(DzLocale.FormatRaw("%s  //  %s — %s", heroData.Title, masteryTitle, masteryDetail));
            }
            float heroPanelHeight = CreateWrappedPanel(
                cardList,
                "HeroMasteryPanel",
                string.Join("\n", heroRows.ToArray()),
                new Color(0.030f, 0.050f, 0.062f, 0.92f),
                new Color(0.28f, 0.62f, 0.78f, 0.48f),
                1,
                8,
                14f,
                14f,
                8f,
                8f,
                -1,
                new Color(0.72f, 0.84f, 0.92f, 1f),
                13);
            Track(ref total, ref count, heroPanelHeight);

            TextMeshProUGUI masteryHeading = UiFactory.CreateLabel(
                cardList,
                "WeaponMasteryHeading",
                DzLocale.T("WEAPON MASTERY CODEX"),
                16,
                new Color(0.42f, 0.82f, 0.94f, 1f),
                TextAlignmentOptions.Left,
                false);
            float masteryHeadingHeight = LabelHeight(masteryHeading, CardListWidth);
            UiFactory.SetLayoutElement(
                masteryHeading.rectTransform,
                minHeight: masteryHeadingHeight,
                preferredHeight: masteryHeadingHeight,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
            Track(ref total, ref count, masteryHeadingHeight);

            List<string> masteryRows = new List<string>();
            string[] weaponIds = LoadoutCatalog.WeaponIds();
            for (int i = 0; i < weaponIds.Length; i++)
            {
                WeaponDef weaponData = LoadoutCatalog.Weapon(weaponIds[i]);
                MasteryDef mastery = weaponData.Mastery;
                string masteryTitle = mastery != null && !string.IsNullOrEmpty(mastery.Title)
                    ? mastery.Title
                    : "MASTERY";
                string masteryDetail = mastery != null ? mastery.Detail : "";
                masteryRows.Add(DzLocale.FormatRaw("%s  //  %s — %s", weaponData.Title, masteryTitle, masteryDetail));
            }
            float masteryPanelHeight = CreateWrappedPanel(
                cardList,
                "WeaponMasteryPanel",
                string.Join("\n", masteryRows.ToArray()),
                new Color(0.022f, 0.036f, 0.046f, 0.96f),
                new Color(0.34f, 0.72f, 0.86f, 0.22f),
                1,
                10,
                16f,
                16f,
                11f,
                11f,
                -1,
                new Color(0.72f, 0.84f, 0.92f, 1f),
                13);
            Track(ref total, ref count, masteryPanelHeight);
            return total;
        }

        private static void CreateCodexCard(Transform parent, string titleText, string detailText, Color accent)
        {
            DzPanel panel = UiFactory.CreatePanel(
                parent,
                "CodexCard",
                new Color(0.030f + accent.r * 0.025f, 0.040f + accent.g * 0.018f, 0.050f, 0.98f),
                UiFactory.WithAlpha(accent, 0.58f),
                1,
                12,
                16f,
                16f,
                12f,
                12f,
                4);
            UiFactory.SetLayoutElement(
                panel.Root,
                minHeight: 124f,
                preferredHeight: 124f,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
            UiFactory.AddVerticalLayout(panel.Content, 5f, TextAnchor.MiddleLeft, true, true, true, true);

            TextMeshProUGUI title = UiFactory.CreateLabel(
                panel.Content,
                "Title",
                DzLocale.FormatRaw("%s  //  EVOLUTION", titleText),
                18,
                UiFactory.Lighten(accent, 0.14f),
                TextAlignmentOptions.Left,
                false);
            UiFactory.SetLayoutElement(
                title.rectTransform,
                minHeight: 25f,
                preferredHeight: 25f,
                flexibleHeight: 0f,
                flexibleWidth: 1f);

            TextMeshProUGUI detail = UiFactory.CreateLabel(
                panel.Content,
                "Detail",
                detailText,
                14,
                new Color(0.80f, 0.88f, 0.94f, 1f),
                TextAlignmentOptions.Left,
                true,
                0f,
                true,
                10f);
            UiFactory.SetLayoutElement(detail.rectTransform, flexibleHeight: 1f, flexibleWidth: 1f);
        }

        private static float BuildMilestoneCards(RectTransform cardList, SaveProfileData profile)
        {
            float total = 0f;
            int count = 0;
            CreateHeading(
                cardList,
                DzLocale.T("CAREER MILESTONES"),
                DzLocale.T("PERMANENT ACCOMPLISHMENTS // REWARDS GRANTED AUTOMATICALLY"),
                new Color(1f, 0.80f, 0.42f, 1f),
                UiFactory.HeadingSubtitleMuted,
                22,
                12);
            Track(ref total, ref count, HeadingHeight);

            List<string> owned = MilestoneCatalog.Sanitize(profile.Milestones);
            for (int i = 0; i < MilestoneCatalog.MILESTONES.Length; i++)
            {
                MilestoneDef item = MilestoneCatalog.MILESTONES[i];
                string id = item.Id;
                bool unlocked = owned.Contains(id);
                Color accent = unlocked ? UiFactory.MilestoneGold : UiFactory.MilestoneLocked;
                DzPanel panel = UiFactory.CreatePanel(
                    cardList,
                    "MilestoneCard_" + id,
                    unlocked ? new Color(0.045f, 0.038f, 0.024f, 0.96f) : new Color(0.024f, 0.034f, 0.044f, 0.94f),
                    UiFactory.WithAlpha(accent, unlocked ? 0.68f : 0.34f),
                    1,
                    10);
                UiFactory.SetLayoutElement(
                    panel.Root,
                    minHeight: 72f,
                    preferredHeight: 72f,
                    flexibleHeight: 0f,
                    flexibleWidth: 1f);
                UiFactory.AddHorizontalLayout(panel.Content, 10f, TextAnchor.MiddleLeft, true, false, true, true);

                TextMeshProUGUI status = UiFactory.CreateLabel(
                    panel.Content,
                    "Status",
                    unlocked ? DzLocale.T("SECURED") : DzLocale.T("LOCKED"),
                    12,
                    accent,
                    TextAlignmentOptions.Left,
                    false);
                UiFactory.SetLayoutElement(
                    status.rectTransform,
                    minWidth: 86f,
                    preferredWidth: 86f,
                    flexibleWidth: 0f,
                    flexibleHeight: 1f);

                TextMeshProUGUI text = UiFactory.CreateLabel(
                    panel.Content,
                    "Text",
                    DzLocale.T(item.Title) + "  //  " + DzLocale.T(item.Detail),
                    14,
                    unlocked ? new Color(0.92f, 0.95f, 0.98f, 1f) : new Color(0.68f, 0.78f, 0.86f, 1f),
                    TextAlignmentOptions.Left,
                    true);
                UiFactory.SetLayoutElement(
                    text.rectTransform,
                    minWidth: 0f,
                    preferredWidth: 0f,
                    flexibleWidth: 1f,
                    flexibleHeight: 1f);

                TextMeshProUGUI reward = UiFactory.CreateLabel(
                    panel.Content,
                    "Reward",
                    DzLocale.FormatRaw("+%d", item.Reward),
                    13,
                    accent,
                    TextAlignmentOptions.Right,
                    false);
                UiFactory.SetLayoutElement(
                    reward.rectTransform,
                    minWidth: 48f,
                    preferredWidth: 48f,
                    flexibleWidth: 0f,
                    flexibleHeight: 1f);

                Track(ref total, ref count, 72f);
            }
            return total;
        }

        private static float CreateWrappedPanel(
            Transform parent,
            string name,
            string text,
            Color background,
            Color border,
            int borderWidth,
            int radius,
            float marginLeft,
            float marginRight,
            float marginTop,
            float marginBottom,
            int leftBorderWidth,
            Color textColor,
            int fontSize)
        {
            DzPanel panel = UiFactory.CreatePanel(
                parent,
                name,
                background,
                border,
                borderWidth,
                radius,
                marginLeft,
                marginRight,
                marginTop,
                marginBottom,
                leftBorderWidth);
            TextMeshProUGUI label = UiFactory.CreateLabel(
                panel.Content,
                "Body",
                text,
                fontSize,
                textColor,
                TextAlignmentOptions.TopLeft,
                true);
            UiFactory.Stretch(label.rectTransform);
            float contentWidth = CardListWidth - marginLeft - marginRight;
            float measured = UiFactory.MeasureTextHeight(label, contentWidth);
            float height = Mathf.Ceil(measured) + marginTop + marginBottom + 4f;
            UiFactory.SetLayoutElement(
                panel.Root,
                minHeight: height,
                preferredHeight: height,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
            return height;
        }

        private static float LabelHeight(TextMeshProUGUI label, float width)
        {
            float measured = UiFactory.MeasureTextHeight(label, width);
            return Mathf.Max(20f, Mathf.Ceil(measured) + 4f);
        }

        private static int GetLevel(Dictionary<string, int> levels, string key)
        {
            if (levels == null || key == null)
            {
                return 0;
            }
            int value;
            return levels.TryGetValue(key, out value) ? value : 0;
        }

        private static string TimeText(float seconds)
        {
            int total = (int)seconds;
            return DzLocale.FormatRaw("%02d:%02d", total / 60, total % 60);
        }

        private static int RoundAway(float value)
        {
            return (int)Math.Round((double)value, 0, MidpointRounding.AwayFromZero);
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        // ---------------------------------------------------------------- Settings overlay

        public static HomeSettingsView BuildSettingsOverlay(
            Transform canvasTransform,
            GameSettingsData settings,
            Action<string, object> onSettingChanged,
            Action onToggleLanguage,
            Action onClose)
        {
            if (settings == null)
            {
                settings = new GameSettingsData();
            }
            HomeSettingsView view = new HomeSettingsView();
            RectTransform root = UiFactory.CreateRect("CampSettingsOverlay", canvasTransform);
            UiFactory.Stretch(root);
            view.Root = root;

            UiFactory.CreateImage(root, "CampSettingsScrim", new Color(0.002f, 0.006f, 0.010f, 0.72f), true);

            DzPanel panel = UiFactory.CreatePanel(
                root,
                "CampSettingsPanel",
                new Color(0.018f, 0.028f, 0.038f, 0.99f),
                new Color(0.20f, 0.78f, 1f, 0.72f),
                2,
                12);
            RectTransform panelRect = panel.Root;
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = new Vector2(620f, 860f);
            view.Panel = panelRect;
            UiFactory.AddVerticalLayout(panel.Content, 10f, TextAnchor.UpperCenter, true, false, true, true);

            TextMeshProUGUI title = UiFactory.CreateLabel(
                panel.Content,
                "SettingsTitle",
                DzLocale.T("FIELD SETTINGS"),
                26,
                new Color(0.72f, 0.92f, 1f, 1f),
                TextAlignmentOptions.Center,
                false);
            UiFactory.SetLayoutElement(
                title.rectTransform,
                minHeight: UiFactory.LargeText ? 42f : 34f,
                preferredHeight: UiFactory.LargeText ? 42f : 34f,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
            view.TitleLabel = title;

            AddSliderSetting(view, panel.Content, "master_volume", "MASTER VOLUME", settings.MasterVolume, onSettingChanged);
            AddSliderSetting(view, panel.Content, "sfx_volume", "SFX VOLUME", settings.SfxVolume, onSettingChanged);
            AddSliderSetting(view, panel.Content, "music_volume", "MUSIC VOLUME", settings.MusicVolume, onSettingChanged);

            AddToggleSetting(view, panel.Content, "haptics_enabled", "HAPTICS", settings.HapticsEnabled, onSettingChanged);
            AddToggleSetting(view, panel.Content, "reduced_flashes", "REDUCED FLASHES", settings.ReducedFlashes, onSettingChanged);
            AddToggleSetting(view, panel.Content, "camera_shake_enabled", "CAMERA SHAKE", settings.CameraShakeEnabled, onSettingChanged);
            AddToggleSetting(view, panel.Content, "hit_stop_enabled", "HIT STOP", settings.HitStopEnabled, onSettingChanged);
            AddToggleSetting(view, panel.Content, "colorblind_safe", "COLORBLIND MODE", settings.ColorblindSafe, onSettingChanged);
            AddToggleSetting(view, panel.Content, "large_text", "LARGE TEXT", settings.LargeText, onSettingChanged);
            AddToggleSetting(view, panel.Content, "performance_mode", "PERFORMANCE MODE", settings.PerformanceMode, onSettingChanged);

            string languageText = DzLocale.T("LANGUAGE") + "  //  " + (settings.Language == "fr" ? "FRANÇAIS" : "ENGLISH");
            DzButton languageButton = UiFactory.CreateButton(
                panel.Content,
                "CampSettingsLanguage",
                languageText,
                15,
                48f,
                UiFactory.AccentCyan,
                false,
                onToggleLanguage,
                14f,
                8f);
            UiFactory.SetLayoutElement(
                languageButton.Root,
                minHeight: 48f,
                preferredHeight: 48f,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
            view.LanguageButton = languageButton;

            DzButton closeButton = UiFactory.CreateButton(
                panel.Content,
                "CampSettingsClose",
                DzLocale.T("CLOSE"),
                18,
                54f,
                UiFactory.AccentCyan,
                false,
                onClose,
                14f,
                8f);
            UiFactory.SetLayoutElement(
                closeButton.Root,
                minHeight: 54f,
                preferredHeight: 54f,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
            view.CloseButton = closeButton;

            root.gameObject.SetActive(false);
            return view;
        }

        private static void AddSliderSetting(
            HomeSettingsView view,
            Transform parent,
            string key,
            string labelKey,
            float initialValue,
            Action<string, object> onSettingChanged)
        {
            TextMeshProUGUI label = UiFactory.CreateLabel(
                parent,
                "SettingsLabel_" + key,
                DzLocale.T(labelKey),
                14,
                Color.white,
                TextAlignmentOptions.Left,
                false);
            UiFactory.SetLayoutElement(
                label.rectTransform,
                minHeight: UiFactory.LargeText ? 23f : 20f,
                preferredHeight: UiFactory.LargeText ? 23f : 20f,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
            view.Labels[key] = label;
            Slider slider = BuildSlider(parent, key, initialValue, onSettingChanged);
            view.Sliders[key] = slider;
        }

        private static Slider BuildSlider(Transform parent, string key, float initialValue, Action<string, object> onSettingChanged)
        {
            RectTransform root = UiFactory.CreateRect("Camp_" + key, parent);
            UiFactory.SetLayoutElement(root, 44f, 44f, 0f, minWidth: 0f, preferredWidth: 0f, flexibleWidth: 1f);
            Image hit = root.gameObject.AddComponent<Image>();
            hit.sprite = UiFactory.RoundedSprite(0);
            hit.color = new Color(0f, 0f, 0f, 0f);
            hit.raycastTarget = true;

            Slider slider = root.gameObject.AddComponent<Slider>();
            slider.transition = Selectable.Transition.None;
            Navigation navigation = slider.navigation;
            navigation.mode = Navigation.Mode.None;
            slider.navigation = navigation;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;

            RectTransform backgroundRect = UiFactory.CreateRect("Background", root);
            backgroundRect.anchorMin = new Vector2(0f, 0.5f);
            backgroundRect.anchorMax = new Vector2(1f, 0.5f);
            backgroundRect.pivot = new Vector2(0.5f, 0.5f);
            backgroundRect.sizeDelta = new Vector2(0f, 12f);
            backgroundRect.anchoredPosition = Vector2.zero;
            Image backgroundImage = backgroundRect.gameObject.AddComponent<Image>();
            backgroundImage.sprite = UiFactory.RoundedSprite(6);
            backgroundImage.type = Image.Type.Sliced;
            backgroundImage.color = new Color(0.04f, 0.07f, 0.09f, 1f);
            backgroundImage.raycastTarget = false;

            RectTransform fillArea = UiFactory.CreateRect("Fill Area", root);
            fillArea.anchorMin = new Vector2(0f, 0.5f);
            fillArea.anchorMax = new Vector2(1f, 0.5f);
            fillArea.pivot = new Vector2(0.5f, 0.5f);
            fillArea.sizeDelta = new Vector2(0f, 12f);
            fillArea.anchoredPosition = Vector2.zero;

            RectTransform fillRect = UiFactory.CreateRect("Fill", fillArea);
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.pivot = new Vector2(0.5f, 0.5f);
            fillRect.anchoredPosition = Vector2.zero;
            fillRect.sizeDelta = Vector2.zero;
            Image fillImage = fillRect.gameObject.AddComponent<Image>();
            fillImage.sprite = UiFactory.RoundedSprite(6);
            fillImage.type = Image.Type.Sliced;
            fillImage.color = UiFactory.AccentCyan;
            fillImage.raycastTarget = false;

            RectTransform handleArea = UiFactory.CreateRect("Handle Slide Area", root);
            UiFactory.Stretch(handleArea, 11f, 11f, 11f, 11f);

            RectTransform handleRect = UiFactory.CreateRect("Handle", handleArea);
            handleRect.anchorMin = new Vector2(0f, 0f);
            handleRect.anchorMax = new Vector2(0f, 1f);
            handleRect.pivot = new Vector2(0.5f, 0.5f);
            handleRect.sizeDelta = new Vector2(22f, 0f);
            handleRect.anchoredPosition = Vector2.zero;
            Image handleImage = handleRect.gameObject.AddComponent<Image>();
            handleImage.sprite = UiFactory.RoundedSprite(11);
            handleImage.type = Image.Type.Sliced;
            handleImage.color = new Color(0.88f, 0.95f, 0.99f, 1f);
            handleImage.raycastTarget = false;

            slider.fillRect = fillRect;
            slider.handleRect = handleRect;
            slider.targetGraphic = handleImage;
            slider.SetValueWithoutNotify(Mathf.Clamp01(initialValue));
            string captured = key;
            slider.onValueChanged.AddListener(value =>
            {
                if (onSettingChanged != null)
                {
                    onSettingChanged(captured, value);
                }
            });
            return slider;
        }

        private static void AddToggleSetting(
            HomeSettingsView view,
            Transform parent,
            string key,
            string labelKey,
            bool initialValue,
            Action<string, object> onSettingChanged)
        {
            RectTransform root = UiFactory.CreateRect("Camp_" + key, parent);
            UiFactory.SetLayoutElement(root, 44f, 44f, 0f, minWidth: 0f, preferredWidth: 0f, flexibleWidth: 1f);
            Image hit = root.gameObject.AddComponent<Image>();
            hit.sprite = UiFactory.RoundedSprite(0);
            hit.color = new Color(0f, 0f, 0f, 0f);
            hit.raycastTarget = true;

            Toggle toggle = root.gameObject.AddComponent<Toggle>();
            toggle.transition = Selectable.Transition.None;
            Navigation navigation = toggle.navigation;
            navigation.mode = Navigation.Mode.None;
            toggle.navigation = navigation;
            toggle.targetGraphic = hit;
            UiFactory.AddHorizontalLayout(root, 10f, TextAnchor.MiddleLeft, true, false, true, false);

            RectTransform boxRect = UiFactory.CreateRect("Box", root);
            UiFactory.SetLayoutElement(boxRect, 28f, 28f, 0f, 28f, 28f, 0f);
            Image boxImage = boxRect.gameObject.AddComponent<Image>();
            boxImage.sprite = UiFactory.RoundedSprite(6);
            boxImage.type = Image.Type.Sliced;
            boxImage.color = new Color(0.10f, 0.22f, 0.28f, 1f);
            boxImage.raycastTarget = false;

            RectTransform checkRect = UiFactory.CreateRect("Checkmark", boxRect);
            UiFactory.Stretch(checkRect, 5f, 5f, 5f, 5f);
            Image checkImage = checkRect.gameObject.AddComponent<Image>();
            checkImage.sprite = UiFactory.RoundedSprite(4);
            checkImage.type = Image.Type.Sliced;
            checkImage.color = UiFactory.AccentCyan;
            checkImage.raycastTarget = false;

            TextMeshProUGUI label = UiFactory.CreateLabel(
                root,
                "Label",
                DzLocale.T(labelKey),
                14,
                Color.white,
                TextAlignmentOptions.Left,
                false);
            UiFactory.SetLayoutElement(label.rectTransform, flexibleWidth: 1f, flexibleHeight: 0f);
            view.Labels[key] = label;

            checkImage.enabled = initialValue;
            toggle.graphic = checkImage;
            toggle.isOn = initialValue;
            string captured = key;
            toggle.onValueChanged.AddListener(value =>
            {
                checkImage.enabled = value;
                if (onSettingChanged != null)
                {
                    onSettingChanged(captured, value);
                }
            });
            view.Toggles[key] = toggle;
        }
    }
}
