using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Stopa
{
    // Prehliadač notebooku: karta, adresný riadok s hlavnou doménou tučne, zámok s informáciami o stránke, galéria M09.
    public sealed partial class StopaPhone
    {
        private const float BrowserX = 380, BrowserY = 44, BrowserWidth = 1270, BrowserHeight = 868;
        private const float BrowserTop = 140;

        private enum BrowserPage { NewTab, Gallery, Site, Fair }

        private static readonly uint[] PhotoSky = { 0x9CC8E8, 0xF2B880, 0xA7D3C6, 0xC8B6E2, 0x9CC8E8, 0xF5D38A, 0xB9D7EA, 0xE9A47A };
        private static readonly uint[] PhotoLand = { 0x4E7D4A, 0x7A5A3A, 0x2F6F5E, 0x5E6E3A, 0x3F6B8A, 0x6E8A3A, 0x4E7D4A, 0x5A4A6A };

        private BrowserPage browserPage = BrowserPage.NewTab;
        private string browserUrl = "";
        private bool siteInfoOpen;
        private bool m09SignedIn;
        private MailCaseSite browserSite;
        private readonly HashSet<string> siteSignInFailed = new HashSet<string>();

        // Prihlásenie v galérii platí iba v pamäti; po načítaní postupu sa odvodí zo zaznamenanej akcie.
        private bool M09SignedIn => m09SignedIn || (M09 != null && M09.HasAction("sign_in"));

        private void OpenBrowser()
        {
            browserOpen = true;
            ShowNotebook(Page.Browser);
        }

        private void OpenBrowserAt(BrowserPage page, string url)
        {
            browserOpen = true;
            browserPage = page;
            browserUrl = url;
            siteInfoOpen = false;
            fairAsking = false;
            ShowNotebook(Page.Browser);
        }

        private void OpenBrowserSite(MailCaseSite site)
        {
            browserSite = site;
            OpenBrowserAt(BrowserPage.Site, site.Url);
        }

        // Záložka v prehliadači: otvorenie stránky po svojom sa do M13 nezapisuje.
        private void OpenBookmark(string id) => OpenBrowserSite(Array.Find(MailCaseSites, site => site.Id == id));

        // Formulár na podvodnej stránke M13: nič sa nečíta, neukladá ani nezapisuje, ukáže sa iba chyba prihlásenia.
        private void SubmitSiteSignIn()
        {
            if (browserSite != null) siteSignInFailed.Add(browserSite.Id);
            ShowNotebook(Page.Browser);
        }

        private void MinimizeBrowser()
        {
            browserOpen = false;
            siteInfoOpen = false;
            ShowNotebook(Page.Mail);
        }

        private void CloseBrowser()
        {
            LeaveGallery();
            browserOpen = false;
            ShowNotebook(Page.Mail);
        }

        private void CloseBrowserTab()
        {
            LeaveGallery();
            ShowNotebook(Page.Browser);
        }

        private void LeaveGallery()
        {
            if (browserPage == BrowserPage.Gallery && !M09Ended)
                RecordNotebookAction("close_page");
            browserPage = BrowserPage.NewTab;
            browserUrl = "";
            siteInfoOpen = false;
            ResetFairView();
        }

        private void ToggleSiteInfo()
        {
            if (browserUrl.Length == 0) return;
            siteInfoOpen = !siteInfoOpen;
            if (browserPage == BrowserPage.Gallery && !M09Ended)
                RecordNotebookAction("inspect_domain");
            InspectFairPermission();
            ShowNotebook(Page.Browser);
        }

        private void SubmitGallerySignIn()
        {
            // Text z polí sa nečíta ani neukladá; zapíše sa iba ID akcie.
            m09SignedIn = true;
            RecordNotebookAction("sign_in");
            ShowNotebook(Page.Browser);
        }

        private void DrawBrowserWindow(bool front)
        {
            var previousFont = activeFont;
            activeFont = phoneFont;
            var win = NotebookWindow("Browser window", BrowserX, BrowserY, BrowserWidth, BrowserHeight, Page.Browser, front,
                ColorFrom(0xE3E9EA), 50, MinimizeBrowser, CloseBrowser);
            bool gallery = browserPage == BrowserPage.Gallery;
            bool site = browserPage == BrowserPage.Site && browserSite != null;
            bool fair = browserPage == BrowserPage.Fair;

            Panel(win, "Tab", 10, 8, 320, 42, Color.white);
            Panel(win, "Favicon", 26, 21, 16, 16, gallery ? ColorFrom(0xE8A548) : fair ? FairAccent
                : site ? ColorFrom(browserSite.Avatar) : ColorFrom(0xB9C3C6));
            string tabTitle = fair ? T("nb.s01.tab") : site ? T("nb.m13." + browserSite.Id + ".site.title")
                : !gallery ? T("nb.browser.newtab")
                : M09SignedIn && M09Trusted ? T("nb.m09.tab.gallery") : T("nb.m09.tab.login");
            var title = Label(win, "Tab title", tabTitle, 52, 8, 230, 42, 18, WinInk);
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.overflowMode = TextOverflowModes.Ellipsis;
            if (FairMicOn) Circle(win, "Recording", 268, 23, 14, ColorFrom(0xD93025));
            var closeTab = Panel(win, "Close tab", 290, 16, 30, 28, Color.white);
            FlatButton(closeTab, CloseBrowserTab, Color.white, WinHover);
            CrossMark(closeTab.rectTransform, 15, 14, 16, 2, WinInk);

            Glyph(win, Mark.Back, 22, 64, 26, ColorFrom(0x8A9497));
            Glyph(win, Mark.Arrow, 62, 64, 26, ColorFrom(0x8A9497));
            Glyph(win, Mark.Replay, 102, 64, 26, WinMuted);
            Panel(win, "Address bar", 146, 56, BrowserWidth - 176, 42, ColorFrom(0xEEF2F3));
            // Všetky stránky majú platný certifikát (aj falošná galéria M09, ako to býva pri skutočnom phishingu),
            // okrem falošnej verzie Veľtrhu (S01): certifikát podpísaný sám sebou, prehliadač ju označí „Nie je zabezpečené“.
            bool insecure = SiteInsecure;
            bool page = browserUrl.Length > 0;
            float addressX = 194;
            var lockButton = Panel(win, "Site info", 152, 60, 34, 34, Color.white);
            FlatButton(lockButton, ToggleSiteInfo, Color.clear, ColorFrom(0xDCE3E4));
            if (page && insecure) WarningIcon(lockButton.rectTransform, 7, 7);
            else if (page) LockIcon(lockButton.rectTransform, 9, 6, WinInk);
            if (page && insecure)
            {
                string caption = T("nb.browser.notsecure");
                var warning = Label(win, "Not secure", caption, 192, 56, 300, 42, 18, NotSecureRed, true);
                float warningWidth = Mathf.Ceil(warning.GetPreferredValues(caption).x) + 4;
                warning.rectTransform.sizeDelta = new Vector2(warningWidth, 42);
                Rule(win, "Not secure divider", 192 + warningWidth + 10, 66, 1, 22, ColorFrom(0xB9C3C6));
                addressX = 192 + warningWidth + 22;
            }
            var address = Label(win, "Address", "", addressX, 56, BrowserWidth - 46 - addressX, 42, 19, WinMuted);
            address.richText = true;
            address.text = AddressText(browserUrl, insecure);
            address.textWrappingMode = TextWrappingModes.NoWrap;
            address.overflowMode = TextOverflowModes.Ellipsis;
            Rule(win, "Bookmarks line", 0, 104, BrowserWidth, 1, WinLine);
            float bookmarkX = 12;
            foreach (string id in new[] { "school", "fair", "library" })
            {
                string caption = T(id == "fair" ? "nb.s01.bookmark" : "nb.m13." + id + ".from");
                var measure = Label(win, "Measure", caption, 0, 0, 10, 10, 16, WinInk);
                float bookmarkWidth = Mathf.Ceil(measure.GetPreferredValues(caption).x) + 24;
                Destroy(measure.gameObject);
                var bookmark = Panel(win, "Bookmark " + id, bookmarkX, 108, bookmarkWidth, 28, Color.white);
                FlatButton(bookmark, id == "fair" ? OpenFair : () => OpenBookmark(id), Color.clear, WinHover);
                Label(bookmark.rectTransform, "Caption", caption, 0, 0, bookmarkWidth, 28, 16, WinInk, false,
                    TextAlignmentOptions.Center);
                bookmarkX += bookmarkWidth + 6;
            }
            Rule(win, "Content line", 0, BrowserTop - 1, BrowserWidth, 1, WinLine);

            if (gallery) DrawGallery(win);
            else if (site) DrawMailCaseSite(win, browserSite);
            else if (fair) DrawFair(win);
            else
                Label(win, "New tab", T("nb.browser.newtab"), 0, 380, BrowserWidth, 40, 21, WinMuted, false,
                    TextAlignmentOptions.Center);

            bool asking = fair && fairAsking && !S01Ended;
            if (siteInfoOpen && browserUrl.Length > 0)
                DrawSiteInfo(win, HostOf(browserUrl), asking ? string.Format(T("nb.s01.site.perm"), FairPermissionName) : null,
                    insecure);
            if (asking) DrawFairPermission(win, siteInfoOpen ? 300 : 102);
            activeFont = previousFont;
        }

        private void DrawSiteInfo(RectTransform win, string host, string permission = null, bool insecure = false)
        {
            float height = permission != null ? 186 : 150;
            Panel(win, "Site info shadow", 152, 108, 400, height, new Color(0, 0, 0, .18f));
            var card = Panel(win, "Site info card", 148, 102, 400, height, Color.white).rectTransform;
            if (permission != null)
                Label(card, "Permissions", permission, 20, 142, 360, 30, 17, WinMuted).overflowMode = TextOverflowModes.Ellipsis;
            Label(card, "Host", host, 20, 14, 360, 32, 20, WinInk, true).overflowMode = TextOverflowModes.Ellipsis;
            if (insecure) WarningIcon(card, 20, 54);
            else LockIcon(card, 22, 54, WinInk);
            Label(card, "Secure", T(insecure ? "nb.browser.insecure" : "nb.browser.secure"), 52, 52, 328, 30, 18,
                insecure ? NotSecureRed : WinInk, insecure);
            var certificate = Label(card, "Certificate", string.Format(T(insecure ? "nb.browser.selfsigned" : "nb.browser.cert"), host),
                20, 86, 360, 50, 17, WinMuted,
                alignment: TextAlignmentOptions.TopLeft);
            certificate.overflowMode = TextOverflowModes.Ellipsis;
        }

        private void DrawGallery(RectTransform win)
        {
            bool open = M09SignedIn && M09Trusted;
            // Hlavička Foto klubu: jantárový pás s logom fotoaparátu. Falošná verzia je jej presná kópia.
            float x = 48, y = BrowserTop;
            Rule(win, "Club header", 0, y, BrowserWidth, 64, ColorFrom(0xE8A548));
            Rule(win, "Camera top", x + 9, y + 18, 12, 5, ColorFrom(0x3A2507));
            Rule(win, "Camera body", x, y + 22, 34, 24, ColorFrom(0x3A2507));
            Circle(win, "Camera lens ring", x + 8, y + 25, 18, ColorFrom(0xE8A548));
            Circle(win, "Camera lens", x + 12, y + 29, 10, ColorFrom(0x3A2507));
            Label(win, "Site name", T("nb.m09.sign"), x + 50, y, 600, 64, 21, ColorFrom(0x3A2507), true);
            Label(win, "Club nav", T("nb.site.club.nav"), BrowserWidth - 448, y, 400, 64, 16, ColorFrom(0x3A2507), false,
                TextAlignmentOptions.MidlineRight);
            y += 92;

            float gridWidth = open ? BrowserWidth - 96 : BrowserWidth - 96 - 420;
            Label(win, "Album", T("nb.m09.album"), x, y, gridWidth, 40, 26, WinInk, true);
            y += 54;
            const float gap = 12;
            float tileWidth = (gridWidth - gap * 3) / 4;
            float tileHeight = tileWidth * .7f;
            for (int i = 0; i < 8; i++)
            {
                float tx = x + i % 4 * (tileWidth + gap);
                float ty = y + i / 4 * (tileHeight + (open ? 40 : gap));
                DrawPhoto(win, i, tx, ty, tileWidth, tileHeight, open);
            }

            if (!open) DrawGalleryLogin(win, BrowserWidth - 48 - 390, BrowserTop + 92, 390);
        }

        private void DrawPhoto(RectTransform win, int index, float x, float y, float width, float height, bool open)
        {
            var photo = Box(win, "Photo " + index, x, y, width, height);
            photo.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
            Rule(photo, "Sky", 0, 0, width, height, ColorFrom(PhotoSky[index]));
            Circle(photo, "Sun", 20 + index * 23 % (width - 70), height * .18f, height * .22f, ColorFrom(0xF3C35B));
            Rule(photo, "Hills", 0, height * (index % 2 == 0 ? .55f : .62f), width, height, ColorFrom(PhotoLand[index]));
            Rule(photo, "Front", 0, height * .8f, width, height, Color.Lerp(ColorFrom(PhotoLand[index]), Color.black, .2f));
            if (!open)
                Rule(photo, "Blur", 0, 0, width, height, new Color(.91f, .93f, .94f, .78f));
            else
                Label(win, "Caption", T("nb.m09.photo." + index), x, y + height + 4, width, 30, 17, WinInk);
        }

        private void DrawGalleryLogin(RectTransform win, float x, float y, float width)
        {
            bool failed = M09SignedIn && !M09Trusted;
            float height = failed ? 440 : 400;
            var border = Panel(win, "Login border", x, y, width, height, WinLine);
            var card = Panel(border.rectTransform, "Login card", 1.5f, 1.5f, width - 3, height - 3, Color.white).rectTransform;
            Label(card, "Login title", T("nb.m09.login.title"), 28, 22, width - 56, 40, 26, WinInk, true);
            Label(card, "Login hint", T("nb.m09.login.hint"), 28, 66, width - 56, 30, 18, WinMuted);
            float fieldY = 112;
            if (failed)
            {
                Label(card, "Login error", T("nb.m09.login.error"), 28, fieldY, width - 56, 30, 18, ColorFrom(0xB42318), true);
                fieldY += 40;
            }
            NotebookInput(card, "User field", 28, fieldY, width - 56, 50, "nb.m09.login.user", false, SubmitGallerySignIn);
            NotebookInput(card, "Password field", 28, fieldY + 66, width - 56, 50, "nb.m09.login.password", true, SubmitGallerySignIn);
            var submit = Panel(card, "nb.m09.login.submit", 28, fieldY + 146, width - 56, 52, Color.white);
            FlatButton(submit, SubmitGallerySignIn, ColorFrom(0xE8A548), ColorFrom(0xF0B862));
            Label(submit.rectTransform, "Caption", T("nb.m09.login.submit"), 0, 0, width - 56, 52, 20, ColorFrom(0x3A2507), true,
                TextAlignmentOptions.Center);
        }

        // Jednoduchá stránka z e-mailu M13: pás so značkou, nadpis, text; podvodné stránky majú prihlasovací formulár.
        private void DrawMailCaseSite(RectTransform win, MailCaseSite site)
        {
            switch (site.Id)
            {
                case "game": DrawVaporGames(win, site); break;
                case "school": DrawSchoolSite(win); break;
                case "library": DrawLibrarySite(win); break;
                default: DrawAccountSite(win, site); break;
            }
        }

        // Podvodná stránka „VaporGames“: tmavý herný obchod s vlastným vymysleným logom, bez prvkov skutočných značiek.
        private static readonly Color VaporNight = ColorFrom(0x121726), VaporBar = ColorFrom(0x1C2240),
            VaporCard = ColorFrom(0x232B4F), VaporCyan = ColorFrom(0x5BD0F5), VaporText = ColorFrom(0xC9D3EA);
        private static readonly uint[] VaporCovers = { 0x3B2F7A, 0x1F5E4A, 0xA34A1C, 0x7A6A1F };

        private void DrawVaporGames(RectTransform win, MailCaseSite site)
        {
            const string key = "nb.m13.game.site.";
            float top = BrowserTop, width = BrowserWidth;
            Rule(win, "Vapor page", 0, top, width, BrowserHeight - top, VaporNight);

            Rule(win, "Vapor header", 0, top, width, 72, VaporBar);
            Circle(win, "Logo puff 1", 40, top + 26, 26, VaporCyan);
            Circle(win, "Logo puff 2", 56, top + 16, 32, VaporCyan);
            Circle(win, "Logo puff 3", 78, top + 24, 26, VaporCyan);
            Rule(win, "Logo base", 44, top + 40, 56, 10, VaporCyan);
            var brand = Label(win, "Vapor brand", T(key + "brand"), 116, top, 260, 72, 26, Color.white, true);
            brand.characterSpacing = 8;
            Label(win, "Vapor nav", T(key + "nav"), 390, top, 560, 72, 16, VaporText, true);
            Label(win, "Vapor sign in", T(key + "signin"), width - 220, top, 180, 72, 17, VaporText, false,
                TextAlignmentOptions.MidlineRight);

            float x = 48, y = top + 100, heroWidth = 720;
            Rule(win, "Hero", x, y, heroWidth, 230, ColorFrom(0x2B3A78));
            Rule(win, "Hero glow", x + heroWidth * .55f, y, heroWidth * .45f, 230, ColorFrom(0x3A4C96));
            for (int i = 0; i < 5; i++)
                Circle(win, "Coin " + i, x + 470 + i * 38, y + 120 - i % 2 * 26, 64, i % 2 == 0 ? ColorFrom(0xF2C14E) : ColorFrom(0xE0A92E));
            Label(win, "Hero kicker", T(key + "kicker"), x + 32, y + 26, 420, 26, 16, VaporCyan, true);
            var hero = Label(win, "Hero title", T(key + "hero"), x + 32, y + 56, 440, 100, 32, Color.white, true,
                TextAlignmentOptions.TopLeft);
            hero.enableAutoSizing = true;
            hero.fontSizeMin = 24;
            hero.fontSizeMax = 32;
            Label(win, "Hero text", T(key + "text"), x + 32, y + 158, 440, 30, 17, VaporText);
            Label(win, "Hero timer", T(key + "timer"), x + 32, y + 190, 440, 26, 16, ColorFrom(0xF2C14E), true);

            y += 262;
            Label(win, "Deals", T(key + "deals"), x, y, heroWidth, 28, 16, VaporText, true);
            y += 38;
            const float gap = 12;
            float tile = (heroWidth - gap * 3) / 4;
            for (int i = 0; i < 4; i++)
            {
                float tx = x + i * (tile + gap);
                Rule(win, "Game cover " + i, tx, y, tile, 130, ColorFrom(VaporCovers[i]));
                Circle(win, "Cover art " + i, tx + tile * .3f, y + 30, tile * .4f, Color.Lerp(ColorFrom(VaporCovers[i]), Color.white, .35f));
                Rule(win, "Game info " + i, tx, y + 130, tile, 70, VaporCard);
                var name = Label(win, "Game name " + i, T(key + "game." + i), tx + 10, y + 136, tile - 20, 28, 16, Color.white, true);
                name.overflowMode = TextOverflowModes.Ellipsis;
                Rule(win, "Discount " + i, tx + 10, y + 168, 58, 24, ColorFrom(0x4C8B2B));
                Label(win, "Discount text " + i, "-" + (80 - i * 15) + " %", tx + 10, y + 168, 58, 24, 15, ColorFrom(0xD4F5A8), true,
                    TextAlignmentOptions.Center);
            }

            DrawVaporLogin(win, site, width - 48 - 400, top + 100, 400);
        }

        private void DrawVaporLogin(RectTransform win, MailCaseSite site, float x, float y, float width)
        {
            const string key = "nb.m13.game.site.";
            bool failed = siteSignInFailed.Contains(site.Id);
            float height = failed ? 380 : 340;
            var card = Panel(win, "Vapor login", x, y, width, height, VaporCard).rectTransform;
            Label(card, "Login title", T(key + "login"), 28, 22, width - 56, 36, 22, Color.white, true);
            float fieldY = 74;
            if (failed)
            {
                Label(card, "Login error", T("nb.m09.login.error"), 28, fieldY, width - 56, 30, 17, ColorFrom(0xFF8A7A), true);
                fieldY += 40;
            }
            NotebookInput(card, "User field", 28, fieldY, width - 56, 50, "nb.m09.login.user", false, SubmitSiteSignIn);
            NotebookInput(card, "Password field", 28, fieldY + 64, width - 56, 50, "nb.m09.login.password", true, SubmitSiteSignIn);
            var submit = Panel(card, "Site sign in", 28, fieldY + 140, width - 56, 52, Color.white);
            FlatButton(submit, SubmitSiteSignIn, VaporCyan, ColorFrom(0x8BE0FA));
            Label(submit.rectTransform, "Caption", T(key + "button"), 0, 0, width - 56, 52, 19, VaporNight, true,
                TextAlignmentOptions.Center);
        }

        private static string HostOf(string url)
        {
            int start = url.IndexOf("://", StringComparison.Ordinal);
            start = start < 0 ? 0 : start + 3;
            int end = url.IndexOf('/', start);
            return end < 0 ? url.Substring(start) : url.Substring(start, end - start);
        }

        // Zvýrazní hlavnú doménu (posledné dve časti adresy) tučne, ako skutočné prehliadače.
        private static readonly Color NotSecureRed = ColorFrom(0xC5221F);

        private bool SiteInsecure => browserPage == BrowserPage.Fair && !S01Trusted;

        // Zatvorený zámok z plných tvarov (tenký znak Mark.Lock nebol na svetlom paneli vidieť).
        private void LockIcon(RectTransform parent, float x, float y, Color ink)
        {
            Rule(parent, "Lock shackle left", x + 3, y + 2, 2, 9, ink);
            Rule(parent, "Lock shackle right", x + 11, y + 2, 2, 9, ink);
            Rule(parent, "Lock shackle top", x + 3, y, 10, 2, ink);
            Rule(parent, "Lock body", x, y + 10, 16, 12, ink);
            Rule(parent, "Lock keyhole", x + 7, y + 14, 2, 4, Color.white);
        }

        // Varovanie „nie je zabezpečené“: červený kruh s výkričníkom.
        private void WarningIcon(RectTransform parent, float x, float y)
        {
            Circle(parent, "Warning", x, y, 20, NotSecureRed);
            Rule(parent, "Warning mark", x + 9, y + 4, 2, 8, Color.white);
            Rule(parent, "Warning dot", x + 9, y + 14, 2, 2, Color.white);
        }

        private static string AddressText(string url, bool insecure = false)
        {
            if (url.Length == 0) return "";
            string host = HostOf(url);
            int hostStart = url.IndexOf(host, StringComparison.Ordinal);
            string scheme = url.Substring(0, hostStart);
            if (insecure && scheme.StartsWith("https", StringComparison.Ordinal))
            {
                // Pri neplatnom certifikáte prehliadač prečiarkne https červenou.
                string rest = AddressText(url).Substring(("<noparse>" + scheme).Length);
                return "<color=#C5221F><s>https</s></color><noparse>" + scheme.Substring(5) + rest;
            }
            string path = url.Substring(hostStart + host.Length);
            string[] labels = host.Split('.');
            string domain = labels.Length >= 2 ? labels[labels.Length - 2] + "." + labels[labels.Length - 1] : host;
            string sub = host.Substring(0, host.Length - domain.Length);
            return "<noparse>" + scheme + sub + "</noparse><color=#1B2224><b><noparse>" + domain +
                   "</noparse></b></color><noparse>" + path + "</noparse>";
        }
    }
}
