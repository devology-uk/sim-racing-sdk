#nullable disable

namespace SimRacingSdk.Ams2.Core.Models;

public record Ams2CarInfo
{
    private string ams2CarId;

    public string Ams2CarId
    {
        get => this.ams2CarId ?? this.Model.Replace(" ", "_");
        set => this.ams2CarId = value;
    }

    public string Class { get; set; }
    public double DisplacementL { get; set; }

    // What the player sees in the game: the Data Manager's display name rule, or its override.
    public string DisplayName { get; set; }

    public string DlcPack { get; set; }
    public string Driveline { get; set; }
    public string Electronics { get; set; }
    public string Engine { get; set; }
    public string EnginePlacement { get; set; }
    public bool HasAdjustableTurbo { get; set; }
    public bool HasBoostButton { get; set; }
    public bool HasDrs { get; set; }
    public bool HasHeadlights { get; set; }
    public bool HasOnBoardBrakeBias { get; set; }
    public bool HasOnBoardRollBars { get; set; }
    public bool HasPitSpeedLimiter { get; set; }
    public string Manufacturer { get; set; }
    public string Model { get; set; }
    public double PowerHp { get; set; }

    // Names the car had before Reiza renamed it; sessions recorded under them still match the car.
    public IReadOnlyList<string> PreviousModels { get; set; } = [];

    // AMS2's internal class name, as shared memory reports it (e.g. "GT3_Gen2"). Class is its display name.
    public string RawClass { get; set; }

    public int? ServerVehicleId { get; set; }
    public double TorqueNm { get; set; }
    public string Transmission { get; set; }
    public string WeightDistribution { get; set; }
    public double WeightKg { get; set; }
    public double WheelBaseM { get; set; }
}
