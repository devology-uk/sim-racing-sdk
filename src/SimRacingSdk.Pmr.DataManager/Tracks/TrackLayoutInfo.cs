using System.Text.Json.Serialization;

namespace SimRacingSdk.Pmr.DataManager.Tracks;

public record TrackLayoutInfo
{
    public required int GridSlots { get; init; }
    public required double LengthMeters { get; init; }
    public required string Name { get; init; }
    public required int Turns { get; init; }

    // The SimRacingSdk.Tracks.Core layout this one is, for its corner numbers and names. Null when not linked.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RealLayoutId { get; init; }
}
