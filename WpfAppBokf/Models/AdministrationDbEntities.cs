using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AdministrationDB.Domain.Entities
{
    // =========================================================================
    // 1. BASE TABLES (34 Entities matching AdministrationDB_sqlite_schema-v2.sql)
    // =========================================================================

    [Table("Betalsatt")]
    public class Betalsatt
    {
        [Key]
        public string BetalsattId { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }
    }

    [Table("Bokforingsar")]
    public class Bokforingsar
    {
        [Key]
        [Column("Bokforingsar")]
        public string BokforingsarId { get; set; } = string.Empty;

        public string? Start { get; set; }
        public string? Slut { get; set; }
        public int? OmStangt { get; set; }
    }

    [Table("Enhet")]
    public class Enhet
    {
        [Key]
        [Column("Enhet")]
        public string EnhetId { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }

        public ICollection<Fakturarad> Fakturarader { get; set; } = new List<Fakturarad>();
        public ICollection<Produkt> Produkter { get; set; } = new List<Produkt>();
    }

    [Table("Konto")]
    public class Konto
    {
        [Key]
        [Column("Konto")]
        public string KontoNr { get; set; } = string.Empty;

        [Column("arsredovisningsrad")]
        public string? Arsredovisningsrad { get; set; }

        public string? Benamning { get; set; }
        public double? IBDebetKr { get; set; }
        public double? IBKreditKr { get; set; }
        public int? OmDebet { get; set; }
        public string? Skattekonto { get; set; }

        public ICollection<MallVerifikat> MallVerifikat { get; set; } = new List<MallVerifikat>();
        public ICollection<MallTransaktioner> MallTransaktioner { get; set; } = new List<MallTransaktioner>();
        public ICollection<Transaktion> Transaktioner { get; set; } = new List<Transaktion>();
    }

    [Table("Kostnadsbarare")]
    public class Kostnadsbarare
    {
        [Key]
        [Column("Kostnadsbarare")]
        public string KostnadsbarareId { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }

        public ICollection<Transaktion> Transaktioner { get; set; } = new List<Transaktion>();
    }

    [Table("Kund")]
    public class Kund
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Kundnummer { get; set; }

        public string? Kundnamn { get; set; }
        public string? Box { get; set; }
        public string? Postnummer { get; set; }
        public string? Ort { get; set; }
        public string? KontPersFornamn { get; set; }
        public string? KontPersEfternamn { get; set; }
        public int? Forfallodagar { get; set; }
        public string? Telefon { get; set; }
        public string? Telefax { get; set; }
        public string? Kommentar { get; set; }
        public string? Villkor { get; set; }
        public double? IBKredit { get; set; }

        public ICollection<Faktura> Fakturor { get; set; } = new List<Faktura>();
        public ICollection<KontaktpersonKund> Kontaktpersoner { get; set; } = new List<KontaktpersonKund>();
        public ICollection<Projekt> Projekt { get; set; } = new List<Projekt>();
    }

    [Table("Landskod")]
    public class Landskod
    {
        [Key]
        [Column("Landskod")]
        public string LandskodId { get; set; } = string.Empty;

        public string? Land { get; set; }

        public ICollection<Leverantor> Leverantorer { get; set; } = new List<Leverantor>();
    }

    [Table("Meny")]
    public class Meny
    {
        [Key]
        [Column("Meny")]
        public string MenyId { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }
        public int? Presentationsordning { get; set; }

        public ICollection<Menyval> Menyval { get; set; } = new List<Menyval>();
    }

    [Table("Momsperioder")]
    [PrimaryKey(nameof(MomsperiodStart), nameof(MomsperiodSlut))]
    public class Momsperioder
    {
        public string MomsperiodStart { get; set; } = string.Empty;
        public string MomsperiodSlut { get; set; } = string.Empty;
        public string? SenasteInbetDatum { get; set; }
        public int? Verifikationsnr { get; set; }
    }

    [Table("Personalfunktion")]
    public class Personalfunktion
    {
        [Key]
        [Column("Personalfunktion")]
        public string PersonalfunktionId { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }

        public ICollection<Personal> Personal { get; set; } = new List<Personal>();
        public ICollection<MenyvalPersFunkt> MenyvalBehorigheter { get; set; } = new List<MenyvalPersFunkt>();
    }

    [Table("Rapport")]
    public class Rapport
    {
        [Key]
        [Column("Rapport")]
        public string RapportId { get; set; } = string.Empty;

        public string? Benamning { get; set; }
        public int? OmTeckenvandning { get; set; }
        public int? OmKol2IB { get; set; }
        public string? Kommentar { get; set; }

        public ICollection<RapportRad> Rader { get; set; } = new List<RapportRad>();
    }

    [Table("Verifikation")]
    public class Verifikation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("Verifikation")]
        public int VerifikationNr { get; set; }

        public string? Beskrivning { get; set; }
        public string? Transaktionsdatum { get; set; }
        public double? DebetKr { get; set; }
        public double? KreditKr { get; set; }
        public string? Bokforingsdatum { get; set; }
        public int? Kundnummer { get; set; }
        public int? Fakturanr { get; set; }

        public ICollection<Transaktion> Transaktioner { get; set; } = new List<Transaktion>();
    }

    [Table("Kontoutdrag")]
    public class Kontoutdrag
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ID { get; set; }

        public string? Kundnummer { get; set; }
        public string? Frankontonummer { get; set; }
        public string? Landskod { get; set; }
        public string? Bokforingsdatum { get; set; }
        public string? Referens { get; set; }
        public string? Transaktionsdatum { get; set; }
        public string? Valuteringsdatum { get; set; }
        public string? Valuta { get; set; }
        public double? Belopp { get; set; }
        public string? TeckenBelopp { get; set; }
        public string? MottagandeKontonummer { get; set; }
        public string? UrsprungligValuta { get; set; }
        public double? UrsprungligtBelopp { get; set; }
        public string? EgenReferensID { get; set; }
        public string? EgenReferens { get; set; }
        public string? Transaktionskod { get; set; }
        public string? Handelsetext { get; set; }
        public string? Transaktionskodtext { get; set; }
        public string? Transaktionstext { get; set; }
        public string? Bankgironummer { get; set; }
        public double? Saldo { get; set; }
        public string? TeckenSaldo { get; set; }
    }

    [Table("Betalning")]
    [PrimaryKey(nameof(Transdatum), nameof(Betalsatt), nameof(Gironr))]
    public class Betalning
    {
        public string Transdatum { get; set; } = string.Empty;
        public string Betalsatt { get; set; } = string.Empty;
        public int Gironr { get; set; }
        public double? Inbetalning { get; set; }
        public double? Utbetalning { get; set; }
        public int? Kundnr { get; set; }
        public int? Kundfakturanr { get; set; }
        public int? Leverantorsnr { get; set; }
        public int? Levfakturanr { get; set; }
        public string? Registreringsdatum { get; set; }
        public string? RegistreradAv { get; set; }
    }

    [Table("Installningar")]
    public class Installningar
    {
        [Key]
        public string BokforingsarFrom { get; set; } = string.Empty;

        public string? BokforingsarTom { get; set; }
        public string? Bolagsnamn { get; set; }
        public string? Organisationsnr { get; set; }
        public string? KontoIngMoms { get; set; }
        public string? KontoUtgMoms { get; set; }
        public string? KontoMomsAvstamning { get; set; }
        public string? KontoIntakterFrom { get; set; }
        public string? KontoIntakterTom { get; set; }
        public string? KontoIntakterKund { get; set; }
        public string? KontoFordranFrom { get; set; }
        public string? KontoFordranTom { get; set; }
        public string? KontoFordranKund { get; set; }
    }

    [Table("Faktura")]
    public class Faktura
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Fakturanummer { get; set; }

        public string? Fakturadatum { get; set; }
        public string? Forfallodatum { get; set; }
        public string? Utskriftsdatum { get; set; }

        public int? Kundnummer { get; set; }
        [ForeignKey(nameof(Kundnummer))]
        public Kund? Kund { get; set; }

        public string? Kundnamn { get; set; }
        public string? Box { get; set; }
        public string? Postnummer { get; set; }
        public string? Ort { get; set; }
        public double? BeloppExklMoms { get; set; }
        public double? MomsKr { get; set; }
        public double? BeloppInklMomsKr { get; set; }
        public double? BetaltKr { get; set; }
        public string? Betaldatum { get; set; }
        public string? VarReferens { get; set; }
        public string? ErRefForN { get; set; }
        public string? Kommentar { get; set; }
        public string? ErRefEfterN { get; set; }
        public string? Villkor { get; set; }
        public double? Momssats { get; set; }
        public int? VerNr { get; set; }
        public string? Paminnelse1 { get; set; }
        public string? Paminnelse2 { get; set; }
        public string? Inkasso { get; set; }
        public double? UtestaendeFordr { get; set; }
        public string? COAdress { get; set; }
        public string? Land { get; set; }
        public int? Godkann { get; set; }
        public string? Projekt { get; set; }

        public ICollection<Fakturarad> Rader { get; set; } = new List<Fakturarad>();
    }

    [Table("Kontaktperson_Kund")]
    [PrimaryKey(nameof(Kundnummer), nameof(Radnummer))]
    public class KontaktpersonKund
    {
        public int Kundnummer { get; set; }
        [ForeignKey(nameof(Kundnummer))]
        public Kund? Kund { get; set; }

        public int Radnummer { get; set; }
        public string? Fornamn { get; set; }
        public string? Efternamn { get; set; }
        public string? TelefonDirekt { get; set; }
        public string? TelefonHem { get; set; }
        public string? TelefonMobil { get; set; }
    }

    [Table("Leverantor")]
    public class Leverantor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Leverantorsnummer { get; set; }

        public string? Namn { get; set; }
        public string? Adress { get; set; }
        public string? Postnummer { get; set; }
        public string? Ort { get; set; }

        public string? Land { get; set; }
        [ForeignKey(nameof(Land))]
        public Landskod? Landskod { get; set; }

        public string? Telefonnummer { get; set; }
        public string? Telefax { get; set; }

        public ICollection<KontaktpersonLeverantor> Kontaktpersoner { get; set; } = new List<KontaktpersonLeverantor>();
        public ICollection<LevFaktura> Leverantorsfakturor { get; set; } = new List<LevFaktura>();
        public ICollection<LeverantorProjektAktivitet> ProjektAktiviteter { get; set; } = new List<LeverantorProjektAktivitet>();
    }

    [Table("MallVerifikat")]
    public class MallVerifikat
    {
        [Key]
        public string Kortkod { get; set; } = string.Empty;

        public string? Konto100Proc { get; set; }
        [ForeignKey(nameof(Konto100Proc))]
        public Konto? Konto { get; set; }

        public int? OmDebet100Proc { get; set; }
        public string? Anvands { get; set; }
        public string? Frekvens { get; set; }
        public double? Belopp100Proc { get; set; }
        public int? OmKundnrSpec { get; set; }

        public ICollection<MallTransaktioner> MallTransaktioner { get; set; } = new List<MallTransaktioner>();
    }

    [Table("Menyval")]
    public class Menyval
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Menyvalsnr { get; set; }

        [Column("Menyval")]
        public string? MenyvalNamn { get; set; }

        public string? Meny { get; set; }
        [ForeignKey(nameof(Meny))]
        public Meny? MenyNavigation { get; set; }

        public string? Beskrivning { get; set; }
        public string? Form { get; set; }
        public string? Report { get; set; }
        public string? Query { get; set; }
        public string? ShellFunction { get; set; }

        public ICollection<MenyvalPerson> AnvandarBehorigheter { get; set; } = new List<MenyvalPerson>();
    }

    [Table("Personal")]
    public class Personal
    {
        [Key]
        public string Signatur { get; set; } = string.Empty;

        public string? Fornamn { get; set; }
        public string? Efternamn { get; set; }
        public string? Telefonnummer { get; set; }
        public string? Mobiltelefon { get; set; }

        public string? Personalfunktion { get; set; }
        [ForeignKey(nameof(Personalfunktion))]
        public Personalfunktion? PersonalfunktionNavigation { get; set; }

        public int? IntroViaknappar { get; set; }

        public ICollection<MenyvalPerson> Menyval { get; set; } = new List<MenyvalPerson>();
        public ICollection<Projekt> LeddaProjekt { get; set; } = new List<Projekt>();
    }

    [Table("Menyval_Pers_funkt")]
    [PrimaryKey(nameof(Personalfunktion), nameof(Menyvalsnummer))]
    public class MenyvalPersFunkt
    {
        public string Personalfunktion { get; set; } = string.Empty;
        [ForeignKey(nameof(Personalfunktion))]
        public Personalfunktion? PersonalfunktionNavigation { get; set; }

        public int Menyvalsnummer { get; set; }
    }

    [Table("Produkt")]
    public class Produkt
    {
        [Key]
        public string ProduktTjanst { get; set; } = string.Empty;

        public string? Beskrivning { get; set; }

        public string? Enhet { get; set; }
        [ForeignKey(nameof(Enhet))]
        public Enhet? EnhetNavigation { get; set; }

        public double? Enhetspris { get; set; }
    }

    [Table("RapportRad")]
    [PrimaryKey(nameof(Rapport), nameof(Radnr))]
    public class RapportRad
    {
        public string Rapport { get; set; } = string.Empty;
        [ForeignKey(nameof(Rapport))]
        public Rapport? RapportNavigation { get; set; }

        public int Radnr { get; set; }
        public string? KontoFrom { get; set; }
        public string? KontoTom { get; set; }
        public string? RadFromTom { get; set; }
        public string? Radbenamning { get; set; }
        public int? OmAdderaIB { get; set; }
    }

    [Table("Transaktion")]
    [PrimaryKey(nameof(Verifikation), nameof(Radnummer))]
    public class Transaktion
    {
        public int Verifikation { get; set; }
        [ForeignKey(nameof(Verifikation))]
        public Verifikation? VerifikationNavigation { get; set; }

        public int Radnummer { get; set; }
        public double? DebetKr { get; set; }
        public double? KreditKr { get; set; }

        public string? Konto { get; set; }
        [ForeignKey(nameof(Konto))]
        public Konto? KontoNavigation { get; set; }

        public string? Kostnadsbarare { get; set; }
        [ForeignKey(nameof(Kostnadsbarare))]
        public Kostnadsbarare? KostnadsbarareNavigation { get; set; }
    }

    [Table("Fakturarad")]
    [PrimaryKey(nameof(Fakturanummer), nameof(Radnummer))]
    public class Fakturarad
    {
        public int Fakturanummer { get; set; }
        [ForeignKey(nameof(Fakturanummer))]
        public Faktura? Faktura { get; set; }

        public int Radnummer { get; set; }
        public string? ProduktTjanst { get; set; }
        public double? Enhetspris { get; set; }

        public string? Enhet { get; set; }
        [ForeignKey(nameof(Enhet))]
        public Enhet? EnhetNavigation { get; set; }

        public double? SummaKr { get; set; }
        public double? Antal { get; set; }
    }

    [Table("Kontaktperson_Leverantor")]
    [PrimaryKey(nameof(Leverantorsnummer), nameof(Radnummer))]
    public class KontaktpersonLeverantor
    {
        public int Leverantorsnummer { get; set; }
        [ForeignKey(nameof(Leverantorsnummer))]
        public Leverantor? Leverantor { get; set; }

        public int Radnummer { get; set; }
        public string? Fornamn { get; set; }
        public string? Efternamn { get; set; }
        public string? TelefonDirekt { get; set; }
        public string? TelefonHem { get; set; }
        public string? TelefonMobil { get; set; }
    }

    [Table("LevFaktura")]
    public class LevFaktura
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LevFakturanummer { get; set; }

        public string? Fakturadatum { get; set; }
        public string? Forfallodatum { get; set; }
        public string? Utskriftsdatum { get; set; }

        public int? Leverantorsnummer { get; set; }
        [ForeignKey(nameof(Leverantorsnummer))]
        public Leverantor? Leverantor { get; set; }

        public double? BeloppExklMoms { get; set; }
        public double? MomsKr { get; set; }
        public double? BeloppInklMomsKr { get; set; }
        public double? BetaltKr { get; set; }
        public string? Betaldatum { get; set; }
        public string? VarReferens { get; set; }
        public string? ErRefForN { get; set; }
        public string? Kommentar { get; set; }
        public string? ErRefEfterN { get; set; }
        public string? Villkor { get; set; }
        public double? Momssats { get; set; }
        public int? VerNr { get; set; }
        public int? Godkann { get; set; }

        public ICollection<LevFakturaRad> Rader { get; set; } = new List<LevFakturaRad>();
    }

    [Table("MallTransaktioner")]
    [PrimaryKey(nameof(Kortkod), nameof(Radnr))]
    public class MallTransaktioner
    {
        public string Kortkod { get; set; } = string.Empty;
        [ForeignKey(nameof(Kortkod))]
        public MallVerifikat? MallVerifikat { get; set; }

        public int Radnr { get; set; }
        public double? DebetProc { get; set; }
        public double? KreditProc { get; set; }

        public string? Konto { get; set; }
        [ForeignKey(nameof(Konto))]
        public Konto? KontoNavigation { get; set; }

        public string? Kostnadsbarare { get; set; }
    }

    [Table("Menyval_Person")]
    [PrimaryKey(nameof(Anvandare), nameof(Menyvalsnummer))]
    public class MenyvalPerson
    {
        public string Anvandare { get; set; } = string.Empty;
        [ForeignKey(nameof(Anvandare))]
        public Personal? Personal { get; set; }

        public int Menyvalsnummer { get; set; }
        [ForeignKey(nameof(Menyvalsnummer))]
        public Menyval? Menyval { get; set; }

        public int? AnvandAntal { get; set; }
        public string? AnvandSenast { get; set; }
        public int? MakeCmd { get; set; }
    }

    [Table("Projekt")]
    public class Projekt
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Projektnr { get; set; }

        public int? Kundnr { get; set; }
        [ForeignKey(nameof(Kundnr))]
        public Kund? Kund { get; set; }

        public string? StartFrom { get; set; }
        public string? Kod { get; set; }
        public string? Beskrivning { get; set; }

        public string? Projektledare { get; set; }
        [ForeignKey(nameof(Projektledare))]
        public Personal? ProjektledareNavigation { get; set; }

        public string? TillOchMed { get; set; }
        public double? Timpris { get; set; }
        public string? VarReferens { get; set; }
        public string? ErReferens { get; set; }

        public ICollection<ProjektAktivitet> Aktiviteter { get; set; } = new List<ProjektAktivitet>();
    }

    [Table("LevFakturaRad")]
    [PrimaryKey(nameof(LevFakturanummer), nameof(Radnummer))]
    public class LevFakturaRad
    {
        public int LevFakturanummer { get; set; }
        [ForeignKey(nameof(LevFakturanummer))]
        public LevFaktura? LevFaktura { get; set; }

        public int Radnummer { get; set; }
        public string? ProduktTjanst { get; set; }
        public double? Enhetspris { get; set; }
        public string? Enhet { get; set; }
        public double? SummaKr { get; set; }
        public double? Antal { get; set; }
    }

    [Table("ProjektAktivitet")]
    [PrimaryKey(nameof(Projektnummer), nameof(Aktivitetsnummer))]
    public class ProjektAktivitet
    {
        public int Projektnummer { get; set; }
        [ForeignKey(nameof(Projektnummer))]
        public Projekt? Projekt { get; set; }

        public int Aktivitetsnummer { get; set; }
        public int? Leverantorsnummer { get; set; }
        public string? StartFrom { get; set; }
        public string? TillOchMed { get; set; }
    }

    [Table("LeverantorProjektAktivitet")]
    [PrimaryKey(nameof(Projektnummer), nameof(Aktivitetsnummer), nameof(Leverantorsnummer))]
    public class LeverantorProjektAktivitet
    {
        public int Projektnummer { get; set; }
        public int Aktivitetsnummer { get; set; }

        public int Leverantorsnummer { get; set; }
        [ForeignKey(nameof(Leverantorsnummer))]
        public Leverantor? Leverantor { get; set; }

        public string? StartFrom { get; set; }
        public string? TillOchMed { get; set; }
    }

    // =========================================================================
    // 2. KEYLESS VIEW ENTITIES (Saved Access Queries & Lookup Views)
    // =========================================================================

    [Keyless]
    public class KundreskontraOversiktView
    {
        public int Fakturanummer { get; set; }
        public string? Fakturadatum { get; set; }
        public string? Forfallodatum { get; set; }
        public int? Kundnummer { get; set; }
        public string? Kundnamn { get; set; }
        public double? BeloppExklMoms { get; set; }
        public double? MomsKr { get; set; }
        public double? BeloppInklMomsKr { get; set; }
        public double BetaltKr { get; set; }
        public string? Betaldatum { get; set; }
        public double UtestaendeFordr { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? VerNr { get; set; }
        public string? Projekt { get; set; }
    }

    [Keyless]
    public class HuvudbokOversiktView
    {
        public int Verifikation { get; set; }
        public string? Bokforingsdatum { get; set; }
        public string? Transaktionsdatum { get; set; }
        public string? VerifikationBeskrivning { get; set; }
        public int Radnummer { get; set; }
        public string? Konto { get; set; }
        public string? KontoBenamning { get; set; }
        public string? Arsredovisningsrad { get; set; }
        public string? Kostnadsbarare { get; set; }
        public string? KostnadsbarareBeskrivning { get; set; }
        public double DebetKr { get; set; }
        public double KreditKr { get; set; }
        public double NettoKr { get; set; }
        public int? Kundnummer { get; set; }
        public int? Fakturanr { get; set; }
    }

    [Keyless]
    public class LookupKontoView
    {
        public string Konto { get; set; } = string.Empty;
        public string? Benamning { get; set; }
    }

    [Keyless]
    public class LookupKundView
    {
        public int Kundnummer { get; set; }
        public string? Kundnamn { get; set; }
        public string? Ort { get; set; }
    }

    [Keyless]
    public class LookupPersonalFullNamnView
    {
        public string Signatur { get; set; } = string.Empty;
        public string Namn { get; set; } = string.Empty;
    }

    // =========================================================================
    // 3. EF CORE 10 DBCONTEXT
    // =========================================================================

    public class AdministrationDbContext : DbContext
    {
        public AdministrationDbContext(DbContextOptions<AdministrationDbContext> options)
            : base(options)
        {
        }

        // Base Tables
        public DbSet<Betalsatt> Betalsatt => Set<Betalsatt>();
        public DbSet<Bokforingsar> Bokforingsar => Set<Bokforingsar>();
        public DbSet<Enhet> Enheter => Set<Enhet>();
        public DbSet<Konto> Konton => Set<Konto>();
        public DbSet<Kostnadsbarare> Kostnadsbarare => Set<Kostnadsbarare>();
        public DbSet<Kund> Kunder => Set<Kund>();
        public DbSet<Landskod> Landskoder => Set<Landskod>();
        public DbSet<Meny> Menyer => Set<Meny>();
        public DbSet<Momsperioder> Momsperioder => Set<Momsperioder>();
        public DbSet<Personalfunktion> Personalfunktioner => Set<Personalfunktion>();
        public DbSet<Rapport> Rapporter => Set<Rapport>();
        public DbSet<Verifikation> Verifikationer => Set<Verifikation>();
        public DbSet<Kontoutdrag> Kontoutdrag => Set<Kontoutdrag>();
        public DbSet<Betalning> Betalningar => Set<Betalning>();
        public DbSet<Installningar> Installningar => Set<Installningar>();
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
                .Property(e => e.BetalsattId)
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
                .HasForeignKey(r => r.KontoFrom)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RapportRad>()
                .HasOne<Konto>()
                .WithMany()
                .HasForeignKey(r => r.KontoTom)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
