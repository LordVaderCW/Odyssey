# Unreal Engine 5.6 integration

The UE 5.6 plugin provides editor tools and asynchronous Blueprint access. C#
`.Build.cs` files supply Unreal build rules. A small native adapter calls the C#
SDK through the terminal's MCP pipe interface.

Unreal remains Win64. The packaged terminal is x86 so the supplied FMOD library
can run in the child process. Odyssey parsing and editing remain in C#; Unreal
does not load `Odyssey.dll` or `fmodex.dll` into its own address space.

## Build and install

From the solution root, when ready to build:

```powershell
.\Unreal\BuildPlugin.ps1 -EngineDirectory 'E:\Epic Unreal Engine\UE_5.6'
```

This builds and stages the x86 SDK host and packages the native plugin. The output
is `Unreal/Build/OdysseySDK`. Copy the whole plugin directory into your Unreal
project's `Plugins` directory, enable it, and restart the editor. Do not substitute
a source-only folder for a packaged plugin. The solution folder exposes native
source for editing; ordinary C# solution builds do not compile the Unreal adapter.

The terminal's `unreal status`, `unreal project`, `unreal install`, and
`unreal workflow` commands inspect setup, install an existing packaged plugin,
or print the build steps. Use `help unreal` for arguments. Installation refuses
an existing destination; it does not rebuild the package automatically.

## Editor and Blueprint workflows

Open **Tools > Odyssey SDK** and configure directories under **Project Settings >
Plugins > Odyssey SDK**. The editor panel and Blueprint callers share one session
per Unreal process, including PIE instances.

Chain **Configure Odyssey Game** → **Execute Odyssey Command** from the
**Completed** output. Handle **Failed** separately. Results carry success, exit
code, output, error and truncation information. Use **Reset Odyssey Session** to
discard loaded state. Quote command arguments with the subsystem's quoting helper.

Requests execute in order on a worker thread; completion returns on the game
thread. This is a tooling/data API, not a per-frame gameplay call. There is a
64-request pending limit. Timeouts or transport failures invalidate the session;
disconnect before reconnecting. Disconnect discards unsaved SDK state.

**Import texture** creates a new unsaved asset and retains a conversion PNG under
`Saved/OdysseyImports` for reimport. Material/TXI reconstruction is outside the
current importer. Terminal `unreal model` and `unreal texture` prepare SDK exports.

The [complete Unreal guide](../../Unreal/OdysseySDK/README.md) covers packaging, settings,
automation tests and integration limits. Native C++ APIs have source comments;
Doxygen's reference covers the C# SDK, managed client, and native adapter source.
It does not include Unreal Engine's own implementation or generated reflection code.
