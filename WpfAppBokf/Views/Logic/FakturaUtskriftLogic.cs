using System.Data;
using System.Globalization;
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
