namespace back_end.src.Helper;

public static class EscapeLikePatternExtensions
{
    public static string EscapeLikePattern(string input)
    {
        return input
            .Replace("[", "[[]")
            .Replace("%", "[%]")
            .Replace("_", "[_]");
    }
}
