# Odyssey SDK

![Odyssey SDK](../Odyssey/Resources/Branding/OdysseySDKLogo.png)

Logos and executable icons are available through the [SDK branding resources](guides/branding.md).

Odyssey is a standalone C# library for working with Knights of the Old Republic
and Knights of the Old Republic II resources. It includes resource catalogues,
binary readers and writers, typed editors, model and image conversion, map
metadata, an external-tool plugin system, and a compiled example library.

The SDK and demonstration terminal target **.NET Framework 4.8**, retain the
**C# 4** language level, and use **Visual Studio 2022**. Standalone applications
can use x64 or x86. The bundled FMOD playback backend requires x86.

## Start developing

[Developer guide](guides/index.md) — concepts, workflows, integrations and reference help.

1. [Initialize the SDK and read a game resource](guides/getting-started.md).
2. [Understand the architecture and choose an API](guides/architecture.md).
3. [Browse the API reference](api/index.md) and the compiled examples.
4. [Use the terminal and MCP interface](guides/terminal-mcp.md) to explore operations.
5. [Integrate with Unreal Engine 5.6](guides/unreal.md).

## Workflows

| Task | Guide |
| --- | --- |
| Find, read, or extract resources | [Resources and caching](guides/resources.md) |
| Edit GFF resources, tables, and dialogue | [Editing and saving](guides/editing.md) |
| Read legacy BFD or XML map databases | [Maps](guides/maps.md) |
| Work with models, textures, and audio | [Media](guides/media.md) |
| Add external tools without recompiling Odyssey | [SDK plugins](guides/plugins.md) |
| Read the offline reference and understand its coverage | [Using the documentation](guides/documentation.md) |
| Review ownership and dependency information | [Licensing](guides/licensing.md) |

The original source is copyright © 2026 LordVaderCW and licensed under GNU GPL
version 3 only. Existing third-party attribution remains in place. Missing
upstream information is called out in source and in the third-party notices.

This documentation describes the source checkout. Older packaged binaries may
use earlier namespaces; see the [namespace migration table](guides/architecture.md).
Build and regression commands are in the [terminal guide](../OdysseyDeveloperTerminal/README.md).
