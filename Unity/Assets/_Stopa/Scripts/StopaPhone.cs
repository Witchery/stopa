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
        [SerializeField] private Texture2D landscape;
        [SerializeField] private Sprite chatIcon;
        [SerializeField] private Sprite smsIcon;
        [SerializeField] private Sprite settingsIcon;
        [SerializeField] private Sprite protectedBadge;
        [SerializeField] private Sprite compromisedBadge;

        private enum Page { Home, Chat, Messages, Verification, Settings, Result, Card, Lab, Links, Password, Guide, Pin, Cases, Case, Report, BrowserScan, ServerDemo, RoomTasks, Badges, PinLesson, Dossier }
        private readonly Page[] devicePages = new Page[2];
        private readonly string[] deviceCases = new string[2];
        private readonly Page[] deviceDossierSources = { Page.Report, Page.Report };
        private readonly Page[] deviceReportSources = { Page.Home, Page.Home };
        internal bool FirstMissionPending => run.Step != M08Step.Result;

        private Dictionary<string, string> sk;
        private Dictionary<string, string> en;
        private M08Run run;
        private ScenarioDefinition m08Scenario;
        private bool inEnglish;
        private bool soundEnabled;

        private RectTransform display;
        private RectTransform deviceMargin;
        private RectTransform deviceBackdrop;
        private RectTransform safeRoot;
        private RectTransform pageRoot;
        private Page currentPage;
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
            trainingCompleted = (TrainingTask)PlayerPrefs.GetInt(TrainingSaveKey);
            inEnglish = PlayerPrefs.GetInt("Stopa.English") != 0;
            soundEnabled = PlayerPrefs.GetInt("Stopa.Sound", 1) != 0;
            musicEnabled = PlayerPrefs.GetInt(MusicPrefKey, soundEnabled ? 1 : 0) != 0;
            ReducedMotion = PlayerPrefs.GetInt(MotionPrefKey) != 0;
            var story = Resources.Load<TextAsset>("StopaScenarios/m08");
            if (story == null) throw new InvalidOperationException("Missing scenario resource: StopaScenarios/m08");
            m08Scenario = ScenarioDefinition.Parse(story.text);
            run = new M08Run(m08Scenario);
            pin = new PhonePin(PlayerPrefs.GetInt(PinSaveKey) != 0);
            LoadProgress();
            comicAtlas = Resources.Load<Texture2D>(ComicAtlasResource);

            speaker = gameObject.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
            tap = Tone("Tap", 520, 700, 0.075f);
            notification = Tone("Message", 660, 920, 0.18f);

            var canvasRoot = (RectTransform)transform;
            safeRoot = Child(canvasRoot, "SafeArea");
            var game = Child(safeRoot, "Game");
            Stretch(game);
            gameInput = game.gameObject.AddComponent<CanvasGroup>();
            deviceBackdrop = Child(game, "Device backdrop");
            Stretch(deviceBackdrop);
            Image(deviceBackdrop, new Color(0.04f, 0.025f, 0.07f, 0.32f));
            deviceBackdrop.gameObject.SetActive(false);
            var margin = Child(game, "Margin");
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
            room = GetComponent<StopaRoom>();
            room.Initialize(this, game);
            InitializeSoundtrack();
            ShowMenu(MenuPage.Title);
        }

        internal void OpenDevice(bool laptop)
        {
            laptopMode = laptop;
            fittedSurface.gameObject.SetActive(!laptop);
            laptopFit.gameObject.SetActive(laptop);
            display = laptop ? laptopDisplay : phoneDisplay;
            deviceBackdrop.gameObject.SetActive(true);
            deviceMargin.gameObject.SetActive(true);
            int device = laptop ? 1 : 0;
            Page previous = devicePages[device];
            activeCase = deviceCases[device];
            dossierReturn = deviceDossierSources[device];
            reportReturn = deviceReportSources[device];
            if (previous is Page.Chat or Page.Pin or Page.Verification or Page.Result or Page.PinLesson)
                OpenChat();
            else
                Show(previous switch
                {
                    Page.Password or Page.Guide => Page.Lab,
                    Page.Card when storyCardsCompleted => Page.Lab,
                    Page.Card when storySafetyDeck == null => Page.Result,
                    Page.Case when activeCase == null || !cases.ContainsKey(activeCase) => Page.Cases,
                    Page.Dossier when dossierReturn == Page.Case && activeCase == null => Page.Report,
                    _ => previous
                });
        }

        internal void CloseDevice()
        {
            int device = laptopMode ? 1 : 0;
            devicePages[device] = currentPage;
            deviceCases[device] = activeCase;
            deviceDossierSources[device] = dossierReturn;
            deviceReportSources[device] = reportReturn;
            pendingProof = null;
            StopVoice();
            ResetPasswordChallenge();
            activityAnimation = null;
            pinDigits = "";
            pinFeedbackKey = null;
            if (pageRoot != null) pageRoot.gameObject.SetActive(false);
            deviceMargin.gameObject.SetActive(false);
            deviceBackdrop.gameObject.SetActive(false);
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
            ResizeMenu();
            ReadTabNavigation();
            UpdateActivityAnimation();
            UpdateVoice();
            UpdatePasswordCutscene();
            if (!MenuOpen && !laptopMode && currentPage == Page.Pin && fittedSurface.gameObject.activeInHierarchy)
                ReadPinKeyboard();
            if (fade != null)
                fade.alpha = ReducedMotion ? 1 : Mathf.Clamp01((Time.unscaledTime - openedAt) / 0.14f);
        }

        private void OnDestroy()
        {
            ReleaseTheme();
            EndPasswordCutscene();
            if (cutsceneSound != null) Destroy(cutsceneSound);
            if (tap != null) Destroy(tap);
            if (notification != null) Destroy(notification);
        }

        private void Show(Page page)
        {
            StopVoice();
            EndPasswordCutscene();
            if (currentPage == Page.Password && page != Page.Password) ResetPasswordChallenge();
            else ClearPasswordView();
            if (page != Page.Pin)
            {
                pinDigits = "";
                pinFeedbackKey = null;
            }
            currentPage = page;
            activityAnimation = null;
            activeScroll = null;
            if (pageRoot != null)
            {
                pageRoot.gameObject.SetActive(false);
                Destroy(pageRoot.gameObject);
            }

            pageRoot = Child(display, page.ToString());
            Stretch(pageRoot);
            fade = pageRoot.gameObject.AddComponent<CanvasGroup>();
            fade.alpha = ReducedMotion ? 1 : 0;
            openedAt = Time.unscaledTime;
            firstButton = null;
            if (laptopMode)
                ShowLaptop(page);
            else
                ShowPhonePage(page);

            if (activeScroll != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(activeScroll.content);
                bool showRecentMessages = page == Page.Chat && run.RefusedOnce || page == Page.Case && activeCase == "m11";
                activeScroll.verticalNormalizedPosition = showRecentMessages ? 0 : 1;
            }

            if (!MenuOpen && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(firstButton != null ? firstButton.gameObject : null);
        }

        private void ShowPhonePage(Page page)
        {
            bool casebook = page is Page.Cases or Page.Case or Page.Report or Page.BrowserScan or Page.ServerDemo or Page.RoomTasks or Page.Badges or Page.Dossier;
            Fill(pageRoot, "Paper", casebook || page == Page.Home ? Night : Paper);
            if (page == Page.Home)
            {
                if (landscape != null)
                    CoverArt(pageRoot, 0.72f);
                else
                    Picture(pageRoot, "Wallpaper", wallpaper, 0, 0, 992, 1800);
                Wash(pageRoot, "Wallpaper shade", new Color(.02f, .06f, .08f, .67f), new Color(.03f, .08f, .11f, .16f));
            }
            else if (!casebook)
                Wash(pageRoot, "App paper", new Color(.98f, .98f, .91f, .35f), new Color(.36f, .64f, .62f, .19f));

            BuildPhoneStatus(page == Page.Home, casebook);

            switch (page)
            {
                case Page.Home: ShowHome(); break;
                case Page.Chat: ShowChat(); break;
                case Page.Messages: ShowMessages(); break;
                case Page.Verification: ShowVerification(); break;
                case Page.Settings: ShowSettings(); break;
                case Page.Result: DrawOutcome(); break;
                case Page.Card: DrawSafetyCards(false); break;
                case Page.Lab: ShowLab(); break;
                case Page.Links: ShowLinks(); break;
                case Page.Password: DrawPasswordChallenge(); break;
                case Page.Guide: DrawSafetyCards(true); break;
                case Page.Pin: ShowPin(); break;
                case Page.PinLesson: DrawPinLesson(); break;
                case Page.Dossier: DrawDossier(); break;
                case Page.Cases: DrawCases(); break;
                case Page.Case: DrawCase(); break;
                case Page.Report: DrawReport(); break;
                case Page.BrowserScan: DrawBrowserScan(); break;
                case Page.ServerDemo: DrawServerDemo(); break;
                case Page.RoomTasks: DrawRoomTasks(); break;
                case Page.Badges: DrawBadges(); break;
            }

            Panel(pageRoot, "Home indicator", 393, 1765, 206, 12,
                page == Page.Home || casebook ? Mist : ColorFrom(0x4F696C));
        }

        private void OpenChat()
        {
            if (!pin.Unlocked)
            {
                Show(Page.Pin);
                return;
            }
            if (pinLessonPending)
            {
                Show(Page.PinLesson);
                return;
            }
            switch (run.Step)
            {
                case M08Step.Verification: Show(Page.Verification); break;
                case M08Step.Result: Show(Page.Result); break;
                default: Show(Page.Chat); break;
            }
        }

        private void Act(M08Choice choice)
        {
            if (!pin.Unlocked)
            {
                OpenChat();
                return;
            }
            if (!run.Choose(choice)) return;
            if (run.Step == M08Step.Result)
            {
                outcomeBeatIndex = 0;
                RecordScore("2.1", run.Ending == M08Ending.Compromised ? 0 : run.Ending == M08Ending.Protected ? 75 : 100);
                if (run.Ending == M08Ending.Compromised) leaks.Add("code");
                room.RefreshLabels();
            }
            SaveProgress();
            if (soundEnabled && (choice == M08Choice.Verify || run.Step == M08Step.Result))
                speaker.PlayOneShot(notification);
            OpenChat();
        }

        private void ShowHome()
        {
            Label(pageRoot, "Home clock", "08:42", 60, 180, 872, 224, 172, Cream, true,
                TextAlignmentOptions.Center);
            if (run.Step is M08Step.Request or M08Step.Pressure)
                BuildPhoneNotification();
            DrawMissionCard(60, 746, 872);
            ButtonAt(pageRoot, "report.title", 60, 1260, 872, 127, () => OpenReport(Page.Home), true);

            FramedSurface(pageRoot, "Dock", 47, 1448, 898, 271, new Color(.035f, .087f, .105f, .97f), Seam);
            AppTile("app.chat.short", 62, OpenChat);
            AppTile("app.sms.name", 237, () => Show(Page.Messages));
            AppTile("cases.title", 412, () => Show(Page.Cases));
            AppTile("lab.nav", 587, () => Show(Page.Lab));
            AppTile("ui.settings", 762, () => Show(Page.Settings));
        }

        private void DrawMissionCard(int x, int y, int width)
        {
            var card = FramedSurface(pageRoot, "Mission", x, y, width, laptopMode ? 245 : 349, Night, Seam);
            Glyph(card, FirstMissionPending ? Mark.Chat : Mark.Search, 30, 30, 47, Amber);
            Label(card, "Mission heading", T(FirstMissionPending ? "ui.home.mission" : "ui.home.next"),
                103, 23, width - 122, 64, 34, Amber, true);
            bool trainingNext = storyCardsCompleted && !IsComplete(TrainingTask.Links);
            string key = FirstMissionPending ? "ui.home.prompt"
                : !storyCardsCompleted ? "story.homeCards" : trainingNext ? "story.homeTraining"
                : solvedCases.Count < CaseIds.Length ? "ui.home.next.cases" : "ui.home.next.report";
            Label(card, "Mission text", T(key), 33, 99, width - 66, laptopMode ? 86 : 149,
                laptopMode ? 38 : 48, Cream, true);
            string next = FirstMissionPending ? "mission.open.chat" : !storyCardsCompleted ? "story.reviewResult"
                : trainingNext ? "story.toTraining"
                : solvedCases.Count < CaseIds.Length ? "mission.open.cases" : "mission.open.report";
            ButtonAt(card, next,
                31, laptopMode ? 184 : 255, width - 62, laptopMode ? 53 : 79, () =>
                {
                    if (FirstMissionPending || !storyCardsCompleted) OpenChat();
                    else if (trainingNext) Show(Page.Lab);
                    else if (solvedCases.Count < CaseIds.Length) Show(Page.Cases);
                    else OpenReport(Page.Home);
                }, true, fontSize: laptopMode ? 27 : 36);
        }

        private void ShowChat()
        {
            ConversationHeader("contact.dominik.chat", "app.chat.name", 0x255D58);
            bool confirm = run.Step == M08Step.ConfirmSend;
            var conversation = Scroll(pageRoot, 60, 365, 872, confirm ? 755 : 895);
            Bubble(conversation, "m08.n1.msg1");
            Bubble(conversation, "m08.n1.msg2");
            if (run.RefusedOnce)
            {
                Bubble(conversation, "m08.msg.refused", true);
                Bubble(conversation, "m08.n2.msg1");
                Bubble(conversation, "m08.n2.msg2");
            }

            if (confirm)
            {
                Panel(pageRoot, "Warning", 60, 1150, 872, 143, WarningPaper);
                Label(pageRoot, "WarningText", T("tools.blind_warning"), 96, 1166, 800, 112, 48, Warning, true);
                ReplyTray("chat.reply", 1315);
                ButtonAt(pageRoot, "tools.blind_warning.check", 85, 1427, 822, 122, () => Act(M08Choice.Verify));
                ButtonAt(pageRoot, "ui.back", 85, 1566, 391, 124, () => Act(M08Choice.Cancel));
                ButtonAt(pageRoot, "tools.blind_warning.continue", 492, 1566, 415, 124, () => Act(M08Choice.Confirm));
            }
            else
            {
                ReplyTray("chat.reply", 1315);
                ButtonAt(pageRoot, "tools.other_channel.name", 85, 1427, 822, 122, () => Act(M08Choice.Verify));
                ButtonAt(pageRoot, run.RefusedOnce ? "m08.n2.refuse" : "m08.n1.refuse", 85, 1566, 391, 124, () => Act(M08Choice.Refuse));
                ButtonAt(pageRoot, run.RefusedOnce ? "m08.n2.send" : "m08.n1.send", 492, 1566, 415, 124, () => Act(M08Choice.Send));
            }
        }

        private void ConversationHeader(string contact, string channel, uint tint)
        {
            FramedSurface(pageRoot, "Conversation header", 43, 122, 906, 166, ColorFrom(0xFBFCF8), ColorFrom(0xD4E1DE));
            ButtonAt(pageRoot, "‹", 50, 147, 132, 110, () => Show(Page.Home), literal: true, fontSize: 61);
            var avatar = Panel(pageRoot, "Contact avatar", 190, 147, 109, 109, ColorFrom(tint));
            Label(avatar.rectTransform, "Initial", "D", 0, 0, 109, 109, 51, Color.white, true, TextAlignmentOptions.Center);
            Label(pageRoot, "Contact", T(contact), 325, 143, 572, 72, 56, Ink, true);
            Label(pageRoot, "Channel", T(channel), 327, 218, 565, 47, 32, ColorFrom(tint));
            Label(pageRoot, "Timestamp", "08:42", 60, 301, 872, 53, 32, Muted, false, TextAlignmentOptions.Center);
        }

        private void ReplyTray(string key, int y)
        {
            Panel(pageRoot, "Reply tray", 58, y, 876, 1730 - y, ColorFrom(0xD5E6E0));
            Panel(pageRoot, "Tray handle", 452, y + 20, 88, 9, ColorFrom(0x99BCB2));
            Label(pageRoot, "Reply label", T(key), 90, y + 39, 807, 62, 38, Muted, true);
        }

        private void ShowMessages()
        {
            Header("app.sms.name", "ui.sms.origin", () => Show(Page.Home), smsIcon, Teal);
            Panel(pageRoot, "SMS notification", 62, 377, 868, 320, Color.white);
            AppGlyph(pageRoot, "app.sms.name", 95, 405, 108);
            Label(pageRoot, "Sender", T("app.chat.name"), 227, 397, 491, 64, 53, Ink, true);
            Label(pageRoot, "SMS time", "08:42", 745, 397, 148, 62, 33, Muted, false, TextAlignmentOptions.MidlineRight);
            Label(pageRoot, "Verification code", T("m08.msg.code_sent"), 96, 520, 806, 81, 66, Ink, true);
            Label(pageRoot, "SMS advice", T("sms.keep_code"), 96, 609, 806, 63, 40, Muted);
            if (!pin.Unlocked)
                ButtonAt(pageRoot, "app.chat.name", 60, 1550, 872, 155, OpenChat, true);
            else if (run.Step == M08Step.Request || run.Step == M08Step.Pressure)
                ButtonAt(pageRoot, "ui.sms.verify", 60, 1550, 872, 155, () => Act(M08Choice.Verify), true);
            else
                ButtonAt(pageRoot, "ui.resume", 60, 1550, 872, 155, OpenChat, true);
        }

        private void ShowVerification()
        {
            ConversationHeader("contact.dominik.phone", "ui.sms.known", 0x12685D);
            var conversation = Scroll(pageRoot, 60, 365, 872, 895);
            Bubble(conversation, "m08.v.ask", true);
            Bubble(conversation, "m08.v.reply1");
            Bubble(conversation, "m08.v.reply2");
            ReplyTray("chat.next", 1315);
            ButtonAt(pageRoot, "m08.v.warn", 85, 1427, 822, 122, () => Act(M08Choice.WarnClass));
            ButtonAt(pageRoot, "m08.v.block", 85, 1566, 822, 124, () => Act(M08Choice.Report));
        }

        private void ShowSettings()
        {
            Header("ui.settings", "ui.home.subtitle", () => Show(Page.Home), settingsIcon, Muted);
            Section(pageRoot, T("ui.language"), 390);
            ButtonAt(pageRoot, "Slovenčina", 60, 480, 414, 140, () => SetLanguage(false), !inEnglish, literal: true);
            ButtonAt(pageRoot, "English", 518, 480, 414, 140, () => SetLanguage(true), inEnglish, literal: true);
            Section(pageRoot, T("prefs.gameplay"), 718);
            DevicePreferences(60, 815, 872, 131, 151);
        }

        private void SetLanguage(bool englishSelected)
        {
            SaveLanguage(englishSelected);
            room.RefreshLabels();
            Show(Page.Settings);
        }

        private void SaveLanguage(bool englishSelected)
        {
            inEnglish = englishSelected;
            PlayerPrefs.SetInt("Stopa.English", inEnglish ? 1 : 0);
            PlayerPrefs.Save();
        }

    }
}
