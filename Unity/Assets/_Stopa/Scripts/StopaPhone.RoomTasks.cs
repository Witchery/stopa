using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private static readonly ComicIcon[] WardrobeSymbols = { ComicIcon.Key, ComicIcon.Search, ComicIcon.Shield };
        private static readonly int[] WardrobeOrder = { 1, 2, 0 };
        private readonly int[] enteredSymbols = new int[WardrobeOrder.Length];
        private bool wardrobeNoteRead;
        private bool wardrobePhotoRead;
        private int enteredCount;
        private bool wrongOrder;
        internal bool SavedCurtainsClosed { get; private set; }

        internal void SetCurtainProgress(bool closed)
        {
            SavedCurtainsClosed = closed;
            SaveProgress();
        }

        internal void ReadWardrobeClue(bool envelope)
        {
            if (envelope) wardrobeNoteRead = true;
            else wardrobePhotoRead = true;
            SaveProgress();
        }

        internal void DrawWardrobeSymbols(RectTransform parent, int x, int y)
        {
            for (int i = 0; i < WardrobeOrder.Length; i++)
            {
                var tile = FramedSurface(parent, "Note symbol", x + i * 176, y, 166, 112, Glass, Seam);
                Sticker(tile, WardrobeSymbols[WardrobeOrder[i]], "Club stamp", 39, 3, 92);
                Label(tile, "Symbol position", (i + 1).ToString(), 10, 4, 33, 37, 22, Mist, true);
            }
        }

        private void DrawRoomTasks()
        {
            CaseFrame(T("room.task.title"), T("room.task.kicker"), () => Show(Page.Lab));
            int width = laptopMode ? 735 : 872;
            int y = laptopMode ? 154 : 310;
            DrawWardrobeMission(60, y, width);
            DrawCallMission(laptopMode ? 829 : 60, laptopMode ? y : 850, width);
        }

        private void DrawWardrobeMission(int x, int y, int width)
        {
            bool done = IsComplete(TrainingTask.Wardrobe);
            var card = FramedSurface(pageRoot, "Club challenge", x, y, width, laptopMode ? 638 : 510, Glass, Seam);
            Glyph(card, done ? Mark.Check : Mark.Mail, 29, 24, 42, done ? Mint : Amber);
            Label(card, "Task title", T("room.task.cipherTitle"), 94, 17, width - 122, 59, 39, Cream, true);
            string status = done ? "room.task.cipherDone" : wrongOrder ? "room.task.cipherWrong" :
                wardrobeNoteRead ? "room.task.cipherReady" : "room.task.cipherLocked";
            Label(card, "Cipher instructions", T(status), 30, 82, width - 60, laptopMode ? 116 : 101,
                34, done ? Mint : Cream);
            int step = (width - 63) / WardrobeOrder.Length;
            for (int i = 0; i < WardrobeOrder.Length; i++)
            {
                int left = 30 + i * step;
                var slot = FramedSurface(card, "Cipher slot", left, laptopMode ? 222 : 187, step - 12, 100, Night, Seam);
                if (i < enteredCount || done)
                    Sticker(slot, WardrobeSymbols[done ? WardrobeOrder[i] : enteredSymbols[i]], "Selected stamp", (step - 96) / 2, 4, 84);
                else
                    Label(slot, "Slot position", (i + 1).ToString(), 0, 0, step - 12, 100, 34, Mist, true, TextAlignmentOptions.Center);
            }
            if (done || !wardrobeNoteRead) return;
            for (int i = 0; i < WardrobeSymbols.Length; i++)
            {
                int symbol = i;
                int left = 30 + i * step;
                int top = laptopMode ? 371 : 321;
                var button = ButtonAt(card, "room.task.symbol" + i, left, top, step - 12, 152,
                    () => EnterWardrobeSymbol(symbol), fontSize: 28);
                var caption = button.GetComponentInChildren<TMP_Text>().rectTransform;
                caption.anchoredPosition = new Vector2(6, -99);
                caption.sizeDelta = new Vector2(step - 24, 43);
                Sticker(button.GetComponent<RectTransform>(), WardrobeSymbols[i], "Stamp button", (step - 91) / 2, 8, 84);
            }
        }

        private void EnterWardrobeSymbol(int symbol)
        {
            if (!wardrobeNoteRead || IsComplete(TrainingTask.Wardrobe)) return;
            wrongOrder = false;
            enteredSymbols[enteredCount++] = symbol;
            if (enteredCount == WardrobeOrder.Length)
            {
                for (int i = 0; i < enteredCount; i++) wrongOrder |= enteredSymbols[i] != WardrobeOrder[i];
                enteredCount = 0;
                if (!wrongOrder) CompleteTraining(TrainingTask.Wardrobe);
            }
            Show(Page.RoomTasks);
        }

        private void DrawCallMission(int x, int y, int width)
        {
            bool done = IsComplete(TrainingTask.Call);
            var card = FramedSurface(pageRoot, "Call challenge", x, y, width, laptopMode ? 638 : 857, Glass, Seam);
            Glyph(card, done ? Mark.Check : Mark.Window, 29, 24, 42, done ? Mint : Amber);
            Label(card, "Call title", T("room.task.callTitle"), 94, 17, width - 122, 59, 39, Cream, true);
            const int previewTop = 90;
            int previewHeight = laptopMode ? 338 : 448;
            var raw = Box(card, "Simulated camera preview", 29, previewTop, width - 58, previewHeight).gameObject.AddComponent<RawImage>();
            raw.texture = room.CaptureCallPreview();
            raw.raycastTarget = false;
            var frame = FramedSurface(card, "Preview frame label", 45, previewTop + 16,
                laptopMode ? 305 : 390, 46, Night, Seam);
            Label(frame, "Preview label", T("room.task.callPreview"), 13, 0, frame.rect.width - 26, 46, 22, Mint, true);

            string status = done ? "room.task.callDone" : SavedCurtainsClosed ? "room.task.callReady" :
                wardrobePhotoRead ? "room.task.callPhoto" : "room.task.callOpen";
            Label(card, "Call instructions", T(status), 33, previewTop + previewHeight + 13, width - 66,
                laptopMode ? 85 : 149, 34, done ? Mint : Cream, true);
            if (SavedCurtainsClosed && !done)
                ButtonAt(card, "room.task.callStart", 30, laptopMode ? 534 : 724, width - 60, laptopMode ? 77 : 98,
                    () =>
                    {
                        if (!SavedCurtainsClosed) return;
                        CompleteTraining(TrainingTask.Call);
                        Show(Page.RoomTasks);
                    }, true, fontSize: 33);
        }
    }
}
