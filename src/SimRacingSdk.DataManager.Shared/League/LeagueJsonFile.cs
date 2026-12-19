using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace SimRacingSdk.DataManager.Shared.League;

public static class LeagueJsonFile
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        // Keeps names such as "Huracán" readable in the file.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string WriteToDocuments<TCatalog>(string fileName, TCatalog catalog)
    {
        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), fileName);
        File.WriteAllText(path, JsonSerializer.Serialize(catalog, SerializerOptions));
        return path;
    }
}
