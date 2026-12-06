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

The **Odyssey Asset Browser** provides game-folder selection, name search,
100-item catalogue pages, a destination folder and an activity report. **Props**
and **Creatures** apply the `plc_` and `c_` naming conventions; use **Models** for
other character prefixes. Connect, select a resource and click **Import selected**.
**Show assets** selects the result in the Content Browser. Save after review.

When the panel opens, the SDK detects KotOR I and II using its registry, Steam
library and common installation searches. Valid project settings take precedence;
otherwise the discovered directory is filled automatically. Detection does not
save settings or change the active SDK game. Click **Connect and browse** to connect.
The destination follows Content Browser folder changes, including Engine and
mounted plugin content. Virtual browser paths are resolved by Unreal to package
paths such as `/Engine/Ody`. You can also enter a mounted destination manually.

The C# `BinaryModel` reader converts PC KotOR MDL/MDX pairs to **textured static
rest-pose meshes**, including character geometry. Skeletons, skin deformation,
animations, inherited supermodel motion, lights, emitters, collision walkmeshes
and TXI material effects are not imported. Normals are regenerated. Materials
use base-colour images with opaque, double-sided surfaces; transparency,
lightmaps and game shaders need manual reconstruction. This is an asset-preview
workflow, not a playable-character importer.

Unreal Interchange combines transformed model parts into one static mesh and
converts glTF metres to Unreal centimetres. Each import gets a new child folder;
existing assets are not replaced. glTF/PNG and `.import.json` provenance reports
remain under `Saved/OdysseyImports` for inspection and reimport. The panel leaves
packages unsaved. **Import file...** accepts prepared glTF/PNG and local TPC/TGA/JPG textures without a game connection.

The terminal and MCP expose the same SDK conversions:

```text
game set 1 "H:\steam\steamapps\common\swkotor"
unreal catalog model "plc_" 0
unreal catalog texture "gizka" 0
unreal asset plc_crate model "C:\Exports\crate.gltf"
unreal asset C_Gizka01 texture "C:\Exports\gizka.png"
```

Output directories must exist and files must be new. Texture resolution prefers
Override, then KEY resources, then the highest-quality installed texture pack and
GUI pack. `unreal catalog-json` is the panel's bounded, versioned JSON command;
`unreal catalog` prints human-readable rows. Existing `unreal model` (ASCII input)
and `unreal texture` (local image input) commands remain available.
`unreal games-json` returns `{schema:1,kotor1:"...",kotor2:"..."}` using SDK
installation detection, with an empty string for a game that was not found.

The opt-in `Odyssey.SDK.AssetImport` automation scenario requires
`-OdysseySampleGame="<KotOR I folder>"`. It imports and saves a crate, footlocker,
astromech and Gizka under a unique `/Game/Odyssey/Samples_...` folder, creates
`OdysseySampleGallery`, and writes `Saved/OdysseySampleImports.txt`. Run this in a
separate test editor process: it creates a new map. Without that argument the
game-data import is skipped. `Demos/CheckBinaryModels.cs` verifies the four known
geometries and malformed-input rejection in memory through the terminal.

The [complete Unreal guide](../../Unreal/OdysseySDK/README.md) covers packaging, settings,
automation tests and integration limits. Native C++ APIs have source comments;
Doxygen's reference covers the C# SDK, managed client, and native adapter source.
It does not include Unreal Engine's own implementation or generated reflection code.
