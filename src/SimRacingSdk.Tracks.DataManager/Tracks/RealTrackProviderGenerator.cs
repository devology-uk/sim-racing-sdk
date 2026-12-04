using System.IO;
using SimRacingSdk.DataManager.Shared;
using SimRacingSdk.DataManager.Shared.Catalog;
using SimRacingSdk.DataManager.Shared.Generation;
using SimRacingSdk.DataManager.Shared.Storage;
using static SimRacingSdk.DataManager.Shared.Generation.CSharpLiteral;

namespace SimRacingSdk.Tracks.DataManager.Tracks;

// Regenerates SimRacingSdk.Tracks.Core's whole catalog surface - the three models, the interface and
// the provider - from the real tracks captured here.
public class RealTrackProviderGenerator : ICatalogGenerator<TrackInfo>
{
    private const string LayoutIndent = "                ";
    private const string CornerIndent = "                        ";

    private readonly IDataPathProvider dataPathProvider;
    private readonly DataManagerOptions options;

    public RealTrackProviderGenerator(IDataPathProvider dataPathProvider, DataManagerOptions options)
    {
        this.dataPathProvider = dataPathProvider;
        this.options = options;
    }

    public string Generate(IReadOnlyCollection<TrackInfo> entities)
    {
        var coreRoot = this.dataPathProvider.GetProjectFolder(this.options.CoreProjectName);

        GeneratedSource.Write(Path.Combine(coreRoot, "Models", "RealTrackInfo.cs"), BuildTrackModelSource());
        GeneratedSource.Write(Path.Combine(coreRoot, "Models", "RealTrackLayoutInfo.cs"), BuildLayoutModelSource());
        GeneratedSource.Write(Path.Combine(coreRoot, "Models", "RealCornerInfo.cs"), BuildCornerModelSource());
        GeneratedSource.Write(Path.Combine(coreRoot, "Abstractions", "IRealTrackInfoProvider.cs"), BuildInterfaceSource());

        var providerPath = Path.Combine(coreRoot, "RealTrackInfoProvider.cs");
        GeneratedSource.Write(providerPath, BuildProviderSource(entities));
        return providerPath;
    }

    private static string BuildCornerLine(CornerInfo corner, int order)
    {
        return CornerIndent
               + "new() { "
               + $"Direction = CornerDirection.{corner.Direction}, "
               + $"Name = {NullableText(corner.Name)}, "
               + $"Number = {Text(corner.Number)}, "
               + $"Order = {order} "
               + "}";
    }

    private static string BuildLayoutEntry(TrackLayoutInfo layout)
    {
        var cornerLines = layout.Corners.Select((corner, index) => BuildCornerLine(corner, index + 1));

        return LayoutIndent + "new()" + Environment.NewLine
               + LayoutIndent + "{" + Environment.NewLine
               + LayoutIndent + "    Corners =" + Environment.NewLine
               + LayoutIndent + "    [" + Environment.NewLine
               + string.Join("," + Environment.NewLine, cornerLines) + (layout.Corners.Count > 0 ? Environment.NewLine : string.Empty)
               + LayoutIndent + "    ]," + Environment.NewLine
               + LayoutIndent + $"    Era = {Text(layout.Era)}," + Environment.NewLine
               + LayoutIndent + $"    Id = {Text(layout.Id)}," + Environment.NewLine
               + LayoutIndent + $"    LengthMeters = {layout.LengthMeters}," + Environment.NewLine
               + LayoutIndent + $"    Name = {Text(layout.Name)}," + Environment.NewLine
               + LayoutIndent + $"    NumberingSource = {Text(layout.NumberingSource)}" + Environment.NewLine
               + LayoutIndent + "}";
    }

    private static string BuildTrackEntry(TrackInfo track)
    {
        var layoutEntries = track.Layouts.Select(BuildLayoutEntry);

        return "        new()" + Environment.NewLine
               + "        {" + Environment.NewLine
               + $"            Country = {Text(track.Country)}," + Environment.NewLine
               + $"            CountryCode = {Text(track.CountryCode)}," + Environment.NewLine
               + "            Layouts =" + Environment.NewLine
               + "            [" + Environment.NewLine
               + string.Join("," + Environment.NewLine, layoutEntries) + (track.Layouts.Count > 0 ? Environment.NewLine : string.Empty)
               + "            ]," + Environment.NewLine
               + $"            Name = {Text(track.Name)}" + Environment.NewLine
               + "        },";
    }

    private static string BuildCornerModelSource()
    {
        return """
               #nullable disable

               using SimRacingSdk.Tracks.Core.Enums;

               namespace SimRacingSdk.Tracks.Core.Models;

               public record RealCornerInfo
               {
                   public CornerDirection Direction { get; init; }

                   // Null for a corner with no name of its own.
                   public string Name { get; init; }

                   // Text, so numbers like "4a" work.
                   public string Number { get; init; }

                   // 1-based position in the lap sequence from the start/finish line.
                   public int Order { get; init; }
               }

               """;
    }

    private static string BuildInterfaceSource()
    {
        return """
               using System.Collections.ObjectModel;
               using SimRacingSdk.Tracks.Core.Models;

               namespace SimRacingSdk.Tracks.Core.Abstractions;

               public interface IRealTrackInfoProvider
               {
                   // Layout ids are unique across the whole catalog; games link their own layouts to them.
                   RealTrackLayoutInfo? FindLayoutById(string layoutId);
                   RealTrackInfo? FindTrackByLayoutId(string layoutId);
                   ReadOnlyCollection<RealTrackInfo> GetTrackInfos();
               }

               """;
    }

    private static string BuildLayoutModelSource()
    {
        return """
               #nullable disable

               namespace SimRacingSdk.Tracks.Core.Models;

               public record RealTrackLayoutInfo
               {
                   // In lap order from the start/finish line.
                   public IList<RealCornerInfo> Corners { get; init; }

                   // The years the layout was raced, e.g. "2022-" or "1983-2001".
                   public string Era { get; init; }

                   public string Id { get; init; }
                   public int LengthMeters { get; init; }
                   public string Name { get; init; }

                   // Where the corner numbering came from, e.g. the circuit's official map.
                   public string NumberingSource { get; init; }
               }

               """;
    }

    private static string BuildTrackModelSource()
    {
        return """
               #nullable disable

               namespace SimRacingSdk.Tracks.Core.Models;

               public record RealTrackInfo
               {
                   public string Country { get; init; }

                   // ISO 3166-1 alpha-3 - matches the flag PNG names in SimRacingSdk.Wpf.Shared/Images/Flags.
                   public string CountryCode { get; init; }

                   public IList<RealTrackLayoutInfo> Layouts { get; init; }
                   public string Name { get; init; }
               }

               """;
    }

    private static string BuildProviderSource(IEnumerable<TrackInfo> tracks)
    {
        var entries = tracks.OrderBy(track => track.Name).Select(BuildTrackEntry);

        return $$"""
                 using System.Collections.ObjectModel;
                 using SimRacingSdk.Tracks.Core.Abstractions;
                 using SimRacingSdk.Tracks.Core.Enums;
                 using SimRacingSdk.Tracks.Core.Models;

                 namespace SimRacingSdk.Tracks.Core;

                 public class RealTrackInfoProvider : IRealTrackInfoProvider
                 {
                     private static RealTrackInfoProvider? singletonInstance;

                     private readonly List<RealTrackInfo> tracks =
                     [
                 {{string.Join(Environment.NewLine, entries)}}
                     ];

                     public static RealTrackInfoProvider Instance => singletonInstance ??= new RealTrackInfoProvider();

                     public RealTrackLayoutInfo? FindLayoutById(string layoutId)
                     {
                         return this.tracks.SelectMany(track => track.Layouts)
                                    .FirstOrDefault(layout => layout.Id == layoutId);
                     }

                     public RealTrackInfo? FindTrackByLayoutId(string layoutId)
                     {
                         return this.tracks.FirstOrDefault(track => track.Layouts.Any(layout => layout.Id == layoutId));
                     }

                     public ReadOnlyCollection<RealTrackInfo> GetTrackInfos()
                     {
                         return this.tracks.AsReadOnly();
                     }
                 }

                 """;
    }
}
