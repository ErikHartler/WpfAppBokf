-- SQLite views converted from the 27 named queries in AdmApp.accdb.
-- Source: Access QueryDefs. All identifiers retain the Access query names.
-- Parameterized queries are exposed without UI parameters. See notes at the end.
BEGIN IMMEDIATE;
DROP VIEW IF EXISTS "q_dagbok";
DROP VIEW IF EXISTS "q_debet_minus_kredit";
DROP VIEW IF EXISTS "q_diff SumKr Faktura-rad";
DROP VIEW IF EXISTS "q_huvudbok";
DROP VIEW IF EXISTS "q_HuvudBokÖversikt";
DROP VIEW IF EXISTS "q_HuvudBokÖversikt_";
DROP VIEW IF EXISTS "q_HuvudBokÖversiktPerDeklRad";
DROP VIEW IF EXISTS "q_HuvudBokÖversiktPerDeklRadKonto";
DROP VIEW IF EXISTS "q_HuvudBokÖversiktPerSkattekonto";
DROP VIEW IF EXISTS "q_konto_debetochkredit";
DROP VIEW IF EXISTS "q_Kundreskontra_detalj";
DROP VIEW IF EXISTS "q_Kundreskontra_detalj2";
DROP VIEW IF EXISTS "q_KundreskontraÖversikt";
DROP VIEW IF EXISTS "q_KundreskontraÖversikt_";
DROP VIEW IF EXISTS "q_momsdekl_ing_moms";
DROP VIEW IF EXISTS "q_momsdekl_intäkter";
DROP VIEW IF EXISTS "q_momsdekl_utg_moms";
DROP VIEW IF EXISTS "q_momsdekl_utg_moms_temp";
DROP VIEW IF EXISTS "q_momsdeklarationsverifikat";
DROP VIEW IF EXISTS "q_ÖresfelTransaktioner";
DROP VIEW IF EXISTS "q_rapportrader";
DROP VIEW IF EXISTS "q_sum_fakt_antal";
DROP VIEW IF EXISTS "q_transaktion_debetOchKredit";
DROP VIEW IF EXISTS "q_ver_olika_deb_kredit";
DROP VIEW IF EXISTS "q_ver_trans_deb_kred_difference";
DROP VIEW IF EXISTS "q_verifikationer i transdatumintervall";
DROP VIEW IF EXISTS "qry_sub_sum_deb_kredit_per_konto";

CREATE VIEW "q_dagbok" AS
SELECT DISTINCT v.Verifikation, v.Beskrivning, t.Konto, v.Bokforingsdatum,
       v.Transaktionsdatum, t.DebetKr, t.KreditKr, v.Kundnummer, v.Fakturanr,
       t.Kostnadsbarare, t.Radnummer, k.IBDebetKr AS "IB Debet Kr", k.IBKreditKr AS "IB Kredit Kr"
FROM Verifikation v
JOIN Transaktion t ON v.Verifikation = t.Verifikation
JOIN Konto k ON k.Konto = t.Konto
ORDER BY v.Verifikation, t.Radnummer;

CREATE VIEW "q_debet_minus_kredit" AS
SELECT Verifikation, SUM(DebetKr - KreditKr) AS Uttryck1
FROM Transaktion GROUP BY Verifikation;

CREATE VIEW "q_diff SumKr Faktura-rad" AS
SELECT f.Fakturanummer, SUM(r.SummaKr) AS faktsumma,
       SUM(f.BeloppExklMoms) AS Tot, SUM(r.SummaKr) - f.BeloppExklMoms AS diff
FROM Faktura f JOIN Fakturarad r ON f.Fakturanummer = r.Fakturanummer
GROUP BY f.Fakturanummer;

CREATE VIEW "q_huvudbok" AS
SELECT DISTINCT v.Transaktionsdatum, k.Konto, k.IBDebetKr AS "IB Debet Kr",
       k.IBKreditKr AS "IB Kredit Kr", t.Verifikation, t.DebetKr, t.KreditKr,
       v.Bokforingsdatum, t.Kostnadsbarare,
       COALESCE(v.Beskrivning, '') || ' ' || COALESCE(c.Kundnamn, '') AS Beskrivning, k.Benamning
FROM Verifikation v
LEFT JOIN Kund c ON v.Kundnummer = c.Kundnummer
JOIN Transaktion t ON v.Verifikation = t.Verifikation
JOIN Konto k ON k.Konto = t.Konto
ORDER BY v.Transaktionsdatum DESC, k.Konto;

CREATE VIEW "q_HuvudBokÖversikt" AS
SELECT k.Konto || ' ' || COALESCE(k.Benamning, '') AS Konto,
       k.IBDebetKr AS "IB Debet", k.IBKreditKr AS "IB Kredit",
       k.IBDebetKr + SUM(t.DebetKr) AS "Debet UB",
       k.IBKreditKr + SUM(t.KreditKr) AS "Kredit UB",
       k.IBDebetKr + SUM(t.DebetKr) - k.IBKreditKr - SUM(t.KreditKr) AS UB
FROM Konto k LEFT JOIN Transaktion t ON k.Konto = t.Konto
GROUP BY k.Konto;

CREATE VIEW "q_HuvudBokÖversikt_" AS
SELECT k.Konto || ' ' || COALESCE(k.Benamning, '') AS Uttryck1,
       k.IBDebetKr AS "IB Debet", k.IBKreditKr AS "IB Kredit",
       k.IBDebetKr + SUM(t.DebetKr) AS "Debet UB",
       k.IBKreditKr + SUM(t.KreditKr) AS "Kredit UB",
       k.IBDebetKr + SUM(t.DebetKr) - k.IBKreditKr - SUM(t.KreditKr) AS UB
FROM Konto k JOIN Transaktion t ON k.Konto = t.Konto
GROUP BY k.Konto;

CREATE VIEW "q_HuvudBokÖversiktPerDeklRad" AS
SELECT k.arsredovisningsrad, SUM(o.UB) AS Expr1001, MIN(k.Konto) AS Expr1002, COUNT(k.Konto) AS Expr1003
FROM Konto k LEFT JOIN "q_HuvudBokÖversikt" o ON o.Konto = k.Konto || ' ' || COALESCE(k.Benamning, '')
GROUP BY k.arsredovisningsrad;

CREATE VIEW "q_HuvudBokÖversiktPerDeklRadKonto" AS
SELECT k.arsredovisningsrad, o.UB AS UB, k.Konto AS "konto.konto"
FROM Konto k LEFT JOIN "q_HuvudBokÖversikt" o ON o.Konto = k.Konto || ' ' || COALESCE(k.Benamning, '')
ORDER BY k.arsredovisningsrad;

CREATE VIEW "q_HuvudBokÖversiktPerSkattekonto" AS
SELECT k.Skattekonto AS skattekonto, SUM(o.UB) AS Expr1001, MIN(k.Konto) AS Expr1002, COUNT(k.Konto) AS Expr1003
FROM Konto k LEFT JOIN "q_HuvudBokÖversikt" o ON o.Konto = k.Konto || ' ' || COALESCE(k.Benamning, '')
GROUP BY k.Skattekonto;

CREATE VIEW "q_konto_debetochkredit" AS
SELECT IBDebetKr AS "Konto.IB Debet Kr", IBKreditKr AS "Konto.IB Kredit Kr",
       Konto, arsredovisningsrad, Benamning, OmDebet, Skattekonto
FROM Konto WHERE IBDebetKr <> 0 AND IBKreditKr <> 0;

-- Access First() has no defined ordering. MIN() selects a deterministic
-- representative for grouped values. The date difference is in days.
CREATE VIEW "q_Kundreskontra_detalj" AS
SELECT MIN(c.Kundnummer) AS FirstOfKundnr, MIN(c.Kundnamn) AS FirstOfKundnamn,
       v.Fakturanr, v.Transaktionsdatum, SUM(t.DebetKr - t.KreditKr) AS Belopp,
       MIN(CASE WHEN t.KreditKr > 0 THEN CAST(julianday(v.Transaktionsdatum) - julianday(f.Forfallodatum) AS INTEGER) ELSE 0 END) AS "Förfallodagar",
       MIN(f.Fakturadatum) AS FirstOfFakturadatum, MIN(v.Beskrivning) AS FirstOfBeskrivning,
       MIN(c.IBKredit) AS FirstOfIBKredit
FROM Installningar a CROSS JOIN Kund c
JOIN Verifikation v ON c.Kundnummer = v.Kundnummer
JOIN Faktura f ON v.Fakturanr = f.Fakturanummer
JOIN Transaktion t ON v.Verifikation = t.Verifikation
WHERE t.Konto BETWEEN a.KontoFordranFrom AND a.KontoFordranTom
GROUP BY v.Fakturanr, v.Transaktionsdatum
HAVING MIN(c.Kundnummer) <> 0
ORDER BY MIN(c.Kundnummer), v.Fakturanr, v.Transaktionsdatum;

CREATE VIEW "q_Kundreskontra_detalj2" AS
SELECT MIN(c.Kundnummer) AS FirstOfKundnr, MIN(c.Kundnamn) AS FirstOfKundnamn,
       v.Fakturanr, MIN(f.Fakturadatum) AS FirstOfFakturadatum,
       MIN(v.Beskrivning) AS FirstOfBeskrivning, SUM(t.DebetKr - t.KreditKr) AS Uttryck1
FROM Kund c JOIN Verifikation v ON c.Kundnummer = v.Kundnummer
JOIN Faktura f ON v.Fakturanr = f.Fakturanummer
JOIN Transaktion t ON v.Verifikation = t.Verifikation
WHERE t.Konto = '1210'
GROUP BY v.Fakturanr
HAVING MIN(c.Kundnummer) <> 0 AND SUM(t.DebetKr - t.KreditKr) <> 0
ORDER BY MIN(c.Kundnummer), v.Fakturanr;

CREATE VIEW "q_KundreskontraÖversikt" AS
SELECT 0 AS Expr1000, 'IB:' AS Expr1001, IBDebetKr AS "IB Debet Kr" FROM Konto WHERE Konto = '1210'
UNION
SELECT MIN(v.Kundnummer), MIN(c.Kundnamn), SUM(t.DebetKr - t.KreditKr)
FROM Transaktion t JOIN Verifikation v ON t.Verifikation = v.Verifikation
JOIN Kund c ON v.Kundnummer = c.Kundnummer
WHERE t.Konto = '1210' GROUP BY v.Kundnummer
UNION
SELECT 99, 'UB:', MIN(k.IBDebetKr) - MIN(k.IBKreditKr) + SUM(t.DebetKr) - SUM(t.KreditKr)
FROM Konto k JOIN Transaktion t ON k.Konto = t.Konto
WHERE t.Konto = '1210' GROUP BY t.Konto;

CREATE VIEW "q_KundreskontraÖversikt_" AS
SELECT 0 AS Expr1000, 'IB:' AS Expr1001, IBDebetKr AS "IB Debet Kr" FROM Konto WHERE Konto = '1210'
UNION
SELECT MIN(v.Kundnummer), MIN(c.Kundnamn), SUM(t.DebetKr - t.KreditKr)
FROM Transaktion t JOIN Verifikation v ON t.Verifikation = v.Verifikation
JOIN Kund c ON v.Kundnummer = c.Kundnummer
WHERE t.Konto = '1210' GROUP BY v.Kundnummer;

CREATE VIEW "q_momsdekl_ing_moms" AS
SELECT SUM(t.DebetKr) AS SumOfDebetKr, m.MomsperiodStart,
       MIN(m.MomsperiodSlut) AS FirstOfMomsperiodSlut
FROM Momsperioder m CROSS JOIN Installningar a
JOIN Verifikation v JOIN Transaktion t ON v.Verifikation = t.Verifikation
WHERE t.Konto = a.KontoIngMoms
  AND v.Transaktionsdatum BETWEEN m.MomsperiodStart AND m.MomsperiodSlut
GROUP BY m.MomsperiodStart;

CREATE VIEW "q_momsdekl_intäkter" AS
SELECT SUM(t.DebetKr - t.KreditKr) AS "Summa Intäkter", m.MomsperiodStart,
       MIN(m.MomsperiodSlut) AS FirstOfMomsperiodSlut
FROM Momsperioder m CROSS JOIN Installningar a
JOIN Verifikation v JOIN Transaktion t ON v.Verifikation = t.Verifikation
WHERE t.Konto BETWEEN a.KontoIntakterFrom AND a.KontoIntakterTom
  AND v.Transaktionsdatum BETWEEN m.MomsperiodStart AND m.MomsperiodSlut
GROUP BY m.MomsperiodStart;

CREATE VIEW "q_momsdekl_utg_moms" AS
SELECT f.Momssats, SUM(t.KreditKr) AS "Summa Utg moms", m.MomsperiodStart,
       MIN(m.MomsperiodSlut) AS FirstOfMomsperiodSlut
FROM Momsperioder m CROSS JOIN Installningar a
JOIN Verifikation v JOIN Faktura f ON v.Fakturanr = f.Fakturanummer
JOIN Transaktion t ON v.Verifikation = t.Verifikation
WHERE t.Konto = a.KontoUtgMoms
  AND v.Transaktionsdatum BETWEEN m.MomsperiodStart AND m.MomsperiodSlut
GROUP BY f.Momssats, m.MomsperiodStart;

-- Filter Transaktionsdatum before summing Summa Utg moms for the desired interval.
CREATE VIEW "q_momsdekl_utg_moms_temp" AS
SELECT f.Momssats, SUM(t.KreditKr) AS "Summa Utg moms", m.MomsperiodStart,
       MIN(m.MomsperiodSlut) AS FirstOfMomsperiodSlut, v.Transaktionsdatum
FROM Momsperioder m CROSS JOIN Installningar a
JOIN Verifikation v JOIN Faktura f ON v.Fakturanr = f.Fakturanummer
JOIN Transaktion t ON v.Verifikation = t.Verifikation
WHERE t.Konto = a.KontoUtgMoms
GROUP BY f.Momssats, m.MomsperiodStart, v.Transaktionsdatum;

-- Access refers to a nonexistent Transaktion.Transaktionsdatum. Use the voucher date.
CREATE VIEW "q_momsdeklarationsverifikat" AS
SELECT DISTINCT t.Konto, v.Transaktionsdatum AS Uttryck1, m.MomsperiodStart, t.Verifikation
FROM Transaktion t JOIN Verifikation v ON v.Verifikation = t.Verifikation
CROSS JOIN Momsperioder m CROSS JOIN Installningar a
WHERE t.Konto = a.KontoMomsAvstamning
  AND v.Transaktionsdatum BETWEEN m.MomsperiodStart AND m.MomsperiodSlut;

CREATE VIEW "q_ÖresfelTransaktioner" AS
SELECT Verifikation, Radnummer, Konto, DebetKr, KreditKr
FROM Transaktion
WHERE DebetKr <> ROUND(DebetKr, 2) OR KreditKr <> ROUND(KreditKr, 2);

CREATE VIEW "q_rapportrader" AS
SELECT r.Rapport, MIN(r.Benamning) AS "FirstOfBenämning",
       MIN(r.OmTeckenvandning) AS "FirstOfOmTeckenvändning", MIN(r.OmKol2IB) AS FirstOfOmKol2IB,
       rr.Radnr, MIN(rr.Radbenamning) AS "FirstOfRadbenämning", MIN(rr.RadFromTom) AS FirstOfRadFromTom,
       MIN(rr.KontoFrom) AS FirstOfKontoFrom, MIN(rr.KontoTom) AS FirstOfKontoTom,
       MIN(rr.OmAdderaIB) AS FirstOfOmAdderaIB, SUM(t.DebetKr) AS SumOfDebetKr, SUM(t.KreditKr) AS SumOfKreditKr
FROM RapportRad rr LEFT JOIN Rapport r ON r.Rapport = rr.Rapport
LEFT JOIN Transaktion t ON rr.KontoFrom <= t.Konto AND rr.KontoTom >= t.Konto
GROUP BY r.Rapport, rr.Radnr
ORDER BY rr.Radnr;

CREATE VIEW "q_sum_fakt_antal" AS
SELECT Fakturanummer, Enhet, SUM(Antal) AS "SummaförAntal"
FROM Fakturarad GROUP BY Fakturanummer, Enhet;

CREATE VIEW "q_transaktion_debetOchKredit" AS
SELECT DebetKr AS "Transaktion.DebetKr", KreditKr AS "Transaktion.KreditKr",
       Verifikation, Radnummer, Konto, Kostnadsbarare
FROM Transaktion WHERE DebetKr <> 0 AND KreditKr <> 0;

CREATE VIEW "q_ver_olika_deb_kredit" AS
SELECT Verifikation, SUM(DebetKr - KreditKr) AS Uttryck1
FROM Transaktion GROUP BY Verifikation HAVING SUM(DebetKr - KreditKr) <> 0;

CREATE VIEW "q_ver_trans_deb_kred_difference" AS
SELECT v.Verifikation, SUM(v.DebetKr) AS SumOfDebetKr, SUM(v.KreditKr) AS SumOfKreditKr,
       SUM(t.DebetKr) AS SumOfDebetKr1, SUM(t.KreditKr) AS SumOfKreditKr1
FROM Verifikation v JOIN Transaktion t ON v.Verifikation = t.Verifikation
GROUP BY v.Verifikation
HAVING SUM(v.DebetKr) <> SUM(v.KreditKr) OR SUM(t.DebetKr) <> SUM(t.KreditKr);

CREATE VIEW "q_verifikationer i transdatumintervall" AS
SELECT DISTINCT t.Verifikation, v.Transaktionsdatum
FROM Verifikation v JOIN Transaktion t ON v.Verifikation = t.Verifikation;

CREATE VIEW "qry_sub_sum_deb_kredit_per_konto" AS
SELECT Konto, SUM(DebetKr) AS SumOfDebetKr, SUM(KreditKr) AS SumOfKreditKr
FROM Transaktion GROUP BY Konto ORDER BY Konto;
COMMIT;

-- Access form filters are supplied by the caller:
-- SELECT * FROM q_sum_fakt_antal WHERE Fakturanummer = ?;
-- SELECT * FROM q_momsdeklarationsverifikat WHERE MomsperiodStart = ?;
-- SELECT * FROM "q_verifikationer i transdatumintervall" WHERE Transaktionsdatum BETWEEN ? AND ?;
-- For q_momsdekl_utg_moms_temp, filter Transaktionsdatum then SUM("Summa Utg moms")
-- GROUP BY Momssats, MomsperiodStart, FirstOfMomsperiodSlut.

