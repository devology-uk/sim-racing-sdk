using CommunityToolkit.Mvvm.ComponentModel;

namespace SimRacingSdk.R3e.DataManager.Tracks;

public partial class TrackLayoutEditorViewModel : ObservableObject
{
    [ObservableProperty]
    private string? displayNameOverride;

    [ObservableProperty]
    private int gameId;

    [ObservableProperty]
    private int gridSize;

    [ObservableProperty]
    private double? lengthKm;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DefaultDisplayName))]
    private string name = string.Empty;

    // Not saved with the layout: the owning track's name, kept in step by TrackEditorViewModel.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DefaultDisplayName))]
    private string trackName = string.Empty;

    public string DefaultDisplayName => TrackInfo.DefaultLayoutDisplayName(this.TrackName, this.Name);

    public static TrackLayoutEditorViewModel From(TrackLayoutInfo layout, string trackName)
    {
        return new TrackLayoutEditorViewModel
        {
            DisplayNameOverride = layout.DisplayNameOverride,
            GameId = layout.GameId,
            GridSize = layout.GridSize,
            LengthKm = layout.LengthKm,
            Name = layout.Name,
            TrackName = trackName
        };
    }

    public TrackLayoutInfo ToTrackLayoutInfo()
    {
        return new TrackLayoutInfo
        {
            DisplayNameOverride = this.DisplayNameOverrideOrNull(),
            GameId = this.GameId,
            GridSize = this.GridSize,
            LengthKm = this.LengthKm,
            Name = this.Name
        };
    }

    private string? DisplayNameOverrideOrNull()
    {
        var trimmed = this.DisplayNameOverride?.Trim();
        return string.IsNullOrEmpty(trimmed) || trimmed == this.DefaultDisplayName ? null : trimmed;
    }
}
