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

        private static string ReadString(JToken token) => token?.Type == JTokenType.String ? (string)token : null;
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
}
