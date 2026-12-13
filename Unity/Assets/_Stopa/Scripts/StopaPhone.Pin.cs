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
        private Sprite smudgeSprite;

        // Odtlačky sú na skle, nie v appke (C, R32): na klávesnici PIN jemne (25 %), pri zapnutej lampe zreteľne,
        // na stmavnutom displeji zreteľne aj bez lampy. Po 20 s bez dotyku displej stmavne, ťuknutie ho rozsvieti.
        private const float SmudgeFaint = .25f;
        private const float ScreenDimSeconds = 20f;
        private const float ScreenDimAlpha = .82f;
        private RectTransform glassLayer;
        private UnityEngine.UI.Image dimLayer;
        private readonly List<UnityEngine.UI.Image> glassSmudges = new List<UnityEngine.UI.Image>();
        private float lastPhoneInput;
        private bool screenDimmed;
        private bool wokeThisFrame;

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

        internal void RefreshPinSmudges() => SyncGlass();

        internal RectTransform PhoneFrame => fittedSurface;

        private void EnsureGlass()
        {
            if (glassLayer != null) return;
            dimLayer = Image(Box(phoneDisplay, "Screen dim", 0, 0, 992, 1800), new Color(0, 0, 0, 0));
            dimLayer.raycastTarget = false;
            glassLayer = Box(phoneDisplay, "Glass", 0, 0, 992, 1800);
            smudgeSprite ??= LoadSmudge();
            if (smudgeSprite == null) return;
            foreach (char digit in PhonePin.Code)
            {
                int value = digit - '0';
                float centerX = value == 0 ? PinColumns[1] : PinColumns[(value - 1) % 3];
                float centerY = value == 0 ? PinRows[3] : PinRows[(value - 1) / 3];
                var smudge = Image(Box(glassLayer, "Smudge " + digit, centerX - 86, centerY - 90, 164, 132),
                    new Color(1, 1, 1, 0), smudgeSprite);
                smudge.raycastTarget = false;
                glassSmudges.Add(smudge);
            }
        }

        // Vrstvy skla idú nad stránku, ale pod banner a hlásenia.
        private void LayerGlass()
        {
            if (laptopMode) return;
            EnsureGlass();
            dimLayer.rectTransform.SetAsLastSibling();
            glassLayer.SetAsLastSibling();
            SyncGlass();
        }

        private void WakeScreen()
        {
            lastPhoneInput = Time.unscaledTime;
            screenDimmed = false;
        }

        private void UpdateScreenDim()
        {
            wokeThisFrame = false;
            bool phoneOpen = !laptopMode && deviceMargin.gameObject.activeInHierarchy && fittedSurface.gameObject.activeInHierarchy;
            if (!phoneOpen || MenuOpen || DebriefOpen)
            {
                WakeScreen();
            }
            else if (TouchedPhone())
            {
                wokeThisFrame = screenDimmed;
                WakeScreen();
            }
            else if (Time.unscaledTime - lastPhoneInput >= ScreenDimSeconds)
                screenDimmed = true;
            SyncGlass();
        }

        private bool TouchedPhone()
        {
            if (Keyboard.current?.anyKey.wasPressedThisFrame == true) return true;
            var touch = Touchscreen.current?.primaryTouch;
            Vector2? point = null;
            if (touch?.press.wasPressedThisFrame == true) point = touch.position.ReadValue();
            else if (Mouse.current != null && (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.scroll.ReadValue().y != 0))
                point = Mouse.current.position.ReadValue();
            if (point == null) return false;
            var canvas = fittedSurface.GetComponentInParent<Canvas>();
            Camera eye = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            return RectTransformUtility.RectangleContainsScreenPoint(fittedSurface, point.Value, eye);
        }

        private void SyncGlass()
        {
            if (glassLayer == null) return;
            bool phoneOpen = !laptopMode && deviceMargin.gameObject.activeInHierarchy;
            float dimTarget = phoneOpen && screenDimmed ? ScreenDimAlpha : 0;
            var dim = dimLayer.color;
            dim.a = ReducedMotion ? dimTarget : Mathf.MoveTowards(dim.a, dimTarget, Time.unscaledDeltaTime * 2f);
            dimLayer.color = dim;
            dimLayer.raycastTarget = screenDimmed;
            float onPin = currentPage == Page.Pin ? (room != null && room.LampOn ? 1f : SmudgeFaint) : 0f;
            float smudgeAlpha = !phoneOpen || pin.Unlocked ? 0 : Mathf.Max(onPin, dim.a / ScreenDimAlpha);
            foreach (var smudge in glassSmudges)
            {
                var color = smudge.color;
                color.a = smudgeAlpha;
                smudge.color = color;
            }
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
