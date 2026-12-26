# Odyssey SDK Demonstration Terminal

The SDK developer documentation under `Documentation/` in the solution covers
the managed API, resource lifetimes and integration workflows. Copyright © 2026 LordVaderCW;
GNU GPL v3 only. See the repository's LICENSE and THIRD-PARTY-NOTICES.md.

A C# 4 / .NET Framework 4.8 console host for Odyssey, with x64 and x86 builds. It includes commands
for common SDK workflows, a public API browser, the compiled SDK examples, and
a C# statement runner for APIs that do not have dedicated commands.

Open `Odyssey.sln` in **Visual Studio 2022** with the .NET desktop development
workload and .NET Framework 4.8 targeting pack installed. The solution's
`.vsconfig` lists the workloads and components, including Unreal C++ tooling.
The optional managed Unreal client and its test runner target .NET 8 and appear
as separate projects; they use x64 for the x64 solution configuration and
Any CPU for the other solution configurations.

Build the solution using **Debug | x64** or **Release | x64**, or run
`.\Build.ps1 -Configuration Release -Platform x64` from the solution directory.
The build script defaults to x64. All managed projects share the solution-root
`Build\<Platform>\<Configuration>` output directory (for example, `Build\x64\Debug`). Run
`OdysseyDeveloperTerminal.exe` without arguments to open the `odyssey>` prompt.
In Visual Studio, set OdysseyDeveloperTerminal as the startup project. The full
.NET Framework 4.8 runtime is required. FMODCL.dll is a managed wrapper and is
copied for both architectures. The supplied native fmodex.dll is 32-bit and is
copied only for x86/Any CPU builds. Audio inspection is available in x64;
FMOD playback reports that it requires x86. Choose **Debug | x86** or
**Release | x86** (or `-Platform x86`) for playback. The x86 SDK and terminal
Release outputs use `Build\x86`; Debug outputs use `Build\x86\Debug`. Compiler intermediates
are isolated by project under `Build\obj`. The entire `Build` tree is Git-ignored.

The local `Game` tree is copied beside each project's binaries, with assets arranged
as `Game/K1|K2/<type>/<author>/<mod name>/`. Existing output files survive builds
and clean operations. `session.App.Context.Mods` exposes the SDK's `ModWorkspace`
for authoring and XML manifests; see [mod workspaces](../Documentation/guides/mods.md).
The local Rhen Var example can be verified from the output directory with
`OdysseyDeveloperTerminal.exe sdk run "Demos\InspectMod.cs"`.

SDK scripts compile for the terminal process's architecture. The Unreal plugin
continues to bundle the x86 terminal so it retains FMOD playback. The SDK and
terminal retain C# 4 language compatibility. The solution
now targets VS2022; .NET Framework 4.0 and VS2010 are no longer build targets.

## Command history

Use **Up** and **Down** at the interactive prompt to recall the last 200 locally
submitted commands. Recalled commands can be edited before pressing Enter. Down
past the newest entry restores your unfinished draft and its cursor position.
Blank lines and consecutive duplicates are skipped. History lasts for the current
terminal session; it is not written to disk. Connection commands do not enter your
local history or replace a draft or history selection.

## Custom terminal colours

Edit `TerminalTheme.xml` beside the executable and restart the terminal to load it.
The path is relative to the executable, independent of the working directory.
The source template is `OdysseyDeveloperTerminal/TerminalTheme.xml`; a build seeds
each output directory only when its theme file is missing. Rebuilds and Clean
preserve an existing customised output theme.

```xml
<OdysseyTerminalTheme version="1">
  <Prompt>Magenta</Prompt>
  <Heading>Cyan</Heading>
  <Text>Gray</Text>
  <Muted>DarkGray</Muted>
  <Success>Green</Success>
  <Warning>Yellow</Warning>
  <Error>Red</Error>
  <Background>Black</Background>
</OdysseyTerminalTheme>
```

Colours use the 16 named .NET console colours listed in the supplied XML. Role
names are case-sensitive; colour names are not. Omitted roles retain defaults.
A missing file uses defaults silently; an invalid file falls back to the complete
default palette with a warning on stderr. It does not rewrite your file.

The palette covers the local prompt, headings/table headers, status messages and
normal text, including commands received through the live connection. Raw
`Console.WriteLine` script output uses the normal text colour; status words alone
do not colour a line. Redirected output and connection-client streams remain plain
text. Background applies to newly written cells without clearing previous output.

## Connect to a running terminal

Interactive terminals expose a local Windows named pipe through
`TerminalCommandConnection`. The startup banner shows the process ID. From a
second shell or an automation client, use:

```powershell
.\OdysseyDeveloperTerminal.exe --connections
.\OdysseyDeveloperTerminal.exe --connect 12345 'version'
.\OdysseyDeveloperTerminal.exe --connect 12345 'sdk run "C:\Scripts\InspectSave.cs"'
```

Replace `12345` with the host PID. Each invocation sends one command to that
terminal's existing session, including loaded documents, game paths and
`session.Variables`. Commands and results appear in the host console; stdout and
stderr stream back to the client with the command's exit code. Local and remote
commands execute sequentially. The connection becomes available only after
starting this build; it cannot attach to older running builds.

Only the current Windows user can connect; network logons are denied. This is a
trusted local command interface with the same file/program access as the terminal,
including unrestricted SDK scripts and plugins. Start with `--no-connection` to
disable it. One-shot commands and `--mcp` do not open an interactive endpoint.
Remote built-in `exit`, `quit`, `clear` and `cls` commands are rejected, including
inside batches. Scripts that read `Console.In` receive EOF; local typing remains
available. These conveniences are not a sandbox for scripts or plugins.

The transport is one request per connection: a four-byte little-endian byte count
followed by UTF-8 JSON, `{"command":"version"}`. Responses have `type` `stdout`
or `stderr` with `text`, followed by `{"type":"complete","exitCode":0}`.
Requests are limited to 256 KiB and commands to 32,768 characters. Incomplete
requests and blocked output time out after ten seconds. Command execution has no
time limit. If a client disconnects, a running command continues in the host;
inspect its state before retrying a write. Closing the host waits for an active
command to finish. Run `python Tests/test_command_connection.py` to test this
interface against the default Debug x64 build.

Connected commands reuse the host's prompt display. The host preserves the local
edit buffer and caret while streaming remote output, then restores them.
Redirected input/output use line-based input without idle prompts. Compiler errors
from `sdk run` identify the original script; inline/generated code uses
`odyssey-inline`.

See [resource and mod diagnostics](../Documentation/guides/diagnostics.md) for the
`inspect` commands, public API and the precise limits of each check.

## Reading the output

Headings and the prompt are cyan. Successful actions are green (`[OK]`),
warnings are yellow (`[WARN]`), and errors are red (`[ERROR]`). Labels remain
visible without colour. Each section is indented, and lists use aligned columns
with headings. Long cells wrap without losing their contents; tables with too
many columns for the window use labelled records instead.

Help shows each command form on its own line. Editing messages explain when a
change is still in memory, and save messages show the destination file.
Redirected output contains plain text with no colour codes. Colours are restored
after each message. SDK scripts and external plugins retain their own output.

## Start exploring

```text
help
demo all
gff fields
2da show
model info
editor new utw
editor set Tag MyWaypoint
editor set TemplateResRef my_waypoint
editor validate
sdk types Inventory
sdk members clsUTCEditor
sdk members Odyssey.Classes.Systems.Editor.Dialogue.clsDialogueEditor
sdk members Odyssey.Classes.Systems.Editor.Modules.ModuleEditorProjectSettings
sdk examples Creature
selftest
```

`help <topic>` lists each command group's syntax. Commands are case insensitive.
Property names in typed editors are also case insensitive; GFF paths and 2DA
column names follow their SDK rules. Game numbers are **1 and 2** in terminal
commands; `session.GameIndex` is the SDK's **0 or 1**.

Quoted arguments can use single or double quotes. Backslashes remain literal,
so Windows paths work without escaping. Double a matching quote inside a quoted
argument to insert that quote. Empty quoted arguments are preserved.

```text
game set 1 "C:\Games\Star Wars - KotOR"
game set 2 "C:\Games\KotOR II"
game use 1
resource list appearance 20
resource extract appearance 2da "C:\Exports\appearance.2da"
2da open "C:\Exports\appearance.2da"
2da get 0 label
2da set 0 label "Example label"
2da save "C:\Exports\appearance-edited.2da"
```

`game profile <1|2> <settings.xml>` loads an explicit SDK `Options` file into the
current terminal session. Installation profiles preserve custom KEY/BIF, module,
Override and talk-table locations. The desktop uses this command with a temporary
settings snapshot. The source settings file and global UserSettings are not changed.
Built-in save/export commands honour protected profile paths as well as refusing
existing destinations; direct SDK scripts retain their normal filesystem access.

Export parent directories must already exist. Every built-in export refuses to
overwrite an existing file, including the source file. Loaded documents and
edits stay in memory until an explicit save/export. Game configuration is local
to the current terminal session; Odyssey's saved settings are not changed.
Changing the selected game affects subsequent loads, not already-open documents.

## Command groups

| Group | SDK demonstration |
| --- | --- |
| `game`, `resource`, `cache`, `types` | Game contexts, resource catalogs, override priority, indexed lookup and extraction |
| `archive` | RIM/ERF/MOD/SAV/HAK listing and extraction |
| `editor` | UTC, UTI, UTD, UTP, UTM, UTS, UTT and UTW typed editors; property inspection, editing, validation and save-as |
| `gff` | Structure/field inspection, scalar editing, validation and serialization |
| `2da` | Table viewing, cell editing, binary serialization and CSV export |
| `tlk` | Talk-table text and sound-reference lookup/search |
| `map` | XML and trusted legacy BFD loading, default map database and XML export |
| `model` | ASCII model loading, geometry/animation inspection and embedded glTF export |
| `image` | Texture decoding and PNG/TGA/JPG/TPC export where supported by the SDK |
| `walkmesh` | BWM geometry inspection/validation and binary/ASCII export |
| `inspect` | File headers and embedded names, WOK pathfinding arrays, NCS instruction/branch inspection and game-aware mod dependencies |
| `bytes` | SDK byte-storage selection, hex viewing and pattern search |
| `audio` | Sound inspection and FMOD play/pause/resume/stop; the session updates playback and disposes it on exit |
| `plugin` | Registry initialization/loading, discovery, required-file inspection and explicit execution |
| `unreal` | UE 5.6 plugin/project inspection, installation, Blueprint guidance and SDK texture/model export |
| `sdk` | Full public type/member discovery, example discovery and C# statement execution |
| `demo`, `run`, `selftest` | Built-in in-memory demos, command files and regression tests |

`editor new` creates an SDK draft. Fill its required values and use
`editor validate` before saving. `editor open` reads file bytes into memory and
does not enable direct source-file editing. Structured editor operations such as
inventories, spell lists and dialogue graphs are available through C# scripts.
For game templates that reference dialogue strings, run `tlk open <dialog.tlk>`
for that game before `editor open`. The editor uses the loaded table to resolve
names and descriptions. Open a new editor after replacing the dialogue table.
`gff new` similarly creates a basic structure, not a complete game-ready template.

`map load` preserves the SDK's custom legacy migration support through scripts
when a historical BFD needs a supplied formatter. BFD files use legacy .NET
serialization and should be trusted. New map exports are XML.

`model open` expects ASCII models. Binary MDL conversion and NCS decompilation
use installed external tools through the SDK/plugin system. The terminal is not
a graphical model renderer. The simple model export command does not configure
a game texture resolver; scripts can supply one to `clsGLTFExporter`.

`plugin load <root>` initializes missing registry files at the chosen root.
`plugin exec` explicitly launches an installed tool; external tools control their
own file/network/process side effects. Use a plugin command configured to wait
for completion when requesting a terminal output file. No plugins are downloaded
or executed at startup or during self-tests. Native playback and external plugin
execution require working runtime dependencies and are not exercised by selftest.

## Full SDK access through C# demonstrations

```text
sdk eval 'Console.WriteLine(session.App.IsInitialized);'
sdk run "Demos\Creature.cs" "My Creature"
sdk eval 'var c = (clsUTCEditor)session.Variables["creature"]; Console.WriteLine(c.Tag);'
sdk run "Demos\LivingSdkExamples.cs"
```

Demo files contain **C# 4 method-body statements**, without a `Main` method,
namespace declaration or `using` directives. All public Odyssey namespaces and
common System namespaces are imported. Use fully qualified names for ambiguous
types. The runner compiles with the SDK and terminal references and reports
compiler diagnostics against the demo's line numbers. Errors return to the prompt.

Scripts receive `DemoSession session` and `string[] args`. The session exposes:

- `App` and `GameIndex` for initialized game/resource services.
- `Gff`, `Table`, `TalkTable`, `Maps`, `Model`, `Image`, `Walkmesh`, `Editor` and
  `Plugins` for objects loaded by commands.
- `Variables`, a dictionary for retaining your own objects between scripts.
- `SaveBytes` and `SaveText`, which refuse to overwrite existing files.

Local C# variables do not persist between executions; use `session.Variables`.
Objects placed there are owned by the script: dispose streams, playback engines
and other disposable objects when finished. Loaded SDK assemblies remain in the
terminal process until it exits.

Scripts execute with ordinary .NET access, including file and process APIs.
They are not sandboxed, and the built-in commands' save-as rules do not restrict
script code. Scripts run only through explicit `sdk eval` or `sdk run` commands.
The example browser lists methods without executing them; invoke chosen example
methods in a script with suitable arguments rather than running the entire
FunctionLibrary indiscriminately.

## Unreal Engine integration

```text
help unreal
unreal status
unreal blueprints
unreal workflow
unreal project "C:\Projects\MyGame\MyGame.uproject"
unreal texture "C:\Exports\texture.tpc" "C:\Exports\texture-for-unreal.png"
unreal model "C:\Exports\model.ascii" "C:\Exports\model-for-unreal.gltf"
```

`unreal workspace <directory>` selects the Odyssey solution directory for this
session. The terminal also searches its own location and the working directory
for the checkout. `unreal plugin [directory]` reads the plugin descriptor and
checks for its editor modules and C# host files. File presence does not certify
that a package is current or that its binaries work.

`unreal workflow` prints the existing build/test script commands for a separate
PowerShell window. Close Unreal and the terminal before building to release
their executable/DLL files. The command does not start a build, run tests or launch Unreal.
`run "Demos\Unreal.odyssey"` gives a read-only introduction.

After building a package, run:

```text
unreal install "C:\Projects\MyGame\MyGame.uproject"
```

The default source is `Build/Unreal/OdysseySDK` in the selected checkout. Supply
a different built-plugin directory as the last argument if needed. Installation
copies the package through a temporary staging directory into the project's
`Plugins/OdysseySDK` folder. It refuses existing destinations and links/junctions
in the copied tree. It does not edit the `.uproject` file. Enable **Odyssey SDK**
in Unreal's Plugins window, restart, and open **Tools > Odyssey SDK**. Rebuild
the package before installing if source files have changed.

Texture export decodes through Odyssey and writes a new PNG; model export takes
an ASCII model and writes embedded glTF. Import those files in Unreal's Content
Browser. These commands do not create `.uasset` files or reconstruct game
materials. They preserve the terminal's loaded image/model and refuse to replace
existing output files. The Unreal editor plugin's **Import texture** button can
create a Texture2D inside the editor.

All `unreal` commands are available through MCP's existing `terminal_execute`
tool; discover their syntax with `terminal_help` and topic `unreal`. No extra MCP
server or connection is required.

## Repeatable command files and testing

```text
run "Demos\QuickStart.odyssey"
```

A command file shares the current session, executes one command per line, skips
blank lines and lines starting with `#`, and stops at the first error. Paths are
relative to the process working directory, as they are at the prompt. Nested
command files are limited to eight levels. `exit` ends the session even inside
a command file.

One-shot invocation works from PowerShell, cmd or automation:

```powershell
.\OdysseyDeveloperTerminal.exe selftest
.\OdysseyDeveloperTerminal.exe run "Demos\QuickStart.odyssey"
.\OdysseyDeveloperTerminal.exe sdk run "Demos\Creature.cs" "Demo Creature"
```

Exit code 0 means success, 2 indicates command/argument or compilation errors,
and 1 indicates an operation failure. Normal interactive exit returns 0.
`exit` (or `quit`) disposes the session and terminates the standalone terminal
process, including foreground threads started by SDK scripts. A parent command
prompt or Visual Studio's debug console may remain open after the process ends.
Tests generate fixtures in an owned temporary directory and clean them up.
They cover maps, resource cache behavior, command parsing, editor state,
save/reload workflows, overwrite protection, SDK execution and error recovery;
they do not inspect or modify installed games or saved settings.

From the repository root, build with VS2022 MSBuild and run the compatibility
checks (repeat with `Release` and/or `x86` as needed):

```powershell
msbuild .\Odyssey.sln /restore /t:Rebuild /p:Configuration=Debug /p:Platform=x64
python .\OdysseyDeveloperTerminal\Tests\test_sdk_compatibility.py
.\Build\x64\Debug\OdysseyDeveloperTerminal.exe selftest
python .\OdysseyDeveloperTerminal\Tests\test_mcp.py .\Build\x64\Debug\OdysseyDeveloperTerminal.exe
```

Use a Visual Studio 2022 Developer PowerShell for `msbuild`. The SDK and terminal
projects enforce `LangVersion=4` and `TargetFrameworkVersion=v4.8`; the separate
managed pipe client retains .NET 8. The source checks verify folder namespaces,
editor placement, project source inclusion and absence of Windows Forms imports
and references. Selftest also checks relocated type discovery, C# 4 script
restrictions, compiled editor examples and existing module-project XML.
The terminal's `sdk eval` and `sdk run` import the corrected namespaces
automatically; see the [namespace migration table](../Documentation/guides/architecture.md#namespace-organization-and-migration)
for applications that specify their own imports or fully qualified names.

## MCP connection

Launch `OdysseyDeveloperTerminal.exe --mcp` from an MCP client. This starts a
local stdio server in the selected .NET Framework 4.8 x64 or x86 executable. It requires no
Node.js, Python, web server, port, or separate SDK service. The normal launch
still opens the human-readable interactive terminal.

`mcp.example.json` contains a client configuration for this checkout. Copy its
`odyssey` entry into a client's `mcpServers` configuration, adjusting the absolute
executable path if the project moves. Build **Release | x86** first. This example
does not register or change any existing client configuration automatically.
Clients with a different settings format need the same executable and `--mcp`
argument. Relative command paths use the client process's working directory;
absolute paths are recommended.

The server provides three tools:

| Tool | Arguments | Result |
| --- | --- | --- |
| `terminal_help` | Optional `topic`, such as `game` or `editor` | Command syntax and descriptions |
| `terminal_execute` | `command`, using the same syntax as the terminal | Runs one command in the shared SDK session |
| `terminal_reset` | None | Disposes the session, stops playback, and clears loaded documents and game paths |

For example, send these `terminal_execute` argument objects in order:

```json
{"command":"game set 1 \"H:\\steam\\steamapps\\common\\swkotor\""}
{"command":"resource list appearance 5"}
{"command":"tlk open \"H:\\steam\\steamapps\\common\\swkotor\\dialog.tlk\""}
{"command":"tlk get 0"}
```

Each tool result includes readable `content` and `structuredContent` containing
`exitCode`, `stdout`, `stderr`, and `truncated`. A failed terminal command sets
`isError: true`; the session remains usable. Invalid protocol requests and tool
arguments receive JSON-RPC errors. Each output stream is limited to 65,536
characters, with an explicit truncation notice. Use filters and limits for large
resource lists. A command can contain at most 32,768 characters; a protocol line
can contain at most 1,048,576 characters.

The process preserves game selection, loaded resources, editor changes and
`session.Variables` between calls. Calls execute sequentially. `exit`, `quit`,
`clear`, and `cls` are unavailable over MCP, including inside command files.
Close the client's connection (stdin) to end the server. A running script is not
interrupted by cancellation notifications; configure a client timeout and stop
the server process if a script hangs. `Console.ReadLine()` in scripts returns
end-of-input so it cannot consume MCP messages.

Only JSON-RPC messages are written to protocol stdout. Normal terminal output
and compiler diagnostics are captured in tool results. Server-level diagnostics
go to stderr. Scripts that explicitly open standard streams, replace console
writers, or exit the process can disrupt the connection. Use trusted scripts
and plugins: they retain the terminal's ordinary .NET file/process access. The
MCP server does not add a sandbox or a read-only restriction to those commands.

The implementation follows the MCP
[stdio transport](https://modelcontextprotocol.io/specification/2025-11-25/basic/transports),
[initialization lifecycle](https://modelcontextprotocol.io/specification/2025-11-25/basic/lifecycle),
and [tools protocol](https://modelcontextprotocol.io/specification/2025-11-25/server/tools).
It supports protocol versions `2025-11-25` and `2025-06-18`, advertises only tools,
and does not provide HTTP transport, resources, prompts, or background tasks.

## Testing installed game data

This read-only SDK demonstration accepts an explicit game installation and
checks its KEY/BIF resources, three 2DA tables, repeated lookups, dialogue table,
module RIM, creature GFF and localized creature name:

```text
sdk run "Demos\ReadGameData.cs" 1 "H:\steam\steamapps\common\swkotor"
sdk run "Demos\ReadGameData.cs" 2 "H:\steam\steamapps\common\Knights of the Old Republic II"
```

It changes only the current terminal session. It does not export files or change
the game's settings. This is a representative read check, not a validation of
every resource in an installation.

Additional subprocess tests are in `Tests`. Run from the project directory:

```powershell
python Tests\test_mcp.py
python Tests\test_mcp.py ..\Build\x64\Release\OdysseyDeveloperTerminal.exe
python Tests\test_installed_games.py --game1 "H:\steam\steamapps\common\swkotor" --game2 "H:\steam\steamapps\common\Knights of the Old Republic II"
```

These tests use Python 3.11 or later; the official-client test and installed-game
test also use the official `mcp` Python package. Python is only a test dependency.
The protocol tests cover initialization, discovery, invalid requests, state,
reset, failures, Unicode, output capture, truncation, and EOF shutdown. The game
test uses the real MCP client to exercise terminal reads and extracts copies into
an automatically removed temporary directory. It also decodes a texture and
validates a walkmesh from each installation. It checks every game file's name,
size and modification time, plus hashes of four source files, before and after.

## Extending the host

- `TerminalShell.cs`: command dispatch, help and common SDK workflows.
- `EditorCommands.cs`: adapters for the typed template editors.
- `DemoSession.cs`: state ownership, game configuration, output helpers and audio lifetime.
- `CommandLine.cs`: shared interactive/batch argument parsing.
- `SdkWorkbench.cs`: API discovery and C# demonstration compilation.
- `McpServer.cs`: stdio protocol, tool definitions, session lifetime and captured results.
- `RegressionTests.cs` / `TerminalRegressionTests.cs`: non-destructive fixtures.

Add a handler and help entry for a new friendly command, or add a demo script
without recompiling the terminal. Odyssey's compiled examples remain part of
the library and are directly available to scripts.

## Game asset browser and export

The UE 5.6 panel now browses game model/texture catalogues, searches names and
imports selected resources through the SDK. Its full terminal is under
**Advanced SDK terminal**. These commands are also available through MCP:

```text
game set 1 "H:\steam\steamapps\common\swkotor"
unreal catalog model "plc_" 0
unreal catalog texture "gizka" 0
unreal asset plc_crate model "C:\Exports\crate.gltf"
```

Catalogue pages contain up to 100 entries. `unreal catalog-json` returns the same
page as versioned JSON for the Unreal browser; normal `catalog` output is readable.
`unreal games-json` reports SDK-detected installations as versioned JSON with
`schema`, `kotor1` and `kotor2` fields. Missing installations are empty strings;
discovery does not alter the active session or saved settings. The Unreal panel
uses this automatically and follows the Content Browser's destination folder,
including Engine and mounted plugin content.
Binary MDL/MDX models export as textured **static rest-pose meshes**. Character
skeletons, animation, skin deformation and TXI shaders are not imported. PNG/glTF
exports require new filenames and an existing parent directory. A companion
`.import.json` records the game, resource, geometry counts and limitations.
Texture resolution uses Override, KEY and the highest-quality installed texture
pack. The model reader supports PC KotOR I and II layouts.

After selecting KotOR I, `sdk run "Demos\CheckBinaryModels.cs"` checks four known
sample geometries and 16 malformed-input cases entirely in memory. It writes no
files. Unreal's optional sample-import test does write new assets and a gallery;
see the Unreal integration guide before running it.
