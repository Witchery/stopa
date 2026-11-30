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
        private static readonly Color ScreenInk = ColorFrom(0x151322);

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
            Panel(pageRoot, "App bar", 44, 123, 904, 178, Color.white);
            ButtonAt(pageRoot, "ui.back", 54, 150, 171, 112, back, fontSize: 34);
            if (icon != null)
                Picture(pageRoot, "ChannelIcon", icon, 807, 153, 108, 108);
            float titleWidth = icon == null ? 650f : 540f;
            var heading = Label(pageRoot, "Heading", T(title), 245, 149, titleWidth, 72, 57, Ink, true);
            heading.enableAutoSizing = true;
            heading.fontSizeMin = 39;
            heading.fontSizeMax = 57;
            heading.textWrappingMode = TextWrappingModes.NoWrap;
            Label(pageRoot, "Channel", T(subtitle), 247, 221, titleWidth, 42, 30, accent, true);
        }

        private void AppTile(Sprite icon, string label, float x, Action action)
        {
            var tile = Panel(pageRoot, label, x, 1474, 203, 222, Color.white);
            DarkButton(tile, action);
            Panel(tile.rectTransform, "Tile surface", 26, 5, 151, 151, ColorFrom(0x30283D));
            Picture(tile.rectTransform, "Icon", icon, 30, 9, 143, 143);
            var caption = Label(tile.rectTransform, "AppName", T(label), 3, 158, 197, 61, 33,
                Color.white, true, TextAlignmentOptions.Center);
            caption.enableAutoSizing = true;
            caption.fontSizeMin = 24;
            caption.fontSizeMax = 33;
            caption.textWrappingMode = TextWrappingModes.NoWrap;
        }

        private void BuildPhoneStatus(bool home)
        {
            Color ink = home ? Color.white : Ink;
            if (!home)
                Label(pageRoot, "Status clock", "08:42", 70, 28, 215, 64, 36, ink, true);
            Panel(pageRoot, "Camera island", 379, 31, 234, 57, ScreenInk);
            Panel(pageRoot, "Lens", 558, 49, 21, 21, ColorFrom(0x474365));
            for (int i = 0; i < 4; i++)
                Panel(pageRoot, "Signal bar", 778 + 16 * i, 68 - 7 * i, 10, 13 + 7 * i, ink);
            Panel(pageRoot, "Battery body", 861, 48, 59, 31, ink);
            Panel(pageRoot, "Battery inset", 866, 53, 49, 21, home ? ScreenInk : Paper);
            Panel(pageRoot, "Battery charge", 870, 57, 35, 13, ink);
            Panel(pageRoot, "Battery terminal", 920, 56, 8, 15, ink);
        }

        private void BuildPhoneNotification()
        {
            var notice = Panel(pageRoot, "New message", 68, 431, 856, 216, Color.white);
            DarkButton(notice, OpenChat);
            Picture(notice.rectTransform, "App icon", chatIcon, 27, 28, 68, 68);
            Label(notice.rectTransform, "App name", T("app.chat.name"), 115, 20, 520, 69, 37, ColorFrom(0xF8B2C7), true);
            Label(notice.rectTransform, "Badge", T("ui.notice"), 616, 20, 211, 69, 29, Color.white,
                alignment: TextAlignmentOptions.MidlineRight);
            Label(notice.rectTransform, "Sender", T("contact.dominik.chat"), 29, 101, 798, 96, 58, Color.white, true);
        }

        private void DarkButton(UnityEngine.UI.Image image, Action action)
        {
            AddButton(image, action, false);
            var button = image.GetComponent<UnityEngine.UI.Button>();
            button.colors = new ColorBlock
            {
                normalColor = ColorFrom(0x31283D),
                highlightedColor = ColorFrom(0x4C3554),
                pressedColor = ColorFrom(0x63384F),
                selectedColor = ColorFrom(0x574361),
                disabledColor = ColorFrom(0x211C2A),
                colorMultiplier = 1,
                fadeDuration = 0.1f
            };
        }

        private void CoverArt(RectTransform parent, float brightness)
        {
            if (landscape == null) return;
            var viewport = Child(parent, "Wallpaper viewport");
            Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();
            var art = Child(viewport, "Tatra wallpaper");
            var aspect = art.gameObject.AddComponent<AspectRatioFitter>();
            aspect.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            aspect.aspectRatio = (float)landscape.width / landscape.height;
            var image = art.gameObject.AddComponent<RawImage>();
            image.texture = landscape;
            image.color = new Color(brightness, brightness, brightness);
            image.raycastTarget = false;
        }

        private UnityEngine.UI.Button ButtonAt(RectTransform parent, string key, float x, float y, float width, float height,
            Action action, bool primary = false, bool literal = false, float fontSize = 45)
        {
            var image = Panel(parent, key, x, y, width, height, Color.white);
            AddButton(image, action, primary);
            var caption = Label(image.rectTransform, "Caption", literal ? key : T(key),
                35, 8, width - 70, height - 16, fontSize, primary ? Color.white : Ink, true, TextAlignmentOptions.Center);
            caption.enableAutoSizing = true;
            caption.fontSizeMin = Mathf.Min(33, fontSize);
            caption.fontSizeMax = fontSize;
            return image.GetComponent<UnityEngine.UI.Button>();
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
            const int maxWidth = 722;
            bool conversation = !laptopMode && (currentPage is Page.Chat or Page.Verification);
            var bg = Box(row, "Message", 0, 0, maxWidth, 1);
            Color tint = conversation && outgoing && currentPage == Page.Verification ? ColorFrom(0xE1FFED) : Color.white;
            Image(bg, tint, outgoing ? outgoingBubble : incomingBubble).type = UnityEngine.UI.Image.Type.Sliced;
            var text = Label(bg, key, T(key), 38, 27, maxWidth - 76, 1, 49, Ink, false, TextAlignmentOptions.TopLeft);
            float width = conversation
                ? Mathf.Clamp(Mathf.Ceil(text.GetPreferredValues(text.text, 10000, 10000).x) + 80, 162, maxWidth)
                : maxWidth;
            bg.anchoredPosition = new Vector2(outgoing ? 872 - width : 0, 0);
            float height = Mathf.Ceil(text.GetPreferredValues(text.text, width - 78, 10000).y) + 8;
            text.rectTransform.sizeDelta = new Vector2(width - 76, height);
            bg.sizeDelta = new Vector2(width, height + 55);
            row.GetComponent<LayoutElement>().preferredHeight = height + 55;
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
