using System;
using System.Collections;
using System.Collections.Generic;
using DeadlineZero.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DeadlineZero.UI
{
    /// <summary>
    /// Self-contained UGUI/TMP style helpers for the combat HUD, pause, upgrade choice and run-end
    /// screens. Mirrors the Godot StyleBoxFlat look (rounded backgrounds, borders, crisp flat
    /// colours) without depending on the shared UiFactory.
    /// </summary>
    public static class HudStyle
    {
        public const float DESIGN_WIDTH = 720f;
        public const float DESIGN_HEIGHT = 1280f;

        public static readonly Color AccentCyan = new Color(0.20f, 0.82f, 1f, 1f);
        public static readonly Color AccentAmber = new Color(1f, 0.68f, 0.24f, 1f);
        public static readonly Color TextPrimary = new Color(0.90f, 0.95f, 0.98f, 1f);
        public static readonly Color TextDim = new Color(0.44f, 0.55f, 0.62f, 1f);
        public static readonly Color Danger = new Color(1f, 0.31f, 0.16f, 1f);
        public static readonly Color Success = new Color(0.32f, 0.95f, 0.72f, 1f);

        private static readonly Dictionary<string, Sprite> SpriteCache = new Dictionary<string, Sprite>(StringComparer.Ordinal);
        private static TMP_FontAsset _defaultFont;
        private static bool _fontResolved;

        public static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }

        public static Color Lighten(Color color, float amount)
        {
            return Color.Lerp(color, Color.white, amount);
        }

        public static Color Darken(Color color, float amount)
        {
            return Color.Lerp(color, Color.black, amount);
        }

        public static Color Multiply(Color color, Color tint)
        {
            return new Color(color.r * tint.r, color.g * tint.g, color.b * tint.b, color.a * tint.a);
        }

        /// <summary>Top safe-area inset expressed in 720x1280 design pixels.</summary>
        public static float SafeTopPixels()
        {
            try
            {
                float height = Screen.height;
                if (height <= 0f)
                {
                    return 0f;
                }
                Rect safe = Screen.safeArea;
                if (safe.height <= 0f)
                {
                    return 0f;
                }
                float topInsetPixels = Mathf.Max(0f, height - safe.yMax);
                return topInsetPixels / height * DESIGN_HEIGHT;
            }
            catch (Exception)
            {
                return 0f;
            }
        }

        /// <summary>Godot's <c>16.0 + _safe_top_px()</c> HUD top offset.</summary>
        public static float SafeTop()
        {
            return 16f + SafeTopPixels();
        }

        /// <summary>Bottom safe-area inset expressed in 720x1280 design pixels.</summary>
        public static float SafeBottomPixels()
        {
            try
            {
                float height = Screen.height;
                if (height <= 0f)
                {
                    return 0f;
                }
                Rect safe = Screen.safeArea;
                if (safe.height <= 0f)
                {
                    return 0f;
                }
                float bottomInsetPixels = Mathf.Max(0f, safe.yMin);
                return bottomInsetPixels / height * DESIGN_HEIGHT;
            }
            catch (Exception)
            {
                return 0f;
            }
        }

        /// <summary>Godot's <c>22.0 + _safe_bottom_px()</c> HUD bottom offset.</summary>
        public static float SafeBottom()
        {
            return 22f + SafeBottomPixels();
        }

        /// <summary>
        /// Finds the canvas in the host hierarchy or creates a 720x1280 Screen Space Overlay
        /// canvas (plus GraphicRaycaster and a legacy InputModule EventSystem) when absent.
        /// </summary>
        public static Canvas EnsureCanvas(GameObject host)
        {
            EnsureEventSystem();
            if (host != null)
            {
                Canvas parentCanvas = host.GetComponentInParent<Canvas>();
                if (parentCanvas != null)
                {
                    return parentCanvas;
                }
            }

            GameObject canvasGo = new GameObject("DzHudCanvas", typeof(RectTransform));
            if (host != null)
            {
                canvasGo.transform.SetParent(host.transform, false);
            }
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            canvas.pixelPerfect = false;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(DESIGN_WIDTH, DESIGN_HEIGHT);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            scaler.referencePixelsPerUnit = 100f;

            canvasGo.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            EventSystem existing = UnityEngine.Object.FindFirstObjectByType<EventSystem>();
            if (existing != null)
            {
                return;
            }
            GameObject go = new GameObject("DzEventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            go.transform.SetAsLastSibling();
        }

        public static TMP_FontAsset DefaultFont()
        {
            if (_fontResolved)
            {
                return _defaultFont;
            }
            _fontResolved = true;
            try
            {
                _defaultFont = TMP_Settings.defaultFontAsset;
            }
            catch (Exception)
            {
                _defaultFont = null;
            }
            if (_defaultFont == null)
            {
                try
                {
                    _defaultFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
                }
                catch (Exception)
                {
                    _defaultFont = null;
                }
            }
            return _defaultFont;
        }

        public static void ApplyLabelStyle(
            TextMeshProUGUI label,
            int fontSize,
            Color color,
            TextAlignmentOptions alignment,
            bool wrap,
            float outlineWidth = 0f,
            Color? outlineColor = null)
        {
            if (label == null)
            {
                return;
            }
            TMP_FontAsset font = DefaultFont();
            if (font != null)
            {
                label.font = font;
            }
            label.fontSize = fontSize;
            label.color = color;
            label.alignment = alignment;
            label.enableWordWrapping = wrap;
            label.richText = false;
            label.raycastTarget = false;
            label.overflowMode = TextOverflowModes.Overflow;
            if (outlineWidth > 0f)
            {
                label.outlineWidth = outlineWidth;
                label.outlineColor = outlineColor ?? new Color(0f, 0f, 0f, 0.9f);
            }
        }

        public static void SetNavigationNone(Selectable selectable)
        {
            if (selectable == null)
            {
                return;
            }
            Navigation navigation = selectable.navigation;
            navigation.mode = Navigation.Mode.None;
            selectable.navigation = navigation;
        }

        // ------------------------------------------------------------------
        // Procedural rounded / outline / circle / arc sprites
        // ------------------------------------------------------------------

        public static Sprite RoundedSprite(int radius)
        {
            radius = Mathf.Max(0, radius);
            string key = "round_fill_" + radius;
            Sprite cached;
            if (SpriteCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            int pad = 2;
            int size = (radius + pad) * 2 + 2;
            int borderPx = radius + pad;
            float half = size * 0.5f;
            float extent = half - 1f;
            float r = Mathf.Min(radius, extent);
            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = x + 0.5f - half;
                    float py = y + 0.5f - half;
                    float qx = Mathf.Abs(px) - (extent - r);
                    float qy = Mathf.Abs(py) - (extent - r);
                    float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
                    float d = outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
                    float alpha = Mathf.Clamp01(0.5f - d);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            Sprite sprite = BuildSprite(pixels, size, size, new Vector4(borderPx, borderPx, borderPx, borderPx));
            SpriteCache[key] = sprite;
            return sprite;
        }

        public static Sprite RoundedOutlineSprite(int radius, int width)
        {
            radius = Mathf.Max(0, radius);
            width = Mathf.Max(1, width);
            string key = "round_outline_" + radius + "_" + width;
            Sprite cached;
            if (SpriteCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            int pad = 2;
            int size = (radius + pad) * 2 + 2;
            int borderPx = radius + pad;
            float half = size * 0.5f;
            float extent = half - 1f;
            float outerR = Mathf.Min(radius, extent);
            float innerExtent = Mathf.Max(extent - width, 0.5f);
            float innerR = Mathf.Max(outerR - width, 0f);
            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = x + 0.5f - half;
                    float py = y + 0.5f - half;
                    float qx = Mathf.Abs(px) - (extent - outerR);
                    float qy = Mathf.Abs(py) - (extent - outerR);
                    float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
                    float dOuter = outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - outerR;
                    float aOuter = Mathf.Clamp01(0.5f - dOuter);

                    float ix = Mathf.Abs(px) - (innerExtent - innerR);
                    float iy = Mathf.Abs(py) - (innerExtent - innerR);
                    float insideOut = Mathf.Sqrt(Mathf.Max(ix, 0f) * Mathf.Max(ix, 0f) + Mathf.Max(iy, 0f) * Mathf.Max(iy, 0f));
                    float dInner = insideOut + Mathf.Min(Mathf.Max(ix, iy), 0f) - innerR;
                    float aInner = Mathf.Clamp01(0.5f - dInner);

                    float alpha = Mathf.Clamp01(aOuter - aInner);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            Sprite sprite = BuildSprite(pixels, size, size, new Vector4(borderPx, borderPx, borderPx, borderPx));
            SpriteCache[key] = sprite;
            return sprite;
        }

        /// <summary>Plain 4x4 white sprite for Image.Type.Filled bars (null sprites ignore fillAmount).</summary>
        public static Sprite WhiteSprite()
        {
            const string key = "white_fill";
            Sprite cached;
            if (SpriteCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Color[] pixels = new Color[16];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }
            Sprite sprite = BuildSprite(pixels, 4, 4, Vector4.zero);
            SpriteCache[key] = sprite;
            return sprite;
        }

        public static Sprite CircleSprite()
        {
            return CircleSprite(false);
        }

        public static Sprite CircleOutlineSprite()
        {
            return CircleSprite(true);
        }

        private static Sprite CircleSprite(bool outline)
        {
            string key = outline ? "circle_outline" : "circle_fill";
            Sprite cached;
            if (SpriteCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            const int size = 128;
            float half = size * 0.5f;
            float radius = half - 1.5f;
            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = x + 0.5f - half;
                    float py = y + 0.5f - half;
                    float dist = Mathf.Sqrt(px * px + py * py);
                    float alpha;
                    if (outline)
                    {
                        float outer = Mathf.Clamp01(radius - dist + 0.5f);
                        float inner = Mathf.Clamp01((radius - 3.5f) - dist + 0.5f);
                        alpha = Mathf.Clamp01(outer - inner);
                    }
                    else
                    {
                        alpha = Mathf.Clamp01(radius - dist + 0.5f);
                    }
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            Sprite sprite = BuildSprite(pixels, size, size, Vector4.zero);
            SpriteCache[key] = sprite;
            return sprite;
        }

        /// <summary>
        /// Textured ring segment centred on +X used by the directional damage arc. Radius is
        /// expressed in 720x1280 design units (matches DZDamageDirectionArc's 0.82 * half height).
        /// </summary>
        public static Sprite ArcSprite(float halfWidth, float spanRadians)
        {
            float radius = 295.2f;
            string key = "arc_" + Mathf.RoundToInt(halfWidth * 10f) + "_" + Mathf.RoundToInt(spanRadians * 1000f);
            Sprite cached;
            if (SpriteCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            const int size = 640;
            float center = size * 0.5f;
            Color[] pixels = new Color[size * size];
            float rMin = radius - halfWidth - 1.5f;
            float rMax = radius + halfWidth + 1.5f;
            for (int y = 0; y < size; y++)
            {
                float dy = y + 0.5f - center;
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - center;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (dist < rMin || dist > rMax)
                    {
                        continue;
                    }
                    float angle = Mathf.Atan2(dy, dx);
                    if (Mathf.Abs(angle) > spanRadians + 0.05f)
                    {
                        continue;
                    }
                    float radial = Mathf.Clamp01(halfWidth - Mathf.Abs(dist - radius) + 0.5f);
                    float angular = Mathf.Clamp01((spanRadians - Mathf.Abs(angle)) * radius + 0.5f);
                    float alpha = Mathf.Min(radial, angular);
                    if (alpha > 0f)
                    {
                        pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                    }
                }
            }
            Sprite sprite = BuildSprite(pixels, size, size, Vector4.zero);
            SpriteCache[key] = sprite;
            return sprite;
        }

        private static Sprite BuildSprite(Color[] pixels, int width, int height, Vector4 border)
        {
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.name = "HudStyleSprite";
            texture.hideFlags = HideFlags.HideAndDontSave;
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, width, height),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                border);
            sprite.name = "HudStyleSprite";
            sprite.hideFlags = HideFlags.HideAndDontSave;
            return sprite;
        }

        /// <summary>Godot DZTextScale.apply: scale every text under root by 1.14x when under 48px.</summary>
        public static void ApplyLargeText(Transform root, bool enabled)
        {
            if (root == null)
            {
                return;
            }
            TextMeshProUGUI[] labels = root.GetComponentsInChildren<TextMeshProUGUI>(true);
            for (int i = 0; i < labels.Length; i++)
            {
                TextMeshProUGUI label = labels[i];
                if (label == null)
                {
                    continue;
                }
                HudLargeTextItem item = label.GetComponent<HudLargeTextItem>();
                if (item == null)
                {
                    item = label.gameObject.AddComponent<HudLargeTextItem>();
                    item.BaseSize = Mathf.RoundToInt(label.fontSize);
                }
                if (enabled && item.BaseSize > 0 && item.BaseSize < 48)
                {
                    label.fontSize = Mathf.RoundToInt(item.BaseSize * 1.14f);
                }
                else
                {
                    label.fontSize = item.BaseSize;
                }
            }
        }

        public static bool IsFrench()
        {
            return DzLocale.Language == "fr";
        }
    }

    /// <summary>Stores the original TMP size so large-text scaling can be toggled at runtime.</summary>
    public sealed class HudLargeTextItem : MonoBehaviour
    {
        public int BaseSize;
    }

    /// <summary>Unscaled coroutine tweens (mirror Godot TWEEN_PAUSE_PROCESS behaviour).</summary>
    public static class HudTween
    {
        public static float Linear(float t)
        {
            return t;
        }

        public static float OutQuad(float t)
        {
            float u = 1f - t;
            return 1f - u * u;
        }

        public static float InQuad(float t)
        {
            return t * t;
        }

        public static float OutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }

        public static IEnumerator Run(
            float duration,
            Action<float> apply,
            Action done = null,
            Func<float, float> ease = null,
            float delay = 0f)
        {
            if (delay > 0f)
            {
                yield return new WaitForSecondsRealtime(delay);
            }
            if (ease == null)
            {
                ease = Linear;
            }
            if (duration <= 0f)
            {
                if (apply != null)
                {
                    apply(1f);
                }
                if (done != null)
                {
                    done();
                }
                yield break;
            }
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                if (apply != null)
                {
                    apply(ease(t));
                }
                yield return null;
            }
            if (apply != null)
            {
                apply(ease(1f));
            }
            if (done != null)
            {
                done();
            }
        }

        public static IEnumerator Delay(float seconds, Action done)
        {
            if (seconds > 0f)
            {
                yield return new WaitForSecondsRealtime(seconds);
            }
            if (done != null)
            {
                done();
            }
        }
    }

    /// <summary>
    /// Replaces Godot's normal/hover/pressed/disabled StyleBox overrides with exact colour swaps.
    /// </summary>
    public sealed class HudButtonVisual : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        private Button _button;
        private Image _background;
        private Image _border;
        private TextMeshProUGUI _label;

        private Color _normalBg;
        private Color _normalBorder;
        private Color _normalFont;
        private Color _hoverBg;
        private Color _hoverBorder;
        private Color _hoverFont;
        private Color _pressedBg;
        private Color _pressedBorder;
        private Color _pressedFont;
        private Color _disabledBg;
        private Color _disabledBorder;
        private Color _disabledFont;

        private bool _hover;
        private bool _down;
        private bool _lastInteractable = true;

        public void Configure(
            Button button,
            Image background,
            Image border,
            TextMeshProUGUI label,
            Color normalBg, Color normalBorder, Color normalFont,
            Color hoverBg, Color hoverBorder, Color hoverFont,
            Color pressedBg, Color pressedBorder, Color pressedFont,
            Color disabledBg, Color disabledBorder, Color disabledFont)
        {
            _button = button;
            _background = background;
            _border = border;
            _label = label;
            _normalBg = normalBg;
            _normalBorder = normalBorder;
            _normalFont = normalFont;
            _hoverBg = hoverBg;
            _hoverBorder = hoverBorder;
            _hoverFont = hoverFont;
            _pressedBg = pressedBg;
            _pressedBorder = pressedBorder;
            _pressedFont = pressedFont;
            _disabledBg = disabledBg;
            _disabledBorder = disabledBorder;
            _disabledFont = disabledFont;
            _lastInteractable = button == null || button.interactable;
            Refresh();
        }

        public void SetBackgroundColors(Color normal, Color hover, Color pressed)
        {
            _normalBg = normal;
            _hoverBg = hover;
            _pressedBg = pressed;
            Refresh();
        }

        public void SetBorderColors(Color normal, Color hover, Color pressed)
        {
            _normalBorder = normal;
            _hoverBorder = hover;
            _pressedBorder = pressed;
            Refresh();
        }

        public void SetNormalFont(Color normal)
        {
            _normalFont = normal;
            Refresh();
        }

        public void SetFontColors(Color normal, Color hover, Color pressed)
        {
            _normalFont = normal;
            _hoverFont = hover;
            _pressedFont = pressed;
            Refresh();
        }

        public void SetPressedColors(Color background, Color border, Color font)
        {
            _pressedBg = background;
            _pressedBorder = border;
            _pressedFont = font;
            Refresh();
        }

        public void SetDisabledColors(Color background, Color border, Color font)
        {
            _disabledBg = background;
            _disabledBorder = border;
            _disabledFont = font;
            Refresh();
        }

        private void Update()
        {
            bool interactable = _button == null || _button.interactable;
            if (interactable != _lastInteractable)
            {
                _lastInteractable = interactable;
                _hover = false;
                _down = false;
                Refresh();
            }
        }

        private void OnDisable()
        {
            _hover = false;
            _down = false;
            Refresh();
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
            if (_button != null && !_button.interactable)
            {
                return;
            }
            _down = true;
            _hover = true;
            Refresh();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _down = false;
            Refresh();
        }

        public void Refresh()
        {
            if (_background == null)
            {
                return;
            }
            Color bg;
            Color border;
            Color font;
            bool interactable = _button == null || _button.interactable;
            if (!interactable)
            {
                bg = _disabledBg;
                border = _disabledBorder;
                font = _disabledFont;
            }
            else if (_down && _hover)
            {
                bg = _pressedBg;
                border = _pressedBorder;
                font = _pressedFont;
            }
            else if (_hover)
            {
                bg = _hoverBg;
                border = _hoverBorder;
                font = _hoverFont;
            }
            else
            {
                bg = _normalBg;
                border = _normalBorder;
                font = _normalFont;
            }
            _background.color = bg;
            if (_border != null)
            {
                _border.color = border;
            }
            if (_label != null)
            {
                _label.color = font;
            }
        }
    }
}
