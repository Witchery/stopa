using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Stopa
{
    // Vlastný vzhľad stránok z Pošty (M13): Žiacka knižka, Mestská knižnica a podvodná „Podpora školského účtu“.
    // Všetko sú vymyslené služby na doménach .example; texty sú v sk/en.json.
    public sealed partial class StopaPhone
    {
        private static readonly Color SchoolBlue = ColorFrom(0x2F6FDE), LibraryTeal = ColorFrom(0x0E7490),
            AccountRed = ColorFrom(0xB42318);
        private readonly HashSet<int> renewedLoans = new HashSet<int>();

        // ---------- Žiacka knižka ----------

        private void DrawSchoolSite(RectTransform win)
        {
            const string key = "nb.site.school.";
            float top = BrowserTop, width = BrowserWidth;
            Rule(win, "School page", 0, top, width, BrowserHeight - top, ColorFrom(0xF5F7FB));
            Rule(win, "School header", 0, top, width, 64, SchoolBlue);
            Rule(win, "Crest top", 40, top + 12, 30, 22, Color.white);
            Circle(win, "Crest bottom", 40, top + 22, 30, Color.white);
            Label(win, "Crest letter", "S", 40, top + 12, 30, 34, 18, SchoolBlue, true, TextAlignmentOptions.Center);
            Label(win, "School name", T("nb.m13.school.from"), 84, top + 6, 400, 30, 22, Color.white, true);
            Label(win, "School subtitle", T(key + "school"), 84, top + 34, 400, 24, 15, ColorFrom(0xD6E4FB));
            Label(win, "School user", T(key + "user"), width - 300, top, 260, 64, 16, ColorFrom(0xD6E4FB), false,
                TextAlignmentOptions.MidlineRight);

            Rule(win, "School tabs", 0, top + 64, width, 48, Color.white);
            Rule(win, "School tabs line", 0, top + 111, width, 1, WinLine);
            float tabX = 40;
            for (int i = 0; i < 5; i++)
            {
                string tab = T(key + "tab." + i);
                var label = Label(win, "Tab " + i, tab, tabX, top + 64, 200, 46, 17, i == 1 ? SchoolBlue : WinMuted, i == 1);
                float tabWidth = Mathf.Ceil(label.GetPreferredValues(tab).x);
                if (i == 1) Rule(win, "Tab active", tabX, top + 108, tabWidth, 3, SchoolBlue);
                tabX += tabWidth + 40;
            }

            float x = 48, y = top + 140, tableWidth = 760;
            Label(win, "Grades title", T("nb.m13.school.site.title"), x, y, tableWidth, 40, 28, WinInk, true);
            Label(win, "Grades term", T(key + "term"), x, y + 42, tableWidth, 26, 16, WinMuted);
            y += 86;
            var table = Panel(win, "Grades table", x, y, tableWidth, 52 * 6, Color.white).rectTransform;
            Rule(table, "Header row", 0, 0, tableWidth, 52, ColorFrom(0xEEF3FC));
            Label(table, "Column date", T(key + "col.date"), 20, 0, 120, 52, 15, WinMuted, true);
            Label(table, "Column item", T(key + "col.item"), 150, 0, 420, 52, 15, WinMuted, true);
            Label(table, "Column grade", T(key + "col.grade"), tableWidth - 140, 0, 120, 52, 15, WinMuted, true,
                TextAlignmentOptions.MidlineRight);
            int[] grades = { 2, 1, 1, 3 };
            for (int i = 0; i < grades.Length; i++)
            {
                float rowY = 52 + i * 52;
                Rule(table, "Row line", 0, rowY, tableWidth, 1, ColorFrom(0xE6ECF5));
                Label(table, "Date", T(key + "row." + i + ".date"), 20, rowY, 120, 52, 17, WinInk);
                Label(table, "Item", T(key + "row." + i), 150, rowY, 420, 52, 17, WinInk, i == 0);
                if (i == 0)
                {
                    Panel(table, "New badge", tableWidth - 230, rowY + 14, 64, 24, ColorFrom(0xDCE8FD));
                    Label(table, "New", T(key + "new"), tableWidth - 230, rowY + 14, 64, 24, 13, SchoolBlue, true,
                        TextAlignmentOptions.Center);
                }
                Color chip = grades[i] == 1 ? ColorFrom(0x2E8B57) : grades[i] == 2 ? ColorFrom(0x6BAF3C) : ColorFrom(0xD08A1E);
                Panel(table, "Grade chip", tableWidth - 60, rowY + 8, 36, 36, chip);
                Label(table, "Grade", grades[i].ToString(), tableWidth - 60, rowY + 8, 36, 36, 19, Color.white, true,
                    TextAlignmentOptions.Center);
            }
            Rule(table, "Average line", 0, 52 * 5, tableWidth, 1, ColorFrom(0xE6ECF5));
            Label(table, "Average", T(key + "average"), 20, 52 * 5, tableWidth - 40, 52, 17, WinInk, true,
                TextAlignmentOptions.MidlineRight);

            var side = Panel(win, "Next test", x + tableWidth + 32, top + 226, width - 96 - tableWidth - 32, 150, Color.white).rectTransform;
            Rule(side, "Next accent", 0, 0, 4, 150, SchoolBlue);
            Label(side, "Next title", T(key + "next.title"), 24, 18, 320, 28, 17, WinMuted, true);
            Label(side, "Next text", T(key + "next.text"), 24, 52, 330, 80, 19, WinInk, alignment: TextAlignmentOptions.TopLeft);
        }

        // ---------- Mestská knižnica ----------

        private void DrawLibrarySite(RectTransform win)
        {
            const string key = "nb.site.library.";
            float top = BrowserTop, width = BrowserWidth;
            Rule(win, "Library page", 0, top, width, BrowserHeight - top, ColorFrom(0xFBFAF7));
            Rule(win, "Library header", 0, top, width, 80, ColorFrom(0xF4EEE1));
            uint[] spines = { 0x0E7490, 0xC98B2B, 0x8C2F39 };
            for (int i = 0; i < 3; i++)
                Rule(win, "Spine " + i, 40 + i * 13, top + 22 + (i == 1 ? 6 : 0), 11, i == 1 ? 32 : 38, ColorFrom(spines[i]));
            Rule(win, "Shelf", 36, top + 60, 46, 3, ColorFrom(0x5B4A32));
            Label(win, "Library name", T("nb.m13.library.from"), 98, top, 400, 80, 25, LibraryTeal, true);
            var search = Panel(win, "Library search border", width - 448, top + 20, 400, 40, ColorFrom(0xD9CFBC));
            Panel(search.rectTransform, "Search field", 1, 1, 398, 38, Color.white);
            Label(search.rectTransform, "Search placeholder", T(key + "search"), 16, 0, 360, 40, 16, WinMuted);

            Rule(win, "Library nav", 0, top + 80, width, 44, LibraryTeal);
            float navX = 40;
            for (int i = 0; i < 4; i++)
            {
                string item = T(key + "nav." + i);
                var label = Label(win, "Nav " + i, item, navX, top + 80, 220, 44, 16, Color.white, i == 1);
                float itemWidth = Mathf.Ceil(label.GetPreferredValues(item).x);
                if (i == 1) Rule(win, "Nav active", navX, top + 120, itemWidth, 4, ColorFrom(0xF2C14E));
                navX += itemWidth + 36;
            }

            float x = 48, y = top + 152, listWidth = 760;
            Label(win, "Loans title", T("nb.m13.library.site.title"), x, y, listWidth, 40, 28, WinInk, true);
            Label(win, "Loans note", T(key + "note"), x, y + 42, listWidth, 26, 16, WinMuted);
            y += 86;
            DrawLoan(win, 0, x, y, listWidth, ColorFrom(0x2F5D3A), true);
            DrawLoan(win, 1, x, y + 166, listWidth, ColorFrom(0x3E6FA8), false);

            float sideX = x + listWidth + 32, sideWidth = width - 48 - sideX;
            var side = Panel(win, "Opening hours", sideX, top + 238, sideWidth, 170, ColorFrom(0xF4EEE1)).rectTransform;
            Label(side, "Hours title", T(key + "hours.title"), 24, 18, sideWidth - 48, 28, 18, LibraryTeal, true);
            Label(side, "Hours text", T(key + "hours.text"), 24, 56, sideWidth - 48, 100, 17, WinInk,
                alignment: TextAlignmentOptions.TopLeft).lineSpacing = 18;
        }

        private void DrawLoan(RectTransform win, int index, float x, float y, float width, Color cover, bool dueSoon)
        {
            string key = "nb.site.library.loan." + index + ".";
            bool renewed = renewedLoans.Contains(index);
            var border = Panel(win, "Loan " + index, x, y, width, 150, ColorFrom(0xE6DFD0));
            var card = Panel(border.rectTransform, "Face", 1, 1, width - 2, 148, Color.white).rectTransform;
            Rule(card, "Cover", 20, 15, 84, 118, cover);
            Rule(card, "Cover band", 20, 40, 84, 3, ColorFrom(0xF2C14E));
            Label(card, "Cover title", T(key + "title"), 24, 52, 76, 60, 13, Color.white, true, TextAlignmentOptions.Top);
            Label(card, "Title", T(key + "title"), 128, 18, 420, 32, 22, WinInk, true);
            Label(card, "Author", T(key + "author"), 128, 52, 420, 26, 17, WinMuted);

            string dueText = T(renewed ? key + "renewed" : key + "due");
            Color dueInk = renewed ? ColorFrom(0x1F6B3A) : dueSoon ? ColorFrom(0x8A5300) : WinMuted;
            Color dueBack = renewed ? ColorFrom(0xDDF2E3) : dueSoon ? ColorFrom(0xFDECC8) : ColorFrom(0xF1F3F4);
            var probe = Label(card, "Probe", dueText, 0, 0, 10, 10, 15, dueInk, true);
            float dueWidth = Mathf.Ceil(probe.GetPreferredValues(dueText).x) + 24;
            Destroy(probe.gameObject);
            Panel(card, "Due chip", 128, 94, dueWidth, 30, dueBack);
            Label(card, "Due", dueText, 128, 94, dueWidth, 30, 15, dueInk, true, TextAlignmentOptions.Center);

            var buttonBorder = Panel(card, "Renew", width - 170, 52, 140, 44, renewed ? WinLine : LibraryTeal);
            var button = Panel(buttonBorder.rectTransform, "Face", 1.5f, 1.5f, 137, 41, Color.white);
            if (!renewed)
                FlatButton(button, () => { renewedLoans.Add(index); ShowNotebook(Page.Browser); }, Color.white, ColorFrom(0xE6F3F6));
            Label(button.rectTransform, "Caption", T(renewed ? "nb.site.library.renewed" : "nb.site.library.renew"),
                0, 0, 137, 41, 16, renewed ? WinMuted : LibraryTeal, true, TextAlignmentOptions.Center);
        }

        // ---------- Podvodná „Podpora školského účtu“ ----------
        // Typická skopírovaná prihlasovacia stránka: karta v strede, naliehavý červený pruh. Nič sa nečíta ani neukladá.

        private void DrawAccountSite(RectTransform win, MailCaseSite site)
        {
            const string key = "nb.site.account.";
            float top = BrowserTop, width = BrowserWidth;
            Rule(win, "Account page", 0, top, width, BrowserHeight - top, ColorFrom(0xF2F4F7));
            bool failed = siteSignInFailed.Contains(site.Id);
            const float cardWidth = 470;
            float height = failed ? 560 : 520;
            float x = (width - cardWidth) / 2, y = top + 44;
            Panel(win, "Card shadow", x + 3, y + 5, cardWidth, height, new Color(0, 0, 0, .08f));
            var card = Panel(win, "Account card", x, y, cardWidth, height, Color.white).rectTransform;

            Circle(card, "Key head", 32, 30, 28, AccountRed);
            Circle(card, "Key hole", 41, 39, 10, Color.white);
            Rule(card, "Key shaft", 56, 41, 22, 6, AccountRed);
            Rule(card, "Key tooth", 70, 47, 5, 8, AccountRed);
            Label(card, "Account title", T("nb.m13.account.site.brand"), 90, 24, cardWidth - 120, 40, 24, WinInk, true);

            Panel(card, "Warning band", 32, 84, cardWidth - 64, 64, ColorFrom(0xFDECEA));
            Rule(card, "Warning edge", 32, 84, 4, 64, AccountRed);
            WarningIcon(card, 50, 106);
            var warning = Label(card, "Warning text", T(key + "warning"), 82, 84, cardWidth - 130, 64, 16, ColorFrom(0x8A1C14), true);
            warning.enableAutoSizing = true;
            warning.fontSizeMin = 13;
            warning.fontSizeMax = 16;

            Label(card, "Account title 2", T("nb.m13.account.site.title"), 32, 168, cardWidth - 64, 32, 21, WinInk, true);
            Label(card, "Account text", T("nb.m13.account.site.text"), 32, 202, cardWidth - 64, 50, 16, WinMuted,
                alignment: TextAlignmentOptions.TopLeft);
            float fieldY = 262;
            if (failed)
            {
                Label(card, "Login error", T("nb.m09.login.error"), 32, fieldY, cardWidth - 64, 30, 17, AccountRed, true);
                fieldY += 40;
            }
            NotebookInput(card, "User field", 32, fieldY, cardWidth - 64, 50, "nb.m09.login.user", false, SubmitSiteSignIn);
            NotebookInput(card, "Password field", 32, fieldY + 64, cardWidth - 64, 50, "nb.m09.login.password", true, SubmitSiteSignIn);
            var submit = Panel(card, "Site sign in", 32, fieldY + 136, cardWidth - 64, 52, Color.white);
            FlatButton(submit, SubmitSiteSignIn, AccountRed, ColorFrom(0xC93A2E));
            Label(submit.rectTransform, "Caption", T("nb.m13.account.site.button"), 0, 0, cardWidth - 64, 52, 19, Color.white, true,
                TextAlignmentOptions.Center);
            Label(card, "Help links", T(key + "links"), 32, fieldY + 202, cardWidth - 64, 26, 15, ColorFrom(0x1A5FD0), false,
                TextAlignmentOptions.Center);
            Label(win, "Account footer", T(key + "footer"), 0, y + height + 18, width, 24, 14, WinMuted, false,
                TextAlignmentOptions.Center);
        }
    }
}
