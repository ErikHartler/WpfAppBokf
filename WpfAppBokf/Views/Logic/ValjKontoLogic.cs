using System.Globalization;
using System.Windows;
using WpfAppBokf.Controls;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

/// <summary>Ported behaviour of frm_valj_konto.</summary>
public sealed class ValjKontoLogic : FormLogicBase
{
    public override void Loaded(AccessForm form)
    {
        form.SetListSource("List_konto", "SELECT Konto, Benamning FROM Konto ORDER BY Konto");
    }

    public override void Click(AccessForm form, ControlModel control)
    {
        switch (FormViewBase.Normalize(control.Name))
        {
            case "cmdsearch":
                Search(form);
                break;
            case "cmdselect":
                Select(form);
                break;
        }
    }

    public override void DblClick(AccessForm form, ControlModel control)
    {
        if (FormViewBase.Normalize(control.Name) == "listkonto")
            Select(form);
    }

    private static void Search(AccessForm form)
    {
        string text = form.ControlText("Text_konto_search").Trim();
        string sql = "SELECT Konto, Benamning FROM Konto";
        if (text.Length > 0)
            sql += " WHERE Benamning LIKE " + Sql.Literal("%" + text + "%") + " OR Konto LIKE " + Sql.Literal(text + "%");
        sql += " ORDER BY Konto";
        form.SetListSource("List_konto", sql);
    }

    private static void Select(AccessForm form)
    {
        if (form.SelectedRow("List_konto") is not { } row || !row.DataView.Table!.Columns.Contains("Konto"))
            return;
        string konto = Convert.ToString(row["Konto"], CultureInfo.InvariantCulture) ?? "";
        if (konto.Length == 0)
            return;

        var target = AccessApp.FindWindow("frm_Verifikation");
        var trans = target?.Form.SubForm("frm_sub_Transaktion");
        if (trans != null)
        {
            trans.SetField("Konto", konto);
            trans.Commit();
        }
        Window.GetWindow(form)?.Close();
    }
}
