using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SimRacingSdk.Acc.Core.Abstractions;
using SimRacingSdk.Acc.Core.Models;
using SimRacingSdk.DataManager.Shared.League;

namespace SimRacingSdk.Acc.Demo.CarExplorer;

public partial class CarExplorerViewModel : ObservableObject
{
    private readonly IAccCarInfoProvider carInfoProvider;
    private readonly ILeagueCatalogExporter<AccCarInfo> leagueCarExporter;

    [ObservableProperty]
    private AccCarInfo? selectedCar = null;

    [ObservableProperty]
    private string selectedClass = string.Empty;

    public CarExplorerViewModel(IAccCarInfoProvider carInfoProvider, ILeagueCatalogExporter<AccCarInfo> leagueCarExporter)
    {
        this.carInfoProvider = carInfoProvider;
        this.leagueCarExporter = leagueCarExporter;
    }

    public ObservableCollection<string> CarClasses { get; } = [];
    public ObservableCollection<AccCarInfo> Cars { get; } = [];

    [RelayCommand]
    private void ExportCsv()
    {
        var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "acc-cars.csv");

        using var streamWriter = new StreamWriter(filePath,
            options: new FileStreamOptions
            {
                Access = FileAccess.Write,
                Mode = FileMode.Create
            });

        foreach(var accCarInfo in this.carInfoProvider.GetCarInfos())
        {
            var carInfo =
                $"{accCarInfo.Class},{accCarInfo.AccName},{accCarInfo.DisplayName},{accCarInfo.Year},{accCarInfo.ManufacturerTag}";
            streamWriter.WriteLine(carInfo);
            streamWriter.Flush();
        }
    }

    [RelayCommand]
    private void ExportLeagueJson()
    {
        var result = this.leagueCarExporter.Export(this.carInfoProvider.GetCarInfos());
        var message = result.IsWritten
            ? $"Exported {result.WrittenCount} cars to {result.Path}"
            : $"Nothing written. Fix these first:\n{string.Join("\n", result.Problems)}";
        MessageBox.Show(message, "League JSON Export");
    }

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

        foreach(var ams2CarInfo in this.carInfoProvider.GetCarInfosForClass(value))
        {
            this.Cars.Add(ams2CarInfo);
        }

        if(this.Cars.Count > 0)
        {
            this.SelectedCar = this.Cars[0];
        }
    }
}