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
        private readonly HashSet<string> trustedCases = new HashSet<string>();
        private readonly HashSet<string> evidenceFirst = new HashSet<string>();
        private readonly HashSet<string> solvedCases = new HashSet<string>();
        private string activeCase;
        private Texture2D caseAtlas;
        private Texture2D privacyAtlas;
        private bool caseMixReady;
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

        private void OpenCase(string id)
        {
            activeCase = id;
            if (!cases.ContainsKey(id)) RestartCase();
            else Show(Page.Case);
        }

        private void RestartCase()
        {
            if (!caseMixReady)
            {
                var ids = (string[])CaseIds.Clone();
                var random = new System.Random();
                for (int i = ids.Length - 1; i > 0; i--)
                {
                    int swap = random.Next(i + 1);
                    (ids[i], ids[swap]) = (ids[swap], ids[i]);
                }
                for (int i = 0; i < ids.Length; i++)
                {
                    if (i < ids.Length / 2) trustedCases.Add(ids[i]);
                    if (i % 2 == 0) evidenceFirst.Add(ids[i]);
                }
                caseMixReady = true;
            }
            else if (cases.ContainsKey(activeCase))
            {
                if (!trustedCases.Remove(activeCase)) trustedCases.Add(activeCase);
                if (!evidenceFirst.Remove(activeCase)) evidenceFirst.Add(activeCase);
            }
            cases[activeCase] = new ScenarioRun(CaseGraph(activeCase));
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

        private Color CaseTint(string id) => ColorFrom(CaseColors[Array.IndexOf(CaseIds, id)]);

        private string CaseText(string key) => T(activeCase + "." + key);

        private void CaseArt(RectTransform parent, string id, float x, float y, float width, float height)
        {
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
            Wash(pageRoot, "Casebook lighting", new Color(.21f, .43f, .42f, .18f), Color.clear);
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
            CaseFrame(T("cases.title"), string.Format(T("cases.progress"), solvedCases.Count, CaseIds.Length), () => Show(Page.Home));
            for (int i = 0; i < CaseIds.Length; i++)
            {
                string id = CaseIds[i];
                int x = 60 + (i % 2) * (laptopMode ? 765 : 447);
                int y = (laptopMode ? 146 : 300) + (i / 2) * (laptopMode ? 199 : 387);
                int w = laptopMode ? 744 : 425;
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
                bool solved = solvedCases.Contains(id);
                bool attempted = cases.TryGetValue(id, out var runForCase) && runForCase.Current.Ending != null;
                Panel(face, "Case state badge", w - 84, 20, 64, 54, ColorFrom(solved ? 0x17493Fu : 0x122429u));
                Glyph(face, solved ? Mark.Check : attempted ? Mark.Replay : Mark.Arrow, w - 70, 29, 36,
                    solved ? Mint : CaseTint(id));
            }

            int footer = laptopMode ? 759 : 1502;
            int footerHeight = laptopMode ? 102 : 112;
            ButtonAt(pageRoot, "report.title", 60, footer, laptopMode ? 484 : 872, footerHeight,
                () => Show(Page.Report), true, fontSize: laptopMode ? 38 : 45);
            int toolsY = footer + (laptopMode ? 0 : 128);
            int toolWidth = laptopMode ? 484 : 422;
            ButtonAt(pageRoot, ScanTitleKey, laptopMode ? 570 : 60, toolsY, toolWidth, footerHeight,
                () => Show(Page.BrowserScan), fontSize: 35);
            ButtonAt(pageRoot, "server.title", laptopMode ? 1080 : 510, toolsY, toolWidth, footerHeight,
                () => Show(Page.ServerDemo), fontSize: 35);
        }

        private void DrawCase()
        {
            var runForCase = cases[activeCase];
            var node = runForCase.Current;
            CaseFrame(CaseText("title"), CaseText("tag"), () => Show(Page.Cases));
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
            if (node.Ending != null)
            {
                DrawCaseResult(runForCase, x, w, contentY, actionY, actionHeight, gap);
                return;
            }

            bool reasoning = node.View.StartsWith("reason_", StringComparison.Ordinal);
            if (reasoning)
                DrawDecisionProof(x, w, contentY, node.View == "reason_accept", tint);
            else if (activeCase == "m09" && node.View is "preview" or "clue")
                DrawFakeSignIn(x, w, contentY, node.View == "clue");
            else if (node.View == "voice")
                DrawVoicePlayer(x, w, contentY);
            else if (activeCase == "m11")
                DrawBotChat(x, w, contentY, node.View == "clue");
            else if (activeCase is "s01" or "s02")
                DrawPrivacyEvidence(x, w, contentY, node.View == "clue", tint);
            else
            {
                bool clue = node.View == "clue";
                FramedSurface(pageRoot, "Evidence card", x, contentY, w, laptopMode ? 329 : 395, Glass, Seam);
                Label(pageRoot, "Evidence sender", CaseText(clue ? "clue" : "tag"), x + 36, contentY + 27, w - 72, 58, 34, tint, true);
                Label(pageRoot, "Evidence message", CaseText(clue ? TrustedCase ? "confirmed" : "detail" : "intro"),
                    x + 36, contentY + 91, w - 72, laptopMode ? 204 : 253, laptopMode ? 39 : 51, Cream, true);
            }

            if (reasoning)
            {
                bool first = evidenceFirst.Contains(activeCase);
                AddCaseChoice(first ? "reasonstrong" : "reasonweak", 0);
                AddCaseChoice(first ? "reasonweak" : "reasonstrong", 1);
                AddCaseChoice("review", 2);
            }
            else
            {
                int i = 0;
                foreach (string choice in node.Choices.Keys) AddCaseChoice(choice, i++);
            }

            void AddCaseChoice(string choice, int index)
            {
                string key = choice == "review" ? "cases.review" : activeCase + "." + choice;
                bool proof = choice is "reasonstrong" or "reasonweak";
                var button = ButtonAt(pageRoot, key, x, actionY + index * (actionHeight + gap), w, actionHeight,
                    () => ChooseCase(choice), false, literal: proof, fontSize: laptopMode ? 33 : 42);
                if (proof)
                {
                    bool confirm = TrustedCase == (choice == "reasonstrong");
                    button.GetComponentInChildren<TextMeshProUGUI>().text = CaseText(confirm ? "proofconfirm" : "proofdeny");
                }
            }
        }

        private void DrawPrivacyEvidence(int x, int w, int y, bool inspected, Color tint)
        {
            bool permissions = activeCase == "s01";
            FramedSurface(pageRoot, "Privacy evidence", x, y, w, laptopMode ? 342 : 445, Glass, Seam);
            Glyph(pageRoot, permissions ? Mark.Shield : Mark.Search, x + 26, y + 20, 49, tint);
            Label(pageRoot, "Privacy request heading", CaseText(permissions ? "prompt" : "file"), x + 93, y + 14,
                w - 120, 62, laptopMode ? 35 : 44, Cream, true);
            Rule(pageRoot, "Evidence line", x + 30, y + 87, w - 60, 2, Seam);

            if (permissions)
            {
                Label(pageRoot, "Requested access", CaseText(TrustedCase ? "camera" : "contacts"),
                    x + 33, y + 99, w - 66, 77, laptopMode ? 46 : 58, tint, true);
                Label(pageRoot, "Request context", CaseText(inspected ? "taskLabel" : "intro"),
                    x + 33, y + 188, w - 66, laptopMode ? 68 : 126, laptopMode ? 33 : 42, Mist);
                if (inspected)
                    Label(pageRoot, "App feature", CaseText(TrustedCase ? "scan" : "schedule"), x + 33, y + 254,
                        w - 66, 74, laptopMode ? 35 : 51, Cream, true);
                else
                    Label(pageRoot, "Simulation label", CaseText("preview"), x + 33, y + (laptopMode ? 270 : 330),
                        w - 66, 55, 30, tint, true);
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

        private void DrawDecisionProof(int x, int w, int y, bool accept, Color tint)
        {
            FramedSurface(pageRoot, "Decision card", x, y, w, laptopMode ? 342 : 404, Glass, Seam);
            Glyph(pageRoot, Mark.Search, x + 31, y + 28, 52, tint);
            Label(pageRoot, "Proof title", T("cases.verdictTitle"), x + 102, y + 21, w - 134,
                72, laptopMode ? 45 : 55, Cream, true);
            Label(pageRoot, "Proof question", T("cases.verdict"), x + 37, y + 110, w - 74,
                laptopMode ? 98 : 117, laptopMode ? 34 : 43, Cream);
            Rule(pageRoot, "Decision divider", x + 34, y + 218, w - 68, 2, Seam);
            Label(pageRoot, "Selected decision", T("cases.decided") + " · " + CaseText(accept ? "trust" : "report"),
                x + 37, y + 235, w - 74, laptopMode ? 81 : 139, laptopMode ? 29 : 38, tint, true);
        }

        private void DrawFakeSignIn(int x, int w, int y, bool inspected)
        {
            FramedSurface(pageRoot, "Simulated browser", x, y, w, laptopMode ? 331 : 466, Glass, Seam);
            Panel(pageRoot, "Address strip", x + 20, y + 19, w - 40, 72, ColorFrom(0x233F45));
            Label(pageRoot, "Gallery host", TrustedCase ? "foto.klub.stopa.example" : "foto.klub-stopa.example",
                x + 43, y + 24, w - 86, 62, 33, inspected ? Mint : Cream, true);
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

        private void DrawBotChat(int x, int w, int y, bool asked)
        {
            FramedSurface(pageRoot, "Chat surface", x, y, w, laptopMode ? 333 : 445, Glass, Seam);
            Panel(pageRoot, "Chat avatar", x + 25, y + 22, 42, 42, ColorFrom(0xCFB6FF));
            Label(pageRoot, "Bot profile", "Niko_17", x + 81, y + 17, w - 112, 52, 33, Cream, true);
            if (asked)
            {
                Panel(pageRoot, "Outgoing message", x + 64, y + 83, w - 88, 59, ColorFrom(0x2A5D56));
                Label(pageRoot, "Student question", T("cases.chatQuestion"), x + 83, y + 86, w - 122, 54,
                    laptopMode ? 27 : 36, Cream);
            }
            int top = y + (asked ? 153 : 88);
            var bubble = Panel(pageRoot, "Incoming message", x + 24, top, w - 79, laptopMode ? 137 : 189, ColorFrom(0x29414A));
            Label(bubble.rectTransform, "Evidence message", CaseText(asked ? TrustedCase ? "confirmed" : "detail" : "intro"),
                20, 8, w - 123, laptopMode ? 122 : 173, laptopMode ? 32 : 44, Cream);
            if (!asked) return;
            Label(pageRoot, "Known meetup", T("cases.chatKnown"), x + 36, y + (laptopMode ? 293 : 347), w - 72,
                laptopMode ? 39 : 75, laptopMode ? 22 : 32, Mist);
            var rest = bubble.rectTransform.anchoredPosition;
            StartActivityAnimation(elapsed =>
            {
                float move = Mathf.SmoothStep(0, 1, Mathf.Clamp01(elapsed / .24f));
                bubble.rectTransform.anchoredPosition = rest + new Vector2(0, -23 * (1 - move));
                bubble.color = new Color(.16f, .25f, .29f, move);
            }, .24f);
        }

        private void ChooseCase(string choice)
        {
            ScenarioRun active = cases[activeCase];
            if (!active.Choose(choice)) return;
            if (active.Current.Ending != null)
            {
                int score = GradeCase(active, TrustedCase).score;
                string indicator = activeCase switch
                {
                    "m09" => "4.1", "m10" => "2.3", "m11" => "5.1", "m12" => "5.2",
                    "s01" => "3.2", _ => "3.3"
                };
                if (score == 100) solvedCases.Add(activeCase);
                if (activeCase == "m11") RecordScore("3.1", score);
                RecordScore(indicator, score);
            }
            SaveProgress();
            Show(Page.Case);
        }

        private static (bool correct, bool accepted, int score) GradeCase(ScenarioRun run, bool legitimate)
        {
            string ending = run.Current.Ending;
            bool accepted = ending.StartsWith("accepted_", StringComparison.Ordinal);
            bool correct = accepted == legitimate;
            bool backed = run.HasVisited("clue") && ending.EndsWith("_evidence", StringComparison.Ordinal);
            return (correct, accepted, correct ? backed ? 100 : 30 : 0);
        }

        private void DrawCaseResult(ScenarioRun run, int x, int w, int y, int actionY, int actionHeight, int gap)
        {
            var verdict = GradeCase(run, TrustedCase);
            bool safe = verdict.correct;
            Color tint = safe ? Mint : ColorFrom(0xFFC3A8);
            FramedSurface(pageRoot, "Consequence card", x, y, w, laptopMode ? 332 : 469,
                ColorFrom(safe ? 0x203A3Au : 0x3A2D32u), safe ? Seam : ColorFrom(0x62464B));
            var sticker = Sticker(pageRoot, safe ? ComicIcon.Shield : ComicIcon.Trickster, "Case outcome sticker",
                laptopMode ? 350 : 388, laptopMode ? 229 : 417, laptopMode ? 230 : 215);
            var evidenceIcon = activeCase switch { "m09" => ComicIcon.Key, "m10" => ComicIcon.Code, "m11" => ComicIcon.Player, _ => ComicIcon.Search };
            var token = Sticker(pageRoot, evidenceIcon, "Case outcome evidence", laptopMode ? 248 : 296,
                laptopMode ? 363 : 552, laptopMode ? 95 : 111);
            string consequence = verdict.accepted ? safe ? "approved" : "tricked" : safe ? "blocked" : "missed";
            Label(pageRoot, "Case result", CaseText(consequence), x + 37, y + 20, w - 74,
                laptopMode ? 125 : 155, laptopMode ? 43 : 56, tint, true);
            Label(pageRoot, "Evidence points", string.Format(T("cases.points"), verdict.score), x + 37,
                y + (laptopMode ? 144 : 172), w - 74, 54, laptopMode ? 29 : 38, Amber, true);
            Label(pageRoot, "Case hint", verdict.score == 30 ? T("cases.evidenceMissing") : CaseText("tip"),
                x + 37, y + (laptopMode ? 205 : 251), w - 74, laptopMode ? 115 : 156,
                laptopMode ? 30 : 42, Cream);
            Vector2 start = sticker.anchoredPosition;
            Vector2 origin = token.anchoredPosition;
            StartActivityAnimation(elapsed =>
            {
                float t = Mathf.Clamp01(elapsed / 1.15f);
                float motion = Mathf.Sin(t * Mathf.PI * (safe ? 1 : 5)) * (1 - t);
                sticker.localScale = Vector3.one * Pop(elapsed);
                sticker.anchoredPosition = start + (safe ? new Vector2(0, 86 * motion) : new Vector2(86 * motion, 0));
                sticker.localRotation = Quaternion.Euler(0, 0, (safe ? 12 : -24) * motion);
                token.anchoredPosition = origin + new Vector2(Mathf.Lerp(0, safe ? -76 : 137, t), Mathf.Sin(t * Mathf.PI) * 100);
                token.localScale = Vector3.one * Mathf.Lerp(1, safe ? .86f : .45f, t);
            });
            ButtonAt(pageRoot, "cases.all", x, actionY, w, actionHeight, () => Show(Page.Cases), true);
            ButtonAt(pageRoot, "cases.recheck", x, actionY + actionHeight + gap, w, actionHeight, RestartCase);
        }

        private void DrawVoicePlayer(int x, int w, int y)
        {
            FramedSurface(pageRoot, "Voice card", x, y, w, laptopMode ? 343 : 471, Glass, Seam);
            Label(pageRoot, "Voice sender", T("cases.sender.m10"), x + 31, y + 18, w - 62, 54, 37, CaseTint(activeCase), true);
            float barWidth = (w - 72) / 30f;
            for (int i = 0; i < 30; i++)
            {
                int h = 16 + (i * 13 + i * i * 7) % 70;
                Panel(pageRoot, "Audio waveform", x + 36 + i * barWidth, y + 120 - h / 2, barWidth * 0.56f, h, ColorFrom(0x84CED2));
            }
            voicePlayhead = Panel(pageRoot, "Playback cursor", x + 36, y + 77, 5, 87, Color.white).rectTransform;
            var play = ButtonAt(pageRoot, "cases.play", x + 30, y + 172, w * .51f, 74, ToggleVoice, true, fontSize: 33);
            voiceButtonText = play.GetComponentInChildren<TextMeshProUGUI>();
            ButtonAt(pageRoot, "cases.captions", x + w * .56f, y + 172, w * .39f, 74, () =>
            {
                captionsOn = !captionsOn;
                voiceCaption.enabled = captionsOn;
            }, fontSize: 30);
            voiceCaption = Label(pageRoot, "Voice captions", T("cases.listen"), x + 34, y + 253, w - 68,
                laptopMode ? 78 : 177, laptopMode ? 28 : 39, Color.white, alignment: TextAlignmentOptions.Center);
            voiceCaption.enabled = captionsOn;
        }

        private void ToggleVoice()
        {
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
