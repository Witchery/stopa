using System;
using System.Collections.Generic;

namespace Stopa
{
    public enum PasswordLevel { Empty, Weak, Fair, Strong }
    internal enum PasswordIssue { None, Short, Common, Repeated, Sequence, AddWords }

    public static class SafetyLab
    {
        private static readonly string[] CommonPatterns =
        {
            "password", "qwerty", "qwertz", "azerty", "heslo", "letmein", "admin", "welcome"
        };

        public static bool IsExpectedHost(string address, string expectedHost)
        {
            return Uri.TryCreate(address, UriKind.Absolute, out var uri)
                && uri.Scheme == Uri.UriSchemeHttps
                && string.IsNullOrEmpty(uri.UserInfo)
                && uri.IsDefaultPort
                && string.Equals(uri.Host, expectedHost, StringComparison.OrdinalIgnoreCase);
        }

        public static PasswordLevel AssessPassword(string sample) => AssessPassword(sample, out _);

        internal static PasswordLevel AssessPassword(string sample, out PasswordIssue issue)
        {
            issue = PasswordIssue.None;
            if (string.IsNullOrWhiteSpace(sample)) return PasswordLevel.Empty;
            string normalized = sample.Trim().ToLowerInvariant();
            int variety = new HashSet<char>(normalized).Count;
            if (IsCommonPattern(normalized)) issue = PasswordIssue.Common;
            else if (IsRepeated(normalized)) issue = PasswordIssue.Repeated;
            else if (HasSequence(normalized)) issue = PasswordIssue.Sequence;
            else if (normalized.Length < 8) issue = PasswordIssue.Short;
            else if (variety < 4) issue = PasswordIssue.Repeated;
            if (issue != PasswordIssue.None) return PasswordLevel.Weak;
            if (normalized.Length >= 15 && variety >= 8) return PasswordLevel.Strong;
            issue = PasswordIssue.AddWords;
            return PasswordLevel.Fair;
        }

        private static bool IsCommonPattern(string sample)
        {
            foreach (string word in CommonPatterns)
            {
                if (!sample.StartsWith(word, StringComparison.Ordinal)) continue;
                bool decoratedWord = true;
                for (int i = word.Length; i < sample.Length; i++)
                    decoratedWord &= char.IsDigit(sample[i]) || char.IsPunctuation(sample[i]) || char.IsSymbol(sample[i]);
                if (decoratedWord) return true;
            }
            return false;
        }

        private static bool IsRepeated(string sample)
        {
            for (int width = 1; width <= sample.Length / 2; width++)
            {
                if (sample.Length % width != 0) continue;
                int offset = width;
                while (offset < sample.Length && sample[offset] == sample[offset % width]) offset++;
                if (offset == sample.Length) return true;
            }
            return false;
        }

        private static bool HasSequence(string sample)
        {
            int steps = 0;
            int previous = 0;
            for (int i = 1; i < sample.Length; i++)
            {
                char first = sample[i - 1];
                char second = sample[i];
                int step = second - first;
                bool sameRange = first >= '0' && first <= '9' && second >= '0' && second <= '9'
                    || first >= 'a' && first <= 'z' && second >= 'a' && second <= 'z';
                steps = sameRange && Math.Abs(step) == 1 ? (step == previous ? steps + 1 : 1) : 0;
                if (steps >= 5) return true;
                previous = step;
            }
            return false;
        }
    }
}
