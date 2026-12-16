using SimRacingSdk.DataManager.Shared.Catalog;

namespace SimRacingSdk.Lmu.DataManager.Cars;

public class LmuCarCsvExporter : ICatalogExporter<CarInfo>
{
    // The value the site's import has always been sent, rather than the car's own Year.
    private const string Year = "2025";

    public IReadOnlyList<string> Export(IReadOnlyCollection<CarInfo> entities)
    {
        var rows = entities.OrderBy(car => car.Manufacturer).ThenBy(car => car.DisplayName).Select(ToRow);

        return [CsvExportFile.WriteToDocuments("lmu-cars.csv", rows)];
    }

    private static string ToRow(CarInfo car)
    {
        return $"{car.Class},{car.DisplayName},{car.DisplayName},{Year},{car.Manufacturer}";
    }
}
