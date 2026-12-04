#nullable disable

namespace SimRacingSdk.Acc.Core.Models;

public record AccTrackInfo
{
    public int Corners { get; init; }
    public string Country { get; init; }
    public string CountryCode { get; init; }
    public string FullName { get; init; }
    public double Latitude { get; init; }
    public int Length { get; init; }
    public double Longitude { get; init; }

    // The SimRacingSdk.Tracks.Core layout this track is, for its corner numbers and names. Null when
    // not linked. ACC has no Data Manager, so links are set by hand in AccTrackInfoProvider.
    public string RealLayoutId { get; init; }

    public string ShortName { get; init; }
    public string TrackId { get; init; }
}