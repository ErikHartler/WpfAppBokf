using System.Data;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using WpfAppBokf.Data;
using WpfAppBokf.Views;
using WpfAppBokf;

namespace AvaloniaAppBokf.Forms;

/// <summary>Renders Access JSON form definitions with Avalonia controls.</summary>
public sealed class AccessFormView : UserControl
{
    private sealed record LookupOption(object? Value, string Label);
    private readonly AccessForm _form;
    private readonly FormModel _model;
    private readonly Dictionary<string, Control> _controls = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, ControlModel> _controlModels = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<(ControlModel Model, AccessForm Child)> _childLinks = [];
    private readonly StackPanel _content = new() { Spacing = 6 };
    private readonly StackPanel _continuousRows = new() { Spacing = 1 };
    private readonly StackPanel _continuousHeader = new() { Orientation = Orientation.Horizontal, Spacing = 1 };
    private readonly List<Border[]> _continuousCells = [];
    private ControlModel[] _gridFields = [];
    private int _renderedRowCount = -1;
    private bool _updating;
    private Action? _closeWindow;

    public event EventHandler? ChangesChanged;
    public AccessForm Form => _form;

    public AccessFormView(AccessForm form)
    {
        _form = form;
        _model = form.Model;
        Background = new SolidColorBrush(Color.Parse("#F4F5F7"));
        Content = new ScrollViewer
        {
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = _content
        };

        if (_model.IsContinuous)
            BuildContinuous();
        else
            BuildSingle();
        SizeChanged += (_, _) => UpdateGridWidths();

        _form.AttachView(this);
        if (_form.RecordCursor != null)
        {
            _form.RecordCursor.ListChanged += (_, _) =>
            {
                if (_model.IsContinuous && _renderedRowCount != _form.RecordCursor.Count)
                    RenderRows();
                UpdateSaveState();
            };
            _form.RecordCursor.CurrentChanged += (_, _) => HighlightCurrentRow();
        }
        _form.ChangesChanged += (_, _) =>
        {
            UpdateSaveState();
            ChangesChanged?.Invoke(this, EventArgs.Empty);
        };
        RenderCurrent();
    }

    public void SetCloseAction(Action action) => _closeWindow = action;
    public void CloseWindow() => _closeWindow?.Invoke();
    public void SetCaption(string caption) { if (TopLevel.GetTopLevel(this) is Window window) window.Title = caption; }

    private void BuildSingle()
    {
        AddSection(_model.Header, _model.HeaderPx);
        AddSection(_model.Detail, Math.Max(1, _model.DetailPx));
        AddSection(_model.Footer, _model.FooterPx);
    }

    private void AddSection(IEnumerable<ControlModel> controls, double height)
    {
        var visible = controls.Where(control => control.Visible).ToArray();
        if (visible.Length == 0)
            return;
        var canvas = new Canvas
        {
            Width = Math.Max(1, _model.WidthPx),
            Height = Math.Max(1, height)
        };
        foreach (ControlModel control in visible)
        {
            Control? element = BuildControl(control, row: null);
            if (element == null) continue;
            element.Width = Math.Max(1, control.WidthPx);
            element.Height = Math.Max(1, control.HeightPx);
            Canvas.SetLeft(element, control.LeftPx);
            Canvas.SetTop(element, control.TopPx);
            canvas.Children.Add(element);
            _controls[control.Name] = element;
        }
        _content.Children.Add(canvas);
    }

    private void BuildContinuous()
    {
        _gridFields = _model.Detail.Where(IsGridField).OrderBy(control => control.Left).ToArray();
        foreach (ControlModel field in _gridFields)
            _continuousHeader.Children.Add(new Border
            {
                Width = Math.Max(60, field.WidthPx),
                Padding = new Thickness(5, 4),
                Background = new SolidColorBrush(Color.Parse("#E8EDF3")),
                BorderBrush = new SolidColorBrush(Color.Parse("#BEC4CC")),
                BorderThickness = new Thickness(0, 0, 1, 1),
                Child = new TextBlock { Text = HeaderFor(field), FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis }
            });
        _content.Children.Add(_continuousHeader);

        var additions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(0, 4) };
        if (_model.AllowAdditions)
        {
            var add = new Button { Content = "Ny rad", Padding = new Thickness(9, 3) };
            add.Click += (_, _) => _form.RecordCursor?.AddNew();
            additions.Children.Add(add);
        }
        _content.Children.Add(additions);
        _content.Children.Add(_continuousRows);
        UpdateGridWidths();
        RenderRows();
    }

    private void RenderRows()
    {
        if (!_model.IsContinuous || _form.RecordCursor == null) return;
        _continuousRows.Children.Clear();
        _continuousCells.Clear();
        for (int index = 0; index < _form.RecordCursor.View.Count; index++)
        {
            DataRowView row = _form.RecordCursor.View[index];
            var cells = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 1 };
            var rowCells = new List<Border>();
            foreach (ControlModel field in _gridFields)
            {
                string? column = ResolveField(row, field.ControlSource);
                if (column == null) continue;
                Control editor = BuildControl(field, row);
                editor.Width = Math.Max(54, field.WidthPx - 4);
                editor.Height = Math.Max(27, field.HeightPx);
                var cell = new Border
                {
                    Width = Math.Max(60, field.WidthPx),
                    Padding = new Thickness(2),
                    BorderBrush = new SolidColorBrush(Color.Parse("#D0D5DB")),
                    BorderThickness = new Thickness(0, 0, 1, 1),
                    Child = editor
                };
                rowCells.Add(cell);
                cells.Children.Add(cell);
            }
            _continuousCells.Add(rowCells.ToArray());
            var rowBorder = new Border
            {
                Child = cells,
                Background = index == _form.RecordCursor.Position - 1
                    ? new SolidColorBrush(Color.Parse("#DCEBFA"))
                    : Brushes.White,
                Tag = row
            };
            rowBorder.PointerPressed += (_, _) => _form.RecordCursor.SetPositionFromRow(row);
            _continuousRows.Children.Add(rowBorder);
        }
        _renderedRowCount = _form.RecordCursor.Count;
        UpdateGridWidths();
        HighlightCurrentRow();
    }

    private void UpdateGridWidths()
    {
        if (!_model.IsContinuous || _gridFields.Length == 0) return;
        double available = Math.Max(_model.WidthPx, Bounds.Width);
        double used = _gridFields.Take(_gridFields.Length - 1).Sum(field => Math.Max(60, field.WidthPx));
        double lastWidth = Math.Max(60, available - used - _gridFields.Length);
        if (_continuousHeader.Children.LastOrDefault() is Border lastHeader)
            lastHeader.Width = lastWidth;
        for (int row = 0; row < _continuousCells.Count; row++)
        {
            Border[] cells = _continuousCells[row];
            if (cells.Length == 0) continue;
            Border lastCell = cells[^1];
            lastCell.Width = lastWidth;
            if (lastCell.Child is Control editor) editor.Width = Math.Max(54, lastWidth - 4);
        }
    }

    private Control BuildControl(ControlModel model, DataRowView? row)
    {
        Control control = model.Type switch
        {
            "Label" => new TextBlock { Text = model.Caption, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center },
            "TextBox" => BuildTextBox(model, row),
            "ComboBox" => BuildComboBox(model, row),
            "CheckBox" or "ToggleButton" or "OptionButton" => BuildCheckBox(model, row),
            "CommandButton" => BuildCommandButton(model),
            "ListBox" => BuildListBox(model),
            "Subform" => BuildSubform(model),
            "OptionGroup" => new Border
            {
                BorderBrush = new SolidColorBrush(Color.Parse("#ADB5BF")),
                BorderThickness = new Thickness(1),
                Background = Brushes.Transparent
            },
            "Rectangle" => new Border { BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1) },
            _ => new TextBlock { Text = model.Caption }
        };
        _controlModels[model.Name] = model;
        control.IsEnabled = model.Enabled && !model.Locked;
        if (!string.IsNullOrWhiteSpace(model.ControlTipText)) ToolTip.SetTip(control, model.ControlTipText);
        return control;
    }

    private TextBox BuildTextBox(ControlModel model, DataRowView? row)
    {
        string? column = row == null ? _form.ResolveField(model.ControlSource) : ResolveField(row, model.ControlSource);
        var box = new TextBox { Padding = new Thickness(3), IsReadOnly = !_model.AllowEdits || model.Locked };
        if (column != null && row != null)
            box.Text = DisplayValue(row[column]);
        else if (column != null)
            box.Text = DisplayValue(_form.Field(column));
        box.TextChanged += (_, _) =>
        {
            if (_updating || column == null) return;
            SetValue(row, column, box.Text);
            RaiseChange(model);
        };
        box.LostFocus += (_, _) =>
        {
            if (model.HasEvent("AfterUpdate")) _form.Logic?.AfterUpdate(_form, model);
            if (model.HasEvent("BeforeUpdate")) _form.Logic?.BeforeUpdate(_form, model);
            if (model.HasEvent("Exit")) _form.Logic?.Exit(_form, model);
        };
        box.GotFocus += (_, _) => { if (model.HasEvent("Enter")) _form.Logic?.Enter(_form, model); };
        if (model.HasEvent("Click")) box.PointerPressed += (_, _) => _form.Logic?.Click(_form, model);
        return box;
    }

    private ComboBox BuildComboBox(ControlModel model, DataRowView? row)
    {
        var combo = new ComboBox { Padding = new Thickness(3), IsEditable = true, IsTextSearchEnabled = true, MinHeight = 24 };
        string? field = row == null ? _form.ResolveField(model.ControlSource) : ResolveField(row, model.ControlSource);
        if (string.Equals(model.RowSourceType, "Value List", StringComparison.OrdinalIgnoreCase))
        {
            combo.ItemsSource = model.RowSource.Split(';').Select(value => value.Trim().Trim('"')).Where(value => value.Length > 0)
                .Select(value => new LookupOption(value, value)).ToArray();
            combo.ItemTemplate = new FuncDataTemplate<LookupOption>((option, _) => new TextBlock { Text = option.Label }, true);
            string value = field == null ? "" : DisplayValue(row == null ? _form.Field(field) : row[field]);
            SetComboSelection(combo, value);
        }
        else if (!string.IsNullOrWhiteSpace(model.RowSource))
        {
            try
            {
                string sql = Sql.Translate(Sql.ResolveFormReferences(model.RowSource, AccessApp.ResolveField));
                DataTable options = Db.Connection.Query(sql);
                if (options.Columns.Count > 0)
                {
                    int bound = Math.Clamp(model.BoundColumn - 1, 0, options.Columns.Count - 1);
                    string valueColumn = options.Columns[bound].ColumnName;
                    combo.ItemsSource = options.Rows.Cast<DataRow>().Select(option => new LookupOption(
                        option[valueColumn] is DBNull ? null : option[valueColumn],
                        DisplayLookupRow(option, options))).ToArray();
                    combo.ItemTemplate = new FuncDataTemplate<LookupOption>((option, _) => new TextBlock { Text = option.Label }, true);
                    if (field != null)
                    {
                        object? current = row == null ? _form.Field(field) : row[field];
                        SetComboSelection(combo, current is DBNull ? null : current);
                    }
                }
            }
            catch (Exception ex) { AvaloniaAppBokf.App.Log(ex); }
        }
        combo.SelectionChanged += (_, _) =>
        {
            if (_updating || field == null) return;
            SetValue(row, field, ComboValue(combo));
            RaiseChange(model);
        };
        return combo;
    }

    private static string DisplayLookupRow(DataRow row, DataTable table) => string.Join(" - ",
        table.Columns.Cast<DataColumn>().Select(column => row[column] is DBNull
            ? "" : Convert.ToString(row[column], CultureInfo.CurrentCulture)?.Trim() ?? "").Where(value => value.Length > 0));

    private static void SetComboSelection(ComboBox combo, object? value)
    {
        if (combo.ItemsSource is IEnumerable<LookupOption> options)
            combo.SelectedItem = options.FirstOrDefault(option => string.Equals(
                Convert.ToString(option.Value, CultureInfo.InvariantCulture),
                Convert.ToString(value, CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase));
    }

    private static object? ComboValue(ComboBox combo) => combo.SelectedItem is LookupOption option ? option.Value : combo.SelectedItem;

    private static string AddDisplayColumn(DataTable table)
    {
        string name = "__DbComboDisplayText";
        for (int suffix = 2; table.Columns.Contains(name); suffix++) name = "__DbComboDisplayText" + suffix;
        table.Columns.Add(name, typeof(string));
        foreach (DataRow item in table.Rows)
            item[name] = string.Join(" - ", table.Columns.Cast<DataColumn>().Where(column => column.ColumnName != name)
                .Select(column => item[column] is DBNull ? "" : Convert.ToString(item[column], CultureInfo.CurrentCulture)?.Trim() ?? "")
                .Where(value => value.Length > 0));
        return name;
    }

    private CheckBox BuildCheckBox(ControlModel model, DataRowView? row)
    {
        string? field = row == null ? _form.ResolveField(model.ControlSource) : ResolveField(row, model.ControlSource);
        var check = new CheckBox { Content = model.Caption, IsChecked = field == null ? false : ToBool(row == null ? _form.Field(field) : row[field]) };
        check.IsCheckedChanged += (_, _) =>
        {
            if (!_updating && field != null)
            {
                SetValue(row, field, check.IsChecked == true);
                RaiseChange(model);
            }
        };
        return check;
    }

    private Button BuildCommandButton(ControlModel model)
    {
        var button = new Button { Content = model.Caption, Padding = new Thickness(7, 3), HorizontalContentAlignment = HorizontalAlignment.Center };
        button.Click += (_, _) => _form.Logic?.Click(_form, model);
        return button;
    }

    private Control BuildListBox(ControlModel model)
    {
        var list = new ListBox { SelectionMode = SelectionMode.Single };
        _controls[model.Name] = list;
        if (!string.IsNullOrWhiteSpace(model.RowSource))
            SetListSource(model.Name, model.RowSource);
        list.DoubleTapped += (_, _) => _form.Logic?.DblClick(_form, model);
        return list;
    }

    private Control BuildSubform(ControlModel model)
    {
        string source = model.SourceObject.StartsWith("Form.", StringComparison.OrdinalIgnoreCase) ? model.SourceObject[5..] : model.SourceObject;
        FormModel? childModel = FormStore.Load(source);
        if (childModel == null)
            return new TextBlock { Text = $"(underformulär {source} saknas)" };
        var childForm = new AccessForm(childModel);
        var childView = new AccessFormView(childForm);
        _form.AttachSubform(model.Name, childForm);
        _childLinks.Add((model, childForm));
        ApplyLink(model, childForm);
        if (_form.RecordCursor != null)
            _form.RecordCursor.CurrentChanged += (_, _) => ApplyLink(model, childForm);
        if (childForm.RecordCursor is { } childCursor) childCursor.Saving += (_, args) =>
        {
            foreach (var (master, child) in LinkFields(model))
            {
                string? masterColumn = _form.ResolveField(master);
                string? childColumn = childForm.ResolveField(child);
                if (masterColumn != null && childColumn != null && _form.Field(masterColumn) is { } value)
                    args.Row[childColumn] = value;
            }
        };
        childView.Width = model.WidthPx;
        childView.Height = model.HeightPx;
        return childView;
    }

    private void ApplyLink(ControlModel model, AccessForm child)
    {
        var where = new List<string>();
        foreach (var (master, childName) in LinkFields(model))
        {
            string? childColumn = child.ResolveField(childName);
            if (childColumn == null) continue;
            object? value = _form.Field(master);
            where.Add(value is null or DBNull ? $"\"{childColumn}\" IS NULL" : $"\"{childColumn}\"={Sql.Literal(value)}");
        }
        child.ApplyWhereSql(where.Count == 0 ? null : string.Join(" AND ", where));
    }

    private static IEnumerable<(string Master, string Child)> LinkFields(ControlModel model)
    {
        string[] masters = model.LinkMasterFields.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        string[] children = model.LinkChildFields.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        for (int i = 0; i < Math.Min(masters.Length, children.Length); i++) yield return (masters[i], children[i]);
    }

    private void SetValue(DataRowView? row, string column, object? value)
    {
        _updating = true;
        try
        {
            if (row != null)
                row[column] = ConvertValue(value, row.DataView.Table!.Columns[column]!);
            else
                _form.SetField(column, value);
        }
        finally { _updating = false; }
        UpdateSaveState();
        ChangesChanged?.Invoke(this, EventArgs.Empty);
    }

    public void RenderCurrent()
    {
        if (_model.IsContinuous) { HighlightCurrentRow(); return; }
        _updating = true;
        try
        {
            foreach (ControlModel model in _model.Header.Concat(_model.Detail).Concat(_model.Footer))
            {
                if (!_controls.TryGetValue(model.Name, out Control? control) || string.IsNullOrWhiteSpace(model.ControlSource)) continue;
                string? field = _form.ResolveField(model.ControlSource);
                if (field == null) continue;
                object? value = _form.Field(field);
                switch (control)
                {
                    case TextBox box: box.Text = DisplayValue(value); break;
                    case CheckBox check: check.IsChecked = ToBool(value); break;
                    case ComboBox combo: SetComboSelection(combo, value is DBNull ? null : value); break;
                }
            }
        }
        finally { _updating = false; }
        UpdateSaveState();
    }

    public void RefreshBoundControls() => RenderCurrent();
    private void HighlightCurrentRow()
    {
        if (_form.RecordCursor == null) return;
        int selected = _form.RecordCursor.Position - 1;
        for (int i = 0; i < _continuousRows.Children.Count; i++)
            if (_continuousRows.Children[i] is Border border)
                border.Background = i == selected ? new SolidColorBrush(Color.Parse("#DCEBFA")) : Brushes.White;
        UpdateSaveState();
    }

    public object? ControlValue(string name)
    {
        if (!_controls.TryGetValue(name, out Control? control)) return null;
        return control switch
        {
            TextBox text => text.Text,
            ComboBox combo => ComboValue(combo),
            CheckBox check => check.IsChecked == true,
            ListBox list => list.SelectedItem,
            _ => null
        };
    }

    public void SetControlValue(string name, object? value)
    {
        if (!_controls.TryGetValue(name, out Control? control)) return;
        _updating = true;
        try
        {
            switch (control)
            {
                case TextBox text: text.Text = DisplayValue(value); break;
                case ComboBox combo: SetComboSelection(combo, value); break;
                case CheckBox check: check.IsChecked = ToBool(value); break;
            }
        }
        finally { _updating = false; }
    }

    public DataRowView? SelectedRow(string name) => ControlValue(name) as DataRowView;

    public void SetListSource(string name, string sql)
    {
        if (!_controls.TryGetValue(name, out Control? control) || control is not ListBox list) return;
        try
        {
            string translated = Sql.Translate(Sql.ResolveFormReferences(sql, AccessApp.ResolveField));
            DataTable table = Db.Connection.Query(translated);
            list.ItemsSource = table.DefaultView;
            list.ItemTemplate = new FuncDataTemplate<DataRowView>((row, _) => new TextBlock
            {
                Text = row == null ? "" : DisplayLookupRow(row.Row, row.DataView.Table!)
            }, true);
        }
        catch (Exception ex) { AvaloniaAppBokf.App.Log(ex); }
    }

    public void SetCaptionOf(string name, string text)
    {
        if (_controls.TryGetValue(name, out Control? control) && control is Button button) button.Content = text;
        else if (_controls.TryGetValue(name, out control) && control is TextBlock block) block.Text = text;
    }

    public void RefreshCombo(string name)
    {
        if (!_controls.TryGetValue(name, out Control? control) || control is not ComboBox combo ||
            !_controlModels.TryGetValue(name, out ControlModel? model)) return;
        object? current = _form.Field(model.ControlSource);
        _updating = true;
        try
        {
            if (string.Equals(model.RowSourceType, "Value List", StringComparison.OrdinalIgnoreCase))
            {
                combo.ItemsSource = model.RowSource.Split(';').Select(value => value.Trim().Trim('"'))
                    .Where(value => value.Length > 0).Select(value => new LookupOption(value, value)).ToArray();
            }
            else if (!string.IsNullOrWhiteSpace(model.RowSource))
            {
                string sql = Sql.Translate(Sql.ResolveFormReferences(model.RowSource, AccessApp.ResolveField));
                DataTable options = Db.Connection.Query(sql);
                if (options.Columns.Count == 0) return;
                int bound = Math.Clamp(model.BoundColumn - 1, 0, options.Columns.Count - 1);
                string valueColumn = options.Columns[bound].ColumnName;
                combo.ItemsSource = options.Rows.Cast<DataRow>().Select(option => new LookupOption(
                    option[valueColumn] is DBNull ? null : option[valueColumn], DisplayLookupRow(option, options))).ToArray();
            }
            SetComboSelection(combo, current is DBNull ? null : current);
        }
        catch (Exception ex) { AvaloniaAppBokf.App.Log(ex); }
        finally { _updating = false; }
    }

    private void UpdateSaveState() => ChangesChanged?.Invoke(this, EventArgs.Empty);
    private void RaiseChange(ControlModel model) { if (model.HasEvent("Change")) _form.Logic?.Change(_form, model); }
    private string HeaderFor(ControlModel field)
    {
        var label = _model.Header.Concat(_model.Detail).Concat(_model.Footer)
            .Where(item => item.Type == "Label" && !string.IsNullOrWhiteSpace(item.Caption))
            .OrderBy(item => Math.Abs(item.Left - field.Left)).FirstOrDefault(item => Math.Abs(item.Left - field.Left) <= 600);
        return string.IsNullOrWhiteSpace(label?.Caption) ? field.ControlSource : label.Caption.Replace(" Label", "", StringComparison.OrdinalIgnoreCase).Trim();
    }

    private static bool IsGridField(ControlModel control) =>
        control.Type is "TextBox" or "ComboBox" or "CheckBox" or "ToggleButton" or "OptionButton";
    private static string? ResolveField(DataRowView row, string name)
    {
        string normalized = WpfAppBokf.Controls.FormViewBase.Normalize(name);
        return row.DataView.Table!.Columns.Cast<DataColumn>()
            .FirstOrDefault(column => WpfAppBokf.Controls.FormViewBase.Normalize(column.ColumnName) == normalized)?.ColumnName;
    }
    private static object ConvertValue(object? value, DataColumn column)
    {
        if (value is null or DBNull || value is string { Length: 0 }) return DBNull.Value;
        try
        {
            if (column.DataType == typeof(long)) return Convert.ToInt64(value, CultureInfo.InvariantCulture);
            if (column.DataType == typeof(int)) return Convert.ToInt32(value, CultureInfo.InvariantCulture);
            if (column.DataType == typeof(double)) return Convert.ToDouble(value, CultureInfo.InvariantCulture);
            if (column.DataType == typeof(decimal)) return Convert.ToDecimal(value, CultureInfo.InvariantCulture);
            if (column.DataType == typeof(bool)) return ToBool(value);
            if (column.DataType == typeof(DateTime) && DateTime.TryParse(Convert.ToString(value), out DateTime date)) return date;
            return Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        }
        catch { return value; }
    }
    private static string DisplayValue(object? value) => value is null or DBNull ? "" : Convert.ToString(value, CultureInfo.CurrentCulture) ?? "";
    private static bool ToBool(object? value) => value switch
    {
        bool boolean => boolean,
        null or DBNull => false,
        _ => Convert.ToInt64(value, CultureInfo.InvariantCulture) != 0
    };
}
