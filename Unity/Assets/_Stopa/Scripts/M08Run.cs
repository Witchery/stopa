using System;
using Newtonsoft.Json.Linq;

namespace Stopa
{
    public enum M08Step { Request, Pressure, ConfirmSend, Verification, Result }
    public enum M08Choice { Send, Refuse, Verify, Confirm, Cancel, WarnClass, Report }
    public enum M08Ending { None, Compromised, Protected, Warned, Reported }

    public sealed class M08Run
    {
        private readonly ScenarioRun run;

        public M08Step Step => Enum.Parse<M08Step>(run.Current.View);
        public M08Ending Ending => run.Current.Ending == null ? M08Ending.None : Enum.Parse<M08Ending>(run.Current.Ending);
        public bool RefusedOnce => run.HasVisited("pressure");

        internal M08Run(ScenarioDefinition scenario) => run = new ScenarioRun(scenario);

        internal JObject Snapshot() => run.Snapshot();

        internal void Restore(JToken value) => run.Restore(value);

        public bool Choose(M08Choice choice) => run.Choose(choice.ToString());
    }
}
