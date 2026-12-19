using SimRacingSdk.DataManager.Shared.League;

namespace SimRacingSdk.Ams2.DataManager.Cars;

public class Ams2LeagueCarExporter : ILeagueCatalogExporter<CarInfo>
{
    private const string Game = "AMS2";
    private const string FileName = "ams2-cars.json";

    // A car the dedicated server doesn't list can't be raced in a league.
    public LeagueExportResult Export(IReadOnlyCollection<CarInfo> entities)
    {
        var cars = entities.Where(car => !car.NotOnDedicatedServer).Select(ToLeagueCar).ToList();

        return LeagueCarCatalogWriter.WriteToDocuments(Game, FileName, cars);
    }

    private static LeagueCar ToLeagueCar(CarInfo car)
    {
        return new LeagueCar
        {
            GameCarId = car.ServerVehicleId?.ToString() ?? string.Empty,
            DisplayName = car.DisplayName,
            Manufacturer = car.Manufacturer,
            Model = car.Model,
            Classes = [car.Class],
            Extras = new Dictionary<string, object?> { ["dlcPack"] = car.DlcPack, ["rawClass"] = car.RawClass }
        };
    }
}
