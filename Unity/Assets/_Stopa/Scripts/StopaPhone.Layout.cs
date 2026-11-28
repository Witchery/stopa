using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private static readonly Color Ink = ColorFrom(0x19182B);
        private static readonly Color Muted = ColorFrom(0x56536C);
        private static readonly Color Paper = ColorFrom(0xF5F3FA);
        private static readonly Color Accent = ColorFrom(0xA2284B);
        private static readonly Color Teal = ColorFrom(0x12685D);
        private static readonly Color Warning = ColorFrom(0x8D351C);
        private static readonly Color WarningPaper = ColorFrom(0xFFEEE3);

        private RectTransform designSurface;
        private RectTransform fittedSurface;
        private ScrollRect activeScroll;

        private static Color ColorFrom(uint rgb) =>
            new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

        private void ResizePhone()
        {
            var screenSize = new Vector2Int(Screen.width, Screen.height);
            if (screenSize.x <= 0 || screenSize.y <= 0) return;
            Rect safe = Screen.safeArea;
            if (screenSize != lastSize || safe != lastSafeArea)
            {
                safeRoot.anchorMin = new Vector2(safe.xMin / screenSize.x, safe.yMin / screenSize.y);
                safeRoot.anchorMax = new Vector2(safe.xMax / screenSize.x, safe.yMax / screenSize.y);
                safeRoot.offsetMin = safeRoot.offsetMax = Vector2.zero;
                lastSize = screenSize;
                lastSafeArea = safe;
            }
            float scale = Mathf.Min(fittedSurface.rect.width / 1080f, fittedSurface.rect.height / 1920f);
            if (scale > 0) designSurface.localScale = Vector3.one * scale;
            if (laptopFit != null)
            {
                float wideScale = Mathf.Min(laptopFit.rect.width / 1680f, laptopFit.rect.height / 1000f);
                if (wideScale > 0) laptopSurface.localScale = Vector3.one * wideScale;
            }
        }

        internal static RectTransform Child(RectTransform parent, string objectName)
        {
            var child = new GameObject(objectName, typeof(RectTransform));
            child.layer = parent.gameObject.layer;
            var rect = (RectTransform)child.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        internal static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        internal static RectTransform Box(RectTransform parent, string name, float x, float y, float width, float height)
        {
            var rect = Child(parent, name);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        private static UnityEngine.UI.Image Image(RectTransform rect, Color color, Sprite sprite = null)
        {
            var image = rect.gameObject.AddComponent<UnityEngine.UI.Image>();
            image.color = color;
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }

        internal static void Fill(RectTransform parent, string name, Color color)
        {
            var rect = Child(parent, name);
            Stretch(rect);
            Image(rect, color);
        }

        private static void Picture(RectTransform parent, string name, Sprite sprite, float x, float y, float width, float height)
        {
            Image(Box(parent, name, x, y, width, height), Color.white, sprite);
        }

        internal UnityEngine.UI.Image Panel(RectTransform parent, string name, float x, float y, float width, float height, Color color)
        {
            var image = Image(Box(parent, name, x, y, width, height), color, incomingBubble);
            image.type = UnityEngine.UI.Image.Type.Sliced;
            return image;
        }

        internal TextMeshProUGUI Label(RectTransform parent, string name, string value, float x, float y,
            float width, float height, float size, Color color, bool bold = false,
            TextAlignmentOptions alignment = TextAlignmentOptions.MidlineLeft)
        {
            var text = Box(parent, name, x, y, width, height).gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSize = size;
            text.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            text.color = color;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.richText = false;
            text.raycastTarget = false;
            text.text = value;
            return text;
        }

        private void Section(RectTransform parent, string value, float y)
        {
            Label(parent, "Section", value, 60, y, 872, 52, 39, Accent, true);
        }

        private void Header(string title, string subtitle, Action back, Sprite icon, Color accent)
        {
            ButtonAt(pageRoot, "ui.back", 60, 130, 202, 105, back, fontSize: 38);
            if (icon != null)
                Picture(pageRoot, "ChannelIcon", icon, 812, 130, 120, 120);
            Label(pageRoot, "Heading", T(title), 60, 244, 872, 82, 61, Ink, true, TextAlignmentOptions.TopLeft);
            Label(pageRoot, "Channel", T(subtitle), 287, 135, icon == null ? 645 : 495, 95, 34, accent, true);
        }

        private void AppTile(Sprite icon, string label, float x, Action action)
        {
            var tile = Box(pageRoot, label, x, 367, 224, 282);
            var hitArea = Image(tile, new Color(1, 1, 1, 0.01f));
            AddButton(hitArea, action, false);
            Picture(tile, "Icon", icon, 18, 0, 188, 188);
            Label(tile, "AppName", T(label), -36, 206, 296, 68, 38, ColorFrom(0xFFE8E9), true, TextAlignmentOptions.Center);
        }

        private void ButtonAt(RectTransform parent, string key, float x, float y, float width, float height,
            Action action, bool primary = false, bool literal = false, float fontSize = 45)
        {
            var image = Panel(parent, key, x, y, width, height, Color.white);
            AddButton(image, action, primary);
            var caption = Label(image.rectTransform, "Caption", literal ? key : T(key),
                35, 8, width - 70, height - 16, fontSize, primary ? Color.white : Ink, true, TextAlignmentOptions.Center);
            caption.enableAutoSizing = true;
            caption.fontSizeMin = 33;
            caption.fontSizeMax = fontSize;
        }

        private void AddButton(UnityEngine.UI.Image image, Action action, bool primary)
        {
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = primary ? Accent : Color.white;
            colors.highlightedColor = primary ? ColorFrom(0xB43D62) : ColorFrom(0xFFF1F4);
            colors.pressedColor = primary ? ColorFrom(0x731C38) : ColorFrom(0xEAC4CD);
            colors.selectedColor = primary ? ColorFrom(0xA53559) : ColorFrom(0xF9DEE5);
            colors.fadeDuration = 0.09f;
            button.colors = colors;
            button.onClick.AddListener(() =>
            {
                if (soundEnabled) speaker.PlayOneShot(tap);
                action();
            });
            if (firstButton == null) firstButton = button;
        }

        private RectTransform Scroll(RectTransform parent, float x, float y, float width, float height)
        {
            var region = Box(parent, "Scroll", x, y, width, height);
            var scroll = region.gameObject.AddComponent<ScrollRect>();
            var hit = Image(region, new Color(1, 1, 1, 0));
            hit.raycastTarget = true;
            var viewport = Child(region, "Viewport");
            Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = Child(viewport, "Content");
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = Vector2.one;
            content.pivot = new Vector2(0.5f, 1);
            content.sizeDelta = Vector2.zero;
            content.anchoredPosition = Vector2.zero;

            var stack = content.gameObject.AddComponent<VerticalLayoutGroup>();
            stack.spacing = 22;
            stack.childControlWidth = stack.childControlHeight = true;
            stack.childForceExpandWidth = true;
            stack.childForceExpandHeight = false;
            var sizing = content.gameObject.AddComponent<ContentSizeFitter>();
            sizing.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 78 * Mathf.Max(0.35f, (laptopMode ? laptopSurface : designSurface).localScale.x);
            var track = Box(region, "ScrollTrack", width + 8, 0, 20, height);
            var trackImage = Image(track, Paper);
            trackImage.raycastTarget = true;
            var inset = Child(track, "HandleArea");
            Stretch(inset);
            var thumb = Child(inset, "Thumb");
            Stretch(thumb);
            var thumbImage = Image(thumb, ColorFrom(0xA8A1BD));
            thumbImage.raycastTarget = true;
            var scrollbar = track.gameObject.AddComponent<Scrollbar>();
            scrollbar.targetGraphic = thumbImage;
            scrollbar.handleRect = thumb;
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            scrollbar.navigation = new Navigation { mode = Navigation.Mode.None };
            scroll.verticalScrollbar = scrollbar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            activeScroll = scroll;
            return content;
        }

        private static RectTransform Row(RectTransform parent, float height)
        {
            var row = Child(parent, "Row");
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = height;
            return row;
        }

        private void Paragraph(RectTransform parent, string key, float size, Color color, bool bold = false)
        {
            var row = Row(parent, 1);
            var text = Label(row, key, T(key), 0, 0, 872, 1, size, color, bold, TextAlignmentOptions.TopLeft);
            float height = Mathf.Ceil(text.GetPreferredValues(text.text, 860, 10000).y) + 10;
            text.rectTransform.sizeDelta = new Vector2(872, height);
            row.GetComponent<LayoutElement>().preferredHeight = height;
        }

        private void Bubble(RectTransform parent, string key, bool outgoing = false)
        {
            var row = Row(parent, 1);
            const int width = 722;
            var bg = Box(row, "Message", outgoing ? 150 : 0, 0, width, 1);
            Image(bg, Color.white, outgoing ? outgoingBubble : incomingBubble).type = UnityEngine.UI.Image.Type.Sliced;
            var text = Label(bg, key, T(key), 38, 27, width - 76, 1, 49, Ink, false, TextAlignmentOptions.TopLeft);
            float height = Mathf.Ceil(text.GetPreferredValues(text.text, width - 78, 10000).y) + 8;
            text.rectTransform.sizeDelta = new Vector2(width - 76, height);
            bg.sizeDelta = new Vector2(width, height + 55);
            row.GetComponent<LayoutElement>().preferredHeight = height + 55;
        }

        private void Stat(RectTransform parent, float x, string key, string value, Color color)
        {
            Panel(parent, key, x, 0, 420, 137, Color.white);
            Label(parent, "Measure", T(key), x + 25, 14, 370, 47, 34, Muted);
            Label(parent, "Value", T(value), x + 25, 64, 370, 56, 43, color, true);
        }

        private static AudioClip Tone(string name, float start, float end, float duration)
        {
            const int rate = 22050;
            var samples = new float[Mathf.RoundToInt(rate * duration)];
            float phase = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float progress = (float)i / samples.Length;
                phase += Mathf.Lerp(start, end, progress) * (2f * Mathf.PI / rate);
                float envelope = Mathf.Min(i / 90f, 1f) * (1f - progress) * (1f - progress);
                samples[i] = Mathf.Sin(phase) * envelope * 0.19f;
            }
            var clip = AudioClip.Create(name, samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
