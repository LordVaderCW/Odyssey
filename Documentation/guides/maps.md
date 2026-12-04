# Map databases: XML and legacy BFD

`clsMapInfoCreator` creates map metadata, `clsMapInfoSerializer` reads and writes
the XML representation, and `clsMapInfoStatus` combines metadata with available
map files under an application root.

The default status loader prefers the creator's XML database when it exists. It
falls back to legacy `MapInfo.bfd` when XML is absent. If neither exists, its
default path points to the XML location. Assigning `MapInfoFilePath` explicitly
turns off this discovery until `ConfigureApplicationRoot` is called again.

`clsMapInfoStatus.ReadMapInfoFile` detects XML or legacy BFD by content, rather than
trusting the extension. Use this compatibility entry point when either format
may be supplied. `clsMapInfoSerializer.Load` is the XML-only reader.

```csharp
using Odyssey.Classes.Systems.MapSystem;

// legacyOrXmlPath must be a trusted map database.
MapInfo map = clsMapInfoStatus.ReadMapInfoFile(legacyOrXmlPath);
clsMapInfoSerializer.Save(newXmlPath, map);
```

Legacy BFD uses `BinaryFormatter` compatibility handling and must only be read
from trusted sources. XML is the preferred format for newly written databases.
The XML reader prohibits DTD processing, disables the XML resolver, and applies
a document-size limit. XML stream overloads leave the supplied stream open.

The file-based XML writer validates the map, writes a temporary file in the
destination directory, flushes it, and replaces or moves it into place. **It can
replace an existing XML file.** Choose a new output path for a migration copy.
Loading a BFD does not automatically rewrite or remove it.

Metadata presence and map-file availability are separate. Use `RefreshStatus`
after changing the map files, and inspect the status entries for missing,
available, or unsupported maps. Changing the application's root resets the
default database and map-directory locations.
