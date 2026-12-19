namespace SimRacingSdk.DataManager.Shared.League;

public record LeagueExportResult
{
    public string? Path { get; private init; }
    public int WrittenCount { get; private init; }
    public IReadOnlyList<string> Problems { get; private init; } = [];

    public bool IsWritten => this.Path is not null;

    public static LeagueExportResult Written(string path, int writtenCount)
    {
        return new LeagueExportResult { Path = path, WrittenCount = writtenCount };
    }

    public static LeagueExportResult Refused(IReadOnlyList<string> problems)
    {
        return new LeagueExportResult { Problems = problems };
    }

    public static LeagueExportResult NotSupported()
    {
        return Refused(["This catalog has no league export"]);
    }
}
