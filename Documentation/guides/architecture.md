# Architecture and API map

Odyssey separates application configuration, resource discovery, file-format
objects, and higher-level editing. The terminal and Unreal integration are hosts
of the SDK; the SDK can also be used directly by another .NET Framework program.

```text
Your application / demonstration terminal
    clsMain + Options
        OdysseyContext -> OdysseyGameContext (one per game)
        clsResourceManager -> clsResourceCatalog
        clsResourceExtractor
    Format readers and writers -> typed editors / conversion systems
    External-tool plugin manager

Unreal editor / Blueprints (Win64)
    Native adapter -> private stdio pipes -> terminal --mcp (x86)
        Odyssey.dll -> FMODCL.dll -> fmodex.dll (playback only)
```

| Area | Entry points / namespace | Responsibility |
| --- | --- | --- |
| Application | `Global.Application.clsMain`, `OdysseyContext`, `OdysseyGameContext` | Settings, game selection, shared services |
| Settings | `Global.Settings.Options` | Host-supplied paths and options |
| Resource lookup | `Systems.Resources.clsResourceManager`, `clsResourceCatalog` | KEY/BIF and archive indexes, override lookup, byte reads |
| Extraction | `Systems.Resources.clsResourceExtractor` | Explicit output files, cancellation and progress |
| Resource types | `Global.Shared.clsResourceTypeRegistry` | Extension / numeric type conversion |
| Formats | `Systems.FileFormats` | GFF, 2DA, ERF, RIM, and game resource structures |
| Editors | `Systems.Editor` and its child namespaces | Typed fields, validation, save and reset workflows |
| Dialogue | `Systems.Dialogue`, `Systems.Editor.Dialogue` | TLK strings and DLG editing |
| Maps | `Systems.MapSystem` | XML/BFD map metadata and availability |
| Models | `Systems.ModelSystem` | Geometry, animation, extraction, preview and export |
| Images | `Systems.Texture`, `Systems.Editor.Images` | Texture decoding and image editing |
| Audio | `Systems.SoundSystem` | Sound resources, sound sets and FMOD playback |
| Extensions | `Systems.PluginSystem`, `Systems.ScriptSystem` | External-tool manifests, execution and script tooling |
| Examples | `Odyssey.Examples` | Compiled implementation examples |

Namespace names in the table are relative to `Odyssey.Classes`, except examples.
Use the reference tree for the exact namespace and overload of a type.

## Choose the right level

Use `clsMain` when your host needs game paths and resource lookup. A format class
can often be constructed directly from bytes when your application already owns
the input. Choose a typed editor when you need resource-specific field names,
validation, or localization support. Use the extractor when you need an explicit
overwrite policy for files written from resource bytes.

The SDK is UI-independent and has no Windows Forms reference or imports.
`System.Drawing` remains necessary for image decoding, conversion and geometry
types; it does not require a Windows Forms host. Other retained references are
`System`, `System.Core`, `System.Data`, `System.Xml`, `System.Web.Extensions`
(JSON serialization), and the managed FMOD wrapper. The terminal additionally
uses `Microsoft.CSharp` for its C# 4 script compiler. The SDK still targets
Windows/.NET Framework 4.8; UI independence does not imply cross-platform support.

## Namespace organization and migration

SDK namespaces match folders beneath `Odyssey/`. All editor classes and editor
settings live beneath `Odyssey.Classes.Systems.Editor` and the matching subsystem
folder. Format/data classes such as `clsDLG` and `DLGConvListNode` remain in
`Odyssey.Classes.Systems.Dialogue`.

Update imports and fully qualified type names when moving from older binaries:

| Types | Previous namespace | Current namespace |
| --- | --- | --- |
| `clsDialogueEditor`, `DialogueEditorChangeType`, `DialogueEditorEventArgs`, `DialogueNodeCapabilities`, `DialogueRootSettings`, `DialogueStuntEntry` | `Systems.Dialogue` | `Systems.Editor.Dialogue` |
| `ModuleEditorProjectOptions`, `ModuleEditorProjectSettings` | `Systems.ModuleSystem` | `Systems.Editor.Modules` |
| `RIMKeyEntry` | `Systems.FileFormats` | `Systems.Resources` |
| `TextureBatchResult`, `TextureExtractionProgress`, `TextureExtractionResult`, `TextureContainerType`, `TextureResourceEntry` | `Systems.FileFormats.Media` | `Systems.Texture.Extraction` |
| `ClassName` (compiled template) | `Odyssey` | `Odyssey.Templates` |

`Systems.*` entries are relative to `Odyssey.Classes`. Public member names,
parameters and behavior are retained; the relocated types have new fully
qualified identities, so dependent assemblies must be recompiled. Stored
assembly-qualified type names and binary serialization payloads referring to
old namespaces need migration. Module-project XML retains its existing root
element and format. The .NET 8 managed client and Unreal build rules are separate
from this namespace cleanup.

## Source and output layout

| Location | Contents |
| --- | --- |
| `Odyssey/` | .NET Framework 4.8 library and examples |
| `OdysseyDeveloperTerminal/` | Interactive host, MCP server, scripts and regressions |
| `Unreal/OdysseySDK/` | UE 5.6 runtime/editor plugin source |
| `Unreal/Managed/Odyssey.ManagedClient/` | Optional .NET 8 pipe client |
| `Documentation/` | Readable guides and the pre-generated offline reference in `html/` |
| `Game/K1/`, `Game/K2/` | Local SDK-authored assets grouped by type, author and mod name; excluded from Git |

All managed projects share `Build/<Platform>/<Configuration>` at the solution
root, with compiler and NuGet intermediates isolated under `Build/obj/<Project>`.
The optional .NET 8 projects use AnyCPU for the x86 and Any CPU solution configurations.
Packaged Unreal plugins and test hosts use `Build/Unreal`. The `Build` tree is Git-ignored.
The Unreal packaging script deliberately stages the x86 terminal for FMOD playback.
Managed builds stage the Game tree beside their binaries and preserve existing
destination assets. `OdysseyContext.Mods` provides the SDK authoring workspace;
see [mod workspaces and XML manifests](mods.md).
