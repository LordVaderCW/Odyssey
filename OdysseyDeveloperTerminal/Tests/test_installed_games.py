# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
# Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
"""Read real game data using the SDK demo and the MCP terminal. No game writes.

Requires Python 3 and the official mcp package. Use --help for installation paths.
"""
import argparse
import asyncio
import hashlib
import os
from pathlib import Path
import subprocess
import tempfile

from mcp import ClientSession, StdioServerParameters
from mcp.client.stdio import stdio_client


# Quotes a value using the terminal command parser conventions.
def quote(value):
    return '"' + str(value).replace('"', '""') + '"'


# Records relative game-file paths, sizes and modification times for change detection.
def manifest(root):
    result = {}
    for directory, _, files in os.walk(root):
        for name in files:
            path = Path(directory) / name
            info = path.stat()
            result[str(path.relative_to(root))] = (info.st_size, info.st_mtime_ns)
    return result


# Computes the SHA-256 digest of an input file without changing it.
def digest(path):
    with open(path, "rb") as source:
        return hashlib.file_digest(source, "sha256").hexdigest()


# Test helper: test game. Detailed edge-case contracts are not yet documented.
async def test_game(exe, game, root, output):
    root = root.resolve()
    print("\nGame", game, root, flush=True)
    before = manifest(root)
    source_hashes = {root / name: digest(root / name) for name in ("chitin.key", "dialog.tlk")}
    demo = Path(__file__).resolve().parents[1] / "Demos/ReadGameData.cs"
    result = subprocess.run([str(exe), "sdk", "run", str(demo), str(game), str(root)],
        capture_output=True, text=True, timeout=60)
    print(result.stdout, end="", flush=True)
    if result.returncode:
        raise AssertionError(result.stderr)
    calls = 0
    async with stdio_client(StdioServerParameters(command=str(exe), args=["--mcp"])) as (read, write):
        async with ClientSession(read, write) as client:
            await client.initialize()

            # Executes one MCP command and checks its structured success and truncation result.
            async def command(text):
                nonlocal calls
                response = await client.call_tool("terminal_execute", {"command": text})
                assert not response.isError, response.content
                data = response.structuredContent
                assert data["exitCode"] == 0 and not data["truncated"], data
                calls += 1
                return data["stdout"]

            await command("game set " + str(game) + " " + quote(root))
            listing = await command("resource list appearance 5")
            assert "appearance.2da" in listing
            table = output / ("game" + str(game) + ".2da")
            await command("resource extract appearance 2da " + quote(table))
            await command("2da open " + quote(table))
            label = await command("2da get 0 label")
            assert label.strip().splitlines()[-1].strip()
            print("Terminal table read:", label.strip().splitlines()[-1].strip(), flush=True)
            await command("tlk open " + quote(root / "dialog.tlk"))
            assert "Bad StrRef" in await command("tlk get 0")

            module = sorted((root / "modules").glob("*_s.rim"), key=lambda p: p.name.lower())[0]
            source_hashes[module] = digest(module)
            await command("archive list " + quote(module) + " utc 3")
            code = 'Console.WriteLine(session.App.Resources.Catalog.ReadArchive(@"' + str(module).replace('"', '""') + '").First(e => e.FileName.EndsWith(".utc", StringComparison.OrdinalIgnoreCase)).FileName);'
            creature = (await command("sdk eval " + quote(code))).strip().splitlines()[-1].strip()
            creature_file = output / ("game" + str(game) + ".utc")
            await command("archive extract " + quote(module) + " " + quote(Path(creature).stem) + " utc " + quote(creature_file))
            await command("gff open " + quote(creature_file))
            await command("gff validate")
            await command("editor open " + quote(creature_file))
            name = (await command("editor get FullName")).strip().splitlines()[-1].strip()
            assert name
            print("Terminal creature name:", name, flush=True)

            texture_archive = root / "TexturePacks/swpc_tex_gui.erf"
            source_hashes[texture_archive] = digest(texture_archive)
            await command("archive list " + quote(texture_archive) + " tpc 3")
            code = 'Console.WriteLine(session.App.Resources.Catalog.ReadArchive(@"' + str(texture_archive).replace('"', '""') + '").First(e => e.FileName.EndsWith(".tpc", StringComparison.OrdinalIgnoreCase)).FileName);'
            texture = (await command("sdk eval " + quote(code))).strip().splitlines()[-1].strip()
            texture_file = output / ("game" + str(game) + ".tpc")
            await command("archive extract " + quote(texture_archive) + " " + quote(Path(texture).stem) + " tpc " + quote(texture_file))
            summary = await command("image open " + quote(texture_file))
            assert len(summary.strip().splitlines()) > 2
            print("Terminal texture decoded:", texture, flush=True)

            code = 'Console.WriteLine(session.App.Resources.Catalog.ReadKey(session.App.GetGame(session.GameIndex)).First(e => e.FileName.EndsWith(".wok", StringComparison.OrdinalIgnoreCase)).FileName);'
            walkmesh = (await command("sdk eval " + quote(code))).strip().splitlines()[-1].strip()
            walk_file = output / ("game" + str(game) + ".wok")
            await command("resource extract " + quote(Path(walkmesh).stem) + " wok " + quote(walk_file))
            await command("walkmesh open " + quote(walk_file))
            await command("walkmesh validate")
            print("Terminal walkmesh validated:", walkmesh, flush=True)
    assert before == manifest(root), "Game file names, sizes or modification times changed during the test"
    assert all(digest(path) == expected for path, expected in source_hashes.items()), "A checked game source changed"
    print("PASS:", calls, "MCP terminal commands;", len(before), "game files unchanged;", len(source_hashes), "source hashes unchanged.", flush=True)


# Test helper: main. Detailed edge-case contracts are not yet documented.
async def main(options):
    with tempfile.TemporaryDirectory(prefix="OdysseyGameRead-") as temporary:
        output = Path(temporary)
        for number, path in ((1, options.game1), (2, options.game2)):
            if path:
                await asyncio.wait_for(test_game(options.exe.resolve(), number, path, output), timeout=180)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--exe", type=Path, default=Path(__file__).resolve().parents[2] / "Build/x64/Debug/OdysseyDeveloperTerminal.exe")
    parser.add_argument("--game1", type=Path)
    parser.add_argument("--game2", type=Path)
    options = parser.parse_args()
    if not options.game1 and not options.game2:
        parser.error("Provide --game1 and/or --game2")
    asyncio.run(main(options))
