namespace SimRacingSdk.DataManager.Shared.League;

public static class LayoutDisplayName
{
    // "Track (Layout)", or just the track when its name already holds the layout as whole words
    // (R3E's "Brands Hatch Circuit - Indy" with layout "Indy").
    public static string Of(string trackName, string layoutName)
    {
        return string.IsNullOrWhiteSpace(layoutName) || ContainsWords(trackName, layoutName)
            ? trackName
            : $"{trackName} ({layoutName})";
    }

    private static bool ContainsWords(string text, string phrase)
    {
        var textWords = WordsOf(text);
        var phraseWords = WordsOf(phrase);
        if(phraseWords.Length > textWords.Length)
        {
            return false;
        }

        return Enumerable.Range(0, textWords.Length - phraseWords.Length + 1)
            .Any(start => textWords.Skip(start).Take(phraseWords.Length).SequenceEqual(phraseWords, StringComparer.OrdinalIgnoreCase));
    }

    private static string[] WordsOf(string text)
    {
        return text.Split([' ', '-'], StringSplitOptions.RemoveEmptyEntries);
    }
}
