# Extend Odyssey with external tools

The SDK plugin system is separate from the Unreal Engine plugin. It describes
external programs through manifests and command settings, so a developer can add
resource operations without recompiling `Odyssey.dll`.

`clsPluginManager` loads installed and available plugin registries, resolves
manifests, finds resource/action handlers, and runs configured commands.
`clsPluginDefinition` holds metadata and layout; `clsPluginHandle` maps an
extension and action to a command section; `clsPluginCommand` controls execution.

## Manifest shape

This is a minimal illustrative manifest for a tool **you supply**, not an included
converter. The executable must actually implement the arguments in `command.ini`.

```xml
<Plugin>
  <Id>example-tool</Id>
  <Name>Example resource tool</Name>
  <Author>Your name</Author>
  <Version>1.0</Version>
  <Type>ExternalTool</Type>
  <Enabled>True</Enabled>
  <CommandIni>command.ini</CommandIni>
  <Layout>
    <Folder name="app">app</Folder>
    <Folder name="config">config</Folder>
    <Folder name="runtime">runtime</Folder>
    <Folder name="tools">tools</Folder>
  </Layout>
  <Handles>
    <Resource extension="ncs" action="decompile" command="Command"
              description="Decompile a script using the supplied tool" />
  </Handles>
  <Files>
    <File required="True">app\ExampleTool.exe</File>
    <File required="True">command.ini</File>
  </Files>
</Plugin>
```

```ini
[Command]
Executable={app_dir}\ExampleTool.exe
Arguments="{input}" "{output}"
WorkingDirectory={plugin_dir}
OutputMode=File
OutputExtension=.nss
CaptureStdOut=True
CaptureStdErr=True
TimeoutMS=15000
WaitForExit=True
ShowWindow=False
OverwriteOutput=False
SuccessExitCode=0
TreatStdErrAsFailure=False
```

Command tokens include the plugin layout directories, input/output paths,
resource name/type/action and several model sidecar paths. Unknown tokens are
rejected by token expansion. Match token spelling and command-section names to
the manager's API; use the reference and existing examples when adding a new tool.

## Load and inspect a definition

```csharp
using Odyssey.Classes.Systems.PluginSystem;

clsPluginManager manager = new clsPluginManager(pluginsDirectory);
clsPluginDefinition definition = manager.LoadPluginDefinition(manifestPath);
bool filesPresent = manager.ValidatePluginFiles(definition);
bool handlesNcs = definition.SupportsResource("ncs", "decompile");
```

Loading a manifest directly does not install it into the registry. Installed
discovery uses `InstalledPlugins.xml`; available downloads use
`AvailablePlugins.xml`. `ReloadPlugins` refreshes the manager's lists. Review the
installation and execution overloads before invoking them: those operations can
create directories, download packages, launch processes and write output.

## Execution contract

Command settings determine waiting, capture, timeout and success exit code. The
default command object permits output replacement; set `OverwriteOutput=False`
when replacement is not intended. Progress events belong to the operation and
must be marshalled by a UI host if necessary. External programs run with the
host user's normal permissions; the plugin system is not a sandbox.

Compatibility fields are metadata. A complete enforcement matrix for every
framework/platform/version field has not yet been documented. Confirm the actual
tool architecture and runtime prerequisites before distribution. Preserve that
tool's own copyright and licence independently of Odyssey's source licence.
