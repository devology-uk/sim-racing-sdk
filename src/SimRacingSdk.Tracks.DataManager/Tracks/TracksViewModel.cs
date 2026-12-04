using SimRacingSdk.DataManager.Shared.Catalog;
using SimRacingSdk.DataManager.Shared.Session;
using SimRacingSdk.DataManager.Shared.Storage;

namespace SimRacingSdk.Tracks.DataManager.Tracks;

public class TracksViewModel : CatalogPageViewModel<TrackInfo, TrackEditorViewModel>
{
    public TracksViewModel(
        IEntityRepository<TrackInfo> trackRepository,
        ICatalogGenerator<TrackInfo> trackProviderGenerator,
        ISessionStateStore sessionStateStore)
        : base("Tracks", new TrackEditorViewModel(), trackRepository, trackProviderGenerator, sessionStateStore)
    {
        this.Initialise();
    }

    protected override string GroupOf(TrackInfo entity)
    {
        return entity.Country;
    }

    protected override IEnumerable<TrackInfo> Sort(IEnumerable<TrackInfo> unsorted)
    {
        return unsorted.OrderBy(track => track.Name);
    }

    protected override string? ValidationProblem(TrackInfo entity)
    {
        return TrackProblem(entity) ?? this.LayoutProblem(entity) ?? entity.Layouts.Select(CornerProblem).FirstOrDefault(problem => problem is not null);
    }

    private static string? CornerProblem(TrackLayoutInfo layout)
    {
        if(layout.Corners.Any(corner => string.IsNullOrWhiteSpace(corner.Number)))
        {
            return $"a corner in \"{layout.Name}\" has no number";
        }

        var clashingNumber = DuplicateCheck.FirstClash(layout.Corners.Select(corner => corner.Number), [], StringComparer.OrdinalIgnoreCase);
        return clashingNumber is null ? null : $"corner {clashingNumber} is listed twice in \"{layout.Name}\"";
    }

    private static string? TrackProblem(TrackInfo entity)
    {
        if(string.IsNullOrWhiteSpace(entity.Name))
        {
            return "Name is empty";
        }

        if(string.IsNullOrWhiteSpace(entity.Country))
        {
            return "Country is empty";
        }

        return entity.Layouts.Any(layout => string.IsNullOrWhiteSpace(layout.Name)) ? "a layout has no name" : null;
    }

    private string? LayoutProblem(TrackInfo entity)
    {
        var clashingName = DuplicateCheck.FirstClash(entity.Layouts.Select(layout => layout.Name), [], StringComparer.Ordinal);
        if(clashingName is not null)
        {
            return $"the layout \"{clashingName}\" is listed twice";
        }

        var otherTracks = this.Entities.Where(track => track.Id != entity.Id && track.Id != this.SelectedItem?.Id);
        var clashingId = DuplicateCheck.FirstClash(entity.Layouts.Select(layout => layout.Id),
            otherTracks.SelectMany(track => track.Layouts).Select(layout => layout.Id),
            StringComparer.Ordinal);
        return clashingId is null ? null : $"the layout id \"{clashingId}\" is already used";
    }
}
