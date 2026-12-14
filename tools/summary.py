import glob, os, sys
from access_parser import parse, read_text

sys.stdout.reconfigure(encoding="utf-8")
base = r"C:\Users\erik_\AppData\Local\Temp\opencode\accdb\forms"
for path in sorted(glob.glob(os.path.join(base, "*.txt"))):
    name = os.path.splitext(os.path.basename(path))[0]
    root = parse(read_text(path))
    p = root.props
    dv = {"0": "single", "1": "datasheet", "2": "continuous"}.get(p.get("DefaultView", "0"), p.get("DefaultView"))
    print(f"== {name} | view={dv} | w={p.get('Width')} inH={p.get('InsideHeight')} | nav={p.get('NavigationButtons','-')} recsel={p.get('RecordSelectors','-')}")
    print(f"   RS: {p.get('RecordSource','')[:200]}")
    print(f"   ORD: {p.get('OrderBy','')[:80]}")
    for sec in root.children:
        print(f"   [{sec.type}] h={sec.get('Height')}")
        for c in sec.children:
            extra = ""
            if c.type == "Subform":
                extra = f" src={c.get('SourceObject')} link={c.get('LinkMasterFields')}/{c.get('LinkChildFields')}"
            elif c.type == "ComboBox":
                extra = f" rowsrc={c.get('RowSource','')[:70]} bound={c.get('BoundColumn')} cols={c.get('ColumnCount')}"
            elif c.type in ("TextBox",):
                cs = c.get("ControlSource", "")
                if cs.startswith("="):
                    extra = f" expr={cs[:60]}"
            print(f"      {c.type:12s} {c.get('Name','')!r:28s} L={c.get('Left')} T={c.get('Top')} W={c.get('Width')} H={c.get('Height')} cs={c.get('ControlSource','')[:40]!r}{extra}")
