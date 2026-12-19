using System.Text.Json.Serialization;
using SimRacingSdk.DataManager.Shared;
using SimRacingSdk.DataManager.Shared.Storage;

namespace SimRacingSdk.Ams2.DataManager.Cars;

public record CarInfo : ICatalogEntity
{
    // Null means the default: Model with spaces as underscores. Only set it when AMS2's own id differs.
    public string? Ams2CarId { get; init; }

    public required string Class { get; init; }
    public required double DisplacementL { get; init; }

    // Set only when the game shows the car differently from DefaultDisplayName.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DisplayNameOverride { get; init; }

    // Null for base-game cars.
    public string? DlcPack { get; init; }

    public required string Driveline { get; init; }
    public required string Electronics { get; init; }
    public required string Engine { get; init; }
    public required string EnginePlacement { get; init; }
    public required bool HasAdjustableTurbo { get; init; }
    public required bool HasBoostButton { get; init; }
    public required bool HasDrs { get; init; }
    public required bool HasHeadlights { get; init; }
    public required bool HasOnBoardBrakeBias { get; init; }
    public required bool HasOnBoardRollBars { get; init; }
    public required bool HasPitSpeedLimiter { get; init; }
    public required string Manufacturer { get; init; }

    // Matches the vehicle name AMS2's shared memory reports, apart from BOP suffixes such as
    // " - Low Downforce" (see FindByRawVehicleName).
    public required string Model { get; init; }

    // Set for a car the dedicated server no longer lists (AMS2 1.7 dropped six). League exports leave it out.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool NotOnDedicatedServer { get; init; }

    public required double PowerHp { get; init; }

    // Names the car had before Reiza renamed it (e.g. on losing a licence). Sessions recorded under them still
    // match the car, and shared memory may still report them for players who already owned it.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? PreviousModels { get; init; }

    // AMS2's internal class name, as shared memory and the dedicated server report it (e.g. "GT3_Gen2").
    // Class holds the dedicated server's translated name; the game itself shows classes only as logos.
    public string? RawClass { get; init; }

    // The dedicated server's numeric vehicle id (its /api/list/vehicles), which results files and league tools use.
    // Unique per car, unlike Model: the LMP2 Gen 1 and Gen 2 cars share a Model but not this id. Null until captured.
    public int? ServerVehicleId { get; init; }

    public required double TorqueNm { get; init; }
    public required string Transmission { get; init; }

    // Front/rear percentages as the game shows them, e.g. "53.0/47.0".
    public required string WeightDistribution { get; init; }

    public required double WeightKg { get; init; }
    public required double WheelBaseM { get; init; }

    // AMS2 shows the Model once a class is picked.
    [JsonIgnore]
    public string DefaultDisplayName => this.Model;

    [JsonIgnore]
    public string DisplayName => this.DisplayNameOverride ?? this.DefaultDisplayName;

    // Includes Class because some cars appear in two classes (e.g. Oreca 07 in LMP2 Gen 1 and Gen 2).
    [JsonIgnore]
    public string Id => Slug.Create($"{this.Model} {this.Class}");
}
