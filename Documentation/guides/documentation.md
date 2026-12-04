# Build and maintain the documentation

## Toolchain

The site uses [Doxygen](https://www.doxygen.nl/), pinned to the official portable
Windows x64 release **1.18.0**. `Documentation/Doxyfile` defines the source inputs,
HTML/XML output, search, source browser and Unreal macro handling.
`DoxygenLayout.xml` defines navigation; `Styles/odyssey.css` supplies Odyssey's
typography and spacing. The site includes a light/dark mode switch.

From the solution root, with VS2022 installed for the source-comment audit:

```powershell
.\Build-Documentation.ps1
.\Build-Documentation.ps1 -SkipRestore -Open
```

The first run downloads Doxygen into the ignored `.tools/doxygen/1.18.0` directory
and checks its ZIP against the SHA-256 published on the official download page.
It does not install globally or change PATH. Later runs use the cached tool;
`-SkipRestore` prohibits downloading. To use your own installation:

```powershell
.\Build-Documentation.ps1 -DoxygenPath 'C:\Program Files\doxygen\bin\doxygen.exe' -Open
```

The generated entry point is `Documentation/_doxygen/html/index.html`. Open it
directly in a browser, including its local search and navigation. XML reference
data is under `_doxygen/xml`, and `OdysseySDK.tag` supports cross-project linking.
No web server, Python, Node.js or .NET tool package is required to generate HTML.
The optional Roslyn coverage audit uses VS2022's C# script runner.

The build script checks comments and invokes Doxygen directly on source. It does
**not** compile the SDK or Unreal plugin, restore project dependencies, or run
examples. Native adapter macros are expanded only for documentation. Doxygen's
own warnings are saved to `Documentation/_reports/doxygen-warnings.log` and fail
the documentation build. The public SDK and examples remain unchanged at runtime.

## IDE XML documentation

The SDK, terminal and managed client projects emit their companion XML
documentation when you build them normally. Distribute the XML next to the
matching assembly to make its reference comments available to IDE consumers.
Do not pair an old DLL with XML generated from a different source revision.

Doxygen reads the same XML-style comments directly from C# source; no prebuilt
assembly or companion XML file is required for site generation. Keep these
comments for Visual Studio consumers as well as Doxygen. Generated `_doxygen`
output and coverage reports are ignored by Git. Edit source comments or guide
Markdown; do not hand-edit generated reference pages. The previous DocFX
configuration has been replaced; `_site` and `api/*.yml` are obsolete output from
that earlier generator and are not used by this pipeline.

## Coverage and known gaps

The documentation pass adds XML summaries to active C# type/member declarations,
including private implementation members and the compiled examples. Callable
members receive parameter and return tags. Existing documentation is retained
and core entry points have more detailed usage contracts. File headers identify
copyright and licence information; unknown third-party provenance is explicit.

Broad reference coverage is not the same as a fully reviewed behavioural
specification. Source-derived descriptions identify operations and signatures;
some legacy overloads still explicitly say that return conditions or stream
ownership are **not yet documented**. Units, boundary values, threading and
side effects should only be promised after inspection and verification. The
guides document supported workflows and material distinctions across hosts.

Run the source-only check independently:

```powershell
.\Documentation\Tools\Test-Documentation.ps1
```

It reports coverage and invalid/missing tags in `Documentation/_reports/coverage.txt`
and lists marked gaps in `contract-gaps.tsv`. It does not execute examples or
regression tests. Native adapter comments, script comments and top-level terminal
snippets are outside the C# member count. Doxygen also documents the native Unreal
adapter, including its Blueprint action and subsystem APIs. External engine and
framework implementation sources are not bundled into this reference. Test
runners, copied binaries and generated build directories are excluded as inputs.

Doxygen 1.18 does not recognize the .NET 8 client's positional `OdysseyResult`
record. A narrowly scoped input filter derives a labelled class-shaped projection
from its actual signature and comments. The reference includes its constructor,
positional properties and explicitly declared members; compiler-generated record
equality, deconstruction and cloning members are not enumerated. The source
browser labels this projection. No source file or SDK behaviour is changed.

To run Doxygen independently of the optional Roslyn audit, use the solution root
as the working directory and run `doxygen Documentation/Doxyfile`. You can also
open `Documentation/Doxyfile` in Doxywizard and set its working directory to the
solution root. Graphviz is optional; built-in class diagrams do not require it.

## Comment standard for new code

Write the caller's contract, not only a restatement of the member name:

```csharp
/// <summary>Reads a resource from the selected game's KEY/BIF catalogue.</summary>
/// <param name="gameIndex">0 for KotOR; 1 for KotOR II.</param>
/// <param name="resRef">The resource reference without a directory or extension.</param>
/// <returns>The resource bytes, or null when no matching resource exists.</returns>
/// <remarks>Does not write game files. Retain the manager to reuse its catalogue cache.</remarks>
```

For each applicable member, document parameter units/ranges/null handling,
return meaning and absence behaviour, ownership and disposal, writes/overwrite
policy, exceptions, cancellation/progress and threading. Use `<paramref>`, valid
`<see cref>` references and `<example>` where useful. Escape XML special characters.
Record a missing contract explicitly rather than guessing it.

Use a normal comment for local functions and statement snippets, and `/** ... */`
Doxygen comments for native adapter functions. Doxygen supports the existing
`summary`, `param`, `returns`, `remarks` and `exception` tags. When a literal
backslash appears inside an XML documentation comment, encode it as `&#92;` to
avoid interpreting it as a Doxygen command. Keep example paths illustrative and clearly
identify examples that save files or start processes. Preserve third-party headers.

The guide and reference generation were checked independently of the SDK's
Debug/Release builds, which remain for the project owner to verify.
