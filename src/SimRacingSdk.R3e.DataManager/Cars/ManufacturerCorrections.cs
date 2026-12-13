namespace SimRacingSdk.R3e.DataManager.Cars;

// The game's catalog names some cars after the team or builder that raced them rather than the car's maker.
public static class ManufacturerCorrections
{
    private static readonly Dictionary<string, string> Corrections = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Georg Plasa"] = "BMW"
    };

    public static string Correct(string manufacturer)
    {
        return Corrections.GetValueOrDefault(manufacturer, manufacturer);
    }
}
