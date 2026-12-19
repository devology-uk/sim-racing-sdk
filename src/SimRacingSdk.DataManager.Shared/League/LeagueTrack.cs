namespace SimRacingSdk.DataManager.Shared.League;

// One selectable layout as league tools import it. DisplayName is what the game shows for the layout.
public record LeagueTrack
{
    public required string GameLayoutId { get; init; }
    public required string DisplayName { get; init; }
    public required string TrackName { get; init; }
    public string LayoutName { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;

    // ISO 3166-1 alpha-3, with the UK split into its nations as the flag images are (e.g. GBR-ENG).
    public required string CountryCode { get; init; }

    public int? LengthMeters { get; init; }
    public int? Corners { get; init; }
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }
    public IReadOnlyDictionary<string, object?> Extras { get; init; } = new Dictionary<string, object?>();
}
