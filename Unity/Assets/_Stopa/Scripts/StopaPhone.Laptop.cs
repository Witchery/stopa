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
            CoverArt(pageRoot, 0.92f);

            LaptopShortcut("app.chat.name", chatIcon, 52, Page.Chat);
            LaptopShortcut("app.sms.name", smsIcon, 206, Page.Messages);
            LaptopShortcut("lab.nav", verifiedBadge, 360, Page.Lab);
            LaptopShortcut("ui.settings", settingsIcon, 514, Page.Settings);

            if (page != Page.Home)
                BuildLaptopWindow(page);
            BuildTaskbar();
        }

        private void BuildLaptopWindow(Page page)
        {
            var desktop = pageRoot;
            laptopWindow = Box(desktop, "App window", 147, 53, 1484, 850);
            Panel(laptopWindow, "Window shadow", 8, 15, 1484, 850, new Color(0.025f, 0.016f, 0.04f, 0.66f));
            var surface = Panel(laptopWindow, "Window surface", 0, 0, 1484, 850, Paper);
            surface.raycastTarget = true;
            Panel(laptopWindow, "Title bar", 0, 0, 1484, 63, ColorFrom(0x262033));
            Page app = LaptopApp(page);
            string key = LaptopAppName(app);
            Picture(laptopWindow, "Window icon", LaptopIcon(app), 19, 12, 39, 39);
            Label(laptopWindow, "Window title", T(key), 73, 3, 1120, 57, 34, Color.white, true);
            DesktopButton(laptopWindow, "Minimize laptop app", "−", 1316, 5, 76, 53, MinimizeLaptopWindow);
            DesktopButton(laptopWindow, "Close laptop app", "×", 1398, 5, 76, 53, () => Show(Page.Home));

            pageRoot = Box(laptopWindow, "App content", 38, 65, 1680, 942);
            pageRoot.localScale = Vector3.one * 0.82f;
            switch (page)
            {
                case Page.Chat: LaptopChat(); break;
                case Page.Messages: LaptopMessages(); break;
                case Page.Verification: LaptopVerification(); break;
                case Page.Settings: LaptopSettings(); break;
                case Page.Result: DrawOutcome(); break;
                case Page.Card: DrawSafetyCards(false); break;
                case Page.Lab: ShowLab(); break;
                case Page.Links: LaptopLinks(); break;
                case Page.Password: DrawPasswordChallenge(); break;
                case Page.Guide: DrawSafetyCards(true); break;
                case Page.Pin: LaptopPin(); break;
            }
            pageRoot = desktop;
        }

        private void LaptopShortcut(string key, Sprite icon, int y, Page app)
        {
            var shortcut = Panel(pageRoot, key, 14, y, 123, 131, Color.white);
            DarkButton(shortcut, () => OpenLaptopApp(app));
            Picture(shortcut.rectTransform, "Shortcut icon", icon, 24, 8, 75, 75);
            CompactCaption(shortcut.rectTransform, T(key), 123, 39, 86, 23);
        }

        private void BuildTaskbar()
        {
            var taskbar = Panel(pageRoot, "Taskbar", 0, 923, 1680, 77, ColorFrom(0x1D192A)).rectTransform;
            DesktopButton(taskbar, "Desktop Start", T("desktop.start"), 16, 8, 146, 61, ToggleDesktopLauncher);
            AddTaskbarApp(taskbar, Page.Chat, 178);
            AddTaskbarApp(taskbar, Page.Messages, 339);
            AddTaskbarApp(taskbar, Page.Lab, 500);
            AddTaskbarApp(taskbar, Page.Settings, 661);
            Label(taskbar, "Clock", "08:42", 1506, 3, 140, 71, 32, Color.white, true, TextAlignmentOptions.MidlineRight);
        }

        private void AddTaskbarApp(RectTransform taskbar, Page app, int x)
        {
            string key = LaptopAppName(app);
            var pin = DesktopButton(taskbar, key + " pin", "", x, 8, 149, 61, () => OpenLaptopApp(app));
            Picture(pin, "Icon", LaptopIcon(app), 8, 11, 39, 39);
            var label = Label(pin, "App label", T(key), 49, 3, 93, 55, 21, Color.white, true);
            label.enableAutoSizing = true;
            label.fontSizeMin = 14;
            label.fontSizeMax = 21;
            if (currentPage != Page.Home && LaptopApp(currentPage) == app)
                Panel(pin, "Running", 58, 56, 33, 4, ColorFrom(0xFA729D));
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
            desktopLauncher = Panel(pageRoot, "Start launcher", 16, 513, 448, 397, ColorFrom(0x252032)).rectTransform;
            Label(desktopLauncher, "Heading", T("desktop.apps"), 27, 12, 394, 67, 35, Color.white, true);
            int y = 86;
            foreach (Page app in new[] { Page.Chat, Page.Messages, Page.Lab, Page.Settings })
            {
                string key = LaptopAppName(app);
                var launcherApp = DesktopButton(desktopLauncher, key + " launcher", "", 23, y, 402, 62, () => OpenLaptopApp(app));
                Picture(launcherApp, "Icon", LaptopIcon(app), 10, 10, 42, 42);
                Label(launcherApp, "App label", T(key), 71, 3, 313, 56, 30, Color.white, true);
                y += 72;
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
            else Show(app);
        }

        private static Page LaptopApp(Page page) => page switch
        {
            Page.Chat or Page.Result or Page.Card or Page.Pin => Page.Chat,
            Page.Messages or Page.Verification => Page.Messages,
            Page.Lab or Page.Links or Page.Password or Page.Guide => Page.Lab,
            _ => Page.Settings
        };

        private static string LaptopAppName(Page app) => app switch
        {
            Page.Chat => "app.chat.name",
            Page.Messages => "app.sms.name",
            Page.Lab => "lab.nav",
            _ => "ui.settings"
        };

        private Sprite LaptopIcon(Page app) => app switch
        {
            Page.Chat => chatIcon,
            Page.Messages => smsIcon,
            Page.Lab => verifiedBadge,
            _ => settingsIcon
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
            ButtonAt(pageRoot, title, ToolsX, y, ToolsWidth, 116, action, primary, fontSize: 36);
        }

        private void LaptopChat()
        {
            LaptopHeader("contact.dominik.chat", "app.chat.name");
            var chat = LaptopContent();
            Bubble(chat, "m08.n1.msg1");
            Bubble(chat, "m08.n1.msg2");
            if (run.RefusedOnce)
            {
                Bubble(chat, "m08.msg.refused", true);
                Bubble(chat, "m08.n2.msg1");
                Bubble(chat, "m08.n2.msg2");
            }

            if (run.Step == M08Step.ConfirmSend)
            {
                Label(pageRoot, "Warning", T("tools.blind_warning"), ToolsX, 225, ToolsWidth, 198, 36, Warning, true);
                LaptopAction("tools.blind_warning.check", 440, () => Act(M08Choice.Verify), true);
                LaptopAction("tools.blind_warning.continue", 580, () => Act(M08Choice.Confirm));
                LaptopAction("ui.back", 720, () => Act(M08Choice.Cancel));
                return;
            }
            LaptopAction("tools.other_channel.name", 236, () => Act(M08Choice.Verify));
            LaptopAction(run.RefusedOnce ? "m08.n2.send" : "m08.n1.send", 380, () => Act(M08Choice.Send));
            LaptopAction(run.RefusedOnce ? "m08.n2.refuse" : "m08.n1.refuse", 524, () => Act(M08Choice.Refuse));
        }

        private void LaptopMessages()
        {
            LaptopHeader("app.sms.name", "ui.sms.origin");
            var messages = LaptopContent();
            Bubble(messages, "m08.sms.code");
            Paragraph(messages, "ui.sms.hint", 44, Muted);
            if (!pin.Unlocked)
                LaptopAction("app.chat.name", 230, OpenChat, true);
            else if (run.Step == M08Step.Request || run.Step == M08Step.Pressure)
                LaptopAction("ui.sms.verify", 230, () => Act(M08Choice.Verify), true);
            else
                LaptopAction("ui.resume", 230, OpenChat, true);
        }

        private void LaptopPin()
        {
            LaptopHeader("app.chat.name", "pin.title");
            Paragraph(LaptopContent(), "pin.on_phone", 56, Ink, true);
        }

        private void LaptopVerification()
        {
            LaptopHeader("contact.dominik.phone", "ui.sms.known");
            var chat = LaptopContent();
            Paragraph(chat, "tools.other_channel.hint", 38, Muted);
            Bubble(chat, "m08.v.ask", true);
            Bubble(chat, "m08.v.reply1");
            Bubble(chat, "m08.v.reply2");
            LaptopAction("m08.v.warn", 236, () => Act(M08Choice.WarnClass));
            LaptopAction("m08.v.block", 380, () => Act(M08Choice.Report));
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
            Label(pageRoot, "Sound", T("ui.sound"), MainX, 516, 870, 78, 47, Ink, true);
            ButtonAt(pageRoot, soundEnabled ? "ui.sound.on" : "ui.sound.off", MainX, 625, 420, 116, ToggleSound);
        }
    }
}
