import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from access_parser import parse, read_text

name = sys.argv[1]
match = sys.argv[2] if len(sys.argv) > 2 else ''
root = parse(read_text(Path(r'C:\Users\erik_\AppData\Local\Temp\opencode\accdb\forms') / f'{name}.txt'))
for sec in root.children:
    if sec.type in ('FormHeader', 'Section', 'FormFooter'):
        for c in sec.children:
            if not match or match.lower() in str(c.props.get('Name', '')).lower() or match.lower() == c.type.lower():
                print('---', sec.type, c.type, repr(c.props.get('Name')))
                for k, v in sorted(c.props.items()):
                    if len(v) < 120:
                        print(f'   {k}={v!r}')
