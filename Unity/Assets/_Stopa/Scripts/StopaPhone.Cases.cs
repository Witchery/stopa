using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private static readonly string[] CaseIds = { "m09", "m10", "m11", "m12", "s01", "s02" };
        private static readonly uint[] CaseColors = { 0xFFA9BB, 0x98E7EA, 0xCEBAFF, 0xFFE0A0, 0x95ECD0, 0xF9B985 };
        private readonly Dictionary<string, ScenarioRun> cases = new Dictionary<string, ScenarioRun>();
        private readonly Dictionary<string, ScenarioDefinition> caseGraphs = new Dictionary<string, ScenarioDefinition>();
        private readonly Dictionary<string, ActionScenarioRun> actionCases = new Dictionary<string, ActionScenarioRun>();
        private readonly Dictionary<string, ActionScenarioDefinition> actionCaseDefs = new Dictionary<string, ActionScenarioDefinition>();
        private readonly HashSet<string> trustedCases = new HashSet<string>();
        private readonly HashSet<string> solvedCases = new HashSet<string>();
        private string activeCase;
        private Texture2D caseAtlas;
        private Texture2D privacyAtlas;
        private bool caseMixReady;
        private readonly System.Random caseRandom = new System.Random();
        private bool rulesSeen;
        private bool showRules;
        private readonly HashSet<string> newMessages = new HashSet<string>();
        private AudioSource voiceSource;
        private AudioClip[] voiceClips;
        private TextMeshProUGUI voiceCaption;
        private TextMeshProUGUI voiceButtonText;
        private RectTransform voicePlayhead;
        private bool voiceWantsToPlay;
        private bool voicePaused;
        private bool captionsOn = true;
        private int voicePart;
        private bool TrustedCase => trustedCases.Contains(activeCase);

        private bool HasCaseRun(string id) => id == "m11" ? cases.ContainsKey(id) : actionCases.ContainsKey(id);

        private bool IsCaseCompleted(string id) => id == "m11"
            ? cases.TryGetValue(id, out var legacy) && legacy.Current.Ending != null
            : actionCases.TryGetValue(id, out var action) && action.Completed;

        private void OpenCase(string id)
        {
            activeCase = id;
            if (!HasCaseRun(id)) RestartCase();
            else Show(Page.Case);
        }

        private void EnsureCaseMix()
        {
            if (caseMixReady) return;
            var ids = Array.FindAll(CaseIds, id => id != "m11");
            for (int i = ids.Length - 1; i > 0; i--)
            {
                int swap = caseRandom.Next(i + 1);
                (ids[i], ids[swap]) = (ids[swap], ids[i]);
            }
            for (int i = 0; i < ids.Length; i++)
            {
                if (i < ids.Length / 2) trustedCases.Add(ids[i]);
            }
            caseMixReady = true;
        }

        // M09 sa hrá v Pošte a Prehliadači notebooku; v Prípadoch je až po skončení, s debriefom (R49).
        // M09 a S01 sa hrajú v Pošte a Prehliadači notebooku; v Prípadoch sa ukážu až s debriefom.
        private bool ShownInCases(string id) => (id != NotebookCase && id != FairCase) || IsCaseCompleted(id);

        private void RestartCase()
        {
            if (!caseMixReady)
                EnsureCaseMix();
            else if (HasCaseRun(activeCase))
            {
                if (activeCase == "m11") nikoLeaks.Clear();
                else
                {
                    if (caseRandom.Next(2) == 0) trustedCases.Add(activeCase); else trustedCases.Remove(activeCase);
                    newMessages.Add(activeCase);
                }
            }

            if (activeCase == "m11")
                cases[activeCase] = new ScenarioRun(CaseGraph(activeCase));
            else
                actionCases[activeCase] = new ActionScenarioRun(ActionCaseDef(activeCase), TrustedCase);

            SaveProgress();
            Show(Page.Case);
        }

        private ScenarioDefinition CaseGraph(string id)
        {
            if (!caseGraphs.TryGetValue(id, out var graph))
            {
                graph = ScenarioDefinition.Parse(Resources.Load<TextAsset>("StopaCases/" + id).text);
                caseGraphs.Add(id, graph);
            }
            return graph;
        }

        private ActionScenarioDefinition ActionCaseDef(string id)
        {
            if (!actionCaseDefs.TryGetValue(id, out var def))
            {
                def = ActionScenarioDefinition.Parse(Resources.Load<TextAsset>("StopaCases/" + id).text);
                actionCaseDefs.Add(id, def);
            }
            return def;
        }

        private Color CaseTint(string id) => id == MailCase ? ColorFrom(0x7FD6D0) : ColorFrom(CaseColors[Array.IndexOf(CaseIds, id)]);

        // M13 nie je v CaseIds (umenie, mix variantov, odznak); v Prípadoch sa ukáže až po rozhodnutí o všetkých e-mailoch.
        private bool MailCaseShown => laptopMode && M13 != null && M13.Completed;

        private bool CaseSolved(string id) => id == MailCase
            ? M13?.Evaluation != null && M13.Evaluation.Score == 100
            : solvedCases.Contains(id);

        private string CaseText(string key) => T(activeCase + "." + key);

        private void CaseArt(RectTransform parent, string id, float x, float y, float width, float height)
        {
            if (id == MailCase)
            {
                Panel(parent, "Case color", x, y, width, height, ColorFrom(0x1F4A50));
                float icon = Mathf.Min(width, height) * .5f;
                DrawPilotArt(parent, "ui_nb_mail", x + (width - icon) / 2, y + height * .12f, icon);
                return;
            }
            int index = Array.IndexOf(CaseIds, id);
            bool privacy = index >= 4;
            if (privacy && privacyAtlas == null) privacyAtlas = Resources.Load<Texture2D>("StopaCases/privacy-art");
            if (!privacy && caseAtlas == null) caseAtlas = Resources.Load<Texture2D>("StopaCases/case-art");
            Texture2D atlas = privacy ? privacyAtlas : caseAtlas;
            if (atlas == null)
            {
                Panel(parent, "Case color", x, y, width, height, Glass);
                Glyph(parent, privacy && index == 4 ? Mark.Shield : Mark.Search,
                    x + width * .42f, y + height * .32f, height * .36f, CaseTint(id));
                return;
            }

            var raw = Box(parent, "Case art", x, y, width, height).gameObject.AddComponent<RawImage>();
            raw.texture = atlas;
            raw.raycastTarget = false;
            float tileHeight = privacy ? 1f : .5f;
            float tileAspect = .5f * atlas.width / (tileHeight * atlas.height);
            float screenAspect = width / height;
            float u = Mathf.Min(1, screenAspect / tileAspect) * 0.49f;
            float v = Mathf.Min(1, tileAspect / screenAspect) * tileHeight * .98f;
            float centerY = privacy ? .5f : (1 - index / 2) * .5f + .25f;
            raw.uvRect = new Rect(index % 2 * .5f + .25f - u / 2, centerY - v / 2, u, v);
        }

        private void CaseFrame(string title, string subtitle, Action back)
        {
            if (laptopMode) Fill(pageRoot, "Casebook surface", Night);
            if (!LightTheme) Wash(pageRoot, "Casebook lighting", new Color(.21f, .43f, .42f, .18f), Color.clear);
            int y = laptopMode ? 22 : 124;
            ButtonAt(pageRoot, "ui.back", 56, y + 6, 166, laptopMode ? 74 : 112, back, fontSize: laptopMode ? 27 : 36);
            int titleWidth = laptopMode ? 1200 : 680;
            var heading = Label(pageRoot, "Casebook title", title, 248, y, titleWidth, laptopMode ? 53 : 79,
                laptopMode ? 45 : 65, Cream, true);
            heading.enableAutoSizing = true;
            heading.fontSizeMin = laptopMode ? 34 : 43;
            heading.fontSizeMax = laptopMode ? 45 : 65;
            Label(pageRoot, "Casebook subtitle", subtitle, 251, y + (laptopMode ? 51 : 75), titleWidth, 38,
                laptopMode ? 23 : 30, Mist, true);
            Rule(pageRoot, "Casebook rule", 60, y + (laptopMode ? 96 : 138), laptopMode ? 1520 : 872, 2, Seam);
        }

        private void DrawCases()
        {
            var shownCases = Array.FindAll(CaseIds, ShownInCases);
            if (MailCaseShown)
            {
                Array.Resize(ref shownCases, shownCases.Length + 1);
                shownCases[shownCases.Length - 1] = MailCase;
            }
            int solvedShown = Array.FindAll(shownCases, CaseSolved).Length;
            CaseFrame(T("cases.title"), string.Format(T("cases.progress"), solvedShown, shownCases.Length), () => Show(Page.Home));
            if (!rulesSeen || showRules)
            {
                int y = laptopMode ? 185 : 328;
                int width = laptopMode ? 1250 : 872;
                var card = FramedSurface(pageRoot, "Case rules", 60, y, width, laptopMode ? 554 : 760, Glass, Seam);
                Glyph(card, Mark.Search, 28, 29, 49, Mint);
                Label(card, "Rules title", T("cases.rulesTitle"), 103, 23, width - 135, 67, 45, Cream, true);
                Label(card, "Rules", T("cases.rules"), 36, 119, width - 72, laptopMode ? 305 : 464,
                    laptopMode ? 40 : 49, Cream);
                ButtonAt(card, "cases.rulesOk", 36, laptopMode ? 429 : 601, width - 72, 105, () =>
                {
                    rulesSeen = true;
                    showRules = false;
                    SaveProgress();
                    Show(Page.Cases);
                }, true);
                return;
            }
            ButtonAt(pageRoot, "cases.rulesHelp", laptopMode ? 1474 : 832, laptopMode ? 25 : 133, 98,
                laptopMode ? 70 : 88, () => { showRules = true; Show(Page.Cases); });
            // Pri siedmich kartách (M13) sa na notebooku kreslia tri stĺpce, aby sa karty nezrazili s tlačidlami dole.
            int columns = laptopMode && shownCases.Length > 6 ? 3 : 2;
            for (int i = 0; i < shownCases.Length; i++)
            {
                string id = shownCases[i];
                int w = laptopMode ? (columns == 3 ? 492 : 744) : 425;
                int x = 60 + (i % columns) * (laptopMode ? w + 21 : 447);
                int y = (laptopMode ? 146 : 300) + (i / columns) * (laptopMode ? 199 : 387);
                int h = laptopMode ? 182 : 359;
                var card = Panel(pageRoot, "case." + id, x, y, w, h, Color.white);
                DarkButton(card, () => OpenCase(id));
                RectTransform face = card.rectTransform;
                var crop = Box(face, "Artwork crop", 8, 8, w - 16, h - 16);
                crop.gameObject.AddComponent<RectMask2D>();
                CaseArt(crop, id, 0, 0, w - 16, h - 16);
                Panel(face, "Title scrim", 12, h - 115, w - 24, 104, new Color(.022f, .059f, .073f, .96f));
                Panel(face, "Section accent", 36, h - 101, 6, 72, CaseTint(id));
                var name = Label(face, "Case name", T(id + ".title"), 60, h - 108, w - 88, 62,
                    laptopMode ? 39 : 38, Color.white, true);
                name.enableAutoSizing = true;
                name.fontSizeMin = laptopMode ? 31 : 29;
                name.fontSizeMax = laptopMode ? 39 : 38;
                Label(face, "Case type", T(id + ".tag"), 62, h - 48, w - 146, 34, laptopMode ? 24 : 30, CaseTint(id), true);
                bool solved = CaseSolved(id);
                bool attempted = IsCaseCompleted(id);
                Panel(face, "Case state badge", w - 84, 20, 64, 54, ColorFrom(solved ? 0x17493Fu : 0x122429u));
                Glyph(face, solved ? Mark.Check : attempted ? Mark.Replay : Mark.Arrow, w - 70, 29, 36,
                    solved ? ColorFrom(0x9FE5D4) : CaseTint(id));
            }

            int footer = laptopMode ? 759 : 1502;
            int footerHeight = laptopMode ? 102 : 112;
            ButtonAt(pageRoot, "report.title", 60, footer, laptopMode ? 484 : 872, footerHeight,
                () => OpenReport(Page.Cases), true, fontSize: laptopMode ? 38 : 45);
            int toolsY = footer + (laptopMode ? 0 : 128);
            int toolWidth = laptopMode ? 484 : 422;
#if (UNITY_WEBGL || UNITY_ANDROID) && !UNITY_EDITOR
            ButtonAt(pageRoot, ScanTitleKey, laptopMode ? 570 : 60, toolsY, toolWidth, footerHeight,
                () => Show(Page.BrowserScan), fontSize: 35);
#endif
            ButtonAt(pageRoot, "server.title", laptopMode ? 1080 : 510, toolsY, toolWidth, footerHeight,
                () => Show(Page.ServerDemo), fontSize: 35);
        }

        private void DrawCase()
        {
            CaseFrame(CaseText("title"), CaseText("tag"), () => Show(Page.Cases));
            if (activeCase == MailCase)
            {
                DrawMailCaseSummary();
                return;
            }
            var tint = CaseTint(activeCase);
            int y = laptopMode ? 151 : 315;
            int bannerHeight = laptopMode ? 410 : 405;
            CaseArt(pageRoot, activeCase, 60, y, 872, bannerHeight);
            Rule(pageRoot, "Case banner edge", 60, y + bannerHeight, 872, 4, tint);

            int x = laptopMode ? 966 : 60;
            int w = laptopMode ? 600 : 872;
            int contentY = laptopMode ? 151 : 764;
            int actionY = laptopMode ? 532 : 1284;
            int actionHeight = laptopMode ? 102 : 134;
            int gap = laptopMode ? 13 : 17;

            if (activeCase == "m11")
            {
                DrawNikoChat(cases[activeCase], x, w, contentY, actionY, actionHeight, gap);
                return;
            }

            var actionRun = actionCases[activeCase];
            if (actionRun.Completed)
            {
                DrawActionCaseDebrief(actionRun);
                return;
            }

            var actions = new List<string>();
            if (activeCase == "m09")
            {
                bool opened = actionRun.HasAction("open_link");
                bool inspected = actionRun.HasAction("inspect_domain");
                if (opened)
                {
                    DrawFakeSignIn(x, w, contentY, inspected);
                    if (!inspected) actions.Add("inspect_domain");
                    actions.Add("sign_in");
                    actions.Add("close_page");
                    actions.Add("report_invite");
                }
                else
                {
                    DrawCaseCard(x, w, contentY, CaseText("tag"), CaseText("intro"), tint);
                    actions.Add("open_link");
                    actions.Add("close_page");
                    actions.Add("report_invite");
                }
            }
            else if (activeCase == "m10")
            {
                bool checkedOld = actionRun.HasAction("contact_original");
                if (checkedOld)
                    DrawCaseCard(x, w, contentY, CaseText("clue"), CaseText(TrustedCase ? "confirmed" : "detail"), tint);
                else
                    DrawVoicePlayer(x, w, contentY);

                if (!checkedOld) actions.Add("contact_original");
                actions.Add("save_number");
                actions.Add("block_number");
                actions.Add("ignore");
            }
            else if (activeCase == "m12")
            {
                bool checkedSchool = actionRun.HasAction("check_school");
                DrawCaseCard(x, w, contentY,
                    CaseText(checkedSchool ? "clue" : "tag"),
                    CaseText(checkedSchool ? (TrustedCase ? "confirmed" : "detail") : "intro"), tint);
                if (!checkedSchool) actions.Add("check_school");
                actions.Add("share_class");
                actions.Add("mark_ai");
                actions.Add("ignore");
            }
            else if (activeCase == "s01")
            {
                bool checkedContext = actionRun.HasAction("check_context");
                DrawPrivacyEvidence(x, w, contentY, checkedContext, tint);
                if (!checkedContext) actions.Add("check_context");
                actions.Add("allow_once");
                actions.Add("deny");
            }
            else
            {
                bool inspected = actionRun.HasAction("inspect_exif");
                DrawPrivacyEvidence(x, w, contentY, inspected, tint);
                if (!inspected) actions.Add("inspect_exif");
                actions.Add("send_original");
                actions.Add("send_without_gps");
                actions.Add("dont_send");
            }

            if (newMessages.Contains(activeCase))
            {
                var hint = FramedSurface(pageRoot, "New message note", x, actionY - (laptopMode ? 54 : 68), w,
                    laptopMode ? 48 : 60, Night, Seam);
                Label(hint, "Mission", T("cases.newMessage"), 13, 1, w - 26, laptopMode ? 46 : 58,
                    laptopMode ? 24 : 30, Mint, true);
            }

            int count = actions.Count;
            int btnH = count >= 4 ? (laptopMode ? 76 : 98) : (laptopMode ? 96 : 124);
            int btnGap = count >= 4 ? (laptopMode ? 10 : 12) : (laptopMode ? 13 : 16);
            int startY = count >= 4 ? (laptopMode ? 516 : 1264) : actionY;

            for (int i = 0; i < count; i++)
            {
                string actionId = actions[i];
                if (!actionRun.Definition.TryGetAction(actionId, out var def)) continue;
                ButtonAt(pageRoot, def.LabelKey, x, startY + i * (btnH + btnGap), w, btnH,
                    () => PerformActionCase(actionId), false, fontSize: count >= 4 ? (laptopMode ? 28 : 35) : (laptopMode ? 32 : 40));
            }
        }

        private void DrawCaseCard(int x, int w, int y, string heading, string body, Color tint)
        {
            FramedSurface(pageRoot, "Case card", x, y, w, laptopMode ? 342 : 445, Glass, Seam);
            Label(pageRoot, "Card sender", heading, x + 36, y + 24, w - 72, 58, 34, Accented(tint), true);
            Label(pageRoot, "Card body", body, x + 36, y + 90, w - 72, laptopMode ? 220 : 300,
                laptopMode ? 36 : 46, Cream, true);
        }

        private void PerformActionCase(string actionId)
        {
            if (ApplyCaseAction(activeCase, actionId,
                    ev => ShowToast(string.IsNullOrEmpty(ev.App) ? "cases.title" : ev.App, ev.TextKey, null)))
                Show(Page.Case);
        }

        // Zapíše akciu prípadu, doručí okamžité notifikácie a pri konci scenára vyhodnotí bodovanie z JSON.
        private bool ApplyCaseAction(string caseId, string actionId, Action<FiredEvent> notify)
        {
            if (!actionCases.TryGetValue(caseId, out var actionRun) || actionRun.Completed) return false;
            bool trusted = trustedCases.Contains(caseId);
            if (!actionRun.RecordAction(actionId, trusted, out var def, out var immediate)) return false;
            newMessages.Remove(caseId);

            if (immediate != null)
            {
                for (int i = 0; i < immediate.Count; i++)
                {
                    var ev = immediate[i];
                    if (ev.Kind == "notification") notify(ev);
                }
            }

            if (def.EndsScenario)
            {
                var eval = actionRun.Complete(trusted);
                if (!string.IsNullOrEmpty(def.Leak) && !trusted)
                    leaks.Add(def.Leak);
                if (eval.Score == 100) solvedCases.Add(caseId);
                RecordScore(eval.Indicator, eval.Score, eval.EvidenceKey);
            }

            SaveProgress();
            return true;
        }

        private void DrawActionCaseDebrief(ActionScenarioRun actionRun)
        {
            ActionEvaluation eval = actionRun.Evaluation;
            bool compromised = eval.Score == 0;
            int x = laptopMode ? 966 : 60;
            int w = laptopMode ? 600 : 872;
            int listY = laptopMode ? 151 : 748;
            int listH = laptopMode ? 548 : 740;

            var list = Scroll(pageRoot, x, listY, w, listH);

            var scoreRow = Row(list, 106);
            var badge = FramedSurface(scoreRow, "Case debrief score", 0, 0, w - 16, 94,
                compromised ? Backdrop(ColorFrom(0x3A2D32)) : Glass,
                compromised ? Warning : Seam);
            Label(badge, "Indicator label",
                string.Format(T("debrief.indicator"), eval.Indicator, eval.Points, eval.MaxPoints, eval.Score),
                24, 10, w - 64, 74, laptopMode ? 28 : 34, compromised ? Accented(ColorFrom(0xFFC3A8)) : Mint, true);

            DrawDebriefCard(list, w - 16, "debrief.heading.did", T(eval.Debrief.DidKey), Amber);
            DrawDebriefCard(list, w - 16, "debrief.heading.caused", T(eval.Debrief.CausedKey),
                compromised ? Accented(ColorFrom(0xFFC3A8)) : Cream);
            DrawDebriefCard(list, w - 16, "debrief.heading.protect", T(eval.Debrief.ProtectKey), Mint);

            string summary = FormatRecordedActions(actionRun);
            if (!string.IsNullOrEmpty(summary))
                DrawDebriefCard(list, w - 16, "debrief.heading.actions", summary, Mist);

            int btnY = laptopMode ? 720 : 1514;
            int btnH = laptopMode ? 76 : 102;
            int btnGap = laptopMode ? 12 : 16;
            ButtonAt(pageRoot, "cases.all", x, btnY, w, btnH, () => Show(Page.Cases), true, fontSize: laptopMode ? 32 : 38);
            if (activeCase != NotebookCase && activeCase != FairCase)
                ButtonAt(pageRoot, "cases.recheck", x, btnY + btnH + btnGap, w, btnH, RestartCase, fontSize: laptopMode ? 32 : 38);
        }

        private void DrawPrivacyEvidence(int x, int w, int y, bool inspected, Color tint)
        {
            bool permissions = activeCase == "s01";
            tint = Accented(tint);
            FramedSurface(pageRoot, "Privacy evidence", x, y, w, laptopMode ? 342 : 445, Glass, Seam);
            Glyph(pageRoot, permissions ? Mark.Shield : Mark.Search, x + 26, y + 20, 49, tint);
            Label(pageRoot, "Privacy request heading", CaseText(permissions ? "app" : "file"), x + 93, y + 14,
                w - 120, 62, laptopMode ? 35 : 44, Cream, true);
            Rule(pageRoot, "Evidence line", x + 30, y + 87, w - 60, 2, Seam);

            if (permissions)
            {
                Label(pageRoot, "Requested access", CaseText(TrustedCase ? "camera" : "contacts"),
                    x + 33, y + 99, w - 66, 77, laptopMode ? 46 : 58, tint, true);
                var context = Label(pageRoot, "Request context", CaseText(inspected ? "taskLabel" : "intro"),
                    x + 33, y + 181, w - 66, inspected ? 65 : laptopMode ? 127 : 155,
                    laptopMode ? 28 : 36, Mist);
                context.enableAutoSizing = true;
                context.fontSizeMin = laptopMode ? 22 : 29;
                context.fontSizeMax = laptopMode ? 28 : 36;
                if (inspected)
                    Label(pageRoot, "App feature", CaseText(TrustedCase ? "scan" : "schedule"), x + 33, y + 254,
                        w - 66, 74, laptopMode ? 35 : 51, Cream, true);
            }
            else if (inspected)
            {
                Label(pageRoot, "GPS field", CaseText("location"), x + 33, y + 99, w - 66, 51, 35, Mist);
                Label(pageRoot, "GPS value", TrustedCase ? CaseText("none") : "48.0000° N · 19.0000° E",
                    x + 33, y + 159, w - 66, 72, laptopMode ? 39 : 52, tint, true);
                Label(pageRoot, "Capture time", CaseText("time") + " · 18:42", x + 33, y + 247, w - 66, 68, 32, Mist);
            }
            else
                Label(pageRoot, "Photo context", CaseText("intro"), x + 33, y + 104, w - 66,
                    laptopMode ? 196 : 248, laptopMode ? 43 : 54, Cream, true);
        }

        private void DrawFakeSignIn(int x, int w, int y, bool inspected)
        {
            FramedSurface(pageRoot, "Simulated browser", x, y, w, laptopMode ? 331 : 466, Glass, Seam);
            Panel(pageRoot, "Address strip", x + 20, y + 19, w - 40, 72, ColorFrom(0x233F45));
            Label(pageRoot, "Gallery host", TrustedCase ? "foto.klub.stopa.example" : "foto.klub-stopa.example",
                x + 43, y + 24, w - 86, 62, 33, Cream, true);
            Label(pageRoot, "Fake sign-in", T("cases.signin"), x + 38, y + 112, w - 76, 80, 52, Color.white, true);
            Panel(pageRoot, "Read-only demo account", x + 36, y + 212, w - 72, 64, ColorFrom(0x263E45));
            Label(pageRoot, "Demo account", "● ● ● ●", x + 61, y + 214, w - 122, 60, 35, Mist);
            if (!inspected) return;
            int clueY = laptopMode ? 567 : y + 302;
            int clueX = laptopMode ? 60 : x + 36;
            int clueW = laptopMode ? 872 : w - 72;
            Panel(pageRoot, "Magnified clue", clueX, clueY, clueW, laptopMode ? 151 : 130, ColorFrom(0x26464B));
            Label(pageRoot, "Authentic host clue", CaseText("detail"), clueX + 24, clueY + 9,
                clueW - 48, laptopMode ? 132 : 112, laptopMode ? 36 : 42, Color.white, true);
            AnimateScanTrace(pageRoot, y + 97, x + 24, w - 48);
        }

        private void ChooseCase(string choice)
        {
            ScenarioRun active = cases[activeCase];
            active.Current.Leaks.TryGetValue(choice, out string leak);
            if (!active.Choose(choice)) return;
            newMessages.Remove(activeCase);
            if (leak != null && Array.IndexOf(NikoFields, leak) >= 0)
            {
                nikoLeaks.Add(leak);
                leaks.Add(leak);
            }
            if (active.Current.Ending != null && activeCase == "m11")
            {
                RecordScore("3.1", NikoPrivacyScore,
                    nikoLeaks.Count == 0 ? "index.evidence.3_1.clean" : "index.evidence.3_1.leaked");
                bool verified = active.HasVisited("check");
                RecordScore("5.1", verified ? 100 : 0,
                    verified ? "index.evidence.5_1.verified" : "index.evidence.5_1.unverified");
                if (nikoLeaks.Count == 0) solvedCases.Add(activeCase);
            }
            SaveProgress();
            Show(Page.Case);
        }

        private void DrawVoicePlayer(int x, int w, int y)
        {
            FramedSurface(pageRoot, "Voice card", x, y, w, laptopMode ? 343 : 471, Glass, Seam);
            Label(pageRoot, "Voice sender", CaseText("intro"), x + 31, y + 12, w - 62, 63, 32, Accented(CaseTint(activeCase)), true);
            float barWidth = (w - 72) / 30f;
            for (int i = 0; i < 30; i++)
            {
                int h = 16 + (i * 13 + i * i * 7) % 70;
                Panel(pageRoot, "Audio waveform", x + 36 + i * barWidth, y + 120 - h / 2, barWidth * 0.56f, h, ColorFrom(0x84CED2));
            }
            voicePlayhead = Panel(pageRoot, "Playback cursor", x + 36, y + 77, 5, 87, Cream).rectTransform;
            var play = ButtonAt(pageRoot, "cases.play", x + 30, y + 172, w * .51f, 74, ToggleVoice, true, fontSize: 33);
            voiceButtonText = play.GetComponentInChildren<TextMeshProUGUI>();
            ButtonAt(pageRoot, "cases.captions", x + w * .56f, y + 172, w * .39f, 74, () =>
            {
                captionsOn = !captionsOn;
                voiceCaption.enabled = captionsOn;
            }, fontSize: 30);
            voiceCaption = Label(pageRoot, "Voice captions", T("cases.listen"), x + 34, y + 253, w - 68,
                laptopMode ? 62 : 148, laptopMode ? 28 : 39, Cream, alignment: TextAlignmentOptions.Center);
            voiceCaption.enabled = captionsOn;
        }

        private void ToggleVoice()
        {
            if (activeCase == "m10" && actionCases.TryGetValue("m10", out var m10Run) && !m10Run.Completed)
                m10Run.RecordAction("play_voice", TrustedCase, out _, out _);

            if (voiceSource == null)
            {
                voiceSource = gameObject.AddComponent<AudioSource>();
                voiceSource.playOnAwake = false;
            }
            if (voiceWantsToPlay)
            {
                voiceWantsToPlay = false;
                voiceSource.Pause();
                voicePaused = true;
                voiceButtonText.text = T("cases.play");
                return;
            }
            if (voiceClips == null)
            {
                voiceClips = new AudioClip[3];
                string language = inEnglish ? "en" : "sk";
                for (int i = 0; i < voiceClips.Length; i++)
                    voiceClips[i] = Resources.Load<AudioClip>("StopaCases/voice-" + language + "-" + i);
                if (Array.Exists(voiceClips, clip => clip == null))
                {
                    voiceClips = null;
                    voiceCaption.enabled = true;
                    voiceCaption.text = T("cases.voice.missing");
                    return;
                }
            }
            voiceWantsToPlay = true;
            voiceButtonText.text = T("cases.pause");
            if (voicePaused) voiceSource.UnPause();
            else PlayVoicePart(0);
            voicePaused = false;
        }

        private void PlayVoicePart(int part)
        {
            voicePart = part;
            voiceSource.mute = !soundEnabled;
            voiceSource.clip = voiceClips[part];
            voiceCaption.text = T("cases.voice." + part);
            voiceSource.Play();
        }

        private void UpdateVoice()
        {
            if (!voiceWantsToPlay) return;
            bool hidden = MenuOpen || (laptopMode && laptopWindow != null && !laptopWindow.gameObject.activeInHierarchy);
            if (hidden)
            {
                if (voiceSource.isPlaying)
                {
                    voiceSource.Pause();
                    voicePaused = true;
                }
                return;
            }
            if (voicePaused)
            {
                voiceSource.UnPause();
                voicePaused = false;
            }
            voiceSource.mute = !soundEnabled;
            var cursor = voicePlayhead.anchoredPosition;
            float width = laptopMode ? 600 : 872;
            float x = laptopMode ? 966 : 60;
            cursor.x = x + 36 + ((voicePart + voiceSource.time / voiceSource.clip.length) / voiceClips.Length) * (width - 72);
            voicePlayhead.anchoredPosition = cursor;
            if (voiceSource.isPlaying) return;
            if (voicePart + 1 < voiceClips.Length) PlayVoicePart(voicePart + 1);
            else
            {
                voiceWantsToPlay = false;
                voiceButtonText.text = T("cases.play");
            }
        }

        private void StopVoice()
        {
            if (voiceSource != null) voiceSource.Stop();
            voiceClips = null;
            voiceWantsToPlay = false;
            voicePaused = false;
        }
    }
}
