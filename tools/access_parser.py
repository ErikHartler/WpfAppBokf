"""Parser for Microsoft Access SaveAsText form/report definitions.

The format is a simple tree of "Begin <Type>" ... "End" blocks with
"Key =Value" properties. Multi-line properties are themselves stored as
"Key = Begin ... End" blocks.
"""
from __future__ import annotations

import json
import re
import sys
from dataclasses import dataclass, field
from pathlib import Path

PROP_RE = re.compile(r"^(?P<key>[A-Za-z0-9_][A-Za-z0-9 _./&#-]*?)\s*=\s?(?P<value>.*)$")
BEGIN_RE = re.compile(r"^Begin(?:\s+(?P<type>[A-Za-z0-9_]+))?$")
END_RE = re.compile(r"^End$")


@dataclass
class Node:
    type: str
    props: dict[str, str] = field(default_factory=dict)
    children: list["Node"] = field(default_factory=list)
    blocks: dict[str, list[str]] = field(default_factory=dict)

    def get(self, key: str, default: str = "") -> str:
        return self.props.get(key, default)

    def child_of_type(self, type_: str) -> list["Node"]:
        return [c for c in self.children if c.type == type_]

    def walk(self):
        for c in self.children:
            yield c
            yield from c.walk()


def read_text(path) -> str:
    data = Path(path).read_bytes()
    if data.startswith(b"\xff\xfe"):
        return data.decode("utf-16-le", errors="replace")
    if data.startswith(b"\xfe\xff"):
        return data.decode("utf-16-be", errors="replace")
    if data.startswith(b"\xef\xbb\xbf"):
        return data.decode("utf-8-sig", errors="replace")
    return data.decode("cp1252", errors="replace")


def _clean_lines(text: str) -> list[str]:
    lines = text.replace("\r\n", "\n").replace("\r", "\n").split("\n")
    out = []
    for line in lines:
        # strip BOM / trailing whitespace but keep content
        out.append(line.lstrip("\ufeff").rstrip())
    return out


def _join_quoted_segments(text: str) -> str:
    """Concatenate the quoted segments of a multi-line Access string value."""
    parts: list[str] = []
    i = 0
    n = len(text)
    while i < n:
        if text[i] != '"':
            i += 1
            continue
        i += 1
        buf: list[str] = []
        while i < n:
            c = text[i]
            if c == "\\" and i + 1 < n and text[i + 1] in ('"', "\\"):
                # SaveAsText escapes embedded quotes (and backslashes) with \
                buf.append(text[i + 1])
                i += 2
                continue
            if c == '"':
                if i + 1 < n and text[i + 1] == '"':
                    buf.append('"')
                    i += 2
                    continue
                i += 1
                break
            buf.append(c)
            i += 1
        parts.append("".join(buf))
    return "".join(parts)


def parse(text: str) -> Node:
    lines = _clean_lines(text)
    pos = 0
    n = len(lines)

    def parse_node(type_: str) -> Node:
        nonlocal pos
        node = Node(type_)
        while pos < n:
            raw = lines[pos]
            line = raw.strip()
            if not line:
                pos += 1
                continue
            if END_RE.match(line):
                pos += 1
                return node
            m = BEGIN_RE.match(line)
            if m:
                pos += 1
                child_type = m.group("type")
                if child_type is None:
                    # anonymous container of controls
                    node.children.extend(parse_container())
                else:
                    node.children.append(parse_node(child_type))
                continue
            pm = PROP_RE.match(line)
            if not pm:
                # Unknown line - remember it so we can inspect problematic forms
                node.props.setdefault("__unknown__", "")
                node.props["__unknown__"] += line + "\n"
                pos += 1
                continue
            key = pm.group("key").strip()
            value = pm.group("value")
            if value == "Begin":
                # nested block value
                pos += 1
                block = []
                depth = 1
                while pos < n and depth > 0:
                    l2 = lines[pos].strip()
                    if l2 == "Begin" or l2.startswith("Begin "):
                        depth += 1
                    elif l2 == "End":
                        depth -= 1
                        if depth == 0:
                            pos += 1
                            break
                    if depth > 0:
                        block.append(l2)
                    pos += 1
                node.blocks[key] = block
                continue
            if value.startswith('"'):
                # A (long) string is stored as one or more quoted segments on
                # consecutive lines, e.g.
                #     RowSource ="SELECT ... "
                #         "FROM ..."
                segments = [value]
                while pos + 1 < n:
                    nxt = lines[pos + 1].strip()
                    if not nxt.startswith('"'):
                        break
                    pos += 1
                    segments.append(nxt)
                value = _join_quoted_segments("\n".join(segments))
            node.props[key] = value
            pos += 1
        return node

    def parse_container() -> list[Node]:
        nonlocal pos
        result: list[Node] = []
        while pos < n:
            line = lines[pos].strip()
            if not line:
                pos += 1
                continue
            if END_RE.match(line):
                pos += 1
                return result
            m = BEGIN_RE.match(line)
            if m:
                pos += 1
                t = m.group("type")
                if t is None:
                    result.extend(parse_container())
                else:
                    result.append(parse_node(t))
                continue
            # property inside a plain container (unexpected) - skip
            pos += 1
        return result

    # find the root Begin Form/Report
    while pos < n and not BEGIN_RE.match(lines[pos].strip()):
        pos += 1
    if pos >= n:
        raise ValueError("No Begin block found")
    m = BEGIN_RE.match(lines[pos].strip())
    pos += 1
    root = parse_node(m.group("type") or "Root")
    return root


def to_dict(node: Node) -> dict:
    return {
        "type": node.type,
        "props": node.props,
        "blocks": node.blocks,
        "children": [to_dict(c) for c in node.children],
    }


if __name__ == "__main__":
    src = Path(sys.argv[1])
    root = parse(src.read_text(encoding="utf-8", errors="replace"))
    print(json.dumps(to_dict(root), indent=1, ensure_ascii=False))
