"""Run with Python 3: python Tests/test_mcp.py [path-to-terminal.exe]."""
import asyncio
import json
from pathlib import Path
import queue
import subprocess
import sys
import threading
import unittest

EXE = Path(sys.argv[1] if len(sys.argv) > 1 else Path(__file__).resolve().parents[1] / "bin/Debug/OdysseyDeveloperTerminal.exe").resolve()
sys.argv = sys.argv[:1]


class Connection:
    def __init__(self):
        self.process = subprocess.Popen([str(EXE), "--mcp"], stdin=subprocess.PIPE,
            stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True, encoding="utf-8", bufsize=1)
        self.lines = queue.Queue()
        self.errors = []
        self.reader = threading.Thread(target=self.read, daemon=True)
        self.reader.start()
        self.error_reader = threading.Thread(target=lambda: self.errors.append(self.process.stderr.read()), daemon=True)
        self.error_reader.start()
        self.serial = 0

    def read(self):
        for line in self.process.stdout:
            self.lines.put(line)
        self.lines.put(None)

    def send(self, message):
        self.process.stdin.write(message + "\n")
        self.process.stdin.flush()

    def receive(self):
        line = self.lines.get(timeout=30)
        if line is None:
            raise AssertionError("MCP server exited unexpectedly: " + "".join(self.errors))
        return json.loads(line)

    def request(self, method, params=None):
        self.serial += 1
        self.send(json.dumps(dict(jsonrpc="2.0", id=self.serial, method=method, params=params or {})))
        response = self.receive()
        assert response["id"] == self.serial, response
        return response

    def initialize(self, version="2025-11-25"):
        result = self.request("initialize", dict(protocolVersion=version, capabilities={},
            clientInfo=dict(name="odyssey-tests", version="1.0")))
        self.send(json.dumps(dict(jsonrpc="2.0", method="notifications/initialized")))
        return result

    def call(self, command):
        return self.request("tools/call", dict(name="terminal_execute", arguments=dict(command=command)))["result"]

    def close(self):
        try:
            self.process.stdin.close()
            self.process.wait(timeout=10)
        except subprocess.TimeoutExpired:
            self.process.kill()
            self.process.wait(timeout=5)
            raise AssertionError("MCP server did not stop after EOF")
        finally:
            self.reader.join(timeout=5)
            self.error_reader.join(timeout=5)
            self.process.stdout.close()
            self.process.stderr.close()
        assert self.process.returncode == 0, "".join(self.errors)


class McpTests(unittest.TestCase):
    def setUp(self):
        self.c = Connection()
        self.addCleanup(self.c.close)

    def test_lifecycle_and_discovery(self):
        self.assertEqual(self.c.request("tools/list")["error"]["code"], -32002)
        self.assertEqual(self.c.initialize()["result"]["protocolVersion"], "2025-11-25")
        names = {t["name"] for t in self.c.request("tools/list")["result"]["tools"]}
        self.assertEqual(names, {"terminal_help", "terminal_execute", "terminal_reset"})
        self.assertEqual(self.c.request("ping")["result"], {})
        self.assertEqual(self.c.request("unknown")["error"]["code"], -32601)

    def test_version_negotiation(self):
        self.assertEqual(self.c.initialize("2025-06-18")["result"]["protocolVersion"], "2025-06-18")

    def test_unknown_version_offers_supported_version(self):
        self.assertEqual(self.c.initialize("2099-01-01")["result"]["protocolVersion"], "2025-11-25")

    def test_state_errors_and_reset(self):
        self.c.initialize()
        self.assertFalse(self.c.call("demo table")["isError"])
        self.assertFalse(self.c.call('2da set 0 label "Persistent value"')["isError"])
        self.assertIn("Persistent value", self.c.call("2da get 0 label")["structuredContent"]["stdout"])
        failure = self.c.call("not-a-command")
        self.assertTrue(failure["isError"])
        self.assertEqual(failure["structuredContent"]["exitCode"], 2)
        self.assertIn("Unknown command", failure["structuredContent"]["stderr"])
        for command in ("exit", "quit", "clear", "cls"):
            self.assertTrue(self.c.call(command)["isError"])
        self.assertFalse(self.c.call("version")["isError"])
        self.c.request("tools/call", dict(name="terminal_reset", arguments={}))
        self.assertTrue(self.c.call("2da get 0 label")["isError"])

    def test_json_and_argument_errors_recover(self):
        self.c.send("{")
        self.assertEqual(self.c.receive()["error"]["code"], -32700)
        for value in ([], None, dict(jsonrpc="2.0", id=True, method="ping")):
            self.c.send(json.dumps(value))
            self.assertEqual(self.c.receive()["error"]["code"], -32600)
        self.c.send(" " * (1024 * 1024 + 1))
        self.assertEqual(self.c.receive()["error"]["code"], -32600)
        self.c.initialize()
        for arguments in ({}, {"command": 1}, {"command": "version", "extra": True}, {"command": "x" * 32769}):
            self.assertEqual(self.c.request("tools/call", dict(name="terminal_execute", arguments=arguments))["error"]["code"], -32602)
        self.assertFalse(self.c.call("version")["isError"])

    def test_notifications_do_not_execute_or_reply(self):
        self.c.initialize()
        self.c.send(json.dumps(dict(jsonrpc="2.0", method="tools/call",
            params=dict(name="terminal_execute", arguments=dict(command="demo table")))))
        self.c.send(json.dumps(dict(jsonrpc="2.0", method="notifications/cancelled", params=dict(requestId=123))))
        self.assertTrue(self.c.call("2da show")["isError"])

    def test_scripts_unicode_stderr_and_output_limit(self):
        self.c.initialize()
        result = self.c.call('sdk eval \'Console.WriteLine("Café Ω {braces}"); Console.Error.WriteLine("Diagnostic"); Console.WriteLine(Console.ReadLine() == null);\'')
        self.assertFalse(result["isError"])
        data = result["structuredContent"]
        self.assertIn("Café Ω {braces}", data["stdout"])
        self.assertIn("True", data["stdout"])
        self.assertIn("Diagnostic", data["stderr"])
        self.assertNotIn("\x1b", data["stdout"])
        large = self.c.call('sdk eval \'Console.Write(new string((char)120, 100000));\'')["structuredContent"]
        self.assertTrue(large["truncated"])
        self.assertLessEqual(len(large["stdout"]), 65536)
        self.assertTrue(self.c.call("sdk eval 'this is invalid C#'")["isError"])
        self.assertFalse(self.c.call("version")["isError"])

    def test_official_python_client(self):
        try:
            from mcp import ClientSession, StdioServerParameters
            from mcp.client.stdio import stdio_client
        except ImportError:
            self.skipTest("Install the official mcp Python package for client compatibility testing")

        async def verify():
            async with stdio_client(StdioServerParameters(command=str(EXE), args=["--mcp"])) as (read, write):
                async with ClientSession(read, write) as client:
                    result = await client.initialize()
                    self.assertEqual(result.serverInfo.name, "odyssey-terminal")
                    self.assertEqual(len((await client.list_tools()).tools), 3)
                    result = await client.call_tool("terminal_help", {"topic": "game"})
                    self.assertFalse(result.isError)
                    self.assertIn("game set", result.content[0].text)
                    await client.call_tool("terminal_execute", {"command": "demo gff"})
                    result = await client.call_tool("terminal_execute", {"command": "gff get Tag"})
                    self.assertIn("OdysseyDemo", result.content[0].text)
                    self.assertEqual(result.structuredContent["exitCode"], 0)
        asyncio.run(asyncio.wait_for(verify(), timeout=30))


if __name__ == "__main__":
    unittest.main(verbosity=2)
