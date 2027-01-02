# Professional desktop workspace

## Architecture audit and retained systems

The host is an existing .NET Framework 4.8 C++/CLI Windows Forms application built with Visual Studio 2022/v143. The shell previously used native menus, nested split containers and mostly native input controls. Curves, dope sheets, waveform/timelines and schematic articulation are custom GDI+ controls. `DocumentSession` owns actual SDK project data, compact edit history, audio and the playback clock. `ProductionWorkflow` owns the durable guided workflow. Recognition, forced alignment, generation and the Unreal bridge already have independent processing paths.

The overhaul retains those boundaries, project/resource formats and integrations. There is no C# Forms project, browser UI, new rendering package or third-party docking dependency. The SDK change adds audio-device playback-rate support to its existing worker; the generation and phonetic algorithms are unchanged.

## Reusable UI layer

`UI/OdysseyUI.h/.cpp` contains the centralized palette and typography, flat strip renderer, command/icon registries, themed buttons/toolbars/menus/tabs, tree, data grid, property sections, text output and pipeline controls. `UI/OdysseyDockManager.h/.cpp` owns reusable dock groups and floating windows. Existing editor controls are extended rather than duplicated. Native Windows input/accessibility behavior remains available for text, numeric, combo, grid and property editing.

The supplied palette is centralized in `OdysseyThemeManager`. Custom curve and timeline rendering uses semantic palette roles. Application Settings > Appearance Settings > Theme and Colour Palette provides Light and Dark preset bases (legacy Slate preferences migrate to Dark), persisted in `%LOCALAPPDATA%/OdysseyLipSync/theme.txt`. Palette revisions invalidate cached graph, waveform and icon rendering. The schematic preview retains its dark viewport background. Icons are cached antialiased monochrome drawings, with compact transport icons and 24-pixel main-toolbar icons. Drawing brushes and pens are cached for the application lifetime; temporary graphics paths, bitmaps and owned graphics objects are explicitly disposed.

The main menus are File, Edit, View, Dialogue, Audio, Animation, Characters, Tools and Help. File includes project properties and validation. Audio groups the Speech Editor with phoneme timings and playback. Tools > Unreal Engine offers OdysseyDNA and separate project and current clip exports. `OdysseyCommandManager` binds toolbar and menu entries to the same action and availability predicate. It updates contextual and checked states. The guided workspace is the sole application layout. The Advanced Editor switch and Full editor shortcut are retired, including automatic switches from older commands. Find dialogue, extraction, line editing and project properties use a lazily created Dialogue resources document tab; character selection and output use their existing guided surfaces. Internal compatibility controls remain for older processing handlers and verification, but cannot be exposed as a second workspace.

## Workspace and docking

Project Explorer uses the settings sidebar's flat presentation: 36-pixel logical rows, a full-width selection surface with a navy accent edge, indented labels and bold project/category headings. Existing asset icons are retained. Small disclosure chevrons replace native plus/minus boxes and connector lines are omitted. The underlying TreeView retains native keyboard navigation, selection, context menus, double-click activation and file drops. Long labels use ellipsis with vertical scrolling available. This presentation is scoped to Project Explorer; channel trees keep their checkboxes and track colours.

Project Explorer fills the fixed left column below the character selector. View > Focus Project Explorer moves keyboard focus to the tree. Dialogue System, Character Preview and Facial Expression Control are dockable. As of 1.4.6, the screenplay Character selector is a fixed, compact strip above Project Explorer, without a titlebar or docking controls. Legacy character docking entries are ignored on restoration. Panel shells and splitter gaps use the plain theme panel background; single-panel dock hosts avoid an extra background fill. The central Dialogue System has its own shared title bar and four document tabs: Screenplay, Dialogue Sync, LipSync Director Cues and Timing Tuning. Output is a resizable text pane below those tabs, inside Dialogue System; it never displaces the full-width animation workspace. View > Output (Ctrl+Alt+O) and the bottom Output button toggle it. Its close button and Escape hide it; unpinning enables auto-hide when focus leaves. Source and severity filters, Clear, Copy, Wrap and Follow operate on a bounded in-memory log while the complete processing log stays on disk. Pane visibility, height and pin state persist with the workspace layout. The guided shell retains docking, floating, visibility, collapse and predefined layouts for its registered panels. The fixed Character selector is outside that registry and remains in the left column.

View > Workspaces provides Default, Screenplay Editing, Phonetic Analysis, Animation Authoring, Character Preview and Unreal Engine Export presets. View also provides panel visibility toggles and Reset layout. Placements, visibility, active tabs, split ratios, collapsed state and floating bounds are saved to `%LOCALAPPDATA%/OdysseyLipSync/ui-workspace.json` on a successful close. Corrupt settings fall back to the default layout; floating bounds are constrained to an available screen. Tests use a separate settings path.

The default layout puts Project Explorer, document tabs, Character Preview and the character/expression panels in the upper row. The animation editor spans the entire lower row, including the width beneath Project Explorer and the expression panels. The shared horizontal splitter adjusts both rows. Existing version 3 layouts retain their widths, proportions, visibility and selected tabs with this arrangement. Dock tabs are custom-painted and hidden for single-panel groups. Panel identity comparisons use ordinal string value equality so deserialized IDs cannot duplicate pages.

Panel titles sit flush at the group's outer edge, directly above a separately framed content body. The dock-tab wrapper adds no border or inset around the title. Navy/white styling, rounded right corners, icons and title customization remain available; an explicit custom header margin still applies.

The main document tabs are Screenplay, Dialogue Sync, LipSync Director Cues and Timing Tuning, with a separate Output pane underneath. The lower workspace has Dope Sheet, Curve Editor, Phonemes, Visemes, FDS Controls, Overlay and Timeline. Existing controls are reparented into the shell, preserving their actual session and edit handlers. The former guided layout is retained privately only while its command handlers are migrated; it is disposed with the workspace.

## Data and properties

The Screenplay document contains the complete formatted reader. The duplicate Dialogue grid subtab has been removed; Dialogue Sync is the guided dialogue grid. Match and word grids retain their existing SDK object bindings, resizable/sortable columns, multi-selection, keyboard navigation and row-copy menus. Review cells receive semantic warning/success presentation. Follow dialogue uses the common playhead and actual half-open match intervals. RichEdit pixel scrolling centers the spoken paragraph; viewport-sized document margins let the first and last paragraphs center too.

Timing Tuning permits inline start/end edits before and after forced alignment. Validation rejects nonfinite, reversed, overlapping and out-of-recording intervals. After alignment, word text stays protected while timings remain editable. Saving runs off the UI thread, backs up prior resources, remaps phonemes through edited word and gap intervals, rematches dialogue and invalidates generated animation. Create animation applies the saved timing overrides again and preserves manual/locked tracks. Source screenplay editing is available through Dialogue > Screenplay Writer, preserving identity tags and rematching semantics.

`OdysseyPropertyInspector` uses reusable collapsible sections and text, numeric, enum and checkbox editors, retaining control instances when bindings refresh. Its edit events pass through session validation/undo; complex values use the existing property editor. Compact Output keeps its filtering/copy/clear commands in the context menu, while the Output document retains its full toolbar.

The inspector uses reusable category descriptors that write through to the actual project, rig and selected dialogue. Categories include character/project, articulation, phoneme language, expression settings, topology/rig, Unreal bindings, animation overview and export sampling. Changes pass through existing validation and undo. DNA configuration opens OdysseyDNA. Viseme configuration reveals the actual SDK English-profile timeline; this change does not invent an editable profile that generation would ignore.

## Animation and transport

Selecting the Animation document expands the existing authoring workspace into that document; leaving it restores the lower editor. Animation data is no longer presented as a generic property box. The same graph/session is reparented, so key editing, undo and playback remain shared.

The status bar retains a progress indicator, including guided background jobs and Unreal connection startup. Application Settings retains the original flat sidebar design with section headings and indented pages and a fill-docked options region. Facial Setup section bodies explicitly reserve their header height and recalculate editor bounds during resize, fixing hidden fields inside expanded categories.

Track navigation groups Jaw, Lips, Tongue, Mouth corners, Cheeks, Eyes, Eyebrows, Facial expressions and FDS controls. Search, visibility checkboxes, group visibility, channel isolation and locking operate on real curves. The dope sheet keeps aligned flat track rows. Track metadata is cached so editing key values does not rebuild native tree nodes.

The authoring shell uses labeled editing commands, colored track swatches and a translucent active-curve fill. Time/value inputs and automatic, flat and linear tangent commands remain visible in a second toolbar row. Plotting, hit testing, sampling and dope-row coordinates use the same plot origin. Numeric key values are also available through the key-properties button and context menu. Mouse-wheel input never changes editor tabs; the graph retains its zoom and pan gestures.

Existing key insertion, drag/release, multi-track box selection, numeric editing, batch interpolation, Bezier handles, auto/flat/linear tangents and compact undo remain. Fit selected, fit all, overlay, frame snapping and 0.1-second snapping are available. Ctrl+click cycles interpolation; Ctrl+wheel zooms time; Ctrl+Shift+wheel pans; Shift+wheel scales values; Ctrl+middle resets; M adds a shared marker. Ctrl+Z / Ctrl+Y work with focus in the graph. Dense key rendering is clipped and pixel-coalesced; keyframes are not child windows.

Opening a guided workspace now loads its selected recording and saved animation through the background audio path without starting playback or launching Unreal. The project title uses explicit workspace state rather than inherited window visibility.

The Integration toolbar's single OdysseyDNA command directly opens or reconnects to the configured preview host. It requires no matched script or generated animation and leaves playback unchanged. The menu uses the same command; the redundant viewport launcher and maximise button are removed. The former preview microform and redundant Launch Unreal button have been removed.

Application Settings > Unreal Engine owns the editor executable, preview project and face mesh configuration. Existing `%LOCALAPPDATA%/OdysseyLipSync/metahuman-preview.json` values are retained. Changes are validated and saved atomically; closing without saving leaves the Unreal configuration unchanged. The non-visual PreviewController owns connection lifetime and sends the shared session's live frames. Unreal process discovery/startup run on a worker, with connection completion marshaled to the Forms thread. Connection status and failures appear in the main application's status/output rather than another window.

When a saved bundled preview-host path no longer exists after moving the installation, settings resolve the host relative to the running application and persist the recovered path. Existing project paths and missing custom projects retain their explicit selection. A missing Unreal editor can recover from the configured engine installation. Interactive launches respect Unreal's Live Coding configuration.

Application Settings retains the branded icon and groups pages as follows:

- Application Settings: Paths (read-only installation, user settings and current-document locations).
- Appearance Settings: Theme and Colour Palette; Control Customisations.
- Unreal Engine: Engine Settings; Engine Paths; Plugin Management; RigLogic Bindings.
- LipSync Settings: Frame Rate; Character Rig; Bindings.

RigLogic Bindings and LipSync Bindings open the same draft mapping editor. Animation FPS updates the active project's generation settings; preview FPS controls the current session's update cadence. Save applies changes; Cancel discards the draft. Playback speed, looping and subtitles remain in the main workspace.

Control Customisations independently switches panel title icons, options menus and close buttons, and configures title/icon alignment (Left, Center, Right), title height, icon width/height, padding and margin in DPI-scaled logical pixels. All workspace panel titles use navy with white text/icons and rounded right corners. Heights expand when required to fit the icon and padding. Title icons and panel actions are enabled by default. Preferences are atomically stored in `%LOCALAPPDATA%/OdysseyLipSync/control-settings.json`, loaded before window construction and applied to all existing and future panel headers. Invalid or unsupported files fall back to defaults. Headers suppress the overflow chevron. Window panel commands remain available regardless of header visibility. Control edits update the pinned SettingsControlPreview using draft metrics. Save publishes those preferences to open windows. Theme and DNA previews remain live and independent of the draft. Cancel, Escape, closing or disposing Settings discards the draft and restores the original theme and DNA. The LipSync logo assets are unchanged.

`--verify-unreal <evidence-directory> <project>` exercises the real command, seeks, native acknowledgements and repeated connection against a configured Unreal host. Run this exclusive stream test only when another desktop instance is not writing to that host. `Tests/Verify-RunningUnrealPreview.ps1` instead verifies repeated reopen requests against the current editor without replacing its desktop stream, restarting either app or changing playback. A running-session test does not establish cold-start behavior.

Transport provides load selected recording, return to start, previous/next dialogue, separate play/pause/stop, loop, CC, follow, speed and zoom. Shift+drag creates an audio selection; its context menu enables a loop region. Waveforms show dialogue boundaries and, when zoomed, phoneme boundaries. Natural completion returns to zero. Loading a different recording clears its loop region.

`DocumentSession` is the sole playback authority. MCI device position drives audio playback; the session clock drives animation-only playback. Playback-rate commands go to the same device worker. The controls subscribe to session position changes; their worker/timer mechanisms prepare drawing data and do not introduce playback clocks.

## Threading and ownership

### Unreal return and native recording

`FaceFeedback` and `FeedbackCapture` isolate incoming evaluated Unreal controls from the outgoing `DocumentSession`. OdysseyDNA publishes `CTRL_expressions_*` values after speech/content-pack/regional composition and before RigLogic deformation. This is the OdysseyDNA preview's evaluated animation, not arbitrary animation on every actor in an open level. Neutral controls are included so ending a pose cannot leave held values in the recording.

The protocol is a versioned `odyssey.face-feedback` JSON sidecar at `<frame-file>.feedback.json`, with the desktop session ID, native stream ID, monotonic sequence, engine time, desktop playback time, character, pose and controls. Payloads are limited to 64 KiB and 512 channels. One native background write is allowed at a time at a maximum of 30 Hz. Desktop I/O and parsing use the existing bridge worker; stale, malformed and mismatched-session returns never interrupt outgoing playback. Captures use native elapsed time so independently playing Unreal loops can be recorded while desktop audio is paused.

The animation workspace's Unreal return view displays live values and recent curve traces. Record return / Stop recording attach a separate manual, editable take to an existing `AnimationGraphControl`. Save captured animation writes SDK facial-animation JSON on a worker. It does not overwrite the current speech project or automatically feed returned controls back to Unreal. A stream/character change, disconnect, gap over 250 ms, five-minute duration or two-million-key limit stops capture and retains the partial take.

OdysseyDNA also has Record animation, Stop recording, an animation name and Save Animation Sequence controls. `FOdysseyFaceRecorder` captures evaluated expression controls and local head/neck transforms, then creates a real 60 FPS `UAnimSequence` against the character's face skeleton. Assets are saved with unique names under `/Game/Odyssey/Animations`; existing assets are not overwritten. Use them on a compatible MetaHuman face in Sequencer, overlapping sections for blends, or an animation graph in a level. Keep the character's RigLogic/post-process animation graph enabled. These are face/head takes, not body, camera, material or groom recordings. UObjects, animation-model mutation and package saving remain on Unreal's game thread; background file streaming uses immutable text snapshots. Very long native asset saves may briefly block the editor.

- Recording metadata, screenplay loading, match/alignment loading and saved pipeline validation run on background workers. Versioned results prevent a late result from replacing a newer selection.
- Matching, alignment, generation and guided export retain their existing background workflow and cancellation semantics.
- Direct animation/phoneme export, Unreal baking/export and audio analysis now run on the host worker. Exports capture independent curve/phoneme/rig snapshots; source edits do not race export. Unreal audio is staged to an owned temporary file before replacement.
- Waveform peak calculation, curve sampling and generation-preview calculation remain asynchronous. Static drawing is cached separately from the moving playhead.
- Sorting large screenplay grids runs off-thread; rendering requests only visible row values.
- UI callbacks bind results only on the Forms synchronization context. Closing controls reject late worker completions. Parent controls own their children; the docking manager additionally owns floating/hidden panels.

Small command-state checks, view-model snapshots, property validation, native control layout and painting remain on the UI thread. Existing project open/save/history serialization has not been replaced with a new transactional storage engine; exceptionally large project saves can still block while committing. This is a remaining performance boundary, not a claim that all application code is now asynchronous.

## DPI and validation

### Odyssey Light branding

The Light preset follows `OdysseyLipSync_Colour_Theme_Specification.pdf` and its expanded companion: Odyssey Navy (`#0D304E`), Smoky White (`#FCFCFC`), cool shell/workspace surfaces, and separate tokens for hover, pressed, disabled, focus, selection, status, viewport geometry, animation curves, playhead and waveform. `OdysseyPalette` remains the shared source; application controls consume semantic roles rather than local RGB literals. Dark and Slate remain available with suitable foregrounds for their active surfaces. Existing logo assets and the ribbon's logo drawing path are unchanged.

The existing button, tab and toolstrip renderers apply the state colours without changing layout, fonts, docking or command wiring. AutoKey uses success green and enabled directions use navy; the active return-recording stop button uses recording red. Curve swatches retain their specified colours while track names use readable text. The native caption receives navy/white through DWM on supported Windows versions; unsupported versions retain their native caption. WinForms `DrawToBitmap` captures do not reproduce the DWM-composited title bar.

The `--theme` regression selector checks the specified tokens, rendered button/tab/toolbar states and unchanged geometry across Light/Dark/Slate switches. Full-window and state captures are written alongside the test report in `Build/ls-theme`. Existing native input widgets retain their OS-rendered borders, checkbox glyphs and disabled rendering; the application does not replace them with a new control framework.

Startup restores the saved workspace in `MainForm::OnLoad`, after initial scaling and before the window becomes visible. Construction holds the host layout until both workspaces are attached, themes each workspace once, and leaves the advanced editor hidden. The UI timer starts after restoration. Docking reuses an existing tab when selecting a panel already in the requested region, avoiding control recreation during preset and restoration passes. The main form also buffers its background painting.

The `--startup` regression selector checks restoration before visibility, tab reuse, hidden-panel recovery, moving between regions and preserving changes across hide/show. On 28 December 2026, the local offscreen constructor-through-first-display check measured 1.643 seconds before this change and 1.238–1.359 seconds across three fresh-process checks afterward. These timings exclude process/CLR startup and do not measure physical display flicker. The Release/x86 build passed 14,572 assertions, layout verification, native interoperability and .NET 4.0 compatibility checks; evidence is in `Build/ls-startup`.

The Windows 10 compatibility manifest and .NET Framework PerMonitorV2 configuration follow [Microsoft's Windows Forms high-DPI guidance](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/high-dpi-support-in-windows-forms). The shell uses DPI-aware Forms/container scaling, layout panels, splitters and overflow toolbars. Curve plotting and hit testing use logical coordinates and physical-resolution backing bitmaps.

`Tests/Run-Tests.ps1` builds the C++/CLI host and SDK, runs the SDK/desktop regressions, direct interoperability test, offscreen UI workflows and the C# 4/.NET 4.0 compatibility compilation. Added checks cover command sharing/availability, 20,000 virtual rows, property write-through, workspace presets/persistence, inactive tabs, hidden/collapsed panels, small/empty dock layouts, actual audio-device rate changes, loop behavior and end-of-playback reset. UI verification covers real gestures, asynchronous exports and resizing through 3840×2160. Evidence is under `Build/Diagnostics/LipSync`.

A separate smoke run loads a copy of the Vitiate workspace, checks acoustic phonemes/curves and playback, records full-workspace images and measures interactive commits/seeks. The user's source project is not modified by these tests. Mixed-DPI physical-monitor transitions still require hands-on hardware validation; pixel-size screenshots alone do not establish that result.

## Scope boundaries

- The embedded viewport is explicitly a schematic FDS projection. Actual DNA-derived shaded/wireframe geometry remains in the connected OdysseyDNA Unreal viewport. No schematic is labeled as a real MetaHuman mesh.
- Tools > Plugins reads the SDK registry, checks local speech dependencies and shows compatible plugin metadata. The bundled C# 4 speech plugin handles word recognition and phoneme alignment through the SDK. Startup and refresh diagnostics go to View > Output.
- The SDK's default English viseme profile is displayed, not exposed through a disconnected editable configuration.
- Dialogue > Screenplay Writer keeps a source draft beside a formatted preview. Applying to a production checks the source revision and uses the script worker, history and rematching workflow.
- Docking supports five reusable groups and floating windows, not an arbitrary nested docking graph. Main-window bounds are managed by Windows; panel arrangements persist.
- Large project save/open snapshots and exhaustive mixed-monitor DPI testing remain follow-up performance/validation areas. No claim of production certification across every display, codec or input-size combination is made.

## Earlier visual-pass validation on 18 December 2026

The staged x86 Release build passed 12,765 regression assertions, native interoperability, the complete offscreen layout/editing/export workflow and the .NET 4.0 API-compatibility compile. The Vitiate-copy smoke run loaded 246 acoustic phonemes and 77 curves. In that run, 240 seeks averaged 1.50 ms and 60 compact curve commits averaged 1.97 ms, including UI-message processing. These are local interaction timings, not a guarantee of 60 FPS on every character/GPU. Populated shell captures cover 1280×720, the 1672×941 reference size, 1920×1080, 2560×1440 and 3840×2160.

## Reference-driven visual iteration

The second pass adds grouped command captions, a responsive monochrome toolbar, custom-painted tab surfaces and focus/hover button states, a blue active panel header, asset icons, a single integrated transport/waveform strip and a cached schematic head guide. All theme colors remain centralized; the wire guide is explicitly labeled as schematic rather than DNA geometry. The toolbar uses overflow when all command labels cannot fit. The layout remains resizable through native splitters.

Additional regressions exercise three consecutive JSON layout restores (no duplicate tabs), custom inspector edits and control reuse, compact curve dragging/undo, and dope-sheet hit testing. The full existing UI/editor/SDK/export harness passes. Reference-size and populated-resolution captures are generated by `--verify-production` using an isolated copy of the Vitiate workspace; evidence for the final iteration is under `Build/Diagnostics/LipSync/ProfessionalUIFinal`.

The final regression pass also catches hidden Output grids doing native layout inside audio-completion callbacks. Output now buffers messages while hidden or too small, flushes on visibility/size changes, and copies from its backing log; four assertions cover hide/write/show retention. Updates also check both the view and child-grid lifecycle and require the three diagnostic columns before adding rows. The view detaches visibility/size handlers before disposal; three additional assertions cover removed columns, child disposal and late messages. This fixes the no-columns exception during window teardown. Verification modes propagate UI exceptions to their failure report instead of displaying a modal exception dialog. The full UI workflow passes within its original 30-second deadline.

## Workspace restoration and transport follow-up

### December 18 refinement validation

The UI/timing/return-recording build passes **12,811 assertions**, native interoperability, offscreen layout/export workflows and the .NET 4.0 compatibility compilation. The isolated Vitiate copy loads 246 acoustic phoneme intervals and 77 curves; all 11 matched paragraphs center while following playback. The test run measured 240 UI seeks at 3.62 ms average and 60 compact curve commits at 1.79 ms average. Captures at 1280×720 through 3840×2160 are in `Build/Diagnostics/LipSync/UiRefinementsFinal`; theme/settings and captured-return views are in `Build/Diagnostics/LipSync/x86/Release`.

The UE 5.6 editor plugin compiles. `Odyssey.LipSync.FaceRecording` passes without warnings, covering native UAnimSequence creation, face-skeleton assignment, 60 FPS sampling, expression values, a head bone track, actual package saving, neutral control release and partial-capture preservation. Its report is `Build/Diagnostics/UnrealFaceRecordingFinal/index.json`. These are automated model/UI/asset tests; they do not claim visual verification of a blended performance in a populated level or physical mixed-DPI monitor testing.

Screenplay opens the original formatted, scrolling reader without a duplicate grid subtab. Catalog refreshes preserve the selected document view. Playback follows and centers the reader's actual dialogue ranges, including backward seeks and returning from another tab; hidden grids do not perform selection/scroll layout on every position update.

Opening a root dialogue document uses its populated companion production workspace when available. Standalone documents remain in guided mode, select an associated recording and load it asynchronously. Ancestor manifests are accepted only when the document belongs to one of their recording assets, preventing unrelated parent workspaces from taking over. Successful opens and saves populate File > Recent projects. The reusable RecentProjects store retains twelve normalized, deduplicated paths in `%LOCALAPPDATA%/OdysseyLipSync/recent-projects.json`; history writes are atomic and unavailable entries remain visible but disabled.

Unmodified Space toggles the existing play/pause commands and common playback clock. Held-key repeats do not retrigger transport. Editable text, numeric, combo and property inputs retain normal keyboard behavior. The guided workspace is the only application layout; the former Advanced Editor switch is retired.

`OdysseyUiDispatcher::StartWorker` ensures background workers capture the Windows Forms synchronization context on their owning STA thread. Audio, catalog, production, curve sampling, waveform, generation preview and grid sorting use this shared entry point. This fixes completion callbacks reaching native grids from a pool thread when workers started before the normal message-loop context was installed. Verification enables illegal-cross-thread checks and propagates unhandled UI exceptions instead of showing a modal dialog.

The latest staged Release build passed **12,775 regression assertions**, native interoperability, the full UI/layout/export harness and the .NET 4.0 compatibility compilation. Additional checks cover recent projects, guided routing, automatic audio loading, Space/held-key/text-input behavior, visible reader scrolling and preserved editing controls. A fresh root-document smoke run on a Vitiate copy verified 246 phoneme intervals, 77 curves and 11 matched dialogue paragraphs, with processing/edit/play commands available after reopening. Its 240 seeks averaged 2.85 ms and 60 compact curve commits averaged 3.07 ms including UI message processing. Current captures and reports are in `Build/Diagnostics/LipSync/WorkspaceRestoration`, covering 1280×720 through 3840×2160. These local timings and pixel-size captures do not establish hardware-independent performance or mixed-monitor DPI behavior.


## Facial setup, layers and shared subtitle state

`FacialSetupControl` replaces the generic guided property inspector and its duplicated section selector. It reuses themed collapsible sections and the custom `OdysseyStrengthSlider`. The character selector remains outside it. FPS and speech lead use compact editors (milliseconds in the UI, seconds in the model); the pair wraps as a unit when the sidebar narrows. Generation controls write the same validated `CurveGenerationSettings` used by the workspace and compatibility generation commands. The phoneme dropdown exposes the installed English profile; it does not advertise unsupported alignment languages.

`FacialLayerAuthoring` in the SDK defines expression, eye, eyelid, brow, mouth, jaw, cheek, forehead and head layers. Weight and enabled channels are ordinary manual animation curves named `ODYSSEY_layer_*` and `*_enabled`. Enabled state uses constant interpolation. Slider movement auditions a transient layer through the existing playback/preview state; release creates one undoable edit. A new layer activates on first drag; later strength edits preserve an existing layer's enabled state. Existing locked tracks reject edits. Manual layers survive regeneration and JSON round trips. The displayed intensity follows the playback cursor. Neutral attenuates facial controls; other layers add normalized strengths with clamping.

Preview and export share the layer compositor. Automatic FDS bake caches are ignored while source layers are present, preventing double application. Native `ODYSSEY_head_*` channels map to reference-relative head motion: yaw ±45°, pitch ±30°, roll ±25°, and translation up to 20% of the reference head-bone length per direction. OdysseyDNA composes these with its existing head animation. The native CSV importer writes a real head bone track in the resulting UAnimSequence. The desktop schematic remains an articulation guide, not a fully posed character mesh.

Application Settings > LipSync Settings > Character Rig and Bindings edit a cloned rig through explicit binding columns, topology rows, preset selection and JSON import/export. Save validates and commits the clone; Cancel preserves the project. The duplicate export/curve collection property boxes are removed; the existing animation editor and export commands remain accessible.

The transport uses the existing custom buttons for zoom, follow and cancellation as well as playback. Cancellation is an octagon with an X and an operation tooltip. Document grids receive a two-logical-pixel inset. Alignment and pronunciation-review details appear in the Output log. The bottom status bar contains only the progress control at the left, the current operation status, and version labels at the right. Plugin version comes from the configured project descriptor and is refreshed from the running plugin's feedback; app and SDK versions use their actual assembly metadata, displayed as three-part semantic versions: `LipSync: [Version] | SDK: [Version] | UE Plugin: [Version]`. `Version.h` supplies LipSync's version to both managed assembly attributes and native Windows version resources, keeping Explorer, About and the status bar consistent. The initial status is simply Ready. Alignment summaries are loaded with the selected recording's processing log, so timer updates do not append duplicate messages.

Status messages are resolved by `MainForm::RefreshStatus` for both playback-position events and the UI timer. Active operation progress takes priority, followed by guided background work and Unreal connection/startup errors, then the current guided workspace message. Unchanged text is not republished; related label changes share one layout pass. Assembly versions are read once and the plugin label changes only when its reported version changes. Playback no longer replaces the guided message with the project summary on every frame.

The status regression counts actual label changes during repeated playback ticks and seeks, checks that operation percentages and Unreal errors retain priority, and verifies guided transport retains the workspace status during play/pause transitions. The Release/x86 run passed 12,893 assertions plus layout, interoperability and .NET 4.0 API-compatibility checks.

Interactive window resizing uses the reusable `OdysseyLayoutBatch` after the first actual size change: suspend layouts and child-window redraw, then resolve final bounds and invalidate once at the end of the drag. Title-bar moves suspend the form layout and session visual notifications, without batching child redraw or recomputing workspace layout unless its size changes. The top-level window retains native visibility throughout; `WM_SETREDRAW` is only applied to its children. Programmatic resize, restore and maximize also batch their layout pass. Disposal restores redraw and releases the captured controls; hidden controls remain hidden. The playback clock and background operations continue during resizing. `TransportPositionChanged` continues to drive Unreal at the selected cadence while `PlayheadChanged` and UI `PositionChanged` are held. On release, visual listeners catch up once to the latest position. Feedback recording continues to consume returned frames while its trace painting is held.

The main timer runs at the selected preview cadence while playing or connected to Unreal, and at 100 ms while idle. Playback state changes update the interval immediately. Facial preview feedback invalidates only for a new frame or the transition from expired feedback back to the authored pose; repeated and absent feedback do not repaint the schematic. Hidden facial panes do not queue pose evaluations. The static schematic guide is rasterized into one reusable RAM bitmap per pane, rebuilt only for size, zoom, topology, font or theme changes and disposed with the control. Waveform and curve playback reuse their plot bitmaps and invalidate only the playhead strip; playback paints are coalesced, while paused scrubbing retains immediate feedback.

Settings > Unreal Engine > Plugin Management includes the built plugin package path, installation status and an Install Odyssey SDK plugin button. Detection and installation use a background worker. The shared SDK `UnrealPluginInstaller` also backs the terminal's existing `unreal install` command. It validates dependencies and the UE 5.6 project, copies into a private staging directory, excludes top-level build-host/intermediate files, and publishes only the completed folder. Existing installations and project descriptors are preserved. After installation, enable Odyssey SDK in Unreal's Plugins window and restart Unreal. Closing Settings waits for an active install; application disposal cancels the copy and cleans its staging files.

The resize/settings update passed 12,911 application assertions, layout/interoperability and .NET 4.0 checks, 322 terminal assertions, and a real packaged-plugin installation into an isolated test project. The tests verify resize layout counts and visibility, matching native/managed versions, asynchronous Settings installation, cancellation cleanup and protection of existing plugin files.

Subtitle visibility travels in both directions in the existing frame/feedback protocol. `ShowSubtitles` and an integer `SubtitleRevision` use last-change ordering, preventing stale packets from undoing a newer toggle. Legacy peers without those fields remain readable, but two-way synchronization requires the updated native plugin. No new playback clock or polling thread was introduced.

### Facial setup desktop validation

The x86 Release build passes 12,833 assertions, native/managed interoperability, offscreen settings/layout/export checks, and the C# 4 / .NET 4.0 compatibility compilation. Tests cover actual slider press/release commits, audition clearing, undo/redo, persisted enabled keys, locked tracks, layer/bake parity, head-channel round trips, and shared subtitle revisions. Settings screenshots cover Light, Dark and Slate, including the new rig editor.

The isolated Vitiate-copy workflow loads 246 acoustic phoneme intervals and 77 curves, follows all 11 matched paragraphs, and captures populated layouts from 1280×720 to 3840×2160. Local measurements during a concurrent native build were 7.82 ms average per UI seek and 3.77 ms per compact curve commit. Reports and captures are under `Build/Diagnostics/LipSync/FacialSetupFinal`; standalone facial controls are captured at 260 and 390 pixels in `Build/Diagnostics/LipSync/x86/Release`. These checks do not constitute physical mixed-monitor DPI testing.


The UE 5.6 editor plugin builds successfully. All four native suites pass with **zero warnings**: `FrameProtocol`, `HeadMotion`, `StandardCurveImport`, and `FaceRecording`. They cover the shared subtitle envelope, normalized head-layer composition, actual native head-bone keys alongside facial float curves, and saved native recordings. The report is `Build/Diagnostics/UnrealFacialSetupFinal/index.json`. These are native automation checks, not a claim of manual viewport inspection of the new build in the user's existing editor session.

The desktop binaries were installed with hash verification and rollback copies in `Build/Backups/FacialSetup-20261218-204835`. The matching native build is staged in `Build/Unreal/FacePreviewPackage/HostProject/Plugins/OdysseySDK`. `Build/Diagnostics/Install-FacialSetupPreview.ps1` checks the passing native report, refuses to overwrite a loaded plugin DLL, backs up the preview host plugin, and verifies copied files. Installation into the running preview host requires that editor session to release its DLL.


### Generation-settings responsiveness (18 December 2026)

Facial Setup interpolation, fitting/Bezier options, speech lead and FPS no longer use
whole-project snapshots or `CommitProperties`. `DocumentSession.GenerationEditState`
stores a small, independently copied settings history entry and raises
`GenerationSettingsChanged`, avoiding curve validation, serialization and full editor
rebuilds when changing or undoing these settings. Animation data remains unchanged
until Create Animation runs through the existing background generation pipeline.

`ProductionWorkflowControl` queues isolated settings requests on a dedicated
`BackgroundWorker`. Validation, manifest loading and atomic disk writes run there;
completion updates the live model on the Windows Forms synchronization context.
Only the latest pending request is retained during rapid edits. Workspace-changing
commands and closing are guarded while saving; failed saves report an error and
leave the previous live settings intact. The Generation Settings dialog shares this
path. Undo and redo persist through the same queue. Workers do not read UI controls
or serialize the live animation project. Disposed controls ignore completion.

Validation: Release build, 12,853 regression assertions, offscreen layout, native/SDK
interop and .NET 4 compatibility passed. Twenty queued setting edits with 30,000
animation keys took 3 ms in the regression fixture; this measures the UI enqueue
path, not background disk completion. Tests cover latest-value persistence,
settings-only and mixed snapshot history, and failed-save preservation. Evidence:
`Build/Diagnostics/interpolation-background-tests.log` and
`Build/Diagnostics/LipSync/x86/Release/sdk-tests.log`.


### Master curves, explicit expression keys and native profiles (18 December 2026)

The animation track tree has a Master entry. It samples every source, authored,
layer and FDS curve together, independently of search and visibility filters.
Sampling still uses the existing single background sampler and clipped bitmap
cache. The master plot supports navigation and seeking; selecting a channel
returns to key editing. No native window is created per key.

Facial Setup expression rows use a full-width label and slider with compact
strength, enable, insert-key and remove-key controls below. Enabling and dragging
only change the transient audition dictionary; releasing a slider never writes
animation data. Multiple enabled auditions compose together. Insert and remove
operate at the playhead (remove tolerance: half a frame), honor locked channels,
and retain undo/redo. A worker edits independent copies of only the two layer
curves. Completion is marshalled to the UI, checks animation identity and document
revision, then installs the result with compact named-curve history. Stale results
are rejected. Key status goes through the main status bar.

DocumentSession caches an independent preview snapshot per animation revision.
Small audition dictionaries are copied per request. FacePreviewBridge evaluates
poses, transition endpoints, serializes JSON, and performs I/O on one worker,
without an accumulating queue. FacialPreviewControl has a separate bounded worker
and retains only the latest pending sample. Paint only draws the prepared pose.
Document changes invalidate snapshots; disposal releases pending state and ignores
late completions. Small snapshot copies and UI state installation remain on the
UI thread so workers never enumerate mutable document collections.

Fresh native feedback drives the schematic viewport and recording panel. Unreal
FName comparisons are case-insensitive, so incoming names are normalized to SDK
spellings where known and stored in a case-insensitive dictionary. Sparse returned
poses use neutral defaults. After one second without a fresh frame, the viewport
falls back to authored/local preview. Returned controls never enter the outgoing
audition dictionary, preventing a feedback loop. This remains an FDS schematic,
not DNA geometry; unmapped facial controls and skeletal head transforms cannot
be represented fully by that schematic.

OdysseyDNA recording and saved-animation playback controls live in Animation Suite. Native Blending Profile
assets store regional, layer/head and speech weights; Curve Profile assets store
interpolation shapes and handles. Each group has save/update and asset reload
controls. Incoming Tuning Profile assets separately store stateless regional strength,
response and blend settings for already-evaluated desktop controls, including head
rotation and neck position. Expression Profile includes all three groups plus its
independent held-pose and loop sources, weights and curves. Same-name saves update the original asset, including
a selected legacy profile with an incremented object name or a different Content
folder. Entering a different name saves under that new name. Updates reject
other asset types and restore in-memory settings if saving fails. Character asset
naming remains unchanged. Apply validates a complete profile before changing state.

Eight camera presets cover close-up, medium close-up, eye close-up, three-quarter,
profile, low-angle, high-angle and Dutch framing. They use face bounds/landmarks,
viewport aspect, focal-length-derived FOV and stored scene presets. Direct shot
buttons live in Lighting & Camera Control. Optional 2.39:1 black bars, 90%/80%
safe rectangles and thirds use the visible picture area; eye close-ups target
physical fitted eye centers on mapped presets. These control
the OdysseyDNA editor viewports; they do not create CineCameraActors or Sequencer
camera tracks in a level.

Desktop validation for this stage: Release build, 12,868 assertions, offscreen
layout, interop and .NET 4 compatibility. The 260px inspector render was inspected
for text and button clipping. A real stream test against the existing Unreal PID
18628 observed jaw return values 0.0018 → 0.7302 → 0.0049 for audition strengths
0 → 0.75 → 0, with the HappyA content-pack loop still active. The local schematic
rendered that returned pose, no authored curves were added, and the original
stream was restored. Maximum UI enqueue time was 4.15 ms in that run (not a general
60-FPS guarantee). Evidence: `Build/Diagnostics/LiveExpressionReturn/result.txt`,
`return-0.75.png`, and `Build/Diagnostics/AuthoringFinal-desktop.log`.

LipSync captures normalize native curve overshoot to its SDK’s 0–100% key range;
the capture status labels this. Unreal Animation Sequence recordings retain native
float curves and skeletal head tracks.

The validated desktop files are installed in `Build/x86`, with hash-verified backup
`Build/Backups/AuthoringFinal-Desktop-20261218-230812`. Native installation is gated
by test results and an exclusive DLL check in
`Build/Diagnostics/Install-AuthoringFinal.ps1 -Unreal`; it never closes an editor.

Pending expression keys participate in workspace busy/close/save guards and can
be cancelled without changing the document. Completion also preserves a newer
slider audition made while the key was being processed.

Native validation: UE 5.6.1 Development plugin build succeeded. All eight suites
passed with zero test warnings/failures in the final 23:27:56 UTC run:
FrameProtocol, HeadMotion, StandardCurveImport, FaceRecording, ExpressionProfiles,
SettingsProfiles, CinematicCameras and SceneSettings. Profile tests cover fresh
disk reloads after overwrite and preserving a selected legacy asset's exact path.
Camera tests cover all eight presets at four viewport aspect ratios. Evidence:
`Build/Diagnostics/UnrealAuthoringFinal/index.json` and
`Build/Diagnostics/AuthoringFinal-native-final.log`. The staged plugin remains in
`Build/Unreal/FacePreviewPackage/HostProject/Plugins/OdysseySDK`; it has not replaced
the plugin loaded by the user's existing Unreal session. After saving and closing
that editor, run `Build/Diagnostics/Install-AuthoringFinal.ps1 -Unreal` before
reopening the preview project. The existing-session live test above validates the
return protocol and LipSync preview, not visual inspection of the new native UI.

Deployment update (19 December 2026, 00:06 UTC): after the user closed Unreal,
`Install-AuthoringFinal.ps1 -Unreal` installed the tested plugin into
`Build/Unreal/FacePreviewHost/Plugins/OdysseySDK` and verified all copied hashes.
The previous files are backed up in
`Build/Backups/AuthoringFinal-Unreal-20261219-000653`. The editor was not reopened
by the installer.

## Background project loading (19 December 2026)

Interactive project opens now prepare a detached `PreparedProject` on the existing
host worker. `ProjectLoader` handles format detection, migration, validation,
recording/animation loading, audio decoding and preview preparation. The UI installs
the complete result only after cancellation and document-revision checks. Failed or
stale results preserve the previous document. Guided clip loading shares this path.

The session shares bounded waveform peaks between timelines and supplies immutable
curve snapshots to rendering workers. Catalog workers prepare screenplay RTF and
dialogue lookup, asset availability and bounded log tails. Routine title/control
refresh no longer serializes the full animation. Snapshot serialization now uses
stable member ordering so concurrent reflection cannot produce false changes.

The [threading and memory audit](THREADING_AND_MEMORY_AUDIT.md) records ownership,
cancellation boundaries, cleanup tests and remaining synchronous commands. Native
control updates stay on the UI thread. Validation includes 12,883 assertions,
offscreen layout/export checks, interop and .NET 4 API compatibility.

The final copied-Vitiate run restored its audio, 246 phonemes, 77 curves and editing
commands, with screenplay playback following intact. The tested build is installed
in `Build/x86`; the prior desktop files are backed up in
`Build/Backups/ProjectLoading-Desktop-20261219-002759`.


## Facial Expression Control (20 December 2026)

The guided workspace replaces Facial Setup with Facial Expression Control. A
separate Screenplay Character Selection panel sits above it at a compact fixed
height. The duplicate left Output and Generation Pipeline panels are removed;
Output remains a document tab. Animation stays in the lower workspace when
switching documents or invoking Edit animation / Create animation. Layout version
3 migrates the previous panel arrangement once. The Light palette uses #ffffff
for backgrounds, panels and idle control headers, retaining selection accents.

Each bilateral expression pair has a Link L/R checkbox. Either slider drives both
sides while linked, including enabled state. Insert/remove key applies to both
tracks as one asynchronous undoable transaction; a locked counterpart rejects the
whole edit. Unlinked rows remain independent. Dragging and releasing sliders still
only auditions the pose and does not author animation keys.

PreviewController observes session position/pose changes directly and
suppresses duplicate timer sends immediately after a pose event. FacePreviewBridge
captures the latest immutable request even while its writer is busy, replaces any
older pending request, and starts that request as soon as the current write
finishes. There is one active worker and at most one pending snapshot. Live pose
packets set LivePreview and omit extra adjacent-speech samples. The Unreal plugin
validates this optional boolean and bypasses speech-transition blending for live
poses. Its viewport reads each rendered tick, with the existing playback policy
providing the frame-rate cap instead of a second polling gate.

Interpolation Settings renders the exact SDK normalized transition evaluator.
Independent Vowel curve and Consonant curve sections expose interpolation and
Bezier/Hermite handles, with graphs evaluated by the same SpeechCurveSettings
segments used for phoneme attack/release generation. SmoothStep is the compatible
default for both classes; ARPABET vowel classification accepts stress suffixes.
Settings participate in deep snapshots, equality, undo/redo, project/animation
serialization and production regeneration. Native playback and CSV export receive
the generated curves. The separate generation dialog preserves these envelope
settings when editing other generation fields.


## Centered expression controls and immediate drag feedback (20 December 2026)

FacialControlDefinition presents supported opposing layers as one axis: 0% is
the negative endpoint, 50% neutral and 100% the positive endpoint. Gaze, eyelids,
inner brow height, mouth-corner height and head/neck axes use this representation.
One-way expressions retain their intensity range. Anatomical left/right linking
remains independent of the axis direction. Enable and key buttons sit on the
left below the slider; its percentage is on the right. Head Position is displayed
as Neck Position while its established channels remain compatible with Unreal.

Both endpoints and their axis marker are keyed in one undo transaction. Axis
markers make interpolation across opposing endpoints pass through neutral; older
animations without markers retain their separately mixed layer behavior. Home
returns a centered slider to neutral. Dragging only auditions until the key button
is used.

Each row opens an Influence dialog. Select a target, enable the influence and
apply its strength; repeat for additional targets. Negative strengths reverse a
bipolar target. Influences are ordinary manual curves in the selected animation,
with undo/redo and lock protection. Evaluation reads original source strengths
once, adds bounded target contributions, and never recursively follows cycles.
Preview and native baking share that evaluator. No additional unsupported neck
channels or guessed bone deformation are introduced.

DocumentSession separates PreviewChanged from PositionChanged so slider auditions
do not refresh screenplay, timeline and all expression rows. Slider thumbs and
value labels call Update on the UI thread during input. PlayheadChanged is raised
before general position observers; waveform and animation controls paint their
cached plots immediately. Master-track dragging now captures the mouse throughout
the gesture. Audio device work and Unreal sampling retain their existing latest
request mailboxes. Position sampling uses one channel lookup table rather than
repeated full animation scans.


## Standalone MetaHuman mesh preview (28 December 2026)

Character Preview uses real DNA geometry (UI LOD 3 by default), evaluated by the pinned
OpenRigLogic library through OdysseyMetaHuman.dll. The native evaluator applies
neutral joint transforms, quaternion RigLogic outputs, corrective blendshapes and
skin weights. It renders shaded surfaces, topology and optional joint markers
with depth testing. The former schematic remains only for diagnostic tests.

The local template lives in Resources/MetaHuman/face.dna beside the application.
Settings > LipSync Settings > Character Preview imports a fully rigged head DNA
into the user's local Characters library. Selection previews immediately; Cancel,
Escape or closing Settings restores the previous selection. Imported library
copies are retained. Character-specific precision requires that character's DNA.
The template is explicitly labelled as a template, not the selected screenplay
character. No Unreal installation or running editor is needed for this viewport.

All DNA raw expression channels are mapped by name. Authored head position,
direction and angle controls use the plugin's envelopes: yaw 45 degrees, pitch 30,
roll 25 and translation scaled to 20% of the reference head bone length. These
controls act on the head joint and its descendants; separate Unreal animation
assets containing neck tracks are not loaded by the desktop DNA renderer.

Right drag pans. Ctrl + left drag orbits around the head centre, behind the nose.
Ctrl + wheel changes field of view (15–90 degrees); ordinary wheel changes distance.
Reset restores all camera state. Gestures never author animation. Evaluation uses
the existing background worker and latest-request mailbox; unchanged paint events
reuse the captured bitmap. A missing or invalid DNA displays an actionable status.

This is a geometry and rig preview. A procedural iris/pupil texture follows each
skinned eyeball so gaze remains legible. Production skin textures, grooms, wrinkle
materials and clothing remain outside its scope. See ../Native/README.md for dependency and data packaging.


## Dialogue System edits

Dialogue Sync exposes dialogue text and recording-relative start/end seconds. LipSync Director Cues exposes the authored cue text; its context and timing columns remain read-only. F2 or typing edits a selected cell; Save changes commits pending dialogue and cue edits, and Revert restores their last saved values. Project Save also commits pending changes.

The SDK parser tracks source locations while parsing and edits only the selected dialogue/cue span. Stable dialogue IDs and source order disambiguate repeated words and alternate branches. Surrounding screenplay text, line endings and unrelated direction metadata are retained. A cue inherited by several speech paragraphs remains one shared source cue. Repeated takes share script wording/cues, while their recording times remain independent.

The project screenplay (`Script/screenplay.json`, or the legacy root equivalent) is the editable source of truth; the original imported Word/text document is retained unchanged. Save updates matching reports for every recording, preserves acoustic word/phoneme data and authored animation, and invalidates generation stamps so revised cues/timing require Create animation. Snapshot checks reject external changes; History backups and rollback protect the multi-file save.

Dock panel regions combine the rounded title shape with the rectangular content body. The title cutout is outside the panel window region, allowing the workspace behind it to show through rather than painting an opaque panel-colour corner.

Panel title/content gutters and splitters use four logical pixels, scaled for display DPI. Titles stay aligned to their content frames; the gutter and rounded cutouts expose the workspace background. The Output title uses the same four-pixel separation.


## Preview detail and layers (1.2.2)

The compact viewport has LOD buttons 1–4, mapped to DNA LOD indices 0–3 (1 is highest detail). Each selection uses the corresponding DNA meshes and RigLogic evaluation level; the current expression and camera are retained. Fewer-LOD character files disable unavailable buttons. Changes evaluate on the existing preview worker.

Mesh and Topology are independent visibility toggles. Mesh off retains a depth-only pass, so topology-only mode hides rear/occluded edges without drawing filled surfaces. Topology uses cyan for the head, green for the left eye, amber for the right eye, gold for teeth, pink for eye-edge/lash sections and purple for saliva. The transparent optical eye shell is omitted from this basic renderer so it cannot obscure the iris. A small procedural texture supplies sclera, iris and pupil; object-space coordinates deform with each eyeball. The mesh overlay uses subdued wire opacity over the eyes. No viewport or mini-toolbar tooltips obscure the model.

Shared panel headers have four logical pixels above the title as well as the existing four-pixel title/content gutter. Window regions exclude both gutters and rounded corners. This also applies to the Dialogue System title. Four-pixel side gutters inset the entire upper and lower workspace from its outer grey container. Version 1.2.3 adds the matching four-pixel bottom inset beneath the animation editor. The animation area still spans all available width inside those shared gutters. The output log retains its compact nested title.

Release numbering follows the user's explicit convention: increment the final component once per update through .10, then advance the middle component and reset to .0. This update is LipSync 1.2.1 -> 1.2.2; SDK and Unreal versions are unaffected.


## Preview defaults and edge smoothing (1.2.4)

Character Preview starts at LOD 3 in topology-only mode, with eyelashes hidden. The default/reset camera is a close, three-quarter head view; Reset changes the camera without changing the authored animation, LOD or visibility toggles. Right mouse drag pans; Ctrl + left drag still orbits and Ctrl + wheel changes FOV. The Lashes toolbar button toggles the eyelash mesh in both surface and topology passes without hiding eyelids or eyeballs.

The local viewport renders at twice its display resolution in each axis and downsamples with a high-quality filter. Native line smoothing is also enabled, and line widths are scaled to keep topology readable. Above a 2048-pixel viewport dimension, native line smoothing remains active without doubling the buffer, keeping within the 4096-pixel rendering limit. Rounded title regions include a one-pixel fringe for antialiased coverage; the rest of the rounded cutout stays outside the window region.

## Fixed workspace and standalone animation editor (1.4.7)

This supersedes the earlier panel arrangement: the title-free Character selector,
Project Explorer and Speech Controls occupy a fixed left column. The explorer
fits its visible rows, with a height cap and scrolling when a project grows.
Speech Controls owns the existing Vowel curve, Consonant curve and Phoneme
configuration sections. Neither titled left panel can detach or hide.

Character Preview and Dialogue System default to a shared tab group and remain
dockable. Facial Expression Control combines articulation/interpolation, calls
its preset-strength group Face Expression, and omits Configuration. Schema 4
migrates old preview/document placements and ignores removed docking entries.

Animation Editor is a reusable modeless top-level form opened from the ribbon's
Animation section. It owns the original editor tabs and shares DocumentSession
with the main window. Closing hides it; workspace disposal releases it. Its
content obeys project-load locks and its keyboard transport obeys the same
text-entry exclusions as detached panels.

Empty-workspace sliders publish transient LayerPreview samples. The first
explicit key or AutoKey commit creates an unsaved manual animation, preserving
the previewed values, then uses the existing curve-history path. No screenplay,
production folder or recording is required. Playback works without audio; JSON
save/reload retains manual keys. Creating the animation and inserting its first
explicit key are separate undo steps.

Splitter artwork is centered over 100 logical pixels along its long axis. The
native divider hit area and the 1.3.10 drag/layout path remain unchanged. Exposed
tab and panel backgrounds use the plain panel color with one opaque fill.

### Panel sizing refinement (1.4.8)

Project Explorer now has a stable compact viewport: tree expansion uses its
scrollbar instead of increasing the panel height. Speech Controls grows and
shrinks with its expanders, stopping at the remaining column height and scrolling
when necessary. Speech and facial expanders use their actual client width;
scrollbar space is reserved only by the scroll host, without a second gutter.

In 1.4.9, collapsing the workspace root reduces Project Explorer to its single
root row and moves Speech Controls up. Expanding the root restores the fixed
eight-row viewport; expanding child assets continues to use scrolling.

In 1.4.10, Facial Expression Control occupies a fixed right-hand column of 380
logical pixels, scaled for DPI. Its divider cannot be dragged, and legacy saved
width/float/hide settings cannot displace it. FPS and Speech Lead share one row;
the compact articulation header brings interpolation and its settings upward.

### Persistent scrollbars (1.5.0)

Shared scroll hosts permanently reserve both scrollbar tracks. Overflow changes
their enabled state and range, while the viewport dimensions remain stable.
Native bars remain outside the content clip, including mirrored trees/grids.
Unchanged ranges and host geometry do not request additional repaint work.
Facial and speech expanders size against the reserved host viewport width, so
temporary native scrollbar changes cannot feed back into expander layout.
Compact left panels and combo popups include the horizontal track in their height.

In 1.5.1, only the vertical track remains visible, with a 10px default width
(scaled for display DPI). Horizontal tracks reserve no space; their native
navigation model is retained for caret, keyboard and programmatic movement.
Compact panels and dropdowns reclaim the former horizontal-track height.
Control-settings schema 4 migrates the previous 18px default to 10px, retaining
other saved customizations and explicit non-default scrollbar widths.
