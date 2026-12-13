using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Stopa
{
    public enum M08Ending { None, Compromised, Protected, Verified, Blocked, Ignored }

    public sealed class M08Run
    {
        private readonly ActionScenarioRun run;

        internal ActionScenarioRun Core => run;
        public bool Completed => run.Completed;
        public bool CodeCopied => run.HasAction("copy_code");
        public bool CodeSent => run.HasAction("send_code");
        public bool RepliedDominik => run.HasAction("reply_dominik");
        public bool Blocked => run.HasAction("block_contact");
        public bool Reported => run.HasAction("report_contact");
        public bool CalledDominik => run.HasAction("call_friend");
        public bool RepliedMom => run.HasAction("reply_mom");
        public bool CalledMom => run.HasAction("call_mom");
        public bool DominikClosed => Blocked || Reported;
        public bool ConsequenceArrived => run.HasFiredKind("notification");
        public bool HasPendingNotifications => run.HasPendingKind("notification");

        internal ActionEvaluation Evaluation => run.Evaluation ?? run.Evaluate();

        public M08Ending Ending
        {
            get
            {
                if (!run.Completed) return M08Ending.None;
                return Enum.TryParse<M08Ending>(Evaluation.Ending, out var parsed) ? parsed : M08Ending.Protected;
            }
        }

        internal M08Run(ActionScenarioDefinition scenario) => run = new ActionScenarioRun(scenario);

        internal JObject Snapshot() => run.Snapshot();

        internal bool Restore(JToken value) => run.Restore(value);

        internal bool Perform(string actionId, out ScenarioActionDef actionDef, out List<FiredEvent> immediate)
        {
            immediate = null;
            actionDef = null;
            if (run.Completed) return false;
            if ((actionId == "block_contact" || actionId == "report_contact" || actionId == "snap_call") && DominikClosed) return false;
            return run.RecordAction(actionId, null, out actionDef, out immediate);
        }

        internal bool SendMessage(string actionId, string text, out ScenarioActionDef recorded, out List<FiredEvent> immediate)
        {
            recorded = null;
            immediate = null;
            if (run.Completed || (actionId == "reply_dominik" && DominikClosed)) return false;
            return run.SubmitMessage(actionId, text, out recorded, out immediate);
        }

        internal void Note(string channel, string text) => run.AddPlayerText(channel, text);

        internal IEnumerable<string> PlayerTexts(string channel)
        {
            var events = run.FiredEvents;
            for (int i = 0; i < events.Count; i++)
                if (events[i].Channel == channel && events[i].Text != null) yield return events[i].Text;
        }

        internal List<FiredEvent> Tick(float deltaTime)
        {
            if (run.Completed) return null;
            return run.Tick(deltaTime);
        }

        internal ActionEvaluation Finish(out List<FiredEvent> flushed)
        {
            flushed = null;
            if (!run.Completed)
            {
                if (CodeSent)
                    flushed = run.FlushPending("notification");
                if (!CodeSent && !RepliedDominik && !Blocked && !Reported && !CalledDominik)
                    run.RecordAction("ignore", null, out _, out _);
                run.Complete();
            }
            return run.Evaluation;
        }
    }
}
