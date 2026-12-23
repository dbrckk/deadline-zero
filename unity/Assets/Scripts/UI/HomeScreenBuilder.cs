using System;
using System.Collections.Generic;
using DeadlineZero.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeadlineZero.UI
{
    /// <summary>Callbacks the Home screen shell wires into HomeScreenController.</summary>
    public sealed class HomeScreenActions
    {
        public Action<string> SelectTab;
        public Action<string> SelectStage;
        public Action<string, string> ChooseLoadout;
        public Action<string> BuyWorkshop;
        public Action ToggleSettings;
        public Action CycleThreat;
        public Action UpgradeSelected;
        public Action Deploy;
        public Action<string, object> SettingChanged;
        public Action ToggleLanguage;
        public Action CloseSettings;
    }

    /// <summary>References to the runtime-built Home UI hierarchy.</summary>
    public sealed class HomeScreenView
    {
        public Canvas Canvas;
        public RectTransform Root;
        public RectTransform SafeArea;
        public RectTransform Column;
        public Image Backdrop;
        public DzPanel ScrapPanel;
        public TextMeshProUGUI KickerLabel;
        public TextMeshProUGUI TitleLabel;
        public TextMeshProUGUI ScrapLabel;
        public DzButton SettingsButton;
        public readonly Dictionary<string, DzButton> TabButtons = new Dictionary<string, DzButton>(StringComparer.Ordinal);
        public TextMeshProUGUI StatsLabel;
        public LayoutElement StatsLayout;
        public RectTransform ContentSlot;
        public ScrollRect CardScroll;
        public RectTransform CardList;
        public LayoutElement CardScrollLayout;

        public DzPanel BriefingPanel;
        public LayoutElement BriefingLayout;
        public RectTransform BriefingRow;
        public TextMeshProUGUI BriefingKicker;
        public TextMeshProUGUI BriefingTitle;
        public TextMeshProUGUI BriefingBody;
        public RectTransform DioramaFrame;
        public RawImage DioramaImage;
        public DzButton ThreatButton;
        public LayoutElement ThreatButtonLayout;
        public TextMeshProUGUI ThreatLabel;

        public RectTransform FieldIntelPanel;
        public TextMeshProUGUI FieldIntelTitle;
        public TextMeshProUGUI FieldIntelBody;

        public TextMeshProUGUI StatusLabel;
        public LayoutElement StatusLayout;
        public DzButton UpgradeButton;
        public DzButton DeployButton;
        public HomeSettingsView Settings;
        public HomeDiorama Diorama;
    }

    /// <summary>
    /// Builds the Field Camp UGUI hierarchy: header, 6 tabs, stats line, card scroll,
    /// deployment briefing with the 208x208 diorama frame and threat button, Field Intel panel,
    /// status line, UPGRADE/DEPLOY buttons and the settings overlay.
    /// </summary>
    public static class HomeScreenBuilder
    {
        public static HomeScreenView Build(
            Transform owner,
            HomeDiorama diorama,
            GameSettingsData settings,
            HomeScreenActions actions)
        {
            HomeScreenView view = new HomeScreenView();
            view.Diorama = diorama;

            Canvas canvas = UiFactory.CreateCanvas("HomeCanvas", owner);
            view.Canvas = canvas;
            RectTransform canvasRect = canvas.GetComponent<RectTransform>();
            view.Root = canvasRect;

            Image backdrop = UiFactory.CreateImage(canvas.transform, "CampBackground", UiFactory.Background);
            backdrop.sprite = UiFactory.RoundedSprite(0);
            backdrop.type = Image.Type.Simple;
            view.Backdrop = backdrop;

            RectTransform topRuleRect = UiFactory.CreateRect("TopRule", canvas.transform);
            topRuleRect.anchorMin = new Vector2(0f, 1f);
            topRuleRect.anchorMax = new Vector2(1f, 1f);
            topRuleRect.pivot = new Vector2(0.5f, 1f);
            topRuleRect.sizeDelta = new Vector2(0f, 3f);
            topRuleRect.anchoredPosition = Vector2.zero;
            Image topRule = topRuleRect.gameObject.AddComponent<Image>();
            topRule.sprite = UiFactory.RoundedSprite(0);
            topRule.color = UiFactory.TopRuleColor;
            topRule.raycastTarget = false;

            RectTransform safeArea = UiFactory.CreateSafeAreaRoot("SafeArea", canvas.transform);
            view.SafeArea = safeArea;
            RectTransform column = UiFactory.CreateRect("Column", safeArea);
            UiFactory.Stretch(
                column,
                UiFactory.MARGIN_LEFT,
                UiFactory.MARGIN_RIGHT,
                UiFactory.MARGIN_TOP,
                UiFactory.MARGIN_BOTTOM);
            UiFactory.AddVerticalLayout(column, UiFactory.COLUMN_SPACING, TextAnchor.UpperLeft, true, false, true, true);
            view.Column = column;

            BuildHeader(view, column, actions);
            BuildTabs(view, column, actions);
            BuildStats(view, column);
            BuildContent(view, column, diorama, actions);
            BuildFooter(view, column, actions);

            view.Settings = HomeTabsController.BuildSettingsOverlay(
                canvas.transform,
                settings,
                actions != null ? actions.SettingChanged : null,
                actions != null ? actions.ToggleLanguage : null,
                actions != null ? actions.CloseSettings : null);
            return view;
        }

        private static void BuildHeader(HomeScreenView view, RectTransform column, HomeScreenActions actions)
        {
            float headerHeight = UiFactory.LargeText ? 74f : 64f;
            RectTransform header = UiFactory.CreateRect("Header", column);
            UiFactory.AddHorizontalLayout(header, 12f, TextAnchor.MiddleLeft, true, false, true, false);
            UiFactory.SetLayoutElement(
                header,
                minHeight: headerHeight,
                preferredHeight: headerHeight,
                flexibleHeight: 0f,
                flexibleWidth: 1f);

            RectTransform titles = UiFactory.CreateRect("Titles", header);
            UiFactory.AddVerticalLayout(titles, 2f, TextAnchor.MiddleLeft, true, false, true, true);
            UiFactory.SetLayoutElement(
                titles,
                flexibleHeight: 0f,
                minWidth: 0f,
                preferredWidth: 0f,
                flexibleWidth: 1f);
            view.KickerLabel = UiFactory.CreateLabel(
                titles,
                "Kicker",
                DzLocale.T("FIELD CAMP // STANDING BY"),
                12,
                UiFactory.KickerColor,
                TextAlignmentOptions.TopLeft,
                false);
            view.TitleLabel = UiFactory.CreateLabel(
                titles,
                "Title",
                "DEADLINE: ZERO",
                30,
                UiFactory.TitleColor,
                TextAlignmentOptions.TopLeft,
                false);

            DzPanel scrap = UiFactory.CreatePanel(
                header,
                "ScrapPanel",
                UiFactory.ScrapBg,
                UiFactory.ScrapBorder,
                1,
                10,
                12f,
                12f,
                4f,
                4f);
            UiFactory.SetLayoutElement(
                scrap.Root,
                minHeight: 40f,
                preferredHeight: 40f,
                flexibleHeight: 0f,
                minWidth: 0f,
                preferredWidth: 190f,
                flexibleWidth: 0f);
            view.ScrapPanel = scrap;
            view.ScrapLabel = UiFactory.CreateLabel(
                scrap.Content,
                "ScrapLabel",
                "SCRAP 0",
                18,
                UiFactory.ScrapText,
                TextAlignmentOptions.Center,
                false,
                0f,
                true,
                10f);
            UiFactory.Stretch(view.ScrapLabel.rectTransform);

            DzButton settingsButton = UiFactory.CreateButton(
                header,
                "SettingsButton",
                "⚙",
                22,
                44f,
                new Color(0.34f, 0.72f, 0.86f, 1f),
                false,
                actions != null ? actions.ToggleSettings : null,
                4f,
                4f);
            UiFactory.SetLayoutElement(
                settingsButton.Root,
                minHeight: 44f,
                preferredHeight: 44f,
                flexibleHeight: 0f,
                minWidth: 50f,
                preferredWidth: 50f,
                flexibleWidth: 0f);
            view.SettingsButton = settingsButton;
        }

        private static void BuildTabs(HomeScreenView view, RectTransform column, HomeScreenActions actions)
        {
            RectTransform tabsRow = UiFactory.CreateRect("Tabs", column);
            UiFactory.AddHorizontalLayout(tabsRow, 10f, TextAnchor.MiddleCenter, true, true, true, false);
            UiFactory.SetLayoutElement(
                tabsRow,
                minHeight: UiFactory.TABS_HEIGHT,
                preferredHeight: UiFactory.TABS_HEIGHT,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
            Dictionary<string, DzButton> tabs = HomeTabsController.BuildTabBar(
                tabsRow,
                actions != null ? actions.SelectTab : null);
            foreach (KeyValuePair<string, DzButton> pair in tabs)
            {
                view.TabButtons[pair.Key] = pair.Value;
            }
        }

        private static void BuildStats(HomeScreenView view, RectTransform column)
        {
            view.StatsLabel = UiFactory.CreateLabel(
                column,
                "CampStatsLabel",
                "",
                15,
                UiFactory.StatsText,
                TextAlignmentOptions.TopLeft,
                true);
            view.StatsLayout = UiFactory.SetLayoutElement(
                view.StatsLabel.rectTransform,
                minHeight: 21f,
                preferredHeight: 22f,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
        }

        private static void BuildContent(
            HomeScreenView view,
            RectTransform column,
            HomeDiorama diorama,
            HomeScreenActions actions)
        {
            RectTransform contentSlot = UiFactory.CreateRect("ContentSlot", column);
            UiFactory.AddVerticalLayout(contentSlot, 14f, TextAnchor.MiddleCenter, true, false, true, true);
            UiFactory.SetLayoutElement(
                contentSlot,
                minHeight: 0f,
                preferredHeight: 0f,
                flexibleHeight: 1f,
                flexibleWidth: 1f);
            view.ContentSlot = contentSlot;

            RectTransform scrollRect = UiFactory.CreateRect("CardScroll", contentSlot);
            ScrollRect scroll = scrollRect.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.inertia = true;
            scroll.decelerationRate = 0.135f;
            scroll.scrollSensitivity = 30f;
            scroll.horizontalScrollbar = null;
            scroll.verticalScrollbar = null;
            scroll.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;

            RectTransform viewport = UiFactory.CreateRect("Viewport", scrollRect);
            UiFactory.Stretch(viewport);
            Image viewportHit = viewport.gameObject.AddComponent<Image>();
            viewportHit.sprite = UiFactory.RoundedSprite(0);
            viewportHit.color = new Color(0f, 0f, 0f, 0f);
            viewportHit.raycastTarget = true;
            viewport.gameObject.AddComponent<RectMask2D>();

            RectTransform cardList = UiFactory.CreateRect("CardList", viewport);
            cardList.anchorMin = new Vector2(0f, 1f);
            cardList.anchorMax = new Vector2(1f, 1f);
            cardList.pivot = new Vector2(0.5f, 1f);
            cardList.anchoredPosition = Vector2.zero;
            cardList.sizeDelta = new Vector2(0f, 0f);
            UiFactory.AddVerticalLayout(cardList, UiFactory.CARD_SPACING, TextAnchor.UpperLeft, true, false, true, true);
            ContentSizeFitter fitter = cardList.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = cardList;
            scroll.viewport = viewport;

            view.CardScroll = scroll;
            view.CardList = cardList;
            view.CardScrollLayout = UiFactory.SetLayoutElement(
                scrollRect,
                minHeight: 0f,
                preferredHeight: 0f,
                flexibleHeight: 1f,
                flexibleWidth: 1f);

            BuildBriefing(view, contentSlot, diorama, actions);
            BuildFieldIntel(view, contentSlot);
        }

        private static void BuildBriefing(
            HomeScreenView view,
            RectTransform contentSlot,
            HomeDiorama diorama,
            HomeScreenActions actions)
        {
            DzPanel briefing = UiFactory.CreatePanel(
                contentSlot,
                "BriefingPanel",
                new Color(0.026f, 0.043f, 0.056f, 0.96f),
                UiFactory.WithAlpha(UiFactory.AccentCyan, 0.45f),
                1,
                12);
            view.BriefingPanel = briefing;
            view.BriefingLayout = UiFactory.SetLayoutElement(
                briefing.Root,
                minHeight: UiFactory.BRIEFING_MIN_HEIGHT,
                preferredHeight: UiFactory.BRIEFING_MIN_HEIGHT,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
            UiFactory.AddHorizontalLayout(briefing.Content, 12f, TextAnchor.MiddleLeft, true, false, true, false);
            view.BriefingRow = briefing.Content;

            DzPanel frame = UiFactory.CreatePanel(
                briefing.Content,
                "SurvivorDioramaFrame",
                UiFactory.PanelDarkBg,
                UiFactory.PanelBorderColor,
                1,
                6,
                6f,
                6f,
                6f,
                6f);
            UiFactory.SetLayoutElement(
                frame.Root,
                minHeight: 220f,
                preferredHeight: 220f,
                flexibleHeight: 0f,
                minWidth: 220f,
                preferredWidth: 220f,
                flexibleWidth: 0f);
            view.DioramaFrame = frame.Root;

            GameObject rawGo = new GameObject("DioramaViewportContainer", typeof(RectTransform));
            rawGo.layer = 5;
            rawGo.transform.SetParent(frame.Content, false);
            RawImage raw = rawGo.AddComponent<RawImage>();
            raw.raycastTarget = false;
            raw.color = Color.white;
            raw.texture = diorama != null ? diorama.RenderTexture : null;
            UiFactory.Stretch(raw.rectTransform);
            view.DioramaImage = raw;

            RectTransform box = UiFactory.CreateRect("BriefingBox", briefing.Content);
            UiFactory.AddVerticalLayout(box, 5f, TextAnchor.MiddleLeft, true, false, true, true);
            UiFactory.SetLayoutElement(
                box,
                minWidth: 0f,
                preferredWidth: 0f,
                flexibleWidth: 1f);

            view.BriefingKicker = UiFactory.CreateLabel(
                box,
                "BriefingKicker",
                DzLocale.T("DEPLOYMENT BRIEFING"),
                11,
                UiFactory.BriefingKicker,
                TextAlignmentOptions.TopLeft,
                false);
            view.BriefingTitle = UiFactory.CreateLabel(
                box,
                "BriefingTitle",
                "",
                21,
                new Color(0.94f, 0.98f, 1f, 1f),
                TextAlignmentOptions.TopLeft,
                false);
            view.BriefingBody = UiFactory.CreateLabel(
                box,
                "BriefingBody",
                "",
                15,
                UiFactory.BriefingBody,
                TextAlignmentOptions.TopLeft,
                true);

            RectTransform threatRow = UiFactory.CreateRect("ThreatButtonRow", box);
            UiFactory.AddHorizontalLayout(threatRow, 0f, TextAnchor.MiddleLeft, true, false, true, false);
            UiFactory.SetLayoutElement(
                threatRow,
                minHeight: 42f,
                preferredHeight: 42f,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
            DzButton threat = UiFactory.CreateButton(
                threatRow,
                "ThreatTierButton",
                "THREAT TIER  //  STANDARD",
                12,
                42f,
                UiFactory.AccentAmber,
                false,
                actions != null ? actions.CycleThreat : null,
                12f,
                6f);
            UiFactory.SetLayoutElement(
                threat.Root,
                minHeight: 42f,
                preferredHeight: 42f,
                flexibleHeight: 0f,
                minWidth: 0f,
                preferredWidth: 380f,
                flexibleWidth: 0f);
            view.ThreatButton = threat;
            view.ThreatButtonLayout = threat.Layout;
            view.ThreatLabel = threat.Label;
        }

        private static void BuildFieldIntel(HomeScreenView view, RectTransform contentSlot)
        {
            DzPanel intel = UiFactory.CreatePanel(
                contentSlot,
                "FieldIntelPanel",
                UiFactory.FieldIntelBg,
                UiFactory.FieldIntelBorder,
                1,
                8,
                16f,
                16f,
                10f,
                10f,
                4);
            view.FieldIntelPanel = intel.Root;
            UiFactory.SetLayoutElement(
                intel.Root,
                minHeight: 132f,
                preferredHeight: 132f,
                flexibleHeight: 1f,
                flexibleWidth: 1f);
            UiFactory.AddVerticalLayout(intel.Content, 5f, TextAnchor.MiddleCenter, true, false, true, true);
            view.FieldIntelTitle = UiFactory.CreateLabel(
                intel.Content,
                "FieldIntelTitle",
                DzLocale.T("FIELD INTEL // SECTOR PROTOCOL"),
                13,
                UiFactory.FieldIntelTitleColor,
                TextAlignmentOptions.TopLeft,
                false);
            view.FieldIntelBody = UiFactory.CreateLabel(
                intel.Content,
                "FieldIntelBody",
                "",
                15,
                UiFactory.FieldIntelBodyColor,
                TextAlignmentOptions.TopLeft,
                true,
                4f);
        }

        private static void BuildFooter(HomeScreenView view, RectTransform column, HomeScreenActions actions)
        {
            view.StatusLabel = UiFactory.CreateLabel(
                column,
                "StatusLabel",
                "",
                13,
                UiFactory.TextMuted,
                TextAlignmentOptions.TopLeft,
                true);
            view.StatusLayout = UiFactory.SetLayoutElement(
                view.StatusLabel.rectTransform,
                minHeight: UiFactory.STATUS_HEIGHT,
                preferredHeight: UiFactory.STATUS_HEIGHT,
                flexibleHeight: 0f,
                flexibleWidth: 1f);

            DzButton upgrade = UiFactory.CreateButton(
                column,
                "UpgradeButton",
                DzLocale.T("UPGRADE"),
                19,
                UiFactory.UPGRADE_HEIGHT,
                UiFactory.AccentAmber,
                false,
                actions != null ? actions.UpgradeSelected : null);
            UiFactory.SetLayoutElement(
                upgrade.Root,
                minHeight: UiFactory.UPGRADE_HEIGHT,
                preferredHeight: UiFactory.UPGRADE_HEIGHT,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
            upgrade.Root.gameObject.SetActive(false);
            view.UpgradeButton = upgrade;

            DzButton deploy = UiFactory.CreateButton(
                column,
                "DeployButton",
                DzLocale.T("DEPLOY"),
                26,
                UiFactory.DEPLOY_HEIGHT,
                UiFactory.AccentCyan,
                true,
                actions != null ? actions.Deploy : null);
            UiFactory.SetLayoutElement(
                deploy.Root,
                minHeight: UiFactory.DEPLOY_HEIGHT,
                preferredHeight: UiFactory.DEPLOY_HEIGHT,
                flexibleHeight: 0f,
                flexibleWidth: 1f);
            view.DeployButton = deploy;
        }
    }
}
