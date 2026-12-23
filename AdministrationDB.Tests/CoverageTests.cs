using EfData.Data;
using EfData.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AdministrationDB.Tests;

[TestClass]
public class CoverageTests
{
    private SqliteConnection _connection = null!;
    private AdministrationDbContext _db = null!;

    [TestInitialize]
    public async Task Initialize()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        await AdministrationDbContext.CreateEfDatabaseAsync(_connection, CancellationToken.None);
        _db = new AdministrationDbContext(new DbContextOptionsBuilder<AdministrationDbContext>()
            .UseSqlite(_connection).Options);
    }

    [TestCleanup]
    public async Task Cleanup()
    {
        await _db.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [TestMethod]
    public async Task Lookups_ReflectInsertedAccountsAndCustomers()
    {
        _db.Konton.Add(new Konto { Kontonummer = "9998", Benamning = "Testkonto" });
        _db.Kunder.Add(new Kund { Kundnummer = 990001, Kundnamn = "Testkund", Ort = "Lund" });
        await _db.SaveChangesAsync();

        var konto = await _db.LookupKonton.SingleAsync(x => x.Konto == "9998");
        var kund = await _db.LookupKunder.SingleAsync(x => x.Kundnummer == 990001);
        Assert.AreEqual("Testkonto", konto.Benamning);
        Assert.AreEqual("Testkund", kund.Kundnamn);
        Assert.AreEqual("Lund", kund.Ort);
    }

    [TestMethod]
    public async Task Huvudbok_CalculatesNetAndResolvesDescriptions()
    {
        _db.Kostnadsstalle.Add(new Kostnadsstalle { KostnadsstalleId = "TST", Beskrivning = "Testavdelning" });
        _db.Verifikationer.Add(new Verifikation
        {
            VerifikationNr = 990001, Beskrivning = "Testverifikation",
            Bokforingsdatum = "2026-02-01", Transaktionsdatum = "2026-01-31",
            Kundnummer = 3001, Fakturanr = 101
        });
        _db.Transaktioner.AddRange(
            new Transaktion { Verifikation = 990001, Radnummer = 1, Konto = "1510", Kostnadsstalle = "TST", DebetKr = 125, KreditKr = null },
            new Transaktion { Verifikation = 990001, Radnummer = 2, Konto = "1930", DebetKr = null, KreditKr = 125 });
        await _db.SaveChangesAsync();

        var rows = await _db.HuvudbokOversikt.Where(x => x.Verifikation == 990001)
            .OrderBy(x => x.Radnummer).ToListAsync();
        Assert.HasCount(2, rows);
        Assert.AreEqual("Testverifikation", rows[0].VerifikationBeskrivning);
        Assert.AreEqual("Kundfordringar", rows[0].KontoBenamning);
        Assert.AreEqual("BR-1.kundfordringar", rows[0].Arsredovisningsrad);
        Assert.AreEqual("TST", rows[0].Kostnadsstalle);
        Assert.AreEqual("Testavdelning", rows[0].KostnadsstalleBeskrivning);
        Assert.AreEqual(3001, rows[0].Kundnummer);
        Assert.AreEqual(101, rows[0].Fakturanr);
        Assert.AreEqual("2026-02-01", rows[0].Bokforingsdatum);
        Assert.AreEqual("2026-01-31", rows[0].Transaktionsdatum);
        Assert.AreEqual(125d, rows[0].DebetKr);
        Assert.AreEqual(0d, rows[0].KreditKr);
        Assert.AreEqual(125d, rows[0].NettoKr);
        Assert.AreEqual(-125d, rows[1].NettoKr);
        Assert.AreEqual(0d, rows.Sum(x => x.NettoKr));
    }

    [TestMethod]
    public async Task Kundreskontra_DerivesStatusAndOutstandingAmount()
    {
        _db.Kunder.Add(new Kund { Kundnummer = 990002, Kundnamn = "Reskontrakund" });
        _db.Fakturor.AddRange(
            new Faktura { Fakturanummer = 990001, Kundnummer = 990002, Forfallodatum = new DateTime(2000, 1, 1), BeloppInklMomsKr = 100, BetaltKr = 100 },
            new Faktura { Fakturanummer = 990002, Kundnummer = 990002, Forfallodatum = new DateTime(2000, 1, 1), BeloppInklMomsKr = 100, BetaltKr = 25 },
            new Faktura { Fakturanummer = 990003, Kundnummer = 990002, Forfallodatum = new DateTime(2999, 1, 1), BeloppInklMomsKr = 100, BetaltKr = null },
            new Faktura { Fakturanummer = 990004, Kundnummer = 990002, Forfallodatum = new DateTime(2000, 1, 1), BeloppInklMomsKr = 100, UtestaendeFordr = 0 });
        await _db.SaveChangesAsync();

        var rows = await _db.KundreskontraOversikt.Where(x => x.Kundnummer == 990002)
            .OrderBy(x => x.Fakturanummer).ToListAsync();
        Assert.HasCount(4, rows);
        Assert.AreEqual("Reskontrakund", rows[0].Kundnamn);
        Assert.AreEqual("Betald", rows[0].Status);
        Assert.AreEqual("Forfallen", rows[1].Status);
        Assert.AreEqual(75d, rows[1].UtestaendeFordr);
        Assert.AreEqual("Obetald", rows[2].Status);
        Assert.AreEqual(0d, rows[2].BetaltKr);
        Assert.AreEqual(100d, rows[2].UtestaendeFordr);
        Assert.AreEqual("Betald", rows[3].Status);
    }

    [TestMethod]
    public void Konto_ToStringIncludesNumberAndDescription()
    {
        var konto = new Konto { Kontonummer = "1510", Benamning = "Kundfordringar" };
        Assert.AreEqual("1510 - Kundfordringar", konto.ToString());
    }

}

[TestClass]
public class KontoutdragPopulationTests
{
    [TestMethod]
    [DataRow(1, -360d, 1286539.95d, "ann erik mobil")]
    [DataRow(2, 84730.5d, 1286899.95d, "Inbetalningar Bankgiro")]
    [DataRow(3, -7000d, 1202169.45d, "månadslön Ann")]
    [DataRow(4, -43000d, 1209169.45d, "månadslön Erik")]
    [DataRow(5, -83095d, 1252169.45d, "momsdekl Juli - September 2026")]
    [DataRow(6, -41573d, 1335264.45d, "arb g dekl + deb prel skatt")]
    [DataRow(7, 150632d, 1376837.45d, "Inbetalningar Bankgiro")]
    [DataRow(8, -99d, 1226205.45d, "Månadsavgift Företagskonto")]
    [DataRow(9, -363d, 1226304.45d, "erik annmobil")]
    [DataRow(10, -7000d, 1226667.45d, "månadslön Ann")]
    [DataRow(11, -43000d, 1233667.45d, "månadslön Erik")]
    [DataRow(12, -41573d, 1276667.45d, "arb g dekl prel skatt")]
    [DataRow(13, 150632d, 1318240.45d, "0004880886")]
    [DataRow(14, -99d, 1167608.45d, "Månadsavgift Företagskonto")]
    public void KontoutdragPopulation_ContainsExpectedTransaction(int id, double amount, double balance, string description)
    {
        var row = Kontoutdrag.Population().Single(x => x.ID == id);
        Assert.AreEqual("80005831", row.Kundnummer);
        Assert.AreEqual("SEK", row.Valuta);
        Assert.AreEqual("SEK", row.UrsprungligValuta);
        Assert.AreEqual(amount, row.Belopp);
        Assert.AreEqual(amount, row.UrsprungligtBelopp);
        Assert.AreEqual(balance, row.Saldo);
        Assert.AreEqual(description, row.Transaktionstext);
        Assert.AreEqual(row.Bokforingsdatum, row.Transaktionsdatum);
        Assert.AreEqual(row.Bokforingsdatum, row.Valuteringsdatum);
    }

    [TestMethod]
    public void KontoutdragPopulation_ReturnsIndependentRows()
    {
        var first = Kontoutdrag.Population();
        var second = Kontoutdrag.Population();
        Assert.HasCount(14, first);
        Assert.AreEqual(14, first.Select(x => x.ID).Distinct().Count());
        first[0].Transaktionstext = "Changed";
        Assert.AreEqual("ann erik mobil", second[0].Transaktionstext);
    }
}
