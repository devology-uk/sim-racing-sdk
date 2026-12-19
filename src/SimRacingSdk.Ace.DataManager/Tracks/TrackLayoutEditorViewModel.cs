using CommunityToolkit.Mvvm.ComponentModel;

namespace SimRacingSdk.Ace.DataManager.Tracks;

public partial class TrackLayoutEditorViewModel : ObservableObject
{
    [ObservableProperty]
    private int corners;

    [ObservableProperty]
    private string? displayNameOverride;

    [ObservableProperty]
    private int lengthMeters;

    [ObservableProperty]
    private int maxPitSlot;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DefaultDisplayName))]
    private string name = string.Empty;

    [ObservableProperty]
    private string? realLayoutId;

    [ObservableProperty]
    private string? serverName;

    // Not saved with the layout: the owning track's short name, kept in step by TrackEditorViewModel.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DefaultDisplayName))]
    private string trackShortName = string.Empty;

    public string DefaultDisplayName => TrackInfo.DefaultLayoutDisplayName(this.TrackShortName, this.Name);

    public static TrackLayoutEditorViewModel From(TrackLayoutInfo layout, string trackShortName)
    {
        return new TrackLayoutEditorViewModel
        {
            Corners = layout.Corners,
            DisplayNameOverride = layout.DisplayNameOverride,
            LengthMeters = layout.LengthMeters,
            MaxPitSlot = layout.MaxPitSlot,
            Name = layout.Name,
            RealLayoutId = layout.RealLayoutId,
            ServerName = layout.ServerName,
            TrackShortName = trackShortName
        };
    }

    public TrackLayoutInfo ToTrackLayoutInfo()
    {
        return new TrackLayoutInfo
        {
            Corners = this.Corners,
            DisplayNameOverride = this.DisplayNameOverrideOrNull(),
            LengthMeters = this.LengthMeters,
            MaxPitSlot = this.MaxPitSlot,
            Name = this.Name,
            RealLayoutId = string.IsNullOrWhiteSpace(this.RealLayoutId) ? null : this.RealLayoutId,
            ServerName = this.ServerNameOrNull()
        };
    }

    private string? ServerNameOrNull()
    {
        var trimmed = this.ServerName?.Trim();
        return string.IsNullOrEmpty(trimmed) || trimmed == this.Name ? null : trimmed;
    }

    private string? DisplayNameOverrideOrNull()
    {
        var trimmed = this.DisplayNameOverride?.Trim();
        return string.IsNullOrEmpty(trimmed) || trimmed == this.DefaultDisplayName ? null : trimmed;
    }
}
