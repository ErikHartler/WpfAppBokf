import sqlite3, sys
c = sqlite3.connect(sys.argv[1] if len(sys.argv) > 1 else r'C:\temp\WpfAppBokf\WpfAppBokf\WpfAppBokf\AdminDBProd.db')
for t, n, sql in c.execute("select type,name,sql from sqlite_master where type in ('table','view') order by type,name"):
    cols = [r[1] for r in c.execute(f'PRAGMA table_info("{n}")')]
    cnt = c.execute(f'select count(*) from "{n}"').fetchone()[0] if t == 'table' else '-'
    print(f"{t:5} {n:35} rows={cnt} cols={len(cols)}")
    print("      " + ", ".join(cols))
