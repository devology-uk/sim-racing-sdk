using System.Collections.Specialized;
using CommunityToolkit.Mvvm.ComponentModel;
using SimRacingSdk.DataManager.Shared.Catalog;

namespace SimRacingSdk.Ace.DataManager.Tracks;

public partial class TrackEditorViewModel : ObservableObject, ICatalogEditor<TrackInfo>, INestedListEditor
{
    [ObservableProperty]
    private string continent = string.Empty;

    [ObservableProperty]
    private string countryCode = string.Empty;

    [ObservableProperty]
    private double latitude;

    [ObservableProperty]
    private double longitude;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string? serverName;

    [ObservableProperty]
    private string shortName = string.Empty;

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
        this.Continent = track?.Continent ?? string.Empty;
        this.CountryCode = track?.CountryCode ?? string.Empty;
        this.Latitude = track?.Latitude ?? 0;
        this.Longitude = track?.Longitude ?? 0;
        this.Name = track?.Name ?? string.Empty;
        this.ServerName = track?.ServerName;
        this.ShortName = track?.ShortName ?? string.Empty;
        this.Layouts.Replace((track?.Layouts ?? []).Select(layout => TrackLayoutEditorViewModel.From(layout, this.ShortName)));
    }

    public void StartInGroup(string group)
    {
        this.Continent = group;
    }

    public TrackInfo ToEntity()
    {
        return new TrackInfo
        {
            Continent = this.Continent,
            CountryCode = this.CountryCode,
            Latitude = this.Latitude,
            Layouts = this.Layouts.Items.Select(layout => layout.ToTrackLayoutInfo()).ToList(),
            Longitude = this.Longitude,
            Name = this.Name,
            ServerName = this.ServerNameOrNull(),
            ShortName = this.ShortName
        };
    }

    private string? ServerNameOrNull()
    {
        var trimmed = this.ServerName?.Trim();
        return string.IsNullOrEmpty(trimmed) || trimmed == this.Name ? null : trimmed;
    }

    partial void OnShortNameChanged(string value)
    {
        foreach(var layout in this.Layouts.Items)
        {
            layout.TrackShortName = value;
        }
    }

    private void OnLayoutsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        foreach(var layout in e.NewItems?.OfType<TrackLayoutEditorViewModel>() ?? [])
        {
            layout.TrackShortName = this.ShortName;
        }
    }
}
