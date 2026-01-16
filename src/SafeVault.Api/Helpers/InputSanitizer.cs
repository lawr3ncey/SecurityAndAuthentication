using System.Text.RegularExpressions;

namespace SafeVault.Api.Helpers
{
    public static class InputSanitizer
    {
        // Removes potentially dangerous characters and scripts from input
        public static string Sanitize(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // Remove script tags and HTML
            string sanitized = Regex.Replace(input, "<.*?>", string.Empty);

            // Remove SQL meta-characters
            sanitized = Regex.Replace(sanitized, "[;'\"]", string.Empty);

            // Remove common XSS and SQL keywords
            sanitized = Regex.Replace(sanitized, @"(script|onerror|onload|javascript|alert|drop|table|insert|update|delete|select|--)", string.Empty, RegexOptions.IgnoreCase);

            // Optionally, allow only alphanumeric and a few safe characters
            sanitized = Regex.Replace(sanitized, "[^a-zA-Z0-9@._-]", string.Empty);

            return sanitized;
        }
    }
}
