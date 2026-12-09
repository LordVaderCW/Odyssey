# Form integration tracker

Work through one form and its designer at a time. A successful build or constructor
test is not evidence that a form can load, edit or save a resource.

All 37 form integration passes are complete as of 9 December 2026. Each section
records implemented behavior, workflow evidence and remaining capability limits.
Prototype options for unimplemented services are explicitly identified in section 33.

## 1. OdysseyMainForm

Main-window SDK integration implemented on 8 December 2026. The host shares a
`DesktopSession` with forms implementing `IDesktopSessionForm`, including the
configuration form. Editor operations are enabled only
for `IDesktopDocument` implementations that explicitly support each command.

| Main-form surface | Implementation and limits |
| --- | --- |
| SDK/game status and game selector | Real `clsMain` context, SDK indices K1=0/K2=1; changing games replaces the resource view and cancels obsolete refreshes. |
| Refresh, resource search and tree | SDK KEY/BIF and archive catalogs, Override files and SDK asset workspace; partial failures identify the file; resource groups expand on demand. Search matches names and source paths. |
| Properties | Read-only resource name, source, location and byte size; KEY-only sizes are explicitly marked as not read. |
| Export | SDK resource reads, destination dialog and atomic replacement; cannot replace the source file/archive. Original game and mod files are not edited by browsing. |
| Launch Game | Enabled only for an available game with its expected executable. New SDK `GameLaunchService` prepares executable and working directory. Tests validate preparation without starting a game. |
| Save, Save As and Edit commands | Routed to the active `IDesktopDocument`; unsupported actions are disabled. Tested with a contract fixture and the subsequent individual editor workflow suites. |
| Save All and Close Project | SDK project save plus supported document saves; cancellation stops Save All. Closing editors honours their cancellation before clearing the project. |
| Recent Projects | Ten persisted paths; double-click/Enter loads with `clsProjectManager`, preserves the current project if loading fails, and selects the project's target game. |
| Output and Error List | Source-filtered, bounded output history; clearing survives filter changes. Errors report the operation and exception message. |
| Embedded terminal | Persistent desktop-owned terminal using new SDK `TerminalCommandClient`; stdout/stderr, actual exit codes, Up/Down history, draft/caret restoration and duplicate-submit prevention. Terminal state is separate from desktop documents. |
| Menus, toolbar, start links, window/view controls | Existing navigation/layout retained. Child forms now have the individual SDK integrations recorded below. |
| Shutdown | Child close cancellation preserves the main window/session. Active terminal/export operations block closing; owned resources are disposed after successful closure. Borrowed sessions are not disposed by the form. |

The two new SDK services have callable examples in `Odyssey/Examples/FunctionLibrary.cs`.
Integration evidence is kept under ignored `Build/Diagnostics/DesktopIntegration/`.
The test harness runs a normal Windows Forms message loop with illegal cross-thread
checks enabled. Native RichTextBox content is checked as text; DrawToBitmap does
not render that native control's contents reliably.

Verified on x64 and x86: **50 main-form/service integration assertions per
architecture**, plus **321 existing SDK regression assertions per architecture**
and **four SDK source/compatibility checks**. A read-only check of the configured
K2 installation and source workspace indexed **31,240 resources**. Rhen Var's
archive remained SHA256
`88F82F6B54A1905129493A1E3C2F7A1C04CAEB1C0FC43BFCADB1D9724A32B243`.

### Main-form follow-up: explorer hierarchy and designer warnings

Fixed the runtime renderer that flattened source/archive/type labels into top-level
rows, discarding the designer hierarchy. The explorer now has one Odyssey Resources
root with Game Installation, BIF Archives, ERF Archives, RIM Archives, Modules,
Override, Textures, Dialog.tlk, Save Games and SDK Assets. The designer includes SDK
Assets too. Folder/archive/type/resource nesting preserves SDK entry identity and
selectable container files. Branch TreeNodes are materialized only when expanded;
small filtered result sets expand their ancestors automatically.

Discovery now includes the profile's save directory, conventional rims directory and
lip modules. SDK assets retain K1/K2/type/author/mod folder paths. Same-named archives
from separate locations remain distinct. Overlapping configured paths do not duplicate
containers or hide their entries when first visited as loose Override content.

Removed 40 unused TreeNode field declarations from Area, Module and Script designers;
the actual designer-created local nodes and event wiring remain intact. Complete
Debug/Release x86/x64 solution rebuilds pass with **zero warnings and zero errors**,
without NoWarn suppression. New explorer tests: 29 assertions per architecture.
Regression checks: Main 50, Options 55, Area 125, Module 105, Script 83 per architecture
(fixture workflows, without the optional installed-game editor checks). A read-only
installed K2 explorer check passes seven assertions and indexes 69,330 resources.
Screenshots and logs are under Build/Diagnostics/DesktopIntegration/explorer-*.

### Main-form follow-up: live resize performance

The shared desktop resize coordinator suspends root layout throughout native
size/move sessions and resumes it on release. Contents keep their existing bounds
while the window edge moves; growing and shrinking apply the final dock/anchor
positions when dragging ends. Ordinary programmatic sizing is unchanged. It balances
layout suspension when a window is hidden, minimized, recreated or disposed.
Door/placeable preview resizing
reuses the cached bitmap and schedules one final SDK render after sizing settles.

The 20,000-node main-form benchmark used 200 size changes with 8 ms input pacing:
CPU time decreased from 3,781 ms to 156 ms and layout events from 8,604 to 43.
Final control bounds matched the baseline. This measures an isolated Windows
Forms workload; it is not an in-game or display-FPS measurement. The resize
harness passes 32 assertions in both x64 and x86. Existing x64 main, door and
placeable suites pass 50, 73 and 72 assertions respectively. Evidence and fixtures
are local under `Build/Diagnostics/ResizePerformance/`.

The layout lifecycle follows Microsoft's documented
[SuspendLayout/ResumeLayout behavior](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.suspendlayout?view=netframework-4.8)
and [ResizeBegin/ResizeEnd events](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.resizebegin?view=netframework-4.8).
The two discussions supplied for this investigation recommend the same pairing:
[Prevent window redraw when resizing](https://stackoverflow.com/questions/2353381/prevent-window-redraw-when-resizing-c-sharp-windows-forms)
and [UI lagginess with nested controls](https://stackoverflow.com/questions/14345655/ui-lagginess-resizing-my-application-window-takes-maxes-out-the-cpu).
Layout suspension does not disable Windows painting; exposed content can still paint.

## 2. OdysseyConfigureGameInstallationForm

Implemented and verified on 8 December 2026: all settings in General, Resource
Paths and Launch Options bind to independent draft SDK profiles. Apply/OK persist
and refresh the SDK; Cancel/window close discard unapplied changes. Multiple
registrations and a default per game are supported without deleting installations.

All browse buttons, Add/Remove/Set Default, auto-detection, context menu actions,
resource-path restoration, selected/all validation, details/clear/export controls,
launch and configuration-file actions are connected. Reports support the designer's
TXT, CSV and XML formats. Validation reports exactly which required file or optional
directory is missing and keeps runtime/crash safety outside its conclusions.

SDK additions: `GameInstallationProfile`, `GameInstallationService`, profile-aware
`OdysseyGameContext` and KEY catalog cache isolation for custom data roots. Legacy
root-only settings remain supported. Main-window startup validation and launch
monitoring use the stored preferences. Desktop exports and terminal built-in saves
honour protected installation/resource paths. The terminal's new `game profile`
command imports explicit SDK settings; desktop transfers a temporary snapshot and
removes it after import. It does not change global terminal settings on disk.

**46 installation assertions on each architecture** pass, including binary fixtures,
custom paths, cancellation, XML round-trip, CSV escaping/XML reports, backups,
auto-detection, startup preferences, cross-installation protection and a harmless
process used to test minimise/restore. All four tabs were rendered and reviewed.
The main form's 50 assertions and existing SDK's 321 assertions also pass on each
architecture after these SDK changes. Debug and Release builds succeed for x64/x86.

## 3. OdysseyNewProjectForm

Implemented and verified on 8 December 2026. Category filtering and all eight
template choices come from the SDK. The form previews the destination and files,
requires author/game/name, and creates `.odproj` project XML under
`Game/K1-or-K2/type/author/name`. The two folder checkboxes control whether an
existing mod folder is required and whether template resource folders are made.
Existing assets and mod.xml remain unchanged when attaching a new project.

The SDK now provides `ProjectTemplateService.Plan/Create`, project author/template
metadata, no-overwrite project writing and manifest-link resolution. Save As retains
the original mod workspace link. FunctionLibrary includes PlanModProject,
CreateModProject and OpenModProject. Templates create source workspaces; they do
not claim to generate playable module resources.

**63 project assertions per architecture** pass, including all templates, a real
build of the generated SDK extension, cancellation, traversal/collision rejection,
rollback, existing-mod preservation, custom workspace activation, Save As links and
installation write protection. The form layout was rendered and reviewed.

## 4. OdysseyOpenProjectForm

Implemented and verified on 8 December 2026. Browse, recent-file search, metadata
preview, open, read-only open, copy path, open location, remove/clear history and
all corresponding context-menu actions are connected. Invalid projects and
manifest links fail before changing the active project. Cancelled editor closure
leaves the current project and history intact. Recent entries carry their actual
open time; legacy path-only history remains readable without invented timestamps.

SDK project managers now enforce read-only saving. Save As to a distinct path
creates a writable project copy while retaining its mod link. Desktop output guards
also protect the linked read-only mod directory. Save All skips read-only project
files. Opening can opt out of recent history, including the main-window list.

**79 combined project assertions per architecture** pass (63 New Project plus 16
Open Project/history checks). Main-window integration still passes all 50 checks
per architecture. Both project-dialog layouts were rendered and reviewed.

## 5. Odyssey2DAEditorForm

Implemented and verified on 8 December 2026. The existing designer's menus,
toolbars, context menus, virtual grid, cell editor, properties, diagnostics, search,
comparison, history and layout controls now use the SDK. Row/column edits, paste,
revert, sort, default values, read-only mode, save/export and cancellation are
connected. Validation results are invalidated when the document changes.

SDK additions: `TwoDaDocument` provides transactional edits, rollback, 100-step
undo/redo, search, comparison and atomic save/export. `cls2DATextSerializer` adds
BioWare 2DA V2.0 text support; `TwoDaInterchange` provides quoted TSV and versioned
JSON. Existing binary, CSV and XML serializers remain in use. Text DEFAULT values
survive XML reload and sorting; incompatible conversions fail before writing.
FunctionLibrary examples: EditTableCopy, ExportTableCopy and CompareTables.

**56 SDK/UI assertions per architecture** pass, plus six read-only stock K2 table
round-trips per architecture: appearance, spells, feat, skills, baseitems and classes.
No installed resource was written. Existing SDK selftest still passes 321 assertions
on both architectures, and all four compatibility checks pass. Layout rendered and
reviewed. Format validation does not claim to validate game-specific row references.

## 6. OdysseyGFFEditorForm

Implemented and verified on 8 December 2026. All designer menus, toolbars and
context actions are connected: structure/list/field editing, scalar and localized
values, binary fields, graph copy/paste, search/replace, comparison, validation,
undo/redo, file operations, properties and layout controls. Selection commits valid
drafts and preserves invalid input for correction. Read-only files require a copy.

SDK additions: GffDocument, GffValues, GffEditing, GffInterchange and GffSearch.
Transactions validate before publishing; unchanged copies preserve original bytes.
XML/JSON retain all 18 field types, 64-bit integers, floating-point bits, newlines,
localized strings, orphan structures, aliases and cycles. Invalid references name
the affected field. Unrepresentable text is rejected rather than replaced silently.
FunctionLibrary includes edit, import/export, search and graph-copy examples.

**65 SDK/UI assertions plus six stock K2 GFF round-trips per architecture** pass
(x64 and x86): UTC, UTI, UTP, UTD, UTM and DLG. Existing selftest passes 321 checks
per architecture; compatibility checks pass. Layout rendered and reviewed.
Validation covers binary structure, not individual game resource schemas or combat.

## 7. OdysseyOpenResourceForm

Implemented and verified on 8 December 2026. Cancellable indexing, source/type/name
filters, a virtual resource list, real metadata, external files, previews, extraction,
working-copy import, context actions and editor handoff are connected. 2DA and GFF
resources open in their tested editors; other types remain available for preview
and extraction until their own editor pass. The main resource tree also opens these
documents on double-click. Unsaved-document cancellation preserves the current editor.

SDK ModWorkspace.ImportBytes imports archive/editor bytes without replacement and
registers their hash; FunctionLibrary.ImportModResourceBytes demonstrates it. Working
copies go beneath the linked mod's Resources folder, retaining the canonical Game
hierarchy even after project Save As. Legacy projects use their own Resources folder.
Copy failures and existing assets are reported; linked manifest failures roll back the
new copy. Protected installed loose files open read-only and cannot be overwritten.

**27 Open Resource assertions per architecture** pass, including archive reads,
previews, filtering, rapid game switches, cancellation, manifest inventory, no-overwrite
copying, game/protection checks and real editor handoffs. Main-form checks remain 50
per architecture. Layout reviewed; overlapping
status labels found in rendering were corrected.

## 8. OdysseySaveAsDialogue

Implemented and verified on 8 December 2026. Destination browsing, folder creation,
context actions, document information, available formats, overwrite confirmation,
backup, project inventory registration and continuing with the saved copy are wired.
Both 2DA and GFF editors use this dialog. Invalid format conversions and destinations
fail before writing. Keeping the original document open preserves its dirty state.

SDK ResourceFileWriter performs atomic replacement with unique optional backups;
TwoDaDocument/GffDocument.SaveWithBackup update their baseline only after success.
FunctionLibrary.SaveTableWithBackup and SaveGffWithBackup demonstrate these APIs.
Asset registration uses the linked mod.xml inventory and requires a destination
inside that mod. A saved resource is reported accurately if subsequent inventory
registration fails; that partial success is not represented as a failed file save.

**30 Save As assertions per architecture** pass, including actual backup bytes,
cancelled replacement, no-overwrite writes, failed conversions, project registration,
read-only copying, protected paths, navigation and both editor command handoffs.
The inventory failure case is tested with a deliberately locked fixture manifest.
Layout rendered and reviewed; existing SDK regressions and compatibility pass.

## 9. Talk Table Editor — implemented and verified

All designer commands now reach SDK entry editing, append/duplicate/clear, undo/redo,
filters, find/replace, language conversion, validation, import/export and Save As.
Existing StringRefs are never renumbered. Invalid drafts remain editable; cancellation
retains the current table. Virtual rows handle the complete stock K2 table and undo
of imported rows. Read-only installed tables require a separate writable copy.

TalkTableDocument provides transactions, bounded history, exact unchanged copies and
atomic saves/backups. TalkTableInterchange preserves StringRefs, unknown flag bits,
variance, duration bits and multiline text in XML/CSV. Plain UTF-8 text can append one
entry per line; TXT export is a human-readable report, not a round-trip format.
Language-ID encoding now supports Polish, Korean, Chinese and Japanese correctly;
explicit caller encoding still takes precedence. Legacy XML export retains newlines.

WindowsAudioPlaybackBackend supports WAV/MP3 inspection and preview on x86 and x64.
SoundResourceIndex respects profile paths and local mod audio precedence, including
KEY/BIF sounds. The form connects resolve, play, pause/resume, seek, stop and duration.
External audio selection stores only the ResRef; packaging audio remains explicit.
Reference search finds GFF CExoLocString candidates with provenance and cancellation;
it does not infer references from script code or numeric 2DA cells.

FunctionLibrary includes EditTalkTableCopy, ExportTalkTableXml, ImportTalkTableXmlCopy,
FindGffTalkTableReferences, ReadAudioDuration and ResolveIndexedModSound.
Tests/TalkTableFormIntegration.cs passes **87 SDK/UI assertions per architecture**
plus seven read-only K2 checks, including all **136,329 entries**, full-size form
navigation and archived audio decoding. Muted synthetic audio tests exercise playback.
The 321 SDK regressions and four compatibility checks pass. Four inspector layouts
were rendered/reviewed; clipped Audio controls were corrected.

## 10. Dialogue Editor — implemented and verified

Connected the hierarchy, node/link operations, clipboard branches, undo/redo, text,
language/gender variants, TLK resolution, K2 action/condition parameters, animations,
audio, camera fields, property grids, search, validation and Save As. NPC entries,
player replies and incoming edge conditions retain their distinct storage locations.
All nodes remain visible, including unused nodes; links navigate to their canonical
targets. Copying a branch preserves shared/cyclic targets and remaps new indices.
Deleting a link retains its target. Deleting/reordering a node remaps incoming links.

SDK DialogueGraph adds operations over the complete GFF resource, preserving unknown
fields and localizations. DialoguePreview traverses an independent snapshot one
chosen link at a time; it does not evaluate conditions or execute scripts. Camera
fields are editable; a 3D preview requires a scene/camera context and is explicitly
identified as unavailable here. K2-only controls are disabled in the K1 context;
changing context does not strip existing fields. GFF localized text now encodes by
language/gender StringID, verified for Polish and East Asian text in both genders.

Examples: EditDialogueTextCopy, CopyDialogueBranch and PreviewDialoguePath.
Tests/DialogueFormIntegration.cs passes **81 assertions per architecture**, including
12 checks on six installed K2 dialogue resources. An in-memory stock edit changes
exactly one field and leaves original bytes untouched. Nine inspector layouts were
rendered/reviewed; camera clipping and deferred stale tree selections were corrected.
Existing GFF and SDK regressions pass; full in-game dialogue execution is not claimed.

## 11. Script Editor — implemented and verified

Connected source/bytecode tabs, independent documents, Save/Save All/Save As,
undo/redo, text editing, find/replace, line/symbol navigation, commenting, indentation,
function/constant reference, includes/dependencies, resource browsing, properties,
compiler settings, compile/cancel, diagnostics, build history and output filtering.
NSS/NCS resources route here from the desktop browser. Archive sources open read-only;
Save As enables an editable copy. Compiled resources remain read-only disassembly.
Explorer Rename is labelled Save Renamed Copy; Remove closes a tab or hides a browser
entry without deleting assets. Compile All targets open sources with entry points.

SDK ScriptDocument preserves encoding/BOM and unchanged bytes; the form maps RichEdit
edits back to original line endings. ScriptAnalysis provides lexical navigation and
structural checks, not compiler type checking. ScriptDependencySet snapshots includes
and game definitions, detects missing/cyclic dependencies, and rejects path traversal.
ScriptBuildService runs an explicitly configured local compiler in a unique workspace,
captures diagnostics, supports timeout/cancellation and warnings-as-errors, validates
produced NCS, and preserves previous output after failure. Stale bytecode is labelled.
Compiler settings load from script-compiler.xml beside the desktop settings file.
Default outputs are under Build/Scripts/K1 or K2/configuration; include/debug artifacts
are retained in each build workspace. The compiler executable is supplied by the user.

Tests/ScriptFormIntegration.cs passes **87 assertions per architecture**, including
installed K2 function/constant reference data, all supported document operations,
include resolution and a real controlled process for compiler transport/failure/
cancellation. The process fixture is not an NSS language compiler; no real third-party
compiler or in-game script execution is claimed. Three editor layouts were reviewed.
Existing 321 SDK, four compatibility, Main/OpenResource/SaveAs regressions pass.
Examples: EditScriptSourceCopy, InspectScriptSource, CompileScriptSnapshot and
CreateScriptCompilerProfile.

## 12. Module Editor

The module form now uses SDK `ArchiveDocument`, `ModuleDocument`,
`ModuleBuildService` and `ModuleDeploymentService`. General metadata, localized
names/descriptions, time, entry area/waypoint/position/direction, events, area
creation/import/removal/rename, resource import/replace/rename/extract, validation,
dependencies, build results and guarded cleanup are connected. MOD/RIM resources
open directly from the main resource browser. Extracted folders open as snapshots.

Archive transactions preserve unknown resource types and unrelated payloads, plus
same-format header/localized-description data. Failed edits and Save As conversions
leave the buffer intact. Undo after saving can restore exact original archive bytes.
Edits only write changed metadata controls, so rounded coordinate displays do not
rewrite untouched floats. Read-only modules require an editable Save As copy.

The connected 2DA/GFF/TLK/Dialogue/Script child editors can Save into the module
buffer; saving the parent archive remains explicit. A failed callback retains the
child's dirty state. Save As continues editing a separate external file. Other
resource types have read-only inspection until their dedicated forms are connected.

Build packages a separate MOD/RIM/new directory, optionally compiling NSS with the
Script Editor's XML compiler profile and including explicit GFF dependencies.
It writes resource-hash XML manifests, readable reports and replacement backups.
Cancellation stops preparation; publication finishes its output set or reports
exact partial results. Clean checks all recorded paths and hashes before deletion.
Test Module prepares a reviewed MOD deployment, respects game protection, backs up
replacements, verifies that source/destination did not change, then launches the
configured game. The user loads a save and enters the displayed warp command.

Limits are visible: empty areas contain metadata, not room geometry; the entry
preview plots waypoints, not walkmesh/3D; known dependency checks do not infer
dynamic script resources or model/texture chains. Structural success does not prove
runtime safety. Tests deploy only into a fixture installation and do not run K2.

`Tests/ModuleFormIntegration.cs` passes **111 assertions on x86 and x64**, including
stock K2 archive preservation, transactional failure/undo/save, form commands,
build/deployment guards and saves from all five embedded editor types. The stock
installation is unchanged. Six tab layouts were reviewed; the designer's collapsed
entry controls were corrected. Examples: `EditModuleCopy`, `CreateModuleFromArea`,
`BuildModuleSnapshot`, `PrepareModuleTest` and `SaveEmbeddedGff`.

## 13. Area Editor — implemented

The Area Editor now opens ARE/GIT/LYT/VIS/PTH packages and embedded module areas,
with a shared resource-buffer undo history. Save merges changed embedded resources
into the parent module; standalone Save publishes a folder package with backups,
external-change checks and rollback on a failed write. Read-only inputs require a
separate Save As. Source game archives stay unchanged.

Connected metadata/translations/TLK, actual ARE flags, lighting, environment
properties, game audio tables/preview, events, all nine GIT placement categories,
instance/template editors, transforms, copy/paste, rooms, directed VIS relations,
PTH points/connections, WOK import, dependency/validation panels and the viewport.
The incorrect designer label "Disable map" now edits the real StealthXPEnabled
field. Merchant references use ResRef. Camera moves preserve their quaternion;
unknown and untouched fields retain their original values.

The viewport draws actual WOK triangles, markers and navigation edges in XY, with
selection, click-to-move/rotate, pan/zoom and grid/rotation/walkmesh snapping. It
does not render 3D models. Surface eligibility comes from the game's surfacemat.2da.
Room LYT movement does not rebuild baked model/WOK geometry; the UI explains this
before applying it. Trigger/encounter polygons and camera quaternions can be edited
through the full nested instance editor. Structural checks do not prove gameplay
stability. Matching module companion archives are resolved without searching other
modules; standalone assets resolve beside the ARE.

SDK additions: AreaDocument, AreaLayout, AreaVisibility, AreaPathGraph,
AreaInstances, AreaWalkmesh, ModuleResourceResolver, ResourcePackageWriter and
WindowsAudioPlaybackBackend.LoadBytes. FunctionLibrary includes area-copy editing,
embedded creature movement, room/path/visibility edits, height queries, companion
resolution and memory-audio duration examples.

Verification: **132 SDK/form assertions on each of x86 and x64**; all seven main
tab layouts reviewed. Tests include stock K2 rooms/placements/WOK data without
changing installed files, exact field preservation, package rollback, sibling
resolution, read-only/cancel/history, embedded saving and memory audio loading.
Desktop Debug/Release builds pass on both architectures (existing unused designer
field warning 0169 suppressed). SDK regression suites pass 321 assertions each;
four compatibility checks and x64 Module/Main/TLK regressions pass.

## 14. Walkmesh Editor — implemented and verified

The designer now edits WOK/PWK/DWK/BWM through SDK WalkmeshDocument transactions:
binary open/save/Save As, embedded saves, undo/redo, vertex/edge/face/object
selection, XML clipboard fragments, creation/deletion/welding/splitting/flipping,
material assignment and coordinate transforms. Property editing includes header
position/hooks and boundary room transitions. Geometry-focused keyboard shortcuts
leave text editors' normal shortcuts intact.

The viewport displays actual triangles in seven projections with selection,
pan/zoom/orbit, move/rotate/scale, materials/walkability/normals, boundaries,
transitions and AABB. Lists are virtual; the hierarchy is bounded. Invalid bounds
are omitted from the preview and remain available to diagnostics. Surface data
comes from the selected game's surfacemat.2da; changing games clears stale definitions.

SDK editing retains untouched bytes exactly. Coordinate edits preserve navigation
arrays while updating normals, planes and AABB bounds. Topology changes rebuild
complete adjacency, boundary loops, perimeters and transitions; invalid topology
or transitions fail without changing the document. Normals and AABB also have
separate repair commands. Save guards external changes and type/extension
mismatches, with replacement backups. FunctionLibrary includes five new workflows.

Confirmed limitation: the existing clsBWM.ToByteArray writer emits geometry-only
navigation counts. This form uses WalkmeshDocument instead. ASCII exchange also
cannot preserve all binary metadata and explicitly warns before import/export.
Full rebuilds may reorder faces. Structural tests do not establish in-game safety
or explain the Rhen Var combat crash.

Evidence: 103 SDK/form assertions on each architecture, stock K2 byte preservation,
invalid-bound preview, keyboard and viewport operations, all projection/render
paths, reviewed property layouts, Debug/Release x86/x64 builds, 321 SDK assertions
per architecture, four compatibility checks and Area/Module/Main/Save As regressions.

## 15. Model Editor — implemented and verified

Connected source-preserving SDK transactions, hierarchy and geometry selection,
node/vertex/face properties, transforms, subtree/geometry clipboard, materials,
TXI references, skin weights, animation source and playback, diagnostics and saves.
The software viewport draws actual meshes, UV textures and weighted skin poses.
Unknown source properties, controllers and events remain intact; the preview only
evaluates supported transforms and skins, not game effects, audio or TXI shaders.

Native binary loading is protected inspection of the complete MDL/MDX pair.
Decompile uses an explicitly configured MDLOps executable to create separate source;
Compile produces an isolated pair and log. It never serializes the partial native
preview back over a binary model. XML settings, timeouts, cancellation, output
validation and bounded dependency staging are connected. Animation root validation
prevents a confirmed MDLOps zero-exit malformed-output case. Loose-file/New actions
clear stale archive texture resolution. FunctionLibrary includes six SDK workflows.

Evidence: **93 model assertions each on x86/x64**, genuine MDLOps 1.0.2 conversions,
read-only stock K2 room/skin resources, source preservation, failure/cancel paths,
texture pixels, bone deformation and reviewed layouts. Debug/Release builds pass
both architectures (existing designer warning 0169 suppressed); SDK regressions
pass 321 assertions each, four compatibility checks pass, and x64 Main, Module,
Area, Save As and Walkmesh regressions pass. Game runtime safety remains untested.

## 16. Texture Editor — implemented and verified

Connected texture open/new/save/Save As, undo, image clipboard/replacement,
resize/crop/rotation/reflection, channel views, alpha operations, mip generation,
replacement/export, cube-face inspection/replacement, pixel probing, pan/zoom,
histograms, TXI source/properties, validation and batch conversion. Model Editor's
texture action now opens this form. Browser lookup includes configured texture
packs; authoring resolution prefers GUI/high/medium/low packs after Override/KEY.

SDK additions: TextureDocument, TextureData/TextureLevel, TextureCodec,
TextureDxtEncoder, TextureTxi and TextureBatchConverter. Seven FunctionLibrary
examples cover editing, alpha, mip export, metadata, histograms, batch conversion
and game lookup. TPC/DDS support complete PC mip chains and six stored cube faces.
TGA/PNG/BMP/JPEG exchange is explicit; single-image output cannot silently drop
other faces/mips. Unchanged input stays byte-exact, including compressed levels.
TXI-only edits do not recompress JPEG. RGB beneath alpha zero and fractional alpha
are retained in lossless formats. Pixel edits can discard format-specific extras.

Save guards external changes, read-only sources and installation paths, backing up
texture/TXI replacements together. Shared Save As confirms and registers both files.
Module and Area child saves merge the complete pair in one parent undo transaction.
Conversion can require a separate copy; export cannot overwrite the open document
behind its baseline. Batch conversion uses a new directory and leaves inputs intact.

Limits are explicit: basic DXT encoding is lossy, cube preview uses stored orientation,
TXI shaders are not executed, and animated cycle TPC, Xbox-swizzled and unsupported
DDS layouts are rejected. These tests do not establish engine runtime safety.

Evidence: **123 assertions each on x86/x64**, stock K2 CM_Baremetal (six faces/seven
mips) and LEH_wall01 (nine mips), exact preservation, alpha/colour orientation,
paired rollback/registration, actual Module/Area/Model handoffs, custom texture-pack
paths and guards, reviewed layouts; Debug/Release builds on both architectures
(existing designer warning 0169 suppressed), 321 SDK assertions each, four compatibility
checks and x64 Main/Module/Area/Save As/Open Resource/Model regressions pass.

## 17. Creature Editor — implemented and verified

The designer's General, Attributes, Combat, Classes, Skills, Feats, Powers,
Appearance, Inventory, Equipment, Scripts, Advanced and Comments tabs now edit an
SDK GffDocument. Pending controls commit before Save; invalid values keep the draft
and existing document. New/open/import/export, backups, external-source checks,
Save As, read-only handling, undo/redo, close cancellation, localized strings and
related resource editors are connected. UTC resources route here from Main,
Module and Area; embedded Save updates the owner buffer with one parent Undo.

New SDK CreatureEditing operates on complete GFF records instead of using the
legacy clsUTCEditor's list reconstruction. Class moves retain their own powers;
feat/power edits retain custom fields and flags; inventory duplication deep-copies
nested records and selects a free repository coordinate. Unknown fields and
translations survive edits. Min1HP is labelled "Minimum 1 HP"; it is distinct from
Plot and NoPermDeath. Inventory shows individual reference records, not a fabricated
quantity field. Skills show rank plus base ability, excluding feats, gear and effects.

CreatureReferences resolves numeric 2DA rows, TLK names/descriptions, equipment slot
masks, body/head models and armor/alignment texture overrides. Missing tables and
rows produce actionable review messages. Slot masks accept decimal and stock hexadecimal forms. Eight FunctionLibrary examples cover
safe copies, classes, powers, inventory, translations, appearance, creation and
reference checks. GffDocument saves also reject externally changed sources, and
copy-only Save As cannot overwrite its own open source behind the save baseline.

The miniature preview draws real static body/head triangles and the resolved portrait;
drag to rotate. Its context menu opens body/head models in the connected Model Editor.
It does not simulate combat, animation, equipped weapon/mask attachments, disguise
properties, textures or game effects. Reference validation is limited to explicit
UTC dependencies and table entries; dynamic script dependencies need game testing.
Related game/module resources open read-only and can be saved as working copies.

Evidence: **97 assertions each on x86/x64**, six untouched stock K2 creatures,
3C-FD and Kreia geometry, unknown-field/translation preservation, invalid input,
save/backups/external edits, real Main/Module/Area handoffs and parent undo. All
thirteen tab layouts reviewed; Debug/Release builds on both architectures, 321 SDK
assertions each, four compatibility checks and x64 GFF/Main/Save As/Open Resource/
Module/Area regressions pass. Game archives remain unchanged. The browser regression
now uses a generic .gff fixture; UTC routing has its own dedicated test.

## 18. Item Editor — implemented and verified

All eight designer tabs now use SDK GffDocument transactions. Identity, full DWORD
costs, stack/charges, flags, variations, localized names/descriptions, comments and
advanced fields retain their original data types and unrelated fields. Pending
fields and property drafts commit atomically before save or selection changes;
invalid values remain visible. Save As, backups, external-source checks, read-only
copies, import/export, undo/redo and close cancellation share the desktop workflow.
UTI resources route here from Main, Module and Area, with one parent undo per save.

New ItemEditing preserves complete property records through edit, move, duplicate,
remove and XML clipboard exchange. Nested custom fields and optional second
parameters survive. ItemReferences resolves numeric 2DA row labels, TLK names,
dependent cost/parameter tables, upgrade conditions and existing icon/model resources.
Cost-table ID zero is treated as no value table, avoiding false warnings on stock
items. Eight FunctionLibrary examples cover creation, working copies, properties,
clipboard transfer, definition lookup, appearance and validation.

Statistics show stored item values and baseitems cells. They do not claim to compute
combat bonuses, merchant prices or active upgrade effects. UpgradeType is per
property, not an invented item-root field; the upgrade tab filters those records.
Model/icon previews use actual SDK resources; related assets open in connected
read-only editors. The miniature model preview is static wireframe. Equipped armor
appearance requires a creature context; shader/animation/runtime effects require
in-game testing. The legacy clsUTIEditor list-rebuilding writer is unchanged and is
not used by this form.

Evidence: **97 assertions each on x86/x64**, four untouched stock K2 items,
real saber geometry/icon, all eight tab layouts, preservation/invalid-input tests,
real Main/Module/Area routes and parent undo. Debug/Release builds on both
architectures, 321 SDK assertions each, four compatibility checks, and x64
Creature/Main/Module/Area/Save As/Open Resource regressions pass. No installed game
or mod resource was edited.

## 19. Placeable Editor — implemented and verified

All eleven tabs and toolbar/context commands now use SDK GFF transactions. UTP
identity, appearance, interaction, inventory, locks, traps, durability, scripts,
localized descriptions, comments and advanced fields are connected. Full DWORD
appearance IDs, signed HP/lock modifiers and original field types are retained.
KeyName is a key item tag; sound appearance is read from placeables.2da instead of
creating a fictitious UTP field. K2's OnFailToOpen and lock-difficulty fields are
available. Pending fields and inventory drafts commit before Save; invalid drafts,
cancelled saves and failed loads retain the current work.

PlaceableEditing preserves complete inventory records and nested custom fields
through update, duplication, reorder and removal, using free repository coordinates.
HasInventory is changed explicitly. New event scripts save NSS through shared Save
As before assigning the reference and opening the Script Editor; cancellation leaves
the event unchanged. Source must still be compiled and included with the module.
Main, Module and Area route UTP to this editor; embedded saves have one parent undo.

New ModelThumbnailRenderer provides bounded static orthographic rendering with a
depth buffer, diffuse textures with alpha cutoff, wireframe, grid, axes and bounds.
The form uses all five preview toggles and orbit/reset controls. It does not simulate
animation states, skinning, shaders, lights or transparency blending. Eight new
FunctionLibrary examples cover placeables and thumbnail rendering. Related resource
buttons open the connected Item, Dialogue, Script, Model and table editors.

Designer review fixed Appearance/Interaction/Combat property grids whose suspended
layout left them at their default size. Read-only inventory fields remain protected
while the record's property grid can be inspected. Legacy clsUTPEditor inventory
reconstruction is unchanged; the desktop uses PlaceableEditing/GffDocument.

Evidence: **101 assertions each on x86/x64**, six unchanged stock K2 placeables,
real textured broken-droid preview, all eleven tab layouts, depth/alpha/wireframe
renderer checks, full record preservation and real Main/Module/Area handoffs. All
four Desktop builds, 321 SDK assertions each, four compatibility checks and affected
Item/Main/Module/Area/Save As/Open Resource regressions pass. No game/mod asset changed.

## 20. Door Editor — implemented and verified

All ten designer tabs and UTD routes now use SDK transactions: identity, model
selection, locks, traps, combat fields, fourteen event scripts, transitions,
localized description, advanced fields and comments. GenericType resolves the model
through genericdoors.2da; the full DWORD legacy Appearance field is retained
independently. KeyName is an item tag. K2 lock modifiers retain signed values.
New scripts save NSS before event assignment; cancellation leaves the event intact.

DoorEditing preserves original field types and unknown nested data. DoorInstanceLookup
performs bounded read-only searches of supplied GIT resources. Transition links stay
in GIT placements. Open Area selects the matching placement in the connected Area
Editor; nested saves merge into Module/Area buffers with independent parent undo.
Local-file and read-only paths are supported. Other modules and script-created
placements are outside the supplied lookup context. Eight FunctionLibrary examples
cover creation, copy editing, scripts, keys, translations, models, lookup and validation.

Static textured preview uses ModelThumbnailRenderer with orbit/reset and context-menu
toggles. Actual model and DWK resources open in their connected editors. Stock
script-controlled locked doors can have unusual key/HP values; validation describes
these as review points, not demonstrated runtime faults. Fixed a clipped assignment
button label and a designer spelling error.

Evidence: **106 assertions each on x86/x64**, six unchanged stock K2 doors, actual
592-triangle engine-room door preview, all ten tab layouts, nested transition saves,
read-only/cancel handling, backups and unknown-field preservation. All four Desktop
builds, 321 SDK assertions each, four compatibility checks and affected Placeable/
Main/Module/Area/Save As/Open Resource regressions pass. No game/mod asset changed.

## 21. Merchant Editor — implemented and verified

All seven designer tabs and UTM routes now use SDK transactions: identity and
translations, explicit trade directions, signed pricing fields, complete inventory
records, selected-item properties, OnOpenStore, advanced fields and comments.
ResRef is the actual UTM identity field. Unknown data, absent optional flags and
reserved BuySellFlag bits survive edits. Stock record duplication deep-copies nested
data and uses free coordinates while retaining the original coordinate-label casing.

MerchantEditing supplies preserving list operations; MerchantPriceEstimate provides
bounded decimal arithmetic for the full DWORD input range. The calculator explicitly
shows a percentage-only authoring estimate, not a game quote. Stock lists show stored
UTI Cost, resolved names and decoded icons. Related Item and Script editors are wired;
Module and Area saves have one parent undo. Eight FunctionLibrary examples cover the
new APIs. Legacy clsUTMEditor inventory reconstruction remains available and unchanged.

Evidence: **103 assertions each on x86/x64**, six unchanged stock K2 merchants,
including an empty store, preservation of absent Infinite flags, all seven tab layouts,
actual stock item/icon resolution, script handoff, read-only/cancel safeguards and
Module/Area/Main routes. All four Desktop builds, 321 SDK assertions each, four
compatibility checks and affected Door/Item/Main/Module/Area/Save As/Open Resource
regressions pass. No installed game/mod asset changed. Dynamic stock generation and
actual merchant prices require game testing.

## 22. Journal Editor — implemented and verified

All six tabs, property inspectors, menus and context commands now edit JRL quest
and entry definitions through SDK transactions. Stable unsigned entry IDs, raw XP
fractions, translated names/text, custom nested fields and untouched bytes survive
edits. Sorting changes membership order without renumbering states. Invalid drafts
block navigation and game changes; failed loads retain the current document.
Save-game JNL records are identified as a different schema and directed to GFF.

JournalEditing adds complete record copies, typed XML clipboard operations,
translation editing and definition checks. JournalReferences finds explicit DLG
quest updates and literal NSS calls within bounded supplied resources; malformed
resources and dynamic expressions are reported, and NCS files are counted as skipped.
The UI scans the current container or journal directory. Missing results are not proof
that a quest is unused. Progression shows stored definitions, not an execution graph.

Main/Module/Area JRL routes, parent-buffer saves with undo, read-only related editors,
TLK/planetary/plot lookups, language/gender previews, search and reports are connected.
Eight FunctionLibrary examples cover the added SDK workflows.

Evidence: **100 assertions each on x86/x64**, all six tab layouts reviewed, real K2
117-quest/728-entry global.jrl resolution and exact Undo, four Desktop builds,
321 SDK assertions each, four compatibility checks and affected Merchant/Dialogue/
Main/Module/Area/Save As/Open Resource regressions. Installed game files remain unchanged.
Runtime quest logic and XP awards still require in-game testing.

## 23. Find — implemented and verified

Every designer command and option now uses the shared SDK search service: current
buffer, all open documents, selected text, project, project plus game, game, selected
container/directory and all available resources. Drafts are validated into snapshots
without disk saves. Project resources retain their own K1/K2 target independently
of the browser game. Name-only searches do not read resource payloads.

ResourceContentSearch decodes GFF scalars/labels/typed references/inline and resolved
text, 2DA columns/rows/cells, TLK entries and supported source text. Match case,
whole words, bounded regex, progress, cancellation, partial coverage and result limits
are explicit. Binary models, textures, audio and NCS are searchable by name/metadata;
their bytes are not guessed to be text. The desktop enumerates archive members and
configured game audio/lip/movie directories, skips links and deduplicates disk roots.

Next/Previous, reverse/wrap navigation, previews, query history, copy/remove/clear,
read-only opening and CSV/XML/text reports are connected. Open Result opens or
activates the resource; the exact field/row/line remains in the result preview.
Stale captured documents are rejected before opening an editable result. Seven
FunctionLibrary examples demonstrate the new search/report/bounded-read APIs.
The designer now gives the preview a usable height and keeps bottom commands visible.

Regression testing found and fixed the Talk Table reference filter excluding
dedicated GFF editors. ResourceDocuments.IsGff now keeps those categories consistent;
the regression includes UTC/UTI/UTP/UTD/UTM/JRL/DLG/ARE/GFF candidates.

Evidence: **97 assertions each on x86/x64**, actual K2 KEY/BIF name and bounded payload
reads, all completed editor snapshot adapters, all four Desktop builds, 321 SDK checks
each, four compatibility checks and Journal/Script/Main/Module/Area/2DA/Talk Table/
Save As/Open Resource regressions. Talk Table's expanded regression passes on both
architectures. Game assets remain unchanged; compiled-script semantics are not searched.

## 24. Search Resources — implemented and verified (2026-12-09)

ResourceDiscovery searches filenames/ResRefs using literal, exact, wildcard or
bounded-regex matching. All twelve source choices are connected, including
configured paths, archive members, project files, saves and local Steam Workshop
content. Searching reads indexes and metadata; payload reads have explicit limits.
Physical duplicates are removed. Optional same-name suppression follows discovery
order per game and is not presented as runtime load precedence.

Open/read-only, extraction, single-resource project copy with manifest registration,
location, clipboard, properties and XML/CSV/text reports are connected. Conflicting
flat extraction names fail before writing; installed game outputs remain protected.
Changed source metadata is rejected before captured archive offsets are reused.
Async cancellation, context changes, coverage messages and history are handled.
The designer provides a readable details pane and usable Stop control. Six SDK
FunctionLibrary examples demonstrate discovery, Workshop, exports and bounded reads.

Evidence: **94 assertions each on x86/x64**, actual K2 KEY/BIF journal discovery and
bounded reads, four Desktop builds, 321 SDK checks each, four compatibility checks,
and Find (97), Main (50), Open Resource (27) regressions. Workshop/source-category
tests use isolated fixtures; no installed game assets were modified. Results from
another registered installation must activate that installation before opening in
editors that need its tables; extraction remains available.

## 25. Import Resources — implemented and verified (2026-12-09)

ResourceImportService prepares a complete byte-preserving import before writing:
directory-relative inputs, extension organization, flat archive entries, supported
header/GFF checks, explicit validation coverage, unsupported-file handling and all
four conflict policies. The form implements Ask by reviewing concrete replacements
before applying a prepared Replace plan. Source/destination changes invalidate plans.

Application is single-use, bounded and cancellable. Atomic individual writes have
batch rollback, optional unique backups and external-edit checks during restoration.
Linked project assets and mod.xml hashes are included in the same operation. Archive
imports retain unrelated and unknown resources; incoming entries are one transaction.
Seven FunctionLibrary examples cover listing, validation, planning, review and apply.

Queue controls, drag/drop, file/directory browsing, destinations, properties, clipboard,
validation, log and Stop are wired. Game destinations honor existing installation
protection and require backups; Modules accepts archive containers. Project game
and read-only state are enforced. The designer provides a larger queue and log.

Evidence: **83 assertions each on x86/x64**, four Desktop builds, 321 SDK checks each,
four compatibility checks and the 94-check Search Resources regression. Tests cover
real SDK archive/GFF formats, manifest hashes, all conflicts, replacement refusal,
source/destination races, cancellation rollback and preserving external edits.
Installed assets were not changed. Validation is limited to the reported checks;
renaming files does not rewrite embedded names/references. Empty directories and
unique backups can remain after rollback; a batch is not a filesystem transaction.

## 26. Extract Resources — implemented and verified (2026-12-09)

ResourceExtractionCatalog indexes KEY/named BIF, ERF-family/RIM archives and loose
directories without payload decoding. Registered installations expose configured
source roots; current projects use the canonical mod directory. A BIF requires its
owning KEY for names. Catalog limits/cancellation are reported rather than hidden.

ResourceExtractionService prepares exact-byte output with container/type folders,
all conflict policies, mandatory replacement backups and a unique XML inventory
of source provenance, output hashes and dependency coverage. It reuses the tested
import transaction for stale-source checks and cancellation/failure rollback.
Known dependency closure follows explicit GFF scripts, conversations, items and
GIT placements, preferring the source container/directory, then matching-game
Override and KEY/BIF. Dynamic resources and model/texture chains are not inferred;
unresolved references and skipped coverage remain visible in the log/inventory.

The form connects lazy container browsing, filtering, checks, queue commands,
validation, read-only opening, properties, clipboard, reports, replacement review,
output opening and cancellation. Properties reveal the log tab. Collapse All now
retains a usable selection; right-click actions select the intended container.
Seven FunctionLibrary examples demonstrate indexing, references, plans and apply.

Evidence: **84 assertions each x86/x64**, actual K2 KEY/BIF reads, four Desktop
builds, 321 SDK checks each, four compatibility checks, and Import 83/Search 94/
Main 50/Module 111 regressions. Tests verify dependency cycles, exact bytes, XML
hashes, conflicts, stale sources, rollback and configured/project browsing. No
installed game assets were modified. Directory indexes are bounded; a specific
archive source can be selected when a broad directory index reaches its limit.

## 27. OdysseyArchiveManagerForm

Implemented on 9 December 2026. New/Open/Save/Save As/Close, browsing, filters,
properties, access mode, add/replace/rename/remove, embedded resource editing,
extraction, validation, pending changes, selective/all revert, rebuild and reports
are connected. Main tracks the archive as a document for Save/Undo/Redo/Find.
ERF/SAV/HAK/KEY/BIF routing opens this form; MOD/RIM retain module-editor routing.

The SDK now exposes actual serialized offsets/IDs, immutable change records,
selective revert preserving original order/IDs, undoable rebuild, buffer extraction
plans, and source-byte checks before overwriting a loaded archive. Eight callable
FunctionLibrary examples cover these APIs. Extraction uses the tested transaction
writer; current unsaved bytes are extracted without saving the archive first.

KEY/BIF are metadata indexes with bounded payload reads and read-only access.
Save As can materialize a bounded selection of all indexed contents as an editable
archive; oversized indexes must be narrowed through extraction. Embedded saves
reject intervening parent edits, and paired resource saves form one transaction.
Unknown resource types retain numeric IDs and payloads. Validation distinguishes
errors from unimplemented checks and does not assert game runtime safety. Rename
does not rewrite embedded references; rebuilding may omit unreferenced padding.

Evidence: 102 assertions each x86/x64, actual K2 RIM/KEY/BIF reads, four Desktop
builds, 321 SDK checks each, four compatibility checks, and Main 50/Find 97/Extract
84/Module 111 regressions. Tests cover pending-change identity, exact revert,
external file conflicts, repeated embedded saves, stale edits, cancellation and
rollback. Designer output was visually inspected. Installed game files were not
modified.

## 28. OdysseyResourceConverterForm

Implemented on 9 December 2026. The queue supports files, folders, drag/drop,
relative paths, duplicate suppression, selection, ordering, source opening and
source/output locations. Category/source/target choices, game context, all output
options, XML presets, model settings, reports, selected/all conversion and
cancellation are connected. The designer now provides a larger queue and results
area. Main supplies read-only source-editor routing.

ResourceConversionService adds 30 explicit targets across textures, tables, GFF
(including dialogue), TLK, archives, walkmesh ASCII, model preview/MDLOps, audio
payload unwrapping and LYT/XML. It uses existing SDK codecs and retains texture
TXI/model MDX companions. New XML presets load without executing external tools.
Eight FunctionLibrary examples cover capabilities, presets, preparation, review
and publication. MDLOps executable/evidence/dependency paths are editable in the
batch model properties; compilation/decompilation uses the existing isolated SDK
process runner. Binary models require an explicit source game.

Plans capture source bytes, prepare complete paired outputs, reject collisions,
review replacements, back up prior data and roll back on cancellation/failure
unless an external edit intervenes. Reports include actual output hashes and
coverage. Continue On Error excludes failed preparations; publication is still a
single rollback-protected batch. Limits: 1000 inputs, 64 MiB per resource, 256 MiB
each of inputs, outputs and rollback data. Model process evidence may be retained
during preparation; asset output is published only after review.

Preserve Sources refuses overlap. Disabling it permits same-resource replacement
with backup, never deletion of differently named sources. Cross-game reference
remapping is explicitly unsupported; changing a game selector cannot safely
perform it. Walkmesh ASCII/glTF are exports, audio unwrap does not transcode, and
codec/runtime coverage is reported. LYT XML retains editable original source text
including comments and line endings. Ambiguous interchange uses the selected family.

Evidence: 104 assertions each x86/x64, four Desktop builds, 321 SDK checks each,
four compatibility checks, Main 50/Import 83/Archive 102/Texture 123 regressions.
Actual K2 appearance data completed a full table round trip; real MDLOps compiled
and decompiled a model pair. Tests cover every codec family, XML/report hashes,
paired-output conflicts, source/destination changes, replacements and cancellation.
A TLK test expectation was corrected to compare with the SDK's already-normalized
source line endings; conversion itself retained them. No installed assets changed.

## 29. OdysseyScriptCompilerForm

Implemented on 9 December 2026. Queue and include ordering, saved/explicit compiler
profiles, game/build options, source navigation, output review, reports, clipboard,
progress and cancellation are connected. Enlarged the designer's working area.

ScriptBatchSourceResolver captures local, ordered include, project and matching-game
sources with provenance and stale-source checks. ScriptBatchBuildService prepares
NCS/NDB pairs, validates bytecode, preserves compiler diagnostics and evidence,
reviews replacements, backs up existing output and rolls back failed publication.
Eight FunctionLibrary examples cover resolution, preparation and publication.

Diagnostic navigation preserves unsaved editor buffers and opens the exact captured
build source, using content/game identity to distinguish successive snapshots.
The SDK hosts an explicitly configured external compiler; it is not an NSS language
compiler. Basic bytecode structure checks always run; optional action-ID checks use
the captured game definitions. Runtime behaviour remains untested.

Evidence: 79 assertions each x86/x64, four Desktop builds, 321 SDK checks each,
four compatibility checks, Main 50 and Script Editor 87 regressions. Compiler process
behaviour was tested with a controlled fixture; actual K2 engine definitions were
read from KEY/BIF. No installed game assets were modified.

## 30. OdysseyResourceValidatorForm

Implemented on 9 December 2026. Connected resource/folder/project queueing, scope
and dependency selectors, profiles, actual SDK rule groups, selected/all validation,
progress/cancel, diagnostics filters, read-only opening, details, dependency views,
clipboard, summary and XML/log exports. Enlarged the designer's working area.

ResourceValidationService adds bounded read-only inspection through the existing
format readers, with source hashes, explicit coverage, archive expansion, duplicate
review, warning policy, cancellation and report exports. ResourceValidationResolver
uses local container/siblings, queued resources, optional project and explicit game
globals; ambiguous names fail. Seven FunctionLibrary examples cover the APIs.

Unsupported checks are labelled untested; successful parsing is not runtime safety.
GFF/table TLK references, dynamic dependencies, model effects and combat behaviour
are outside this run. Binary models require a selected game and matching MDX.
Limits are 10000 resources, 64 MiB per payload, 256 MiB total, and bounded findings.
Reports retain omitted/incomplete coverage; the results list caps at 10000 rows.

Old findings reject changed source/context. Explicit revalidation recaptures current
source metadata without changing the old report. Report/log exports cannot replace
inspected source files or resolved dependencies. Existing reports receive backups.

Evidence: 80 assertions each x86/x64, four Desktop builds, 321 SDK checks each,
four compatibility checks and Main 50 regression. A stock K2 module and engine
include resolution were read without changes; module bytes remained identical.
Designer output was visually inspected. No installed game assets were modified.

## 31. OdysseyDeveloperTerminalForm

Implemented on 9 December 2026. Replaced the empty designer with a live terminal
view: owned session or existing current-user PID, endpoint refresh, command input,
streaming output, Enter/Up/Down, XML colours/reload, help, logs, clipboard, history
clear and owned-session reset. Main binds the shared SDK session.

TerminalCommandClient now exposes read-only endpoint discovery. TerminalPalette
moves the existing XML parser into the SDK for both terminal hosts, while the
console keeps a compatibility adapter. TerminalCommandHistory provides bounded
session history with unfinished draft/caret restoration. Four function examples
cover these additions. DesktopTerminal accepts client cancellation.

Attached terminals retain their own game/documents and are not closed by the form.
Owned sessions can receive a captured desktop game profile and preserve documents
between commands. Stop Waiting disconnects the client; submitted commands can still
finish. Unknown outcomes are explicit and commands are never retried automatically.
Output queues/history are bounded and display truncation is reported. Logs receive
backups and cannot replace the configured executable or XML palette.

Evidence: 48 assertions each x86/x64 using real SDK terminal processes, four Desktop
and four Terminal builds, 322 SDK checks each, four compatibility checks, six console
XML/native-colour tests and Main 50 regression. The palette migration's default
adapter was corrected after malformed-XML startup tests exposed an uninitialized
fallback. The attach test needed the WinForms Shown event processed before checking
endpoint discovery. No installed game resources were modified.

## 32. OdysseySDKDiagnosticsForm

Implemented on 9 December 2026. Connected actual SDK/assembly/API inventory,
category/check selection, independent reruns, result filters, properties, exception
details, output/report controls, progress/cancel and live performance sampling.
Enlarged the designer's inventory/results area and corrected labels that implied a
service-registration registry or guaranteed runtime health.

SdkDiagnosticsService exposes inventory, process samples, fourteen independent
checks and TXT/XML/JSON/HTML/CSV exports, with six FunctionLibrary examples. Checks
exercise in-memory GFF/archive/table/TLK/layout operations, bytecode inspection,
installation paths, runtime/dependency observations and terminal/MCP availability.
They do not launch games, plug-ins, a terminal or an MCP server. API presence and
unconfigured optional games are distinct from failed checks.

Cancellation retains completed and explicitly unrun checks. Context changes discard
interrupted-context results. Reports preserve exceptions and untested coverage;
HTML escapes diagnostic content. XML/JSON/text identify the SDK/runtime context.
Performance sampling reads real memory/CPU/thread/GC counters without forcing GC,
and stops its timer while the window is hidden. Exports respect host protection,
back up replacements and cannot replace SDK settings or application binaries.

Evidence: 67 assertions each x86/x64, four Desktop builds, 322 SDK checks each,
four compatibility checks and read-only actual K2 path inspection. Tests cover all
five report formats, category/rerun actions, real timer updates, injected check
exceptions, cancellation and context changes. Designer output was visually checked.
No installed game assets were modified.

## 33. OdysseyToolsOptionsForm

Implemented on 9 December 2026. Replaced prototype switches with grouped, described
preferences backed by real consumers: launch game/startup actions, resource browser
sources/duplicates/tooltips, bounded SDK catalogue cache, recent projects, new-project
and import defaults, script fonts/line numbers/wrapping/tab stops/syntax colours,
shared compiler profile/defaults, window bounds/background appearance, terminal
input/history/completion/output limits/fonts/XML palette, and local diagnostic logs.

Added SdkHostPreferences/HostPreferenceService, transactional related configuration
writes, TerminalHistoryStore, root-command suggestions and bounded ScriptSyntax
colour spans. Ten FunctionLibrary examples cover the new APIs. History persistence
is opt-in, capped at 1 MiB, and serialized across host processes. The catalogue cache
retains indexes only. Syntax colours do not validate language semantics.

Import/Export/Defaults operate on drafts; Apply validates fonts/values and checks all
configuration destinations against their captured originals, backs up replacements,
and publishes preferences/compiler/palette together. Cancel retains live settings.
Malformed XML is preserved and can be repaired using the form. Active document
buffers are retained; new-document/compiler defaults apply when windows next open.
The browser uses inclusion changes on Refresh, and default-game changes on restart.

SDK/MCP status explicitly identifies unsupported prototype features: HTTP/SSE and
network authentication/automatic server startup, automatic updater, document recovery,
workspace restoration and undefined experimental/compatibility modes. They are not
presented as working switches. Game Configuration retains installation-specific
write protection. No global checkbox disables mandatory structural checks or dirty
save prompts. The Options form does not start a server or execute compiler commands.

Evidence: 55 assertions each x86/x64, four Desktop builds, 322 SDK checks each and
four compatibility checks. Regressions: Main 50, Script 83, Import 83, Terminal 47
(without optional installed-game assertions). Testing caught and fixed a broken
three-argument browser ABI, formatting events that marked empty source tabs edited,
and an unintended change to the import Ask default. Designer output was inspected.
No installed game assets changed.

## 34. OdysseyDocumentationForm

Implemented on 9 December 2026. Loads the real bundled/source/custom local guides;
Desktop builds now package repository Markdown. Connected contents, index, search,
case/word/title filters, history/home/adjacent navigation, local relative references,
bookmarks/rename/remove/clear, zoom/find/copy, MD/TXT/RTF export, print preview and
pagination, refresh/cancellation, and explicit repository/release/issue links.

DocumentationCatalog captures UTF-8 topic snapshots and hashes, reports skipped files,
and bounds file size/count, directory traversal and search results. It never follows
links or executes guide content. Relative references cannot escape the chosen root.
DocumentationBookmarks uses bounded XML, stale-write checks and backups. Malformed
bookmark XML remains preserved and blocks bookmark writes while guides remain usable.
Six examples cover discovery/search/reference resolution/bookmarks/online addresses.

The viewer preserves source Markdown rather than claiming HTML rendering. Online
commands open a browser only on request; View Releases does not claim an automatic
update check. Custom local documents may not exist at their corresponding online
path. Copy/save never execute examples. Print tests render to memory, not a printer.

Evidence: 53 assertions each x86/x64; four Desktop builds; 322 SDK checks each;
four compatibility checks; visually inspected designer. Tests exercise real packaged
guides, immutable snapshots, cancellation, limits, traversal rejection, malformed and
stale bookmarks, exports, clipboard and pagination. Testing found initially disabled
bookmark toolbar controls, which are now updated with real selection state. No game
assets, network submissions or printer jobs were changed.

## 35. OdysseySDKReferenceForm

Implemented on 9 December 2026. Reads actual managed metadata and optional compiler
XML comments in a temporary reflection-only AppDomain, then unloads it. No inspected
initializer, getter, attribute constructor or example executes; source files are not
left locked. Connected assembly/XML selection, visibility/inheritance/obsolete and
member-kind filters, search, navigation history, declaration/parameter/return/exception
views, inheritance/interfaces, read-only metadata and XML/source examples.

SdkReferenceCatalog maps compiler IDs for overloads, by-reference and multidimensional
arrays, generic methods and constructed nested/inherited generic types. API declaration
text is a metadata view, not a complete compilable source file. FunctionExampleCatalog
extracts actual C# 4 public-static method bodies while respecting comments, escaped
strings and verbatim strings; Desktop packages FunctionLibrary.cs. Related examples
are labelled source matches, limited to twenty, and never executed. Four new function
examples cover metadata inspection, XML IDs, export and example extraction.

XML/JSON/HTML/Markdown/text exports preserve captured data; HTML escapes comments.
Generate HTML writes a backed-up standalone index. Source lookup explicitly opens
repository search and does not promise an exact revision/file mapping for external
assemblies. Custom XML paths survive refresh and are protected from export. The
Documentation action opens the integrated guide browser. Cancel retains prior data.

Evidence: 48 assertions each x86/x64, four Desktop builds, SDK 322 each and compatibility
4. A compiled fixture proves attributes/static initialization do not run, generic IDs
match compiler XML, and inspection releases file locks. Tests also inspect the actual
SDK and packaged examples, exercise all five export formats, clipboard, filters,
selection-preserving reload and cancellation. Designer inspected; Generate HTML caption
shortened to fit its button. No installed game assets changed.

## 36. OdysseyGithubRepositoryForm

Implemented on 9 December 2026. Connected repository metadata, first-page releases,
issues (excluding pull requests), commits by branch/count, branches and contributors;
selection-aware links/copy menus, issue text/state filters, release notes and actual
asset selection, source ZIPs, stable-release version checks, refresh and cancellation.
Open issues metadata is labelled issues/PRs because GitHub combines those counts.
Text search covers only the fetched page. Update checks compare numeric tags with the
installed SDK assembly version; nonnumeric tags remain explicitly uncomparable.

GithubRepositoryClient uses public GET requests, bounded JSON/stream sizes, known
HTTPS GitHub redirect hosts, cancellation, readable per-section failures, and local
rate-limit cooldown without automatic retries. Downloads require explicit selection,
check advertised size and SHA-256 when supplied, stage writes, recheck destination
identity, preserve backups and never install/extract/execute. Source ZIPs carry a
locally calculated hash, not a claimed server digest. Desktop guards its settings,
application directory and protected game outputs. Five FunctionLibrary examples added.

Evidence: 59 integration assertions each x86/x64; four Desktop builds; SDK 322 each;
compatibility 4; designer inspected. Fixtures cover malformed JSON, partial failure,
PR filtering, ref encoding, absent/nonnumeric releases, digest/size failures, concurrent
output edits, cancellation, backups, API cooldown and real UI actions. One live SDK
metadata read in a .NET Framework 4.8-targeted host succeeded for LordVaderCW/Odyssey
(main, GPL-3.0). An initial ad-hoc harness without TargetFrameworkAttribute used legacy
TLS defaults and failed; correctly targeting 4.8 resolved it without changing global
TLS settings or certificate validation. No repository writes or game changes occurred.

## 37. OdysseyAboutOdysseyDesktopForm

Implemented on 9 December 2026. Replaced designer placeholders with actual Desktop
and SDK assembly metadata, target framework, process/OS architecture, CLR, module ID,
process counters and captured SDK API presence. Declared Desktop product, description,
author and Debug/Release assembly metadata. The displayed OS value is explicitly the
runtime-reported value, which can reflect Windows compatibility reporting.

SdkHostInformation captures existing loaded metadata without activating assemblies,
reads bounded strict UTF-8 LICENSE and THIRD-PARTY-NOTICES.md, preserves exact source
text and hashes, and exposes literal attribution sections. Missing, malformed, empty
or oversized notices remain unavailable; unknown upstream licence terms are never
inferred. Both actual notice files are copied into all Desktop build outputs.

All tabs, notice selection, full third-party notices, clipboard, TXT/XML export,
refresh, documentation callback, project/contributor links and Close are connected.
Reports identify captured values and include local paths; exports protect loaded
assemblies, settings, preferences and source notices, backing up replaced reports.
Three new FunctionLibrary examples cover capture, export and recorded attributions.

Evidence: 40 assertions each x86/x64; complete solution builds in Debug/Release on
both architectures; SDK 322 each and compatibility 4. Final regressions also pass
Main 50, SDK Reference 48 and GitHub 59 on both architectures. Tests cover actual
versions/framework, source hashes, notice gaps/bounds/encoding, structured XML,
clipboard, backups, protected files, refresh and borrowed-session ownership.
Designer reviewed on x86/x64. No installed game or mod assets changed.

## Final verification and limits

All 37 forms received sequential implementation and workflow checks. Evidence is
under ignored Build/Diagnostics/DesktopIntegration; per-form test sources remain in
OdysseyDesktop/Tests, which the existing user .gitignore intentionally excludes.
The ignore rule was preserved. No commits were made by this implementation pass.

Validation and static previews do not certify game-engine behavior or resolve the
Rhen Var combat crash. External compilation/conversion still requires configured
external tools. Section 33 records future recovery/workspace restoration, network
MCP and automatic update features; no inactive switches imply they are implemented.
