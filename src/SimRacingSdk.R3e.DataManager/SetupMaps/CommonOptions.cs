using SimRacingSdk.R3e.Setups.Models;

namespace SimRacingSdk.R3e.DataManager.SetupMaps;

// Options filled into a Choice row whose options are still blank, by availability. Three MGU presets is the
// usual count; a car with more gets the extra ones typed in. A fixed preset shows "None" on the screen.
public static class CommonOptions
{
    private static readonly Dictionary<(R3eSetupControl, R3eSetupControlAvailability), IReadOnlyList<string>> Options = new()
    {
        [(R3eSetupControl.ActiveMotorGeneratorPreset, R3eSetupControlAvailability.Adjustable)] = ["Auto", "#1", "#2", "#3"],
        [(R3eSetupControl.ActiveMotorGeneratorPreset, R3eSetupControlAvailability.Fixed)] = ["None"]
    };

    public static IReadOnlyList<string>? For(R3eSetupControl control, R3eSetupControlAvailability availability)
    {
        return Options.GetValueOrDefault((control, availability));
    }

    public static bool IsDefault(R3eSetupControl control, IReadOnlyList<string> options)
    {
        return Options.Any(entry => entry.Key.Item1 == control && entry.Value.SequenceEqual(options));
    }
}
