#nullable disable

using SimRacingSdk.Tracks.Core.Enums;

namespace SimRacingSdk.Tracks.Core.Models;

public record RealCornerInfo
{
    public CornerDirection Direction { get; init; }

    // Null for a corner with no name of its own.
    public string Name { get; init; }

    // Text, so numbers like "4a" work.
    public string Number { get; init; }

    // 1-based position in the lap sequence from the start/finish line.
    public int Order { get; init; }
}
