# Odyssey SDK

C# 4 / .NET Framework 4.8 SDK for KotOR and KotOR II resources, with typed editors,
a compiled example library, demonstration terminal, MCP interface, and UE 5.6
editor/Blueprint integration. Open `Odyssey.sln` in Visual Studio 2022.

The SDK is UI-independent: it has no Windows Forms dependency. Image operations
retain `System.Drawing`. SDK namespaces follow their physical folders, with
editors under `Odyssey.Classes.Systems.Editor.<Subsystem>`; see the
[namespace migration table](Documentation/guides/architecture.md#namespace-organization-and-migration)
when updating consumers of older binaries.

- [Developer documentation](Documentation/index.md)
- [Getting started](Documentation/guides/getting-started.md)
- [Terminal guide](OdysseyDeveloperTerminal/README.md)
- [Unreal plugin guide](Unreal/OdysseySDK/README.md)
- [Licence](LICENSE) and [third-party notices](THIRD-PARTY-NOTICES.md)

Generate searchable Doxygen HTML documentation from source:

```powershell
.\Build-Documentation.ps1
```

Open `Documentation/_doxygen/html/index.html`, or add `-Open` to the command.
The build restores a checksum-verified portable Doxygen 1.18.0 when needed.
See [documentation maintenance](Documentation/guides/documentation.md).
This pipeline parses C# and native adapter source; it does not build SDK binaries.

Copyright © 2026 LordVaderCW. GNU GPL version 3 only; retained third-party notices
and explicitly recorded provenance gaps apply.
