namespace SimRacingSdk.R3e.DataManager.SetupMaps;

// The map holds one Regeneration/Discharge pair for every preset, so the preset count is read from the Active
// Preset options: an optional Auto, then #1 to #n in order.
public static class MotorGeneratorPresetOptions
{
    private const string Auto = "Auto";

    public static string? Problem(IReadOnlyList<string> options)
    {
        var presets = options.Where(option => option != Auto).ToList();
        for(var index = 0; index < presets.Count; index++)
        {
            var expected = $"#{index + 1}";
            if(presets[index] != expected)
            {
                return $"Active Preset's '{presets[index]}' should be '{expected}': presets run #1 to #n, after an optional Auto";
            }
        }

        return null;
    }
}
