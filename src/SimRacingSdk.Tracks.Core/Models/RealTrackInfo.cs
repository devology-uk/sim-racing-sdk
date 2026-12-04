#nullable disable

namespace SimRacingSdk.Tracks.Core.Models;

public record RealTrackInfo
{
    public string Country { get; init; }

    // ISO 3166-1 alpha-3 - matches the flag PNG names in SimRacingSdk.Wpf.Shared/Images/Flags.
    public string CountryCode { get; init; }

    public IList<RealTrackLayoutInfo> Layouts { get; init; }
    public string Name { get; init; }
}
