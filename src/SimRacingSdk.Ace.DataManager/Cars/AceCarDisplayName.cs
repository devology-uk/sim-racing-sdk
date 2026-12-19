namespace SimRacingSdk.Ace.DataManager.Cars;

// ACE shows Manufacturer + Name, with the Variant on a line below. A Variant is only set when several cars share
// Manufacturer + Name, so it's added in parentheses to tell them apart.
public static class AceCarDisplayName
{
    public static string Default(string manufacturer, string name, string variant)
    {
        return string.IsNullOrWhiteSpace(variant) ? $"{manufacturer} {name}" : $"{manufacturer} {name} ({variant})";
    }
}
