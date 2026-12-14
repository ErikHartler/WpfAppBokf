import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from access_parser import parse, read_text

name = sys.argv[1]
want = sys.argv[2]
root = parse(read_text(Path(r'C:\Users\erik_\AppData\Local\Temp\opencode\accdb\forms') / f'{name}.txt'))
for c in root.children:
    if c.type == want:
        print(c.type, 'children=', len(c.children))
        for k, v in c.props.items():
            print(f'  {k}={v!r}')
        break
