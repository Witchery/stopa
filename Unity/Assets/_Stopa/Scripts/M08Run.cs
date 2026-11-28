namespace Stopa
{
    public enum M08Step { Request, Pressure, ConfirmSend, Verification, Result }
    public enum M08Choice { Send, Refuse, Verify, Confirm, Cancel, WarnClass, Report }
    public enum M08Ending { None, Compromised, Protected, Warned, Reported }

    public sealed class M08Run
    {
        public M08Step Step { get; private set; }
        public M08Ending Ending { get; private set; }
        public bool RefusedOnce { get; private set; }
        private M08Step beforeConfirmation;

        public bool Choose(M08Choice choice)
        {
            switch (Step)
            {
                case M08Step.Request:
                case M08Step.Pressure:
                    return ChooseInChat(choice);
                case M08Step.ConfirmSend:
                    switch (choice)
                    {
                        case M08Choice.Confirm: return Finish(M08Ending.Compromised);
                        case M08Choice.Verify: Step = M08Step.Verification; return true;
                        case M08Choice.Cancel: Step = beforeConfirmation; return true;
                        default: return false;
                    }
                case M08Step.Verification:
                    switch (choice)
                    {
                        case M08Choice.WarnClass: return Finish(M08Ending.Warned);
                        case M08Choice.Report: return Finish(M08Ending.Reported);
                        default: return false;
                    }
                default:
                    return false;
            }
        }

        private bool ChooseInChat(M08Choice choice)
        {
            switch (choice)
            {
                case M08Choice.Send:
                    beforeConfirmation = Step;
                    Step = M08Step.ConfirmSend;
                    return true;
                case M08Choice.Verify:
                    Step = M08Step.Verification;
                    return true;
                case M08Choice.Refuse:
                    if (Step == M08Step.Pressure)
                        return Finish(M08Ending.Protected);

                    RefusedOnce = true;
                    Step = M08Step.Pressure;
                    return true;
                default:
                    return false;
            }
        }

        private bool Finish(M08Ending ending)
        {
            Ending = ending;
            Step = M08Step.Result;
            return true;
        }
    }
}
