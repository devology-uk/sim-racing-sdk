namespace SimRacingSdk.DataManager.Shared.Catalog;

// Writes the captured data as CSV for the WordPress sites' catalog imports. Returns the paths written.
public interface ICatalogExporter<in TEntity>
{
    IReadOnlyList<string> Export(IReadOnlyCollection<TEntity> entities);
}
