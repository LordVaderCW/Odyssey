# Getting started

## Choose the host

Reference the `Odyssey` project from a .NET Framework 4.8 application, or reference
the matching `Odyssey.dll` build and deploy its dependencies. Match the SDK and
application platform. Use x86 when FMOD playback is required; x64 is supported
for the other SDK workflows. `FMODCL.dll` is the managed wrapper; `fmodex.dll` is
the native x86 library and is not a .NET or COM reference.

Visual Studio 2022 needs the .NET desktop development workload and .NET Framework
4.8 targeting pack. The solution's `.vsconfig` records the tooling requirements.
The optional managed pipe client is a separate .NET 8 project; it does not change
the SDK's framework target.

## Read a resource without changing saved settings

This C# 4 example configures paths in memory, reads `appearance.2da`, and reports
its size. Replace the example installation path with your own. It does not write
game data or call `SaveSettings`.

```csharp
using System;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Global.Settings;

public static class ReadAppearance
{
    public static void Run(string kotorDirectory)
    {
        Options settings = new Options();
        settings.defaultKotORLocation = kotorDirectory;
        settings.bUseOverrideFiles = true;

        using (clsMain sdk = new clsMain())
        {
            sdk.Initialize(settings);
            if (!sdk.GetGame(0).IsAvailable)
                throw new InvalidOperationException("The game directory must contain chitin.key.");

            byte[] bytes = sdk.GetGameResource(0, "appearance", "2da");
            if (bytes == null)
                throw new InvalidOperationException("appearance.2da was not found.");

            Console.WriteLine("Read {0} bytes.", bytes.Length);
        }
    }
}
```

`Initialize(Options)` creates the application context, resource manager, and
extractor. It does not require both games to be installed. `IsAvailable` checks
for `chitin.key`; it is not a full validation of every game archive.

The parameterless `Initialize()` obtains settings through `UserSettings`.
Choose the explicit overload for a host that controls its own configuration.
`SaveSettings()` explicitly persists the current settings. Game contexts capture
installation paths during initialization; reinitialize with new settings when
switching installations rather than only changing an `Options` field.

## Index conventions

| Interface | KotOR | KotOR II |
| --- | --- | --- |
| SDK `version` / `gameIndex` arguments | `0` | `1` |
| Terminal `game use` commands | `1` | `2` |

Resource references such as `appearance` do not include a directory or extension.
Supply the type separately, for example `"2da"`. The resource registry converts
extensions to numeric resource type IDs when an API requires them.

## Lifetime and errors

Keep one initialized `clsMain` for related work to reuse catalogue caches. Use
`using` or call `Dispose` when finished. A disposed instance cannot be initialized
again. APIs requiring initialization reject an uninitialized or disposed instance.

Read methods may return `null` when a resource does not exist; do not pass that
result directly to a parser. Invalid arguments, absent installations, malformed
data, and I/O failures can throw exceptions. See [errors](troubleshooting.md).
Shared mutable editors and application sessions do not have a general thread
safety guarantee; serialize their use in your host.

## Learn from the examples

`Odyssey/Examples/FunctionLibrary.cs` is part of the shipped assembly. Its methods
show workflows across the SDK and appear in the generated reference. Other
example files include smaller demonstrations; some historical examples are
commented-out source and are not callable APIs. Paths in examples are illustrative.
Methods that save, extract, install, or execute tools have real side effects when
called. Review the chosen method before running it against original data.
