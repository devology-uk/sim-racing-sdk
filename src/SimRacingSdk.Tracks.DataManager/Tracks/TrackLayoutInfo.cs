namespace SimRacingSdk.Tracks.DataManager.Tracks;

public record TrackLayoutInfo
{
    // In lap order from the start/finish line.
    public required List<CornerInfo> Corners { get; init; } = [];

    // The years the layout was raced, e.g. "2022-" or "1983-2001".
    public required string Era { get; init; }

    // Stored, not derived, because games link to it: renaming a layout mustn't break their links.
    public required string Id { get; init; }

    public required int LengthMeters { get; init; }
    public required string Name { get; init; }

    // Where the corner numbering came from, e.g. "Official circuit map".
    public required string NumberingSource { get; init; }
}
