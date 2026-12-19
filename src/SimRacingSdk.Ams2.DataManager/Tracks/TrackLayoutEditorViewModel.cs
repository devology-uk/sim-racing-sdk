using CommunityToolkit.Mvvm.ComponentModel;

namespace SimRacingSdk.Ams2.DataManager.Tracks;

public partial class TrackLayoutEditorViewModel : ObservableObject
{
    [ObservableProperty]
    private string? ams2TrackId;

    [ObservableProperty]
    private int corners;

    [ObservableProperty]
    private string? displayNameOverride;

    [ObservableProperty]
    private string? dlcPack;

    [ObservableProperty]
    private string grade = string.Empty;

    [ObservableProperty]
    private int lengthM;

    [ObservableProperty]
    private int maxGridSize;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DefaultDisplayName))]
    private string name = string.Empty;

    [ObservableProperty]
    private int? serverTrackId;

    [ObservableProperty]
    private string trackType = string.Empty;

    [ObservableProperty]
    private string? realLayoutId;

    public string DefaultDisplayName => this.Name;

    public static TrackLayoutEditorViewModel From(TrackLayoutInfo layout)
    {
        return new TrackLayoutEditorViewModel
        {
            Ams2TrackId = layout.Ams2TrackId,
            Corners = layout.Corners,
            DisplayNameOverride = layout.DisplayNameOverride,
            DlcPack = layout.DlcPack,
            Grade = layout.Grade,
            LengthM = layout.LengthM,
            MaxGridSize = layout.MaxGridSize,
            Name = layout.Name,
            RealLayoutId = layout.RealLayoutId,
            ServerTrackId = layout.ServerTrackId,
            TrackType = layout.TrackType
        };
    }

    public TrackLayoutInfo ToTrackLayoutInfo()
    {
        return new TrackLayoutInfo
        {
            Ams2TrackId = NullIfBlank(this.Ams2TrackId),
            Corners = this.Corners,
            DisplayNameOverride = this.DisplayNameOverrideOrNull(),
            DlcPack = NullIfBlank(this.DlcPack),
            Grade = this.Grade,
            LengthM = this.LengthM,
            MaxGridSize = this.MaxGridSize,
            Name = this.Name,
            RealLayoutId = string.IsNullOrWhiteSpace(this.RealLayoutId) ? null : this.RealLayoutId,
            ServerTrackId = this.ServerTrackId,
            TrackType = this.TrackType
        };
    }

    private string? DisplayNameOverrideOrNull()
    {
        var trimmed = this.DisplayNameOverride?.Trim();
        return string.IsNullOrEmpty(trimmed) || trimmed == this.DefaultDisplayName ? null : trimmed;
    }

    private static string? NullIfBlank(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
