#nullable disable

namespace SimRacingSdk.Ams2.Core.Models;

public record Ams2TrackLayoutInfo
{
    private string ams2TrackId;
    public double LengthKm => this.LengthM / 1000.0;
    public double LengthMi => this.LengthM / 1609.34;
    public int Corners { get; init; }
    public string DlcPack { get; init; }
    public string Grade { get; init; }
    public int LengthM { get; init; }
    public int MaxGridSize { get; init; }
    public string Name { get; init; }

    // The SimRacingSdk.Tracks.Core layout this one is, for its corner numbers and names. Null when not linked.
    public string RealLayoutId { get; init; }

    // The dedicated server's numeric track id, which results files use. Null until captured.
    public int? ServerTrackId { get; init; }

    public string TrackType { get; init; }

    // The track variation AMS2's shared memory reports.
    public string Ams2TrackId
    {
        get => this.ams2TrackId ?? this.Name.Replace(" ", "_");
        set => this.ams2TrackId = value;
    }
}
