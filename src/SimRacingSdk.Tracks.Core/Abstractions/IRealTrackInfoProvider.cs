using System.Collections.ObjectModel;
using SimRacingSdk.Tracks.Core.Models;

namespace SimRacingSdk.Tracks.Core.Abstractions;

public interface IRealTrackInfoProvider
{
    // Layout ids are unique across the whole catalog; games link their own layouts to them.
    RealTrackLayoutInfo? FindLayoutById(string layoutId);
    RealTrackInfo? FindTrackByLayoutId(string layoutId);
    ReadOnlyCollection<RealTrackInfo> GetTrackInfos();
}
