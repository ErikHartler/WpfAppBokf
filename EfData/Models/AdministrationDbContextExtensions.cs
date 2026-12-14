using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AdministrationDB.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdministrationDB.EfData
{
    public static class AdministrationDbContextExtensions
    {
        public static async Task EnsureDatabaseAndViewsCreatedAsync(
            this AdministrationDbContext context,
            CancellationToken cancellationToken = default)
        {
            await context.Database.EnsureCreatedAsync(cancellationToken);

            foreach (var ddl in SqliteViewStatements)
            {
                await context.Database.ExecuteSqlRawAsync(ddl, cancellationToken);
            }
        }

        private static readonly IReadOnlyList<string> SqliteViewStatements = new[]
        {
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
        };
    }
}
