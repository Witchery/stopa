using Newtonsoft.Json.Linq;

namespace Stopa
{
    // Mail 0 is the separately assessed gallery. Only the first decision for each M13 mail counts.
    internal sealed class InboxDecisions
    {
        internal const int Open = 1, Report = 2, Delete = 3;
        private readonly int[] first = new int[4];
        private int removed;

        internal bool Finished => System.Array.IndexOf(first, 0) < 0;
        internal bool Removed(int id) => (removed & (1 << (id - 1))) != 0;
        internal int Score
        {
            get
            {
                int points = 0;
                for (int i = 0; i < first.Length; i++)
                {
                    bool legitimate = i == 0 || i == 2;
                    if (first[i] != 0 && (first[i] == Open) == legitimate) points += 25;
                }
                return points;
            }
        }

        internal void Record(int id, int action)
        {
            if (id < 1 || id > first.Length || action < Open || action > Delete || Removed(id)) return;
            if (first[id - 1] == 0) first[id - 1] = action;
            if (action != Open) removed |= 1 << (id - 1);
        }

        internal JObject Snapshot() => new JObject { ["first"] = new JArray(first), ["removed"] = removed };

        internal void Restore(JToken token)
        {
            if (token is not JObject obj || obj["first"] is not JArray items || items.Count != 4) return;
            for (int i = 0; i < items.Count; i++)
                if (int.TryParse(items[i].ToString(), out int action)) Record(i + 1, action);
            if (int.TryParse(obj["removed"]?.ToString(), out int mask))
                for (int i = 0; i < items.Count; i++)
                    if (first[i] != 0 && (mask & (1 << i)) != 0) removed |= 1 << i;
        }
    }
}
