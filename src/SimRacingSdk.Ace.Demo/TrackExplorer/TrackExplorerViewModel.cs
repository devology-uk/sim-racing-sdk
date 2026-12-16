using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using SimRacingSdk.Ace.Core.Abstractions;
using SimRacingSdk.Ace.Core.Models;

namespace SimRacingSdk.Ace.Demo.TrackExplorer;

public partial class TrackExplorerViewModel : ObservableObject
{
    private readonly IAceTrackInfoProvider trackInfoProvider;

    [ObservableProperty]
    private string selectedContinent = string.Empty;

    [ObservableProperty]
    private AceTrackLayoutInfo? selectedLayout = null;

    [ObservableProperty]
    private AceTrackInfo? selectedTrack = null;

    public TrackExplorerViewModel(IAceTrackInfoProvider trackInfoProvider)
    {
        this.trackInfoProvider = trackInfoProvider;
    }

    public ObservableCollection<string> Continents { get; } = [];
    public ObservableCollection<AceTrackLayoutInfo> Layouts { get; } = [];
    public ObservableCollection<AceTrackInfo> Tracks { get; } = [];

    public void Init()
    {
        this.Continents.Clear();
        foreach(var continent in this.trackInfoProvider.GetContinents())
        {
            this.Continents.Add(continent);
        }

        if(this.Continents.Count > 0)
        {
            this.SelectedContinent = this.Continents[0];
        }
    }

    partial void OnSelectedContinentChanged(string value)
    {
        this.Tracks.Clear();
        foreach(var track in this.trackInfoProvider.GetTrackInfosForContinent(value).OrderBy(t => t.Name))
        {
            this.Tracks.Add(track);
        }

        this.SelectedTrack = this.Tracks.FirstOrDefault();
    }

    partial void OnSelectedTrackChanged(AceTrackInfo? value)
    {
        this.Layouts.Clear();
        foreach(var layout in value?.Layouts ?? [])
        {
            this.Layouts.Add(layout);
        }

        this.SelectedLayout = this.Layouts.FirstOrDefault();
    }
}
