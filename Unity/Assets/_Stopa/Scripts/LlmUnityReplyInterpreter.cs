#if STOPA_LLMUNITY
using System;
using System.Threading;
using System.Threading.Tasks;
using LLMUnity;
using UnityEngine;

namespace Stopa
{
    /// <summary>
    /// Free-text classifier backed by a local GGUF model through LLMUnity 3.x (llama.cpp).
    /// Setup: one GameObject with LLM (model = the fine-tuned GGUF), LLMAgent (llm = that LLM)
    /// and this component. StopaPhone finds it at runtime through <see cref="IReplyInterpreter"/>.
    /// Enable with the scripting define STOPA_LLMUNITY once the package is installed.
    ///
    /// Uses raw completion (LLMClient.Completion), not Chat: the fine-tuned model expects the
    /// <see cref="ReplyPrompt"/> format without a chat template or history.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LlmUnityReplyInterpreter : MonoBehaviour, IReplyInterpreter
    {
        [SerializeField] private LLMAgent agent;
        [Tooltip("Restrict output to the allowed labels with a GBNF grammar. Keep on unless the model misbehaves with it.")]
        [SerializeField] private bool constrainWithGrammar = true;
        [Tooltip("Labels are short; a few tokens are enough.")]
        [SerializeField] private int maxTokens = 8;

        private bool ready;
        private bool busy;

        public bool Ready => ready && !busy && agent != null;

        private async void Start()
        {
            if (agent == null) agent = GetComponent<LLMAgent>();
            if (agent == null)
            {
                Debug.LogWarning("LlmUnityReplyInterpreter: no LLMAgent, free text uses keywords.");
                return;
            }
            // Deterministic, short output for a classifier.
            agent.temperature = 0f;
            agent.numPredict = maxTokens;
            try
            {
                await agent.Warmup();
                ready = true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("LlmUnityReplyInterpreter: warmup failed, free text uses keywords. " + exception.Message);
            }
        }

        async Task<string> IReplyInterpreter.ClassifyAsync(ReplyRequest request, CancellationToken cancellation)
        {
            busy = true;
            using var registration = cancellation.Register(() => agent.CancelRequests());
            try
            {
                if (constrainWithGrammar) agent.SetGrammar(ReplyPrompt.Grammar(request));
                string output = await agent.Completion(ReplyPrompt.Build(request));
                cancellation.ThrowIfCancellationRequested();
                // LLMUnity logs errors and returns an empty string instead of throwing:
                // treat that as a failure so the router falls back to keywords instead of "not understood".
                if (string.IsNullOrWhiteSpace(output))
                    throw new InvalidOperationException("LLMUnity returned no output.");
#if UNITY_EDITOR
                Debug.Log($"[free text] {request.ScenarioId}/{request.Channel} → '{output.Trim()}'");
#endif
                return output;
            }
            finally
            {
                busy = false;
            }
        }
    }
}
#endif
