using AdministrationDB.Domain.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AdministrationDB.Tests
{
    [TestClass]
    public class AdministrationDbTestsV2
    {
        private SqliteConnection _connection = null!;
        private DbContextOptions<AdministrationDbContext> _options = null!;

        [TestInitialize]
        public async Task SetupAsync()
        {
            _connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True;");
            await _connection.OpenAsync();

            _options = new DbContextOptionsBuilder<AdministrationDbContext>()
                .UseSqlite(_connection)
                .Options;

            await using var db = CreateContext();
            await db.EnsureDatabaseAndViewsCreatedAsync(CancellationToken.None);
        }

        [TestCleanup]
        public async Task CleanupAsync()
        {
            await _connection.CloseAsync();
            await _connection.DisposeAsync();
        }

        private AdministrationDbContext CreateContext() => new(_options);

        // =====================================================================
        // 1. SCHEMA, EF CORE PROVISIONING & METADATA TESTS
        // =====================================================================

        [TestMethod]
        public async Task EnsureDatabaseAndViewsCreatedAsync_CreatesAll34TablesAnd21Views_AndIsIdempotent()
        {
            // Call a second time to verify CREATE VIEW IF NOT EXISTS idempotency
            await using (var db = CreateContext())
            {
                await db.EnsureDatabaseAndViewsCreatedAsync();
            }

            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "SELECT type, COUNT(*) FROM sqlite_master WHERE type IN ('table', 'view') AND name NOT LIKE 'sqlite_%' GROUP BY type;";

            var counts = new Dictionary<string, int>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                counts[reader.GetString(0)] = reader.GetInt32(1);
            }

            Assert.AreEqual(34, counts["table"], "Expected 34 user tables in SQLite schema.");
            Assert.AreEqual(21, counts["view"], "Expected 21 SQLite views created by EnsureDatabaseAndViewsCreatedAsync.");
        }

        [TestMethod]
        public void DbContext_ModelMetadata_ConfiguresAll34TablesAnd21Views()
        {
            using var db = CreateContext();
            var entityTypes = db.Model.GetEntityTypes().ToList();

            var tables = entityTypes.Where(e => e.GetViewName() == null).ToList();
            var views = entityTypes.Where(e => e.GetViewName() != null).ToList();

            Assert.AreEqual(34, tables.Count, "DbContext should map all 34 base tables.");
            Assert.AreEqual(21, views.Count, "DbContext should map all 21 keyless view entities.");
        }

        // =====================================================================
        // 2. TIER 0 LOOKUP & MASTER DATA CRUD TESTS
        // =====================================================================

        [TestMethod]
        public async Task Tier0_LookupAndMasterEntities_CrudRoundTrip()
        {
            await using (var db = CreateContext())
            {
                db.Betalsatt.Add(new Betalsatt { BetalsattId = "BG", Beskrivning = "Bankgiro" });
                db.Bokforingsar.Add(new Bokforingsar { BokforingsarId = "2026", Start = "2026-01-01", Slut = "2026-12-31", OmStangt = 0 });
                db.Enheter.Add(new Enhet { EnhetId = "tim", Beskrivning = "Timmar" });
                db.Konton.Add(new Konto
                {
                    KontoNr = "1510",
                    Arsredovisningsrad = "1510",
                    Benamning = "Kundfordringar",
                    IBDebetKr = 10000.0,
                    IBKreditKr = 0.0,
                    OmDebet = 1,
                    Skattekonto = "N"
                });
                db.Kostnadsbarare.Add(new Kostnadsbarare { KostnadsbarareId = "IT", Beskrivning = "IT-konsulting" });
                db.Kunder.Add(new Kund
                {
                    Kundnummer = 1001,
                    Kundnamn = "Kungsholmen Tech AB",
                    Box = "Box 123",
                    Postnummer = "112 20",
                    Ort = "Stockholm",
                    KontPersFornamn = "Anna",
                    KontPersEfternamn = "Lindqvist",
                    Forfallodagar = 30,
                    Telefon = "08-5551234",
                    Telefax = "08-5551235",
                    Kommentar = "Nyckelkund",
                    Villkor = "30 dagar netto",
                    IBKredit = 0.0
                });
                db.Landskoder.Add(new Landskod { LandskodId = "SE", Land = "Sverige" });
                db.Menyer.Add(new Meny { MenyId = "REG", Beskrivning = "Registrering", Presentationsordning = 1 });
                db.Momsperioder.Add(new Momsperioder
                {
                    MomsperiodStart = "2026-01-01",
                    MomsperiodSlut = "2026-03-31",
                    SenasteInbetDatum = "2026-05-12",
                    Verifikationsnr = 10
                });
                db.Personalfunktioner.Add(new Personalfunktion { PersonalfunktionId = "ADM", Beskrivning = "Administratör" });
                db.Rapporter.Add(new Rapport
                {
                    RapportId = "RR",
                    Benamning = "Resultaträkning",
                    OmTeckenvandning = 1,
                    OmKol2IB = 0,
                    Kommentar = "Standard RR"
                });
                db.Kontoutdrag.Add(new Kontoutdrag
                {
                    ID = 1,
                    Kundnummer = "1001",
                    Frankontonummer = "5000-123456",
                    Landskod = "SE",
                    Bokforingsdatum = "2026-02-15",
                    Referens = "Faktura 5001",
                    Transaktionsdatum = "2026-02-15",
                    Valuteringsdatum = "2026-02-15",
                    Valuta = "SEK",
                    Belopp = 12500.0,
                    TeckenBelopp = "+",
                    MottagandeKontonummer = "488-0886",
                    UrsprungligValuta = "SEK",
                    UrsprungligtBelopp = 12500.0,
                    EgenReferensID = "REF1",
                    EgenReferens = "Inbetalning",
                    Transaktionskod = "BG",
                    Handelsetext = "Bankgiro inbetalning",
                    Transaktionskodtext = "BG",
                    Transaktionstext = "Kungsholmen Tech AB",
                    Bankgironummer = "488-0886",
                    Saldo = 150000.0,
                    TeckenSaldo = "+"
                });
                db.Betalningar.Add(new Betalning
                {
                    Transdatum = "2026-02-15",
                    Betalsatt = "BG",
                    Gironr = 4880886,
                    Inbetalning = 12500.0,
                    Utbetalning = 0.0,
                    Kundnr = 1001,
                    Kundfakturanr = 5001,
                    Registreringsdatum = "2026-02-16",
                    RegistreradAv = "EH"
                });
                db.Installningar.Add(new Installningar
                {
                    BokforingsarFrom = "2026-01-01",
                    BokforingsarTom = "2026-12-31",
                    Bolagsnamn = "Erik Hartler AB",
                    Organisationsnr = "556944-9035",
                    KontoIngMoms = "2640",
                    KontoUtgMoms = "2610",
                    KontoMomsAvstamning = "2650",
                    KontoIntakterFrom = "3000",
                    KontoIntakterTom = "3999",
                    KontoIntakterKund = "3010",
                    KontoFordranFrom = "1500",
                    KontoFordranTom = "1599",
                    KontoFordranKund = "1510"
                });

                await db.SaveChangesAsync();
            }

            await using (var db = CreateContext())
            {
                Assert.AreEqual("Bankgiro", (await db.Betalsatt.FindAsync("BG"))?.Beskrivning);
                Assert.AreEqual("2026-12-31", (await db.Bokforingsar.FindAsync("2026"))?.Slut);
                Assert.AreEqual("Timmar", (await db.Enheter.FindAsync("tim"))?.Beskrivning);
                Assert.AreEqual("Kundfordringar", (await db.Konton.FindAsync("1510"))?.Benamning);
                Assert.AreEqual("IT-konsulting", (await db.Kostnadsbarare.FindAsync("IT"))?.Beskrivning);
                Assert.AreEqual("Kungsholmen Tech AB", (await db.Kunder.FindAsync(1001))?.Kundnamn);
                Assert.AreEqual("Sverige", (await db.Landskoder.FindAsync("SE"))?.Land);
                Assert.AreEqual("Registrering", (await db.Menyer.FindAsync("REG"))?.Beskrivning);
                Assert.AreEqual(10, (await db.Momsperioder.FindAsync("2026-01-01", "2026-03-31"))?.Verifikationsnr);
                Assert.AreEqual("Administratör", (await db.Personalfunktioner.FindAsync("ADM"))?.Beskrivning);
                Assert.AreEqual("Resultaträkning", (await db.Rapporter.FindAsync("RR"))?.Benamning);
                Assert.AreEqual(12500.0, (await db.Kontoutdrag.FindAsync(1))?.Belopp);
                Assert.AreEqual(12500.0, (await db.Betalningar.FindAsync("2026-02-15", "BG", 4880886))?.Inbetalning);
                Assert.AreEqual("Erik Hartler AB", (await db.Installningar.FindAsync("2026-01-01"))?.Bolagsnamn);
            }
        }

        // =====================================================================
        // 3. RELATIONAL HIERARCHY TESTS (TIERS 1, 2, AND 3)
        // =====================================================================

        [TestMethod]
        public async Task CustomerInvoicingAndProjects_FullHierarchy_PersistsAndNavigates()
        {
            await using (var db = CreateContext())
            {
                var kund = new Kund { Kundnummer = 2001, Kundnamn = "Nordic Retail AB", Ort = "Stockholm" };
                var enhet = new Enhet { EnhetId = "st", Beskrivning = "Styck" };
                var produkt = new Produkt
                {
                    ProduktTjanst = "KONSULT-SR",
                    Beskrivning = "Senior Systemarkitekt",
                    EnhetNavigation = enhet,
                    Enhetspris = 1450.0
                };
                var kontakt = new KontaktpersonKund
                {
                    Kund = kund,
                    Radnummer = 1,
                    Fornamn = "Johan",
                    Efternamn = "Berg",
                    TelefonDirekt = "08-111222",
                    TelefonMobil = "070-111222"
                };
                var faktura = new Faktura
                {
                    Fakturanummer = 9001,
                    Fakturadatum = "2026-11-01",
                    Forfallodatum = "2026-12-01",
                    Utskriftsdatum = "2026-11-01",
                    Kund = kund,
                    Kundnamn = "Nordic Retail AB",
                    BeloppExklMoms = 14500.0,
                    MomsKr = 3625.0,
                    BeloppInklMomsKr = 18125.0,
                    BetaltKr = 0.0,
                    UtestaendeFordr = 18125.0,
                    Momssats = 25.0,
                    Godkann = 1,
                    Projekt = "PRJ-01"
                };
                var fakturarad = new Fakturarad
                {
                    Faktura = faktura,
                    Radnummer = 1,
                    ProduktTjanst = "KONSULT-SR",
                    Enhetspris = 1450.0,
                    EnhetNavigation = enhet,
                    Antal = 10.0,
                    SummaKr = 14500.0
                };

                var funkt = new Personalfunktion { PersonalfunktionId = "PL", Beskrivning = "Projektledare" };
                var personal = new Personal
                {
                    Signatur = "EH",
                    Fornamn = "Erik",
                    Efternamn = "Hartler",
                    PersonalfunktionNavigation = funkt,
                    IntroViaknappar = 1
                };
                var projekt = new Projekt
                {
                    Projektnr = 301,
                    Kund = kund,
                    Kod = "PRJ-01",
                    Beskrivning = "ERP-migrering",
                    ProjektledareNavigation = personal,
                    StartFrom = "2026-01-01",
                    TillOchMed = "2026-12-31",
                    Timpris = 1450.0
                };
                var aktivitet = new ProjektAktivitet
                {
                    Projekt = projekt,
                    Aktivitetsnummer = 1,
                    Leverantorsnummer = 501,
                    StartFrom = "2026-01-01",
                    TillOchMed = "2026-06-30"
                };

                db.AddRange(kund, enhet, produkt, kontakt, faktura, fakturarad, funkt, personal, projekt, aktivitet);
                await db.SaveChangesAsync();
            }

            await using (var db = CreateContext())
            {
                var loadedFaktura = await db.Fakturor
                    .Include(f => f.Kund)
                    .Include(f => f.Rader)
                    .FirstAsync(f => f.Fakturanummer == 9001);

                Assert.AreEqual("Nordic Retail AB", loadedFaktura.Kund?.Kundnamn);
                Assert.AreEqual(1, loadedFaktura.Rader.Count);
                Assert.AreEqual(14500.0, loadedFaktura.Rader.First().SummaKr);

                var loadedProjekt = await db.Projekt
                    .Include(p => p.ProjektledareNavigation)
                    .Include(p => p.Aktiviteter)
                    .FirstAsync(p => p.Projektnr == 301);

                Assert.AreEqual("Erik", loadedProjekt.ProjektledareNavigation?.Fornamn);
                Assert.AreEqual(1, loadedProjekt.Aktiviteter.Count);
            }
        }

        [TestMethod]
        public async Task SupplierInvoicingAndActivities_FullHierarchy_PersistsAndNavigates()
        {
            await using (var db = CreateContext())
            {
                var land = new Landskod { LandskodId = "SE", Land = "Sverige" };
                var lev = new Leverantor
                {
                    Leverantorsnummer = 501,
                    Namn = "MolnHosting Sverige AB",
                    Adress = "Sveavägen 44",
                    Postnummer = "111 34",
                    Ort = "Stockholm",
                    Landskod = land,
                    Telefonnummer = "08-999888"
                };
                var levKontakt = new KontaktpersonLeverantor
                {
                    Leverantor = lev,
                    Radnummer = 1,
                    Fornamn = "Sara",
                    Efternamn = "Holm",
                    TelefonMobil = "073-999888"
                };
                var levFaktura = new LevFaktura
                {
                    LevFakturanummer = 7001,
                    Fakturadatum = "2026-10-15",
                    Forfallodatum = "2026-11-15",
                    Leverantor = lev,
                    BeloppExklMoms = 4000.0,
                    MomsKr = 1000.0,
                    BeloppInklMomsKr = 5000.0,
                    Momssats = 25.0,
                    Godkann = 1
                };
                var levFakturaRad = new LevFakturaRad
                {
                    LevFaktura = levFaktura,
                    Radnummer = 1,
                    ProduktTjanst = "Serverdrift",
                    Enhetspris = 4000.0,
                    Enhet = "mån",
                    Antal = 1.0,
                    SummaKr = 4000.0
                };
                var levProjAkt = new LeverantorProjektAktivitet
                {
                    Projektnummer = 301,
                    Aktivitetsnummer = 1,
                    Leverantor = lev,
                    StartFrom = "2026-02-01",
                    TillOchMed = "2026-05-31"
                };

                db.AddRange(land, lev, levKontakt, levFaktura, levFakturaRad, levProjAkt);
                await db.SaveChangesAsync();
            }

            await using (var db = CreateContext())
            {
                var loadedLev = await db.Leverantorer
                    .Include(l => l.Landskod)
                    .Include(l => l.Kontaktpersoner)
                    .Include(l => l.Leverantorsfakturor)
                        .ThenInclude(lf => lf.Rader)
                    .Include(l => l.ProjektAktiviteter)
                    .FirstAsync(l => l.Leverantorsnummer == 501);

                Assert.AreEqual("Sverige", loadedLev.Landskod?.Land);
                Assert.AreEqual("Sara", loadedLev.Kontaktpersoner.First().Fornamn);
                Assert.AreEqual(5000.0, loadedLev.Leverantorsfakturor.First().BeloppInklMomsKr);
                Assert.AreEqual(1, loadedLev.Leverantorsfakturor.First().Rader.Count);
                Assert.AreEqual(1, loadedLev.ProjektAktiviteter.Count);
            }
        }

        [TestMethod]
        public async Task AccountingTemplatesMenusAndReports_PersistAndNavigate()
        {
            await using (var db = CreateContext())
            {
                var konto1930 = new Konto { KontoNr = "1930", Benamning = "Företagskonto", OmDebet = 1 };
                var konto3010 = new Konto { KontoNr = "3010", Benamning = "Försäljning tjänster", OmDebet = 0 };
                var konto2610 = new Konto { KontoNr = "2610", Benamning = "Utgående moms 25%", OmDebet = 0 };

                var mall = new MallVerifikat
                {
                    Kortkod = "FÖRS25",
                    Konto = konto1930,
                    OmDebet100Proc = 1,
                    Anvands = "Kontantförsäljning 25% moms",
                    Frekvens = "Månad",
                    Belopp100Proc = 1000.0,
                    OmKundnrSpec = 0
                };
                var mallRad1 = new MallTransaktioner { MallVerifikat = mall, Radnr = 1, DebetProc = 100.0, KreditProc = 0.0, KontoNavigation = konto1930 };
                var mallRad2 = new MallTransaktioner { MallVerifikat = mall, Radnr = 2, DebetProc = 0.0, KreditProc = 80.0, KontoNavigation = konto3010 };
                var mallRad3 = new MallTransaktioner { MallVerifikat = mall, Radnr = 3, DebetProc = 0.0, KreditProc = 20.0, KontoNavigation = konto2610 };

                var rapport = new Rapport { RapportId = "BR", Benamning = "Balansräkning", OmTeckenvandning = 0, OmKol2IB = 1 };
                var rapportRad = new RapportRad
                {
                    RapportNavigation = rapport,
                    Radnr = 10,
                    KontoFrom = "1930",
                    KontoTom = "1930",
                    Radbenamning = "Kassa och bank",
                    OmAdderaIB = 1
                };

                var funkt = new Personalfunktion { PersonalfunktionId = "EKO", Beskrivning = "Ekonomi" };
                var pers = new Personal { Signatur = "AL", Fornamn = "Anna", Efternamn = "Lind", PersonalfunktionNavigation = funkt };
                var meny = new Meny { MenyId = "RAP", Beskrivning = "Rapporter", Presentationsordning = 2 };
                var menyval = new Menyval { Menyvalsnr = 10, MenyvalNamn = "Huvudbok", MenyNavigation = meny, Report = "rpt_Huvudbok" };
                var menyFunkt = new MenyvalPersFunkt { PersonalfunktionNavigation = funkt, Menyvalsnummer = 10 };
                var menyPers = new MenyvalPerson { Personal = pers, Menyval = menyval, AnvandAntal = 5, AnvandSenast = "2026-12-10", MakeCmd = 1 };

                db.AddRange(
                    konto1930, konto3010, konto2610,
                    mall, mallRad1, mallRad2, mallRad3,
                    rapport, rapportRad,
                    funkt, pers, meny, menyval, menyFunkt, menyPers);

                await db.SaveChangesAsync();
            }

            await using (var db = CreateContext())
            {
                var loadedMall = await db.MallVerifikat
                    .Include(m => m.MallTransaktioner)
                    .FirstAsync(m => m.Kortkod == "FÖRS25");
                Assert.AreEqual(3, loadedMall.MallTransaktioner.Count);

                var loadedRapport = await db.Rapporter
                    .Include(r => r.Rader)
                    .FirstAsync(r => r.RapportId == "BR");
                Assert.AreEqual("Kassa och bank", loadedRapport.Rader.First().Radbenamning);

                var loadedMenyPers = await db.MenyvalPerson
                    .Include(mp => mp.Personal)
                    .Include(mp => mp.Menyval)
                    .FirstAsync(mp => mp.Anvandare == "AL" && mp.Menyvalsnummer == 10);
                Assert.AreEqual("Huvudbok", loadedMenyPers.Menyval?.MenyvalNamn);
            }
        }

        // =====================================================================
        // 4. ALL 21 SQLITE VIEW DBSETS & BUSINESS LOGIC TESTS
        // =====================================================================

        [TestMethod]
        public async Task View_KundreskontraOversikt_ComputesStatusesAccurately()
        {
            await using (var db = CreateContext())
            {
                var kund = new Kund { Kundnummer = 3001, Kundnamn = "Svea Bygg AB" };
                db.Kunder.Add(kund);

                db.Fakturor.AddRange(
                    new Faktura
                    {
                        Fakturanummer = 101,
                        Fakturadatum = "2026-01-10",
                        Forfallodatum = "2026-02-10",
                        Kund = kund,
                        BeloppInklMomsKr = 10000.0,
                        BetaltKr = 10000.0,
                        UtestaendeFordr = 0.0
                    },
                    new Faktura
                    {
                        Fakturanummer = 102,
                        Fakturadatum = "2020-01-10",
                        Forfallodatum = "2020-02-10",
                        Kund = kund,
                        BeloppInklMomsKr = 5000.0,
                        BetaltKr = 1000.0,
                        UtestaendeFordr = null // Should compute 5000 - 1000 = 4000
                    },
                    new Faktura
                    {
                        Fakturanummer = 103,
                        Fakturadatum = "2099-01-10",
                        Forfallodatum = "2099-02-10",
                        Kund = kund,
                        BeloppInklMomsKr = 7500.0,
                        BetaltKr = 0.0,
                        UtestaendeFordr = 7500.0
                    }
                );

                await db.SaveChangesAsync();
            }

            await using (var db = CreateContext())
            {
                var rows = await db.KundreskontraOversikt.ToListAsync();
                Assert.AreEqual(3, rows.Count);

                var paid = rows.Single(r => r.Fakturanummer == 101);
                Assert.AreEqual("Betald", paid.Status);
                Assert.AreEqual(0.0, paid.UtestaendeFordr);

                var overdue = rows.Single(r => r.Fakturanummer == 102);
                Assert.AreEqual("Forfallen", overdue.Status);
                Assert.AreEqual(4000.0, overdue.UtestaendeFordr);

                var unpaid = rows.Single(r => r.Fakturanummer == 103);
                Assert.AreEqual("Obetald", unpaid.Status);
                Assert.AreEqual(7500.0, unpaid.UtestaendeFordr);
            }
        }

        [TestMethod]
        public async Task View_HuvudbokOversikt_ReturnsBalancedLedgerEntries()
        {
            await using (var db = CreateContext())
            {
                var konto1510 = new Konto { KontoNr = "1510", Benamning = "Kundfordringar", Arsredovisningsrad = "1510" };
                var konto3010 = new Konto { KontoNr = "3010", Benamning = "Försäljning", Arsredovisningsrad = "3010" };
                var kb = new Kostnadsbarare { KostnadsbarareId = "S1", Beskrivning = "Stockholm" };

                var ver = new Verifikation
                {
                    VerifikationNr = 500,
                    Bokforingsdatum = "2026-12-01",
                    Transaktionsdatum = "2026-12-01",
                    Beskrivning = "Kundfaktura 9001",
                    DebetKr = 12500.0,
                    KreditKr = 12500.0,
                    Kundnummer = 1001,
                    Fakturanr = 9001
                };

                db.AddRange(
                    konto1510,
                    konto3010,
                    kb,
                    ver,
                    new Transaktion { VerifikationNavigation = ver, Radnummer = 1, KontoNavigation = konto1510, KostnadsbarareNavigation = kb, DebetKr = 12500.0, KreditKr = 0.0 },
                    new Transaktion { VerifikationNavigation = ver, Radnummer = 2, KontoNavigation = konto3010, KostnadsbarareNavigation = kb, DebetKr = 0.0, KreditKr = 12500.0 }
                );

                await db.SaveChangesAsync();
            }

            await using (var db = CreateContext())
            {
                var ledgerRows = await db.HuvudbokOversikt.ToListAsync();
                Assert.AreEqual(2, ledgerRows.Count);
                Assert.AreEqual(12500.0, ledgerRows[0].NettoKr);
                Assert.AreEqual(-12500.0, ledgerRows[1].NettoKr);
                Assert.AreEqual(0.0, ledgerRows.Sum(r => r.NettoKr), "General ledger voucher must balance to zero.");
            }
        }

        [TestMethod]
        public async Task All19LookupViewDbSets_QueryAndReturnExpectedData()
        {
            await using (var db = CreateContext())
            {
                var land = new Landskod { LandskodId = "SE", Land = "Sverige" };
                var enhet = new Enhet { EnhetId = "tim", Beskrivning = "Timmar" };
                var kund1 = new Kund { Kundnummer = 1002, Kundnamn = "Zeta Konsult AB", Ort = "Göteborg" };
                var kund2 = new Kund { Kundnummer = 1001, Kundnamn = "Alpha Tech AB", Ort = "Stockholm" };
                var lev = new Leverantor { Leverantorsnummer = 501, Namn = "Leverantör A", Adress = "Storgatan 1", Ort = "Malmö", Landskod = land };
                var meny = new Meny { MenyId = "M1", Beskrivning = "Huvudmeny" };
                var menyval = new Menyval { Menyvalsnr = 1, MenyvalNamn = "Fakturor", MenyNavigation = meny, Beskrivning = "Hantera fakturor" };
                var funkt = new Personalfunktion { PersonalfunktionId = "ADM", Beskrivning = "Admin" };
                var pers = new Personal { Signatur = "EH", Fornamn = "Erik", Efternamn = "Hartler", PersonalfunktionNavigation = funkt };
                var produkt = new Produkt { ProduktTjanst = "UTV", Beskrivning = "Systemutveckling", EnhetNavigation = enhet, Enhetspris = 1200.0 };
                var rapport = new Rapport { RapportId = "RR", Benamning = "Resultaträkning" };
                var faktura = new Faktura { Fakturanummer = 8001, Fakturadatum = "2026-12-01", Kund = kund2, Kundnamn = "Alpha Tech AB" };

                db.AddRange(
                    new Betalsatt { BetalsattId = "PG", Beskrivning = "PlusGiro" },
                    enhet,
                    faktura,
                    new Konto { KontoNr = "1930", Benamning = "Företagskonto" },
                    new Kostnadsbarare { KostnadsbarareId = "ADM", Beskrivning = "Administration" },
                    kund1,
                    kund2,
                    land,
                    lev,
                    meny,
                    menyval,
                    funkt,
                    pers,
                    produkt,
                    rapport
                );

                await db.SaveChangesAsync();
            }

            await using (var db = CreateContext())
            {
                // 1. v_Lookup_Betalsatt
                var betalsatt = await db.LookupBetalsatt.SingleAsync();
                Assert.AreEqual("PG", betalsatt.Betalsatt);

                // 2. v_Lookup_Enhet
                var enhet = await db.LookupEnheter.SingleAsync();
                Assert.AreEqual("tim", enhet.Enhet);

                // 3. v_Lookup_Faktura
                var faktura = await db.LookupFakturor.SingleAsync();
                Assert.AreEqual(8001, faktura.Fakturanummer);

                // 4. v_Lookup_Faktura_Verifikation
                var fakturaVer = await db.LookupFakturaVerifikationer.SingleAsync();
                Assert.AreEqual("2026-12-01", fakturaVer.Fakturadatum);

                // 5. v_Lookup_Konto
                var konto = await db.LookupKonton.SingleAsync();
                Assert.AreEqual("1930", konto.Konto);

                // 6. v_Lookup_Kostnadsbarare
                var kb = await db.LookupKostnadsbarare.SingleAsync();
                Assert.AreEqual("ADM", kb.Kostnadsbarare);

                // 7. v_Lookup_Kund (ordered by Kundnummer)
                var kunder = await db.LookupKunder.ToListAsync();
                Assert.AreEqual(2, kunder.Count);
                Assert.AreEqual(1001, kunder[0].Kundnummer);

                // 8. v_Lookup_Kund_MedOrt (ordered by Kundnummer)
                var kunderMedOrt = await db.LookupKunderMedOrt.ToListAsync();
                Assert.AreEqual("Stockholm", kunderMedOrt[0].Ort);

                // 9. v_Lookup_Kund_ByNamn (ordered by Kundnamn)
                var kunderByNamn = await db.LookupKunderByNamn.ToListAsync();
                Assert.AreEqual("Alpha Tech AB", kunderByNamn[0].Kundnamn);
                Assert.AreEqual("Zeta Konsult AB", kunderByNamn[1].Kundnamn);

                // 10. v_Lookup_Landskod
                var land = await db.LookupLandskoder.SingleAsync();
                Assert.AreEqual("SE", land.Landskod);

                // 11. v_Lookup_Leverantor
                var lev = await db.LookupLeverantorer.SingleAsync();
                Assert.AreEqual("Leverantör A", lev.Namn);

                // 12. v_Lookup_Leverantor_Adress
                var levAdr = await db.LookupLeverantorerAdress.SingleAsync();
                Assert.AreEqual("Storgatan 1", levAdr.Adress);

                // 13. v_Lookup_Meny
                var meny = await db.LookupMenyer.SingleAsync();
                Assert.AreEqual("M1", meny.Meny);

                // 14. v_Lookup_Menyval
                var menyval = await db.LookupMenyval.SingleAsync();
                Assert.AreEqual("Fakturor", menyval.Menyval);

                // 15. v_Lookup_Personal
                var pers = await db.LookupPersonal.SingleAsync();
                Assert.AreEqual("EH", pers.Signatur);

                // 16. v_Lookup_Personal_FullNamn
                var persFull = await db.LookupPersonalFullNamn.SingleAsync();
                Assert.AreEqual("Erik Hartler", persFull.Namn);

                // 17. v_Lookup_Personalfunktion
                var funkt = await db.LookupPersonalfunktioner.SingleAsync();
                Assert.AreEqual("ADM", funkt.Personalfunktion);

                // 18. v_Lookup_Produkt
                var prod = await db.LookupProdukter.SingleAsync();
                Assert.AreEqual("UTV", prod.ProduktTjanst);

                // 19. v_Lookup_Rapport
                var rap = await db.LookupRapporter.SingleAsync();
                Assert.AreEqual("RR", rap.Rapport);
            }
        }

        // =====================================================================
        // 5. REFERENTIAL INTEGRITY / FOREIGN KEY ENFORCEMENT TEST
        // =====================================================================

        [TestMethod]
        public async Task ForeignKeyConstraint_InsertingOrphanFaktura_ThrowsDbUpdateException()
        {
            await using var db = CreateContext();
            db.Fakturor.Add(new Faktura
            {
                Fakturanummer = 9999,
                Kundnummer = 999999 // Non-existent Kund
            });

            await Assert.ThrowsExactlyAsync<DbUpdateException>(async () =>
            {
                await db.SaveChangesAsync();
            });
        }
    }
}
