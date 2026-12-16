using SimRacingSdk.DataManager.Shared.Catalog;

namespace SimRacingSdk.Ams2.DataManager.Tracks;

public class Ams2TrackCsvExporter : ICatalogExporter<TrackInfo>
{
    public IReadOnlyList<string> Export(IReadOnlyCollection<TrackInfo> entities)
    {
        var tracks = entities.OrderBy(track => track.ShortName).ToList();
        var trackRows = tracks.Select(ToTrackRow);
        var layoutRows = tracks.SelectMany(track => track.Layouts.Select(layout => ToLayoutRow(track, layout)));

        return
        [
            CsvExportFile.WriteToDocuments("ams2-tracks.csv", trackRows),
            CsvExportFile.WriteToDocuments("ams2-track-layouts.csv", layoutRows)
        ];
    }

    private static string ToTrackRow(TrackInfo track)
    {
        return FormattableString.Invariant(
            $"{track.ShortName},{track.ShortName},{track.FullName},{track.Country},{track.CountryCode},{track.Latitude},{track.Longitude},{track.AltitudeM}");
    }

    private static string ToLayoutRow(TrackInfo track, TrackLayoutInfo layout)
    {
        var lengthKm = layout.LengthM / 1000.0;
        return FormattableString.Invariant(
            $"{track.ShortName},{layout.EffectiveAms2TrackId},{layout.Name},{layout.Corners},{layout.LengthM},{layout.Grade},{lengthKm},{layout.MaxGridSize},{layout.TrackType},{layout.DlcPack}");
    }
}
