using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using SimRacingSdk.Lmu.Core.Abstractions;
using SimRacingSdk.Lmu.Core.Models;

namespace SimRacingSdk.Lmu.Demo.CarExplorer;

public partial class CarExplorerViewModel : ObservableObject
{
    private readonly ILmuCarInfoProvider carInfoProvider;

    [ObservableProperty]
    private LmuCarInfo? selectedCar = null;

    [ObservableProperty]
    private string selectedClass = string.Empty;

    public CarExplorerViewModel(ILmuCarInfoProvider carInfoProvider)
    {
        this.carInfoProvider = carInfoProvider;
    }

    public ObservableCollection<string> CarClasses { get; } = [];
    public ObservableCollection<LmuCarInfo> Cars { get; } = [];

    internal void Init()
    {
        foreach(var carClass in this.carInfoProvider.GetCarClasses())
        {
            this.CarClasses.Add(carClass);
        }

        if(this.CarClasses.Count > 0)
        {
            this.SelectedClass = this.CarClasses[0];
        }
    }

    partial void OnSelectedClassChanged(string value)
    {
        this.Cars.Clear();

        foreach(var lmuCarInfo in this.carInfoProvider.GetCarInfosForClass(value))
        {
            this.Cars.Add(lmuCarInfo);
        }

        if(this.Cars.Count > 0)
        {
            this.SelectedCar = this.Cars[0];
        }
    }
}