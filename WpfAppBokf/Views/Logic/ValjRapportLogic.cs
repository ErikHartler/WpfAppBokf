using System.Globalization;
using WpfAppBokf.Controls;

namespace WpfAppBokf.Views.Logic;

/// <summary>Ported behaviour of frm_valj_rapport and frm_skriv_momsrapport.</summary>
public sealed class ValjRapportLogic : FormLogicBase
{
    public override void Click(AccessForm form, ControlModel control)
    {
        string name = FormViewBase.Normalize(control.Name);
        if (name is "cmdprint" or "listrapport")
            Print(form);
    }

    public override void DblClick(AccessForm form, ControlModel control)
    {
        if (FormViewBase.Normalize(control.Name) == "listrapport")
            Print(form);
    }

    private static void Print(AccessForm form)
    {
        string rapport = form.SelectedRow("ListRapport") is { } row && row.DataView.Table!.Columns.Contains("Rapport")
            ? Convert.ToString(row["Rapport"], CultureInfo.InvariantCulture) ?? ""
            : "";
        AccessApp.OpenReport("rpt_RapportRad", rapport);
    }
}
