import sys, re
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from access_parser import parse, read_text

FORMS = Path(r'C:\Users\erik_\AppData\Local\Temp\opencode\accdb\forms')
froms = {}
for p in sorted(FORMS.glob('*.txt')):
    root = parse(read_text(p))
    for sec in root.children:
        for c in [root] + sec.children:
            for key in ('RecordSource', 'RowSource'):
                v = c.props.get(key, '')
                if not v:
                    continue
                for m in re.finditer(r'\bFROM\s+\[?([A-Za-z0-9_äöåÄÖÅ]+)\]?', v, re.I):
                    froms.setdefault(m.group(1), set()).add(p.stem + ':' + key)
for k in sorted(froms):
    print(k, '->', ', '.join(sorted(froms[k]))[:100])
