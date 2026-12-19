namespace SimRacingSdk.DataManager.Shared.League;

public static class LeagueCarValidator
{
    public static IReadOnlyList<string> Problems(IReadOnlyCollection<LeagueCar> cars)
    {
        return DuplicateProblems.Of(cars, car => car.GameCarId, "Game car id", "cars")
            .Concat(DuplicateProblems.Of(cars, car => car.DisplayName, "Display name", "cars"))
            .Concat(cars.Where(car => string.IsNullOrWhiteSpace(car.GameCarId)).Select(car => $"{car.DisplayName} has no game car id"))
            .Concat(cars.Where(car => car.Classes.Count == 0).Select(car => $"{car.DisplayName} has no class"))
            .Concat(cars.Where(car => string.IsNullOrWhiteSpace(car.Manufacturer)).Select(car => $"{car.DisplayName} has no manufacturer"))
            .ToList();
    }
}
