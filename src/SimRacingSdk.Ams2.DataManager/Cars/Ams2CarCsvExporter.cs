using SimRacingSdk.DataManager.Shared.Catalog;

namespace SimRacingSdk.Ams2.DataManager.Cars;

public class Ams2CarCsvExporter : ICatalogExporter<CarInfo>
{
    // The catalog has no year, and the site's import expects one.
    private const string Year = "2025";

    public IReadOnlyList<string> Export(IReadOnlyCollection<CarInfo> entities)
    {
        var rows = entities.OrderBy(car => car.Class).ThenBy(car => car.Model).Select(ToRow);

        return [CsvExportFile.WriteToDocuments("ams2-cars.csv", rows)];
    }

    private static string ToRow(CarInfo car)
    {
        return $"{car.Class},{car.Model},{car.Model},{Year},{car.Manufacturer},{car.DlcPack}";
    }
}
