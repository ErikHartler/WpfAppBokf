import sys
from pathlib import Path
from collections import Counter

sys.path.insert(0, str(Path(__file__).parent))
from access_parser import parse, read_text

FORMS = Path(r'C:\Users\erik_\AppData\Local\Temp\opencode\accdb\forms')
cnt = Counter()
odd = []
for p in sorted(FORMS.glob('*.txt')):
    root = parse(read_text(p))
    for sec in root.children:
        if sec.type not in ('FormHeader', 'Section', 'FormFooter'):
            continue
        for c in sec.children:
            for x in [c] + c.children:
                f = x.props.get('ControlSource', '')
                if not f:
                    continue
                cnt[x.type] += 1
                if f.startswith('=') or ' ' in f.strip() and not any(t in x.type for t in ('OptionGroup',)):
                    odd.append((p.stem, x.type, x.props.get('Name'), f))
print(cnt)
for o in odd[:80]:
    print(o)
print('total odd', len(odd))
