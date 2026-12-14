using System.Data;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace WpfAppBokf.Data;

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
        string s = name.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(s.Length);
        foreach (char c in s)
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
            string name = Convert.ToString(row[0]) ?? "";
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
        return Identifiers.TryGetValue(Normalize(token), out string? actual) ? actual : token;
    }

    public static string Translate(string accessSql)
    {
        if (string.IsNullOrWhiteSpace(accessSql))
            return accessSql;

        string sql = accessSql.Trim().TrimEnd(';').Trim();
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
        string lastWord = "";
        for (int i = 0; i < sql.Length; i++)
        {
            char c = sql[i];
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
                string text = value.ToString();
                if (lastWord.Equals("LIKE", StringComparison.OrdinalIgnoreCase))
                    text = text.Replace('*', '%').Replace('?', '_');
                sb.Append('\'').Append(text.Replace("'", "''")).Append('\'');
                continue;
            }
            if (c == '\'')
            {
                // A normal SQL string literal in quoted input.
                int start = i;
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
                int end = sql.IndexOf(']', i);
                if (end > i)
                {
                    string token = sql.Substring(i + 1, end - i - 1);
                    string actual = LookupIdentifier(token);
                    sb.Append('"').Append(actual.Replace("\"", "\"\"")).Append('"');
                    i = end;
                    continue;
                }
            }
            if (c == '#')
            {
                int end = sql.IndexOf('#', i + 1);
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
                int start = i;
                while (i < sql.Length && (char.IsLetterOrDigit(sql[i]) || sql[i] == '_'))
                    i++;
                string word = sql.Substring(start, i - start);
                string actual = LookupIdentifier(word);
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
                string form = m.Groups["form"].Value;
                string field = m.Groups["field"].Success ? m.Groups["field"].Value : m.Groups["field2"].Value;
                object? value = resolve(form, field);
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
        string baseSql = Translate(sql).Trim().TrimEnd(';');
        string filtered = $"SELECT * FROM ({baseSql}) AS q WHERE {where}";
        args = new[] { value };
        return filtered;
    }
}
