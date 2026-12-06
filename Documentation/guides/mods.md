# Mod workspaces and XML manifests

SDK-developed assets live under a Game directory with this layout:

```text
Game/
  K1/
  K2/
    MOD/
      Sao/
        Rhen Var/
          mod.xml
          rnv_midlevel.mod
          mod_issue.txt
```

The general path is `Game/<K1|K2>/<type>/<author>/<mod name>/<files>`.
Type is an author-selected category, such as `MOD` or `Override`; it does not
automatically install files or select an installed game's destination directory.
Spaces in names are preserved. The Game tree remains excluded from Git and only
the Game, K1 and K2 solution folders are shown in Visual Studio.

## Build behavior

Every solution project copies local Game content beside its output, for example
`Build/x64/Debug/Game`, and creates K1 and K2 even when they are empty. Content is
enumerated during the build, so adding a mod does not require editing a project.
New source files are copied; existing destination files are preserved, including
assets authored through a built SDK host. Clean/Rebuild does not delete this tree.
This is an additive copy, not a mirror: source deletions are not propagated.

For an intentional refresh from the source Game tree, pass
`/p:OdysseyOverwriteGameFiles=true` to MSBuild. This can replace destination edits.
`/p:OdysseyCopyGameContent=false` skips staging; `OdysseyGameSourceDirectory` can
select another source Game directory. Visual Studio runs MSBuild for these projects
on each build so newly added Game files are discovered even when code is unchanged.
The Unreal packaging script also stages Game beside its bundled terminal under
`Binaries/ThirdParty/Odyssey/Game`, preserving any existing staged files. Native
plugin compilation still uses the separate Unreal packaging script.

## SDK authoring

`Odyssey.Classes.Systems.ModuleSystem.ModWorkspace` defaults to `Game` beside the
running application, regardless of the working directory. It is also exposed as
`app.Context.Mods` after initializing `clsMain`. Supply an explicit checkout Game
directory when authoring assets that should be staged by subsequent builds:

```csharp
var workspace = new ModWorkspace(@"P:\OAI\Agent\Odyssey\Odyssey\Game");
var mod = workspace.CreateMod(KotorGameVersion.Kotor2, "MOD", "My Author", "My Mod");
workspace.ImportFile(mod, @"C:\Exports\my_module.mod", "my_module.mod", "asset");
mod.Description = "A module created with the Odyssey SDK.";
workspace.SaveManifest(mod, true);
workspace.VerifyFiles(mod);
```

For files exported directly by an SDK editor, get their destination with
`workspace.GetAssetPath(mod, "my_item.uti")`, write using that editor's save API,
then call `workspace.RegisterFile(mod, "my_item.uti", "asset")` and save the
manifest. Create nested parent directories if the exporter requires them.
RegisterFile only records bytes already present; it never edits those bytes.
Re-registering a file refreshes its checksum after an intentional edit.

Use `app.Initialize(settings, workspace)` to select a workspace for an application
session. Constructors and initialization do not create directories. CreateMod
creates them explicitly and refuses to overwrite an existing manifest. ImportFile
also refuses to overwrite a file. To adopt a folder containing existing assets,
CreateMod creates just the manifest, then RegisterFile inventories each asset.

## Manifest format, version 1

Each mod has an `OdysseyMod` root with required attributes `schemaVersion="1"`,
`game`, `type`, `author` and `name`. The identity must match the enclosing folders.
An optional `version` attribute is the author's release version, independent of
the manifest format version. `Description` is free text; `Files` contains zero or
more `File` entries with `path`, `size` and `sha256`, plus an optional `role`.
Roles such as `asset` and `notes` are descriptive, not deployment instructions.

Paths are relative to the mod directory and written with forward slashes. Files
can live in subdirectories. Absolute paths, parent traversal, duplicate paths,
Windows reserved names and paths through junctions/symbolic links are rejected.
The manifest cannot list itself. XML DTDs are disabled, document size is bounded,
and unknown schema versions are rejected. SaveManifest writes atomically.

LoadManifest validates metadata and location. VerifyFiles additionally checks
every listed file's existence, size and SHA-256. It does not validate gameplay,
authenticate the author, or establish whether a module can crash the game.
Unlisted files may exist in the directory; they are not part of verification.
These manifests complement the existing `clsProject` XML project format without
changing it or automatically deploying a mod to a game installation.

## Local community example

The local Rhen Var example is `Game/K2/MOD/Sao/Rhen Var`. Its manifest inventories
the original module and issue note. The reported combat crashes remain an open
investigation; registering a manifest does not repair or modify the module.
Community files and their manifest stay in the ignored Game tree.

After building, run from the output directory:

```text
OdysseyDeveloperTerminal.exe sdk run "Demos\InspectMod.cs"
```

Or supply a Game root and a manifest relative to it:

```text
sdk run "Demos\InspectMod.cs" "P:\OAI\Agent\Odyssey\Odyssey\Game" "K2/MOD/Sao/Rhen Var/mod.xml"
```

The script verifies file integrity and reads MOD archive headers and resource counts.
It is read-only. Selftest uses disposable synthetic assets and does not
depend on community files being available in a fresh checkout.
