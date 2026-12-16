using System.Data;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;
using WpfAppBokf.Views;

namespace WpfAppBokf.Controls;

/// <summary>Builds lookup combo columns for Access forms rendered as grids.</summary>
public static class GridComboColumnFactory
{
    public static DataGridComboBoxColumn Create(
        ControlModel control, DataColumn boundColumn, DataTable lookup, string header)
    {
        if (lookup.Columns.Count == 0)
            throw new ArgumentException("The lookup query must return at least one column.", nameof(lookup));

        int boundIndex = Math.Clamp(control.BoundColumn - 1, 0, lookup.Columns.Count - 1);
        string valueColumn = lookup.Columns[boundIndex].ColumnName;
        string displayColumn = AddDisplayColumn(lookup);

        return new DataGridComboBoxColumn
        {
            Header = header,
            ItemsSource = lookup.DefaultView,
            SelectedValuePath = valueColumn,
            DisplayMemberPath = displayColumn,
            SelectedValueBinding = new Binding($"[{boundColumn.ColumnName}]")
            {
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            },
            IsReadOnly = control.Locked,
            Width = new DataGridLength(Math.Max(60, control.WidthPx))
        };
    }

    private static string AddDisplayColumn(DataTable table)
    {
        const string prefix = "__DbComboDisplayText";
        string name = prefix;
        for (int suffix = 2; table.Columns.Contains(name); suffix++)
            name = prefix + suffix.ToString(CultureInfo.InvariantCulture);

        table.Columns.Add(name, typeof(string));
        foreach (DataRow row in table.Rows)
        {
            row[name] = string.Join(" - ", table.Columns.Cast<DataColumn>()
                .Where(column => column.ColumnName != name)
                .Select(column => row[column] is DBNull
                    ? ""
                    : Convert.ToString(row[column], CultureInfo.CurrentCulture)?.Trim() ?? "")
                .Where(value => value.Length > 0));
        }
        return name;
    }
}
