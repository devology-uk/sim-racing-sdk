using System.Collections.ObjectModel;
using SimRacingSdk.Tracks.Core.Abstractions;
using SimRacingSdk.Tracks.Core.Enums;
using SimRacingSdk.Tracks.Core.Models;

namespace SimRacingSdk.Tracks.Core;

public class RealTrackInfoProvider : IRealTrackInfoProvider
{
    private static RealTrackInfoProvider? singletonInstance;

    private readonly List<RealTrackInfo> tracks =
    [
    ];

    public static RealTrackInfoProvider Instance => singletonInstance ??= new RealTrackInfoProvider();

    public RealTrackLayoutInfo? FindLayoutById(string layoutId)
    {
        return this.tracks.SelectMany(track => track.Layouts)
                   .FirstOrDefault(layout => layout.Id == layoutId);
    }

    public RealTrackInfo? FindTrackByLayoutId(string layoutId)
    {
        return this.tracks.FirstOrDefault(track => track.Layouts.Any(layout => layout.Id == layoutId));
    }

    public ReadOnlyCollection<RealTrackInfo> GetTrackInfos()
    {
        return this.tracks.AsReadOnly();
    }
}
