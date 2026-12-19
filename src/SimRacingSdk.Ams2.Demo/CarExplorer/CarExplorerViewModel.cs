using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using SimRacingSdk.Ams2.Core.Abstractions;
using SimRacingSdk.Ams2.Core.Models;

namespace SimRacingSdk.Ams2.Demo.CarExplorer;

public partial class CarExplorerViewModel : ObservableObject
{
    private readonly IAms2CarInfoProvider carInfoProvider;

    [ObservableProperty]
    private Ams2CarInfo? selectedCar = null;

    [ObservableProperty]
    private CarClassOption? selectedClass;

    public CarExplorerViewModel(IAms2CarInfoProvider carInfoProvider)
    {
        this.carInfoProvider = carInfoProvider;
    }

    public ObservableCollection<CarClassOption> CarClasses { get; } = [];
    public ObservableCollection<Ams2CarInfo> Cars { get; } = [];

    internal void Init()
    {
        foreach(var carClass in this.carInfoProvider.GetCarClasses())
        {
            this.CarClasses.Add(new CarClassOption(carClass, this.RawClassOf(carClass)));
        }

        if(this.CarClasses.Count > 0)
        {
            this.SelectedClass = this.CarClasses[0];
        }
    }

    partial void OnSelectedClassChanged(CarClassOption? value)
    {
        this.Cars.Clear();
        if(value is null)
        {
            return;
        }

        foreach(var ams2CarInfo in this.carInfoProvider.GetCarInfosForClass(value.Name))
        {
            this.Cars.Add(ams2CarInfo);
        }

        if(this.Cars.Count > 0)
        {
            this.SelectedCar = this.Cars[0];
        }
    }

    private string? RawClassOf(string carClass)
    {
        return this.carInfoProvider.GetCarInfosForClass(carClass).FirstOrDefault()?.RawClass;
    }
}
