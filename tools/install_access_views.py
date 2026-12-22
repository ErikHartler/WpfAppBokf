"""Install the converted Access queries as SQLite views.

Usage: python install_access_views.py path/to/AdminDBProd.db [--apply]
Without --apply, validation uses an in-memory copy of the database.
"""
import argparse
import re
import sqlite3
from datetime import datetime
from pathlib import Path


def adapted_sql(connection, sql):
    columns = {row[1].lower() for row in connection.execute("PRAGMA table_info(Transaktion)")}
    if "kostnadsbarare" not in columns and "kostnadsstalle" in columns:
        sql = sql.replace("t.Kostnadsbarare", "t.Kostnadsstalle AS Kostnadsbarare")
        sql = sql.replace("Konto, Kostnadsbarare\nFROM Transaktion",
                          "Konto, Kostnadsstalle AS Kostnadsbarare\nFROM Transaktion")
    return sql


def install(connection, sql):
    names = re.findall(r'^CREATE VIEW "([^"]+)" AS', sql, re.MULTILINE)
    if not names or "COMMIT;" not in sql:
        raise ValueError("Invalid view script")
    try:
        connection.executescript(sql.rsplit("COMMIT;", 1)[0])
        for name in names:
            quoted = '"' + name.replace('"', '""') + '"'
            connection.execute("SELECT * FROM " + quoted + " LIMIT 1").fetchone()
        connection.commit()
    except Exception:
        connection.rollback()
        raise
    return len(names)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("database", type=Path)
    parser.add_argument("--apply", action="store_true")
    args = parser.parse_args()
    path = args.database.resolve(strict=True)
    sql = Path(__file__).with_name("access_queries_views.sql").read_text(encoding="utf-8")
    source = sqlite3.connect(path.as_uri() + "?mode=ro", uri=True)
    try:
        sql = adapted_sql(source, sql)
        with sqlite3.connect(":memory:") as preview:
            source.backup(preview)
            count = install(preview, sql)
    finally:
        source.close()
    if not args.apply:
        print(f"Validated {count} views in memory.")
        return
    stamp = datetime.now().strftime("%Y%m%d-%H%M%S-%f")
    backup_path = path.with_name(path.name + ".before-access-views-" + stamp + ".bak")
    with backup_path.open("xb"):
        pass
    with sqlite3.connect(path.as_uri() + "?mode=rw", uri=True) as destination:
        with sqlite3.connect(backup_path) as backup:
            destination.backup(backup)
        count = install(destination, sql)
    print(f"Installed {count} views. Backup: {backup_path}")


if __name__ == "__main__":
    main()
