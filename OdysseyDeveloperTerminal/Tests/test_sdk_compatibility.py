# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
# Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
"""Source/project invariants; run separately from builds and terminal selftest."""
from pathlib import Path
import re
import unittest
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[2]
XML = {"m": "http://schemas.microsoft.com/developer/msbuild/2003"}


class SdkCompatibilityTests(unittest.TestCase):
    def projects(self):
        for name in ("Odyssey", "OdysseyDeveloperTerminal"):
            yield ROOT / name, ET.parse(ROOT / name / (name + ".csproj"))

    def test_language_and_framework(self):
        for directory, project in self.projects():
            with self.subTest(project=directory.name):
                self.assertEqual([e.text for e in project.findall(".//m:LangVersion", XML)], ["4"])
                self.assertEqual([e.text for e in project.findall(".//m:TargetFrameworkVersion", XML)], ["v4.8"])

    def test_compiled_namespaces_match_folders(self):
        for directory, project in self.projects():
            for item in project.findall(".//m:Compile", XML):
                relative = Path(item.attrib["Include"].replace("\\", "/"))
                with self.subTest(file=str(relative), project=directory.name):
                    source = (directory / relative).read_text(encoding="utf-8-sig")
                    source = re.sub(r"(?m)^\s*//.*$", "", source)
                    namespaces = re.findall(r"^\s*namespace\s+([\w.]+)", source, re.M)
                    expected = ".".join((directory.name,) + relative.parts[:-1])
                    if namespaces:
                        self.assertEqual(namespaces, [expected])
                    else:
                        # Assembly attributes and comment-only historical examples declare no types.
                        self.assertNotRegex(source, r"\b(class|struct|enum|interface|delegate)\s+\w+")

    def test_all_sdk_sources_are_compiled_and_editors_are_grouped(self):
        directory, project = next(self.projects())
        compiled = {item.attrib["Include"].replace("\\", "/")
                    for item in project.findall(".//m:Compile", XML)}
        for folder in ("Classes", "Examples", "Templates", "Properties"):
            for path in (directory / folder).rglob("*.cs"):
                relative = path.relative_to(directory)
                with self.subTest(file=str(relative)):
                    self.assertIn(relative.as_posix(), compiled)
                    if folder == "Classes" and re.search(r"\bclass\s+\w*Editor\w*\b", path.read_text(encoding="utf-8-sig")):
                        self.assertEqual(relative.parts[:3], ("Classes", "Systems", "Editor"))

    def test_no_windows_forms_dependency(self):
        for directory, project in self.projects():
            references = [item.attrib["Include"].split(",")[0]
                          for item in project.findall(".//m:Reference", XML)]
            self.assertNotIn("System.Windows.Forms", references)
            for item in project.findall(".//m:Compile", XML):
                path = directory / item.attrib["Include"].replace("\\", "/")
                with self.subTest(file=str(path)):
                    self.assertNotRegex(path.read_text(encoding="utf-8-sig"),
                                        r"(?m)^\s*using\s+(?:\w+\s*=\s*)?(?:global::)?System\.Windows\.Forms\b")


if __name__ == "__main__":
    unittest.main(verbosity=2)
