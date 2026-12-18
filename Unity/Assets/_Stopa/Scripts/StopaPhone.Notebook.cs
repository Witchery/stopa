using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Stopa
{
    // Notebook ako skutočný počítač (Docs/v070/notebook/README.md): plocha, Pošta, Prehliadač
    // a oznámenia vpravo dole. Na ploche nie sú misie, body ani otázky (princíp 6).
    public sealed partial class StopaPhone
    {
        private const string NotebookCase = "m09";
        private const float MailArrivalDelay = 4f;
        private const float LinkInspectSeconds = 1f;
        private const float LaptopToastSeconds = 6f;

        private static readonly Color WinInk = ColorFrom(0x1B2224);
        private static readonly Color WinMuted = ColorFrom(0x5A6568);
        private static readonly Color WinLine = ColorFrom(0xDCE3E4);
        private static readonly Color WinBar = ColorFrom(0xEEF3F3);
        private static readonly Color WinSide = ColorFrom(0xF6F8F8);
        private static readonly Color WinSelect = ColorFrom(0xE3F0EF);
        private static readonly Color WinHover = ColorFrom(0xE6ECEE);
        private static readonly Color WinLink = ColorFrom(0x1A5FD0);

        private bool mailOpen;
        private bool browserOpen;
        private float mailArrivalAt = -1f;
        private DateTime m09MailTime;
        private RectTransform laptopToast;
        private float laptopToastUntil;
        private float hoverSince = -1f;
        private string hoverMail;

        private ActionScenarioRun M09 => actionCases.TryGetValue(NotebookCase, out var m09) ? m09 : null;
        private bool M09Arrived => M09 != null;
        private bool M09Trusted => trustedCases.Contains(NotebookCase);
        private bool M09Ended => M09 != null && M09.Completed;
        private DateTime M09MailTime => m09MailTime == default ? scenarioStart : m09MailTime;
        private bool LaptopVisible => laptopMode && deviceMargin.gameObject.activeInHierarchy;

        private void ScheduleNotebookMail()
        {
            if (!M09Arrived && mailArrivalAt < 0f)
                mailArrivalAt = Time.unscaledTime + MailArrivalDelay;
        }

        private void UpdateNotebook()
        {
            if (mailArrivalAt >= 0f && Time.unscaledTime >= mailArrivalAt && LaptopVisible && !MenuOpen && !DebriefOpen)
            {
                mailArrivalAt = -1f;
                DeliverNotebookMail();
            }
            if (laptopToast != null && Time.unscaledTime >= laptopToastUntil)
                HideLaptopToast();
            if (hoverSince >= 0f && Time.unscaledTime - hoverSince >= LinkInspectSeconds)
            {
                hoverSince = -1f;
                // Adresa odkazu bola v stavovom riadku aspoň 1 s. Krátky prechod myšou sa nepočíta.
                if (hoverMail == NotebookCase && !M09Ended)
                    RecordNotebookAction("inspect_domain");
            }
        }

        private void DeliverNotebookMail()
        {
            if (M09Arrived) return;
            EnsureCaseMix();
            actionCases[NotebookCase] = new ActionScenarioRun(ActionCaseDef(NotebookCase), M09Trusted);
            m09MailTime = DateTime.Now;
            PlayNewMail();
            SaveProgress();
            ShowLaptopToast(T("nb.app.mail"), T("nb.m09.from"), T("nb.m09.subject"), () => OpenMail(NotebookCase));
            if (currentPage is Page.Home or Page.Mail)
                RefreshNotebook();
        }

        private void RefreshNotebook()
        {
            if (!LaptopVisible) return;
            quietRefresh = true;
            try { Show(currentPage); }
            finally { quietRefresh = false; }
        }

        // Zapíše akciu M09 z Pošty alebo Prehliadača. Body a debrief sú v m09.json.
        // Po konci scenára sa nič nevyhodnocuje na obrazovke (princíp 3); debrief je v Prípadoch.
        private void RecordNotebookAction(string actionId)
        {
            ApplyCaseAction(NotebookCase, actionId,
                ev => ShowLaptopToast(T(string.IsNullOrEmpty(ev.App) ? "nb.app.mail" : ev.App), null, T(ev.TextKey), null));
        }

        // Oznámenie vpravo dole podľa návrhu notebooku: biela karta, appka a „teraz“, nadpis tučne, text.
        private void ShowLaptopToast(string app, string title, string text, Action open)
        {
            HideLaptopToast();
            if (!LaptopVisible) return;
            var previousFont = activeFont;
            activeFont = phoneFont;
            const float width = 440f, pad = 20f, inner = width - 2 * pad;
            laptopToast = Box(laptopDisplay, "Notebook notification", 0, 0, width, 10);
            Panel(laptopToast, "Notification shadow", 0, 6, width, 10, new Color(0, 0, 0, .28f));
            var surface = Panel(laptopToast, "Notification surface", 0, 0, width, 10, Color.white);
            surface.raycastTarget = true;
            if (open != null)
                FlatButton(surface, () => { HideLaptopToast(); open(); }, Color.white, ColorFrom(0xF3F6F6));
            Label(laptopToast, "App", app, pad, 14, inner - 90, 24, 16, WinMuted);
            Label(laptopToast, "Time", T("nb.toast.now"), width - pad - 90, 14, 90, 24, 16, WinMuted, false,
                TextAlignmentOptions.MidlineRight);
            float y = 44;
            if (title != null)
            {
                var heading = Label(laptopToast, "Title", title, pad, y, inner, 28, 19, WinInk, true);
                heading.overflowMode = TextOverflowModes.Ellipsis;
                y += 32;
            }
            var body = Label(laptopToast, "Text", text, pad, y, inner, 10, 17, ColorFrom(0x3A4548),
                alignment: TextAlignmentOptions.TopLeft);
            float bodyHeight = Mathf.Min(48, Mathf.Ceil(body.GetPreferredValues(text, inner, 200).y) + 2);
            body.rectTransform.sizeDelta = new Vector2(inner, bodyHeight);
            body.overflowMode = TextOverflowModes.Ellipsis;
            float height = y + bodyHeight + 18;
            laptopToast.anchoredPosition = new Vector2(1680 - width - 20, -(TaskbarY - 16 - height));
            laptopToast.sizeDelta = new Vector2(width, height);
            laptopToast.Find("Notification shadow").GetComponent<RectTransform>().sizeDelta = new Vector2(width, height);
            surface.rectTransform.sizeDelta = new Vector2(width, height);
            activeFont = previousFont;
            laptopToastUntil = Time.unscaledTime + LaptopToastSeconds;
            if (soundEnabled) speaker.PlayOneShot(notification);
        }

        private void HideLaptopToast()
        {
            if (laptopToast == null) return;
            laptopToast.gameObject.SetActive(false);
            Destroy(laptopToast.gameObject);
            laptopToast = null;
        }

        private void ShowNotebook(Page front)
        {
            if (front == Page.Mail && !mailOpen) front = browserOpen ? Page.Browser : Page.Home;
            if (front == Page.Browser && !browserOpen) front = mailOpen ? Page.Mail : Page.Home;
            Show(front);
        }

        private void FocusNotebook(Page window)
        {
            if (currentPage != window) ShowNotebook(window);
        }

        private void DrawNotebookWindows(Page page)
        {
            hoverSince = -1f;
            Page front = page is Page.Mail or Page.Browser ? page : Page.Home;
            if (front == Page.Mail)
            {
                if (browserOpen) DrawBrowserWindow(false);
                if (mailOpen) DrawMailWindow(true);
            }
            else
            {
                if (mailOpen) DrawMailWindow(false);
                if (browserOpen) DrawBrowserWindow(front == Page.Browser);
            }
        }

        // Ikona appky na ploche. Dočasná grafika StopaUI/ui_nb_*.png, inak farebný štvorec ako v prototype.
        private void NotebookIcon(string key, string art, float x, float y, Color tile, Mark mark, Action open, int badge = 0)
        {
            // Bez podkladu ako v návrhu plochy: ikona a biely popis s tieňom, pri prechode myšou jemné zvýraznenie.
            var shortcut = Panel(pageRoot, key, x, y, 123, 114, Color.white);
            if (open != null) FlatButton(shortcut, open, Color.clear, new Color(1, 1, 1, .14f));
            else shortcut.color = Color.clear;
            var face = shortcut.rectTransform;
            if (!DrawPilotArt(face, art, 29, 6, 66))
            {
                var square = Panel(face, "Tile", 32, 8, 60, 60, tile);
                Glyph(square.rectTransform, mark, 13, 13, 34, Color.white);
            }
            var previousFont = activeFont;
            activeFont = phoneFont;
            DesktopCaption(face, T(key), 1.5f, 2f, new Color(0, 0, 0, .8f));
            DesktopCaption(face, T(key), 0, 0, Color.white);
            activeFont = previousFont;
            if (badge > 0) UnreadBadge(face, 84, 2, badge);
            if (open == null) face.gameObject.AddComponent<CanvasGroup>().alpha = .5f;
        }

        private void DesktopCaption(RectTransform face, string caption, float dx, float dy, Color color)
        {
            var label = Label(face, "Caption", caption, 2 + dx, 76 + dy, 119, 32, 19, color, false, TextAlignmentOptions.Center);
            label.enableAutoSizing = true;
            label.fontSizeMin = 14;
            label.fontSizeMax = 19;
            label.textWrappingMode = TextWrappingModes.NoWrap;
        }

        private void UnreadBadge(RectTransform parent, float x, float y, int count, float size = 26, float fontSize = 16)
        {
            Circle(parent, "Unread", x, y, size, ColorFrom(0xC2410C));
            Label(parent, "Unread count", count.ToString(), x, y, size, size, fontSize, Color.white, true, TextAlignmentOptions.Center);
        }

        // Okno notebooku so svetlým rámom ako bežný počítač. Nepredné okno sa dostane dopredu kliknutím.
        private RectTransform NotebookWindow(string name, float x, float y, float width, float height, Page window,
            bool front, Color bar, float barHeight, Action minimize, Action close)
        {
            var win = Box(pageRoot, name, x, y, width, height);
            Panel(win, "Window shadow", 6, 12, width, height, new Color(0, 0, 0, front ? .45f : .3f));
            var surface = Panel(win, "Window surface", 0, 0, width, height, Color.white);
            surface.raycastTarget = true;
            if (!front) OnPointer(surface.gameObject, EventTriggerType.PointerDown, () => FocusNotebook(window));
            Rule(win, "Title bar", 0, 0, width, barHeight, bar);
            float right = width - 56 * 3;
            float controlY = (barHeight - 40) / 2;
            WindowControl(win, "Minimize", right, controlY, bar, minimize);
            WindowControl(win, "Maximize", right + 56, controlY, bar, null);
            WindowControl(win, "Close", right + 112, controlY, bar, close);
            return win;
        }

        // Ovládanie okna je zo súvislých čiar (Rule), aby bolo ostré aj pri zmenšenom notebooku.
        private void WindowControl(RectTransform win, string name, float x, float y, Color bar, Action action)
        {
            var control = Panel(win, name, x, y, 54, 40, bar);
            if (action != null) FlatButton(control, action, bar, name == "Close" ? ColorFrom(0xF2C4C4) : WinHover);
            var face = control.rectTransform;
            Color ink = action != null ? WinInk : WinMuted;
            const float size = 16, line = 2;
            float left = (54 - size) / 2, top = (40 - size) / 2;
            switch (name)
            {
                case "Minimize":
                    Rule(face, "Line", left, 20 - line / 2, size, line, ink);
                    break;
                case "Maximize":
                    Rule(face, "Top", left, top, size, line, ink);
                    Rule(face, "Bottom", left, top + size - line, size, line, ink);
                    Rule(face, "Left", left, top, line, size, ink);
                    Rule(face, "Right", left + size - line, top, line, size, ink);
                    break;
                default:
                    CrossMark(face, 27, 20, size * 1.3f, line, ink);
                    break;
            }
        }

        private static void CrossMark(RectTransform parent, float centerX, float centerY, float length, float line, Color ink)
        {
            for (int i = 0; i < 2; i++)
            {
                var stroke = Box(parent, "Stroke", 0, 0, length, line);
                stroke.pivot = new Vector2(.5f, .5f);
                stroke.anchoredPosition = new Vector2(centerX, -centerY);
                stroke.localRotation = Quaternion.Euler(0, 0, i == 0 ? 45 : -45);
                Image(stroke, ink);
            }
        }

        private UnityEngine.UI.Button FlatButton(UnityEngine.UI.Image image, Action action, Color normal, Color hover)
        {
            AddButton(image, action, false);
            var button = image.GetComponent<UnityEngine.UI.Button>();
            var colors = button.colors;
            colors.normalColor = normal;
            colors.highlightedColor = hover;
            colors.selectedColor = hover;
            colors.pressedColor = Color.Lerp(hover, Color.black, .08f);
            colors.colorMultiplier = 1f;
            button.colors = colors;
            image.color = Color.white;
            return button;
        }

        private RectTransform ToolButton(RectTransform parent, string key, float x, float y, float width, float height,
            Action action, float size = 19)
        {
            var tool = Panel(parent, key, x, y, width, height, Color.white);
            if (action != null) FlatButton(tool, action, Color.clear, WinHover);
            else tool.color = Color.clear;
            var caption = Label(tool.rectTransform, "Caption", T(key), 0, 0, width, height, size,
                action != null ? WinInk : WinMuted, false, TextAlignmentOptions.Center);
            caption.textWrappingMode = TextWrappingModes.NoWrap;
            return tool.rectTransform;
        }

        private static void OnPointer(GameObject target, EventTriggerType type, Action action)
        {
            var trigger = target.GetComponent<EventTrigger>();
            if (trigger == null) trigger = target.AddComponent<EventTrigger>();
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(_ => action());
            trigger.triggers.Add(entry);
        }

        // Textové pole bez ukladania: obsah sa nikde nečíta, nezapisuje ani neexportuje (README notebooku, Súkromie).
        private TMP_InputField NotebookInput(RectTransform parent, string name, float x, float y, float width, float height,
            string placeholderKey, bool password, Action submit)
        {
            var panel = Panel(parent, name, x, y, width, height, ColorFrom(0xB9C3C6));
            var inner = Panel(panel.rectTransform, "Inner", 1.5f, 1.5f, width - 3, height - 3, Color.white);
            inner.raycastTarget = true;
            var viewport = Box(inner.rectTransform, "Input viewport", 14, 4, width - 31, height - 11);
            viewport.gameObject.AddComponent<RectMask2D>();
            var field = inner.gameObject.AddComponent<TMP_InputField>();
            field.targetGraphic = inner;
            field.textViewport = viewport;
            field.textComponent = Label(viewport, "Characters", "", 0, 0, width - 31, height - 11, 20, WinInk);
            field.textComponent.textWrappingMode = TextWrappingModes.NoWrap;
            field.placeholder = Label(viewport, "Prompt", T(placeholderKey), 0, 0, width - 31, height - 11, 20, ColorFrom(0x8A9497));
            field.lineType = TMP_InputField.LineType.SingleLine;
            field.contentType = password ? TMP_InputField.ContentType.Password : TMP_InputField.ContentType.Standard;
            field.richText = false;
            field.restoreOriginalTextOnEscape = false;
            field.characterLimit = 64;
            field.customCaretColor = true;
            field.caretColor = WinLink;
            field.onSubmit.AddListener(_ => submit());
            return field;
        }

        private static string Initials(string name)
        {
            string initials = "";
            foreach (string word in name.Split(' '))
                if (word.Length > 0 && initials.Length < 2) initials += char.ToUpperInvariant(word[0]);
            return initials;
        }
    }
}
