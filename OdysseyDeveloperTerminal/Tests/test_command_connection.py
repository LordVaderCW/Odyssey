# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
"""Windows integration tests for the live terminal connection (Python 3)."""
import json
from pathlib import Path
import queue
import struct
import subprocess
import sys
import tempfile
import threading
import time
import unittest

EXE = Path(sys.argv[1] if len(sys.argv) > 1 else Path(__file__).resolve().parents[2] / "Build/x64/Debug/OdysseyDeveloperTerminal.exe").resolve()
sys.argv = sys.argv[:1]


class CommandConnectionTests(unittest.TestCase):
    def setUp(self):
        self.host = subprocess.Popen([str(EXE)], stdin=subprocess.PIPE, stdout=subprocess.PIPE,
                                     stderr=subprocess.STDOUT, text=True, encoding="utf-8", bufsize=1)
        self.lines = queue.Queue()
        self.reader = threading.Thread(target=self.read, daemon=True)
        self.reader.start()
        self.addCleanup(self.close)
        self.wait_for("Local command connection ready.")

    def read(self):
        for line in self.host.stdout:
            self.lines.put(line)

    def wait_for(self, text):
        deadline = time.monotonic() + 30
        seen = []
        while time.monotonic() < deadline:
            line = self.lines.get(timeout=max(0.01, deadline - time.monotonic()))
            seen.append(line)
            if text in line:
                return "".join(seen)
        self.fail("Missing output: " + text + "\n" + "".join(seen))

    def local(self, command):
        self.host.stdin.write(command + "\n")
        self.host.stdin.flush()

    def call(self, command, code=0):
        result = subprocess.run([str(EXE), "--connect", str(self.host.pid), command],
                                capture_output=True, text=True, encoding="utf-8", timeout=30)
        self.assertEqual(result.returncode, code, result.stdout + result.stderr)
        return result.stdout + result.stderr

    def close(self):
        if self.host.poll() is None:
            self.local("exit")
            try:
                self.host.wait(timeout=15)
            except subprocess.TimeoutExpired:
                self.host.kill()
                self.host.wait(timeout=5)
                self.fail("Host did not exit while its pipe listener was waiting")
        self.reader.join(timeout=3)
        self.host.stdin.close()
        self.host.stdout.close()
        self.assertEqual(self.host.returncode, 0)

    def test_shared_session_local_remote_and_unicode(self):
        listed = subprocess.check_output([str(EXE), "--connections"], text=True)
        self.assertIn(str(self.host.pid), listed.splitlines())
        self.call('sdk eval \'session.Variables["probe"] = 42; Console.WriteLine("héllo 世界");\'')
        self.wait_for("héllo 世界")
        self.local('sdk eval \'Console.WriteLine("LOCAL=" + session.Variables["probe"]); session.Variables["probe"] = 43;\'')
        self.wait_for("LOCAL=42")
        output = self.call('sdk eval \'Console.WriteLine("REMOTE=" + session.Variables["probe"]); Console.Error.WriteLine("error-stream");\'')
        self.assertIn("REMOTE=43", output)
        self.assertIn("error-stream", output)
        output = self.call('sdk eval \'Console.WriteLine(new string((char)120, 4095) + Char.ConvertFromUtf32(128578) + "END");\'')
        self.assertIn("x" * 4095 + "\U0001f642END", output)

    def test_streaming_and_local_serialization(self):
        command = 'sdk eval \'Console.WriteLine("STREAM_START"); System.Threading.Thread.Sleep(1800); session.Variables["done"] = true; Console.WriteLine("STREAM_END");\''
        client = subprocess.Popen([str(EXE), "--connect", str(self.host.pid), command],
                                  stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True, encoding="utf-8")
        try:
            while "STREAM_START" not in client.stdout.readline():
                self.assertIsNone(client.poll())
            self.assertIsNone(client.poll(), "Output must arrive before the command completes")
            self.local('sdk eval \'Console.WriteLine("SERIAL=" + session.Variables.ContainsKey("done"));\'')
            output, error = client.communicate(timeout=15)
            self.assertEqual(client.returncode, 0, error)
            self.assertIn("STREAM_END", output)
            self.wait_for("SERIAL=True")
        finally:
            if client.poll() is None:
                client.kill()
            client.communicate()

    def test_errors_nested_controls_and_input_isolation(self):
        self.call("unknown-command", 2)
        self.call("sdk eval 'throw new Exception(\"expected error\");'", 1)
        self.call("exit", 2)
        self.call("clear", 2)
        with tempfile.TemporaryDirectory() as directory:
            batch = Path(directory) / "nested.odyssey"
            batch.write_text("exit\n", encoding="utf-8")
            self.call('run "' + str(batch) + '"', 1)
        self.assertIn("EOF=True", self.call('sdk eval \'Console.WriteLine("EOF=" + (Console.ReadLine() == null));\''))
        self.assertIn("Odyssey SDK", self.call("version"))

    def test_partial_local_input_survives_remote_output(self):
        self.host.stdin.write('sdk eval \'Console.WriteLine("LOCAL_PRESERVED")')
        self.host.stdin.flush()
        self.call("version")
        self.call("unknown-command", 2)
        self.host.stdin.write(";\'\n")
        self.host.stdin.flush()
        output = self.wait_for("LOCAL_PRESERVED")
        self.assertNotRegex(output, r"odyssey>\s*\r?\n\s*odyssey>")
        self.assertEqual(output.count("LOCAL_PRESERVED"), 1)

    def test_reject_bad_frames_and_continue_after_disconnect(self):
        sid = subprocess.check_output(["whoami", "/user", "/fo", "csv", "/nh"], text=True).strip().split(",")[-1].strip('"')
        name = "\\\\.\\pipe\\Odyssey.Terminal." + sid + "." + str(self.host.pid)

        def connect():
            deadline = time.monotonic() + 5
            while True:
                try:
                    return open(name, "r+b", buffering=0)
                except OSError:
                    if time.monotonic() >= deadline:
                        raise
                    time.sleep(0.03)

        def read_frame(pipe):
            length = struct.unpack("<I", pipe.read(4))[0]
            data = b""
            while len(data) < length:
                data += pipe.read(length - len(data))
            return json.loads(data)

        for payload in (struct.pack("<I", 262145), struct.pack("<I", 1) + b"{",
                        struct.pack("<I", 2) + b"{}"):
            with connect() as pipe:
                pipe.write(payload)
                self.assertEqual(read_frame(pipe)["type"], "stderr")
                self.assertEqual(read_frame(pipe)["exitCode"], 2)
        with connect() as pipe:
            pipe.write(struct.pack("<I", 12) + b"{")
        command = 'sdk eval \'Console.WriteLine("DISCONNECT_STARTED"); System.Threading.Thread.Sleep(500); session.Variables["afterDisconnect"] = 1;\''
        with connect() as pipe:
            body = json.dumps(dict(command=command)).encode("utf-8")
            pipe.write(struct.pack("<I", len(body)) + body)
            while "DISCONNECT_STARTED" not in read_frame(pipe).get("text", ""):
                pass
        self.assertIn("COUNT=1", self.call('sdk eval \'Console.WriteLine("COUNT=" + session.Variables["afterDisconnect"]);\''))


if __name__ == "__main__":
    unittest.main()
