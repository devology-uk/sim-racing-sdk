using SimRacingSdk.DataManager.Shared.League;

namespace SimRacingSdk.Ams2.DataManager.Tracks;

public class Ams2LeagueTrackExporter : ILeagueCatalogExporter<TrackInfo>
{
    private const string Game = "AMS2";
    private const string FileName = "ams2-tracks.json";

    public LeagueExportResult Export(IReadOnlyCollection<TrackInfo> entities)
    {
        var tracks = entities.SelectMany(track => track.Layouts.Select(layout => ToLeagueTrack(track, layout))).ToList();

        return LeagueTrackCatalogWriter.WriteToDocuments(Game, FileName, tracks);
    }

    private static LeagueTrack ToLeagueTrack(TrackInfo track, TrackLayoutInfo layout)
    {
        return new LeagueTrack
        {
            GameLayoutId = layout.ServerTrackId?.ToString() ?? string.Empty,
            DisplayName = layout.DisplayName,
            TrackName = track.ShortName,
            LayoutName = layout.Name,
            Country = track.Country,
            CountryCode = track.CountryCode,
            LengthMeters = layout.LengthM,
            Corners = layout.Corners,
            Latitude = track.Latitude,
            Longitude = track.Longitude,
            Extras = new Dictionary<string, object?>
            {
                ["ams2TrackId"] = layout.EffectiveAms2TrackId,
                ["fullName"] = track.FullName,
                ["dlcPack"] = layout.DlcPack,
                ["maxGridSize"] = layout.MaxGridSize
            }
        };
    }
}
