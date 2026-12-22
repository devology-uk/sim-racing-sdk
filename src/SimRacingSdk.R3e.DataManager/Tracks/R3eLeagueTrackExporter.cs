using SimRacingSdk.DataManager.Shared.League;

namespace SimRacingSdk.R3e.DataManager.Tracks;

public class R3eLeagueTrackExporter : ILeagueCatalogExporter<TrackInfo>
{
    private const string Game = "R3E";
    private const string FileName = "r3e-tracks.json";
    private const string UnsupportedMarker = "(Not Supported)";

    // Tracks missing from the game's selector can't be picked for a league race.
    public LeagueExportResult Export(IReadOnlyCollection<TrackInfo> entities)
    {
        var tracks = entities.Where(track => !track.NotInGameSelector)
            .SelectMany(track => track.Layouts.Where(IsSupported).Select(layout => ToLeagueTrack(track, layout)))
            .ToList();

        return LeagueTrackCatalogWriter.WriteToDocuments(Game, FileName, tracks);
    }

    // R3E marks a layout it doesn't support in its name (Daytona's "Speedway (Not Supported)").
    private static bool IsSupported(TrackLayoutInfo layout)
    {
        return !layout.Name.Contains(UnsupportedMarker, StringComparison.OrdinalIgnoreCase);
    }

    private static LeagueTrack ToLeagueTrack(TrackInfo track, TrackLayoutInfo layout)
    {
        return new LeagueTrack
        {
            GameLayoutId = layout.GameId.ToString(),
            DisplayName = track.LayoutDisplayNameOf(layout),
            TrackName = track.Name,
            LayoutName = layout.Name,
            Country = track.Country,
            CountryCode = track.CountryCode,
            LengthMeters = LengthMetersOf(layout),
            Latitude = track.Latitude,
            Longitude = track.Longitude,
            Extras = new Dictionary<string, object?>
            {
                ["gameTrackId"] = track.GameId,
                ["gridSize"] = layout.GridSize,
                ["isFree"] = track.IsFree
            }
        };
    }

    private static int? LengthMetersOf(TrackLayoutInfo layout)
    {
        return layout.LengthKm is { } lengthKm ? (int)Math.Round(lengthKm * 1000) : null;
    }
}
