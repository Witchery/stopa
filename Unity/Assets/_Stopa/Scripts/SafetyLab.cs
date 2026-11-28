using System;
using System.Collections.Generic;

namespace Stopa
{
    public enum PasswordLevel { Empty, Weak, Fair, Strong }

    public static class SafetyLab
    {
        private static readonly string[] CommonPatterns =
        {
            "password", "qwerty", "heslo", "letmein", "admin", "123456", "abcdef"
        };

        public static bool IsExpectedHost(string address, string expectedHost)
        {
            return Uri.TryCreate(address, UriKind.Absolute, out var uri)
                && uri.Scheme == Uri.UriSchemeHttps
                && string.IsNullOrEmpty(uri.UserInfo)
                && uri.IsDefaultPort
                && string.Equals(uri.Host, expectedHost, StringComparison.OrdinalIgnoreCase);
        }

        public static PasswordLevel AssessPassword(string sample)
        {
            if (string.IsNullOrWhiteSpace(sample)) return PasswordLevel.Empty;
            if (sample.Length < 8 || new HashSet<char>(sample).Count < 4) return PasswordLevel.Weak;

            string normalized = sample.ToLowerInvariant();
            foreach (string pattern in CommonPatterns)
            {
                if (normalized.StartsWith(pattern, StringComparison.Ordinal))
                    return PasswordLevel.Weak;
            }

            return sample.Length >= 15 && new HashSet<char>(normalized).Count >= 8
                ? PasswordLevel.Strong
                : PasswordLevel.Fair;
        }
    }
}
