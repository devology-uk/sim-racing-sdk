using System.Text.Json.Serialization;
using SimRacingSdk.DataManager.Shared;
using SimRacingSdk.DataManager.Shared.Storage;

namespace SimRacingSdk.Ace.DataManager.Cars;

public record CarInfo : ICatalogEntity
{
    // Null for anything not electric or hybrid.
    public double? BatteryKwh { get; init; }

    public required string Body { get; init; }

    // ACE's car-select grouping, e.g. "Road:Modern:ICE".
    public required string Categories { get; init; }

    public int? Cylinders { get; init; }
    public double? DisplacementL { get; init; }

    // Set only when the game shows the car differently from DefaultDisplayName.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DisplayNameOverride { get; init; }

    public required string DriveLayout { get; init; }
    public required string Engine { get; init; }
    public required string EngineLayout { get; init; }
    public double? FuelTankL { get; init; }
    public int? Gears { get; init; }

    // The Car/Driver class league tools put the car in, colon separated when it has several (e.g. "GT:Historic").
    // Unlike RacingClass, every car has one, road cars included.
    public string LeagueClass { get; init; } = string.Empty;

    public required string Manufacturer { get; init; }
    public int? MaxRpm { get; init; }
    public required int MaxSpeedKmh { get; init; }

    // The preset id from the ACE Dedicated Server's cars.json (e.g. "preset_m4gt3_mech_1"), unique per car.
    // Take it from cars.json, never from a .carsetup file: setups carry the first trim's preset for every trim.
    public required string ModelId { get; init; }

    public required string Name { get; init; }
    public required double PerformanceRating { get; init; }
    public required int PowerPs { get; init; }

    // Empty for road cars.
    public required string RacingClass { get; init; }

    // Empty unless ACE's shared memory and Car Setups folder name the car differently from what the player
    // sees (Manufacturer + Name), e.g. "Ferrari SF25" for the SF-25.
    public string RawCarModel { get; init; } = string.Empty;

    public SetupSchema SetupSchema { get; init; } = new();
    public required int TorqueNm { get; init; }
    public List<string> TyreCompounds { get; init; } = [];

    // Empty unless the same car comes in more than one form, e.g. a race and a road version.
    public required string Variant { get; init; }

    public required int WeightKg { get; init; }
    public required int Year { get; init; }
    public required double ZeroToOneHundredKmh { get; init; }

    [JsonIgnore]
    public string DefaultDisplayName => AceCarDisplayName.Default(this.Manufacturer, this.Name, this.Variant);

    [JsonIgnore]
    public string DisplayName => this.DisplayNameOverride ?? this.DefaultDisplayName;

    // Built from the fields, never the display name, so an override doesn't rename the file.
    [JsonIgnore]
    public string Id => Slug.Create($"{this.Manufacturer} {this.Name} {this.Variant} {this.Year}");
}
