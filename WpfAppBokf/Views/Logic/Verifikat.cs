using System.Data;
using System.Globalization;
using WpfAppBokf.Controls;
using WpfAppBokf.Data;

namespace WpfAppBokf.Views.Logic;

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
