using CommunityToolkit.Mvvm.ComponentModel;
using SimRacingSdk.DataManager.Shared.Catalog;

namespace SimRacingSdk.Tracks.DataManager.Tracks;

public partial class TrackEditorViewModel : ObservableObject, ICatalogEditor<TrackInfo>, INestedListEditor
{
    [ObservableProperty]
    private string country = string.Empty;

    [ObservableProperty]
    private string countryCode = string.Empty;

    [ObservableProperty]
    private string name = string.Empty;

    public EditableCollection<TrackLayoutEditorViewModel> Layouts { get; } = new();

    public int SelectedNestedIndex
    {
        get => this.Layouts.SelectedIndex;
        set => this.Layouts.SelectedIndex = value;
    }

    public void LoadFrom(TrackInfo? track)
    {
        this.Country = track?.Country ?? string.Empty;
        this.CountryCode = track?.CountryCode ?? string.Empty;
        this.Name = track?.Name ?? string.Empty;
        this.Layouts.Replace((track?.Layouts ?? []).Select(TrackLayoutEditorViewModel.From));
    }

    public void StartInGroup(string group)
    {
        this.Country = group;
    }

    public TrackInfo ToEntity()
    {
        var trackName = this.Name.Trim();

        return new TrackInfo
        {
            Country = this.Country.Trim(),
            CountryCode = this.CountryCode.Trim(),
            Layouts = this.Layouts.Items.Select(layout => layout.ToTrackLayoutInfo(trackName)).ToList(),
            Name = trackName
        };
    }
}
