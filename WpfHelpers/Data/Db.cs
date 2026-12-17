using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace WpfHelpers.Data;

/// <summary>Static entry point for the application database.</summary>
public static class Db
{
    public static Sqlite Connection { get; private set; } = null!;
    public static string DatabasePath { get; private set; } = "";
    public static Settings Setups { get; private set; } = new();

    /// <summary>The user the menu and personal settings belong to.</summary>
    public static string CurrentUser { get; set; } = "Admin";

    public static event EventHandler? DatabaseChanged;

    public static void Initialize(string path)
    {
        DatabasePath = path;
        Connection = new Sqlite(path);
        Sql.BuildIdentifiers();
        Setups = Settings.Load();
        DatabaseChanged?.Invoke(null, EventArgs.Empty);
    }

    public static void Reinitialize()
    {
        var old = Connection;
        Connection = new Sqlite(DatabasePath);
        Sql.BuildIdentifiers();
        Setups = Settings.Load();
        old?.Dispose();
        DatabaseChanged?.Invoke(null, EventArgs.Empty);
    }

    public static void RefreshSetups()
    {
        Setups = Settings.Load();
        DatabaseChanged?.Invoke(null, EventArgs.Empty);
    }

    public static int Execute(string sql, params object?[] args) => Connection.Execute(Sql.Translate(sql), args);
    public static object? Scalar(string sql, params object?[] args) => Connection.Scalar(Sql.Translate(sql), args);
    public static DataTable Query(string sql, params object?[] args) => Connection.Query(Sql.Translate(sql), args);

    public static long NextNumber(string table, string column, string? where = null, params object?[] args)
    {
        string sql = $"SELECT COALESCE(MAX(\"{column}\"),0)+1 FROM \"{table}\"";
        if (!string.IsNullOrWhiteSpace(where))
            sql += " WHERE " + where;
        object? value = Connection.Scalar(sql, args);
        return value is null or DBNull ? 1 : Convert.ToInt64(value, CultureInfo.InvariantCulture);
    }

    public static long Count(string table, string? where = null, params object?[] args)
    {
        string sql = $"SELECT COUNT(*) FROM \"{table}\"";
        if (!string.IsNullOrWhiteSpace(where))
            sql += " WHERE " + where;
        object? value = Connection.Scalar(sql, args);
        return value is null or DBNull ? 0 : Convert.ToInt64(value, CultureInfo.InvariantCulture);
    }

    public static double Sum(string table, string column, string? where = null, params object?[] args)
    {
        string sql = $"SELECT COALESCE(SUM(\"{column}\"),0) FROM \"{table}\"";
        if (!string.IsNullOrWhiteSpace(where))
            sql += " WHERE " + where;
        object? value = Connection.Scalar(sql, args);
        return value is null or DBNull ? 0 : Convert.ToDouble(value, CultureInfo.InvariantCulture);
    }

    public static object? Lookup(string column, string table, string? where = null, params object?[] args)
    {
        string sql = $"SELECT \"{column}\" FROM \"{table}\"";
        if (!string.IsNullOrWhiteSpace(where))
            sql += " WHERE " + where;
        sql += " LIMIT 1";
        object? value = Connection.Scalar(sql, args);
        return value is DBNull ? null : value;
    }

    public static bool IsTable(string name)
    {
        object? value = Connection.Scalar("SELECT type FROM sqlite_master WHERE name=@n COLLATE NOCASE LIMIT 1", name);
        return string.Equals(Convert.ToString(value), "table", StringComparison.OrdinalIgnoreCase);
    }

    public static string? TableOf(string sql)
    {
        // Joins and comma separated FROM lists cannot be written back as one table.
        if (Regex.IsMatch(sql, @"\bJOIN\b", RegexOptions.IgnoreCase))
            return null;
        var from = Regex.Match(sql, @"\bFROM\b(?<rest>.*?)(?:\bWHERE\b|\bORDER\s+BY\b|\bGROUP\s+BY\b|;|$)",
            RegexOptions.IgnoreCase | RegexOptions.Singleline);
        if (!from.Success)
            return null;
        string clause = from.Groups["rest"].Value;
        if (clause.Contains(','))
            return null;
        var m = Regex.Match(clause, @"^\s*\[?([A-Za-z0-9_]+)\]?", RegexOptions.IgnoreCase);
        return m.Success ? m.Groups[1].Value : null;
    }

    public static string[] KeyFields(string table)
    {
        var tableInfo = Connection.Query($"PRAGMA table_info(\"{table}\")");
        string[] keys = tableInfo.Rows.Cast<DataRow>()
            .Where(static r => Convert.ToInt64(r["pk"]) > 0)
            .OrderBy(static r => Convert.ToInt64(r["pk"]))
            .Select(static r => Convert.ToString(r["name"])!)
            .ToArray();
        return keys;
    }

    public static string[] Columns(string table)
    {
        var tableInfo = Connection.Query($"PRAGMA table_info(\"{table}\")");
        return [.. tableInfo.Rows.Cast<DataRow>().Select(static r => Convert.ToString(r["name"])!)];
    }
}
