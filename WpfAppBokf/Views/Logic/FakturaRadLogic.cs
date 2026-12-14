using System.Globalization;
using WpfAppBokf.Controls;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

/// <summary>Ported behaviour of frm_sub_Fakturarader.</summary>
public sealed class FakturaRadLogic : FormLogicBase
{
    public override bool BeforeSave(AccessForm form, SavingEventArgs e)
    {
        long faktura = form.Long("Fakturanummer");
        if (faktura == 0)
        {
            faktura = Convert.ToInt64(AccessApp.ResolveField("frm_Faktura", "Fakturanummer") ?? 0L, CultureInfo.InvariantCulture);
            if (faktura == 0)
            {
                FormViewBase.Warn("Välj en faktura innan fakturarader registreras.");
                e.Cancel = true;
                return false;
            }
            form.SetField("Fakturanummer", faktura);
        }

        if (form.Long("Radnummer") == 0)
            form.SetField("Radnummer", Db.NextNumber("Fakturarad", "Radnummer", "Fakturanummer=@p0", faktura));

        double antal = form.Double("Antal");
        double pris = form.Double("Enhetspris");
        if (antal != 0 || pris != 0)
            form.SetField("SummaKr", Verifikat.Round(antal * pris));
        return true;
    }

    public override void AfterUpdate(AccessForm form, ControlModel control)
    {
        string name = FormViewBase.Normalize(control.Name);
        if (name is "antal" or "enhetspris")
            form.SetField("SummaKr", Verifikat.Round(form.Double("Antal") * form.Double("Enhetspris")));
    }
}
