using System.IO;

namespace SimRacingSdk.DataManager.Shared.Catalog;

public static class CsvExportFile
{
    public static string WriteToDocuments(string fileName, IEnumerable<string> rows)
    {
        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), fileName);
        File.WriteAllLines(path, rows);
        return path;
    }

    public static string Quoted(string? value)
    {
        return $"\"{value?.Replace("\"", "\"\"")}\"";
    }
}
