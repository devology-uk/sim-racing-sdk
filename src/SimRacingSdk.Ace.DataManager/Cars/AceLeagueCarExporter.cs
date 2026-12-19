using SimRacingSdk.DataManager.Shared.League;

namespace SimRacingSdk.Ace.DataManager.Cars;

public class AceLeagueCarExporter : ILeagueCatalogExporter<CarInfo>
{
    private const string Game = "ACE";
    private const string FileName = "ace-cars.json";

    public LeagueExportResult Export(IReadOnlyCollection<CarInfo> entities)
    {
        var cars = entities.Select(ToLeagueCar).ToList();

        return LeagueCarCatalogWriter.WriteToDocuments(Game, FileName, cars);
    }

    private static LeagueCar ToLeagueCar(CarInfo car)
    {
        return new LeagueCar
        {
            GameCarId = car.ModelId,
            DisplayName = car.DisplayName,
            Manufacturer = car.Manufacturer,
            Model = car.Name,
            Variant = car.Variant,
            Classes = ClassesOf(car),
            Year = car.Year,
            Extras = new Dictionary<string, object?> { ["performanceIndicator"] = car.PerformanceRating }
        };
    }

    private static IReadOnlyList<string> ClassesOf(CarInfo car)
    {
        return car.LeagueClass.Split(':', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
