# Odyssey Desktop

Windows Forms host for the Odyssey SDK, targeting .NET Framework 4.8.

Build `Odyssey.sln` with Debug/Release and x64/x86. The desktop references
`Odyssey.csproj`, so Visual Studio builds and copies the matching SDK automatically.
Outputs follow the shared solution setting: `Build/<Platform>/<Configuration>/`.
The legacy Any CPU desktop configuration targets x86, matching the SDK's legacy
configuration. Choose x86 for the supplied native FMOD playback library.

## Current integration status

`OdysseyMainForm` now creates a shared
SDK session and connects the resource browser, search box, selection properties,
export, game launch preparation, output/error panels, recent projects and embedded
terminal. Its designer layout and independent editor windows are preserved.

Dragging a window edge suspends layout until the handle is released. Contents
keep their existing bounds during the drag, then fit the final window size on
release. The main window and its registered editor/tool windows share this behavior. Door and
placeable previews reuse their cached image while their preview panel changes
size, then render the model at the final dimensions. Moving, cancelling a resize,
minimizing/restoring and closing a window release any pending layout work.

All 37 forms have completed their sequential designer and SDK integration passes,
including resource editors, project/game configuration, import/extract, archive and
conversion tools, compilation/validation, terminal, diagnostics, preferences and Help.
See [FORM_INTEGRATION.md](FORM_INTEGRATION.md) for each form's implemented behavior,
workflow tests and capability limits. Automatic recovery/workspace restoration,
network MCP and automatic installation remain explicitly documented future features.

Desktop settings use the SDK `Options` XML format at
`%LocalAppData%/OdysseyDesktop/settings.xml`. Recent project paths are stored in
`recent-projects.xml` beside it. Missing settings start an empty session; invalid
settings are reported and preserved. **Game > Configure** registers multiple
installations, selects a default for each game and saves all designer fields in
SDK `GameInstallationProfile` settings. Apply updates the live SDK; Cancel discards
unapplied edits. Auto-detection reads supplied roots, registered installations and
Steam libraries. Resource and full installation validation distinguish missing
required files from optional folders. Reports export as TXT, CSV or XML.

Custom KEY/BIF, module, Override, talk-table and media paths are exposed by the SDK
game context. Launch uses the configured executable, working directory, arguments
and validation preference. Process monitoring/minimise/restore are handled by the
desktop. Opening the game INI uses Notepad and creates a unique backup first when
enabled. Registrations can be saved while a game is offline; Validate explains
missing paths, and launch checks its required files.

Resource protection guards desktop exports and built-in terminal saves, including
custom resource directories. SDK scripts and external programs retain their normal
filesystem access; the protection option is a host write check, not a sandbox.

Select K1 or K2 to index KEY/BIF resources, Override, module archives and the
corresponding SDK `Game/K1` or `Game/K2` folder. The default asset workspace is
`Game` beside the built application, as provided by `ModWorkspace`; hosts can
inject a different workspace into `DesktopSession`. Search filters the index;
expanding a group creates its resource rows. Exports read the original bytes and
write a separate file, with an overwrite prompt and atomic destination replacement.

Use **View > Terminal** for the integrated terminal panel. Its first command starts
a hidden `OdysseyDeveloperTerminal.exe` beside the desktop executable. Build the
solution (or both projects) in the same platform/configuration. Commands use the
public SDK `TerminalCommandClient` and retain the terminal's own session between
commands. Up/Down recalls the last 200 commands and restores the draft/caret.
Selecting a configured game passes an SDK settings snapshot to the terminal before
the next command, including custom resource paths and protection preferences.
Legacy root-only settings still use `game set`. Terminal commands may then change that separate session; they do not
edit the desktop's in-memory documents. The standalone terminal form under Tools
still needs its own integration pass.

The desktop waits for an active export or terminal command before closing. It
closes only the terminal process it created. A broken connection after submission
reports that a command may still be running; it never automatically retries writes.

All 37 forms construct and dispose in separate x64 and x86 STA test processes.
The unused Area, Module and Script designer fields were removed; the current
desktop builds compile without warnings.

Resize verification on 9 December 2026 uses an isolated, off-screen STA harness.
With 20,000 synthetic resource nodes and 200 paced size changes, process CPU time
fell from 3,781 ms to 156 ms (about 96%), and layout events fell from 8,604
to 43. These are controlled test measurements, not a guarantee of display FPS.
`Tests/ResizeIntegration.cs` checks suspension throughout dragging, final bounds, cancellation,
growing/shrinking with docked and anchored controls, independent layout suspensions,
selection preservation, hide/show, minimize/restore, handle recreation, disposal,
and actual SDK thumbnail reuse and replacement. Evidence is kept locally under
`Build/Diagnostics/ResizePerformance/`.

`Tests/VerifyForms.cs` is a standalone smoke harness, not part of the application.
Compile it with the selected architecture and references to `System.Core.dll`,
`System.Windows.Forms.dll` and `System.Drawing.dll`, then pass the absolute path
to `OdysseyDesktop.exe`. It does not show windows or run editor operations.

`Tests/MainFormIntegration.cs` runs an off-screen Windows Forms message loop and
exercises the main form, SDK services, binary resource fixtures and a real hidden
terminal. Compile it beside the selected build, referencing `Odyssey.dll`,
`OdysseyDesktop.exe`, `System.Core.dll`, `System.Windows.Forms.dll` and
`System.Drawing.dll`. Pass an output directory for its isolated fixtures and logs.
It never launches a game. The optional arguments
`--installed <K2 directory> <Game workspace> <mod archive>` run a read-only index
check against an existing installation and verify that the mod hash is unchanged.

New SDK usage examples are `FunctionLibrary.PrepareGameLaunch` and
`FunctionLibrary.RunLiveTerminalCommand`, plus `DiscoverGameInstallations`,
`RegisterGameInstallation`, `ValidateGameInstallation` and `BackupGameConfiguration`.
The SDK services remain independent of Windows Forms and compatible with C# 4 /
.NET Framework 4.8.

**File > New Project** uses the SDK's eight templates and previews each new file.
Choose the Game workspace root, game, author and project name; files are created
under `Game/K1-or-K2/type/author/name`, with `.odproj` XML and a linked mod manifest.
The optional standard resource folders depend on the template. Uncheck directory
creation to attach a new project to an existing mod folder without replacing its
assets or manifest. The SDK extension template produces a buildable C# project.

**File > Open Project** previews real SDK metadata and validates any manifest link
before switching. Recent history supports search, removal, clearing and old history
files. Read-only mode protects the source project and linked mod folder; Save As
to a separate destination creates a writable project file. New examples are
`PlanModProject`, `CreateModProject` and `OpenModProject` in FunctionLibrary.

The **2DA Editor** is connected to the SDK for grid/cell editing, row and column
commands, undo/redo, search/replace, comparison, validation and file operations.
It supports binary/text 2DA, CSV, TSV, SDK XML and SDK JSON. Unsupported metadata
conversions fail before saving. Read-only sources require Save As to another file.
Unsaved changes can be saved, discarded or retained when closing/reloading.

`Tests/TwoDaFormIntegration.cs` covers table edits, all format round-trips, read-only
behaviour, rollback, history and the form controls. Compile with the installation
harness references plus the .NET Framework reference assembly `System.Data.dll`.
Pass an evidence directory and optionally a K2 installation path to test six stock
tables in memory. No game installation files are written. SDK examples are
`EditTableCopy`, `ExportTableCopy` and `CompareTables`.

The **GFF Editor** supports all typed fields, localized strings, binary data,
structure/list editing, graph copy/paste, undo/redo and XML/JSON interchange.
`Tests/GffFormIntegration.cs` tests typed round-trips and UI workflows; pass an
evidence directory and optionally a K2 directory for six read-only stock checks.
Compile using the installation harness references. FunctionLibrary demonstrates
EditGffCopy, ExportGffInterchange, ImportGffInterchange, FindGffFields and
DuplicateGffFieldCopy.

**Open Resource** indexes installations and the Game workspace, previews/extracts
resources, and opens supported 2DA/GFF/TLK documents in the connected editors. Working
copies go into the active project's Resources folder and linked mod.xml inventory.
Original archives remain unchanged. Protected loose game files open read-only.
`Tests/OpenResourceIntegration.cs` covers this workflow with isolated game/archive
fixtures and real editor handoffs; compile with the 2DA test references.
FunctionLibrary.ImportModResourceBytes demonstrates importing archive bytes.

The **Save As** dialog now serves the connected editors, with destination browsing,
format selection, atomic overwrite backups and optional registration in mod.xml.
Uncheck Open saved copy to write a copy while retaining the original document's
path and unsaved changes. `Tests/SaveAsIntegration.cs` uses the 2DA test references
and an evidence directory. New SDK examples are SaveTableWithBackup and
SaveGffWithBackup. Project registration requires a writable manifest-linked project
and a destination inside its mod directory.

The **Script Editor** supports independent NSS documents, editing/history, Save All,
game function/constant reference, source navigation, include resolution, and NCS
disassembly. Source encoding and untouched line endings are preserved. Configure an
installed compiler and its documented arguments in Settings. The XML profile is
`script-compiler.xml` beside the desktop settings file and loads when the form opens.
Path tokens `{input}`, `{output}`, `{directory}` are automatically quoted; `{game}`
is 1 or 2. Optional `{optimise}`/`{debug}` use the profile's configured flags. Include
folders are separated by semicolons. Missing compiler/options produce explicit errors.

Compilation stages unsaved source/include snapshots and does not save source files.
Default output is `Build/Scripts/K1-or-K2/configuration`; each build retains a `.work`
directory with its inputs and any debug files. Failed/cancelled builds retain prior
NCS output. Compile All processes open entry-point scripts. Validation is structural
and lexical, and bytecode inspection is not source decompilation or game execution.
The resource explorer's Save Renamed Copy preserves the original; Close/hide does not
delete files. `Tests/ScriptFormIntegration.cs` uses the standard desktop test references,
an evidence directory and optional K2 path. Its controlled process verifies compiler
transport, not NSS language compilation. FunctionLibrary contains four new script
document, analysis, XML-profile and snapshot-build examples.

The **Talk Table Editor** supports transactional entry edits, stable StringRefs,
undo/redo, search, filters, language conversion, validation and XML/CSV interchange.
Use Save As for a separate copy of installed dialog.tlk. TXT import appends one
UTF-8 line per entry; TXT export is a readable report, not a lossless import file.
Audio resolve/preview and duration use the SDK's Windows backend on x86 and x64;
the index honours custom game paths and local mod files. Browsing external audio
does not install it. Reference search reports confirmed GFF localized-text fields;
scripts and 2DA references require separate inspection.

The **Dialogue Editor** connects the full node/edge graph, multilingual text, TLK
resolution, action scripts, conditional links, K2 parameters, animations, audio,
camera values, properties, search, validation and shared Save As. Branch copy/paste
preserves cycles and shared targets. Unused nodes and unknown fields remain intact.
The preview is manual traversal: it does not run scripts or decide condition outcomes.
The camera tab edits values and explains that a scene is required for 3D preview.
DLG resources now open in this editor through the main resource browser.

`Tests/DialogueFormIntegration.cs` uses the same references as the Talk Table harness.
Pass an evidence directory and optionally a K2 directory for six read-only stock
resource checks. FunctionLibrary examples cover localized dialogue edits, copying a
complete branch and manual preview traversal. Tests use muted synthetic audio.

`Tests/TalkTableFormIntegration.cs` uses the 2DA harness references and an evidence
directory, with an optional K2 path for read-only stock checks. Audio playback tests
use a silent WAV at volume zero. New FunctionLibrary examples cover TLK edit/export/
import, GFF StringRef search, audio duration and sound resolution through profile paths.

`Tests/ProjectFormsIntegration.cs` tests both dialogs and their SDK workflows.
Compile like the installation harness, then pass an evidence directory and the
absolute MSBuild path. It also builds a generated SDK extension. All fixtures live
under the supplied evidence directory; installed games and existing mods are not edited.

`Tests/InstallationFormIntegration.cs` covers configuration UI, custom resource
lookup, XML persistence, report formats, backup, protection and process monitoring.
Compile with the same references as the main harness plus `System.Xml.dll`.
Compile `Tests/SilentGameFixture.cs` as a WinExe named `SilentGameFixture.exe`
beside the harness. This harmless one-second process tests window monitoring;
the test never launches K1 or K2. Pass an output directory for fixture evidence.
Module Editor now edits complete module buffers, metadata, areas, entry points,
events and resources through SDK transactions. Child resource editors Save back
into the module buffer; save the module to write the containing archive. Build
creates separate MOD/RIM/directory outputs and XML inventories. Test Module requires
a successful current MOD build, honors installation protection and offers a concrete
deployment confirmation with backup and the warp command. Empty created areas still
need room/layout assets, and the entry preview shows waypoint positions only.

Area Editor opens ARE with matching GIT/LYT/VIS/PTH, or an area inside Module Editor.
It supports metadata/translations, environment/audio, placements, rooms/visibility,
paths, top-down walkmesh inspection and snapping, and event scripts. Save inside a
module updates that module's buffer; save the module to publish its archive. Save
As writes the supplied resource package into a folder with replacement backups.
Room layout edits do not rebuild baked geometry; the viewport displays WOK triangles
and placement markers rather than 3D models. See FORM_INTEGRATION.md for tests/limits.

Walkmesh Editor connects WOK/PWK/DWK/BWM editing, selection, transforms, topology,
materials, navigation repairs and embedded saves to WalkmeshDocument. It includes
actual geometry views, undo, XML clipboard fragments, structural validation and
guarded binary saving. Coordinate edits preserve original navigation arrays;
topology edits rebuild them with the matching surface table. ASCII export is
geometry exchange and cannot preserve all binary metadata. Use WalkmeshDocument
for editable binary navigation instead of the legacy clsBWM geometry-only writer.

Model Editor edits ASCII source while retaining unrecognized blocks and comments.
It connects nodes, geometry, materials, skins, animations, diagnostics and textured
software preview. Binary MDL/MDX opens for inspection; Decompile creates separate
editable source. Configure a local MDLOps executable under Tools / Model conversion
settings (stored in model-conversion.xml beside desktop settings). Compile creates
a separate ModelBuilds directory containing the pair, input snapshot and log. It
does not install output in a game. Preview supports transform animation and skin
weights; effects, event execution, TXI shaders and lightmapping require game testing.
FunctionLibrary has six source-editing and conversion examples. The Model harness
uses the standard test references and takes an evidence directory, optional MDLOps
executable, and optional K2 directory; compile ModelCompilerFixture beside it for
controlled failure/cancellation tests. Real conversion tests used MDLOps 1.0.2.

Texture Editor now edits complete PC TPC/DDS faces and mip chains, with TGA/PNG/BMP/
JPEG exchange, alpha/channel tools, histograms, TXI source, undo and guarded paired
saves. Use Save As for a complete texture/TXI package; Export writes one selected
face/mip. Module and Area saves retain both resources in one parent undo transaction.
Batch conversion publishes a new directory. Seven FunctionLibrary workflows use the
new SDK TextureDocument; the legacy TPC writer remains an original-file preserver.

DXT uses basic lossy compression. Animated cycle TPC and Xbox-swizzled layouts are
rejected; cube inspection retains stored orientation. The PC cube/mip layout was
cross-checked against [xoreos's TPC reader](https://github.com/xoreos/xoreos/blob/master/src/graphics/images/tpc.cpp).
TXI shaders and runtime texture behaviour require game testing. The texture harness
uses standard desktop references, an evidence directory and optional K2 directory.

Creature Editor now connects every tab to SDK GFF transactions, including class-owned
powers, skill ranks, feats, inventory/equipment, event scripts and all name/description
translations. UTC opens here from Main, Module and Area. Save updates a containing
module/area buffer; Save As creates a working copy. Source-file changes are checked
before overwrite. Unknown records and extra fields survive edits and undo.

CreatureEditing and CreatureReferences provide the preservation-aware SDK workflow;
eight FunctionLibrary examples demonstrate their use. The legacy clsUTCEditor API
remains available, but the form does not use its record-rebuilding list writers.
Definition tables and TLK supply readable choices; unknown IDs remain visible.
The static wireframe preview resolves body/head geometry and a portrait, with model
inspection available from its context menu. Combat, animation, equipment attachments,
disguise properties, textures and game effects are not simulated. Appearance mappings
were cross-checked against [PyKotor's creature resolver](https://github.com/OpenKotOR/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/tools/creature.py).
The creature harness takes an evidence directory and optional K2 installation path.

Item Editor connects all eight tabs to SDK transactions, preserves full property
records and localized strings, and opens UTI from Main/Module/Area. ItemEditing and
ItemReferences add safe property updates/duplication/XML clipboard, dependent
2DA choices and actual icon/model lookup; eight FunctionLibrary examples cover them.
The legacy clsUTIEditor record-rebuilding writer remains available but is not used.
Statistics show stored values; per-property upgrade conditions are not all treated
as installed. Cost-table zero is a sentinel, not a missing table warning.

The preview draws actual static model geometry and decodes the item icon. Related
model, texture and table buttons open the connected editors. Equipped armor depends
on creature appearance, and game combat/pricing/upgrade effects are not simulated.
Item icon/model conventions were checked against [xoreos's item implementation](https://github.com/xoreos/xoreos/blob/master/src/engines/kotorbase/item.cpp).
The item harness takes an evidence directory and optional K2 installation directory.

Placeable Editor connects all eleven tabs and UTP routes with full-record inventory
preservation, K2 script/lock fields, translations, undo and shared saves. KeyName is
a key item tag; sound appearance is derived from placeables.2da. Create Script saves
NSS before assigning its reference; compile and include the NCS before deployment.
Eight FunctionLibrary examples cover PlaceableEditing and static thumbnail rendering.

ModelThumbnailRenderer supplies bounded, depth-tested orthographic geometry with
diffuse textures/alpha cutoff, wireframe, grid, axes and bounds. It borrows models and
texture levels and returns a bitmap the caller disposes. It does not simulate skinning,
animation, shaders, lights or transparency blending. The placeable harness takes an
evidence directory and optional K2 installation. UTP field mappings were checked
against stock resources and [PyKotor's UTP schema](https://github.com/OpenKotOR/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/generics/utp.py).

Door Editor connects all ten tabs and UTD routes, including fourteen events, localized
strings, K2 lock fields and preserved legacy Appearance IDs. GenericType resolves
models through genericdoors.2da. DoorEditing and DoorInstanceLookup have eight
FunctionLibrary examples. Transition lookup scans supplied GIT files; Open Area
selects the placement, and saves merge back into the parent buffer with undo.
Static preview and related model/DWK editors use actual resources. Script-controlled
stock door values are review points rather than proof of a runtime fault.

The door harness takes an evidence directory and optional K2 installation path.
Field mappings were checked against stock resources and [PyKotor's UTD schema](https://github.com/OpenKotOR/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/generics/utd.py).

Merchant Editor connects all seven tabs and UTM routes with translated names,
explicit trade directions, signed pricing fields, complete stock records and the
OnOpenStore event. MerchantEditing retains Infinite, unknown nested data, reserved
trade bits and existing coordinate-field casing. Eight FunctionLibrary examples
cover stock, names, pricing estimates, scripts and separate working copies.

The calculator uses only entered base value and percentages; it is not a game quote.
The inventory column shows stored UTI Cost, with decoded icons and connected Item/
Script editors. Module and Area saves retain parent undo. The merchant harness takes
an evidence directory and optional K2 installation path. Field mappings were checked
against stock resources and [PyKotor's UTM schema](https://github.com/OpenKotOR/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/generics/utm.py).

Journal Editor connects all six tabs and JRL routes with stable entry IDs, raw XP
fractions, complete quest/entry copies and language/gender translations. Eight
FunctionLibrary examples demonstrate JournalEditing and JournalReferences. The
reference scan covers explicit dialogue updates and literal source calls in supplied
resources; it reports skipped compiled scripts, malformed data and dynamic expressions.
The current container or journal directory is the UI scan scope. Entry order is not
an execution graph. Save-game JNL records use a separate schema and belong in GFF.

The journal harness takes an evidence directory and optional K2 installation path.
Its stock checks resolve global.jrl, dialog.tlk, planetary.2da and ordinal plot.2da
rows without modifying game files. Schemas were checked against stock resources and
[PyKotor JRL](https://github.com/OpenKotOR/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/generics/jrl.py).


Find connects open editor snapshots, selected text, project directories, game catalogs,
archive members and the SDK asset workspace. ResourceContentSearch supports typed
GFF fields/references/localized text, TLK, 2DA and plain source text, with cancellation,
bounded regular expressions and explicit coverage reports. Name/metadata searches
do not decode payloads. Binary model/texture/audio/NCS contents are outside text search.

Seven FunctionLibrary examples cover search categories, exact StringRef queries,
report export and bounded catalog reads. The Find harness takes an evidence directory
and optional K2 installation path. Result opening activates the resource; its exact
field/row/line address remains in the preview. Reports include skipped, cancelled and
truncated coverage. Project and browser game contexts remain independent.

Search Resources uses the SDK ResourceDiscovery API for metadata-only filename and
ResRef searches across twelve source categories. Literal, exact, wildcard and regex
matching, source/type filters, duplicate suppression, cancellation and coverage
reports are available. Same-name suppression follows discovery order, not engine
precedence. Six FunctionLibrary examples cover game/project/Workshop discovery,
report exports and bounded reads. The harness takes an evidence directory and
optional K2 installation path.

Results support opening, read-only opening, protected extraction, single-resource
project copy and metadata reports. Extraction refuses ambiguous same-name selections
and different existing files. Sources changed since discovery require a fresh search.
Workshop discovery only examines local files; it does not query subscriptions.

Import Resources prepares directory/archive imports through ResourceImportService.
The queue supports files, directories and drag/drop, relative folders, extension
grouping, validation coverage, explicit conflict handling and replacement review.
Linked projects update mod.xml hashes in the same rollback-protected operation.
Changed inputs/outputs invalidate plans. Game destinations honor configured protection
and require replacement backups. Archive imports retain unrelated resource data.

Seven FunctionLibrary examples demonstrate the API. The Import harness takes an
evidence directory and exercises cancellation, conflicts, manifest integrity and
external edits. Renaming only changes filenames; validation covers the reported
header/structure checks, not in-game behaviour. Individual writes are atomic, while
the overall batch uses rollback; backup files and empty directories may remain.

Extract Resources browses configured source roots, KEY/named BIF, archive and
directory sources, then prepares an independent byte-preserving extraction queue.
ResourceExtractionCatalog and ResourceExtractionService provide bounded reads,
explicit conflicts, protected output, backups, cancellation rollback and an XML
inventory of provenance/SHA-256 hashes. BIF names come from the owning KEY.

Optional dependencies follow known GFF references only; unresolved references and
dynamic/model/texture limitations appear in logs and inventories. Seven examples
demonstrate indexing, reference inspection, review and apply. The extraction harness
takes an evidence directory and optional K2 path. Broad directory indexes report
limits; choosing a specific archive permits more focused browsing.

Archive Manager edits ERF/MOD/RIM/SAV/HAK buffers, including unknown resource types,
with pending changes, selective/all revert, undoable rebuild and real serialized
offsets. Embedded editors save back to the owning buffer with stale-edit checks.
KEY/BIF open as read-only indexes. Main routes Save/Undo/Redo/Find to this form.

ArchiveDocument adds change/layout APIs, protected buffer-extraction plans and
external-source checks on save, demonstrated by eight FunctionLibrary examples.
The archive harness takes an evidence directory and optional K2 path; it covers
102 assertions per architecture. Extraction is bounded to 64 MiB per resource and
256 MiB per batch. Validation reports its coverage, and renaming does not rewrite
references. Original game data is only read during the integration tests.

Resource Converter uses ResourceConversionService for 30 targets across texture,
table, structured/dialogue GFF, TLK, archive, walkmesh, model, audio and layout
resources. Its XML presets include model process settings; loading a preset never
runs a tool. Eight function examples show preparation, replacement review and
publication. Complete texture/TXI and model/MDX packages share the batch transaction.

The converter preserves sources by default, detects stale inputs/outputs, backs up
replacements and publishes XML reports containing output SHA-256 values and coverage.
Continue On Error retains valid preparations; publication rolls back on failure or
cancellation. Model diagnostics remain separate. Cross-game reference remapping is
not inferred, audio payload unwrap does not transcode, and walkmesh ASCII/glTF are
one-way exports. Binary models require an explicit source game.

The converter harness accepts an evidence directory, optional K2 installation,
and optional MDLOps executable. With both optional inputs it verifies 104 assertions
per architecture, including actual K2 table round trips and model pair conversion.

Script Compiler uses the shared Script Editor compiler profile or an explicitly
configured executable. ScriptBatchSourceResolver captures ordered include/project/
game sources; ScriptBatchBuildService prepares verified NCS/NDB outputs and publishes
reviewed replacements with backups and rollback. Eight examples document these APIs.
Diagnostics retain source coordinates and navigate to the captured build snapshot
without replacing unsaved editor text. Evidence and compiler logs remain available.

The batch harness takes an evidence directory and optional K2 installation and checks
79 assertions per architecture. It uses a controlled compiler-process fixture, not an
NSS compiler. Actual game include resolution is also tested. An installed external
NWScript compiler is required for real language compilation.

Resource Validator connects the SDK's actual format readers and explicit dependency
lookup through ResourceValidationService and ResourceValidationResolver. Reports
record source hashes, failures, review findings and untested coverage. Selected
rules never imply game runtime safety. Seven function examples demonstrate the API.
Old findings reject stale source/context; explicit revalidation captures the current
source. XML/log exports protect inspected files and resolved dependencies. The
harness takes an evidence directory and optional K2 path; 80 checks pass per
architecture, including byte-preserving stock module inspection.

Developer Terminal now provides owned or attached live SDK sessions, streamed
output, Enter/Up/Down history, editable TerminalTheme.xml colours, help, logs and
session reset. TerminalPalette and TerminalCommandHistory are shared SDK APIs;
TerminalCommandClient.ListConnections discovers current-user endpoints. Four new
function examples cover these APIs. Attached sessions remain owned by their original
terminal. Stop Waiting disconnects without claiming to cancel a submitted command.
The harness uses real terminal processes and verifies 48 checks per architecture.

SDK Diagnostics uses SdkDiagnosticsService for actual API/loaded-assembly inventory,
process metrics, fourteen independent smoke checks and five report formats. Six
function examples demonstrate the service. Categories and individual checks can
be rerun; cancellation and exception evidence remain explicit. Performance sampling
uses current process counters and does not force GC or run benchmarks. No game,
terminal or MCP server is launched by these checks. The harness verifies 67 checks
per architecture with an optional read-only K2 installation inspection.

Options persists validated host-preferences.xml beside desktop settings.xml, with
stale-file protection, backups, and one transaction for preferences, the shared
script-compiler.xml and changed TerminalTheme.xml colours. Import/Defaults remain
drafts until Apply; Cancel discards them. Appearance and terminal limits update now;
resource inclusion changes apply on Refresh, and new document/compiler defaults
apply on the next window. Game default applies at next launch. Game Configuration
retains installation-specific write protection. Unsupported prototype services are
listed accurately in SDK / MCP status rather than exposed as ineffective switches.

SDK additions include bounded host preference XML, related configuration transactions,
parsed-catalogue cache controls, opt-in command history (1000 entries/1 MiB maximum),
command suggestions and linear source colour spans (256 KiB maximum). Ten function
examples and 55 Options harness checks per architecture cover these features.
Automatic document recovery, workspace restoration, automatic updating and network
MCP transports remain future features; Options does not imply they are implemented.

Documentation Centre reads the bundled repository Markdown or an explicitly selected
local guide root through DocumentationCatalog. Search, navigation, bookmarks,
clipboard, text/RTF export and print preview use captured content. Six examples
cover the SDK documentation APIs. Scans/searches are bounded, links cannot escape
local roots, and XML bookmarks reject stale overwrites. The viewer displays source
markup; browser links are explicit actions. Desktop builds package the guides and
the pre-generated HTML reference. Open `Documentation/html/index.html` beside the
application in a browser for the searchable offline API and source reference;
no documentation generator or web server is needed.
DocumentationFormIntegration verifies 53 assertions on each architecture, including
actual bundled files and print pagination rendered to memory without printer jobs.

SDK Reference uses SdkReferenceCatalog to inspect managed assemblies in an isolated
reflection-only AppDomain, join XML comments and then unload the domain. Filtering,
history, parameters/returns/exceptions, inheritance, metadata and five export formats
operate on detached snapshots. FunctionExampleCatalog reads actual packaged C# source;
no examples, getters, initializers or attribute constructors execute. Four function
examples demonstrate the APIs. ReferenceFormIntegration verifies 48 assertions each
x86/x64, including real SDK metadata, compiler-generated generic IDs and unlocked files.

XML ID handling follows the [C# documentation-comment specification](https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/documentation-comments)
and is checked against actual compiler output for ref/array/generic/nested declarations.
Displayed signatures are metadata declarations, not complete compilable source files.


### GitHub Repository

The GitHub form uses the SDK public repository client for metadata, bounded first-page
lists, issue-state/local-text filters and branch commit queries. It opens issue and
contribution pages only; it does not submit them. Release checks compare numeric tags,
not installation state. Selected downloads verify size/digest when supplied, preserve
existing files on failure and keep backups on replacement. Downloading does not install,
extract or execute. API cooldowns are displayed without automatic retries. Target the
host at .NET Framework 4.8 so Windows selects modern TLS defaults.

The implementation follows GitHub's [versioned REST API](https://docs.github.com/en/rest/about-the-rest-api/api-versions),
[release asset metadata](https://docs.github.com/en/rest/releases/assets), and
[rate-limit guidance](https://docs.github.com/en/rest/using-the-rest-api/rate-limits-for-the-rest-api).
`GithubFormIntegration.cs` exercises 59 assertions on each architecture using deterministic
HTTP-stream fixtures. A correctly targeted live SDK metadata request also succeeded.


### About and final verification

About reads real Desktop/SDK metadata and process details through SdkHostInformation.
The build includes the repository LICENSE and THIRD-PARTY-NOTICES.md; the form shows
original notice text and attribution sections, retaining all recorded provenance gaps.
Copy/Save export the captured report (including local paths), with TXT/XML support,
protected source/configuration paths and replacement backups. The Documentation link
opens the integrated browser. FunctionLibrary includes three corresponding examples.

Final checks passed: solution Debug/Release x86/x64; About 40, GitHub 59, SDK Reference
48 and Main 50 assertions each architecture; existing SDK 322 each; compatibility 4.
Earlier sections in the integration tracker retain each editor/tool's workflow tests.
Test source files are locally available in Tests but excluded by the existing .gitignore.


### Resource Explorer hierarchy

The main explorer retains the designer's Odyssey Resources root and source categories,
plus SDK Assets. Expand category, folder/archive, and resource type to reach the actual
SDK resource. Containers remain selectable for opening/export. Leaves load into the
tree on expansion; small searches reveal matching paths automatically. Indexing includes
configured saves, RIM/lip modules and the canonical Game/K1-or-K2 asset tree. Category
counts include both container files and archive entries; they are not installed-mod counts.
Textures lists loose files in the configured texture directory; texture-pack ERFs appear
under ERF Archives, and their packed textures remain within archive/type branches.

The hierarchy follow-up passed 29 focused assertions on each architecture and a read-only
K2 check indexing 69,330 resources. The 40 obsolete Area/Module/Script designer field
warnings were removed; all four solution rebuilds are clean without warning suppression.
