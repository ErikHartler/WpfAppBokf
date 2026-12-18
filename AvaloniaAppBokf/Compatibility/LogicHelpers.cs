using System.Data;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;
using WpfAppBokf.Controls;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

public static class Prompt
{
    public static string? Show(string title, string label, string initial = "")
    {
        string? result = null;
        var owner = WpfAppBokf.AccessApp.ActiveWindow;
        var window = new Window
        {
            Title = title,
            Width = 390,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = owner == null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false
        };
        var panel = new StackPanel { Margin = new Thickness(14), Spacing = 10 };
        panel.Children.Add(new TextBlock { Text = label, TextWrapping = Avalonia.Media.TextWrapping.Wrap });
        var input = new TextBox { Text = initial };
        panel.Children.Add(input);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8 };
        var ok = new Button { Content = "OK", MinWidth = 75 };
        var cancel = new Button { Content = "Avbryt", MinWidth = 75 };
        ok.Click += (_, _) => { result = input.Text; window.Close(); };
        cancel.Click += (_, _) => window.Close();
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        panel.Children.Add(buttons);
        window.Content = panel;

        if (owner != null)
            owner.IsEnabled = false;
        window.Closed += (_, _) =>
        {
            if (owner != null)
                owner.IsEnabled = true;
        };
        window.Show();
        var frame = new DispatcherFrame();
        window.Closed += (_, _) => frame.Continue = false;
        Dispatcher.UIThread.PushFrame(frame);
        return result;
    }

    public static DateTime? Date(string title, string label, DateTime? initial = null)
    {
        string? text = Show(title, label, (initial ?? DateTime.Today).ToString("yyyy-MM-dd"));
        if (string.IsNullOrWhiteSpace(text)) return null;
        if (DateTime.TryParse(text, CultureInfo.GetCultureInfo("sv-SE"), DateTimeStyles.None, out var date) ||
            DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            return date;
        FormViewBase.Warn($"Ogiltigt datum: {text}");
        return null;
    }

    public static double? Amount(string title, string label, double initial)
    {
        string? text = Show(title, label, initial.ToString("0.00", CultureInfo.GetCultureInfo("sv-SE")));
        if (string.IsNullOrWhiteSpace(text)) return null;
        string normalized = text.Trim().Replace(" ", "");
        if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.GetCultureInfo("sv-SE"), out double amount) ||
            double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out amount))
            return amount;
        FormViewBase.Warn($"Ogiltigt belopp: {text}");
        return null;
    }
}

/// <summary>Ported accounting operations shared with the WPF form logic.</summary>
public static class Verifikat
{
    public static void CreateKundfaktura(double total, double moms, DateTime date, long fakturanr, long kundnr)
    {
        var db = Db.Connection;
        db.BeginTransaction();
        try
        {
            long verifikation = Db.NextNumber("Verifikation", "Verifikation");
            db.Execute("INSERT INTO Verifikation (Verifikation,Beskrivning,Transaktionsdatum,Bokforingsdatum,Kundnummer,Fakturanr) VALUES (@v,'Fakturering',@td,@bd,@kn,@fn)",
                verifikation, date.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), kundnr, fakturanr);
            var rows = total < 0
                ? new[] { (Db.Setups.KontoIntakterKund, total - moms, 0d), (Db.Setups.KontoUtgMoms, 0d, moms), (Db.Setups.KontoFordranKund, total, 0d) }
                : new[] { (Db.Setups.KontoIntakterKund, 0d, total - moms), (Db.Setups.KontoUtgMoms, 0d, moms), (Db.Setups.KontoFordranKund, total, 0d) };
            int rowNumber = 0;
            double debit = 0, credit = 0;
            foreach (var row in rows)
            {
                rowNumber++;
                double d = Round(row.Item2), c = Round(row.Item3);
                db.Execute("INSERT INTO Transaktion (Verifikation,Radnummer,DebetKr,KreditKr,Konto) VALUES (@v,@r,@d,@k,@a)",
                    verifikation, rowNumber, d, c, row.Item1);
                debit += d; credit += c;
            }
            db.Execute("UPDATE Verifikation SET DebetKr=@d, KreditKr=@k WHERE Verifikation=@v", Round(debit), Round(credit), verifikation);
            db.Commit();
        }
        catch { db.Rollback(); throw; }
    }

    public static void CreateFromMall(string mall, DateTime date, double amount)
    {
        var db = Db.Connection;
        var template = db.Query("SELECT * FROM MallVerifikat WHERE Kortkod=@m LIMIT 1", mall);
        if (template.Rows.Count == 0)
        {
            FormViewBase.Warn($"Verifikatsmallen '{mall}' finns inte.");
            return;
        }
        var lines = db.Query("SELECT * FROM MallTransaktioner WHERE Kortkod=@m ORDER BY Radnr", mall);
        db.BeginTransaction();
        try
        {
            long verifikation = Db.NextNumber("Verifikation", "Verifikation");
            string description = Convert.ToString(template.Rows[0]["Anvands"], CultureInfo.InvariantCulture) ?? mall;
            db.Execute("INSERT INTO Verifikation (Verifikation,Beskrivning,Transaktionsdatum,Bokforingsdatum) VALUES (@v,@b,@td,@bd)",
                verifikation, description, date.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            int rowNumber = 0;
            double debit = 0, credit = 0;
            foreach (DataRow line in lines.Rows)
            {
                rowNumber++;
                double d = Math.Round(amount * ToDouble(line["DebetProc"])) / 100.0;
                double c = Math.Round(amount * ToDouble(line["KreditProc"])) / 100.0;
                string account = Convert.ToString(line["Konto"], CultureInfo.InvariantCulture) ?? "";
                db.Execute("INSERT INTO Transaktion (Verifikation,Radnummer,DebetKr,KreditKr,Konto) VALUES (@v,@r,@d,@k,@a)",
                    verifikation, rowNumber, d, c, account);
                debit += d; credit += c;
            }
            db.Execute("UPDATE Verifikation SET DebetKr=@d, KreditKr=@k WHERE Verifikation=@v", Round(debit), Round(credit), verifikation);
            db.Commit();
        }
        catch { db.Rollback(); throw; }
    }

    public static (double Debet, double Kredit) Sums(long verifikation)
    {
        var table = Db.Connection.Query("SELECT COALESCE(SUM(DebetKr),0) AS D, COALESCE(SUM(KreditKr),0) AS K FROM Transaktion WHERE Verifikation=@v", verifikation);
        return table.Rows.Count == 0 ? (0, 0) : (ToDouble(table.Rows[0]["D"]), ToDouble(table.Rows[0]["K"]));
    }

    public static double ToDouble(object? value) => value is null or DBNull ? 0 : Convert.ToDouble(value, CultureInfo.InvariantCulture);
    public static double Round(double value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}

public static class LogicQuery
{
    public static DataRow? Row(string sql, params object?[] args)
    {
        var table = Db.Connection.Query(sql, args);
        return table.Rows.Count == 0 ? null : table.Rows[0];
    }
    public static string Text(DataRow? row, string column) => row == null || !row.Table.Columns.Contains(column)
        ? "" : Convert.ToString(row[column], CultureInfo.InvariantCulture) ?? "";
    public static long Long(DataRow? row, string column) => row == null || !row.Table.Columns.Contains(column) || row[column] is null or DBNull
        ? 0 : Convert.ToInt64(row[column], CultureInfo.InvariantCulture);
    public static double Double(DataRow? row, string column) => row == null || !row.Table.Columns.Contains(column) || row[column] is null or DBNull
        ? 0 : Convert.ToDouble(row[column], CultureInfo.InvariantCulture);
    public static bool Exists(string sql, params object?[] args) => Db.Connection.Scalar(sql, args) is not null;
}
