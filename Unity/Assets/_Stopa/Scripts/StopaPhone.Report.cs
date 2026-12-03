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
        private string exportStatus;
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

        private void RecordScore(string activity, int score) => activityScores[activity] = Mathf.Clamp(score, 0, 100);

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

        private void DrawReport()
        {
            CaseFrame(T("report.title"), T("report.subtitle"), () =>
            {
                exportStatus = null;
                Show(Page.Cases);
            });
            int total = 0;
            int count = 0;
            var scores = new int?[ScoreActivities.Length];
            for (int i = 0; i < scores.Length; i++)
            {
                scores[i] = CategoryScore(i);
                if (!scores[i].HasValue) continue;
                total += scores[i].Value;
                count++;
            }

            int scoreY = laptopMode ? 150 : 299;
            int scoreW = laptopMode ? 490 : 872;
            FramedSurface(pageRoot, "Index panel", 60, scoreY, scoreW, laptopMode ? 503 : 320, Glass, Seam);
            int index = count > 0 ? Mathf.RoundToInt((float)total / count) : 0;
            Label(pageRoot, "Index", count == 0 ? "—" : index + " / 100", 84, scoreY + 36, scoreW - 48,
                laptopMode ? 171 : 178, laptopMode ? 86 : 113, ColorFrom(0xFFE1AB), true, TMPro.TextAlignmentOptions.Center);
            string level = index < 50 ? "report.level.1" : index < 80 ? "report.level.2" : "report.level.3";
            Label(pageRoot, "Index level", count == 0 ? T("report.pending") : T(level),
                84, scoreY + 211, scoreW - 48, 50, laptopMode ? 35 : 44, Color.white, true,
                TMPro.TextAlignmentOptions.Center);
            if (count > 0)
                Label(pageRoot, "Index coverage", string.Format(T("report.score"), count),
                    84, scoreY + 265, scoreW - 48, 41, laptopMode ? 26 : 34, ColorFrom(0xE2D9EC),
                    alignment: TMPro.TextAlignmentOptions.Center);
            if (laptopMode)
                Sticker(pageRoot, ComicIcon.Shield, "Index illustration", 211, scoreY + 311, 185);

            int x = laptopMode ? 582 : 60;
            int width = laptopMode ? 982 : 872;
            int step = laptopMode ? 114 : 162;
            int rowY = laptopMode ? 150 : 656;
            var fills = new RectTransform[scores.Length];
            var recommendations = new List<int>();
            for (int i = 0; i < scores.Length; i++)
                if (scores[i].HasValue && scores[i].Value < 100) recommendations.Add(i);
            recommendations.Sort((left, right) =>
            {
                int order = scores[left].Value.CompareTo(scores[right].Value);
                return order == 0 ? left.CompareTo(right) : order;
            });
            for (int i = 0; i < scores.Length; i++)
            {
                int y = rowY + i * step;
                var tint = ColorFrom(ReportPalette[i]);
                FramedSurface(pageRoot, "Category", x, y, width, step - 11, Glass, Seam);
                Label(pageRoot, "Category title", T("report.cat" + i), x + 24, y + 9, width - 179,
                    laptopMode ? 36 : 53, laptopMode ? 31 : 43, Color.white, true);
                Label(pageRoot, "Category score", scores[i]?.ToString() ?? "—", x + width - 145, y + 9, 118,
                    laptopMode ? 36 : 53, laptopMode ? 29 : 40, tint, true, TMPro.TextAlignmentOptions.MidlineRight);
                int frequency = recommendations.IndexOf(i);
                string detail = i == 0 ? "report.unmeasured"
                    : scores[i] == null ? "report.pending"
                    : frequency >= 0 && frequency < 3 ? "report.tip" + i
                    : "report.assessed";
                Label(pageRoot, "Category tip", T(detail), x + 27, y + (laptopMode ? 46 : 68),
                    width - 54, laptopMode ? 30 : 52, laptopMode ? 25 : 32, ColorFrom(0xE2D9EC));
                int barY = y + step - 34;
                Panel(pageRoot, "Score track", x + 27, barY, width - 54, 7, Seam);
                if (scores[i].GetValueOrDefault() > 0)
                    fills[i] = Panel(pageRoot, "Score fill", x + 27, barY,
                        (width - 54) * scores[i].Value / 100f, 7, tint).rectTransform;
            }
            StartActivityAnimation(elapsed =>
            {
                for (int i = 0; i < fills.Length; i++)
                    if (fills[i] != null)
                        fills[i].localScale = new Vector3(Mathf.SmoothStep(0, 1, Mathf.Clamp01((elapsed - i * .12f) / .55f)), 1, 1);
            });
            var save = ButtonAt(pageRoot, "report.export", 60, laptopMode ? 748 : 1511,
                laptopMode ? 675 : 872, laptopMode ? 104 : 127, ExportReport, true, fontSize: laptopMode ? 37 : 45);
            save.interactable = count > 0;
            Label(pageRoot, "Export message", exportStatus ?? (count == 0 ? T("report.noData") : ""),
                laptopMode ? 766 : 64, laptopMode ? 747 : 1643, laptopMode ? 790 : 866,
                laptopMode ? 99 : 96, laptopMode ? 27 : 32, ColorFrom(0xE4D9EE));
        }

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
            Color lilac = ColorFrom(0xD5B7FF);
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
                laptopMode ? 34 : 49, Color.white, true);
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
                laptopMode ? 41 : 56, Color.white, true);
            int localY = laptopMode ? 310 : 618;
#endif
            Label(pageRoot, "Privacy notice", T("scan.local"), 63, localY, width, 69,
                laptopMode ? 28 : 33, ColorFrom(0xC9B9D2));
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
                width - 62, 55, 37, ColorFrom(0xB6EEEA), true);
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
                Label(pageRoot, "Measured field", T(key), x + 31, rowY, width / 2 - 30, 70, 32, Color.white);
                Label(pageRoot, "Measured value", (changed ? "↗ " : "") + value, x + width / 2, rowY,
                    width / 2 - 30, 70, 32, ColorFrom(changed ? 0xFFE0A0u : 0xAEE8DDu), true,
                    TMPro.TextAlignmentOptions.MidlineRight);
            }
        }
#endif
    }
}
