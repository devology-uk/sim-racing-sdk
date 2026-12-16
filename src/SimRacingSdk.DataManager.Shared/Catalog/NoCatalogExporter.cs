namespace SimRacingSdk.DataManager.Shared.Catalog;

public sealed class NoCatalogExporter<TEntity> : ICatalogExporter<TEntity>
{
    public static NoCatalogExporter<TEntity> Instance { get; } = new();

    public IReadOnlyList<string> Export(IReadOnlyCollection<TEntity> entities)
    {
        return [];
    }
}
