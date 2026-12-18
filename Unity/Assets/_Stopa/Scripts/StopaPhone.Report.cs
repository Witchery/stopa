using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private readonly Dictionary<string, int> activityScores = new Dictionary<string, int>();
        private readonly Dictionary<string, string> activityEvidence = new Dictionary<string, string>();
        private string exportStatus;
        private Page reportReturn = Page.Home;
        private static readonly string[][] ScoreActivities =
        {
            Array.Empty<string>(),
            new[] { "2.1", "2.2", "2.3" },
            new[] { "3.1", "3.2", "3.3" },
            new[] { "4.1", "4.2" },
            new[] { "5.1", "5.2" }
        };
        private static readonly uint[] ReportPalette = { 0x96E4E4, 0xF9AFC7, 0xFFE2A3, 0xCDBDFF, 0x9FE5C1 };

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern int StopaDownloadReport(string contents, string name);
        [DllImport("__Internal")] private static extern int StopaBrowserValue(int field);
#endif

        private void RecordScore(string activity, int score, string evidenceKey = null)
        {
            activityScores[activity] = Mathf.Clamp(score, 0, 100);
            if (!string.IsNullOrEmpty(evidenceKey))
                activityEvidence[activity] = evidenceKey;
        }

        private int? CategoryScore(int category)
        {
            int total = 0;
            int count = 0;
            foreach (string activity in ScoreActivities[category])
            {
                if (!activityScores.TryGetValue(activity, out int score)) continue;
                total += score;
                count++;
            }
            return count > 0 ? (int?)Mathf.RoundToInt((float)total / count) : null;
        }

        private static readonly string[][] ScoreTitles =
        {
            Array.Empty<string>(),
            new[] { "m08.title", "lab.password.title", "m10.title" },
            new[] { "m11.title", "s01.title", "s02.title" },
            new[] { "m09.title", "lab.links.title" },
            new[] { "m11.title", "m12.title" }
        };

        private void OpenReport(Page source)
        {
            reportReturn = source;
            Show(Page.Report);
        }

        private void DrawReport()
        {
            CaseFrame(T("report.title"), T("report.fromTraining"), () =>
            {
                exportStatus = null;
                Show(reportReturn);
            });
            int total = 0;
            int categories = 0;
            var totalActivities = new HashSet<string>();
            var playedActivities = new HashSet<string>();
            var scores = new int?[ScoreActivities.Length];
            var recommendations = new List<int>();
            for (int i = 0; i < scores.Length; i++)
            {
                for (int j = 0; j < ScoreActivities[i].Length; j++)
                {
                    string title = ScoreTitles[i][j];
                    totalActivities.Add(title);
                    if (activityScores.ContainsKey(ScoreActivities[i][j])) playedActivities.Add(title);
                }
                scores[i] = CategoryScore(i);
                if (!scores[i].HasValue) continue;
                total += scores[i].Value;
                categories++;
                if (scores[i].Value < 100) recommendations.Add(i);
            }
            recommendations.Sort((left, right) =>
            {
                int order = scores[left].Value.CompareTo(scores[right].Value);
                return order == 0 ? left.CompareTo(right) : order;
            });

            int scoreY = laptopMode ? 150 : 299;
            int scoreW = laptopMode ? 490 : 872;
            int scoreHeight = laptopMode ? 512 : 357;
            var panel = FramedSurface(pageRoot, "Index panel", 60, scoreY, scoreW, scoreHeight, Glass, Seam);
            int index = categories > 0 ? Mathf.RoundToInt((float)total / categories) : 0;
            string level = index < 50 ? "report.level.1" : index < 80 ? "report.level.2" : "report.level.3";
            Label(panel, "Index", categories == 0 ? "—" : index + " / 100", 24, 21, scoreW - 48, 132,
                laptopMode ? 81 : 108, Amber, true, TMPro.TextAlignmentOptions.Center);
            Label(panel, "Index level", T(categories == 0 ? "report.pending" : level), 24, 151, scoreW - 48,
                49, 37, Cream, true, TMPro.TextAlignmentOptions.Center);
            Label(panel, "Index coverage", string.Format(T("report.tasks"), playedActivities.Count, totalActivities.Count),
                24, 203, scoreW - 48, 45, 28, Mint, true, TMPro.TextAlignmentOptions.Center);
            Label(panel, "Index calculation", T("report.calculation"), 24, 251, scoreW - 48,
                laptopMode ? 72 : 47, laptopMode ? 29 : 28, Mist, alignment: TMPro.TextAlignmentOptions.Center);
            int trainingDone = Array.FindAll(TrainingTasks, IsComplete).Length;
            Label(panel, "Completion breakdown", string.Format(T("report.completion"), solvedCases.Count, CaseIds.Length,
                trainingDone, TrainingTasks.Length), 24, laptopMode ? 321 : 301, scoreW - 48, 47, 28, Mint,
                true, TMPro.TextAlignmentOptions.Center);
            if (laptopMode) Sticker(panel, ComicIcon.Shield, "Index illustration", 176, 372, 122);

            int x = laptopMode ? 578 : 60;
            int width = laptopMode ? 985 : 872;
            var list = Scroll(pageRoot, x, laptopMode ? 150 : 679, width, laptopMode ? 563 : 783);
            for (int i = 0; i < ScoreActivities.Length; i++)
            {
                int rowSpacing = laptopMode ? 57 : 77;
                int extraEvidenceHeight = 0;
                for (int j = 0; j < ScoreActivities[i].Length; j++)
                {
                    if (activityEvidence.ContainsKey(ScoreActivities[i][j]))
                        extraEvidenceHeight += laptopMode ? 44 : 58;
                }
                int height = 152 + ScoreActivities[i].Length * rowSpacing + extraEvidenceHeight;
                var row = Row(list, height + 12);
                var card = FramedSurface(row, "Category", 0, 0, width - 18, height, Glass, Seam);
                var tint = ColorFrom(ReportPalette[i]);
                Label(card, "Category title", T("report.cat" + i), 24, 12, width - 196, 53, 38, Cream, true);
                Label(card, "Category score", scores[i]?.ToString() ?? "—", width - 143, 12, 104, 53,
                    36, tint, true, TMPro.TextAlignmentOptions.MidlineRight);
                int frequency = recommendations.IndexOf(i);
                string detail = i == 0 ? "report.unmeasured" : scores[i] == null ? "report.pending" :
                    frequency >= 0 && frequency < 3 ? "report.tip" + i : "report.assessed";
                Label(card, "Category tip", T(detail), 25, 70, width - 74, 65, laptopMode ? 25 : 31, Mist);
                int cursorY = 137;
                for (int j = 0; j < ScoreActivities[i].Length; j++)
                {
                    string actId = ScoreActivities[i][j];
                    bool played = activityScores.TryGetValue(actId, out int score);
                    Rule(card, "Activity divider", 23, cursorY, width - 65, 1, Seam);
                    Label(card, "Scored activity", T(ScoreTitles[i][j]), 25, cursorY + 2, width - 225,
                        rowSpacing - 3, 32, Cream, played);
                    Label(card, "Activity score", played ? string.Format(T("report.played"), score) : T("report.unplayed"),
                        width - 183, cursorY + 2, 142, rowSpacing - 3, 27, played ? tint : Mist,
                        played, TMPro.TextAlignmentOptions.MidlineRight);
                    cursorY += rowSpacing;
                    if (activityEvidence.TryGetValue(actId, out string evKey) && (inEnglish ? en : sk).ContainsKey(evKey))
                    {
                        int evH = laptopMode ? 44 : 58;
                        var evLabel = Label(card, "Activity evidence", T(evKey), 25, cursorY - 6, width - 66,
                            evH, laptopMode ? 22 : 26, Mist);
                        evLabel.enableAutoSizing = true;
                        evLabel.fontSizeMin = 18;
                        evLabel.fontSizeMax = laptopMode ? 22 : 26;
                        cursorY += evH;
                    }
                }
            }
            DrawNcsiComparison(list, width - 18);

            int buttonY = laptopMode ? 731 : 1480;
            int buttonWidth = laptopMode ? 735 : 872;
            ButtonAt(pageRoot, "dossier.open", 60, buttonY, buttonWidth, laptopMode ? 91 : 115,
                () => OpenDossier(Page.Report), true, fontSize: laptopMode ? 35 : 40);
            var save = ButtonAt(pageRoot, "report.export", laptopMode ? 823 : 60,
                laptopMode ? buttonY : buttonY + 126, buttonWidth, laptopMode ? 91 : 105, ExportReport,
                fontSize: laptopMode ? 35 : 40);
            save.interactable = categories > 0;
            // Čo obsahuje anonymný export, sa vysvetlí až tu, pri tlačidle Uložiť (README notebooku, M18).
            var exportNote = Label(pageRoot, "Export message", exportStatus ?? T("report.export.info"), 64,
                laptopMode ? 828 : 1715, laptopMode ? 1496 : 866, laptopMode ? 60 : 80, 26, Mist,
                alignment: TMPro.TextAlignmentOptions.TopLeft);
            exportNote.enableAutoSizing = true;
            exportNote.fontSizeMin = 20;
            exportNote.fontSizeMax = 26;
        }

        // Porovnanie s NCSI na konci reportu (M14, Docs/kyberindex.md): veta o Slovensku, poznámka a adresa stránky.
        private void DrawNcsiComparison(RectTransform list, float width)
        {
            string note = T("report.ncsi.note");
            var probe = Label(list, "Measure", note, 0, 0, width - 48, 10, 27, Mist);
            float noteHeight = Mathf.Ceil(probe.GetPreferredValues(note, width - 48, 1000).y) + 4;
            Destroy(probe.gameObject);
            float height = 24 + 96 + noteHeight + 56;
            var row = Row(list, height + 12);
            var card = FramedSurface(row, "NCSI comparison", 0, 0, width, height, Glass, Seam);
            Label(card, "NCSI sentence", T("report.ncsi"), 24, 18, width - 48, 96, 34, Cream, true,
                TMPro.TextAlignmentOptions.TopLeft);
            Label(card, "NCSI note", note, 24, 120, width - 48, noteHeight, 27, Mist, alignment: TMPro.TextAlignmentOptions.TopLeft);
            string linkText = T("report.ncsi.link");
            var probeLink = Label(card, "Measure link", linkText, 0, 0, 10, 10, 26, Mint, true);
            float linkWidth = Mathf.Min(width - 48, Mathf.Ceil(probeLink.GetPreferredValues(linkText).x) + 16);
            Destroy(probeLink.gameObject);
            var link = Panel(card, "NCSI link", 16, 120 + noteHeight + 6, linkWidth, 44, Color.white);
            FlatButton(link, () => Application.OpenURL(NcsiUrl), Color.clear, ColorFrom(0x26464B));
            var caption = Label(link.rectTransform, "Caption", linkText, 8, 0, linkWidth - 8, 44, 26, Mint, true);
            caption.fontStyle |= TMPro.FontStyles.Underline;
            caption.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
        }

        // Odkaz otvorí stránku NCSI v prehliadači iba na klik žiaka; hra nič neodosiela.
        private const string NcsiUrl = "https://ncsi.ega.ee/country/sk/";

        private void ExportReport()
        {
            var indicators = new JObject();
            for (int i = 1; i < ScoreActivities.Length; i++)
            {
                foreach (string activity in ScoreActivities[i])
                    if (activityScores.TryGetValue(activity, out int score)) indicators[activity] = score;
            }
            if (!indicators.HasValues) return;
            string json = new JObject { ["schema"] = "stopa-class-v1", ["indicators"] = indicators }.ToString();
            try
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                exportStatus = T(StopaDownloadReport(json, "STOPA-vysledok.json") != 0 ? "report.download" : "report.failed");
#else
                string path = Path.Combine(Application.persistentDataPath, "STOPA-" + Guid.NewGuid().ToString("N") + ".json");
                File.WriteAllText(path, json);
                exportStatus = string.Format(T("report.saved"), path);
#endif
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                exportStatus = T("report.failed");
                Debug.LogWarning("STOPA could not write the anonymous report: " + exception.GetType().Name);
            }
            Show(Page.Report);
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        private int[] browserBefore;
        private int[] browserAfter;
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
        private const string ScanTitleKey = "scan.device";
        private string[] androidReadings;
#else
        private const string ScanTitleKey = "scan.title";
#endif

        private bool demoEnglish;
        private bool? lastDemoEnglish;

        private void DrawServerDemo()
        {
            CaseFrame(T("server.title"), T("server.subtitle"), () => Show(Page.Cases));
            int width = laptopMode ? 735 : 872;
            int requestY = laptopMode ? 192 : 330;
            int responseX = laptopMode ? 829 : 60;
            int responseY = laptopMode ? requestY : 780;
            Color lilac = Accented(ColorFrom(0xD5B7FF));
            DrawPacket(60, requestY, width, Mark.Search, "server.request", lilac);
            Label(pageRoot, "Request endpoint", "GET /portal", 92, requestY + 120, width - 64, 59, 42, Cream, true);
            Label(pageRoot, "Request language", "Accept-Language: " + (demoEnglish ? "en" : "sk"),
                92, requestY + 202, width - 64, 65, 36, lilac);
            DrawPacket(responseX, responseY, width, Mark.Shield, "server.response", Mint);
            string status = lastDemoEnglish.HasValue ? "200 OK" : T("server.waiting");
            string response = lastDemoEnglish.HasValue
                ? (lastDemoEnglish.Value ? "Content-Language: en\nWelcome to the club!" : "Content-Language: sk\nVitaj v klube!")
                : T("server.empty");
            Label(pageRoot, "Response status", status, responseX + 32, responseY + 120, width - 64, 59, 42, Mint, true);
            Label(pageRoot, "Response language", response, responseX + 32, responseY + 195, width - 64, 115, 36, Cream);
            int actions = laptopMode ? 594 : 1220;
            ButtonAt(pageRoot, demoEnglish ? "server.useSk" : "server.useEn", 60, actions, width, 107, () =>
            {
                demoEnglish = !demoEnglish;
                Show(Page.ServerDemo);
            });
            ButtonAt(pageRoot, "server.send", responseX, actions + (laptopMode ? 0 : 132), width, 107, () =>
            {
                lastDemoEnglish = demoEnglish;
                Show(Page.ServerDemo);
                AnimateScanTrace(pageRoot, responseY + 98, responseX + 32, width - 64);
            }, true);
            Label(pageRoot, "Server demo tip", T("server.hint"), 63, laptopMode ? 742 : 1520, laptopMode ? 1504 : 872,
                laptopMode ? 92 : 174, laptopMode ? 29 : 38, Mist);
        }

        private void DrawPacket(int x, int y, int width, Mark icon, string title, Color tint)
        {
            FramedSurface(pageRoot, "Packet", x, y, width, laptopMode ? 349 : 401, Glass, Seam);
            Glyph(pageRoot, icon, x + 30, y + 27, 47, tint);
            Label(pageRoot, "Packet title", T(title), x + 95, y + 19, width - 125, 68, 40, tint, true);
            Rule(pageRoot, "Packet divider", x + 30, y + 94, width - 60, 2, Seam);
        }

        private void DrawBrowserScan()
        {
            CaseFrame(T(ScanTitleKey), T("scan.subtitle"), () => Show(Page.Cases));
            int width = laptopMode ? 1504 : 872;
            int intro = laptopMode ? 142 : 320;
#if UNITY_WEBGL && !UNITY_EDITOR
            Label(pageRoot, "Scan instructions", T("scan.hint"), 63, intro, width, laptopMode ? 95 : 183,
                laptopMode ? 34 : 49, Cream, true);
            int dataY = laptopMode ? 245 : 547;
            DrawSnapshot(browserBefore, null, false, 60, dataY, laptopMode ? 735 : 872);
            DrawSnapshot(browserAfter, browserBefore, true, laptopMode ? 823 : 60, laptopMode ? dataY : dataY + 389,
                laptopMode ? 735 : 872);
            int buttonY = laptopMode ? 681 : 1390;
            ButtonAt(pageRoot, browserBefore == null ? "scan.first" : "scan.second", 60, buttonY,
                laptopMode ? 727 : 872, laptopMode ? 108 : 128, MeasureBrowser, true);
            if (browserBefore != null)
                ButtonAt(pageRoot, "scan.reset", laptopMode ? 831 : 60, laptopMode ? buttonY : buttonY + 145,
                    laptopMode ? 727 : 872, laptopMode ? 108 : 128, () =>
                    {
                        browserBefore = browserAfter = null;
                        Show(Page.BrowserScan);
                    });
            int localY = laptopMode ? 807 : 1681;
#elif UNITY_ANDROID && !UNITY_EDITOR
            DrawAndroidScan(width, intro);
            int localY = laptopMode ? 785 : 1570;
#else
            Label(pageRoot, "Live scan unavailable", T("scan.unavailable"), 63, intro, width, laptopMode ? 125 : 240,
                laptopMode ? 41 : 56, Cream, true);
            int localY = laptopMode ? 310 : 618;
#endif
            Label(pageRoot, "Privacy notice", T("scan.local"), 63, localY, width, 69,
                laptopMode ? 28 : 33, Accented(ColorFrom(0xC9B9D2)));
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private void DrawAndroidScan(int width, int y)
        {
            Label(pageRoot, "Android scan instructions", T("scan.android.hint"), 60, y, width, laptopMode ? 83 : 150,
                laptopMode ? 31 : 42, Cream);
            int cardY = y + (laptopMode ? 99 : 184);
            int rowHeight = laptopMode ? 95 : 153;
            FramedSurface(pageRoot, "Device measurements", 60, cardY, width, 3 * rowHeight + 32, Glass, Seam);
            string[] keys = { "scan.android.os", "scan.android.size", "scan.android.dpi" };
            for (int i = 0; i < keys.Length; i++)
            {
                int rowY = cardY + 16 + i * rowHeight;
                Label(pageRoot, "Measurement label", T(keys[i]), 92, rowY, width - 64, 39, 31, Mint, true);
                Label(pageRoot, "Measurement value", androidReadings?[i] ?? "—", 92, rowY + 42,
                    width - 64, rowHeight - 47, laptopMode ? 33 : 44, Cream);
            }
            ButtonAt(pageRoot, androidReadings == null ? "scan.first" : "scan.second", 60,
                cardY + 3 * rowHeight + 64, width, 107, () =>
                {
                    float dpi = Screen.dpi;
                    androidReadings = new[]
                    {
                        SystemInfo.operatingSystem, Screen.width + " × " + Screen.height + " px",
                        dpi > 0 ? "~" + Mathf.RoundToInt(dpi) + " dpi" : "—"
                    };
                    Show(Page.BrowserScan);
                }, true);
        }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
        private void MeasureBrowser()
        {
            var values = new[] { StopaBrowserValue(0), StopaBrowserValue(1), StopaBrowserValue(2), StopaBrowserValue(3) };
            if (browserBefore == null) browserBefore = values;
            else browserAfter = values;
            Show(Page.BrowserScan);
        }

        private void DrawSnapshot(int[] values, int[] baseline, bool after, int x, int y, int width)
        {
            FramedSurface(pageRoot, "Measurement card", x, y, width, 362, Glass, Seam);
            Label(pageRoot, "Snapshot label", T(after ? "scan.after" : "scan.before"), x + 31, y + 19,
                width - 62, 55, 37, Accented(ColorFrom(0xB6EEEA)), true);
            for (int i = 0; i < 3; i++)
            {
                bool changed = baseline != null && values != null && (i == 0
                    ? values[0] != baseline[0] || values[1] != baseline[1]
                    : values[i + 1] != baseline[i + 1]);
                string value = "—";
                if (values != null)
                {
                    if (i == 0) value = values[0] + " × " + values[1] + " px";
                    else if (i == 1) value = "UTC" + (values[2] >= 0 ? "+" : "−") +
                        (Math.Abs(values[2]) / 60) + ":" + (Math.Abs(values[2]) % 60).ToString("00");
                    else value = T(values[3] == 0 ? "scan.no" : "scan.yes");
                }
                string key = i == 0 ? "scan.size" : i == 1 ? "scan.zone" : "scan.touch";
                int rowY = y + 80 + i * 86;
                Label(pageRoot, "Measured field", T(key), x + 31, rowY, width / 2 - 30, 70, 32, Cream);
                Label(pageRoot, "Measured value", (changed ? "→ " : "") + value, x + width / 2, rowY,
                    width / 2 - 30, 70, 32, ColorFrom(changed ? 0xFFE0A0u : 0xAEE8DDu), true,
                    TMPro.TextAlignmentOptions.MidlineRight);
            }
        }
#endif
    }
}
