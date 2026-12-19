namespace SimRacingSdk.DataManager.Shared.League;

public record LeagueTrackCatalog
{
    public const int CurrentFormatVersion = 1;

    public required string Game { get; init; }
    public int FormatVersion { get; init; } = CurrentFormatVersion;
    public required DateTime ExportedAt { get; init; }
    public required IReadOnlyList<LeagueTrack> Tracks { get; init; }
}
