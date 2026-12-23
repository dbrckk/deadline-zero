using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using DeadlineZero.Core;
using DeadlineZero.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeadlineZero.UI
{
    /// <summary>
    /// Level-up choice overlay ported from godot/scripts/Hud.gd's upgrade panel plus
    /// Main.gd's offer/reroll flow. Three cards present rarity, family and weapon-affinity
    /// ("BOOSTED") from UpgradeCatalog; evolution offers get a dedicated gold card treatment.
    /// </summary>
    public sealed class UpgradeChoiceController : MonoBehaviour
    {
        public event Action<int> UpgradeChosen;
        public event Action UpgradeRerollRequested;

        private const int CardCount = 3;
        private const float CardWidth = 600f;
        private const float CardHeight = 205f;
        private const float CardGap = 10f;
        private const float CardStartY = 140f;

        private bool _built;
        private RectTransform _root;
        private CanvasGroup _group;
        private RectTransform _panelRect;
        private CanvasGroup _panelGroup;
        private Image _panelImage;
        private TextMeshProUGUI _titleLabel;
        private TextMeshProUGUI _subtitleLabel;

        private readonly RectTransform[] _cardRects = new RectTransform[CardCount];
        private readonly CanvasGroup[] _cardGroups = new CanvasGroup[CardCount];
        private readonly Image[] _cardPanels = new Image[CardCount];
        private readonly TextMeshProUGUI[] _familyLabels = new TextMeshProUGUI[CardCount];
        private readonly TextMeshProUGUI[] _titleLabels = new TextMeshProUGUI[CardCount];
        private readonly TextMeshProUGUI[] _detailLabels = new TextMeshProUGUI[CardCount];
        private readonly Button[] _cardButtons = new Button[CardCount];
        private readonly TextMeshProUGUI[] _glyphLabels = new TextMeshProUGUI[CardCount];
        private readonly HudButtonVisual[] _glyphVisuals = new HudButtonVisual[CardCount];

        private Coroutine _entryRoutine;
        private int _rerollsAvailable;
        private bool _pausedByMe;
        private float _previousTimeScale = 1f;

        public bool PauseTimeOnShow = true;

        public bool IsVisible
        {
            get { return _root != null && _root.gameObject.activeSelf; }
        }

        public int RerollsRemaining
        {
            get { return _rerollsAvailable; }
        }

        public Button RerollButton { get; private set; }
        public TextMeshProUGUI RerollButtonLabel { get; private set; }
        public HudButtonVisual RerollVisual { get; private set; }
        public Button[] CardButtons
        {
            get { return _cardButtons; }
        }
        public TextMeshProUGUI[] CardTitles
        {
            get { return _titleLabels; }
        }
        public TextMeshProUGUI[] CardFamilies
        {
            get { return _familyLabels; }
        }
        public TextMeshProUGUI[] CardDetails
        {
            get { return _detailLabels; }
        }
        public int OfferCount { get; private set; }
        public int CardSlotCount
        {
            get { return CardCount; }
        }

        private void Awake()
        {
            Build();
        }

        private void OnDestroy()
        {
            if (_pausedByMe)
            {
                Time.timeScale = _previousTimeScale;
                _pausedByMe = false;
            }
            if (_root != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(_root.gameObject);
                }
                else
                {
                    DestroyImmediate(_root.gameObject);
                }
                _root = null;
            }
        }

        public void Build()
        {
            if (_built)
            {
                return;
            }
            _built = true;

            Canvas canvas = HudStyle.EnsureCanvas(gameObject);
            _root = HudBuilder.Stretch("UpgradeChoiceRoot", canvas.transform);
            _group = _root.gameObject.AddComponent<CanvasGroup>();
            _group.blocksRaycasts = true;
            _group.interactable = true;

            HudBuilder.Scrim("UpgradeScrim", _root, new Color(0.002f, 0.006f, 0.010f, 0.55f), true);

            Image panelBorder;
            _panelImage = HudBuilder.Panel(
                "UpgradePanel",
                _root,
                new Color(0.008f, 0.016f, 0.024f, 0.955f),
                new Color(0.12f, 0.52f, 0.72f, 0.62f),
                2,
                12,
                out panelBorder,
                true);
            _panelRect = _panelImage.rectTransform;
            HudBuilder.PlaceCenter(_panelRect, 640f, 850f);
            _panelGroup = _panelImage.gameObject.AddComponent<CanvasGroup>();
            Shadow panelShadow = _panelImage.gameObject.AddComponent<Shadow>();
            panelShadow.effectColor = new Color(0f, 0f, 0f, 0.72f);
            panelShadow.effectDistance = new Vector2(0f, -5f);
            panelShadow.useGraphicAlpha = true;

            Transform p = _panelImage.transform;
            _titleLabel = HudBuilder.LabelAt(
                "UpgradeTitle",
                p,
                DzLocale.T("SELECT COMBAT UPGRADE"),
                30,
                new Color(0.91f, 0.96f, 0.99f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(24f, -18f), new Vector2(592f, 40f));

            _subtitleLabel = HudBuilder.LabelAt(
                "UpgradeSubtitle",
                p,
                DzLocale.T("CHOOSE ONE // ADAPT THE BUILD"),
                12,
                new Color(0.36f, 0.72f, 0.86f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(24f, -58f), new Vector2(592f, 18f));

            RerollButton = HudBuilder.Button(
                "UpgradeRerollButton",
                p,
                "REROLL  //  1 LEFT",
                15,
                new Color(0.030f, 0.045f, 0.055f, 0.98f),
                new Color(1.0f, 0.68f, 0.24f, 0.62f),
                new Color(0.120f, 0.090f, 0.035f, 0.98f),
                new Color(1.0f, 0.82f, 0.40f, 0.96f),
                new Color(0.30f, 0.20f, 0.07f, 1.0f),
                new Color(1.0f, 0.82f, 0.40f, 0.96f),
                new Color(1.0f, 0.80f, 0.42f, 1f),
                new Color(1.0f, 0.92f, 0.68f, 1f),
                Color.white,
                HudBuilder.DisabledBg,
                HudBuilder.DisabledBorder,
                HudBuilder.DisabledFont,
                1,
                6,
                out TextMeshProUGUI rerollLabel,
                out HudButtonVisual rerollVisual);
            RerollButtonLabel = rerollLabel;
            RerollVisual = rerollVisual;
            HudBuilder.PlaceTopCenter(RerollButton.GetComponent<RectTransform>(), 0f, 84f, 360f, 44f);
            RerollButton.onClick.AddListener(OnRerollPressed);

            for (int i = 0; i < CardCount; i++)
            {
                BuildCard(p, i);
            }

            UpdateRerollUi();
            _root.gameObject.SetActive(false);
        }

        private void BuildCard(Transform panel, int index)
        {
            float y = CardStartY + index * (CardHeight + CardGap);
            RectTransform cardRect = HudBuilder.TopCenter(
                "UpgradeCard_" + index,
                panel,
                0f,
                y,
                CardWidth,
                CardHeight,
                true);
            _cardRects[index] = cardRect;
            _cardGroups[index] = cardRect.gameObject.AddComponent<CanvasGroup>();

            Image border;
            Image card = HudBuilder.Panel(
                "CardPanel",
                cardRect,
                new Color(0.016f, 0.024f, 0.032f, 0.985f),
                new Color(0.58f, 0.42f, 1.0f, 0.70f),
                2,
                10,
                out border,
                true);
            card.rectTransform.offsetMin = Vector2.zero;
            card.rectTransform.offsetMax = Vector2.zero;
            _cardPanels[index] = card;

            Transform c = card.transform;
            _familyLabels[index] = HudBuilder.LabelAt(
                "FamilyLabel",
                c,
                DzLocale.T("UPGRADE"),
                12,
                new Color(0.58f, 0.42f, 1.0f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(14f, -10f), new Vector2(572f, 18f));

            Button glyph = HudBuilder.Button(
                "UpgradeGlyphButton_" + index,
                c,
                "◆",
                42,
                new Color(0.042f, 0.050f, 0.062f, 0.98f),
                new Color(0.58f, 0.42f, 1.0f, 0.46f),
                new Color(0.145f, 0.124f, 0.163f, 0.99f),
                new Color(0.58f, 0.42f, 1.0f, 0.96f),
                new Color(0.128f, 0.092f, 0.22f, 1.0f),
                new Color(0.58f, 0.42f, 1.0f, 0.96f),
                new Color(0.58f, 0.42f, 1.0f, 1f),
                Color.Lerp(new Color(0.58f, 0.42f, 1.0f, 1f), Color.white, 0.14f),
                Color.white,
                1,
                8,
                out TextMeshProUGUI glyphLabel,
                out HudButtonVisual glyphVisual);
            HudBuilder.PlaceTopLeft(glyph.GetComponent<RectTransform>(), 20f, 30f, 560f, 64f);
            int captured = index;
            glyph.onClick.AddListener(delegate { OnCardPressed(captured); });
            _cardButtons[index] = glyph;
            _glyphLabels[index] = glyphLabel;
            _glyphVisuals[index] = glyphVisual;

            _titleLabels[index] = HudBuilder.LabelAt(
                "TitleLabel",
                c,
                DzLocale.T("UPGRADE"),
                21,
                new Color(0.95f, 0.97f, 1.0f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(14f, -100f), new Vector2(572f, 28f));

            _detailLabels[index] = HudBuilder.LabelAt(
                "DetailLabel",
                c,
                string.Empty,
                15,
                new Color(0.72f, 0.82f, 0.89f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(14f, -130f), new Vector2(572f, 50f),
                true);
        }

        // ------------------------------------------------------------------
        // Presentation API
        // ------------------------------------------------------------------

        /// <summary>Shows already-resolved presentations (Main.gd parity: family may include "• BOOSTED").</summary>
        public void Show(IList<UpgradePresentation> items, int rerollsAvailable = 0)
        {
            Build();
            OfferCount = items != null ? items.Count : 0;
            _rerollsAvailable = Mathf.Max(0, rerollsAvailable);

            for (int i = 0; i < CardCount; i++)
            {
                UpgradePresentation presentation = items != null && i < items.Count ? items[i] : null;
                FillCard(i, presentation);
            }
            UpdateRerollUi();

            _root.SetAsLastSibling();
            _root.gameObject.SetActive(true);
            if (_group != null)
            {
                _group.alpha = 1f;
                _group.interactable = true;
                _group.blocksRaycasts = true;
            }
            if (PauseTimeOnShow)
            {
                if (!_pausedByMe)
                {
                    _previousTimeScale = Time.timeScale;
                    _pausedByMe = true;
                }
                Time.timeScale = 0f;
            }
            PlayEntryAnimation();
        }

        /// <summary>Convenience overload that resolves ids/affinity through UpgradeCatalog.Presentation.</summary>
        public void Show(IList<string> ids, string affinity, int rerollsAvailable = 0)
        {
            List<UpgradePresentation> presentations = new List<UpgradePresentation>();
            if (ids != null)
            {
                for (int i = 0; i < ids.Count; i++)
                {
                    UpgradePresentation presentation = UpgradeCatalog.Presentation(ids[i], affinity);
                    if (presentation != null)
                    {
                        presentations.Add(presentation);
                    }
                }
            }
            Show(presentations, rerollsAvailable);
        }

        private void FillCard(int index, UpgradePresentation presentation)
        {
            bool valid = presentation != null;
            string id = valid && !string.IsNullOrEmpty(presentation.Id) ? presentation.Id : "damage";
            string title = valid && !string.IsNullOrEmpty(presentation.Title) ? presentation.Title : DzLocale.T("UPGRADE");
            string detail = valid ? (presentation.Detail ?? string.Empty) : string.Empty;
            string family = valid && !string.IsNullOrEmpty(presentation.Family) ? presentation.Family : DzLocale.T("UPGRADE");
            bool evolution = valid && (presentation.Evolution || UpgradeCatalog.IsEvolution(id));
            bool boosted = valid && presentation.Boosted;
            string rarity = valid ? (presentation.Rarity ?? string.Empty) : string.Empty;

            string familyText = family;
            string rarityText = RarityLabel(rarity);
            if (!string.IsNullOrEmpty(rarityText))
            {
                familyText = family + "  //  " + rarityText;
            }
            if (boosted)
            {
                familyText = familyText + "  •  BOOSTED";
            }
            if (evolution && string.IsNullOrEmpty(rarityText))
            {
                familyText = family + "  //  EVOLUTION";
            }

            _familyLabels[index].text = familyText;
            _titleLabels[index].text = title;
            _detailLabels[index].text = detail;
            _glyphLabels[index].text = valid ? Glyph(id) : "◆";
            _cardButtons[index].interactable = valid;
            ApplyCardStyle(index, id, evolution);
            if (_glyphVisuals[index] != null)
            {
                _glyphVisuals[index].Refresh();
            }
        }

        private static string RarityLabel(string rarity)
        {
            if (string.IsNullOrEmpty(rarity))
            {
                return string.Empty;
            }
            switch (rarity.ToLowerInvariant())
            {
                case "common":
                    return DzLocale.T("COMMON");
                case "rare":
                    return DzLocale.T("RARE");
                case "epic":
                    return DzLocale.T("EPIC");
                default:
                    return DzLocale.T(rarity.ToUpperInvariant());
            }
        }

        private void ApplyCardStyle(int index, string id, bool evolution)
        {
            Color accent = AccentColor(id);
            Color cardBorder = new Color(accent.r, accent.g, accent.b, 0.70f);
            Color cardBg = new Color(
                0.016f + accent.r * 0.018f,
                0.024f + accent.g * 0.018f,
                0.032f + accent.b * 0.018f,
                0.985f);
            Color familyColor = accent;

            if (evolution)
            {
                cardBorder = new Color(1.0f, 0.78f, 0.28f, 0.95f);
                cardBg = new Color(0.035f, 0.028f, 0.014f, 0.985f);
                familyColor = new Color(1.0f, 0.86f, 0.42f, 1f);
            }

            Image card = _cardPanels[index];
            if (card != null)
            {
                card.color = cardBg;
                HudBuilder.SetPanelBorder(card, cardBorder, 2, 10);
            }
            if (_familyLabels[index] != null)
            {
                _familyLabels[index].color = familyColor;
            }
            if (_titleLabels[index] != null)
            {
                _titleLabels[index].color = Color.white;
            }

            if (_glyphVisuals[index] != null)
            {
                Color normal = new Color(
                    0.026f + accent.r * 0.026f,
                    0.036f + accent.g * 0.026f,
                    0.046f + accent.b * 0.026f,
                    0.98f);
                Color hover = new Color(
                    0.040f + accent.r * 0.18f,
                    0.048f + accent.g * 0.18f,
                    0.058f + accent.b * 0.18f,
                    0.99f);
                Color pressed = new Color(accent.r * 0.22f, accent.g * 0.22f, accent.b * 0.22f, 1.0f);
                _glyphVisuals[index].SetBackgroundColors(normal, hover, pressed);
                _glyphVisuals[index].SetBorderColors(
                    new Color(accent.r, accent.g, accent.b, 0.46f),
                    new Color(accent.r, accent.g, accent.b, 0.96f),
                    new Color(accent.r, accent.g, accent.b, 0.96f));
                _glyphVisuals[index].SetFontColors(accent, Color.Lerp(accent, Color.white, 0.14f), Color.white);
            }
        }

        private void UpdateRerollUi()
        {
            if (RerollButton == null)
            {
                return;
            }
            string reroll = DzLocale.T("REROLL");
            if (_rerollsAvailable > 0)
            {
                RerollButtonLabel.text = DzLocale.FormatRaw(
                    "%s  //  %d %s",
                    reroll,
                    _rerollsAvailable,
                    DzLocale.T("LEFT"));
            }
            else
            {
                RerollButtonLabel.text = DzLocale.FormatRaw(
                    "%s  //  %s",
                    reroll,
                    DzLocale.T("NONE LEFT"));
            }
            RerollButton.interactable = _rerollsAvailable > 0;
            if (RerollVisual != null)
            {
                RerollVisual.Refresh();
            }
        }

        public void SetRerollsAvailable(int count)
        {
            _rerollsAvailable = Mathf.Max(0, count);
            UpdateRerollUi();
        }

        private void OnCardPressed(int index)
        {
            UpgradeChosen?.Invoke(index);
        }

        private void OnRerollPressed()
        {
            if (_rerollsAvailable <= 0)
            {
                return;
            }
            _rerollsAvailable--;
            UpdateRerollUi();
            UpgradeRerollRequested?.Invoke();
        }

        // ------------------------------------------------------------------
        // Show / hide animation
        // ------------------------------------------------------------------

        private void PlayEntryAnimation()
        {
            StopEntryRoutine();
            if (!Application.isPlaying)
            {
                ResetTransforms();
                return;
            }
            if (_panelRect != null)
            {
                _panelRect.localScale = new Vector3(0.965f, 0.965f, 1f);
            }
            if (_panelGroup != null)
            {
                _panelGroup.alpha = 0f;
            }
            for (int i = 0; i < CardCount; i++)
            {
                if (_cardRects[i] != null)
                {
                    _cardRects[i].localScale = new Vector3(0.94f, 0.94f, 1f);
                }
                if (_cardGroups[i] != null)
                {
                    _cardGroups[i].alpha = 0f;
                }
            }
            _entryRoutine = StartCoroutine(EntryRoutine());
        }

        private void ResetTransforms()
        {
            if (_panelRect != null)
            {
                _panelRect.localScale = Vector3.one;
            }
            if (_panelGroup != null)
            {
                _panelGroup.alpha = 1f;
            }
            for (int i = 0; i < CardCount; i++)
            {
                if (_cardRects[i] != null)
                {
                    _cardRects[i].localScale = Vector3.one;
                }
                if (_cardGroups[i] != null)
                {
                    _cardGroups[i].alpha = 1f;
                }
            }
        }

        private IEnumerator EntryRoutine()
        {
            const float panelScaleDuration = 0.16f;
            const float panelAlphaDuration = 0.10f;
            const float cardScaleDuration = 0.16f;
            const float cardAlphaDuration = 0.11f;
            float total = 0.30f;
            float elapsed = 0f;
            while (elapsed < total)
            {
                elapsed += Time.unscaledDeltaTime;

                float panelScale = HudTween.OutBack(Mathf.Clamp01(elapsed / panelScaleDuration));
                float panelAlpha = HudTween.OutQuad(Mathf.Clamp01(elapsed / panelAlphaDuration));
                if (_panelRect != null)
                {
                    float s = Mathf.LerpUnclamped(0.965f, 1f, panelScale);
                    _panelRect.localScale = new Vector3(s, s, 1f);
                }
                if (_panelGroup != null)
                {
                    _panelGroup.alpha = panelAlpha;
                }

                for (int i = 0; i < CardCount; i++)
                {
                    float delay = 0.035f + i * 0.040f;
                    float local = elapsed - delay;
                    if (local < 0f)
                    {
                        continue;
                    }
                    float cardScale = HudTween.OutBack(Mathf.Clamp01(local / cardScaleDuration));
                    float cardAlpha = HudTween.OutQuad(Mathf.Clamp01(local / cardAlphaDuration));
                    if (_cardRects[i] != null)
                    {
                        float s = Mathf.LerpUnclamped(0.94f, 1f, cardScale);
                        _cardRects[i].localScale = new Vector3(s, s, 1f);
                    }
                    if (_cardGroups[i] != null)
                    {
                        _cardGroups[i].alpha = cardAlpha;
                    }
                }
                yield return null;
            }

            if (_panelRect != null)
            {
                _panelRect.localScale = Vector3.one;
            }
            if (_panelGroup != null)
            {
                _panelGroup.alpha = 1f;
            }
            for (int i = 0; i < CardCount; i++)
            {
                if (_cardRects[i] != null)
                {
                    _cardRects[i].localScale = Vector3.one;
                }
                if (_cardGroups[i] != null)
                {
                    _cardGroups[i].alpha = 1f;
                }
            }
            _entryRoutine = null;
        }

        private void StopEntryRoutine()
        {
            if (_entryRoutine != null)
            {
                StopCoroutine(_entryRoutine);
                _entryRoutine = null;
            }
        }

        public void Hide()
        {
            StopEntryRoutine();
            if (_root != null)
            {
                _root.gameObject.SetActive(false);
            }
            if (_panelRect != null)
            {
                _panelRect.localScale = Vector3.one;
            }
            if (_panelGroup != null)
            {
                _panelGroup.alpha = 1f;
            }
            for (int i = 0; i < CardCount; i++)
            {
                if (_cardRects[i] != null)
                {
                    _cardRects[i].localScale = Vector3.one;
                }
                if (_cardGroups[i] != null)
                {
                    _cardGroups[i].alpha = 1f;
                }
            }
            RestoreTimeScale();
        }

        private void RestoreTimeScale()
        {
            if (_pausedByMe)
            {
                Time.timeScale = _previousTimeScale;
                _pausedByMe = false;
            }
        }

        public void ApplyLargeText(bool enabled)
        {
            Build();
            HudStyle.ApplyLargeText(_root, enabled);
        }

        // ------------------------------------------------------------------
        // Godot glyph / accent tables (Hud.gd _upgrade_glyph / _upgrade_color)
        // ------------------------------------------------------------------

        public static string Glyph(string id)
        {
            switch (id)
            {
                case "damage": return "▲";
                case "rate": return "»»";
                case "speed": return "➤";
                case "health": return "+";
                case "projectile": return "◆";
                case "multishot": return "⋙";
                case "berserker": return "✦";
                case "overclock": return "⚡";
                case "fortress": return "⬢";
                case "scatter_protocol": return "⋰";
                case "rail_protocol": return "━";
                case "inferno_protocol": return "▲";
                case "cryo_protocol": return "◇";
                case "arc_protocol": return "⌁";
                case "pierce": return "↠";
                case "incendiary": return "♨";
                case "cryo": return "❄";
                case "chain": return "ϟ";
                case "splash": return "✹";
                case "crit": return "◎";
                case "giant": return "♛";
                case "vitality": return "+";
                case "fleet": return "➤";
                case "armor": return "⬢";
                case "regen": return "⊕";
                case "xp_gain": return "✦";
                case "magnet": return "◉";
                case "dash_servo": return "➤➤";
                case "siphon": return "♥";
                case "field_medic": return "✚";
                case "shock_dash": return "ϟ";
                case "storm_cyclone": return "✦";
                case "absolute_zero": return "❄";
                case "arc_breaker": return "ϟ";
                default: return "◆";
            }
        }

        public static Color AccentColor(string id)
        {
            switch (id)
            {
                case "damage":
                case "multishot":
                    return new Color(1.0f, 0.66f, 0.18f);
                case "rate":
                case "speed":
                    return new Color(0.18f, 0.86f, 1.0f);
                case "health":
                    return new Color(0.32f, 0.94f, 0.52f);
                case "projectile":
                    return new Color(0.76f, 0.82f, 1.0f);
                case "berserker":
                    return new Color(1.0f, 0.22f, 0.12f);
                case "overclock":
                    return new Color(1.0f, 0.82f, 0.18f);
                case "fortress":
                    return new Color(0.38f, 0.86f, 0.72f);
                case "scatter_protocol":
                    return new Color(1.0f, 0.56f, 0.18f);
                case "rail_protocol":
                    return new Color(0.72f, 0.58f, 1.0f);
                case "inferno_protocol":
                    return new Color(1.0f, 0.24f, 0.035f);
                case "cryo_protocol":
                    return new Color(0.30f, 0.90f, 1.0f);
                case "arc_protocol":
                    return new Color(0.64f, 0.42f, 1.0f);
                case "pierce":
                case "splash":
                    return new Color(1.0f, 0.60f, 0.16f);
                case "incendiary":
                    return new Color(1.0f, 0.28f, 0.10f);
                case "cryo":
                    return new Color(0.30f, 0.90f, 1.0f);
                case "chain":
                    return new Color(0.64f, 0.42f, 1.0f);
                case "crit":
                case "giant":
                    return new Color(1.0f, 0.82f, 0.36f);
                case "vitality":
                    return new Color(0.32f, 0.94f, 0.52f);
                case "fleet":
                    return new Color(0.18f, 0.86f, 1.0f);
                case "armor":
                    return new Color(0.68f, 0.78f, 0.88f);
                case "regen":
                    return new Color(0.42f, 0.96f, 0.64f);
                case "xp_gain":
                    return new Color(0.45f, 0.95f, 0.78f);
                case "magnet":
                    return new Color(0.92f, 0.86f, 0.32f);
                case "dash_servo":
                    return new Color(0.26f, 0.86f, 1.0f);
                case "siphon":
                    return new Color(0.30f, 0.92f, 0.68f);
                case "field_medic":
                    return new Color(0.40f, 0.96f, 0.66f);
                case "shock_dash":
                    return new Color(0.62f, 0.48f, 1.0f);
                case "storm_cyclone":
                    return new Color(1.0f, 0.78f, 0.22f);
                case "absolute_zero":
                    return new Color(0.36f, 0.94f, 1.0f);
                case "arc_breaker":
                    return new Color(0.72f, 0.52f, 1.0f);
                default:
                    return new Color(0.58f, 0.42f, 1.0f);
            }
        }
    }
}
