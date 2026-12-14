"""Generate form models (JSON) for the WPF application from Access SaveAsText exports.

The WPF application builds the forms at runtime from these models; the same
model also drives the generated data grids. Keeping the layout in data (rather
than generated XAML) makes it easy to regenerate everything when a form changes.
"""
from __future__ import annotations

import json
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from access_parser import Node, parse, read_text

ACC_DIR = Path(r"C:\Users\erik_\AppData\Local\Temp\opencode\accdb")
SRC = ACC_DIR / "forms"
OUT = Path(__file__).resolve().parent.parent / "WpfAppBokf" / "Views" / "forms"

# Default sizes in twips for controls that do not set Width/Height explicitly.
DEFAULT_SIZE = {
    "TextBox": (1701, 255),
    "ComboBox": (1701, 255),
    "ListBox": (1701, 1417),
    "Label": (1440, 240),
    "CommandButton": (1701, 283),
    "ToggleButton": (1701, 283),
    "CheckBox": (255, 240),
    "OptionGroup": (1701, 1701),
    "Subform": (1701, 1701),
    "Rectangle": (1701, 850),
    "Line": (1701, 0),
    "Image": (1701, 1701),
    "OptionButton": (255, 240),
    "BoundObjectFrame": (1701, 2835),
    "UnboundObjectFrame": (1701, 2835),
    "Tab": (3402, 2400),
}

KEEP = {
    "Caption", "ControlSource", "RowSource", "RowSourceType", "BoundColumn",
    "ColumnCount", "ColumnWidths", "SourceObject", "LinkMasterFields",
    "LinkChildFields", "Visible", "Enabled", "Locked", "Format", "InputMask",
    "OnClick", "OnDblClick", "AfterUpdate", "BeforeUpdate", "OnEnter", "OnExit",
    "OnChange", "ControlTipText", "StatusBarText", "FontSize", "FontBold",
    "FontWeight", "ForeColor", "BackColor", "BackStyle", "BorderStyle",
    "TextAlign", "DefaultValue", "OptionValue", "BorderColor", "SpecialEffect",
    "ColumnHeads", "ListWidth", "DecimalPlaces",
}


def num(value: str | None, default: int = 0) -> int:
    if value is None or value == "":
        return default
    try:
        return int(float(value))
    except ValueError:
        return default


def flag(value: str | None, default: bool) -> bool:
    """Access booleans: -1/True = on, 0/False = off, NotDefault = inverse of default."""
    if value is None or value == "":
        return default
    if value == "NotDefault":
        return not default
    return value.lower() in ("-1", "true", "yes")


def control(node: Node, section: str) -> dict | None:
    props = node.props
    name = props.get("Name", "")
    if not name:
        return None
    typ = node.type
    w_def, h_def = DEFAULT_SIZE.get(typ, (1440, 240))

    item = {
        "type": typ,
        "name": name,
        "section": section,
        "left": num(props.get("Left")),
        "top": num(props.get("Top")),
        "width": num(props.get("Width"), w_def),
        "height": num(props.get("Height"), h_def),
    }
    for key in KEEP:
        if key in props:
            item[key[0].lower() + key[1:]] = props[key]

    # Normalise the most important properties to JSON booleans.
    item["visible"] = flag(props.get("Visible"), True)
    item["enabled"] = flag(props.get("Enabled"), True)
    item["locked"] = flag(props.get("Locked"), False)
    item["bold"] = num(props.get("FontWeight"), 400) >= 600 or flag(props.get("FontBold"), False)
    item["fontSize"] = num(props.get("FontSize"), 0)
    item["textAlign"] = num(props.get("TextAlign"), 0)
    item["boundColumn"] = num(props.get("BoundColumn"), 1)
    item["columnCount"] = num(props.get("ColumnCount"), 0)
    item["backStyle"] = num(props.get("BackStyle"), 1)
    item["borderStyle"] = num(props.get("BorderStyle"), 1)

    # Clean up properties we do not want to keep as strings.
    for key in ("Visible", "Enabled", "Locked", "FontBold", "FontWeight", "FontSize",
                "TextAlign", "BoundColumn", "ColumnCount", "BackStyle", "BorderStyle"):
        item.pop(key, None)

    return item


def section_controls(section: Node, section_name: str) -> list[dict]:
    controls: list[dict] = []
    for node in section.children:
        if not node.props.get("Name"):
            continue
        if node.type == "Label":
            built = control(node, section_name)
            if built:
                controls.append(built)
            continue
        built = control(node, section_name)
        if not built:
            continue
        controls.append(built)
        # Attached labels are stored as children of their control.
        for child in node.children:
            if child.type == "Label" and child.props.get("Name"):
                label = control(child, section_name)
                if label:
                    controls.append(label)
            elif child.type == "OptionButton" and child.props.get("Name"):
                option = control(child, section_name)
                if option:
                    controls.append(option)
    return controls


def build(root: Node) -> dict:
    props = root.props
    sections = {s.type: s for s in root.children if s.type in ("FormHeader", "Section", "FormFooter")}

    def height(name: str) -> int:
        s = sections.get(name)
        return num(s.props.get("Height")) if s else 0

    model = {
        "name": root.props.get("Name") or root.props.get("EventProcPrefix") or "Form",
        "caption": props.get("Caption", ""),
        "recordSource": props.get("RecordSource", "").strip(),
        "filter": props.get("Filter", ""),
        "orderBy": props.get("OrderBy", ""),
        # SaveAsText omits DefaultView when it is 1 (Continuous), so a missing
        # value means continuous, while 0 (Single) and 2 (Datasheet) are written.
        "defaultView": num(props.get("DefaultView"), 1),
        "width": num(props.get("Width"), 6000),
        "height": height("FormHeader") + height("Section") + height("FormFooter"),
        "headerHeight": height("FormHeader"),
        "detailHeight": height("Section"),
        "footerHeight": height("FormFooter"),
        "navigationButtons": flag(props.get("NavigationButtons"), True),
        "recordSelectors": flag(props.get("RecordSelectors"), True),
        "allowAdditions": flag(props.get("AllowAdditions"), True),
        "allowEdits": flag(props.get("AllowEdits"), True),
        "allowDeletions": flag(props.get("AllowDeletions"), True),
        "autoCenter": flag(props.get("AutoCenter"), False),
        "borderStyle": num(props.get("BorderStyle"), 2),
        "dataEntry": flag(props.get("DataEntry"), False),
        "header": section_controls(sections["FormHeader"], "header") if "FormHeader" in sections else [],
        "detail": section_controls(sections["Section"], "detail") if "Section" in sections else [],
        "footer": section_controls(sections["FormFooter"], "footer") if "FormFooter" in sections else [],
    }
    # The root node name is not stored as a property; take it from the export file.
    return model


def main() -> None:
    OUT.mkdir(parents=True, exist_ok=True)
    count = 0
    for path in sorted(SRC.glob("*.txt")):
        name = path.stem
        root = parse(read_text(path))
        model = build(root)
        model["name"] = name
        out = OUT / f"{name}.json"
        out.write_text(json.dumps(model, ensure_ascii=False, indent=1), encoding="utf-8")
        count += 1
        n_details = len(model["detail"])
        print(f"{name:35} view={model['defaultView']} header={len(model['header']):2} "
              f"detail={n_details:2} footer={len(model['footer']):2} "
              f"size={model['width']}x{model['height']}")
    print(f"\n{count} forms -> {OUT}")


if __name__ == "__main__":
    main()
