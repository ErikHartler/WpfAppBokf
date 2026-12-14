import sqlite3
from pathlib import Path

DB = Path(r"C:\temp\WpfAppBokf\WpfAppBokf\WpfAppBokf\AdminDBProd.db")
c = sqlite3.connect(DB)
c.executescript("""
DROP VIEW IF EXISTS "q_HuvudBokÖversikt";
CREATE VIEW "q_HuvudBokÖversikt" AS
SELECT konto.Konto || ' ' || konto.Benamning AS "Konto",
       konto.IBDebetKr  AS "IB Debet",
       konto.IBKreditKr AS "IB Kredit",
       konto.IBDebetKr  + COALESCE(SUM(t.DebetKr), 0)  AS "Debet UB",
       konto.IBKreditKr + COALESCE(SUM(t.KreditKr), 0) AS "Kredit UB",
       konto.IBDebetKr  + COALESCE(SUM(t.DebetKr), 0)
       - konto.IBKreditKr - COALESCE(SUM(t.KreditKr), 0) AS "UB"
FROM Konto AS konto
LEFT JOIN Transaktion AS t ON t.Konto = konto.Konto
GROUP BY konto.Konto, konto.Benamning, konto.IBDebetKr, konto.IBKreditKr;

DROP VIEW IF EXISTS "q_KundreskontraÖversikt";
CREATE VIEW "q_KundreskontraÖversikt" AS SELECT * FROM q_KundreskontraOversikt;

DROP VIEW IF EXISTS "q_dagbok";
CREATE VIEW "q_dagbok" AS
SELECT v.Verifikation, v.Beskrivning, t.Konto, v.Bokforingsdatum, v.Transaktionsdatum,
       t.DebetKr, t.KreditKr, v.Kundnummer, v.Fakturanr, t.Kostnadsbarare, t.Radnummer,
       k.IBDebetKr AS "IB Debet Kr", k.IBKreditKr AS "IB Kredit Kr"
FROM Verifikation v
JOIN Transaktion t ON t.Verifikation = v.Verifikation
JOIN Konto k ON k.Konto = t.Konto
ORDER BY v.Verifikation, t.Radnummer;

DROP VIEW IF EXISTS "q_huvudbok";
CREATE VIEW "q_huvudbok" AS
SELECT v.Transaktionsdatum, k.Konto, k.IBDebetKr AS "IB Debet Kr", k.IBKreditKr AS "IB Kredit Kr",
       t.Verifikation, t.DebetKr, t.KreditKr, v.Bokforingsdatum, t.Kostnadsbarare,
       v.Beskrivning || ' ' || COALESCE(kd.Kundnamn, '') AS Beskrivning, k.Benamning
FROM Verifikation v
LEFT JOIN Kund kd ON kd.Kundnummer = v.Kundnummer
JOIN Transaktion t ON t.Verifikation = v.Verifikation
JOIN Konto k ON k.Konto = t.Konto
ORDER BY v.Transaktionsdatum DESC, k.Konto;
""")
c.commit()
for name, in c.execute("select name from sqlite_master where type='view' order by name"):
    print(name)
print(c.execute('select * from "q_HuvudBokÖversikt" limit 3').fetchall())
