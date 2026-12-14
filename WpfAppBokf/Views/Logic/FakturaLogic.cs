using System.Globalization;
using WpfAppBokf.Controls;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

/// <summary>Ported behaviour of frm_Faktura.</summary>
public sealed class FakturaLogic : FormLogicBase
{
    private const string FormName = "frm_Faktura";

    public override void Loaded(AccessForm form)
    {
        var rows = form.SubForm("Fakturarader");
        if (rows?.Cursor != null)
        {
            rows.Cursor.Saved += (_, _) => UpdateTotals(form);
            rows.Cursor.ListChanged += (_, _) => UpdateTotals(form);
            rows.Cursor.CurrentChanged += (_, _) => UpdateTotals(form);
        }
    }

    public override void Current(AccessForm form)
    {
        if (form.Cursor is { IsReadOnly: false, IsNew: true })
        {
            if (form.Long("Fakturanummer") == 0)
                form.SetField("Fakturanummer", Db.NextNumber("Faktura", "Fakturanummer"));
            if (string.IsNullOrWhiteSpace(form.Text("Fakturadatum")))
                form.SetField("Fakturadatum", DateTime.Today.ToString("yyyy-MM-dd"));
            if (form.Double("Momssats") == 0)
                form.SetField("Momssats", 25.0);
        }

        form.RefreshCombo("Projekt");

        var number = form.Long("Fakturanummer");
        var booked = number > 0 && Db.Count("Verifikation", "Fakturanr=@p0", number) > 0;
        form.SetCaptionOf("EtikettBokf", booked ? "Bokförd" : "Ej bokförd");

        UpdateTotals(form);
    }

    public override bool BeforeSave(AccessForm form, SavingEventArgs e)
    {
        UpdateTotals(form);
        return true;
    }

    public override void AfterUpdate(AccessForm form, ControlModel control)
    {
        switch (FormViewBase.Normalize(control.Name))
        {
            case "kundnummer":
                FillFromKund(form, form.Long("Kundnummer"), "");
                break;
            case "kundnamn":
                FillFromKund(form, 0, form.Text("Kundnamn"));
                break;
        }
    }

    public override void Change(AccessForm form, ControlModel control)
    {
        if (FormViewBase.Normalize(control.Name) != "projekt")
            return;
        var projekt = form.Text("Projekt");
        if (string.IsNullOrWhiteSpace(projekt))
            return;
        var row = LogicQuery.Row(
            "SELECT * FROM Projekt WHERE upper(Kod)=upper(@k) AND Kundnr=@kn LIMIT 1",
            projekt, form.Long("Kundnummer"));
        if (row == null)
            return;

        var referens = LogicQuery.Text(row, "VarReferens");
        if (referens.Length > 0)
        {
            var personal = LogicQuery.Row(
                "SELECT Fornamn, Efternamn FROM Personal WHERE Signatur=@s LIMIT 1", referens);
            var name = (LogicQuery.Text(personal, "Fornamn") + " " + LogicQuery.Text(personal, "Efternamn")).Trim();
            if (name.Length > 0)
                form.SetText("VarReferens", name);
        }

        var erReferens = LogicQuery.Long(row, "ErReferens");
        if (erReferens > 0)
        {
            var kontakt = LogicQuery.Row(
                "SELECT Fornamn, Efternamn FROM Kontaktperson_Kund WHERE Kundnummer=@kn AND Radnummer=@r LIMIT 1",
                form.Long("Kundnummer"), erReferens);
            if (!string.IsNullOrWhiteSpace(LogicQuery.Text(kontakt, "Fornamn")))
                form.SetText("ErRefForN", LogicQuery.Text(kontakt, "Fornamn"));
            if (!string.IsNullOrWhiteSpace(LogicQuery.Text(kontakt, "Efternamn")))
                form.SetText("ErRefEfterN", LogicQuery.Text(kontakt, "Efternamn"));
        }
    }

    public override void Click(AccessForm form, ControlModel control)
    {
        switch (FormViewBase.Normalize(control.Name))
        {
            case "cmdgodkann":
                Approve(form);
                break;
            case "cmdprojekt":
                AccessApp.OpenForm("frm_Projekt", "Kundnr=" + form.Long("Kundnummer").ToString(CultureInfo.InvariantCulture));
                break;
            case "cmdradantal":
                var count = Db.Count("Fakturarad", "Fakturanummer=@p0", form.Long("Fakturanummer"));
                FormViewBase.Info($"Fakturan {form.Long("Fakturanummer")} har {count} fakturarader.");
                break;
            case "cmdprint":
                if (string.IsNullOrWhiteSpace(form.Text("Utskriftsdatum")))
                    form.SetField("Utskriftsdatum", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                form.Commit();
                AccessApp.OpenReport("rpt_Faktura");
                break;
        }
    }

    private static void FillFromKund(AccessForm form, long kundnummer, string kundnamn)
    {
        var row = kundnummer > 0
            ? LogicQuery.Row("SELECT * FROM Kund WHERE Kundnummer=@n LIMIT 1", kundnummer)
            : LogicQuery.Row("SELECT * FROM Kund WHERE Kundnamn=@n LIMIT 1", kundnamn);
        if (row == null)
            return;

        var date = form.Date("Fakturadatum") ?? DateTime.Today;
        var days = LogicQuery.Long(row, "Forfallodagar");

        form.SetField("Kundnummer", LogicQuery.Long(row, "Kundnummer"));
        form.SetText("Kundnamn", LogicQuery.Text(row, "Kundnamn"));
        form.SetText("Box", LogicQuery.Text(row, "Box"));
        form.SetText("Postnummer", LogicQuery.Text(row, "Postnummer"));
        form.SetText("Ort", LogicQuery.Text(row, "Ort"));
        form.SetField("Forfallodatum", date.AddDays(days).ToString("yyyy-MM-dd"));
        form.SetText("ErRefForN", LogicQuery.Text(row, "KontPersFornamn"));
        form.SetText("ErRefEfterN", LogicQuery.Text(row, "KontPersEfternamn"));
    }

    private static void Approve(AccessForm form)
    {
        var number = form.Long("Fakturanummer");
        if (number == 0)
        {
            FormViewBase.Warn("Spara fakturan innan den godkänns.");
            return;
        }

        if (Db.Count("Verifikation", "Fakturanr=@p0", number) > 0)
        {
            AccessApp.OpenForm("frm_Verifikation", "Fakturanr=" + number.ToString(CultureInfo.InvariantCulture));
            return;
        }

        if (!FormViewBase.Confirm("Vill du skapa verifikat av denna faktura?"))
            return;

        form.Commit();
        UpdateTotals(form);
        var total = form.Double("BeloppInklMomsKr");
        var moms = form.Double("MomsKr");
        var date = form.Date("Fakturadatum") ?? DateTime.Today;
        form.SetField("Utskriftsdatum", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

        Verifikat.CreateKundfaktura(total, moms, date, number, form.Long("Kundnummer"));
        form.SetCaptionOf("EtikettBokf", "Bokförd");
        FormViewBase.Info($"Verifikat skapat för faktura {number}.");
    }

    private static void UpdateTotals(AccessForm form)
    {
        if (form.Cursor is not { IsReadOnly: false })
            return;
        var number = form.Long("Fakturanummer");
        if (number <= 0)
            return;
        var sum = Db.Sum("Fakturarad", "SummaKr", "Fakturanummer=@p0", number);
        var moms = sum * form.Double("Momssats") / 100.0;
        SetAmount(form, "BeloppExklMoms", Verifikat.Round(sum));
        SetAmount(form, "MomsKr", Verifikat.Round(moms));
        SetAmount(form, "BeloppInklMomsKr", Verifikat.Round(sum + moms));
    }

    private static void SetAmount(AccessForm form, string field, double value)
    {
        if (Math.Abs(form.Double(field) - value) > 0.004)
            form.SetField(field, value);
    }
}

/// <summary>Ported behaviour of frm_sub_Fakturarader.</summary>
public sealed class FakturaRadLogic : FormLogicBase
{
    public override bool BeforeSave(AccessForm form, SavingEventArgs e)
    {
        var faktura = form.Long("Fakturanummer");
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

        var antal = form.Double("Antal");
        var pris = form.Double("Enhetspris");
        if (antal != 0 || pris != 0)
            form.SetField("SummaKr", Verifikat.Round(antal * pris));
        return true;
    }

    public override void AfterUpdate(AccessForm form, ControlModel control)
    {
        var name = FormViewBase.Normalize(control.Name);
        if (name is "antal" or "enhetspris")
            form.SetField("SummaKr", Verifikat.Round(form.Double("Antal") * form.Double("Enhetspris")));
    }
}
