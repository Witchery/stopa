using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace Stopa
{
    // Telefón ako Android (v0.7.0, A0b, A0c, A0g): Roboto, ikony Material Symbols, zamknutá obrazovka a plocha.
    public sealed partial class StopaPhone
    {
        // Kódy ikon Material Symbols Rounded overené v súbore MaterialSymbolsRounded-Regular.ttf.
        private static class Icon
        {
            internal const char MoreVert = '';
            internal const char Clock = '';
            internal const char Calendar = '';
            internal const char Gallery = '';
            internal const char Camera = '';
            internal const char Call = '';
            internal const char Messages = '';
            internal const char Chat = '';
            internal const char Settings = '';
            internal const char Search = '';
            internal const char Mail = '';
            internal const char Lock = '';
            internal const char Wifi = '';
            internal const char Signal = '';
            internal const char Battery = '';
            internal const char Back = '\uE5C4';
            internal const char Map = '\uE55B';
            internal const char ChatBubble = '\uE0CA';
            internal const char Stories = '\uE57B';
        }

        private const int BatteryPercent = 64;
        private static readonly Color AndroidSurface = ColorFrom(0x1E2A2D);
        private static readonly Color BadgeRed = ColorFrom(0xD93A3A);
        private static readonly Color ChatInk = ColorFrom(0x1A2321);
        private static readonly Color ChatMuted = ColorFrom(0x5E6B68);
        private static readonly Color ChatRule = ColorFrom(0xE6EAE8);

        private TMP_FontAsset phoneFont;
        private TMP_FontAsset phoneLightFont;
        private TMP_FontAsset iconFont;
        private TMP_FontAsset activeFont;
        private Page pinTarget = Page.Home;
        private string pinTargetThread;
        private readonly Dictionary<string, int> readCounts = new Dictionary<string, int>();
        private const float BannerSeconds = 4f;
        private readonly Queue<PhoneBanner> bannerQueue = new Queue<PhoneBanner>();

        private void LoadPhoneFonts()
        {
            phoneFont = DynamicFont("Roboto-Regular");
            phoneLightFont = DynamicFont("Roboto-Light");
            iconFont = DynamicFont("MaterialSymbolsRounded-Regular");
            if (phoneFont != null) phoneFont.fallbackFontAssetTable = new List<TMP_FontAsset> { font };
            if (phoneLightFont != null) phoneLightFont.fallbackFontAssetTable = new List<TMP_FontAsset> { phoneFont ?? font };
        }

        private static TMP_FontAsset DynamicFont(string resource)
        {
            var source = Resources.Load<Font>(resource);
            if (source == null)
            {
                Debug.LogWarning("STOPA: missing font resource " + resource);
                return null;
            }
            var asset = TMP_FontAsset.CreateFontAsset(source, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024,
                AtlasPopulationMode.Dynamic, true);
            asset.name = resource + " (runtime)";
            return asset;
        }

        private void ReleasePhoneFonts()
        {
            foreach (var asset in new[] { phoneFont, phoneLightFont, iconFont })
            {
                if (asset == null) continue;
                if (asset.atlasTextures != null)
                    foreach (var texture in asset.atlasTextures)
                        if (texture != null) Destroy(texture);
                if (asset.material != null) Destroy(asset.material);
                Destroy(asset);
            }
        }

        private TextMeshProUGUI IconLabel(RectTransform parent, string name, char icon, float x, float y, float size, Color color)
        {
            var label = Label(parent, name, icon.ToString(), x, y, size, size, size, color, false, TextAlignmentOptions.Center);
            if (iconFont != null) label.font = iconFont;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Overflow;
            return label;
        }

        private UnityEngine.UI.Image Circle(RectTransform parent, string name, float x, float y, float diameter, Color color)
        {
            var image = Panel(parent, name, x, y, diameter, diameter, color);
            image.pixelsPerUnitMultiplier = 26f / (diameter * .5f);
            return image;
        }

        private UnityEngine.UI.Button IconButton(RectTransform parent, string name, char icon, float x, float y, float width, float height,
            Action action, Color color)
        {
            var button = ButtonAt(parent, name, x, y, width, height, action, literal: true);
            var caption = button.transform.Find("Caption");
            if (caption != null) caption.GetComponent<TextMeshProUGUI>().text = "";
            float size = Mathf.Min(width, height) * .55f;
            IconLabel((RectTransform)button.transform, "Icon", icon, (width - size) / 2, (height - size) / 2, size, color);
            return button;
        }

        private void AndroidStatusBar(Color ink)
        {
            if (currentPage != Page.Lock)
                LiveClock(Label(pageRoot, "Status clock", Clock(DateTime.Now), 70, 28, 215, 64, 36, ink, true));
            IconLabel(pageRoot, "Signal", Icon.Signal, 676, 36, 46, ink);
            IconLabel(pageRoot, "Wi-Fi", Icon.Wifi, 728, 36, 46, ink);
            Label(pageRoot, "Battery level", string.Format(T("live.battery"), BatteryPercent), 778, 28, 112, 64, 34, ink,
                alignment: TextAlignmentOptions.MidlineRight);
            IconLabel(pageRoot, "Battery", Icon.Battery, 892, 36, 46, ink);
        }

        private string DateText(DateTime date, bool shortMonth)
        {
            string month = T((shortMonth ? "live.month.short." : "live.month.") + (date.Month - 1));
            return string.Format(T(shortMonth ? "live.date.short" : "live.date.long"),
                T("live.day." + (int)date.DayOfWeek), date.Day, month);
        }

        private string AgoText(string channel)
        {
            DateTime at = lastArrivals.TryGetValue(channel, out var time) ? time : scenarioStart;
            int minutes = (int)(DateTime.Now - at).TotalMinutes;
            return minutes < 1 ? T("live.time.now") : string.Format(T("live.time.minutes"), minutes);
        }

        private int IncomingCount(string channel)
        {
            int count = 0;
            var events = run.Core.FiredEvents;
            for (int i = 0; i < events.Count; i++)
                if (events[i].Channel == channel && events[i].Kind != "player_reply") count++;
            return count;
        }

        private int Unread(string channel) =>
            Math.Max(0, IncomingCount(channel) - (readCounts.TryGetValue(channel, out var read) ? read : 0));

        private void MarkRead(string channel) => readCounts[channel] = IncomingCount(channel);

        private int SnapchatUnread => Unread("chat_dominik") + Unread("chat_mama");

        private string LatestIncomingKey(string channel)
        {
            var events = run.Core.FiredEvents;
            for (int i = events.Count - 1; i >= 0; i--)
                if (events[i].Channel == channel && events[i].Kind != "player_reply") return events[i].TextKey;
            return null;
        }

        private sealed class LockNotice
        {
            internal string Channel;
            internal string AppKey;
            internal string NameKey;
            internal string Initial;
            internal char Glyph;
            internal uint Tint;
            internal bool Hidden;
            internal int Count;
            internal DateTime At;
        }

        private List<LockNotice> LockNotices()
        {
            var notices = new List<LockNotice>
            {
                new LockNotice { Channel = "chat_dominik", AppKey = "app.chat.name", NameKey = "contact.dominik.chat", Initial = "D", Tint = 0x2E5E5A },
                new LockNotice { Channel = "chat_mama", AppKey = "app.chat.name", NameKey = "contact.mama.chat", Initial = "M", Tint = 0x6B4E7A },
                new LockNotice { Channel = "sms", AppKey = "app.sms.name", NameKey = "app.chat.name", Glyph = Icon.Mail, Tint = 0x3A4F6B, Hidden = true },
                new LockNotice { Channel = "system", AppKey = "app.chat.name", NameKey = "app.chat.name", Initial = "S", Tint = 0x4C5B5D, Hidden = true }
            };
            notices.RemoveAll(n =>
            {
                n.Count = Unread(n.Channel);
                n.At = lastArrivals.TryGetValue(n.Channel, out var at) ? at : scenarioStart;
                return n.Count == 0;
            });
            notices.Sort((a, b) => b.At.CompareTo(a.At));
            return notices;
        }

        private void OpenFromLock(string channel)
        {
            pinTargetThread = channel == "chat_dominik" ? "dominik" : channel == "chat_mama" ? "mama" : null;
            pinTarget = channel == "sms" ? Page.Messages : Page.Chat;
            Show(Page.Pin);
        }

        private void OpenAfterUnlock()
        {
            if (pinLessonPending)
            {
                Show(Page.PinLesson);
                return;
            }
            Page target = pinTarget;
            string thread = pinTargetThread;
            pinTarget = Page.Home;
            pinTargetThread = null;
            if (target == Page.Chat) OpenChatThread(thread);
            else Show(target);
        }

        private void ShowLock()
        {
            var unlockArea = Panel(pageRoot, "Unlock area", 0, 0, 992, 1800, new Color(1, 1, 1, 0));
            AddButton(unlockArea, () =>
            {
                pinTarget = Page.Home;
                pinTargetThread = null;
                Show(Page.Pin);
            }, false);

            var clock = LiveClock(Label(pageRoot, "Lock clock", Clock(DateTime.Now), 66, 190, 870, 270, 250, Cream));
            if (phoneLightFont != null) clock.font = phoneLightFont;
            clock.textWrappingMode = TextWrappingModes.NoWrap;
            Label(pageRoot, "Lock date", DateText(DateTime.Now, false), 74, 470, 860, 70, 46, Cream);

            float y = 610;
            var notices = LockNotices();
            for (int i = 0; i < notices.Count && i < 3; i++)
            {
                var notice = notices[i];
                bool more = notice.Count > 1;
                float height = more ? 262 : 222;
                var card = Panel(pageRoot, "Notification " + notice.Channel, 36, y, 920, height, AndroidSurface);
                string channel = notice.Channel;
                AddButton(card, () => OpenFromLock(channel), false);
                var surface = card.rectTransform;
                var avatar = Circle(surface, "Avatar", 34, 34, 92, ColorFrom(notice.Tint)).rectTransform;
                if (notice.Glyph != default)
                    IconLabel(avatar, "Avatar icon", notice.Glyph, 21, 21, 50, Color.white);
                else
                    Label(avatar, "Initial", notice.Initial, 0, 0, 92, 92, 42, Color.white, true, TextAlignmentOptions.Center);
                Label(surface, "App and time", T(notice.AppKey) + " · " + AgoText(channel), 156, 20, 730, 42, 30, Mist);
                Label(surface, "Sender", T(notice.NameKey), 156, 62, 730, 52, 40, Cream, true);
                string textKey = notice.Hidden ? "live.lock.hidden" : LatestIncomingKey(channel);
                var body = Label(surface, "Text", textKey != null ? T(textKey) : "", 156, 114, 730, 92, 36, Cream,
                    alignment: TextAlignmentOptions.TopLeft);
                body.overflowMode = TextOverflowModes.Ellipsis;
                if (more)
                    Label(surface, "More", MoreText(notice.Count - 1), 156, 208, 730, 42, 31, Mist);
                y += height + 16;
            }

            IconLabel(pageRoot, "Lock icon", Icon.Lock, 466, 1560, 60, Cream);
            Label(pageRoot, "Unlock hint", T("live.lock.hint"), 60, 1632, 872, 50, 32, Cream, false, TextAlignmentOptions.Center);
        }

        private string MoreText(int more) =>
            more == 1 ? T("live.notif.more.one")
            : string.Format(T(more < 5 ? "live.notif.more.few" : "live.notif.more.many"), more);

        private void ShowAndroidHome()
        {
            Label(pageRoot, "Home date", DateText(DateTime.Now, true), 66, 150, 860, 80, 56, Cream);

            float[] columns = { 159, 384, 609, 833 };
            HomeApp(columns[0], 978, Icon.Clock, "live.app.clock", 0x3A4F6B, 0, null);
            HomeApp(columns[1], 978, Icon.Calendar, "live.app.calendar", 0x3D5C47, 0, null);
            HomeApp(columns[2], 978, Icon.Gallery, "live.app.gallery", 0x6B4E7A, 0, null);
            HomeApp(columns[3], 978, Icon.Camera, "live.app.camera", 0x4C5357, 0, null);
            Circle(pageRoot, "Page dot", 482, 1170, 14, Cream);
            Circle(pageRoot, "Page dot", 506, 1170, 14, ColorFrom(0x6B7A7C));
            HomeApp(columns[0], 1306, Icon.Call, "app.contacts.name", 0x2E5E5A, 0, () => Show(Page.Contacts));
            HomeApp(columns[1], 1306, Icon.Messages, "app.sms.name", 0x3A4F6B, Unread("sms"), () => Show(Page.Messages));
            HomeApp(columns[2], 1306, Icon.Chat, "app.chat.short", 0x2E5E5A, SnapchatUnread, OpenChat);
            HomeApp(columns[3], 1306, Icon.Settings, "ui.settings", 0x4C5357, 0, null);

            var search = Panel(pageRoot, "Search", 56, 1583, 880, 110, AndroidSurface).rectTransform;
            search.GetComponent<UnityEngine.UI.Image>().pixelsPerUnitMultiplier = 26f / 55f;
            IconLabel(search, "Search icon", Icon.Search, 44, 30, 50, Mist);
            Label(search, "Search hint", T("live.home.search"), 120, 0, 700, 110, 38, Mist);
        }

        private void HomeApp(float centerX, float centerY, char icon, string labelKey, uint tint, int badge, Action open)
        {
            const float size = 147;
            var circle = Circle(pageRoot, labelKey, centerX - size / 2, centerY - size / 2, size, ColorFrom(tint));
            AddButton(circle, open ?? (() => { }), false);
            IconLabel(circle.rectTransform, "Icon", icon, 37, 37, 73, Color.white);
            var label = Label(pageRoot, labelKey + " label", T(labelKey), centerX - 115, centerY + 84, 230, 54, 34, Cream,
                false, TextAlignmentOptions.Center);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            if (badge <= 0) return;
            var dot = Circle(pageRoot, labelKey + " badge", centerX + 30, centerY - 92, 56, BadgeRed).rectTransform;
            Label(dot, "Count", badge.ToString(), 0, 0, 56, 56, 32, Color.white, true, TextAlignmentOptions.Center);
        }

        private sealed class PhoneBanner
        {
            public string Channel;
            public string AppKey;
            public string SenderKey;
            public string Initial;
            public char Glyph;
            public uint Tint;
            public string TextKey;
            public Action Open;
        }

        private bool ViewingChannel(string channel) =>
            (currentPage == Page.Chat &&
             ((channel == "chat_dominik" && activeChatThread == "dominik") ||
              (channel == "chat_mama" && activeChatThread == "mama"))) ||
            (currentPage == Page.Messages && channel == "sms");

        private PhoneBanner BannerFor(FiredEvent ev)
        {
            string app = string.IsNullOrEmpty(ev.App) ? "app.chat.name" : ev.App;
            var banner = new PhoneBanner { Channel = ev.Channel, AppKey = app, TextKey = ev.TextKey };
            switch (ev.Channel)
            {
                case "chat_dominik":
                    banner.SenderKey = "contact.dominik.chat";
                    banner.Initial = "D";
                    banner.Tint = 0x2E5E5A;
                    banner.Open = () => OpenChatThread("dominik");
                    break;
                case "chat_mama":
                    banner.SenderKey = "contact.mama.chat";
                    banner.Initial = "M";
                    banner.Tint = 0x6B4E7A;
                    banner.Open = () => OpenChatThread("mama");
                    break;
                case "sms":
                    banner.AppKey = "app.sms.name";
                    banner.SenderKey = "app.chat.name";
                    banner.Glyph = Icon.Messages;
                    banner.Tint = 0x3A4F6B;
                    banner.Open = () => Show(Page.Messages);
                    break;
                default:
                    banner.SenderKey = "app.chat.name";
                    banner.Glyph = Icon.Chat;
                    banner.Tint = 0x4C5B5D;
                    banner.Open = () => OpenChatThread(null);
                    break;
            }
            return banner;
        }

        private void QueueBanner(PhoneBanner banner)
        {
            if (laptopMode || !pin.Unlocked) return;
            bannerQueue.Enqueue(banner);
            if (toastRoot == null) ShowNextBanner();
        }

        private void ShowNextBanner()
        {
            PhoneBanner banner = null;
            while (bannerQueue.Count > 0 && banner == null)
            {
                banner = bannerQueue.Dequeue();
                if (banner.Channel != null && ViewingChannel(banner.Channel)) banner = null;
            }
            if (banner == null || laptopMode || !pin.Unlocked) return;

            var previousFont = activeFont;
            activeFont = phoneFont;
            const float width = 942, textX = 164, textWidth = width - textX - 41;
            bool copy = banner.Channel == "sms" && !run.Completed && !run.CodeCopied;
            toastRoot = Box(display, "Notification banner", 25, 107, width, 10);
            var surface = Panel(toastRoot, "Banner body", 0, 0, width, 10, ColorFrom(0x233436));
            surface.pixelsPerUnitMultiplier = 26f / 56f;
            AddButton(surface, () =>
            {
                var open = banner.Open;
                HideBanner();
                open?.Invoke();
            }, false);

            var avatar = Circle(surface.rectTransform, "Avatar", 41, 36, 92, ColorFrom(banner.Tint));
            if (banner.Initial != null)
                Label(avatar.rectTransform, "Initial", banner.Initial, 0, 0, 92, 92, 40, Color.white, false,
                    TextAlignmentOptions.Center);
            else
                IconLabel(avatar.rectTransform, "Icon", banner.Glyph, 21, 21, 50, Color.white);

            var origin = Label(surface.rectTransform, "Origin",
                T(banner.AppKey) + " · " + T(banner.SenderKey) + " · " + T("live.time.now"),
                textX, 30, textWidth, 44, 31, ColorFrom(0xA9B6B4));
            origin.textWrappingMode = TextWrappingModes.NoWrap;
            origin.overflowMode = TextOverflowModes.Ellipsis;
            var body = Label(surface.rectTransform, "Text", T(banner.TextKey), textX, 80, textWidth, 10, 37,
                ColorFrom(0xF1F4F3), alignment: TextAlignmentOptions.TopLeft);
            body.maxVisibleLines = 3;
            body.overflowMode = TextOverflowModes.Ellipsis;
            float bodyHeight = Mathf.Min(Mathf.Ceil(body.GetPreferredValues(body.text, textWidth, 10000).y), 3 * 50);
            body.rectTransform.sizeDelta = new Vector2(textWidth, bodyHeight);
            float height = 80 + bodyHeight + 36;

            if (copy)
            {
                var button = Panel(surface.rectTransform, "Copy code", textX, 80 + bodyHeight + 22, 300, 81, ColorFrom(0x34494B));
                button.pixelsPerUnitMultiplier = 26f / 40f;
                AddButton(button, () =>
                {
                    HideBanner();
                    PerformM08("copy_code");
                }, false);
                Label(button.rectTransform, "Caption", T("live.banner.copy"), 0, 0, 300, 81, 33, ColorFrom(0xDCE3E1), false,
                    TextAlignmentOptions.Center);
                height += 22 + 81;
            }

            toastRoot.sizeDelta = new Vector2(width, height);
            surface.rectTransform.sizeDelta = new Vector2(width, height);
            toastRoot.SetAsLastSibling();
            toastUntil = Time.unscaledTime + BannerSeconds;
            activeFont = previousFont;
        }
    }
}
