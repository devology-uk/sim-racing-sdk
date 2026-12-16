using System.Globalization;
using SimRacingSdk.DataManager.Shared.Catalog;

namespace SimRacingSdk.Ace.DataManager.Cars;

public class AceCarCsvExporter : ICatalogExporter<CarInfo>
{
    public IReadOnlyList<string> Export(IReadOnlyCollection<CarInfo> entities)
    {
        var rows = entities.OrderBy(car => car.Manufacturer, StringComparer.Ordinal)
            .ThenBy(car => car.Name, StringComparer.Ordinal)
            .ThenBy(car => car.ModelId, StringComparer.Ordinal)
            .ThenBy(car => car.PerformanceRating)
            .Select(ToRow);

        return [CsvExportFile.WriteToDocuments("ace-cars.csv", rows)];
    }

    private static string ToRow(CarInfo car)
    {
        return string.Join(",",
            CsvExportFile.Quoted(FullName(car)),
            CsvExportFile.Quoted(car.RacingClass),
            CsvExportFile.Quoted(car.Year.ToString(CultureInfo.InvariantCulture)),
            CsvExportFile.Quoted(car.Manufacturer),
            CsvExportFile.Quoted(car.ModelId),
            CsvExportFile.Quoted(car.PerformanceRating.ToString(CultureInfo.InvariantCulture)));
    }

    private static string FullName(CarInfo car)
    {
        return string.IsNullOrEmpty(car.Variant) ? $"{car.Manufacturer} {car.Name}" : $"{car.Manufacturer} {car.Variant}";
    }
}
