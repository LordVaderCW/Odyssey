# Odyssey SDK

C# 4 / .NET Framework 4.8 SDK for KotOR and KotOR II resources, with typed editors,
a compiled example library, demonstration terminal, MCP interface, and UE 5.6
editor/Blueprint integration. Open `Odyssey.sln` in Visual Studio 2022.

Run `./Build.ps1` to build the desktop applications as x86 Release. The current
desktop output is `Build/x86/`, including `OdysseyLipSync.exe`,
`OdysseyDesktop.exe` and `OdysseyDeveloperTerminal.exe`. Debug uses the same
application directory; compiler state remains separate in `Build/obj/`.
In Visual Studio, select the solution's **x86** platform. Other platforms remain
available only when explicitly selected. The external Unreal Engine preview
continues to run as a separate Win64 process in `Build/Unreal/FacePreviewHost`.
Saved dialogue workspaces in `Build/Presentations` and processing environments
in `Build/Tools` are data/dependencies, not alternate desktop builds.

The SDK is UI-independent: it has no Windows Forms dependency. Image operations
retain `System.Drawing`. SDK namespaces follow their physical folders, with
editors under `Odyssey.Classes.Systems.Editor.<Subsystem>`; see the
[namespace migration table](Documentation/guides/architecture.md#namespace-organization-and-migration)
when updating consumers of older binaries.

- [Offline SDK reference](Documentation/html/index.html)
- [Developer guides](Documentation/index.md)
- [Getting started](Documentation/guides/getting-started.md)
- [Terminal guide](OdysseyDeveloperTerminal/README.md)
- [Unreal plugin guide](Unreal/OdysseySDK/README.md)
- [Licence](LICENSE) and [third-party notices](THIRD-PARTY-NOTICES.md)

The searchable HTML documentation is pre-generated and included in this repository.
After cloning or downloading the repository, open `Documentation/html/index.html`
in a browser. Keep the entire `Documentation/html` directory together: its search,
navigation, styles and source reference work offline without installing tools,
building the SDK or starting a web server. Desktop builds also include this directory
beside the application. See [using the documentation](Documentation/guides/documentation.md).

Copyright © 2026 LordVaderCW. GNU GPL version 3 only; retained third-party notices
and explicitly recorded provenance gaps apply.
