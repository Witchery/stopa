using System;
using System.Collections.Generic;
using System.Globalization;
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

        private enum Page { Home, Chat, Messages, Contacts, Call, Settings, Result, Card, Lab, Links, Password, Guide, Pin, Cases, Case, Report, BrowserScan, ServerDemo, RoomTasks, Badges, PinLesson, Dossier }
        private readonly Page[] devicePages = new Page[2];
        private readonly string[] deviceCases = new string[2];
        private readonly Page[] deviceDossierSources = { Page.Report, Page.Report };
        private readonly Page[] deviceReportSources = { Page.Home, Page.Home };
        internal bool FirstMissionPending => !run.Completed;

        private Dictionary<string, string> sk;
        private Dictionary<string, string> en;
        private M08Run run;
        private ActionScenarioDefinition m08Scenario;
        private bool inEnglish;
        private bool soundEnabled;

        private RectTransform display;
        private RectTransform deviceMargin;
        private RectTransform deviceBackdrop;
        private RectTransform safeRoot;
        private RectTransform pageRoot;
        private RectTransform toastRoot;
        private Page currentPage;
        private Rect lastSafeArea;
        private Vector2Int lastSize;
        private AudioSource speaker;
        private AudioClip tap;
        private AudioClip notification;
        private CanvasGroup fade;
        private float openedAt;
        private UnityEngine.UI.Button firstButton;

        private DateTime scenarioStart = DateTime.Now;
        private readonly Dictionary<string, DateTime> firstArrivals = new Dictionary<string, DateTime>();
        private readonly Dictionary<string, DateTime> lastArrivals = new Dictionary<string, DateTime>();
        private readonly List<TextMeshProUGUI> clockLabels = new List<TextMeshProUGUI>();
        private long shownMinute = -1;

        private string activeChatThread;
        private bool dominikMenuOpen;
        private string activeCallContact;
        private float toastUntil;
        private string toastAppKey;
        private string toastTextKey;
        private Action toastAction;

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
            m08Scenario = ActionScenarioDefinition.Parse(story.text);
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
            if (previous is Page.Chat or Page.Pin or Page.Result or Page.PinLesson)
                OpenChat();
            else if (previous == Page.Call)
                Show(Page.Contacts);
            else
                Show(previous switch
                {
                    Page.Password or Page.Guide => Page.Lab,
                    Page.Card when storyCardsCompleted => Page.Lab,
                    Page.Card when storySafetyDeck == null => Page.Result,
                    Page.Case when activeCase == null || !HasCaseRun(activeCase) => Page.Cases,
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
            dominikMenuOpen = false;
            ClearToast();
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

        private static string Clock(DateTime time) => time.ToString("HH:mm", CultureInfo.InvariantCulture);

        private string MessageTime(string channel, bool first = false)
        {
            var arrivals = first ? firstArrivals : lastArrivals;
            DateTime time = arrivals.TryGetValue(channel, out var at) ? at : scenarioStart;
            return time.Date == DateTime.Today ? Clock(time) : T("live.day." + (int)time.DayOfWeek);
        }

        private TextMeshProUGUI LiveClock(TextMeshProUGUI label)
        {
            clockLabels.Add(label);
            return label;
        }

        private void UpdateClocks()
        {
            DateTime now = DateTime.Now;
            long minute = now.Ticks / TimeSpan.TicksPerMinute;
            if (minute == shownMinute) return;
            shownMinute = minute;
            for (int i = clockLabels.Count - 1; i >= 0; i--)
            {
                if (clockLabels[i] == null) clockLabels.RemoveAt(i);
                else clockLabels[i].text = Clock(now);
            }
        }

        private void Update()
        {
            ResizePhone();
            ResizeMenu();
            ReadTabNavigation();
            UpdateActivityAnimation();
            UpdateVoice();
            UpdatePasswordCutscene();
            UpdateM08Events();
            UpdateClocks();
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
            if (page != Page.Chat)
                dominikMenuOpen = false;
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

            if (toastRoot != null)
                toastRoot.SetAsLastSibling();

            if (activeScroll != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(activeScroll.content);
                bool showRecentMessages = (page == Page.Chat && activeChatThread != null) ||
                    (page == Page.Case && activeCase == "m11");
                activeScroll.verticalNormalizedPosition = showRecentMessages ? 0 : 1;
            }

            if (!MenuOpen && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(firstButton != null ? firstButton.gameObject : null);
        }

        private void ShowPhonePage(Page page)
        {
            bool casebook = page is Page.Cases or Page.Case or Page.Report or Page.BrowserScan or Page.ServerDemo or Page.RoomTasks or Page.Badges or Page.Dossier or Page.Call;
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
                case Page.Contacts: ShowContacts(); break;
                case Page.Call: ShowCall(); break;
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
            if (run.Completed)
                Show(Page.Result);
            else
                Show(Page.Chat);
        }

        private void OpenChatThread(string thread)
        {
            activeChatThread = thread;
            dominikMenuOpen = false;
            OpenChat();
        }

        private void PerformM08(string actionId)
        {
            if (!pin.Unlocked)
            {
                OpenChat();
                return;
            }
            if (run.Perform(actionId, out var def, out var immediate))
            {
                if (def != null && !string.IsNullOrEmpty(def.Leak))
                    leaks.Add(def.Leak);
                HandleM08Events(immediate, false);
                SaveProgress();
            }
            dominikMenuOpen = false;
            if (currentPage is Page.Chat or Page.Messages or Page.Contacts or Page.Home)
                Show(currentPage);
        }

        private void FinishM08AndShowDebrief()
        {
            if (!pin.Unlocked)
            {
                OpenChat();
                return;
            }
            var evaluation = run.Finish(out _);
            ClearToast();
            RecordScore(evaluation.Indicator, evaluation.Score, evaluation.EvidenceKey);
            if (run.CodeSent) leaks.Add("code");
            room.RefreshLabels();
            SaveProgress();
            if (soundEnabled) speaker.PlayOneShot(notification);
            Show(Page.Result);
        }

        private void RestartM08()
        {
            run = new M08Run(m08Scenario);
            scenarioStart = DateTime.Now;
            firstArrivals.Clear();
            lastArrivals.Clear();
            activeChatThread = null;
            dominikMenuOpen = false;
            ClearToast();
            SaveProgress();
            Show(Page.Chat);
        }

        private void UpdateM08Events()
        {
            if (toastRoot != null && Time.unscaledTime >= toastUntil)
                ClearToast();

            if (MenuOpen || deviceMargin == null || !deviceMargin.gameObject.activeInHierarchy) return;
            if (!pin.Unlocked || pinLessonPending || run.Completed) return;
            if (laptopMode && laptopWindow != null && !laptopWindow.gameObject.activeInHierarchy && currentPage != Page.Home)
                return;

            var delivered = run.Tick(Time.unscaledDeltaTime);
            if (delivered != null && delivered.Count > 0)
            {
                HandleM08Events(delivered, true);
                SaveProgress();
            }
        }

        private void HandleM08Events(List<FiredEvent> events, bool allowRefresh)
        {
            if (events == null || events.Count == 0) return;
            bool refreshCurrent = false;
            for (int i = 0; i < events.Count; i++)
            {
                var ev = events[i];
                if (!string.IsNullOrEmpty(ev.Channel))
                {
                    firstArrivals.TryAdd(ev.Channel, DateTime.Now);
                    lastArrivals[ev.Channel] = DateTime.Now;
                }
                if (ev.Kind == "notification")
                {
                    if (soundEnabled) speaker.PlayOneShot(notification);
                    ShowToast(string.IsNullOrEmpty(ev.App) ? "app.chat.name" : ev.App, ev.TextKey, FinishM08AndShowDebrief);
                    if (currentPage is Page.Home or Page.Chat) refreshCurrent = true;
                }
                else if (ev.Kind == "chat_reply")
                {
                    if (soundEnabled) speaker.PlayOneShot(notification);
                    bool viewingChannel = currentPage == Page.Chat &&
                        ((ev.Channel == "chat_dominik" && activeChatThread == "dominik") ||
                         (ev.Channel == "chat_mama" && activeChatThread == "mama"));
                    if (viewingChannel || (currentPage == Page.Chat && activeChatThread == null))
                        refreshCurrent = true;
                    else
                    {
                        string target = ev.Channel == "chat_mama" ? "mama" : "dominik";
                        ShowToast(string.IsNullOrEmpty(ev.App) ? "app.chat.name" : ev.App, ev.TextKey,
                            () => OpenChatThread(target));
                    }
                }
            }
            if (allowRefresh && refreshCurrent)
                Show(currentPage);
        }

        private void ShowToast(string appKey, string textKey, Action onClick)
        {
            ClearToast();
            toastAppKey = appKey;
            toastTextKey = textKey;
            toastAction = onClick;
            toastUntil = Time.unscaledTime + 6.5f;

            int width = laptopMode ? 760 : 884;
            int x = laptopMode ? 880 : 54;
            int y = laptopMode ? 24 : 108;
            int height = laptopMode ? 124 : 168;
            toastRoot = Box(display, "Push notification", x, y, width, height);
            var surface = Panel(toastRoot, "Toast body", 0, 0, width, height, Color.white);
            DarkButton(surface, () =>
            {
                var action = toastAction;
                ClearToast();
                action?.Invoke();
            });
            AppGlyph(surface.rectTransform, toastAppKey, 20, (height - 72) * 0.5f, 72);
            Label(surface.rectTransform, "Toast app", T(toastAppKey), 112, 14, width - 190, 42,
                laptopMode ? 26 : 30, Amber, true);
            var body = Label(surface.rectTransform, "Toast text", T(toastTextKey), 112, 56, width - 140, height - 66,
                laptopMode ? 26 : 33, Cream);
            body.enableAutoSizing = true;
            body.fontSizeMin = 21;
            body.fontSizeMax = laptopMode ? 26 : 33;
            toastRoot.SetAsLastSibling();
        }

        private void ClearToast()
        {
            if (toastRoot != null)
            {
                toastRoot.gameObject.SetActive(false);
                Destroy(toastRoot.gameObject);
                toastRoot = null;
            }
            toastAction = null;
            toastUntil = 0f;
        }

        private void ShowHome()
        {
            LiveClock(Label(pageRoot, "Home clock", Clock(DateTime.Now), 60, 180, 872, 224, 172, Cream, true,
                TextAlignmentOptions.Center));
            if (!run.Completed)
                BuildPhoneNotification();
            DrawMissionCard(60, 746, 872);
            if (!run.Completed && pin.Unlocked && !pinLessonPending)
            {
                ButtonAt(pageRoot, run.ConsequenceArrived ? "m08.act.see_debrief" : "m08.act.end_morning",
                    60, 1134, 872, 108, FinishM08AndShowDebrief, run.ConsequenceArrived, fontSize: 36);
                ButtonAt(pageRoot, "report.title", 60, 1266, 872, 112, () => OpenReport(Page.Home), !run.ConsequenceArrived, fontSize: 38);
            }
            else
            {
                ButtonAt(pageRoot, "report.title", 60, 1260, 872, 127, () => OpenReport(Page.Home), true);
            }

            FramedSurface(pageRoot, "Dock", 47, 1448, 898, 271, new Color(.035f, .087f, .105f, .97f), Seam);
            AppTile("app.chat.short", 55, OpenChat, 140);
            AppTile("app.sms.name", 203, () => Show(Page.Messages), 140);
            AppTile("app.contacts.name", 351, () => Show(Page.Contacts), 140);
            AppTile("cases.title", 499, () => Show(Page.Cases), 140);
            AppTile("lab.nav", 647, () => Show(Page.Lab), 140);
            AppTile("ui.settings", 795, () => Show(Page.Settings), 140);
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

        private string LatestChannelMessage(string channel, string fallbackKey)
        {
            string latest = fallbackKey;
            var events = run.Core.FiredEvents;
            for (int i = 0; i < events.Count; i++)
                if (events[i].Channel == channel)
                    latest = events[i].TextKey;
            return latest;
        }

        private void ShowChat()
        {
            if (activeChatThread == null)
            {
                ShowChatInbox();
                return;
            }
            if (activeChatThread == "mama")
            {
                ShowMamaChat();
                return;
            }
            ShowDominikChat();
        }

        private void ShowChatInbox()
        {
            Header("app.chat.name", "m08.inbox.subtitle", () => Show(Page.Home), chatIcon, Accent);
            var list = Scroll(pageRoot, 60, 355, 872, 1130);

            string domPreview = run.Blocked ? "m08.status.blocked"
                : run.Reported ? "m08.status.reported"
                : LatestChannelMessage("chat_dominik", "m08.n1.msg2");
            DrawThreadRow(list, "D", 0x255D58, "contact.dominik.chat", domPreview, MessageTime("chat_dominik"), () => OpenChatThread("dominik"));

            string mamaPreview = LatestChannelMessage("chat_mama", "m08.mama.msg1");
            DrawThreadRow(list, "M", 0x6F5185, "contact.mama.chat", mamaPreview, MessageTime("chat_mama"), () => OpenChatThread("mama"));

            if (run.ConsequenceArrived)
            {
                var alertRow = Row(list, 190);
                var box = FramedSurface(alertRow, "Consequence summary", 0, 0, 860, 178, WarningPaper, Warning);
                Label(box, "Alert title", T("m08.notice.alert"), 28, 16, 804, 48, 34, Warning, true);
                Label(box, "Alert text", T("m08.hacked.notif1"), 28, 68, 804, 92, 34, Ink);
            }

            ButtonAt(pageRoot, run.ConsequenceArrived ? "m08.act.see_debrief" : "m08.act.end_morning",
                60, 1545, 872, 145, FinishM08AndShowDebrief, true, fontSize: 40);
        }

        private void DrawThreadRow(RectTransform list, string initial, uint tint, string nameKey, string previewKey, string time, Action onClick)
        {
            var row = Row(list, 206);
            var card = Panel(row, nameKey, 0, 0, 860, 192, Color.white);
            AddButton(card, onClick, false);
            var avatar = Panel(card.rectTransform, "Avatar", 24, 34, 120, 120, ColorFrom(tint));
            Label(avatar.rectTransform, "Initial", initial, 0, 0, 120, 120, 56, Color.white, true, TextAlignmentOptions.Center);
            Label(card.rectTransform, "Name", T(nameKey), 168, 22, 500, 62, 46, Ink, true);
            Label(card.rectTransform, "Time", time, 680, 26, 150, 48, 30, Muted, false, TextAlignmentOptions.MidlineRight);
            var preview = Label(card.rectTransform, "Preview", T(previewKey), 168, 88, 660, 84, 34, Muted);
            preview.enableAutoSizing = true;
            preview.fontSizeMin = 24;
            preview.fontSizeMax = 34;
        }

        private void ShowDominikChat()
        {
            ConversationHeader("contact.dominik.chat", "app.chat.name", 0x255D58, "D", () =>
            {
                activeChatThread = null;
                dominikMenuOpen = false;
                Show(Page.Chat);
            }, showMenu: !run.DominikClosed);

            var conversation = Scroll(pageRoot, 60, 365, 872, 910);
            DrawChannelMessages(conversation, "chat_dominik");

            if (run.DominikClosed)
            {
                var status = Panel(pageRoot, "Closed status", 60, 1300, 872, 118, ColorFrom(0xDCE9E4));
                Label(status.rectTransform, "Status text", T(run.Blocked ? "m08.status.blocked" : "m08.status.reported"),
                    30, 14, 812, 90, 36, Ink, true, TextAlignmentOptions.Center);
                ButtonAt(pageRoot, "m08.act.end_morning", 60, 1456, 872, 136, FinishM08AndShowDebrief, true, fontSize: 38);
            }
            else if (run.CodeSent)
            {
                string statusKey = run.ConsequenceArrived ? "m08.status.alerts_arrived" : "m08.status.sent_waiting";
                var status = Panel(pageRoot, "Sent status", 60, 1300, 872, 118, run.ConsequenceArrived ? WarningPaper : ColorFrom(0xDCE9E4));
                Label(status.rectTransform, "Status text", T(statusKey), 30, 14, 812, 90, 34,
                    run.ConsequenceArrived ? Warning : Ink, true, TextAlignmentOptions.Center);
                ButtonAt(pageRoot, run.ConsequenceArrived ? "m08.act.see_debrief" : "m08.act.end_morning",
                    60, 1456, 872, 136, FinishM08AndShowDebrief, true, fontSize: 38);
            }
            else
            {
                ReplyTray("chat.reply", 1295);
                ButtonAt(pageRoot, run.CodeCopied ? "m08.act.paste_code" : "m08.act.send_code",
                    85, 1396, 822, 102, () => PerformM08("send_code"), fontSize: 38);
                if (!run.AskedWhy && !run.Refused)
                {
                    ButtonAt(pageRoot, "m08.act.ask_why", 85, 1512, 398, 102, () => PerformM08("ask_why"), fontSize: 36);
                    ButtonAt(pageRoot, "m08.act.refuse_code", 501, 1512, 406, 102, () => PerformM08("refuse_code"), fontSize: 36);
                }
                else if (!run.Refused)
                {
                    ButtonAt(pageRoot, "m08.act.refuse_code", 85, 1512, 822, 102, () => PerformM08("refuse_code"), fontSize: 36);
                }
                else
                {
                    ButtonAt(pageRoot, "m08.act.end_morning", 85, 1512, 822, 102, FinishM08AndShowDebrief, true, fontSize: 36);
                }
                if (!run.Refused)
                    ButtonAt(pageRoot, "m08.act.end_morning", 85, 1626, 822, 90, FinishM08AndShowDebrief, fontSize: 33);
            }

            if (dominikMenuOpen)
            {
                var menu = FramedSurface(pageRoot, "Contact menu", 370, 294, 578, 368, Night, Seam);
                ButtonAt(menu, "m08.act.block", 24, 24, 530, 96, () => PerformM08("block_contact"), fontSize: 34);
                ButtonAt(menu, "m08.act.report", 24, 136, 530, 96, () => PerformM08("report_contact"), fontSize: 34);
                ButtonAt(menu, "ui.back", 24, 248, 530, 96, () => { dominikMenuOpen = false; Show(Page.Chat); }, fontSize: 34);
            }
        }

        private void ShowMamaChat()
        {
            ConversationHeader("contact.mama.chat", "app.chat.name", 0x6F5185, "M", () =>
            {
                activeChatThread = null;
                Show(Page.Chat);
            }, showMenu: false);

            var conversation = Scroll(pageRoot, 60, 365, 872, 910);
            DrawChannelMessages(conversation, "chat_mama");

            if (!run.RepliedMom)
            {
                ReplyTray("chat.reply", 1315);
                ButtonAt(pageRoot, "m08.mama.reply1", 85, 1425, 822, 118, () => PerformM08("reply_mom"), fontSize: 36);
                ButtonAt(pageRoot, "m08.mama.reply2", 85, 1562, 822, 118, () => PerformM08("reply_mom"), fontSize: 36);
            }
            else
            {
                ButtonAt(pageRoot, "m08.inbox.back", 60, 1520, 872, 136, () =>
                {
                    activeChatThread = null;
                    Show(Page.Chat);
                }, true, fontSize: 38);
            }
        }

        private void DrawChannelMessages(RectTransform container, string channel)
        {
            var events = run.Core.FiredEvents;
            for (int i = 0; i < events.Count; i++)
            {
                if (events[i].Channel != channel) continue;
                bool outgoing = events[i].Kind == "player_reply";
                Bubble(container, events[i].TextKey, outgoing);
            }
        }

        private void ConversationHeader(string contact, string channel, uint tint, string initial, Action back, bool showMenu)
        {
            FramedSurface(pageRoot, "Conversation header", 43, 122, 906, 166, ColorFrom(0xFBFCF8), ColorFrom(0xD4E1DE));
            ButtonAt(pageRoot, "‹", 50, 147, 132, 110, back, literal: true, fontSize: 61);
            var avatar = Panel(pageRoot, "Contact avatar", 190, 147, 109, 109, ColorFrom(tint));
            Label(avatar.rectTransform, "Initial", initial, 0, 0, 109, 109, 51, Color.white, true, TextAlignmentOptions.Center);
            float nameWidth = showMenu ? 450 : 572;
            Label(pageRoot, "Contact", T(contact), 325, 143, nameWidth, 72, 54, Ink, true);
            Label(pageRoot, "Channel", T(channel), 327, 218, nameWidth, 47, 32, ColorFrom(tint));
            if (showMenu)
            {
                ButtonAt(pageRoot, "⋮", 812, 147, 120, 110, () =>
                {
                    dominikMenuOpen = !dominikMenuOpen;
                    Show(Page.Chat);
                }, literal: true, fontSize: 54);
            }
            Label(pageRoot, "Timestamp", MessageTime(contact == "contact.mama.chat" ? "chat_mama" : "chat_dominik", true), 60, 301, 872, 53, 32, Muted, false, TextAlignmentOptions.Center);
        }

        private void ReplyTray(string key, int y)
        {
            Panel(pageRoot, "Reply tray", 58, y, 876, 1730 - y, ColorFrom(0xD5E6E0));
            Panel(pageRoot, "Tray handle", 452, y + 20, 88, 9, ColorFrom(0x99BCB2));
            Label(pageRoot, "Reply label", T(key), 90, y + 36, 807, 56, 36, Muted, true);
        }

        private void ShowMessages()
        {
            Header("app.sms.name", "ui.sms.origin", () => Show(Page.Home), smsIcon, Teal);
            Panel(pageRoot, "SMS notification", 62, 377, 868, 390, Color.white);
            AppGlyph(pageRoot, "app.sms.name", 95, 405, 108);
            Label(pageRoot, "Sender", T("app.chat.name"), 227, 397, 491, 64, 53, Ink, true);
            Label(pageRoot, "SMS time", MessageTime("sms"), 745, 397, 148, 62, 33, Muted, false, TextAlignmentOptions.MidlineRight);
            Label(pageRoot, "Verification code", T("m08.msg.code_sent"), 96, 520, 806, 81, 66, Ink, true);
            Label(pageRoot, "SMS advice", T("m08.sms.code"), 96, 609, 806, 126, 36, Muted);

            if (!run.Completed)
            {
                ButtonAt(pageRoot, run.CodeCopied ? "m08.act.copied_code" : "m08.act.copy_code",
                    60, 1380, 872, 140, () => PerformM08("copy_code"), !run.CodeCopied, fontSize: 38);
            }
            ButtonAt(pageRoot, "mission.open.chat", 60, 1550, 872, 145, OpenChat, run.CodeCopied || run.Completed, fontSize: 38);
        }

        private void ShowContacts()
        {
            Header("app.contacts.name", "contacts.subtitle", () => Show(Page.Home), smsIcon, Teal);
            var list = Scroll(pageRoot, 60, 355, 872, 1320);
            DrawContactCard(list, "D", 0x255D58, "contact.dominik.chat", "contacts.role.classmate", "+421 900 111 222", () => StartCall("dominik"));
            DrawContactCard(list, "M", 0x6F5185, "contact.mama.chat", "contacts.role.family", "+421 900 333 444", () => StartCall("mama"));
            DrawContactCard(list, "K", 0x1F6C7A, "contact.kika.name", "contacts.role.classmate", "+421 900 555 666", () => StartCall("kika"));
        }

        private void DrawContactCard(RectTransform list, string initial, uint tint, string nameKey, string roleKey, string number, Action callAction)
        {
            var row = Row(list, 224);
            var card = Panel(row, nameKey, 0, 0, 860, 210, Color.white);
            var avatar = Panel(card.rectTransform, "Avatar", 24, 42, 118, 118, ColorFrom(tint));
            Label(avatar.rectTransform, "Initial", initial, 0, 0, 118, 118, 52, Color.white, true, TextAlignmentOptions.Center);
            Label(card.rectTransform, "Contact name", T(nameKey), 166, 22, 410, 60, 46, Ink, true);
            Label(card.rectTransform, "Contact role", T(roleKey), 166, 82, 410, 44, 30, Muted);
            Label(card.rectTransform, "Contact phone", number, 166, 128, 410, 46, 28, Teal, true);
            ButtonAt(card.rectTransform, "contacts.call", 596, 48, 240, 114, callAction, true, fontSize: 34);
        }

        private void StartCall(string contactId)
        {
            activeCallContact = contactId;
            if (!run.Completed && pin.Unlocked && !pinLessonPending)
            {
                if (contactId == "dominik")
                {
                    if (run.Perform("call_friend", out _, out _)) SaveProgress();
                }
                else if (contactId == "mama")
                {
                    if (run.Perform("call_mom", out _, out _)) SaveProgress();
                }
            }
            if (soundEnabled) speaker.PlayOneShot(notification);
            Show(Page.Call);
        }

        private void ShowCall()
        {
            string nameKey = activeCallContact == "mama" ? "contact.mama.chat"
                : activeCallContact == "kika" ? "contact.kika.name" : "contact.dominik.chat";
            string initial = activeCallContact == "mama" ? "M" : activeCallContact == "kika" ? "K" : "D";
            uint tint = activeCallContact == "mama" ? 0x6F5185u : activeCallContact == "kika" ? 0x1F6C7Au : 0x255D58u;

            var avatar = Panel(pageRoot, "Call avatar", 406, 175, 180, 180, ColorFrom(tint));
            Label(avatar.rectTransform, "Initial", initial, 0, 0, 180, 180, 82, Color.white, true, TextAlignmentOptions.Center);
            Label(pageRoot, "Caller name", T(nameKey), 60, 380, 872, 76, 62, Cream, true, TextAlignmentOptions.Center);
            Label(pageRoot, "Call status", T("contacts.call.active"), 60, 460, 872, 48, 34, Mint, true, TextAlignmentOptions.Center);

            var dialog = Scroll(pageRoot, 60, 550, 872, 920);
            if (activeCallContact == "dominik")
            {
                Bubble(dialog, "m08.call.ask", true);
                Bubble(dialog, "m08.v.reply1");
                Bubble(dialog, "m08.v.reply2");
            }
            else if (activeCallContact == "mama")
            {
                Bubble(dialog, "m08.call.mama.ask", true);
                Bubble(dialog, "m08.call.mama.reply");
            }
            else
            {
                Bubble(dialog, "m08.call.kika.ask", true);
                Bubble(dialog, "m08.call.kika.reply");
            }

            ButtonAt(pageRoot, "contacts.call.end", 60, 1545, 872, 145, () => Show(Page.Contacts), true, fontSize: 42);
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
