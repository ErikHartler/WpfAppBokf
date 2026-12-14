import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from access_parser import parse, read_text

name = sys.argv[1]
root = parse(read_text(Path(r'C:\Users\erik_\AppData\Local\Temp\opencode\accdb\forms') / f'{name}.txt'))
for c in root.children:
    print(f'{c.type:15} children={len(c.children):3} name={c.props.get("Name")!r} h={c.props.get("Height")}')
    for ch in c.children:
        if ch.children:
            print(f'   {ch.type} {ch.props.get("Name")!r} children={len(ch.children)}')
