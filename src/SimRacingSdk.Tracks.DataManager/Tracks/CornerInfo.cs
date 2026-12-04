using System.Text.Json.Serialization;
using SimRacingSdk.Tracks.Core.Enums;

namespace SimRacingSdk.Tracks.DataManager.Tracks;

public record CornerInfo
{
    [JsonConverter(typeof(JsonStringEnumConverter<CornerDirection>))]
    public required CornerDirection Direction { get; init; }

    public string? Name { get; init; }

    public required string Number { get; init; }
}
