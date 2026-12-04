using CommunityToolkit.Mvvm.ComponentModel;

namespace SimRacingSdk.Ace.DataManager.Tracks;

public partial class TrackLayoutEditorViewModel : ObservableObject
{
    [ObservableProperty]
    private int corners;

    [ObservableProperty]
    private int lengthMeters;

    [ObservableProperty]
    private int maxPitSlot;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string? realLayoutId;

    public static TrackLayoutEditorViewModel From(TrackLayoutInfo layout)
    {
        return new TrackLayoutEditorViewModel
        {
            Corners = layout.Corners,
            LengthMeters = layout.LengthMeters,
            MaxPitSlot = layout.MaxPitSlot,
            Name = layout.Name,
            RealLayoutId = layout.RealLayoutId
        };
    }

    public TrackLayoutInfo ToTrackLayoutInfo()
    {
        return new TrackLayoutInfo
        {
            Corners = this.Corners,
            LengthMeters = this.LengthMeters,
            MaxPitSlot = this.MaxPitSlot,
            Name = this.Name,
            RealLayoutId = string.IsNullOrWhiteSpace(this.RealLayoutId) ? null : this.RealLayoutId
        };
    }
}
