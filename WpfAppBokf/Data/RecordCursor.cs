using System.ComponentModel;
using System.Data;
using System.Globalization;

namespace WpfAppBokf.Data;

public sealed class SavingEventArgs : EventArgs
{
    public SavingEventArgs(DataRowView row) => Row = row;
    public DataRowView Row { get; }
    public bool Cancel { get; set; }
}

/// <summary>
/// A record cursor that emulates the behaviour of an Access bound form:
/// one current row, navigation, add/delete and automatic save on record change.
/// </summary>
public sealed class RecordCursor : INotifyPropertyChanged
{
    private readonly string _baseSql;
    private readonly string? _table;
    private readonly string[] _keys;
    private readonly bool _readOnly;
    private int _position;

    public DataTable Table { get; private set; } = new();
    public DataView View { get; private set; } = new DataTable().DefaultView;

    public event EventHandler? CurrentChanged;
    public event EventHandler? ListChanged;
    public event EventHandler? Saved;
    public event EventHandler<SavingEventArgs>? Saving;
    public event PropertyChangedEventHandler? PropertyChanged;

    public string FilterSql { get; private set; } = "";
    public object?[] FilterArgs { get; private set; } = Array.Empty<object?>();

    public RecordCursor(string sql, string? table, string[]? keys, bool readOnly)
    {
        _baseSql = Sql.Translate(sql);
        _table = string.IsNullOrWhiteSpace(table) ? null : table;
        _keys = keys is { Length: > 0 } ? keys : (_table != null ? Db.KeyFields(_table) : Array.Empty<string>());
        _readOnly = readOnly || _table == null || !Db.IsTable(_table);
    }

    public bool IsReadOnly => _readOnly;
    public string? TableName => _table;
    public string[] KeyFields => _keys;
    public int Count => View.Count;
    public int Position => View.Count == 0 ? 0 : _position + 1;
    public bool IsNew => Current?.Row.RowState == DataRowState.Added;
    public bool HasChanges => Current is { } current && current.Row.RowState != DataRowState.Unchanged;
    public bool CurrentIsBlank => Current is { } current && IsBlank(current.Row);

    public DataRowView? Current
    {
        get
        {
            if (View.Count == 0)
                return null;
            if (_position < 0) _position = 0;
            if (_position >= View.Count) _position = View.Count - 1;
            return View[_position];
        }
    }

    public void Load(bool keepPosition = false)
    {
        var oldKey = keepPosition ? KeyOf(Current) : null;
        var sql = _baseSql;
        if (!string.IsNullOrWhiteSpace(FilterSql))
        {
            sql = $"SELECT * FROM ({sql}) AS q WHERE {FilterSql}";
        }
        else
        {
            sql = $"SELECT * FROM ({sql}) AS q";
        }
        Table = Db.Connection.Query(sql, FilterArgs);
        View = Table.DefaultView;
        _position = 0;
        if (oldKey != null)
        {
            for (var i = 0; i < View.Count; i++)
            {
                if (KeyEquals(KeyOf(View[i]), oldKey))
                {
                    _position = i;
                    break;
                }
            }
        }
        if (View.Count == 0 && !_readOnly)
        {
            View.AddNew();
            _position = 0;
        }
        ListChanged?.Invoke(this, EventArgs.Empty);
        RaiseCurrent();
    }

    public void Requery()
    {
        var key = KeyOf(Current);
        try
        {
            Commit();
        }
        catch
        {
            // ignore, requery reloads
        }
        var sql = _baseSql;
        if (!string.IsNullOrWhiteSpace(FilterSql))
            sql = $"SELECT * FROM ({sql}) AS q WHERE {FilterSql}";
        Table = Db.Connection.Query(sql, FilterArgs);
        View = Table.DefaultView;
        _position = 0;
        if (key != null)
        {
            for (var i = 0; i < View.Count; i++)
            {
                if (KeyEquals(KeyOf(View[i]), key))
                {
                    _position = i;
                    break;
                }
            }
        }
        ListChanged?.Invoke(this, EventArgs.Empty);
        RaiseCurrent();
    }

    public void ApplyFilter(string? where, object?[]? args = null)
    {
        var sql = where ?? "";
        var parameters = args ?? Array.Empty<object?>();
        if (FilterSql == sql && ArgsEqual(FilterArgs, parameters))
            return;
        FilterSql = sql;
        FilterArgs = parameters;
        Requery();
    }

    public bool MoveFirst() => MoveTo(0);
    public bool MoveLast() => MoveTo(View.Count - 1);
    public bool MovePrevious() => MoveTo(_position - 1);
    public bool MoveNext() => MoveTo(_position + 1);

    public bool MoveTo(int index)
    {
        if (View.Count == 0)
            return false;
        if (!Commit())
            return false;
        var target = Math.Clamp(index, 0, View.Count - 1);
        if (target == _position)
            return true;
        _position = target;
        RaiseCurrent();
        return true;
    }

    public void SetPositionFromRow(DataRowView? row)
    {
        if (row == null)
            return;

        int index = -1;

        for (int i = 0; i < View.Count; i++)
        {
            if (ReferenceEquals(View[i], row))
            {
                index = i;
                break;
            }
        }

        if (index >= 0 && index != _position)
        {
            // Access saves the previous record when the user moves to another one.
            if (!Commit())
                return;

            _position = index;
            RaiseCurrent();
        }
    }

    

    public DataRowView? AddNew()
    {
        if (_readOnly)
            return null;
        if (!Commit())
            return null;
        var rv = View.AddNew();
        _position = View.Count - 1;
        ListChanged?.Invoke(this, EventArgs.Empty);
        RaiseCurrent();
        return rv;
    }

    public bool DeleteCurrent()
    {
        if (_readOnly)
            return false;
        var rv = Current;
        if (rv == null)
            return false;
        var row = rv.Row;
        if (row.RowState != DataRowState.Added && _table != null)
        {
            var where = string.Join(" AND ", _keys.Select((k, i) => $"\"{k}\"=@p{i}"));
            var args = _keys.Select(k => row[k, DataRowVersion.Original]).ToArray();
            Db.Connection.Execute($"DELETE FROM \"{_table}\" WHERE {where}", args);
        }
        Table.Rows.Remove(row);
        if (_position >= View.Count)
            _position = Math.Max(0, View.Count - 1);
        ListChanged?.Invoke(this, EventArgs.Empty);
        RaiseCurrent();
        return true;
    }

    public bool Commit()
    {
        if (_readOnly)
            return true;
        var rv = Current;
        if (rv == null)
            return true;
        var row = rv.Row;
        if (row.RowState == DataRowState.Unchanged)
            return true;
        if (row.RowState == DataRowState.Deleted)
            return true;

        var args = new SavingEventArgs(rv);
        Saving?.Invoke(this, args);
        if (args.Cancel)
            return false;

        if (row.RowState == DataRowState.Added && IsBlank(row))
        {
            Table.Rows.Remove(row);
            if (_position >= View.Count)
                _position = Math.Max(0, View.Count - 1);
            ListChanged?.Invoke(this, EventArgs.Empty);
            RaiseCurrent();
            return true;
        }

        if (_table == null)
            return true;

        var columns = Table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
        if (row.RowState == DataRowState.Added)
        {
            var colSql = string.Join(",", columns.Select(c => $"\"{c}\""));
            var parSql = string.Join(",", columns.Select((_, i) => $"@p{i}"));
            var values = columns.Select(c => ToDbValue(row[c])).ToArray();
            Db.Connection.Execute($"INSERT INTO \"{_table}\" ({colSql}) VALUES ({parSql})", values);
            row.AcceptChanges();
        }
        else if (row.RowState == DataRowState.Modified)
        {
            if (_keys.Length == 0)
                return true;
            var setSql = string.Join(",", columns.Select((c, i) => $"\"{c}\"=@s{i}"));
            var whereSql = string.Join(" AND ", _keys.Select((k, i) => $"\"{k}\"=@k{i}"));
            var setValues = columns.Select(c => ToDbValue(row[c])).ToList();
            var keyValues = _keys.Select(k => ToDbValue(row[k, DataRowVersion.Original])).ToList();
            var all = setValues.Concat(keyValues).ToArray();
            Db.Connection.Execute($"UPDATE \"{_table}\" SET {setSql} WHERE {whereSql}", all);
            row.AcceptChanges();
        }
        Saved?.Invoke(this, EventArgs.Empty);
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasChanges)));
        return true;
    }

    private void RaiseCurrent()
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Current)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Position)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsNew)));
        CurrentChanged?.Invoke(this, EventArgs.Empty);
    }

    private static object? ToDbValue(object? value)
    {
        return value switch
        {
            null => null,
            DBNull => null,
            DateTime d => d.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            bool b => b ? 1 : 0,
            _ => value
        };
    }

    private static bool IsBlank(DataRow row)
    {
        foreach (DataColumn c in row.Table.Columns)
        {
            var v = row[c];
            if (v is null or DBNull)
                continue;
            if (v is string s && s.Length == 0)
                continue;
            if (v is long l && l == 0)
                continue;
            if (v is int i && i == 0)
                continue;
            return false;
        }
        return true;
    }

    private object? KeyOf(DataRowView? rv)
    {
        if (rv == null || _keys.Length == 0)
            return null;
        if (_keys.Length == 1)
            return rv[_keys[0]];
        return string.Join("|", _keys.Select(k => Convert.ToString(rv[k], CultureInfo.InvariantCulture)));
    }

    private static bool KeyEquals(object? a, object? b)
        => string.Equals(Convert.ToString(a, CultureInfo.InvariantCulture), Convert.ToString(b, CultureInfo.InvariantCulture), StringComparison.Ordinal);

    private static bool ArgsEqual(object?[] a, object?[] b)
    {
        if (a.Length != b.Length) return false;
        for (var i = 0; i < a.Length; i++)
            if (!Equals(a[i], b[i]))
                return false;
        return true;
    }

    public object? GetValue(string column)
    {
        var rv = Current;
        if (rv == null || !rv.DataView.Table.Columns.Contains(column))
            return null;
        var value = rv[column];
        return value is DBNull ? null : value;
    }

    public void SetValue(string column, object? value)
    {
        var rv = Current;
        if (rv == null || !rv.DataView.Table.Columns.Contains(column))
            return;
        rv[column] = value ?? DBNull.Value;
    }

    public long Long(string column) => GetValue(column) is { } v ? Convert.ToInt64(v, CultureInfo.InvariantCulture) : 0;
    public double Double(string column) => GetValue(column) is { } v ? Convert.ToDouble(v, CultureInfo.InvariantCulture) : 0;
    public string Text(string column) => Convert.ToString(GetValue(column), CultureInfo.InvariantCulture) ?? "";
}
