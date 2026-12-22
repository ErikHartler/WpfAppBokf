using System.Data;
using System.Diagnostics;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Layout;
using WpfAppBokf.Controls;
using WpfAppBokf.Data;
using WpfAppBokf.Views;
using AvaloniaAppBokf.Forms;

namespace WpfAppBokf;

public static class AccessApp
{
    private static readonly List<FormWindow> Windows = [];
    public static Window? MainWindow { get; set; }
    public static Window? ActiveWindow => Windows.LastOrDefault(window => window.IsActive) ?? MainWindow;

    public static AccessForm? OpenForm(string name, string? where = null, bool modal = false)
    {
        FormModel? model = FormStore.Load(name);
        if (model == null)
        {
            FormViewBase.Warn($"Formuläret '{name}' finns inte i den konverterade applikationen.");
            return null;
        }
        try
        {
            var form = new AccessForm(model);
            if (!string.IsNullOrWhiteSpace(where)) form.ApplyWhereSql(TranslateWhere(where));
            var window = new FormWindow(form);
            Windows.Add(window);
            if (modal && MainWindow is { } owner)
                window.ShowDialog(owner);
            else if (MainWindow is { } mainWindow)
                window.Show(mainWindow);
            else
                window.Show();
            return form;
        }
        catch (Exception ex)
        {
            App.Log(ex);
            FormViewBase.Warn($"Kunde inte öppna formuläret '{name}'.\n\n{ex.Message}");
            return null;
        }
    }

    public static FormWindow? FindWindow(string formName) => Windows.LastOrDefault(window =>
        string.Equals(FormViewBase.Normalize(window.Form.Model.Name), FormViewBase.Normalize(formName), StringComparison.Ordinal));

    public static void RemoveWindow(FormWindow window) => Windows.Remove(window);
    public static object? ResolveField(string formName, string fieldName) => FindWindow(formName)?.Form.Field(fieldName);

    public static void OpenQuery(string name)
    {
        if (!IsObject(name))
        {
            FormViewBase.Warn($"Frågan '{name}' finns inte i den konverterade databasen.");
            return;
        }
        try { ShowTable(name, Db.Connection.Query($"SELECT * FROM \"{name.Replace("\"", "\"\"", StringComparison.Ordinal)}\"")); }
        catch (Exception ex) { App.Log(ex); FormViewBase.Warn(ex.Message); }
    }

    public static void OpenReport(string name, string? where = null)
    {
        try
        {
            string key = FormViewBase.Normalize(name);
            DataTable? table = key switch
            {
                "rptdagbok" => Db.Connection.Query("SELECT * FROM q_dagbok ORDER BY Verifikation, Radnummer"),
                "rpthuvudbok" => QueryLedger(where),
                "rptfaktura" or "rptfakturaenglish" => QueryInvoice(where),
                "rptrapportrad" => QueryFinancialRows(where),
                "rptmomsdeklaration" => QueryVat(where),
                "rptkundreskontra" => QueryCustomerLedger(),
                _ => null
            };
            if (table == null)
            {
                FormViewBase.Info($"Rapporten \"{name}\" är ännu inte konverterad.");
                return;
            }
            if (table.Columns.Count == 0)
                throw new InvalidOperationException($"Rapporten '{name}' kunde inte visas.");
            ShowTable(Db.Lookup("Benamning", "Rapport", "lower(Rapport)=lower(@n)", name) as string ?? name, table);
        }
        catch (Exception ex)
        {
            App.Log(ex);
            FormViewBase.Warn($"Kunde inte skapa rapporten '{name}'.\n\n{ex.Message}");
        }
    }

    public static void ShowTable(string title, DataTable table)
    {
        var window = new TableViewerWindow(title, table);
        if (ActiveWindow is { } owner) window.Show(owner); else window.Show();
    }

    public static void RunShell(string command)
    {
        try { Process.Start(new ProcessStartInfo(command) { UseShellExecute = true }); }
        catch (Exception ex) { App.Log(ex); FormViewBase.Warn(ex.Message); }
    }

    public static void RefreshMainTitle()
    {
        if (MainWindow != null) MainWindow.Title = Db.Setups.Title;
    }

    private static DataTable QueryLedger(string? where)
    {
        string? account = FilterValue(where, "Konto");
        string sql = "SELECT * FROM q_huvudbok" + (account == null ? "" : " WHERE Konto=@p0") + " ORDER BY Konto, Transaktionsdatum, Verifikation";
        return account == null ? Db.Connection.Query(sql) : Db.Connection.Query(sql, account);
    }

    private static DataTable QueryInvoice(string? where)
    {
        long? number = long.TryParse(FilterValue(where, "Fakturanummer"), out long parsed) ? parsed : null;
        if (number == null) throw new InvalidOperationException("Öppna fakturan från fakturaformuläret.");
        return Db.Connection.Query("SELECT f.*, p.Beskrivning AS Projektbeskrivning, r.Radnummer AS Fakturaradnummer, r.ProduktTjanst, r.Enhetspris, r.Enhet, r.SummaKr, r.Antal FROM Faktura f JOIN Fakturarad r ON r.Fakturanummer=f.Fakturanummer LEFT JOIN Projekt p ON p.Kundnr=f.Kundnummer AND p.Kod=f.Projekt WHERE f.Fakturanummer=@p0 ORDER BY r.Radnummer", number.Value);
    }

    private static DataTable QueryFinancialRows(string? where)
    {
        string report = FilterValue(where, "Rapport") ?? "RR";
        return Db.Connection.Query("SELECT rr.Radnr, rr.Radbenamning, rr.KontoFrom, rr.KontoTom, SUM(t.DebetKr) AS Debet, SUM(t.KreditKr) AS Kredit FROM RapportRad rr LEFT JOIN Transaktion t ON t.Konto BETWEEN rr.KontoFrom AND rr.KontoTom WHERE rr.Rapport=@p0 GROUP BY rr.Radnr ORDER BY rr.Radnr", report);
    }

    private static DataTable QueryVat(string? where)
    {
        string? start = FilterValue(where, "MomsperiodStart");
        if (start == null) start = Convert.ToString(Db.Connection.Scalar("SELECT MAX(MomsperiodStart) FROM Momsperioder"), CultureInfo.InvariantCulture);
        return Db.Connection.Query("SELECT * FROM Momsperioder WHERE MomsperiodStart=@p0", start);
    }

    private static DataTable QueryCustomerLedger() => Db.Connection.Query(
        "SELECT k.Kundnummer AS Kundnr,k.Kundnamn,v.Fakturanr,v.Transaktionsdatum,v.Beskrivning,SUM(t.DebetKr-t.KreditKr) AS Belopp FROM Installningar i JOIN Kund k ON k.Kundnummer<>0 JOIN Verifikation v ON v.Kundnummer=k.Kundnummer JOIN Transaktion t ON t.Verifikation=v.Verifikation WHERE t.Konto BETWEEN i.KontoFordranFrom AND i.KontoFordranTom GROUP BY k.Kundnummer,v.Fakturanr,v.Transaktionsdatum ORDER BY k.Kundnummer,v.Fakturanr,v.Transaktionsdatum");

    private static bool IsObject(string name) => Db.Connection.Scalar("SELECT type FROM sqlite_master WHERE name=@p0 COLLATE NOCASE LIMIT 1", name) is string;

    private static string? FilterValue(string? where, string field)
    {
        if (string.IsNullOrWhiteSpace(where)) return null;
        string[] pair = where.Split('=', 2);
        if (pair.Length == 1) return pair[0].Trim().Trim('\'', '"');
        return FormViewBase.Normalize(pair[0]) == FormViewBase.Normalize(field) ? pair[1].Trim().Trim('\'', '"') : null;
    }

    private static string TranslateWhere(string where)
    {
        int equals = where.IndexOf('=');
        if (equals < 0) return where;
        string field = where[..equals].Trim();
        string value = where[(equals + 1)..].Trim();
        return $"\"{field.Replace("\"", "\"\"", StringComparison.Ordinal)}\"={value}";
    }
}

internal sealed class TableViewerWindow : Window
{
    public TableViewerWindow(string title, DataTable table)
    {
        Title = title;
        Width = 1000;
        Height = 650;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var root = new ScrollViewer { HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto };
        var rows = new StackPanel { Spacing = 1 };
        var header = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 1 };
        foreach (DataColumn column in table.Columns)
            header.Children.Add(Cell(column.ColumnName, true));
        rows.Children.Add(header);
        foreach (DataRow row in table.Rows)
        {
            var line = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 1 };
            foreach (DataColumn column in table.Columns)
                line.Children.Add(Cell(Convert.ToString(row[column], CultureInfo.CurrentCulture) ?? "", false));
            rows.Children.Add(line);
        }
        root.Content = rows;
        Content = root;
    }

    private static Border Cell(string text, bool header) => new()
    {
        Width = 150,
        Padding = new Avalonia.Thickness(5),
        Background = header ? new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#E8EDF3")) : Avalonia.Media.Brushes.White,
        BorderBrush = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#D0D5DB")),
        BorderThickness = new Avalonia.Thickness(0, 0, 1, 1),
        Child = new TextBlock { Text = text, TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis }
    };
}
