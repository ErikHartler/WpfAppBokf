using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfHelpers.Data;
using WpfHelpers.Views;

namespace WpfHelpers.Controls;

/// <summary>Hosts a subform and keeps it filtered on the parent record (Link Master/Child).</summary>
public sealed class SubFormHost : Border
{
    private readonly string _master;
    private readonly string _child;

    public AccessForm? Form { get; }

    public SubFormHost(ControlModel model, AccessForm parent, AbstractFormLogicRegistry formLogicRegistry)
    {
        _master = model.LinkMasterFields;
        _child = model.LinkChildFields;
        Background = Brushes.Transparent;
        BorderThickness = new Thickness(0);
        SnapsToDevicePixels = true;
        Width = model.WidthPx;
        Height = model.HeightPx;
        ClipToBounds = true;

        string source = model.SourceObject;
        if (source.StartsWith("Form.", StringComparison.OrdinalIgnoreCase))
            source = source[5..];

        var childModel = FormStore.Load(source);
        if (childModel == null)
        {
            Child = new TextBlock
            {
                Text = $"(underformulär {source} saknas)",
                Foreground = Brushes.Gray,
                Margin = new Thickness(4)
            };
            return;
        }

        Form = new AccessForm(childModel, formLogicRegistry) { Embedded = true };
        Form.FitToHost(model.WidthPx, model.HeightPx);
        Form.HorizontalAlignment = HorizontalAlignment.Left;
        Form.VerticalAlignment = VerticalAlignment.Top;
        Child = Form;
        DataContextChanged += (_, _) => ApplyLink();
    }

    public void ApplyLink()
    {
        if (Form == null || string.IsNullOrWhiteSpace(_master))
            return;
        try
        {
            string[] masters = _master.Split([';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            string[] children = _child.Split([';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var row = DataContext as DataRowView;
            var conditions = new List<string>();
            for (int i = 0; i < Math.Min(masters.Length, children.Length); i++)
            {
                string childField = Form.ResolveField(children[i]) ?? children[i];
                object? value = row == null ? null : ValueOf(row, masters[i]);
                conditions.Add(value is null
                    ? $"{Quote(childField)} IS NULL"
                    : $"{Quote(childField)}={Sql.Literal(value)}");
            }
            Form.ApplyWhereSql(conditions.Count == 0 ? null : string.Join(" AND ", conditions));
        }
        catch (Exception ex)
        {
            AppHelper.Log(ex);
        }
    }

    private static object? ValueOf(DataRowView row, string name)
    {
        string wanted = FormViewBase.Normalize(name);
        foreach (DataColumn c in row.DataView.Table!.Columns)
        {
            if (FormViewBase.Normalize(c.ColumnName) == wanted)
                return row[c.ColumnName] is DBNull ? null : row[c.ColumnName];
        }
        return null;
    }

    private static string Quote(string name) => $"\"{name.Replace("\"", "\"\"")}\"";
}
