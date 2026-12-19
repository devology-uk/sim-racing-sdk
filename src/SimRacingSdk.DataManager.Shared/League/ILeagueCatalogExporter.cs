namespace SimRacingSdk.DataManager.Shared.League;

// Writes the captured data as the common league JSON (docs/sdk/league-catalog-export.md in sim-racer-tools).
public interface ILeagueCatalogExporter<in TEntity>
{
    LeagueExportResult Export(IReadOnlyCollection<TEntity> entities);
}
