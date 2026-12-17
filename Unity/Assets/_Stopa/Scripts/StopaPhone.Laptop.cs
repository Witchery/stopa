using System;
using System.Globalization;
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
            mailStatus = null;
            Fill(pageRoot, "Desktop", ScreenInk);
            CoverArt(pageRoot, .88f);
            Wash(pageRoot, "Desktop shadow", new Color(.02f, .07f, .09f, .04f), new Color(.02f, .07f, .09f, .72f));

            // Plocha notebooku (README notebooku): Prehliadač a Pošta, Fotky a Správy prídu vo v0.8.0.
            NotebookIcon("nb.app.browser", "ui_nb_browser", 14, 26, ColorFrom(0x2F6FDE), Mark.Window, () => OpenLaptopApp(Page.Browser));
            NotebookIcon("nb.app.mail", "ui_nb_mail", 14, 150, ColorFrom(0x1F8A8A), Mark.Mail, () => OpenLaptopApp(Page.Mail), UnreadMail());
            NotebookIcon("nb.app.photos", "ui_nb_photos", 14, 274, ColorFrom(0xD9822B), Mark.PhotoPin, null);
            NotebookIcon("nb.app.messages", "ui_nb_messages", 14, 398, ColorFrom(0x6B5BD6), Mark.Chat, null);
            // Dočasné ikony doterajších appiek, kým ich v0.8.0 nenahradí (R49).
            LaptopShortcut("cases.title", 150, 26, Page.Cases);
            LaptopShortcut("lab.nav", 150, 150, Page.Lab);
            LaptopShortcut("report.title", 150, 274, Page.Report);
            LaptopShortcut("ui.settings", 150, 398, Page.Settings);

            if (page is Page.Home or Page.Mail or Page.Browser)
                DrawNotebookWindows(page);
            else if (page == Page.Settings)
            {
                DrawNotebookWindows(Page.Home);
                DrawSettingsWindow();
            }
            else
                BuildLaptopWindow(page);
            BuildTaskbar();
        }

        // Okno doterajších appiek so svetlým rámom ako Pošta a Prehliadač. Prípady a Tréning majú aj svetlý obsah
        // (svetlá paleta), Tvoja STOPA zatiaľ ostáva tmavá (úprava reportu N3 v ďalšom tagu).
        private void BuildLaptopWindow(Page page)
        {
            var desktop = pageRoot;
            Page app = LaptopApp(page);
            bool light = app is Page.Cases or Page.Lab;
            const float width = 1484, height = 850, bar = 44;
            laptopWindow = NotebookWindow("App window", 147, 53, width, height, app, true, WinBar, bar,
                MinimizeLaptopWindow, () => ShowNotebook(Page.Mail));
            var surface = laptopWindow.Find("Window surface").GetComponent<UnityEngine.UI.Image>();
            // Tréning má biele karty, preto jemne sivý podklad; Prípady kreslia vlastný biely podklad.
            surface.color = app == Page.Lab ? Paper : light ? Color.white : Night;
            string key = LaptopAppName(app);
            var previousFont = activeFont;
            activeFont = phoneFont;
            if (!DrawLaptopAppArt(laptopWindow, key, 14, 8, 28))
                Glyph(laptopWindow, AppMark(key), 16, 10, 24, WinInk);
            Label(laptopWindow, "Window title", T(key), 52, 0, 800, bar, 20, WinInk, true);
            activeFont = previousFont;
            if (!light) Rule(laptopWindow, "Content backdrop", 0, bar, width, height - bar, Night);

            pageRoot = Box(laptopWindow, "App content", (width - 1680 * .82f) / 2, bar + 4, 1680, 942);
            pageRoot.localScale = Vector3.one * 0.82f;
            LightTheme = light;
            // Svetlé okná píšu písmom Roboto ako Pošta a Prehliadač.
            if (light) activeFont = phoneFont;
            try
            {
                switch (page)
                {
                    case Page.Card: DrawSafetyCards(false); break;
                    case Page.Lab: ShowLab(); break;
                    case Page.Links: LaptopLinks(); break;
                    case Page.Password: DrawPasswordChallenge(); break;
                    case Page.Guide: DrawSafetyCards(true); break;
                    case Page.Dossier: DrawDossier(); break;
                    case Page.Cases: DrawCases(); break;
                    case Page.Case: DrawCase(); break;
                    case Page.Report: DrawReport(); break;
                    case Page.BrowserScan: DrawBrowserScan(); break;
                    case Page.ServerDemo: DrawServerDemo(); break;
                    case Page.RoomTasks: DrawRoomTasks(); break;
                    case Page.Badges: DrawBadges(); break;
                }
            }
            finally
            {
                LightTheme = false;
                activeFont = previousFont;
            }
            pageRoot = desktop;
        }

        private void LaptopShortcut(string key, int x, int y, Page app) =>
            NotebookIcon(key, LaptopAppArtName(key), x, y, Color.Lerp(AppTint(key), Color.black, .45f), AppMark(key),
                () => OpenLaptopApp(app));

        private const float TaskbarY = 944, TaskbarHeight = 56, TaskbarSlot = 54;

        // Svetlý panel úloh podľa návrhu notebooku: ikony v strede bez popisov, čas a dátum vpravo.
        // Doterajšie appky (R49) sú v paneli iba vtedy, keď sú otvorené; spúšťajú sa z plochy a zo Štartu.
        private void BuildTaskbar()
        {
            var previousFont = activeFont;
            activeFont = phoneFont;
            var taskbar = Box(pageRoot, "Taskbar", 0, TaskbarY, 1680, TaskbarHeight);
            Image(taskbar, WinBar).raycastTarget = true;
            Rule(taskbar, "Taskbar line", 0, 0, 1680, 1, WinLine);

            var pins = new System.Collections.Generic.List<Page> { Page.Home, Page.Browser, Page.Mail };
            Page legacy = LaptopApp(currentPage);
            if (currentPage is not (Page.Home or Page.Mail or Page.Browser) && !pins.Contains(legacy))
                pins.Add(legacy);
            float x = 840 - pins.Count * TaskbarSlot / 2f;
            foreach (Page app in pins)
            {
                if (app == Page.Home) TaskbarStart(taskbar, x);
                else AddTaskbarApp(taskbar, app, x);
                x += TaskbarSlot;
            }

            LiveClock(Label(taskbar, "Clock", Clock(DateTime.Now), 1680 - 196, 6, 180, 24, 18, WinInk, false,
                TextAlignmentOptions.MidlineRight));
            Label(taskbar, "Date", DateTime.Now.ToString(T("nb.taskbar.date"), CultureInfo.InvariantCulture),
                1680 - 196, 28, 180, 22, 16, WinInk, false, TextAlignmentOptions.MidlineRight);
            activeFont = previousFont;
        }

        private void TaskbarStart(RectTransform taskbar, float x)
        {
            var start = Panel(taskbar, "Desktop Start", x + 3, 4, 48, 48, WinBar);
            FlatButton(start, ToggleDesktopLauncher, WinBar, WinHover);
            if (!DrawPilotArt(start.rectTransform, "ui_nb_start", 8, 8, 32))
                Glyph(start.rectTransform, Mark.Menu, 11, 11, 26, WinInk);
        }

        private void AddTaskbarApp(RectTransform taskbar, Page app, float x)
        {
            string key = LaptopAppName(app);
            var pin = Panel(taskbar, key + " pin", x + 3, 4, 48, 48, WinBar);
            FlatButton(pin, () => OpenLaptopApp(app), WinBar, WinHover);
            var face = pin.rectTransform;
            if (!DrawLaptopAppArt(face, key, 8, 8, 32))
                Glyph(face, AppMark(key), 10, 10, 28, Color.Lerp(AppTint(key), Color.black, .45f));
            bool running = app switch
            {
                Page.Mail => mailOpen,
                Page.Browser => browserOpen,
                _ => currentPage != Page.Home && LaptopApp(currentPage) == app
            };
            bool active = running && LaptopApp(currentPage) == app && (laptopWindow == null || laptopWindow.gameObject.activeSelf);
            if (running)
                Panel(face, "Running", active ? 15 : 20, 44, active ? 18 : 8, 3, active ? WinLink : WinMuted);
            int unread = app == Page.Mail ? UnreadMail() : 0;
            if (unread > 0)
                UnreadBadge(face, 30, -2, unread, 20, 13);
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
            var apps = new[] { Page.Browser, Page.Mail, Page.Cases, Page.Lab, Page.Report, Page.Settings };
            const float width = 460, rowHeight = 60;
            float height = 76 + apps.Length * rowHeight + 14;
            var previousFont = activeFont;
            activeFont = phoneFont;
            desktopLauncher = Box(pageRoot, "Start launcher", 840 - width / 2, TaskbarY - height - 12, width, height);
            Panel(desktopLauncher, "Launcher shadow", 4, 8, width, height, new Color(0, 0, 0, .3f));
            var border = Panel(desktopLauncher, "Launcher border", 0, 0, width, height, WinLine);
            border.raycastTarget = true;
            Panel(desktopLauncher, "Launcher surface", 1.5f, 1.5f, width - 3, height - 3, Color.white);
            Label(desktopLauncher, "Heading", T("desktop.apps"), 26, 14, width - 52, 48, 22, WinInk, true);
            float y = 76;
            foreach (Page app in apps)
            {
                string key = LaptopAppName(app);
                var row = Panel(desktopLauncher, key + " launcher", 12, y, width - 24, rowHeight - 4, Color.white);
                FlatButton(row, () => OpenLaptopApp(app), Color.white, WinHover);
                var face = row.rectTransform;
                if (!DrawLaptopAppArt(face, key, 14, 8, 40))
                    Glyph(face, AppMark(key), 20, 14, 28, Color.Lerp(AppTint(key), Color.black, .45f));
                Label(face, "App label", T(key), 70, 0, width - 110, rowHeight - 4, 20, WinInk);
                y += rowHeight;
            }
            activeFont = previousFont;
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
            if (app == Page.Mail)
            {
                OpenMail();
                return;
            }
            if (app == Page.Browser)
            {
                OpenBrowser();
                return;
            }
            if (laptopWindow != null && LaptopApp(currentPage) == app)
            {
                laptopWindow.gameObject.SetActive(true);
                return;
            }
            if (app == Page.Report) OpenReport(Page.Home);
            else Show(app);
        }

        // Dočasné ikony appiek notebooku (StopaUI/ui_nb_*.png); appky bez ikony kreslia znak ako doteraz.
        private static string LaptopAppArtName(string key) => key switch
        {
            "nb.app.browser" => "ui_nb_browser",
            "nb.app.mail" => "ui_nb_mail",
            "cases.title" => "ui_nb_cases",
            "lab.nav" => "ui_nb_training",
            "ui.settings" => "ui_nb_settings",
            "report.title" => "ui_icon_report",
            _ => null
        };

        private static bool DrawLaptopAppArt(RectTransform parent, string key, float x, float y, float size)
        {
            string art = LaptopAppArtName(key);
            return art != null && DrawPilotArt(parent, art, x, y, size);
        }

        private static Page LaptopApp(Page page) => page switch
        {
            Page.Lab or Page.Links or Page.Password or Page.Guide or Page.Card or Page.RoomTasks or Page.Badges => Page.Lab,
            Page.Cases or Page.Case or Page.BrowserScan or Page.ServerDemo => Page.Cases,
            Page.Report or Page.Dossier => Page.Report,
            Page.Mail => Page.Mail,
            Page.Browser => Page.Browser,
            _ => Page.Settings
        };

        private static string LaptopAppName(Page app) => app switch
        {
            Page.Lab => "lab.nav",
            Page.Cases => "cases.title",
            Page.Report => "report.title",
            Page.Mail => "nb.app.mail",
            Page.Browser => "nb.app.browser",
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
    }
}
