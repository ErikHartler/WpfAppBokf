using System.ComponentModel;
using System.Data;
using System.Globalization;

namespace WpfHelpers.Data;

/// <summary>
/// A record cursor that emulates the behaviour of an Access bound form:
/// one current row, navigation, add/delete and explicit save.
/// </summary>
public sealed class RecordCursor : INotifyPropertyChanged
{
    private readonly string _baseSql;
    private readonly string? _table;
    private readonly string[] _keys;
    private readonly bool _readOnly;
    private readonly bool _allowAdditions;
    private int _position;

    public DataTable Table { get; private set; } = new();
    public DataView View { get; private set; } = new DataTable().DefaultView;

    public event EventHandler? CurrentChanged;
    public event EventHandler? ListChanged;
    public event EventHandler? Saved;
    public event EventHandler<SavingEventArgs>? Saving;
    public event PropertyChangedEventHandler? PropertyChanged;

    public string FilterSql { get; private set; } = "";
    public object?[] FilterArgs { get; private set; } = [];

    public RecordCursor(string sql, string? table, string[]? keys, bool readOnly, bool allowAdditions = true)
    {
        _baseSql = Sql.Translate(sql);
        _table = string.IsNullOrWhiteSpace(table) ? null : table;
        _keys = keys is { Length: > 0 } ? keys : (_table != null ? Db.KeyFields(_table) : []);
        _readOnly = readOnly || _table == null || !Db.IsTable(_table);
        _allowAdditions = allowAdditions;
    }

    public bool IsReadOnly => _readOnly;
    public string? TableName => _table;
    public string[] KeyFields => _keys;
    public int Count => View.Count;
    public int Position => View.Count == 0 ? 0 : _position + 1;
    public bool IsNew => Current?.Row.RowState == DataRowState.Added;
    public bool HasChanges => View.Cast<DataRowView>().Any(row =>
        row.IsEdit || row.Row.RowState is DataRowState.Added or DataRowState.Modified);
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
        object? oldKey = keepPosition ? KeyOf(Current) : null;
        string sql = _baseSql;
        if (!string.IsNullOrWhiteSpace(FilterSql))
        {
            sql = $"SELECT * FROM ({sql}) AS q WHERE {FilterSql}";
        }
        else
        {
            sql = $"SELECT * FROM ({sql}) AS q";
        }
        Table = Db.Connection.Query(sql, FilterArgs);
        Table.AcceptChanges();
        View = Table.DefaultView;
        View.ListChanged += OnViewListChanged;
        _position = 0;
        if (oldKey != null)
        {
            for (int i = 0; i < View.Count; i++)
            {
                if (KeyEquals(KeyOf(View[i]), oldKey))
                {
                    _position = i;
                    break;
                }
            }
        }
        if (View.Count == 0 && !_readOnly && _allowAdditions)
        {
            View.AddNew();
            _position = 0;
        }
        ListChanged?.Invoke(this, EventArgs.Empty);
        RaiseCurrent();
    }

    public void Requery()
    {
        object? key = KeyOf(Current);
        string sql = _baseSql;
        if (!string.IsNullOrWhiteSpace(FilterSql))
            sql = $"SELECT * FROM ({sql}) AS q WHERE {FilterSql}";
        Table = Db.Connection.Query(sql, FilterArgs);
        Table.AcceptChanges();
        View = Table.DefaultView;
        View.ListChanged += OnViewListChanged;
        _position = 0;
        if (key != null)
        {
            for (int i = 0; i < View.Count; i++)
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
        string sql = where ?? "";
        object?[] parameters = args ?? [];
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
        int target = Math.Clamp(index, 0, View.Count - 1);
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
            _position = index;
            RaiseCurrent();
        }
    }

    

    public DataRowView? AddNew()
    {
        if (_readOnly || !_allowAdditions)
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
            string where = string.Join(" AND ", _keys.Select((k, i) => $"\"{k}\"=@p{i}"));
            object[] args = _keys.Select(k => row[k, DataRowVersion.Original]).ToArray();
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
        foreach (var viewRow in View.Cast<DataRowView>().Where(viewRow => viewRow.IsEdit).ToArray())
            viewRow.EndEdit();

        foreach (var viewRow in View.Cast<DataRowView>().ToArray())
        {
            var row = viewRow.Row;
            if (row.RowState is not (DataRowState.Added or DataRowState.Modified))
                continue;

            var args = new SavingEventArgs(viewRow);
            Saving?.Invoke(this, args);
            if (args.Cancel)
                return false;

            if (row.RowState == DataRowState.Added && IsBlank(row))
            {
                Table.Rows.Remove(row);
                continue;
            }
            if (_table == null)
                continue;

            string[] columns = Table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
            if (row.RowState == DataRowState.Added)
            {
                string colSql = string.Join(",", columns.Select(c => $"\"{c}\""));
                string parSql = string.Join(",", columns.Select((_, i) => $"@p{i}"));
                object?[] values = columns.Select(c => ToDbValue(row[c])).ToArray();
                Db.Connection.Execute($"INSERT INTO \"{_table}\" ({colSql}) VALUES ({parSql})", values);
                row.AcceptChanges();
            }
            else
            {
                if (_keys.Length == 0)
                    return true;
                string setSql = string.Join(",", columns.Select((c, i) => $"\"{c}\"=@s{i}"));
                string whereSql = string.Join(" AND ", _keys.Select((k, i) => $"\"{k}\"=@k{i}"));
                var setValues = columns.Select(c => ToDbValue(row[c])).ToList();
                var keyValues = _keys.Select(k => ToDbValue(row[k, DataRowVersion.Original])).ToList();
                object?[] all = setValues.Concat(keyValues).ToArray();
                Db.Connection.Execute($"UPDATE \"{_table}\" SET {setSql} WHERE {whereSql}", all);
                row.AcceptChanges();
            }
        }
        if (_position >= View.Count)
            _position = Math.Max(0, View.Count - 1);
        ListChanged?.Invoke(this, EventArgs.Empty);
        RaiseCurrent();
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

    private void OnViewListChanged(object? sender, ListChangedEventArgs e)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasChanges)));
        ListChanged?.Invoke(this, EventArgs.Empty);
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
            object? v = row[c];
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
        for (int i = 0; i < a.Length; i++)
            if (!Equals(a[i], b[i]))
                return false;
        return true;
    }

    public object? GetValue(string column)
    {
        var rv = Current;
        if (rv == null || !rv.DataView.Table!.Columns.Contains(column))
            return null;
        object value = rv[column];
        return value is DBNull ? null : value;
    }

    public void SetValue(string column, object? value)
    {
        var rv = Current;
        if (rv == null || !rv.DataView.Table!.Columns.Contains(column))
            return;
        rv[column] = value ?? DBNull.Value;
    }

    public long Long(string column) => GetValue(column) is { } v ? Convert.ToInt64(v, CultureInfo.InvariantCulture) : 0;
    public double Double(string column) => GetValue(column) is { } v ? Convert.ToDouble(v, CultureInfo.InvariantCulture) : 0;
    public string Text(string column) => Convert.ToString(GetValue(column), CultureInfo.InvariantCulture) ?? "";
}
