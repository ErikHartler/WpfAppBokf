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
        public DbSet<Kostnadsbarare> Kostnadsbarare => Set<Kostnadsbarare>();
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
            Models.Kostnadsbarare.SeedData(modelBuilder);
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
                  t.Kostnadsbarare,
                  kb.Beskrivning AS KostnadsbarareBeskrivning,
                  COALESCE(t.DebetKr, 0.0) AS DebetKr,
                  COALESCE(t.KreditKr, 0.0) AS KreditKr,
                  COALESCE(t.DebetKr, 0.0) - COALESCE(t.KreditKr, 0.0) AS NettoKr,
                  v.Kundnummer,
                  v.Fakturanr
              FROM Verifikation v
              JOIN Transaktion t ON v.Verifikation = t.Verifikation
              LEFT JOIN Konto ko ON t.Konto = ko.Konto
              LEFT JOIN Kostnadsbarare kb ON t.Kostnadsbarare = kb.Kostnadsbarare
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

            @"CREATE VIEW IF NOT EXISTS v_Lookup_Kostnadsbarare AS
              SELECT DISTINCT Kostnadsbarare, Beskrivning FROM Kostnadsbarare ORDER BY Kostnadsbarare;",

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
              SELECT DISTINCT Rapport, Benamning FROM Rapport ORDER BY Rapport;"
        ];
    }
}
