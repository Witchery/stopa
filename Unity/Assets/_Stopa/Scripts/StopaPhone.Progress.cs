using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private const string ProgressSaveKey = "Stopa.Progress.v1";

        private void SaveProgress()
        {
            var investigations = new JObject();
            foreach (var pair in cases) investigations[pair.Key] = pair.Value.Snapshot();
            var scores = new JObject();
            foreach (var pair in activityScores) scores[pair.Key] = pair.Value;
            var progress = new JObject
            {
                ["started"] = started,
                ["chat"] = run.Snapshot(),
                ["mixed"] = caseMixReady,
                ["trusted"] = new JArray(trustedCases),
                ["evidenceFirst"] = new JArray(evidenceFirst),
                ["solved"] = new JArray(solvedCases),
                ["cases"] = investigations,
                ["scores"] = scores,
                ["room"] = new JObject
                {
                    ["curtains"] = SavedCurtainsClosed,
                    ["note"] = wardrobeNoteRead,
                    ["photo"] = wardrobePhotoRead
                },
                ["links"] = new JObject
                {
                    ["index"] = linkIndex,
                    ["correct"] = linkCorrect,
                    ["inspected"] = linkInspected,
                    ["answered"] = linkAnswered,
                    ["lastCorrect"] = lastLinkCorrect
                }
            };
            PlayerPrefs.SetString(ProgressSaveKey, progress.ToString(Formatting.None));
            PlayerPrefs.Save();
        }

        private void LoadProgress()
        {
            string saved = PlayerPrefs.GetString(ProgressSaveKey);
            if (string.IsNullOrEmpty(saved)) return;
            JObject progress;
            try { progress = JObject.Parse(saved); }
            catch (JsonException)
            {
                Debug.LogWarning("STOPA could not read local progress.");
                return;
            }
            started = Flag(progress["started"]);
            if (progress["room"] is JObject roomProgress)
            {
                SavedCurtainsClosed = Flag(roomProgress["curtains"]);
                wardrobeNoteRead = Flag(roomProgress["note"]);
                wardrobePhotoRead = Flag(roomProgress["photo"]);
            }
            run.Restore(progress["chat"]);
            caseMixReady = Flag(progress["mixed"]);
            if (caseMixReady)
            {
                var investigations = progress["cases"] as JObject;
                foreach (string id in CaseIds)
                {
                    if (Includes(progress["trusted"], id)) trustedCases.Add(id);
                    if (Includes(progress["evidenceFirst"], id)) evidenceFirst.Add(id);
                    if (Includes(progress["solved"], id)) solvedCases.Add(id);
                    if (investigations?[id] == null) continue;
                    var investigation = new ScenarioRun(CaseGraph(id));
                    if (investigation.Restore(investigations[id])) cases[id] = investigation;
                }
            }
            if (progress["scores"] is JObject scores)
                foreach (var category in ScoreActivities)
                    foreach (string indicator in category)
                        if (ReadNumber(scores[indicator], 100, out int score)) activityScores[indicator] = score;

            if (progress["links"] is JObject links && ReadNumber(links["index"], PracticeLinks.Length, out int index))
            {
                linkIndex = index;
                linkInspected = index < PracticeLinks.Length && Flag(links["inspected"]);
                linkAnswered = linkInspected && Flag(links["answered"]);
                lastLinkCorrect = linkAnswered && Flag(links["lastCorrect"]);
                if (ReadNumber(links["correct"], index + (linkAnswered ? 1 : 0), out int correct))
                    linkCorrect = correct;
            }
        }

        private static bool Flag(JToken value) => value?.Type == JTokenType.Boolean && (bool)value;

        private static bool Includes(JToken value, string id)
        {
            if (value is JArray ids)
                foreach (var item in ids)
                    if (item.Type == JTokenType.String && string.Equals((string)item, id, StringComparison.Ordinal)) return true;
            return false;
        }

        private static bool ReadNumber(JToken value, int max, out int number)
        {
            number = 0;
            return value?.Type == JTokenType.Integer && int.TryParse(value.ToString(), out number) && number >= 0 && number <= max;
        }
    }
}
