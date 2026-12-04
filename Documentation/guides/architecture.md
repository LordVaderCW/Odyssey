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

The library includes Windows-oriented framework dependencies, including drawing
and Windows Forms references. “Standalone library” means it does not require the
demonstration terminal or Unreal host; it is not a claim of cross-platform runtime
support or absence of all dependencies.

## Source and output layout

| Location | Contents |
| --- | --- |
| `Odyssey/` | .NET Framework 4.8 library and examples |
| `OdysseyDeveloperTerminal/` | Interactive host, MCP server, scripts and regressions |
| `Unreal/OdysseySDK/` | UE 5.6 runtime/editor plugin source |
| `Unreal/Managed/Odyssey.ManagedClient/` | Optional .NET 8 pipe client |
| `Documentation/` | Doxygen configuration, guides and generated reference/site |

SDK and terminal x64 outputs use `bin/x64/<Configuration>`. SDK x86 outputs use
`bin/x86/<Configuration>`; terminal x86 outputs retain `bin/<Configuration>`.
The Unreal packaging script deliberately stages the x86 terminal for FMOD playback.
