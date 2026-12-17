using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Stopa
{
    internal sealed class ScenarioDefinition
    {
        private readonly Dictionary<string, ScenarioNode> nodes;
        internal string Start { get; }
        internal ScenarioNode this[string id] => nodes[id];
        internal bool Contains(string id) => id != null && nodes.ContainsKey(id);

        private ScenarioDefinition(string start, Dictionary<string, ScenarioNode> nodes)
        {
            Start = start;
            this.nodes = nodes;
        }

        internal static ScenarioDefinition Parse(string json)
        {
            JObject data;
            try
            {
                var settings = new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error };
                data = JObject.Parse(json, settings);
            }
            catch (JsonException exception)
            {
                throw new FormatException("Invalid scenario JSON.", exception);
            }

            string start = ReadString(data["start"]);
            if (string.IsNullOrWhiteSpace(start) || !(data["nodes"] is JArray entries))
                throw new FormatException("Scenario requires a start and a list of nodes.");

            var nodes = new Dictionary<string, ScenarioNode>(StringComparer.Ordinal);
            foreach (var entry in entries)
            {
                var node = entry as JObject;
                string id = ReadString(node?["id"]);
                string view = ReadString(node?["view"]);
                if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(view))
                    throw new FormatException("Each scenario node requires an id and a view.");

                var choices = new Dictionary<string, string>(StringComparer.Ordinal);
                var choicesToken = node["choices"];
                if (choicesToken is JObject options)
                    foreach (var option in options.Properties())
                        choices.Add(option.Name, ReadString(option.Value));
                else if (choicesToken != null)
                    throw new FormatException($"Choices at scenario node '{id}' must be an object.");

                var leaks = new Dictionary<string, string>(StringComparer.Ordinal);
                if (node["leaks"] is JObject effects)
                {
                    foreach (var effect in effects.Properties())
                    {
                        string value = ReadString(effect.Value);
                        if (!choices.ContainsKey(effect.Name) || string.IsNullOrWhiteSpace(value))
                            throw new FormatException($"Invalid leak on choice '{effect.Name}' at scenario node '{id}'.");
                        leaks.Add(effect.Name, value);
                    }
                }
                else if (node["leaks"] != null)
                    throw new FormatException($"Leaks at scenario node '{id}' must be an object.");

                var endingToken = node["ending"];
                string ending = ReadString(endingToken);
                bool hasResult = endingToken != null;
                if ((hasResult && string.IsNullOrWhiteSpace(ending)) || hasResult == (choices.Count > 0))
                    throw new FormatException($"Scenario node '{id}' requires choices or an ending, but cannot have both.");
                if (!nodes.TryAdd(id, new ScenarioNode(id, view, ending, choices, leaks)))
                    throw new FormatException($"Duplicate scenario node '{id}'.");
            }

            if (!nodes.ContainsKey(start))
                throw new FormatException($"Unknown scenario start '{start}'.");
            foreach (var pair in nodes)
                foreach (var choice in pair.Value.Choices)
                    if (string.IsNullOrWhiteSpace(choice.Key) || choice.Value == null || !nodes.ContainsKey(choice.Value))
                        throw new FormatException($"Invalid choice '{choice.Key}' at scenario node '{pair.Key}'.");

            var reachable = new HashSet<string>();
            var pending = new Stack<string>();
            bool hasEnding = false;
            pending.Push(start);
            while (pending.TryPop(out string id))
            {
                if (!reachable.Add(id)) continue;
                var node = nodes[id];
                hasEnding |= node.Ending != null;
                foreach (string target in node.Choices.Values) pending.Push(target);
            }
            if (!hasEnding || reachable.Count != nodes.Count)
                throw new FormatException("A scenario requires a reachable ending and all nodes must connect to the start.");

            return new ScenarioDefinition(start, nodes);
        }

        internal static string ReadString(JToken token) => token?.Type == JTokenType.String ? (string)token : null;
    }

    internal sealed class ScenarioNode
    {
        internal string Id { get; }
        internal string View { get; }
        internal string Ending { get; }
        internal IReadOnlyDictionary<string, string> Choices { get; }
        internal IReadOnlyDictionary<string, string> Leaks { get; }

        internal ScenarioNode(string id, string view, string ending, Dictionary<string, string> choices,
            Dictionary<string, string> leaks)
        {
            Id = id;
            View = view;
            Ending = ending;
            Choices = choices;
            Leaks = leaks;
        }
    }

    internal sealed class ScenarioRun
    {
        private readonly ScenarioDefinition graph;
        private readonly HashSet<string> visited = new HashSet<string>();
        private string current;
        internal ScenarioNode Current => graph[current];

        internal ScenarioRun(ScenarioDefinition graph)
        {
            this.graph = graph;
            current = graph.Start;
            visited.Add(current);
        }

        internal bool HasVisited(string id) => visited.Contains(id);

        internal JObject Snapshot() => new JObject { ["node"] = current, ["visited"] = new JArray(visited) };

        internal bool Restore(JToken snapshot)
        {
            if (!(snapshot is JObject data) || data["node"]?.Type != JTokenType.String ||
                !(data["visited"] is JArray history)) return false;
            string node = (string)data["node"];
            if (!graph.Contains(node)) return false;
            var restored = new HashSet<string>();
            foreach (var item in history)
            {
                if (item.Type != JTokenType.String || !graph.Contains((string)item)) return false;
                restored.Add((string)item);
            }
            if (!restored.Contains(node) || !restored.Contains(graph.Start)) return false;
            current = node;
            visited.Clear();
            visited.UnionWith(restored);
            return true;
        }

        internal bool Choose(string choice)
        {
            if (choice == null || !Current.Choices.TryGetValue(choice, out string next)) return false;
            current = next;
            visited.Add(current);
            return true;
        }
    }

    internal sealed class ActionScenarioDefinition
    {
        internal const string SchemaVersion = "stopa-actions-v1";

        private readonly Dictionary<string, ScenarioActionDef> actionMap;
        internal string Id { get; }
        internal string Indicator { get; }
        internal int MaxPoints { get; }
        internal IReadOnlyList<ScenarioActionDef> Actions { get; }
        internal IReadOnlyList<DelayedEventDef> InitialEvents { get; }
        internal IReadOnlyList<ActionScoringRule> Scoring { get; }
        // Voliteľné (M13): položky, ktorých body sa sčítajú; skóre = získané / možné body.
        internal IReadOnlyList<ActionScoreItem> Items { get; private set; } = Array.Empty<ActionScoreItem>();
        // "ignore": položka bez rozhodnutia sa do skóre nepočíta; "zero" (predvolené): počíta sa ako 0 bodov.
        internal bool IgnoreUnansweredItems { get; private set; }

        internal bool TryGetAction(string id, out ScenarioActionDef action)
        {
            if (id != null && actionMap.TryGetValue(id, out action)) return true;
            action = null;
            return false;
        }

        private ActionScenarioDefinition(string id, string indicator, int maxPoints,
            List<ScenarioActionDef> actions, Dictionary<string, ScenarioActionDef> actionMap,
            List<DelayedEventDef> initialEvents, List<ActionScoringRule> scoring)
        {
            Id = id;
            Indicator = indicator;
            MaxPoints = maxPoints;
            Actions = actions;
            this.actionMap = actionMap;
            InitialEvents = initialEvents;
            Scoring = scoring;
        }

        internal static bool IsActionSchema(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return false;
            try
            {
                var data = JObject.Parse(json);
                return string.Equals(ScenarioDefinition.ReadString(data["schema"]), SchemaVersion, StringComparison.Ordinal);
            }
            catch (JsonException)
            {
                return false;
            }
        }

        internal static ActionScenarioDefinition Parse(string json)
        {
            JObject data;
            try
            {
                var settings = new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error };
                data = JObject.Parse(json, settings);
            }
            catch (JsonException exception)
            {
                throw new FormatException("Invalid action scenario JSON.", exception);
            }

            string schema = ScenarioDefinition.ReadString(data["schema"]);
            if (!string.Equals(schema, SchemaVersion, StringComparison.Ordinal))
                throw new FormatException($"Expected action scenario schema '{SchemaVersion}'.");

            string id = ScenarioDefinition.ReadString(data["id"]);
            string indicator = ScenarioDefinition.ReadString(data["indicator"]);
            int maxPoints = ReadInt(data["maxPoints"], 3);
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(indicator) || maxPoints <= 0)
                throw new FormatException("Action scenario requires id, indicator, and positive maxPoints.");

            if (!(data["actions"] is JArray actionsArray) || actionsArray.Count == 0)
                throw new FormatException($"Action scenario '{id}' requires a non-empty actions array.");

            var actions = new List<ScenarioActionDef>(actionsArray.Count);
            var actionMap = new Dictionary<string, ScenarioActionDef>(StringComparer.Ordinal);
            foreach (var entry in actionsArray)
            {
                var obj = entry as JObject;
                string actionId = ScenarioDefinition.ReadString(obj?["id"]);
                string channel = ScenarioDefinition.ReadString(obj?["channel"]);
                string kind = ScenarioDefinition.ReadString(obj?["kind"]);
                string labelKey = ScenarioDefinition.ReadString(obj?["labelKey"]);
                if (string.IsNullOrWhiteSpace(actionId) || string.IsNullOrWhiteSpace(channel) ||
                    string.IsNullOrWhiteSpace(kind) || string.IsNullOrWhiteSpace(labelKey))
                    throw new FormatException($"Each action in scenario '{id}' requires id, channel, kind, and labelKey.");

                string replyKey = ScenarioDefinition.ReadString(obj["replyKey"]);
                string leak = ScenarioDefinition.ReadString(obj["leak"]);
                bool graded = ReadBool(obj["graded"], true);
                bool endsScenario = ReadBool(obj["endsScenario"], false);
                var delayed = ParseDelayedEvents(obj["delayedEvents"], id, actionId);
                var def = new ScenarioActionDef(actionId, channel, kind, labelKey, replyKey, leak, graded, endsScenario, delayed);
                ParseActionExtensions(def, obj, id);
                if (!actionMap.TryAdd(actionId, def))
                    throw new FormatException($"Duplicate action id '{actionId}' in scenario '{id}'.");
                actions.Add(def);
            }

            foreach (var action in actions)
                if (action.MatchRecords != null && !actionMap.ContainsKey(action.MatchRecords))
                    throw new FormatException($"Unknown action '{action.MatchRecords}' in onMatch of '{action.Id}' in scenario '{id}'.");

            var initialEvents = ParseDelayedEvents(data["initialEvents"], id, "initialEvents");

            if (!(data["scoring"] is JArray scoringArray) || scoringArray.Count == 0)
                throw new FormatException($"Action scenario '{id}' requires a non-empty scoring array.");

            var scoring = new List<ActionScoringRule>(scoringArray.Count);
            foreach (var entry in scoringArray)
            {
                var obj = entry as JObject;
                string ruleId = ScenarioDefinition.ReadString(obj?["id"]);
                string ending = ScenarioDefinition.ReadString(obj?["ending"]);
                string evidenceKey = ScenarioDefinition.ReadString(obj?["evidenceKey"]);
                if (string.IsNullOrWhiteSpace(ruleId) || string.IsNullOrWhiteSpace(ending) || string.IsNullOrWhiteSpace(evidenceKey))
                    throw new FormatException($"Each scoring rule in scenario '{id}' requires id, ending, and evidenceKey.");

                int points = ReadInt(obj["points"], -1);
                int score = ReadInt(obj["score"], -1);
                if (points < 0 || points > maxPoints || score < 0 || score > 100)
                    throw new FormatException($"Invalid points/score on rule '{ruleId}' in scenario '{id}'.");

                bool? legitimate = ReadNullableBool(obj["legitimate"]);
                int minScore = ReadInt(obj["minScore"], 0);
                if (minScore < 0 || minScore > 100)
                    throw new FormatException($"Invalid minScore on rule '{ruleId}' in scenario '{id}'.");
                string[] whenAll = ReadActionRefs(obj["whenAll"], actionMap, id, ruleId);
                string[] whenAny = ReadActionRefs(obj["whenAny"], actionMap, id, ruleId);
                string[] whenNone = ReadActionRefs(obj["whenNone"], actionMap, id, ruleId);

                var debriefObj = obj["debrief"] as JObject;
                string didKey = ScenarioDefinition.ReadString(debriefObj?["didKey"]);
                string causedKey = ScenarioDefinition.ReadString(debriefObj?["causedKey"]);
                string protectKey = ScenarioDefinition.ReadString(debriefObj?["protectKey"]);
                if (string.IsNullOrWhiteSpace(didKey) || string.IsNullOrWhiteSpace(causedKey) || string.IsNullOrWhiteSpace(protectKey))
                    throw new FormatException($"Scoring rule '{ruleId}' in scenario '{id}' requires debrief didKey, causedKey, and protectKey.");

                scoring.Add(new ActionScoringRule(ruleId, legitimate, whenAll, whenAny, whenNone, points, score,
                    ending, evidenceKey, new DebriefDef(didKey, causedKey, protectKey)) { MinScore = minScore });
            }

            var definition = new ActionScenarioDefinition(id, indicator, maxPoints, actions, actionMap, initialEvents, scoring);
            ParseItems(definition, data, actions, actionMap);
            return definition;
        }

        private static void ParseItems(ActionScenarioDefinition definition, JObject data, List<ScenarioActionDef> actions,
            Dictionary<string, ScenarioActionDef> actionMap)
        {
            string id = definition.Id;
            string unanswered = ScenarioDefinition.ReadString(data["unansweredItems"]) ?? "zero";
            if (unanswered != "zero" && unanswered != "ignore")
                throw new FormatException($"unansweredItems in scenario '{id}' must be 'zero' or 'ignore'.");
            definition.IgnoreUnansweredItems = unanswered == "ignore";
            if (!(data["items"] is JArray itemsArray)) return;
            var items = new List<ActionScoreItem>(itemsArray.Count);
            foreach (var entry in itemsArray)
            {
                var obj = entry as JObject;
                string itemId = ScenarioDefinition.ReadString(obj?["id"]);
                string group = ScenarioDefinition.ReadString(obj?["group"]);
                int points = ReadInt(obj?["points"], -1);
                if (string.IsNullOrWhiteSpace(itemId) || string.IsNullOrWhiteSpace(group) || points < 0)
                    throw new FormatException($"Each item in scenario '{id}' requires id, group, and non-negative points.");
                if (!actions.Exists(action => action.Group == group))
                    throw new FormatException($"Item '{itemId}' in scenario '{id}' refers to unknown group '{group}'.");
                items.Add(new ActionScoreItem(itemId, group, points,
                    ReadActionRefs(obj["whenAll"], actionMap, id, itemId),
                    ReadActionRefs(obj["whenAny"], actionMap, id, itemId),
                    ReadActionRefs(obj["whenNone"], actionMap, id, itemId)));
            }
            definition.Items = items;
        }

        private static void ParseActionExtensions(ScenarioActionDef def, JObject obj, string scenarioId)
        {
            def.Group = ScenarioDefinition.ReadString(obj["group"]);
            def.CancelTags = ReadStrings(obj["cancelTags"]);
            def.CancelChannels = ReadStrings(obj["cancelChannels"]);
            def.Once = ReadBool(obj["once"], false);
            def.ConnectSeconds = ReadFloat(obj["connectSeconds"], 0f);
            def.NoAnswerSeconds = ReadFloat(obj["noAnswerSeconds"], 0f);
            def.LineKey = ScenarioDefinition.ReadString(obj["lineKey"]);
            def.LineAfterKey = ScenarioDefinition.ReadString(obj["lineAfterKey"]);
            def.LineAfterAction = ScenarioDefinition.ReadString(obj["lineAfterAction"]);
            def.CopyKey = ScenarioDefinition.ReadString(obj["copyKey"]);
            def.MatchDigits = ScenarioDefinition.ReadString((obj["match"] as JObject)?["digits"]);
            if (obj["onMatch"] is JObject onMatch)
            {
                def.MatchRecords = ScenarioDefinition.ReadString(onMatch["records"]);
                def.OnMatch = ParseDelayedEvents(onMatch["delayedEvents"], scenarioId, def.Id + ".onMatch");
            }
            if (obj["onPartial"] is JObject onPartial)
                def.OnPartial = ParseDelayedEvents(onPartial["delayedEvents"], scenarioId, def.Id + ".onPartial");
            if (obj["onOther"] is JArray onOther)
            {
                var replies = new List<IReadOnlyList<DelayedEventDef>>();
                foreach (var entry in onOther)
                    replies.Add(ParseDelayedEvents((entry as JObject)?["delayedEvents"], scenarioId, def.Id + ".onOther"));
                def.OnOther = replies;
            }
        }

        private static string[] ReadStrings(JToken token)
        {
            if (!(token is JArray array)) return Array.Empty<string>();
            var values = new List<string>();
            foreach (var item in array)
            {
                string value = ScenarioDefinition.ReadString(item);
                if (!string.IsNullOrWhiteSpace(value)) values.Add(value);
            }
            return values.ToArray();
        }

        private static List<DelayedEventDef> ParseDelayedEvents(JToken token, string scenarioId, string owner)
        {
            var list = new List<DelayedEventDef>();
            if (token == null) return list;
            if (!(token is JArray array))
                throw new FormatException($"delayedEvents on '{owner}' in scenario '{scenarioId}' must be an array.");

            foreach (var entry in array)
            {
                var obj = entry as JObject;
                string kind = ScenarioDefinition.ReadString(obj?["kind"]);
                string textKey = ScenarioDefinition.ReadString(obj?["textKey"]);
                if (string.IsNullOrWhiteSpace(kind) || string.IsNullOrWhiteSpace(textKey))
                    throw new FormatException($"Delayed event on '{owner}' in scenario '{scenarioId}' requires kind and textKey.");

                float delay = ReadFloat(obj["delaySeconds"], 0f);
                if (delay < 0f) delay = 0f;
                string channel = ScenarioDefinition.ReadString(obj["channel"]) ?? "";
                string app = ScenarioDefinition.ReadString(obj["app"]) ?? "";
                bool? legitimate = ReadNullableBool(obj["legitimate"]);
                list.Add(new DelayedEventDef(delay, kind, channel, app, textKey, legitimate)
                {
                    AgeSeconds = Math.Max(0f, ReadFloat(obj["ageSeconds"], 0f)),
                    Read = ReadBool(obj["read"], false),
                    Tag = ScenarioDefinition.ReadString(obj["tag"])
                });
            }
            return list;
        }

        private static string[] ReadActionRefs(JToken token, Dictionary<string, ScenarioActionDef> actionMap,
            string scenarioId, string ruleId)
        {
            if (token == null) return Array.Empty<string>();
            if (!(token is JArray array))
                throw new FormatException($"Condition array on rule '{ruleId}' in scenario '{scenarioId}' must be an array.");
            var refs = new string[array.Count];
            for (int i = 0; i < array.Count; i++)
            {
                string actionId = ScenarioDefinition.ReadString(array[i]);
                if (string.IsNullOrWhiteSpace(actionId) || !actionMap.ContainsKey(actionId))
                    throw new FormatException($"Unknown action '{actionId}' in rule '{ruleId}' of scenario '{scenarioId}'.");
                refs[i] = actionId;
            }
            return refs;
        }

        private static int ReadInt(JToken token, int fallback) =>
            token != null && token.Type == JTokenType.Integer ? (int)token : fallback;

        private static float ReadFloat(JToken token, float fallback) =>
            token != null && (token.Type == JTokenType.Float || token.Type == JTokenType.Integer) ? (float)token : fallback;

        private static bool ReadBool(JToken token, bool fallback) =>
            token != null && token.Type == JTokenType.Boolean ? (bool)token : fallback;

        private static bool? ReadNullableBool(JToken token) =>
            token != null && token.Type == JTokenType.Boolean ? (bool?)((bool)token) : null;
    }

    internal sealed class ScenarioActionDef
    {
        internal string Id { get; }
        internal string Channel { get; }
        internal string Kind { get; }
        internal string LabelKey { get; }
        internal string ReplyKey { get; }
        internal string Leak { get; }
        internal bool Graded { get; }
        internal bool EndsScenario { get; }
        internal IReadOnlyList<DelayedEventDef> DelayedEvents { get; }
        // Voliteľné: zo skupiny akcií sa zapíše iba prvá (napr. jeden e-mail: otvoriť, odstrániť alebo nahlásiť).
        internal string Group { get; set; }
        internal string[] CancelTags { get; set; } = Array.Empty<string>();
        internal string[] CancelChannels { get; set; } = Array.Empty<string>();
        internal bool Once { get; set; }
        internal string MatchDigits { get; set; }
        internal string MatchRecords { get; set; }
        internal IReadOnlyList<DelayedEventDef> OnMatch { get; set; } = Array.Empty<DelayedEventDef>();
        internal IReadOnlyList<DelayedEventDef> OnPartial { get; set; } = Array.Empty<DelayedEventDef>();
        internal IReadOnlyList<IReadOnlyList<DelayedEventDef>> OnOther { get; set; } = Array.Empty<IReadOnlyList<DelayedEventDef>>();
        internal float ConnectSeconds { get; set; }
        internal float NoAnswerSeconds { get; set; }
        internal string LineKey { get; set; }
        internal string LineAfterKey { get; set; }
        internal string LineAfterAction { get; set; }
        internal string CopyKey { get; set; }

        internal ScenarioActionDef(string id, string channel, string kind, string labelKey, string replyKey,
            string leak, bool graded, bool endsScenario, List<DelayedEventDef> delayedEvents)
        {
            Id = id;
            Channel = channel;
            Kind = kind;
            LabelKey = labelKey;
            ReplyKey = replyKey;
            Leak = leak;
            Graded = graded;
            EndsScenario = endsScenario;
            DelayedEvents = delayedEvents;
        }
    }

    internal sealed class DelayedEventDef
    {
        internal float DelaySeconds { get; }
        internal string Kind { get; }
        internal string Channel { get; }
        internal string App { get; }
        internal string TextKey { get; }
        internal bool? Legitimate { get; }
        internal float AgeSeconds { get; set; }
        internal bool Read { get; set; }
        internal string Tag { get; set; }

        internal DelayedEventDef(float delaySeconds, string kind, string channel, string app, string textKey, bool? legitimate)
        {
            DelaySeconds = delaySeconds;
            Kind = kind;
            Channel = channel;
            App = app;
            TextKey = textKey;
            Legitimate = legitimate;
        }
    }

    internal sealed class DebriefDef
    {
        internal string DidKey { get; }
        internal string CausedKey { get; }
        internal string ProtectKey { get; }

        internal DebriefDef(string didKey, string causedKey, string protectKey)
        {
            DidKey = didKey;
            CausedKey = causedKey;
            ProtectKey = protectKey;
        }
    }

    internal sealed class ActionScoringRule
    {
        internal string Id { get; }
        internal bool? Legitimate { get; }
        internal string[] WhenAll { get; }
        internal string[] WhenAny { get; }
        internal string[] WhenNone { get; }
        internal int Points { get; }
        internal int Score { get; }
        internal string Ending { get; }
        internal string EvidenceKey { get; }
        internal DebriefDef Debrief { get; }
        // Pri bodovaní po položkách (Items) platí pravidlo iba od tohto skóre.
        internal int MinScore { get; set; }

        internal ActionScoringRule(string id, bool? legitimate, string[] whenAll, string[] whenAny, string[] whenNone,
            int points, int score, string ending, string evidenceKey, DebriefDef debrief)
        {
            Id = id;
            Legitimate = legitimate;
            WhenAll = whenAll;
            WhenAny = whenAny;
            WhenNone = whenNone;
            Points = points;
            Score = score;
            Ending = ending;
            EvidenceKey = evidenceKey;
            Debrief = debrief;
        }

        internal bool Matches(HashSet<string> actions, bool? isLegitimate)
        {
            if (Legitimate.HasValue && isLegitimate.HasValue && Legitimate.Value != isLegitimate.Value)
                return false;
            return ConditionsMet(actions, WhenAll, WhenAny, WhenNone);
        }

        internal static bool ConditionsMet(HashSet<string> actions, string[] whenAll, string[] whenAny, string[] whenNone)
        {
            for (int i = 0; i < whenAll.Length; i++)
                if (!actions.Contains(whenAll[i])) return false;
            if (whenAny.Length > 0)
            {
                bool any = false;
                for (int i = 0; i < whenAny.Length; i++)
                    if (actions.Contains(whenAny[i])) { any = true; break; }
                if (!any) return false;
            }
            for (int i = 0; i < whenNone.Length; i++)
                if (actions.Contains(whenNone[i])) return false;
            return true;
        }
    }

    internal sealed class ActionScoreItem
    {
        internal string Id { get; }
        internal string Group { get; }
        internal int Points { get; }
        internal string[] WhenAll { get; }
        internal string[] WhenAny { get; }
        internal string[] WhenNone { get; }

        internal ActionScoreItem(string id, string group, int points, string[] whenAll, string[] whenAny, string[] whenNone)
        {
            Id = id;
            Group = group;
            Points = points;
            WhenAll = whenAll;
            WhenAny = whenAny;
            WhenNone = whenNone;
        }

        internal bool Matches(HashSet<string> actions) => ActionScoringRule.ConditionsMet(actions, WhenAll, WhenAny, WhenNone);
    }

    internal readonly struct RecordedAction
    {
        internal readonly string ScenarioId;
        internal readonly string ActionId;
        internal readonly int Sequence;
        internal readonly bool Graded;

        internal RecordedAction(string scenarioId, string actionId, int sequence, bool graded)
        {
            ScenarioId = scenarioId;
            ActionId = actionId;
            Sequence = sequence;
            Graded = graded;
        }
    }

    internal sealed class ScheduledEvent
    {
        internal float DueTime { get; }
        internal string Kind { get; }
        internal string Channel { get; }
        internal string App { get; }
        internal string TextKey { get; }
        internal string Tag { get; set; }

        internal ScheduledEvent(float dueTime, string kind, string channel, string app, string textKey)
        {
            DueTime = dueTime;
            Kind = kind;
            Channel = channel;
            App = app;
            TextKey = textKey;
        }
    }

    internal readonly struct FiredEvent
    {
        internal readonly string Kind;
        internal readonly string Channel;
        internal readonly string App;
        internal readonly string TextKey;
        internal readonly string Text;
        internal readonly float AgeSeconds;
        internal readonly bool Read;

        internal FiredEvent(string kind, string channel, string app, string textKey,
            string text = null, float ageSeconds = 0f, bool read = false)
        {
            Kind = kind;
            Channel = channel;
            App = app;
            TextKey = textKey;
            Text = text;
            AgeSeconds = ageSeconds;
            Read = read;
        }
    }

    internal sealed class ActionEvaluation
    {
        internal string RuleId { get; }
        internal string Indicator { get; }
        internal int Points { get; }
        internal int MaxPoints { get; }
        internal int Score { get; }
        internal string Ending { get; }
        internal string EvidenceKey { get; }
        internal DebriefDef Debrief { get; }

        internal ActionEvaluation(string ruleId, string indicator, int points, int maxPoints, int score,
            string ending, string evidenceKey, DebriefDef debrief)
        {
            RuleId = ruleId;
            Indicator = indicator;
            Points = points;
            MaxPoints = maxPoints;
            Score = score;
            Ending = ending;
            EvidenceKey = evidenceKey;
            Debrief = debrief;
        }
    }

    internal sealed class ActionScenarioRun
    {
        private readonly ActionScenarioDefinition definition;
        private readonly List<RecordedAction> evidence = new List<RecordedAction>();
        private readonly HashSet<string> actionSet = new HashSet<string>(StringComparer.Ordinal);
        private readonly List<ScheduledEvent> pending = new List<ScheduledEvent>();
        private readonly List<FiredEvent> fired = new List<FiredEvent>();
        private readonly Dictionary<string, string> messageDigits = new Dictionary<string, string>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> otherMessages = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly HashSet<string> matchedMessages = new HashSet<string>(StringComparer.Ordinal);
        private float elapsed;
        private bool completed;
        private ActionEvaluation evaluation;

        internal ActionScenarioDefinition Definition => definition;
        internal IReadOnlyList<RecordedAction> Evidence => evidence;
        internal IReadOnlyList<FiredEvent> FiredEvents => fired;
        internal IReadOnlyList<ScheduledEvent> PendingEvents => pending;
        internal float Elapsed => elapsed;
        internal bool Completed => completed;
        internal ActionEvaluation Evaluation => evaluation;

        internal ActionScenarioRun(ActionScenarioDefinition definition, bool? legitimate = null)
        {
            this.definition = definition;
            ScheduleEvents(definition.InitialEvents, legitimate);
        }

        internal bool HasAction(string actionId) => actionId != null && actionSet.Contains(actionId);

        internal bool HasAnyGradedAction()
        {
            for (int i = 0; i < evidence.Count; i++)
                if (evidence[i].Graded) return true;
            return false;
        }

        internal bool HasPendingKind(string kind)
        {
            for (int i = 0; i < pending.Count; i++)
                if (string.Equals(pending[i].Kind, kind, StringComparison.Ordinal)) return true;
            return false;
        }

        internal bool HasFiredKind(string kind)
        {
            for (int i = 0; i < fired.Count; i++)
                if (string.Equals(fired[i].Kind, kind, StringComparison.Ordinal)) return true;
            return false;
        }

        internal bool HasFiredText(string textKey)
        {
            for (int i = 0; i < fired.Count; i++)
                if (string.Equals(fired[i].TextKey, textKey, StringComparison.Ordinal)) return true;
            return false;
        }

        internal bool RecordAction(string actionId, bool? legitimate, out ScenarioActionDef actionDef,
            out List<FiredEvent> immediateEvents)
        {
            immediateEvents = null;
            if (!definition.TryGetAction(actionId, out actionDef)) return false;
            if (actionDef.Group != null && !actionSet.Contains(actionId) && IsGroupDecided(actionDef.Group)) return false;
            bool firstTime = actionSet.Add(actionId);
            if (firstTime)
            {
                evidence.Add(new RecordedAction(definition.Id, actionId, evidence.Count + 1, actionDef.Graded));
                if (!string.IsNullOrEmpty(actionDef.ReplyKey))
                    fired.Add(new FiredEvent("player_reply", actionDef.Channel, "", actionDef.ReplyKey));
                CancelPending(actionDef);
                immediateEvents = ScheduleEvents(actionDef.DelayedEvents, legitimate);
            }
            return firstTime;
        }

        internal void AddPlayerText(string channel, string text)
        {
            if (!completed && !string.IsNullOrWhiteSpace(text))
                fired.Add(new FiredEvent("player_text", channel, "", null, text.Trim()));
        }

        internal bool SubmitMessage(string actionId, string text, out ScenarioActionDef recorded,
            out List<FiredEvent> immediateEvents)
        {
            immediateEvents = null;
            recorded = null;
            if (completed || string.IsNullOrWhiteSpace(text) || !definition.TryGetAction(actionId, out var actionDef) ||
                actionDef.Kind != "message")
                return false;

            fired.Add(new FiredEvent("player_text", actionDef.Channel, "", null, text.Trim()));
            bool firstTime = actionSet.Add(actionId);
            if (firstTime)
                evidence.Add(new RecordedAction(definition.Id, actionId, evidence.Count + 1, actionDef.Graded));
            CancelPending(actionDef);
            if (firstTime || !actionDef.Once)
                immediateEvents = Merge(immediateEvents, ScheduleEvents(actionDef.DelayedEvents, null, true));

            if (string.IsNullOrEmpty(actionDef.MatchDigits) || matchedMessages.Contains(actionId))
                return true;

            string normalized = Normalize(text);
            messageDigits.TryGetValue(actionId, out string joined);
            joined = (joined ?? "") + normalized;
            messageDigits[actionId] = joined;
            if (joined.Contains(actionDef.MatchDigits))
            {
                matchedMessages.Add(actionId);
                if (actionDef.MatchRecords != null &&
                    RecordAction(actionDef.MatchRecords, null, out recorded, out var recordedEvents))
                    immediateEvents = Merge(immediateEvents, recordedEvents);
                immediateEvents = Merge(immediateEvents, ScheduleEvents(actionDef.OnMatch, null, true));
                return true;
            }

            string digits = DigitsOnly(text);
            if (HasDigitRun(normalized) && digits.Length > 0 && actionDef.MatchDigits.Contains(digits))
            {
                immediateEvents = Merge(immediateEvents, ScheduleEvents(actionDef.OnPartial, null, true));
                return true;
            }

            otherMessages.TryGetValue(actionId, out int others);
            otherMessages[actionId] = ++others;
            if (others <= actionDef.OnOther.Count)
                immediateEvents = Merge(immediateEvents, ScheduleEvents(actionDef.OnOther[others - 1], null, true));
            return true;
        }

        private static string Normalize(string text)
        {
            var builder = new System.Text.StringBuilder(text.Length);
            foreach (char c in text)
                if (!char.IsWhiteSpace(c) && c != '.' && c != '-' && c != '\u2013') builder.Append(c);
            return builder.ToString();
        }

        private static string DigitsOnly(string text)
        {
            var builder = new System.Text.StringBuilder(text.Length);
            foreach (char c in text)
                if (c >= '0' && c <= '9') builder.Append(c);
            return builder.ToString();
        }

        private static bool HasDigitRun(string text)
        {
            for (int i = 1; i < text.Length; i++)
                if (text[i - 1] >= '0' && text[i - 1] <= '9' && text[i] >= '0' && text[i] <= '9') return true;
            return false;
        }

        private static List<FiredEvent> Merge(List<FiredEvent> first, List<FiredEvent> second)
        {
            if (first == null) return second;
            if (second != null) first.AddRange(second);
            return first;
        }

        private void CancelPending(ScenarioActionDef actionDef)
        {
            if (actionDef.CancelTags.Length == 0 && actionDef.CancelChannels.Length == 0) return;
            pending.RemoveAll(item =>
                (item.Tag != null && Array.IndexOf(actionDef.CancelTags, item.Tag) >= 0) ||
                Array.IndexOf(actionDef.CancelChannels, item.Channel) >= 0);
        }

        private List<FiredEvent> ScheduleEvents(IReadOnlyList<DelayedEventDef> events, bool? legitimate, bool repeat = false)
        {
            List<FiredEvent> immediate = null;
            for (int i = 0; i < events.Count; i++)
            {
                var item = events[i];
                if (item.Legitimate.HasValue && legitimate.HasValue && item.Legitimate.Value != legitimate.Value)
                    continue;
                if (!repeat && AlreadyScheduledOrFired(item.Kind, item.Channel, item.TextKey))
                    continue;
                if (item.DelaySeconds <= 0.001f)
                {
                    var ev = new FiredEvent(item.Kind, item.Channel, item.App, item.TextKey, null, item.AgeSeconds, item.Read);
                    fired.Add(ev);
                    if (immediate == null) immediate = new List<FiredEvent>();
                    immediate.Add(ev);
                }
                else
                {
                    pending.Add(new ScheduledEvent(elapsed + item.DelaySeconds, item.Kind, item.Channel, item.App, item.TextKey)
                    {
                        Tag = item.Tag
                    });
                }
            }
            return immediate;
        }

        private bool AlreadyScheduledOrFired(string kind, string channel, string textKey)
        {
            for (int i = 0; i < fired.Count; i++)
                if (fired[i].Kind == kind && fired[i].Channel == channel && fired[i].TextKey == textKey)
                    return true;
            for (int i = 0; i < pending.Count; i++)
                if (pending[i].Kind == kind && pending[i].Channel == channel && pending[i].TextKey == textKey)
                    return true;
            return false;
        }

        internal List<FiredEvent> Tick(float deltaTime)
        {
            if (deltaTime <= 0f || pending.Count == 0) return null;
            elapsed += deltaTime;
            List<FiredEvent> delivered = null;
            for (int i = 0; i < pending.Count; )
            {
                if (pending[i].DueTime <= elapsed)
                {
                    var item = pending[i];
                    pending.RemoveAt(i);
                    var ev = new FiredEvent(item.Kind, item.Channel, item.App, item.TextKey);
                    fired.Add(ev);
                    if (delivered == null) delivered = new List<FiredEvent>();
                    delivered.Add(ev);
                }
                else
                {
                    i++;
                }
            }
            return delivered;
        }

        internal List<FiredEvent> FlushPending(string kindFilter = null)
        {
            if (pending.Count == 0) return null;
            List<FiredEvent> delivered = null;
            for (int i = 0; i < pending.Count; )
            {
                if (kindFilter == null || string.Equals(pending[i].Kind, kindFilter, StringComparison.Ordinal))
                {
                    var item = pending[i];
                    pending.RemoveAt(i);
                    var ev = new FiredEvent(item.Kind, item.Channel, item.App, item.TextKey);
                    fired.Add(ev);
                    if (delivered == null) delivered = new List<FiredEvent>();
                    delivered.Add(ev);
                }
                else
                {
                    i++;
                }
            }
            return delivered;
        }

        internal ActionEvaluation Complete(bool? legitimate = null)
        {
            completed = true;
            evaluation = Evaluate(legitimate);
            return evaluation;
        }

        internal bool IsGroupDecided(string group)
        {
            foreach (string action in actionSet)
                if (definition.TryGetAction(action, out var def) && def.Group == group) return true;
            return false;
        }

        internal bool HasItems => definition.Items.Count > 0;

        // Výsledok jednej položky podľa pravidiel v JSON: null = bez rozhodnutia, inak či rozhodnutie získalo body.
        internal bool? ItemCorrect(string itemId)
        {
            for (int i = 0; i < definition.Items.Count; i++)
            {
                var item = definition.Items[i];
                if (item.Id != itemId) continue;
                if (!IsGroupDecided(item.Group)) return null;
                return item.Matches(actionSet);
            }
            return null;
        }

        internal bool AllItemsDecided
        {
            get
            {
                for (int i = 0; i < definition.Items.Count; i++)
                    if (!IsGroupDecided(definition.Items[i].Group)) return false;
                return HasItems;
            }
        }

        internal bool AnyItemDecided
        {
            get
            {
                for (int i = 0; i < definition.Items.Count; i++)
                    if (IsGroupDecided(definition.Items[i].Group)) return true;
                return false;
            }
        }

        // Bodovanie po položkách: sčíta body splnených položiek, skóre je podiel z možných bodov.
        // Text dôkazu a debriefu vyberie prvé pravidlo v scoring, ktorého minScore skóre dosahuje.
        private ActionEvaluation EvaluateItems(bool? legitimate)
        {
            int earned = 0, possible = 0;
            for (int i = 0; i < definition.Items.Count; i++)
            {
                var item = definition.Items[i];
                if (definition.IgnoreUnansweredItems && !IsGroupDecided(item.Group)) continue;
                possible += item.Points;
                if (item.Matches(actionSet)) earned += item.Points;
            }
            int score = possible > 0 ? (int)Math.Round(100.0 * earned / possible) : 0;
            ActionScoringRule chosen = definition.Scoring[definition.Scoring.Count - 1];
            for (int i = 0; i < definition.Scoring.Count; i++)
            {
                var rule = definition.Scoring[i];
                if (score >= rule.MinScore && rule.Matches(actionSet, legitimate)) { chosen = rule; break; }
            }
            return new ActionEvaluation(chosen.Id, definition.Indicator, earned, possible, score,
                chosen.Ending, chosen.EvidenceKey, chosen.Debrief);
        }

        internal ActionEvaluation Evaluate(bool? legitimate = null)
        {
            if (HasItems) return EvaluateItems(legitimate);
            for (int i = 0; i < definition.Scoring.Count; i++)
            {
                var rule = definition.Scoring[i];
                if (rule.Matches(actionSet, legitimate))
                {
                    return new ActionEvaluation(rule.Id, definition.Indicator, rule.Points,
                        definition.MaxPoints, rule.Score, rule.Ending, rule.EvidenceKey, rule.Debrief);
                }
            }
            var fallback = definition.Scoring[definition.Scoring.Count - 1];
            return new ActionEvaluation(fallback.Id, definition.Indicator, fallback.Points,
                definition.MaxPoints, fallback.Score, fallback.Ending, fallback.EvidenceKey, fallback.Debrief);
        }

        internal JObject Snapshot()
        {
            var actionsArray = new JArray();
            for (int i = 0; i < evidence.Count; i++)
                actionsArray.Add(evidence[i].ActionId);

            var firedArray = new JArray();
            for (int i = 0; i < fired.Count; i++)
            {
                if (fired[i].Text != null) continue;
                var item = new JObject
                {
                    ["kind"] = fired[i].Kind,
                    ["channel"] = fired[i].Channel,
                    ["app"] = fired[i].App,
                    ["textKey"] = fired[i].TextKey
                };
                if (fired[i].AgeSeconds > 0f) item["age"] = fired[i].AgeSeconds;
                if (fired[i].Read) item["read"] = true;
                firedArray.Add(item);
            }

            var pendingArray = new JArray();
            for (int i = 0; i < pending.Count; i++)
            {
                pendingArray.Add(new JObject
                {
                    ["due"] = Math.Max(0f, pending[i].DueTime - elapsed),
                    ["kind"] = pending[i].Kind,
                    ["channel"] = pending[i].Channel,
                    ["app"] = pending[i].App,
                    ["textKey"] = pending[i].TextKey
                });
            }

            return new JObject
            {
                ["schema"] = ActionScenarioDefinition.SchemaVersion,
                ["completed"] = completed,
                ["elapsed"] = elapsed,
                ["actions"] = actionsArray,
                ["fired"] = firedArray,
                ["pending"] = pendingArray
            };
        }

        internal bool Restore(JToken snapshot, bool? legitimate = null)
        {
            if (!(snapshot is JObject data)) return false;
            if (!string.Equals(ScenarioDefinition.ReadString(data["schema"]), ActionScenarioDefinition.SchemaVersion, StringComparison.Ordinal))
                return false;
            if (!(data["actions"] is JArray actionsArray)) return false;

            var restoredEvidence = new List<RecordedAction>();
            var restoredSet = new HashSet<string>(StringComparer.Ordinal);
            foreach (var item in actionsArray)
            {
                string actionId = ScenarioDefinition.ReadString(item);
                if (!definition.TryGetAction(actionId, out var def)) return false;
                if (restoredSet.Add(actionId))
                    restoredEvidence.Add(new RecordedAction(definition.Id, actionId, restoredEvidence.Count + 1, def.Graded));
            }

            var restoredFired = new List<FiredEvent>();
            if (data["fired"] is JArray firedArray)
            {
                foreach (var item in firedArray)
                {
                    var obj = item as JObject;
                    string kind = ScenarioDefinition.ReadString(obj?["kind"]);
                    string textKey = ScenarioDefinition.ReadString(obj?["textKey"]);
                    if (string.IsNullOrWhiteSpace(kind) || string.IsNullOrWhiteSpace(textKey)) continue;
                    float age = obj["age"] != null && (obj["age"].Type == JTokenType.Float || obj["age"].Type == JTokenType.Integer)
                        ? Math.Max(0f, (float)obj["age"]) : 0f;
                    restoredFired.Add(new FiredEvent(kind,
                        ScenarioDefinition.ReadString(obj["channel"]) ?? "",
                        ScenarioDefinition.ReadString(obj["app"]) ?? "",
                        textKey, null, age, obj["read"]?.Type == JTokenType.Boolean && (bool)obj["read"]));
                }
            }

            var restoredPending = new List<ScheduledEvent>();
            if (data["pending"] is JArray pendingArray)
            {
                foreach (var item in pendingArray)
                {
                    var obj = item as JObject;
                    string kind = ScenarioDefinition.ReadString(obj?["kind"]);
                    string textKey = ScenarioDefinition.ReadString(obj?["textKey"]);
                    if (string.IsNullOrWhiteSpace(kind) || string.IsNullOrWhiteSpace(textKey)) continue;
                    float due = obj["due"] != null && (obj["due"].Type == JTokenType.Float || obj["due"].Type == JTokenType.Integer)
                        ? Math.Max(0f, (float)obj["due"]) : 0f;
                    restoredPending.Add(new ScheduledEvent(due, kind,
                        ScenarioDefinition.ReadString(obj["channel"]) ?? "",
                        ScenarioDefinition.ReadString(obj["app"]) ?? "",
                        textKey));
                }
            }

            evidence.Clear();
            evidence.AddRange(restoredEvidence);
            actionSet.Clear();
            actionSet.UnionWith(restoredSet);
            fired.Clear();
            fired.AddRange(restoredFired);
            pending.Clear();
            pending.AddRange(restoredPending);
            elapsed = 0f;
            completed = data["completed"]?.Type == JTokenType.Boolean && (bool)data["completed"];
            evaluation = completed ? Evaluate(legitimate) : null;
            return true;
        }
    }
}
