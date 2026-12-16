using System.Globalization;
using WpfAppBokf.Controls;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

/// <summary>Ported behaviour of frm_Verifikation.</summary>
public sealed class VerifikationLogic : FormLogicBase
{
    public override void Loaded(AccessForm form)
    {
        var trans = form.SubForm("frm_sub_Transaktion");
        if (trans?.RecordCursor != null)
        {
            trans.RecordCursor.Saved += (_, _) => UpdateSums(form);
            trans.RecordCursor.ListChanged += (_, _) => UpdateSums(form);
            trans.RecordCursor.CurrentChanged += (_, _) => UpdateSums(form);
        }
    }

    public override void Current(AccessForm form)
    {
        if (form.RecordCursor is { IsReadOnly: false, IsNew: true })
        {
            if (form.Long("Verifikation") == 0)
                form.SetField("Verifikation", Db.NextNumber("Verifikation", "Verifikation"));
            if (string.IsNullOrWhiteSpace(form.Text("transaktionsdatum")))
                form.SetField("transaktionsdatum", DateTime.Today.ToString("yyyy-MM-dd"));
            if (string.IsNullOrWhiteSpace(form.Text("Bokforingsdatum")))
                form.SetField("Bokforingsdatum", DateTime.Today.ToString("yyyy-MM-dd"));
        }
        UpdateSums(form);
    }

    public override bool BeforeSave(AccessForm form, SavingEventArgs e)
    {
        long number = form.Long("Verifikation");
        if (number <= 0)
            return true;

        var (debet, credit) = Verifikat.Sums(number);
        if (Math.Abs(debet - credit) > 0.004)
        {
            FormViewBase.Warn(
                "Debet måste vara lika med kredit.\n" +
                $"Debet är nu {debet:N2} och kredit {credit:N2}.");
            form.SetField("DebetKr", 0.0);
            form.SetField("KreditKr", 0.0);
            e.Cancel = true;
            return false;
        }

        if (Math.Abs(form.Double("DebetKr") - debet) > 0.004)
            form.SetField("DebetKr", debet);
        if (Math.Abs(form.Double("KreditKr") - credit) > 0.004)
            form.SetField("KreditKr", credit);
        return true;
    }

    public override void AfterUpdate(AccessForm form, ControlModel control)
    {
        if (FormViewBase.Normalize(control.Name) == "kundnummer")
            form.RefreshCombo("Fakturanr");
    }

    public override void Click(AccessForm form, ControlModel control)
    {
        switch (FormViewBase.Normalize(control.Name))
        {
            case "cmdny":
                NewFromTemplate(form);
                break;
            case "cmdedit":
                string mall = form.ControlText("cmbMall");
                if (string.IsNullOrWhiteSpace(mall))
                {
                    FormViewBase.Warn("Välj en mall först.");
                    return;
                }
                AccessApp.OpenForm("frm_MallVerifikat", "Kortkod=" + Sql.Literal(mall));
                break;
            case "cmdkonto":
                AccessApp.OpenForm("frm_valj_konto");
                break;
        }
    }

    private static void NewFromTemplate(AccessForm form)
    {
        string mall = form.ControlText("cmbMall");
        if (string.IsNullOrWhiteSpace(mall))
        {
            FormViewBase.Warn("Välj en verifikatsmall först.");
            return;
        }

        var date = Prompt.Date("Nya verifikat", "Ange transaktionsdatum:", DateTime.Today);
        if (date == null)
            return;

        var template = LogicQuery.Row("SELECT * FROM MallVerifikat WHERE Kortkod=@m LIMIT 1", mall);
        double belopp = LogicQuery.Double(template, "Belopp100Proc");
        double? amount = Prompt.Amount("Nya verifikat", $"Ange belopp för mallen {mall}:", belopp);
        if (amount == null)
            return;

        Verifikat.CreateFromMall(mall, date.Value, amount.Value);
        form.Requery();
    }

    private static void UpdateSums(AccessForm form)
    {
        if (form.RecordCursor is not { IsReadOnly: false })
            return;
        long number = form.Long("Verifikation");
        if (number <= 0)
            return;
        var (debet, credit) = Verifikat.Sums(number);
        if (Math.Abs(form.Double("DebetKr") - debet) > 0.004)
            form.SetField("DebetKr", debet);
        if (Math.Abs(form.Double("KreditKr") - credit) > 0.004)
            form.SetField("KreditKr", credit);
    }
}

/// <summary>Ported behaviour of frm_sub_Transaktion.</summary>
public sealed class TransaktionLogic : FormLogicBase
{
    public override bool BeforeSave(AccessForm form, SavingEventArgs e)
    {
        long number = form.Long("Verifikation");
        if (number == 0)
        {
            number = Convert.ToInt64(AccessApp.ResolveField("frm_Verifikation", "Verifikation") ?? 0L, CultureInfo.InvariantCulture);
            if (number == 0)
            {
                FormViewBase.Warn("Välj ett verifikat innan transaktioner registreras.");
                e.Cancel = true;
                return false;
            }
            form.SetField("Verifikation", number);
        }

        if (form.Long("Radnummer") == 0)
            form.SetField("Radnummer", Db.NextNumber("Transaktion", "Radnummer", "Verifikation=@p0", number));
        return true;
    }
}

/// <summary>Radnummer defaults for the template sub forms.</summary>
public sealed class MallTransaktionLogic : FormLogicBase
{
    public override bool BeforeSave(AccessForm form, SavingEventArgs e)
    {
        string mall = form.Text("Kortkod");
        if (string.IsNullOrWhiteSpace(mall))
        {
            mall = Convert.ToString(AccessApp.ResolveField("frm_MallVerifikat", "Kortkod"), CultureInfo.InvariantCulture) ?? "";
            if (mall.Length > 0)
                form.SetText("Kortkod", mall);
        }

        if (form.Long("Radnummer") == 0 && mall.Length > 0)
            form.SetField("Radnummer", Db.NextNumber("MallTransaktioner", "Radnr", "Kortkod=@p0", mall));
        return true;
    }
}

/// <summary>Ported behaviour of frm_sub_Kontaktperson.</summary>
public sealed class KontaktpersonLogic : FormLogicBase
{
    public override void Current(AccessForm form)
    {
        if (form.RecordCursor is not { IsReadOnly: false, IsNew: true })
            return;
        if (form.Long("Radnummer") != 0)
            return;
        long kund = form.Long("Kundnummer");
        if (kund == 0)
            kund = Convert.ToInt64(AccessApp.ResolveField("frm_Kund", "Kundnummer") ?? 0L, CultureInfo.InvariantCulture);
        if (kund > 0)
        {
            form.SetField("Kundnummer", kund);
            form.SetField("Radnummer", Db.NextNumber("Kontaktperson_Kund", "Radnummer", "Kundnummer=@p0", kund));
        }
    }
}

/// <summary>Ported behaviour of frm_Kund.</summary>
public sealed class KundLogic : FormLogicBase
{
    public override void Current(AccessForm form)
    {
        if (form.RecordCursor is not { IsReadOnly: false, IsNew: true })
            return;
        if (form.Long("Kundnummer") == 0)
            form.SetField("Kundnummer", Db.NextNumber("Kund", "Kundnummer"));
    }
}

/// <summary>Ported behaviour of frm_Projekt.</summary>
public sealed class ProjektLogic : FormLogicBase
{
    public override void Current(AccessForm form)
    {
        if (form.RecordCursor is { IsReadOnly: false, IsNew: true } && form.Long("Projektnr") == 0)
            form.SetField("Projektnr", Db.NextNumber("Projekt", "Projektnr"));
        form.RefreshCombo("ErReferens");
    }
}
