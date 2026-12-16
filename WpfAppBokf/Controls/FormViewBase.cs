using System.Data;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfAppBokf.Data;

namespace WpfAppBokf.Controls;

/// <summary>Base class for all converted Access forms.</summary>
public abstract class FormViewBase : UserControl
{
    private ListBox? _list;
    private double _headerHeight;
    private double _detailHeight;
    private double _footerHeight;

    public RecordCursor? RecordCursor { get; private set; }
    public event EventHandler? ChangesChanged;
    public bool HasNavigation { get; protected set; } = true;
    public bool IsContinuous { get; private set; }
    public string FormCaption { get; protected set; } = "";
    public double FormWidth { get; protected set; } = 400;
    public double FormHeight { get; protected set; } = 200;

    public virtual double PreferredWidth => FormWidth;
    public virtual double PreferredHeight => FormHeight;

    protected abstract string RecordSource { get; }
    protected virtual string? TableName => null;
    protected virtual string[]? KeyFields => null;
    protected virtual bool ReadOnly => false;
    protected virtual bool AllowAdditions => true;

    /// <summary>Raised after the current record (or a new blank record) becomes current.</summary>
    protected virtual void OnCurrent() { }

    /// <summary>Raised just before a record is written back to the database.</summary>
    protected virtual void OnBeforeSave(SavingEventArgs e) { }

    /// <summary>Called once after the form has been loaded.</summary>
    protected virtual void OnFormLoaded() { }

    protected void InitializeForm()
    {
        if (string.IsNullOrWhiteSpace(RecordSource))
        {
            // Unbound form (typically a search or picker dialog).
            OnFormLoaded();
            return;
        }
        RecordCursor = new RecordCursor(RecordSource, TableName, KeyFields, ReadOnly, AllowAdditions);
        RecordCursor.CurrentChanged += (_, _) => PushCurrent();
        RecordCursor.Saving += (_, e) => OnBeforeSave(e);
        RecordCursor.ListChanged += (_, _) =>
        {
            SyncListItems();
            RaiseChangesChanged();
        };
        RecordCursor.Load();
        if (_list != null)
            _list.ItemsSource = RecordCursor.View;
        PushCurrent();
        OnFormLoaded();
    }

    protected void InitContinuous(ListBox list, double headerHeight, double detailHeight, double footerHeight, int rowCount)
    {
        IsContinuous = true;
        _list = list;
        _headerHeight = headerHeight;
        _detailHeight = detailHeight;
        _footerHeight = footerHeight;
        list.SelectionChanged += ListSelectionChanged;
        SetListHeight(headerHeight + detailHeight * rowCount + footerHeight);
        InitializeForm();
    }

    protected void InitUnbound()
    {
        OnFormLoaded();
    }

    public void FitListToHeight(double height)
    {
        if (IsContinuous && _list != null)
            SetListHeight(Math.Max(_detailHeight, height - 4));
    }

    private void SetListHeight(double total)
    {
        if (_list == null)
            return;
        double listHeight = Math.Max(_detailHeight, total - _headerHeight - _footerHeight);
        _list.Height = listHeight;
        if (Content is FrameworkElement root)
            root.Height = _headerHeight + listHeight + _footerHeight;
        FormHeight = _headerHeight + listHeight + _footerHeight;
    }

    private void PushCurrent()
    {
        DataContext = RecordCursor?.Current;
        if (_list != null && RecordCursor?.Current != null && !ReferenceEquals(_list.SelectedItem, RecordCursor.Current))
            _list.SelectedItem = RecordCursor.Current;
        OnCurrent();
    }

    private void SyncListItems()
    {
        if (_list != null && !ReferenceEquals(_list.ItemsSource, RecordCursor?.View))
            _list.ItemsSource = RecordCursor?.View;
    }

    private void ListSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_list?.SelectedItem is DataRowView row)
            RecordCursor?.SetPositionFromRow(row);
    }

    /// <summary>Applies an Access style WHERE clause (translated to SQLite).</summary>
    public void ApplyWhere(string? where)
    {
        if (RecordCursor == null)
            return;
        if (string.IsNullOrWhiteSpace(where))
        {
            RecordCursor.ApplyFilter(null);
            return;
        }
        string translated = Sql.Translate(where);
        RecordCursor.ApplyFilter(translated);
    }

    /// <summary>Applies an already translated SQLite WHERE clause (no translation).</summary>
    public void ApplyWhereSql(string? where)
    {
        if (RecordCursor == null)
            return;
        RecordCursor.ApplyFilter(string.IsNullOrWhiteSpace(where) ? null : where);
    }

    public void Requery() => RecordCursor?.Requery();

    public virtual bool HasPendingChanges => RecordCursor?.HasChanges == true;

    public virtual bool SavePendingChanges() => RecordCursor?.Commit() ?? true;

    public void Commit() => SavePendingChanges();

    protected void RaiseChangesChanged() => ChangesChanged?.Invoke(this, EventArgs.Empty);

    public void SetCaption(string caption)
    {
        FormCaption = caption;
        if (Parent is Window window)
            window.Title = caption;
        else if (Window.GetWindow(this) is { } w)
            w.Title = caption;
    }

    /// <summary>Accent/case tolerant field lookup on the current record.</summary>
    public object? Field(string name)
    {
        var row = RecordCursor?.Current;
        if (row == null)
            return null;
        string? column = FindColumn(row, name);
        if (column == null)
            return null;
        object value = row[column];
        return value is DBNull ? null : value;
    }

    public string Text(string name) => Convert.ToString(Field(name), CultureInfo.InvariantCulture) ?? "";

    public long Long(string name) => Field(name) is { } v ? Convert.ToInt64(v, CultureInfo.InvariantCulture) : 0;

    public double Double(string name) => Field(name) is { } v ? Convert.ToDouble(v, CultureInfo.InvariantCulture) : 0;

    public DateTime? Date(string name)
    {
        string s = Text(name);
        if (string.IsNullOrWhiteSpace(s))
            return null;
        return DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;
    }

    public void SetField(string name, object? value)
    {
        var row = RecordCursor?.Current;
        if (row == null)
            return;
        string? column = FindColumn(row, name);
        if (column == null)
            return;
        row[column] = value ?? DBNull.Value;
    }

    public void SetText(string name, string? value) => SetField(name, string.IsNullOrEmpty(value) ? DBNull.Value : value);

    private static string? FindColumn(DataRowView row, string name)
    {
        string wanted = Normalize(name);
        foreach (DataColumn c in row.DataView.Table.Columns)
        {
            if (string.Equals(c.ColumnName, name, StringComparison.OrdinalIgnoreCase))
                return c.ColumnName;
        }
        foreach (DataColumn c in row.DataView.Table.Columns)
        {
            if (Normalize(c.ColumnName) == wanted)
                return c.ColumnName;
        }
        return null;
    }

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

    public static void Info(string message) => MessageBox.Show(message, "Administration", MessageBoxButton.OK, MessageBoxImage.Information);
    public static void Warn(string message) => MessageBox.Show(message, "Administration", MessageBoxButton.OK, MessageBoxImage.Warning);

    public static bool Confirm(string message) =>
        MessageBox.Show(message, "Administration", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

    public static Brush BrushFromAccess(string? value)
    {
        if (!string.IsNullOrWhiteSpace(value) &&
            long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out long ole))
        {
            if (ole < 0)
            {
                return ole switch
                {
                    -2147483633 => new SolidColorBrush(Color.FromRgb(0xF0, 0xF0, 0xF0)),
                    -2147483630 => Brushes.Black,
                    -2147483643 => Brushes.White,
                    -2147483635 => Brushes.White,
                    _ => new SolidColorBrush(Color.FromRgb(0xF0, 0xF0, 0xF0)),
                };
            }
            // Access stores colours as 0x00BBGGRR.
            byte r = (byte)((ole >> 16) & 0xFF);
            byte g = (byte)((ole >> 8) & 0xFF);
            byte b = (byte)(ole & 0xFF);
            return new SolidColorBrush(Color.FromRgb(r, g, b));
        }
        return Brushes.Transparent;
    }
}
