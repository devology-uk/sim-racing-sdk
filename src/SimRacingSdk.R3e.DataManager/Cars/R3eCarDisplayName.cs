namespace SimRacingSdk.R3e.DataManager.Cars;

// R3E reuses a car name across classes and tells them apart only by the class, so the class is added in
// parentheses unless the name already contains it.
public static class R3eCarDisplayName
{
    public static string Default(string name, string carClass)
    {
        return name.Contains(carClass, StringComparison.OrdinalIgnoreCase) ? name : $"{name} ({carClass})";
    }
}
