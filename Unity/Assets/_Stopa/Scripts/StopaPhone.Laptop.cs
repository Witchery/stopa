using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private bool laptopMode;
        private RectTransform phoneDisplay;
        private RectTransform laptopDisplay;
        private RectTransform laptopFit;
        private RectTransform laptopSurface;
        private RectTransform laptopWindow;
        private RectTransform desktopLauncher;

        private const int MainX = 69;
        private const int ToolsX = 1030;
        private const int ToolsWidth = 535;

        private void CreateLaptop(RectTransform margin)
        {
            laptopFit = Child(margin, "Laptop fit");
            var fitter = laptopFit.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fitter.aspectRatio = 1680f / 1000f;
            laptopSurface = Child(laptopFit, "Laptop");
            laptopSurface.anchorMin = laptopSurface.anchorMax = laptopSurface.pivot = new Vector2(0.5f, 0.5f);
            laptopSurface.sizeDelta = new Vector2(1680, 1000);
            laptopDisplay = Box(laptopSurface, "Laptop display", 0, 0, 1680, 1000);
            laptopFit.gameObject.SetActive(false);
        }

        private void ShowLaptop(Page page)
        {
            laptopWindow = null;
            desktopLauncher = null;
            Fill(pageRoot, "Desktop", ScreenInk);
            CoverArt(pageRoot, .88f);
            Wash(pageRoot, "Desktop shadow", new Color(.02f, .07f, .09f, .04f), new Color(.02f, .07f, .09f, .72f));

            LaptopShortcut("app.chat.name", 26, Page.Chat);
            LaptopShortcut("app.sms.name", 150, Page.Messages);
            LaptopShortcut("app.contacts.name", 274, Page.Contacts);
            LaptopShortcut("lab.nav", 398, Page.Lab);
            LaptopShortcut("cases.title", 522, Page.Cases);
            LaptopShortcut("report.title", 646, Page.Report);
            LaptopShortcut("ui.settings", 770, Page.Settings);

            if (page != Page.Home)
                BuildLaptopWindow(page);
            else
            {
                DrawMissionCard(490, 210, 845);
                if (!run.Completed && pin.Unlocked && !pinLessonPending)
                {
                    ButtonAt(pageRoot, run.ConsequenceArrived ? "m08.act.see_debrief" : "m08.act.end_morning",
                        490, 485, 845, 92, FinishM08AndShowDebrief, run.ConsequenceArrived, fontSize: 32);
                }
            }
            BuildTaskbar();
        }

        private void BuildLaptopWindow(Page page)
        {
            var desktop = pageRoot;
            laptopWindow = Box(desktop, "App window", 147, 53, 1484, 850);
            Panel(laptopWindow, "Window shadow", 10, 16, 1484, 850, new Color(.012f, .025f, .034f, .69f));
            bool darkWindow = LaptopApp(page) is Page.Cases or Page.Report || page is Page.RoomTasks or Page.Badges or Page.Call;
            var surface = Panel(laptopWindow, "Window surface", 0, 0, 1484, 850, darkWindow ? Night : Paper);
            surface.raycastTarget = true;
            Panel(laptopWindow, "Title bar", 0, 0, 1484, 67, Night);
            Rule(laptopWindow, "Window frame", 24, 64, 1436, 2, Seam);
            Page app = LaptopApp(page);
            string key = LaptopAppName(app);
            Glyph(laptopWindow, AppMark(key), 25, 16, 35, AppTint(key));
            Label(laptopWindow, "Window title", T(key), 76, 3, 1120, 57, 33, Cream, true);
            var minimize = DesktopButton(laptopWindow, "Minimize laptop app", "", 1316, 7, 68, 51, MinimizeLaptopWindow);
            var close = DesktopButton(laptopWindow, "Close laptop app", "", 1398, 7, 68, 51, () => Show(Page.Home));
            Glyph(minimize, Mark.Minimize, 19, 10, 31, Cream);
            Glyph(close, Mark.Close, 19, 10, 31, Cream);

            pageRoot = Box(laptopWindow, "App content", 38, 65, 1680, 942);
            pageRoot.localScale = Vector3.one * 0.82f;
            switch (page)
            {
                case Page.Chat: LaptopChat(); break;
                case Page.Messages: LaptopMessages(); break;
                case Page.Contacts: LaptopContacts(); break;
                case Page.Call: LaptopCall(); break;
                case Page.Settings: LaptopSettings(); break;
                case Page.Result: DrawOutcome(); break;
                case Page.Card: DrawSafetyCards(false); break;
                case Page.Lab: ShowLab(); break;
                case Page.Links: LaptopLinks(); break;
                case Page.Password: DrawPasswordChallenge(); break;
                case Page.Guide: DrawSafetyCards(true); break;
                case Page.Pin: LaptopPin(); break;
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
            pageRoot = desktop;
        }

        private void LaptopShortcut(string key, int y, Page app)
        {
            var shortcut = Panel(pageRoot, key, 14, y, 123, 114, Color.white);
            DarkButton(shortcut, () => OpenLaptopApp(app));
            AppGlyph(shortcut.rectTransform, key, 28, 6, 66);
            CompactCaption(shortcut.rectTransform, T(key), 123, 34, 75, 21);
        }

        private void BuildTaskbar()
        {
            var taskbar = FramedSurface(pageRoot, "Taskbar", 11, 923, 1658, 77, Night, Seam);
            var start = DesktopButton(taskbar, "Desktop Start", "", 16, 8, 146, 61, ToggleDesktopLauncher);
            Glyph(start, Mark.Menu, 18, 19, 25, Mint);
            Label(start, "Caption", T("desktop.start"), 54, 2, 78, 57, 26, Cream, true);
            AddTaskbarApp(taskbar, Page.Chat, 176);
            AddTaskbarApp(taskbar, Page.Messages, 326);
            AddTaskbarApp(taskbar, Page.Contacts, 476);
            AddTaskbarApp(taskbar, Page.Lab, 626);
            AddTaskbarApp(taskbar, Page.Cases, 776);
            AddTaskbarApp(taskbar, Page.Report, 926);
            AddTaskbarApp(taskbar, Page.Settings, 1076);
            Rule(taskbar, "Clock divider", 1488, 20, 2, 38, Seam);
            LiveClock(Label(taskbar, "Clock", Clock(DateTime.Now), 1490, 3, 137, 71, 29, Mist, true, TextAlignmentOptions.MidlineRight));
        }

        private void AddTaskbarApp(RectTransform taskbar, Page app, int x)
        {
            string key = LaptopAppName(app);
            var pin = DesktopButton(taskbar, key + " pin", "", x, 8, 140, 61, () => OpenLaptopApp(app));
            Glyph(pin, AppMark(key), 10, 15, 29, AppTint(key));
            var label = Label(pin, "App label", T(key), 45, 3, 88, 55, 20, Cream, true);
            label.enableAutoSizing = true;
            label.fontSizeMin = 13;
            label.fontSizeMax = 20;
            if (currentPage != Page.Home && LaptopApp(currentPage) == app)
                Rule(pin, "Running", 50, 55, 40, 3, Amber);
        }

        private void ToggleDesktopLauncher()
        {
            if (desktopLauncher != null)
            {
                bool open = !desktopLauncher.gameObject.activeSelf;
                desktopLauncher.gameObject.SetActive(open);
                if (open) SelectLauncher();
                return;
            }
            desktopLauncher = FramedSurface(pageRoot, "Start launcher", 16, 336, 448, 574, Night, Seam);
            Label(desktopLauncher, "Heading", T("desktop.apps"), 27, 12, 394, 62, 34, Cream, true);
            Rule(desktopLauncher, "Launcher divider", 27, 74, 394, 2, Seam);
            int y = 84;
            foreach (Page app in new[] { Page.Chat, Page.Messages, Page.Contacts, Page.Cases, Page.Lab, Page.Report, Page.Settings })
            {
                string key = LaptopAppName(app);
                var launcherApp = DesktopButton(desktopLauncher, key + " launcher", "", 23, y, 402, 58, () => OpenLaptopApp(app));
                Glyph(launcherApp, AppMark(key), 18, 12, 34, AppTint(key));
                Label(launcherApp, "App label", T(key), 71, 3, 280, 52, 28, Cream, true);
                Glyph(launcherApp, Mark.Arrow, 358, 16, 24, Mist);
                y += 66;
            }
            SelectLauncher();
        }

        private void SelectLauncher()
        {
            var button = desktopLauncher.GetComponentInChildren<UnityEngine.UI.Button>();
            EventSystem.current?.SetSelectedGameObject(button.gameObject);
        }

        private void MinimizeLaptopWindow()
        {
            laptopWindow.gameObject.SetActive(false);
            var pin = pageRoot.Find("Taskbar").Find(LaptopAppName(LaptopApp(currentPage)) + " pin");
            EventSystem.current?.SetSelectedGameObject(pin.gameObject);
        }

        private void OpenLaptopApp(Page app)
        {
            if (desktopLauncher != null)
                desktopLauncher.gameObject.SetActive(false);
            if (laptopWindow != null && LaptopApp(currentPage) == app)
            {
                laptopWindow.gameObject.SetActive(true);
                return;
            }
            if (app == Page.Chat) OpenChat();
            else if (app == Page.Report) OpenReport(Page.Home);
            else Show(app);
        }

        private static Page LaptopApp(Page page) => page switch
        {
            Page.Chat or Page.Result or Page.Card or Page.Pin or Page.PinLesson => Page.Chat,
            Page.Messages => Page.Messages,
            Page.Contacts or Page.Call => Page.Contacts,
            Page.Lab or Page.Links or Page.Password or Page.Guide or Page.RoomTasks or Page.Badges => Page.Lab,
            Page.Cases or Page.Case or Page.BrowserScan or Page.ServerDemo => Page.Cases,
            Page.Report or Page.Dossier => Page.Report,
            _ => Page.Settings
        };

        private static string LaptopAppName(Page app) => app switch
        {
            Page.Chat => "app.chat.name",
            Page.Messages => "app.sms.name",
            Page.Contacts => "app.contacts.name",
            Page.Lab => "lab.nav",
            Page.Cases => "cases.title",
            Page.Report => "report.title",
            _ => "ui.settings"
        };

        private RectTransform DesktopButton(RectTransform parent, string name, string caption, int x, int y,
            int width, int height, Action action)
        {
            var panel = Panel(parent, name, x, y, width, height, Color.white);
            DarkButton(panel, action);
            if (caption.Length > 0) CompactCaption(panel.rectTransform, caption, width, height, 0, 32);
            return panel.rectTransform;
        }

        private void CompactCaption(RectTransform parent, string caption, int width, int height, int y, int fontSize)
        {
            var label = Label(parent, "Caption", caption, 5, y, width - 10, height, fontSize,
                Color.white, true, TextAlignmentOptions.Center);
            label.enableAutoSizing = true;
            label.fontSizeMin = fontSize * 0.66f;
            label.fontSizeMax = fontSize;
            label.textWrappingMode = TextWrappingModes.NoWrap;
        }

        private void LaptopHeader(string titleKey, string captionKey)
        {
            Label(pageRoot, "Workspace caption", T(captionKey), MainX, 48, 1294, 38, 28, Accent, true);
            Label(pageRoot, "Workspace heading", T(titleKey), MainX, 88, 1294, 106, 67, Ink, true);
        }

        private RectTransform LaptopContent(int height = 682)
        {
            var card = Panel(pageRoot, "Reading panel", MainX, 210, 900, height + 58, Color.white);
            var contents = Scroll(card.rectTransform, 12, 24, 872, height);
            return contents;
        }

        private void LaptopAction(string title, float y, Action action, bool primary = false)
        {
            ButtonAt(pageRoot, title, ToolsX, y, ToolsWidth, 102, action, primary, fontSize: 33);
        }

        private void LaptopChat()
        {
            if (activeChatThread == null)
            {
                LaptopHeader("app.chat.name", "m08.inbox.subtitle");
                var inbox = LaptopContent();
                string domPreview = run.Blocked ? "m08.status.blocked"
                    : run.Reported ? "m08.status.reported"
                    : LatestChannelMessage("chat_dominik", "m08.n1.msg2");
                DrawThreadRow(inbox, "D", 0x255D58, "contact.dominik.chat", domPreview, MessageTime("chat_dominik"), () => OpenChatThread("dominik"));
                string mamaPreview = LatestChannelMessage("chat_mama", "m08.mama.msg1");
                DrawThreadRow(inbox, "M", 0x6F5185, "contact.mama.chat", mamaPreview, MessageTime("chat_mama"), () => OpenChatThread("mama"));

                LaptopAction("contact.dominik.chat", 220, () => OpenChatThread("dominik"));
                LaptopAction("contact.mama.chat", 342, () => OpenChatThread("mama"));
                LaptopAction(run.ConsequenceArrived ? "m08.act.see_debrief" : "m08.act.end_morning",
                    520, FinishM08AndShowDebrief, true);
                return;
            }

            if (activeChatThread == "mama")
            {
                LaptopHeader("contact.mama.chat", "app.chat.name");
                var mamaChat = LaptopContent();
                DrawChannelMessages(mamaChat, "chat_mama");
                if (!run.RepliedMom)
                {
                    LaptopAction("m08.mama.reply1", 220, () => PerformM08("reply_mom"));
                    LaptopAction("m08.mama.reply2", 342, () => PerformM08("reply_mom"));
                }
                LaptopAction("m08.inbox.back", 520, () => { activeChatThread = null; Show(Page.Chat); }, run.RepliedMom);
                return;
            }

            LaptopHeader("contact.dominik.chat", "app.chat.name");
            var chat = LaptopContent();
            DrawChannelMessages(chat, "chat_dominik");

            if (run.DominikClosed)
            {
                Label(pageRoot, "Status", T(run.Blocked ? "m08.status.blocked" : "m08.status.reported"),
                    ToolsX, 220, ToolsWidth, 110, 34, Ink, true);
                LaptopAction("m08.act.end_morning", 360, FinishM08AndShowDebrief, true);
                LaptopAction("m08.inbox.back", 482, () => { activeChatThread = null; Show(Page.Chat); });
                return;
            }

            if (run.CodeSent)
            {
                string statusKey = run.ConsequenceArrived ? "m08.status.alerts_arrived" : "m08.status.sent_waiting";
                Label(pageRoot, "Status", T(statusKey), ToolsX, 220, ToolsWidth, 120, 34,
                    run.ConsequenceArrived ? Warning : Ink, true);
                LaptopAction(run.ConsequenceArrived ? "m08.act.see_debrief" : "m08.act.end_morning",
                    366, FinishM08AndShowDebrief, true);
                LaptopAction("m08.inbox.back", 488, () => { activeChatThread = null; Show(Page.Chat); });
                return;
            }

            int btnY = 216;
            LaptopAction(run.CodeCopied ? "m08.act.paste_code" : "m08.act.send_code", btnY, () => PerformM08("send_code"));
            btnY += 116;
            if (!run.AskedWhy)
            {
                LaptopAction("m08.act.ask_why", btnY, () => PerformM08("ask_why"));
                btnY += 116;
            }
            if (!run.Refused)
            {
                LaptopAction("m08.act.refuse_code", btnY, () => PerformM08("refuse_code"));
                btnY += 116;
            }
            LaptopAction("m08.act.block", btnY, () => PerformM08("block_contact"));
            btnY += 116;
            LaptopAction("m08.act.report", btnY, () => PerformM08("report_contact"));
            btnY += 116;
            LaptopAction("m08.act.end_morning", Math.Min(btnY, 796), FinishM08AndShowDebrief, run.Refused);
        }

        private void LaptopMessages()
        {
            LaptopHeader("app.sms.name", "ui.sms.origin");
            var messages = LaptopContent();
            Bubble(messages, "m08.sms.code");
            Paragraph(messages, "ui.sms.hint", 44, Muted);
            if (!run.Completed)
            {
                LaptopAction(run.CodeCopied ? "m08.act.copied_code" : "m08.act.copy_code",
                    230, () => PerformM08("copy_code"), !run.CodeCopied);
            }
            LaptopAction("mission.open.chat", 360, OpenChat, run.CodeCopied || run.Completed);
        }

        private void LaptopContacts()
        {
            LaptopHeader("app.contacts.name", "contacts.subtitle");
            var list = LaptopContent();
            DrawContactCard(list, "D", 0x255D58, "contact.dominik.chat", "contacts.role.classmate", "+421 900 111 222", () => StartCall("dominik"));
            DrawContactCard(list, "M", 0x6F5185, "contact.mama.chat", "contacts.role.family", "+421 900 333 444", () => StartCall("mama"));
            DrawContactCard(list, "K", 0x1F6C7A, "contact.kika.name", "contacts.role.classmate", "+421 900 555 666", () => StartCall("kika"));
            Paragraph(list, "contacts.hint", 34, Muted);
        }

        private void LaptopCall()
        {
            string nameKey = activeCallContact == "mama" ? "contact.mama.chat"
                : activeCallContact == "kika" ? "contact.kika.name" : "contact.dominik.chat";
            Label(pageRoot, "Call caption", T("contacts.call.active"), MainX, 48, 1294, 38, 28, Mint, true);
            Label(pageRoot, "Call heading", T(nameKey), MainX, 88, 1294, 106, 67, Cream, true);

            var card = FramedSurface(pageRoot, "Call panel", MainX, 210, 900, 720, Glass, Seam);
            var dialog = Scroll(card, 14, 20, 872, 680);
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
            LaptopAction("contacts.call.end", 240, () => Show(Page.Contacts), true);
        }

        private void LaptopPin()
        {
            LaptopHeader("app.chat.name", "pin.title");
            Paragraph(LaptopContent(), "pin.on_phone", 56, Ink, true);
        }

        private void LaptopLinks()
        {
            LaptopHeader("lab.links.title", "lab.subtitle");
            var main = LaptopContent();
            if (linkIndex == PracticeLinks.Length)
            {
                Paragraph(main, "lab.links.finished", 61, Ink, true);
                var score = Row(main, 120);
                Label(score, "Score", $"{linkCorrect} / {PracticeLinks.Length}", 0, 0, 860, 110, 99, Accent, true);
                Paragraph(main, "lab.links.takeaway", 45, Muted);
                LaptopAction("lab.back", 234, () => Show(Page.Lab), true);
                LaptopAction("lab.retry", 378, ResetLinks);
                return;
            }

            string link = PracticeLinks[linkIndex];
            var info = Row(main, 100);
            Label(info, "Task number", string.Format(T("lab.links.progress"), linkIndex + 1, PracticeLinks.Length),
                0, 0, 860, 92, 54, Accent, true);
            var pair = Row(main, 171);
            Label(pair, "Expected domain", string.Format(T("lab.links.expected"), ExpectedDomain), 0, 0, 870, 78, 41, Muted);
            Label(pair, "Address", link, 0, 81, 870, 89, 45, Ink, true);
            if (!linkInspected)
            {
                Paragraph(main, "lab.links.instructions", 42, Muted);
                LaptopAction("lab.links.inspect", 232, InspectLink, true);
                return;
            }

            Paragraph(main, "lab.links.host", 35, Teal, true);
            var host = Row(main, 96);
            Label(host, "Domain", new Uri(link).Host, 0, 0, 870, 72, 48, Ink, true);
            if (!linkAnswered)
            {
                AnimateScanTrace(host, 82);
                Paragraph(main, "lab.links.question", 44, Ink);
                LaptopAction("lab.links.trusted", 232, () => AnswerLink(true));
                LaptopAction("lab.links.suspicious", 376, () => AnswerLink(false));
                return;
            }

            Paragraph(main, lastLinkCorrect ? "lab.links.correct" : "lab.links.incorrect", 45, lastLinkCorrect ? Teal : Warning, true);
            Paragraph(main, LinkLessons[linkIndex], 42, Ink);
            LaptopAction("lab.next", 232, AdvanceLink, true);
        }

        private void LaptopSettings()
        {
            LaptopHeader("ui.settings", "lab.subtitle");
            Label(pageRoot, "Language", T("ui.language"), MainX, 227, 870, 78, 47, Ink, true);
            ButtonAt(pageRoot, "Slovenčina", MainX, 344, 412, 113, () => SetLanguage(false), !inEnglish, literal: true);
            ButtonAt(pageRoot, "English", MainX + 455, 344, 412, 113, () => SetLanguage(true), inEnglish, literal: true);
            Label(pageRoot, "Gameplay", T("prefs.gameplay"), MainX, 499, 870, 70, 47, Ink, true);
            DevicePreferences(MainX, 593, 867, 92, 102);
        }
    }
}
