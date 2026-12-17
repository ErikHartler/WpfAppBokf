using System.Collections;
using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using WpfHelpers.Data;
using WpfHelpers.Views;

namespace WpfHelpers.Controls;

/// <summary>
/// Lookup combo box equivalent to an Access combo box. Loads its items from
/// the Access RowSource SQL (translated to SQLite) and keeps the bound field
/// in sync through SelectedValue.
/// </summary>
public sealed class DbComboBox : ComboBox
{
    public static readonly DependencyProperty QueryProperty = DependencyProperty.Register(
        nameof(Query), typeof(string), typeof(DbComboBox), new PropertyMetadata(""));

    public static readonly DependencyProperty ValueListProperty = DependencyProperty.Register(
        nameof(ValueList), typeof(string), typeof(DbComboBox), new PropertyMetadata(""));

    public static readonly DependencyProperty ValueMemberProperty = DependencyProperty.Register(
        nameof(ValueMember), typeof(string), typeof(DbComboBox), new PropertyMetadata(""));

    public static readonly DependencyProperty DisplayMemberProperty = DependencyProperty.Register(
        nameof(DisplayMember), typeof(string), typeof(DbComboBox), new PropertyMetadata(""));

    public static readonly DependencyProperty BoundFieldProperty = DependencyProperty.Register(
        nameof(BoundField), typeof(string), typeof(DbComboBox), new PropertyMetadata(""));

    private string? _cacheSql;
    private DataTable? _cacheTable;
    private string? _cacheDisplayMember;
    private bool _updating;

    public string Query
    {
        get => (string)GetValue(QueryProperty);
        set => SetValue(QueryProperty, value);
    }

    public string ValueList
    {
        get => (string)GetValue(ValueListProperty);
        set => SetValue(ValueListProperty, value);
    }

    public string ValueMember
    {
        get => (string)GetValue(ValueMemberProperty);
        set => SetValue(ValueMemberProperty, value);
    }

    public string DisplayMember
    {
        get => (string)GetValue(DisplayMemberProperty);
        set => SetValue(DisplayMemberProperty, value);
    }

    public string BoundField
    {
        get => (string)GetValue(BoundFieldProperty);
        set => SetValue(BoundFieldProperty, value);
    }
    private readonly ControlModel _formModel;

  
    public DbComboBox(ControlModel formModel)
    {
        _formModel= formModel;
        IsTextSearchEnabled = true;
        Loaded += (_, _) => { if (!_updating) RefreshItems(); };
        DataContextChanged += (_, _) => RefreshItems();
        SelectionChanged += (_, _) => WriteBack();
    }

    public void RefreshItems( bool force = false)
    {
        var row = DataContext as DataRowView;
        string? field = ResolveField(row);
        object? current = field != null && row != null ? DbValue(row[field]) : null;

        _updating = true;
        try
        {
            if (!string.IsNullOrWhiteSpace(ValueList))
            {
                DisplayMemberPath = "";
                SelectedValuePath = "";
                string[] items = ValueList.Split(';')
                    .Select(s => s.Trim().Trim('"'))
                    .Where(s => s.Length > 0)
                    .ToArray();
                ItemsSource = items;
                SelectedItem = items.FirstOrDefault(s =>
                    string.Equals(s, Convert.ToString(current, CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase));
                return;
            }

            if (string.IsNullOrWhiteSpace(Query))
                return;

            string sql = Sql.Translate(Sql.ResolveFormReferences(Query, AccessApp.ResolveField));
            if (force || _cacheSql != sql)
            {
                _cacheTable = Db.Connection.Query(sql);
                _cacheSql = sql;
                _cacheDisplayMember = null;
            }
            var table = _cacheTable;
            if (table == null || table.Columns.Count == 0)
                return;

            int boundColumn = Math.Max(_formModel.BoundColumn,1);

            ValueMember = table.Columns[
                Math.Min(boundColumn - 1, table.Columns.Count - 1)
            ].ColumnName;

            SelectedValuePath = ValueMember;
            DisplayMemberPath = string.IsNullOrWhiteSpace(DisplayMember) || !table.Columns.Contains(DisplayMember)
                ? (_cacheDisplayMember ??= AddCombinedDisplayColumn(table))
                : DisplayMember;
            ItemsSource = table.DefaultView;

            if (current is not null and not DBNull)
            {
                SelectByValue(current);
            }
            else
            {
                SelectedItem = null;
            }
        }
        catch (Exception ex)
        {
            AppHelper.Log(ex);
        }
        finally
        {
            _updating = false;
        }
    }
    

    private static string AddCombinedDisplayColumn(DataTable table)
    {
        const string prefix = "__DbComboDisplayText";
        string columnName = prefix;
        for (int suffix = 2; table.Columns.Contains(columnName); suffix++)
            columnName = prefix + suffix.ToString(CultureInfo.InvariantCulture);

        table.Columns.Add(columnName, typeof(string));
        foreach (DataRow row in table.Rows)
        {
            row[columnName] = string.Join(" - ", table.Columns.Cast<DataColumn>()
                .Where(column => column.ColumnName != columnName)
                .Select(column => row[column] is DBNull
                    ? ""
                    : Convert.ToString(row[column], CultureInfo.CurrentCulture)?.Trim() ?? "")
                .Where(value => value.Length > 0));
        }
        return columnName;
    }

    public string ColumnWidths { get; set; } = "";

    private string? ResolveField(DataRowView? row)
    {
        if (row == null || string.IsNullOrWhiteSpace(BoundField))
            return null;
        string wanted = FormViewBase.Normalize(BoundField);
        foreach (DataColumn c in row.DataView.Table!.Columns)
        {
            if (FormViewBase.Normalize(c.ColumnName) == wanted)
                return c.ColumnName;
        }
        return null;
    }

    private static object? DbValue(object? value) => value is DBNull ? null : value;

    private void SelectByValue(object value)
    {
        string? wanted = Convert.ToString(value, CultureInfo.InvariantCulture);
        if (ItemsSource is not IEnumerable items)
            return;
        foreach (object? item in items)
        {
            if (item is DataRowView rv && rv.DataView.Table!.Columns.Contains(ValueMember))
            {
                if (string.Equals(Convert.ToString(rv[ValueMember], CultureInfo.InvariantCulture), wanted, StringComparison.Ordinal))
                {
                    SelectedValue = rv[ValueMember];
                    return;
                }
            }
            else if (string.Equals(Convert.ToString(item, CultureInfo.InvariantCulture), wanted, StringComparison.Ordinal))
            {
                SelectedItem = item;
                return;
            }
        }
    }

    private void WriteBack()
    {
        if (_updating)
            return;
        if (DataContext is not DataRowView row)
            return;
        string? field = ResolveField(row);
        if (field == null)
            return;
        try
        {
            object? value = SelectedValue;
            if (!string.IsNullOrWhiteSpace(ValueList) && value == null)
                value = SelectedItem;
            if (value is null or DBNull)
            {
                row[field] = DBNull.Value;
                return;
            }
            var column = row.DataView.Table!.Columns[field]!;
            if (column.DataType == typeof(long) || column.DataType == typeof(int))
            {
                if (long.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out long l))
                    row[field] = l;
                else
                    row[field] = value;
            }
            else if (column.DataType == typeof(double) || column.DataType == typeof(decimal))
            {
                if (double.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out double d))
                    row[field] = d;
                else
                    row[field] = value;
            }
            else
            {
                row[field] = Convert.ToString(value, CultureInfo.InvariantCulture);
            }
        }
        catch (Exception ex)
        {
            AppHelper.Log(ex);
        }
    }
}
