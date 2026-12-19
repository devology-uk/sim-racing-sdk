using SimRacingSdk.Acc.Core.Models;
using SimRacingSdk.DataManager.Shared.League;

namespace SimRacingSdk.Acc.Demo.TrackExplorer;

// ACC has one layout per track, so a track is its own layout.
public class AccLeagueTrackExporter : ILeagueCatalogExporter<AccTrackInfo>
{
    private const string Game = "ACC";
    private const string FileName = "acc-tracks.json";

    public LeagueExportResult Export(IReadOnlyCollection<AccTrackInfo> entities)
    {
        var tracks = entities.Select(ToLeagueTrack).ToList();

        return LeagueTrackCatalogWriter.WriteToDocuments(Game, FileName, tracks);
    }

    private static LeagueTrack ToLeagueTrack(AccTrackInfo track)
    {
        return new LeagueTrack
        {
            GameLayoutId = track.TrackId,
            DisplayName = track.ShortName,
            TrackName = track.ShortName,
            Country = track.Country,
            CountryCode = track.CountryCode,
            LengthMeters = track.Length,
            Corners = track.Corners,
            Latitude = track.Latitude,
            Longitude = track.Longitude,
            Extras = new Dictionary<string, object?> { ["fullName"] = track.FullName }
        };
    }
}
