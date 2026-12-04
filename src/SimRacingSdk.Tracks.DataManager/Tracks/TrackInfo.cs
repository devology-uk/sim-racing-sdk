using System.Text.Json.Serialization;
using SimRacingSdk.DataManager.Shared;
using SimRacingSdk.DataManager.Shared.Storage;

namespace SimRacingSdk.Tracks.DataManager.Tracks;

public record TrackInfo : ICatalogEntity
{
    public required string Country { get; init; }

    // ISO 3166-1 alpha-3 - matches the flag PNG names in SimRacingSdk.Wpf.Shared/Images/Flags.
    public required string CountryCode { get; init; }

    // One per distinct set of corners: chicane eras, historic configurations and GP versus full
    // circuits are separate layouts.
    public required List<TrackLayoutInfo> Layouts { get; init; } = [];

    public required string Name { get; init; }

    [JsonIgnore]
    public string DisplayName => this.Name;

    [JsonIgnore]
    public string Id => Slug.Create(this.Name);
}
