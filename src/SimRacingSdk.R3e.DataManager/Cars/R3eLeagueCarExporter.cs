using SimRacingSdk.DataManager.Shared.League;

namespace SimRacingSdk.R3e.DataManager.Cars;

public class R3eLeagueCarExporter : ILeagueCatalogExporter<CarInfo>
{
    private const string Game = "R3E";
    private const string FileName = "r3e-cars.json";

    // Cars missing from the game's selector can't be picked for a league race.
    public LeagueExportResult Export(IReadOnlyCollection<CarInfo> entities)
    {
        var cars = entities.Where(car => !car.NotInGameSelector).Select(ToLeagueCar).ToList();

        return LeagueCarCatalogWriter.WriteToDocuments(Game, FileName, cars);
    }

    private static LeagueCar ToLeagueCar(CarInfo car)
    {
        return new LeagueCar
        {
            GameCarId = car.GameId.ToString(),
            DisplayName = car.DisplayName,
            Manufacturer = car.Manufacturer,
            Model = car.Name,
            Classes = [car.Class],
            Extras = new Dictionary<string, object?>
            {
                ["isFree"] = car.IsFree
            }
        };
    }
}
