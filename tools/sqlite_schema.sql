CREATE TABLE Betalning (
    Transdatum TEXT,
    Betalsatt TEXT,
    Gironr INTEGER,
    Inbetalning REAL,
    Utbetalning REAL,
    Kundnr INTEGER,
    Kundfakturanr INTEGER,
    Leverantorsnr INTEGER,
    Levfakturanr INTEGER,
    Registreringsdatum TEXT,
    RegistreradAv TEXT,
    PRIMARY KEY (Transdatum, Betalsatt, Gironr)
) ;
CREATE TABLE Betalsatt (
    Betalsatt TEXT PRIMARY KEY,
    Beskrivning TEXT
) ;
CREATE TABLE Bokforingsar (
    Bokforingsar TEXT PRIMARY KEY,
    Start TEXT,
    Slut TEXT,
    OmStangt INTEGER
) ;
CREATE TABLE Enhet (
    Enhet TEXT PRIMARY KEY,
    Beskrivning TEXT
) ;
CREATE TABLE Faktura (
    Fakturanummer INTEGER PRIMARY KEY,
    Fakturadatum TEXT,
    Forfallodatum TEXT,
    Utskriftsdatum TEXT,
    Kundnummer INTEGER REFERENCES Kund(Kundnummer),
    Kundnamn TEXT,
    Box TEXT,
    Postnummer TEXT,
    Ort TEXT,
    BeloppExklMoms REAL,
    MomsKr REAL,
    BeloppInklMomsKr REAL,
    BetaltKr REAL,
    Betaldatum TEXT,
    VarReferens TEXT,
    ErRefForN TEXT,
    Kommentar TEXT,
    ErRefEfterN TEXT,
    Villkor TEXT,
    Momssats REAL,
    VerNr INTEGER,
    Paminnelse1 TEXT,
    Paminnelse2 TEXT,
    Inkasso TEXT,
    UtestaendeFordr REAL,
    COAdress TEXT,
    Land TEXT,
    Godkann INTEGER,
    Projekt TEXT
) ;
CREATE TABLE Fakturarad (
    Fakturanummer INTEGER REFERENCES Faktura(Fakturanummer),
    Radnummer INTEGER,
    ProduktTjanst TEXT,
    Enhetspris REAL,
    Enhet TEXT REFERENCES Enhet(Enhet),
    SummaKr REAL,
    Antal REAL,
    PRIMARY KEY (Fakturanummer, Radnummer)
) ;
CREATE TABLE Installningar (
    BokforingsarFrom TEXT PRIMARY KEY,
    BokforingsarTom TEXT,
    Bolagsnamn TEXT,
    Organisationsnr TEXT,
    KontoIngMoms TEXT,
    KontoUtgMoms TEXT,
    KontoMomsAvstamning TEXT,
    KontoIntakterFrom TEXT,
    KontoIntakterTom TEXT,
    KontoIntakterKund TEXT,
    KontoFordranFrom TEXT,
    KontoFordranTom TEXT,
    KontoFordranKund TEXT
) ;
CREATE TABLE Kontaktperson_Kund (
    Kundnummer INTEGER REFERENCES Kund(Kundnummer),
    Radnummer INTEGER,
    Fornamn TEXT,
    Efternamn TEXT,
    TelefonDirekt TEXT,
    TelefonHem TEXT,
    TelefonMobil TEXT,
    PRIMARY KEY (Kundnummer, Radnummer)
) ;
CREATE TABLE Kontaktperson_Leverantor (
    Leverantorsnummer INTEGER REFERENCES Leverantor(Leverantorsnummer),
    Radnummer INTEGER,
    Fornamn TEXT,
    Efternamn TEXT,
    TelefonDirekt TEXT,
    TelefonHem TEXT,
    TelefonMobil TEXT,
    PRIMARY KEY (Leverantorsnummer, Radnummer)
) ;
CREATE TABLE Konto (
    Konto TEXT PRIMARY KEY,
    arsredovisningsrad TEXT,
    Benamning TEXT,
    IBDebetKr REAL,
    IBKreditKr REAL,
    OmDebet INTEGER,
    Skattekonto TEXT
) ;
CREATE TABLE Kontoutdrag (
    ID INTEGER PRIMARY KEY,
    Kundnummer TEXT,
    Frankontonummer TEXT,
    Landskod TEXT,
    Bokforingsdatum TEXT,
    Referens TEXT,
    Transaktionsdatum TEXT,
    Valuteringsdatum TEXT,
    Valuta TEXT,
    Belopp REAL,
    TeckenBelopp TEXT,
    MottagandeKontonummer TEXT,
    UrsprungligValuta TEXT,
    UrsprungligtBelopp REAL,
    EgenReferensID TEXT,
    EgenReferens TEXT,
    Transaktionskod TEXT,
    Handelsetext TEXT,
    Transaktionskodtext TEXT,
    Transaktionstext TEXT,
    Bankgironummer TEXT,
    Saldo REAL,
    TeckenSaldo TEXT
) ;
CREATE TABLE Kostnadsbarare (
    Kostnadsbarare TEXT PRIMARY KEY,
    Beskrivning TEXT
) ;
CREATE TABLE Kund (
    Kundnummer INTEGER PRIMARY KEY,
    Kundnamn TEXT,
    Box TEXT,
    Postnummer TEXT,
    Ort TEXT,
    KontPersFornamn TEXT,
    KontPersEfternamn TEXT,
    Forfallodagar INTEGER,
    Telefon TEXT,
    Telefax TEXT,
    Kommentar TEXT,
    Villkor TEXT,
    IBKredit REAL
) ;
CREATE TABLE Landskod (
    Landskod TEXT PRIMARY KEY,
    Land TEXT
) ;
CREATE TABLE LevFaktura (
    LevFakturanummer INTEGER PRIMARY KEY,
    Fakturadatum TEXT,
    Forfallodatum TEXT,
    Utskriftsdatum TEXT,
    Leverantorsnummer INTEGER REFERENCES Leverantor(Leverantorsnummer),
    BeloppExklMoms REAL,
    MomsKr REAL,
    BeloppInklMomsKr REAL,
    BetaltKr REAL,
    Betaldatum TEXT,
    VarReferens TEXT,
    ErRefForN TEXT,
    Kommentar TEXT,
    ErRefEfterN TEXT,
    Villkor TEXT,
    Momssats REAL,
    VerNr INTEGER,
    Godkann INTEGER
) ;
CREATE TABLE LevFakturaRad (
    LevFakturanummer INTEGER REFERENCES LevFaktura(LevFakturanummer),
    Radnummer INTEGER,
    ProduktTjanst TEXT,
    Enhetspris REAL,
    Enhet TEXT,
    SummaKr REAL,
    Antal REAL,
    PRIMARY KEY (LevFakturanummer, Radnummer)
) ;
CREATE TABLE Leverantor (
    Leverantorsnummer INTEGER PRIMARY KEY,
    Namn TEXT,
    Adress TEXT,
    Postnummer TEXT,
    Ort TEXT,
    Land TEXT REFERENCES Landskod(Landskod),
    Telefonnummer TEXT,
    Telefax TEXT
) ;
CREATE TABLE LeverantorProjektAktivitet (
    Projektnummer INTEGER,
    Aktivitetsnummer INTEGER,
    Leverantorsnummer INTEGER REFERENCES Leverantor(Leverantorsnummer),
    StartFrom TEXT,
    TillOchMed TEXT,
    PRIMARY KEY (Projektnummer, Aktivitetsnummer, Leverantorsnummer)
) ;
CREATE TABLE MallTransaktioner (
    Kortkod TEXT REFERENCES MallVerifikat(Kortkod),
    Radnr INTEGER,
    DebetProc REAL,
    KreditProc REAL,
    Konto TEXT REFERENCES Konto(Konto),
    Kostnadsbarare TEXT,
    PRIMARY KEY (Kortkod, Radnr)
) ;
CREATE TABLE MallVerifikat (
    Kortkod TEXT PRIMARY KEY,
    Konto100Proc TEXT REFERENCES Konto(Konto),
    OmDebet100Proc INTEGER,
    Anvands TEXT,
    Frekvens TEXT,
    Belopp100Proc REAL,
    OmKundnrSpec INTEGER
) ;
CREATE TABLE Meny (
    Meny TEXT PRIMARY KEY,
    Beskrivning TEXT,
    Presentationsordning INTEGER
) ;
CREATE TABLE Menyval (
    Menyvalsnr INTEGER PRIMARY KEY,
    Menyval TEXT,
    Meny TEXT REFERENCES Meny(Meny),
    Beskrivning TEXT,
    Form TEXT,
    Report TEXT,
    Query TEXT,
    ShellFunction TEXT
) ;
CREATE TABLE Menyval_Pers_funkt (
    Personalfunktion TEXT REFERENCES Personalfunktion(Personalfunktion),
    Menyvalsnummer INTEGER,
    PRIMARY KEY (Personalfunktion, Menyvalsnummer)
) ;
CREATE TABLE Menyval_Person (
    Anvandare TEXT REFERENCES Personal(Signatur),
    Menyvalsnummer INTEGER REFERENCES Menyval(Menyvalsnr),
    AnvandAntal INTEGER,
    AnvandSenast TEXT,
    MakeCmd INTEGER,
    PRIMARY KEY (Anvandare, Menyvalsnummer)
) ;
CREATE TABLE Momsperioder (
    MomsperiodStart TEXT,
    MomsperiodSlut TEXT,
    SenasteInbetDatum TEXT,
    Verifikationsnr INTEGER,
    PRIMARY KEY (MomsperiodStart, MomsperiodSlut)
) ;
CREATE TABLE Personal (
    Signatur TEXT PRIMARY KEY,
    Fornamn TEXT,
    Efternamn TEXT,
    Telefonnummer TEXT,
    Mobiltelefon TEXT,
    Personalfunktion TEXT REFERENCES Personalfunktion(Personalfunktion),
    IntroViaknappar INTEGER
) ;
CREATE TABLE Personalfunktion (
    Personalfunktion TEXT PRIMARY KEY,
    Beskrivning TEXT
) ;
CREATE TABLE Produkt (
    ProduktTjanst TEXT PRIMARY KEY,
    Beskrivning TEXT,
    Enhet TEXT REFERENCES Enhet(Enhet),
    Enhetspris REAL
) ;
CREATE TABLE Projekt (
    Kundnr INTEGER REFERENCES Kund(Kundnummer),
    StartFrom TEXT,
    Kod TEXT,
    Projektnr INTEGER PRIMARY KEY,
    Beskrivning TEXT,
    Projektledare TEXT REFERENCES Personal(Signatur),
    TillOchMed TEXT,
    Timpris REAL,
    VarReferens TEXT,
    ErReferens TEXT
) ;
CREATE TABLE ProjektAktivitet (
    Projektnummer INTEGER REFERENCES Projekt(Projektnr),
    Aktivitetsnummer INTEGER,
    Leverantorsnummer INTEGER,
    StartFrom TEXT,
    TillOchMed TEXT,
    PRIMARY KEY (Projektnummer, Aktivitetsnummer)
) ;
CREATE TABLE Rapport (
    Rapport TEXT PRIMARY KEY,
    Benamning TEXT,
    OmTeckenvandning INTEGER,
    OmKol2IB INTEGER,
    Kommentar TEXT
) ;
CREATE TABLE RapportRad (
    Rapport TEXT REFERENCES Rapport(Rapport),
    Radnr INTEGER,
    KontoFrom TEXT REFERENCES Konto(Konto),
    KontoTom TEXT REFERENCES Konto(Konto),
    RadFromTom TEXT,
    Radbenamning TEXT,
    OmAdderaIB INTEGER,
    PRIMARY KEY (Rapport, Radnr)
) ;
CREATE TABLE Transaktion (
    Verifikation INTEGER REFERENCES Verifikation(Verifikation),
    Radnummer INTEGER,
    DebetKr REAL,
    KreditKr REAL,
    Konto TEXT REFERENCES Konto(Konto),
    Kostnadsbarare TEXT REFERENCES Kostnadsbarare(Kostnadsbarare),
    PRIMARY KEY (Verifikation, Radnummer)
) ;
CREATE TABLE Verifikation (
    Verifikation INTEGER PRIMARY KEY,
    Beskrivning TEXT,
    Transaktionsdatum TEXT,
    DebetKr REAL,
    KreditKr REAL,
    Bokforingsdatum TEXT,
    Kundnummer INTEGER,
    Fakturanr INTEGER
) ;
CREATE VIEW q_KundreskontraOversikt AS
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
ORDER BY f.Fakturanummer DESC ;
CREATE VIEW v_HuvudbokOversikt AS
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
ORDER BY v.Verifikation, t.Radnummer ;
CREATE VIEW v_Lookup_Betalsatt AS
SELECT DISTINCT Betalsatt, Beskrivning
FROM Betalsatt
ORDER BY Betalsatt ;
CREATE VIEW v_Lookup_Enhet AS
SELECT DISTINCT Enhet, Beskrivning
FROM Enhet
ORDER BY Enhet ;
CREATE VIEW v_Lookup_Faktura AS
SELECT DISTINCT Fakturanummer, Kundnummer, Kundnamn
FROM Faktura
ORDER BY Fakturanummer ;
CREATE VIEW v_Lookup_Faktura_Verifikation AS
SELECT DISTINCT Fakturanummer, Fakturadatum
FROM Faktura
ORDER BY Fakturanummer ;
CREATE VIEW v_Lookup_Konto AS
SELECT DISTINCT Konto, Benamning
FROM Konto
ORDER BY Konto ;
CREATE VIEW v_Lookup_Kostnadsbarare AS
SELECT DISTINCT Kostnadsbarare, Beskrivning
FROM Kostnadsbarare
ORDER BY Kostnadsbarare ;
CREATE VIEW v_Lookup_Kund AS
SELECT DISTINCT Kundnummer, Kundnamn
FROM Kund
ORDER BY Kundnummer ;
CREATE VIEW v_Lookup_Kund_ByNamn AS
SELECT DISTINCT Kundnummer, Kundnamn, Ort
FROM Kund
ORDER BY Kundnamn ;
CREATE VIEW v_Lookup_Kund_MedOrt AS
SELECT DISTINCT Kundnummer, Kundnamn, Ort
FROM Kund
ORDER BY Kundnummer ;
CREATE VIEW v_Lookup_Landskod AS
SELECT DISTINCT Landskod, Land
FROM Landskod
ORDER BY Landskod ;
CREATE VIEW v_Lookup_Leverantor AS
SELECT DISTINCT Leverantorsnummer, Namn, Ort
FROM Leverantor
ORDER BY Leverantorsnummer ;
CREATE VIEW v_Lookup_Leverantor_Adress AS
SELECT DISTINCT Leverantorsnummer, Adress
FROM Leverantor
ORDER BY Leverantorsnummer ;
CREATE VIEW v_Lookup_Meny AS
SELECT DISTINCT Meny, Beskrivning
FROM Meny
ORDER BY Meny ;
CREATE VIEW v_Lookup_Menyval AS
SELECT DISTINCT Menyvalsnr, Menyval, Meny, Beskrivning
FROM Menyval
ORDER BY Menyvalsnr ;
CREATE VIEW v_Lookup_Personal AS
SELECT DISTINCT Signatur, Fornamn, Efternamn
FROM Personal
ORDER BY Signatur ;
CREATE VIEW v_Lookup_Personal_FullNamn AS
SELECT
    Signatur,
    COALESCE(Fornamn, '') || ' ' || COALESCE(Efternamn, '') AS Namn
FROM Personal
ORDER BY Signatur, Namn ;
CREATE VIEW v_Lookup_Personalfunktion AS
SELECT DISTINCT Personalfunktion, Beskrivning
FROM Personalfunktion
ORDER BY Personalfunktion ;
CREATE VIEW v_Lookup_Produkt AS
SELECT DISTINCT ProduktTjanst, Beskrivning
FROM Produkt
ORDER BY ProduktTjanst ;
CREATE VIEW v_Lookup_Rapport AS
SELECT DISTINCT Rapport, Benamning
FROM Rapport
ORDER BY Rapport ;
