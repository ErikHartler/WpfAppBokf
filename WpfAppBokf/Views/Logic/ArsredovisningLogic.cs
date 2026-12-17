using WpfAppBokf.Controls;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

/// <summary>Ported behaviour of frm_Arsredovisning.</summary>
public sealed class ArsredovisningLogic : FormLogicBase
{
    public override void Click(AccessForm form, ControlModel control)
    {
        switch (FormViewBase.Normalize(control.Name))
        {
            case "cmdarsredovrad":
                RunQuery("vHuvudBokOversiktPerDeklRad");
                break;
            case "cmdperarsredokonto":
                RunQuery("vHuvudBokOversiktPerDeklRadKonto");
                break;
            case "cmdperskattekonto":
                RunQuery("vHuvudBokOversiktPerSkattekonto");
                break;
            case "cmddebetminuskredit":
                bool any = false;
                foreach (string? name in new[]
                         {
                             "q_debet_minus_kredit", "q_ver_olika_deb_kredit", "q_ver_trans_deb_kred_difference",
                             "q_konto_debetochkredit", "q_transaktion_debetochkredit"
                         })
                    any |= RunQuery(name, quiet: true);
                if (!any)
                    FormViewBase.Warn("Kontrollfrågorna finns inte i den konverterade databasen.");
                break;
        }
    }

    private static bool RunQuery(string name, bool quiet = false)
    {
        if (Db.Connection.Scalar("SELECT type FROM sqlite_master WHERE name=@n COLLATE NOCASE", name) is not string)
        {
            if (!quiet)
                FormViewBase.Warn($"Frågan '{name}' är inte konverterad.");
            return false;
        }
        AccessApp.OpenQuery(name);
        return true;
    }
}
