# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
"""Startup palette integration tests using an isolated executable directory."""
from pathlib import Path
import ctypes
from ctypes import wintypes
import shutil
import subprocess
import sys
import tempfile
import time
import unittest

EXE = Path(sys.argv[1] if len(sys.argv) > 1 else Path(__file__).resolve().parents[2] / "Build/x64/Debug/OdysseyDeveloperTerminal.exe").resolve()
sys.argv = sys.argv[:1]
PROBE = '''var type = session.GetType().Assembly.GetType("OdysseyDeveloperTerminal.TerminalOutput");
var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;
var palette = type.GetField("theme", flags).GetValue(null);
var item = palette.GetType().GetProperty("Item", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
var roleType = item.GetIndexParameters()[0].ParameterType;
foreach (string name in new[]{"Prompt", "Text", "Background", "Error"}) Console.WriteLine(name+"="+item.GetValue(palette,new object[]{Enum.Parse(roleType,name)}));'''


class TerminalThemeTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory(prefix="OdysseyTheme-")
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        self.app = self.root / "app"
        self.app.mkdir()
        for path in EXE.parent.iterdir():
            if path.is_file() and path.suffix.lower() in (".dll", ".exe", ".config"):
                shutil.copy2(path, self.app / path.name)
        self.theme = self.app / "TerminalTheme.xml"

    def probe(self):
        result = subprocess.run([str(self.app / EXE.name), "sdk", "eval", PROBE], cwd=self.root,
                                capture_output=True, text=True, timeout=30)
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        self.assertNotIn("\x1b", result.stdout + result.stderr)
        return result

    def test_executable_relative_custom_palette(self):
        self.theme.write_text('<OdysseyTerminalTheme version="1"><Prompt>Magenta</Prompt><Text>White</Text><Background>DarkBlue</Background></OdysseyTerminalTheme>')
        (self.root / "TerminalTheme.xml").write_text('<invalid/>')
        result = self.probe()
        self.assertIn("Prompt=Magenta", result.stdout)
        self.assertIn("Text=White", result.stdout)
        self.assertIn("Background=DarkBlue", result.stdout)
        self.assertIn("Error=Red", result.stdout)
        self.assertEqual(result.stderr, "")

    def test_missing_palette_defaults(self):
        result = self.probe()
        self.assertIn("Prompt=Cyan", result.stdout)
        self.assertEqual(result.stderr, "")

    def test_invalid_palette_fallback_is_atomic(self):
        self.theme.write_text('<OdysseyTerminalTheme version="1"><Prompt>Magenta</Prompt><Text>Orange</Text></OdysseyTerminalTheme>')
        original = self.theme.read_bytes()
        result = self.probe()
        self.assertIn("Prompt=Cyan", result.stdout)
        self.assertIn("Using default colors", " ".join(result.stderr.split()))
        self.assertNotIn("[WARN]", result.stdout)
        self.assertEqual(self.theme.read_bytes(), original)

    def test_malformed_xml_fallback(self):
        self.theme.write_text('<OdysseyTerminalTheme')
        self.assertIn("Using default colors", self.probe().stderr)

    def test_entities_rejected(self):
        self.theme.write_text('<!DOCTYPE OdysseyTerminalTheme [<!ENTITY color "Magenta">]><OdysseyTerminalTheme version="1"><Prompt>&color;</Prompt></OdysseyTerminalTheme>')
        result = self.probe()
        self.assertIn("Prompt=Cyan", result.stdout)
        self.assertIn("Using default colors", " ".join(result.stderr.split()))

    @unittest.skipUnless(sys.platform == "win32", "Windows console attributes")
    def test_native_console_colors_through_connection(self):
        self.theme.write_text('<OdysseyTerminalTheme version="1"><Prompt>Magenta</Prompt><Heading>DarkCyan</Heading><Text>White</Text><Success>Green</Success><Warning>Yellow</Warning><Error>Red</Error><Background>DarkBlue</Background></OdysseyTerminalTheme>')
        startup = subprocess.STARTUPINFO()
        startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
        startup.wShowWindow = subprocess.SW_HIDE
        host = subprocess.Popen([str(self.app / EXE.name)], cwd=self.root,
                                creationflags=subprocess.CREATE_NEW_CONSOLE, startupinfo=startup)
        self.addCleanup(lambda: host.wait(timeout=10))
        self.addCleanup(lambda: host.terminate() if host.poll() is None else None)
        deadline = time.monotonic() + 15
        while True:
            listed = subprocess.check_output([str(self.app / EXE.name), "--connections"], text=True)
            if str(host.pid) in listed.splitlines():
                break
            self.assertIsNone(host.poll())
            self.assertLess(time.monotonic(), deadline, "Hidden test host never became ready")
            time.sleep(0.05)
        code = '''var type = session.GetType().Assembly.GetType("OdysseyDeveloperTerminal.TerminalOutput");
var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;
foreach(string method in new[]{"Heading","Success","Warning","Error"}) type.GetMethod(method,flags,null,new[]{typeof(string)},null).Invoke(null,new object[]{"THEME_"+method});
Console.WriteLine("THEME_TEXT");'''
        result = subprocess.run([str(self.app / EXE.name), "--connect", str(host.pid), "sdk eval '" + code + "'"],
                                capture_output=True, text=True, timeout=30)
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        self.assertNotIn("\x1b", result.stdout + result.stderr)

        class Coord(ctypes.Structure):
            _fields_ = [("x", wintypes.SHORT), ("y", wintypes.SHORT)]
        class Rect(ctypes.Structure):
            _fields_ = [("left", wintypes.SHORT), ("top", wintypes.SHORT), ("right", wintypes.SHORT), ("bottom", wintypes.SHORT)]
        class Info(ctypes.Structure):
            _fields_ = [("size", Coord), ("cursor", Coord), ("attributes", wintypes.WORD), ("window", Rect), ("maximum", Coord)]
        kernel = ctypes.WinDLL("kernel32", use_last_error=True)
        kernel.CreateFileW.argtypes = [wintypes.LPCWSTR, wintypes.DWORD, wintypes.DWORD, ctypes.c_void_p, wintypes.DWORD, wintypes.DWORD, wintypes.HANDLE]
        kernel.CreateFileW.restype = wintypes.HANDLE
        kernel.GetConsoleScreenBufferInfo.argtypes = [wintypes.HANDLE, ctypes.POINTER(Info)]
        kernel.ReadConsoleOutputCharacterW.argtypes = [wintypes.HANDLE, wintypes.LPWSTR, wintypes.DWORD, Coord, ctypes.POINTER(wintypes.DWORD)]
        kernel.ReadConsoleOutputAttribute.argtypes = [wintypes.HANDLE, ctypes.POINTER(wintypes.WORD), wintypes.DWORD, Coord, ctypes.POINTER(wintypes.DWORD)]
        kernel.CloseHandle.argtypes = [wintypes.HANDLE]
        kernel.FreeConsole()
        self.assertTrue(kernel.AttachConsole(host.pid), ctypes.get_last_error())
        handle = kernel.CreateFileW("CONOUT$", 0x80000000, 3, None, 3, 0, None)
        try:
            info = Info()
            self.assertTrue(kernel.GetConsoleScreenBufferInfo(handle, ctypes.byref(info)))
            count = info.size.x * (info.cursor.y + 1)
            chars = ctypes.create_unicode_buffer(count + 1)
            attributes = (wintypes.WORD * count)()
            read = wintypes.DWORD()
            self.assertTrue(kernel.ReadConsoleOutputCharacterW(handle, chars, count, Coord(0, 0), ctypes.byref(read)))
            self.assertTrue(kernel.ReadConsoleOutputAttribute(handle, attributes, count, Coord(0, 0), ctypes.byref(read)))
            for marker, color in (("THEME_Heading", 3), ("THEME_Success", 10), ("THEME_Warning", 14), ("THEME_Error", 12), ("THEME_TEXT", 15), ("odyssey> ", 13)):
                # Last occurrence excludes the connection's echoed source code.
                position = chars.value.rfind(marker)
                self.assertGreaterEqual(position, 0, marker)
                self.assertEqual(attributes[position] & 15, color, marker)
                self.assertEqual((attributes[position] >> 4) & 15, 1, marker + " background")
        finally:
            kernel.CloseHandle(handle)
            kernel.FreeConsole()


if __name__ == "__main__":
    unittest.main()
