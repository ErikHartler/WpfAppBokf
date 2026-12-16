using System.Data;
using System.Globalization;
using System.Windows;
using WpfAppBokf.Controls;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

/// <summary>Ported behaviour of frm_Faktura_ok_utskrift.</summary>
public sealed class FakturaUtskriftLogic : FormLogicBase
{
    public override void Click(AccessForm form, ControlModel control)
    {
        switch (FormViewBase.Normalize(control.Name))
        {
            case "cmdsok":
                Search(form);
                break;
            case "cmdsortera":
                Sort(form);
                break;
            case "cmdgodkann":
                Approve(form);
                break;
            case "cmdprint":
                AccessApp.OpenReport("rpt_Faktura", $"Fakturanummer={form.Long("Fakturanummer")}");
                break;
        }
    }

    private static void Search(AccessForm form)
    {
        var conditions = new List<string>();

        string number = form.ControlText("SökFakturanr").Trim();
        if (long.TryParse(number, out long n) && n > 0)
            conditions.Add($"Fakturanummer={n.ToString(CultureInfo.InvariantCulture)}");

        string kund = form.ControlText("cmbKundnamn").Trim();
        if (kund.Length > 0)
            conditions.Add("Kundnamn=" + Sql.Literal(kund));

        string date = form.ControlText("SökUtskriftsdatum").Trim();
        if (DateTime.TryParse(date, CultureInfo.GetCultureInfo("sv-SE"), DateTimeStyles.None, out var d))
            conditions.Add("substr(Utskriftsdatum,1,10)='" + d.ToString("yyyy-MM-dd") + "'");

        form.ApplyWhereSql(conditions.Count == 0 ? null : string.Join(" AND ", conditions));
        form.SetControlValue("SökFakturanr", "");
        form.SetControlValue("SökUtskriftsdatum", "");
        form.SetControlValue("cmbKundnamn", null);
    }

    private static void Sort(AccessForm form)
    {
        if (form.RecordCursor == null)
            return;

        var fields = new (string Control, string Check, string Column)[]
        {
            ("cmbSortFakturanr", "cbx_Fakturanr", "Fakturanummer"),
            ("cmbSortKundnamn", "cbx_Kundnamn", "Kundnamn"),
            ("cmbSortUtskriftsdatum", "cbx_Utskriftsdatum", "Utskriftsdatum")
        };

        var order = fields
            .Select(f => (f.Column, Rank: SortRank(form.ControlText(f.Control)),
                Desc: form.ControlValue(f.Check) is true))
            .Where(f => f.Rank < 99)
            .OrderBy(f => f.Rank)
            .Select(f => $"{f.Column} {(f.Desc ? "DESC" : "ASC")}")
            .ToList();

        form.RecordCursor.View.Sort = order.Count == 0 ? "" : string.Join(", ", order);

        foreach (var f in fields)
            form.SetControlValue(f.Control, null);
    }

    internal static int SortRank(string value)
    {
        string text = FormViewBase.Normalize(value);
        if (text.Contains("forsta")) return 1;
        if (text.Contains("andra")) return 2;
        if (text.Contains("tredje")) return 3;
        if (text.Contains("fjarde")) return 4;
        return 99;
    }

    private static void Approve(AccessForm form)
    {
        bool godkann = Convert.ToInt64(form.Field("Godkann") ?? 0L, CultureInfo.InvariantCulture) != 0;
        if (!godkann || !string.IsNullOrWhiteSpace(form.Text("Utskriftsdatum")))
            return;

        long number = form.Long("Fakturanummer");
        if (number <= 0)
            return;

        form.SetField("Utskriftsdatum", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        form.Commit();
        Verifikat.CreateKundfaktura(
            form.Double("BeloppInklMomsKr"),
            form.Double("MomsKr"),
            form.Date("Fakturadatum") ?? DateTime.Today,
            number,
            form.Long("Kundnummer"));
        form.SetField("Godkann", 1L);
    }
}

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
        if (form.SelectedRow("List_konto") is not { } row || !row.DataView.Table.Columns.Contains("Konto"))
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
        string rapport = form.SelectedRow("ListRapport") is { } row && row.DataView.Table.Columns.Contains("Rapport")
            ? Convert.ToString(row["Rapport"], CultureInfo.InvariantCulture) ?? ""
            : "";
        AccessApp.OpenReport("rpt_RapportRad", rapport);
    }
}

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
            !row.DataView.Table.Columns.Contains("MomsperiodStart"))
        {
            FormViewBase.Warn("Välj en momsperiod först.");
            return;
        }
        string start = Convert.ToString(row["MomsperiodStart"], CultureInfo.InvariantCulture) ?? "";
        AccessApp.OpenReport("rpt_momsdeklaration", "MomsperiodStart=" + Sql.Literal(start));
    }
}

/// <summary>Reloads the settings snapshot whenever the Installningar row is saved.</summary>
public sealed class InstallningarLogic : FormLogicBase
{
    public override void Loaded(AccessForm form)
    {
        if (form.RecordCursor != null)
            form.RecordCursor.Saved += static (_, _) =>
            {
                Db.RefreshSetups();
                if (Application.Current?.MainWindow is { } window)
                    window.Title = Db.Setups.Title;
            };
    }
}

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

/// <summary>Ported behaviour of frm_startup.</summary>
public sealed class StartupLogic : FormLogicBase
{
    public override void Loaded(AccessForm form)
    {
        if (!string.IsNullOrWhiteSpace(Db.Setups.Company))
            form.SetCaption($"{form.FormCaption} {Db.Setups.Company}");
    }

    public override void Click(AccessForm form, ControlModel control)
    {
        switch (FormViewBase.Normalize(control.Name))
        {
            case "cmdfaktura": AccessApp.OpenForm("frm_Faktura"); break;
            case "cmdinstallningar": AccessApp.OpenForm("frm_Inställningar"); break;
            case "cmdkund": AccessApp.OpenForm("frm_Kund"); break;
            case "cmdver": AccessApp.OpenForm("frm_Verifikation"); break;
            case "cmdhuvudbok": AccessApp.OpenReport("rpt_Huvudbok"); break;
            case "cmdreport": AccessApp.OpenReport("rpt_Dagbok"); break;
            case "cmdreprad": AccessApp.OpenForm("frm_valj_rapport"); break;
            case "cmdmomsrapport": AccessApp.OpenForm("frm_skriv_momsrapport"); break;
            case "cmdkundreskontra": AccessApp.OpenReport("rpt_Kundreskontra"); break;
            case "cmdbokfar": AccessApp.OpenForm("frm_Bokföringsår"); break;
            case "cmdenhet": AccessApp.OpenForm("frm_Enhet"); break;
            case "cmdkonto": AccessApp.OpenForm("frm_Konto"); break;
            case "cmdprodukt": AccessApp.OpenForm("frm_Produkt"); break;
            case "cmdrapport": AccessApp.OpenForm("frm_Rapport"); break;
            case "cmdmallver": AccessApp.OpenForm("frm_MallVerifikat"); break;            case "cmdmoms": AccessApp.OpenForm("frm_momsperioder"); break;
        }
    }
}

/// <summary>Ported behaviour of frm_Arsredovisning.</summary>
public sealed class ArsredovisningLogic : FormLogicBase
{
    public override void Click(AccessForm form, ControlModel control)
    {
        switch (FormViewBase.Normalize(control.Name))
        {
            case "cmdarsredovrad":
                RunQuery("q_HuvudBokÖversiktPerDeklRad");
                break;
            case "cmdperarsredokonto":
                RunQuery("q_HuvudBokÖversiktPerDeklRadKonto");
                break;
            case "cmdperskattekonto":
                RunQuery("q_HuvudBokÖversiktPerSkattekonto");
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

public sealed class ErrorsLogic : FormLogicBase
{
    public override void Click(AccessForm form, ControlModel control)
    {
        if (FormViewBase.Normalize(control.Name) == "cmdok")
            Window.GetWindow(form)?.Close();
    }
}
