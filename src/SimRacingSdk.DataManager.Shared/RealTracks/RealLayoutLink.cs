using static SimRacingSdk.DataManager.Shared.Generation.CSharpLiteral;

namespace SimRacingSdk.DataManager.Shared.RealTracks;

// The generated-provider side of a game layout's link to a real layout. Unlinked layouts emit
// nothing, so a game's provider only changes where a link has been set.
public static class RealLayoutLink
{
    public static string Assignment(string? realLayoutId)
    {
        return realLayoutId is null ? string.Empty : $", RealLayoutId = {Text(realLayoutId)}";
    }
}
