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
            CsvExportFile.Quoted(car.LeagueClass),
            CsvExportFile.Quoted(car.Year.ToString(CultureInfo.InvariantCulture)),
            CsvExportFile.Quoted(car.Manufacturer),
            CsvExportFile.Quoted(car.ModelId),
            CsvExportFile.Quoted(car.PerformanceRating.ToString(CultureInfo.InvariantCulture)));
    }

    private static string FullName(CarInfo car)
    {
        return string.IsNullOrEmpty(car.Variant)
            ? $"{car.Manufacturer} {car.Name}"
            : $"{car.Manufacturer} {ModelWithVariant(car.Name, car.Variant)}";
    }

    private static string ModelWithVariant(string name, string variant)
    {
        var nameWords = name.Split(' ');
        var variantWords = variant.Split(' ');
        var overlap = OverlappingWordCount(nameWords, variantWords);

        return string.Join(' ', nameWords.Concat(variantWords.Skip(overlap)));
    }

    // Many variants repeat the model ("485 CSR" + "485 CSR Road"), so the shared words are written once.
    private static int OverlappingWordCount(string[] nameWords, string[] variantWords)
    {
        for (var count = Math.Min(nameWords.Length, variantWords.Length); count > 0; count--)
        {
            if (nameWords.TakeLast(count).SequenceEqual(variantWords.Take(count), StringComparer.OrdinalIgnoreCase))
            {
                return count;
            }
        }

        return 0;
    }
}
