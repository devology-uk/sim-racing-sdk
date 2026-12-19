using System.Collections.ObjectModel;
using SimRacingSdk.Ams2.Core.Models;

namespace SimRacingSdk.Ams2.Core.Abstractions;

public interface IAms2CarInfoProvider
{
    Ams2CarInfo? FindByModel(string model);
    Ams2CarInfo? FindByRawVehicleName(string rawVehicleName);
    string CurrentVehicleName(string rawVehicleName);
    ReadOnlyCollection<string> GetCarClasses();
    ReadOnlyCollection<Ams2CarInfo> GetCarInfos();
    ReadOnlyCollection<Ams2CarInfo> GetCarInfosForClass(string carClass);
}
