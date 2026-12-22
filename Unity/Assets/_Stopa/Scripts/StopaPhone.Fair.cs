using System;
using TMPro;
using UnityEngine;

namespace Stopa
{
    // S01 v Prehliadači notebooku: stránka Veľtrhu škôl pýta povolenie. Pravá verzia (S01Trusted) pýta fotoaparát
    // pri skenovaní vstupenky, falošná zbytočne mikrofón pri rozpise stánkov. Bodovanie a debrief sú v s01.json.
    public sealed partial class StopaPhone
    {
        private const string FairCase = "s01";
        private const string FairUrl = "https://veltrh-skol.example/";
        private static readonly Color FairAccent = ColorFrom(0x9A3412);

        private bool fairAsking;
        private string fairTextKey;

        private ActionScenarioRun S01 => actionCases.TryGetValue(FairCase, out var s01) ? s01 : null;
        private bool S01Trusted => trustedCases.Contains(FairCase);
        private bool S01Ended => S01 != null && S01.Completed;
        // Mikrofón povolený na falošnej verzii: karta ukazuje červený znak nahrávania ako skutočné prehliadače.
        private bool FairMicOn => browserPage == BrowserPage.Fair && !S01Trusted && S01 != null && S01.HasAction("allow_once");

        private void OpenFair()
        {
            EnsureCaseMix();
            if (S01 == null)
            {
                actionCases[FairCase] = new ActionScenarioRun(ActionCaseDef(FairCase), S01Trusted);
                SaveProgress();
            }
            fairTextKey = null;
            OpenBrowserAt(BrowserPage.Fair, FairUrl);
        }

        private void RecordFairAction(string actionId)
        {
            ApplyCaseAction(FairCase, actionId,
                ev => ShowLaptopToast(T(string.IsNullOrEmpty(ev.App) ? "nb.app.browser" : ev.App), null, T(ev.TextKey), null));
        }

        private void FairSchedule()
        {
            if (!S01Trusted && !S01Ended)
            {
                fairAsking = true;
                fairTextKey = "nb.s01.loading.schedule";
            }
            else fairTextKey = "nb.s01.schedule.text";
            ShowNotebook(Page.Browser);
        }

        private void FairScan()
        {
            if (S01Trusted && !S01Ended)
            {
                fairAsking = true;
                fairTextKey = "nb.s01.loading.scan";
            }
            else if (S01Trusted)
                fairTextKey = S01.HasAction("allow_once") ? "nb.s01.scan.done" : "nb.s01.scan.nocam";
            else fairTextKey = "nb.s01.scan.gate";
            ShowNotebook(Page.Browser);
        }

        private void AnswerFairPermission(bool allow)
        {
            fairAsking = false;
            RecordFairAction(allow ? "allow_once" : "deny");
            fairTextKey = !S01Trusted ? "nb.s01.schedule.text" : allow ? "nb.s01.scan.done" : "nb.s01.scan.nocam";
            ShowNotebook(Page.Browser);
        }

        // Klik na zámok, keď čaká okno povolenia: žiak si pozrel, kto a o čo žiada (README notebooku).
        private void InspectFairPermission()
        {
            if (browserPage == BrowserPage.Fair && fairAsking && !S01Ended)
                RecordFairAction("check_context");
        }

        private void ResetFairView()
        {
            fairAsking = false;
            fairTextKey = null;
        }

        private string FairPermissionName => T(S01Trusted ? "nb.s01.site.camera" : "nb.s01.site.mic");

        private void DrawFair(RectTransform win)
        {
            // Hlavička veľtrhu: tehlový pás s tromi vlajočkami, názov a termín.
            float x = 48, top = BrowserTop;
            Rule(win, "Fair header", 0, top, BrowserWidth, 72, FairAccent);
            Rule(win, "Flag pole", x, top + 14, 3, 44, ColorFrom(0xFBE7D3));
            uint[] flags = { 0xF2C14E, 0xFBE7D3, 0xE07A3A };
            for (int i = 0; i < 3; i++)
                Rule(win, "Flag " + i, x + 3, top + 14 + i * 10, 26 - i * 6, 9, ColorFrom(flags[i]));
            Label(win, "Fair name", T("nb.s01.tab"), x + 44, top, 500, 72, 23, Color.white, true);
            Label(win, "Fair when", T("nb.s01.when"), BrowserWidth - 548, top, 500, 72, 17, ColorFrom(0xFBE7D3), false,
                TextAlignmentOptions.MidlineRight);
            float y = top + 100;
            Label(win, "Fair brand", T("nb.s01.brand"), x, y, 800, 28, 18, FairAccent, true);
            Label(win, "Fair welcome", T("nb.s01.welcome"), x, y + 34, 800, 48, 32, WinInk, true);
            Label(win, "Fair intro", T("nb.s01.intro"), x, y + 90, 900, 30, 19, WinMuted);
            y += 146;
            FairCard(win, "schedule", x, y, FairSchedule);
            FairCard(win, "scan", x + 376, y, FairScan);
            for (int i = 0; i < 3; i++)
            {
                var chip = Panel(win, "Fair fact " + i, x + 768, y + i * 40, 280, 32, ColorFrom(0xFBEDE2)).rectTransform;
                Label(chip, "Fact", T("nb.s01.fact." + i), 14, 0, 252, 32, 16, FairAccent, true);
            }
            if (fairTextKey != null)
                Label(win, "Fair text", T(fairTextKey), x, y + 146, BrowserWidth - 96, 60, 20, WinInk,
                    alignment: TextAlignmentOptions.TopLeft);
        }

        private void FairCard(RectTransform win, string id, float x, float y, Action action)
        {
            const float width = 356, height = 116;
            var border = Panel(win, "Fair " + id, x, y, width, height, WinLine);
            var card = Panel(border.rectTransform, "Face", 1.5f, 1.5f, width - 3, height - 3, Color.white);
            FlatButton(card, action, Color.white, ColorFrom(0xF6F8F8));
            Label(card.rectTransform, "Title", T("nb.s01." + id + ".title"), 22, 22, width - 44, 32, 21, WinInk, true);
            Label(card.rectTransform, "Subtitle", T("nb.s01." + id + ".sub"), 22, 60, width - 44, 28, 17, WinMuted);
        }

        // Okno povolenia pod adresným riadkom ako v prehliadači; pri otvorených informáciách o stránke je pod nimi.
        private void DrawFairPermission(RectTransform win, float y)
        {
            const float x = 148, width = 440, height = 178;
            Panel(win, "Permission shadow", x + 4, y + 6, width, height, new Color(0, 0, 0, .18f));
            var card = Panel(win, "Permission", x, y, width, height, Color.white).rectTransform;
            var wants = Label(card, "Wants", string.Format(T("nb.s01.perm.wants"), "<b>" + HostOf(FairUrl) + "</b>"),
                22, 16, width - 44, 30, 19, WinInk);
            wants.richText = true;
            if (S01Trusted) CameraIcon(card, 24, 62);
            else MicIcon(card, 24, 58);
            Label(card, "Request", T(S01Trusted ? "nb.s01.perm.camera" : "nb.s01.perm.mic"), 64, 56, width - 90, 34, 19, WinInk);
            PermissionButton(card, "nb.s01.perm.allow", 22, 112, 236, () => AnswerFairPermission(true));
            PermissionButton(card, "nb.s01.perm.deny", 268, 112, 150, () => AnswerFairPermission(false));
        }

        private void PermissionButton(RectTransform card, string key, float x, float y, float width, Action action)
        {
            var border = Panel(card, key, x, y, width, 44, ColorFrom(0xB9C3C6));
            var face = Panel(border.rectTransform, "Face", 1.5f, 1.5f, width - 3, 41, Color.white);
            FlatButton(face, action, Color.white, WinHover);
            Label(face.rectTransform, "Caption", T(key), 0, 0, width - 3, 41, 16, WinInk, false, TextAlignmentOptions.Center);
        }

        private void MicIcon(RectTransform parent, float x, float y)
        {
            Circle(parent, "Mic top", x + 6, y, 12, WinInk);
            Rule(parent, "Mic body", x + 6, y + 6, 12, 12, WinInk);
            Circle(parent, "Mic bottom", x + 6, y + 12, 12, WinInk);
            Rule(parent, "Mic arc", x, y + 16, 2, 6, WinInk);
            Rule(parent, "Mic arc right", x + 22, y + 16, 2, 6, WinInk);
            Rule(parent, "Mic cup", x, y + 22, 24, 2, WinInk);
            Rule(parent, "Mic stand", x + 11, y + 24, 2, 6, WinInk);
        }

        private void CameraIcon(RectTransform parent, float x, float y)
        {
            Rule(parent, "Camera top", x + 7, y, 10, 4, WinInk);
            Rule(parent, "Camera body", x, y + 4, 26, 18, WinInk);
            Circle(parent, "Lens ring", x + 6, y + 6, 14, Color.white);
            Circle(parent, "Lens", x + 9, y + 9, 8, WinInk);
        }
    }
}
