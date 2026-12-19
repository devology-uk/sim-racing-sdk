namespace SimRacingSdk.DataManager.Shared.League;

public static class DuplicateProblems
{
    public static IEnumerable<string> Of<TEntry>(IEnumerable<TEntry> entries, Func<TEntry, string> key, string label, string plural)
    {
        return entries.Where(entry => !string.IsNullOrWhiteSpace(key(entry)))
            .GroupBy(key, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => $"{label} \"{group.Key}\" is shared by {group.Count()} {plural}");
    }
}
