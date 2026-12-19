using SimRacingSdk.DataManager.Shared.Catalog;
using SimRacingSdk.DataManager.Shared.League;
using SimRacingSdk.DataManager.Shared.Session;
using SimRacingSdk.DataManager.Shared.Storage;

namespace SimRacingSdk.Ams2.DataManager.Cars;

public class CarsViewModel : CatalogPageViewModel<CarInfo, CarEditorViewModel>
{
    private CarFieldSuggestions suggestions = new([]);

    public CarsViewModel(
        IEntityRepository<CarInfo> carRepository,
        ICatalogGenerator<CarInfo> carProviderGenerator,
        ICatalogExporter<CarInfo> carCsvExporter,
        ILeagueCatalogExporter<CarInfo> leagueCarExporter,
        ISessionStateStore sessionStateStore)
        : base("Cars", new CarEditorViewModel(), carRepository, carProviderGenerator, carCsvExporter, leagueCarExporter,
            sessionStateStore)
    {
        this.Initialise();
    }

    public CarFieldSuggestions Suggestions
    {
        get => this.suggestions;
        private set => this.SetProperty(ref this.suggestions, value);
    }

    protected override string GroupOf(CarInfo entity)
    {
        return entity.Class;
    }

    protected override void OnEntitiesChanged()
    {
        this.Suggestions = new CarFieldSuggestions(this.Entities);
    }

    protected override IEnumerable<CarInfo> Sort(IEnumerable<CarInfo> unsorted)
    {
        return unsorted.OrderBy(car => car.Manufacturer).ThenBy(car => car.Model);
    }

    protected override string? ValidationProblem(CarInfo entity)
    {
        if(string.IsNullOrWhiteSpace(entity.Model))
        {
            return "Model is empty";
        }

        if(string.IsNullOrWhiteSpace(entity.Class))
        {
            return "Class is empty. Pick or type the class, then save again";
        }

        return this.ServerVehicleIdOwner(entity) is { } owner
            ? $"Server Vehicle Id {entity.ServerVehicleId} already belongs to {owner.Model} ({owner.Class})"
            : null;
    }

    private CarInfo? ServerVehicleIdOwner(CarInfo entity)
    {
        return entity.ServerVehicleId is null
            ? null
            : this.Entities.FirstOrDefault(car => car.ServerVehicleId == entity.ServerVehicleId && car.Id != entity.Id);
    }
}
