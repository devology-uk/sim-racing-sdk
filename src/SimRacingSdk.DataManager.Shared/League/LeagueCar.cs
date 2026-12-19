namespace SimRacingSdk.DataManager.Shared.League;

// One car as league tools import it. DisplayName is exactly what the game shows; the parts are for grouping and logos.
public record LeagueCar
{
    public required string GameCarId { get; init; }
    public required string DisplayName { get; init; }
    public required string Manufacturer { get; init; }
    public string Model { get; init; } = string.Empty;
    public string Variant { get; init; } = string.Empty;
    public IReadOnlyList<string> Classes { get; init; } = [];
    public int? Year { get; init; }
    public IReadOnlyDictionary<string, object?> Extras { get; init; } = new Dictionary<string, object?>();
}
