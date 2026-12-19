namespace SimRacingSdk.DataManager.Shared.League;

public static class LeagueTrackValidator
{
    public static IReadOnlyList<string> Problems(IReadOnlyCollection<LeagueTrack> tracks)
    {
        return DuplicateProblems.Of(tracks, track => track.GameLayoutId, "Game layout id", "layouts")
            .Concat(DuplicateProblems.Of(tracks, track => track.DisplayName, "Display name", "layouts"))
            .Concat(tracks.Where(track => string.IsNullOrWhiteSpace(track.GameLayoutId)).Select(track => $"{track.DisplayName} has no game layout id"))
            .Concat(tracks.Where(track => string.IsNullOrWhiteSpace(track.CountryCode)).Select(track => $"{track.DisplayName} has no country code"))
            .ToList();
    }
}
