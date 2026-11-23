#nullable disable

namespace SimRacingSdk.Lmu.Core.Models;

public record LmuCarInfo
{
    public string Category { get; init; }
    public string Class { get; init; }
    public string DisplayName { get; init; }
    public string Engine { get; init; }
    public int HeightMm { get; init; }
    public int LengthMm { get; init; }
    public string Manufacturer { get; init; }
    // Litres, whole number.
    public int MaxFuel { get; init; }
    // Engine rev limiter RPM.
    public int MaxRpm { get; init; }
    public string ModelId { get; init; }
    public int PowerBhp { get; init; }
    public int PowerKw { get; init; }
    public string ResultCarType { get; init; }
    // Other CarTypes result files report for the same car (each season pack writes its own).
    public string[] ResultCarTypeAliases { get; init; } = [];
    public string Transmission { get; init; }
    public int WeightKg { get; init; }
    public int WidthMm { get; init; }
    // The model year as this catalog/game represents the car, not necessarily its real-world homologation year.
    public int Year { get; init; }
}
