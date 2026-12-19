using SimRacingSdk.Acc.Core.Models;
using SimRacingSdk.DataManager.Shared.League;

namespace SimRacingSdk.Acc.Demo.TrackExplorer;

// ACC has one layout per track, so a track is its own layout.
public class AccLeagueTrackExporter : ILeagueCatalogExporter<AccTrackInfo>
{
    private const string Game = "ACC";
    private const string FileName = "acc-tracks.json";

    // The selector tile cuts this one to "24H Nürb"; everywhere else the game shows the full name.
    private static readonly HashSet<string> TracksShownByFullName = ["nurburgring_24h"];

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
            DisplayName = DisplayNameOf(track),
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

    private static string DisplayNameOf(AccTrackInfo track)
    {
        return TracksShownByFullName.Contains(track.TrackId) ? track.FullName : track.ShortName;
    }
}
