#if WINDOWS
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;

namespace WpfHelpers.Data;

public sealed record AccessImportResult(int Tables, long Records);

/// <summary>Copies matching table data from an Access database into the app's SQLite database.</summary>
public static class AccessDatabaseImporter
{

    public static void ImportAccessDatabase(string sourcePath) //const string sourcePath = @"C:\erikAdm\bokföring\AB2026\AdminDBProd.mdb";
    {

        string destinationPath = Db.DatabasePath;
        var answer = MessageBox.Show(
            $"Importera poster från:\n{sourcePath}\n\ntill:\n{destinationPath}\n\n" +
            "Befintliga poster i tabeller som finns i båda databaserna ersätts. Vill du fortsätta?",
            "Importera från Access", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes)
            return;

        try
        {
            var sb = new System.Text.StringBuilder();
            AccessImportResult result = new AccessImportResult(0, 0);
            foreach (string table in new[] {
                "Konto",
                "Betalsatt",
                "Bokföringsar",
                "Enhet",
                "Personalfunktion",
                "Produkt",
                "Projekt",
                "Kostnadsbarare",
                "Landskod",
                "Momsperioder",
                "Kund",
                "Kontaktperson_Kund",
                "Leverantor",
                "Kontaktperson_Leverantor",
                "Leverantorfaktura",
                "LeverantorfakturaRad",
                "MallVerifikat",
                "MallTransaktioner",
                "Faktura",
                "FakturaRad",
                "Moms",
                "Rapport",
                "Meny",
                "Menyval",
                "Personal",
                "Menyval_Person",
                "Menyval_Pers_funkt",
                "Kontoutdrag",
                "MallTransaktioner",
                "MallVerifikat",
                "Transaktion",
                "Verifikation",


            })
            {
                result = Import(sourcePath, Db.Connection, table);
                sb.AppendLine("Importerade " + result.Records + " records from " + result.Tables + " tables for " + table);
            }


            Db.RefreshSetups();
            MessageBox.Show(
                $"Importen är klar. {sb}",
                "Importera från Access", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            AppHelper.Log(ex);
            MessageBox.Show(
                $"Importen misslyckades. Databasändringarna har återställts.\n\n{ex.Message}",
                "Importera från Access", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public static AccessImportResult Import(string accessPath, Sqlite destination,string tableName)
    {
        if (!File.Exists(accessPath))
            throw new FileNotFoundException("Access-databasen hittades inte.", accessPath);

        object connectionObject = OpenAccessConnection(accessPath);
        dynamic connection = connectionObject;
        bool transactionStarted = false;
        int importedTables = 0;
        long importedRecords = 0;
        var sbErrors = new System.Text.StringBuilder();
        try
        {
            Dictionary<string, string> targetTables = destination.Query(
                    "SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%'")
                .Rows.Cast<DataRow>()
                .Select(row => Convert.ToString(row["name"], CultureInfo.InvariantCulture) ?? "")
                .Where(name => name.Length > 0)
                .ToDictionary(name => name, StringComparer.OrdinalIgnoreCase);

            var accessTables = ReadAccessTables(connection);
            destination.BeginTransaction();
            transactionStarted = true;
            destination.Execute("PRAGMA defer_foreign_keys=ON");

                if (!targetTables.TryGetValue(tableName, out string? targetTable))
                {
                    destination.Rollback();
                    return new AccessImportResult(0, 0);
                }

            object rowsObject = ExecuteRecordset(connectionObject, $"SELECT * FROM {AccessIdentifier(tableName)}");
                dynamic rows = rowsObject;
                try
                {
                    var sourceColumns = ReadRecordsetColumns(rows);
                    var targetColumns = destination.Query(
                            $"PRAGMA table_info({SqliteIdentifier(targetTable)})")
                        .Rows.Cast<DataRow>()
                        .Select(row => Convert.ToString(row["name"], CultureInfo.InvariantCulture) ?? "")
                        .ToDictionary(name => name, StringComparer.OrdinalIgnoreCase);

                    var commonColumns = new List<(string Source, string Target)>();
                    foreach (string sourceColumn in sourceColumns)
                        if (targetColumns.TryGetValue(sourceColumn, out string? matchedTargetColumn)|| targetColumns.TryGetValue(sourceColumn.Replace("/", ""), out  matchedTargetColumn))
                            commonColumns.Add((sourceColumn, matchedTargetColumn));
                    if (commonColumns.Count == 0)
                    {
                        destination.Rollback();
                        return new AccessImportResult(0, 0);
                    }

                destination.Execute($"DELETE FROM {SqliteIdentifier(targetTable)}");
                    string columnsSql = string.Join(",", commonColumns.Select(c => SqliteIdentifier(c.Target))).Replace("/", "");
                    string parametersSql = string.Join(",", commonColumns.Select(_ => "?"));
                    string insertSql = $"INSERT INTO {SqliteIdentifier(targetTable)} ({columnsSql}) VALUES ({parametersSql})";

                    while (!(bool)rows.EOF)
                    {
                        object?[] values = new object?[commonColumns.Count];
                        for (int i = 0; i < commonColumns.Count; i++)
                            values[i] = ReadFieldValue(rows, commonColumns[i].Source); try
                    {
                        destination.Execute(insertSql, values);
                    }catch(Exception ex) 
                    {
                        sbErrors.AppendLine($"{ex}"); 
                    }
                        importedRecords++;
                        rows.MoveNext();
                    }
                    importedTables++;
                }
                finally
                {
                    CloseComObject(rows);
                }

            destination.Commit();
            transactionStarted = false;
            return new AccessImportResult(importedTables, importedRecords);
        }
        catch
        {
            if (transactionStarted)
            {
                destination.Rollback();
            }
            throw;
        }
        finally
        {
            try { connection.Close(); } catch { /* connection may not have opened */ }
            CloseComObject(connectionObject);
        }
    }

    public static AccessImportResult Import(string accessPath, Sqlite destination)
    {
        if (!File.Exists(accessPath))
            throw new FileNotFoundException("Access-databasen hittades inte.", accessPath);

        object connectionObject = OpenAccessConnection(accessPath);
        dynamic connection = connectionObject;
        bool transactionStarted = false;
        int importedTables = 0;
        long importedRecords = 0;

        try
        {
            Dictionary<string, string> targetTables = destination.Query(
                    "SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%'")
                .Rows.Cast<DataRow>()
                .Select(row => Convert.ToString(row["name"], CultureInfo.InvariantCulture) ?? "")
                .Where(name => name.Length > 0)
                .ToDictionary(name => name, StringComparer.OrdinalIgnoreCase);

            var accessTables = ReadAccessTables(connection);
            destination.BeginTransaction();
            transactionStarted = true;
            destination.Execute("PRAGMA defer_foreign_keys=ON");

            foreach (string accessTable in accessTables)
            {
                if (!targetTables.TryGetValue(accessTable, out string? targetTable))
                    continue;

                object rowsObject = ExecuteRecordset(connectionObject, $"SELECT * FROM {AccessIdentifier(accessTable)}");
                dynamic rows = rowsObject;
                try
                {
                    var sourceColumns = ReadRecordsetColumns(rows);
                    var targetColumns = destination.Query(
                            $"PRAGMA table_info({SqliteIdentifier(targetTable)})")
                        .Rows.Cast<DataRow>()
                        .Select(row => Convert.ToString(row["name"], CultureInfo.InvariantCulture) ?? "")
                        .ToDictionary(name => name, StringComparer.OrdinalIgnoreCase);

                    var commonColumns = new List<(string Source, string Target)>();
                    foreach (string sourceColumn in sourceColumns)
                        if (targetColumns.TryGetValue(sourceColumn, out string? matchedTargetColumn))
                            commonColumns.Add((sourceColumn, matchedTargetColumn));
                    if (commonColumns.Count == 0)
                        continue;

                    destination.Execute($"DELETE FROM {SqliteIdentifier(targetTable)}");
                    string columnsSql = string.Join(",", commonColumns.Select(c => SqliteIdentifier(c.Target)));
                    string parametersSql = string.Join(",", commonColumns.Select(_ => "?"));
                    string insertSql = $"INSERT INTO {SqliteIdentifier(targetTable)} ({columnsSql}) VALUES ({parametersSql})";

                    while (!(bool)rows.EOF)
                    {
                        object?[] values = new object?[commonColumns.Count];
                        for (int i = 0; i < commonColumns.Count; i++)
                            values[i] = ReadFieldValue(rows, commonColumns[i].Source);
                        destination.Execute(insertSql, values);
                        importedRecords++;
                        rows.MoveNext();
                    }
                    importedTables++;
                }
                finally
                {
                    CloseComObject(rows);
                }
            }

            destination.Commit();
            transactionStarted = false;
            return new AccessImportResult(importedTables, importedRecords);
        }
        catch
        {
            if (transactionStarted)
                destination.Rollback();
            throw;
        }
        finally
        {
            try { connection.Close(); } catch { /* connection may not have opened */ }
            CloseComObject(connectionObject);
        }
    }

    private static object ExecuteRecordset(object connectionObject, string sql)
    {
        dynamic connection = connectionObject;
        return connection.Execute(sql);
    }

    private static object OpenAccessConnection(string accessPath)
    {
        Type? connectionType = Type.GetTypeFromProgID("ADODB.Connection");
        if (connectionType == null)
            throw new InvalidOperationException("ADO är inte tillgängligt på den här datorn.");

        object connectionObject = Activator.CreateInstance(connectionType)
            ?? throw new InvalidOperationException("Kunde inte skapa en Access-databasanslutning.");
        dynamic connection = connectionObject;
        var failures = new List<string>();

        foreach (string provider in new[]
                 {
                     "Microsoft.ACE.OLEDB.16.0",
                     "Microsoft.ACE.OLEDB.12.0",
                     "Microsoft.Jet.OLEDB.4.0"
                 })
        {
            try
            {
                connection.Open($"Provider={provider};Data Source={accessPath};Persist Security Info=False;");
                return connectionObject;
            }
            catch (Exception ex)
            {
                failures.Add($"{provider}: {ex.Message}");
                try { connection.Close(); } catch { /* provider was not opened */ }
            }
        }

        CloseComObject(connectionObject);
        throw new InvalidOperationException(
            "Kunde inte öppna Access-databasen. Installera Microsoft Access Database Engine i samma " +
            "arkitektur (32/64-bit) som programmet.\n\n" + string.Join("\n", failures));
    }

    private static List<string> ReadAccessTables(dynamic connection)
    {
        dynamic schema = connection.OpenSchema(20); // adSchemaTables
        var tables = new List<string>();
        try
        {
            while (!(bool)schema.EOF)
            {
                string name = Convert.ToString(schema.Fields.Item("TABLE_NAME").Value, CultureInfo.InvariantCulture) ?? "";
                string type = Convert.ToString(schema.Fields.Item("TABLE_TYPE").Value, CultureInfo.InvariantCulture) ?? "";
                if (name.Length > 0 && string.Equals(type, "TABLE", StringComparison.OrdinalIgnoreCase))
                    tables.Add(name);
                schema.MoveNext();
            }
        }
        finally
        {
            CloseComObject(schema);
        }
        return tables;
    }

    private static List<string> ReadRecordsetColumns(dynamic recordset)
    {
        var columns = new List<string>();
        int count = Convert.ToInt32(recordset.Fields.Count, CultureInfo.InvariantCulture);
        for (int i = 0; i < count; i++)
            columns.Add(Convert.ToString(recordset.Fields.Item(i).Name, CultureInfo.InvariantCulture) ?? "");
        return columns;
    }

    private static object? ReadFieldValue(dynamic recordset, string name)
    {
        object? value = recordset.Fields.Item(name).Value;
        if (value is null or DBNull)
            return null;
        if (value is DateTime dateTime)
            return dateTime;
        if (value is bool boolean)
            return boolean;
        if (value is byte[] bytes)
            return bytes;
        if (value is IConvertible)
            return value;
        return Convert.ToString(value, CultureInfo.InvariantCulture);
    }

    private static string AccessIdentifier(string name) => $"[{name.Replace("]", "]]", StringComparison.Ordinal)}]";
    private static string SqliteIdentifier(string name) => $"\"{name.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";

    private static void CloseComObject(object? value)
    {
        if (value != null && Marshal.IsComObject(value))
            Marshal.FinalReleaseComObject(value);
    }
}
#endif