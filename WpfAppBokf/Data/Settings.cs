using System.Globalization;

namespace WpfAppBokf.Data;

public sealed class Settings
{
    public DateTime From { get; init; }
    public DateTime To { get; init; }
    public string Company { get; init; } = "";
    public string OrgNumber { get; init; } = "";
    public string KontoIngMoms { get; init; } = "";
    public string KontoUtgMoms { get; init; } = "";
    public string KontoMomsAvstamning { get; init; } = "";
    public string KontoIntakterFrom { get; init; } = "";
    public string KontoIntakterTom { get; init; } = "";
    public string KontoIntakterKund { get; init; } = "";
    public string KontoFordranFrom { get; init; } = "";
    public string KontoFordranTom { get; init; } = "";
    public string KontoFordranKund { get; init; } = "";

    public string Title => $"Administration för {Company} bokf år {From:yyyy} - {To:yyyy}";

    public static Settings Load()
    {
        var t = Db.Connection.Query("SELECT * FROM Installningar LIMIT 1");
        if (t.Rows.Count == 0)
            return new Settings();
        var r = t.Rows[0];
        return new Settings
        {
            From = ParseDate(r["BokforingsarFrom"]),
            To = ParseDate(r["BokforingsarTom"]),
            Company = Text(r["Bolagsnamn"]),
            OrgNumber = Text(r["Organisationsnr"]),
            KontoIngMoms = Text(r["KontoIngMoms"]),
            KontoUtgMoms = Text(r["KontoUtgMoms"]),
            KontoMomsAvstamning = Text(r["KontoMomsAvstamning"]),
            KontoIntakterFrom = Text(r["KontoIntakterFrom"]),
            KontoIntakterTom = Text(r["KontoIntakterTom"]),
            KontoIntakterKund = Text(r["KontoIntakterKund"]),
            KontoFordranFrom = Text(r["KontoFordranFrom"]),
            KontoFordranTom = Text(r["KontoFordranTom"]),
            KontoFordranKund = Text(r["KontoFordranKund"]),
        };
    }

    private static string Text(object value) => value is null or DBNull ? "" : Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";

    private static DateTime ParseDate(object value)
    {
        string s = Text(value);
        return DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : DateTime.MinValue;
    }
}
