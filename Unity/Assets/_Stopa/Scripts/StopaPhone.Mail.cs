using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Stopa
{
    // Pošta notebooku: zoznam e-mailov, čítanie, Odstrániť a Nahlásiť phishing, adresa odkazu v stavovom riadku.
    public sealed partial class StopaPhone
    {
        private const float MailX = 300, MailY = 22, MailWidth = 1250, MailHeight = 880;
        private const string MailCase = "m13";

        // M13: štyri e-maily v Pošte (README notebooku). Pravé: Žiacka knižka, Knižnica. Podvodné: Herný obchod,
        // Podpora školského účtu. Bodovanie je v m13.json; tu sú iba adresy a vzhľad (texty v sk/en.json).
        private sealed class MailCaseSite
        {
            public string Id;
            public string Address;
            public string Url;
            public uint Avatar;
            public int MinutesAgo;
            public bool Form;
            public bool Genuine;
        }

        private static readonly MailCaseSite[] MailCaseSites =
        {
            new MailCaseSite { Id = "school", Address = "oznamy@ziacka.zs-slnecna.example",
                Url = "https://ziacka.zs-slnecna.example/znamky", Avatar = 0x2F6FDE, MinutesAgo = 38, Genuine = true },
            // Podvodný obchod VaporGames (vymyslená značka): skutočný obchod by bol na vaporgames.example.
            new MailCaseSite { Id = "game", Address = "rewards@vaporgames-rewards.example",
                Url = "https://store.vaporgames-rewards.example/claim", Avatar = 0x2A3566, MinutesAgo = 135, Form = true },
            new MailCaseSite { Id = "library", Address = "vypozicky@mestska-kniznica.example",
                Url = "https://mestska-kniznica.example/konto", Avatar = 0x0E7490, MinutesAgo = -1, Genuine = true },
            new MailCaseSite { Id = "account", Address = "podpora@skolsky-ucet-overenie.example",
                Url = "https://skolsky-ucet.overenie-prihlasenia.example/login", Avatar = 0xB42318, MinutesAgo = -1, Form = true },
        };

        private sealed class NotebookMail
        {
            public string Id;
            public string From;
            public string Address;
            public string Subject;
            public string Preview;
            public string Body;
            public string Link;
            public string Url;
            public string Sign;
            public string Time;
            public Color Avatar;
            public MailCaseSite Site;
        }

        private readonly HashSet<string> mailRead = new HashSet<string>();
        private readonly HashSet<string> mailGone = new HashSet<string>();
        private string mailSelected;
        private TextMeshProUGUI mailStatus;

        private string M09Url => M09Trusted
            ? "https://foto.klub.stopa.example/galeria/devin"
            : "https://foto.klub-stopa.example/galeria/devin";

        private List<NotebookMail> NotebookMails()
        {
            var mails = new List<NotebookMail>();
            bool m09Reported = M09 != null && M09.HasAction("report_invite");
            if (M09Arrived && !m09Reported && !mailGone.Contains(NotebookCase))
            {
                mails.Add(new NotebookMail
                {
                    Id = NotebookCase,
                    From = T("nb.m09.from"),
                    Address = M09Trusted ? "galeria@foto.klub.stopa.example" : "galeria@klub-stopa.example",
                    Subject = T("nb.m09.subject"),
                    Preview = T("nb.m09.preview"),
                    Body = T("nb.m09.body"),
                    Link = T("nb.m09.link"),
                    Url = M09Url,
                    Sign = T("nb.m09.sign"),
                    Time = Clock(M09MailTime),
                    Avatar = ColorFrom(0xC9822B)
                });
            }
            foreach (var site in MailCaseSites)
            {
                if (mailGone.Contains(site.Id) || MailCaseRemoved(site.Id)) continue;
                string key = "nb.m13." + site.Id;
                mails.Add(new NotebookMail
                {
                    Id = site.Id,
                    From = T(key + ".from"),
                    Address = site.Address,
                    Subject = T(key + ".subject"),
                    Preview = T(key + ".preview"),
                    Body = T(key + ".body"),
                    Link = T(key + ".link"),
                    Url = site.Url,
                    Sign = T(key + ".sign"),
                    Time = site.MinutesAgo < 0 ? T("nb.mail.yesterday") : Clock(scenarioStart.AddMinutes(-site.MinutesAgo)),
                    Avatar = ColorFrom(site.Avatar),
                    Site = site
                });
            }
            return mails;
        }

        private ActionScenarioRun M13 => actionCases.TryGetValue(MailCase, out var m13) ? m13 : null;

        // Odstránený alebo nahlásený e-mail M13 ostane preč aj po načítaní postupu.
        private bool MailCaseRemoved(string id) =>
            M13 != null && (M13.HasAction("delete_" + id) || M13.HasAction("report_" + id));

        // Zapíše prvé rozhodnutie o e-maile M13 (otvoriť odkaz, odstrániť, nahlásiť). Skóre 4.2 sa prepočíta
        // po každom rozhodnutí podľa m13.json; na obrazovke sa nič nehodnotí (princíp 3).
        private void RecordMailCaseAction(string actionId)
        {
            if (!actionCases.TryGetValue(MailCase, out var run))
                actionCases[MailCase] = run = new ActionScenarioRun(ActionCaseDef(MailCase), false);
            if (run.Completed || !run.RecordAction(actionId, false, out _, out _)) return;
            var eval = run.AllItemsDecided ? run.Complete(false) : run.Evaluate(false);
            RecordScore(eval.Indicator, eval.Score, eval.EvidenceKey);
            SaveProgress();
        }

        private int UnreadMail()
        {
            int unread = 0;
            foreach (var mail in NotebookMails())
                if (!mailRead.Contains(mail.Id)) unread++;
            return unread;
        }

        private void OpenMail(string select = null)
        {
            mailOpen = true;
            if (select != null && NotebookMails().Exists(mail => mail.Id == select))
            {
                mailSelected = select;
                mailRead.Add(select);
            }
            ShowNotebook(Page.Mail);
        }

        private void MinimizeMail()
        {
            mailOpen = false;
            ShowNotebook(Page.Browser);
        }

        private void CloseMail()
        {
            mailOpen = false;
            mailSelected = null;
            ShowNotebook(Page.Browser);
        }

        private void SelectMail(string id)
        {
            mailSelected = id;
            mailRead.Add(id);
            ShowNotebook(Page.Mail);
        }

        private void DrawMailWindow(bool front)
        {
            var mails = NotebookMails();
            var current = mails.Find(mail => mail.Id == mailSelected);
            if (current == null) mailSelected = null;
            var previousFont = activeFont;
            activeFont = phoneFont;

            var win = NotebookWindow("Mail window", MailX, MailY, MailWidth, MailHeight, Page.Mail, front,
                WinBar, 44, MinimizeMail, CloseMail);
            Label(win, "Window title", T("nb.app.mail"), 20, 0, 120, 44, 20, WinInk, true);
            Label(win, "Account", "– " + T("nb.mail.account"), 92, 0, 600, 44, 19, WinMuted);

            ToolButton(win, "nb.mail.new", 12, 50, 150, 44, null);
            ToolButton(win, "nb.mail.reply", 166, 50, 130, 44, null);
            ToolButton(win, "nb.mail.forward", 300, 50, 130, 44, null);
            ToolButton(win, "nb.mail.delete", 434, 50, 130, 44, current != null ? DeleteMail : (Action)null);
            ToolButton(win, "nb.mail.report", 568, 50, 200, 44, current != null ? ReportMail : (Action)null);
            Rule(win, "Toolbar line", 0, 100, MailWidth, 1, WinLine);

            const float bodyTop = 101, statusHeight = 32;
            float bodyHeight = MailHeight - bodyTop - statusHeight;
            Rule(win, "Folders", 0, bodyTop, 210, bodyHeight, WinSide);
            Rule(win, "Folders line", 210, bodyTop, 1, bodyHeight, WinLine);
            Panel(win, "Inbox selected", 10, bodyTop + 14, 190, 46, ColorFrom(0xDCEDEC));
            Label(win, "Inbox", T("nb.mail.inbox"), 24, bodyTop + 14, 140, 46, 19, WinInk, true);
            int unread = UnreadMail();
            if (unread > 0)
                Label(win, "Inbox count", unread.ToString(), 150, bodyTop + 14, 40, 46, 19, WinInk, true, TextAlignmentOptions.MidlineRight);
            string[] folders = { "nb.mail.sent", "nb.mail.junk", "nb.mail.trash" };
            for (int i = 0; i < folders.Length; i++)
                Label(win, folders[i], T(folders[i]), 24, bodyTop + 66 + i * 46, 180, 46, 19, WinInk);

            const float listX = 211, listWidth = 390;
            Rule(win, "List line", listX + listWidth, bodyTop, 1, bodyHeight, WinLine);
            for (int i = 0; i < mails.Count; i++)
                DrawMailRow(win, mails[i], listX, bodyTop + i * 100, listWidth);

            float readX = listX + listWidth + 1;
            float readWidth = MailWidth - readX;
            if (current != null) DrawMailReader(win, current, readX + 32, bodyTop + 28, readWidth - 64);
            else
                Label(win, "No message", T("nb.mail.pick"), readX, bodyTop + 160, readWidth, 40, 21, WinMuted, false,
                    TextAlignmentOptions.Center);

            Rule(win, "Status bar", 0, MailHeight - statusHeight, MailWidth, statusHeight, WinSide);
            Rule(win, "Status line", 0, MailHeight - statusHeight, MailWidth, 1, WinLine);
            mailStatus = Label(win, "Status", "", 14, MailHeight - statusHeight, MailWidth - 28, statusHeight, 17, WinInk);
            mailStatus.textWrappingMode = TextWrappingModes.NoWrap;
            activeFont = previousFont;
        }

        private void DrawMailRow(RectTransform win, NotebookMail mail, float x, float y, float width)
        {
            bool selected = mail.Id == mailSelected;
            bool read = mailRead.Contains(mail.Id);
            var row = Panel(win, "Mail " + mail.Id, x, y, width, 100, Color.white);
            FlatButton(row, () => SelectMail(mail.Id), selected ? WinSelect : Color.white, selected ? WinSelect : WinHover);
            var face = row.rectTransform;
            var from = Label(face, "From", mail.From, 18, 10, width - 110, 28, 19, WinInk, !read);
            from.overflowMode = TextOverflowModes.Ellipsis;
            Label(face, "Time", mail.Time, width - 92, 10, 76, 28, 16, WinMuted, false, TextAlignmentOptions.MidlineRight);
            var subject = Label(face, "Subject", mail.Subject, 18, 38, width - 36, 26, 18, WinInk, !read);
            subject.textWrappingMode = TextWrappingModes.NoWrap;
            subject.overflowMode = TextOverflowModes.Ellipsis;
            var preview = Label(face, "Preview", mail.Preview, 18, 64, width - 36, 26, 16, WinMuted);
            preview.textWrappingMode = TextWrappingModes.NoWrap;
            preview.overflowMode = TextOverflowModes.Ellipsis;
            Rule(face, "Row line", 0, 99, width, 1, ColorFrom(0xECF0F1));
        }

        private void DrawMailReader(RectTransform win, NotebookMail mail, float x, float y, float width)
        {
            var subject = Label(win, "Subject", mail.Subject, x, y, width, 70, 26, WinInk, true, TextAlignmentOptions.TopLeft);
            float subjectHeight = Mathf.Min(70, Mathf.Ceil(subject.GetPreferredValues(mail.Subject, width, 200).y));
            y += subjectHeight + 18;
            var avatar = Circle(win, "Avatar", x, y, 50, mail.Avatar).rectTransform;
            Label(avatar, "Initials", Initials(mail.From), 0, 0, 50, 50, 19, Color.white, true, TextAlignmentOptions.Center);
            var sender = Label(win, "Sender", mail.From + "  <" + mail.Address + ">", x + 64, y, width - 150, 26, 19, WinInk, true);
            sender.overflowMode = TextOverflowModes.Ellipsis;
            Label(win, "Recipient", T("nb.mail.to"), x + 64, y + 26, width - 150, 24, 17, WinMuted);
            Label(win, "Received", mail.Time, x + width - 80, y, 80, 26, 17, WinMuted, false, TextAlignmentOptions.MidlineRight);
            y += 76;

            var body = Label(win, "Body", mail.Body, x, y, width, 10, 21, WinInk, false, TextAlignmentOptions.TopLeft);
            body.lineSpacing = 12;
            float bodyHeight = Mathf.Ceil(body.GetPreferredValues(mail.Body, width, 2000).y) + 6;
            body.rectTransform.sizeDelta = new Vector2(width, bodyHeight);
            y += bodyHeight + 14;

            var link = Label(win, "Link", mail.Link, 0, 0, 10, 10, 21, WinLink);
            link.fontStyle = FontStyles.Underline;
            float linkWidth = Mathf.Ceil(link.GetPreferredValues(mail.Link).x) + 4;
            Destroy(link.gameObject);
            var hit = Panel(win, "Mail link", x, y, linkWidth, 34, Color.white);
            FlatButton(hit, () => ClickMailLink(mail), Color.clear, ColorFrom(0xEAF1FD));
            var caption = Label(hit.rectTransform, "Caption", mail.Link, 2, 0, linkWidth, 34, 21, WinLink);
            caption.fontStyle = FontStyles.Underline;
            caption.textWrappingMode = TextWrappingModes.NoWrap;
            OnPointer(hit.gameObject, EventTriggerType.PointerEnter, () => BeginLinkHover(mail));
            OnPointer(hit.gameObject, EventTriggerType.PointerExit, EndLinkHover);
            OnPointer(hit.gameObject, EventTriggerType.Select, () => BeginLinkHover(mail));
            OnPointer(hit.gameObject, EventTriggerType.Deselect, EndLinkHover);
            y += 58;
            Label(win, "Signature", mail.Sign, x, y, width, 30, 19, WinMuted);
        }

        private void BeginLinkHover(NotebookMail mail)
        {
            hoverMail = mail.Id;
            hoverSince = Time.unscaledTime;
            if (mailStatus != null) mailStatus.text = mail.Url;
        }

        private void EndLinkHover()
        {
            hoverSince = -1f;
            hoverMail = null;
            if (mailStatus != null) mailStatus.text = "";
        }

        private void ClickMailLink(NotebookMail mail)
        {
            hoverSince = -1f;
            if (mail.Id == NotebookCase)
            {
                RecordNotebookAction("open_link");
                OpenBrowserAt(BrowserPage.Gallery, mail.Url);
            }
            else if (mail.Site != null)
            {
                RecordMailCaseAction("open_" + mail.Id);
                OpenBrowserSite(mail.Site);
            }
        }

        private bool IsMailCase(string id) => Array.Exists(MailCaseSites, site => site.Id == id);

        private void DeleteMail()
        {
            if (mailSelected == null) return;
            if (IsMailCase(mailSelected)) RecordMailCaseAction("delete_" + mailSelected);
            mailGone.Add(mailSelected);
            mailSelected = null;
            EndLinkHover();
            ShowNotebook(Page.Mail);
        }

        private void ReportMail()
        {
            if (mailSelected == null) return;
            if (mailSelected == NotebookCase) RecordNotebookAction("report_invite");
            else if (IsMailCase(mailSelected)) RecordMailCaseAction("report_" + mailSelected);
            mailGone.Add(mailSelected);
            mailSelected = null;
            EndLinkHover();
            ShowNotebook(Page.Mail);
        }
    }
}
