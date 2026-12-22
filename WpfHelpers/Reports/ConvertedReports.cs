using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using WpfHelpers.Data;

namespace WpfHelpers.Reports;

/// <summary>Renders the Access reports that were exported from AdmApp.accdb.</summary>
public static class ConvertedReports
{
    private static readonly CultureInfo Swedish = CultureInfo.GetCultureInfo("sv-SE");
    private static readonly Brush HeaderBrush = new SolidColorBrush(Color.FromRgb(232, 237, 243));
    private static readonly Brush GridBrush = new SolidColorBrush(Color.FromRgb(190, 196, 204));

    /// <returns>True when the name belongs to one of the converted reports.</returns>
    public static bool Open(string name, string? where)
    {
        string reportKey = name.Trim().ToLowerInvariant();
        if (!IsConverted(reportKey))
            return false;

        FlowDocument? document = reportKey switch
        {
            "rpt_dagbok" => Daybook(),
            "rpt_huvudbok" => Ledger(where),
            "rpt_huvudbok_" => Ledger(where),
            "rpt_kundreskontra" => CustomerLedger(),
            "rpt_rapportrad" => FinancialStatement(where),
            "rpt_momsdeklaration" => VatDeclaration(where, oldLayout: false),
            "rpt_momsdeklaration_" => VatDeclaration(where, oldLayout: true),
            "rpt_faktura" => Invoice(where, english: false),
            "rpt_faktura_english" => Invoice(where, english: true),
            _ => null
        };

        if (document == null)
            return true;

        var window = new ReportWindow(name, document)
        {
            Owner = AccessApp.MainWindow,
            WindowStartupLocation = AccessApp.MainWindow == null
                ? WindowStartupLocation.CenterScreen
                : WindowStartupLocation.CenterOwner
        };
        window.Show();
        return true;
    }

    private static bool IsConverted(string name) => name is
        "rpt_dagbok" or "rpt_huvudbok" or "rpt_huvudbok_" or "rpt_kundreskontra" or
        "rpt_rapportrad" or "rpt_momsdeklaration" or "rpt_momsdeklaration_" or
        "rpt_faktura" or "rpt_faktura_english";

    private static FlowDocument Daybook()
    {
        DataTable data = Db.Query("SELECT * FROM q_dagbok ORDER BY Verifikation, Radnummer");
        var doc = NewDocument("Dagbok");
        AddTitle(doc, "Dagbok");
        AddParagraph(doc, $"Utskriftsdatum: {DateTime.Today.ToString("d", Swedish)}", 10, true,
            TextAlignment.Right);

        var rows = new List<string[]>();
        long currentVoucher = long.MinValue;
        double voucherDebet = 0;
        double voucherKredit = 0;
        double totalDebet = 0;
        double totalKredit = 0;
        foreach (DataRow row in data.Rows)
        {
            long voucher = Long(row, "Verifikation");
            if (currentVoucher != long.MinValue && voucher != currentVoucher)
            {
                rows.Add(["", "", "Summa verifikat", Money(voucherDebet), Money(voucherKredit)]);
                voucherDebet = voucherKredit = 0;
            }
            currentVoucher = voucher;
            double debet = Number(row, "DebetKr");
            double kredit = Number(row, "KreditKr");
            voucherDebet += debet;
            voucherKredit += kredit;
            totalDebet += debet;
            totalKredit += kredit;
            rows.Add([
                Text(row, "Verifikation"),
                Date(row, "Transaktionsdatum"),
                $"{Text(row, "Konto")}  {Text(row, "Beskrivning")}".Trim(),
                Money(debet), Money(kredit)
            ]);
        }
        if (data.Rows.Count > 0)
            rows.Add(["", "", "Summa verifikat", Money(voucherDebet), Money(voucherKredit)]);
        AddTable(doc, ["Ver nr", "Transaktionsdatum", "Konto / beskrivning", "Debet", "Kredit"], rows,
            [0.8, 1.15, 2.5, 1, 1]);
        AddParagraph(doc, $"Totalt debet: {Money(totalDebet)}       Totalt kredit: {Money(totalKredit)}", 12, true,
            TextAlignment.Right);
        return doc;
    }

    private static FlowDocument Ledger(string? where)
    {
        string? account = FilterValue(where, "Konto");

        string sql = "SELECT * FROM q_huvudbok";
        if (!string.IsNullOrWhiteSpace(account))
            sql += " WHERE Konto=@konto";
        sql += " ORDER BY Konto, Transaktionsdatum, Verifikation";
        DataTable data = account == null ? Db.Query(sql) : Db.Query(sql, account);

        var doc = NewDocument("Huvudbok");
        AddTitle(doc, "Huvudbok");
        var rows = new List<string[]>();
        string currentAccount = "";
        double balance = 0;
        foreach (DataRow row in data.Rows)
        {
            string nextAccount = Text(row, "Konto");
            if (!string.Equals(currentAccount, nextAccount, StringComparison.Ordinal))
            {
                if (currentAccount.Length > 0)
                    rows.Add(["", "", "", "Saldo", Money(balance)]);
                currentAccount = nextAccount;
                balance = Number(row, "IB Debet Kr") - Number(row, "IB Kredit Kr");
                rows.Add([currentAccount, Text(row, "Benamning"), "Ingående saldo", "", Money(balance)]);
            }
            double debet = Number(row, "DebetKr");
            double kredit = Number(row, "KreditKr");
            balance += debet - kredit;
            rows.Add([Date(row, "Transaktionsdatum"), Text(row, "Verifikation"),
                Text(row, "Beskrivning"), Money(debet), Money(kredit), Money(balance)]);
        }
        if (currentAccount.Length > 0)
            rows.Add(["", "", "", "Saldo", Money(balance)]);
        AddTable(doc, ["Datum", "Ver", "Transaktion", "Debet", "Kredit", "Saldo"], rows,
            [1, 0.6, 2.5, 1, 1, 1]);
        return doc;
    }

    private static FlowDocument CustomerLedger()
    {
        MessageBoxResult showZero = MessageBox.Show(
            AccessApp.MainWindow,
            "Vill du visa kunder utan fordran?",
            "Utskrift kundreskontra",
            MessageBoxButton.YesNoCancel,
            MessageBoxImage.Question);
        if (showZero == MessageBoxResult.Cancel)
            return null!;

        DataTable data = Db.Query(
            "SELECT k.Kundnummer AS Kundnr, k.Kundnamn, k.IBKredit, " +
            "v.Fakturanr, v.Transaktionsdatum, f.Fakturadatum, f.Forfallodatum, v.Beskrivning, " +
            "SUM(t.DebetKr-t.KreditKr) AS Belopp, " +
            "MAX(CASE WHEN t.KreditKr>0 THEN CAST(julianday(v.Transaktionsdatum)-julianday(f.Forfallodatum) AS INTEGER) ELSE 0 END) AS Forfallodagar " +
            "FROM Installningar i, Kund k " +
            "JOIN Verifikation v ON v.Kundnummer=k.Kundnummer " +
            "JOIN Faktura f ON f.Fakturanummer=v.Fakturanr " +
            "JOIN Transaktion t ON t.Verifikation=v.Verifikation " +
            "WHERE t.Konto BETWEEN i.KontoFordranFrom AND i.KontoFordranTom AND k.Kundnummer<>0 " +
            "GROUP BY k.Kundnummer,v.Fakturanr,v.Transaktionsdatum " +
            "ORDER BY k.Kundnummer,v.Fakturanr,v.Transaktionsdatum");

        var doc = NewDocument("Kundreskontra");
        AddTitle(doc, "Kundreskontra");
        var rows = new List<string[]>();
        string currentCustomer = "";
        double balance = 0;
        double total = 0;
        double interest = 0;
        foreach (DataRow row in data.Rows)
        {
            string customer = Text(row, "Kundnr");
            if (!string.Equals(currentCustomer, customer, StringComparison.Ordinal))
            {
                if (currentCustomer.Length > 0)
                {
                    rows.Add(["", "", "", "", "Kundsaldo", Money(balance), Money(interest)]);
                    total += balance;
                }
                currentCustomer = customer;
                balance = Number(row, "IBKredit");
                interest = 0;
                rows.Add(["Kund", customer, Text(row, "Kundnamn"), "", "", "", ""]);
                rows.Add(["Faktura", "Transaktionsdatum", "Beskrivning", "Fakturadatum", "Förfallodagar", "Saldo", "Räntefordran"]);
            }

            double amount = Number(row, "Belopp");
            balance += amount;
            DateTime? transactionDate = DateValue(row, "Transaktionsdatum");
            DateTime? invoiceDate = DateValue(row, "Fakturadatum");
            if (balance > 0 && transactionDate.HasValue && invoiceDate.HasValue && transactionDate > invoiceDate)
                interest += balance * 0.02 * amount / 30 * (transactionDate.Value - invoiceDate.Value).TotalDays;
            rows.Add([Text(row, "Fakturanr"), Date(row, "Transaktionsdatum"), Text(row, "Beskrivning"),
                Date(row, "Fakturadatum"), Text(row, "Forfallodagar"), Money(balance), Money(interest)]);
        }
        if (currentCustomer.Length > 0)
        {
            rows.Add(["", "", "", "", "Kundsaldo", Money(balance), Money(interest)]);
            total += balance;
        }
        if (showZero == MessageBoxResult.Yes)
            AddParagraph(doc, "Visar även kunder med 0-fordran.", 10);
        else
        {
            var filtered = new List<string[]>();
            var customerRows = new List<string[]>();
            foreach (string[] row in rows)
            {
                if (row[0] == "Kund" && customerRows.Count > 0)
                {
                    if (customerRows.Any(item => item[4] == "Kundsaldo" && ParseMoney(item[5]) != 0))
                        filtered.AddRange(customerRows);
                    customerRows.Clear();
                }
                customerRows.Add(row);
            }
            if (customerRows.Any(item => item[4] == "Kundsaldo" && ParseMoney(item[5]) != 0))
                filtered.AddRange(customerRows);
            rows = filtered;
        }
        AddTable(doc, ["Faktura", "Transaktionsdatum", "Beskrivning", "Fakturadatum", "Förfallodagar", "Saldo", "Räntefordran"],
            rows, [0.8, 1, 2, 1, 0.9, 1, 1]);
        AddParagraph(doc, $"Summa fordringar: {Money(total)}", 12, true, TextAlignment.Right);
        return doc;
    }

    private static FlowDocument FinancialStatement(string? where)
    {
        string reportId = FilterValue(where, "Rapport") ??
            (string.IsNullOrWhiteSpace(where) ? "RR" : where.Trim().Trim('\'', '"'));
        DataTable data = Db.Query(
            "SELECT r.Rapport, r.Benamning, r.OmTeckenvandning, rr.Radnr, rr.KontoFrom, rr.KontoTom, " +
            "rr.RadFromTom, rr.Radbenamning, rr.OmAdderaIB, SUM(t.DebetKr) AS Debet, SUM(t.KreditKr) AS Kredit " +
            "FROM Rapport r JOIN RapportRad rr ON rr.Rapport=r.Rapport " +
            "LEFT JOIN Transaktion t ON rr.KontoFrom IS NOT NULL AND rr.KontoTom IS NOT NULL " +
            "AND t.Konto BETWEEN rr.KontoFrom AND rr.KontoTom " +
            "WHERE r.Rapport=@rapport GROUP BY r.Rapport,rr.Radnr ORDER BY rr.Radnr", reportId);
        if (data.Rows.Count == 0)
            throw new InvalidOperationException($"Rapporten '{reportId}' har inga rader.");

        var doc = NewDocument("Rapport - " + reportId);
        string caption = Text(data.Rows[0], "Benamning");
        AddTitle(doc, caption.Length == 0 ? reportId : caption);
        AddParagraph(doc, $"Bokföringsår {Db.Setups.From:yyyy}-{Db.Setups.To:yyyy}", 11, false,
            TextAlignment.Center);
        var amounts = new Dictionary<int, double>();
        var rows = new List<string[]>();
        foreach (DataRow row in data.Rows)
        {
            int rowNumber = (int)Long(row, "Radnr");
            double amount = Number(row, "Debet") - Number(row, "Kredit");
            if (Text(row, "OmTeckenvandning") == "0")
                amount = -amount;

            string formula = Text(row, "RadFromTom");
            if (formula.Length > 0)
            {
                amount = 0;
                foreach (Match match in Regex.Matches(formula, @"\d+"))
                {
                    int reference = int.Parse(match.Value, CultureInfo.InvariantCulture);
                    if (amounts.TryGetValue(reference, out double value))
                        amount += value;
                }
            }
            amounts[rowNumber] = amount;

            string label = Text(row, "Radbenamning");
            if (label.Length == 0)
                label = " ";
            rows.Add([rowNumber.ToString(CultureInfo.InvariantCulture), label, Money(amount)]);
        }
        AddTable(doc, ["Rad", "Benämning", "Belopp"], rows, [0.7, 4.5, 1.4]);
        return doc;
    }

    private static FlowDocument VatDeclaration(string? where, bool oldLayout)
    {
        string? selected = FilterValue(where, "MomsperiodStart") ??
            (DateTime.TryParse(where, Swedish, DateTimeStyles.None, out DateTime parsed) ? parsed.ToString("yyyy-MM-dd") : null);
        object? latest = Db.Scalar("SELECT MAX(MomsperiodStart) FROM Momsperioder");
        string periodStart = selected ?? Convert.ToString(latest, CultureInfo.InvariantCulture) ?? "";
        DataTable period = Db.Query(
            "SELECT MomsperiodStart,MomsperiodSlut FROM Momsperioder WHERE MomsperiodStart=@start LIMIT 1",
            periodStart);
        if (period.Rows.Count == 0)
            throw new InvalidOperationException("Välj en momsperiod innan rapporten skrivs ut.");
        string periodEnd = Text(period.Rows[0], "MomsperiodSlut");

        object? outputAccount = Db.Scalar("SELECT KontoUtgMoms FROM Installningar LIMIT 1");
        object? inputAccount = Db.Scalar("SELECT KontoIngMoms FROM Installningar LIMIT 1");
        object? incomeFrom = Db.Scalar("SELECT KontoIntakterFrom FROM Installningar LIMIT 1");
        object? incomeTo = Db.Scalar("SELECT KontoIntakterTom FROM Installningar LIMIT 1");

        DataTable output = Db.Query(
            "SELECT f.Momssats,COALESCE(SUM(t.KreditKr),0) AS UtgMoms " +
            "FROM Momsperioder p JOIN Verifikation v ON date(v.Transaktionsdatum) BETWEEN date(p.MomsperiodStart) AND date(p.MomsperiodSlut) " +
            "JOIN Faktura f ON f.Fakturanummer=v.Fakturanr JOIN Transaktion t ON t.Verifikation=v.Verifikation " +
            "WHERE p.MomsperiodStart=@start AND t.Konto=@konto GROUP BY f.Momssats ORDER BY f.Momssats",
            periodStart, outputAccount);
        double inputVat = Number(Db.Scalar(
            "SELECT COALESCE(SUM(t.DebetKr),0) FROM Momsperioder p " +
            "JOIN Verifikation v ON date(v.Transaktionsdatum) BETWEEN date(p.MomsperiodStart) AND date(p.MomsperiodSlut) " +
            "JOIN Transaktion t ON t.Verifikation=v.Verifikation " +
            "WHERE p.MomsperiodStart=@start AND t.Konto=@konto", periodStart, inputAccount));
        double income = Number(Db.Scalar(
            "SELECT COALESCE(SUM(t.DebetKr-t.KreditKr),0)*-1 FROM Momsperioder p " +
            "JOIN Verifikation v ON date(v.Transaktionsdatum) BETWEEN date(p.MomsperiodStart) AND date(p.MomsperiodSlut) " +
            "JOIN Transaktion t ON t.Verifikation=v.Verifikation " +
            "WHERE p.MomsperiodStart=@start AND t.Konto BETWEEN @kontoFrom AND @kontoTo",
            periodStart, incomeFrom, incomeTo));

        var doc = NewDocument("Momsdeklaration");
        AddTitle(doc, "Momsdeklaration för perioden");
        AddParagraph(doc, $"{Date(periodStart)} – {Date(periodEnd)}", 15, true, TextAlignment.Center);
        AddParagraph(doc, $"Summa intäkter: {Money(income)}", 12);
        AddParagraph(doc, $"Summa ingående moms: {Money(inputVat)}", 12);
        var rows = output.Rows.Cast<DataRow>()
            .Select(row => new[] { Text(row, "Momssats") + "%", Money(Number(row, "UtgMoms")) })
            .ToList();
        AddTable(doc, ["Momssats", "Summa utgående moms"], rows, [1.5, 2]);
        double outputVat = output.Rows.Cast<DataRow>().Sum(row => Number(row, "UtgMoms"));
        double momsNetto = outputVat - inputVat * (oldLayout ? Math.Max(1, output.Rows.Count) : 1);
        AddParagraph(doc, $"Moms att betala: {Money(momsNetto)}", 14, true, TextAlignment.Right);
        if (oldLayout)
            AddParagraph(doc, "Äldre momsdeklarationslayout", 9, false, TextAlignment.Right);
        return doc;
    }

    private static FlowDocument Invoice(string? where, bool english)
    {
        long? number = LongFilter(where, "Fakturanummer");
        if (number == null)
            throw new InvalidOperationException("Öppna fakturan från fakturaformuläret så att ett fakturanummer följer med.");

        DataTable data = Db.Query(
            "SELECT f.*, p.Beskrivning AS Projektbeskrivning, r.Radnummer AS Fakturaradnummer, " +
            "r.ProduktTjanst, r.Enhetspris, r.Enhet, r.SummaKr, r.Antal " +
            "FROM Faktura f JOIN Fakturarad r ON r.Fakturanummer=f.Fakturanummer " +
            "LEFT JOIN Projekt p ON p.Kundnr=f.Kundnummer AND p.Kod=f.Projekt " +
            "WHERE f.Fakturanummer=@number ORDER BY r.Radnummer", number.Value);
        if (data.Rows.Count == 0)
            throw new InvalidOperationException($"Faktura {number} saknar fakturarader eller kunde inte hittas.");

        DataRow first = data.Rows[0];
        string caption = Number(first, "BeloppInklMomsKr") < 0 ? (english ? "Credit invoice" : "Kreditfaktura") :
            (english ? "Invoice" : "Faktura");
        var doc = NewDocument($"{caption} {number}");
        AddTitle(doc, "Erik Hartler AB");
        AddParagraph(doc, caption.ToUpperInvariant(), 22, true, TextAlignment.Center);
        AddParagraph(doc, english
            ? "Hornsbergs Strand 59, 112 16 Stockholm, Sweden · Phone +46 708-101 923"
            : "C/O Hartler, Hornsbergs Strand 59, 112 16 Stockholm · Tel 08-795 61 42 / 0708-101 923", 10);
        AddParagraph(doc, $"{(english ? "Invoice no" : "Fakturanummer")}: {number}    " +
            $"{(english ? "Invoice date" : "Fakturadatum")}: {Date(first, "Fakturadatum")}    " +
            $"{(english ? "Due date" : "Förfallodatum")}: {Date(first, "Forfallodatum")}", 11, true);
        AddParagraph(doc, $"{Text(first, "Kundnamn")}\n{Text(first, "Box")}\n{Text(first, "Postnummer")} {Text(first, "Ort")}\n{Text(first, "Land")}", 12);
        AddParagraph(doc, $"{(english ? "Our reference" : "Vår referens")}: {Text(first, "VarReferens")}    " +
            $"{(english ? "Your reference" : "Er referens")}: {Text(first, "ErRefForN")} {Text(first, "ErRefEfterN")}", 10);
        if (Text(first, "Projektbeskrivning").Length > 0)
            AddParagraph(doc, $"{(english ? "Project" : "Projekt")}: {Text(first, "Projektbeskrivning")}", 10);

        var rows = data.Rows.Cast<DataRow>().Select(row => new[]
        {
            Text(row, "ProduktTjanst"), Money(Number(row, "Enhetspris")), Text(row, "Enhet"),
            Number(row, "Antal").ToString("N2", Swedish), Money(Number(row, "SummaKr"))
        }).ToList();
        AddTable(doc,
            english ? ["Service", "Price", "Unit", "Units", "Amount"] : ["Produkt/tjänst", "À-pris", "Enhet", "Antal", "Summa"],
            rows, [3, 1, 1, 0.8, 1.2]);
        AddParagraph(doc, $"{(english ? "Total excl. VAT" : "Totalt exkl. moms")}: {Money(Number(first, "BeloppExklMoms"))}", 12, false, TextAlignment.Right);
        AddParagraph(doc, $"{(english ? "VAT" : "Moms")} ({Number(first, "Momssats").ToString("N0", Swedish)}%): {Money(Number(first, "MomsKr"))}", 12, false, TextAlignment.Right);
        AddParagraph(doc, $"{(english ? "Total to pay" : "Belopp att betala")}: {Money(Number(first, "BeloppInklMomsKr"))}", 15, true, TextAlignment.Right);
        if (Text(first, "Kommentar").Length > 0)
            AddParagraph(doc, $"{(english ? "Comment" : "Kommentar")}: {Text(first, "Kommentar")}", 10);
        AddParagraph(doc, english
            ? "IBAN SE3892300000092351867572 · BIC MARGSESS · Swedish org no 556944-9035 · Late payment interest 2% per month"
            : "Bankgironr 488-0886 · Godkänd för F-skatt 556944-9035 · Dröjsmålsränta 2% per månad", 9);
        return doc;
    }

    private static FlowDocument NewDocument(string title) => new()
    {
        PageWidth = 793,
        PageHeight = 1122,
        PagePadding = new Thickness(38),
        ColumnWidth = 717,
        ColumnGap = 0,
        FontFamily = new FontFamily("Segoe UI"),
        FontSize = 10,
        Foreground = Brushes.Black,
        TextAlignment = TextAlignment.Left,
        Tag = title
    };

    private static void AddTitle(FlowDocument document, string title) =>
        AddParagraph(document, title, 20, true, TextAlignment.Center);

    private static void AddParagraph(FlowDocument document, string text, double size = 10,
        bool bold = false, TextAlignment alignment = TextAlignment.Left)
    {
        var paragraph = new Paragraph(new Run(text))
        {
            FontSize = size,
            FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
            TextAlignment = alignment,
            Margin = new Thickness(0, 3, 0, 7)
        };
        document.Blocks.Add(paragraph);
    }

    private static void AddTable(FlowDocument document, string[] headers, IEnumerable<string[]> values,
        double[] widths)
    {
        var table = new Table { CellSpacing = 0, BorderBrush = GridBrush, BorderThickness = new Thickness(0.5) };
        for (int i = 0; i < headers.Length; i++)
            table.Columns.Add(new TableColumn { Width = new GridLength(widths[i], GridUnitType.Star) });
        var group = new TableRowGroup();
        var heading = new TableRow { Background = HeaderBrush, FontWeight = FontWeights.Bold };
        foreach (string value in headers)
            heading.Cells.Add(Cell(value));
        group.Rows.Add(heading);
        foreach (string[] valuesRow in values)
        {
            var row = new TableRow();
            for (int i = 0; i < headers.Length; i++)
                row.Cells.Add(Cell(i < valuesRow.Length ? valuesRow[i] : ""));
            group.Rows.Add(row);
        }
        table.RowGroups.Add(group);
        document.Blocks.Add(table);
        document.Blocks.Add(new Paragraph { Margin = new Thickness(0, 0, 0, 8) });
    }

    private static TableCell Cell(string value) => new(new Paragraph(new Run(value))
    {
        Margin = new Thickness(0),
        FontSize = 9
    })
    {
        Padding = new Thickness(4, 3, 4, 3),
        BorderBrush = GridBrush,
        BorderThickness = new Thickness(0.35)
    };

    private static string? FilterValue(string? where, string field)
    {
        if (string.IsNullOrWhiteSpace(where)) return null;
        string pattern = "\\b" + Regex.Escape(field) +
            "\\s*=\\s*(?:'(?<single>[^']+)'|\"(?<double>[^\"]+)\"|#(?<date>[^#]+)#|(?<bare>[^;\\s]+))";
        Match match = Regex.Match(where, pattern,
            RegexOptions.IgnoreCase);
        if (!match.Success) return null;
        foreach (string group in new[] { "single", "double", "date", "bare" })
            if (match.Groups[group].Success)
                return match.Groups[group].Value;
        return null;
    }

    private static long? LongFilter(string? where, string field) =>
        long.TryParse(FilterValue(where, field), NumberStyles.Integer, CultureInfo.InvariantCulture, out long value)
            ? value : null;

    private static string Text(DataRow row, string field)
    {
        object? value = row.Table.Columns.Contains(field) ? row[field] : null;
        return value is null or DBNull ? "" : Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
    }

    private static long Long(DataRow row, string field) =>
        long.TryParse(Text(row, field), NumberStyles.Any, CultureInfo.InvariantCulture, out long value) ? value : 0;

    private static double Number(DataRow row, string field) => Number(row.Table.Columns.Contains(field) ? row[field] : null);

    private static double Number(object? value) => value is null or DBNull ? 0 :
        double.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Any,
            CultureInfo.InvariantCulture, out double number) ? number : 0;

    private static string Money(double value) => value.ToString("N2", Swedish) + " kr";

    private static double ParseMoney(string value) =>
        double.TryParse(value.Replace(" kr", "", StringComparison.Ordinal), NumberStyles.Any, Swedish, out double amount)
            ? amount : 0;

    private static string Date(DataRow row, string field) => DateValue(row, field)?.ToString("d", Swedish) ?? Text(row, field);

    private static string Date(string text) => ParseDate(text)?.ToString("d", Swedish) ?? text;

    private static DateTime? DateValue(DataRow row, string field) => ParseDate(Text(row, field));

    private static DateTime? ParseDate(string text) =>
        DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime date) ? date :
        DateTime.TryParse(text, Swedish, DateTimeStyles.AssumeLocal, out date) ? date : null;
}

internal sealed class ReportWindow : Window
{
    public ReportWindow(string reportName, FlowDocument document)
    {
        Title = document.Tag as string ?? reportName;
        Width = 1000;
        Height = 760;
        MinWidth = 700;
        MinHeight = 500;
        var print = new Button
        {
            Content = "Skriv ut…",
            Padding = new Thickness(12, 5, 12, 5),
            Margin = new Thickness(8)
        };
        print.Click += (_, _) =>
        {
            var dialog = new PrintDialog();
            if (dialog.ShowDialog() == true)
                dialog.PrintDocument(((IDocumentPaginatorSource)document).DocumentPaginator, Title);
        };
        var toolbar = new DockPanel { LastChildFill = false, Background = new SolidColorBrush(Color.FromRgb(245, 246, 248)) };
        toolbar.Children.Add(print);
        var reader = new FlowDocumentReader
        {
            Document = document,
            ViewingMode = FlowDocumentReaderViewingMode.Page,
            IsFindEnabled = true,
            IsPrintEnabled = false,
            IsTwoPageViewEnabled = true,
            IsPageViewEnabled = true,
            IsScrollViewEnabled = true
        };
        var layout = new DockPanel();
        DockPanel.SetDock(toolbar, Dock.Top);
        layout.Children.Add(toolbar);
        layout.Children.Add(reader);
        Content = layout;
    }
}
