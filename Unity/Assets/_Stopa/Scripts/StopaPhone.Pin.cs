using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Stopa
{
    // Zámka PIN ako na Androide (C, R20, R23, mockup 02-pin-odtlacky-C): bez OK a bez nápovedy.
    public sealed partial class StopaPhone
    {
        private const string PinSaveKey = "Stopa.ChatUnlocked";
        private const float PinErrorSeconds = 1.2f;
        private const float PinWaitSeconds = 30f;
        private const string SmudgeResource = "StopaUI/ui_pin_smudge";
        private static readonly Color PinNight = ColorFrom(0x0D1517);
        private static readonly Color PinKeyFill = ColorFrom(0x1C2729);
        private static readonly float[] PinColumns = { 228, 496, 763 };
        private static readonly float[] PinRows = { 846, 1042, 1238, 1434 };
        private const float PinKeySize = 188;

        private PhonePin pin;
        private string pinDigits = "";
        private float pinErrorUntil;
        private float pinWaitUntil;
        private int pinShownSeconds = -1;
        private TextMeshProUGUI pinTitle;
        private RectTransform pinDots;
        private CanvasGroup pinPad;
        private readonly List<GameObject> pinSmudges = new List<GameObject>();
        private Sprite smudgeSprite;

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

        private bool PinWaiting => Time.unscaledTime < pinWaitUntil;

        private void ShowPin()
        {
            IconLabel(pageRoot, "Lock icon", Icon.Lock, 456, 262, 80, Cream);
            pinTitle = Label(pageRoot, "PIN title", "", 60, 360, 872, 76, 46, Cream, false, TextAlignmentOptions.Center);
            pinDots = Box(pageRoot, "PIN dots", 0, 462, 992, 44);
            pinSmudges.Clear();

            var pad = Box(pageRoot, "PIN pad", 0, 0, 992, 1800);
            pinPad = pad.gameObject.AddComponent<CanvasGroup>();
            for (int i = 0; i < 9; i++)
            {
                int digit = i + 1;
                PinKey(pad, digit.ToString(), PinColumns[i % 3], PinRows[i / 3], () => AppendPinDigit(digit));
            }
            PinKey(pad, "0", PinColumns[1], PinRows[3], () => AppendPinDigit(0));
            var delete = PinKey(pad, Icon.Backspace.ToString(), PinColumns[2], PinRows[3], DeletePinDigit);
            delete.color = new Color(0, 0, 0, 0);
            var deleteGlyph = delete.transform.Find("Digit").GetComponent<TextMeshProUGUI>();
            if (iconFont != null) deleteGlyph.font = iconFont;
            deleteGlyph.fontSize = 64;

            Label(pageRoot, "Emergency call", T("live.pin.emergency"), 110, 1625, 460, 70, 36, ColorFrom(0xC9D3D1));
            var back = ButtonAt(pageRoot, "ui.back", 700, 1615, 200, 90, () => Show(Page.Lock), fontSize: 36);
            back.navigation = new Navigation { mode = Navigation.Mode.None };
            back.GetComponent<Image>().color = new Color(0, 0, 0, 0);
            var backCaption = back.transform.Find("Caption")?.GetComponent<TextMeshProUGUI>();
            if (backCaption != null) backCaption.color = Cream;

            firstButton = null;
            pinShownSeconds = -1;
            RefreshPin();
            RefreshPinSmudges();
        }

        private Image PinKey(RectTransform pad, string label, float centerX, float centerY, Action action)
        {
            float left = centerX - PinKeySize / 2, top = centerY - PinKeySize / 2;
            var key = Circle(pad, "PIN key " + label, left, top, PinKeySize, PinKeyFill);
            AddButton(key, () =>
            {
                if (!PinWaiting) action();
            }, false);
            key.GetComponent<Button>().navigation = new Navigation { mode = Navigation.Mode.None };
            if (char.IsDigit(label[0]) && PhonePin.Code.IndexOf(label[0]) >= 0)
            {
                smudgeSprite ??= LoadSmudge();
                if (smudgeSprite != null)
                {
                    var smudge = Image(Box(key.rectTransform, "Smudge", 8, 4, 164, 132), Color.white, smudgeSprite);
                    smudge.raycastTarget = false;
                    pinSmudges.Add(smudge.gameObject);
                }
            }
            var digit = Label(key.rectTransform, "Digit", label, 0, 0, PinKeySize, PinKeySize, 76, Cream, false,
                TextAlignmentOptions.Center);
            if (phoneLightFont != null && char.IsDigit(label[0])) digit.font = phoneLightFont;
            digit.raycastTarget = false;
            return key;
        }

        private static Sprite LoadSmudge()
        {
            var texture = Resources.Load<Texture2D>(SmudgeResource);
            return texture == null ? null
                : Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f));
        }

        // Odtlačky sú vidieť iba pri zapnutej lampe v izbe (R23).
        internal void RefreshPinSmudges()
        {
            bool visible = room != null && room.LampOn;
            foreach (var smudge in pinSmudges)
                if (smudge != null) smudge.SetActive(visible);
        }

        private void RefreshPin()
        {
            if (pinTitle == null || pinDots == null) return;
            for (int i = pinDots.childCount - 1; i >= 0; i--) Destroy(pinDots.GetChild(i).gameObject);
            for (int i = 0; i < 4; i++)
            {
                bool filled = i < pinDigits.Length;
                var dot = Circle(pinDots, "PIN dot", 375 + i * 76, 6, 32, filled ? Cream : ColorFrom(0xB5C2C0));
                if (!filled)
                    Circle(dot.rectTransform, "Hole", 3, 3, 26, PinNight);
            }
            pinShownSeconds = -1;
            UpdatePinTitle();
        }

        private void UpdatePinTitle()
        {
            if (pinTitle == null) return;
            if (PinWaiting)
            {
                int seconds = Mathf.CeilToInt(pinWaitUntil - Time.unscaledTime);
                if (seconds == pinShownSeconds) return;
                pinShownSeconds = seconds;
                pinTitle.text = string.Format(T("live.pin.wait"), seconds);
            }
            else
            {
                pinShownSeconds = -1;
                pinTitle.text = T(Time.unscaledTime < pinErrorUntil ? "pin.incorrect" : "pin.title");
            }
            if (pinPad != null)
            {
                pinPad.alpha = PinWaiting ? .35f : 1;
                pinPad.interactable = !PinWaiting;
            }
        }

        // Volá sa každý snímok, kým je otvorená zámka PIN: zatrasenie bodiek a odpočet čakania.
        private void UpdatePin()
        {
            if (laptopMode || currentPage != Page.Pin || pinTitle == null || pinDots == null) return;
            float shake = pinErrorUntil - Time.unscaledTime;
            float offset = shake > 0 && !ReducedMotion
                ? Mathf.Sin(shake * 52f) * 22f * Mathf.Clamp01(shake / PinErrorSeconds) : 0;
            pinDots.anchoredPosition = new Vector2(offset, pinDots.anchoredPosition.y);
            UpdatePinTitle();
        }

        private void ReadPinKeyboard()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || PinWaiting) return;
            for (int i = 0; i < DigitKeys.Length; i++)
            {
                if (keyboard[DigitKeys[i]].wasPressedThisFrame || keyboard[KeypadKeys[i]].wasPressedThisFrame)
                    AppendPinDigit(i);
            }
            if (keyboard.backspaceKey.wasPressedThisFrame) DeletePinDigit();
        }

        private void AppendPinDigit(int digit)
        {
            if (pinDigits.Length == 4 || PinWaiting) return;
            pinDigits += (char)('0' + digit);
            if (pinDigits.Length == 4) SubmitPin();
            else RefreshPin();
        }

        private void DeletePinDigit()
        {
            if (pinDigits.Length == 0) return;
            pinDigits = pinDigits.Substring(0, pinDigits.Length - 1);
            RefreshPin();
        }

        private void SubmitPin()
        {
            PinAttempt attempt = pin.Attempt(pinDigits);
            pinDigits = "";
            if (attempt != PinAttempt.Unlocked)
            {
                pinErrorUntil = Time.unscaledTime + PinErrorSeconds;
                if (pin.MustWait) pinWaitUntil = Time.unscaledTime + PinWaitSeconds;
                RefreshPin();
                return;
            }
            pinErrorUntil = 0;
            OpenAfterUnlock();
        }
    }
}
