using EfData.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyModel;
using System.Runtime.InteropServices;

namespace EfData.Data
{

    // =========================================================================
    // 3. EF CORE 10 DBCONTEXT
    // =========================================================================

    public partial class AdministrationDbContext : DbContext
    {
        public AdministrationDbContext(DbContextOptions<AdministrationDbContext> options)
            : base(options)
        {
            using var _ = EnsureDatabaseAndViewsCreatedAsync();
        }

        public static async Task<bool> CreateEfDatabaseAsync(SqliteConnection connection,CancellationToken cancellationToken)
        {
                connection.Open();
                var options = new DbContextOptionsBuilder<AdministrationDbContext>()
                    .UseSqlite(connection).EnableSensitiveDataLogging()
                    .Options;

                var dbContext = new AdministrationDbContext(options);
                await dbContext.Database.EnsureCreatedAsync(cancellationToken);
                return true;

        }

        public static async Task<bool> CreateEfDatabaseAsync(string databasePath, CancellationToken cancellationToken)
        {
            try
            {
                if (!File.Exists(databasePath))
                {
                    File.Create(databasePath).Dispose();
                    SqliteConnection connection = new($"Data Source={databasePath}");
                    await connection.OpenAsync(cancellationToken);
                    var options = new DbContextOptionsBuilder<AdministrationDbContext>()
                        .UseSqlite(connection)
                        .Options;
                    var dbContext = new AdministrationDbContext(options);
                    await dbContext.Database.EnsureCreatedAsync(cancellationToken);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating database: {ex}");
                return false;
            }
        
        }
        // Base Tables
        public DbSet<Betalsatt> Betalsatts => Set<Betalsatt>();
        public DbSet<Bokforingsar> Bokforingsar => Set<Bokforingsar>();
        public DbSet<Enhet> Enheter => Set<Enhet>();
        public DbSet<Konto> Konton => Set<Konto>();
        public DbSet<Kostnadsstalle> Kostnadsstalle => Set<Kostnadsstalle>();
        public DbSet<Kund> Kunder => Set<Kund>();
        public DbSet<Landskod> Landskoder => Set<Landskod>();
        public DbSet<Meny> Menyer => Set<Meny>();
        public DbSet<Momsperiod> Momsperioder => Set<Momsperiod>();
        public DbSet<Personalfunktion> Personalfunktioner => Set<Personalfunktion>();
        public DbSet<Rapport> Rapporter => Set<Rapport>();
        public DbSet<Verifikation> Verifikationer => Set<Verifikation>();
        public DbSet<Kontoutdrag> Kontoutdrag => Set<Kontoutdrag>();
        public DbSet<Betalning> Betalningar => Set<Betalning>();
        public DbSet<Installning> InstallningarLista => Set<Installning>();
        public DbSet<Faktura> Fakturor => Set<Faktura>();
        public DbSet<KontaktpersonKund> KontaktpersonerKund => Set<KontaktpersonKund>();
        public DbSet<Leverantor> Leverantorer => Set<Leverantor>();
        public DbSet<MallVerifikat> MallVerifikat => Set<MallVerifikat>();
        public DbSet<Menyval> Menyval => Set<Menyval>();
        public DbSet<Personal> Personal => Set<Personal>();
        public DbSet<MenyvalPersFunkt> MenyvalPersFunkt => Set<MenyvalPersFunkt>();
        public DbSet<Produkt> Produkter => Set<Produkt>();
        public DbSet<RapportRad> RapportRader => Set<RapportRad>();
        public DbSet<Transaktion> Transaktioner => Set<Transaktion>();
        public DbSet<Fakturarad> Fakturarader => Set<Fakturarad>();
        public DbSet<KontaktpersonLeverantor> KontaktpersonerLeverantor => Set<KontaktpersonLeverantor>();
        public DbSet<LevFaktura> LevFakturor => Set<LevFaktura>();
        public DbSet<MallTransaktioner> MallTransaktioner => Set<MallTransaktioner>();
        public DbSet<MenyvalPerson> MenyvalPerson => Set<MenyvalPerson>();
        public DbSet<Projekt> Projekt => Set<Projekt>();
        public DbSet<LevFakturaRad> LevFakturaRader => Set<LevFakturaRad>();
        public DbSet<ProjektAktivitet> ProjektAktiviteter => Set<ProjektAktivitet>();
        public DbSet<LeverantorProjektAktivitet> LeverantorProjektAktiviteter => Set<LeverantorProjektAktivitet>();

        // SQLite Views
        public DbSet<KundreskontraOversiktView> KundreskontraOversikt => Set<KundreskontraOversiktView>();
        public DbSet<HuvudbokOversiktView> HuvudbokOversikt => Set<HuvudbokOversiktView>();
        public DbSet<LookupKontoView> LookupKonton => Set<LookupKontoView>();
        public DbSet<LookupKundView> LookupKunder => Set<LookupKundView>();
        public DbSet<LookupPersonalFullNamnView> LookupPersonalFullNamn => Set<LookupPersonalFullNamnView>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Column mapping where property name differs from SQLite table name
            modelBuilder.Entity<Betalsatt>()
                .Property(static e => e.Kod)
                .HasColumnName("Betalsatt");

            // Map Keyless Entities to SQLite Views
            modelBuilder.Entity<KundreskontraOversiktView>()
                .ToView("q_KundreskontraOversikt");

            modelBuilder.Entity<HuvudbokOversiktView>()
                .ToView("v_HuvudbokOversikt");

            modelBuilder.Entity<LookupKontoView>()
                .ToView("v_Lookup_Konto");

            modelBuilder.Entity<LookupKundView>()
                .ToView("v_Lookup_Kund_MedOrt");

            modelBuilder.Entity<LookupPersonalFullNamnView>()
                .ToView("v_Lookup_Personal_FullNamn");

            // Configure RapportRad dual foreign keys to Konto
            modelBuilder.Entity<RapportRad>()
                .HasOne<Konto>()
                .WithMany()
                .HasForeignKey(static r => r.KontoFrom)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RapportRad>()
                .HasOne<Konto>()
                .WithMany()
                .HasForeignKey(static r => r.KontoTom)
                .OnDelete(DeleteBehavior.Restrict);

            SeedData(modelBuilder);
            OnModelCreatingPartial(modelBuilder);
        }
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
        private static void SeedData(ModelBuilder modelBuilder)
        {
            Betalsatt.SeedData(modelBuilder);
           
            Models.Bokforingsar.SeedData(modelBuilder);
            Enhet.SeedData(modelBuilder);
            Kund.SeedData(modelBuilder);
            Betalning.SeedData(modelBuilder);
            Fakturarad.SeedData(modelBuilder);
            KontaktpersonKund.SeedData(modelBuilder);
            KontaktpersonLeverantor.SeedData(modelBuilder);
            Models.Kontoutdrag.SeedData(modelBuilder); 
            Models.Kostnadsstalle.SeedData(modelBuilder);
            Leverantor.SeedData(modelBuilder);
            LeverantorProjektAktivitet.SeedData(modelBuilder);
            LevFaktura.SeedData(modelBuilder);
            LevFakturaRad.SeedData(modelBuilder);
            Models.MallTransaktioner.SeedData(modelBuilder);
            Models.MallVerifikat.SeedData(modelBuilder);
            Meny.SeedData(modelBuilder);
            Models.Menyval.SeedData(modelBuilder);
            Models.MenyvalPersFunkt.SeedData(modelBuilder);
            Models.MenyvalPerson.SeedData(modelBuilder);
            Momsperiod.SeedData(modelBuilder);
            Produkt.SeedData(modelBuilder);
            Models.Projekt.SeedData(modelBuilder);
            ProjektAktivitet.SeedData(modelBuilder);
            Rapport.SeedData(modelBuilder);
            RapportRad.SeedData(modelBuilder);
            Transaktion.SeedData(modelBuilder);
            Verifikation.SeedData(modelBuilder);
            Installning.SeedData(modelBuilder);
            Konto.SeedData(modelBuilder);
            Kontoklass.SeedData(modelBuilder);
            Landskod.SeedData(modelBuilder);
            Personalfunktion.SeedData(modelBuilder);
            Skattedeklarationskod.SeedData(modelBuilder);
            Valuta.SeedData(modelBuilder);
            Models.Personal.SeedData(modelBuilder);
            Faktura.SeedData(modelBuilder);
        }
        private async Task EnsureDatabaseAndViewsCreatedAsync(
           CancellationToken cancellationToken = default)
        {
            await Database.EnsureCreatedAsync(cancellationToken);

            foreach (string ddl in SqliteViewStatements)
            {
                await Database.ExecuteSqlRawAsync(ddl, cancellationToken);
            }
        }

        private static readonly IReadOnlyList<string> SqliteViewStatements =
        [
            @"CREATE VIEW IF NOT EXISTS q_KundreskontraOversikt AS
              SELECT
                  f.Fakturanummer,
                  f.Fakturadatum,
                  f.Forfallodatum,
                  f.Kundnummer,
                  COALESCE(k.Kundnamn, f.Kundnamn) AS Kundnamn,
                  f.BeloppExklMoms,
                  f.MomsKr,
                  f.BeloppInklMomsKr,
                  COALESCE(f.BetaltKr, 0.0) AS BetaltKr,
                  f.Betaldatum,
                  COALESCE(f.UtestaendeFordr, COALESCE(f.BeloppInklMomsKr, 0.0) - COALESCE(f.BetaltKr, 0.0)) AS UtestaendeFordr,
                  CASE
                      WHEN COALESCE(f.UtestaendeFordr, COALESCE(f.BeloppInklMomsKr, 0.0) - COALESCE(f.BetaltKr, 0.0)) <= 0 THEN 'Betald'
                      WHEN f.Forfallodatum < date('now') THEN 'Forfallen'
                      ELSE 'Obetald'
                  END AS Status,
                  f.VerNr,
                  f.Projekt
              FROM Faktura f
              LEFT JOIN Kund k ON f.Kundnummer = k.Kundnummer
              ORDER BY f.Fakturanummer DESC;",

            @"CREATE VIEW IF NOT EXISTS v_HuvudbokOversikt AS
              SELECT
                  v.Verifikation,
                  v.Bokforingsdatum,
                  v.Transaktionsdatum,
                  v.Beskrivning AS VerifikationBeskrivning,
                  t.Radnummer,
                  t.Konto,
                  ko.Benamning AS KontoBenamning,
                  ko.arsredovisningsrad,
                  t.Kostnadsstalle,
                  kb.Beskrivning AS KostnadsstalleBeskrivning,
                  COALESCE(t.DebetKr, 0.0) AS DebetKr,
                  COALESCE(t.KreditKr, 0.0) AS KreditKr,
                  COALESCE(t.DebetKr, 0.0) - COALESCE(t.KreditKr, 0.0) AS NettoKr,
                  v.Kundnummer,
                  v.Fakturanr
              FROM Verifikation v
              JOIN Transaktion t ON v.Verifikation = t.Verifikation
              LEFT JOIN Konto ko ON t.Konto = ko.Konto
              LEFT JOIN Kostnadsstalle kb ON t.Kostnadsstalle = kb.Kostnadsstalle
              ORDER BY v.Verifikation, t.Radnummer;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Betalsatt AS
              SELECT DISTINCT Betalsatt, Beskrivning FROM Betalsatt ORDER BY Betalsatt;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Enhet AS
              SELECT DISTINCT Enhet, Beskrivning FROM Enhet ORDER BY Enhet;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Faktura AS
              SELECT DISTINCT Fakturanummer, Kundnummer, Kundnamn FROM Faktura ORDER BY Fakturanummer;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Faktura_Verifikation AS
              SELECT DISTINCT Fakturanummer, Fakturadatum FROM Faktura ORDER BY Fakturanummer;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Konto AS
              SELECT DISTINCT Konto, Benamning FROM Konto ORDER BY Konto;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Kostnadsstalle AS
              SELECT DISTINCT Kostnadsstalle, Beskrivning FROM Kostnadsstalle ORDER BY Kostnadsstalle;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Kund AS
              SELECT DISTINCT Kundnummer, Kundnamn FROM Kund ORDER BY Kundnummer;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Kund_MedOrt AS
              SELECT DISTINCT Kundnummer, Kundnamn, Ort FROM Kund ORDER BY Kundnummer;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Kund_ByNamn AS
              SELECT DISTINCT Kundnummer, Kundnamn, Ort FROM Kund ORDER BY Kundnamn;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Landskod AS
              SELECT DISTINCT Landskod, Land FROM Landskod ORDER BY Landskod;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Leverantor AS
              SELECT DISTINCT Leverantorsnummer, Namn, Ort FROM Leverantor ORDER BY Leverantorsnummer;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Leverantor_Adress AS
              SELECT DISTINCT Leverantorsnummer, Adress FROM Leverantor ORDER BY Leverantorsnummer;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Meny AS
              SELECT DISTINCT Meny, Beskrivning FROM Meny ORDER BY Meny;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Menyval AS
              SELECT DISTINCT Menyvalsnr, Menyval, Meny, Beskrivning FROM Menyval ORDER BY Menyvalsnr;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Personal AS
              SELECT DISTINCT Signatur, Fornamn, Efternamn FROM Personal ORDER BY Signatur;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Personal_FullNamn AS
              SELECT Signatur, COALESCE(Fornamn, '') || ' ' || COALESCE(Efternamn, '') AS Namn FROM Personal ORDER BY Signatur, Namn;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Personalfunktion AS
              SELECT DISTINCT Personalfunktion, Beskrivning FROM Personalfunktion ORDER BY Personalfunktion;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Produkt AS
              SELECT DISTINCT ProduktTjanst, Beskrivning FROM Produkt ORDER BY ProduktTjanst;",

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Rapport AS
              SELECT DISTINCT Rapport, Benamning FROM Rapport ORDER BY Rapport;",

            @"CREATE VIEW IF NOT EXISTS ""q_dagbok"" AS
              SELECT DISTINCT v.Verifikation, v.Beskrivning, t.Konto, v.Bokforingsdatum,
                     v.Transaktionsdatum, t.DebetKr, t.KreditKr, v.Kundnummer, v.Fakturanr,
                     t.Kostnadsstalle AS Kostnadsbarare, t.Radnummer, k.IBDebetKr AS ""IB Debet Kr"", k.IBKreditKr AS ""IB Kredit Kr""
              FROM Verifikation v
              JOIN Transaktion t ON v.Verifikation = t.Verifikation
              JOIN Konto k ON k.Konto = t.Konto
              ORDER BY v.Verifikation, t.Radnummer;",

            @"CREATE VIEW IF NOT EXISTS ""q_debet_minus_kredit"" AS
              SELECT Verifikation, SUM(DebetKr - KreditKr) AS Uttryck1
              FROM Transaktion GROUP BY Verifikation;",

            @"CREATE VIEW IF NOT EXISTS ""q_diff SumKr Faktura-rad"" AS
              SELECT f.Fakturanummer, SUM(r.SummaKr) AS faktsumma,
                     SUM(f.BeloppExklMoms) AS Tot, SUM(r.SummaKr) - f.BeloppExklMoms AS diff
              FROM Faktura f JOIN Fakturarad r ON f.Fakturanummer = r.Fakturanummer
              GROUP BY f.Fakturanummer;",

            @"CREATE VIEW IF NOT EXISTS ""q_huvudbok"" AS
              SELECT DISTINCT v.Transaktionsdatum, k.Konto, k.IBDebetKr AS ""IB Debet Kr"",
                     k.IBKreditKr AS ""IB Kredit Kr"", t.Verifikation, t.DebetKr, t.KreditKr,
                     v.Bokforingsdatum, t.Kostnadsstalle AS Kostnadsbarare,
                     COALESCE(v.Beskrivning, '') || ' ' || COALESCE(c.Kundnamn, '') AS Beskrivning, k.Benamning
              FROM Verifikation v
              LEFT JOIN Kund c ON v.Kundnummer = c.Kundnummer
              JOIN Transaktion t ON v.Verifikation = t.Verifikation
              JOIN Konto k ON k.Konto = t.Konto
              ORDER BY v.Transaktionsdatum DESC, k.Konto;",

            @"CREATE VIEW IF NOT EXISTS ""q_HuvudBokÖversikt"" AS
              SELECT k.Konto || ' ' || COALESCE(k.Benamning, '') AS Konto,
                     k.IBDebetKr AS ""IB Debet"", k.IBKreditKr AS ""IB Kredit"",
                     k.IBDebetKr + SUM(t.DebetKr) AS ""Debet UB"",
                     k.IBKreditKr + SUM(t.KreditKr) AS ""Kredit UB"",
                     k.IBDebetKr + SUM(t.DebetKr) - k.IBKreditKr - SUM(t.KreditKr) AS UB
              FROM Konto k LEFT JOIN Transaktion t ON k.Konto = t.Konto
              GROUP BY k.Konto;",

            @"CREATE VIEW IF NOT EXISTS ""q_HuvudBokÖversikt_"" AS
              SELECT k.Konto || ' ' || COALESCE(k.Benamning, '') AS Uttryck1,
                     k.IBDebetKr AS ""IB Debet"", k.IBKreditKr AS ""IB Kredit"",
                     k.IBDebetKr + SUM(t.DebetKr) AS ""Debet UB"",
                     k.IBKreditKr + SUM(t.KreditKr) AS ""Kredit UB"",
                     k.IBDebetKr + SUM(t.DebetKr) - k.IBKreditKr - SUM(t.KreditKr) AS UB
              FROM Konto k JOIN Transaktion t ON k.Konto = t.Konto
              GROUP BY k.Konto;",

            @"CREATE VIEW IF NOT EXISTS ""q_HuvudBokÖversiktPerDeklRad"" AS
              SELECT k.arsredovisningsrad, SUM(o.UB) AS Expr1001, MIN(k.Konto) AS Expr1002, COUNT(k.Konto) AS Expr1003
              FROM Konto k LEFT JOIN ""q_HuvudBokÖversikt"" o ON o.Konto = k.Konto || ' ' || COALESCE(k.Benamning, '')
              GROUP BY k.arsredovisningsrad;",

            @"CREATE VIEW IF NOT EXISTS ""q_HuvudBokÖversiktPerDeklRadKonto"" AS
              SELECT k.arsredovisningsrad, o.UB AS UB, k.Konto AS ""konto.konto""
              FROM Konto k LEFT JOIN ""q_HuvudBokÖversikt"" o ON o.Konto = k.Konto || ' ' || COALESCE(k.Benamning, '')
              ORDER BY k.arsredovisningsrad;",

            @"CREATE VIEW IF NOT EXISTS ""q_HuvudBokÖversiktPerSkattekonto"" AS
              SELECT k.Skattekonto AS skattekonto, SUM(o.UB) AS Expr1001, MIN(k.Konto) AS Expr1002, COUNT(k.Konto) AS Expr1003
              FROM Konto k LEFT JOIN ""q_HuvudBokÖversikt"" o ON o.Konto = k.Konto || ' ' || COALESCE(k.Benamning, '')
              GROUP BY k.Skattekonto;",

            @"CREATE VIEW IF NOT EXISTS ""q_konto_debetochkredit"" AS
              SELECT IBDebetKr AS ""Konto.IB Debet Kr"", IBKreditKr AS ""Konto.IB Kredit Kr"",
                     Konto, arsredovisningsrad, Benamning, OmDebet, Skattekonto
              FROM Konto WHERE IBDebetKr <> 0 AND IBKreditKr <> 0;",

            @"CREATE VIEW IF NOT EXISTS ""q_Kundreskontra_detalj"" AS
              SELECT MIN(c.Kundnummer) AS FirstOfKundnr, MIN(c.Kundnamn) AS FirstOfKundnamn,
                     v.Fakturanr, v.Transaktionsdatum, SUM(t.DebetKr - t.KreditKr) AS Belopp,
                     MIN(CASE WHEN t.KreditKr > 0 THEN CAST(julianday(v.Transaktionsdatum) - julianday(f.Forfallodatum) AS INTEGER) ELSE 0 END) AS ""Förfallodagar"",
                     MIN(f.Fakturadatum) AS FirstOfFakturadatum, MIN(v.Beskrivning) AS FirstOfBeskrivning,
                     MIN(c.IBKredit) AS FirstOfIBKredit
              FROM Installningar a CROSS JOIN Kund c
              JOIN Verifikation v ON c.Kundnummer = v.Kundnummer
              JOIN Faktura f ON v.Fakturanr = f.Fakturanummer
              JOIN Transaktion t ON v.Verifikation = t.Verifikation
              WHERE t.Konto BETWEEN a.KontoFordranFrom AND a.KontoFordranTom
              GROUP BY v.Fakturanr, v.Transaktionsdatum
              HAVING MIN(c.Kundnummer) <> 0
              ORDER BY MIN(c.Kundnummer), v.Fakturanr, v.Transaktionsdatum;",

            @"CREATE VIEW IF NOT EXISTS ""q_Kundreskontra_detalj2"" AS
              SELECT MIN(c.Kundnummer) AS FirstOfKundnr, MIN(c.Kundnamn) AS FirstOfKundnamn,
                     v.Fakturanr, MIN(f.Fakturadatum) AS FirstOfFakturadatum,
                     MIN(v.Beskrivning) AS FirstOfBeskrivning, SUM(t.DebetKr - t.KreditKr) AS Uttryck1
              FROM Kund c JOIN Verifikation v ON c.Kundnummer = v.Kundnummer
              JOIN Faktura f ON v.Fakturanr = f.Fakturanummer
              JOIN Transaktion t ON v.Verifikation = t.Verifikation
              WHERE t.Konto = '1210'
              GROUP BY v.Fakturanr
              HAVING MIN(c.Kundnummer) <> 0 AND SUM(t.DebetKr - t.KreditKr) <> 0
              ORDER BY MIN(c.Kundnummer), v.Fakturanr;",

            @"CREATE VIEW IF NOT EXISTS ""q_KundreskontraÖversikt"" AS
              SELECT 0 AS Expr1000, 'IB:' AS Expr1001, IBDebetKr AS ""IB Debet Kr"" FROM Konto WHERE Konto = '1210'
              UNION
              SELECT MIN(v.Kundnummer), MIN(c.Kundnamn), SUM(t.DebetKr - t.KreditKr)
              FROM Transaktion t JOIN Verifikation v ON t.Verifikation = v.Verifikation
              JOIN Kund c ON v.Kundnummer = c.Kundnummer
              WHERE t.Konto = '1210' GROUP BY v.Kundnummer
              UNION
              SELECT 99, 'UB:', MIN(k.IBDebetKr) - MIN(k.IBKreditKr) + SUM(t.DebetKr) - SUM(t.KreditKr)
              FROM Konto k JOIN Transaktion t ON k.Konto = t.Konto
              WHERE t.Konto = '1210' GROUP BY t.Konto;",

            @"CREATE VIEW IF NOT EXISTS ""q_KundreskontraÖversikt_"" AS
              SELECT 0 AS Expr1000, 'IB:' AS Expr1001, IBDebetKr AS ""IB Debet Kr"" FROM Konto WHERE Konto = '1210'
              UNION
              SELECT MIN(v.Kundnummer), MIN(c.Kundnamn), SUM(t.DebetKr - t.KreditKr)
              FROM Transaktion t JOIN Verifikation v ON t.Verifikation = v.Verifikation
              JOIN Kund c ON v.Kundnummer = c.Kundnummer
              WHERE t.Konto = '1210' GROUP BY v.Kundnummer;",

            @"CREATE VIEW IF NOT EXISTS ""q_momsdekl_ing_moms"" AS
              SELECT SUM(t.DebetKr) AS SumOfDebetKr, m.MomsperiodStart,
                     MIN(m.MomsperiodSlut) AS FirstOfMomsperiodSlut
              FROM Momsperioder m CROSS JOIN Installningar a
              JOIN Verifikation v JOIN Transaktion t ON v.Verifikation = t.Verifikation
              WHERE t.Konto = a.KontoIngMoms
                AND v.Transaktionsdatum BETWEEN m.MomsperiodStart AND m.MomsperiodSlut
              GROUP BY m.MomsperiodStart;",

            @"CREATE VIEW IF NOT EXISTS ""q_momsdekl_intäkter"" AS
              SELECT SUM(t.DebetKr - t.KreditKr) AS ""Summa Intäkter"", m.MomsperiodStart,
                     MIN(m.MomsperiodSlut) AS FirstOfMomsperiodSlut
              FROM Momsperioder m CROSS JOIN Installningar a
              JOIN Verifikation v JOIN Transaktion t ON v.Verifikation = t.Verifikation
              WHERE t.Konto BETWEEN a.KontoIntakterFrom AND a.KontoIntakterTom
                AND v.Transaktionsdatum BETWEEN m.MomsperiodStart AND m.MomsperiodSlut
              GROUP BY m.MomsperiodStart;",

            @"CREATE VIEW IF NOT EXISTS ""q_momsdekl_utg_moms"" AS
              SELECT f.Momssats, SUM(t.KreditKr) AS ""Summa Utg moms"", m.MomsperiodStart,
                     MIN(m.MomsperiodSlut) AS FirstOfMomsperiodSlut
              FROM Momsperioder m CROSS JOIN Installningar a
              JOIN Verifikation v JOIN Faktura f ON v.Fakturanr = f.Fakturanummer
              JOIN Transaktion t ON v.Verifikation = t.Verifikation
              WHERE t.Konto = a.KontoUtgMoms
                AND v.Transaktionsdatum BETWEEN m.MomsperiodStart AND m.MomsperiodSlut
              GROUP BY f.Momssats, m.MomsperiodStart;",

            @"CREATE VIEW IF NOT EXISTS ""q_momsdekl_utg_moms_temp"" AS
              SELECT f.Momssats, SUM(t.KreditKr) AS ""Summa Utg moms"", m.MomsperiodStart,
                     MIN(m.MomsperiodSlut) AS FirstOfMomsperiodSlut, v.Transaktionsdatum
              FROM Momsperioder m CROSS JOIN Installningar a
              JOIN Verifikation v JOIN Faktura f ON v.Fakturanr = f.Fakturanummer
              JOIN Transaktion t ON v.Verifikation = t.Verifikation
              WHERE t.Konto = a.KontoUtgMoms
              GROUP BY f.Momssats, m.MomsperiodStart, v.Transaktionsdatum;",

            @"CREATE VIEW IF NOT EXISTS ""q_momsdeklarationsverifikat"" AS
              SELECT DISTINCT t.Konto, v.Transaktionsdatum AS Uttryck1, m.MomsperiodStart, t.Verifikation
              FROM Transaktion t JOIN Verifikation v ON v.Verifikation = t.Verifikation
              CROSS JOIN Momsperioder m CROSS JOIN Installningar a
              WHERE t.Konto = a.KontoMomsAvstamning
                AND v.Transaktionsdatum BETWEEN m.MomsperiodStart AND m.MomsperiodSlut;",

            @"CREATE VIEW IF NOT EXISTS ""q_ÖresfelTransaktioner"" AS
              SELECT Verifikation, Radnummer, Konto, DebetKr, KreditKr
              FROM Transaktion
              WHERE DebetKr <> ROUND(DebetKr, 2) OR KreditKr <> ROUND(KreditKr, 2);",

            @"CREATE VIEW IF NOT EXISTS ""q_rapportrader"" AS
              SELECT r.Rapport, MIN(r.Benamning) AS ""FirstOfBenämning"",
                     MIN(r.OmTeckenvandning) AS ""FirstOfOmTeckenvändning"", MIN(r.OmKol2IB) AS FirstOfOmKol2IB,
                     rr.Radnr, MIN(rr.Radbenamning) AS ""FirstOfRadbenämning"", MIN(rr.RadFromTom) AS FirstOfRadFromTom,
                     MIN(rr.KontoFrom) AS FirstOfKontoFrom, MIN(rr.KontoTom) AS FirstOfKontoTom,
                     MIN(rr.OmAdderaIB) AS FirstOfOmAdderaIB, SUM(t.DebetKr) AS SumOfDebetKr, SUM(t.KreditKr) AS SumOfKreditKr
              FROM RapportRad rr LEFT JOIN Rapport r ON r.Rapport = rr.Rapport
              LEFT JOIN Transaktion t ON rr.KontoFrom <= t.Konto AND rr.KontoTom >= t.Konto
              GROUP BY r.Rapport, rr.Radnr
              ORDER BY rr.Radnr;",

            @"CREATE VIEW IF NOT EXISTS ""q_sum_fakt_antal"" AS
              SELECT Fakturanummer, Enhet, SUM(Antal) AS ""SummaförAntal""
              FROM Fakturarad GROUP BY Fakturanummer, Enhet;",

            @"CREATE VIEW IF NOT EXISTS ""q_transaktion_debetOchKredit"" AS
              SELECT DebetKr AS ""Transaktion.DebetKr"", KreditKr AS ""Transaktion.KreditKr"",
                     Verifikation, Radnummer, Konto, Kostnadsstalle AS Kostnadsbarare
              FROM Transaktion WHERE DebetKr <> 0 AND KreditKr <> 0;",

            @"CREATE VIEW IF NOT EXISTS ""q_ver_olika_deb_kredit"" AS
              SELECT Verifikation, SUM(DebetKr - KreditKr) AS Uttryck1
              FROM Transaktion GROUP BY Verifikation HAVING SUM(DebetKr - KreditKr) <> 0;",

            @"CREATE VIEW IF NOT EXISTS ""q_ver_trans_deb_kred_difference"" AS
              SELECT v.Verifikation, SUM(v.DebetKr) AS SumOfDebetKr, SUM(v.KreditKr) AS SumOfKreditKr,
                     SUM(t.DebetKr) AS SumOfDebetKr1, SUM(t.KreditKr) AS SumOfKreditKr1
              FROM Verifikation v JOIN Transaktion t ON v.Verifikation = t.Verifikation
              GROUP BY v.Verifikation
              HAVING SUM(v.DebetKr) <> SUM(v.KreditKr) OR SUM(t.DebetKr) <> SUM(t.KreditKr);",

            @"CREATE VIEW IF NOT EXISTS ""q_verifikationer i transdatumintervall"" AS
              SELECT DISTINCT t.Verifikation, v.Transaktionsdatum
              FROM Verifikation v JOIN Transaktion t ON v.Verifikation = t.Verifikation;",

            @"CREATE VIEW IF NOT EXISTS ""qry_sub_sum_deb_kredit_per_konto"" AS
              SELECT Konto, SUM(DebetKr) AS SumOfDebetKr, SUM(KreditKr) AS SumOfKreditKr
              FROM Transaktion GROUP BY Konto ORDER BY Konto;"
        ];
    }
}
