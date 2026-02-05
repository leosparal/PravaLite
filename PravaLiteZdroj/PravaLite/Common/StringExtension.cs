using System.Text.RegularExpressions;

namespace PravaLite.Common
{
    public static class StringExtension
    {
        public static string StripHTML(this string input)
        {
            return Regex.Replace(input, "<.*?>", String.Empty);
        }
    }
}
