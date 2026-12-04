# Demonstration terminal and MCP

The terminal is both an interactive SDK demonstration and a persistent local
automation host. Its public `DemoSession` owns the selected game and loaded SDK
objects. Built-in commands use the same handlers in interactive and MCP modes.

## Interactive development

Launch `OdysseyDeveloperTerminal.exe` with no arguments. Start with:

```text
help
demo all
sdk types Resource
sdk members clsResourceManager
sdk examples Creature
help game
help unreal
exit
```

Commands are case insensitive. Quote paths containing spaces with single or
double quotes. Backslashes remain literal; double a matching quote inside a quoted
argument. Terminal game numbers are 1 and 2; `session.GameIndex` uses SDK index
0 or 1. Colour is supplementary: headings, labels and error text remain readable
in redirected plain-text output.

`exit` and `quit` dispose the session and terminate the standalone process. A
parent shell or Visual Studio console can remain visible after it exits.

## State and file writes

The session configures SDK options in memory and does not load or save global
user settings. Its built-in save/export helpers refuse existing destinations.
Loading another object or resetting a session can discard unsaved in-memory edits.

`sdk` execution and external plugins have ordinary local process/file access;
they do not inherit a sandbox or the built-in save commands' overwrite checks.
The statement runner compiles C# 4 for the terminal process architecture and
exposes `session` and `args`, with SDK namespaces imported.

Use [the complete terminal guide](../../OdysseyDeveloperTerminal/README.md) for the exact command
forms, scripts, exit codes and available regressions. Its `Demos` directory holds
short executable examples, including game-data reads and Unreal preparation.

## MCP transport

Start the executable with `--mcp` from a client. Communication is newline-delimited
JSON-RPC over private standard input/output; no network port or separate service
is required. Standard output is reserved for protocol messages. Supported protocol
versions in this source are `2025-11-25` and `2025-06-18`.

| Tool | Argument | Behaviour |
| --- | --- | --- |
| `terminal_help` | Optional `topic` | Returns command help |
| `terminal_execute` | `command` | Runs a command against the persistent session |
| `terminal_reset` | None | Discards the current session and creates a fresh one |

Inspect the tool result's success/error fields and text; a valid JSON-RPC response
does not necessarily mean that the requested SDK command succeeded. Use
`tools/list` from the running host as the authoritative tool schema.

The server limits a request to 1 MiB, command text to 32,768 characters, and each
captured output stream to 65,536 characters. Truncation is reported. Avoid treating
terminal output as an unlimited data export channel; extract files explicitly.

The optional `Odyssey.ManagedClient` .NET 8 project owns a child host and serializes
its requests. It is useful for a modern managed application that needs to keep
the .NET Framework SDK in a separate process. It is not required by the native
Unreal adapter. See its generated API reference for connection, execution,
cancellation and disposal methods.
