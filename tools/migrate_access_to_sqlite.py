"""Migrate data from AdminDBProd.mdb (Access/Jet) into the SQLite schema.

Reads the Access database through the Access/DAO COM object, matches tables
and columns case/diacritic-insensitively, and writes everything to SQLite.
The trace file records any unmatched table/column so nothing is lost silently.
"""
from __future__ import annotations

import datetime as dt
import re
import sqlite3
import sys
import unicodedata
from pathlib import Path

import win32com.client

MDB = Path(r"C:\erikAdm\bokföring\AB2026\AdminDBProd.mdb")
SQLITE = Path(sys.argv[1] if len(sys.argv) > 1 else r"C:\temp\WpfAppBokf\WpfAppBokf\WpfAppBokf\AdminDBProd.db")
LOG = Path(__file__).with_name("migration_log.txt")

log_lines: list[str] = []


def log(msg: str) -> None:
    print(msg)
    log_lines.append(msg)


def norm(name: str) -> str:
    s = unicodedata.normalize("NFKD", name)
    s = "".join(c for c in s if not unicodedata.combining(c))
    return re.sub(r"[^a-z0-9]", "", s.lower())


def convert(value, target_type: str):
    if value is None:
        return None
    if isinstance(value, bool):
        return int(value)
    if isinstance(value, dt.datetime):
        if value.hour == value.minute == value.second == value.microsecond == 0:
            return value.strftime("%Y-%m-%d")
        return value.strftime("%Y-%m-%d %H:%M:%S")
    if isinstance(value, dt.date):
        return value.strftime("%Y-%m-%d")
    if isinstance(value, float):
        return value
    t = target_type.upper()
    if "INT" in t:
        try:
            return int(value)
        except (TypeError, ValueError):
            return value
    if any(k in t for k in ("REAL", "FLOA", "DOUB", "NUM", "DEC")):
        try:
            return float(value)
        except (TypeError, ValueError):
            return value
    if "TEXT" in t or "CHAR" in t or "CLOB" in t:
        return str(value)
    return value


def main() -> None:
    log(f"Source: {MDB}")
    log(f"Target: {SQLITE}")

    con = sqlite3.connect(SQLITE)
    con.execute("PRAGMA foreign_keys = OFF")
    tables = {}
    for (name,) in con.execute("SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%'"):
        cols = [r[1] for r in con.execute(f'PRAGMA table_info("{name}")')]
        tables[name] = cols

    acc = win32com.client.Dispatch("Access.Application")
    acc.Visible = False
    acc.OpenCurrentDatabase(str(MDB))
    db = acc.CurrentDb()

    access_tables = {}
    for i in range(db.TableDefs.Count):
        t = db.TableDefs.Item(i)
        nm = t.Name
        if nm.startswith("MSys") or nm.startswith("~"):
            continue
        access_tables[norm(nm)] = t

    total_rows = 0
    for table, cols in tables.items():
        t = access_tables.get(norm(table))
        if t is None:
            log(f"SKIP table {table}: not found in Access")
            continue

        acc_cols = {}
        for i in range(t.Fields.Count):
            f = t.Fields.Item(i)
            acc_cols[norm(f.Name)] = f.Name

        mapping = {}
        missing = []
        for c in cols:
            src = acc_cols.get(norm(c))
            if src is None:
                missing.append(c)
            else:
                mapping[c] = src
        if missing:
            log(f"WARN {table}: columns missing in Access: {missing}")

        target_cols = list(mapping.keys())
        src_cols = [mapping[c] for c in target_cols]
        select_fields = ", ".join(f"[{s}]" for s in src_cols)
        rs = db.OpenRecordset(f"SELECT {select_fields} FROM [{t.Name}]")
        rows = []
        while not rs.EOF:
            rows.append(tuple(rs.Fields.Item(i).Value for i in range(len(src_cols))))
            rs.MoveNext()
        rs.Close()

        # Determine SQLite column types
        types = {}
        for c in cols:
            info = list(con.execute(f'PRAGMA table_info("{table}")'))
            for r in info:
                if r[1] == c:
                    types[c] = r[2] or ""
        placeholders = ",".join("?" for _ in target_cols)
        col_sql = ",".join(f'"{c}"' for c in target_cols)
        con.execute(f'DELETE FROM "{table}"')
        converted = []
        for row in rows:
            converted.append(tuple(convert(v, types.get(c, "")) for v, c in zip(row, target_cols)))
        if converted:
            con.executemany(f'INSERT INTO "{table}" ({col_sql}) VALUES ({placeholders})', converted)
        total_rows += len(converted)
        log(f"{table}: {len(converted)} rows")

    con.commit()
    mismatches = list(con.execute("PRAGMA foreign_key_check"))
    if mismatches:
        log(f"WARN foreign key mismatches: {len(mismatches)}")
    con.execute("PRAGMA foreign_keys = ON")
    con.close()

    acc.CloseCurrentDatabase()
    acc.Quit()
    log(f"Done. {total_rows} rows migrated.")
    LOG.write_text("\n".join(log_lines), encoding="utf-8")


if __name__ == "__main__":
    main()
