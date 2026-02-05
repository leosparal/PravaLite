namespace PravaLite;

public static class SharedFunctions
{
    public static string StripHTML(string input)
    {
        return System.Text.RegularExpressions.Regex.Replace(input, "<.*?>", String.Empty);
    }
}
