using System.Text.Json.Serialization;

namespace SimRacingSdk.Ace.DataManager.Tracks;

public record TrackLayoutInfo
{
    // Set only when the game shows the layout differently from its default display name.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DisplayNameOverride { get; init; }

    public required int Corners { get; init; }
    public required int LengthMeters { get; init; }

    // Varies by layout (e.g. at the Nurburgring, 5 on the Nordschleife and 50 on the tourist layout).
    public required int MaxPitSlot { get; init; }

    public required string Name { get; init; }

    // Set only when the Dedicated Server's events files name the layout differently from Name.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ServerName { get; init; }

    [JsonIgnore]
    public string ServerNameOrName => this.ServerName ?? this.Name;

    // The SimRacingSdk.Tracks.Core layout this one is, for its corner numbers and names. Null when not linked.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RealLayoutId { get; init; }
}
