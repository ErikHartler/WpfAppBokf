using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using WpfAppBokf.Controls;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

/// <summary>Small modal prompt used where the Access application used InputBox.</summary>
public static class Prompt
{
    public static string? Show(string title, string label, string initial = "")
    {
        var window = new Window
        {
            Title = title,
            Width = 380,
            SizeToContent = SizeToContent.Height,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false
        };
        var active = Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
        if (active != null && active != window)
            window.Owner = active;

        var panel = new StackPanel { Margin = new Thickness(12) };
        panel.Children.Add(new TextBlock
        {
            Text = label,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 6)
        });
        var box = new TextBox { Text = initial, Margin = new Thickness(0, 0, 0, 10), Padding = new Thickness(4, 3, 4, 3) };
        panel.Children.Add(box);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var ok = new Button { Content = "OK", Width = 75, IsDefault = true, Margin = new Thickness(0, 0, 6, 0) };
        var cancel = new Button { Content = "Avbryt", Width = 75, IsCancel = true };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        panel.Children.Add(buttons);
        window.Content = panel;

        string? result = null;
        ok.Click += (_, _) => { result = box.Text; window.Close(); };
        window.Loaded += (_, _) => { box.SelectAll(); box.Focus(); };
        window.ShowDialog();
        return result;
    }

    public static DateTime? Date(string title, string label, DateTime? initial = null)
    {
        string? text = Show(title, label, (initial ?? DateTime.Today).ToString("yyyy-MM-dd"));
        if (string.IsNullOrWhiteSpace(text))
            return null;
        if (DateTime.TryParse(text, CultureInfo.GetCultureInfo("sv-SE"), DateTimeStyles.None, out var d) ||
            DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
            return d;
        MessageBox.Show($"Ogiltigt datum: {text}", "Administration", MessageBoxButton.OK, MessageBoxImage.Warning);
        return null;
    }

    public static double? Amount(string title, string label, double initial)
    {
        string? text = Show(title, label, initial.ToString("0.00", CultureInfo.GetCultureInfo("sv-SE")));
        if (string.IsNullOrWhiteSpace(text))
            return null;
        string s = text.Trim().Replace(" ", "");
        if (double.TryParse(s, NumberStyles.Any, CultureInfo.GetCultureInfo("sv-SE"), out double d) ||
            double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out d))
            return d;
        MessageBox.Show($"Ogiltigt belopp: {text}", "Administration", MessageBoxButton.OK, MessageBoxImage.Warning);
        return null;
    }
}

/// <summary>Ported bookkeeping helpers from clsVerifikat.</summary>
public static class Verifikat
{
    public static void CreateKundfaktura(double total, double moms, DateTime date, long fakturanr, long kundnr)
    {
        var db = Db.Connection;
        db.BeginTransaction();
        try
        {
            long ver = Db.NextNumber("Verifikation", "Verifikation");
            db.Execute(
                "INSERT INTO Verifikation (Verifikation,Beskrivning,Transaktionsdatum,Bokforingsdatum,Kundnummer,Fakturanr) " +
                "VALUES (@v,'Fakturering',@td,@bd,@kn,@fn)",
                ver, date.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), kundnr, fakturanr);

            var rows = new List<(string Konto, double Debet, double Kredit)>();

            if (total < 0)
                rows.Add((Db.Setups.KontoIntakterKund, total - moms, 0));
            else
                rows.Add((Db.Setups.KontoIntakterKund, 0, total - moms));

            rows.Add((Db.Setups.KontoUtgMoms, 0, moms));
            rows.Add((Db.Setups.KontoFordranKund, total, 0));

            int number = 0;
            double debit = 0, credit = 0;
            foreach (var row in rows)
            {
                number++;
                db.Execute(
                    "INSERT INTO Transaktion (Verifikation,Radnummer,DebetKr,KreditKr,Konto) VALUES (@v,@r,@d,@k,@a)",
                    ver, number, Round(row.Debet), Round(row.Kredit), row.Konto);
                debit += Round(row.Debet);
                credit += Round(row.Kredit);
            }

            db.Execute("UPDATE Verifikation SET DebetKr=@d, KreditKr=@k WHERE Verifikation=@v",
                Round(debit), Round(credit), ver);
            db.Commit();
        }
        catch
        {
            db.Rollback();
            throw;
        }
    }

    /// <summary>Ported from clsVerifikat.fVerMall.</summary>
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
            long ver = Db.NextNumber("Verifikation", "Verifikation");
            string beskrivning = Convert.ToString(template.Rows[0]["Anvands"], CultureInfo.InvariantCulture) ?? mall;
            db.Execute(
                "INSERT INTO Verifikation (Verifikation,Beskrivning,Transaktionsdatum,Bokforingsdatum) " +
                "VALUES (@v,@b,@td,@bd)",
                ver, beskrivning, date.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            int number = 0;
            double debit = 0, credit = 0;
            foreach (DataRow line in lines.Rows)
            {
                number++;
                double d = Math.Round(amount * ToDouble(line["DebetProc"])) / 100.0;
                double k = Math.Round(amount * ToDouble(line["KreditProc"])) / 100.0;
                string konto = Convert.ToString(line["Konto"], CultureInfo.InvariantCulture) ?? "";
                db.Execute(
                    "INSERT INTO Transaktion (Verifikation,Radnummer,DebetKr,KreditKr,Konto) VALUES (@v,@r,@d,@k,@a)",
                    ver, number, d, k, konto);
                debit += d;
                credit += k;
            }

            db.Execute("UPDATE Verifikation SET DebetKr=@d, KreditKr=@k WHERE Verifikation=@v",
                Round(debit), Round(credit), ver);
            db.Commit();
        }
        catch
        {
            db.Rollback();
            throw;
        }
    }

    public static (double Debet, double Kredit) Sums(long verifikation)
    {
        var table = Db.Connection.Query(
            "SELECT COALESCE(SUM(DebetKr),0) AS D, COALESCE(SUM(KreditKr),0) AS K FROM Transaktion WHERE Verifikation=@v",
            verifikation);
        if (table.Rows.Count == 0)
            return (0, 0);
        return (ToDouble(table.Rows[0]["D"]), ToDouble(table.Rows[0]["K"]));
    }

    public static double ToDouble(object? value)
        => value is null or DBNull ? 0 : Convert.ToDouble(value, CultureInfo.InvariantCulture);

    public static double Round(double value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}

/// <summary>Read-only helpers shared by the hand-written form logics.</summary>
public static class LogicQuery
{
    public static DataRow? Row(string sql, params object?[] args)
    {
        var table = Db.Connection.Query(sql, args);
        return table.Rows.Count == 0 ? null : table.Rows[0];
    }

    public static string Text(DataRow? row, string column)
    {
        if (row == null || !row.Table.Columns.Contains(column))
            return "";
        return Convert.ToString(row[column], CultureInfo.InvariantCulture) ?? "";
    }

    public static long Long(DataRow? row, string column)
    {
        if (row == null || !row.Table.Columns.Contains(column))
            return 0;
        object? value = row[column];
        return value is null or DBNull ? 0 : Convert.ToInt64(value, CultureInfo.InvariantCulture);
    }

    public static double Double(DataRow? row, string column)
    {
        if (row == null || !row.Table.Columns.Contains(column))
            return 0;
        object? value = row[column];
        return value is null or DBNull ? 0 : Convert.ToDouble(value, CultureInfo.InvariantCulture);
    }

    public static bool Exists(string sql, params object?[] args)
        => Db.Connection.Scalar(sql, args) is not null;
}
