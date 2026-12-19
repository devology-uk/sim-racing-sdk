using System.Text.Json.Serialization;

namespace SimRacingSdk.Ams2.DataManager.Tracks;

public record TrackLayoutInfo
{
    // Set only when the game shows the layout differently from its default display name.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DisplayNameOverride { get; init; }

    // The track variation AMS2's shared memory reports. Null means the default: Name with spaces as
    // underscores - set it whenever the game's id differs.
    public string? Ams2TrackId { get; init; }

    public required int Corners { get; init; }

    // Null for base-game layouts.
    public string? DlcPack { get; init; }

    public required string Grade { get; init; }
    public required int LengthM { get; init; }
    public required int MaxGridSize { get; init; }
    public required string Name { get; init; }

    // The SimRacingSdk.Tracks.Core layout this one is, for its corner numbers and names. Null when not linked.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RealLayoutId { get; init; }

    // The dedicated server's numeric track id (its /api/list/tracks), which results files and league tools use. It names
    // layouts differently from shared memory (e.g. Brasilia_Full for Brasilia), so it can't be derived. Null until captured.
    public int? ServerTrackId { get; init; }

    public required string TrackType { get; init; }

    // AMS2's layout names already carry the track, e.g. "Adelaide Historic".
    [JsonIgnore]
    public string DisplayName => this.DisplayNameOverride ?? this.Name;

    [JsonIgnore]
    public string EffectiveAms2TrackId => this.Ams2TrackId ?? this.Name.Replace(" ", "_");
}
