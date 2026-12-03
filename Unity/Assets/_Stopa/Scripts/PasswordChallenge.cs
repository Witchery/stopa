using System;

namespace Stopa
{
    internal enum PasswordChallengeStep { Create, Recall, Result }
    internal enum PasswordSubmission { Missing, Remember, Different, Judged }

    internal sealed class PasswordChallenge
    {
        private string draft = "";

        internal PasswordChallengeStep Step { get; private set; }
        internal PasswordLevel Level { get; private set; }
        internal PasswordIssue Issue { get; private set; }
        internal string DemoPassword { get; private set; } = "";
        internal bool Completed => Level == PasswordLevel.Strong;

        internal PasswordSubmission Submit(string input)
        {
            if (Step == PasswordChallengeStep.Result) return PasswordSubmission.Judged;
            if (string.IsNullOrWhiteSpace(input)) return PasswordSubmission.Missing;
            if (Step == PasswordChallengeStep.Create)
            {
                draft = input;
                Step = PasswordChallengeStep.Recall;
                return PasswordSubmission.Remember;
            }

            if (!string.Equals(draft, input, StringComparison.Ordinal)) return PasswordSubmission.Different;
            Level = SafetyLab.AssessPassword(draft, out var issue);
            Issue = issue;
            DemoPassword = Level == PasswordLevel.Weak ? draft : "";
            draft = "";
            Step = PasswordChallengeStep.Result;
            return PasswordSubmission.Judged;
        }

        internal void Reset()
        {
            draft = DemoPassword = "";
            Step = PasswordChallengeStep.Create;
            Level = PasswordLevel.Empty;
            Issue = PasswordIssue.None;
        }
    }
}
