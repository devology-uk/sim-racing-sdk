using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using SimRacingSdk.R3e.DataManager.Cars;
using SimRacingSdk.R3e.Setups;
using SimRacingSdk.R3e.Setups.Models;

namespace SimRacingSdk.R3e.DataManager.SetupMaps;

// Every car shows the same fixed rows; only their availability, ranges and options change from car to car.
public partial class SetupMapEditorViewModel : ObservableObject
{
    private readonly DamperMaxFollower damperMaxFollower;
    private readonly List<SetupControlRowViewModel> rows;

    // The map as it was loaded or last saved, so switching cars only writes a file when something changed -
    // a car that was only looked at keeps no file.
    private string savedState = string.Empty;

    [ObservableProperty]
    private string carClass = string.Empty;

    [ObservableProperty]
    private string carName = string.Empty;

    [ObservableProperty]
    private bool validated;

    public SetupMapEditorViewModel()
    {
        this.rows = R3eSetupControls.All.Select(definition => new SetupControlRowViewModel(definition)).ToList();
        this.Rows = CollectionViewSource.GetDefaultView(this.rows);
        this.Rows.GroupDescriptions.Add(new PropertyGroupDescription(nameof(SetupControlRowViewModel.Tab)));
        this.damperMaxFollower = new DamperMaxFollower(this.rows);
    }

    public int CarGameId { get; private set; }
    public bool HasUnsavedChanges => this.CarGameId > 0 && SetupMapJson.Serialize(this.ToSetupMap()) != this.savedState;
    public ICollectionView Rows { get; }

    // Common ranges filled into a saved map count as a change, so they're written on the next save; a car with
    // no map gets them as part of its defaults, so only looking at it still writes no file.
    public void LoadSaved(CarInfo car, CapturedSetupMap? savedMap)
    {
        this.damperMaxFollower.WhilePaused(() =>
        {
            this.LoadSavedRows(car, savedMap);
            this.MarkRowsUnedited();
        });
    }

    // Left unsaved and unvalidated: the source car's rows are a starting point to check against the game.
    public void LoadCopy(CarInfo car, CapturedSetupMap sourceMap)
    {
        this.damperMaxFollower.WhilePaused(() =>
        {
            this.Load(car, sourceMap, false);
            this.FillCommonValues();
            this.MarkRowsUnedited();
        });
    }

    public void MarkSaved()
    {
        this.savedState = SetupMapJson.Serialize(this.ToSetupMap());
    }

    // Puts back an earlier state of the same car without counting it as saved.
    public void Restore(CapturedSetupMap snapshot)
    {
        this.damperMaxFollower.WhilePaused(() => this.RestoreRows(snapshot));
    }

    public SetupControlRowViewModel RowFor(R3eSetupControl control)
    {
        return this.rows.First(row => row.Definition.Control == control);
    }

    public string? Problem()
    {
        return this.rows.Select(row => row.Problem()).FirstOrDefault(problem => problem is not null);
    }

    public CapturedSetupMap ToSetupMap()
    {
        return new CapturedSetupMap
        {
            CarGameId = this.CarGameId,
            CarName = this.CarName,
            Validated = this.Validated,
            Controls = this.rows.Select(row => row.ToSetting()).ToList()
        };
    }

    private void LoadSavedRows(CarInfo car, CapturedSetupMap? savedMap)
    {
        if(savedMap is null)
        {
            this.Load(car, NewCarDefaults.For(car), false);
            this.FillCommonValues();
            this.MarkSaved();
            return;
        }

        this.Load(car, savedMap, savedMap.Validated);
        this.MarkSaved();
        this.FillCommonValues();
    }

    private void RestoreRows(CapturedSetupMap snapshot)
    {
        this.Validated = snapshot.Validated;
        foreach(var row in this.rows)
        {
            row.LoadFrom(snapshot.SettingFor(row.Definition.Control));
        }
    }

    private void MarkRowsUnedited()
    {
        foreach(var row in this.rows)
        {
            row.MarkUnedited();
        }
    }

    private void FillCommonValues()
    {
        foreach(var row in this.rows)
        {
            row.FillCommonValuesIfBlank();
        }
    }

    private void Load(CarInfo car, CapturedSetupMap map, bool isValidated)
    {
        this.CarGameId = car.GameId;
        this.CarName = car.Name;
        this.CarClass = car.Class;
        this.Validated = isValidated;

        foreach(var row in this.rows)
        {
            row.LoadFrom(map.SettingFor(row.Definition.Control));
        }
    }
}
