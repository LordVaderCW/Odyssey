# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
"""Exercise Game staging with MSBuild and disposable source/output fixtures."""
from pathlib import Path
import os
import subprocess
import tempfile
import unittest
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[2]


class GameBuildTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        locator = Path(os.environ["ProgramFiles(x86)"]) / "Microsoft Visual Studio/Installer/vswhere.exe"
        cls.msbuild = subprocess.check_output([
            str(locator), "-latest", "-products", "*", "-version", "[17.0,18.0)",
            "-requires", "Microsoft.Component.MSBuild", "-find", "MSBuild/Current/Bin/MSBuild.exe"
        ], text=True).strip().splitlines()[0]

    def test_additive_copy_refresh_and_clean(self):
        with tempfile.TemporaryDirectory(prefix="OdysseyGameBuild-") as temporary:
            root = Path(temporary)
            source = root / "source with spaces" / "Game"
            output = root / "output with spaces"
            mod = source / "K2/MOD/Test Author/Test Mod"
            mod.mkdir(parents=True)
            (mod / "module.mod").write_bytes(b"source version 1")
            (mod / "mod.xml").write_text("<test/>", encoding="utf-8")
            project = ET.Element("Project")
            properties = ET.SubElement(project, "PropertyGroup")
            ET.SubElement(properties, "TargetDir").text = str(output) + os.sep
            ET.SubElement(project, "Import", Project=str(ROOT / "Directory.Build.targets"))
            ET.SubElement(project, "Target", Name="Build")
            clean = ET.SubElement(project, "Target", Name="Clean")
            ET.SubElement(clean, "Delete", Files="@(FileWrites)")
            ET.SubElement(project, "Target", Name="Rebuild", DependsOnTargets="Clean;Build")
            project_path = root / "Fixture.proj"
            ET.ElementTree(project).write(project_path, encoding="utf-8", xml_declaration=True)

            def build(target="Build", *options):
                result = subprocess.run([
                    self.msbuild, str(project_path), "-nologo", "-verbosity:minimal", "-target:" + target,
                    # Deliberately no trailing slash: this must work as a command-line global property.
                    "-property:OdysseyGameSourceDirectory=" + str(source), *options
                ], capture_output=True, text=True)
                self.assertEqual(result.returncode, 0, result.stdout + result.stderr)

            build()
            destination = output / "Game/K2/MOD/Test Author/Test Mod"
            self.assertTrue((output / "Game/K1").is_dir())
            self.assertEqual((destination / "module.mod").read_bytes(), b"source version 1")
            self.assertEqual((destination / "mod.xml").read_text(), "<test/>")

            # Both an edit to a copied file and an output-only authored file must survive rebuilding.
            (destination / "module.mod").write_bytes(b"authored in SDK output")
            (destination / "new-asset.uti").write_bytes(b"output-only asset")
            (mod / "module.mod").write_bytes(b"updated source version 2")
            (mod / "new-source.txt").write_text("new source", encoding="utf-8")
            build("Rebuild")
            self.assertEqual((destination / "module.mod").read_bytes(), b"authored in SDK output")
            self.assertEqual((destination / "new-asset.uti").read_bytes(), b"output-only asset")
            self.assertEqual((destination / "new-source.txt").read_text(), "new source")

            build("Build", "-property:OdysseyOverwriteGameFiles=true")
            self.assertEqual((destination / "module.mod").read_bytes(), b"updated source version 2")
            self.assertTrue((destination / "new-asset.uti").exists())
            (mod / "disabled.txt").write_text("skip", encoding="utf-8")
            build("Build", "-property:OdysseyCopyGameContent=false")
            self.assertFalse((destination / "disabled.txt").exists())
            self.assertEqual((mod / "module.mod").read_bytes(), b"updated source version 2")

            # A checkout with no local user content still receives both game directories.
            empty_output = root / "empty output"
            build("Build", "-property:OdysseyGameSourceDirectory=" + str(root / "absent Game"),
                  "-property:TargetDir=" + str(empty_output) + os.sep)
            self.assertTrue((empty_output / "Game/K1").is_dir())
            self.assertTrue((empty_output / "Game/K2").is_dir())


if __name__ == "__main__":
    unittest.main(verbosity=2)
