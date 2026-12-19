using SimRacingSdk.DataManager.Shared.League;

namespace SimRacingSdk.Ace.DataManager.Tracks;

public class AceLeagueTrackExporter : ILeagueCatalogExporter<TrackInfo>
{
    private const string Game = "ACE";
    private const string FileName = "ace-tracks.json";

    public LeagueExportResult Export(IReadOnlyCollection<TrackInfo> entities)
    {
        var tracks = entities.SelectMany(track => track.Layouts.Select(layout => ToLeagueTrack(track, layout))).ToList();

        return LeagueTrackCatalogWriter.WriteToDocuments(Game, FileName, tracks);
    }

    private static LeagueTrack ToLeagueTrack(TrackInfo track, TrackLayoutInfo layout)
    {
        return new LeagueTrack
        {
            GameLayoutId = GameLayoutIdOf(track, layout),
            DisplayName = track.LayoutDisplayNameOf(layout),
            TrackName = track.ShortName,
            LayoutName = layout.Name,
            CountryCode = track.CountryCode,
            LengthMeters = layout.LengthMeters,
            Corners = layout.Corners,
            Latitude = track.Latitude,
            Longitude = track.Longitude,
            Extras = new Dictionary<string, object?>
            {
                ["fullName"] = track.Name,
                ["serverTrackName"] = track.ServerName,
                ["serverLayoutName"] = layout.ServerName,
                ["maxPitSlot"] = layout.MaxPitSlot
            }
        };
    }

    // The Dedicated Server's events files name a layout by its track and layout names.
    private static string GameLayoutIdOf(TrackInfo track, TrackLayoutInfo layout)
    {
        return $"{track.ServerNameOrName}|{layout.ServerNameOrName}";
    }
}
