#nullable disable

namespace SimRacingSdk.Ace.Core.Models;

public record AceTrackLayoutInfo
{
    public int Corners { get; init; }
    public int LengthMeters { get; init; }
    public int MaxPitSlot { get; init; }
    public string Name { get; init; }

    // The SimRacingSdk.Tracks.Core layout this one is, for its corner numbers and names. Null when not linked.
    public string RealLayoutId { get; init; }
}
