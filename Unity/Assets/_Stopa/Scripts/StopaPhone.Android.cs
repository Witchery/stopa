using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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
            internal const char MobileData = '\uE8D5';
            internal const char Sound = '\uE050';
            internal const char Airplane = '\uE195';
            internal const char Send = '\uE5C8';
            internal const char Paste = '\uE14F';
            internal const char Backspace = '\uE14A';
        }

        private const int BatteryPercent = 64;
        private static readonly Color AndroidSurface = ColorFrom(0x1E2A2D);
        private static readonly Color BadgeRed = ColorFrom(0xD93A3A);
        private static readonly Color ChatInk = ColorFrom(0x1A2321);
        private static readonly Color ChatMuted = ColorFrom(0x5E6B68);
        private static readonly Color ChatRule = ColorFrom(0xE6EAE8);

        private TMP_FontAsset phoneFont;
        private TMP_FontAsset phoneLightFont;
        private TMP_FontAsset phoneBoldFont;
        private TMP_FontAsset iconFont;
        private TMP_FontAsset activeFont;
        private Page pinTarget = Page.Home;
        private string pinTargetThread;
        private readonly Dictionary<string, int> readCounts = new Dictionary<string, int>();
        private static readonly (string Thread, string Initial, uint Tint, string NameKey)[] ChatThreads =
        {
            ("dominik", "D", 0x2E5E5A, "contact.dominik.chat"),
            ("mama", "M", 0x6B4E7A, "contact.mama.chat"),
            ("kika", "K", 0x8A5A3C, "contact.kika.name"),
            ("basket", "B", 0x3A4F6B, "live.chat.basket")
        };

        private static bool IsIncoming(FiredEvent ev) => ev.Kind is not ("player_reply" or "player_text" or "chat_system");

        private static string ThreadOf(string channel) =>
            channel != null && channel.StartsWith("chat_", StringComparison.Ordinal) ? channel.Substring(5) : null;

        private const float BannerSeconds = 4f;
        private const float CopiedToastSeconds = 2.5f;
        private const float ChatListHeight = 1225f;
        private readonly Dictionary<string, string> drafts = new Dictionary<string, string>();
        // Replies after debrief belong only to the open chat, never to the closed assessment.
        private readonly Dictionary<string, List<string>> followUps = new();
        private string chatClipboard;
        private TMP_InputField composer;
        private bool composerRefocus;
        private bool keepComposerFocus;
        private RectTransform copiedToast;
        private readonly Queue<PhoneBanner> bannerQueue = new Queue<PhoneBanner>();
        private const float ShadePullPixels = 60f;
        private static readonly Color TypingInk = ColorFrom(0x1F7A6F);
        private bool quietRefresh;
        private int pageShows;
        private string typingState = "";
        private readonly List<UnityEngine.UI.Image> typingDots = new List<UnityEngine.UI.Image>();
        private bool shadeOpen;
        private readonly bool[] quickTiles = { true, true, true, false };

        private void LoadPhoneFonts()
        {
            phoneFont = DynamicFont("Roboto-Regular");
            phoneLightFont = DynamicFont("Roboto-Light");
            phoneBoldFont = DynamicFont("Roboto-Bold");
            iconFont = DynamicFont("MaterialSymbolsRounded-Regular");
            if (phoneBoldFont != null) phoneBoldFont.fallbackFontAssetTable = new List<TMP_FontAsset> { font };
            if (phoneFont != null)
            {
                phoneFont.fallbackFontAssetTable = new List<TMP_FontAsset> { font };
                // Without a bold typeface TMP cannot find the ellipsis for bold text and falls back to Truncate.
                if (phoneBoldFont != null) phoneFont.fontWeightTable[7].regularTypeface = phoneBoldFont;
            }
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
            foreach (var asset in new[] { phoneFont, phoneLightFont, phoneBoldFont, iconFont })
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
            if (currentPage != Page.Lock && !shadeOpen)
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

        private string AgoText(string channel) =>
            AgoTextAt(lastArrivals.TryGetValue(channel, out var time) ? time : scenarioStart);

        private string AgoTextAt(DateTime at)
        {
            int minutes = (int)(DateTime.Now - at).TotalMinutes;
            return minutes < 1 ? T("live.time.now") : string.Format(T("live.time.minutes"), minutes);
        }

        private int IncomingCount(string channel)
        {
            int count = 0;
            var events = run.Core.FiredEvents;
            for (int i = 0; i < events.Count; i++)
                if (events[i].Channel == channel && IsIncoming(events[i])) count++;
            return count;
        }

        private int Unread(string channel) =>
            Math.Max(0, IncomingCount(channel) - (readCounts.TryGetValue(channel, out var read) ? read : 0));

        private void MarkRead(string channel) => readCounts[channel] = IncomingCount(channel);

        private int dismissedAlerts;

        private int SnapchatUnread
        {
            get
            {
                int count = 0;
                foreach (var chat in ChatThreads) count += Unread("chat_" + chat.Thread);
                return count + Unread("system");
            }
        }

        private string LatestIncomingKey(string channel)
        {
            var events = run.Core.FiredEvents;
            for (int i = events.Count - 1; i >= 0; i--)
                if (events[i].Channel == channel && IsIncoming(events[i])) return events[i].TextKey;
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
            var notices = new List<LockNotice>();
            foreach (var chat in ChatThreads)
                notices.Add(new LockNotice { Channel = "chat_" + chat.Thread, AppKey = "app.chat.name", NameKey = chat.NameKey,
                    Initial = chat.Initial, Tint = chat.Tint });
            notices.AddRange(new[]
            {
                new LockNotice { Channel = "sms", AppKey = "app.sms.name", NameKey = "app.chat.name", Glyph = Icon.Mail, Tint = 0x3A4F6B, Hidden = true },
                new LockNotice { Channel = "system", AppKey = "app.chat.name", NameKey = "live.security", Initial = "S", Tint = 0x4C5B5D, Hidden = true }
            });
            notices.RemoveAll(n =>
            {
                n.Count = n.Channel == "system" ? IncomingCount("system") - dismissedAlerts : Unread(n.Channel);
                n.At = lastArrivals.TryGetValue(n.Channel, out var at) ? at : scenarioStart;
                return n.Count == 0;
            });
            notices.Sort((a, b) => b.At.CompareTo(a.At));
            return notices;
        }

        private void OpenFromLock(string channel)
        {
            pinTargetThread = ThreadOf(channel);
            pinTarget = channel is "sms" or "system" ? Page.Messages : Page.Chat;
            Show(Page.Pin);
        }

        private void OpenAfterUnlock()
        {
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
            HomeApp(columns[1], 1306, Icon.Messages, "app.sms.name", 0x3A4F6B, Unread("sms") + Unread("system"), () => Show(Page.Messages));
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
            (currentPage == Page.Chat && activeChatThread != null && ThreadOf(channel) == activeChatThread) ||
            (currentPage == Page.Messages && channel == "sms");

        private PhoneBanner BannerFor(FiredEvent ev)
        {
            string app = string.IsNullOrEmpty(ev.App) ? "app.chat.name" : ev.App;
            var banner = new PhoneBanner { Channel = ev.Channel, AppKey = app, TextKey = ev.TextKey };
            var chat = Array.Find(ChatThreads, t => t.Thread == ThreadOf(ev.Channel));
            if (chat.Thread != null)
            {
                banner.SenderKey = chat.NameKey;
                banner.Initial = chat.Initial;
                banner.Tint = chat.Tint;
                banner.Open = () => OpenChatThread(chat.Thread);
                return banner;
            }
            switch (ev.Channel)
            {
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
                    banner.Open = () => Show(Page.Messages);
                    break;
            }
            return banner;
        }

        private void QueueBanner(PhoneBanner banner)
        {
            if (laptopMode || !pin.Unlocked || shadeOpen || !deviceMargin.gameObject.activeInHierarchy) return;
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
            bannerShownAt = Time.unscaledTime;
            WakeScreen();
            AnimateBanner();
            toastRoot.SetAsLastSibling();
            toastUntil = Time.unscaledTime + BannerSeconds;
            activeFont = previousFont;
        }

        private void OpenChannel(string channel)
        {
            shadeOpen = false;
            if (channel is "sms" or "system") Show(Page.Messages);
            else OpenChatThread(ThreadOf(channel));
        }

        private void SetShade(bool open)
        {
            if (open && (laptopMode || !pin.Unlocked || currentPage is Page.Lock or Page.Pin)) return;
            shadeOpen = open;
            if (open) ClearToast();
            Show(currentPage);
        }

        private void PullGesture(UnityEngine.UI.Image target, bool open)
        {
            target.raycastTarget = true;
            var trigger = target.gameObject.AddComponent<EventTrigger>();
            float travel = 0;
            AddTrigger(trigger, EventTriggerType.BeginDrag, _ => travel = 0);
            AddTrigger(trigger, EventTriggerType.Drag, data => travel += ((PointerEventData)data).delta.y);
            AddTrigger(trigger, EventTriggerType.EndDrag, _ =>
            {
                if (open ? travel < -ShadePullPixels : travel > ShadePullPixels) SetShade(open);
            });
            if (open) AddTrigger(trigger, EventTriggerType.PointerClick, _ => SetShade(true));
        }

        private static void AddTrigger(EventTrigger trigger, EventTriggerType type, Action<BaseEventData> action)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(data => action(data));
            trigger.triggers.Add(entry);
        }

        private void DrawShadeHandle()
        {
            if (shadeOpen || !pin.Unlocked || currentPage is Page.Lock or Page.Pin) return;
            PullGesture(Panel(pageRoot, "Shade pull zone", 0, 0, 992, 100, new Color(1, 1, 1, 0)), true);
        }

        private void DrawShade()
        {
            var shade = Panel(pageRoot, "Notification shade", 0, 0, 992, 1800, ColorFrom(0x0C1416));
            shade.type = UnityEngine.UI.Image.Type.Simple;
            shade.sprite = null;
            PullGesture(shade, false);
            var root = shade.rectTransform;
            AndroidStatusBarOn(root);

            var clock = LiveClock(Label(root, "Shade clock", Clock(DateTime.Now), 56, 112, 300, 120, 104, Cream));
            if (phoneLightFont != null) clock.font = phoneLightFont;
            clock.textWrappingMode = TextWrappingModes.NoWrap;
            clock.ForceMeshUpdate();
            float dateX = 56 + clock.preferredWidth + 32;
            Label(root, "Shade date", DateText(DateTime.Now, false), dateX, 150, 936 - dateX, 60, 36, ColorFrom(0xC9D3D1));

            string[] names = { "live.shade.wifi", "live.shade.data", "live.shade.sound", "live.shade.plane" };
            char[] icons = { Icon.Wifi, Icon.MobileData, Icon.Sound, Icon.Airplane };
            for (int i = 0; i < 4; i++)
            {
                int index = i;
                bool on = quickTiles[i];
                Color ink = on ? ColorFrom(0x0C1F1C) : ColorFrom(0xE5ECEB);
                var tile = Panel(root, names[i], 41 + (i % 2) * 465, 267 + (i / 2) * 183, 445, 163,
                    on ? ColorFrom(0xA3D9D0) : ColorFrom(0x1C2729));
                tile.pixelsPerUnitMultiplier = 26f / 81f;
                AddButton(tile, () =>
                {
                    quickTiles[index] = !quickTiles[index];
                    Show(currentPage);
                }, false);
                IconLabel(tile.rectTransform, "Icon", icons[i], 36, 51, 60, ink);
                Label(tile.rectTransform, "Name", T(names[i]), 128, 30, 300, 54, 37, ink, true).textWrappingMode = TextWrappingModes.NoWrap;
                Label(tile.rectTransform, "State", T(names[i] + (on ? ".on" : ".off")), 128, 84, 300, 46, 31, ink)
                    .textWrappingMode = TextWrappingModes.NoWrap;
            }
            Rule(root, "Brightness", 56, 650, 880, 14, ColorFrom(0x2A3A3D));
            Rule(root, "Brightness level", 56, 650, 545, 14, ColorFrom(0xA3D9D0));

            var notices = LockNotices();
            if (notices.Count == 0)
                Label(root, "Empty", T("live.shade.empty"), 60, 772, 872, 60, 35, ColorFrom(0x8FA3A0), false, TextAlignmentOptions.Center);
            var pageScroll = activeScroll;
            var list = Scroll(root, 36, 700, 920, 870);
            list.GetComponent<UnityEngine.UI.VerticalLayoutGroup>().spacing = 16;
            ShadeSection(list, notices, true, "live.shade.conversations");
            ShadeSection(list, notices, false, "live.shade.alerts");
            activeScroll = pageScroll;

            var clear = Panel(root, "Clear all", 330, 1588, 332, 92, ColorFrom(0x1C2729));
            clear.pixelsPerUnitMultiplier = 26f / 46f;
            AddButton(clear, () =>
            {
                foreach (var notice in LockNotices()) MarkRead(notice.Channel);
                dismissedAlerts = IncomingCount("system");
                SaveProgress();
                SetShade(false);
            }, false);
            Label(clear.rectTransform, "Caption", T("live.shade.clear"), 0, 0, 332, 92, 35, ColorFrom(0xE5ECEB), false,
                TextAlignmentOptions.Center);
            var handle = Panel(root, "Close shade", 346, 1730, 300, 60, new Color(1, 1, 1, 0));
            AddButton(handle, () => SetShade(false), false);
            Panel(handle.rectTransform, "Handle", 48, 24, 204, 12, ColorFrom(0x8FA3A0));
        }

        private void ShadeSection(RectTransform list, List<LockNotice> notices, bool conversations, string titleKey)
        {
            bool title = false;
            foreach (var notice in notices)
            {
                bool chat = notice.Channel.StartsWith("chat_", StringComparison.Ordinal);
                if (chat != conversations) continue;
                if (!title)
                {
                    Label(Row(list, 56), titleKey, T(titleKey), 15, 0, 880, 56, 32, ColorFrom(0xA9B6B4));
                    title = true;
                }
                if (notice.Channel == "system")
                {
                    var alerts = UnreadIncoming("system", notice.Count);
                    for (int i = alerts.Count - 1; i >= 0; i--)
                    {
                        var ev = alerts[i];
                        DateTime at = ev.TextKey != null && eventArrivals.TryGetValue(ev.TextKey, out var recorded) ? recorded : notice.At;
                        DrawShadeCard(list, notice, chat, ev.TextKey, AgoTextAt(at), 0);
                    }
                    continue;
                }
                DrawShadeCard(list, notice, chat, LatestIncomingKey(notice.Channel), AgoText(notice.Channel), notice.Count - 1);
            }
        }

        private List<FiredEvent> UnreadIncoming(string channel, int unreadCount)
        {
            var result = new List<FiredEvent>();
            var events = run.Core.FiredEvents;
            for (int i = events.Count - 1; i >= 0 && result.Count < unreadCount; i--)
                if (events[i].Channel == channel && IsIncoming(events[i])) result.Add(events[i]);
            result.Reverse();
            return result;
        }

        private void DrawShadeCard(RectTransform list, LockNotice notice, bool chat, string textKey, string ago, int extraCount)
        {
            bool more = extraCount > 0;
            float height = more ? 236 : 192;
            var card = Panel(Row(list, height), "Notification " + notice.Channel, 0, 0, 920, height, ColorFrom(0x1C2729));
            card.pixelsPerUnitMultiplier = 26f / 46f;
            string channel = notice.Channel;
            AddButton(card, () => OpenChannel(channel), false);
            var surface = card.rectTransform;
            var avatar = Circle(surface, "Avatar", 41, 36, 92, ColorFrom(notice.Tint)).rectTransform;
            if (chat)
                Label(avatar, "Initial", notice.Initial, 0, 0, 92, 92, 40, Color.white, false, TextAlignmentOptions.Center);
            else
                IconLabel(avatar, "Icon", channel == "sms" ? Icon.Messages : Icon.Chat, 21, 21, 50, Color.white);
            var origin = Label(surface, "Origin", T(notice.AppKey) + " · " + T(notice.NameKey) + " · " + ago,
                164, 28, 720, 44, 31, ColorFrom(0xA9B6B4));
            origin.textWrappingMode = TextWrappingModes.NoWrap;
            origin.overflowMode = TextOverflowModes.Ellipsis;
            var body = Label(surface, "Text", textKey != null ? T(textKey) : "", 164, 76, 720, 92, 36, ColorFrom(0xE5ECEB),
                alignment: TextAlignmentOptions.TopLeft);
            body.overflowMode = TextOverflowModes.Ellipsis;
            if (more)
                Label(surface, "More", MoreText(extraCount), 164, 176, 720, 42, 31, ColorFrom(0xA9B6B4));
        }

        // Match TMP_InputField.TouchScreenKeyboardShouldBeUsed. Desktop WebGL also
        // reports keyboard support, but edits in place and needs Enter to submit.
        private static bool MobileChat => Application.platform is RuntimePlatform.WebGLPlayer or RuntimePlatform.Android
            ? !TouchScreenKeyboard.isInPlaceEditingAllowed
            : TouchScreenKeyboard.isSupported;

        private void DrawComposer(string channel)
        {
            drafts.TryGetValue(channel, out string draft);
            draft ??= "";
            Rule(pageRoot, "Composer separator", 0, 1604, 992, 2, ChatRule);
            if (!string.IsNullOrEmpty(chatClipboard) && !draft.Contains(chatClipboard))
            {
                var paste = Panel(pageRoot, "Paste", 31, 1508, 330, 80, ColorFrom(0xEDF1F0));
                paste.pixelsPerUnitMultiplier = 26f / 40f;
                AddButton(paste, () => PasteClipboard(channel), false);
                IconLabel(paste.rectTransform, "Icon", Icon.Paste, 24, 16, 48, ChatInk);
                var caption = Label(paste.rectTransform, "Caption", T("live.chat.paste") + " " + chatClipboard, 84, 0, 236, 80, 32, ChatInk);
                caption.textWrappingMode = TextWrappingModes.NoWrap;
            }

            if (composer != null)
                composer.transform.SetParent(pageRoot, false);
            else
                composer = CreateComposer(channel, draft);

            var send = Circle(pageRoot, "Send", 844, 1626, 110, ColorFrom(0x1F7A6C));
            AddButton(send, () => SubmitComposer(channel), false);
            IconLabel(send.rectTransform, "Icon", Icon.Send, 27, 27, 56, Color.white);
        }

        private TMP_InputField CreateComposer(string channel, string draft)
        {
            var panel = Panel(pageRoot, "Message input", 31, 1626, 790, 110, ColorFrom(0xEDF1F0));
            panel.pixelsPerUnitMultiplier = 26f / 55f;
            panel.raycastTarget = true;
            var viewport = Box(panel.rectTransform, "Input viewport", 40, 10, 710, 90);
            viewport.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
            var field = panel.gameObject.AddComponent<TMP_InputField>();
            field.targetGraphic = panel;
            field.textViewport = viewport;
            field.textComponent = Label(viewport, "Characters", "", 0, 0, 710, 90, 38, ChatInk);
            field.textComponent.textWrappingMode = TextWrappingModes.NoWrap;
            field.placeholder = Label(viewport, "Prompt", T("live.chat.placeholder"), 0, 0, 710, 90, 38, ChatMuted);
            field.lineType = TMP_InputField.LineType.SingleLine;
            field.shouldHideSoftKeyboard = false;
            field.shouldHideMobileInput = false;
            field.richText = false;
            field.restoreOriginalTextOnEscape = false;
            field.characterLimit = 200;
            field.customCaretColor = true;
            field.caretColor = ColorFrom(0x1F7A6C);
            field.SetTextWithoutNotify(draft);
            field.onValueChanged.AddListener(value => drafts[channel] = value);
            // A separate soft keyboard can report Done on dismissal. In-place editing
            // supports explicit submit (Enter or WebGL OK) as well as the send button.
            if (!MobileChat) field.onSubmit.AddListener(_ => SubmitComposer(channel));
            return field;
        }

        private void FocusComposer()
        {
            EventSystem.current?.SetSelectedGameObject(composer.gameObject);
            composer.ActivateInputField();
            composer.MoveTextEnd(false);
        }

        private void SubmitComposer(string channel)
        {
            drafts.TryGetValue(channel, out string text);
            if (string.IsNullOrWhiteSpace(text)) return;
            if (channel == "chat_dominik" && run.DominikClosed) return;
            drafts[channel] = "";
            keepComposerFocus = true;
            if (run.Completed)
            {
                if (!followUps.TryGetValue(channel, out var messages))
                    followUps[channel] = messages = new List<string>();
                messages.Add(text.Trim());
                PlayEffect(sent);
                lastArrivals[channel] = DateTime.Now;
                Show(currentPage);
            }
            else if (channel == "chat_dominik") SendM08Message("reply_dominik", text);
            else if (channel == "chat_mama") SendM08Message("reply_mom", text);
            else
            {
                run.Note(channel, text);
                PlayEffect(sent);
                lastArrivals[channel] = DateTime.Now;
                Show(currentPage);
            }
        }

        private void PasteClipboard(string channel)
        {
            drafts.TryGetValue(channel, out string draft);
            draft ??= "";
            drafts[channel] = draft.Length > 0 && !draft.EndsWith(" ", StringComparison.Ordinal) ? draft + " " + chatClipboard : draft + chatClipboard;
            keepComposerFocus = true;
            Show(currentPage);
        }

        private void ShowCopiedToast()
        {
            if (laptopMode || !deviceMargin.gameObject.activeInHierarchy) return;
            var previousFont = activeFont;
            activeFont = phoneFont;
            var toast = Panel(display, "Copied toast", 236, 1460, 520, 84, ColorFrom(0x2B3436));
            toast.pixelsPerUnitMultiplier = 26f / 42f;
            Label(toast.rectTransform, "Text", T("live.toast.copied"), 0, 0, 520, 84, 32, ColorFrom(0xF1F4F3), false,
                TextAlignmentOptions.Center);
            if (copiedToast != null) Destroy(copiedToast.gameObject);
            copiedToast = toast.rectTransform;
            copiedToast.SetAsLastSibling();
            Destroy(toast.gameObject, CopiedToastSeconds);
            activeFont = previousFont;
        }

        private void AndroidStatusBarOn(RectTransform root)
        {
            var page = pageRoot;
            pageRoot = root;
            AndroidStatusBar(Cream);
            pageRoot = page;
        }

        // „píše…“ (A5): odvodené z naplánovanej chat_reply, bez nového typu udalosti. Zrušená udalosť
        // (blokovanie, nahlásenie, cancelTags) z fronty zmizne, takže sa „píše…“ pri nej neukáže.
        private float TypingSeconds(string textKey) => Mathf.Min(3f, .8f + .03f * T(textKey).Length);

        private bool IsTyping(string channel)
        {
            if (run.Completed || !scenarioClockStarted || channel == null) return false;
            var core = run.Core;
            var pending = core.PendingEvents;
            for (int i = 0; i < pending.Count; i++)
            {
                var item = pending[i];
                if (item.Kind != "chat_reply" || item.Channel != channel) continue;
                if (core.Elapsed >= item.DueTime - TypingSeconds(item.TextKey)) return true;
            }
            return false;
        }

        private void RefreshTyping(bool alreadyShown)
        {
            string state = "";
            foreach (var chat in ChatThreads)
                if (IsTyping("chat_" + chat.Thread)) state += chat.Thread + ";";
            if (state == typingState) return;
            typingState = state;
            if (alreadyShown || laptopMode || currentPage != Page.Chat || shadeOpen || !deviceMargin.gameObject.activeInHierarchy)
                return;
            quietRefresh = true;
            try { Show(Page.Chat, refreshMessages: true); }
            finally { quietRefresh = false; }
        }

        private void TypingBubble(RectTransform container)
        {
            typingDots.Clear();
            var row = Row(container, 104);
            var bubble = Image(Box(row, "Typing", 0, 0, 190, 104), ColorFrom(0xFCFCF7), SurfaceSprite());
            bubble.type = UnityEngine.UI.Image.Type.Sliced;
            for (int i = 0; i < 3; i++)
                typingDots.Add(Circle(bubble.rectTransform, "Typing dot", 48 + i * 36, 41, 22, ColorFrom(0x8A9997)));
            AnimateTyping();
        }

        // Bodky blikajú postupne ako v prototype (1,1 s, posun 0,18 s); pri Obmedziť pohyb stoja.
        private void AnimateTyping()
        {
            for (int i = 0; i < typingDots.Count; i++)
            {
                var dot = typingDots[i];
                if (dot == null) continue;
                float phase = Mathf.Repeat((Time.unscaledTime - i * .18f) / 1.1f, 1f);
                float alpha = ReducedMotion ? .6f : phase < .4f ? Mathf.Lerp(.25f, 1f, phase / .4f)
                    : phase < .8f ? Mathf.Lerp(1f, .25f, (phase - .4f) / .4f) : .25f;
                var color = dot.color;
                color.a = alpha;
                dot.color = color;
            }
        }

        // Animácie a gestá (A0i, T11). Pri Obmedziť pohyb (ReducedMotion) sa animácie neprehrávajú, gestá ostávajú.
        private const float AppMotionSeconds = .25f;
        private const float AppIconScale = .15f;
        private const float BannerSlideSeconds = .25f;
        private const float EdgeGesturePixels = 60f;
        private const float BannerTop = 107f;
        private float bannerShownAt = -1f;
        private float appMotionStart = -1f;
        private RectTransform closingRoot;

        // Stred ikony na ploche, z ktorej sa appka otvára (súradnice plochy 992 × 1800).
        private static bool AppIcon(Page page, out Vector2 center)
        {
            switch (page)
            {
                case Page.Contacts:
                case Page.Call: center = new Vector2(159, 1306); return true;
                case Page.Messages: center = new Vector2(384, 1306); return true;
                case Page.Chat: center = new Vector2(609, 1306); return true;
                default: center = default; return false;
            }
        }

        private static Vector2 IconPivot(Vector2 center) => new Vector2(center.x / 992f, 1f - center.y / 1800f);

        private bool AppMotionAllowed => !laptopMode && !ReducedMotion && !quietRefresh;

        // Zatvorenie: stará stránka appky ostane nad plochou a zmenší sa späť do svojej ikony.
        private bool BeginAppClose(Page previous, Page next)
        {
            if (!AppMotionAllowed || pageRoot == null || next != Page.Home || previous == Page.Home
                || !AppIcon(previous, out var icon)) return false;
            closingRoot = pageRoot;
            closingRoot.pivot = IconPivot(icon);
            if (fade != null) fade.blocksRaycasts = false;
            return true;
        }

        private void BeginAppMotion(Page previous, Page next, bool closing)
        {
            if (closing)
            {
                openedAt = Time.unscaledTime - 1f;
                fade.alpha = 1;
                closingRoot.SetAsLastSibling();
                appMotionStart = Time.unscaledTime;
                return;
            }
            if (!AppMotionAllowed || previous != Page.Home || next == Page.Home || !AppIcon(next, out var icon)) return;
            pageRoot.pivot = IconPivot(icon);
            pageRoot.localScale = Vector3.one * AppIconScale;
            appMotionStart = Time.unscaledTime;
        }

        private void AnimatePhoneMotion()
        {
            AnimateBanner();
            if (appMotionStart < 0) return;
            float t = Mathf.Clamp01((Time.unscaledTime - appMotionStart) / AppMotionSeconds);
            float eased = t * t * (3f - 2f * t);
            if (closingRoot != null)
            {
                closingRoot.localScale = Vector3.one * Mathf.Lerp(1f, AppIconScale, eased);
                var group = closingRoot.GetComponent<CanvasGroup>();
                if (group != null) group.alpha = 1f - eased;
            }
            else if (pageRoot != null)
                pageRoot.localScale = Vector3.one * Mathf.Lerp(AppIconScale, 1f, eased);
            if (t >= 1f) FinishAppMotion();
        }

        private void FinishAppMotion()
        {
            appMotionStart = -1f;
            if (pageRoot != null) pageRoot.localScale = Vector3.one;
            if (closingRoot == null) return;
            closingRoot.gameObject.SetActive(false);
            Destroy(closingRoot.gameObject);
            closingRoot = null;
        }

        private void AnimateBanner()
        {
            if (toastRoot == null || bannerShownAt < 0) return;
            float t = ReducedMotion ? 1f : Mathf.Clamp01((Time.unscaledTime - bannerShownAt) / BannerSlideSeconds);
            float eased = 1f - (1f - t) * (1f - t);
            float hidden = toastRoot.sizeDelta.y + 20f;
            toastRoot.anchoredPosition = new Vector2(toastRoot.anchoredPosition.x, Mathf.Lerp(hidden, -BannerTop, eased));
            if (t >= 1f) bannerShownAt = -1f;
        }

        // Gesto späť: potiahnutie od ľavého alebo pravého okraja dovnútra. Gesto domov: potiahnutie zdola nahor.
        private void DrawNavigationGestures()
        {
            if (shadeOpen) return;
            var clear = new Color(1, 1, 1, 0);
            if (currentPage is not (Page.Home or Page.Lock or Page.Call))
            {
                EdgeGesture(Panel(pageRoot, "Back gesture left", 0, 100, 36, 1640, clear), 1);
                EdgeGesture(Panel(pageRoot, "Back gesture right", 956, 100, 36, 1640, clear), -1);
            }
            if (currentPage is not (Page.Home or Page.Pin or Page.Call))
            {
                var bottom = Panel(pageRoot, "Home gesture", 0, 1742, 992, 58, clear);
                bottom.raycastTarget = true;
                var trigger = bottom.gameObject.AddComponent<EventTrigger>();
                float rise = 0;
                AddTrigger(trigger, EventTriggerType.BeginDrag, _ => rise = 0);
                AddTrigger(trigger, EventTriggerType.Drag, data => rise += ((PointerEventData)data).delta.y);
                AddTrigger(trigger, EventTriggerType.EndDrag, _ =>
                {
                    if (rise > EdgeGesturePixels) GoHome();
                });
            }
        }

        private void EdgeGesture(UnityEngine.UI.Image strip, int inward)
        {
            strip.raycastTarget = true;
            var trigger = strip.gameObject.AddComponent<EventTrigger>();
            float travel = 0;
            AddTrigger(trigger, EventTriggerType.BeginDrag, _ => travel = 0);
            AddTrigger(trigger, EventTriggerType.Drag, data => travel += ((PointerEventData)data).delta.x * inward);
            AddTrigger(trigger, EventTriggerType.EndDrag, _ =>
            {
                if (travel > EdgeGesturePixels) GoBack();
            });
        }

        // Späť ako na Androide: chat → zoznam → plocha; zámka PIN → zamknutá obrazovka.
        private void GoBack()
        {
            if (laptopMode) return;
            switch (currentPage)
            {
                case Page.Home:
                case Page.Lock:
                case Page.Call:
                    return;
                case Page.Pin:
                    Show(Page.Lock);
                    return;
                case Page.Chat when activeChatThread != null:
                    activeChatThread = null;
                    dominikMenuOpen = false;
                    Show(Page.Chat);
                    return;
                default:
                    activeChatThread = null;
                    Show(Page.Home);
                    return;
            }
        }

        // Domov: z appky na plochu; na zamknutej obrazovke potiahnutie zdola otvorí PIN.
        private void GoHome()
        {
            if (laptopMode || currentPage is Page.Home or Page.Pin or Page.Call) return;
            if (currentPage == Page.Lock)
            {
                pinTarget = Page.Home;
                pinTargetThread = null;
                Show(Page.Pin);
                return;
            }
            Show(Page.Home);
        }
    }
}
