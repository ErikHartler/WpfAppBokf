using System.Globalization;
using WpfAppBokf.Controls;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

public sealed class MomsrapportLogic : FormLogicBase
{
    public override void Click(AccessForm form, ControlModel control)
    {
        string name = FormViewBase.Normalize(control.Name);
        if (name is "cmdprint" or "listmoms")
            Print(form);
    }

    public override void DblClick(AccessForm form, ControlModel control)
    {
        if (FormViewBase.Normalize(control.Name) == "listmoms")
            Print(form);
    }

    private static void Print(AccessForm form)
    {
        if (form.SelectedRow("ListMoms") is not { } row ||
            !row.DataView.Table!.Columns.Contains("MomsperiodStart"))
        {
            FormViewBase.Warn("Välj en momsperiod först.");
            return;
        }
        string start = Convert.ToString(row["MomsperiodStart"], CultureInfo.InvariantCulture) ?? "";
        AccessApp.OpenReport("rpt_momsdeklaration", "MomsperiodStart=" + Sql.Literal(start));
    }
}
