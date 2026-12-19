using SimRacingSdk.Acc.Core.Abstractions;
using SimRacingSdk.Acc.Core.Models;
using SimRacingSdk.DataManager.Shared.League;

namespace SimRacingSdk.Acc.Demo.CarExplorer;

// ACC has no Data Manager and its catalog is final, so the display name rule (catalog name plus year) lives here.
public class AccLeagueCarExporter : ILeagueCatalogExporter<AccCarInfo>
{
    private const string Game = "ACC";
    private const string FileName = "acc-cars.json";

    private readonly IAccCarInfoProvider carInfoProvider;

    public AccLeagueCarExporter(IAccCarInfoProvider carInfoProvider)
    {
        this.carInfoProvider = carInfoProvider;
    }

    public LeagueExportResult Export(IReadOnlyCollection<AccCarInfo> entities)
    {
        var cars = entities.Select(this.ToLeagueCar).ToList();

        return LeagueCarCatalogWriter.WriteToDocuments(Game, FileName, cars);
    }

    private LeagueCar ToLeagueCar(AccCarInfo car)
    {
        return new LeagueCar
        {
            GameCarId = car.ModelId.ToString(),
            DisplayName = this.carInfoProvider.GetCarDisplayNameWithYear(car.ModelId),
            Manufacturer = car.ManufacturerTag,
            Model = car.DisplayName,
            Classes = [car.Class],
            Year = car.Year,
            Extras = new Dictionary<string, object?>
            {
                ["accModelName"] = car.AccName,
                ["maxFuel"] = car.MaxFuel,
                ["maxRpm"] = car.MaxRpm
            }
        };
    }
}
