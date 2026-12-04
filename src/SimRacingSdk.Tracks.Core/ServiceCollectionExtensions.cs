using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SimRacingSdk.Tracks.Core.Abstractions;

namespace SimRacingSdk.Tracks.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection UseRealTracks(this IServiceCollection services)
    {
        services.TryAddSingleton<IRealTrackInfoProvider, RealTrackInfoProvider>();
        return services;
    }
}
