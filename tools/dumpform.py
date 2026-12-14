"""Dump the parsed structure of an exported Access form."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from access_parser import parse, read_text

FORMS = Path(r"C:\Users\erik_\AppData\Local\Temp\opencode\accdb\forms")

KEYS = [
    "Caption", "RecordSource", "OrderBy", "Filter", "DefaultView",
    "NavigationButtons", "RecordSelectors", "AutoCenter", "Width", "Height",
    "AllowAdditions", "AllowEdits", "AllowDeletions", "RecordLocks",
    "ScrollBars", "BorderStyle", "HasModule", "OnLoad", "OnOpen", "OnClose",
    "OnClick", "OnCurrent", "OnBeforeInsert", "OnAfterInsert", "OnDelete",
    "OnDirty", "OnActivate", "DataEntry", "FastLaserPrinting",
]


def dump(name: str) -> None:
    path = FORMS / f"{name}.txt"
    root = parse(read_text(path))
    print(f"=== {name} ({root.type}) ===")
    for k in KEYS:
        if k in root.props:
            print(f"{k} = {root.props[k]!r}")
    for k, v in root.props.items():
        if k not in KEYS and k not in ("Checksum", "Format", "PrtDevMode", "PrtDevNames",
                                       "PrtDevModeW", "PrtDevNamesW", "NameMap", "GUID",
                                       "GridX", "GridY", "__unknown__"):
            if len(v) < 200:
                print(f"{k} = {v!r}")
    print("--- controls ---")
    for child in root.children:
        print(f"[{child.type}] {child.props.get('Name','')} " +
              " ".join(f"{k}={v!r}" for k, v in child.props.items()
                       if k in ("ControlSource", "RowSource", "RowSourceType", "BoundColumn",
                                "ColumnCount", "ColumnWidths", "SourceObject", "LinkMasterFields",
                                "LinkChildFields", "Visible", "Enabled", "TabIndex", "Default",
                                "OnClick", "Caption", "Format", "InputMask", "AfterUpdate",
                                "BeforeUpdate", "OnEnter", "OnExit", "OnDblClick", "OnChange",
                                "StatusBarText", "ControlTipText", "Locked")))
        for sub in child.children:
            print(f"   [{sub.type}] {sub.props.get('Name','')} " +
                  " ".join(f"{k}={v!r}" for k, v in sub.props.items()
                           if k in ("ControlSource", "RowSource", "RowSourceType", "BoundColumn",
                                    "SourceObject", "LinkMasterFields", "LinkChildFields",
                                    "Visible", "Enabled", "OnClick", "Caption", "Format",
                                    "OptionValue", "AfterUpdate", "BeforeUpdate")))


if __name__ == "__main__":
    dump(sys.argv[1] if len(sys.argv) > 1 else "frm_Konto")
