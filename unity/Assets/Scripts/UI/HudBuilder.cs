using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeadlineZero.UI
{
    /// <summary>
    /// Low-level UGUI/TMP builders used by the combat HUD, pause, upgrade choice and run-end
    /// controllers. Reads as a small, deterministic layout toolkit: every element is created in
    /// code with Godot-equivalent dimensions and colours rather than prefabs.
    /// </summary>
    public static class HudBuilder
    {
        public static readonly Color DisabledBg = new Color(0.020f, 0.026f, 0.032f, 0.90f);
        public static readonly Color DisabledBorder = new Color(0.34f, 0.40f, 0.44f, 0.38f);
        public static readonly Color DisabledFont = new Color(0.42f, 0.48f, 0.52f);

        // ------------------------------------------------------------------
        // RectTransform helpers (anchor/pivot math mirrors Godot Control anchors)
        // ------------------------------------------------------------------

        public static RectTransform CreateRect(
            string name,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            RectTransform rect = go.GetComponent<RectTransform>();
            if (parent != null)
            {
                rect.SetParent(parent, false);
            }
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
            return rect;
        }

        public static void SetLayout(
            RectTransform rect,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 size)
        {
            if (rect == null)
            {
                return;
            }
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
        }

        public static void PlaceTopLeft(RectTransform rect, float x, float y, float width, float height)
        {
            SetLayout(rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, -y), new Vector2(width, height));
        }

        public static void PlaceTopRight(RectTransform rect, float rightMargin, float y, float width, float height)
        {
            SetLayout(rect, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-rightMargin, -y), new Vector2(width, height));
        }

        public static void PlaceTopCenter(RectTransform rect, float offsetX, float y, float width, float height, bool centerPivot = false)
        {
            Vector2 pivot = centerPivot ? new Vector2(0.5f, 0.5f) : new Vector2(0.5f, 1f);
            Vector2 pos = centerPivot ? new Vector2(offsetX, -(y + height * 0.5f)) : new Vector2(offsetX, -y);
            SetLayout(rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), pivot, pos, new Vector2(width, height));
        }

        public static void PlaceCenter(RectTransform rect, float width, float height)
        {
            SetLayout(rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, height));
        }

        public static RectTransform Stretch(string name, Transform parent)
        {
            RectTransform rect = CreateRect(
                name,
                parent,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        public static RectTransform TopLeft(string name, Transform parent, float x, float y, float width, float height)
        {
            return CreateRect(
                name,
                parent,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(x, -y),
                new Vector2(width, height));
        }

        public static RectTransform TopRight(string name, Transform parent, float rightMargin, float y, float width, float height)
        {
            return CreateRect(
                name,
                parent,
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-rightMargin, -y),
                new Vector2(width, height));
        }

        /// <summary>Top-centred rect; y is the top edge measured down from the screen top.</summary>
        public static RectTransform TopCenter(string name, Transform parent, float offsetX, float y, float width, float height, bool centerPivot = false)
        {
            Vector2 pivot = centerPivot ? new Vector2(0.5f, 0.5f) : new Vector2(0.5f, 1f);
            Vector2 pos = centerPivot
                ? new Vector2(offsetX, -(y + height * 0.5f))
                : new Vector2(offsetX, -y);
            return CreateRect(
                name,
                parent,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                pivot,
                pos,
                new Vector2(width, height));
        }

        public static RectTransform Center(string name, Transform parent, float x, float y, float width, float height)
        {
            return CreateRect(
                name,
                parent,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(x, y),
                new Vector2(width, height));
        }

        public static RectTransform RightCenter(string name, Transform parent, float rightMargin, float yOffset, float width, float height)
        {
            return CreateRect(
                name,
                parent,
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(-rightMargin, yOffset),
                new Vector2(width, height));
        }

        public static RectTransform BottomCenter(string name, Transform parent, float xOffset, float bottomMargin, float width, float height)
        {
            return CreateRect(
                name,
                parent,
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(xOffset, bottomMargin),
                new Vector2(width, height));
        }

        // ------------------------------------------------------------------
        // Images / panels / bars
        // ------------------------------------------------------------------

        public static Image Image(string name, Transform parent, Color color, bool raycast = false)
        {
            RectTransform rect = CreateRect(name, parent, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = raycast;
            return image;
        }

        public static Image Scrim(string name, Transform parent, Color color, bool raycast = true)
        {
            Image image = Image(name, parent, color, raycast);
            image.rectTransform.SetAsFirstSibling();
            return image;
        }

        public static Image Rounded(string name, Transform parent, Color background, int radius, bool raycast = false)
        {
            RectTransform rect = CreateRect(name, parent, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = HudStyle.RoundedSprite(radius);
            image.type = UnityEngine.UI.Image.Type.Sliced;
            image.color = background;
            image.raycastTarget = raycast;
            return image;
        }

        /// <summary>Rounded fill panel plus an optional rounded outline. Returns the fill image.</summary>
        public static Image Panel(
            string name,
            Transform parent,
            Color background,
            Color border,
            int borderWidth,
            int radius,
            out Image borderImage,
            bool raycast = false)
        {
            Image fill = Rounded(name, parent, background, radius, raycast);
            borderImage = null;
            if (borderWidth > 0)
            {
                RectTransform borderRect = CreateRect(
                    "Border",
                    fill.transform,
                    Vector2.zero,
                    Vector2.one,
                    new Vector2(0.5f, 0.5f),
                    Vector2.zero,
                    Vector2.zero);
                borderRect.offsetMin = Vector2.zero;
                borderRect.offsetMax = Vector2.zero;
                borderImage = borderRect.gameObject.AddComponent<Image>();
                borderImage.sprite = HudStyle.RoundedOutlineSprite(radius, borderWidth);
                borderImage.type = UnityEngine.UI.Image.Type.Sliced;
                borderImage.color = border;
                borderImage.raycastTarget = false;
            }
            return fill;
        }

        /// <summary>Adds/replaces a stretched outline overlay on a rounded fill image.</summary>
        public static Image SetPanelBorder(Image panel, Color border, int borderWidth, int radius)
        {
            if (panel == null)
            {
                return null;
            }
            Transform existing = panel.transform.Find("Border");
            Image borderImage;
            if (existing != null)
            {
                borderImage = existing.GetComponent<Image>();
            }
            else
            {
                RectTransform borderRect = CreateRect(
                    "Border",
                    panel.transform,
                    Vector2.zero,
                    Vector2.one,
                    new Vector2(0.5f, 0.5f),
                    Vector2.zero,
                    Vector2.zero);
                borderRect.offsetMin = Vector2.zero;
                borderRect.offsetMax = Vector2.zero;
                borderImage = borderRect.gameObject.AddComponent<Image>();
                borderImage.raycastTarget = false;
            }
            if (borderImage != null)
            {
                borderImage.sprite = HudStyle.RoundedOutlineSprite(radius, borderWidth);
                borderImage.type = UnityEngine.UI.Image.Type.Sliced;
                borderImage.color = border;
            }
            return borderImage;
        }

        public static Image Circle(string name, Transform parent, Color color, bool outline = false)
        {
            RectTransform rect = CreateRect(name, parent, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = outline ? HudStyle.CircleOutlineSprite() : HudStyle.CircleSprite();
            image.type = UnityEngine.UI.Image.Type.Simple;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        /// <summary>
        /// Creates a horizontal bar: rounded background, rounded fill driven by anchorMax.x and an
        /// optional outline drawn above the fill. Position the returned RectTransform afterwards.
        /// </summary>
        public static RectTransform Bar(
            string name,
            Transform parent,
            Color background,
            int backgroundRadius,
            Color fill,
            int fillRadius,
            bool withBorder,
            Color border,
            int borderWidth,
            out Image fillImage,
            out Image borderImage)
        {
            RectTransform root = CreateRect(name, parent, Vector2.zero, Vector2.zero, new Vector2(0f, 1f), Vector2.zero, Vector2.zero);
            Image bgImage = Rounded("Background", root, background, backgroundRadius);
            bgImage.rectTransform.offsetMin = Vector2.zero;
            bgImage.rectTransform.offsetMax = Vector2.zero;

            fillImage = Rounded("Fill", root, fill, fillRadius);
            fillImage.rectTransform.anchorMin = new Vector2(0f, 0f);
            fillImage.rectTransform.anchorMax = new Vector2(1f, 1f);
            fillImage.rectTransform.offsetMin = Vector2.zero;
            fillImage.rectTransform.offsetMax = Vector2.zero;

            borderImage = null;
            if (withBorder && borderWidth > 0)
            {
                RectTransform borderRect = CreateRect(
                    "Border",
                    root,
                    Vector2.zero,
                    Vector2.one,
                    new Vector2(0.5f, 0.5f),
                    Vector2.zero,
                    Vector2.zero);
                borderRect.offsetMin = Vector2.zero;
                borderRect.offsetMax = Vector2.zero;
                borderImage = borderRect.gameObject.AddComponent<Image>();
                borderImage.sprite = HudStyle.RoundedOutlineSprite(backgroundRadius, borderWidth);
                borderImage.type = UnityEngine.UI.Image.Type.Sliced;
                borderImage.color = border;
                borderImage.raycastTarget = false;
            }
            return root;
        }

        public static void SetBarFill(Image fillImage, float normalized)
        {
            if (fillImage == null)
            {
                return;
            }
            float value = Mathf.Clamp01(normalized);
            RectTransform rect = fillImage.rectTransform;
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(value, 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        // ------------------------------------------------------------------
        // Text
        // ------------------------------------------------------------------

        public static TextMeshProUGUI LabelStretch(
            string name,
            Transform parent,
            string text,
            int fontSize,
            Color color,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center,
            bool wrap = false,
            float outline = 0f,
            Color? outlineColor = null)
        {
            RectTransform rect = Stretch(name, parent);
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            HudStyle.ApplyLabelStyle(label, fontSize, color, alignment, wrap, outline, outlineColor);
            label.text = text ?? string.Empty;
            return label;
        }

        public static TextMeshProUGUI LabelAt(
            string name,
            Transform parent,
            string text,
            int fontSize,
            Color color,
            TextAlignmentOptions alignment,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 size,
            bool wrap = false,
            float outline = 0f,
            Color? outlineColor = null)
        {
            RectTransform rect = CreateRect(name, parent, anchorMin, anchorMax, pivot, anchoredPosition, size);
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            HudStyle.ApplyLabelStyle(label, fontSize, color, alignment, wrap, outline, outlineColor);
            label.text = text ?? string.Empty;
            return label;
        }

        /// <summary>Sets a label's layout relative to its parent's top-left corner (x right, y down).</summary>
        public static void LabelTopLeft(TextMeshProUGUI label, float x, float y, float width, float height)
        {
            if (label == null)
            {
                return;
            }
            SetLayout(
                label.rectTransform,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(x, -y),
                new Vector2(width, height));
        }

        /// <summary>Sets a label's layout relative to its parent's top-centre (offset x, y down).</summary>
        public static void LabelTopCenter(TextMeshProUGUI label, float xOffset, float y, float width, float height)
        {
            if (label == null)
            {
                return;
            }
            SetLayout(
                label.rectTransform,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(xOffset, -y),
                new Vector2(width, height));
        }

        public static void SetOffsets(RectTransform rect, Vector2 min, Vector2 max)
        {
            if (rect == null)
            {
                return;
            }
            rect.offsetMin = min;
            rect.offsetMax = max;
        }

        // ------------------------------------------------------------------
        // Buttons, sliders, toggles
        // ------------------------------------------------------------------

        public static Button Button(
            string name,
            Transform parent,
            string text,
            int fontSize,
            Color normalBg,
            Color normalBorder,
            Color hoverBg,
            Color hoverBorder,
            Color pressedBg,
            Color pressedBorder,
            Color fontNormal,
            Color fontHover,
            Color fontPressed,
            int borderWidth,
            int radius,
            out TextMeshProUGUI label,
            out HudButtonVisual visual)
        {
            return Button(
                name,
                parent,
                text,
                fontSize,
                normalBg,
                normalBorder,
                hoverBg,
                hoverBorder,
                pressedBg,
                pressedBorder,
                fontNormal,
                fontHover,
                fontPressed,
                DisabledBg,
                DisabledBorder,
                DisabledFont,
                borderWidth,
                radius,
                out label,
                out visual);
        }

        public static Button Button(
            string name,
            Transform parent,
            string text,
            int fontSize,
            Color normalBg,
            Color normalBorder,
            Color hoverBg,
            Color hoverBorder,
            Color pressedBg,
            Color pressedBorder,
            Color fontNormal,
            Color fontHover,
            Color fontPressed,
            Color disabledBg,
            Color disabledBorder,
            Color disabledFont,
            int borderWidth,
            int radius,
            out TextMeshProUGUI label,
            out HudButtonVisual visual)
        {
            Image borderImage;
            Image background = Panel(name, parent, normalBg, normalBorder, borderWidth, radius, out borderImage, true);
            label = LabelStretch(
                "Label",
                background.transform,
                text,
                fontSize,
                fontNormal,
                TextAlignmentOptions.Center,
                false);
            SetOffsets(label.rectTransform, new Vector2(8f, 4f), new Vector2(-8f, -4f));

            Button button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.transition = Selectable.Transition.None;
            HudStyle.SetNavigationNone(button);

            visual = background.gameObject.AddComponent<HudButtonVisual>();
            visual.Configure(
                button,
                background,
                borderImage,
                label,
                normalBg,
                normalBorder,
                fontNormal,
                hoverBg,
                hoverBorder,
                fontHover,
                pressedBg,
                pressedBorder,
                fontPressed,
                disabledBg,
                disabledBorder,
                disabledFont);
            return button;
        }

        public static UnityEngine.UI.Slider Slider(
            string name,
            Transform parent,
            float value,
            float min,
            float max,
            float step,
            out Image fillImage)
        {
            RectTransform root = CreateRect(name, parent, Vector2.zero, Vector2.zero, new Vector2(0f, 1f), Vector2.zero, new Vector2(260f, 40f));
            Image hitArea = Image("HitArea", root, new Color(0f, 0f, 0f, 0f), true);
            hitArea.rectTransform.offsetMin = Vector2.zero;
            hitArea.rectTransform.offsetMax = Vector2.zero;

            Image track = Rounded("Track", root, new Color(0.055f, 0.075f, 0.095f, 0.92f), 4);
            SetLayout(track.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(0f, 8f));

            RectTransform fillArea = CreateRect("Fill Area", root, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(0f, 8f));
            fillImage = Rounded("Fill", fillArea, new Color(0.20f, 0.80f, 1f, 0.95f), 4);
            fillImage.rectTransform.anchorMin = new Vector2(0f, 0f);
            fillImage.rectTransform.anchorMax = new Vector2(1f, 1f);
            fillImage.rectTransform.offsetMin = Vector2.zero;
            fillImage.rectTransform.offsetMax = Vector2.zero;

            RectTransform handleArea = CreateRect("Handle Slide Area", root, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(0f, 18f));
            Image handle = Circle("Handle", handleArea, new Color(0.82f, 0.95f, 1f, 1f));
            handle.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            handle.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            handle.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            handle.rectTransform.anchoredPosition = Vector2.zero;
            handle.rectTransform.sizeDelta = new Vector2(18f, 0f);
            handle.raycastTarget = true;

            UnityEngine.UI.Slider slider = root.gameObject.AddComponent<UnityEngine.UI.Slider>();
            slider.fillRect = fillImage.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.transition = Selectable.Transition.None;
            slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            slider.minValue = min;
            slider.maxValue = max;
            slider.wholeNumbers = false;
            slider.SetValueWithoutNotify(Mathf.Clamp(value, min, max));
            HudStyle.SetNavigationNone(slider);
            return slider;
        }

        public static UnityEngine.UI.Toggle Toggle(
            string name,
            Transform parent,
            string text,
            bool value,
            out Image checkImage)
        {
            RectTransform root = CreateRect(name, parent, Vector2.zero, Vector2.zero, new Vector2(0f, 1f), Vector2.zero, new Vector2(260f, 44f));
            Image hitArea = Image("HitArea", root, new Color(0f, 0f, 0f, 0f), true);
            hitArea.rectTransform.offsetMin = Vector2.zero;
            hitArea.rectTransform.offsetMax = Vector2.zero;

            Image boxBorder;
            Image box = Panel(
                "Box",
                root,
                new Color(0.020f, 0.040f, 0.050f, 0.90f),
                new Color(0.20f, 0.50f, 0.62f, 0.70f),
                1,
                5,
                out boxBorder,
                false);
            SetLayout(box.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(2f, 0f), new Vector2(26f, 26f));

            checkImage = Rounded("Check", box.transform, new Color(0.22f, 0.82f, 1f, 0.95f), 4);
            checkImage.rectTransform.anchorMin = Vector2.zero;
            checkImage.rectTransform.anchorMax = Vector2.one;
            checkImage.rectTransform.offsetMin = new Vector2(4f, 4f);
            checkImage.rectTransform.offsetMax = new Vector2(-4f, -4f);
            checkImage.gameObject.SetActive(value);

            TextMeshProUGUI label = LabelStretch(
                "Label",
                root,
                text,
                16,
                new Color(0.82f, 0.90f, 0.94f, 1f),
                TextAlignmentOptions.Left,
                false);
            SetOffsets(label.rectTransform, new Vector2(38f, 0f), new Vector2(0f, 0f));

            Image check = checkImage;
            UnityEngine.UI.Toggle toggle = root.gameObject.AddComponent<UnityEngine.UI.Toggle>();
            toggle.targetGraphic = hitArea;
            toggle.graphic = null;
            toggle.transition = Selectable.Transition.None;
            toggle.isOn = value;
            toggle.SetIsOnWithoutNotify(value);
            toggle.onValueChanged.AddListener(delegate(bool on)
            {
                if (check != null)
                {
                    check.gameObject.SetActive(on);
                }
            });
            HudStyle.SetNavigationNone(toggle);
            return toggle;
        }

        public static void SetToggleVisual(Toggle toggle, bool value)
        {
            if (toggle == null)
            {
                return;
            }
            toggle.SetIsOnWithoutNotify(value);
            Transform check = toggle.transform.Find("Box/Check");
            if (check != null)
            {
                check.gameObject.SetActive(value);
            }
        }
    }
}
