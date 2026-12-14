import sys
from access_parser import parse, read_text

path = sys.argv[1]
root = parse(read_text(path))
print("FORM", root.props.get("Caption"), "width", root.props.get("Width"), "border", root.props.get("BorderStyle"), "recordsel", root.props.get("RecordSelectors"), "nav", root.props.get("NavigationButtons"))

def show(n, depth=0):
    skip = {"GUID", "LayoutCachedLeft", "LayoutCachedTop", "LayoutCachedWidth", "LayoutCachedHeight"}
    props = {k: v for k, v in n.props.items() if k not in skip and v not in ("", "0")}
    print("  " * depth + n.type, props)
    for c in n.children:
        show(c, depth + 1)

for sec in root.children:
    if sec.type in ("FormHeader", "Section", "FormFooter"):
        show(sec)
