namespace SimRacingSdk.DataManager.Shared.League;

public sealed class NoLeagueCatalogExporter<TEntity> : ILeagueCatalogExporter<TEntity>
{
    public static NoLeagueCatalogExporter<TEntity> Instance { get; } = new();

    public LeagueExportResult Export(IReadOnlyCollection<TEntity> entities)
    {
        return LeagueExportResult.NotSupported();
    }
}
