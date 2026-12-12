using System;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stopa
{
    /// <summary>
    /// Chat replies as typed text instead of premade buttons. The message goes through
    /// <see cref="FreeTextRouter"/> (rules → local model → keywords) and becomes the same action
    /// or choice the buttons used to send, so scoring, evidence and debriefs stay unchanged.
    /// Typed text is shown in the chat but is never saved or exported.
    /// </summary>
    public sealed partial class StopaPhone
    {
        private const int FreeTextLimit = 280;
        private readonly Dictionary<string, string> freeTextDrafts = new Dictionary<string, string>();
        private readonly Dictionary<string, FreeTextConfig> freeTextConfigs = new Dictionary<string, FreeTextConfig>();
        private readonly Dictionary<string, string> nikoTyped = new Dictionary<string, string>();
        private readonly List<(string field, string text, string replyKey)> nikoUnclear = new List<(string, string, string)>();
        private IReplyInterpreter replyModel;
        private bool replyModelSearched;
        private string freeTextPendingChannel;
        private string freeTextPendingText;
        private CancellationTokenSource freeTextCancel;

        private bool FreeTextPending => freeTextPendingChannel != null;

        private IReplyInterpreter ReplyModel
        {
            get
            {
                if (replyModel == null && !replyModelSearched)
                {
                    replyModelSearched = true;
                    foreach (var behaviour in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
                        if (behaviour is IReplyInterpreter interpreter)
                        {
                            replyModel = interpreter;
                            break;
                        }
                }
                return replyModel;
            }
        }

        private FreeTextConfig FreeTextFor(string resourcePath)
        {
            if (!freeTextConfigs.TryGetValue(resourcePath, out var config))
            {
                var asset = Resources.Load<TextAsset>(resourcePath);
                config = FreeTextConfig.Parse(asset != null ? asset.text : "{}");
                freeTextConfigs.Add(resourcePath, config);
            }
            return config;
        }

        private string Language => inEnglish ? "en" : "sk";

        // ---------- UI ----------

        /// <summary>Text field + send button (+ optional paste chip). Rebuilt on every Show, the draft survives.</summary>
        private void FreeTextBar(RectTransform parent, string channel, float x, float y, float width, float fieldHeight,
            float buttonHeight, Action<string> submit, string pasteKey = null, string pasteText = null, float fontSize = 40)
        {
            bool pending = freeTextPendingChannel == channel;
            var panel = Panel(parent, "Reply input", x, y, width, fieldHeight, Color.white);
            panel.raycastTarget = true;
            var viewport = Box(panel.rectTransform, "Input viewport", 26, 14, width - 52, fieldHeight - 28);
            viewport.gameObject.AddComponent<RectMask2D>();
            var field = panel.gameObject.AddComponent<TMP_InputField>();
            field.targetGraphic = panel;
            field.textViewport = viewport;
            field.textComponent = Label(viewport, "Typed text", "", 0, 0, width - 52, fieldHeight - 28, fontSize, Ink,
                alignment: TextAlignmentOptions.TopLeft);
            field.placeholder = Label(viewport, "Prompt", T(pending ? "chat.freetext.sending" : "chat.freetext.placeholder"),
                0, 0, width - 52, fieldHeight - 28, fontSize * .9f, Muted, alignment: TextAlignmentOptions.TopLeft);
            field.lineType = TMP_InputField.LineType.MultiLineSubmit;
            field.characterLimit = FreeTextLimit;
            field.richText = false;
            field.restoreOriginalTextOnEscape = false;
            field.customCaretColor = true;
            field.caretColor = Accent;
            field.SetTextWithoutNotify(pending ? freeTextPendingText : freeTextDrafts.TryGetValue(channel, out var draft) ? draft : "");
            field.interactable = !pending;
            field.onValueChanged.AddListener(value => freeTextDrafts[channel] = value);
            field.onSubmit.AddListener(value => submit(value));

            float rowY = y + fieldHeight + 14;
            float sendX = x;
            float sendWidth = width;
            if (pasteKey != null && !pending)
            {
                float pasteWidth = Mathf.Round(width * .36f);
                ButtonAt(parent, pasteKey, x, rowY, pasteWidth, buttonHeight, () =>
                {
                    string current = field.text;
                    field.text = string.IsNullOrWhiteSpace(current) ? pasteText : current.TrimEnd() + " " + pasteText;
                    field.ActivateInputField();
                    field.MoveTextEnd(false);
                }, fontSize: fontSize * .8f);
                sendX += pasteWidth + 16;
                sendWidth -= pasteWidth + 16;
            }
            var send = ButtonAt(parent, pending ? "chat.freetext.sending" : "chat.freetext.send", sendX, rowY, sendWidth,
                buttonHeight, () => submit(field.text), true, fontSize: fontSize * .85f);
            send.interactable = !pending;
        }

        // ---------- M08 ----------

        private void M08FreeTextBar(string channel, float x, float y, float width, float fieldHeight, float buttonHeight,
            float fontSize)
        {
            bool offerPaste = channel == "chat_dominik" && run.CodeCopied;
            FreeTextBar(pageRoot, channel, x, y, width, fieldHeight, buttonHeight, text => SubmitM08FreeText(channel, text),
                offerPaste ? "chat.freetext.paste" : null, offerPaste ? T("m08.msg.code_sent") : null, fontSize);
        }

        private List<string> M08ReplyLabels(string channel)
        {
            var labels = new List<string>();
            var actions = m08Scenario.Actions;
            for (int i = 0; i < actions.Count; i++)
            {
                var action = actions[i];
                if (action.Channel != channel || action.Kind != "reply" || run.Core.HasAction(action.Id)) continue;
                if (action.Id == "send_code" && run.DominikClosed) continue;
                labels.Add(action.Id);
            }
            return labels;
        }

        private List<string> ChannelContext(ActionScenarioRun scenarioRun, string channel, int count = 3)
        {
            var context = new List<string>();
            var events = scenarioRun.FiredEvents;
            for (int i = events.Count - 1; i >= 0 && context.Count < count; i--)
                if (events[i].Channel == channel && events[i].Kind == "chat_reply")
                    context.Insert(0, T(events[i].TextKey));
            return context;
        }

        private async void SubmitM08FreeText(string channel, string text)
        {
            text = (text ?? "").Trim();
            if (FreeTextPending || text.Length == 0 || run.Completed) return;
            if (!pin.Unlocked)
            {
                OpenChat();
                return;
            }

            var startedRun = run;
            var labels = M08ReplyLabels(channel);
            var request = new ReplyRequest("m08", channel, Language, ChannelContext(run.Core, channel), labels, text);
            var decision = await DecideFreeText(channel, request, "StopaScenarios/m08");
            if (this == null || run != startedRun || run.Completed) return;

            ScenarioActionDef def = null;
            List<FiredEvent> immediate = null;
            bool performed = decision.Label != null && run.Perform(decision.Label, out def, out immediate, text);
            if (performed)
            {
                if (def != null && !string.IsNullOrEmpty(def.Leak)) leaks.Add(def.Leak);
                HandleM08Events(immediate, false);
            }
            else
            {
                // Not understood → the other person reacts; understood but no longer possible → no reaction.
                string replyKey = decision.Label == null && labels.Count > 0
                    ? FreeTextFor("StopaScenarios/m08").Channel(channel).UnclearKey : null;
                run.Core.AddFreeTextExchange(channel, text, replyKey, "app.chat.name", 1.4f);
            }
            SaveProgress();
            if (currentPage == Page.Chat) Show(Page.Chat);
        }

        // ---------- M11 ----------

        private void NikoFreeTextBar(string field, int x, int w, int actionY, int actionHeight, int gap)
        {
            const string channel = "niko";
            FreeTextBar(pageRoot, channel, x, actionY, w, actionHeight * 2 + gap - 14, actionHeight,
                text => SubmitNikoFreeText(field, text), fontSize: laptopMode ? 32 : 40);
        }

        private async void SubmitNikoFreeText(string field, string text)
        {
            text = (text ?? "").Trim();
            if (FreeTextPending || text.Length == 0 || activeCase != "m11") return;
            var conversation = cases["m11"];
            if (conversation.Current.Id != "q_" + field) return;

            var labels = new List<string>(conversation.Current.Choices.Keys);
            var context = new List<string> { T("m11.q." + field) };
            var request = new ReplyRequest("m11", "niko", Language, context, labels, text);
            var decision = await DecideFreeText("niko", request, "StopaCases/m11");
            if (this == null || activeCase != "m11" || cases["m11"] != conversation ||
                conversation.Current.Id != "q_" + field) return;

            if (decision.Label != null)
            {
                nikoTyped[field] = text;
                ChooseCase(decision.Label);
                return;
            }
            nikoUnclear.Add((field, text, FreeTextFor("StopaCases/m11").Channel("niko").UnclearKey));
            if (currentPage == Page.Case) Show(Page.Case);
        }

        private void ClearNikoFreeText()
        {
            nikoTyped.Clear();
            nikoUnclear.Clear();
            freeTextDrafts.Remove("niko");
        }

        // ---------- shared ----------

        private async System.Threading.Tasks.Task<ReplyDecision> DecideFreeText(string channel, ReplyRequest request,
            string configResource)
        {
            freeTextPendingChannel = channel;
            freeTextPendingText = request.Text;
            freeTextDrafts[channel] = "";
            freeTextCancel?.Dispose();
            freeTextCancel = new CancellationTokenSource();
            Show(currentPage);
            try
            {
                return await FreeTextRouter.DecideAsync(request, FreeTextFor(configResource), ReplyModel, freeTextCancel.Token);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Free-text routing failed: " + exception.Message);
                return new ReplyDecision(null, ReplySource.Unclear);
            }
            finally
            {
                freeTextPendingChannel = null;
                freeTextPendingText = null;
            }
        }

        private void CancelFreeText()
        {
            freeTextCancel?.Cancel();
            freeTextCancel?.Dispose();
            freeTextCancel = null;
        }
    }
}
