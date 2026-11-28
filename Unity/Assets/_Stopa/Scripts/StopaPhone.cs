using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Stopa
{
    [DisallowMultipleComponent]
    public sealed partial class StopaPhone : MonoBehaviour
    {
        [SerializeField] private TextAsset slovak;
        [SerializeField] private TextAsset english;
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private Sprite frame;
        [SerializeField] private Sprite wallpaper;
        [SerializeField] private Sprite chatIcon;
        [SerializeField] private Sprite smsIcon;
        [SerializeField] private Sprite settingsIcon;
        [SerializeField] private Sprite incomingBubble;
        [SerializeField] private Sprite outgoingBubble;
        [SerializeField] private Sprite verifiedBadge;
        [SerializeField] private Sprite protectedBadge;
        [SerializeField] private Sprite compromisedBadge;

        private enum Page { Home, Chat, Messages, Verification, Settings, Result, Card, Lab, Links, Password, Guide }

        private Dictionary<string, string> sk;
        private Dictionary<string, string> en;
        private M08Run run;
        private bool inEnglish;
        private bool soundEnabled;

        private RectTransform display;
        private RectTransform deviceMargin;
        private RectTransform safeRoot;
        private RectTransform pageRoot;
        private Rect lastSafeArea;
        private Vector2Int lastSize;
        private AudioSource speaker;
        private AudioClip tap;
        private AudioClip notification;
        private CanvasGroup fade;
        private float openedAt;
        private UnityEngine.UI.Button firstButton;

        private void Awake()
        {
            sk = JsonConvert.DeserializeObject<Dictionary<string, string>>(slovak.text);
            en = JsonConvert.DeserializeObject<Dictionary<string, string>>(english.text);
            inEnglish = PlayerPrefs.GetInt("Stopa.English") != 0;
            soundEnabled = PlayerPrefs.GetInt("Stopa.Sound", 1) != 0;
            run = new M08Run();

            speaker = gameObject.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
            tap = Tone("Tap", 520, 700, 0.075f);
            notification = Tone("Message", 660, 920, 0.18f);

            var canvasRoot = (RectTransform)transform;
            safeRoot = Child(canvasRoot, "SafeArea");
            var margin = Child(safeRoot, "Margin");
            deviceMargin = margin;
            Stretch(margin);
            margin.anchorMin = new Vector2(0.02f, 0.018f);
            margin.anchorMax = new Vector2(0.98f, 0.903f);

            var fitted = Child(margin, "PhoneFit");
            var aspect = fitted.gameObject.AddComponent<AspectRatioFitter>();
            aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            aspect.aspectRatio = 1080f / 1920f;
            var phone = Child(fitted, "Phone");
            phone.anchorMin = phone.anchorMax = phone.pivot = new Vector2(0.5f, 0.5f);
            phone.sizeDelta = new Vector2(1080, 1920);
            designSurface = phone;
            fittedSurface = fitted;

            phoneDisplay = Box(phone, "Display", 44, 60, 992, 1800);
            display = phoneDisplay;
            Picture(phone, "Frame", frame, 0, 0, 1080, 1920);
            CreateLaptop(margin);
            ResizePhone();
            deviceMargin.gameObject.SetActive(false);
            GetComponent<StopaRoom>().Initialize(this, safeRoot);
        }

        internal void OpenDevice(bool laptop)
        {
            laptopMode = laptop;
            fittedSurface.gameObject.SetActive(!laptop);
            laptopFit.gameObject.SetActive(laptop);
            display = laptop ? laptopDisplay : phoneDisplay;
            deviceMargin.gameObject.SetActive(true);
            Show(Page.Home);
        }

        internal void CloseDevice()
        {
            if (pageRoot != null) pageRoot.gameObject.SetActive(false);
            deviceMargin.gameObject.SetActive(false);
        }

        internal string TextForRoom(string key) => T(key);

        internal void PlayRoomSound()
        {
            if (soundEnabled) speaker.PlayOneShot(tap);
        }

        private string T(string key) => (inEnglish ? en : sk)[key];

        private void Update()
        {
            ResizePhone();
            if (fade != null)
                fade.alpha = Mathf.Clamp01((Time.unscaledTime - openedAt) / 0.14f);
        }

        private void OnDestroy()
        {
            if (tap != null) Destroy(tap);
            if (notification != null) Destroy(notification);
        }

        private void Show(Page page)
        {
            activeScroll = null;
            if (pageRoot != null)
            {
                pageRoot.gameObject.SetActive(false);
                Destroy(pageRoot.gameObject);
            }

            pageRoot = Child(display, page.ToString());
            Stretch(pageRoot);
            fade = pageRoot.gameObject.AddComponent<CanvasGroup>();
            fade.alpha = 0;
            openedAt = Time.unscaledTime;
            firstButton = null;
            if (laptopMode)
                ShowLaptop(page);
            else
                ShowPhonePage(page);

            if (activeScroll != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(activeScroll.content);
                bool showRecentMessages = page == Page.Chat && run.RefusedOnce;
                activeScroll.verticalNormalizedPosition = showRecentMessages ? 0 : 1;
            }

            if (firstButton != null && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
        }

        private void ShowPhonePage(Page page)
        {
            Fill(pageRoot, "Paper", page == Page.Home ? Paper : Color.white);
            if (page == Page.Home)
                Picture(pageRoot, "Wallpaper", wallpaper, 0, 0, 992, 1800);

            Color topText = page == Page.Home ? ColorFrom(0xFFE8E9) : Ink;
            Label(pageRoot, "Brand", "STOPA", 60, 48, 350, 56, 44, topText, true);
            Label(pageRoot, "Clock", "08:42", 700, 48, 232, 56, 35, topText, false, TextAlignmentOptions.MidlineRight);

            switch (page)
            {
                case Page.Home: ShowHome(); break;
                case Page.Chat: ShowChat(); break;
                case Page.Messages: ShowMessages(); break;
                case Page.Verification: ShowVerification(); break;
                case Page.Settings: ShowSettings(); break;
                case Page.Result: ShowResult(); break;
                case Page.Card: ShowCard(); break;
                case Page.Lab: ShowLab(); break;
                case Page.Links: ShowLinks(); break;
                case Page.Password: ShowPassword(); break;
                case Page.Guide: ShowGuide(); break;
            }
        }

        private void OpenChat()
        {
            switch (run.Step)
            {
                case M08Step.Verification: Show(Page.Verification); break;
                case M08Step.Result: Show(Page.Result); break;
                default: Show(Page.Chat); break;
            }
        }

        private void Restart()
        {
            run = new M08Run();
            Show(Page.Home);
        }

        private void Act(M08Choice choice)
        {
            if (!run.Choose(choice)) return;
            if (run.Step == M08Step.Result) storyCompleted = true;
            if (soundEnabled && (choice == M08Choice.Verify || run.Step == M08Step.Result))
                speaker.PlayOneShot(notification);
            OpenChat();
        }

        private void ShowHome()
        {
            var homeAccent = ColorFrom(0xFF9AB2);
            var homeText = ColorFrom(0xFFE8E9);
            Label(pageRoot, "HomeSubtitle", T("ui.home.subtitle"), 60, 140, 872, 55, 37, homeAccent, true);
            Label(pageRoot, "HomeTitle", T("ui.home.title"), 60, 195, 872, 111, 88, homeText, true);
            AppTile(chatIcon, "app.chat.name", 68, OpenChat);
            AppTile(smsIcon, "app.sms.name", 384, () => Show(Page.Messages));
            AppTile(settingsIcon, "ui.settings", 700, () => Show(Page.Settings));

            Panel(pageRoot, "Mission", 60, 707, 872, 590, ColorFrom(0x361C2B));
            Label(pageRoot, "MissionLabel", T("ui.home.mission"), 108, 748, 776, 56, 35, homeAccent, true);
            Label(pageRoot, "MissionTitle", T("m08.title"), 108, 823, 776, 143, 71, homeText, true);
            Label(pageRoot, "MissionPrompt", T("ui.home.prompt"), 108, 957, 776, 173, 44, ColorFrom(0xF0C9D3));
            ButtonAt(pageRoot, run.Step == M08Step.Request ? "ui.start" : "ui.resume", 108, 1144, 776, 112, OpenChat, true);

            ButtonAt(pageRoot, "lab.home", 60, 1342, 872, 138, () => Show(Page.Lab), true);
            int completed = (storyCompleted ? 1 : 0) + (linksCompleted ? 1 : 0) + (passwordCompleted ? 1 : 0);
            Label(pageRoot, "Completed", string.Format(T("lab.progress"), completed), 60, 1522, 872, 78, 43, homeText,
                true, TextAlignmentOptions.Center);
        }

        private void ShowChat()
        {
            Header("contact.dominik.chat", "app.chat.name", () => Show(Page.Home), chatIcon, Accent);
            var conversation = Scroll(pageRoot, 60, 345, 872, 735);
            Bubble(conversation, "m08.n1.msg1");
            Bubble(conversation, "m08.n1.msg2");
            if (run.RefusedOnce)
            {
                Bubble(conversation, "m08.msg.refused", true);
                Bubble(conversation, "m08.n2.msg1");
                Bubble(conversation, "m08.n2.msg2");
            }

            if (run.Step == M08Step.ConfirmSend)
            {
                Panel(pageRoot, "Warning", 60, 1110, 872, 190, WarningPaper);
                Label(pageRoot, "WarningText", T("tools.blind_warning"), 96, 1130, 800, 150, 48, Warning, true);
                ButtonAt(pageRoot, "tools.blind_warning.check", 60, 1330, 872, 122, () => Act(M08Choice.Verify));
                ButtonAt(pageRoot, "tools.blind_warning.continue", 60, 1474, 872, 122, () => Act(M08Choice.Confirm));
                ButtonAt(pageRoot, "ui.back", 60, 1618, 872, 112, () => Act(M08Choice.Cancel));
            }
            else
            {
                Label(pageRoot, "SafetyHint", T("ui.chat.hint"), 60, 1100, 872, 112, 37, Muted);
                ButtonAt(pageRoot, "tools.other_channel.name", 60, 1240, 872, 144, () => Act(M08Choice.Verify));
                ButtonAt(pageRoot, run.RefusedOnce ? "m08.n2.send" : "m08.n1.send", 60, 1408, 872, 144, () => Act(M08Choice.Send));
                ButtonAt(pageRoot, run.RefusedOnce ? "m08.n2.refuse" : "m08.n1.refuse", 60, 1576, 872, 144, () => Act(M08Choice.Refuse));
            }
        }

        private void ShowMessages()
        {
            Header("app.sms.name", "ui.sms.origin", () => Show(Page.Home), smsIcon, Teal);
            var messages = Scroll(pageRoot, 60, 345, 872, 1040);
            Bubble(messages, "m08.sms.code");
            Paragraph(messages, "ui.sms.hint", 44, Muted);
            if (run.Step == M08Step.Request || run.Step == M08Step.Pressure)
                ButtonAt(pageRoot, "ui.sms.verify", 60, 1550, 872, 155, () => Act(M08Choice.Verify), true);
            else
                ButtonAt(pageRoot, "ui.resume", 60, 1550, 872, 155, OpenChat, true);
        }

        private void ShowVerification()
        {
            Header("contact.dominik.phone", "ui.sms.known", () => Show(Page.Home), smsIcon, Teal);
            var conversation = Scroll(pageRoot, 60, 345, 872, 900);
            Paragraph(conversation, "tools.other_channel.hint", 42, Muted);
            Bubble(conversation, "m08.v.ask", true);
            Bubble(conversation, "m08.v.reply1");
            Bubble(conversation, "m08.v.reply2");
            ButtonAt(pageRoot, "m08.v.warn", 60, 1370, 872, 155, () => Act(M08Choice.WarnClass));
            ButtonAt(pageRoot, "m08.v.block", 60, 1550, 872, 155, () => Act(M08Choice.Report));
        }

        private void ShowSettings()
        {
            Header("ui.settings", "ui.home.subtitle", () => Show(Page.Home), settingsIcon, Muted);
            Section(pageRoot, T("ui.language"), 390);
            ButtonAt(pageRoot, "Slovenčina", 60, 480, 414, 140, () => SetLanguage(false), !inEnglish, literal: true);
            ButtonAt(pageRoot, "English", 518, 480, 414, 140, () => SetLanguage(true), inEnglish, literal: true);
            Section(pageRoot, T("ui.sound"), 740);
            ButtonAt(pageRoot, soundEnabled ? "ui.sound.on" : "ui.sound.off", 60, 830, 872, 140, ToggleSound);
#if UNITY_STANDALONE && !UNITY_EDITOR
            ButtonAt(pageRoot, "ui.quit", 60, 1382, 872, 140, Application.Quit);
#endif
            ButtonAt(pageRoot, "ui.home", 60, 1550, 872, 155, () => Show(Page.Home), true);
        }

        private void SetLanguage(bool englishSelected)
        {
            inEnglish = englishSelected;
            PlayerPrefs.SetInt("Stopa.English", inEnglish ? 1 : 0);
            PlayerPrefs.Save();
            Show(Page.Settings);
        }

        private void ToggleSound()
        {
            soundEnabled = !soundEnabled;
            PlayerPrefs.SetInt("Stopa.Sound", soundEnabled ? 1 : 0);
            PlayerPrefs.Save();
            Show(Page.Settings);
        }

        private void ShowResult()
        {
            bool lost = run.Ending == M08Ending.Compromised;
            bool verified = run.Ending == M08Ending.Warned || run.Ending == M08Ending.Reported;
            string outcome = lost ? "m08.hacked" : verified ? "m08.verified" : "m08.refuse";
            Sprite badge = lost ? compromisedBadge : verified ? verifiedBadge : protectedBadge;

            Header("ui.result", "ui.result.indicator", () => Show(Page.Home), null, Accent);
            var report = Scroll(pageRoot, 60, 335, 872, 1050);
            var hero = Row(report, 220);
            Picture(hero, "ResultEmblem", badge, 0, 30, 150, 150);
            Label(hero, "Ending", T(outcome + ".title"), 180, 15, 692, 190, 73, Ink, true);
            var stats = Row(report, 150);
            Stat(stats, 0, "ui.result.account", lost ? "ui.result.lost" : "ui.result.safe", lost ? Warning : Teal);
            Stat(stats, 452, "ui.result.verified", verified ? "ui.result.yes" : "ui.result.no", verified ? Teal : Muted);
            Paragraph(report, "ui.result.feedback", 36, Accent, true);
            if (lost)
            {
                Bubble(report, "m08.hacked.notif1");
                Bubble(report, "m08.hacked.notif2");
                Bubble(report, "m08.hacked.msg");
            }
            else
            {
                string followup = !verified ? "m08.refuse.next" : run.Ending == M08Ending.Warned
                    ? "m08.verified.next_warn" : "m08.verified.next_block";
                Bubble(report, followup);
            }
            Paragraph(report, outcome + ".explain", 48, Ink);
            string evidence = lost ? "send" : verified ? "refuse_verified" : "refuse";
            Paragraph(report, "index.evidence.2_1." + evidence, 40, Muted);

            ButtonAt(pageRoot, "ui.result.card", 60, 1414, 872, 144, () => Show(Page.Card), true);
            ButtonAt(pageRoot, "ui.restart", 60, 1582, 872, 144, Restart);
        }

        private void ShowCard()
        {
            Header("ui.card.title", "m08.title", () => Show(Page.Result), verifiedBadge, Accent);
            var advice = Scroll(pageRoot, 60, 340, 872, 1175);
            Paragraph(advice, "ui.card.prevention", 38, Accent, true);
            foreach (string key in new[] { "card.m08.do.1", "card.m08.do.2", "card.m08.do.3", "card.m08.set.1" })
                Bubble(advice, key);
            Paragraph(advice, "ui.card.recovery", 38, Accent, true);
            Bubble(advice, "card.m08.if.1");
            Bubble(advice, "card.m08.if.2");
            ButtonAt(pageRoot, "ui.result.return", 60, 1582, 872, 144, () => Show(Page.Result), true);
        }
    }
}
