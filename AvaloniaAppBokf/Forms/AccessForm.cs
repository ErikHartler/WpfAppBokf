using System.Data;
using System.Globalization;
using AvaloniaAppBokf.Forms;
using WpfAppBokf.Data;
using WpfAppBokf.Views.Logic;

namespace WpfAppBokf.Views;

/// <summary>Access form state shared with the Avalonia renderer and ported form logic.</summary>
public sealed class AccessForm
{
    private readonly Dictionary<string, AccessForm> _subforms = new(StringComparer.OrdinalIgnoreCase);
    private bool _logicStarted;

    public FormModel Model { get; }
    public IFormLogic? Logic { get; }
    public RecordCursor? RecordCursor { get; }
    public DataRowView? Row => RecordCursor?.Current;
    public string FormCaption { get; private set; }
    public AccessFormView? View { get; private set; }
    public event EventHandler? ChangesChanged;
    public bool HasPendingChanges => RecordCursor?.HasChanges == true || _subforms.Values.Any(form => form.HasPendingChanges);

    public AccessForm(FormModel model)
    {
        Model = model;
        FormCaption = string.IsNullOrWhiteSpace(model.Caption) ? model.Name : model.Caption;
        Logic = FormLogicRegistry.For(model.Name);
        string? table = string.IsNullOrWhiteSpace(model.RecordSource) ? null : Db.TableOf(model.RecordSource);
        bool readOnly = !model.AllowEdits || table == null;
        if (!string.IsNullOrWhiteSpace(model.RecordSource))
        {
            RecordCursor = new RecordCursor(model.RecordSource, table, null, readOnly, model.AllowAdditions);
            RecordCursor.Saving += (_, args) =>
            {
                if (Logic?.BeforeSave(this, args) == false)
                    args.Cancel = true;
            };
            RecordCursor.CurrentChanged += (_, _) =>
            {
                if (_logicStarted)
                    Logic?.Current(this);
                View?.RenderCurrent();
            };
            RecordCursor.ListChanged += (_, _) => ChangesChanged?.Invoke(this, EventArgs.Empty);
            RecordCursor.Load();
        }
    }

    public void AttachView(AccessFormView view)
    {
        View = view;
        if (_logicStarted)
            return;
        _logicStarted = true;
        Logic?.Loaded(this);
        Logic?.Current(this);
    }

    public void AttachSubform(string controlName, AccessForm subform)
    {
        _subforms[controlName] = subform;
        subform.ChangesChanged += (_, _) => ChangesChanged?.Invoke(this, EventArgs.Empty);
    }

    public AccessForm? SubForm(string name)
    {
        if (_subforms.TryGetValue(name, out AccessForm? form))
            return form;
        return _subforms.Values.FirstOrDefault(candidate =>
            string.Equals(candidate.Model.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    public string? ResolveField(string name)
    {
        var row = Row;
        if (row == null) return null;
        string normalized = WpfAppBokf.Controls.FormViewBase.Normalize(name);
        return row.DataView.Table!.Columns.Cast<DataColumn>()
            .FirstOrDefault(column => WpfAppBokf.Controls.FormViewBase.Normalize(column.ColumnName) == normalized)?.ColumnName;
    }

    public object? Field(string name)
    {
        string? column = ResolveField(name);
        if (column == null || Row == null) return null;
        return Row[column] is DBNull ? null : Row[column];
    }

    public string Text(string name) => Convert.ToString(Field(name), CultureInfo.InvariantCulture) ?? "";
    public long Long(string name) => Field(name) is { } value ? Convert.ToInt64(value, CultureInfo.InvariantCulture) : 0;
    public double Double(string name) => Field(name) is { } value ? Convert.ToDouble(value, CultureInfo.InvariantCulture) : 0;
    public DateTime? Date(string name) => DateTime.TryParse(Text(name), CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date) ? date : null;

    public void SetField(string name, object? value)
    {
        string? column = ResolveField(name);
        if (column == null || Row == null) return;
        Row[column] = value ?? DBNull.Value;
        View?.RefreshBoundControls();
        ChangesChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SetText(string name, string? value) => SetField(name, value);
    public void Commit() => SavePendingChanges();

    public bool SavePendingChanges()
    {
        if (RecordCursor?.HasChanges == true && !RecordCursor.Commit())
            return false;
        foreach (AccessForm subform in _subforms.Values)
            if (!subform.SavePendingChanges())
                return false;
        ChangesChanged?.Invoke(this, EventArgs.Empty);
        return true;
    }

    public void Requery() => RecordCursor?.Requery();
    public void ApplyWhereSql(string? where) => RecordCursor?.ApplyFilter(string.IsNullOrWhiteSpace(where) ? null : where);
    public void SetCaption(string caption)
    {
        FormCaption = caption;
        View?.SetCaption(caption);
    }
    public void SetCaptionOf(string name, string text) => View?.SetCaptionOf(name, text);
    public void RefreshCombo(string name, bool force = true) => View?.RefreshCombo(name);
    public string ControlText(string name) => Convert.ToString(ControlValue(name), CultureInfo.InvariantCulture) ?? "";
    public object? ControlValue(string name) => View?.ControlValue(name) ?? Field(name);
    public void SetControlValue(string name, object? value) => View?.SetControlValue(name, value);
    public DataRowView? SelectedRow(string name) => View?.SelectedRow(name);
    public void SetListSource(string name, string sql) => View?.SetListSource(name, sql);
    public void Close() => View?.CloseWindow();
}
