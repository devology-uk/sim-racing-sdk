namespace SimRacingSdk.DataManager.Shared.RealTracks;

// Null Id means the game's layout isn't linked to a real layout (fictional, or not catalogued yet).
public record RealLayoutChoice(string? Id, string Description);
