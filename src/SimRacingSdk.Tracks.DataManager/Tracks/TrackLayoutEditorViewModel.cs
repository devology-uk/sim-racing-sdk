using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SimRacingSdk.DataManager.Shared;
using SimRacingSdk.DataManager.Shared.Catalog;

namespace SimRacingSdk.Tracks.DataManager.Tracks;

public partial class TrackLayoutEditorViewModel : ObservableObject
{
    [ObservableProperty]
    private string era = string.Empty;

    [ObservableProperty]
    private string id = string.Empty;

    [ObservableProperty]
    private int lengthMeters;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string numberingSource = string.Empty;

    public EditableCollection<CornerEditorViewModel> Corners { get; } = new();

    public static TrackLayoutEditorViewModel From(TrackLayoutInfo layout)
    {
        var editor = new TrackLayoutEditorViewModel
        {
            Era = layout.Era,
            Id = layout.Id,
            LengthMeters = layout.LengthMeters,
            Name = layout.Name,
            NumberingSource = layout.NumberingSource
        };
        editor.Corners.Replace(layout.Corners.Select(CornerEditorViewModel.From));
        return editor;
    }

    // A new layout's id is made from its track and layout names on first save, then kept even if
    // either is renamed, because games link to it.
    public TrackLayoutInfo ToTrackLayoutInfo(string trackName)
    {
        return new TrackLayoutInfo
        {
            Corners = this.Corners.Items.Select(corner => corner.ToCornerInfo()).ToList(),
            Era = this.Era.Trim(),
            Id = string.IsNullOrWhiteSpace(this.Id) ? Slug.Create($"{trackName} {this.Name}") : this.Id.Trim(),
            LengthMeters = this.LengthMeters,
            Name = this.Name.Trim(),
            NumberingSource = this.NumberingSource.Trim()
        };
    }

    [RelayCommand]
    private void InsertCornerBelow()
    {
        var corner = new CornerEditorViewModel();
        var selectedIndex = this.SelectedCornerIndex();
        this.Corners.Items.Insert(selectedIndex + 1, corner);
        this.Corners.SelectedItem = corner;
    }

    [RelayCommand]
    private void MoveCornerDown()
    {
        this.MoveSelectedCorner(1);
    }

    [RelayCommand]
    private void MoveCornerUp()
    {
        this.MoveSelectedCorner(-1);
    }

    private void MoveSelectedCorner(int offset)
    {
        var index = this.SelectedCornerIndex();
        var target = index + offset;
        if(index < 0 || target < 0 || target >= this.Corners.Items.Count)
        {
            return;
        }

        var corner = this.Corners.Items[index];
        this.Corners.Items.Move(index, target);
        this.Corners.SelectedItem = corner;
    }

    private int SelectedCornerIndex()
    {
        return this.Corners.SelectedItem is null ? this.Corners.Items.Count - 1 : this.Corners.Items.IndexOf(this.Corners.SelectedItem);
    }
}
