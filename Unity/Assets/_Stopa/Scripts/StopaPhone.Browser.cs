using TMPro;
using UnityEngine;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private void LeaveGallery(int next)
        {
            if (webTab != GalleryTab || next == GalleryTab || IsCaseCompleted("m09")) return;
            EnsureWebCase("m09");
            RecordCaseStep("close_page");
        }

        private void CloseLaptopWindow()
        {
            if (currentPage == Page.Browser)
            {
                LeaveGallery(-1);
                webTab = -1;
            }
            Show(Page.Home);
        }

        private void OpenTab(int tab)
        {
            LeaveGallery(tab);
            webTab = tab;
            showAddress = false;
            photo = -1;
            Show(Page.Browser);
        }

        private void OpenFair()
        {
            LeaveGallery(FairTab);
            EnsureWebCase("s01");
            OpenTab(FairTab);
        }

        private void DrawBrowser()
        {
            ButtonAt(pageRoot, "pc.newTab", 14, 14, 309, 79, () => OpenTab(-1), fontSize:29);
            ButtonAt(pageRoot, "pc.fair", 342, 14, 352, 79, OpenFair, fontSize:29);
            ButtonAt(pageRoot, "pc.mail", 713, 14, 292, 79, () => Show(Page.Mail), fontSize:29);
            if (webTab < 0)
            {
                DesktopImage(pageRoot, "browser", 755, 215, 164, 164);
                Label(pageRoot, "New tab", T("pc.newTab"), 83, 414, 1510, 94, 59, Ink, true, TextAlignmentOptions.Center);
                ButtonAt(pageRoot, "pc.fair", 495, 570, 680, 93, OpenFair, true, fontSize:36);
                ButtonAt(pageRoot, "pc.mail", 495, 691, 680, 93, () => Show(Page.Mail), fontSize:36);
                return;
            }
            ButtonAt(pageRoot, "pc.close", 1329, 14, 330, 79, () => OpenTab(-1), fontSize:29);
            var bar = Panel(pageRoot, "Address bar", 15, 110, 1640, 88, Color.white).rectTransform;
            var inspect = ButtonAt(bar, " ", 6, 3, 104, 81, InspectSite, literal:true);
            Glyph(inspect.GetComponent<RectTransform>(), Mark.Lock, 28, 17, 46, Teal);
            string url = PageAddress(webTab);
            string host = url.Split('/')[0];
            int dot = host.LastIndexOf('.', host.LastIndexOf('.') - 1);
            var address = Label(bar, "URL", "https://" + host.Substring(0, dot + 1) + "<b>" + host.Substring(dot + 1)
                + "</b>" + url.Substring(host.Length), 132, 0, 1477, 85, 35, Ink);
            address.richText = true;
            if (webTab == GalleryTab)
            {
                EnsureWebCase("m09");
                var run = actionCases["m09"];
                if (!run.Completed) DrawSchoolLogin();
                else if (run.HasAction("sign_in") && OfficialClub) DrawGallery();
                else BrowserMessage("pc.club.name", run.HasAction("sign_in") ? "pc.wrong" : "pc.closed");
            }
            else if (webTab == FairTab) DrawFair();
            else
            {
                string key = "pc." + MailIds[webTab];
                BrowserMessage(key + ".name", key + ".page");
            }
            if (showAddress)
            {
                var info = Panel(pageRoot, "Site details", 20, 205, 900, 245, Night).rectTransform;
                info.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
                Label(info, "Host", host, 32, 18, 814, 65, 34, Cream, true);
                string detail = webTab == GalleryTab ? "m09.detail" :
                    webTab == FairTab ? (trustedCases.Contains("s01") ? "pc.ticket" : "pc.schedule") : "pc.site";
                Label(info, "Context", T(detail), 32, 81, 840, 143, 33, Mist);
            }
        }

        private void InspectSite()
        {
            if (webTab == GalleryTab) InspectInvitation();
            if (webTab == FairTab && !IsCaseCompleted("s01"))
            {
                EnsureWebCase("s01");
                if (!actionCases["s01"].HasAction("check_context")) RecordCaseStep("check_context");
            }
            showAddress = !showAddress;
            Show(Page.Browser);
        }

        private void BrowserMessage(string title, string body)
        {
            Label(pageRoot, "Page title", T(title), 108, 346, 1440, 110, 60, Teal, true, TextAlignmentOptions.Center);
            Label(pageRoot, "Page text", T(body), 188, 468, 1280, 200, 39, Ink, false, TextAlignmentOptions.Center);
        }

        private void DrawSchoolLogin()
        {
            var form = Panel(pageRoot, "Local school account", 350, 232, 982, 666, Color.white).rectTransform;
            Label(form, "School", T("pc.club.name"), 60, 31, 862, 62, 37, Teal, true);
            Label(form, "Sign in", T("pc.login"), 60, 94, 876, 85, 43, Ink, true);
            accountBox = LocalField(form, "pc.user", 187, false);
            passwordBox = LocalField(form, "pc.password", 347, true);
            ButtonAt(form, "pc.submit", 60, 535, 862, 94, () =>
            {
                // Only the decision is evaluated. Never access the typed values.
                ClearLogin();
                EnsureWebCase("m09");
                RecordCaseStep("sign_in");
                Show(Page.Browser);
            }, true, fontSize:36);
        }

        private TMP_InputField LocalField(RectTransform parent, string key, int y, bool secret)
        {
            Label(parent, "Label", T(key), 60, y, 860, 54, 31, Muted);
            var bg = Panel(parent, key, 60, y + 57, 862, 86, Paper);
            bg.raycastTarget = true;
            var view = Box(bg.rectTransform, "Viewport", 20, 4, 820, 78);
            view.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
            var field = bg.gameObject.AddComponent<TMP_InputField>();
            field.targetGraphic = bg;
            field.textViewport = view;
            field.textComponent = Label(view, "Entry", "", 0, 0, 816, 78, 35, Ink);
            field.textComponent.textWrappingMode = TextWrappingModes.NoWrap;
            field.richText = false;
            field.lineType = TMP_InputField.LineType.SingleLine;
            field.contentType = secret ? TMP_InputField.ContentType.Password : TMP_InputField.ContentType.Standard;
            field.characterLimit = 64;
            field.restoreOriginalTextOnEscape = false;
            return field;
        }

        private void ClearLogin()
        {
            if (passwordBox != null) passwordBox.SetTextWithoutNotify("");
            if (accountBox != null) accountBox.SetTextWithoutNotify("");
            accountBox = passwordBox = null;
        }

        private void DrawGallery()
        {
            if (photo >= 0)
            {
                DesktopImage(pageRoot, "trip-" + Photos[photo], 388, 211, 900, 675);
                ButtonAt(pageRoot, "ui.back", 34, 247, 290, 83, () => { photo = -1; Show(Page.Browser); }, fontSize:30);
                return;
            }
            Label(pageRoot, "Album", T("pc.club.subject"), 40, 221, 1520, 90, 49, Ink, true);
            for (int i = 0; i < Photos.Length; i++)
            {
                int index = i;
                var tile = Panel(pageRoot, "Photo", 38 + i % 4 * 402, 320 + i / 4 * 294, 381, 285, Color.white);
                AddButton(tile, () => { photo = index; Show(Page.Browser); }, false);
                DesktopImage(tile.rectTransform, "trip-" + Photos[i], 4, 3, 373, 279);
            }
        }

        private void DrawFair()
        {
            EnsureWebCase("s01");
            var fair = actionCases["s01"];
            if (fair.Completed)
            {
                string key = TrustedCase ? fair.HasAction("allow_once") ? "s01.approved" : "s01.missed" : "pc.schedule";
                BrowserMessage("pc.fair", key);
                return;
            }
            var prompt = Panel(pageRoot, "Simulated permission", 223, 283, 1220, 517, Color.white).rectTransform;
            Label(prompt, "Site", T("pc.fair"), 60, 48, 1080, 80, 46, Teal, true);
            Label(prompt, "Task", T(TrustedCase ? "pc.ticket" : "pc.schedule"), 60, 137, 1080, 87, 37, Ink);
            Label(prompt, "Permission", T(TrustedCase ? "pc.camera" : "pc.mic"), 60, 224, 1080, 104, 39, Ink, true);
            ButtonAt(prompt, "pc.once", 53, 360, 553, 99, () => FairChoice("allow_once"), true, fontSize:33);
            ButtonAt(prompt, "pc.never", 638, 360, 522, 99, () => FairChoice("deny"), fontSize:33);
        }

        private void FairChoice(string action)
        {
            EnsureWebCase("s01");
            RecordCaseStep(action);
            showAddress = false;
            Show(Page.Browser);
        }
    }
}
