using System.Data;
using WpfAppBokf.Controls;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

/// <summary>Ported behaviour of frm_Menyval_pers.</summary>
public sealed class MenyvalPersLogic : FormLogicBase
{
    public override void Click(AccessForm form, ControlModel control)
    {
        switch (FormViewBase.Normalize(control.Name))
        {
            case "cmdexecute":
                Execute(form);
                break;
            case "cmdsok":
                Search(form);
                break;
            case "cmdsortera":
                Sort(form);
                break;
        }
    }

    public override void DblClick(AccessForm form, ControlModel control)
    {
        if (FormViewBase.Normalize(control.Name) == "menyval")
            Execute(form);
    }

    private static void Execute(AccessForm form)
    {
        string report = form.Text("report");
        string target = form.Text("form");
        if (!string.IsNullOrWhiteSpace(target))
            AccessApp.OpenForm(target);
        else if (!string.IsNullOrWhiteSpace(report))
            AccessApp.OpenReport(report);
    }

    private static void Search(AccessForm form)
    {
        var conditions = new List<string>();
        string menyval = form.ControlText("cmbMenyval").Trim();
        if (menyval.Length > 0)
            conditions.Add("Menyval=" + Sql.Literal(menyval));
        string meny = form.ControlText("cmbMeny").Trim();
        if (meny.Length > 0)
            conditions.Add("Meny=" + Sql.Literal(meny));

        form.ApplyWhereSql(conditions.Count == 0 ? null : string.Join(" AND ", conditions));
        form.SetControlValue("cmbMenyval", null);
        form.SetControlValue("cmbMeny", null);
    }

    private static void Sort(AccessForm form)
    {
        if (form.RecordCursor == null)
            return;
        var fields = new (string Control, string Check, string Column)[]
        {
            ("cmbSortMenyval", "cb_Menyval", "Menyval"),
            ("cmbSortMeny", "cb_Meny", "Meny"),
            ("cmbSortTimes", "cb_Times", "AnvandAntal"),
            ("cmbSortUsed", "cb_Used", "AnvandSenast")
        };
        var order = fields
            .Select(f => (f.Column, Rank: FakturaUtskriftLogic.SortRank(form.ControlText(f.Control)),
                Desc: form.ControlValue(f.Check) is true))
            .Where(f => f.Rank < 99)
            .OrderBy(f => f.Rank)
            .Select(f => $"{f.Column} {(f.Desc ? "DESC" : "ASC")}")
            .ToList();
        form.RecordCursor.View.Sort = order.Count == 0 ? "" : string.Join(", ", order);
        foreach (var f in fields)
            form.SetControlValue(f.Control, null);
    }
}
