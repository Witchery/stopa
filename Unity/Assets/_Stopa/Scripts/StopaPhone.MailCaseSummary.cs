using TMPro;
using UnityEngine;

namespace Stopa
{
    // Zhrnutie M13 v Prípadoch: pri každom e-maile rozhodnutie žiaka, či bolo správne (podľa items v m13.json)
    // a čo z neho mohlo vyplynúť. Plný 3-časťový debrief (O15) príde neskôr.
    public sealed partial class StopaPhone
    {
        private void DrawMailCaseSummary()
        {
            var run = M13;
            if (run == null) return;
            const int x = 60, width = 1520, rowHeight = 150, gap = 14;
            int correct = 0;
            foreach (var site in MailCaseSites)
                if (run.ItemCorrect(site.Id) == true) correct++;
            int y = laptopMode ? 140 : 300;
            Label(pageRoot, "Summary score", string.Format(T("m13.summary.score"), correct, MailCaseSites.Length),
                x, y, width, 48, 30, Cream, true);
            y += 64;

            foreach (var site in MailCaseSites)
            {
                bool? result = run.ItemCorrect(site.Id);
                string key = "nb.m13." + site.Id;
                var row = FramedSurface(pageRoot, "Summary " + site.Id, x, y, width, rowHeight, Glass, Seam);
                var avatar = Circle(row, "Avatar", 24, 24, 60, ColorFrom(site.Avatar)).rectTransform;
                Label(avatar, "Initials", Initials(T(key + ".from")), 0, 0, 60, 60, 22, Color.white, true,
                    TextAlignmentOptions.Center);

                var from = Label(row, "From", T(key + ".from") + " · " +
                    T(site.Genuine ? "m13.summary.genuine" : "m13.summary.fake"), 104, 16, 560, 36, 26, Cream, true);
                from.overflowMode = TextOverflowModes.Ellipsis;
                var subject = Label(row, "Subject", T(key + ".subject"), 104, 54, 560, 32, 22, Mist);
                subject.textWrappingMode = TextWrappingModes.NoWrap;
                subject.overflowMode = TextOverflowModes.Ellipsis;
                Label(row, "Decision", string.Format(T("m13.summary.decision"), T("m13.summary.did." + Decision(run, site.Id))),
                    104, 94, 560, 36, 22, Cream);

                Rule(row, "Divider", 690, 20, 2, rowHeight - 40, Seam);
                bool right = result == true;
                Color verdictColor = right ? Mint : Accented(ColorFrom(0xFFADA0));
                Glyph(row, right ? Mark.Check : Mark.Close, 716, 20, 32, verdictColor);
                Label(row, "Verdict", T(right ? "m13.summary.correct" : "m13.summary.wrong"), 762, 16, width - 790, 40, 26,
                    verdictColor, true);
                var consequence = Label(row, "Consequence", T("m13.summary." + site.Id + (right ? ".correct" : ".wrong")),
                    716, 62, width - 744, rowHeight - 76, 22, Cream, alignment: TextAlignmentOptions.TopLeft);
                consequence.enableAutoSizing = true;
                consequence.fontSizeMin = 17;
                consequence.fontSizeMax = 22;
                y += rowHeight + gap;
            }
        }

        private static string Decision(ActionScenarioRun run, string id) =>
            run.HasAction("open_" + id) ? "open" : run.HasAction("report_" + id) ? "report"
            : run.HasAction("delete_" + id) ? "delete" : "none";
    }
}
