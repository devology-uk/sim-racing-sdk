using Microsoft.Extensions.DependencyInjection;
using SimRacingSdk.DataManager.Shared;
using SimRacingSdk.DataManager.Shared.Catalog;
using SimRacingSdk.Tracks.DataManager.Tracks;

namespace SimRacingSdk.Tracks.DataManager;

public partial class App : DataManagerApplication
{
    protected override DataManagerOptions Options { get; } = new()
    {
        GameCode = "Tracks",
        GameName = "Real Tracks"
    };

    protected override void ConfigureGameServices(IServiceCollection services)
    {
        services.UseCatalogRepository<TrackInfo>("tracks");
        services.AddSingleton<ICatalogGenerator<TrackInfo>, RealTrackProviderGenerator>();

        services.UsePage<TracksViewModel>("Tracks");
    }
}
