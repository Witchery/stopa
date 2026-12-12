using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private static readonly Color Ink = ColorFrom(0x152931);
        private static readonly Color Muted = ColorFrom(0x51686E);
        private static readonly Color Paper = ColorFrom(0xE9F0EE);
        private static readonly Color Accent = ColorFrom(0x275D58);
        private static readonly Color Teal = ColorFrom(0x12695F);
        private static readonly Color Warning = ColorFrom(0x903A25);
        private static readonly Color WarningPaper = ColorFrom(0xFFE7D7);
        private static readonly Color ScreenInk = ColorFrom(0x0B181F);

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
            var image = Image(Box(parent, name, x, y, width, height), color, SurfaceSprite());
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
            FramedSurface(pageRoot, "App bar", 44, 123, 904, 178, ColorFrom(0xFBFCF8), ColorFrom(0xD4E1DE));
            ButtonAt(pageRoot, "ui.back", 54, 150, 171, 112, back, fontSize: 34);
            if (icon != null)
            {
                string app = title == "app.sms.name" ? "app.sms.name"
                    : title == "app.contacts.name" ? "app.contacts.name"
                    : title == "ui.settings" ? "ui.settings" : title == "story.title" || title == "debrief.title" ? "app.chat.name" : "lab.nav";
                AppGlyph(pageRoot, app, 812, 160, 94);
            }
            float titleWidth = icon == null ? 650f : 540f;
            var heading = Label(pageRoot, "Heading", T(title), 245, 149, titleWidth, 72, 57, Ink, true);
            heading.enableAutoSizing = true;
            heading.fontSizeMin = 39;
            heading.fontSizeMax = 57;
            heading.textWrappingMode = TextWrappingModes.NoWrap;
            Label(pageRoot, "Channel", T(subtitle), 247, 221, titleWidth, 42, 30, accent, true);
            Rule(pageRoot, "App separator", 68, 327, 856, 2, ColorFrom(0xD0DFDB));
        }

        private void AppTile(string label, float x, Action action, float tileWidth = 140)
        {
            var tile = Panel(pageRoot, label, x, 1476, tileWidth, 200, Color.white);
            AddButton(tile, action, false);
            var button = tile.GetComponent<Button>();
            var colors = button.colors;
            colors.normalColor = new Color(.2f, .34f, .38f, 0f);
            colors.highlightedColor = new Color(.27f, .47f, .48f, .65f);
            colors.selectedColor = new Color(.24f, .41f, .43f, .64f);
            colors.pressedColor = new Color(.18f, .32f, .33f, .7f);
            button.colors = colors;
            float iconSize = Mathf.Min(104, tileWidth - 28);
            AppGlyph(tile.rectTransform, label, (tileWidth - iconSize) * 0.5f, 14, iconSize);
            var caption = Label(tile.rectTransform, "AppName", T(label), 2, 134, tileWidth - 4, 54, 25,
                Cream, true, TextAlignmentOptions.Center);
            caption.enableAutoSizing = true;
            caption.fontSizeMin = 18;
            caption.fontSizeMax = 25;
            caption.textWrappingMode = TextWrappingModes.NoWrap;
        }

        private void BuildPhoneStatus(bool home, bool dark)
        {
            Color ink = home || dark ? Cream : Ink;
            if (!home)
                Label(pageRoot, "Status clock", "08:42", 70, 28, 215, 64, 36, ink, true);
            Panel(pageRoot, "Camera island", 379, 31, 234, 57, ScreenInk);
            Panel(pageRoot, "Lens", 558, 49, 21, 21, ColorFrom(0x324C57));
            for (int i = 0; i < 4; i++)
                Panel(pageRoot, "Signal bar", 778 + 16 * i, 68 - 7 * i, 10, 13 + 7 * i, ink);
            Panel(pageRoot, "Battery body", 861, 48, 59, 31, ink);
            Panel(pageRoot, "Battery inset", 866, 53, 49, 21, dark || home ? Night : Paper);
            Panel(pageRoot, "Battery charge", 870, 57, 35, 13, ink);
            Panel(pageRoot, "Battery terminal", 920, 56, 8, 15, ink);
        }

        private void BuildPhoneNotification()
        {
            bool alert = run.ConsequenceArrived;
            var notice = Panel(pageRoot, "New message", 68, 474, 856, 212, Color.white);
            DarkButton(notice, alert ? FinishM08AndShowDebrief : OpenChat);
            AppGlyph(notice.rectTransform, "app.chat.name", 28, 25, 74);
            Label(notice.rectTransform, "App name", T("app.chat.name"), 122, 25, 486, 66, 34, alert ? Amber : Mint, true);
            Label(notice.rectTransform, "Badge", T(alert ? "m08.notice.alert" : "m08.notice.two"), 550, 25, 277, 66, 27, Mist,
                alignment: TextAlignmentOptions.MidlineRight);
            Rule(notice.rectTransform, "Notification divider", 30, 115, 796, 2, Seam);
            var preview = Label(notice.rectTransform, "Sender",
                T(alert ? "m08.hacked.notif1" : "m08.notice.preview"), 31, 121, 718, 76, alert ? 32 : 42, Cream, true);
            preview.enableAutoSizing = true;
            preview.fontSizeMin = 24;
            preview.fontSizeMax = alert ? 32 : 42;
            Glyph(notice.rectTransform, Mark.Arrow, 774, 143, 40, alert ? Amber : Mint);
        }

        private void DarkButton(UnityEngine.UI.Image image, Action action)
        {
            AddButton(image, action, false);
            var button = image.GetComponent<UnityEngine.UI.Button>();
            ChromeButton(button, false);
        }

        private RectTransform CoverArt(RectTransform parent, float brightness, Texture2D texture = null)
        {
            if (texture == null) texture = landscape;
            if (texture == null) return null;
            var viewport = Child(parent, "Wallpaper viewport");
            Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();
            var art = Child(viewport, "Tatra wallpaper");
            var aspect = art.gameObject.AddComponent<AspectRatioFitter>();
            aspect.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            aspect.aspectRatio = (float)texture.width / texture.height;
            var image = art.gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.color = new Color(brightness, brightness, brightness);
            image.raycastTarget = false;
            return art;
        }

        private UnityEngine.UI.Button ButtonAt(RectTransform parent, string key, float x, float y, float width, float height,
            Action action, bool primary = false, bool literal = false, float fontSize = 45)
        {
            var image = Panel(parent, key, x, y, width, height, Color.white);
            AddButton(image, action, primary);
            var button = image.GetComponent<Button>();
            bool dark = currentPage is Page.Cases or Page.Case or Page.Report or Page.BrowserScan or Page.ServerDemo or Page.RoomTasks or Page.Badges or Page.Dossier;
            if (dark) ChromeButton(button, primary);
            Color foreground = dark ? primary ? Night : Cream : primary ? Cream : Ink;
            var caption = Label(image.rectTransform, "Caption", literal ? key : T(key),
                25, 8, width - 50, height - 16, fontSize, foreground, true, TextAlignmentOptions.Center);
            caption.enableAutoSizing = true;
            caption.fontSizeMin = Mathf.Min(33, fontSize);
            caption.fontSizeMax = fontSize;
            return button;
        }

        private void AddButton(UnityEngine.UI.Image image, Action action, bool primary)
        {
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = primary ? Accent : ColorFrom(0xFBFCF8);
            colors.highlightedColor = primary ? ColorFrom(0x2F7468) : ColorFrom(0xDCEFE8);
            colors.pressedColor = primary ? ColorFrom(0x193F3B) : ColorFrom(0xC0DCD4);
            colors.selectedColor = primary ? ColorFrom(0x2C6D62) : ColorFrom(0xD0E8DE);
            colors.fadeDuration = 0.13f;
            button.colors = colors;
            button.onClick.AddListener(() =>
            {
                UnlockMusic();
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
            var trackImage = Image(track, ColorFrom(0xD8E5E1));
            trackImage.raycastTarget = true;
            var inset = Child(track, "HandleArea");
            Stretch(inset);
            var thumb = Child(inset, "Thumb");
            Stretch(thumb);
            var thumbImage = Image(thumb, ColorFrom(0x86A6A1));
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

        private void Bubble(RectTransform parent, string key, bool outgoing = false, string literalText = null)
        {
            var row = Row(parent, 1);
            const int maxWidth = 722;
            bool conversation = !laptopMode && (currentPage is Page.Chat or Page.Call);
            var bg = Box(row, "Message", 0, 0, maxWidth, 1);
            Color tint = outgoing ? ColorFrom(0xCCE8DF) : ColorFrom(0xFCFCF7);
            Image(bg, tint, SurfaceSprite()).type = UnityEngine.UI.Image.Type.Sliced;
            var text = Label(bg, key, literalText ?? T(key), 38, 27, maxWidth - 76, 1, 49, Ink, false, TextAlignmentOptions.TopLeft);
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
