#nullable disable

namespace SimRacingSdk.Tracks.Core.Models;

public record RealTrackLayoutInfo
{
    // In lap order from the start/finish line.
    public IList<RealCornerInfo> Corners { get; init; }

    // The years the layout was raced, e.g. "2022-" or "1983-2001".
    public string Era { get; init; }

    public string Id { get; init; }
    public int LengthMeters { get; init; }
    public string Name { get; init; }

    // Where the corner numbering came from, e.g. the circuit's official map.
    public string NumberingSource { get; init; }
}
