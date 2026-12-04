using CommunityToolkit.Mvvm.ComponentModel;
using SimRacingSdk.Tracks.Core.Enums;

namespace SimRacingSdk.Tracks.DataManager.Tracks;

public partial class CornerEditorViewModel : ObservableObject
{
    [ObservableProperty]
    private CornerDirection direction;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string number = string.Empty;

    public static IReadOnlyList<CornerDirection> Directions { get; } = Enum.GetValues<CornerDirection>();

    public static CornerEditorViewModel From(CornerInfo corner)
    {
        return new CornerEditorViewModel
        {
            Direction = corner.Direction,
            Name = corner.Name ?? string.Empty,
            Number = corner.Number
        };
    }

    public CornerInfo ToCornerInfo()
    {
        return new CornerInfo
        {
            Direction = this.Direction,
            Name = string.IsNullOrWhiteSpace(this.Name) ? null : this.Name.Trim(),
            Number = this.Number.Trim()
        };
    }
}
