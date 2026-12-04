using System.Text.Json.Serialization;

namespace SimRacingSdk.Lmu.DataManager.Tracks;

public record TrackLayoutInfo
{
    public required int Corners { get; init; }
    public required int LengthM { get; init; }
    public required string Name { get; init; }

    // The exact track names LMU reports for this layout (shared memory and result files), e.g.
    // "Bahrain Outer Circuit" - they don't reliably contain the layout's own Name, so they're
    // captured rather than guessed. Matched before any fallback.
    public List<string> RawTrackNames { get; init; } = [];

    // The SimRacingSdk.Tracks.Core layout this one is, for its corner numbers and names. Null when not linked.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RealLayoutId { get; init; }
}
