namespace SimRacingSdk.DataManager.Shared.League;

public static class LeagueCarCatalogWriter
{
    // Refuses to write anything when a car would be ambiguous or unclassed in the league tools.
    public static LeagueExportResult WriteToDocuments(string game, string fileName, IReadOnlyCollection<LeagueCar> cars)
    {
        var problems = LeagueCarValidator.Problems(cars);
        if(problems.Count > 0)
        {
            return LeagueExportResult.Refused(problems);
        }

        var catalog = new LeagueCarCatalog
        {
            Game = game,
            ExportedAt = DateTime.UtcNow,
            Cars = cars.OrderBy(car => car.DisplayName, StringComparer.OrdinalIgnoreCase).ToList()
        };

        return LeagueExportResult.Written(LeagueJsonFile.WriteToDocuments(fileName, catalog), catalog.Cars.Count);
    }
}
