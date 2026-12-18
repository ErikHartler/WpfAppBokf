using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace WpfAppBokf.Data;

public sealed record AccessImportResult(int Tables, long Records);

/// <summary>Imports matching Access tables into the configured SQLite database via ADO COM.</summary>
public static class AccessDatabaseImporter
{
    public static AccessImportResult Import(string accessPath, Sqlite destination)
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("Import från Access kan endast köras i Windows.");
        if (!File.Exists(accessPath)) throw new FileNotFoundException("Access-databasen hittades inte.", accessPath);

        object connectionObject = OpenConnection(accessPath);
        dynamic connection = connectionObject;
        bool transaction = false;
        int importedTables = 0;
        long importedRecords = 0;
        try
        {
            var targets = destination.Query("SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%'")
                .Rows.Cast<DataRow>().Select(row => Convert.ToString(row["name"], CultureInfo.InvariantCulture) ?? "")
                .Where(name => name.Length > 0).ToDictionary(name => name, StringComparer.OrdinalIgnoreCase);
            dynamic schema = connection.OpenSchema(20);
            var names = new List<string>();
            try
            {
                while (!(bool)schema.EOF)
                {
                    string name = Convert.ToString(schema.Fields.Item("TABLE_NAME").Value, CultureInfo.InvariantCulture) ?? "";
                    string type = Convert.ToString(schema.Fields.Item("TABLE_TYPE").Value, CultureInfo.InvariantCulture) ?? "";
                    if (name.Length > 0 && type.Equals("TABLE", StringComparison.OrdinalIgnoreCase)) names.Add(name);
                    schema.MoveNext();
                }
            }
            finally { Release(schema); }

            destination.BeginTransaction();
            transaction = true;
            destination.Execute("PRAGMA defer_foreign_keys=ON");
            foreach (string sourceTable in names)
            {
                if (!targets.TryGetValue(sourceTable, out string? targetTable)) continue;
                dynamic rows = connection.Execute($"SELECT * FROM [{sourceTable.Replace("]", "]]", StringComparison.Ordinal)}]");
                try
                {
                    int count = Convert.ToInt32(rows.Fields.Count, CultureInfo.InvariantCulture);
                    string[] sourceColumns = Enumerable.Range(0, count)
                        .Select(i => (string?)Convert.ToString(rows.Fields.Item(i).Name, CultureInfo.InvariantCulture) ?? "").ToArray();
                    Dictionary<string, string> targetColumns = destination.Query($"PRAGMA table_info(\"{targetTable.Replace("\"", "\"\"", StringComparison.Ordinal)}\")")
                        .Rows.Cast<DataRow>().Select(row => Convert.ToString(row["name"], CultureInfo.InvariantCulture) ?? "")
                        .ToDictionary(name => name, StringComparer.OrdinalIgnoreCase);
                    var common = sourceColumns.Where(targetColumns.ContainsKey)
                        .Select(source => (Source: source, Target: targetColumns[source])).ToArray();
                    if (common.Length == 0) continue;
                    string quotedTable = $"\"{targetTable.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
                    string columns = string.Join(",", common.Select(item => $"\"{item.Target.Replace("\"", "\"\"", StringComparison.Ordinal)}\""));
                    string placeholders = string.Join(",", common.Select(_ => "?"));
                    destination.Execute($"DELETE FROM {quotedTable}");
                    string insert = $"INSERT INTO {quotedTable} ({columns}) VALUES ({placeholders})";
                    while (!(bool)rows.EOF)
                    {
                        object?[] values = common.Select(item => Normalize(rows.Fields.Item(item.Source).Value)).ToArray();
                        destination.Execute(insert, values);
                        importedRecords++;
                        rows.MoveNext();
                    }
                    importedTables++;
                }
                finally { Release(rows); }
            }
            destination.Commit();
            transaction = false;
            return new AccessImportResult(importedTables, importedRecords);
        }
        catch
        {
            if (transaction) destination.Rollback();
            throw;
        }
        finally
        {
            try { connection.Close(); } catch { }
            Release(connectionObject);
        }
    }

    [SupportedOSPlatform("windows")]
    private static object OpenConnection(string path)
    {
        Type type = Type.GetTypeFromProgID("ADODB.Connection")
            ?? throw new InvalidOperationException("ADO är inte tillgängligt på den här datorn.");
        object instance = Activator.CreateInstance(type)
            ?? throw new InvalidOperationException("Kunde inte skapa en Access-databasanslutning.");
        dynamic connection = instance;
        var failures = new List<string>();
        foreach (string provider in new[] { "Microsoft.ACE.OLEDB.16.0", "Microsoft.ACE.OLEDB.12.0", "Microsoft.Jet.OLEDB.4.0" })
        {
            try { connection.Open($"Provider={provider};Data Source={path};Persist Security Info=False;"); return instance; }
            catch (Exception ex) { failures.Add($"{provider}: {ex.Message}"); try { connection.Close(); } catch { } }
        }
        Release(instance);
        throw new InvalidOperationException("Kunde inte öppna Access-databasen. Installera Microsoft Access Database Engine i samma arkitektur (32/64-bit) som programmet.\n\n" + string.Join("\n", failures));
    }

    private static object? Normalize(object? value) => value switch
    {
        null or DBNull => null,
        bool boolean => boolean ? 1 : 0,
        _ => value
    };

    [SupportedOSPlatform("windows")]
    private static void Release(object? value)
    {
        if (value != null && Marshal.IsComObject(value)) Marshal.FinalReleaseComObject(value);
    }
}
