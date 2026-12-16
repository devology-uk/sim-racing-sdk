using SimRacingSdk.DataManager.Shared.Catalog;

namespace SimRacingSdk.Ace.DataManager.Tracks;

// One row per layout.
public class AceTrackCsvExporter : ICatalogExporter<TrackInfo>
{
    public IReadOnlyList<string> Export(IReadOnlyCollection<TrackInfo> entities)
    {
        var rows = entities.OrderBy(track => track.Name)
            .SelectMany(track => track.Layouts.Select(layout => ToRow(track, layout)));

        return [CsvExportFile.WriteToDocuments("ace-tracks.csv", rows)];
    }

    private static string ToRow(TrackInfo track, TrackLayoutInfo layout)
    {
        return FormattableString.Invariant(
            $"{track.Continent},{track.CountryCode},{track.Name},{track.ShortName},{layout.Name},{layout.LengthMeters},{layout.Corners},{layout.MaxPitSlot},{track.Latitude},{track.Longitude}");
    }
}
