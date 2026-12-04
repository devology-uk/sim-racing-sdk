using SimRacingSdk.Tracks.Core;
using SimRacingSdk.Tracks.Core.Models;

namespace SimRacingSdk.DataManager.Shared.RealTracks;

// Read from the generated SimRacingSdk.Tracks.Core catalog, so a real layout added in the Tracks
// Data Manager only appears here after Generate Core Provider and a rebuild.
public static class RealLayoutChoices
{
    public static IReadOnlyList<RealLayoutChoice> All { get; } = BuildChoices();

    private static List<RealLayoutChoice> BuildChoices()
    {
        var linkedChoices = RealTrackInfoProvider.Instance.GetTrackInfos()
                                                 .SelectMany(track => track.Layouts.Select(layout => ChoiceFor(track, layout)))
                                                 .OrderBy(choice => choice.Description);

        return [new RealLayoutChoice(null, "(not linked)"), ..linkedChoices];
    }

    private static RealLayoutChoice ChoiceFor(RealTrackInfo track, RealTrackLayoutInfo layout)
    {
        var era = string.IsNullOrWhiteSpace(layout.Era) ? string.Empty : $" ({layout.Era})";
        return new RealLayoutChoice(layout.Id, $"{track.Name} - {layout.Name}{era}");
    }
}
