using System.Data;
using WpfHelpers.Controls;
using WpfHelpers.Data;

namespace WpfHelpers.Views;

/// <summary>Hand-written behaviour for a converted Access form.</summary>
public interface IFormLogic
{
    /// <summary>Called once after the form (and its cursor) has been loaded.</summary>
    void Loaded(AccessForm form);

    /// <summary>Called whenever the current record changes.</summary>
    void Current(AccessForm form);

    /// <summary>Called just before the current record is written back.</summary>
    bool BeforeSave(AccessForm form, SavingEventArgs e);

    void Click(AccessForm form, ControlModel control);
    void DblClick(AccessForm form, ControlModel control);
    void AfterUpdate(AccessForm form, ControlModel control);
    void BeforeUpdate(AccessForm form, ControlModel control);
    void Change(AccessForm form, ControlModel control);
    void Enter(AccessForm form, ControlModel control);
    void Exit(AccessForm form, ControlModel control);
}

/// <summary>Convenience base class with no-op implementations.</summary>
public abstract class FormLogicBase : IFormLogic
{
    public virtual void Loaded(AccessForm form) { }
    public virtual void Current(AccessForm form) { }
    public virtual bool BeforeSave(AccessForm form, SavingEventArgs e) => true;
    public virtual void Click(AccessForm form, ControlModel control) { }
    public virtual void DblClick(AccessForm form, ControlModel control) { }
    public virtual void AfterUpdate(AccessForm form, ControlModel control) { }
    public virtual void BeforeUpdate(AccessForm form, ControlModel control) { }
    public virtual void Change(AccessForm form, ControlModel control) { }
    public virtual void Enter(AccessForm form, ControlModel control) { }
    public virtual void Exit(AccessForm form, ControlModel control) { }

    protected static long NextNumber(string table, string column, string? where = null)
        => Db.NextNumber(table, column, where);

    protected static double Sum(string table, string column, string? where = null)
        => Db.Sum(table, column, where);

    protected static long Count(string table, string? where = null)
        => Db.Count(table, where);

    protected static object? Lookup(string column, string table, string? where = null)
        => Db.Lookup(column, table, where);

    protected static void Info(string message) => FormViewBase.Info(message);
    protected static void Warn(string message) => FormViewBase.Warn(message);
    protected static bool Confirm(string message) => FormViewBase.Confirm(message);

    protected static object? Value(DataRowView row, string column)
    {
        if (row == null)
            return null;
        string name = FormViewBase.Normalize(column);
        foreach (DataColumn c in row.DataView.Table!.Columns)
        {
            if (FormViewBase.Normalize(c.ColumnName) == name)
                return row[c.ColumnName] is DBNull ? null : row[c.ColumnName];
        }
        return null;
    }
}
