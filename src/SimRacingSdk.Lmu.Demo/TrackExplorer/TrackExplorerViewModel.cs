using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using SimRacingSdk.Lmu.Core.Abstractions;
using SimRacingSdk.Lmu.Core.Models;

namespace SimRacingSdk.Lmu.Demo.TrackExplorer
{
    public partial class TrackExplorerViewModel : ObservableObject
    {
        private readonly ILmuTrackInfoProvider trackInfoProvider;

        [ObservableProperty]
        private LmuTrackInfo? selectedTrack = null;

        [ObservableProperty]
        private string selectedTrackName = string.Empty;

        public TrackExplorerViewModel(ILmuTrackInfoProvider trackInfoProvider)
        {
            this.trackInfoProvider = trackInfoProvider;
        }

        public ObservableCollection<string> TrackNames { get; } = [];
        public ObservableCollection<LmuTrackInfo> Tracks { get; } = [];

        public void Init()
        {
            foreach(var trackName in this.trackInfoProvider.GetTrackNames())
            {
                this.TrackNames.Add(trackName);
            }

            if(this.TrackNames.Count > 0)
            {
                this.SelectedTrackName = this.TrackNames[0];
            }
        }

        partial void OnSelectedTrackNameChanged(string value)
        {
            this.SelectedTrack = this.trackInfoProvider.FindTrackByShortName(value);
        }
    }
}