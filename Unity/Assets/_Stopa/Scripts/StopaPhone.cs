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
        // Tapeta notebooku; izba ju dáva aj na obrazovku 3D modelu notebooku.
        internal Texture2D Landscape => landscape;
        [SerializeField] private Sprite chatIcon;
        [SerializeField] private Sprite smsIcon;
        [SerializeField] private Sprite settingsIcon;
        [SerializeField] private Sprite protectedBadge;
        [SerializeField] private Sprite compromisedBadge;

        private enum Page { Home, Chat, Messages, Contacts, Call, Settings, Result, Card, Lab, Links, Password, Guide, Pin, Cases, Case, Report, BrowserScan, ServerDemo, RoomTasks, Badges, Dossier, Lock, Mail, Browser }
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
        private AudioSource ringer;
        private AudioClip tap;
        private AudioClip notification;
        private AudioClip vibration;
        private AudioClip sent;
        private AudioClip mail;
        private CanvasGroup fade;
        private float openedAt;
        private UnityEngine.UI.Button firstButton;

        private DateTime scenarioStart = DateTime.Now;
        private readonly Dictionary<string, DateTime> firstArrivals = new Dictionary<string, DateTime>();
        private readonly Dictionary<string, DateTime> lastArrivals = new Dictionary<string, DateTime>();
        private readonly Dictionary<string, DateTime> eventArrivals = new Dictionary<string, DateTime>();
        private readonly List<TextMeshProUGUI> clockLabels = new List<TextMeshProUGUI>();
        private long shownMinute = -1;

        private string activeChatThread;
        private bool dominikMenuOpen;
        private string activeCallContact;
        private float callStartedAt;
        private int callStage;
        private bool callAfterAction;
        private bool scenarioClockStarted;
        private float toastUntil;

        private void Awake()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLInput.mobileKeyboardSupport = true;
#endif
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
            pin = new PhonePin(false);
            LoadProgress();
            LoadPhoneFonts();
            comicAtlas = Resources.Load<Texture2D>(ComicAtlasResource);

            speaker = gameObject.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
            tap = Tone("Tap", 520, 700, 0.075f);
            notification = Resources.Load<AudioClip>("StopaSFX/message");
            vibration = Resources.Load<AudioClip>("StopaSFX/vibration");
            sent = Resources.Load<AudioClip>("StopaSFX/sent");
            mail = Resources.Load<AudioClip>("StopaSFX/mail");
            ringer = gameObject.AddComponent<AudioSource>();
            ringer.playOnAwake = false;
            ringer.clip = Resources.Load<AudioClip>("StopaSFX/ring");
            ringer.loop = true;

            var canvasRoot = (RectTransform)transform;
            safeRoot = Child(canvasRoot, "SafeArea");
            var game = Child(safeRoot, "Game");
            Stretch(game);
            gameInput = game.gameObject.AddComponent<CanvasGroup>();
            deviceBackdrop = Child(game, "Device backdrop");
            Stretch(deviceBackdrop);
            Image(deviceBackdrop, new Color(0.04f, 0.025f, 0.07f, 0.32f)).raycastTarget = false;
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
            if (laptop) ScheduleNotebookMail();
            if (laptop && previous is Page.Mail or Page.Browser)
                ShowNotebook(previous);
            else if (!laptop && previous is Page.Chat or Page.Pin or Page.Result)
                OpenChat();
            else if (!laptop && previous == Page.Call)
                Show(Page.Contacts);
            else
                Show(previous switch
                {
                    Page.Password or Page.Guide => Page.Lab,
                    Page.Card when storyCardsCompleted => Page.Lab,
                    Page.Card when storySafetyDeck == null => Page.Lab,
                    Page.Case when activeCase == null || !HasCaseRun(activeCase) => Page.Cases,
                    Page.Dossier when dossierReturn == Page.Case && activeCase == null => Page.Report,
                    _ => previous
                });
        }

        internal void CloseDevice()
        {
            ringer.Stop();
            FinishAppMotion();
            int device = laptopMode ? 1 : 0;
            devicePages[device] = currentPage;
            deviceCases[device] = activeCase;
            deviceDossierSources[device] = dossierReturn;
            deviceReportSources[device] = reportReturn;
            dominikMenuOpen = false;
            shadeOpen = false;
            ClearToast();
            HideLaptopToast();
            hoverSince = -1f;
            StopVoice();
            ResetPasswordChallenge();
            activityAnimation = null;
            pinDigits = "";
            if (pageRoot != null) pageRoot.gameObject.SetActive(false);
            deviceMargin.gameObject.SetActive(false);
            deviceBackdrop.gameObject.SetActive(false);
        }

        internal string TextForRoom(string key) => T(key);

        internal void PlayRoomSound()
        {
            if (soundEnabled) speaker.PlayOneShot(tap);
        }

        private void PlayEffect(AudioClip clip)
        {
            if (soundEnabled && clip != null) speaker.PlayOneShot(clip);
        }

        private void PlayNewMail() => PlayEffect(mail);

        private string T(string key) => (inEnglish ? en : sk)[key];

        private static string Clock(DateTime time) => time.ToString("HH:mm", CultureInfo.InvariantCulture);

        private string MessageTime(string channel, bool first = false)
        {
            var arrivals = first ? firstArrivals : lastArrivals;
            DateTime time = arrivals.TryGetValue(channel, out var at) ? at : scenarioStart;
            return time.Date == DateTime.Today ? Clock(time) : T("live.day." + (int)time.DayOfWeek);
        }

        private string EventTime(string textKey, string channel)
        {
            if (textKey != null && eventArrivals.TryGetValue(textKey, out var at))
                return at.Date == DateTime.Today ? Clock(at) : T("live.day." + (int)at.DayOfWeek);
            return MessageTime(channel);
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
            UpdateNotebook();
            UpdateCall();
            UpdateClocks();
            UpdatePin();
            AnimateTyping();
            AnimatePhoneMotion();
            UpdateScreenDim();
            if (!wokeThisFrame && !MenuOpen && !DebriefOpen && !laptopMode && currentPage == Page.Pin && fittedSurface.gameObject.activeInHierarchy)
                ReadPinKeyboard();
            if (fade != null)
                fade.alpha = ReducedMotion ? 1 : Mathf.Clamp01((Time.unscaledTime - openedAt) / 0.14f);
        }

        private void OnDestroy()
        {
            ReleaseTheme();
            ReleasePhoneFonts();
            EndPasswordCutscene();
            if (cutsceneSound != null) Destroy(cutsceneSound);
            if (tap != null) Destroy(tap);
        }

        private void Show(Page page, bool refreshMessages = false)
        {
            if (currentPage == Page.Call && (page != Page.Call || callStage != 0 || laptopMode))
                ringer.Stop();
            StopVoice();
            EndPasswordCutscene();
            if (currentPage == Page.Password && page != Page.Password) ResetPasswordChallenge();
            else ClearPasswordView();
            if (!laptopMode && !pin.Unlocked && page is not (Page.Lock or Page.Pin))
                page = Page.Lock;
            if (page != Page.Pin)
                pinDigits = "";
            if (page != Page.Chat)
                dominikMenuOpen = false;
            // A typing indicator or incoming message must not close the native keyboard.
            bool retainInput = refreshMessages && page == Page.Chat && !laptopMode &&
                composer != null && composer.isFocused && !run.Completed;
            composerRefocus = !MobileChat && (keepComposerFocus || (composer != null && composer.isFocused));
            keepComposerFocus = false;
            if (retainInput) composer.transform.SetParent(display, false);
            else composer = null;
            if (page != currentPage || laptopMode)
                shadeOpen = false;
            Page previousPage = currentPage;
            FinishAppMotion();
            currentPage = page;
            activityAnimation = null;
            activeScroll = null;
            bool closeToIcon = BeginAppClose(previousPage, page);
            if (pageRoot != null && !closeToIcon)
            {
                pageRoot.gameObject.SetActive(false);
                Destroy(pageRoot.gameObject);
            }

            pageRoot = Child(display, page.ToString());
            Stretch(pageRoot);
            fade = pageRoot.gameObject.AddComponent<CanvasGroup>();
            fade.alpha = ReducedMotion || quietRefresh ? 1 : 0;
            openedAt = quietRefresh ? Time.unscaledTime - 1f : Time.unscaledTime;
            pageShows++;
            firstButton = null;
            activeFont = laptopMode ? null : phoneFont;
            if (laptopMode)
                ShowLaptop(page);
            else
                ShowPhonePage(page);
            activeFont = null;
            BeginAppMotion(previousPage, page, closeToIcon);
            if (!quietRefresh) WakeScreen();
            LayerGlass();

            if (toastRoot != null)
                toastRoot.SetAsLastSibling();
            if (copiedToast != null)
                copiedToast.SetAsLastSibling();
            if (laptopToast != null)
                laptopToast.SetAsLastSibling();

            if (activeScroll != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(activeScroll.content);
                bool showRecentMessages = (page == Page.Chat && activeChatThread != null) ||
                    page == Page.Messages ||
                    (page == Page.Case && activeCase == "m11");
                activeScroll.verticalNormalizedPosition = showRecentMessages ? 0 : 1;
            }

            if (retainInput && composer.transform.parent == display)
            {
                Destroy(composer.gameObject);
                composer = null;
            }
            if (!retainInput && !MenuOpen && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(firstButton != null ? firstButton.gameObject : null);
            if (!retainInput && composer != null && composerRefocus && !MenuOpen)
                FocusComposer();
        }

        private void ShowPhonePage(Page page)
        {
            bool casebook = page is Page.Cases or Page.Case or Page.Report or Page.BrowserScan or Page.ServerDemo or Page.RoomTasks or Page.Badges or Page.Dossier or Page.Call;
            bool android = page is Page.Home or Page.Lock;
            bool chatList = page == Page.Chat && activeChatThread == null;
            bool pinPad = page == Page.Pin;
            Fill(pageRoot, "Paper", pinPad ? PinNight : casebook || android ? Night : chatList ? Color.white : Paper);
            if (android)
            {
                if (landscape != null)
                    CoverArt(pageRoot, 0.72f);
                else
                    Picture(pageRoot, "Wallpaper", wallpaper, 0, 0, 992, 1800);
                Wash(pageRoot, "Wallpaper shade", new Color(.02f, .06f, .08f, .67f), new Color(.03f, .08f, .11f, .16f));
            }
            else if (!casebook && !chatList && !pinPad)
                Wash(pageRoot, "App paper", new Color(.98f, .98f, .91f, .35f), new Color(.36f, .64f, .62f, .19f));

            AndroidStatusBar(android || casebook || pinPad ? Cream : Ink);

            switch (page)
            {
                case Page.Home: ShowAndroidHome(); break;
                case Page.Lock: ShowLock(); break;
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
                android || casebook || pinPad ? Mist : ColorFrom(0x4F696C));
            DrawShadeHandle();
            DrawNavigationGestures();
            if (shadeOpen) DrawShade();
        }

        private void OpenChat()
        {
            if (!pin.Unlocked)
            {
                Show(Page.Lock);
                return;
            }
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
            if (m08Scenario.TryGetAction(actionId, out var copyDef) && copyDef.CopyKey != null)
            {
                chatClipboard = T(copyDef.CopyKey);
                ShowCopiedToast();
            }
            if (run.Perform(actionId, out var def, out var immediate))
            {
                if (actionId == "snap_call") PlayEffect(ringer.clip);
                if (def != null && !string.IsNullOrEmpty(def.Leak))
                    leaks.Add(def.Leak);
                HandleM08Events(immediate, false);
                SaveProgress();
            }
            dominikMenuOpen = false;
            if (currentPage is Page.Chat or Page.Messages or Page.Contacts or Page.Home)
                Show(currentPage);
        }

        private void SendM08Message(string actionId, string text)
        {
            if (!pin.Unlocked)
            {
                OpenChat();
                return;
            }
            if (run.SendMessage(actionId, text, out var recorded, out var immediate))
            {
                PlayEffect(sent);
                if (recorded != null && !string.IsNullOrEmpty(recorded.Leak))
                    leaks.Add(recorded.Leak);
                if (m08Scenario.TryGetAction(actionId, out var def))
                {
                    firstArrivals.TryAdd(def.Channel, DateTime.Now);
                    lastArrivals[def.Channel] = DateTime.Now;
                }
                HandleM08Events(immediate, false);
                SaveProgress();
            }
            Show(currentPage);
        }

        private void StartScenarioClock()
        {
            scenarioClockStarted = true;
            scenarioStart = DateTime.Now;
            firstArrivals.Clear();
            lastArrivals.Clear();
            eventArrivals.Clear();
            var events = run.Core.FiredEvents;
            for (int i = 0; i < events.Count; i++)
            {
                var ev = events[i];
                if (string.IsNullOrEmpty(ev.Channel)) continue;
                DateTime at = scenarioStart.AddSeconds(-ev.AgeSeconds);
                if (!firstArrivals.TryGetValue(ev.Channel, out var first) || at < first) firstArrivals[ev.Channel] = at;
                if (!lastArrivals.TryGetValue(ev.Channel, out var last) || at > last) lastArrivals[ev.Channel] = at;
                if (!string.IsNullOrEmpty(ev.TextKey)) eventArrivals[ev.TextKey] = at;
                if ((ev.Read || run.Completed) && IsIncoming(ev))
                    readCounts[ev.Channel] = (readCounts.TryGetValue(ev.Channel, out int read) ? read : 0) + 1;
            }
        }

        private void FinishM08AndShowDebrief()
        {
            if (!run.Completed)
            {
                var evaluation = run.Finish(out var delivered);
                // Closing the morning early must still timestamp Kika and both account notices.
                HandleM08Events(delivered, false);
                ClearToast();
                RecordScore(evaluation.Indicator, evaluation.Score, evaluation.EvidenceKey);
                if (run.CodeSent) leaks.Add("code");
                room.RefreshLabels();
                SaveProgress();
                PlayEffect(notification);
            }
            ShowDebrief();
        }

        private void RestartM08()
        {
            run = new M08Run(m08Scenario);
            scenarioClockStarted = false;
            firstArrivals.Clear();
            lastArrivals.Clear();
            eventArrivals.Clear();
            readCounts.Clear();
            dismissedAlerts = 0;
            followUps.Clear();
            drafts.Clear();
            chatClipboard = null;
            keepComposerFocus = false;
            typingState = "";
            activeChatThread = null;
            dominikMenuOpen = false;
            ClearToast();
            SaveProgress();
            CloseDebrief();
        }

        internal string ContinueKey => run.Completed || run.ConsequenceArrived ? "m08.act.see_debrief" : "m08.act.end_morning";

        internal void ContinueFromRoom()
        {
            PlayRoomSound();
            FinishM08AndShowDebrief();
        }

        internal void OpenReportFromRoom()
        {
            PlayRoomSound();
            OpenOnLaptop(Page.Report);
        }

        private void OpenOnLaptop(Page page)
        {
            CloseDebrief();
            if (laptopMode && deviceMargin.gameObject.activeSelf)
            {
                if (page == Page.Report) OpenReport(Page.Home);
                else Show(page);
                return;
            }
            devicePages[1] = page;
            deviceReportSources[1] = Page.Home;
            room.FocusLaptop();
        }

        private void UpdateM08Events()
        {
            if (toastRoot != null && Time.unscaledTime >= toastUntil)
                HideBanner();
            if (toastRoot == null && bannerQueue.Count > 0)
                ShowNextBanner();

            if (!started || MenuOpen) return;
            if (!scenarioClockStarted) StartScenarioClock();
            if (run.Completed) return;

            var delivered = run.Tick(Time.unscaledDeltaTime);
            int shownBefore = pageShows;
            if (delivered != null && delivered.Count > 0)
            {
                HandleM08Events(delivered, true);
                SaveProgress();
                room.RefreshLabels();
            }
            RefreshTyping(pageShows != shownBefore);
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
                    DateTime now = DateTime.Now;
                    firstArrivals.TryAdd(ev.Channel, now);
                    lastArrivals[ev.Channel] = now;
                    if (!string.IsNullOrEmpty(ev.TextKey)) eventArrivals[ev.TextKey] = now;
                }
                if (ev.Kind == "notification")
                {
                    PlayEffect(notification);
                    QueueBanner(BannerFor(ev));
                    if (currentPage is Page.Home or Page.Chat or Page.Messages or Page.Lock || shadeOpen) refreshCurrent = true;
                }
                else if (ev.Kind == "chat_reply")
                {
                    PlayEffect(notification);
                    if (!ViewingChannel(ev.Channel) || laptopMode || !deviceMargin.gameObject.activeInHierarchy)
                        PlayEffect(vibration);
                    if (ViewingChannel(ev.Channel) || (currentPage == Page.Chat && activeChatThread == null))
                        refreshCurrent = true;
                    if (!ViewingChannel(ev.Channel))
                    {
                        if (currentPage is Page.Home or Page.Lock || shadeOpen) refreshCurrent = true;
                        QueueBanner(BannerFor(ev));
                    }
                }
                else if (ev.Kind == "chat_system" && ViewingChannel(ev.Channel))
                    refreshCurrent = true;
            }
            if (allowRefresh && refreshCurrent && !laptopMode && deviceMargin.gameObject.activeInHierarchy)
                Show(currentPage, refreshMessages: true);
        }

        private void ShowToast(string appKey, string textKey, Action onClick) =>
            QueueBanner(new PhoneBanner { AppKey = appKey, SenderKey = appKey, TextKey = textKey, Glyph = Icon.Chat,
                Tint = 0x4C5B5D, Open = onClick });

        private void ClearToast()
        {
            bannerQueue.Clear();
            HideBanner();
        }

        private void HideBanner()
        {
            if (toastRoot != null)
            {
                toastRoot.gameObject.SetActive(false);
                Destroy(toastRoot.gameObject);
                toastRoot = null;
            }
            toastUntil = 0f;
        }

        private void ShowChat()
        {
            if (activeChatThread == null)
            {
                ShowChatInbox();
                return;
            }
            if (activeChatThread == "security")
            {
                ConversationHeader("live.security", "app.chat.name", 0x375667, "S", () =>
                {
                    activeChatThread = null;
                    Show(Page.Chat);
                }, false);
                MarkRead("system");
                var alerts = Scroll(pageRoot, 60, 365, 872, 1320);
                foreach (var ev in run.Core.FiredEvents)
                    if (ev.Channel == "system" && IsIncoming(ev)) DrawMessageCard(alerts, ev);
                return;
            }
            if (activeChatThread == "mama")
            {
                ShowMamaChat();
                return;
            }
            if (activeChatThread != "dominik")
            {
                ShowThreadChat();
                return;
            }
            ShowDominikChat();
        }

        private void ShowChatInbox()
        {
            IconButton(pageRoot, "Back", Icon.Back, 20, 125, 100, 97, () => Show(Page.Home), Ink);
            var me = Circle(pageRoot, "My avatar", 128, 125, 97, ColorFrom(0xDCE6E4));
            Label(me.rectTransform, "Initial", "T", 0, 0, 97, 97, 40, ColorFrom(0x2E5E5A), false, TextAlignmentOptions.Center);
            Label(pageRoot, "Heading", T("live.chat.title"), 252, 125, 540, 97, 54, ChatInk, true);
            var search = Circle(pageRoot, "Search", 834, 117, 112, ColorFrom(0xEDF1F0));
            AddButton(search, () => { }, false);
            IconLabel(search.rectTransform, "Icon", Icon.Search, 28, 28, 56, ChatInk);

            var threads = new List<(string Channel, string Thread, string Initial, uint Tint, string Name)>();
            foreach (var chat in ChatThreads)
                threads.Add(("chat_" + chat.Thread, chat.Thread, chat.Initial, chat.Tint, chat.NameKey));
            if (IncomingCount("system") > 0)
                threads.Add(("system", "security", "S", 0x375667, "live.security"));
            // Konverzácia, v ktorej niekto píše prvú správu, sa ukáže hneď s „píše…“ (prototyp, A5).
            threads.RemoveAll(t => !lastArrivals.ContainsKey(t.Channel) && !IsTyping(t.Channel));
            DateTime Latest(string channel) => lastArrivals.TryGetValue(channel, out var at) ? at : DateTime.MaxValue;
            threads.Sort((a, b) => Latest(b.Channel).CompareTo(Latest(a.Channel)));

            var list = Scroll(pageRoot, 0, 262, 992, 1330);
            list.GetComponent<VerticalLayoutGroup>().spacing = 0;
            foreach (var thread in threads)
            {
                string preview = thread.Thread == "dominik" && run.Blocked ? T("m08.status.blocked")
                    : thread.Thread == "dominik" && run.Reported ? T("m08.status.reported")
                    : ThreadPreview(thread.Channel);
                string target = thread.Thread;
                bool typing = IsTyping(thread.Channel);
                string time = lastArrivals.ContainsKey(thread.Channel) ? MessageTime(thread.Channel) : "";
                DrawThreadRow(list, thread.Initial, thread.Tint, thread.Name, typing ? T("live.chat.typing") : preview,
                    time, Unread(thread.Channel), () => OpenChatThread(target), typing);
            }

            Rule(pageRoot, "Navigation separator", 0, 1606, 992, 2, ChatRule);
            ChatNav(0, Icon.Map, "live.chat.nav.map", false);
            ChatNav(1, Icon.ChatBubble, "live.chat.nav.chat", true);
            ChatNav(2, Icon.Camera, "live.chat.nav.camera", false);
            ChatNav(3, Icon.Stories, "live.chat.nav.stories", false);
        }

        private string ThreadPreview(string channel)
        {
            if (followUps.TryGetValue(channel, out var messages) && messages.Count > 0)
                return string.Format(T("live.chat.you"), messages[messages.Count - 1]);
            var events = run.Core.FiredEvents;
            for (int i = events.Count - 1; i >= 0; i--)
            {
                if (events[i].Channel != channel) continue;
                string text = events[i].Text ?? T(events[i].TextKey);
                return events[i].Kind is "player_reply" or "player_text" ? string.Format(T("live.chat.you"), text) : text;
            }
            return "";
        }

        private void ChatNav(int index, char icon, string key, bool selected)
        {
            float center = 124 + index * 248;
            Color color = selected ? ColorFrom(0x1F7A6C) : ChatMuted;
            IconLabel(pageRoot, key + " icon", icon, center - 31, 1628, 62, color);
            Label(pageRoot, key, T(key), center - 120, 1692, 240, 48, 31, color, false, TextAlignmentOptions.Center)
                .textWrappingMode = TextWrappingModes.NoWrap;
        }

        private void DrawThreadRow(RectTransform list, string initial, uint tint, string nameKey, string preview, string time,
            int unread, Action onClick, bool typing = false)
        {
            bool bold = unread > 0;
            var row = Row(list, 191);
            var card = Panel(row, nameKey, 0, 0, 992, 191, Color.white);
            card.type = UnityEngine.UI.Image.Type.Simple;
            card.sprite = null;
            AddButton(card, onClick, false);
            var avatar = Circle(card.rectTransform, "Avatar", 46, 32, 127, ColorFrom(tint));
            Label(avatar.rectTransform, "Initial", initial, 0, 0, 127, 127, 50, Color.white, true, TextAlignmentOptions.Center);
            Label(card.rectTransform, "Name", T(nameKey), 209, 30, 560, 64, 41, ChatInk, bold)
                .overflowMode = TextOverflowModes.Ellipsis;
            Label(card.rectTransform, "Time", time, 760, 26, 186, 50, 31, ChatMuted, false, TextAlignmentOptions.MidlineRight);
            var text = Label(card.rectTransform, "Preview", preview, 209, 96, bold ? 600 : 660, 60, 36,
                bold ? ChatInk : ChatMuted, bold);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Ellipsis;
            if (typing) text.color = TypingInk;
            Rule(card.rectTransform, "Divider", 0, 189, 992, 2, ChatRule);
            if (!bold) return;
            var badge = Circle(card.rectTransform, "Unread", 890, 98, 56, BadgeRed);
            Label(badge.rectTransform, "Count", unread.ToString(), 0, 0, 56, 56, 31, Color.white, true, TextAlignmentOptions.Center);
        }

        private void ShowDominikChat()
        {
            ConversationHeader("contact.dominik.chat", "app.chat.name", 0x255D58, "D", () =>
            {
                activeChatThread = null;
                dominikMenuOpen = false;
                Show(Page.Chat);
            }, showMenu: !run.DominikClosed && !run.Completed,
                call: run.DominikClosed || run.Completed ? null : () => PerformM08("snap_call"));

            MarkRead("chat_dominik");
            var conversation = Scroll(pageRoot, 60, 365, 872, ChatListHeight);
            DrawChannelMessages(conversation, "chat_dominik");

            if (run.DominikClosed)
            {
                var status = Panel(pageRoot, "Closed status", 60, 1620, 872, 118, ColorFrom(0xDCE9E4));
                Label(status.rectTransform, "Status text", T(run.Blocked ? "m08.status.blocked" : "m08.status.reported"),
                    30, 14, 812, 90, 36, Ink, true, TextAlignmentOptions.Center);
            }
            else DrawComposer("chat_dominik");

            if (dominikMenuOpen && !run.Completed)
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

            MarkRead("chat_mama");
            var conversation = Scroll(pageRoot, 60, 365, 872, ChatListHeight);
            DrawChannelMessages(conversation, "chat_mama");
            DrawComposer("chat_mama");
        }

        private void ShowThreadChat()
        {
            var thread = Array.Find(ChatThreads, t => t.Thread == activeChatThread);
            if (thread.Thread == null)
            {
                activeChatThread = null;
                ShowChatInbox();
                return;
            }
            string channel = "chat_" + thread.Thread;
            ConversationHeader(thread.NameKey, "app.chat.name", thread.Tint, thread.Initial, () =>
            {
                activeChatThread = null;
                Show(Page.Chat);
            }, showMenu: false);
            MarkRead(channel);
            var conversation = Scroll(pageRoot, 60, 365, 872, ChatListHeight);
            DrawChannelMessages(conversation, channel);
            DrawComposer(channel);
        }

        private void DrawChannelMessages(RectTransform container, string channel)
        {
            var events = run.Core.FiredEvents;
            for (int i = 0; i < events.Count; i++)
            {
                var ev = events[i];
                if (ev.Channel != channel) continue;
                if (ev.Kind == "chat_system")
                {
                    var row = Row(container, 64);
                    Label(row, "System line", T(ev.TextKey), 0, 0, 860, 64, 31, Muted, false, TextAlignmentOptions.Center);
                    continue;
                }
                bool outgoing = ev.Kind is "player_reply" or "player_text";
                Bubble(container, ev.Text ?? ev.TextKey, outgoing, ev.Text != null);
            }
            if (followUps.TryGetValue(channel, out var messages))
                foreach (string text in messages) Bubble(container, text, true, true);
            if (IsTyping(channel)) TypingBubble(container);
        }

        private void ConversationHeader(string contact, string channel, uint tint, string initial, Action back, bool showMenu,
            Action call = null)
        {
            FramedSurface(pageRoot, "Conversation header", 43, 122, 906, 166, ColorFrom(0xFBFCF8), ColorFrom(0xD4E1DE));
            ButtonAt(pageRoot, "‹", 50, 147, 132, 110, back, literal: true, fontSize: 61);
            var avatar = Panel(pageRoot, "Contact avatar", 190, 147, 109, 109, ColorFrom(tint));
            Label(avatar.rectTransform, "Initial", initial, 0, 0, 109, 109, 51, Color.white, true, TextAlignmentOptions.Center);
            float nameWidth = (showMenu ? 450 : 572) - (call != null ? 120 : 0);
            Label(pageRoot, "Contact", T(contact), 325, 143, nameWidth, 72, 54, Ink, true);
            bool typing = IsTyping("chat_" + activeChatThread);
            Label(pageRoot, "Channel", T(typing ? "live.chat.typing" : channel), 327, 218, nameWidth, 47, 32,
                typing ? TypingInk : ColorFrom(tint));
            if (showMenu)
            {
                IconButton(pageRoot, "Contact menu button", Icon.MoreVert, 812, 147, 120, 110, () =>
                {
                    dominikMenuOpen = !dominikMenuOpen;
                    Show(Page.Chat);
                }, Ink);
            }
            if (call != null)
                IconButton(pageRoot, "Snapchat call button", Icon.Call, showMenu ? 692 : 812, 147, 120, 110, call, Ink);
            Label(pageRoot, "Timestamp", MessageTime("chat_" + activeChatThread, true), 60, 301, 872, 53, 32, Muted, false, TextAlignmentOptions.Center);
        }

        private void ShowMessages()
        {
            MarkRead("sms");
            MarkRead("system");
            Header("app.sms.name", "ui.sms.origin", () => Show(Page.Home), smsIcon, Teal);
            var items = new List<FiredEvent>();
            bool hasSms = false;
            var events = run.Core.FiredEvents;
            for (int i = 0; i < events.Count; i++)
            {
                var ev = events[i];
                if (ev.Channel is not ("sms" or "system") || !IsIncoming(ev) || string.IsNullOrEmpty(ev.TextKey)) continue;
                items.Add(ev);
                if (ev.Channel == "sms") hasSms = true;
            }
            if (items.Count == 0)
            {
                Label(pageRoot, "No messages", T("live.sms.empty"), 60, 520, 872, 80, 40, Muted, false, TextAlignmentOptions.Center);
                return;
            }

            bool showCopy = hasSms && !run.Completed;
            var list = Scroll(pageRoot, 60, 355, 872, showCopy ? 990 : 1320);
            for (int i = 0; i < items.Count; i++)
                DrawMessageCard(list, items[i]);

            if (showCopy)
            {
                ButtonAt(pageRoot, run.CodeCopied ? "m08.act.copied_code" : "m08.act.copy_code",
                    60, 1380, 872, 140, () => PerformM08("copy_code"), !run.CodeCopied, fontSize: 38);
            }
        }

        private void DrawMessageCard(RectTransform list, FiredEvent ev)
        {
            bool alert = ev.Channel == "system";
            string appKey = string.IsNullOrEmpty(ev.App) ? "app.chat.name" : ev.App;
            var row = Row(list, 1);
            var card = Panel(row, alert ? "Account alert" : "SMS notification", 0, 0, 860, 1, alert ? WarningPaper : Color.white);
            var surface = card.rectTransform;
            AppGlyph(surface, alert ? "app.chat.name" : "app.sms.name", 34, 28, 96);
            Label(surface, "Sender", T(appKey), 156, alert ? 20 : 40, 520, 58, 48, Ink, true);
            if (alert)
                Label(surface, "Alert badge", T("m08.notice.alert"), 156, 78, 520, 40, 29, Warning, true);
            Label(surface, "SMS time", EventTime(ev.TextKey, ev.Channel), 684, 28, 142, 54, 32, Muted, false, TextAlignmentOptions.MidlineRight);
            float bodyY = 148;
            var body = Label(surface, "SMS text", T(ev.TextKey), 34, bodyY, 792, 1, 42, Ink, false, TextAlignmentOptions.TopLeft);
            float bodyHeight = Mathf.Max(70f, Mathf.Ceil(body.GetPreferredValues(body.text, 792, 10000).y) + 12f);
            body.rectTransform.sizeDelta = new Vector2(792, bodyHeight);
            float totalHeight = bodyY + bodyHeight + 34f;
            surface.sizeDelta = new Vector2(860, totalHeight);
            row.GetComponent<LayoutElement>().preferredHeight = totalHeight;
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

        private static string CallAction(string contactId) =>
            contactId == "mama" ? "call_mom" : contactId == "kika" ? "call_kika" : "call_friend";

        private void StartCall(string contactId)
        {
            activeCallContact = contactId;
            callStartedAt = Time.unscaledTime;
            callStage = 0;
            callAfterAction = m08Scenario.TryGetAction(CallAction(contactId), out var def) &&
                !string.IsNullOrEmpty(def.LineAfterAction) && run.Core.HasAction(def.LineAfterAction);
            if (soundEnabled && ringer.clip != null) ringer.Play();
            Show(Page.Call);
        }

        private void UpdateCall()
        {
            if (currentPage != Page.Call || laptopMode || callStage != 0) return;
            if (!m08Scenario.TryGetAction(CallAction(activeCallContact), out var def)) return;
            float waited = Time.unscaledTime - callStartedAt;
            if (def.NoAnswerSeconds > 0f && waited >= def.NoAnswerSeconds)
                callStage = 2;
            else if (def.NoAnswerSeconds <= 0f && waited >= def.ConnectSeconds)
                callStage = 1;
            if (callStage == 0) return;
            if (!run.Completed && pin.Unlocked && run.Perform(def.Id, out _, out _)) SaveProgress();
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
            string statusKey = callStage == 0 ? "live.call.calling" : callStage == 2 ? "live.call.noanswer" : "live.call.active";
            Label(pageRoot, "Call status", T(statusKey), 60, 460, 872, 48, 34, Mint, true, TextAlignmentOptions.Center);

            if (callStage == 1 && m08Scenario.TryGetAction(CallAction(activeCallContact), out var def))
            {
                string lineKey = callAfterAction && !string.IsNullOrEmpty(def.LineAfterKey) ? def.LineAfterKey : def.LineKey;
                if (!string.IsNullOrEmpty(lineKey))
                {
                    var dialog = Scroll(pageRoot, 60, 550, 872, 920);
                    Bubble(dialog, lineKey);
                }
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
            if (DebriefOpen) ShowDebrief();
        }
    }
}
