# Building and using the documentation

The repository contains the Markdown guides and the inputs for the searchable
API reference. Generated HTML stays outside Git to keep source checkouts small.
On Windows, with PowerShell and Python 3 available, run from the repository root:

```powershell
./Build-Documentation.ps1
```

The script restores checksum-verified Doxygen 1.18.0 locally, generates the
reference, fixes its offline search, and publishes it to `Documentation/html`.
Use `-DoxygenPath` for an existing Doxygen executable or `-SkipRestore` when the
portable tool is already installed. Add `-CheckCoverage` to run the strict C#
comment audit (requires Visual Studio 2022 and fails on existing coverage gaps).

Open `Documentation/html/index.html` in a browser. No web server or network is
needed to read the generated reference. Desktop builds include the HTML when
it exists; generate it before building a distribution that needs offline help.

Keep the entire `html` directory together when copying or distributing it. Its
pages, search index, scripts, images and styles are local files; opening just a
copied `index.html` without those companion files will not provide a working
reference. External project and attribution links require an internet connection.

## Finding an API or example

- Start with the [developer guide](index.md) for initialization, game selection,
  resource access and editing workflows.
- Use the search box to find a type or member by name, such as
  `clsResourceManager` or `FunctionLibrary`.
- Browse **API reference**, **Namespaces** or **SDK areas** to explore related
  operations. **Source browser** shows the source used for this snapshot.
- The compiled `Odyssey.Examples.FunctionLibrary` reference includes example
  methods. Review their paths and any file writes before running an example.
- Use the light/dark switch to change the reference's appearance.

The readable Markdown guides are also included in `Documentation/guides` for
repository browsing and the Desktop documentation viewer. The HTML snapshot
contains the full generated API and source reference. Desktop builds copy the
published files; they do not regenerate the site.

## IDE XML documentation

SDK binary distributions should retain the companion XML documentation next to
the matching assembly. Visual Studio uses these comments for API help. The SDK,
terminal and managed client projects emit this XML during their normal builds;
reading the HTML reference requires neither the binaries nor a build.

Use documentation from the same release as your SDK. Older binaries can have
different namespaces or members; see the
[namespace migration table](architecture.md#namespace-organization-and-migration).

## Coverage and known gaps

The reference includes the C# SDK, compiled examples, terminal session API,
optional .NET 8 managed client and native Unreal adapter. Framework and Unreal
Engine implementation sources and build output are excluded.

The source-comment audit on 9 December 2026 inspected 384 C#
files and 17,751 declarations. It found 3,011 missing or invalid documentation
tags and 2,221 explicitly marked contract gaps. This is a published reference to
the current source, not a claim that every member has complete documentation.

Broad API coverage does not imply a fully reviewed behavioural specification.
Some legacy overloads explicitly say that return conditions or stream ownership
are **not yet documented**. These entries identify remaining contract gaps;
they do not promise unrestricted inputs or an absence of side effects. The
guides explain supported workflows and important differences between hosts.

The .NET 8 client's positional `OdysseyResult` record is shown through a labelled
documentation projection because Doxygen 1.18 does not parse that declaration
directly. Its constructor, positional properties and explicitly declared members
are included; compiler-generated equality, deconstruction and cloning members
are not enumerated. This projection does not change the SDK source or behaviour.

Copyright and third-party notices are retained in the reference. See
[licensing and attribution](licensing.md) for the applicable records and remaining
provenance gaps. Regenerate the reference when APIs or guides change. Generated
HTML can accompany binary distributions without being committed to the repository.
