import sys
from pathlib import Path
from collections import Counter

sys.path.insert(0, str(Path(__file__).parent))
from access_parser import parse, read_text

FORMS = Path(r'C:\Users\erik_\AppData\Local\Temp\opencode\accdb\forms')
keys = Counter()
for p in sorted(FORMS.glob('*.txt')):
    root = parse(read_text(p))
    for sec in root.children:
        if sec.type not in ('FormHeader', 'Section', 'FormFooter'):
            continue
        for c in sec.children:
            for x in [c] + c.children:
                if x.type in ('ComboBox', 'ListBox'):
                    for k, v in x.props.items():
                        if k.startswith(('Row', 'Column', 'Bound', 'List', 'Limit')):
                            keys[k] += 1
                    print(p.stem, x.type, x.props.get('Name'), '|', {k: v[:80] for k, v in x.props.items() if k.startswith(('Row', 'Column', 'Bound', 'List', 'Limit'))})
print(keys)
