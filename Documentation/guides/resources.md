# Resource lookup, extraction, and caching

`clsResourceManager` reads resource bytes. `clsResourceCatalog` indexes archive
metadata, and `clsResourceExtractor` writes selected resources to disk.

## Lookup order

`GetGameResource(version, resRef, type)` validates the resource name, resolves its
type, and requires an available game installation. When `Options.bUseOverrideFiles`
is true, it first checks the installation's Override directory for the canonical
extension. If that file is absent, it falls back to the game's KEY/BIF catalogue.
This is not a complete game-engine module/resource precedence resolver. Open a
particular RIM or ERF archive explicitly when you need that archive's resource.

`GetBIFFResourceData` reads the KEY/BIF route directly. The template-BIF overload
applies the catalogue's template filter. `GetArchiveResource` supports archive
entry indexes or resource reference/type lookup. Inspect each overload's return
value before parsing it; a missing lookup may return `null`.

## Cache lifetime

Reuse the same manager for repeated lookups. The catalogue caches parsed KEY,
BIF, and archive indexes and lookup dictionaries. It does not cache payload bytes
or hold archive file handles open between reads.

The file stamp includes length, last-write time UTC and creation time UTC. A stamp
change causes the relevant index to be rebuilt. If another tool rewrites a file
while preserving those values, call:

```csharp
sdk.Resources.ClearCache();
```

Clearing the cache does not remove files or modify game data. Metadata checks
still cost filesystem work; the cache avoids repeatedly parsing entire catalogues.
No general concurrency contract is provided for a shared mutable host session.

## Write an extracted copy with overwrite protection

```csharp
using Odyssey.Classes.Systems.Resources;

// sdk is an initialized clsMain; outputPath is a new destination chosen by the host.
byte[] data = sdk.GetGameResource(0, "appearance", "2da");
if (data == null)
    throw new System.IO.FileNotFoundException("appearance.2da was not found.");

clsResourceExtractor.WriteByteArray(outputPath, data, false);
```

`overwrite: false` uses `FileMode.CreateNew`, so an existing file causes an I/O
failure. `true` uses `FileMode.Create` and can replace existing content.
`clsMain.WriteByteArray` uses overwrite mode; it is not the protected overload.
Create the parent directory first when using `WriteByteArray` directly.

For batches, `Extract` accepts catalogue entries, an output directory, overwrite
policy, a cancellation token and `Action<int, string>` progress callback. The
callback receives the count written and the output path after each successful
write. Cancellation is checked between entries. Already written files remain if
a later entry fails or cancellation is requested; extraction is not a transaction.

Archive offsets and lengths are checked before payload reads. This does not make
all downstream format parsers tolerant of damaged input. Handle parsing failures
and keep original resources separate from edited output.
