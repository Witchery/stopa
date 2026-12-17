using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private readonly PasswordChallenge passwordChallenge = new PasswordChallenge();
        private TMP_InputField passwordInput;

        private void DrawPasswordChallenge()
        {
            if (laptopMode)
                LaptopHeader("lab.password.title", "lab.subtitle");
            else
                Header("lab.password.title", "lab.subtitle", () => Show(Page.Lab), protectedBadge, Accent);

            var step = passwordChallenge.Step;
            bool weak = passwordChallenge.Level == PasswordLevel.Weak;
            var stage = ActivityStage("Password challenge", (int)step, 3, weak ? Backdrop(ColorFrom(0x3B2E32)) : Glass);
            if (step == PasswordChallengeStep.Result)
            {
                if (weak) DrawWeakPasswordResult(stage);
                else DrawPasswordSuccess(stage);
                if (weak)
                    ActivityAction("lab.password.replay", laptopMode ? 370 : 1225, PlayPasswordCutscene);
                ActivityAction("lab.retry", laptopMode ? 225 : 1057, RestartPasswordChallenge, !passwordChallenge.Completed);
                ActivityAction("lab.back", laptopMode ? 515 : 1393, () => Show(Page.Lab), passwordChallenge.Completed);
                return;
            }

            bool recall = step == PasswordChallengeStep.Recall;
            var sticker = Sticker(stage, recall ? ComicIcon.Shield : ComicIcon.Key, "Password sticker", 612, 82, 217);
            StartActivityAnimation(elapsed => sticker.localScale = Vector3.one * Pop(elapsed));
            Label(stage, "Step title", T(recall ? "lab.password.recall" : "lab.password.create"),
                44, 103, 560, 91, 61, Cream, true);
            Label(stage, "Step instructions", T(recall ? "lab.password.memory" : "lab.password.privacy"),
                44, 198, 555, 105, 39, Accented(ColorFrom(0xE4D7F2)));

            string placeholder = recall ? "lab.password.retype" : "lab.password.placeholder";
            passwordInput = BuildPasswordInput(stage, placeholder);
            var feedback = Label(stage, "Recall feedback", "", 46, 466, 780, 78, 42, Accented(ColorFrom(0xFFBFCC)), true);
            var submit = ButtonAt(pageRoot, "lab.password.confirm", laptopMode ? ToolsX : 60, laptopMode ? 228 : 1057,
                laptopMode ? ToolsWidth : 872, laptopMode ? 116 : 149, () => SubmitPassword(feedback), true);
            submit.interactable = false;
            passwordInput.onValueChanged.AddListener(value =>
            {
                submit.interactable = !string.IsNullOrWhiteSpace(value);
                feedback.text = "";
            });

            if (recall)
                ActivityAction("lab.password.restart", laptopMode ? 374 : 1225, RestartPasswordChallenge);
            if (laptopMode)
                LaptopAction("lab.back", 520, () => Show(Page.Lab));
        }

        private TMP_InputField BuildPasswordInput(RectTransform stage, string placeholder)
        {
            var panel = Panel(stage, "Password input", 44, 314, 784, 134, Color.white);
            panel.raycastTarget = true;
            var viewport = Box(panel.rectTransform, "Input viewport", 27, 12, 730, 110);
            viewport.gameObject.AddComponent<RectMask2D>();
            var field = panel.gameObject.AddComponent<TMP_InputField>();
            field.targetGraphic = panel;
            field.textViewport = viewport;
            field.textComponent = Label(viewport, "Characters", "", 0, 0, 730, 110, 52, Ink);
            field.textComponent.textWrappingMode = TextWrappingModes.NoWrap;
            field.placeholder = Label(viewport, "Prompt", T(placeholder), 0, 0, 730, 110, 42, Muted);
            field.contentType = TMP_InputField.ContentType.Password;
            field.restoreOriginalTextOnEscape = false;
            field.characterLimit = 96;
            field.customCaretColor = true;
            field.caretColor = Accent;
            return field;
        }

        private void SubmitPassword(TextMeshProUGUI feedback)
        {
            var result = passwordChallenge.Submit(passwordInput.text);
            if (result == PasswordSubmission.Missing) return;
            if (result == PasswordSubmission.Different)
            {
                passwordInput.text = "";
                feedback.text = T("lab.password.different");
                passwordInput.ActivateInputField();
                return;
            }

            if (passwordChallenge.Step == PasswordChallengeStep.Result)
            {
                RecordScore("2.2", passwordChallenge.Completed ? 100 : passwordChallenge.Level == PasswordLevel.Weak ? 0 : 50);
                if (passwordChallenge.Completed) CompleteTraining(TrainingTask.Password);
                SaveProgress();
            }
            Show(Page.Password);
            if (passwordChallenge.Level == PasswordLevel.Weak) PlayPasswordCutscene();
        }

        private void ClearPasswordView()
        {
            if (passwordInput != null)
            {
                passwordInput.SetTextWithoutNotify("");
                passwordInput.DeactivateInputField();
                passwordInput = null;
            }
        }

        private void ResetPasswordChallenge()
        {
            EndPasswordCutscene();
            ClearPasswordView();
            passwordChallenge.Reset();
        }

        private void RestartPasswordChallenge()
        {
            ResetPasswordChallenge();
            Show(Page.Password);
        }

        private void DrawPasswordSuccess(RectTransform stage)
        {
            bool strong = passwordChallenge.Completed;
            var sticker = Sticker(stage, strong ? ComicIcon.Shield : ComicIcon.Key, "Password outcome", 304, 78, 264);
            ActivityCaption(stage, "Strength", T(strong ? "lab.password.level.strong" : "lab.password.level.fair"),
                337, 70, Accented(ColorFrom(strong ? 0x9DEBD3u : 0xFFDA9Eu)));
            ActivityCaption(stage, "Advice", T(strong ? "lab.password.tip.strong" : "lab.password.tip.fair"),
                453, 102, Cream);
            AnimatePasswordStrength(stage, sticker, passwordChallenge.Level);
        }

        private void DrawWeakPasswordResult(RectTransform stage)
        {
            Sticker(stage, ComicIcon.Trickster, "Trickster", 283, 63, 306);
            ActivityCaption(stage, "Strength", T("lab.password.weak_title"), 355, 82, Accented(ColorFrom(0xFFADC5)));
            string tip = passwordChallenge.Issue switch
            {
                PasswordIssue.Short => "short",
                PasswordIssue.Common => "common",
                PasswordIssue.Repeated => "repeated",
                PasswordIssue.Sequence => "sequence",
                _ => "addWords"
            };
            ActivityCaption(stage, "Advice", T("lab.password.tip." + tip), 435, 116, Cream);
        }
    }
}
