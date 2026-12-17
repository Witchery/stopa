using System;
using TMPro;
using UnityEngine;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private const string ExpectedDomain = "portal.example";
        private const string TrainingSaveKey = "Stopa.TrainingCompleted";
        [Flags]
        private enum TrainingTask { Links = 1, Password = 2, Cards = 4, Wardrobe = 8, Call = 16 }
        private static readonly TrainingTask[] TrainingTasks =
            { TrainingTask.Links, TrainingTask.Password, TrainingTask.Cards, TrainingTask.Wardrobe, TrainingTask.Call };
        private static readonly string[] PracticeLinks =
        {
            "https://portal.example/ucet",
            "https://portal.example.verify.example/ucet",
            "https://portal.example@verify.example/ucet",
            "https://portal.example/pomoc"
        };
        private static readonly string[] LinkLessons =
        {
            "lab.links.lesson.official", "lab.links.lesson.subdomain",
            "lab.links.lesson.userinfo", "lab.links.lesson.official"
        };
        private int linkIndex;
        private int linkCorrect;
        private bool linkInspected;
        private bool linkAnswered;
        private bool lastLinkCorrect;
        private TrainingTask trainingCompleted;

        private bool IsComplete(TrainingTask task) => (trainingCompleted & task) == task;

        private void CompleteTraining(TrainingTask task)
        {
            if (IsComplete(task)) return;
            trainingCompleted |= task;
            PlayerPrefs.SetInt(TrainingSaveKey, (int)trainingCompleted);
            PlayerPrefs.Save();
        }

        private string TrainingProgress()
        {
            int completed = 0;
            foreach (var task in TrainingTasks)
                if (IsComplete(task)) completed++;
            return string.Format(T("lab.progress"), completed, TrainingTasks.Length);
        }

        private void ShowLab()
        {
            string guide = !IsComplete(TrainingTask.Links) ? "lab.guideStartLinks" :
                !IsComplete(TrainingTask.Password) ? "lab.guideStartPassword" : "lab.guideChoose";
            if (laptopMode)
                LaptopHeader("lab.title", guide);
            else
                Header("lab.title", guide, () => Show(Page.Home), null, Accent);

            float x = laptopMode ? MainX : 60;
            float width = laptopMode ? 1496 : 872;
            float first = laptopMode ? 313 : 462;
            float gap = laptopMode ? 147 : 250;
            var score = Panel(pageRoot, "Training progress", x, laptopMode ? 217 : 343, width, 86,
                Glass).rectTransform;
            Label(score, "Completed", TrainingProgress(), 34, 0, width - 297, 86, 39, Cream, true);
            int dot = 0;
            foreach (var task in TrainingTasks)
                Panel(score, "Progress dot", width - 247 + 45 * dot++, 34, 31, 18,
                    IsComplete(task) ? Mint : Seam);

            LabCard(first, width, "lab.links.title", "lab.links.summary", ComicIcon.Search, TrainingTask.Links, () => Show(Page.Links));
            LabCard(first + gap, width, "lab.password.title", "lab.password.summary", ComicIcon.Key, TrainingTask.Password, () => Show(Page.Password));
            LabCard(first + gap * 2, width, "lab.guide.title", "lab.guide.summary", ComicIcon.Shield, TrainingTask.Cards, () => OpenSafetyCards(!run.Completed || storyCardsCompleted));
            LabCard(first + gap * 3, width, "room.task.title", "room.task.summary", ComicIcon.Code,
                TrainingTask.Wardrobe | TrainingTask.Call, () => Show(Page.RoomTasks));
            ButtonAt(pageRoot, "mission.open.cases", laptopMode ? 988 : 60, laptopMode ? 106 : 1495,
                laptopMode ? 320 : 872, laptopMode ? 84 : 117, () => Show(Page.Cases), true, fontSize: laptopMode ? 31 : 41);
            ButtonAt(pageRoot, "badges.title", laptopMode ? 1325 : 60, laptopMode ? 106 : 1632,
                laptopMode ? 239 : 872, laptopMode ? 84 : 104, () => Show(Page.Badges), fontSize: laptopMode ? 31 : 40);
        }

        private void LabCard(float y, float width, string title, string summary, ComicIcon icon, TrainingTask task, Action action)
        {
            float height = laptopMode ? 137 : 222;
            bool complete = IsComplete(task);
            var card = Panel(pageRoot, title, laptopMode ? MainX : 60, y, width, height,
                complete ? ColorFrom(0xE3F6ED) : Color.white);
            AddButton(card, action, false);
            float middle = height * 0.5f;
            FramedSurface(card.rectTransform, "Tile", 27, middle - 55, 118, 110, Glass, Seam);
            Sticker(card.rectTransform, icon, "Task illustration", 31, middle - 54, 108);
            Label(card.rectTransform, "Title", T(title), 165, middle - 67, width - 327, 68, 50, Ink, true);
            Label(card.rectTransform, "Description", T(summary), 167, middle + 4, width - 322, 62, 34, Muted);
            if (complete)
            {
                var badge = Panel(card.rectTransform, "Task checkmark", width - 117, middle - 40, 80, 80,
                    ColorFrom(0x168368)).rectTransform;
                Glyph(badge, Mark.Check, 10, 10, 60, Color.white);
            }
            else
                Label(card.rectTransform, "Arrow", "›", width - 108, middle - 39, 60, 78, 59, Accent, true, TextAlignmentOptions.Center);
        }

        private void ShowLinks()
        {
            Header("lab.links.title", "lab.subtitle", () => Show(Page.Lab), null, Accent);
            if (linkIndex == PracticeLinks.Length)
            {
                var report = Scroll(pageRoot, 60, 360, 872, 1010);
                Paragraph(report, "lab.links.finished", 67, Ink, true);
                var total = Row(report, 156);
                Label(total, "Score", $"{linkCorrect} / {PracticeLinks.Length}", 0, 0, 872, 145, 112, Accent, true);
                Paragraph(report, "lab.links.takeaway", 50, Muted);
                ButtonAt(pageRoot, "lab.back", 60, 1414, 872, 136, () => Show(Page.Lab), true);
                ButtonAt(pageRoot, "lab.retry", 60, 1570, 872, 136, ResetLinks);
                return;
            }

            string link = PracticeLinks[linkIndex];
            Label(pageRoot, "LinkProgress", string.Format(T("lab.links.progress"), linkIndex + 1, PracticeLinks.Length),
                60, 356, 872, 64, 42, Accent, true);
            Label(pageRoot, "Expected", string.Format(T("lab.links.expected"), ExpectedDomain), 60, 435, 872, 135, 46, Muted);
            Panel(pageRoot, "PracticeLink", 60, 600, 872, 228, Color.white);
            Label(pageRoot, "Address", link, 100, 620, 792, 187, 48, Ink, true);

            if (!linkInspected)
            {
                Label(pageRoot, "HowTo", T("lab.links.instructions"), 60, 872, 872, 225, 48, Muted);
                ButtonAt(pageRoot, "lab.links.inspect", 60, 1530, 872, 160, InspectLink, true);
                return;
            }

            var uri = new Uri(link);
            var hostCard = Panel(pageRoot, "Destination", 60, 870, 872, 200, Color.white);
            Label(hostCard.rectTransform, "HostLabel", T("lab.links.host"), 42, 23, 790, 55, 37, Muted, true);
            Label(hostCard.rectTransform, "Host", uri.Host, 42, 84, 790, 92, 46, Ink, true);
            if (!linkAnswered) AnimateScanTrace(hostCard.rectTransform, 181);
            if (!linkAnswered)
            {
                Label(pageRoot, "Decision", T("lab.links.question"), 60, 1100, 872, 155, 46, Ink);
                ButtonAt(pageRoot, "lab.links.trusted", 60, 1330, 872, 145, () => AnswerLink(true));
                ButtonAt(pageRoot, "lab.links.suspicious", 60, 1510, 872, 145, () => AnswerLink(false));
                return;
            }

            string result = lastLinkCorrect ? "lab.links.correct" : "lab.links.incorrect";
            Label(pageRoot, "Answer", T(result), 60, 1105, 872, 81, 55, lastLinkCorrect ? Teal : Warning, true);
            Label(pageRoot, "Explanation", T(LinkLessons[linkIndex]), 60, 1200, 872, 290, 45, Ink);
            ButtonAt(pageRoot, "lab.next", 60, 1530, 872, 155, AdvanceLink, true);
        }

        private void InspectLink()
        {
            linkInspected = true;
            SaveProgress();
            Show(Page.Links);
        }

        private void AnswerLink(bool trusted)
        {
            if (linkAnswered) return;
            lastLinkCorrect = trusted == SafetyLab.IsExpectedHost(PracticeLinks[linkIndex], ExpectedDomain);
            if (lastLinkCorrect) linkCorrect++;
            linkAnswered = true;
            SaveProgress();
            Show(Page.Links);
        }

        private void AdvanceLink()
        {
            linkIndex++;
            linkInspected = linkAnswered = false;
            if (linkIndex == PracticeLinks.Length)
            {
                // Ukazovateľ 4.2 meria M13 v Pošte notebooku; Lupa na odkaz v Tréningu ostáva iba na precvičenie.
                CompleteTraining(TrainingTask.Links);
            }
            SaveProgress();
            Show(Page.Links);
        }

        private void ResetLinks()
        {
            linkIndex = linkCorrect = 0;
            linkInspected = linkAnswered = false;
            SaveProgress();
            Show(Page.Links);
        }

    }
}
