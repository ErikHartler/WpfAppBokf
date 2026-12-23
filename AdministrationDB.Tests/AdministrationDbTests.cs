using EfData.Data;
using EfData.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AdministrationDB.Tests
{
    [TestClass]
    public class AdministrationDbTests
    {
        private readonly SqliteConnection _connection = new("Data Source=:memory:");
        private DbContextOptions<AdministrationDbContext> _options = null!;
        protected AdministrationDbContext Context { get; private set; } = null!;

        [TestInitialize]
        public async ValueTask InitializeAsync()
        {
            await AdministrationDbContext.CreateEfDatabaseAsync(_connection, CancellationToken.None);
            var options = new DbContextOptionsBuilder<AdministrationDbContext>()
                       .UseSqlite(_connection)
                       .Options;
            _options = options;
        }
       

        [TestCleanup]
        public async Task CleanupAsync()
        {
            await _connection.CloseAsync();
            await _connection.DisposeAsync();
        }

        private AdministrationDbContext CreateContext() {
            var db=new AdministrationDbContext(_options);
            return db;
        }


        // =====================================================================
        // 1. SCHEMA, EF CORE PROVISIONING & METADATA TESTS
        // =====================================================================

        [TestMethod]
        public async Task EnsureDatabaseAndViewsCreatedAsync_CreatesAll34TablesAnd21Views_AndIsIdempotent()
        {
            CancellationToken cancellationToken = new();
            // Call a second time to verify CREATE VIEW IF NOT EXISTS idempotency
            await using (var db = CreateContext())
            {
                

                using var cmd = _connection.CreateCommand();
                cmd.CommandText = "SELECT type, COUNT(*) FROM sqlite_master WHERE type IN ('table', 'view') AND name NOT LIKE 'sqlite_%' GROUP BY type;";

                var counts = new Dictionary<string, int>();
                using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    counts[reader.GetString(0)] = reader.GetInt32(1);
                }

                int expectedTableCount = 37;
                int expectedViewCount = 48;


                Assert.AreEqual(expectedTableCount, counts["table"], $"DbContext should map all {expectedTableCount} base tables, was {counts["table"]}.");
                Assert.AreEqual(expectedViewCount, counts["view"], $"DbContext should map all {expectedViewCount} keyless view entities, was {counts["view"]}.");
            }
        }

        // =====================================================================
        // 2. TIER 0 LOOKUP & MASTER DATA CRUD TESTS
        // =====================================================================

        [TestMethod]
        public async Task SchemaInitialization_CreatesAll34TablesAnd48Views()
        {
            CancellationToken cancellationToken = new();
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "SELECT type, COUNT(*) FROM sqlite_master WHERE type IN ('table', 'view') AND name NOT LIKE 'sqlite_%' GROUP BY type;";

            var counts = new Dictionary<string, int>();
            using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                counts[reader.GetString(0)] = reader.GetInt32(1);
            }

            Assert.AreEqual(37, counts["table"], "Expected 37 user tables in SQLite schema.");
            Assert.AreEqual(48, counts["view"], "Expected 21 SQLite views replicating saved Access queries.");
        }

        [TestMethod]
        public void DbContext_ModelMetadata_ConfiguresAll34DbSetsAnd5Views()
        {

            int expectedTableCount = 37;
            int expectedViewCount = 5;
            
            using var db = CreateContext();
            var entityTypes = db.Model.GetEntityTypes().ToList();

            var tables = entityTypes.Where(static e => e.GetViewName() == null).ToList();
            var views = entityTypes.Where(static e => e.GetViewName() != null).ToList();

            Assert.HasCount(expectedTableCount, tables, $"DbContext should map all {expectedTableCount} base tables, was {tables.Count}.");
            Assert.HasCount(expectedViewCount, views, $"DbContext should map all {expectedViewCount} keyless view entities, was {views.Count}.");
        }

        // =====================================================================
        // 2. TIER 0 LOOKUP & MASTER DATA CRUD TESTS
        // =====================================================================

        [TestMethod]
        public async Task Tier0_LookupAndMasterEntities_CrudRoundTrip()
        {
            CancellationToken cancellationToken = new();
            using (var db = CreateContext())
            {
                db.Betalsatts.Add(new Betalsatt { Kod = "BG", Beskrivning = "Bankgiro" });
                db.Bokforingsar.Add(new Bokforingsar { BokforingsarId = "1926", Start = DateTime.Parse("1926-01-01"), Slut = DateTime.Parse("1926-12-31"), OmStangt = false });
                db.Enheter.Add(new Enhet { Kod = "tim", Beskrivning = "Timmar" });
                db.Konton.Add(new Konto
                {
                    Kontonummer = "1510?",
                    Arsredovisningsrad = "1510",
                    Benamning = "Kundfordringar",
                    IbDebetKr = 10000,
                    IbKreditKr = 0,
                    OmDebet = true,
                    Skattekonto = "N"
                });
                db.Kostnadsstalle.Add(new Kostnadsstalle { KostnadsstalleId = "IT", Beskrivning = "IT-konsulting" });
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
                db.Landskoder.Add(new Landskod { Kod = "SE", Land = "Sverige" });
                db.Menyer.Add(new Meny { MenyId = "REG", Beskrivning = "Registrering", Presentationsordning = 1 });
                db.Momsperioder.Add(new Momsperiod
                {
                    MomsperiodStart = "1926-01-01",
                    MomsperiodSlut = "1926-03-31",
                    SenasteInbetDatum = "1926-05-12",
                    Verifikationsnr = 10
                });
                db.Personalfunktioner.Add(new Personalfunktion { PersonalfunktionId = "ADM", Beskrivning = "Administratör" });
                db.Rapporter.Add(new Rapport
                {
                    RapportId = "RR?",
                    Benamning = "Resultaträkning",
                    OmTeckenvandning = 1,
                    OmKol2IB = 0,
                    Kommentar = "Standard RR"
                });
                db.Kontoutdrag.Add(new Kontoutdrag
                {
                    ID = -1,
                    Kundnummer = "1001",
                    Frankontonummer = "5000-123456",
                    Landskod = "SE",
                    Bokforingsdatum = DateTime.Parse("1926-02-15"),
                    Referens = "Faktura 5001",
                    Transaktionsdatum = DateTime.Parse("1926-02-15"),
                    Valuteringsdatum = DateTime.Parse("1926-02-15"),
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
                    Transdatum = DateTime.Parse("1926-02-15"),
                    Betalsatt = "BG",
                    Gironr = 4880886,
                    Inbetalning = 12500.0,
                    Utbetalning = 0.0,
                    Kundnr = 1001,
                    Kundfakturanr = 5001,
                    Leverantorsnr = null,
                    Levfakturanr = null,
                    Registreringsdatum = DateTime.Parse("1926-02-16"),
                    RegistreradAv = "EH"
                });
                List<Konto> kontolista = Konto.Population();
                db.InstallningarLista.Add(new Installning
                {
                    BokforingsarFrom = DateTime.Parse("1926-01-01"),
                    BokforingsarTom = DateTime.Parse("1926-12-31"),
                    Bolagsnamn = "Erik Hartler AB",
                    Organisationsnr = "556944-9035",
                    KontoIngMoms = "2641",
                    KontoUtgMoms = "2611",
                    KontoMomsAvstamning = "2650",
                    KontoIntakterFrom = "3001",
                    KontoIntakterTom = "3740",
                    KontoIntakterKund = "3001",
                    KontoFordranFrom = "1510",
                    KontoFordranTom = "1510",
                    KontoFordranKund = "1510"
                });

                await db.SaveChangesAsync(cancellationToken);
            }

            using (AdministrationDbContext db = CreateContext())
            {
                Assert.AreEqual("Bankgiro", (await db.Betalsatts.FindAsync("BG", TestContext.CancellationToken))?.Beskrivning);
                Assert.AreEqual(DateTime.Parse("1926-12-31"), (await db.Bokforingsar.FindAsync("1926",  TestContext.CancellationToken))?.Slut);
                Assert.AreEqual("Timmar", (await db.Enheter.FindAsync("tim",  TestContext.CancellationToken))?.Beskrivning);
                Assert.AreEqual("Kundfordringar", (await db.Konton.FindAsync("1510", TestContext.CancellationToken))?.Benamning);
                Assert.AreEqual("IT-konsulting", (await db.Kostnadsstalle.FindAsync("IT", TestContext.CancellationToken))?.Beskrivning);
                Assert.AreEqual("Kungsholmen Tech AB", (await db.Kunder.FindAsync(1001,  TestContext.CancellationToken))?.Kundnamn);
                Assert.AreEqual("Sverige", (await db.Landskoder.FindAsync("SE",  TestContext.CancellationToken))?.Land);
                Assert.AreEqual("Registrering", (await db.Menyer.FindAsync("REG", TestContext.CancellationToken))?.Beskrivning);
                Assert.AreEqual(10, (await db.Momsperioder.FindAsync("1926-01-01", "1926-03-31", TestContext.CancellationToken))?.Verifikationsnr);
                Assert.AreEqual("Administratör", (await db.Personalfunktioner.FindAsync("ADM",  TestContext.CancellationToken))?.Beskrivning);
                Assert.AreEqual("Resultaträkning", (await db.Rapporter.FindAsync("RR?", TestContext.CancellationToken))?.Benamning);
                Assert.AreEqual(12500.0, (await db.Kontoutdrag.FindAsync(-1, TestContext.CancellationToken))?.Belopp);
                Assert.AreEqual(12500.0, (await db.Betalningar.FindAsync(DateTime.Parse("1926-02-15"), "BG", 4880886, TestContext.CancellationToken))?.Inbetalning);
                
            }
        }

        // =====================================================================
        // 3. RELATIONAL HIERARCHY TESTS (TIERS 1, 2, AND 3)
        // =====================================================================

        [TestMethod]
        public async Task CustomerInvoicingAndProjects_FullHierarchy_PersistsAndNavigates()
        {
            CancellationToken cancellationToken = new();
            using (var db = CreateContext())
            {
                var kund = new Kund { Kundnummer = 2001, Kundnamn = "Nordic Retail AB", Ort = "Stockholm" };
                var enhet = new Enhet { Kod = "st", Beskrivning = "Styck" };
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
                    Fakturadatum = DateTime.Parse("2026-11-01"),
                    Forfallodatum = DateTime.Parse("2026-12-01"),
                    Utskriftsdatum = DateTime.Parse("2026-11-01"),
                    Kundnummer  = kund.Kundnummer,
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
                await db.SaveChangesAsync(cancellationToken);
            }

            using (var db = CreateContext())
            {
                var loadedFaktura = await db.Fakturor
                    .Include(static f => f.KundNavigation )
                    .Include(static f => f.Rader)
                    .FirstAsync(static f => f.Fakturanummer == 9001, cancellationToken);

                Assert.AreEqual("Nordic Retail AB", loadedFaktura.KundNavigation?.Kundnamn);
                Assert.HasCount(1, loadedFaktura.Rader);
                Assert.AreEqual(14500.0, loadedFaktura.Rader.First().SummaKr);

                var loadedProjekt = await db.Projekt
                    .Include(static p => p.ProjektledareNavigation)
                    .Include(static p => p.Aktiviteter)
                    .FirstAsync(static p => p.Projektnr == 301, cancellationToken);

                Assert.AreEqual("Erik", loadedProjekt.ProjektledareNavigation?.Fornamn);
                Assert.HasCount(1, loadedProjekt.Aktiviteter);
            }
        }

        [TestMethod]
        public async Task SupplierInvoicingAndActivities_FullHierarchy_PersistsAndNavigates()
        {
            CancellationToken cancellationToken = new();
            using (var db = CreateContext())
            {
                var land = new Landskod { Kod = "SE", Land = "Sverige" };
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
                await db.SaveChangesAsync(cancellationToken);
            }

            using (var db = CreateContext())
            {
                var loadedLev = await db.Leverantorer
                    .Include(static l => l.Landskod)
                    .Include(static l => l.Kontaktpersoner)
                    .Include(static l => l.Leverantorsfakturor)
                        .ThenInclude(static lf => lf.Rader)
                    .Include(static l => l.ProjektAktiviteter)
                    .FirstAsync(static l => l.Leverantorsnummer == 501, cancellationToken);

                Assert.AreEqual("Sverige", loadedLev.Landskod?.Land);
                Assert.AreEqual("Sara", loadedLev.Kontaktpersoner.First().Fornamn);
                Assert.AreEqual(5000.0, loadedLev.Leverantorsfakturor.First().BeloppInklMomsKr);
                Assert.HasCount(1, loadedLev.Leverantorsfakturor.First().Rader);
                Assert.HasCount(1, loadedLev.ProjektAktiviteter);
            }
        }

        [TestMethod]
        public async Task AccountingTemplatesMenusAndReports_PersistAndNavigate()
        {
            CancellationToken cancellationToken = new();
            using (var db = CreateContext())
            {
                var konto1930 = new Konto { Kontonummer = "1930?", Benamning = "Företagskonto", OmDebet = true,Kontoklass=1 };
                var konto3010 = new Konto { Kontonummer = "3010?", Benamning = "Försäljning tjänster", OmDebet = false, Kontoklass = 3 };
                var konto2610 = new Konto { Kontonummer = "2610?", Benamning = "Utgående moms 25%", OmDebet = false, Kontoklass = 2 };

                var mall = new MallVerifikat
                {
                    Kortkod = "FÖRS25?",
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

                var rapport = new Rapport { RapportId = "BR?", Benamning = "Balansräkning", OmTeckenvandning = 0, OmKol2IB = 1 };
                var rapportRad = new RapportRad
                {
                    RapportNavigation = rapport,
                    Radnr = 10,
                    KontoFrom = "1930",
                    KontoTom = "1930",
                    Radbenamning = "Kassa och bank",
                    OmAdderaIB = 1
                };

                var funkt = new Personalfunktion { PersonalfunktionId = "EKO?", Beskrivning = "Ekonomi" };
                var pers = new Personal { Signatur = "AL?", Fornamn = "Anna", Efternamn = "Lind", PersonalfunktionNavigation = funkt };
                var meny = new Meny { MenyId = "RAP?", Beskrivning = "Rapporter", Presentationsordning = 2 };
                var menyval = new Menyval { Menyvalsnr = 100, MenyvalNamn = "Huvudbok", MenyNavigation = meny, Report = "rpt_Huvudbok" };
                var menyFunkt = new MenyvalPersFunkt { PersonalfunktionNavigation = funkt, Menyvalsnummer = 10 };
                var menyPers = new MenyvalPerson { Personal = pers, Menyval = menyval, AnvandAntal = 5, AnvandSenast = "2026-12-10", MakeCmd = 1 };

                db.AddRange(
                    konto1930, konto3010, konto2610,
                    mall, mallRad1, mallRad2, mallRad3,
                    rapport, rapportRad,
                    funkt, pers, meny, menyval, menyFunkt, menyPers);

                await db.SaveChangesAsync(cancellationToken);
            }

            using (var db = CreateContext())
            {
                var loadedMall = await db.MallVerifikat
                    .Include(static m => m.MallTransaktioner)
                    .FirstAsync(static m => m.Kortkod == "FÖRS25?", TestContext.CancellationToken);
                Assert.HasCount(3, loadedMall.MallTransaktioner);

                var loadedRapport = await db.Rapporter
                    .Include(static r => r.Rader)
                    .FirstAsync(static r => r.RapportId == "BR?", TestContext.CancellationToken);
                Assert.AreEqual("Kassa och bank", loadedRapport.Rader.First().Radbenamning);

                var loadedMenyPers = await db.MenyvalPerson
                    .Include(static mp => mp.Personal)
                    .Include(static mp => mp.Menyval)
                    .FirstAsync(static mp => mp.Anvandare == "AL?" && mp.Menyvalsnummer == 100, TestContext.CancellationToken);
                Assert.AreEqual("Huvudbok", loadedMenyPers.Menyval?.MenyvalNamn);
            }
        }

        // =====================================================================
        // 4. SQLITE VIEWS & BUSINESS LOGIC TESTS
        // =====================================================================

        [TestMethod]
        public async Task View_KundreskontraOversikt_ComputesStatusesAccurately()
        {
            CancellationToken cancellationToken = new();
            List<KundreskontraOversiktView> initialKundreskontraOversiktrows;
            using (var db = CreateContext())
            {
                initialKundreskontraOversiktrows = await db.KundreskontraOversikt.ToListAsync(cancellationToken);
                var kund = new Kund { Kundnummer = -3001, Kundnamn = "Svea Bygg AB" };
                db.Kunder.Add(kund);

                // 1. Paid invoice
                db.Fakturor.Add(new Faktura
                {
                    Fakturanummer = -1010,
                    Fakturadatum = DateTime.Parse("2026-01-10"),
                    Forfallodatum = DateTime.Parse("2026-02-10"),
                    Kundnummer = kund.Kundnummer,
                    BeloppInklMomsKr = 10000.0,
                    BetaltKr = 10000.0,
                    UtestaendeFordr = 0.0
                });

                // 2. Overdue invoice (Forfallodatum in the past)
                db.Fakturor.Add(new Faktura
                {
                    Fakturanummer = -1020,
                    Fakturadatum = DateTime.Parse("2020-01-10"),
                    Forfallodatum = DateTime.Parse("2020-02-10"),
                    Kundnummer = kund.Kundnummer    ,
                    BeloppInklMomsKr = 5000.0,
                    BetaltKr = 1000.0,
                    UtestaendeFordr = null // Should compute 5000 - 1000 = 4000
                });

                // 3. Open future invoice
                db.Fakturor.Add(new Faktura
                {
                    Fakturanummer = -1030,
                    Fakturadatum = DateTime.Parse("2099-01-10"),
                    Forfallodatum = DateTime.Parse("2099-02-10"),
                    Kundnummer = kund.Kundnummer,
                    BeloppInklMomsKr = 7500.0,
                    BetaltKr = 0.0,
                    UtestaendeFordr = 7500.0
                });

                await db.SaveChangesAsync(cancellationToken);
            }

            using (var db = CreateContext())
            {
                List<KundreskontraOversiktView> rows = await db.KundreskontraOversikt.ToListAsync(cancellationToken);
                Assert.HasCount(initialKundreskontraOversiktrows.Count+3, rows);

                var paid = rows.Single(static row  => row.Fakturanummer == -1010);
                Assert.AreEqual("Betald", paid.Status);
                Assert.AreEqual(0.0, paid.UtestaendeFordr);

                var overdue = rows.Single(static row => row.Fakturanummer == -1020);
                Assert.AreEqual("Forfallen", overdue.Status);
                Assert.AreEqual(4000.0, overdue.UtestaendeFordr);

                var unpaid = rows.Single(static row => row.Fakturanummer == -1030);
                Assert.AreEqual("Obetald", unpaid.Status);
                Assert.AreEqual(7500.0, unpaid.UtestaendeFordr);
            }
        }

        [TestMethod]
        public async Task View_HuvudbokOversikt_And_LookupViews_ReturnExpectedData()
        {
            int initialKonton=0;
            List<HuvudbokOversiktView> initialledgerRows;
            using (var db = CreateContext())
            {
                initialKonton = await db.Konton.CountAsync(TestContext.CancellationToken);
                initialledgerRows = await db.HuvudbokOversikt.ToListAsync(TestContext.CancellationToken);
                var konto1510 = new Konto { Kontonummer = "1510?", Benamning = "Kundfordringar", Arsredovisningsrad = "1510" };
                var konto3010 = new Konto { Kontonummer = "3010?", Benamning = "Försäljning", Arsredovisningsrad = "3010" };
                var kb = new Kostnadsstalle { KostnadsstalleId = "S1", Beskrivning = "Stockholm" };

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
                    new Transaktion { VerifikationNavigation = ver, Radnummer = 1, KontoNavigation = konto1510, KostnadsstalleNavigation = kb, DebetKr = 12500.0, KreditKr = 0.0 },
                    new Transaktion { VerifikationNavigation = ver, Radnummer = 2, KontoNavigation = konto3010, KostnadsstalleNavigation = kb, DebetKr = 0.0, KreditKr = 12500.0 },
                    new Kund { Kundnummer = 1001, Kundnamn = "Testkund AB?", Ort = "Stockholm" },
                    new Personal { Signatur = "EH", Fornamn = "Erik", Efternamn = "Hartler?" }
                );

                await db.SaveChangesAsync(TestContext.CancellationToken);
            }
            
            using (var db = CreateContext())
            {
                
               
                var ledgerRows = await db.HuvudbokOversikt.ToListAsync(TestContext.CancellationToken);
                Assert.HasCount(initialledgerRows.Count + 2, ledgerRows);
                Assert.AreEqual(12500.0, ledgerRows[0].NettoKr);
                Assert.AreEqual(-12500.0, ledgerRows[1].NettoKr);
                Assert.AreEqual(0.0, ledgerRows.Sum(static r => r.NettoKr), "General ledger voucher must balance to zero.");

                var lookupKonton = await db.LookupKonton.ToListAsync(TestContext.CancellationToken);
                Assert.HasCount(initialKonton+2, lookupKonton);

                var lookupKund = await db.LookupKunder.FirstOrDefaultAsync(k=>k.Kundnamn== "Testkund AB?", TestContext.CancellationToken);
                Assert.IsNotNull(lookupKund);

                var lookupPersonal = await db.LookupPersonalFullNamn.FirstOrDefaultAsync(p=>p.Namn== "Erik Hartler?", TestContext.CancellationToken);
                Assert.IsNotNull(lookupPersonal);
            }
        }

        // =====================================================================
        // 5. REFERENTIAL INTEGRITY / FOREIGN KEY ENFORCEMENT TEST
        // =====================================================================

        [TestMethod]
        public async Task ForeignKeyConstraint_InsertingOrphanFaktura_ThrowsDbUpdateException()
        {
            using var db = CreateContext();
            db.Fakturor.Add(new Faktura
            {
                Fakturanummer = 9999,
                Kundnummer = 999999 // Non-existent Kund
            });

            await Assert.ThrowsExactlyAsync<DbUpdateException>(async () =>
            {
                await db.SaveChangesAsync(TestContext.CancellationToken);
            });
        }

        public TestContext TestContext { get; set; }
    }
}
