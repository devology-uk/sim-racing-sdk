using SimRacingSdk.DataManager.Shared.Catalog;

namespace SimRacingSdk.Lmu.DataManager.Tracks;

public class LmuTrackCsvExporter : ICatalogExporter<TrackInfo>
{
    public IReadOnlyList<string> Export(IReadOnlyCollection<TrackInfo> entities)
    {
        var tracks = entities.OrderBy(track => track.Name).ToList();
        var trackRows = tracks.Select(ToTrackRow);
        var layoutRows = tracks.SelectMany(track => track.Layouts.Select(layout => ToLayoutRow(track, layout)));

        return
        [
            CsvExportFile.WriteToDocuments("lmu-tracks.csv", trackRows),
            CsvExportFile.WriteToDocuments("lmu-track-layouts.csv", layoutRows)
        ];
    }

    private static string ToTrackRow(TrackInfo track)
    {
        return FormattableString.Invariant(
            $"{track.ShortName},{track.ShortName},{track.Name},{track.Country},{track.CountryCode},{track.Latitude},{track.Longitude}");
    }

    private static string ToLayoutRow(TrackInfo track, TrackLayoutInfo layout)
    {
        var lengthKm = layout.LengthM / 1000.0;
        return FormattableString.Invariant($"{track.ShortName},{layout.Name},{layout.Name},{layout.Corners},{lengthKm}");
    }
}
