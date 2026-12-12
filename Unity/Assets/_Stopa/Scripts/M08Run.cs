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
        public bool AskedWhy => run.HasAction("ask_why");
        public bool Refused => run.HasAction("refuse_code");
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

        internal bool Perform(string actionId, out ScenarioActionDef actionDef, out List<FiredEvent> immediate,
            string playerText = null)
        {
            immediate = null;
            actionDef = null;
            if (run.Completed) return false;
            if (actionId == "send_code" && DominikClosed) return false;
            if ((actionId == "block_contact" || actionId == "report_contact") && DominikClosed) return false;
            return run.RecordAction(actionId, null, out actionDef, out immediate, playerText);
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
                if (!CodeSent && !Refused && !Blocked && !Reported && !CalledDominik)
                    run.RecordAction("ignore", null, out _, out _);
                run.Complete();
            }
            return run.Evaluation;
        }
    }
}
