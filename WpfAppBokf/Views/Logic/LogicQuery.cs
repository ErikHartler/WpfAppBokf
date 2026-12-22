using System.Data;
using System.Globalization;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

/// <summary>Read-only helpers shared by the hand-written form logics.</summary>
public static class LogicQuery
{
    public static DataRow? Row(string sql, params object?[] args)
    {
        var table = Db.Connection.Query(sql, args);
        return table.Rows.Count == 0 ? null : table.Rows[0];
    }

    public static string Text(DataRow? row, string column)
    {
        if (row == null || !row.Table.Columns.Contains(column))
            return "";
        return Convert.ToString(row[column], CultureInfo.InvariantCulture) ?? "";
    }

    public static long Long(DataRow? row, string column)
    {
        if (row == null || !row.Table.Columns.Contains(column))
            return 0;
        object? value = row[column];
        return value is null or DBNull ? 0 : Convert.ToInt64(value, CultureInfo.InvariantCulture);
    }

    public static double Double(DataRow? row, string column)
    {
        if (row == null || !row.Table.Columns.Contains(column))
            return 0;
        object? value = row[column];
        return value is null or DBNull ? 0 : Convert.ToDouble(value, CultureInfo.InvariantCulture);
    }

    public static bool Exists(string sql, params object?[] args)
        => Db.Connection.Scalar(sql, args) is not null;
}
