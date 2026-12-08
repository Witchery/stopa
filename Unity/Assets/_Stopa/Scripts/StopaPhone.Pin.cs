using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private const string PinSaveKey = "Stopa.ChatUnlocked";
        private bool pinLessonPending;
        private bool pinLessonWrong;
        private PhonePin pin;
        private string pinDigits = "";
        private string pinFeedbackKey;
        private TextMeshProUGUI pinFeedback;
        private TextMeshProUGUI[] pinSlots;

        private static readonly Key[] DigitKeys =
        {
            Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4,
            Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
        };

        private static readonly Key[] KeypadKeys =
        {
            Key.Numpad0, Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4,
            Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9
        };

        internal void SeePhoneNote()
        {
            if (pin.NoteSeen || pin.Unlocked) return;
            pin.ReadNote();
            pinFeedbackKey = null;
            if (currentPage == Page.Pin && !laptopMode) RefreshPin();
        }

        internal void SetPhoneFront(bool visible)
        {
            if (!laptopMode) fittedSurface.gameObject.SetActive(visible);
        }

        private void ShowPin()
        {
            ButtonAt(pageRoot, "ui.home", 61, 139, 186, 85, () => Show(Page.Home), fontSize: 30)
                .navigation = new Navigation { mode = Navigation.Mode.None };
            if (room.CanInspectPhone)
                ButtonAt(pageRoot, "pin.flip", 640, 139, 285, 85, room.FlipPhone, fontSize: 33);
            else
                Label(pageRoot, "PIN fallback", T("pin.fallback"), 260, 139, 670, 85, 32, Ink, true);
            AppGlyph(pageRoot, "app.chat.name", 416, 220, 160);
            Label(pageRoot, "Locked chat title", T("app.chat.name"), 60, 409, 872, 96, 70, Ink,
                true, TextAlignmentOptions.Center);
            Label(pageRoot, "PIN label", T("pin.title"), 60, 513, 872, 68, 45, Muted, false,
                TextAlignmentOptions.Center);

            pinSlots = new TextMeshProUGUI[4];
            for (int i = 0; i < pinSlots.Length; i++)
            {
                var slot = FramedSurface(pageRoot, "PIN slot", 207 + 150 * i, 620, 128, 108,
                    ColorFrom(0xF9FBF7), ColorFrom(0xAFC9C0));
                pinSlots[i] = Label(slot, "PIN mark", "", 0, 0, 128, 108, 56, Ink,
                    true, TextAlignmentOptions.Center);
            }
            pinFeedback = Label(pageRoot, "PIN feedback", "", 71, 733, 850, 105, 42, Muted,
                true, TextAlignmentOptions.Center);

            for (int i = 0; i < 9; i++)
            {
                int digit = i + 1;
                PinKey(digit.ToString(), i % 3, i / 3, () => AppendPinDigit(digit), true);
            }
            PinKey("pin.delete", 0, 3, DeletePinDigit);
            PinKey("0", 1, 3, () => AppendPinDigit(0), true);
            PinKey("pin.ok", 2, 3, SubmitPin, primary: true);
            firstButton = null;
            RefreshPin();
        }

        private void PinKey(string caption, int column, int row, Action action, bool literal = false, bool primary = false)
        {
            ButtonAt(pageRoot, caption, 84 + column * 278, 893 + row * 195, 268, 173, action,
                primary, literal, fontSize: literal ? 68 : 45)
                .navigation = new Navigation { mode = Navigation.Mode.None };
        }

        private void RefreshPin()
        {
            if (pinFeedback == null || pinSlots == null) return;
            for (int i = 0; i < pinSlots.Length; i++)
                pinSlots[i].text = i < pinDigits.Length ? "●" : "·";
            pinFeedback.text = T(pinFeedbackKey ?? (pin.NoteSeen ? "pin.prompt" : "pin.note"));
            pinFeedback.color = pinFeedbackKey == "pin.incorrect" ? Warning : Muted;
        }

        private void ReadPinKeyboard()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            for (int i = 0; i < DigitKeys.Length; i++)
            {
                if (keyboard[DigitKeys[i]].wasPressedThisFrame || keyboard[KeypadKeys[i]].wasPressedThisFrame)
                    AppendPinDigit(i);
            }
            if (keyboard.backspaceKey.wasPressedThisFrame) DeletePinDigit();
            if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
                SubmitPin();
        }

        private void AppendPinDigit(int digit)
        {
            if (pinDigits.Length == 4) return;
            pinDigits += (char)('0' + digit);
            pinFeedbackKey = null;
            RefreshPin();
        }

        private void DeletePinDigit()
        {
            if (pinDigits.Length == 0) return;
            pinDigits = pinDigits.Substring(0, pinDigits.Length - 1);
            pinFeedbackKey = null;
            RefreshPin();
        }

        private void SubmitPin()
        {
            if (pinDigits.Length != 4) return;
            PinAttempt attempt = pin.Attempt(pinDigits);
            pinDigits = "";
            if (attempt != PinAttempt.Unlocked)
            {
                pinFeedbackKey = attempt == PinAttempt.ReadNote ? "pin.note" : "pin.incorrect";
                RefreshPin();
                return;
            }
            pinFeedbackKey = null;
            pinLessonPending = true;
            PlayerPrefs.SetInt(PinSaveKey, 1);
            SaveProgress();
            OpenChat();
        }

        private void DrawPinLesson()
        {
            if (laptopMode) LaptopHeader("pin.lesson.title", "app.chat.short");
            else Header("pin.lesson.title", "app.chat.short", () => Show(Page.Home), null, Accent);
            var stage = ActivityStage("PIN lesson", 0, 1, Glass);
            Sticker(stage, ComicIcon.Key, "PIN lesson icon", 324, 58, 206);
            ActivityCaption(stage, "PIN lesson question", T("lesson.pin.prompt"), 276, 137, Cream);
            if (pinLessonWrong)
                ActivityCaption(stage, "PIN lesson feedback", T("lesson.pin.wrong"), 418, 130, Amber);
            ActivityAction("lesson.pin.first", laptopMode ? 255 : 1057, () =>
            {
                pinLessonWrong = true;
                Show(Page.PinLesson);
            });
            ActivityAction("lesson.pin.second", laptopMode ? 402 : 1225, () =>
            {
                pinLessonPending = pinLessonWrong = false;
                SaveProgress();
                OpenChat();
            }, true);
        }
    }
}
