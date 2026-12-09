# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
"""Exercise actual Up/Down console key events in a hidden, disposable terminal."""
import ctypes
from ctypes import wintypes
from pathlib import Path
import subprocess
import sys
import tempfile
import time
import unittest

EXE = Path(sys.argv[1] if len(sys.argv) > 1 else Path(__file__).resolve().parents[2] / "Build/x64/Debug/OdysseyDeveloperTerminal.exe").resolve()
sys.argv = sys.argv[:1]


class KeyEvent(ctypes.Structure):
    _fields_ = [("down", wintypes.BOOL), ("repeat", wintypes.WORD), ("key", wintypes.WORD),
                ("scan", wintypes.WORD), ("character", wintypes.WCHAR), ("control", wintypes.DWORD)]


class Event(ctypes.Union):
    _fields_ = [("key", KeyEvent), ("padding", ctypes.c_byte * 16)]


class InputRecord(ctypes.Structure):
    _fields_ = [("type", wintypes.WORD), ("event", Event)]


@unittest.skipUnless(sys.platform == "win32", "Windows console keyboard events")
class TerminalHistoryTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory(prefix="OdysseyHistory-")
        self.addCleanup(self.temp.cleanup)
        self.result = Path(self.temp.name) / "result.txt"
        startup = subprocess.STARTUPINFO()
        startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
        startup.wShowWindow = subprocess.SW_HIDE
        self.host = subprocess.Popen([str(EXE)], cwd=self.temp.name,
                                     creationflags=subprocess.CREATE_NEW_CONSOLE, startupinfo=startup)
        self.addCleanup(self.close_host)
        deadline = time.monotonic() + 15
        while str(self.host.pid) not in subprocess.check_output([str(EXE), "--connections"], text=True).splitlines():
            self.assertIsNone(self.host.poll())
            self.assertLess(time.monotonic(), deadline)
            time.sleep(0.05)
        self.kernel = ctypes.WinDLL("kernel32", use_last_error=True)
        self.kernel.CreateFileW.argtypes = [wintypes.LPCWSTR, wintypes.DWORD, wintypes.DWORD, ctypes.c_void_p, wintypes.DWORD, wintypes.DWORD, wintypes.HANDLE]
        self.kernel.CreateFileW.restype = wintypes.HANDLE
        self.kernel.WriteConsoleInputW.argtypes = [wintypes.HANDLE, ctypes.POINTER(InputRecord), wintypes.DWORD, ctypes.POINTER(wintypes.DWORD)]
        self.kernel.CloseHandle.argtypes = [wintypes.HANDLE]
        self.kernel.FreeConsole()
        self.assertTrue(self.kernel.AttachConsole(self.host.pid))
        self.addCleanup(self.kernel.FreeConsole)
        self.input = self.kernel.CreateFileW("CONIN$", 0xC0000000, 3, None, 3, 0, None)
        self.assertNotEqual(self.input, ctypes.c_void_p(-1).value)
        self.addCleanup(lambda: self.kernel.CloseHandle(self.input))

    def close_host(self):
        if self.host.poll() is None:
            self.host.terminate()
        self.host.wait(timeout=10)

    def keys(self, events):
        records = []
        for key, char in events:
            for down in (True, False):
                records.append(InputRecord(1, Event(key=KeyEvent(down, 1, key, 0, char, 0))))
        array = (InputRecord * len(records))(*records)
        written = wintypes.DWORD()
        self.assertTrue(self.kernel.WriteConsoleInputW(self.input, array, len(records), ctypes.byref(written)))
        self.assertEqual(written.value, len(records))

    def type(self, text):
        self.keys([(0, char) for char in text])

    def enter(self):
        self.keys([(13, "\r")])

    def command(self, marker):
        return 'sdk eval \'File.AppendAllText(@"' + str(self.result) + '", "' + marker + '");\''

    def wait_result(self, expected):
        deadline = time.monotonic() + 20
        while True:
            actual = self.result.read_text() if self.result.exists() else ""
            if actual == expected:
                return
            self.assertLess(time.monotonic(), deadline, repr(actual) + " != " + repr(expected))
            time.sleep(0.05)

    def test_recall_edit_draft_and_connection_output(self):
        self.type(self.command("A")); self.enter(); self.wait_result("A")
        self.type(self.command("B")); self.enter(); self.wait_result("AB")
        self.keys([(38, "\0")]); self.enter(); self.wait_result("ABB")
        self.keys([(38, "\0"), (38, "\0")]); self.enter(); self.wait_result("ABBA")
        draft = self.command("C")
        self.type(draft)
        # Place the caret on C, then browse history and restore the draft.
        self.keys([(36, "\0")] + [(39, "\0")] * draft.rfind("C") + [(38, "\0")])
        # The connection uses the same console while a local draft/history entry exists.
        result = subprocess.run([str(EXE), "--connect", str(self.host.pid), "version"],
                                capture_output=True, text=True, timeout=30)
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        self.keys([(40, "\0"), (46, "\0")]); self.type("D"); self.enter(); self.wait_result("ABBAD")


if __name__ == "__main__":
    unittest.main()
