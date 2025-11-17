using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace Rogue.API.Helpers
{
    [ExcludeFromCodeCoverage]
    public static class ExtensionsHelper
    {
        internal const string EmailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        /// <summary>
        /// Validates whether the specified email address is in a valid format.
        /// </summary>
        /// <param name="email">The email address to validate.</param>
        /// <returns>
        /// <c>true</c> if the email address is not null, not empty, and matches the email format; otherwise, <c>false</c>.
        /// </returns>
        /// <remarks>
        /// This method checks if the email address is non-empty and matches a predefined regular expression pattern.
        /// The email is first converted to lowercase to ensure case-insensitivity.
        /// The regular expression used for validation is specified by the <c>EmailRegex</c> constant.
        /// <br>If the email address does not meet the format criteria, <c>false</c> is returned.
        /// </remarks>
        public static bool IsValidEmail(this string email) => !string.IsNullOrWhiteSpace(email) &&
           Regex.IsMatch(email.ToLower(), EmailRegex, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(250));
    }
}
