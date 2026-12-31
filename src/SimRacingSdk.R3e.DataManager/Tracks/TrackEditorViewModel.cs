using System.Collections.Specialized;
using CommunityToolkit.Mvvm.ComponentModel;
using SimRacingSdk.DataManager.Shared.Catalog;

namespace SimRacingSdk.R3e.DataManager.Tracks;

public partial class TrackEditorViewModel : ObservableObject, ICatalogEditor<TrackInfo>, INestedListEditor
{
    [ObservableProperty]
    private string country = string.Empty;

    [ObservableProperty]
    private string countryCode = string.Empty;

    [ObservableProperty]
    private int gameId;

    [ObservableProperty]
    private bool isFree;

    [ObservableProperty]
    private double? latitude;

    [ObservableProperty]
    private double? longitude;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private bool notInGameSelector;

    public TrackEditorViewModel()
    {
        this.Layouts.Items.CollectionChanged += this.OnLayoutsChanged;
    }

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
        this.GameId = track?.GameId ?? 0;
        this.IsFree = track?.IsFree ?? false;
        this.Latitude = track?.Latitude;
        this.Longitude = track?.Longitude;
        this.Name = track?.Name ?? string.Empty;
        this.NotInGameSelector = track?.NotInGameSelector ?? false;
        this.Layouts.Replace(track?.Layouts.Select(layout => TrackLayoutEditorViewModel.From(layout, this.Name)) ?? []);
    }

    public void StartInGroup(string group)
    {
        this.Country = group;
    }

    public TrackInfo ToEntity()
    {
        return new TrackInfo
        {
            Country = this.Country,
            CountryCode = this.CountryCode,
            GameId = this.GameId,
            IsFree = this.IsFree,
            Latitude = this.Latitude,
            Layouts = this.Layouts.Items.Select(layout => layout.ToTrackLayoutInfo()).ToList(),
            Longitude = this.Longitude,
            Name = this.Name,
            NotInGameSelector = this.NotInGameSelector
        };
    }

    partial void OnNameChanged(string value)
    {
        foreach(var layout in this.Layouts.Items)
        {
            layout.TrackName = value;
        }
    }

    private void OnLayoutsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        foreach(var layout in e.NewItems?.OfType<TrackLayoutEditorViewModel>() ?? [])
        {
            layout.TrackName = this.Name;
        }
    }
}
