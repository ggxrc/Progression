#!/usr/bin/env python3
"""Validate the en-US and pt-BR HJSON localization files (standard library only).

Usage: python3 scripts/check_localization.py [--self-test]

Exits 1 on a missing, empty or malformed file, a duplicate key, a root-level
'Mods' wrapper, a key present in only one language, or a standalone 'XP' token
(the project term is 'EXP').
"""
import re
import sys
import tempfile
from pathlib import Path

LOCALIZATION_DIR = Path(__file__).resolve().parent.parent / "Localization"
EN_US = "en-US_Mods.Progression.hjson"
PT_BR = "pt-BR_Mods.Progression.hjson"

FORBIDDEN_TERM = re.compile(r"\bXP\b")
LITERAL = re.compile(r"-?(?:0|[1-9]\d*)(?:\.\d+)?(?:[eE][+-]?\d+)?|true|false|null")
LITERAL_END = re.compile(r"[,}\]#]|//|/\*")
KEY_END = "{}[],:"
ESCAPES = {'"': '"', "'": "'", "\\": "\\", "/": "/", "b": "\b", "f": "\f", "n": "\n", "r": "\r", "t": "\t"}


class LocalizationError(Exception):
    pass


class Parser:
    """Parses the HJSON subset used by tModLoader into {dotted.key: value}."""

    def __init__(self, text, name):
        self.text = text
        self.name = name
        self.pos = 0
        self.leaves = {}

    def fail(self, message, pos=None):
        line = self.text.count("\n", 0, self.pos if pos is None else pos) + 1
        raise LocalizationError(f"{self.name}:{line}: {message}")

    def at(self, token):
        return self.text.startswith(token, self.pos)

    def line_end(self):
        end = self.text.find("\n", self.pos)
        return len(self.text) if end < 0 else end

    def skip(self):
        """Skips whitespace and comments."""
        while self.pos < len(self.text):
            if self.text[self.pos].isspace():
                self.pos += 1
            elif self.at("#") or self.at("//"):
                self.pos = self.line_end()
            elif self.at("/*"):
                end = self.text.find("*/", self.pos + 2)
                if end < 0:
                    self.fail("unterminated /* block comment")
                self.pos = end + 2
            else:
                return

    def parse(self):
        self.skip()
        if self.pos >= len(self.text):
            self.fail("file is empty")
        braced = self.at("{")  # the root braces are optional in HJSON
        if braced:
            self.pos += 1
        self.members("", braced, root=True)
        self.skip()
        if self.pos < len(self.text):
            self.fail("unbalanced braces: content after the root object was closed")
        if not self.leaves:
            self.fail("file is empty: it defines no localization keys")
        return self.leaves

    def members(self, prefix, braced, root=False):
        opened = self.pos
        seen = set()
        while True:
            self.skip()
            if self.pos >= len(self.text):
                if braced:
                    self.fail("unbalanced braces: '{' is never closed", opened)
                return
            if self.at("}"):
                if not braced:
                    self.fail("unbalanced braces: unexpected '}'")
                self.pos += 1
                return

            start = self.pos
            key = self.key()
            if key in seen:
                self.fail(f"duplicate key '{key}' in the same object", start)
            seen.add(key)
            if root and key.split(".")[0] == "Mods":
                self.fail("root-level 'Mods' wrapper: the file name already scopes keys under Mods.Progression", start)
            if FORBIDDEN_TERM.search(key):
                self.fail(f"standalone 'XP' in key '{key}': use 'EXP'", start)

            self.skip()
            if not self.at(":"):
                self.fail(f"expected ':' after key '{key}'")
            self.pos += 1
            self.skip()

            # tModLoader uses '$parentVal' to give an object's own key a value.
            path = prefix if key == "$parentVal" else f"{prefix}.{key}".lstrip(".")
            if self.at("{"):
                self.pos += 1
                self.members(path, braced=True)
            else:
                value_start = self.pos
                value = self.value()
                if FORBIDDEN_TERM.search(value):
                    self.fail(f"standalone 'XP' in the value of '{path}': use 'EXP'", value_start)
                if path in self.leaves:
                    self.fail(f"duplicate key '{path}' (dotted and nested forms collide)", start)
                self.leaves[path] = value

            self.skip()
            if self.at(","):
                self.pos += 1

    def key(self):
        if self.at('"') or self.at("'"):
            return self.quoted()
        start = self.pos
        while self.pos < len(self.text) and not self.text[self.pos].isspace() and self.text[self.pos] not in KEY_END:
            self.pos += 1
        if start == self.pos:
            self.fail(f"expected a key, found '{self.text[self.pos]}'")
        return self.text[start:self.pos]

    def value(self):
        if self.pos >= len(self.text):
            self.fail("missing value")
        if self.at("'''"):
            return self.multiline()
        if self.at('"') or self.at("'"):
            return self.quoted()
        first = self.text[self.pos]
        if first == "[":
            self.fail("arrays are not supported in localization files; quote the value if it is text")
        if first in "}],:":
            self.fail(f"missing value, or an unquoted string starting with '{first}'")
        return self.quoteless()

    def quoteless(self):
        """An unquoted string runs to the end of the line; a number, boolean or null ends earlier."""
        end = self.line_end()
        line = self.text[self.pos:end]
        stop = LITERAL_END.search(line)
        if stop:
            head = line[:stop.start()].strip()
            if LITERAL.fullmatch(head):
                self.pos += stop.start()
                return head
        self.pos = end
        return line.rstrip()

    def quoted(self):
        start = self.pos
        quote = self.text[start]
        self.pos += 1
        out = []
        while self.pos < len(self.text) and self.text[self.pos] != "\n":
            char = self.text[self.pos]
            if char == quote:
                self.pos += 1
                return "".join(out)
            if char != "\\":
                out.append(char)
                self.pos += 1
                continue
            escape = self.text[self.pos + 1:self.pos + 2]
            digits = self.text[self.pos + 2:self.pos + 6]
            if escape == "u" and re.fullmatch(r"[0-9a-fA-F]{4}", digits):
                out.append(chr(int(digits, 16)))
                self.pos += 6
            elif escape in ESCAPES:
                out.append(ESCAPES[escape])
                self.pos += 2
            else:
                self.fail(f"invalid escape '\\{escape}'")
        self.fail("unterminated string", start)

    def multiline(self):
        start = self.pos
        indent = start - (self.text.rfind("\n", 0, start) + 1)
        end = self.text.find("'''", start + 3)
        if end < 0:
            self.fail("unterminated ''' multiline string")
        self.pos = end + 3
        lines = self.text[start + 3:end].split("\n")
        if not lines[0].strip():
            lines = lines[1:]
        if lines and not lines[-1].strip():
            lines = lines[:-1]
        return "\n".join(line[min(indent, len(line) - len(line.lstrip())):] for line in lines)


def load(folder, name):
    try:
        text = (folder / name).read_text(encoding="utf-8-sig")
    except FileNotFoundError:
        raise LocalizationError(f"{name}: file is missing") from None
    except (OSError, UnicodeDecodeError) as error:
        raise LocalizationError(f"{name}: cannot read as UTF-8: {error}") from None
    return Parser(text, name).parse()


def validate(folder):
    """Returns the number of keys, or raises LocalizationError."""
    english = set(load(folder, EN_US))
    portuguese = set(load(folder, PT_BR))
    diff = [f"  missing in pt-BR: {key}" for key in sorted(english - portuguese)]
    diff += [f"  missing in en-US: {key}" for key in sorted(portuguese - english)]
    if diff:
        raise LocalizationError("\n".join(["key parity mismatch between en-US and pt-BR:", *diff]))
    return len(english)


VALID_EN = """// line comment
# hash comment
/* block
   comment */
Configs: {
    ServerConfig: {
        DisplayName: Server Settings
        "Quoted Key": "escaped \\"text\\" \\u00e9", Number: 5, Flag: true
        Tooltip:
            '''
            EXP gain // not a comment
            { not a brace
            '''
    }
}
Commands.Prog.Usage: /prog <help|status> [args] # part of the value
"""

VALID_PT = """{
    Commands: { Prog: {
        Usage: /prog <help|status> [args]
    } }
    Configs: {
        ServerConfig: {
            DisplayName: Configurações do Servidor
            "Quoted Key": 'aspas simples'
            Number: 5
            Flag: false
            Tooltip: Ganho de EXP
        }
    }
}
"""

# (case name, en-US content, pt-BR content, expected error text); None means "do not create the file".
INVALID_CASES = [
    ("duplicate key", "A: {\n  B: 1\n  B: 2\n}\n", "A: { B: 1\n}\n", "duplicate key 'B'"),
    ("dotted duplicate", "A.B: x\nA: {\n  B: y\n}\n", "A.B: x\n", "duplicate key 'A.B'"),
    ("root Mods wrapper", "Mods: {\n  Progression: {\n    A: b\n  }\n}\n", "A: b\n", "root-level 'Mods'"),
    ("missing key", "A: a\nB: b\n", "A: a\n", "missing in pt-BR: B"),
    ("extra key", "A: a\n", "A: a\nB: b\n", "missing in en-US: B"),
    ("standalone XP in value", "A: Gain XP now\n", "A: Ganhe EXP\n", "standalone 'XP'"),
    ("standalone XP in key", "XP: a\n", "XP: a\n", "standalone 'XP'"),
    ("unclosed brace", "A: {\n  B: c\n", "A: { B: c\n}\n", "unbalanced braces"),
    ("stray brace", "A: b\n}\n", "A: b\n", "unbalanced braces"),
    ("unterminated string", 'A: "b\n', "A: b\n", "unterminated string"),
    ("empty file", "", "A: b\n", "file is empty"),
    ("missing file", "A: b\n", None, "file is missing"),
]


def run_fixture(english, portuguese):
    with tempfile.TemporaryDirectory() as temp:
        folder = Path(temp)
        for name, content in ((EN_US, english), (PT_BR, portuguese)):
            if content is not None:
                (folder / name).write_text(content, encoding="utf-8")
        return validate(folder)


def self_test():
    failures = []
    try:
        count = run_fixture(VALID_EN, VALID_PT)
        if count != 6:
            failures.append(f"valid pair: expected 6 keys, got {count}")
    except LocalizationError as error:
        failures.append(f"valid pair: rejected: {error}")

    for case, english, portuguese, expected in INVALID_CASES:
        try:
            run_fixture(english, portuguese)
            failures.append(f"{case}: accepted, expected '{expected}'")
        except LocalizationError as error:
            if expected not in str(error):
                failures.append(f"{case}: expected '{expected}', got '{error}'")

    for failure in failures:
        print(f"SELF-TEST FAILED: {failure}", file=sys.stderr)
    if failures:
        return 1
    print(f"OK: self-test passed (1 valid pair, {len(INVALID_CASES)} rejected fixtures)")
    return 0


def main(argv):
    if argv == ["--self-test"]:
        return self_test()
    if argv:
        print("usage: check_localization.py [--self-test]", file=sys.stderr)
        return 2
    try:
        count = validate(LOCALIZATION_DIR)
    except LocalizationError as error:
        print(f"ERROR: {error}", file=sys.stderr)
        return 1
    print(f"OK: {count} keys in parity across en-US and pt-BR")
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
