using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Rogue.API.Helpers
{
    /// <summary>
    /// Helper class for natural sorting of InvoiceNo (handles numeric parts correctly).
    /// Example: "INV 2" comes before "INV 10" instead of lexicographical sorting.
    /// </summary>
    public class NaturalStringComparerSortingHelper : IComparer<string>
    {
        public int Compare(string x, string y)
        {
            if (x == y) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            return CompareNatural(x, y);
        }

        private static int CompareNatural(string str1, string str2)
        {
            // Ensure null values are handled properly
            if (string.IsNullOrEmpty(str1)) return -1;
            if (string.IsNullOrEmpty(str2)) return 1;

            // Regex to split letters and numbers separately
            var regex = new Regex(@"(\d+|\D+)", RegexOptions.Compiled);

            var parts1 = regex.Matches(str1);
            var parts2 = regex.Matches(str2);

            int minLength = Math.Min(parts1.Count, parts2.Count);

            for (int i = 0; i < minLength; i++)
            {
                string part1 = parts1[i].Value;
                string part2 = parts2[i].Value;

                // If both parts are numbers, compare numerically
                if (int.TryParse(part1, out int num1) && int.TryParse(part2, out int num2))
                {
                    int result = num1.CompareTo(num2);
                    if (result != 0) return result;
                }
                else // Otherwise, compare lexicographically
                {
                    int result = string.Compare(part1, part2, StringComparison.OrdinalIgnoreCase);
                    if (result != 0) return result;
                }
            }

            // If one is longer, it should come after the shorter one
            return parts1.Count.CompareTo(parts2.Count);
        }
    }
}
