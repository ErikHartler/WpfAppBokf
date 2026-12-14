using System.Data;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace WpfAppBokf.Data;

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
        var sql = $"SELECT COALESCE(MAX(\"{column}\"),0)+1 FROM \"{table}\"";
        if (!string.IsNullOrWhiteSpace(where))
            sql += " WHERE " + where;
        var value = Connection.Scalar(sql, args);
        return value is null or DBNull ? 1 : Convert.ToInt64(value, CultureInfo.InvariantCulture);
    }

    public static long Count(string table, string? where = null, params object?[] args)
    {
        var sql = $"SELECT COUNT(*) FROM \"{table}\"";
        if (!string.IsNullOrWhiteSpace(where))
            sql += " WHERE " + where;
        var value = Connection.Scalar(sql, args);
        return value is null or DBNull ? 0 : Convert.ToInt64(value, CultureInfo.InvariantCulture);
    }

    public static double Sum(string table, string column, string? where = null, params object?[] args)
    {
        var sql = $"SELECT COALESCE(SUM(\"{column}\"),0) FROM \"{table}\"";
        if (!string.IsNullOrWhiteSpace(where))
            sql += " WHERE " + where;
        var value = Connection.Scalar(sql, args);
        return value is null or DBNull ? 0 : Convert.ToDouble(value, CultureInfo.InvariantCulture);
    }

    public static object? Lookup(string column, string table, string? where = null, params object?[] args)
    {
        var sql = $"SELECT \"{column}\" FROM \"{table}\"";
        if (!string.IsNullOrWhiteSpace(where))
            sql += " WHERE " + where;
        sql += " LIMIT 1";
        var value = Connection.Scalar(sql, args);
        return value is DBNull ? null : value;
    }

    public static bool IsTable(string name)
    {
        var value = Connection.Scalar("SELECT type FROM sqlite_master WHERE name=@n COLLATE NOCASE LIMIT 1", name);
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
        var clause = from.Groups["rest"].Value;
        if (clause.Contains(','))
            return null;
        var m = Regex.Match(clause, @"^\s*\[?([A-Za-z0-9_]+)\]?", RegexOptions.IgnoreCase);
        return m.Success ? m.Groups[1].Value : null;
    }

    public static string[] KeyFields(string table)
    {
        var tableInfo = Connection.Query($"PRAGMA table_info(\"{table}\")");
        var keys = tableInfo.Rows.Cast<DataRow>()
            .Where(r => Convert.ToInt64(r["pk"]) > 0)
            .OrderBy(r => Convert.ToInt64(r["pk"]))
            .Select(r => Convert.ToString(r["name"])!)
            .ToArray();
        return keys;
    }

    public static string[] Columns(string table)
    {
        var tableInfo = Connection.Query($"PRAGMA table_info(\"{table}\")");
        return tableInfo.Rows.Cast<DataRow>().Select(r => Convert.ToString(r["name"])!).ToArray();
    }
}

public sealed class Settings
{
    public DateTime From { get; init; }
    public DateTime To { get; init; }
    public string Company { get; init; } = "";
    public string OrgNumber { get; init; } = "";
    public string KontoIngMoms { get; init; } = "";
    public string KontoUtgMoms { get; init; } = "";
    public string KontoMomsAvstamning { get; init; } = "";
    public string KontoIntakterFrom { get; init; } = "";
    public string KontoIntakterTom { get; init; } = "";
    public string KontoIntakterKund { get; init; } = "";
    public string KontoFordranFrom { get; init; } = "";
    public string KontoFordranTom { get; init; } = "";
    public string KontoFordranKund { get; init; } = "";

    public string Title => $"Administration för {Company} bokf år {From:yyyy} - {To:yyyy}";

    public static Settings Load()
    {
        var t = Db.Connection.Query("SELECT * FROM Installningar LIMIT 1");
        if (t.Rows.Count == 0)
            return new Settings();
        var r = t.Rows[0];
        return new Settings
        {
            From = ParseDate(r["BokforingsarFrom"]),
            To = ParseDate(r["BokforingsarTom"]),
            Company = Text(r["Bolagsnamn"]),
            OrgNumber = Text(r["Organisationsnr"]),
            KontoIngMoms = Text(r["KontoIngMoms"]),
            KontoUtgMoms = Text(r["KontoUtgMoms"]),
            KontoMomsAvstamning = Text(r["KontoMomsAvstamning"]),
            KontoIntakterFrom = Text(r["KontoIntakterFrom"]),
            KontoIntakterTom = Text(r["KontoIntakterTom"]),
            KontoIntakterKund = Text(r["KontoIntakterKund"]),
            KontoFordranFrom = Text(r["KontoFordranFrom"]),
            KontoFordranTom = Text(r["KontoFordranTom"]),
            KontoFordranKund = Text(r["KontoFordranKund"]),
        };
    }

    private static string Text(object value) => value is null or DBNull ? "" : Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";

    private static DateTime ParseDate(object value)
    {
        var s = Text(value);
        return DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : DateTime.MinValue;
    }
}

/// <summary>Translates the Access SQL dialect used by the old application to SQLite.</summary>
public static class Sql
{
    /// <summary>
    /// Maps normalised Access identifiers (accent, case and space insensitive) to the
    /// real SQLite identifier. The migration removed spaces and diacritics from
    /// table and column names, e.g. "Kostnadsbärare" -> "Kostnadsbarare".
    /// </summary>
    public static readonly Dictionary<string, string> Identifiers = new(StringComparer.Ordinal);

    public static string Normalize(string name)
    {
        var s = name.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(s.Length);
        foreach (var c in s)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                continue;
            if (char.IsLetterOrDigit(c))
                sb.Append(char.ToLowerInvariant(c));
        }
        return sb.ToString();
    }

    public static void BuildIdentifiers()
    {
        Identifiers.Clear();
        var objects = Db.Connection.Query(
            "SELECT name FROM sqlite_master WHERE type IN ('table','view') ORDER BY type DESC, name");
        foreach (DataRow row in objects.Rows)
        {
            var name = Convert.ToString(row[0]) ?? "";
            if (name.StartsWith("sqlite_"))
                continue;
            Identifiers.TryAdd(Normalize(name), name);
            var info = Db.Connection.Query($"PRAGMA table_info(\"{name.Replace("\"", "\"\"")}\")");
            foreach (DataRow column in info.Rows)
                Identifiers.TryAdd(Normalize(Convert.ToString(column["name"]) ?? ""), Convert.ToString(column["name"]) ?? "");
        }
    }

    private static string LookupIdentifier(string token)
    {
        if (string.IsNullOrEmpty(token))
            return token;
        return Identifiers.TryGetValue(Normalize(token), out var actual) ? actual : token;
    }

    public static string Translate(string accessSql)
    {
        if (string.IsNullOrWhiteSpace(accessSql))
            return accessSql;

        var sql = accessSql.Trim().TrimEnd(';').Trim();
        sql = Regex.Replace(sql, @"\bSELECT\s+DISTINCTROW\b", "SELECT DISTINCT", RegexOptions.IgnoreCase);
        sql = Regex.Replace(sql, @"\bIIf\s*\(", "iif(", RegexOptions.IgnoreCase);
        sql = Regex.Replace(sql, @"\bNz\s*\(", "ifnull(", RegexOptions.IgnoreCase);
        sql = Regex.Replace(sql, @"\bNow\s*\(\s*\)", "datetime('now','localtime')", RegexOptions.IgnoreCase);
        sql = Regex.Replace(sql, @"\bDate\s*\(\s*\)", "date('now','localtime')", RegexOptions.IgnoreCase);
        sql = Regex.Replace(sql, @"\bCurrentUser\s*\(\s*\)",
            "'" + Db.CurrentUser.Replace("'", "''") + "'", RegexOptions.IgnoreCase);
        sql = Regex.Replace(sql, @"\bTrue\b", "1", RegexOptions.IgnoreCase);
        sql = Regex.Replace(sql, @"\bFalse\b", "0", RegexOptions.IgnoreCase);
        // "SELECT T.*, * FROM T" is invalid in SQLite (duplicate columns).
        sql = Regex.Replace(sql, @"SELECT\s+(?<t>[A-Za-z0-9_]+)\.\*,\s*\*\s+FROM\s+\k<t>\b",
            "SELECT * FROM ${t}", RegexOptions.IgnoreCase);

        var sb = new StringBuilder(sql.Length + 16);
        var lastWord = "";
        for (var i = 0; i < sql.Length; i++)
        {
            var c = sql[i];
            if (c == '"')
            {
                // Access uses double quotes for string literals, while SQLite would
                // treat them as identifiers.
                var value = new StringBuilder();
                i++;
                while (i < sql.Length)
                {
                    if (sql[i] == '"')
                    {
                        if (i + 1 < sql.Length && sql[i + 1] == '"')
                        {
                            value.Append('"');
                            i += 2;
                            continue;
                        }
                        break;
                    }
                    value.Append(sql[i]);
                    i++;
                }
                var text = value.ToString();
                if (lastWord.Equals("LIKE", StringComparison.OrdinalIgnoreCase))
                    text = text.Replace('*', '%').Replace('?', '_');
                sb.Append('\'').Append(text.Replace("'", "''")).Append('\'');
                continue;
            }
            if (c == '\'')
            {
                // A normal SQL string literal in quoted input.
                var start = i;
                i++;
                while (i < sql.Length)
                {
                    if (sql[i] == '\'' && i + 1 < sql.Length && sql[i + 1] == '\'')
                    {
                        i += 2;
                        continue;
                    }
                    if (sql[i] == '\'')
                        break;
                    i++;
                }
                sb.Append(sql, start, Math.Min(i + 1, sql.Length) - start);
                continue;
            }
            if (c == '[')
            {
                var end = sql.IndexOf(']', i);
                if (end > i)
                {
                    var token = sql.Substring(i + 1, end - i - 1);
                    var actual = LookupIdentifier(token);
                    sb.Append('"').Append(actual.Replace("\"", "\"\"")).Append('"');
                    i = end;
                    continue;
                }
            }
            if (c == '#')
            {
                var end = sql.IndexOf('#', i + 1);
                if (end > i)
                {
                    sb.Append('\'').Append(sql, i + 1, end - i - 1).Append('\'');
                    i = end;
                    continue;
                }
            }
            if (c == '&')
            {
                sb.Append("||");
                continue;
            }
            if (char.IsLetter(c) || c == '_')
            {
                var start = i;
                while (i < sql.Length && (char.IsLetterOrDigit(sql[i]) || sql[i] == '_'))
                    i++;
                var word = sql.Substring(start, i - start);
                var actual = LookupIdentifier(word);
                if (!string.Equals(actual, word, StringComparison.Ordinal))
                    sb.Append('"').Append(actual.Replace("\"", "\"\"")).Append('"');
                else
                    sb.Append(word);
                lastWord = word;
                i--;
                continue;
            }
            if (!char.IsWhiteSpace(c))
                lastWord = "";
            sb.Append(c);
        }
        return sb.ToString();
    }

    /// <summary>Replaces Access form references (Forms!form!field) by their current values.</summary>
    public static string ResolveFormReferences(string sql, Func<string, string, object?> resolve)
    {
        return Regex.Replace(sql,
            @"forms!\s*(?<form>[^!\s]+)\s*!\s*(?:\[(?<field>[^\]]+)\]|(?<field2>[A-Za-z0-9_]+))",
            m =>
            {
                var form = m.Groups["form"].Value;
                var field = m.Groups["field"].Success ? m.Groups["field"].Value : m.Groups["field2"].Value;
                var value = resolve(form, field);
                return Literal(value);
            },
            RegexOptions.IgnoreCase);
    }

    public static string Literal(object? value)
    {
        if (value is null or DBNull)
            return "NULL";
        return value switch
        {
            string s => "'" + s.Replace("'", "''") + "'",
            DateTime d => "'" + d.ToString("yyyy-MM-dd HH:mm:ss") + "'",
            bool b => b ? "1" : "0",
            _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "NULL"
        };
    }

    /// <summary>Adds a WHERE clause to an SQL statement, avoiding Access' DISTINCTROW and trailing semicolon.</summary>
    public static string AddWhere(string sql, string where, string parameterName, object? value, out object?[] args)
    {
        var baseSql = Translate(sql).Trim().TrimEnd(';');
        var filtered = $"SELECT * FROM ({baseSql}) AS q WHERE {where}";
        args = new[] { value };
        return filtered;
    }
}
