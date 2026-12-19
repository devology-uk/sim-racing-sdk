namespace SimRacingSdk.DataManager.Shared.League;

public static class LeagueTrackCatalogWriter
{
    // Refuses to write anything when a layout would be ambiguous or flagless in the league tools.
    public static LeagueExportResult WriteToDocuments(string game, string fileName, IReadOnlyCollection<LeagueTrack> tracks)
    {
        var problems = LeagueTrackValidator.Problems(tracks);
        if(problems.Count > 0)
        {
            return LeagueExportResult.Refused(problems);
        }

        var catalog = new LeagueTrackCatalog
        {
            Game = game,
            ExportedAt = DateTime.UtcNow,
            Tracks = tracks.OrderBy(track => track.DisplayName, StringComparer.OrdinalIgnoreCase).ToList()
        };

        return LeagueExportResult.Written(LeagueJsonFile.WriteToDocuments(fileName, catalog), catalog.Tracks.Count);
    }
}
