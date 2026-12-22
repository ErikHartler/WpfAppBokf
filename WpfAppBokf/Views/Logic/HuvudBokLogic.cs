using WpfAppBokf.Controls;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

/// <summary>Ported behaviour of frmHuvudBok.</summary>
public sealed class HuvudBokLogic : FormLogicBase
{
    public override void Click(AccessForm form, ControlModel control)
    {
        if (FormViewBase.Normalize(control.Name) != "cmddetalj")
            return;
        string text = form.Text("Konto");
        string konto = text.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";
        if (konto.Length == 0)
            return;
        try
        {
            var table = Db.Connection.Query(
                "SELECT * FROM q_huvudbok WHERE Konto=@k ORDER BY Verifikation, Radnummer", konto);
            AccessApp.ShowTable($"Huvudbok konto {konto}", table);
        }
        catch (Exception ex)
        {
            App.Log(ex);
            FormViewBase.Warn($"Kunde inte visa huvudboken för konto {konto}.\n\n{ex.Message}");
        }
    }
}
