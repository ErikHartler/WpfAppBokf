using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;

namespace WpfAppBokf.Data;

/// <summary>SQLite adapter used by the shared Access form and record-cursor code.</summary>
public sealed class Sqlite : IDisposable
{
    private readonly SqliteConnection _connection;
    private static readonly Regex ParameterToken = new(@"[@:$][A-Za-z_][A-Za-z0-9_]*|\?", RegexOptions.Compiled);

    public string Path { get; }
    public long LastInsertRowId => Convert.ToInt64(Scalar("SELECT last_insert_rowid()") ?? 0L);

    public Sqlite(string path)
    {
        Path = path;
        _connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = path }.ToString());
        _connection.Open();
        using var command = _connection.CreateCommand();
        command.CommandText = "PRAGMA busy_timeout=5000";
        command.ExecuteNonQuery();
    }

    public int Execute(string sql, params object?[] args)
    {
        using var command = Prepare(sql, args);
        return command.ExecuteNonQuery();
    }

    public object? Scalar(string sql, params object?[] args)
    {
        using var command = Prepare(sql, args);
        object? value = command.ExecuteScalar();
        return value is DBNull ? null : value;
    }

    public DataTable Query(string sql, params object?[] args)
    {
        using var command = Prepare(sql, args);
        using var reader = command.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    public List<string> Columns(string sql)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader(CommandBehavior.SchemaOnly);
        return Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToList();
    }

    public void BeginTransaction() => Execute("BEGIN");
    public void Commit() => Execute("COMMIT");
    public void Rollback()
    {
        try { Execute("ROLLBACK"); } catch { /* no active transaction */ }
    }

    private SqliteCommand Prepare(string sql, object?[] args)
    {
        var command = _connection.CreateCommand();
        var indexes = new Dictionary<string, int>(StringComparer.Ordinal);
        int nextIndex = 0;
        string rewritten = ParameterToken.Replace(sql, match =>
        {
            string token = match.Value;
            if (token == "?")
                return "$p" + (nextIndex++).ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (!indexes.TryGetValue(token, out int index))
            {
                index = nextIndex++;
                indexes[token] = index;
            }
            return "$p" + index.ToString(System.Globalization.CultureInfo.InvariantCulture);
        });
        if (nextIndex != args.Length)
        {
            command.Dispose();
            throw new ArgumentException($"SQL has {nextIndex} parameters but {args.Length} values were supplied.");
        }

        command.CommandText = rewritten;
        for (int i = 0; i < args.Length; i++)
            command.Parameters.AddWithValue("$p" + i.ToString(System.Globalization.CultureInfo.InvariantCulture), args[i] ?? DBNull.Value);
        return command;
    }

    public void Dispose() => _connection.Dispose();
}
