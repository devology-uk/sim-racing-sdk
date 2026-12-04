using CommunityToolkit.Mvvm.ComponentModel;

namespace SimRacingSdk.Pmr.DataManager.Tracks;

public partial class TrackLayoutEditorViewModel : ObservableObject
{
    [ObservableProperty]
    private int gridSlots;

    [ObservableProperty]
    private double lengthMeters;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private int turns;

    [ObservableProperty]
    private string? realLayoutId;

    public static TrackLayoutEditorViewModel From(TrackLayoutInfo layout)
    {
        return new TrackLayoutEditorViewModel
        {
            GridSlots = layout.GridSlots,
            LengthMeters = layout.LengthMeters,
            Name = layout.Name,
            RealLayoutId = layout.RealLayoutId,
            Turns = layout.Turns
        };
    }

    public TrackLayoutInfo ToTrackLayoutInfo()
    {
        return new TrackLayoutInfo
        {
            GridSlots = this.GridSlots,
            LengthMeters = this.LengthMeters,
            Name = this.Name,
            RealLayoutId = string.IsNullOrWhiteSpace(this.RealLayoutId) ? null : this.RealLayoutId,
            Turns = this.Turns
        };
    }
}
