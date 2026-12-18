using System.Globalization;
using WpfAppBokf.Controls;
using WpfAppBokf.Data;
using WpfAppBokf.Views;

namespace WpfAppBokf.Views.Logic;

public sealed class ErrorsLogic : FormLogicBase
{
    public override void Click(AccessForm form, ControlModel control)
    {
        if (FormViewBase.Normalize(control.Name) == "cmdok") form.Close();
    }
}

public sealed class InstallningarLogic : FormLogicBase
{
    public override void Loaded(AccessForm form)
    {
        if (form.RecordCursor == null) return;
        form.RecordCursor.Saved += (_, _) =>
        {
            Db.RefreshSetups();
            AccessApp.RefreshMainTitle();
        };
    }
}

public sealed class ValjKontoLogic : FormLogicBase
{
    public override void Loaded(AccessForm form) => form.SetListSource("List_konto", "SELECT Konto, Benamning FROM Konto ORDER BY Konto");

    public override void Click(AccessForm form, ControlModel control)
    {
        switch (FormViewBase.Normalize(control.Name))
        {
            case "cmdsearch":
                string text = form.ControlText("Text_konto_search").Trim();
                string sql = "SELECT Konto, Benamning FROM Konto";
                if (text.Length > 0)
                    sql += " WHERE Benamning LIKE " + Sql.Literal("%" + text + "%") + " OR Konto LIKE " + Sql.Literal(text + "%");
                form.SetListSource("List_konto", sql + " ORDER BY Konto");
                break;
            case "cmdselect":
                Select(form);
                break;
        }
    }

    public override void DblClick(AccessForm form, ControlModel control)
    {
        if (FormViewBase.Normalize(control.Name) == "listkonto") Select(form);
    }

    private static void Select(AccessForm form)
    {
        if (form.SelectedRow("List_konto") is not { } row || !row.DataView.Table!.Columns.Contains("Konto")) return;
        string account = Convert.ToString(row["Konto"], CultureInfo.InvariantCulture) ?? "";
        if (account.Length == 0) return;
        AccessApp.FindWindow("frm_Verifikation")?.Form.SubForm("frm_sub_Transaktion")?.SetField("Konto", account);
        form.Close();
    }
}
