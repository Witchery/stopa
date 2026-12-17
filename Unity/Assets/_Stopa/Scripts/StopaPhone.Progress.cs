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
            foreach (var pair in actionCases) investigations[pair.Key] = pair.Value.Snapshot();
            var scores = new JObject();
            foreach (var pair in activityScores) scores[pair.Key] = pair.Value;
            var evidence = new JObject();
            foreach (var pair in activityEvidence) evidence[pair.Key] = pair.Value;
            var progress = new JObject
            {
                ["started"] = started,
                ["dismissedAlerts"] = dismissedAlerts,
                ["chat"] = run.Completed ? run.Snapshot() : null,
                ["mixed"] = caseMixReady,
                ["rulesSeen"] = rulesSeen,
                ["storyCardsCompleted"] = storyCardsCompleted,
                ["leaks"] = new JArray(leaks),
                ["nikoLeaks"] = new JArray(nikoLeaks),
                ["newMessages"] = new JArray(newMessages),
                ["trusted"] = new JArray(trustedCases),
                ["solved"] = new JArray(solvedCases),
                ["cases"] = investigations,
                ["scores"] = scores,
                ["evidence"] = evidence,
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
            rulesSeen = Flag(progress["rulesSeen"]);
            foreach (var entry in DossierEntries)
                if (Includes(progress["leaks"], entry.id)) leaks.Add(entry.id);
            foreach (var field in NikoFields)
                if (Includes(progress["nikoLeaks"], field)) nikoLeaks.Add(field);
            if (progress["room"] is JObject roomProgress)
            {
                SavedCurtainsClosed = Flag(roomProgress["curtains"]);
                wardrobeNoteRead = Flag(roomProgress["note"]);
                wardrobePhotoRead = Flag(roomProgress["photo"]);
            }
            run.Restore(progress["chat"]);
            ReadNumber(progress["dismissedAlerts"], IncomingCount("system"), out dismissedAlerts);
            storyCardsCompleted = run.Completed && Flag(progress["storyCardsCompleted"]);
            caseMixReady = Flag(progress["mixed"]);
            if (caseMixReady)
            {
                var investigations = progress["cases"] as JObject;
                foreach (string id in CaseIds)
                {
                    if (id != "m11" && Includes(progress["trusted"], id)) trustedCases.Add(id);
                    if (Includes(progress["newMessages"], id)) newMessages.Add(id);
                    if (Includes(progress["solved"], id)) solvedCases.Add(id);
                    if (investigations?[id] == null) continue;
                    if (id == "m11")
                    {
                        var investigation = new ScenarioRun(CaseGraph(id));
                        if (investigation.Restore(investigations[id])) cases[id] = investigation;
                        else solvedCases.Remove(id);
                    }
                    else
                    {
                        var investigation = new ActionScenarioRun(ActionCaseDef(id), trustedCases.Contains(id));
                        if (investigation.Restore(investigations[id], trustedCases.Contains(id)))
                            actionCases[id] = investigation;
                    }
                }
            }
            // M13 (Pošta) nie je v Prípadoch ani v mixe pravých a falošných variantov, obnovuje sa samostatne.
            if (progress["cases"]?[MailCase] is JToken mailCase)
            {
                var mailRun = new ActionScenarioRun(ActionCaseDef(MailCase), false);
                if (mailRun.Restore(mailCase, false)) actionCases[MailCase] = mailRun;
            }
            if (progress["scores"] is JObject scores)
                foreach (var category in ScoreActivities)
                    foreach (string indicator in category)
                        if (ReadNumber(scores[indicator], 100, out int score)) activityScores[indicator] = score;
            if (progress["evidence"] is JObject evidence)
                foreach (var category in ScoreActivities)
                    foreach (string indicator in category)
                        if (evidence[indicator]?.Type == JTokenType.String)
                            activityEvidence[indicator] = (string)evidence[indicator];
            if (!cases.ContainsKey("m11"))
            {
                activityScores.Remove("3.1");
                activityScores.Remove("5.1");
                activityEvidence.Remove("3.1");
                activityEvidence.Remove("5.1");
            }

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
