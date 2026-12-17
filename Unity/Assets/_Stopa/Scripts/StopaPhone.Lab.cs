using System;
using TMPro;
using UnityEngine;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private const string TrainingSaveKey = "Stopa.TrainingCompleted";
        [Flags]
        private enum TrainingTask { Links = 1, Password = 2, Cards = 4, Wardrobe = 8, Call = 16 }
        private static readonly TrainingTask[] TrainingTasks =
            { TrainingTask.Links, TrainingTask.Password, TrainingTask.Cards, TrainingTask.Wardrobe, TrainingTask.Call };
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
            Label(score, "Completed", TrainingProgress(), 34, 0, width - 297, 86, 39, Color.white, true);
            int dot = 0;
            foreach (var task in TrainingTasks)
                Panel(score, "Progress dot", width - 247 + 45 * dot++, 34, 31, 18,
                    IsComplete(task) ? Mint : Seam);

            LabCard(first, width, "lab.links.title", "lab.links.summary", ComicIcon.Search, TrainingTask.Links, () => { if (laptopMode) Show(Page.Mail); else OpenOnLaptop(Page.Mail); });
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


    }
}
