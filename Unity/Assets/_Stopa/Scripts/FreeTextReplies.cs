using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Stopa
{
    /// <summary>One typed message to classify into a scenario label (an action id or choice name).</summary>
    internal sealed class ReplyRequest
    {
        internal string ScenarioId { get; }
        internal string Channel { get; }
        internal string Language { get; }
        /// <summary>Latest incoming messages on the channel, already localized, oldest first.</summary>
        internal IReadOnlyList<string> Context { get; }
        /// <summary>Labels allowed right now. <see cref="ReplyPrompt.None"/> is always implied.</summary>
        internal IReadOnlyList<string> Labels { get; }
        internal string Text { get; }

        internal ReplyRequest(string scenarioId, string channel, string language, IReadOnlyList<string> context,
            IReadOnlyList<string> labels, string text)
        {
            ScenarioId = scenarioId;
            Channel = channel;
            Language = language;
            Context = context ?? Array.Empty<string>();
            Labels = labels ?? Array.Empty<string>();
            Text = text ?? "";
        }
    }

    /// <summary>
    /// A model that turns a typed message into one of <see cref="ReplyRequest.Labels"/> or <see cref="ReplyPrompt.None"/>.
    /// Implementations must run locally (M04): the typed text never leaves the device.
    /// </summary>
    internal interface IReplyInterpreter
    {
        /// <summary>False while the model is loading or unavailable; the router then uses the keyword fallback.</summary>
        bool Ready { get; }

        /// <summary>Returns the raw label the model produced. The router validates it against the request labels.</summary>
        Task<string> ClassifyAsync(ReplyRequest request, CancellationToken cancellation);
    }

    /// <summary>
    /// The single source of truth for the prompt format. Fine-tuning data must use exactly this format,
    /// with the expected label plus end-of-sequence as the completion.
    /// </summary>
    internal static class ReplyPrompt
    {
        internal const string Version = "stopa-nl-v1";
        internal const string None = "none";
        private const int MaxMessageLength = 280;

        internal static string Build(ReplyRequest request)
        {
            var prompt = new StringBuilder(512);
            prompt.Append("### ").Append(Version).Append('\n');
            prompt.Append("scenario: ").Append(request.ScenarioId).Append('\n');
            prompt.Append("channel: ").Append(request.Channel).Append('\n');
            prompt.Append("lang: ").Append(request.Language).Append('\n');
            prompt.Append("context:\n");
            for (int i = 0; i < request.Context.Count; i++)
                prompt.Append("- ").Append(OneLine(request.Context[i])).Append('\n');
            prompt.Append("labels: ").Append(string.Join(" | ", AllLabels(request))).Append('\n');
            prompt.Append("message: ").Append(OneLine(request.Text, MaxMessageLength)).Append('\n');
            prompt.Append("label:");
            return prompt.ToString();
        }

        internal static IEnumerable<string> AllLabels(ReplyRequest request)
        {
            for (int i = 0; i < request.Labels.Count; i++) yield return request.Labels[i];
            yield return None;
        }

        /// <summary>GBNF grammar that restricts generation to the allowed labels.</summary>
        internal static string Grammar(ReplyRequest request)
        {
            var options = new List<string>();
            foreach (string label in AllLabels(request)) options.Add("\"" + label + "\"");
            return "root ::= \" \"? (" + string.Join(" | ", options) + ")";
        }

        /// <summary>Maps raw model output to an allowed label, or <see cref="None"/>.</summary>
        internal static string Parse(string output, ReplyRequest request)
        {
            if (string.IsNullOrWhiteSpace(output)) return None;
            string[] tokens = output.Split(new[] { ' ', '\n', '\r', '\t', ',', '.' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0) return None;
            string first = tokens[0].ToLowerInvariant();
            for (int i = 0; i < request.Labels.Count; i++)
                if (string.Equals(first, request.Labels[i], StringComparison.Ordinal)) return request.Labels[i];
            return None;
        }

        private static string OneLine(string value, int limit = int.MaxValue)
        {
            string line = (value ?? "").Replace('\r', ' ').Replace('\n', ' ').Trim();
            return line.Length > limit ? line.Substring(0, limit) : line;
        }
    }

    internal enum ReplySource { Empty, Rule, Model, Keyword, Default, Unclear }

    internal readonly struct ReplyDecision
    {
        /// <summary>Chosen label, or null when the message was not understood.</summary>
        internal readonly string Label;
        internal readonly ReplySource Source;

        internal ReplyDecision(string label, ReplySource source)
        {
            Label = label;
            Source = source;
        }
    }

    /// <summary>Per-channel behaviour when nothing matched.</summary>
    internal sealed class FreeTextChannel
    {
        /// <summary>Label used whenever the message is not understood (e.g. any reply to Mama counts).</summary>
        internal string DefaultLabel { get; }
        /// <summary>Label used only by the keyword fallback when no keyword matched.</summary>
        internal string KeywordDefaultLabel { get; }
        /// <summary>Reply of the other person when the message was not understood.</summary>
        internal string UnclearKey { get; }

        internal FreeTextChannel(string defaultLabel, string keywordDefaultLabel, string unclearKey)
        {
            DefaultLabel = defaultLabel;
            KeywordDefaultLabel = keywordDefaultLabel;
            UnclearKey = unclearKey;
        }
    }

    /// <summary>
    /// Optional <c>freeText</c> block of a scenario JSON. Rules are deterministic and always win
    /// (pasting the real code is sending it, whatever the model says). Keywords are the fallback
    /// while no model is loaded; they are ordered by priority (negations first).
    /// </summary>
    internal sealed class FreeTextConfig
    {
        private readonly Dictionary<string, FreeTextChannel> channels;
        private readonly List<(string channel, string label, Regex pattern)> rules;
        private readonly List<(string channel, string label, string language, Regex keywords)> keywords;

        private FreeTextConfig(Dictionary<string, FreeTextChannel> channels,
            List<(string, string, Regex)> rules, List<(string, string, string, Regex)> keywords)
        {
            this.channels = channels;
            this.rules = rules;
            this.keywords = keywords;
        }

        internal FreeTextChannel Channel(string id) =>
            id != null && channels.TryGetValue(id, out var channel) ? channel : new FreeTextChannel(null, null, null);

        internal static FreeTextConfig Parse(string scenarioJson)
        {
            var root = JObject.Parse(scenarioJson)["freeText"] as JObject;
            var channels = new Dictionary<string, FreeTextChannel>(StringComparer.Ordinal);
            var rules = new List<(string, string, Regex)>();
            var keywords = new List<(string, string, string, Regex)>();
            if (root == null) return new FreeTextConfig(channels, rules, keywords);

            if (root["channels"] is JObject channelMap)
            {
                foreach (var pair in channelMap.Properties())
                {
                    var obj = pair.Value as JObject;
                    channels[pair.Name] = new FreeTextChannel(
                        ScenarioDefinition.ReadString(obj?["defaultLabel"]),
                        ScenarioDefinition.ReadString(obj?["keywordDefaultLabel"]),
                        ScenarioDefinition.ReadString(obj?["unclearKey"]));
                }
            }

            if (root["rules"] is JArray ruleArray)
            {
                foreach (var entry in ruleArray)
                {
                    string channel = ScenarioDefinition.ReadString(entry["channel"]);
                    string label = ScenarioDefinition.ReadString(entry["label"]);
                    string pattern = ScenarioDefinition.ReadString(entry["pattern"]);
                    if (string.IsNullOrWhiteSpace(channel) || string.IsNullOrWhiteSpace(label) || string.IsNullOrEmpty(pattern))
                        throw new FormatException("Each freeText rule requires channel, label and pattern.");
                    rules.Add((channel, label, new Regex(pattern, RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)));
                }
            }

            if (root["keywords"] is JArray keywordArray)
            {
                foreach (var entry in keywordArray)
                {
                    string channel = ScenarioDefinition.ReadString(entry["channel"]);
                    string label = ScenarioDefinition.ReadString(entry["label"]);
                    if (string.IsNullOrWhiteSpace(channel) || string.IsNullOrWhiteSpace(label))
                        throw new FormatException("Each freeText keyword entry requires channel and label.");
                    foreach (string language in new[] { "sk", "en" })
                    {
                        if (!(entry[language] is JArray words) || words.Count == 0) continue;
                        // Whole words or phrases; a trailing * allows any ending ("dokaz*" matches "dokaz", "dokazes").
                        const string Edge = @"[\p{L}\p{N}]";
                        var alternatives = new List<string>();
                        foreach (var word in words)
                        {
                            string text = Normalize(ScenarioDefinition.ReadString(word)).Trim();
                            bool prefix = text.EndsWith("*", StringComparison.Ordinal);
                            if (prefix) text = text.TrimEnd('*').TrimEnd();
                            if (text.Length == 0) continue;
                            alternatives.Add(@"(?<!" + Edge + ")" + Regex.Escape(text) + (prefix ? "" : @"(?!" + Edge + ")"));
                        }
                        if (alternatives.Count == 0) continue;
                        var regex = new Regex(string.Join("|", alternatives), RegexOptions.CultureInvariant);
                        keywords.Add((channel, label, language, regex));
                    }
                }
            }

            return new FreeTextConfig(channels, rules, keywords);
        }

        internal string MatchRule(ReplyRequest request)
        {
            foreach (var (channel, label, pattern) in rules)
                if (channel == request.Channel && Allowed(request, label) && pattern.IsMatch(request.Text))
                    return label;
            return null;
        }

        internal string MatchKeyword(ReplyRequest request)
        {
            string text = Normalize(request.Text);
            foreach (var (channel, label, language, regex) in keywords)
                if (channel == request.Channel && language == request.Language && Allowed(request, label) && regex.IsMatch(text))
                    return label;
            return null;
        }

        internal static bool Allowed(ReplyRequest request, string label)
        {
            for (int i = 0; i < request.Labels.Count; i++)
                if (request.Labels[i] == label) return true;
            return false;
        }

        /// <summary>Lowercase, unify apostrophes and strip diacritics, so "Prečo" and "preco" match the same keyword.</summary>
        internal static string Normalize(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            string decomposed = value.ToLowerInvariant().Replace('\u2019', '\'').Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(decomposed.Length);
            foreach (char c in decomposed)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    builder.Append(c);
            return builder.ToString().Normalize(NormalizationForm.FormC);
        }
    }

    /// <summary>Rules → model → keywords → channel default → not understood.</summary>
    internal static class FreeTextRouter
    {
        internal const int ModelTimeoutMilliseconds = 6000;

        internal static async Task<ReplyDecision> DecideAsync(ReplyRequest request, FreeTextConfig config,
            IReplyInterpreter model, CancellationToken cancellation)
        {
            if (string.IsNullOrWhiteSpace(request.Text)) return new ReplyDecision(null, ReplySource.Empty);

            string rule = config.MatchRule(request);
            if (rule != null) return new ReplyDecision(rule, ReplySource.Rule);

            var channel = config.Channel(request.Channel);
            if (model != null && model.Ready)
            {
                string label = await ClassifyWithTimeout(model, request, cancellation);
                if (label != null)
                {
                    if (label != ReplyPrompt.None) return new ReplyDecision(label, ReplySource.Model);
                    return Fallback(channel.DefaultLabel, request);
                }
                // Model failed or timed out: keywords below.
            }

            string keyword = config.MatchKeyword(request);
            if (keyword != null) return new ReplyDecision(keyword, ReplySource.Keyword);
            return Fallback(channel.KeywordDefaultLabel ?? channel.DefaultLabel, request);
        }

        private static ReplyDecision Fallback(string label, ReplyRequest request) =>
            label != null && FreeTextConfig.Allowed(request, label)
                ? new ReplyDecision(label, ReplySource.Default)
                : new ReplyDecision(null, ReplySource.Unclear);

        /// <returns>A validated label, <see cref="ReplyPrompt.None"/>, or null when the model failed.</returns>
        private static async Task<string> ClassifyWithTimeout(IReplyInterpreter model, ReplyRequest request,
            CancellationToken cancellation)
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            try
            {
                var work = model.ClassifyAsync(request, timeout.Token);
                var finished = await Task.WhenAny(work, Task.Delay(ModelTimeoutMilliseconds, timeout.Token));
                if (finished != work)
                {
                    timeout.Cancel();
                    return null;
                }
                return ReplyPrompt.Parse(await work, request);
            }
            catch (OperationCanceledException)
            {
                return null;
            }
            catch (Exception exception)
            {
                UnityEngine.Debug.LogWarning("Free-text model failed, using keywords: " + exception.Message);
                return null;
            }
            finally
            {
                timeout.Cancel();
            }
        }
    }
}
