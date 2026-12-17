using System.Collections;
using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using WpfHelpers.Controls;
using WpfHelpers.Controls.Converters;
using WpfHelpers.Data;
using static System.Net.Mime.MediaTypeNames;

namespace WpfHelpers.Views;

/// <summary>
/// Generic Access form renderer. Builds the layout described by a <see cref="FormModel"/>
/// and binds it to a <see cref="RecordCursor"/>; behaviour lives in <see cref="IFormLogic"/>.
/// </summary>
public sealed class AccessForm : FormViewBase
{
    private readonly FormModel _model;
    private readonly Dictionary<string, FrameworkElement> _controls = new(StringComparer.Ordinal);
    private readonly Dictionary<string, SubFormHost> _subforms = new(StringComparer.Ordinal);
    private readonly StackPanel _panel = new() { Orientation = Orientation.Vertical };
    private DataTable? _sourceTable;
    private readonly DataGrid? _grid;
    private double _gridHeight;
    private bool _loaded;
    private string? _tableName;

    public FormModel Model => _model;
    public IFormLogic? Logic { get; }
    public bool Embedded { get; init; }
    public bool IsUnbound => string.IsNullOrWhiteSpace(_model.RecordSource);
    public bool CanAddRecords => _model.AllowAdditions;
    public DataRowView? Row => RecordCursor?.Current;
    public IEnumerable<SubFormHost> SubForms => _subforms.Values;
    public override bool HasPendingChanges => base.HasPendingChanges ||
        _subforms.Values.Any(host => host.Form?.HasPendingChanges == true);

    private AbstractFormLogicRegistry _formLogicRegistry;
  

    public AccessForm(FormModel model, AbstractFormLogicRegistry formLogicRegistry)
    {
        _model = model;
        _formLogicRegistry = formLogicRegistry;
         
        Logic = formLogicRegistry.For(model.Name);
        FormCaption = string.IsNullOrWhiteSpace(model.Caption) ? model.Name : model.Caption;
        FormWidth = model.WidthPx;
        FormHeight = model.HeightPx;
        HasNavigation = model.NavigationButtons;

        LoadSource();

        var background = new SolidColorBrush(Color.FromRgb(0xF4, 0xF5, 0xF7));
        _panel.Background = background;
        _panel.Width = model.WidthPx;

        if (model.Header.Count > 0 || model.HeaderHeight > 0)
            _panel.Children.Add(BuildSection(model.Header, model.HeaderPx));

        if (model.IsContinuous)
        {
            _gridHeight = Math.Clamp(model.DetailPx * 9, 170, 400);
            _grid = BuildGrid();
            _panel.Children.Add(_grid);
            _gridHeight = _grid.Height;
        }
        else
        {
            _panel.Children.Add(BuildSection(model.Detail, Math.Max(model.DetailPx, 1)));
        }

        if (model.Footer.Count > 0 || model.FooterHeight > 0)
            _panel.Children.Add(BuildSection(model.Footer, model.FooterPx));

        Content = _panel;

        InitializeForm();

        if (_grid != null)
        {
            _grid.IsReadOnly = !_model.AllowEdits || RecordCursor?.IsReadOnly == true;
            _grid.CanUserAddRows = _model.AllowAdditions && !_grid.IsReadOnly;
            SyncGridItems();
            RecordCursor?.ListChanged += (_, _) => SyncGridItems();
        }
    }

    public override double PreferredWidth => _model.WidthPx;

    public override double PreferredHeight
    {
        get
        {
            double h = (_model.Header.Count > 0 ? _model.HeaderPx : 0)
                    + (_model.Footer.Count > 0 ? _model.FooterPx : 0);
            h += _model.IsContinuous ? _gridHeight : Math.Max(_model.DetailPx, 1);
            return h;
        }
    }

    protected override string RecordSource => _model.RecordSource;
    protected override string? TableName => _tableName;
    protected override bool ReadOnly => !_model.AllowEdits || _tableName == null;
    protected override bool AllowAdditions => _model.AllowAdditions;

    protected override void OnFormLoaded()
    {
        _loaded = true;
        SyncGridItems();
        Logic?.Loaded(this);
        Logic?.Current(this);
    }

    protected override void OnCurrent()
    {
        if (RecordCursor?.IsNew == true)
            ApplyDefaults();
        SyncGridSelection();
        if (_loaded)
            Logic?.Current(this);
    }

    /// <summary>Applies the Access DefaultValue of the controls to a new record.</summary>
    private void ApplyDefaults()
    {
        var row = RecordCursor?.Current;
        if (row == null)
            return;
        int i = 0;
        foreach (var c in _model.Header.Concat(_model.Detail).Concat(_model.Footer))
        {
            if (string.IsNullOrWhiteSpace(c.DefaultValue) || string.IsNullOrWhiteSpace(c.ControlSource))
                continue;
            if (Column(c.ControlSource) is not { } column)
                continue;
            if (row[i] is not (null or DBNull))
                continue;
            object? value = ParseDefault(c.DefaultValue, column);
            if (value != null)
                row[i] = value;
            i++;
        }
    }

    private static object? ParseDefault(string text, DataColumn column)
    {
        text = text.Trim();
        if (text.Length == 0)
            return null;
        if (text.StartsWith('='))
            text = text[1..].Trim();
        if (text.Equals("Now()", StringComparison.OrdinalIgnoreCase))
            return ColumnValue(column, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        if (text.Equals("Date()", StringComparison.OrdinalIgnoreCase))
            return ColumnValue(column, DateTime.Today.ToString("yyyy-MM-dd"));
        if (text.Equals("True", StringComparison.OrdinalIgnoreCase))
            return ColumnValue(column, 1L);
        if (text.Equals("False", StringComparison.OrdinalIgnoreCase))
            return ColumnValue(column, 0L);
        if (text.Length >= 2 && text[0] == '"' && text[^1] == '"')
            return ColumnValue(column, text[1..^1].Replace("\"\"", "\""));
        return ColumnValue(column, text);
    }

    private static object? ColumnValue(DataColumn column, object value)
    {
        try
        {
            return Convert.ChangeType(value, column.DataType, CultureInfo.InvariantCulture);
        }
        catch
        {
            return value is string s ? s : Convert.ToString(value, CultureInfo.InvariantCulture);
        }
    }

    protected override void OnBeforeSave(SavingEventArgs e)
    {
        if (Logic != null && !Logic.BeforeSave(this, e))
            e.Cancel = true;
    }

    public void FitToHost(double width, double height)
    {
        Width = width;
        if (_grid != null)
        {
            double used = (_model.Header.Count > 0 ? _model.HeaderPx : 0)
                       + (_model.Footer.Count > 0 ? _model.FooterPx : 0);
            _grid.Height = Math.Max(80, height - used - 2);
            _gridHeight = _grid.Height;
        }
        Height = height;
    }

    // ---------------------------------------------------------------- layout

    private void LoadSource()
    {
        if (IsUnbound)
            return;
        try
        {
            string source = _model.RecordSource.Trim();
            if (IsObject(source))
                _tableName = source;
            else
                _tableName = Db.TableOf(source);

            _sourceTable = IsObject(source)
                ? Db.Connection.Query($"SELECT * FROM \"{source.Replace("\"", "\"\"")}\" LIMIT 0")
                : Db.Connection.Query($"SELECT * FROM ({Sql.Translate(source)}) LIMIT 0");
        }
        catch (Exception ex)
        {
           AppHelper.Log(ex);
            _sourceTable = null;
        }
    }

    private static bool IsObject(string name)
    {
        object? type = Db.Connection.Scalar(
            "SELECT type FROM sqlite_master WHERE name=@n COLLATE NOCASE LIMIT 1", name);
        return type is string;
    }

    /// <summary>Maps an Access field/control name to the real column name.</summary>
    public string? ResolveField(string name)
    {
        if (_sourceTable == null || string.IsNullOrWhiteSpace(name))
            return null;
        string wanted = Normalize(name);
        foreach (DataColumn c in _sourceTable.Columns)
        {
            if (Normalize(c.ColumnName) == wanted)
                return c.ColumnName;
        }
        return null;
    }

    private DataColumn? Column(string name)
        => ResolveField(name) is { } actual && _sourceTable != null ? _sourceTable.Columns[actual] : null;

    private Canvas BuildSection(IEnumerable<ControlModel> controls, double height)
    {
        var canvas = new Canvas
        {
            Width = _model.WidthPx,
            Height = height,
            Background = Brushes.White,
            ClipToBounds = true
        };

        foreach (var control in controls)
        {
            if (!control.Visible)
                continue;
            var element = BuildControl(control);
            if (element == null)
                continue;
            Canvas.SetLeft(element, control.LeftPx);
            Canvas.SetTop(element, control.TopPx);
            canvas.Children.Add(element);
            _controls[control.Name] = element;
        }
        return canvas;
    }

    private FrameworkElement? BuildControl(ControlModel c)
    {
        FrameworkElement? element = c.Type switch
        {
            "Label" => BuildLabel(c),
            "TextBox" => BuildTextBox(c),
            "ComboBox" => BuildCombo(c),
            "CheckBox" => BuildCheckBox(c),
            "ToggleButton" => BuildCheckBox(c),
            "OptionButton" => BuildOptionButton(c),
            "CommandButton" => BuildButton(c),
            "ListBox" => BuildListBox(c),
            "Subform" => BuildSubform(c),
            "OptionGroup" => BuildGroup(c),
            "Rectangle" => BuildRectangle(c),
            _ => null
        };
        if (element == null)
            return null;

        element.Width = Math.Max(1, c.WidthPx);
        element.Height = Math.Max(1, c.HeightPx);
        element.IsEnabled = c.Enabled;
        element.ToolTip = string.IsNullOrWhiteSpace(c.ControlTipText) ? null : c.ControlTipText;
        if (!string.IsNullOrWhiteSpace(c.BackColor) && c.BackStyle != 0 && element is Control control)
            control.Background = BrushFromAccess(c.BackColor);
        return element;
    }

    private TextBlock BuildLabel(ControlModel c)
    {
        var text = new TextBlock
        {
            Text = c.Caption,
            TextWrapping = TextWrapping.Wrap,
            FontSize = c.FontPx,
            FontWeight = c.Bold ? FontWeights.Bold : FontWeights.Normal,
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis
        };
        if (!string.IsNullOrWhiteSpace(c.ForeColor))
            text.Foreground = BrushFromAccess(c.ForeColor);
        text.TextAlignment = c.TextAlign switch
        {
            2 => TextAlignment.Right,
            3 => TextAlignment.Center,
            _ => TextAlignment.Left
        };
        if (c.HasEvent("Click"))
            text.MouseLeftButtonDown += (_, _) => RaiseClick(c);
        return text;
    }

    private TextBox BuildTextBox(ControlModel c)
    {
        var box = new TextBox
        {
            FontSize = c.FontPx,
            TextWrapping = TextWrapping.NoWrap,
            VerticalContentAlignment = VerticalAlignment.Center,
            IsReadOnly = !_model.AllowEdits || RecordCursor?.IsReadOnly == true
        };
        if (c.Bold)
            box.FontWeight = FontWeights.Bold;
        if (!string.IsNullOrWhiteSpace(c.ForeColor))
            box.Foreground = BrushFromAccess(c.ForeColor);
        if (c.TextAlign is 2 or 3)
            box.TextAlignment = c.TextAlign == 2 ? TextAlignment.Right : TextAlignment.Center;

        var column = Column(c.ControlSource);
        if (column != null)
            box.SetBinding(TextBox.TextProperty, MakeBinding(c, column));
        else
            box.IsReadOnly = false;

        if (c.HasEvent("AfterUpdate"))
            box.LostFocus += (_, _) => RaiseAfterUpdate(c);
        if (c.HasEvent("BeforeUpdate"))
            box.LostFocus += (_, _) => RaiseBeforeUpdate(c);
        if (c.HasEvent("Change"))
            box.TextChanged += (_, _) => RaiseChange(c);
        if (c.HasEvent("Enter"))
            box.GotFocus += (_, _) => RaiseEnter(c);
        if (c.HasEvent("Exit"))
            box.LostFocus += (_, _) => RaiseExit(c);
        if (c.HasEvent("Click"))
            box.MouseLeftButtonDown += (_, _) => RaiseClick(c);
        if (c.HasEvent("DblClick"))
            box.MouseDoubleClick += (_, _) => RaiseDblClick(c);
        return box;
    }

    private DbComboBox BuildCombo(ControlModel c)
    {
        var combo = new DbComboBox(c)
        {
            FontSize = c.FontPx,
            ColumnWidths = c.ColumnWidths,
            BoundField = c.ControlSource,
            IsEnabled = c.Enabled
        };
        if (!string.IsNullOrWhiteSpace(c.ForeColor))
            combo.Foreground = BrushFromAccess(c.ForeColor);
        if (string.Equals(c.RowSourceType, "Value List", StringComparison.OrdinalIgnoreCase))
            combo.ValueList = c.RowSource;
        else
            combo.Query = c.RowSource;
        combo.ColumnWidths = c.ColumnWidths;
        combo.BoundField = c.ControlSource;
        combo.IsTextSearchEnabled = true;
        combo.StaysOpenOnEdit = false;

        if (c.HasEvent("AfterUpdate"))
            combo.LostFocus += (_, _) => RaiseAfterUpdate(c);
        if (c.HasEvent("Change") || c.HasEvent("AfterUpdate"))
            combo.SelectionChanged += (_, _) => RaiseChange(c);
        if (c.HasEvent("Enter"))
            combo.GotFocus += (_, _) => RaiseEnter(c);
        if (c.HasEvent("Exit"))
            combo.LostFocus += (_, _) => RaiseExit(c);
        if (c.HasEvent("DblClick"))
            combo.MouseDoubleClick += (_, _) => RaiseDblClick(c);
        return combo;
    }

    private CheckBox BuildCheckBox(ControlModel c)
    {
        var check = new CheckBox
        {
            VerticalAlignment = VerticalAlignment.Center,
            IsThreeState = false,
            Content = string.IsNullOrWhiteSpace(c.Caption) ? null : c.Caption,
            FontSize = c.FontPx,
            IsEnabled = c.Enabled && _model.AllowEdits
        };
        var column = Column(c.ControlSource);
        if (column != null)
        {
            var binding = new Binding($"[{column.ColumnName}]")
            {
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                Converter = BoolIntConverter.Instance
            };
            check.SetBinding(System.Windows.Controls.Primitives.ToggleButton.IsCheckedProperty, binding);
            if (c.HasEvent("AfterUpdate"))
                check.Click += (_, _) => RaiseAfterUpdate(c);
        }
        return check;
    }

    private static RadioButton BuildOptionButton(ControlModel c)
    {
        var radio = new RadioButton
        {
            GroupName = c.Name,
            FontSize = c.FontPx,
            Content = c.Caption,
            VerticalAlignment = VerticalAlignment.Center
        };
        return radio;
    }

    private Button BuildButton(ControlModel c)
    {
        var button = new Button
        {
            Content = c.Caption,
            FontSize = c.FontPx,
            FontWeight = c.Bold ? FontWeights.Bold : FontWeights.Normal,
            Padding = new Thickness(2, 0, 2, 0),
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            Background = new SolidColorBrush(Color.FromRgb(0xF7, 0xF7, 0xF7))
        };
        if (!string.IsNullOrWhiteSpace(c.ForeColor))
            button.Foreground = BrushFromAccess(c.ForeColor);
        button.Click += (_, _) => RaiseClick(c);
        return button;
    }

    private ListBox BuildListBox(ControlModel c)
    {
        var list = new ListBox
        {
            FontSize = c.FontPx,
            SelectionMode = SelectionMode.Single
        };
        try
        {
            FillListBox(list, c);
        }
        catch (Exception ex)
        {
            AppHelper.Log(ex);
        }
        if (c.HasEvent("DblClick"))
            list.MouseDoubleClick += (_, _) => RaiseDblClick(c);
        if (c.HasEvent("Click"))
            list.SelectionChanged += (_, _) => RaiseClick(c);
        return list;
    }

    private static void FillListBox(ListBox list, ControlModel c)
    {
        if (!string.IsNullOrWhiteSpace(c.RowSource))
        {
            var table = Db.Connection.Query(Sql.Translate(Sql.ResolveFormReferences(c.RowSource, AccessApp.ResolveField)));
            list.ItemsSource = table.DefaultView;
            if (table.Columns.Count > 1)
                list.DisplayMemberPath = table.Columns[1].ColumnName;
            else if (table.Columns.Count == 1)
                list.DisplayMemberPath = table.Columns[0].ColumnName;
            return;
        }
        list.ItemsSource = null;
    }

    private SubFormHost BuildSubform(ControlModel c)
    {
        var host = new SubFormHost(c, this, _formLogicRegistry);
        _subforms[c.Name] = host;
        host.Form?.ChangesChanged += (_, _) => RaiseChangesChanged();
        return host;
    }

    public override bool SavePendingChanges()
    {
        // Save the master first so new child rows can use its generated key.
        if (RecordCursor?.HasChanges == true && RecordCursor.Commit() == false)
            return false;

        foreach (var host in _subforms.Values)
            if (host.Form?.SavePendingChanges() == false)
                return false;

        return true;
    }

    private static Border BuildGroup(ControlModel c)
    {
        return new Border
        {
            BorderBrush = new SolidColorBrush(Color.FromRgb(0xA0, 0xA6, 0xAD)),
            BorderThickness = new Thickness(1),
            Background = c.BackStyle == 0 ? Brushes.Transparent : Brushes.White
        };
    }

    private static Rectangle BuildRectangle(ControlModel c)
    {
        return new Rectangle
        {
            Stroke = new SolidColorBrush(Color.FromRgb(0xA8, 0xAE, 0xB5)),
            StrokeThickness = 1,
            Fill = Brushes.Transparent
        };
    }

    private static Binding MakeBinding(ControlModel c, DataColumn column)
    {
        var binding = new Binding($"[{column.ColumnName}]")
        {
            Mode = BindingMode.TwoWay,
            UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
            TargetNullValue = ""
        };
        if (IsDate(c, column))
            binding.Converter = ShortDateConverter.Instance;
        else if (IsMoney(c))
            binding.Converter = MoneyConverter.Instance;
        else if (column.DataType == typeof(double) && string.IsNullOrWhiteSpace(c.Format))
            binding.Converter = NumberConverter.Instance;
        return binding;
    }

    private static bool IsDate(ControlModel c, DataColumn column)
    {
        if (c.Format.Contains("Date", StringComparison.OrdinalIgnoreCase))
            return true;
        string n = Normalize(c.ControlSource);
        return n.Contains("datum") || n.Contains("date");
    }

    private static bool IsMoney(ControlModel c)
        => c.Format.Contains("#,##0", StringComparison.Ordinal)
           || c.Format.Contains("Currency", StringComparison.OrdinalIgnoreCase)
           || c.Format.Contains("Valuta", StringComparison.OrdinalIgnoreCase);

    // ----------------------------------------------------------------- grid

    private bool IsGridField(ControlModel c)
    {
        if (string.IsNullOrWhiteSpace(c.ControlSource) || !c.Visible)
            return false;
        if (c.Type is not ("TextBox" or "ComboBox" or "CheckBox" or "ListBox" or "ToggleButton"))
            return false;
        return ResolveField(c.ControlSource) != null;
    }

    private DataGrid BuildGrid()
    {
        var grid = new DataGrid
        {
            AutoGenerateColumns = false,
            CanUserAddRows = false,
            CanUserDeleteRows = false,
            CanUserResizeRows = false,
            SelectionMode = DataGridSelectionMode.Single,
            SelectionUnit = DataGridSelectionUnit.FullRow,
            HeadersVisibility = DataGridHeadersVisibility.Column,
            IsReadOnly = true,
            Height = _gridHeight,
            Width = _model.WidthPx,
            Margin = new Thickness(0),
            BorderThickness = new Thickness(0),
            RowHeaderWidth = 0,
            EnableRowVirtualization = true
        };

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var fields = _model.Detail
            .Where(IsGridField)
            .OrderBy(c => c.Left)
            .ToList();
        foreach (var c in fields)
        {
            var column = Column(c.ControlSource)!;
            if (!seen.Add(column.ColumnName))
                continue;
            DataGridColumn gridColumn;
            if (c.Type == "ComboBox")
            {
                gridColumn = BuildGridComboColumn(c, column);
            }
            else if (c.Type is "CheckBox" or "ToggleButton")
            {
                gridColumn = new DataGridCheckBoxColumn
                {
                    Header = HeaderFor(c),
                    Binding = new Binding($"[{column.ColumnName}]")
                    {
                        Mode = BindingMode.TwoWay,
                        UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                        Converter = BoolIntConverter.Instance
                    },
                    Width = new DataGridLength(Math.Max(40, c.WidthPx))
                };
            }
            else
            {
                var binding = new Binding($"[{column.ColumnName}]")
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.LostFocus,
                    TargetNullValue = ""
                };
                if (IsDate(c, column))
                    binding.Converter = ShortDateConverter.Instance;
                else if (IsMoney(c))
                    binding.Converter = MoneyConverter.Instance;
                else if (column.DataType == typeof(double))
                    binding.Converter = NumberConverter.Instance;
                gridColumn = new DataGridTextColumn
                {
                    Header = HeaderFor(c),
                    Binding = binding,
                    Width = new DataGridLength(Math.Max(60, c.WidthPx))
                };
            }
            grid.Columns.Add(gridColumn);
        }

        grid.SelectionChanged += (_, _) =>
        {
            if (grid.SelectedItem is DataRowView row)
                RecordCursor?.SetPositionFromRow(row);
        };

        grid.CurrentCellChanged += (_, _) =>
        {
            if (RecordCursor != null && grid.SelectedItem is DataRowView row)
                RecordCursor.SetPositionFromRow(row);
        };

        grid.RowEditEnding += (_, e) =>
        {
            // End the grid's edit into the in-memory DataTable only. Persistence is
            // performed by the explicit Spara action.
        };

        grid.PreviewKeyDown += (_, e) =>
        {
            if (e.Key != Key.Delete || RecordCursor == null || RecordCursor.IsReadOnly || RecordCursor.Current == null)
                return;
            if (!Confirm("Vill du radera den aktuella raden?"))
                return;
            try { RecordCursor.DeleteCurrent(); }
            catch (Exception ex)
            {
                AppHelper.Log(ex);
                Warn(ex.Message);
            }
            e.Handled = true;
        };

        return grid;
    }

    private DataGridColumn BuildGridComboColumn(ControlModel control, DataColumn boundColumn)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(control.RowSource))
            {
                string sql = Sql.Translate(Sql.ResolveFormReferences(control.RowSource, AccessApp.ResolveField));
                DataTable lookup = Db.Connection.Query(sql);
                if (lookup.Columns.Count > 0)
                    return GridComboColumnFactory.Create(control, boundColumn, lookup, HeaderFor(control));
            }
        }
        catch (Exception ex)
        {
            AppHelper.Log(ex);
        }

        // Keep the field visible if a lookup query is unavailable; the query failure
        // is logged above so the form itself remains usable.
        return new DataGridTextColumn
        {
            Header = HeaderFor(control),
            Binding = new Binding($"[{boundColumn.ColumnName}]")
            {
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.LostFocus,
                TargetNullValue = ""
            },
            IsReadOnly = control.Locked,
            Width = new DataGridLength(Math.Max(60, control.WidthPx))
        };
    }

    private string HeaderFor(ControlModel field)
    {
        var caption = _model.Header
            .Where(h => h.Type == "Label" && !string.IsNullOrWhiteSpace(h.Caption))
            .OrderBy(h => Math.Abs(h.Left - field.Left))
            .FirstOrDefault(h => Math.Abs(h.Left - field.Left) <= 600);
        string? text = caption?.Caption;
        if (string.IsNullOrWhiteSpace(text))
            return field.ControlSource;
        return text.Trim().Replace(" Label", "", StringComparison.OrdinalIgnoreCase);
    }

    private void SyncGridItems()
    {
        if (_grid == null || RecordCursor == null)
            return;
        if (!ReferenceEquals(_grid.ItemsSource, RecordCursor.View))
            _grid.ItemsSource = RecordCursor.View;
    }

    private void SyncGridSelection()
    {
        if (_grid == null || RecordCursor?.Current == null)
            return;
        if (!ReferenceEquals(_grid.SelectedItem, RecordCursor.Current))
        {
            try { _grid.SelectedItem = RecordCursor.Current; }
            catch { /* the item may not be in the view yet */ }
        }
    }

    // --------------------------------------------------------------- helpers

    public FrameworkElement? FindControl(string name)
    {
        string wanted = Normalize(name);
        foreach (var pair in _controls)
            if (Normalize(pair.Key) == wanted)
                return pair.Value;
        return null;
    }

    public T? FindControl<T>(string name) where T : FrameworkElement => FindControl(name) as T;

    /// <summary>The value shown by a control (unbound dialogs as well as bound fields).</summary>
    public object? ControlValue(string name)
    {
        switch (FindControl(name))
        {
            case TextBox box:
                return box.Text;
            case ComboBox combo:
                return combo.SelectedValue ?? combo.SelectedItem;
            case CheckBox check:
                return check.IsChecked == true;
            case ListBox list:
                return list.SelectedItem;
            case TextBlock block:
                return block.Text;
            default:
                return null;
        }
    }

    public string ControlText(string name) => Convert.ToString(ControlValue(name), CultureInfo.InvariantCulture) ?? "";

    public long ControlLong(string name)
    {
        object? value = ControlValue(name);
        return value is null or DBNull ? 0 : Convert.ToInt64(value, CultureInfo.InvariantCulture);
    }

    /// <summary>Assigns a value to an unbound control or a bound field.</summary>
    public void SetControlValue(string name, object? value)
    {
        var element = FindControl(name);
        switch (element)
        {
            case TextBox box:
                box.Text = value switch
                {
                    null or DBNull => "",
                    DateTime d => d.ToString("yyyy-MM-dd"),
                    _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? ""
                };
                return;
            case ComboBox combo:
                if (value is null or DBNull)
                {
                    combo.SelectedItem = null;
                }
                else if (combo.ItemsSource is IEnumerable items)
                {
                    string? wanted = Convert.ToString(value, CultureInfo.InvariantCulture);
                    foreach (object? item in items)
                    {
                        string? actual = item is DataRowView rv && combo.SelectedValuePath is { Length: > 0 } path && rv.DataView!.Table!.Columns.Contains(path)
                            ? Convert.ToString(rv[path], CultureInfo.InvariantCulture)
                            : Convert.ToString(item, CultureInfo.InvariantCulture);
                        if (string.Equals(actual, wanted, StringComparison.OrdinalIgnoreCase))
                        {
                            combo.SelectedItem = item;
                            return;
                        }
                    }
                }
                return;
            case CheckBox check:
                check.IsChecked = value is true || (value is not null and not DBNull &&
                    Convert.ToInt64(value, CultureInfo.InvariantCulture) != 0);
                return;
            case TextBlock block:
                block.Text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
                return;
        }
    }

    /// <summary>The selected row of a list box (or combo) filled from a query.</summary>
    public DataRowView? SelectedRow(string name)
        => (FindControl(name) as ListBox)?.SelectedItem as DataRowView
           ?? (FindControl(name) as ComboBox)?.SelectedItem as DataRowView;

    public void RefreshCombo(string name, bool force = true)
    {
        if (FindControl(name) is DbComboBox combo)
            combo.RefreshItems(force);
    }

    public AccessForm? SubForm(string name)
    {
        string wanted = Normalize(name);
        foreach (var pair in _subforms)
            if (Normalize(pair.Key) == wanted)
                return pair.Value.Form;
        return null;
    }

    public object? SelectedListItem(string name)
    {
        if (FindControl(name) is TextBlock block)
        {
            if (block.DataContext is DataRowView row)
                return row;
            if (block.DataContext is ListBox list && list.SelectedItem is DataRowView row2)
                return row2;
        }
        return null;
    }

    public void SetCaptionOf(string name, string text)
    {
        if (FindControl(name) is TextBlock block)
            block.Text = text;
        else if (FindControl(name) is ContentControl content)
            content.Content = text;
    }

    public void SetListSource(string name, string sql)
    {
        if (FindControl(name) is not ListBox list)
            return;
        var table = Db.Connection.Query(Sql.Translate(sql));
        list.ItemsSource = table.DefaultView;
        list.DisplayMemberPath = table.Columns.Count > 1 ? table.Columns[1].ColumnName : table.Columns[0].ColumnName;
    }

    public void SetControlVisible(string name, bool visible)
    {
        if (FindControl(name) is { } element)
            element.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
    }

    public void SetControlEnabled(string name, bool enabled)
    {
        if (FindControl(name) is { } element)
            element.IsEnabled = enabled;
    }

    // ---------------------------------------------------------------- events

    private void RaiseClick(ControlModel c) => Invoke(() => Logic?.Click(this, c));
    private void RaiseDblClick(ControlModel c) => Invoke(() => Logic?.DblClick(this, c));
    private void RaiseAfterUpdate(ControlModel c) => Invoke(() => Logic?.AfterUpdate(this, c));
    private void RaiseBeforeUpdate(ControlModel c) => Invoke(() => Logic?.BeforeUpdate(this, c));
    private void RaiseChange(ControlModel c) => Invoke(() => Logic?.Change(this, c));
    private void RaiseEnter(ControlModel c) => Invoke(() => Logic?.Enter(this, c));
    private void RaiseExit(ControlModel c) => Invoke(() => Logic?.Exit(this, c));

    private  void Invoke(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            AppHelper.Log(ex);
            Warn(ex.Message);
        }
    }
}
