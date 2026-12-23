using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DeadlineZero.UI
{
    /// <summary>Handle to a runtime-built UGUI button with shared styling support.</summary>
    public sealed class DzButton
    {
        public RectTransform Root;
        public Button Button;
        public Image Border;
        public Image Background;
        public TextMeshProUGUI Label;
        public DzButtonSkin Skin;
        public LayoutElement Layout;

        public void SetText(string text)
        {
            if (Label != null)
            {
                Label.text = text ?? "";
            }
        }

        public void SetInteractable(bool value)
        {
            if (Button != null)
            {
                Button.interactable = value;
            }
            if (Skin != null)
            {
                Skin.Refresh();
            }
        }

        public void SetSelected(bool selected)
        {
            if (Skin != null)
            {
                Skin.SetSelected(selected);
            }
        }

        public void SetVisible(bool visible)
        {
            if (Root != null)
            {
                Root.gameObject.SetActive(visible);
            }
        }
    }

    /// <summary>Handle to a runtime-built rounded panel (border image + inset fill + content rect).</summary>
    public sealed class DzPanel
    {
        public RectTransform Root;
        public Image Border;
        public Image Background;
        public RectTransform Content;
        public float MarginLeft;
        public float MarginRight;
        public float MarginTop;
        public float MarginBottom;
    }

    /// <summary>
    /// Shared UI button visual state. Mirrors the Godot StyleBoxFlat normal/hover/pressed/disabled states
    /// without instancing materials (colors and rounded corner sprites are shared/cached).
    /// </summary>
    public sealed class DzButtonSkin : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        public Image BorderImage;
        public Image BackgroundImage;
        public TextMeshProUGUI Label;
        public Button Button;

        public Color NormalBg;
        public Color HoverBg;
        public Color PressedBg;
        public Color DisabledBg;
        public Color NormalBorder;
        public Color HoverBorder;
        public Color PressedBorder;
        public Color DisabledBorder;
        public Color NormalText;
        public Color HoverText;
        public Color PressedText;
        public Color DisabledText;

        public int Radius = 12;
        public int BorderWidth = 1;
        public int LeftBorderWidth = 1;
        public int BottomBorderWidth = 1;
        public bool Selected;

        private bool _hover;
        private bool _down;

        public void Configure(Button button, Image border, Image background, TextMeshProUGUI label, int radius)
        {
            Button = button;
            BorderImage = border;
            BackgroundImage = background;
            Label = label;
            Radius = radius;
        }

        public void SetSelected(bool selected)
        {
            if (Selected == selected)
            {
                return;
            }
            Selected = selected;
            Refresh();
        }

        public void SetTextColors(Color normal, Color hover, Color pressed)
        {
            NormalText = normal;
            HoverText = hover;
            PressedText = pressed;
            Refresh();
        }

        public void Refresh()
        {
            if (BorderImage == null || BackgroundImage == null)
            {
                return;
            }
            bool interactable = Button == null || Button.interactable;
            Color bg;
            Color border;
            Color text;
            int width;
            int left;
            int bottom;
            if (!interactable)
            {
                bg = DisabledBg;
                border = DisabledBorder;
                text = DisabledText;
                width = 1;
                left = 1;
                bottom = 1;
            }
            else if (Selected || _down)
            {
                bg = PressedBg;
                border = PressedBorder;
                text = PressedText;
                width = BorderWidth;
                left = LeftBorderWidth;
                bottom = BottomBorderWidth;
            }
            else if (_hover)
            {
                bg = HoverBg;
                border = HoverBorder;
                text = HoverText;
                width = BorderWidth;
                left = LeftBorderWidth;
                bottom = BottomBorderWidth;
            }
            else
            {
                bg = NormalBg;
                border = NormalBorder;
                text = NormalText;
                width = BorderWidth;
                left = LeftBorderWidth;
                bottom = BottomBorderWidth;
            }

            BorderImage.color = border;
            BorderImage.sprite = UiFactory.RoundedSprite(Radius);
            BorderImage.enabled = true;
            BackgroundImage.color = bg;
            BackgroundImage.sprite = UiFactory.RoundedSprite(Mathf.Max(0, Radius - Mathf.Max(1, width)));
            UiFactory.Stretch(BackgroundImage.rectTransform, left, width, width, bottom);
            if (Label != null)
            {
                Label.color = text;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hover = true;
            Refresh();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hover = false;
            _down = false;
            Refresh();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _down = true;
            Refresh();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _down = false;
            Refresh();
        }

        private void OnDisable()
        {
            _hover = false;
            _down = false;
        }
    }

    /// <summary>Applies Screen.safeArea to a full-stretch RectTransform and tracks orientation changes.</summary>
    public sealed class DzSafeAreaFitter : MonoBehaviour
    {
        private RectTransform _rect;
        private Rect _lastSafe;
        private int _lastWidth;
        private int _lastHeight;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            Apply();
        }

        private void OnEnable()
        {
            if (_rect == null)
            {
                _rect = GetComponent<RectTransform>();
            }
            Apply();
        }

        private void Update()
        {
            if (Screen.width != _lastWidth || Screen.height != _lastHeight || Screen.safeArea != _lastSafe)
            {
                Apply();
            }
        }

        public void Apply()
        {
            if (_rect == null)
            {
                _rect = GetComponent<RectTransform>();
            }
            if (_rect == null)
            {
                return;
            }
            int width = Screen.width;
            int height = Screen.height;
            if (width <= 0 || height <= 0)
            {
                _rect.anchorMin = Vector2.zero;
                _rect.anchorMax = Vector2.one;
                _rect.offsetMin = Vector2.zero;
                _rect.offsetMax = Vector2.zero;
                return;
            }
            Rect safe = Screen.safeArea;
            if (safe.width <= 0f || safe.height <= 0f)
            {
                safe = new Rect(0f, 0f, width, height);
            }
            _rect.anchorMin = new Vector2(safe.xMin / width, safe.yMin / height);
            _rect.anchorMax = new Vector2(safe.xMax / width, safe.yMax / height);
            _rect.offsetMin = Vector2.zero;
            _rect.offsetMax = Vector2.zero;
            _lastSafe = safe;
            _lastWidth = width;
            _lastHeight = height;
        }
    }

    /// <summary>
    /// UGUI/TextMeshPro factory and shared style tokens ported from godot/scripts/Home.gd.
    /// All rounded sprites, backdrop gradients, and materials are cached/shared.
    /// </summary>
    public static class UiFactory
    {
        public const float REFERENCE_WIDTH = 720f;
        public const float REFERENCE_HEIGHT = 1280f;
        public const float REFERENCE_MATCH = 0.5f;
        public const int DIORAMA_SIZE = 208;
        public const float BRIEFING_MIN_HEIGHT = 282f;
        public const float TABS_HEIGHT = 54f;
        public const float STATUS_HEIGHT = 32f;
        public const float UPGRADE_HEIGHT = 58f;
        public const float DEPLOY_HEIGHT = 78f;
        public const float CARD_SPACING = 10f;
        public const float COLUMN_SPACING = 14f;
        public const float MARGIN_LEFT = 20f;
        public const float MARGIN_RIGHT = 20f;
        public const float MARGIN_TOP = 24f;
        public const float MARGIN_BOTTOM = 24f;

        public static readonly Color Background = new Color(0.020f, 0.031f, 0.042f, 1f);
        public static readonly Color AccentCyan = new Color(0.18f, 0.82f, 1f, 1f);
        public static readonly Color AccentAmber = new Color(1f, 0.64f, 0.20f, 1f);
        public static readonly Color AccentDanger = new Color(1f, 0.36f, 0.24f, 1f);
        public static readonly Color TextMuted = new Color(0.52f, 0.64f, 0.72f, 1f);
        public static readonly Color TopRuleColor = new Color(0.12f, 0.72f, 0.92f, 0.78f);
        public static readonly Color KickerColor = new Color(0.34f, 0.72f, 0.86f, 1f);
        public static readonly Color TitleColor = new Color(0.94f, 0.98f, 1f, 1f);
        public static readonly Color ScrapBg = new Color(0.10f, 0.065f, 0.018f, 0.96f);
        public static readonly Color ScrapBorder = new Color(1f, 0.64f, 0.20f, 0.75f);
        public static readonly Color ScrapText = new Color(1f, 0.86f, 0.54f, 1f);
        public static readonly Color StatsText = new Color(0.74f, 0.85f, 0.92f, 1f);
        public static readonly Color BriefingKicker = new Color(0.38f, 0.72f, 0.84f, 1f);
        public static readonly Color BriefingBody = new Color(0.70f, 0.81f, 0.88f, 1f);
        public static readonly Color FieldIntelBg = new Color(0.014f, 0.030f, 0.040f, 0.86f);
        public static readonly Color FieldIntelBorder = new Color(0.12f, 0.42f, 0.56f, 0.46f);
        public static readonly Color FieldIntelTitleColor = new Color(0.52f, 0.88f, 0.98f, 1f);
        public static readonly Color FieldIntelBodyColor = new Color(0.82f, 0.90f, 0.95f, 1f);
        public static readonly Color PanelBorderColor = new Color(0.18f, 0.82f, 1f, 0.55f);
        public static readonly Color PanelDarkBg = new Color(0.010f, 0.022f, 0.032f, 0.98f);
        public static readonly Color HeadingCyan = new Color(0.52f, 0.90f, 1f, 1f);
        public static readonly Color HeadingGold = new Color(1f, 0.82f, 0.36f, 1f);
        public static readonly Color HeadingMuted = new Color(0.52f, 0.74f, 0.84f, 1f);
        public static readonly Color HeadingSubtitleMuted = new Color(0.62f, 0.74f, 0.82f, 1f);
        public static readonly Color CodexAccent = new Color(1f, 0.78f, 0.22f, 1f);
        public static readonly Color MilestoneGold = new Color(1f, 0.78f, 0.34f, 1f);
        public static readonly Color MilestoneLocked = new Color(0.38f, 0.48f, 0.56f, 1f);

        /// <summary>Large-text scale matching DZTextScale.apply (1.14 for font sizes below 48).</summary>
        public static float TextScaleFactor = 1f;

        public static bool LargeText
        {
            get { return TextScaleFactor > 1.0001f; }
        }

        /// <summary>Optional hook for the future audio director; called with a clip base name (e.g. "ui_upgrade_confirm").</summary>
        public static Func<string, AudioClip> AudioClipResolver;

        private static TMP_FontAsset _fontAsset;
        private static readonly Dictionary<int, Sprite> RoundedSprites = new Dictionary<int, Sprite>();
        private static readonly Dictionary<string, Sprite> BackdropSprites = new Dictionary<string, Sprite>();
        private static Sprite _whiteSprite;

        public static int ScaledFontSize(int baseSize)
        {
            if (baseSize > 0 && baseSize < 48 && TextScaleFactor > 1.0001f)
            {
                return Mathf.RoundToInt(baseSize * TextScaleFactor);
            }
            return baseSize;
        }

        public static Color WithAlpha(Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }

        public static Color Lighten(Color color, float amount)
        {
            return new Color(
                Mathf.Clamp01(color.r + (1f - color.r) * amount),
                Mathf.Clamp01(color.g + (1f - color.g) * amount),
                Mathf.Clamp01(color.b + (1f - color.b) * amount),
                color.a);
        }

        public static TMP_FontAsset FontAsset
        {
            get
            {
                if (_fontAsset != null)
                {
                    return _fontAsset;
                }
                try
                {
                    _fontAsset = TMP_Settings.defaultFontAsset;
                }
                catch (Exception)
                {
                    _fontAsset = null;
                }
                if (_fontAsset == null)
                {
                    try
                    {
                        _fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
                    }
                    catch (Exception)
                    {
                        _fontAsset = null;
                    }
                }
                if (_fontAsset == null)
                {
                    try
                    {
                        Font osFont = Font.CreateDynamicFontFromOSFont(
                            new[] { "Liberation Sans", "DejaVu Sans", "Arial", "Roboto" }, 32);
                        if (osFont == null)
                        {
                            osFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                        }
                        if (osFont == null)
                        {
                            osFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
                        }
                        if (osFont != null)
                        {
                            _fontAsset = TMP_FontAsset.CreateFontAsset(osFont);
                        }
                    }
                    catch (Exception)
                    {
                        _fontAsset = null;
                    }
                }
                return _fontAsset;
            }
        }

        public static Sprite RoundedSprite(int radius)
        {
            radius = Mathf.Clamp(radius, 0, 48);
            Sprite cached;
            if (RoundedSprites.TryGetValue(radius, out cached) && cached != null)
            {
                return cached;
            }
            int size = radius <= 0 ? 8 : radius * 2 + 4;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = radius <= 0 ? "DZ_WhiteSprite" : "DZ_Rounded_" + radius;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            texture.hideFlags = HideFlags.HideAndDontSave;
            Color32[] pixels = new Color32[size * size];
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float alpha = 1f;
                    if (radius > 0)
                    {
                        float px = x + 0.5f;
                        float py = y + 0.5f;
                        float qx = Mathf.Abs(px - half) - (half - radius);
                        float qy = Mathf.Abs(py - half) - (half - radius);
                        float outsideX = Mathf.Max(qx, 0f);
                        float outsideY = Mathf.Max(qy, 0f);
                        float distance = Mathf.Sqrt(outsideX * outsideX + outsideY * outsideY)
                            + Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;
                        alpha = Mathf.Clamp01(0.5f - distance);
                    }
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                radius > 0 ? new Vector4(radius, radius, radius, radius) : Vector4.zero);
            sprite.name = texture.name;
            sprite.hideFlags = HideFlags.HideAndDontSave;
            RoundedSprites[radius] = sprite;
            if (radius == 0)
            {
                _whiteSprite = sprite;
            }
            return sprite;
        }

        public static Sprite WhiteSprite
        {
            get
            {
                if (_whiteSprite != null)
                {
                    return _whiteSprite;
                }
                return RoundedSprite(0);
            }
        }

        /// <summary>Cached vertical stage-tinted backdrop gradient (stand-in for home_backdrop.gdshader).</summary>
        public static Sprite BackdropSprite(Color background, Color fog, Color accent, string cacheKey)
        {
            string key = string.IsNullOrEmpty(cacheKey)
                ? ColorKey(background) + "|" + ColorKey(fog) + "|" + ColorKey(accent)
                : cacheKey;
            Sprite cached;
            if (BackdropSprites.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            const int width = 48;
            const int height = 96;
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.name = "DZ_Backdrop_" + key;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            texture.hideFlags = HideFlags.HideAndDontSave;
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                float v = height > 1 ? (float)y / (height - 1) : 0f;
                for (int x = 0; x < width; x++)
                {
                    float u = width > 1 ? (float)x / (width - 1) : 0.5f;
                    Color baseColor = Color.Lerp(background, fog, 0.22f + 0.48f * v);
                    float horizontal = Mathf.Abs(u - 0.5f) * 2f;
                    float glow = Mathf.Clamp01(1f - horizontal) * (0.30f + 0.55f * v) * 0.16f;
                    float vignette = Mathf.Clamp01(1f - horizontal * horizontal * 0.45f);
                    Color color = baseColor + accent * glow;
                    color.r *= vignette;
                    color.g *= vignette;
                    color.b *= vignette;
                    color.a = 1f;
                    pixels[y * width + x] = color;
                }
            }
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
            sprite.name = texture.name;
            sprite.hideFlags = HideFlags.HideAndDontSave;
            BackdropSprites[key] = sprite;
            return sprite;
        }

        private static string ColorKey(Color color)
        {
            return Mathf.RoundToInt(color.r * 255f) + "_" +
                   Mathf.RoundToInt(color.g * 255f) + "_" +
                   Mathf.RoundToInt(color.b * 255f) + "_" +
                   Mathf.RoundToInt(color.a * 255f);
        }

        public static Canvas CreateCanvas(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.layer = LayerMask.NameToLayer("UI");
            if (go.layer < 0)
            {
                go.layer = 5;
            }
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
            }
            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;
            CanvasScaler scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(REFERENCE_WIDTH, REFERENCE_HEIGHT);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = REFERENCE_MATCH;
            scaler.referencePixelsPerUnit = 100f;
            EnsureEventSystem(parent);
            return canvas;
        }

        public static void EnsureEventSystem(Transform parent)
        {
            if (EventSystem.current != null)
            {
                return;
            }
            EventSystem existing = UnityEngine.Object.FindFirstObjectByType<EventSystem>();
            if (existing != null)
            {
                return;
            }
            GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
            }
        }

        public static RectTransform CreateRect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.layer = LayerMask.NameToLayer("UI");
            if (go.layer < 0)
            {
                go.layer = 5;
            }
            RectTransform rect = go.GetComponent<RectTransform>();
            if (parent != null)
            {
                rect.SetParent(parent, false);
            }
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
            rect.localScale = Vector3.one;
            rect.localRotation = Quaternion.identity;
            return rect;
        }

        public static void Stretch(RectTransform rect, float left = 0f, float right = 0f, float top = 0f, float bottom = 0f)
        {
            if (rect == null)
            {
                return;
            }
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }

        public static RectTransform CreateSafeAreaRoot(string name, Transform parent)
        {
            RectTransform rect = CreateRect(name, parent);
            Stretch(rect);
            rect.gameObject.AddComponent<DzSafeAreaFitter>();
            return rect;
        }

        public static Image CreateImage(Transform parent, string name, Color color, bool raycastTarget = false, int radius = 0, bool stretch = true)
        {
            RectTransform rect = CreateRect(name, parent);
            if (stretch)
            {
                Stretch(rect);
            }
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = RoundedSprite(radius);
            image.type = radius > 0 ? Image.Type.Sliced : Image.Type.Simple;
            image.color = color;
            image.raycastTarget = raycastTarget;
            return image;
        }

        public static DzPanel CreatePanel(
            Transform parent,
            string name,
            Color background,
            Color border,
            int borderWidth,
            int radius,
            float marginLeft = 14f,
            float marginRight = 14f,
            float marginTop = 8f,
            float marginBottom = 8f,
            int leftBorderWidth = -1,
            int bottomBorderWidth = -1)
        {
            RectTransform root = CreateRect(name, parent);
            Image borderImage = root.gameObject.AddComponent<Image>();
            borderImage.sprite = RoundedSprite(radius);
            borderImage.type = Image.Type.Sliced;
            borderImage.color = border;
            borderImage.raycastTarget = false;

            RectTransform fillRect = CreateRect("Fill", root);
            Image fillImage = fillRect.gameObject.AddComponent<Image>();
            fillImage.sprite = RoundedSprite(Mathf.Max(0, radius - Mathf.Max(1, borderWidth)));
            fillImage.type = Image.Type.Sliced;
            fillImage.color = background;
            fillImage.raycastTarget = false;

            RectTransform content = CreateRect("Content", root);
            Stretch(content, marginLeft, marginRight, marginTop, marginBottom);
            content.SetAsLastSibling();

            DzPanel panel = new DzPanel
            {
                Root = root,
                Border = borderImage,
                Background = fillImage,
                Content = content,
                MarginLeft = marginLeft,
                MarginRight = marginRight,
                MarginTop = marginTop,
                MarginBottom = marginBottom
            };
            ApplyPanelStyle(panel, background, border, borderWidth, radius, leftBorderWidth, bottomBorderWidth);
            return panel;
        }

        public static void ApplyPanelStyle(
            DzPanel panel,
            Color background,
            Color border,
            int borderWidth,
            int radius,
            int leftBorderWidth = -1,
            int bottomBorderWidth = -1)
        {
            if (panel == null || panel.Root == null)
            {
                return;
            }
            if (panel.Border != null)
            {
                panel.Border.color = border;
                panel.Border.sprite = RoundedSprite(radius);
                panel.Border.enabled = borderWidth > 0 || leftBorderWidth > 0 || bottomBorderWidth > 0;
            }
            if (panel.Background != null)
            {
                int left = leftBorderWidth >= 0 ? leftBorderWidth : borderWidth;
                int bottom = bottomBorderWidth >= 0 ? bottomBorderWidth : borderWidth;
                panel.Background.color = background;
                panel.Background.sprite = RoundedSprite(Mathf.Max(0, radius - Mathf.Max(1, borderWidth)));
                Stretch(panel.Background.rectTransform, left, borderWidth, borderWidth, bottom);
            }
            if (panel.Content != null)
            {
                Stretch(panel.Content, panel.MarginLeft, panel.MarginRight, panel.MarginTop, panel.MarginBottom);
            }
        }

        public static TextMeshProUGUI CreateLabel(
            Transform parent,
            string name,
            string text,
            int fontSize,
            Color color,
            TextAlignmentOptions alignment = TextAlignmentOptions.TopLeft,
            bool wrap = false,
            float lineSpacingPx = 0f,
            bool autoSize = false,
            float autoSizeMin = 10f)
        {
            RectTransform rect = CreateRect(name, parent);
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            TMP_FontAsset font = FontAsset;
            if (font != null)
            {
                label.font = font;
            }
            int scaledSize = ScaledFontSize(fontSize);
            label.fontSize = scaledSize;
            label.color = color;
            label.alignment = alignment;
            label.enableWordWrapping = wrap;
            label.overflowMode = TextOverflowModes.Overflow;
            label.richText = false;
            label.raycastTarget = false;
            label.text = text ?? "";
            if (lineSpacingPx > 0f && fontSize > 0)
            {
                label.lineSpacing = lineSpacingPx / (float)fontSize * 100f;
            }
            if (autoSize)
            {
                label.enableAutoSizing = true;
                label.fontSizeMin = Mathf.Max(8f, autoSizeMin);
                label.fontSizeMax = scaledSize;
            }
            return label;
        }

        public static DzButton CreateButton(
            Transform parent,
            string name,
            string text,
            int fontSize,
            float minHeight,
            Color accent,
            bool primary,
            Action onClick,
            float padH = 14f,
            float padV = 8f)
        {
            DzButton button = CreateBaseButton(parent, name, text, fontSize, minHeight, accent, onClick, padH, padV, false);
            if (primary)
            {
                StylePrimaryButton(button, accent);
            }
            else
            {
                StyleButton(button, accent);
            }
            return button;
        }

        public static DzButton CreateCardButton(
            Transform parent,
            string name,
            string text,
            Color accent,
            bool selected,
            bool locked,
            float minHeight,
            Action onClick)
        {
            DzButton button = CreateBaseButton(parent, name, text, 17, minHeight, accent, onClick, 14f, 8f, true);
            StyleCard(button, accent, selected, locked);
            return button;
        }

        private static DzButton CreateBaseButton(
            Transform parent,
            string name,
            string text,
            int fontSize,
            float minHeight,
            Color accent,
            Action onClick,
            float padH,
            float padV,
            bool card)
        {
            RectTransform root = CreateRect(name, parent);
            Image border = root.gameObject.AddComponent<Image>();
            border.sprite = RoundedSprite(12);
            border.type = Image.Type.Sliced;
            border.raycastTarget = true;
            Button unityButton = root.gameObject.AddComponent<Button>();
            unityButton.targetGraphic = border;
            unityButton.transition = Selectable.Transition.None;
            Navigation navigation = unityButton.navigation;
            navigation.mode = Navigation.Mode.None;
            unityButton.navigation = navigation;
            if (onClick != null)
            {
                unityButton.onClick.AddListener(() => onClick());
            }

            RectTransform fillRect = CreateRect("Fill", root);
            Stretch(fillRect, 1f, 1f, 1f, 1f);
            Image fill = fillRect.gameObject.AddComponent<Image>();
            fill.sprite = RoundedSprite(11);
            fill.type = Image.Type.Sliced;
            fill.raycastTarget = false;

            TextMeshProUGUI label = CreateLabel(
                root,
                "Label",
                text,
                fontSize,
                Color.white,
                card ? TextAlignmentOptions.Left : TextAlignmentOptions.Center,
                card,
                0f,
                true,
                card ? 10f : 8f);
            Stretch(label.rectTransform, padH, padH, padV, padV);

            LayoutElement layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = minHeight;
            layout.preferredHeight = minHeight;
            layout.flexibleHeight = 0f;
            layout.minWidth = 0f;
            layout.preferredWidth = 0f;
            layout.flexibleWidth = 1f;

            DzButtonSkin skin = root.gameObject.AddComponent<DzButtonSkin>();
            skin.Configure(unityButton, border, fill, label, 12);

            DzButton widget = new DzButton
            {
                Root = root,
                Button = unityButton,
                Border = border,
                Background = fill,
                Label = label,
                Skin = skin,
                Layout = layout
            };
            return widget;
        }

        public static void StyleButton(DzButton button, Color accent)
        {
            if (button == null || button.Skin == null)
            {
                return;
            }
            DzButtonSkin skin = button.Skin;
            skin.Radius = 12;
            skin.BorderWidth = 1;
            skin.LeftBorderWidth = 1;
            skin.BottomBorderWidth = 2;
            skin.NormalBg = new Color(0.035f, 0.058f, 0.074f, 0.98f);
            skin.NormalBorder = WithAlpha(accent, 0.55f);
            skin.HoverBg = new Color(
                0.030f + accent.r * 0.16f,
                0.050f + accent.g * 0.16f,
                0.062f + accent.b * 0.16f,
                1f);
            skin.HoverBorder = WithAlpha(accent, 0.95f);
            skin.PressedBg = new Color(accent.r * 0.30f, accent.g * 0.30f, accent.b * 0.30f, 1f);
            skin.PressedBorder = WithAlpha(accent, 0.95f);
            skin.DisabledBg = new Color(0.022f, 0.030f, 0.038f, 0.96f);
            skin.DisabledBorder = new Color(0.20f, 0.26f, 0.30f, 0.45f);
            skin.NormalText = new Color(0.88f, 0.95f, 0.99f, 1f);
            skin.HoverText = Color.white;
            skin.PressedText = Color.white;
            skin.DisabledText = new Color(0.42f, 0.48f, 0.52f, 1f);
            skin.Selected = false;
            skin.Refresh();
        }

        public static void StylePrimaryButton(DzButton button, Color accent)
        {
            if (button == null || button.Skin == null)
            {
                return;
            }
            DzButtonSkin skin = button.Skin;
            skin.Radius = 14;
            skin.BorderWidth = 2;
            skin.LeftBorderWidth = 2;
            skin.BottomBorderWidth = 3;
            skin.NormalBg = new Color(accent.r * 0.42f, accent.g * 0.68f, accent.b * 0.78f, 1f);
            skin.NormalBorder = Lighten(accent, 0.26f);
            skin.HoverBg = new Color(accent.r * 0.55f, accent.g * 0.82f, accent.b * 0.92f, 1f);
            skin.HoverBorder = new Color(0.86f, 0.98f, 1f, 1f);
            skin.PressedBg = new Color(accent.r * 0.32f, accent.g * 0.54f, accent.b * 0.64f, 1f);
            skin.PressedBorder = new Color(0.86f, 0.98f, 1f, 1f);
            skin.DisabledBg = new Color(0.022f, 0.030f, 0.038f, 0.96f);
            skin.DisabledBorder = new Color(0.20f, 0.26f, 0.30f, 0.45f);
            skin.NormalText = new Color(0.015f, 0.055f, 0.075f, 1f);
            skin.HoverText = new Color(0.005f, 0.025f, 0.040f, 1f);
            skin.PressedText = new Color(0.005f, 0.025f, 0.040f, 1f);
            skin.DisabledText = new Color(0.42f, 0.48f, 0.52f, 1f);
            skin.Selected = false;
            skin.Refresh();
        }

        public static void StyleCard(DzButton button, Color accent, bool selected, bool locked)
        {
            if (button == null || button.Skin == null)
            {
                return;
            }
            DzButtonSkin skin = button.Skin;
            Color baseBg = new Color(0.035f, 0.058f, 0.074f, 0.98f);
            if (selected)
            {
                baseBg = new Color(
                    0.020f + accent.r * 0.13f,
                    0.030f + accent.g * 0.13f,
                    0.038f + accent.b * 0.13f,
                    0.99f);
            }
            int borderWidth = selected ? 2 : 1;
            skin.Radius = 12;
            skin.BorderWidth = borderWidth;
            skin.LeftBorderWidth = 4;
            skin.BottomBorderWidth = borderWidth;
            skin.NormalBg = baseBg;
            skin.NormalBorder = WithAlpha(accent, selected ? 0.88f : (locked ? 0.26f : 0.45f));
            skin.HoverBg = Lighten(baseBg, 0.08f);
            skin.HoverBorder = WithAlpha(accent, locked ? 0.42f : 0.92f);
            skin.PressedBg = new Color(accent.r * 0.24f, accent.g * 0.24f, accent.b * 0.24f, 1f);
            skin.PressedBorder = WithAlpha(accent, locked ? 0.42f : 0.92f);
            skin.DisabledBg = new Color(0.022f, 0.030f, 0.038f, 0.96f);
            skin.DisabledBorder = new Color(0.20f, 0.26f, 0.30f, 0.45f);
            skin.NormalText = locked ? new Color(0.62f, 0.70f, 0.76f, 1f) : new Color(0.90f, 0.96f, 1f, 1f);
            skin.HoverText = locked ? new Color(0.78f, 0.84f, 0.88f, 1f) : Color.white;
            skin.PressedText = skin.HoverText;
            skin.DisabledText = new Color(0.42f, 0.48f, 0.52f, 1f);
            skin.Selected = false;
            skin.Refresh();
        }

        public static LayoutElement SetLayoutElement(
            RectTransform rect,
            float minHeight = -1f,
            float preferredHeight = -1f,
            float flexibleHeight = -1f,
            float minWidth = -1f,
            float preferredWidth = -1f,
            float flexibleWidth = -1f)
        {
            if (rect == null)
            {
                return null;
            }
            LayoutElement element = rect.GetComponent<LayoutElement>();
            if (element == null)
            {
                element = rect.gameObject.AddComponent<LayoutElement>();
                element.minWidth = -1f;
                element.preferredWidth = -1f;
                element.flexibleWidth = -1f;
                element.minHeight = -1f;
                element.preferredHeight = -1f;
                element.flexibleHeight = -1f;
            }
            if (minHeight >= 0f) element.minHeight = minHeight;
            if (preferredHeight >= 0f) element.preferredHeight = preferredHeight;
            if (flexibleHeight >= 0f) element.flexibleHeight = flexibleHeight;
            if (minWidth >= 0f) element.minWidth = minWidth;
            if (preferredWidth >= 0f) element.preferredWidth = preferredWidth;
            if (flexibleWidth >= 0f) element.flexibleWidth = flexibleWidth;
            return element;
        }

        public static VerticalLayoutGroup AddVerticalLayout(
            RectTransform rect,
            float spacing,
            TextAnchor alignment = TextAnchor.UpperLeft,
            bool controlHeight = true,
            bool forceExpandHeight = false,
            bool controlWidth = true,
            bool forceExpandWidth = true,
            RectOffset padding = null)
        {
            VerticalLayoutGroup group = rect.gameObject.AddComponent<VerticalLayoutGroup>();
            group.spacing = spacing;
            group.padding = padding ?? new RectOffset(0, 0, 0, 0);
            group.childAlignment = alignment;
            group.childControlWidth = controlWidth;
            group.childControlHeight = controlHeight;
            group.childForceExpandWidth = forceExpandWidth;
            group.childForceExpandHeight = forceExpandHeight;
            return group;
        }

        public static HorizontalLayoutGroup AddHorizontalLayout(
            RectTransform rect,
            float spacing,
            TextAnchor alignment = TextAnchor.MiddleLeft,
            bool controlWidth = true,
            bool forceExpandWidth = false,
            bool controlHeight = true,
            bool forceExpandHeight = false,
            RectOffset padding = null)
        {
            HorizontalLayoutGroup group = rect.gameObject.AddComponent<HorizontalLayoutGroup>();
            group.spacing = spacing;
            group.padding = padding ?? new RectOffset(0, 0, 0, 0);
            group.childAlignment = alignment;
            group.childControlWidth = controlWidth;
            group.childControlHeight = controlHeight;
            group.childForceExpandWidth = forceExpandWidth;
            group.childForceExpandHeight = forceExpandHeight;
            return group;
        }

        public static float MeasureTextHeight(TextMeshProUGUI label, float width)
        {
            if (label == null)
            {
                return 0f;
            }
            Vector2 preferred = label.GetPreferredValues(label.text ?? "", width, 0f);
            return preferred.y;
        }

        public static AudioClip ResolveAudioClip(string clipName)
        {
            if (AudioClipResolver != null)
            {
                AudioClip resolved = AudioClipResolver(clipName);
                if (resolved != null)
                {
                    return resolved;
                }
            }
            if (string.IsNullOrEmpty(clipName))
            {
                return null;
            }
            AudioClip clip = Resources.Load<AudioClip>("Audio/Authored/" + clipName);
            if (clip == null)
            {
                clip = Resources.Load<AudioClip>("DeadlineZero/Audio/" + clipName);
            }
            return clip;
        }

        public static void DestroyChildren(Transform parent)
        {
            if (parent == null)
            {
                return;
            }
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Transform child = parent.GetChild(i);
                child.gameObject.SetActive(false);
                if (Application.isPlaying)
                {
                    UnityEngine.Object.Destroy(child.gameObject);
                }
                else
                {
                    UnityEngine.Object.DestroyImmediate(child.gameObject);
                }
            }
        }
    }
}
