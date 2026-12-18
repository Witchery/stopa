using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private const string ComicAtlasResource = "StopaUI/comic-stickers";
        private Texture2D comicAtlas;
        private SafetyDeck safetyDeck;
        private SafetyDeck storySafetyDeck;
        private bool storyCardsCompleted;
        private SafetyDeck CurrentSafetyDeck => currentPage == Page.Guide ? safetyDeck : storySafetyDeck;
        private Action<float> activityAnimation;
        private float animationTime;
        private float activityDuration;
        private RectTransform debriefOverlay;
        private RectTransform debriefFit;
        private RectTransform debriefSurface;
        private RectTransform debriefContent;

        internal bool DebriefOpen => debriefOverlay != null && debriefOverlay.gameObject.activeSelf;

        private void ShowDebrief()
        {
            ClearToast();
            if (debriefOverlay == null)
            {
                debriefOverlay = Child((RectTransform)gameInput.transform, "Debrief overlay");
                Stretch(debriefOverlay);
                Image(debriefOverlay, new Color(.02f, .04f, .06f, .88f)).raycastTarget = true;
                debriefFit = Child(debriefOverlay, "Debrief fit");
                Stretch(debriefFit);
                debriefFit.anchorMin = new Vector2(.02f, .03f);
                debriefFit.anchorMax = new Vector2(.98f, .97f);
                var fitter = debriefFit.gameObject.AddComponent<AspectRatioFitter>();
                fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                fitter.aspectRatio = 1680f / 1000f;
                debriefSurface = Child(debriefFit, "Debrief surface");
                debriefSurface.anchorMin = debriefSurface.anchorMax = debriefSurface.pivot = new Vector2(0.5f, 0.5f);
                debriefSurface.sizeDelta = new Vector2(1680, 1000);
            }
            debriefOverlay.SetAsLastSibling();
            debriefOverlay.gameObject.SetActive(true);
            if (debriefContent != null) Destroy(debriefContent.gameObject);
            debriefContent = Box(debriefSurface, "Debrief", 0, 0, 1680, 1000);
            Fill(debriefContent, "Debrief paper", Paper);

            var (savedRoot, savedLaptop, savedFirst, savedScroll) = (pageRoot, laptopMode, firstButton, activeScroll);
            pageRoot = debriefContent;
            laptopMode = true;
            DrawOutcome();
            ButtonAt(pageRoot, "live.debrief.close", ToolsX, 630, ToolsWidth, 110, CloseDebrief, fontSize: 34);
            var focus = firstButton;
            var scroll = activeScroll;
            (pageRoot, laptopMode, firstButton, activeScroll) = (savedRoot, savedLaptop, savedFirst, savedScroll);

            if (scroll != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(scroll.content);
                scroll.verticalNormalizedPosition = 1;
            }
            ResizePhone();
            if (!MenuOpen && UnityEngine.EventSystems.EventSystem.current != null)
                UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(focus != null ? focus.gameObject : null);
        }

        private void CloseDebrief()
        {
            if (!DebriefOpen) return;
            debriefOverlay.gameObject.SetActive(false);
            room.RefreshLabels();
            if (deviceMargin.gameObject.activeSelf) Show(currentPage);
        }

        private void DrawOutcome()
        {
            if (laptopMode)
                LaptopHeader("debrief.title", "m08.title");
            else
                Header("debrief.title", "m08.title", () => Show(Page.Home), chatIcon, Accent);

            ActionEvaluation eval = run.Evaluation;
            bool compromised = eval.Score == 0;
            int x = laptopMode ? MainX : 60;
            int width = laptopMode ? 900 : 872;
            int listY = laptopMode ? 210 : 345;
            int listH = laptopMode ? 700 : 1070;

            var list = Scroll(pageRoot, x, listY, width, listH);

            var scoreRow = Row(list, 118);
            var badge = FramedSurface(scoreRow, "Debrief score", 0, 0, width - 16, 104,
                compromised ? ColorFrom(0x3A2D32) : Glass,
                compromised ? Warning : Seam);
            Label(badge, "Indicator label",
                string.Format(T("debrief.indicator"), eval.Indicator, eval.Points, eval.MaxPoints, eval.Score),
                28, 12, width - 72, 80, laptopMode ? 33 : 38, compromised ? ColorFrom(0xFFC3A8) : Mint, true);

            DrawDebriefCard(list, width - 16, "debrief.heading.did", T(eval.Debrief.DidKey), Amber);
            DrawDebriefCard(list, width - 16, "debrief.heading.caused", T(eval.Debrief.CausedKey),
                compromised ? ColorFrom(0xFFC3A8) : Cream);
            DrawDebriefCard(list, width - 16, "debrief.heading.protect", T(eval.Debrief.ProtectKey), Mint);

            string messages = string.Join(" / ", run.PlayerTexts("chat_dominik"));
            if (messages.Length > 0)
                DrawDebriefCard(list, width - 16, "live.debrief.messages", messages, Amber);

            string summary = FormatRecordedActions(run.Core);
            if (!string.IsNullOrEmpty(summary))
                DrawDebriefCard(list, width - 16, "debrief.heading.actions", summary, Mist);

            string pinStory = string.Format(T(pin.Unlocked ? "live.debrief.pin.unlocked" : "live.debrief.pin.locked"),
                pin.Attempts);
            DrawDebriefCard(list, width - 16, "live.debrief.pin.title", pinStory + "\n\n" + T("live.debrief.pin.protect"), Mist);

            string nextLabel = storyCardsCompleted ? "story.toTraining"
                : storySafetyDeck == null ? "ui.result.card" : "story.continueCards";
            if (laptopMode)
            {
                firstButton = ButtonAt(pageRoot, nextLabel, ToolsX, 224, ToolsWidth, 118, () =>
                {
                    storySafetyDeck ??= new SafetyDeck(false);
                    OpenOnLaptop(storyCardsCompleted ? Page.Lab : Page.Card);
                }, true, fontSize: 34);
                ButtonAt(pageRoot, "debrief.retry", ToolsX, 366, ToolsWidth, 110, RestartM08, fontSize: 34);
                ButtonAt(pageRoot, "report.title", ToolsX, 498, ToolsWidth, 110, () => OpenOnLaptop(Page.Report), fontSize: 34);
            }
            else
            {
                firstButton = ButtonAt(pageRoot, nextLabel, 60, 1448, 872, 126, () => OpenSafetyCards(false), true, fontSize: 40);
                ButtonAt(pageRoot, "debrief.retry", 60, 1592, 872, 116, RestartM08, fontSize: 38);
            }
        }

        private void DrawDebriefCard(RectTransform list, int width, string headingKey, string bodyText, Color accent)
        {
            var probe = Label(list, "Measure", bodyText, 0, 0, width - 56, 1, laptopMode ? 30 : 37, Cream);
            float bodyH = Mathf.Ceil(probe.GetPreferredValues(bodyText, width - 64, 10000).y) + 14;
            Destroy(probe.gameObject);
            float cardH = Math.Max(148f, bodyH + 84f);
            var row = Row(list, cardH + 14f);
            var card = FramedSurface(row, headingKey, 0, 0, width, cardH, Glass, Seam);
            Label(card, "Heading", T(headingKey), 28, 16, width - 56, 48, laptopMode ? 28 : 34, accent, true);
            Label(card, "Body", bodyText, 28, 68, width - 56, bodyH + 8, laptopMode ? 30 : 37, Cream,
                alignment: TextAlignmentOptions.TopLeft);
        }

        private string FormatRecordedActions(ActionScenarioRun scenarioRun)
        {
            var names = new System.Collections.Generic.List<string>();
            var list = scenarioRun.Evidence;
            for (int i = 0; i < list.Count; i++)
            {
                if (!scenarioRun.Definition.TryGetAction(list[i].ActionId, out var def)) continue;
                names.Add(T(def.LabelKey));
            }
            return string.Join(" → ", names);
        }

        private void AnimateOutcome(RectTransform stage, OutcomeBeat beat)
        {
            var left = Sticker(stage, beat.Left, "Left actor", 62, 104, 300);
            var right = Sticker(stage, beat.Right, "Right actor", 514, 104, 300);
            var leftFade = left.gameObject.AddComponent<CanvasGroup>();
            RectTransform token = null;
            RectTransform[] messages = null;
            if (beat.Motion is OutcomeMotion.Transfer or OutcomeMotion.Block)
                token = Sticker(stage, ComicIcon.Code, "Code token", 215, 192, 174);
            if (beat.Motion == OutcomeMotion.Spread)
            {
                messages = new RectTransform[3];
                for (int i = 0; i < messages.Length; i++)
                {
                    var bubble = Panel(stage, "Flying message", 282, 232, 143, 82,
                        i == 1 ? ColorFrom(0xFFD6A0) : ColorFrom(0xB7E4DD));
                    messages[i] = bubble.rectTransform;
                    Label(messages[i], "Message marks", "· · ·", 0, 0, 143, 78, 47, Ink, true,
                        TextAlignmentOptions.Center);
                }
            }

            StartActivityAnimation(elapsed =>
            {
                left.localScale = Vector3.one * Pop(elapsed);
                right.localScale = Vector3.one * Pop(elapsed - 0.14f);
                float progress = Mathf.SmoothStep(0, 1, Mathf.Clamp01((elapsed - 0.32f) / 0.84f));
                float arc = Mathf.Sin(progress * Mathf.PI);
                switch (beat.Motion)
                {
                    case OutcomeMotion.Transfer:
                        token.anchoredPosition = new Vector2(Mathf.Lerp(219, 584, progress), -207 + arc * 107);
                        break;
                    case OutcomeMotion.Block:
                        token.anchoredPosition = new Vector2(219 + arc * 208, -205 + arc * 69);
                        right.localRotation = Quaternion.Euler(0, 0, -arc * 12);
                        break;
                    case OutcomeMotion.Takeover:
                        right.anchoredPosition = new Vector2(Mathf.Lerp(514, 256, progress), -104);
                        leftFade.alpha = Mathf.Lerp(1, 0.18f, progress);
                        break;
                    case OutcomeMotion.Celebrate:
                    case OutcomeMotion.Verify:
                        right.anchoredPosition = new Vector2(514 - arc * 52, -104 + arc * 61);
                        right.localRotation = Quaternion.Euler(0, 0, arc * 13);
                        break;
                    case OutcomeMotion.Spread:
                        for (int i = 0; i < messages.Length; i++)
                        {
                            float travel = Mathf.SmoothStep(0, 1, Mathf.Clamp01((elapsed - 0.38f - i * 0.13f) / 0.62f));
                            messages[i].localScale = Vector3.one * Mathf.Lerp(0, 1, travel);
                            messages[i].anchoredPosition = new Vector2(245 + travel * (105 + i * 92),
                                -242 + travel * (120 - i * 82));
                        }
                        break;
                }
            });
        }

        private void OpenSafetyCards(bool training)
        {
            if (training)
            {
                safetyDeck = new SafetyDeck(true);
                Show(Page.Guide);
            }
            else if (storyCardsCompleted)
                Show(Page.Lab);
            else
            {
                storySafetyDeck ??= new SafetyDeck(false);
                Show(Page.Card);
            }
        }

        private void DrawSafetyCards(bool training)
        {
            var deck = CurrentSafetyDeck;
            Action back = () => Show(Page.Lab);
            if (laptopMode)
                LaptopHeader("lab.guide.title", training ? "lab.subtitle" : "m08.title");
            else
                Header("lab.guide.title", training ? "lab.nav" : "app.chat.name", back, protectedBadge, Accent);
            string topic = "lesson." + deck.Topic;
            bool answered = deck.Correct.HasValue;
            bool correct = deck.Correct == true;
            Color background = answered
                ? Backdrop(ColorFrom(correct ? 0x174643u : 0x483138u))
                : Glass;
            var stage = ActivityStage("Safety card stage", deck.Index, deck.Count, background);
            ComicIcon icon = answered ? (correct ? ComicIcon.Shield : ComicIcon.Trickster) : deck.Icon;
            var illustration = Sticker(stage, icon, "Card illustration", 256, 83, 360);
            ActivityCaption(stage, "Card message", T(topic + (answered ? (correct ? ".correct" : ".wrong") : ".prompt")),
                420, 123, Cream);
            StartActivityAnimation(elapsed =>
            {
                illustration.localScale = Vector3.one * Pop(elapsed);
                if (answered)
                {
                    float motion = Mathf.Clamp01(elapsed / 0.82f);
                    float recoil = Mathf.Sin(motion * Mathf.PI * (correct ? 1 : 4)) * (1 - motion);
                    illustration.anchoredPosition = new Vector2(256 + (correct ? 0 : recoil * 39),
                        -83 + (correct ? recoil * 107 : 0));
                }
            });

            float first = laptopMode ? 228 : 1040;
            float second = laptopMode ? 368 : 1208;
            if (!answered)
            {
                ActivityAction(topic + ".first", first, () => AnswerCard(0));
                ActivityAction(topic + ".second", second, () => AnswerCard(1));
            }
            else if (correct)
            {
                ActivityAction(deck.Finished ? "story.toTraining" : "lesson.nextCard", first,
                    deck.Finished ? () => Show(Page.Lab) : AdvanceCard, true);
            }
            else
            {
                ActivityAction("lab.retry", first, RetryCard, true);
            }

            if (laptopMode && !deck.Finished)
                LaptopAction("lab.back", 683, back);
        }

        private void AnswerCard(int option)
        {
            var deck = CurrentSafetyDeck;
            deck.Answer(option);
            if (deck.Finished)
            {
                if (currentPage == Page.Guide) CompleteTraining(TrainingTask.Cards);
                else
                {
                    storyCardsCompleted = true;
                    SaveProgress();
                }
            }
            Show(currentPage);
        }

        private void RetryCard()
        {
            CurrentSafetyDeck.Retry();
            Show(currentPage);
        }

        private void AdvanceCard()
        {
            if (CurrentSafetyDeck.Advance()) Show(currentPage);
        }

        private void ActivityAction(string label, float y, Action action, bool primary = false)
        {
            if (laptopMode)
                LaptopAction(label, y, action, primary);
            else
                ButtonAt(pageRoot, label, 60, y, 872, 149, action, primary);
        }

        private RectTransform ActivityStage(string name, int index, int count, Color background)
        {
            var stage = Panel(pageRoot, name, laptopMode ? MainX : 60, laptopMode ? 221 : 342,
                872, 590, background).rectTransform;
            Panel(stage, "Stage center", 23, 89, 826, 311, LightTheme ? new Color(0, 0, 0, .03f) : new Color(1, 1, 1, 0.048f));
            Label(stage, "Step", $"{index + 1} / {count}", 31, 13, 192, 64, 33, Mist, true);
            for (int i = 0; i < count; i++)
                Panel(stage, "Step dot", 654 + i * 42, 36, 25, 14, i <= index ? Amber : Seam);
            return stage;
        }

        private void ActivityCaption(RectTransform stage, string name, string text, float y, float height, Color color)
        {
            var caption = Label(stage, name, text, 37, y, 798, height, 56, color, true, TextAlignmentOptions.Center);
            caption.enableAutoSizing = true;
            caption.fontSizeMin = 39;
            caption.fontSizeMax = 56;
        }

        private RectTransform Sticker(RectTransform parent, ComicIcon icon, string name, float x, float y, float size)
        {
            RectTransform rect = Box(parent, name, x, y, size, size);
            if (comicAtlas == null)
            {
                var fallback = icon == ComicIcon.Shield ? protectedBadge : icon == ComicIcon.Trickster ? compromisedBadge : chatIcon;
                Image(rect, Color.white, fallback);
                return rect;
            }
            int slot = (int)icon;
            const float cellWidth = 1f / 3;
            var image = rect.gameObject.AddComponent<RawImage>();
            image.texture = comicAtlas;
            image.uvRect = new Rect(slot % 3 * cellWidth, slot < 3 ? 0.5f : 0f, cellWidth, 0.5f);
            image.raycastTarget = false;
            return rect;
        }

        private void AnimateScanTrace(RectTransform parent, float y, float x = 23, float width = 826)
        {
            var track = Panel(parent, "Scan track", x, y, width, 10, ColorFrom(0xD9E6E4));
            var beam = Panel(track.rectTransform, "Scan beam", 0, 0, 172, 10, ColorFrom(0x2C9E88));
            StartActivityAnimation(elapsed =>
            {
                float progress = Mathf.SmoothStep(0, 1, Mathf.Clamp01(elapsed / 0.63f));
                beam.rectTransform.anchoredPosition = new Vector2(progress * (width - 172), 0);
                beam.color = Color.Lerp(ColorFrom(0x2C9E88), ColorFrom(0x76CCB6), progress);
            });
        }

        private void AnimatePasswordStrength(RectTransform stage, RectTransform sticker, PasswordLevel level)
        {
            Color tint = Accented(ColorFrom(level == PasswordLevel.Strong ? 0x74DABBu : 0xF5C47Eu));
            var fills = new RectTransform[(int)level];
            for (int i = 0; i < 3; i++)
            {
                var track = Panel(stage, "Strength track", 45 + i * 267, 419, 247, 24, Seam);
                if (i < fills.Length)
                    fills[i] = Panel(track.rectTransform, "Strength fill", 0, 0, 247, 24, tint).rectTransform;
            }

            StartActivityAnimation(elapsed =>
            {
                float rise = Mathf.Sin(Mathf.Clamp01(elapsed / 0.74f) * Mathf.PI);
                sticker.localScale = Vector3.one * Pop(elapsed);
                sticker.anchoredPosition = new Vector2(304, -78 + 32 * rise);
                for (int i = 0; i < fills.Length; i++)
                {
                    float progress = Mathf.SmoothStep(0, 1, Mathf.Clamp01((elapsed - i * 0.13f) / 0.42f));
                    fills[i].localScale = new Vector3(progress, 1, 1);
                }
            });
        }

        private void StartActivityAnimation(Action<float> paint, float duration = 1.5f)
        {
            if (ReducedMotion)
            {
                paint(duration);
                return;
            }
            activityAnimation = paint;
            animationTime = 0;
            activityDuration = duration;
            paint(0);
        }

        private void UpdateActivityAnimation()
        {
            if (activityAnimation == null || MenuOpen || !pageRoot.gameObject.activeInHierarchy
                || (laptopMode && !laptopWindow.gameObject.activeInHierarchy)) return;
            animationTime += Time.unscaledDeltaTime;
            activityAnimation(Mathf.Min(animationTime, activityDuration));
            if (animationTime >= activityDuration) activityAnimation = null;
        }

        private static float Pop(float time)
        {
            float progress = Mathf.Clamp01(time / 0.58f);
            return Mathf.SmoothStep(0.66f, 1f, progress) + Mathf.Sin(progress * Mathf.PI) * 0.16f;
        }
    }
}
