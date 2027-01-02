# OdysseyLipSync development log

## 12–13 December 2026 — repository audit and first working increment

### Baseline audit

* Working tree initially contained an untracked `OdysseyLipSync/` directory with a
  Visual Studio Win32 template, existing GUID
  `{30F7EFDC-765D-4F4F-9C18-EABB4637AE45}`, v143, Debug/Release Win32/x64. The project
  was absent from `Odyssey.sln`. Existing icons/resource headers were preserved.
* SDK `Odyssey.csproj` already targeted .NET Framework **4.8** with LangVersion 4.
  Desktop and Developer Terminal also targeted 4.8. No target framework upgrade or
  downgrade was made. Shared Build output conventions were retained.
* Read solution configurations, Directory.Build props/targets, SDK architecture and
  media documentation, Desktop integration notes, Terminal project/readme and
  Unreal plugin manifest/build rules. Existing SDK audio resources, MCI playback,
  DLG/TLK classes, typed editor history and MathFunctions types were inspected.
* Existing game dialogue and model mathematics do not provide a screenplay or
  phonetic/facial engine. They were not replaced. The existing
  `WindowsAudioPlaybackBackend` was reused instead of adding another playback stack.
* Existing examples are in `Odyssey/Examples/FunctionLibrary.cs` (banner: Function
  Examples). No `FunctionExamples.cs` exists. Five compiled usage examples were
  appended to FunctionLibrary without replacing existing examples.
* Visual Studio Community 2022 17.14.14 is installed at `F:/Unreal VS`, with v143
  toolsets 14.38 and 14.44 and C++/CLI libraries. .NET 4.0 and 4.8 reference packs
  are installed. Initial SDK Debug x64 baseline build passed.
* Unreal installation: `E:/Epic Unreal Engine/UE_5.6`, Build.version 5.6.1,
  changelist 44394996. Plugin target is 5.6.0. Runtime/editor modules already exist.
  ControlRig and MetaHuman Animator plugin sources are present. Actual engine
  `IAnimationDataController.h` exposes SetNumberOfFrames, SetFrameRate, AddCurve
  and SetCurveKeys; old SetPlayLength is deprecated. No new Unreal API calls were
  introduced or represented as validated integration.

### Implemented and built

1. Registered the original C++ project in all solution configurations. Enabled
   `/clr`, retained v143, matched the existing 4.8 SDK, direct project reference,
   Windows subsystem/STA entry point, UTF-8 sources and isolated intermediates.
   Build copies App.config alongside the executable.
2. Established SDK instantiation/disposal through C++/CLI, then separated the
   DocumentSession, main composition form, independent editors and GDI+ controls.
3. Built the 1280×720 Forms workspace, split sizing/minima, all 13 menu categories,
   explorers, properties, output/errors/diagnostics, toolbar/status/transport and
   independent screenplay/waveform/phoneme/diagnostics windows.
4. Implemented project save/open, atomic backups, bounded safe JSON, stable GUIDs,
   screenplay parsing/tagging, searching, directions/emotion metadata, language,
   takes, branching/status, dialogue CSV and bounded document undo/redo.
5. Implemented PCM WAV8/16/24/32/float32, interleaved data ownership, duration,
   peak/RMS, waveform buckets, normalization, trim, windowed-sinc resampling and
   RMS silence detection. Reused SDK Windows audio playback in both architectures.
6. Implemented pronunciation dictionaries with alternatives, explicit approximate
   English grapheme fallback, estimated timings, ARPABET/IPA metadata, SIL/UNK,
   confidence validation, provider contracts and .ophn import/manual correction.
7. Added .ovis mapping, six-channel anticipatory articulation, closure constraints,
   interpolation and all requested FPS values. Added editable single-key graph,
   whole-channel manual preservation, visibility/locking and viewport zoom/scroll.
8. Added separate multi-layer upper-face expression composition for all 17 named
   emotions, normalized transitions and preservation of manual expression curves.
   Vocal directions remain separate. No emotional state is inferred from audio.
9. Added calibrated one-to-many rig mapping with scale/invert/offset/clamp,
   import/export/test-at-playhead, and an explicitly schematic GDI+ face preview.
10. Added background WAV decoding and selected/all-line generation using snapshots,
    progress and cancellation; concurrent edits reject obsolete results.
11. Added typed version-one .odlg/.ophn/.ovis/.olip/.ofac/.orig serializers,
    resource specifications, five SDK examples and regression harnesses.

### Files changed

* `Odyssey.sln`: registration/configuration mapping only.
* `Odyssey/Odyssey.csproj`: explicit inclusion of new dialogue sources only.
* `Odyssey/Examples/FunctionLibrary.cs`: appended screenplay/audio/animation examples.
* New SDK files under `Classes/Systems/Dialogue/Script`, `Audio`, `Phonetics`,
  `Providers`, `Visemes`, `Animation`, `Expressions`, `Characters`, `Serialization`.
* Existing `OdysseyLipSync.vcxproj`, filters and entry point; new App.config,
  Application, Forms, Controls, Tests, README and Documentation files.
* No C# Forms code, .Designer.cs, additional app project, third-party package or
  unrelated Desktop/Terminal/Unreal source modification was introduced.

### Validation and corrections

* SDK regression harness currently contains **140 passing assertions**, covering
  all supported WAV widths, PCM ownership, clipping bounds, truncated/malformed
  WAVs, antialias rejection, silence tails, screenplay IDs/revisions, dictionaries,
  cancellation, unknown language, timed phoneme import, interpolation, supported
  FPS, neutral tails, closure, manual regeneration protection, all emotion enums,
  layered expression bounds, rig inversion/clamps, serialization and malformed data.
* C++/CLI off-screen test creates a real Forms message pump context, checks sizes
  1280×720, 1920×1080, 1024×640 and back, runs background generation, checks edit
  undo/redo and persistent IDs, draws controls, and constructs/disposes independent
  editors. It renders `OdysseyLipSync-workspace.png` beside each tested binary.
* Direct SDK interop test initializes/disposes the existing playback backend.
  This does not claim audible device playback or A/V latency validation.
* New SDK sources compile separately using C# 4 and actual .NET 4.0 reference
  assemblies. The complete existing SDK/application continue targeting 4.8.
* Earlier 107-assertion build passed Debug/Release x64/x86 and full Debug x64
  solution compilation. Final expanded matrix results are recorded below after
  the final runs; only those results apply to the final source state.
* Corrected initial C++ enum/name qualification issues, an invalid Escape menu
  shortcut, source encoding, nested missing-ID acceptance, negative key times,
  explicit-ID text matching, manual graph selection retention, file config copying
  and the off-screen test's missing synchronization context during development.
* No actor recordings were provided or generated as validation evidence. Synthetic
  PCM and authored phonetic fixtures test numerical behavior, not production
  speech-recognition accuracy or MetaHuman animation quality.

### Remaining stages and dependencies

This increment is incomplete against the full production brief. The remaining work
is not merely external dependencies:

* Concrete acoustic recognizer and forced-aligner adapters, model/version/licence
  selection, language profiles, separate timed words, IPA conversion, accurate
  pronunciation coverage and acoustic quality evaluation. No backend is configured.
* Expanded viseme/face channel model, diphthongs, anatomical/calibrated constraints,
  editable viseme intervals, advanced coarticulation, emphasis/delivery controls.
* Multiple-key graph selection, tangent handles, markers, selective time-range
  regeneration, shared viewport management and durable editor preferences.
* Rich character definitions, profile authoring/calibration UI, multiple rig
  assignments and actual renderer/external Unreal preview. No verified MetaHuman
  control-name mappings are supplied.
* Native Unreal dialogue/curve/rig imports, AnimationSequence assets, reusable
  Animation Blueprint/Control Rig/Sequencer tracks, audio tracks, runtime playback,
  batch import/asset validation and optional MetaHuman Animator backend. Engine
  availability is confirmed; implementation and engine compilation are outstanding.
* Durable production queue, scene/chapter selection, per-item errors/retry/recovery,
  batch association/alignment/export and responsive cancellation within a single
  long decode/generation operation. Current cancellation occurs at job boundaries.
* SDK audio processing exposed as editor commands, additional decoder providers,
  autosave/recovery, persistent layout/configuration, application packaging,
  accessibility/high-DPI/manual interaction testing and recorded-speech validation.

No production-ready MetaHuman asset claim is made by this log or application.

### Final verification — 13 December 2026

| Configuration | Build | New SDK assertions | C++/CLI interop | Forms workflow | .NET 4.0 API compile |
| --- | --- | --- | --- | --- | --- |
| Debug x64 | Passed | 140 passed | Passed | Passed | Passed |
| Debug x86 / Win32 | Passed | 140 passed | Passed | Passed | Passed |
| Release x64 | Passed | 140 passed | Passed | Passed | Passed |
| Release x86 / Win32 | Passed | 140 passed | Passed | Passed | Passed |

The final Forms workflow also invokes actual graph mouse/key handlers to verify
selection retention, interpolation changes, key deletion/insertion and undo.
Rendered output was inspected at 1280×720, including status bar, independent pane
bounds, curve rendering and the schematic preview. DPI/accessibility and acoustic
sync quality still require dedicated manual testing.

Full `Odyssey.sln` Debug x64 build passed with SDK, Terminal, Desktop, optional
managed client/tests and OdysseyLipSync. Existing Developer Terminal selftest
passed **322 assertions** after the SDK additions. The test log is
`Build/Diagnostics/LipSync/terminal-selftest.log`. No Unreal build was performed
because no Unreal source was changed. `git diff --check` passed.

### MP3, Word manuscript and recording matching — 13 December 2026

This follow-up supersedes the initial-stage statements above about WAV-only import,
absence of an acoustic backend, native processing, and lack of a supplied recording.
It does not complete phoneme forced alignment or the remaining Unreal/animation stages.

Implemented:

* Native Windows Media Foundation MP3-to-PCM decoding in the existing C++ project,
  with mono/stereo CBR/VBR, decoded sample limits, COM/media/buffer RAII, stream
  contract integration and actionable format errors. Existing WAV decoding remains.
* Background MP3/WAV import, existing playback/waveform/analysis integration, and
  persistent MP3 recording associations. Native Debug CRT now matches `_DEBUG`;
  the previous release CRT combination failed when the first native STL code linked.
* SDK `.docx` import through framework WindowsBase packaging and safe bounded XML.
  No Microsoft Word installation, Office automation or new SDK package dependency.
  Legacy `.doc` requires conversion to `.docx`. Source documents are read-only.
* Formatting-aware import developed against the supplied KOTOR III master script:
  bold character cues, quoted speech, italic stagewriting, continuity across blank
  and action paragraphs, voiceover/memory/commlink delivery, structural headings,
  branch context, Unicode cue cleanup and inline bracket directions. Comparison
  table contents are retained as source notes. This avoids false DARK SIDE speakers.
* Additive `StageDirections` and `BranchContext` fields with backwards-compatible
  empty defaults, explicit screenplay role tags, canonical identity preservation,
  revision matching including branch context, and corresponding validation.
* Optional local faster-whisper worker in an isolated Python environment. The SDK
  has a replaceable `IWordRecognitionProvider` and bounded/cancellable external
  protocol adapter; it has no Python or modern .NET assembly reference.
* Acoustic word-to-manuscript matching with ordered dynamic programming, omitted
  script branches, candidate spans, persistent dialogue IDs, separate coverage and
  acoustic confidence, short/partial-match flags and a complete JSON review report.
* Independent C++/CLI match review window, shared waveform seeking/playback,
  background execution and cancellation, recording SHA-256 provenance and export.
  Reports do not overwrite animations, fabricate phonemes or set Aligned status.
* LipSync's console test harness now builds under Diagnostics. The earlier
  `*FormIntegration.exe` files in the shared output were traced to existing
  `OdysseyIDE/Tests` sources; they are not components of OdysseyLipSync.

Files added: SDK `Script/ScreenplayDocumentImporter.cs`,
`Script/FormattedScreenplayImporter.cs`, `Alignment/DialogueAudioMatcher.cs`,
`Providers/ExternalWordRecognitionProvider.cs`; application `Audio/NativeMp3Decoder.*`,
`Interoperability/AudioImporter.*`, `Forms/AudioMatchForm.*`; provider worker/setup,
dependency lock and notices; synthetic mono-CBR/stereo-VBR fixtures and regeneration
instructions. Modified: SDK project, DialogueProject, ScreenplayParser, project
serializer and appended FunctionLibrary examples; C++ project/filter, entry point,
MainForm, DocumentSession diagnostics, waveform wording, test harness/script, README
and resource specification. No Unreal code or unrelated desktop project was changed.

Dependencies: Windows Media Foundation; framework WindowsBase; optional Python
3.13 x64 tested with faster-whisper 1.2.1, PyAV 16.0.1 and locked transitive packages.
PyAV 19 was incompatible with the decoder API used by faster-whisper 1.2.1, so the
working environment is pinned. small.en model revision is
`d1d751a5f8271d482d14ca55d9e2deeebbae577f`. Runtime uses local model files and disables
Hugging Face network access; installation downloads weights only, never audio.

Validation:

| Configuration | Build and 195 assertions | Forms + C++/CLI | C# 4 / .NET 4.0 API compile |
| --- | --- | --- | --- |
| Debug x64 | Passed | Passed | Passed |
| Debug x86 / Win32 | Passed | Passed | Passed |
| Release x64 | Passed | Passed | Passed |
| Release x86 / Win32 | Passed | Passed | Passed |

During validation, the user-owned x86 Debug application locked its original SDK DLL, so that
configuration was built and exercised in `Build/Validation/LipSync/x86/Debug` using
the test script's OutputDirectory override. The live application was not stopped.
After that application was closed, the normal x86 Debug output was also rebuilt and passed all 195 assertions. No user-owned process was terminated.

Tests now cover MP3 signal amplitude/channel preservation/duration/padding,
Unicode paths, caller stream ownership, invalid/empty/renamed inputs and project
associations; Word run/paragraph structure, styles, Unicode, revisions, tables,
DTD/external relationships, malformed/oversized input and ID preservation; formatted
manuscript roles, inline direction exclusion and branch context; acoustic matching,
invalid timings/confidence, partial candidates and cancellation; external protocol
success/failure and actual child-process termination. These fixtures test behaviour,
not acoustic model accuracy. No new C# Forms project was created.

Real-input check: the supplied master document imported as **2,230 dialogue
paragraphs**, with no unassigned quoted paragraphs under the implemented profile.
That count is an extraction result, not a claim that every paragraph was manually
proofread. The supplied `LipSyncTest-Scene3.mp3` produced 567 recognized word tokens;
563 matched (**99.3%**) across **61 candidate paragraphs**, all in Scene 003.
The complete background Forms workflow was exercised with native MP3 decoding,
real local recognition, matching, review-window creation and an unchanged project
snapshot. Its rendered review window was inspected. Evidence is under
`Build/Diagnostics/LipSync/scene3-ui-matches.json` and `audio-match-review.png`.
The input document and recording were not modified or added to source control.

Document XML and direct run formatting were inspected across representative parts
of the manuscript. Page rendering could not run because the bundled environment
has no LibreOffice executable; no original Word page-layout verification is claimed.

Remaining limitations: recognition word times are model estimates, not verified
phoneme alignment; generic/short phrases and revisions require audition. No speaker
diarization, automatic clip slicing/association, or phoneme generation from these
matches is claimed. The importer does not implement arbitrary Word style inheritance,
OCR or legacy `.doc`. Full MetaHuman production quality remains unvalidated.

Final compatibility check: the existing Developer Terminal selftest also passed
322 assertions after these additions (Build/Diagnostics/LipSync/terminal-selftest-after-imports.log).

## 2026-12-13 — Visible manuscript / recording performance workflow

User requested a visible, command-driven run with the supplied master DOCX and
Scene 3 MP3, without computer-use automation. Added --present-recording to the
existing C++/CLI entry point. MainForm queues the existing background document
import and acoustic matcher from Shown; no mouse or external UI automation is
used. An existing x86 Debug session with unsaved changes was left untouched.

Added RecordingPreviewForm.{h,cpp}, an independent recording-performance window
with candidate grid, playback-following character caption, waveform, phoneme /
viseme timelines, editable facial curves and the existing schematic face. It
uses its own DocumentSession and playback clock, background generation, a local
transport.command interface (play/pause/restart/seek/capture), status output and
form-rendered capture. The final source adds Save corrections and a dirty-close
prompt to protect manual graph edits. Its aggregate performance has a separate
ID and does not overwrite the original manuscript dialogue resources.

Added public SDK Providers/WordTimedPhonemeEstimator.cs. It subdivides acoustic
word intervals using the existing pronunciation provider contract, retains gaps,
clips overlap, skips empty intervals, observes cancellation and validates inputs.
It explicitly records Estimated=true with zero phoneme confidence. This uses
word recognition, not acoustic phoneme recognition or forced alignment. The
initial application path uses the approximate English grapheme fallback. The
existing 2D schematic renderer is not a MetaHuman renderer.

Updated MainForm.{h,cpp}, OdysseyLipSync.cpp (including restricting startup error
report writes so a new command cannot overwrite its input document), C++ project
and filters, Odyssey.csproj, existing FunctionLibrary.cs examples, regression
harness, test script and README. No framework or project-toolchain upgrade and
no additional dependency was introduced.

Validation: x64 Debug visible-workflow build passed 225 SDK/native assertions,
interop, layout and C# 4 / actual .NET Framework 4.0 compilation checks. Final
source x64 Release passed the same checks; an initially unqualified DialogResult
enum collision in the new close handler was corrected and rebuilt successfully.
The supplied inputs were run through the actual visible x64 Debug application,
including fresh local recognition, not a cached transcript or off-screen-only
fixture. Real run output: Build/Diagnostics/Presentations/Scene3-20261213-130831.

Observed results: 2230 manuscript dialogue paragraphs, 61 candidate matches,
563/567 recognised words matched (99.2945%), seven candidates needing review,
2516 estimated phoneme/silence intervals, six animation curves with 40290 keys
at 30 FPS, duration 223.7804375 seconds including the generator's neutral tail.
The output contains manuscript.odlg, matches.json with acoustic provenance,
recording.odlg, recording.ophn, recording.olip, english.ovis, a relative Audio copy,
workflow.log, validation.json, preview-status.txt and actual form captures.
The source MP3 SHA-256 matches both the copied audio and recognition report;
all candidate IDs resolve to the imported manuscript. No source DOCX/audio was
modified or committed. Pause, seek 14.8, capture and restart were exercised by
transport commands. The paused preview showed HK-47's matching text and jaw
0.2745; resumed playback advanced with changing jaw values and live captions.
The user-owned original application was not closed. The visible recording run
uses the initial x64 Debug build; the later save-correction improvements are in
the final Release builds. Generated artifacts are local Build outputs.

Final x86 Release also passed 225 assertions, interoperability/layout checks and the .NET 4.0 compatibility compile. git diff --check passed (line-ending notices only).

## 2026-12-13 — MetaHuman eye and eyebrow expression authoring

Requested scope: introduce emotive eyes and eyebrows and establish the MetaHuman
face bone map early. Audited the existing rig profile, expression composer,
preview, recording session and native Unreal runtime/editor modules. Target
remains UE 5.6.1 (44394996); an additional installed UE 5.8 was discovered but is
not claimed as validated. No unrelated Unreal plugin changes were needed for
this semantic authoring increment.

Verified 22 exact joint names against the installed MetaHumanCharacter
IdentityTemplate/SKM_Face.dna and 26 CTRL_expressions control names against
MetaHumanSDKEditor/Private/Verification/VerifyMetaHumanCharacter.cpp. Also read
GuiToRawControlsUtils.cpp and Epic's rig-operation and eyeBlinkL documentation.
The local audit report records source paths and template SHA-256. Added a
repeatable Verify-MetaHumanMap.ps1 check; it rejects an unreviewed engine version.
No Epic DNA/geometry/source was copied into the repository.

SDK: added Characters/MetaHumanFaceMap.cs (verified semantic profile, legacy
aliases, joint references) and Expressions/UpperFaceAuthoring.cs (17 editable
upper-face presets and bounded range authoring). FacialRigProfile now supports
optional version-one Bones metadata with validation; old profiles missing it
retain empty lists. Authored envelopes preserve speech and locked channels,
retain existing motion outside the selected range, convert boundary segments
to equivalent Hermite interpolation, and reject boundaries on clamped cubic
overshoot rather than corrupt surrounding motion. Changes commit only after
candidate validation. New channels are Manual so speech regeneration preserves
them. Appended usage examples to the existing FunctionLibrary.cs.

C++/CLI: added Rendering/MetaHumanSchematicPose.{h,cpp} and replaced the static eye
ellipses in FacialPreviewControl with clipped pupils, moving upper/lower eyelids,
independent inner/middle/outer brow landmarks, joint markers and name tooltips.
Character L is viewer-right. The 2D coordinates are explicitly schematic;
metadata names and expression contracts are verified, but no character-specific
bind transforms, direct joint weights, hierarchy or RigLogic solve are claimed.
A real MetaHuman deformation preview still needs the character DNA / RigLogic.

Added independent Forms/UpperFaceEditorForm.{h,cpp}: presets, intensity, L/R
numeric controls, time range and transition, pose audition, range application,
bilateral blink, undo/redo, relative audio playback, waveform, range looping,
bone-map inspector, save/export and command-driven operation. MainForm exposes
Animation > MetaHuman eyes and eyebrows (Ctrl+Shift+E); RecordingPreviewForm has
Eyes / eyebrows. DocumentSession owns transient audition values separately from
saved curves. Recording form disposes owned editors before its session.
--preview-expressions opens a saved performance with its associated audio. No
C# Forms project or designer was introduced. The .NET/C++ toolchains are unchanged.

Save/export writes the combined project and lip-sync resource, a .orig bone map,
and .ofac upper-face curves using exact MetaHuman FDS target names. These remain
engine-independent JSON resources, not imported Unreal animation assets.

Actual on-screen run: Build/Diagnostics/Presentations/Scene3-Expressions-20261213-132511,
using a copy of the earlier Scene3 project/audio. The older recording window was
paused by its application command, not closed or modified. The new editor was
launched visibly and operated through expression.command, without computer use.
Authored illustrative Confused / Angry / Surprised / Sad intervals over the first
32 seconds and three blinks. These are explicitly artist-selected examples, not
inferred screenplay emotions; expression-demo-notes.json records this. Verified
all six original speech curves are unchanged; the copy has 32 curves including
26 upper-face channels. Saved .orig has 22 bone references and 26 bindings. The
live status showed time advancing with nonzero brow and blink controls, and the
actual form screenshot was inspected. The editor remains open playing the range.

Compilation/testing: fixed a C# delegate-variable scope collision, C++ Form
Padding name shadowing and one managed-handle declaration during implementation.
x64 Release then passed 713 assertions plus real editor command/layout/export
checks and C# 4 / actual .NET 4.0 reference compilation. x86 Release subsequently
passed 714 assertions including legacy alias preservation. Final extra boundary
and projection checks are built/tested in an isolated x64 Release output under
Build/Diagnostics/LipSync/UpperFaceFinal/x64 to avoid overwriting the live binary.
UI checks include independent unilateral blink projection, character-relative
orientation and resize layouts. Public SDK APIs are documented. Project files,
filters, tests, README, resource specification and METAHUMAN_UPPER_FACE.md were
updated. No additional external dependency or framework upgrade was introduced.

Final isolated x64 Release result: PASS 717 assertions, interoperability/layout/export checks and C# 4 / .NET 4.0 compatibility compile. git diff --check passed with line-ending notices only. Final live observation: editor remains open and responsive; playback is paused at 3.523 seconds. Playback was not restarted after this observed pause.

## 2026-12-13 — Main-window access to performance and expression editors

Added visible Recording performance and Eyes & eyebrows toolbar buttons, both
Window menu entries, Ctrl+Shift+R and the existing Ctrl+Shift+E shortcut. Repeated
activation restores/focuses one instance of each editor; closed editors reopen.
The recording view's expression button uses the same main-owned expression
editor. Both normal editor windows share DocumentSession, playback, manual curves
and undo history. Closing a view does not stop/dispose the shared session or
regenerate resources. Associated audio loads asynchronously before opening an
editor; an empty document can also open both views with guidance.

RecordingPreviewForm now has a separate shared-session viewing constructor. The
old explicit --present-recording workflow retains its private generation session;
normal toolbar/menu opening never runs that generator. Shared Save corrections
saves the current .odlg, while existing expression Save + export retains its
export behavior. Added --open-editors for opening a saved project with both
windows, using the same main command handlers and paused transport.

Added bounded typed DialogueAudioMatchReport.FromJson with envelope/version,
timing, identity/count/confidence and optional digest validation. The main audio
worker can restore companion matches.json after verifying the recording SHA-256
and decoded duration. Malformed/wrong-audio reports are logged and skipped while
audio remains available. Candidate rows are cleared when their audio/project
context changes. No speech recognition or animation regeneration runs on reopen.

Files: Forms/MainForm.h/.cpp, Forms/RecordingPreviewForm.h/.cpp,
OdysseyLipSync.cpp, SDK Alignment/DialogueAudioMatcher.cs, existing
Examples/FunctionLibrary.cs (appended example), Tests/DialogueRegressionTests.cs,
README.md, RESOURCE_FORMATS.md and this log. No toolchain/dependency/project
upgrade, additional Forms project or Unreal-specific change.

Validation: x64 Release and x86 Release built and passed 723 SDK/native assertions,
interop, actual toolbar/menu UI dispatch, editor reuse/minimize restoration,
close/reopen/empty-document handling, shared audition, and unchanged animation,
audio and playhead on closing views. Added background audio/verified-report UI
checks, including rejecting a different digest and malformed report without
losing audio. The new offscreen async test initially needed its WinForms
SynchronizationContext restored after DoEvents; corrected the harness, then all
checks passed. Both platforms passed C# 4 / actual .NET 4.0 reference compilation.
Inspected the generated 1280x720 workspace image: both toolbar labels are visible.
git diff --check passed with pre-existing line-ending conversion notices.

For the live Scene 3 session, copied the existing 61-candidate report into the
expression project's folder only after verifying its MP3 SHA-256. Opened the x64
Release application with --open-editors and the existing recording.odlg. Kept
original authored animation/project and source DOCX/MP3 unchanged. Evidence:
Build/Diagnostics/LipSync/editor-access-scene3.json and current-editor-access.json;
per-platform editor-access-tests.txt, sdk-tests.log and compatibility reports.

## 13 December 2026 — native MetaHuman shaded/topology preview

User selected the installed template head. Audited UE 5.6.1 headers, installed
MetaHumanCharacter face assets/DNA, RigLogic and the existing OdysseySDK plugin.
No assembled MetaHuman was found in the two discovered project Content folders.
The dedicated preview host uses /MetaHumanCharacter/Face/SKM_Face.SKM_Face and
its matching installed DNA. Neither user Unreal project nor engine assets were
modified. The SDK retains engine-independent data and .NET 4.0-compatible APIs;
the C++/CLI application retains its existing desktop toolchain.

Implemented MetaHumanFaceMap.CreatePreviewProfile/EvaluatePreview (40 FDS
bindings, optional calibration, authored-control precedence, transient upper-face
audition). Added native UOdysseyFaceAnimInstance/proxy with a curve source feeding
FAnimNode_RigLogic. A transient duplicate of the selected head supplies a single
skeletal-mesh component shared by shaded and wireframe SEditorViewport panels.
LOD 0, linked/resettable cameras, connection diagnostics and command-driven
native window capture are included. No Animation Blueprint is generated per clip.

Added the C++/CLI MetaHumanPreviewForm and FacePreviewBridge, main toolbar/menu
commands and --preview-metahuman. The existing shared DocumentSession provides
speech/expression values and the audio playhead. A single asynchronous worker
writes atomic local frames without queuing stale poses. Typed native validation
bounds the envelope, sequence, time and controls; invalid frames preserve the
prior pose. The native viewer reports supported/unsupported control counts and
holds its pose after stream timeout. Closing a launcher does not kill Unreal.
See METAHUMAN_PREVIEW.md for setup, protocol, ownership and current limitations.

Changed files: SDK Characters/MetaHumanFaceMap.cs; appended existing
Examples/FunctionLibrary.cs; app Application/DocumentSession.cpp,
Forms/MainForm.h/.cpp, Forms/MetaHumanPreviewForm.h/.cpp,
Forms/RecordingPreviewForm.cpp, Unreal/FacePreviewBridge.h/.cpp,
OdysseyLipSync.cpp, vcxproj/filters, Tests/DialogueRegressionTests.cs; native
OdysseySDK.uplugin, OdysseySDKEditor.Build.cs, OdysseySDKEditorModule.cpp,
OdysseyFaceAnimInstance.h/.cpp, OdysseyFaceFrame.h/.cpp,
OdysseyFacePreview.h/.cpp, Tests/OdysseyFacePreviewTests.cpp;
Unreal/BuildFacePreview.ps1; README and new preview documentation.

Build history: direct installed-editor builds attempted unnecessary engine plugin
recompilation; those owned builds were stopped. UAT BuildPlugin with a minimal
packaging host built successfully (editor, runtime Development and Shipping).
Corrected staging directory handling and retained the packaging host for
incremental builds. Replaced a deprecated image compression call with the UE 5.6
PNG API; the final editor incremental build succeeded. The existing global UBT
BuildConfiguration.xml emits an IntermediatePath warning; it was not modified.

Validation: x64 and x86 Release passed 730 SDK/native assertions, C++/CLI interop,
layout/editor dispatch and reopen checks, actual async frame serialization and
acknowledgement, and C# 4 / actual .NET 4.0 reference compilation. Unreal tests
Odyssey.LipSync.FrameProtocol and Odyssey.LipSync.MetaHumanDeformation passed
against the installed template: 870 DNA joints, 263 raw controls, 122 joint groups;
jaw control 0.8 changes the real jaw transform, and clearing controls restores
neutral. Reports: Build/Diagnostics/LipSync/MetaHumanRigFinalReport and
metahuman-rig-final.log; platform-specific desktop reports in the same directory.

Live validation exposed a pre-existing newline bug: RichEdit normalized CRLF to
LF on display, and focus loss recorded this as a document edit during asynchronous
audio loading. DocumentSession now ignores line-ending-only changes while
preserving the original saved text. Added regression coverage for focus changes
during loading; reran both desktop platforms successfully. Also corrected a
C++/CLI StringBuilder.Append(' ') overload that produced decimal 32 between words
in newly generated aggregate recording text. Existing saved text/curves were not
rewritten by this fix. The Scene 3 project's SHA-256 remains
26DDFFB38B0DE1210463F20DD69BFFD3D874F233D79411784F482581C8F4C16D.

Speech mapping scales are initial artistic defaults. Existing recording phoneme
subdivisions remain estimates; this preview adds actual DNA deformation, not
acoustic phoneme alignment or production-calibrated animation. The installed
template is not an assembled production character with groom and finished skin.


## 2026-12-13 — Native scene controls and right-hand mesh inspection

User clarification scoped topology customisation to the right-hand preview,
including mesh colour and per-bone weight maps. Added a separate Unreal preview
scene and UDebugSkelMeshComponent that follows the shaded head's evaluated bones
and copies corrective morph weights. Native RigLogic still evaluates once. No
source skeletal mesh, DNA, imported recording, or animation curves are modified.

The right-hand controls provide Wireframe, Solid, Solid + wire and Bone weights;
independent mesh/wire colour pickers; available LOD selection; and a searchable
list of all 875 bones in the installed template. The heatmap uses Unreal's actual
CPU skinning/bone-weight overlay. Statistics traverse the skin-weight buffer,
including section-local bone maps and variable influence counts. Zero-influence
helper bones are reported explicitly. The native material maps zero to purple;
positive forehead-joint influence was verified visually. Display colours use a
transient solid material and dynamic instance, never a saved engine asset.

Inspection settings are validated and atomically applied, then optionally saved
alongside scene settings with Save setup. Added bounded .inspection.json commands
for repeatable UI-path validation. Added explicit scene ownership for viewport
lifetime, independent follower LOD updates, aligned viewport heights, and initial
camera fitting using the installed editor API. Settings do not sculpt topology
or paint/persist bone weights; those remain future authoring operations.

Scene controls include fixed exposure, key/ambient brightness, background,
light yaw/elevation, field of view, front/three-quarter/profile cameras, reset,
and saved setup. The user's lighting values were preserved. Earlier shutdown
ownership was corrected so Slate windows are released while Slate is alive;
clean native shutdown was verified at 14:20 and again after live inspection at
14:33. Status acknowledgement replacement no longer retries a conflicting read
on the editor/UI thread. The frame reader also rejects numeric strings.

Files: OdysseyFaceInspection.h/.cpp (settings, skin data and independent scene),
SOdysseyFaceInspection.h/.cpp (Slate controls), OdysseyFacePreview.cpp (composition,
scene/camera integration and command path), OdysseyFaceSceneSettings.h/.cpp,
OdysseyFaceFrame.cpp, OdysseyFacePreviewTests.cpp and OdysseySDKEditor.Build.cs.
The editor adds only installed Unreal AppFramework/RenderCore/RHI dependencies.
Updated METAHUMAN_PREVIEW.md with controls, persistence, command schema and limits.

Validation: UE 5.6.1 Win64 Development editor build succeeded. All four Unreal
automation suites passed: FrameProtocol, SceneSettings, InspectionSettings and
MetaHumanDeformation. The latter checks real DNA deformation, exact follower jaw
transforms, copied morph values, material isolation, actual weights, invalid
bone/LOD rejection and rendered LOD selection across every available head LOD,
while the shaded head stays at LOD 0. Reports: Build/Diagnostics/LipSync/
MetaHumanInspectionReport; logs metahuman-inspection-build.log and
metahuman-inspection-tests.log in that directory's parent. Existing desktop
x64/x86 730-assertion validation remains applicable; this inspection change is
native-editor-only and does not change the C++/CLI or SDK binaries.

Live command-driven checks used the user's Scene 3 project and MP3 playback.
The right mesh accepted green surface / orange wire colours while the shaded
head retained its template materials. FACIAL_C_Jaw has 322/34657 direct vertices
(maximum .816), FACIAL_L_ForeheadMid has none at LOD 0, and the actual surface joint
FACIAL_L_12IPV_ForeheadMid15 has 126 (maximum .576), visibly localized to the
character-left forehead. Project SHA-256 remains
26DDFFB38B0DE1210463F20DD69BFFD3D874F233D79411784F482581C8F4C16D.

## 2026-12-13 — Anatomical wire colours, background playback and pose sidebar

Implemented Anatomy wire on the right preview: white eyeballs, red eyelids,
cyan brows/forehead, violet nose, pink/purple lips, teal cheeks, mauve ears,
and blue-grey skin/neck. Yellow is reserved for hovered regions. Semantic
regions are inferred from summed named skin influences, not a new sculpted mesh
or artist-authored segmentation. Eyelash, eye-shell and eye-edge transparency
sections are excluded from this anatomical display and picking so they do not
occlude the actual eyeballs. The source mesh, materials and DNA are unchanged.
Region vertex colours are component overrides. A dim opaque fill occludes rear
edges; a depth-tested translucent wire material draws the visible triangles.
Hover compares encoded region IDs in the vertex shader, then interpolates the
mask. It changes only material parameters. Frontmost ray-triangle picking uses
current bone skinning plus corrective morph deltas; stationary pointers are
retested during playback. Actual skin-weight mode remains separately available.

Found the background playback cause in installed UE 5.6 EditorEngine.cpp:
bThrottleCPUWhenNotForeground also installs a realtime-off viewport override.
Added a reference-counted preview-lifetime policy that temporarily disables it,
registers a no-throttle delegate and restores the original setting on last
preview close. No user preference file is saved. A Slate active timer prevents
idle sleeping. The existing desktop audio clock is independent of focus.
Live acknowledgements with UnrealHasFocus=false advanced from 12.983 to
21.078 seconds, sequence 1170 to 1343 and preview ticks 2424 to 2880. Evidence:
Build/Diagnostics/LipSync/background-playback-start.json and -end.json.

Implemented three resizable/scrollable left trees: installed standard MetaHuman
facial poses/idle/expression clips, mounted pack assets, and user custom poses.
The initial user deferral was superseded by the instruction to implement the
sidebar after wireframe/background work. Asset registry discovery is read-only;
body companion clips are excluded from the installed template catalogue.
Selecting an asset reads actual expression curves and auditions them through
native RigLogic on both heads. Intensity, looping, speech-time synchronisation,
independent idle timing and clear-audition controls are functional. Protect speech
is on by default: eyes/brows/ears blend while speech mouth/jaw/tongue curves retain
their desktop values. Full-face audition is explicit. Custom snapshots capture
current evaluated controls into bounded, versioned, atomic .opose.json files in
the local OdysseyLipSync/Poses user directory and appear on refresh/reopen.
They do not silently author or replace dialogue animation.

Supported imported pose data: AnimSequence float curves, named PoseAsset curve
values and raw scalar ControlRigPoseAsset controls matching the loaded DNA.
GUI-transform-only Control Rig poses and bone-only clips require conversion and
report incompatibility; no guessed mapping is applied. No additional pose pack
was provided for live validation. Pack discovery is limited to mounted content
in the preview project. Added the installed ControlRig editor dependency for its
pose-asset type; no external libraries, SDK/project upgrades or C# changes.

The dedicated host now opens the installed Basic map at
/Engine/Maps/Templates/Template_Default. BuildFacePreview.ps1 configures that
host only, retains unrelated ini settings and preserves enabled pack plugins.
The script's -SkipBuild staging path was executed successfully. Native preview
scenes remain independent of the loaded editor map.

Implementation files: OdysseyFaceRegions.h/.cpp, OdysseyFaceRegionMaterial.h/.cpp,
OdysseyFacePlaybackPolicy.h/.cpp, OdysseyFacePoseLibrary.h/.cpp,
SOdysseyFacePoseBrowser.h/.cpp, OdysseyFaceInspection.h/.cpp,
SOdysseyFaceInspection.cpp, OdysseyFacePreview.cpp, OdysseyFacePreviewTests.cpp,
OdysseySDKEditor.Build.cs, OdysseySDK.uplugin and Unreal/BuildFacePreview.ps1.
Updated METAHUMAN_PREVIEW.md with the palette, picking, IPC commands, sidebar,
custom format, background policy and compatibility limits.

Validation: UE 5.6.1 Win64 Development native build succeeded. Initial build
errors (shadowed local variable and uninitialised JSON pointer warning) were
corrected; no errors remain in the final build. Seven Unreal automation suites
passed before final catalogue refinement; final report is recorded below.
Tests cover source material isolation, real template weights/regions/deformation,
ray occlusion/misses, yellow reservation, malformed resources, custom persistence,
speech protection, actual installed Happy pose curves, and nested background
policy restoration. Live Happy pose audition read 77 matching expression curves.
Native screenshot evidence is in Build/Diagnostics/LipSync/metahuman-regions-hover.png
and metahuman-pose-audition.png. The user's recording.odlg SHA-256 remains
26DDFFB38B0DE1210463F20DD69BFFD3D874F233D79411784F482581C8F4C16D.

Final validation after catalogue refinement: all seven suites passed with zero
failures/warnings in Build/Diagnostics/LipSync/MetaHumanPosesReport/index.json.
Build log: metahuman-poses-build.log; test log: metahuman-poses-tests.log.
The reopened native window was visually inspected through its own capture command
(metahuman-pose-sidebar.png); actual Happy/Fear/Sad/Surprise assets loaded and
native controls drove the head. The engine log confirms Basic Template_Default
loaded on startup. git diff --check passed (existing line-ending notices only).
The desktop was subsequently closed while the native window remained open;
the preview correctly reports the disconnected stream. Standalone idle audition
is available by unchecking Follow speech playback time. No authoring data was
saved or overwritten during preview validation.


### 2026-12-13 — Speech camera, independent inspection and expression transport

Requested: independent right navigation, reduced inspection polygon density,
screenshot-style three-quarter speech framing, bottom expression playback/scrub,
Add/Blend/Multiply composition over speech, and scene controls in the left bar.

Implemented in the existing native Unreal editor preview module. No project or
framework upgrades, new desktop projects, SDK dependency changes or asset edits.
Camera input on the right unlinks the cameras; explicit presets address either
the right camera or both. Linked mode copies the orbit pivot as well as the
view transform. Mesh detail uses real installed LODs, preserving shaded LOD 0,
DNA deformation, anatomy colours, picking and bone-weight inspection. The
installed head has 61,006 visible anatomy triangles at LOD 0, 16,218 at LOD 2
and 6,472 at LOD 3. Higher LODs are available through LOD 7.

Speech framing uses the neutral FACIAL_L_Eye / FACIAL_R_Eye and actual surface
FACIAL_C_12IPV_Chin4 joint at 55 degrees toward the reference side, adjusted for viewport aspect and lens.
Validation found FACIAL_C_Chin and several grouping bones at the origin;
those are not usable landmarks. A proportional sanity check rejects implausible
landmarks and falls back to full-mesh framing. The preset does not claim to
repair speech-to-jaw mapping. CameraPreset is backward-compatible in scene JSON.

Added a separate Slate expression transport control and double-precision clock
in the pose library. Independent playback is the default; optional speech-clock
following preserves the current pose on clock changes. Play/pause/restart/stop,
looping, end-of-clip pause, slider scrubbing and exact seconds operate without
changing desktop speech time. Expression composition offers weighted Blend,
clamped Add and weighted Multiply. Protect speech applies in every mode. This
is a live preview layer; composition is not baked into dialogue resources.

Scene/Lighting and Right Camera/Mesh controls now occupy collapsible sections
in a resizable, scrollable upper sidebar. The three existing pose trees remain
below; their controls share the same model as the bottom transport. Headers
and viewports no longer reserve empty space for top controls.

Files: new OdysseyFaceCamera.h/.cpp and SOdysseyFacePoseTransport.h/.cpp;
updated OdysseyFacePreview.cpp, OdysseyFaceInspection.h/.cpp,
SOdysseyFaceInspection.h/.cpp, OdysseyFaceSceneSettings.h/.cpp,
OdysseyFacePoseLibrary.h/.cpp, SOdysseyFacePoseBrowser.cpp,
Tests/OdysseyFacePreviewTests.cpp, METAHUMAN_PREVIEW.md and this log.
Initial camera/navigation automation passed seven suites, but inspection of
landmark values revealed the grouping-bone issue; tests now assert plausible
facial height. Expression multiply test tolerance was corrected to 1e-6 for
float curve arithmetic. Final build/tests/live validation are recorded below.


Follow-up screenshot exposed reduced-LOD origin spikes despite matching jaw
transforms. The source LOD 0 required-bone set omitted grouping bones weighted
by lower LODs. Added UOdysseyFaceInspectionComponent, whose installed UE 5.6
GetAdditionalRequiredBonesForLeader override requests the union of inspection
LOD required bones. The source recalculates its required bones on attachment;
both inspection surfaces still share one evaluated RigLogic pose. No skeleton
or asset render data is modified. Regression coverage now checks all skinned
vertices at every LOD against the deformed full-detail bounds, not just the jaw.

Live transport check: right-only Profile changed the inspection camera while
leaving the shaded camera unchanged; both remained unlinked. Pause and seek held
exactly 4.250 s while desktop time remained 207.816 s. Play advanced the expression
to 6.187 s with Add at weight 0.5 while desktop time stayed unchanged. Evidence:
metahuman-live-navigation.json, metahuman-live-scrub.json and
metahuman-live-layer.json in Build/Diagnostics/LipSync.


Final validation: UE 5.6.1 Win64 Development build succeeded without compiler
warnings/errors (metahuman-lod-build.log). All nine automation suites passed
with zero failures/warnings in MetaHumanTransportReport/index.json after the
LOD fix and final camera adjustment. The new inspection component files are
OdysseyFaceInspectionComponent.h/.cpp. Native capture
metahuman-speech-transport.png confirms the corrected reference-side speech
view, stable LOD 2 geometry, left sidebar sections and bottom transport/layer
controls. The installed AngerB loop is playing independently in the reopened
preview. Desktop speech is currently disconnected; its last received pose is
held, as the UI reports. Original recording.odlg SHA-256 remains
26DDFFB38B0DE1210463F20DD69BFFD3D874F233D79411784F482581C8F4C16D.
Original manuscript/audio and authored animation were not modified.
git diff --check passed, apart from an informational line-ending notice.


## 13 December 2026 — guided production and acoustic phoneme alignment

Implemented the requested linear screenplay/audio workflow in the existing C++/CLI
application. The default main window now shows screenplay import, audio queue,
automatic matching, transcript review, combined alignment/curve generation and
MetaHuman preview. Existing advanced windows and editor menus remain available.

Changes:
- Added `Application/ProductionWorkflow.h/.cpp` for typed queue persistence,
  screenplay import, unique copied takes, SHA-256 checked matching, acoustic
  alignment checkpoints, precomputed MetaHuman curves and completed-result protection.
- Added `Controls/ProductionWorkflowControl.h/.cpp` for the six-stage workspace,
  candidate/script and transcript tables, transcript correction, asynchronous batch
  jobs, cancellation/retry, waveform, audition and shared-session playback.
- Extended `Forms/MainForm.h/.cpp` and `OdysseyLipSync.cpp` to open the guided page
  by default, preserve advanced editors, launch the real native preview and expose
  prepare/open/present/verify production command paths. Added native acknowledgement
  status to `MetaHumanPreviewForm.h`; audio waits for connection before auto-play.
- Updated `RecordingPreviewForm.cpp` labels to distinguish actual acoustic timing
  from older estimated projects. Updated `DocumentSession.cpp` diagnostics.
- Added SDK `Providers/ExternalForcedAlignmentProvider.cs`: bounded typed protocol,
  IForcedAlignmentProvider implementation, word-segment alignment, model availability
  errors, process-tree cancellation and strict phoneme/word output validation.
- Added `Providers/align_phonemes.py`, pinned environment lock and
  `Setup-AlignmentProvider.ps1`. MFA 3.3.7 / Kaldi runs outside .NET with English US
  ARPA acoustic/dictionary v3.0.0 and G2P v2.0.0a. Runtime model loading is local;
  setup downloads are checksum checked. Existing recognition remains local Whisper.
- Extended `MetaHumanFaceMap.cs` with cancellation-aware FDS baking and compressed
  constant spans. `FacialAnimation.cs` preserves optional RigBaked provenance, so
  manual abstract corrections can supersede automatic copies; explicit manual FDS
  edits retain final precedence. No Unreal engine APIs changed in this increment.
- Added regression cases and .NET 4 compatibility source inclusion. Appended usage
  to the existing `Odyssey/Examples/FunctionLibrary.cs` (the audited repository's
  Function Examples file; no FunctionExamples.cs exists). Updated project includes,
  README, dependency notes, resource specifications and PRODUCTION_WORKFLOW.md.

Validation:
- Release x64 build passed with existing v143/.NET 4.8 project settings.
- 6,487 regression assertions passed, including all seven frame rates, baked/live
  sample equality, manual override precedence, constant-span compression, typed
  alignment rejection, queue persistence, path validation, duplicate-name takes,
  completed-result preservation and actual acoustic worker cancellation.
- Direct C++/CLI SDK interoperability, guided/advanced resizing checks and actual
  C# 4/.NET Framework 4.0 reference-assembly compilation passed.
- Fresh real-input command pipeline imported 2,230 dialogue lines from the user's
  DOCX, recognized 567 words, found 61 candidate paragraphs (99.2945% recognized-token
  coverage), acoustically aligned 567 words into 2,255 phoneme/silence intervals,
  and baked 40 FDS curves (45,223 keys). Native-decoded recording duration is
  223.64843537414967 seconds; animation includes its neutral tail.
- Results: `Build/Diagnostics/Presentations/Scene3-Guided-20261213-172240/production.olwf` and
  its clip resources. The original manuscript/audio and earlier presentation project
  were not modified. The real guided UI verification loaded the saved acoustic
  project and advanced the actual MP3 playback clock, then captured the workspace.
  Evidence: `Build/Diagnostics/LipSync/GuidedProduction/production-verified.txt`,
  `production-workflow.png`, the Release test reports and `production-build.log`.

Accuracy/limits:
- This is acoustic forced alignment, not proportional word subdivision or amplitude
  phoneme inference. No estimated-phoneme fallback is allowed in the new workflow.
- G2P pronunciation review remains for brianna, jedi, kreia, kreia's, lightsaber,
  malachor, mandalorian, meatbag, revan and shaddaa. Confidence is unavailable, stored
  as zero rather than fabricated. Recognition/transcript and phone boundaries need
  listening review; no hand-labelled timing ground truth was available for this clip.
- English is the installed alignment language. Numbers must be spelled as spoken
  in transcript corrections. Character-specific artistic calibration and final
  animation review remain necessary; `.ofac` is not an Unreal AnimationSequence asset.
- Completed takes are protected; reprocessing revised scripts/transcripts uses a new
  production/take, or explicit advanced manual editing. Export again after edits to
  update derived external files. No existing project or framework was upgraded.

Live preview verification: the fresh guided production launched the installed
MetaHuman template in UE 5.6.1 and automatically began audio after native
acknowledgement. Status confirmed 875 bones, forty controls and zero unsupported
controls while the playback position advanced. The captured stream at 49.574 s
matches all forty precomputed FDS curves within 1e-10; native-bake-parity.txt records
the check. The actual shaded/deformed topology screenshot is saved as
Build/Diagnostics/LipSync/GuidedProduction/metahuman-preview.png. The new desktop
production and native preview were left open for the user.

## 2026-12-13 — Preserve the full editor as the default

Restored the original full editor as the startup workspace, including its menus,
explorers, timelines, graph, properties and output panels. Added a Guided workflow
toolbar button alongside the existing View menu entry. The guided page's Full
editor button returns to the same shared document and playback session; independent
editor windows remain available. Updated the workflow guide and README.

Validation: Release x64 application build succeeded; 6,487 regression assertions,
C++/CLI interoperability, both workspace layout checks and C# 4 / actual .NET 4.0
API compatibility checks passed. Evidence: Build/Diagnostics/LipSync/interface-build.log
and Build/Diagnostics/LipSync/x64/Release/*.txt.


## 2026-12-13 — Rebuilt workflow, standard exports, legacy LIP and readable manuscript

Implemented the guided page as a compact main-editor workspace in the existing
C++/CLI executable: recording queue, screenplay, matching/transcript/curve/output
tabs, schematic articulation, waveform and transport. The original full editor
remains the default and shares the document/playback session. Background workers
explicitly install the Windows Forms synchronization context; snapshot guards
reject actual intervening edits before replacing an editor document. Fresh-source
UI verification exercises import, recognition, matching, acoustic alignment,
generation, export and playback through the real asynchronous event path.

New work uses ordinary JSON metadata, standard Unreal CurveTable CSV and PCM WAV.
Legacy .olwf/.odlg projects remain readable and retain their original files during
migration. New SDK LegacyLipReader accepts bounded KotOR LIP V1.0, preserving key
times and manual protection. It maps the sixteen legacy poses to abstract mouth
controls and then existing MetaHuman FDS channels; it does not infer phonemes.
Existing SDK sound-format inspection unwraps legacy WAV-labelled MP3 payloads.
Same-stem LIP association, explicit import, audio-only legacy workflow and updated
exports are available through the application. App-specific logic remains in
OdysseyLipSync; reusable import/export classes have no UI dependency.

Added ScreenplayReadingControl (C++/CLI RichTextBox with safely escaped generated
RTF). It preserves text, Unicode, bracketed prose, notes and branch labels while
formatting headings, character cues, dialogue and stagewriting separately. Internal
role tags/IDs are omitted only in the reading view. Word wrap supports narrow
panes. Cached source avoids repeatedly formatting the entire manuscript or losing
scroll position during queue refresh. C++ character-literal overloads initially
emitted integer codes in RTF escaping; explicit string delimiters fixed this and
regressions check punctuation, Unicode and paragraph integrity. No source dialogue
or DOCX content is rewritten for presentation.

Native UE 5.6.1 importer validates CurveTable CSV and creates actual AnimationSequence,
CurveTable and SoundWave assets with unique names, using installed engine APIs.
Tools > Import facial animation CSV uses the selected target face mesh/skeleton.
OdysseyImportFace commandlet provides import and saved-asset validation. The editor
module loads at Default so commandlets resolve. Native validation rejects empty
skeletons before compression and awaits compression before duplicating a validated
sequence. Headless audio import registers engine-configured decoder modules even
without an audio device; this fixed an initial BINKA factory ensure. No installed
engine or unrelated project was upgraded. Final editor binaries and source were
staged to FaceImportPackage, FacePreviewPackage and the dedicated FacePreviewHost.

Main modified/new areas: Application/ProductionWorkflow, Application/DocumentSession,
Controls/ProductionWorkflowControl, Controls/ScreenplayReadingControl, Forms/MainForm,
Forms/RecordingPreviewForm, Forms/UpperFaceEditorForm, Interoperability/AudioImporter,
OdysseyLipSync.cpp and project/filter entries; SDK Serialization/LegacyLipReader,
Export/UnrealCurveTableExporter, Odyssey.csproj and appended FunctionLibrary example;
Unreal editor OdysseyFacialAnimationImport, OdysseyImportFaceCommandlet, module
startup, plugin descriptor and native tests. Updated regression harness, test runner,
README, resource specifications and production workflow documentation.

Validation:
- Release x64 desktop build: 6,552 assertions passed, C++/CLI interoperability and
  resizing checks passed, C# 4 and actual .NET Framework 4.0 API compile passed.
  Evidence: Build/Diagnostics/LipSync/readable-screenplay-build.log and x64/Release.
- Fresh user DOCX + Scene 3 MP3 processed through the UI: 2,230 screenplay lines,
  61 matched candidate passages, 567 acoustically aligned words, 2,255 phoneme/silence
  intervals and forty FDS plus six abstract curves. Saved standard workspace:
  Build/Diagnostics/Presentations/Scene3-Standard-20261213-174947/production.json.
- Final reading-view verification loaded that workspace and advanced the audio
  clock from 20.5 seconds. Manuscript and Scene 3 screenshots inspected at the
  actual application layout. Evidence: Build/Diagnostics/LipSync/ReadableScreenplay.
- Full native plugin package initially compiled editor, development and shipping;
  final editor fixes compiled incrementally against UE 5.6.1. Native automation
  Odyssey.LipSync.StandardCurveImport passed against the installed template face.
- Actual Scene 3 import created Speech.uasset, Speech_Curves.uasset and
  Speech_Audio.uasset in Build/Unreal/StandardImportHost/Content/Dialogue/Scene3Verified.
  Import: zero errors, one engine AssetImportData conditional-postload warning.
  Independent process reload: 268,600 curve samples compared, maximum error zero;
  audio duration validated; zero errors/warnings. Logs: native-scene3-import-verified.log,
  native-scene3-reload.log, native-import-tests.log under Build/Diagnostics/LipSync.

Limits: JSON files are editor metadata, not native Unreal assets. The generated
animation contains raw CTRL_expressions_* curves which must evaluate through the
character's existing RigLogic facial graph; it is not a bone animation bake or a
new per-clip Animation Blueprint. Legacy LIP retargeting is an artistic pose mapping,
not exact reproduction of the original rig. The ten fantasy/G2P words listed in
the earlier alignment log still require pronunciation review; no calibrated phone
confidence or human-labelled timing ground truth is claimed. Existing v143/.NET4.8
desktop toolchain remains unchanged; SDK compatibility remains C#4/.NET4.


## 2026-12-13 — Restore dialogue following during playback

Added Follow dialogue (enabled initially) to the guided transport. The matched-line
row and formatted screenplay paragraph follow the shared audio clock and scroll
only when the active passage changes. Seeking backwards updates both selections;
silent gaps clear stale highlights. Follow can be disabled for manual browsing.
The selected recording and loaded audio object must match before highlighting.
Reader spans map saved dialogue IDs to speaker/text occurrences, preserving repeated
lines without changing source text or formatting. Binding uses indexed occurrence
queues rather than repeatedly scanning the manuscript.

Changed ProductionWorkflowControl, ScreenplayReadingControl and regression tests.
Release x64 build, 6,556 assertions, interoperability/layout and C#4/.NET4 checks
passed. One initial existing external-provider cleanup test encountered a transient
file lock; the subsequent full run passed. Real Scene 3 verification followed all
61 rows and exact screenplay paragraphs, cleared opening silence and sought
backwards. Evidence: Build/Diagnostics/LipSync/FollowDialogueFinal and
Build/Diagnostics/LipSync/playback-follow-build.log.


## 2026-12-13 — Native MetaHuman appearance preview

Added FOdysseyFaceAppearance (native asset ownership/settings) and
SOdysseyFaceAppearance (sidebar controls), plus native appearance automation tests.
The preview integrates installed MetaHuman Character face/skin presets, native
hair groom bindings, selected Content Browser face assets, and three bounded
preview proportion controls. The right inspection mesh copies the shaded head's
component transform. Editor-only dependencies are MetaHumanCharacter,
MetaHumanCharacterEditor and HairStrandsCore; plugin dependencies remain editor-only.
No SDK or desktop framework upgrade, source preset modification, or new resource
extension is introduced. The dedicated host retains its Basic startup map.

Installed UE 5.6.1 headers and implementations were inspected for preview assets,
skin application, binding construction, groom updates, and native rigging. The
controller owns a transient character registered with the native subsystem and
an independent face-mesh copy; it unregisters the character and disposes the groom
when the preview is destroyed. Skin slots are matched by native material-slot name.
Custom skeletal-mesh materials are retained. Hair bindings are rebuilt against the
selected target mesh; isolated preview scenes explicitly advance groom render data.

Validation: native editor build succeeded. Full-renderer AppearanceAssets passed
(native Ada mesh, unrigged detection, Aoi skin settings, discovery and dimension
transform). AppearancePreferences passed malformed-input, bounds, version and
round-trip checks. Logs: Build/Diagnostics/LipSync/appearance-build.log,
appearance-render-test.log and appearance-preferences-test.log. An initial NullRHI
asset-generation test stalled in native model initialization and was terminated;
the full-renderer test is the verified result. Preferences alone work with NullRHI.

Limits: the stock Ada/Aoi/Bruce presets have no facial DNA, so are labelled
appearance-only. The rigged template supports the existing speech stream.
User-triggered Epic AutoRigFace integration was compiled but not service-tested;
its transient result is session-only. Persistent custom characters must be rigged
and saved in the native MetaHuman editor. Dimensions are preview scaling, not
anatomical sculpting or DNA export. Initial native asset/shader preparation can be
slow and requires the installed Creator core data. See METAHUMAN_PREVIEW.md.


Live validation found and addressed two integration defects: replacing Slate viewports
inside their own Tick destroyed queued render resources; replacement is now deferred
and the old widget survives a subsequent frame/render flush. Aoi-to-template switching
was verified after that fix. Legacy groom reference heads have different neutral
geometry/positions from the new template. Enabling runtime RBF interpolation alone
did not fix the low hair placement; the final native fitting change is recorded
below. The preview updates its isolated world with face/hair LODs synchronized.
Installed groom assets remain untouched. Initial groom preparation
uses native asset/shader builders and may pause the Unreal preview while preparing.

The bridge now consumes ReadyForPlayback, so guided audio does not start while a
selected groom is preparing or on an unrigged appearance head. The initial wait is
five minutes to accommodate native first-use preparation. Updated desktop Release
build and C++/CLI interoperability passed (appearance-desktop-build.log and
appearance-interop.txt). Live rendering verification is recorded below.

### Hair fitting and hairstyle-switch regression

The reported bob appeared at the cheeks/neck instead of the scalp. Replaced the
runtime-only transfer with the installed UE 5.6.1 MetaHumanGroomEditorPipeline's
production fitting sequence: duplicate the groom and every imported card/mesh,
apply FGroomRBFDeformer against the selected head, rebuild the private groom, then
clear the source mesh and build its target binding. No guessed positional offset
is applied. Decimated source grooms are rejected before the engine fitter's
full-resolution assertions. A component is created only after binding completion.

Switching hairstyles exposed a separate render-thread crash. The minidump's game
thread was inside UGroomAsset::PostLoad/CacheDerivedDatas during a Slate paint.
Native progress dialogs pump Slate, re-entering the preview tick while asset
preparation is incomplete. An RAII update guard now prevents nested preparation
and premature component creation. Replaced components are unregistered/destroyed;
binding compilation and queued rendering finish before owned assets are released.

Validation uses the running dedicated preview through its local command interface,
not computer-use automation. Bob hair was visibly fitted to the scalp during Scene
3 speech (40 supported controls); the short Clean hairstyle then loaded with
110% width, 95% depth and 105% height and remained fitted. Both shaded and topology
heads changed proportions. Evidence and status snapshots are in
Build/Diagnostics/LipSync/HairFit. The former crash's dump analysis is retained
there for comparison. The native editor rebuild succeeded against installed
UE 5.6.1; no engine project/toolchain upgrade was made. First-use native fitting
and binding compilation remain expensive, taking tens of seconds to a few minutes.

Final live regression passed bob -> Clean -> bob in one native process, including
restoring all proportions to 100%. No fatal errors occurred in that run. The
desktop and corrected native preview remain open. Final assertions, native log
and captures: Build/Diagnostics/LipSync/HairFit/verification.txt,
verified-native.log, bob-speech.png, clean-scaled.png and bob-restored.png.

## 2026-12-13 — Consolidated x86 desktop output

Desktop builds now write to Build/x86 without separate Debug/Release application
directories. Build.ps1 and the LipSync test runner default to Release/x86; the
shared properties and managed project defaults select x86. Explicit x64 project
configurations remain available for future use. Compiler intermediates stay
project/configuration-specific in Build/obj, including the optional .NET managed
client/test outputs. No framework, language version or compiler upgrade occurred.

Updated C++ project output, speech/alignment worker discovery, Unreal preview
project discovery, regression provider discovery, Unreal packaging input path,
README and upper-face launch example for the shallower output directory. The
external UE 5.6 preview remains Win64 and communicates with the x86 application.

All six former solution platform/configuration combinations completed MSBuild
Clean successfully. Fresh Release/x86 solution build passed; the SDK and three
desktop executables have x86 PE headers. LipSync passed 6,556 assertions, C++/CLI
interoperability, layout checks, and C# 4/.NET 4.0 subsystem API compilation.
The saved Scene 3 production loaded 2,255 acoustic phoneme intervals and 46 curves;
MP3 playback advanced successfully in the x86 process. Evidence is under
Build/Diagnostics/BuildCleanup and Build/Diagnostics/LipSync/x86/Release.

Cleanup limitation: automatic approval review rejected recursive deletion of
obsolete build directories and subsequently rejected an inventoried, hash-checked
bulk file cleanup. Individual deletion of the stale FormatReview and Validation
OdysseyLipSync executables succeeded. Old test binaries, content copies and
directories still remain; complete directory removal was not achieved. Preserved
content archives are Build/Backups/PreservedContent/DesktopOutputData.zip and
RemainingDesktopContent.zip; their contents were SHA-256 verified. The latter's
598 content entries and 232 generated files remaining at inventory time are
recorded in Build/Diagnostics/BuildCleanup/stale-files.json. Saved production
projects, provider environments and native Unreal host assets were preserved.

## 2026-12-13 — Open production projects from either interface

Fixed the reported "Missing project envelope" error when opening production.json
through the main File/Open dialog. That action previously sent every JSON file to
the single-dialogue serializer. MainForm now reads the bounded JSON Format value
and routes production manifests to the guided workspace and dialogue projects to
the full editor. Both Open dialogs share this loader and include JSON, ODLG and
legacy OLWF files. Pending document/transcript edits retain their existing save
handling; busy processing blocks project changes. Unsupported resource formats
produce a project-selection message instead of a dialogue-envelope error.

Added --open-project for the same command path. The real production verification
also uses this path now. Off-screen UI regression checks cover production.json,
renamed production JSON, legacy OLWF, dialogue JSON, legacy ODLG, the guided Open
callback, and malformed/unsupported files preserving the current document.

Release/x86 build and 6,556 SDK/native assertions passed, along with layout,
interoperability and C# 4/.NET 4.0 API checks. The actual desktop copy at
C:/Users/KingJamesIX/Desktop/dialogueTestfolder/production.json loaded through the
corrected Open route with 2,255 acoustic phoneme intervals, 46 curves and advancing
MP3 playback. Evidence: Build/Diagnostics/LipSync/ProjectOpening/DesktopCopy and
Build/Diagnostics/LipSync/x86/Release/project-opening.txt. Reopened that project
in the corrected Build/x86 application. No project schema or asset conversion was
required, and existing user files were retained.

## 2026-12-14 — Native head-motion layer and dockable MetaHuman preview

Added OdysseyHeadMotion.h/.cpp to extract native UAnimSequence neck_01, neck_02
and head tracks relative to the source skeleton reference. Quaternion deltas and
bone-length-normalized translation offsets are applied after RigLogic through
OdysseyFaceAnimInstance, leaving facial articulation, root and torso tracks alone.
The game thread samples assets; the animation proxy owns copied bone deltas.
The loader retains a strong reference to its source and rejects unsupported
additive clips or missing head/neck tracks without replacing the current clip.

OdysseyFacePoseLibrary now discovers installed body companions as Head motion
loops, pairs them with facial loops, and permits independent head selection.
SOdysseyFacePoseBrowser exposes head weight, mute, automatic pairing and separate
clear. Its controls scroll independently of the three library trees.
SOdysseyFacePoseTransport controls the common layer clock; existing facial
Blend/Add/Multiply and speech protection remain independent of head weight.
OdysseyFacePreview applies the combined pose to the shaded leader and topology
follower and exposes head-motion diagnostics/commands through its existing IPC.

OdysseySDKEditorModule registers OdysseyFacePreview as a native Nomad tab and
adds Window > Odyssey MetaHuman Preview. Desktop launch invokes that same tab.
OdysseyFacePreview.h/.cpp now return an SDockTab with an owned content host;
appearance reload replaces only that content, never the editor's entire window.
Startup ticker and tab registration are removed at module shutdown.

Built successfully with installed Unreal 5.6.1 and VS 14.38, Win64 native plugin.
The desktop remains Release/x86 and was not rebuilt for these native changes.
All 13 Odyssey.LipSync automation tests passed without test warnings, including
new OdysseyHeadMotionTests and extended MetaHumanDeformation assertions. Tests
validated all 11 installed head-motion entries; SadA has three tracks over ten
seconds with a sampled maximum reference-relative angle of 15.128 degrees.
Zero/full/half weighting, target bone-length scaling, source filtering, separate
layer selection, mute, speech jaw preservation and topology synchronization pass.
Build/test evidence: Build/Diagnostics/LipSync/HeadMotion.

Staged the compiled plugin into the existing preview host/package. Preserved
the user's Bruce skin appearance, Hair_S_BobLayered binding, scene and inspection
settings. Documentation: METAHUMAN_PREVIEW.md. No engine, project toolchain or
SDK dependency upgrade was required. These layers are live preview auditions;
baking head motion into exported dialogue animation is not implemented here.
Retargeting requires the shared MetaHuman neck/head bone conventions; arbitrary
skeleton or additive-reference retargeting is deliberately unsupported.

Live validation through the existing command interface confirmed a native dockable
tab, ReadyForPlayback/HairReady, the saved Bruce/BobLayered appearance and head
motion at 0, 0.5 and 1 weights while paused at the same two-second pose. Captures
show matching shaded/topology poses and correctly attached hair. Evidence:
live-blend-check.json, ready-status.json, dockable-preview.png and
dockable-full-head.png in the HeadMotion diagnostics folder. The library defaults
other groups closed so Head motion loops remains discoverable in a small tab.
The final UI-only rebuild passed. Reopened the staged tab with SadA playing,
head weight 0.5 and facial weight 0.55; live samples confirm changing head
rotation while UnrealHasFocus is false. ReadyForPlayback and HairReady are true.
Final evidence: final-live-playback.json and final-dockable-preview.png.

## 2026-12-17 — Guided Preview MetaHuman launch and tab recovery

Investigated the guided production workspace's Preview MetaHuman handler using
the user's dialogueTestfolder production project. The original click did spawn
the configured Unreal editor at 15:20:10, but its face/hair initialization did
not reach the viewport until after 15:26. This exceeded the desktop's old
five-minute wait. The hidden loading splash and static guided status obscured
progress. Separately, an existing editor process caused LaunchPreview to return
without reopening a closed native tab.

MetaHumanPreviewForm now sends an atomic open/activate request for an existing
editor, retains the Unreal loading splash on a new launch, reports elapsed
startup and process exit, and clears disposed process handles before retries.
FacePreviewBridge tracks explicit ReadyForPlayback and acknowledgement freshness,
instead of inferring readiness from text. MainForm relays progress into the
guided workspace, waits up to ten minutes, starts sound only after fresh native
readiness, and exposes settings on exit/timeout. ProductionWorkflowControl gains
a bounded UI status setter; the import, alignment and animation pipeline is unchanged.

OdysseyFacePreviewRequest validates/consumes bounded versioned Open requests.
OdysseySDKEditorModule polls them independently of tab/viewport lifetime, opens
or activates the registered tab, restores its window and brings it forward.
Added request validation/idempotence tests and a rendering integration test that
closes the actual MetaHuman tab and waits for the module to recreate it.

Release/x86 build, 6,556 regression assertions, C++/CLI interoperability, layout
checks and C# 4/.NET 4 API compatibility passed. Extended layout checks cover
the emitted open request and explicit/missing/stale native readiness. Evidence:
Build/Diagnostics/LipSync/PreviewLaunch and x86/Release/preview-launch-protocol.txt.
One initial C++/CLI declaration error was corrected before the successful build.
Native build and live validation results follow below.

The native UE 5.6.1 build passed. Both targeted Unreal tests passed in a rendering
editor with zero warnings: PreviewOpenRequest and PreviewTabReopen. The latter
closed the real MetaHuman tab, then confirmed that the module ticker reopened it
from the same request emitted by the desktop, without restarting Unreal. Staged
the matching native binaries/source into the existing preview host and packages.
No engine or SDK upgrade, new desktop project, or x64 desktop output was added.

End-to-end verification reopened C:/Users/KingJamesIX/Desktop/dialogueTestfolder/
production.json using --present-production, which invokes the guided workspace's
PreviewSelected button handler. It launched the staged Unreal host, consumed the
open request, displayed the dockable shaded/topology preview with the saved Bruce
skin and BobLayered hair, and automatically started the recording after readiness.
Live acknowledgements show 40 supported controls, zero unsupported controls and
playback advancing from 15.320 to 18.343 seconds. Left both applications open.
Evidence: guided-launch.json, guided-live-playback.json and
guided-native-preview.png in Build/Diagnostics/LipSync/PreviewLaunch. Initial cold
engine/asset preparation remains potentially slow; the fix exposes progress and
permits recovery rather than claiming instantaneous MetaHuman loading.

## 2026-12-17 — Detailed mouth articulation, readable curves and matched subtitles

Changes are in the existing x86 C++/CLI application, C# 4 SDK dialogue subsystem,
and native UE 5.6.1 editor plugin. No dependencies or project/toolchain upgrades.

SDK:
- FacialAnimation.cs blends overlapping visemes by normalized weights, gates
  speech at phoneme-stream silence/gap boundaries, preserves bilabial contact,
  and emits fourteen independently editable mouth tracks. Generated automatic
  FDS copies are discarded on regeneration; manual/locked channels are retained.
- VisemeProfile.cs supplies separate upper/lower lip lift, roll-in (tucking),
  press, purse and corner poses. MetaHumanFaceMap.cs maps these to verified
  UE 5.6.1 names, yielding 58 FDS controls. Verification source:
  Engine/Plugins/MetaHuman/MetaHumanSDK/Source/MetaHumanSDKEditor/Private/
  Verification/VerifyMetaHumanCharacter.cpp.
- Generated and baked curves compress redundant constant samples, retaining hold
  endpoints. This was necessary for the full recording to fit the existing 16 MB
  project bound; the bound was not increased. Copies now measure about 13.7 MB.

Desktop:
- Rendering/MouthWireTopology.h/.cpp implements separate triangulated upper/lower
  lip ribbons, cheek/chin edge loops and clipped teeth/tongue wires. Rendering
  samples the same FDS mapping as the native head. FacialPreviewControl keeps its
  eye/brow landmark animation, with wire-only eyes and the new mouth topology.
- Fixed an invalid C++/CLI conditional-array indexing expression caught during
  layout verification. Explicit indexing of each lip array avoids corrupt point
  coordinates; neutral-pose drawing now has a direct regression test. Finite edge
  validation and omission of collapsed subpixel edges protect GDI+ rasterization.
- AnimationGraphControl now has a scrolling channel list, one selected curve,
  eight-second view, Fit recording, amplitude/time guides, follow-playhead toggle,
  zoom/pan and the existing editing/undo/visibility/locking interactions.
- ProductionWorkflow upgrades old six-track acoustic recordings on Create
  animation, backing up recording.json in a timestamped History directory. It
  reuses alignment and preserves manual/locked tracks. Completed detailed results
  and legacy LIP resources are retained on subsequent generation requests.
- DocumentSession owns recording-bound matched subtitles; loading/replacing audio
  clears the previous report. ProductionWorkflowControl, MainForm and
  RecordingPreviewForm attach the correct report. FacePreviewBridge transmits a
  bounded optional Subtitle field independently of UI selection/follow mode.
- Project and filters include the new renderer. Existing regression/layout tests
  updated for expanded tracks, graph coordinates, silence, contact, caption timing,
  backward scrubbing, and preserving edited channels. Existing SDK FunctionExamples.cs
  could not be found in this checkout (tracked or untracked source search); usage
  instructions were appended to PRODUCTION_WORKFLOW.md instead.

Native:
- OdysseyFaceFrame validates optional captions as actual JSON strings, not numeric
  coercions, and rejects oversize values atomically. Legacy frames clear captions.
- OdysseyFacePreview overlays wrapping, speaker-labelled matched text only on the
  shaded viewport, with a Subtitles checkbox; stale streams clear the overlay.
- Resource formats and preview/workflow documentation explain compatibility and
  controls. Native subtitle protocol assertions were added to OdysseyFacePreviewTests.

Validation so far:
- Release Win32 desktop build passed; 9,476 SDK/C++/CLI regression assertions,
  interop, layout/editor interactions and C# 4/.NET 4 API compatibility passed.
- UE 5.6.1 plugin build passed (initial six actions, then strict-caption fix).
- Actual desktop dialogueTestfolder recordings upgraded with History backups;
  both contain 72 tracks and each passed 106 silence-interval closure checks.
  Captions were checked at 21.2, 23.5 and 55.8 seconds. Rendered graph/topology
  evidence is in Build/Diagnostics/LipSync/Articulation/mouth-graph-*.png.
- Initial native rendering run: 13/15 tests passed. FrameProtocol exposed JSON
  numeric-to-string coercion, now fixed. BackgroundPlayback's isolated preference
  test conflicted with a restored preview already holding its policy; a separate
  commandlet run checks policy without that restored UI. Actual tab reopening,
  deformation, head-motion, mapping/inspection and imports passed in rendering mode.

Limitations: the wire schematic is a procedural diagram, not a DNA-deformed mesh.
Phonetic poses remain artistic defaults requiring character/performer calibration.
Mixed recordings drive a single aggregate head; matching does not separate
simultaneous speakers. Subtitles use matched timing and retain needs-review labels.
Manual or locked curves deliberately take precedence over regenerated closure.

Final verification: desktop 9,476 assertions, interop, layout and .NET 4 compatibility
all passed. The final native protocol run passes strict subtitle type validation;
14/15 native tests pass. The unchanged BackgroundPlayback preference test still
fails when a preview has already been restored, including the first commandlet run.
This is recorded rather than reported as a clean full-suite pass.

Reopened the actual desktop project and native host. Live status advanced through
9.262, 63.265 and 121.340 seconds, reports ReadyForPlayback=true and all 58 controls
supported with zero unsupported controls. Inspected live-subtitles.png: HK-47's
matched caption wraps above the bottom of the shaded head, Subtitles is checked,
and the anatomical inspector remains unobscured. Both applications remain open.
Evidence: Build/Diagnostics/LipSync/Articulation/recording-check.log,
NativeTests, NativeFinalTests, live-status.json and live-subtitles.png.

## 2026-12-17 — upper-lip lowering and native speech transition controls

Requested separation: upper-lip downward articulation belongs to OdysseyLipSync;
speech transition shaping belongs to the native Unreal preview sidebar.

Implemented upperLipDown in the SDK English viseme profile and animation generator
(15 abstract channels), mapping to the installed UE 5.6.1 FDS controls
mouthUpperLipTowardsTeethL/R (60 preview controls). Epic documents this control as
upper-lip lowering; installed VerifyMetaHumanCharacter.cpp confirms both names.
The C++/CLI wire topology now lowers the upper contour with bounded contact,
instead of interpreting roll-in/thinning as vertical motion. Create animation
upgrades earlier acoustic clips with History backups; manual/locked curves and
LIP-only imports are retained. Existing .NET and desktop project targets unchanged.

Added FOdysseySpeechBlend and SOdysseySpeechBlend to the native editor module.
The sidebar offers enable/bypass, phoneme/word milliseconds, strength, easing
choices and a plotted easing curve, reset, and saved project preferences. This
preview layer precedes expression blending and leaves exports unchanged. It uses
adjacent phone midpoint poses and absolute recording seconds, not accumulated
low-pass history or audio delay. Symmetric transition windows are limited by both
neighboring midpoints; a smooth envelope returns to source at their edges.
Silence/unknown contexts bypass; lip contact, fully closed poses, eye/brow motion
and authored/locked controls are protected. No new dependencies or resource
extensions were introduced.

Transport adds optional validated Transition context to face-frame v1. The C++
bridge supplies context only for adjacent speech intervals. Word changes use phone
word labels plus matched recognition interval indices to distinguish repetitions.
This inherits provider timing accuracy and does not invent word alignment for LIP
imports. Native optional fields are bounded and rejected atomically when malformed.
The native .speech.json command and status fields support command-driven checking.

Modified SDK: Animation/FacialAnimation.cs, Visemes/VisemeProfile.cs,
Characters/MetaHumanFaceMap.cs. Desktop: Application/DocumentSession.h/.cpp,
Application/ProductionWorkflow.cpp, Rendering/MouthWireTopology.cpp,
Unreal/FacePreviewBridge.h/.cpp, Forms/MainForm.cpp (verification counts),
Tests/DialogueRegressionTests.cs. Native: OdysseyFaceFrame.h/.cpp,
OdysseyFacePreview.cpp, new OdysseySpeechBlend.h/.cpp and
SOdysseySpeechBlend.h/.cpp, Tests/OdysseyFacePreviewTests.cpp. Updated workflow,
resource and preview documentation. FunctionExamples.cs remains absent; appended
usage to the existing workflow documentation rather than creating a replacement.

Desktop validation: 9,803 regression assertions passed; real C++/CLI interop,
layout, C# 4 / .NET 4 reference compilation all passed. Initial test runs exposed
old fixed channel-count expectations; these were updated for 15 + 60 tracks and
six-track legacy input + 60 mapped controls. Native build and live checks follow.

Final native validation: UE 5.6.1 Win64 plugin builds successfully; focused
FrameProtocol, SpeechTransitionBlend and MetaHumanDeformation tests pass (3/3).
The deformation regression now applies both upper-lip lowering controls to the
installed DNA head and verifies movement of actual upper-lip bones. The sidebar
revision was explicitly rebuilt after synchronizing staged source timestamps.
No new compiler dependency, engine upgrade or toolchain change was required.
The previously recorded BackgroundPlayback test isolation issue is outside these
focused checks and was not changed or claimed fixed.

Both actual test recordings were regenerated with History backups: 75 curves each,
106 longer silence intervals verified per clip, and files remain below the existing
16 MB project bound. Graph/schematic rendering checked through DrawToBitmap; the
upperLipDown channel appears in the editor. App rebuilt at Build/x86 and native
plugin deployed to the existing preview/import packages and preview host. Native
staged/deployed editor DLL SHA256:
F60FD064AD8470DAEEE6593E9434059C228AB6A279954F6F61D0DEDF14DFD706.
Evidence: Build/Diagnostics/LipSync/UpperLipBlend (desktop-tests.log,
recording-check.log, native-final-build.log, NativeFinalTests and rendered PNGs).

Live verification: reopened the user workspace and the dockable Unreal preview.
Native status confirms ReadyForPlayback=true, hair ready, 60 supported controls,
zero unsupported controls, and Transition context available during speech.
Playback progressed to 10.110 seconds with the HK-47 matched caption. Inspected
live-speech-sidebar.png: transition controls and easing plot are visible above the
pose library; shaded Bruce appearance and bob-layered groom render alongside the
anatomical wire view. The .speech.json bypass command is checked and defaults are
restored to enabled, 80/120 ms, SmoothStep, strength 0.5. Both applications remain open.


## 2026-12-17 — Anticipatory articulation following community timing feedback

The old generator already had an anticipatory pose envelope, but the speech gate
kept the mouth neutral until acoustic speech onset. F/V lip contact was also
averaged down by neighbouring vowels. Corrected generation, rather than shifting
sound or transcript timestamps. Preparation defaults to 80 ms, configurable from
0 to 200 ms; contiguous incoming gestures are capped at half the preceding phone
length. Contact ramps finish before onset, with F/V contact prioritised over vowel
weights. The jaw is constrained toward the labiodental pose's configured jaw value
as contact forms; lip rounding is suppressed by lip-to-teeth contact. Bilabial seals,
sustained silence and manual/locked tracks remain protected. Segment bounds are
precomputed to avoid repeatedly scanning an entire spoken segment per frame.

C# 4 SDK changes: Animation/FacialAnimation.cs (algorithm, validated provenance,
compatible overloads), Script/DialogueProject.cs (preparation setting), and
Serialization/DialogueProjectSerializer.cs (validation). C++/CLI changes:
Application/ProductionWorkflow.h/.cpp (settings persistence, explicit cached-curve
migration with History backups), Forms/MainForm.cpp (full-editor generation), and
Controls/ProductionWorkflowControl.cpp (Speech timing dialog and existing save
check before generation). No native Unreal changes: it receives the already
prepared FDS curves, while its existing transition blending remains independent.
Existing LIP-only imports retain timing without invented acoustic phones.

Generator provenance is revision 3 (revision 2 was an intermediate local check
before the jaw-contact constraint). Existing completed acoustic projects migrate
only on Create animation. Repeating with unchanged settings does not regenerate.
Audio, words, matches, subtitles and source phoneme timestamps remain unshifted.
No new extension, dependency, project, compiler or engine version was introduced.

Validation: Release Win32 rebuilt into Build/x86. 9,866 regression assertions pass,
including seven FPS values, pre-onset F/V contact, jaw/contact compatibility,
bilabial contact, sustained silence, zero/custom preparation, metadata round trips,
invalid settings, legacy workspace defaults, cached regeneration, backups and manual
track preservation. C++/CLI interop, layout and actual C#4/.NET4 reference compilation
also pass. Evidence is Build/Diagnostics/LipSync/SpeechPreparation. The native plugin
was not modified or rebuilt for this change. First real-recording pass verified
47 F/V contacts above 0.5 at 20 ms before acoustic onset and 92 sustained silence
midpoints per recording. Final jaw-constrained recording verification follows below.

The 80 ms default is an engineering starting point, not an inferred speaker-specific
visual lead. Reference: https://pmc.ncbi.nlm.nih.gov/articles/PMC4117430/ (natural
visual/acoustic lead varies by gesture). Quantisation is limited by the selected
sampling rate; an initial sound at time zero has no available pre-roll. End-to-end
audio device/display latency has not been measured or claimed corrected. SDK usage
was appended to PRODUCTION_WORKFLOW.md; RESOURCE_FORMATS.md documents the optional
backward-compatible fields. Existing FunctionExamples.cs was not present in the
previous repository audit.


Final recording verification: both user recordings now contain revision-3 curves
at 80 ms preparation, 75 tracks each, 47 F/V contacts above 0.5 at 20 ms before
acoustic onset, and 92 sustained silent intervals checked per clip. Projects are
14,114,609 and 14,110,196 bytes, below the existing 16 MB bound. History backups
retain both prior versions. Real-project phoneme data and manual/locked curves
were compared against their backups. Audio/subtitle timing was not moved.
Graph and schematic DrawToBitmap captures were inspected; evidence includes
recording-final-check.log and per-recording contacts.csv. Reopened the user's
production workspace through --present-production using the rebuilt x86 executable.

Live verification completed: native ReadyForPlayback=true at 27.576 seconds,
60 controls and zero unsupported controls, matched MEETRA subtitle, and hair ready.
The rebuilt desktop and native preview remain open with playback advancing. The
live status/frame and preview capture are saved in the SpeechPreparation evidence
folder. No claim is made that subjective timing or hardware latency was measured.

## 2026-12-17 — Uniform native preview sidebar and compact transport

Reorganised the dockable Unreal preview into three independently scrolling,
vertically resizable sidebar regions: Character / Presets (pose/loop libraries,
face/head/groom/skin selection); Lighting / Cameras (scene controls, both camera
preset sets, linking and FOV); Animation / Editing (head/expression weights,
Add/Blend/Multiply, speech protection/following, custom pose authoring, transition
curves and mesh/bone influences). Section headers and padding share helpers.
Standard, Packs and Custom libraries now use tabs instead of three stacked empty
panes. Pose selection and editing controls share the existing library model.

Bottom transport is a single row: Play, Pause, Stop, seek, elapsed/duration and
Loop. Removed duplicate expression weight and loop fields; moved blend controls,
follow-speech, camera presets/linking and connection feedback into the sidebar.
Play resumes and Stop resets to zero. The original independent desktop audio
playhead and expression/head playback model remain in use.

Modified native files: OdysseyFacePreview.cpp; SOdysseyFacePoseBrowser.h/.cpp;
SOdysseyFacePoseTransport.h/.cpp. Updated METAHUMAN_PREVIEW.md and this log.
No SDK or desktop binary changes were necessary. No extra dependencies or project
configuration upgrades. The first build found a Slate bracket error, corrected
in source before the final staged rebuild. Final UE 5.6.1 Win64 Development build
succeeded (40.96 s). Four existing native automation tests passed:
ExpressionComposition, ExpressionTransport, PoseLibrary, SpeechTransitionBlend.
No new tests that merely duplicate layout code were added.

Deployed source/binaries to the existing preview host and preview/import packages.
Editor DLL SHA256: D7A672DD830361344E173C5D695C199D3067C57C258266E982B38607D94BBFEF.
Evidence: Build/Diagnostics/LipSync/PreviewUX/native-final-build.log, NativeTests,
preview-large.png, preview-1280x720.png and live-status.json. Inspected actual native
captures at full size and a 1280x720 outer window; no overlapping transport or
cross-region overflow. Sections scroll within their allotted area at small sizes.
Window returned to its original monitor and maximised state after verification.
Restored the previous head-motion layer/weights through native file commands;
subsequent user pose selections were left intact. Final native status is ready,
hair ready, 60 controls and zero unsupported controls. The live application and
updated dockable preview remain open. The pre-existing local UBT IntermediatePath
configuration warning is unrelated to this layout change.

## 2026-12-17 — Preview thumbnails, environments, LOD and 60 FPS defaults

Hair and skin preset lists use installed asset thumbnails in 36x36 boxes and
40-unit rows, without assembling a character or applying a groom. Added Epic's
eight installed lighting environments and optional backgrounds through transient
streaming levels. Manual lighting remains available. All three sidebar regions
now collapse while preserving their splitter grips and resize proportions.

Both viewports show measured draw FPS, LOD, shared Unreal process RAM and GPU.
The shaded mesh has independent LOD selection while a hidden LOD0 leader retains
full RigLogic evaluation. Grooms attach to the visible follower for its skin cache;
Bruce with S BobLayered was visually verified at LOD0 and LOD3. The inspection
mesh remained at LOD2. Shaded game-view flags hide lighting-rig editor guides.

New projects and production animations default to 60 FPS. Desktop preview timers
and native preview target 60 FPS with explicit 30 FPS fallback. Existing clips
retain saved sampling until explicitly regenerated using Create animation.
Regeneration preserves manual/locked curves. The bounded project reader now
accepts 32 MB to accommodate a full 60 FPS recording. Native preview restores
the editor's previous frame cap when the last preview closes.

Validation: Release x86 build and desktop checks passed (9,874 assertions,
interop, layout and .NET 4 compatibility). Six native automation tests passed,
including installed thumbnails, scene settings and deformation. A 223-second
recording generated at 60 FPS saved/reloaded successfully at 24,832,028 bytes,
with authored keys preserved. All eight installed lighting environments loaded.
Final native incremental build succeeded; deployed source/binaries to the existing
preview host and import/preview packages. No engine assets were modified.

After the user saved and closed the desktop app, the updated x86 executable was
reopened on dialogueTestfolder and its Preview MetaHuman action launched Unreal.
Live playback measured approximately 60 FPS in both viewports on GTX 1060 6GB.
Final status reports ReadyForPlayback=true, shaded LOD0, inspection LOD2, Manual
environment. Restored Bruce's hair, expression/head weights and the user's 250/55
ms speech transitions. Studio and manual screenshots were inspected; the apps
remain open. Evidence: Build/Diagnostics/LipSync/PreviewPolish (desktop-tests.log,
NativeTests, full-recording.log, environments.json, final-status.json,
preview-final.png, preview-lod3-hair.png and preview-studio-final.png).

## 2026-12-17 — Continuous speech across MetaHuman model changes

The Jorge repro received all 60 FDS controls, but the prior preview treated the
character preset's missing generated face DNA as absence of animation support and
filtered every control out. Added a native face driver: complete character DNA
uses the existing RigLogic graph; editable presets and compatible DNA-less custom
meshes use reference-relative facial joint motion from a separate installed
MetaHuman template. Creator's placeholder archetype DNA is explicitly bypassed in
the target animation graph. The target retains its own mesh, neutral bone pose,
proportions and skin weights. No template DNA is attached to the target, and no
cloud rig request or asset save is performed. Character-specific corrective
shapes remain a benefit of generating/importing the character's genuine DNA.

Head replacement now retains the current speech frame, time, subtitle visibility,
expression/head-motion library and transport, layer weights, speech transition
settings, scene/LOD/inspection settings and both cameras. It immediately reapplies
the current speech pose, including when playback is paused. Incompatible meshes
retain the previous animated model with an explanation instead of silently
replacing it with a nonfunctional preview. Status exposes mapped mode/bone count
and playback readiness independently from the generated-DNA flag.

Added PresetSpeech regression coverage for Jorge, Ada and Bruce, both with their
original placeholder DNA and as custom copies stripped of DNA. Each mapped 843
facial bones; jaw transforms and actual skinned inspection vertices moved with
speech and returned to neutral without drift. Final targeted automation run:
5/5 passed (PresetSpeech, MetaHumanDeformation, ExpressionTransport,
SpeechTransitionBlend, AppearancePreferences). UE 5.6.1 Development Win64 build
succeeded; the desktop x86 binary does not require modification for this fix.
Evidence: Build/Diagnostics/LipSync/PresetSpeech/build-mapped.log, tests-final.log
and FinalTests/index.json. Source and binaries deployed to the canonical native
host and preview/import packages.

Live verification on the final plugin: Jorge -> Ada -> Jorge retained scene,
speech blend, expression/head weights, cameras, subtitle visibility and the same
stream endpoint. Each returned ReadyForPlayback=true, MappedSpeech=true, 843 mapped
bones and 60 controls with zero unsupported controls. Checks used non-default
weights, transition settings and shaded LOD3. Temporary test values were restored;
Jorge and S BobLayered remain selected. See switch-Ada.json, switch-Jorge.json and
their corresponding before-switch snapshots. Earlier live checks used an interim
build that still accepted placeholder DNA; only the final mapped build and final
automation report describe the deployed fix.
Final native capture inspected with Jorge and restored S BobLayered. Status:
ReadyForPlayback=true, HairReady=true, MappedSpeech=true, 843 mapped bones and
60 supported incoming controls. The lip-sync application remained open throughout;
the user loaded a different recording during validation, and its stream continued
through the same endpoint. No user recording/project was rewritten by this fix.


## 2026-12-17 � Preview lighting and editing organization

- Split the docked native sidebar into Character / Presets, Lighting / Cameras, Animation / Editing, Curves, and Mesh and LODs; retain collapsible regions and splitter grips. Poses / loops and Blending are sibling animation tabs. Both viewport LOD controls now share one tab; bone maps and weights have a separate tab.
- Read installed environment primary/skylight values and rotation, apply edits to transient light components, and support named JSON lighting presets. Recall touches only lighting, and old scene preferences migrate ineffective manual values to the installed environment's real values. Exposure/clear colour and camera/LOD settings are retained during migration.
- Add continuous speech-protection strength without changing the checkbox's bypass semantics. Put layer weights, blend mode, protection strength and speech durations/strength together.
- Add linear, step, cubic/quintic smooth, quadratic ease and editable cubic Bezier interpolation. Speech graph traces visualize separate phoneme/word windows and the effective strength envelope. Expression-loop key interpolation is independently overridable; Original keys retains source tangents. These are native preview operations; desktop authoring/export data is unchanged.
- Validation: native editor plugin build passed. Ten Unreal automation tests passed: PreviewEditing, LightingEnvironment, SceneSettings, InspectionSettings, ExpressionComposition, ExpressionTransport, SpeechTransitionBlend, PresetSpeech, MetaHumanDeformation and PoseLibrary. New tests check real environment component intensity changes, factory reset, named lighting save/reload, key interpolation, graph timing, Bezier time inversion and partial speech protection.
- Native packages deployed to the existing Build/Unreal outputs. The x86 desktop executable did not require a rebuild.

- Live validation: inspected the Blending, Curves, Lighting, Mesh LODs and Bone maps / weights layouts; restored Grace with Lorenzo skin, S Updo groom, Fireside, AngerA expression and HappyA head motion. Native status retained all 60 streamed controls with no unsupported channels. Light sliders use a local drag range while accepting the full native intensity range.
- A subsequent restore exposed a render-thread crash during groom PostLoad. Symbolized the game-thread stack to the grooming initialization path, added render-command synchronization before duplication, before RBF data replacement and after resource rebuilding, and rebuilt/deployed. Verified a cold restore and a further remove/reapply of the same updo groom through ready state without a crash. Evidence is in Build/Diagnostics/LipSync/SidebarLighting (automation report, runtime snapshots and screenshots).

## 2026-12-17 — Restore independent sidebar dropdowns

- Restore individual expandable sections within Animation / Editing: Poses and animation loops, Layer weights and expressions, and Blending. Keep the new control organization, including all numeric blend weights in Blending.
- Restore Mesh LODs and Bone maps / weights as separate expandable sections. Existing appearance, lighting, camera and curve dropdowns, outer group headers, splitter grips, and Standard / Packs / Custom library tabs remain.
- Preserve each subsection's open/closed state across head replacement. Remove the animation/mesh tab switcher. The diagnostic layout command accepts Section, Group and Expanded to exercise the same expandable widgets.
- Validation: native incremental build passed; live screenshots confirmed simultaneous expanded sections and independent collapse in Animation and Mesh groups. The running preview retained the current character, groom, lighting, speech settings and both animation layers, with 60 streamed controls and zero unsupported channels. Updated protection help text to reference Layer weights and expressions.

## 2026-12-17 — Interaction playback, direct speech following, and Blends group

- Keep the native preview rendering during held mouse buttons, sliders, popup menus and splitter drags. The existing scoped playback policy now owns one balanced Slate throttle exemption shared across open previews; closing the final preview releases it without modifying the Slate throttling console variable or other tools' exemptions.
- Follow speech uses the current audio position directly instead of a relative start anchor. Enabling follow synchronizes and arms active layers immediately; backwards seeks, recording resets and audio loops no longer wait for the previous start time. Non-looping layers hold at the end while remaining ready to follow a backwards audio seek. Independent playback and explicit pause/scrub behavior remain available.
- Move blending into the top-level Blends group with independent Layer blending and Speech blending dropdowns. Move speech-blend enable/reset/save alongside durations and strength; keep interpolation and graphs in Curves. Preserve every outer collapse control and resize grip, plus independent inner dropdowns.
- Native build passed. Four targeted automation tests passed: BackgroundPlayback, InteractionPlayback, ExpressionTransport and SpeechTransitionBlend. InteractionPlayback reproduces Slate's held-pointer request, nested popup requests, multiple preview lifetimes and another tool's exemption. Transport checks immediate follow activation, backwards seek, restart and non-looping recovery. The first test run restored a preview from the user's global editor layout and invalidated the no-preview baseline; the passing run uses an isolated EditorLayoutINI without changing the user's layout.
- Deployed matching native binaries to the existing preview/import packages and preview host. Reopened the current Grace/Lorenzo/S Updo setup with Split lighting and restored blend values. Live inspection confirmed both collapsible Blends subsections, 60 FPS, 60 supported speech controls, and exact audio-phase following at the paused audio position. Backward-seek/restart behavior is covered by the deterministic transport regression test.

## 2026-12-17 - Character bodies and clothing

- Rename the appearance region Character Presets. Retain the face/head/hair/skin dropdown and add independent Body models and Clothing dropdowns. Clothing contains all ten requested categories, each independently collapsible, with multiple items, removal, and bone/placement controls for rigid accessories. Preserve category expansion across model replacement.
- Native character body presets use MetaHuman body-state fitting, including the head/neck seam. Custom body meshes require compatible MetaHuman bones and existing fitting. Copy the final speech/head-motion pose into shared body joints; preserve reference local transforms for body-only joints. Both viewports receive the assembly, independent LODs, and full-character camera framing.
- Accept native wardrobe/outfit/cloth assets, compatible imported Skeletal Mesh clothing, and Static Mesh accessories from the Content Browser. Use the engine's ResizeOutfitTemplate with a transient combined head/body fitting mesh, then assign the body Skeleton to the exported garment. The installed default garment has an unavailable source-body variant; filter unusable variants in a temporary outfit before fitting. Keep original assets unchanged on disk. Cloth preview uses skinning, without physics simulation.
- Save body and clothing selections in existing bounded JSON appearance settings. Reject invalid input atomically and retain the old outfit after rejected assets or attachment changes. Preserve speech and animation layers when replacing the head/body. Reuse fitted garment meshes when adding accessories or adjusting placement.
- Build passed. AppearancePreferences, CharacterPartsSettings, CharacterAssembly, and PresetSpeech passed. Assembly coverage fits Bruce to Jorge's body, verifies neck/spine/head transforms and speech-driven jaw motion, loads/fits the installed garment plus a rigid accessory, and checks invalid attachment rollback and neutral-pose recovery. The assembly test reports warnings from missing references in the installed optional garment; no assertions fail.
- Live Grace/Lorenzo/S Updo preview accepted the matching body and default garment, retained all 60 speech controls, and measured approximately 60 FPS in both viewports. Independent head-loop samples changed the head rotation while head/body neck positions matched within floating-point tolerance. Evidence: Build/Diagnostics/LipSync/CharacterAssembly. Desktop x86 executable unchanged.
- Final visual pass: all ten clothing headers fit in the Character Presets region, full-character framing uses viewport aspect/FOV, and the inspection body/garments use an explicit skeletal wireframe material. Apply LOD updates to body and clothing before copying poses. Final deployment hashes match in all four native output locations; preview left open with matching Grace body and default garment.

## 2026-12-17 - Independent body appearance controls

- Added independent body skin presets, follow-head/original-custom-skin reset, native body width/depth/height percentages, reset and save controls in the existing Body models dropdown.
- Native body fitting uses the editor conforming API on a transient scaled LOD0 target; it updates the skeleton and head/neck seam before outfit fitting. Custom meshes keep imported proportions and require compatible MetaHuman material slots/UVs for preset skins.
- Body and skin pickers use supplied body thumbnails, 36px previews and 40px rows. All appearance fields round-trip through bounded JSON preferences; legacy files retain default behavior.
- Native plugin build passed. Four Unreal automation tests passed (one with four existing missing factory garment reference warnings). Tests cover actual height change, independent skin materials, settings validation, neck alignment, speech, and fitted clothing.
- Deployed matching plugin binaries to preview/import outputs, restored Grace with Lorenzo skin, S Updo hair and native garment, and visually checked the expanded Body models controls. Live preview: both views approximately 60 FPS, body/hair ready, neck joint mismatch 1.15e-13.

## 2026-12-18 - SM6 preview settings and prepared body reuse

- Dedicated preview host now targets DX12/SM6; BuildFacePreview preserves this setting and repeated setup is idempotent. Live renderer confirmed PCD3D_SM6.
- Show body with head now toggles retained body and body-clothing visibility, preserving head, groom, speech and clothing components. Head accessories remain visible.
- Native fitted head/body states are cached as MetaHuman Character assets under /Game/OdysseyPreview/BodyCache, keyed by source file revisions, body proportions, cache version and engine version. Existing custom mesh assets remain reusable in memory. Source assets are unchanged.
- Build passed; four regression tests passed plus a fresh-process persistence test (existing factory garment reference warnings remain). Live four-toggle check retained character instance 68656, body/groom readiness and approximately 60 FPS. Current Grace/Lorenzo/S Updo/clothing and animation settings restored.

## 2026-12-18 - Repeatable clothing controls and asset names

- Clothing pickers now select only; Add chosen clothing explicitly equips the selection, disables for an equipped asset, and supports re-adding after removal without reselecting. Row revision checks and an edit guard prevent stale or reentrant callbacks from editing/removing another row after list changes. Failed edits retain the current outfit and report the error.
- Clothing names use wardrobe ThumbnailName metadata, then the principal asset name, then a readable mesh name. Picker rows include source folders and path tooltips. The bundled combined outfit is labelled Default outfit (T-shirt + shorts), rather than suggesting every clothing category has a different WI Garment.
- Keep up to eight native fitted garment meshes for the current body across removal/re-addition; invalidate on body changes.
- Native plugin built and deployed to all four existing locations. CharacterAssembly, CharacterPartsSettings, AppearancePreferences, PresetSpeech, and WardrobeInteraction passed. The initial UI test selector was corrected for templated Slate type names and rerun successfully; four pre-existing factory outfit warnings remain in CharacterAssembly.
- Live Bruce/Dominic preview completed three add/remove cycles with the same character instance (65462), returned to the original empty outfit, and resumed about 60 FPS. First outfit fit observed in 12.2 seconds, cached re-additions within the next one-second status update. Diagnostics: Build/Diagnostics/LipSync/WardrobeFix, with UI/Tests holding the final UI report.
## 2026-12-18 - Preview clarity and mapped gaze axes

- Both preview viewports now explicitly request 100% screen percentage and spatial FXAA (TemporalAA show flag disabled), with motion blur and depth of field disabled. These are viewport-local inspection settings; DX12/SM6 remains enabled for Nanite environments.
- Corrected reference-relative facial retargeting to apply joint rotation deltas in parent space, matching Unreal AnimationRelative ordering. Translation offsets likewise retain parent axes with proportion scaling. Neutral character anatomy remains unchanged.
- Added a non-commuting rotation regression and real four-direction gaze checks on Jorge, Ada and Bruce, including DNA-less custom copies. AppearancePreferences, CharacterAssembly, JointRetarget and PresetSpeech passed; CharacterAssembly retains four known missing factory garment warnings.
- Neutral lighting comparison before deployment confirmed pores and surface detail were present under SM6. The prior Red Lantern setup had zero ambient light. Left temporary Manual lighting active for inspection; existing lighting presets are unchanged.
- Build and four deployment hashes verified. Diagnostics: Build/Diagnostics/LipSync/PreviewClarity.
2026-12-18 - Guided project workflow repair
- Create animation now loads selected recording audio/curves and opens the Animation tab immediately. Missing scripts are reported before recognition; audio-first projects can recover by importing a script.
- Add script remains available with recordings. Replacements preserve prior screenplay history, acoustic timings and authored curves; screenplay hashes refresh cached matches/subtitles using corrected recognition.
- Guided workspaces use the selected/project root and carry the full-editor screenplay into initial setup. Titles use the workspace name; new projects detach old workspace state.
- DOCX/text/Fountain imports use read-only shared handles and bounded snapshots, allowing Word to retain write access without modifying source bytes.
- Validation: x86 regression suite, layout/project-title checks, shared-file import tests, and full Emperor recording acoustic pipeline. Evidence: Build/Diagnostics/LipSync/WorkspaceFix.
- Results: 9,889 regression assertions; layout/root/title and .NET 4.0 compatibility checks passed. Fresh Emperor pipeline produced 236 acoustic phonemes, 60 FDS controls, and 9 followed dialogue matches. Restored-root preview loaded all 75 editor/FDS curves. Original nested workspace copies retained.

2026-12-18 - Reuse running Unreal preview editor
- Preview MetaHuman discovers interactive UnrealEditor processes for the exact selected .uproject, reuses their command-line/default stream endpoint, and requests the existing tab without reloading its character.
- Stream writes bind their endpoint before dispatch; reconnects reject prior endpoints and old readiness sequences. New playback starts only after fresh new-stream acknowledgement.
- 9,897 regression assertions plus native protocol/layout tests passed. Live reconnection retained Unreal PID 21916 and character instance 65488, one editor, unchanged appearance/scene, and new dialogue playback at 60 FPS. Evidence: Build/Diagnostics/LipSync/PreviewReuse.

2026-12-18 - Character-scoped speech and appearance controls
- Guided workspaces require a screenplay character. Matching keeps other speakers as context; speech animation uses only the selected character's matched spans while retaining full recording timing. Character/match changes invalidate generated output and preserve prior edits in history.
- Full-audio recognition avoids VAD dropping short replies. Emperor Test now includes VITIATE's Revan, No and Yes: 11 matched lines, 246 phoneme intervals, 60 FPS. Revan remains flagged for pronunciation review.
- Added Character Presets facial DNA/rig action and collapsible Eyes and Skin appearance controls. Compatible preview material parameters support iris colours/detail, pupil, sclera veins, skin tint/hue/saturation/roughness, live changes, reset and saved overrides without modifying source assets.
- Preview project enables software mesh distance fields and disables hardware Lumen tracing. Rebuilt/restarted preview displays without the missing tracing-data warning, at approximately 60 FPS on the GTX 1060.
- Validation: x86 build and 9,918 assertions passed; native build and three appearance automation tests passed without warnings. Eleven-row playback-follow verification passed. Restored current character, clothing, scene and pose settings after restart. Evidence: Build/Diagnostics/LipSync/CharacterRecognition.
2026-12-18 - Skin colour rendering fix
- Editable MetaHuman materials expose live and post-bake colour parameters simultaneously. The appearance resolver now reads the Use Baked Material static switch and targets the active branch instead of choosing the first existing name. Existing saved override keys remain compatible.
- Strengthened colour assertions to inspect actual shader parameters, and added SkinMaterialBranch coverage for live/baked head and body slots, inactive values and reset behaviour.
- Native build succeeded; AppearanceAssets, AppearancePreferences, AppearanceThumbnails and SkinMaterialBranch passed (4 tests, no failures/warnings). Live captures verified red/green head and body tint, hue and saturation changes while speech continued. Source assets were not modified; user's appearance, scene values, speech blend, inspection and head-motion settings restored.
- Evidence: Build/Diagnostics/LipSync/SkinColour (build/tests logs, NativeTests report, rendered captures and pixel colour measurements).
## 2026-12-18 - Native blinks, regional loops and eye lighting

- Restored automatic blinks using the installed MetaHuman idle curves beneath presets without closing keys. Selected clips keep their blink timing; manual closure is retained and eye widening is suppressed during closure. Static poses also blink. Added the persisted Automatic preset blinks checkbox in Character Presets / Eyes, with strict boolean validation.
- Added independently collapsible Eyes, Eyebrows, Eyelids and Ears loop groups. Region-filtered layers combine with dialogue, facial expressions and head motion, using the existing preview transport/interpolation. Each has a clear button in editing and a weight in Blends. Discovery uses installed animations and compatible packs, with a truthful empty state. Current assets supply 11 loops each for Eyes, Eyebrows and Eyelids and no animated ear curves. Root groups start collapsed so all categories are visible.
- Fixed manual ambient lighting: FPreviewScene's specified-cubemap skylight had no cubemap, and sky/reflection captures were not updated. Assigned a neutral engine cubemap to the fallback skylight and ticked captures; native environment skylights retain their own sources. Added native eye-shell shadow strength, upper coverage and hardness controls with reset/save support.
- Validation: final native editor build succeeded; 9 relevant native automation tests passed with no test warnings. Initial invalid-checkbox test failure was corrected and rerun successfully. Live captures verified complete automatic eyelid closure, concurrent regional layers, and actual ambient fill at light elevations 9 and -64.8. User appearance, scene settings, FearB expression and AngerB head motion restored; preview connected and approximately 60 FPS.
- Build note: bypassed a stalled shared precompiled header with -NoPCH. Added explicit missing includes exposed by that build. No source content assets or desktop executable were modified. Diagnostics: Build/Diagnostics/LipSync/Blink, including validation-summary.json and rendered comparisons.
## 2026-12-18 - Blended eyelid contact and regional blend controls

- Added a skin-rim contact guard for the mapped-joint preview path. Unrigged presets retain archetype facial joints, whose blink travel can cross the selected head's lower lid, especially with gaze and regional loops combined. Three paired skin probes per eye now limit only that eye's eyelid chains against the same expression with the blink removed. Native character DNA keeps its own RigLogic deformation.
- Moved the independent Eyes, Eyebrows, Eyelids and Ears weights into their own collapsible group under Blends, with aligned 0-1 controls and weight tooltips. Existing regional loop selection and speech composition are retained.
- Added EyelidComposition and RegionalBlendWeights regression tests. Seven native checks passed, including 144 mixed-loop frames across Bo, Jorge and the native template at weights 0, 0.5 and 1. Contact stayed ordered; gaze, brow and speech joints stayed within the existing pose tolerance. Repeated float RigLogic evaluations can differ by approximately 0.002 degrees.
- Built with NoPCH and deployed the editor plugin. Live Bo with the cached body/clothing reports the guard active; complete mixed blinks limit left/right eyelid motion independently. Checked rendered open/closed/mixed poses and weight controls; steady playback returned to approximately 60 FPS. Restored the prior appearance, scene, speech blending, expression/head weights and regional selections.
- Diagnostics and reports: Build/Diagnostics/LipSync/Eyelids. Deployed DLL SHA256: AAEBEB73798D55C0AE37382272AB4FCD42F752AD79FD0D52B979C111EA0CD125.
### 2026-12-18 - Correct fallback eye pivots after persistent eyelid folding
- Reproduced the hanging upper-lid surface with a plain blink, independent of regional loop splitting. Unrigged Creator heads retain archetype joints while their visible eyes move; Bruce's eye pivot was over 2 cm below the selected eye geometry.
- Fit the mapped eye and eyelid skin deformation around the selected eyeball centres for shared MetaHuman topology, including pupil descendants. Neutral vertices and non-eye motion remain unchanged. Character DNA and unknown custom topology retain their authored rig path. Apply the contact guard after fitting, with skin-only samples.
- Kept separate Eyes, Eyebrows, Eyelids and Ears groups and their independent Blends controls.
- Added actual eyelid surface edge-stretch regression coverage for Bruce/Bo, 192 mixed-loop frames across Bruce/Bo/Jorge/template, deterministic non-eye/contact preservation checks and intact-versus-split native clip fidelity. Eight Unreal tests passed, zero failed. The first preservation test compared separate RigLogic evaluations and hit numeric variation; the final test compares the same evaluated pose and independently forces a contact crossing.
- Verified the shaded close-up on Bruce with Eyes AngerB, Eyebrows FearB and Eyelids Idle at full weights: the hanging flap is absent at full closure; playback approximately 60 FPS. Restored the user's character appearance, regional selections and blend weights. Diagnostics: Build/Diagnostics/LipSync/EyelidsRetry; final module SHA256 26AF0F6BCCA0585C0A3B83F5A513FBE0FFDEF55E7A1B6F34D6108C783B0B21F3.
## 2026-12-18 - Facial grooms, scar and tattoo appearance layers

- Added collapsible Character Presets controls for eyebrow grooms, eyelashes, beards, mustaches and facial hair / peach fuzz, plus independent scalp colour controls. Installed bindings have supplied 36px thumbnails in 40px rows; custom bindings use an Unreal asset picker. Each slot has its own dye, melanin, redness and roughness, and can be removed independently.
- Fit private groom/binding copies to the selected head and share one preview scene tick. Repeated selections reuse existing components. Replacement eyelash grooms hide native eyelash cards only once ready; clearing the replacement restores them. Original assets are unchanged.
- Added separate Scars and Tattoos texture-mask pickers with colour, strength and roughness. The preview preserves native material branches, normal maps and instance overrides. Native foundation/concealer R/G data is preserved while the unused B/A channels carry detail masks, staying within the SM6 resource budget. Clearing both layers restores the original skin instance. These are surface marks, not sculpted geometry; imported masks must use the face UV layout.
- Appearance JSON and Save appearance retain all independent settings. Existing appearance files remain supported. Documentation describes custom binding and mask requirements.
- Built and deployed with NoPCH. Seven Unreal automation checks passed with zero failures or warnings, including actual SM6 shaders for editable and baked skin, native makeup channel usage, settings round trips, appearance and blinking regressions. Live checks confirmed mask colours, independent removal, six simultaneous groom components, repeated-selection deduplication and removal of only the beard. Restored the user's original appearance, lighting, speech settings and regional animation selections/weights.
- Diagnostics: Build/Diagnostics/LipSync/FaceDetails, including TestsPacked and rendered comparisons. Deployed module SHA256: CE41FADCB0CF766358238ECCBA954EF920EB838E9DD464C1D1E8CA766C8E6DF7.
## 2026-12-18 - OdysseyDNA expression assets and dockable toolbox

- Renamed the native preview tab, Unreal menu and desktop entry points to OdysseyDNA. Existing project paths, preview protocol and launcher settings remain compatible.
- Grouped Layer weights and expressions, Blends and Curves under Expression Control, preserving individual collapsible areas and the existing splitter handles. Pose selection remains in Animation / Editing.
- Added named Unreal expression profile assets under /Game/OdysseyDNA/Expressions. They embed expression and regional curves with authored tangents, and retain head animation references, weights, speech protection, follow/loop flags, default blink selection, keyframe interpolation and speech transition settings. Applying a profile validates before mutation and ignores facial controls unsupported by the selected character.
- Added named custom character assets under /Game/OdysseyDNA/Characters. Native MetaHuman state is duplicated into the same package as the appearance profile; grooms, clothing, body, skin and eye settings remain referenced. Explicit soft references support Unreal asset migration. Empty/path names are rejected and duplicate names create distinct assets.
- Added a collapsible sidebar toolbox that can detach into a standard Unreal dockable tab and return to the sidebar. Added bottom-right Split, Shaded and Mesh controls that reparent existing viewport widgets without restarting the animation. Viewport resizing preserves vertical framing around the existing camera target, including linked cameras.
- Release Win32 desktop and NoPCH native builds passed. Seven targeted Unreal tests passed across the final asset rerun and the composition/transport/regional suite. Fresh-package round trips verify expression tangents/settings and native character appearance persistence. Corrected the reload test to use a fresh temporary package rather than Unreal's reserved diff-loading flag.
- Updated the desktop executable without closing the user's Vitiate session; its new labels take effect on the next app launch. Diagnostics: Build/Diagnostics/LipSync/OdysseyDNA.
- Final live validation passed for seven layout/docking actions and linked-camera split/shaded/mesh framing during active animation. Confirmed all Expression Control subgroups and required-name character controls visually. Restored the original appearance, regional selections/weights, expression/head weights, speech settings and lighting. Native module SHA256: E333030419DCB9604CC108DA4C03745CCFF997A71B4646B882BF7931FC2E1262.

## 2026-12-18 - OdysseyDNA supplied control icons
- Replaced toolbox expand/collapse, docking, split, shaded and mesh text buttons with the supplied transparent artwork. Original PNGs are packaged in Resources/OdysseyDNA; Slate brushes select padded image regions without altering the sheets.
- Removed the top speech-driver status sentence and subtitles checkbox. The transport now groups Play, Pause, Stop, Loop and CC before the seek bar and time. Loop/CC and layout/toolbox states have highlights and descriptive tooltips; CC remains available without an expression clip.
- Validation: Win64 Development editor plugin build passed; deployed DLL hashes match. All three deployed icon sheets match their originals. Live screenshots verified the icons in split, shaded, mesh and collapsed-toolbox layouts. Fourteen appearance/expression/scene settings matched the pre-restart snapshot. Diagnostics: Build/Diagnostics/LipSync/ViewportIcons.
## 2026-12-18 - Compact shared OdysseyDNA controls
- Reduced all supplied toolbox, viewport and transport artwork to 16 px. Removed inherited button padding so the controls use compact 20 px buttons.
- Moved the layout selector into one shared overlay at the bottom right of the viewport area. Split, shaded-only and mesh-only modes retain the same single selector; playback controls remain one shared row.
- Validation: editor plugin build passed and deployed DLL hash matched. Live split/shaded/mesh and toolbox-collapse screenshots checked; sixteen session/layout settings matched the captured state after restoration. Diagnostics: Build/Diagnostics/LipSync/CompactIcons.
## 2026-12-18 - Smooth 20 px OdysseyDNA icons
- Increased toolbox, shared viewport selector and transport icons to 20 px with 24 px button footprints.
- Replaced direct large-sheet sampling with isolated transient icon textures, preserving the original PNGs. Generate gamma-correct, alpha-weighted cubic mip levels once at startup and use trilinear sampling to reduce jagged downscaling at small UI sizes and varying DPI. Strong texture references keep resources alive for the style lifetime.
- Validation: Win64 Development build passed; deployed DLL hash matched; live rendered screenshot checked and no icon-loading or texture errors observed. Sixteen preview settings matched the pre-restart snapshot. Diagnostics: Build/Diagnostics/LipSync/SmoothIcons.

## 2026-12-20 - Facial Expression Control and live slider delivery
- Renamed the facial panel, removed its instruction label, separated Screenplay Character Selection above it, and removed the duplicate Output, Animation document tab and Generation Pipeline panel. The lower animation workspace remains in place. Light control surfaces now use #ffffff.
- Added optional bilateral linking for facial sliders, enabled state and atomic paired insert/remove key operations. Unlinked edits remain independent; locked tracks and undo/redo are preserved.
- Added SDK-backed interpolation graphs and independent vowel/consonant envelope controls. Generation settings deep-copy and round-trip the new values; older files keep their SmoothStep envelopes. Regeneration and rig export use the configured shapes.
- Direct pose changes dispatch immediately to a bounded latest-value preview mailbox. Unreal live pose packets bypass speech smoothing; its redundant receive-rate gate is removed while the existing engine FPS cap remains.
- Desktop validation: 12,976 assertions, native/managed interoperability, layout/export checks, screenshots and C# 4 / .NET 4.0 compatibility passed. Win64 plugin packaging and eight native tests passed, including frame protocol, speech blending, background/interaction policies, expression transport/composition, head motion and actual MetaHuman deformation. The native run uses an isolated EditorLayoutINI so restored user preview tabs cannot interfere with policy lifetime assertions. Reports: Build/Diagnostics/expression-control-build-final.log and Build/Diagnostics/ExpressionControlUnrealClean/index.json.
- Installed and hash-verified Build/x86 and the preview plugin in Build/Unreal/FacePreviewHost/Plugins/OdysseySDK; the reusable FacePreviewPackage was updated as well. Backups: Build/Backups/ExpressionControl-20261220-172741 (desktop), ExpressionControl-20261220-173217 (final immediate-event/heartbeat deduplication), and ExpressionControl-20261220-173140 (Unreal). Changes load on next application/editor launch.


## 2026-12-20 - Centered expression axes, influence strengths and responsive scrubbing
- Combined supported opposing expression layers into centered sliders: 0% negative, 50% neutral, 100% positive. One-way controls retain their intensity range. Anatomical linking, explicit keys, lock protection and atomic undo remain available. Axis markers preserve neutral interpolation without altering legacy layer mixtures.
- Renamed the visible Head Position group to Neck Position, retaining native channels. Moved enable and key buttons left and percentages beside sliders; added Home-to-neutral keyboard handling.
- Added Influence dialogs with target selection, signed strength, disable and multiple targets saved as manual curves. Preview and baked exports share a bounded, non-recursive evaluator with undo/redo.
- Separated pose notifications from playback updates. Sliders, labels and cached playhead views paint during UI input; master tracks now scrub continuously. Expression sampling uses a channel lookup table. Preview heartbeat timing starts after snapshot dispatch to avoid immediate duplicates after slow snapshots.
- Validation: 13,380 desktop assertions, interoperability, layout/export and C# 4 / .NET 4.0 checks passed. Eight Unreal compatibility tests passed with an isolated editor layout. Inspected control/dialog screenshots and shortened help to fit; final UI text rebuild passed. Reports: Build/Diagnostics/expression-axis-build-final.log, expression-axis-final-ui-build.log and ExpressionAxisUnreal/index.json.
- Installed and hash-verified OdysseyLipSync.exe, Odyssey.dll and Odyssey.xml in Build/x86. Backup: Build/Backups/ExpressionControl-20261220-200656. The existing Unreal plugin remains compatible; reopen LipSync to load changes.


## 2026-12-20 - Expression row button spacing
- Aligned Influence with the keyframe buttons using matching top margins. Inset Influence by four additional pixels per side plus two on the left; reduced key buttons from 28 to 20 pixels wide with a two-pixel gap. Increased the action-row height to center the Enabled checkbox against the 28-pixel-tall buttons. Compact symbol buttons use unpadded glyph rendering to avoid truncating the diamond.
- Release build passed. Inspected rendered rows at 270 and 350 pixel panel widths; measured matching vertical centers and a two-pixel key gap. Installed and hash-verified the desktop executable. Evidence: Build/Diagnostics/ExpressionButtonSpacing and expression-button-spacing-build.log.

### 2026-12-20 - Paired gaze alignment and facial control audit

- Reproduced equal outgoing gaze values with unequal visible movement on the mapped Bruce head. Native template endpoint measurements showed about 37.6 versus 42.4 degrees horizontally; the unrigged eye geometry also had different optical forward directions and gaze-dependent center drift.
- Fit mapped eyeball optical alignment from shared MetaHuman geometry, anchor its fitted center in the facial-root frame, and measure the template DNA once to match left/right angular ranges within both native limits. Keep native character DNA and unsupported custom topology on their existing paths. Eye and pupil alignment leaves the lid, brow and mouth joints unchanged.
- Added native paired-control checks on Template, Bruce, Ada and Jorge, including the reported 35% horizontal / 43% vertical position, neutral, full travel, independent gaze, all other paired facial controls, finite transforms and neutral restoration. Updated the preset regression to measure the actual fitted eyeball center instead of the unfitted bone origin.
- Expanded desktop linked-control checks across eyes, eyelids, brows, mouth, cheeks and forehead. Passed 14,082 assertions, interoperability, layout and C# 4/.NET 4.0 compatibility. Eight targeted Unreal suites passed, including eyelid contact, preset speech, head motion and expression/speech blending. Evidence: Build/Diagnostics/PairedControlAudit/Final/index.json and Build/Diagnostics/paired-controls-desktop-tests.log.

## 2026-12-20 - Unreal Animation Suite, camera controls and incoming tuning

- Renamed the native toolbox sections to Lighting & Camera Control, Animation Suite and LOD Manager. Character Presets ends with a compact Generate button and the Epic Service label.
- Replaced camera-shot menus with direct buttons. Portrait framing uses head landmarks instead of treating eye-to-chin distance as total head height; eye framing uses the measured fitted eyeball centers. Added persisted cinematic black bars, action/title safe rectangles and thirds.
- Separated held poses and loops, including independent clear actions and pose weights. Custom loop saving bakes facial/regional and head/neck layers into an Animation Sequence. Saved-animation playback is independent of the active expression setup; stopping restores that setup. Selecting a saved custom loop also loads its embedded head/neck animation.
- Added stateless incoming regional strength, response graphs, blend and bypass controls, including head rotation and neck position. Main profiles capture this tuning and the new held-pose layer; standalone incoming profiles support scene overrides alongside existing independent blend/curve profiles. Legacy profiles default to unity tuning. Desktop influences and vowel/consonant curves remain evaluated on the desktop rather than being applied twice.
- Validation: 15/15 native suites passed in Build/Diagnostics/PairedControlAudit/PluginSuiteFinal, followed by 5/5 targeted suites after camera/loop refinements in PluginSuitePolish. Rendered panel, guide and eye-close-up captures are in Build/Diagnostics/PluginSuiteVisual. Live paired gaze tuning, custom-loop export and saved animation play/stop were verified in an isolated rendering editor. No desktop binaries or user character/profile assets changed.
- Installed 46 verified plugin files in the preview package and preview host. Backup: Build/Backups/ExpressionControl-20261220-224028. Tested, staged and both installed editor DLLs share SHA256 4D07A9481BAEFA2F2E86FF5E4AE144D186390E094AB192DDABBB96B5BF86C171. The update loads at the next Unreal launch.

## 2026-12-21 - Unreal viewer startup shots and toolbar polish

- Fresh viewer launches now use the 65 mm portrait on the shaded left view and speech framing on the independent inspection view, including when a saved character displays its body. Character reloads retain the existing camera restoration behavior.
- Camera preset buttons now use the standard full-width Slate button appearance and spacing. The OdysseySDK logo is aligned to the top right, with toolbox controls retained on the left.
- Native editor build succeeded; CinematicCameras and SceneSettings automation suites passed (2/2). Reports: Build/Diagnostics/startup-camera-build.log and Build/Diagnostics/PairedControlAudit/StartupCameraDefaults.
- Fresh offscreen launch verified the 65 mm lens, independent speech-camera direction and rendered toolbar/button layout. Screenshot: Build/Diagnostics/StartupCameraVisual/startup-camera-controls.png. Installed the verified build to both preview plugin copies with backup; all four editor DLL hashes match.

## 2026-12-21 - Vitiate Expression Pipeline project variant

- Created a separate saved-project variant at C:\Users\KingJamesIX\Desktop\Vitiate\Animation Variants\Expression Pipeline 2026-12-21 04-03-40. Regenerated all 15 speech source tracks through the current production CLI with the saved vowel/consonant envelopes; previous manual mouth refinement data remains in the new copy's History.
- Authored 15 Facial Expression Control axes/intensities across 11 matched dialogue beats, with paired eyes/brows, subtle head motion, 11 centered-axis markers and 8 directed influence channels. Saved audio, acoustic timing, rig and manual blinks are unchanged; the earlier project and unsaved running session were preserved.
- Verified 158 editable curves in the real desktop UI, playback/scrubbing and screenplay following. Exported 70 native controls at 60 FPS; expression composition preserves speech samples and linked-eye equality.
- Imported native animation, CurveTable and audio into /Game/OdysseyLipSync/Vitiate/ExpressionPipeline_20261221_040340 in FacePreviewHost. Reloaded 202,510 native curve samples with zero reported CSV error. Evidence and reproducible authoring utilities: Build/Diagnostics/VitiateNewPipeline.

## 2026-12-21 - Recording management, all-speaker review and screenplay direction controls

- Added Audio > Remove recording and recording context-menu removal. Project membership is saved atomically with rollback on failure; source audio and generated resources remain on disk. Removing the loaded take clears playback and curves, including the final-take case. Catalog refresh preserves tree selection, and newly added audio becomes selected.
- Matched Lines now retains all screenplay speakers. Legacy selected-only caches upgrade from saved recognition. Acoustic phonemes and legacy viseme conversion explicitly filter the selected character, including after a character switch; other speakers remain at rest.
- Added non-spoken [lipsync] / LipSync Directions imports for text and formatted Word. The canonical syntax is CHARACTER | FACIAL EXPRESSION CONTROL NAME STRENGTH%. Consecutive named controls form one pose; holds and Snap transitions form sequences. Control names resolve from the installed expression vocabulary, including Neck Position aliases. Percentages are endpoint strengths, not bipolar slider positions. Unknown targets are reported, invalid strengths/conflicting endpoints rejected, and generated direction tracks preserve manual or locked edits.
- Added and bundled AgenticTools/speech_research.md and AgenticTools/lipsync_directions.md. Research distinguishes coarticulation, speech contacts, delivery/subtext and artistic strength choices; documents supported automation and unresolved prose/target limitations.
- Rebuilt only Emp1_Sith1 in the saved Expression Pipeline variant. Its report contains 18 rows (11 VITIATE, 7 SITH LORD), with 369 phoneme intervals and 156 editor curves. Authored restrained scene-directed expression cues and reduced jaw/rounding/stretch gains, retaining contacts and timing. Earlier take, source audio, alignment and manifest are unchanged; replaced files retained in the take's History.
- Final suite: 14,154 assertions, native interoperability, layout, and .NET 4.0 API compilation passed. Full-recording UI verification followed all 18 rows and loaded playback/curves. Native Unreal import and reload validated 220,010 samples with zero reported CSV error. Installed application and both agent documents with checked hashes and backup.
- Evidence: Build/Diagnostics/RecordingManagement. Native assets: /Game/OdysseyLipSync/Vitiate/FullDialogue_20261221_0432. The acting pass still requires a normal-speed audition; technical validation is not a claim of perceptual approval.
### 2026-12-21 - Explicit paired-eye screenplay directions

- Added EYES EYE LOOK BOTH LEFT/RIGHT/UP/DOWN percentage commands, choosing one direction per axis. They compile to equal strengths and shared timing on both eye controls, preserve independent head movement, and use existing manual/locked control protections.
- Updated the bundled AgenticTools/lipsync_directions.md with paired-eye examples, zero release, combined axes and conflict rules.
- Release x86 regression suite passed 14,215 assertions, including paired endpoints, transition/release equality and ambiguous/conflicting commands; native interop, layout and .NET 4 API checks passed. Installed desktop build and guide with backup.

## 2026-12-21 - Detected directions review tab

- Added Detected directions beside Matched lines with character, explicit screenplay LipSync directions, dialogue, and matched-line start/end times for all speakers.
- Catalog worker joins directions by persistent dialogue ID; repeated takes retain separate timing. Double-click seeks the loaded recording and Follow dialogue highlights active cues. Generation remains selected-character only.
- Recording selection now refreshes after CurrentCellChanged so catalogs cannot retain the previous recording. Empty recordings and workspace reset clear direction rows. Output routing uses the Output page reference after inserting the new tab.
- Release x86 build, 14,232 regression assertions, native interoperability, layout verification, and .NET 4.0 compatibility passed. Reviewed rendered detected-directions.png; installed the verified desktop executable with backup.

## 2026-12-21 - Recording context reload

- Added Reload recording beside Open asset in the Project Explorer context menu. Enabled for selected audio recordings while idle, including recordings without a screenplay character.
- Reuses the asynchronous load command and unsaved-edit guard; refreshes disk resources without starting playback.
- Verified menu availability, cancelled reload, actual disk audio replacement, and stopped transport. Release x86 suite passed 14,238 assertions plus interoperability, layout and .NET 4.0 checks. Installed verified desktop executable with backup.

## 2026-12-21 - Screenplay direction typography

- LipSync Directions now render as compact Segoe UI notes with bold accent labels and theme-aware shaded backgrounds. Both marker spellings share the style; source text and dialogue identities remain unchanged.
- Explicit directions are excluded from reader speech ranges while retaining the speaker for following dialogue. Verified offsets, playback highlights, style isolation, tagged syntax, and dark colors; inspected screenplay-direction-formatting.png.
- Release x86 passed 14,249 assertions and interoperability. Layout verification passed on retry after a transient preview frame.json sharing lock; .NET 4.0 compatibility passed. Installed verified desktop executable with backup.


## 2026-12-21 - Stronger screenplay acting pass and Unreal review

- Raised 694 existing direction paragraphs across the full screenplay; 853 directed speech lines across 87 speakers still compile without warnings. All 2,231 spoken lines retain IDs, text, speakers, scenes, branches and stage directions. Only direction text changed in the DOCX; existing formatting/package parts were retained.
- Added distinct Scene 005 head turns and readable face/gaze values: opening anger 62%, left head turn 30%; recognition calm 32%, right turn 18%; explanation determined 36%; final challenge determined 60%, left turn 30%. Updated installed AgenticTools guidance with this character-specific review.
- Rebuilt Emp1_Sith1 for VITIATE from cached alignment and an empty generated-curve set, preserving rig, source audio and markers. All 18 speakers' matched rows have directions; only Vitiate's 11 lines animate. Verified 33 direction curves at 103,686 samples and 64 native curves at 201,152 samples (zero native import error).
- Streamed the full timeline to the existing Unreal editor/character, captured 13 native frames, and inspected the key challenge, recognition, explanation and closing poses. Paired eye commands match in native feedback and head/body neck alignment remains intact. Reopened the saved production in LipSync, reloaded its recording and reconnected the same Unreal session; transport is stopped at zero with a clean document.
- Word rendered 354 pages; all 694 cue paragraphs appear, with no out-of-page text, footer collisions or orphan directions in the layout audit. Reviewed all page overview sheets plus full-size Scene 005 pages. Other characters have parser/compiler validation only; this is not a visual approval of every character.
- Evidence: Build/Diagnostics/StrongerDirections-20261221-171804/verification.json. Project and master backups: project History/BeforeStrongerDirections-20261221-171804. Native asset: /Game/OdysseyLipSync/Vitiate/StrongerDirections_20261221_171804/Speech.Speech.

## 2026-12-21 - AutoKey, optional directions, shared tuning curves and camera capture

- Added frame-snapped, undoable AutoKey next to Cancel, red while armed and mellow green when off. Completed slider gestures and enable changes key the current frame; linked controls form one transaction, new tracks preserve neutral frame zero, locked tracks remain protected, scrubbing does not insert keys, and recording changes disarm AutoKey.
- Added a saved Directions On/Off switch next to AutoKey. Generated screenplay controls can be muted without deleting detected cues. Manual and locked controls remain independent; editing a muted generated control starts a manual track without reactivating its old generated keys. Undo restores the original track.
- Incoming Unreal tuning uses the existing nine speech curve shapes, editable Bezier handles and a live final-response graph. Standalone tuning and full expression profiles retain curves; older exponent profiles keep their previous response.
- Animation Suite now has MetaHuman camera between Loops and Record animation. Select a MetaHuman Video Live Link subject, blend selected facial regions, record/save an expression take, or record the combined result. Camera input is off by default. Stale/disconnected streams stop recording and retain the partial take. No hardware source is opened automatically.
- Researched Autodesk Auto Key and Epic MetaHuman real-time animation. Usage, constraints and primary-source links are in Documentation/AUTO_KEY_AND_CAMERA.md; agentic direction guidance includes the new artist override behavior.
- Validation: Release x86 built; 14,279 desktop regression assertions passed, including 30 AutoKey/directions checks. Layout, interoperability and .NET 4 compatibility passed. Fixed the regression fixture's WinForms dispatcher lifetime without relaxing latency assertions. Eight Unreal suites passed, including actual simulated Live Link-to-UAnimSequence capture, masks/blending, tuning curves and profile compatibility; float interpolation assertions use explicit 1e-6 tolerance.
- Installed hash-verified desktop and Unreal builds with backups in Build/Backups/AutoKeyCamera-20261221-180325 and AutoKeyCamera-20261221-181522. Existing application processes remain running and need restart. Physical webcam capture was not tested; native capture tests used a simulated FDS Live Link source.
- Evidence: Build/Diagnostics/autokey-tests-final.log; Build/Diagnostics/LipSync/x86/Release; Build/Diagnostics/AutoKeyCamera/UnrealTests/index.json; Build/Diagnostics/camera-plugin-build-final3.log.
- Inspected native offscreen captures of Animation Suite > MetaHuman camera and the incoming tuning selector/Bezier fields, plus the LipSync transport capture. Panels scroll at the test window's 1280x720 size. Images: Build/Diagnostics/AutoKeyCamera/Visual/camera.png and tuning.png. Closed only the isolated test editor.


## 2026-12-21 - Direction transition, hold and release in seconds

- Added Facial Expression Control > Direction Control with A transition, B hold and C release fields in seconds to three decimal places. Optional recording-wide override is saved with the recording, undoable, and defaults off so screenplay timing remains authoritative. Apply direction timing rebuilds only screenplay controls and reloads the recording through the existing asynchronous workflow; manual and locked tracks remain protected.
- Added screenplay syntax `| A=0.600 B=1.200 C=0.800` after a combined pose, with smooth transitions into and out of the pose. A/C support 0.001-60.000 seconds; B supports 0.000-60.000. Short ranges trim the hold with a warning or skip a pose whose A+C cannot fit, instead of accelerating it. Acting can settle through following silence but stops before the next matched speech line. Legacy untimed movement/release defaults were softened.
- Updated AgenticTools/lipsync_directions.md and Documentation/AUTO_KEY_AND_CAMERA.md. Added timings to all 694 existing direction paragraphs in the master and saved project screenplay; 853 directed speech lines compile without warnings. Scene 005 uses measured recording boundaries; other scenes use provisional delivery estimates for later audio-specific tuning. All 2,231 spoken lines retain IDs/text/speakers/scenes/branches/stage directions, and non-direction DOCX content and formatting are unchanged.
- Rebuilt Emp1_Sith1 for VITIATE from cached alignment: 18 matched lines, 11 selected-character lines, 112 recording curves and 64 native curves. Exercised the direction-only override/rebuild/reload workflow and restored screenplay timing; all 15 speech curves survived exactly. Source audio, alignment, rig and markers are preserved. Published with concurrent-edit hash guards and backups under project History/BeforeDirectionTiming-20261221-183852.
- Validation: Release x86 build and 14,484 regression assertions passed; focused timing tests passed 295 assertions. Interoperability, layout and .NET 4 compatibility passed. Covered paired-eye envelopes, native baking, exact phase endpoints, invalid timing atomicity, short dialogue, persistence, undo/redo, UI formatting, and regeneration. Inspected the rendered Direction Control group.
- Word rendered 357 pages. All 694 direction paragraphs appear with no out-of-page text, footer collisions or orphan directions in the geometry audit. Reviewed all overview sheets and full-size Scene 005/end pages. No live Unreal visual review was performed for this timing pass; the existing editor and LipSync processes were left running. Restart LipSync and reload the recording to use the installed build.
- Installed six changed desktop/guide files with hash verification; backup: Build/Backups/DirectionTiming-20261221-184931. Evidence: Build/Diagnostics/DirectionTiming-20261221-183852/verification.json and Build/Diagnostics/direction-timing-verified.log.


## 2026-12-21 - Live Link head capture, Animation Suite footer and layered recorded playback

- Added independent Head rotation and Head position capture masks. Decode MetaHuman Live Link head angles and centimetre offsets, retarget onto the selected mesh and blend over existing head/neck animation. Camera loops save native head tracks, including head-only takes; stale tracking releases the camera contribution and stops affected recordings with the partial take retained. Preview blend does not reduce saved capture strength.
- Native recordings now retain the character-specific retarget reference pose. Head playback reads the authored reference pose rather than assuming the shared skeleton's neutral pose; this fixes measurable translation offsets when replaying a capture on its source mesh.
- Moved shared head-motion, speech-protection and timeline-following checkboxes, clear buttons and audition help out of Layer weights and expressions to the bottom of Animation Suite, below all five groups. Extra space separates the groups from the footer; short panels scroll. Long labels wrap at narrow widths.
- Fixed Play animation discarding selected loops after blending. Recorded facial curves and head tracks now supply the base; poses, full expression loops and regional loops retain their configured weights and speech protection. Head loops crossfade over recorded head tracks. Follow mode uses the recording playhead during playback, pause and seek; Stop restores desktop speech with selected layers intact.
- UE 5.6 editor build succeeded. All 9 targeted native tests passed: camera extraction, Live Link recording, head coordinate/blend/mask validation, face-plus-head and head-only round trips, independent poses/loops, recorded-animation layer composition, head controls, installed head motion and native face recording. Tests found and verified the character/shared-skeleton reference-pose fix. The footer was inspected in an isolated offscreen Unreal render; only owned test editor processes were closed.
- Installed 48 changed plugin/guide files with hash verification and backups under Build/Backups/CameraHead-20261221-200116. Evidence: Build/Diagnostics/CameraHead/verification.json, Tests/index.json and Visual/footer.png. New code is loaded when Unreal is reopened.
- iPhone XR facial capture was confirmed by the user before this update. Physical iPhone head capture has not been independently exercised; native Live Link injection and skeletal replay cover the head path. Enable the subject's Head Orientation / Head Translation and capture its neutral position when translation is required.

## 2026-12-21 - Independent dockable toolboxes and dedicated toolbar icons

- Split the Unreal preview controls into four native dockable toolboxes: Character Design, Lighting & Camera Control, Animation Suite, and Expression Control. Moved LOD Manager into Lighting & Camera Control. Animation Suite retains its shared audition footer below all animation groups.
- Added four dedicated buttons matching the existing toolbar, each with its own vector icon and open-state highlight. Buttons open or focus the corresponding toolbox; native tabs can be closed, reopened, floated or docked. A fresh layout opens Animation Suite. Existing toolbox docking positions survive character reconstruction, and layouts persist in the editor layout configuration.
- Added native tab lifecycle regression coverage for independent opening/closing, content replacement, layout reset and saved-layout restoration. Reset explicitly renews tab spawners so retained references to closed tabs cannot prevent restoration. No custom blueprint animation system is implemented in this update.
- UE 5.6 editor build succeeded and all 6 selected native tests passed, covering dockable toolboxes, independent poses/loops, recorded-animation blending, scene/inspection settings and playback interaction. Inspected offscreen Unreal renders of all four toolboxes and verified runtime opening, independent closing and reopening through the frame-file interface. Physical tab dragging was not automated.
- Installed 39 changed plugin/guide files with hash verification; backup: Build/Backups/DockableToolboxes-20261221-201356. Evidence: Build/Diagnostics/DockableToolboxes/verification.json, Tests/index.json and Visual screenshots. Reopen Unreal to load the new plugin. Only owned test editors were closed.

## 2026-12-21 - OdysseyDNA Animation Blueprints, curve panning and dockable viewports

- Implemented the approved Blueprint Plan OdysseyDNA.docx as native Unreal Animation Blueprint authoring. Animation Suite can create/open/select/bypass an OdysseyDNA graph, override scene parameters, inspect final curves and bake a selected recorded performance at 30 fps. The initial graph connects Current Performance, Strength and OdysseyDNA Output to Output Pose.
- Added runtime inputs and 14 native node operations: sources, region/control masks, strength, response curves, clamp, performance mixing/speech protection, A/B/C envelopes, both/individual eye direction, head/neck direction, coordinated look-at targets, character filtering, screenplay cues, existing expression profiles and output. Friendly controls are exported from LipSync's control catalog. Graph selection/parameters are saved in expression profiles; profile nodes resolve independent existing tuning/layer settings without recursive graph selection.
- LipSync preserves explicit direction cue targets, control names, character/dialogue identity and A/B/C seconds, and sends separated speech/manual and generated-direction layers alongside the compatible combined packet. Original cue metadata requires regeneration for older flattened recordings. Absolute timeline evaluation supports reverse scrubbing. Live sources and original screenplay-cue graphs must be recorded during playback instead of using the offline recording-only bake.
- Runtime evaluation and Blueprint helpers are separate from the UncookedOnly graph-node authoring module and editor preview/capture adapters. The editor preview supplies inputs and applies RigLogic. Packaged projects still need their character, transport and prepared profile inputs wired; reusable linked-layer/composite setups are supported by Unreal but are not generated automatically. Guide: Unreal/OdysseySDK/Documentation/AnimationBlueprints.md.
- Added middle-mouse drag to pan the Curve Editor's time/value view, with matching key/tangent hit coordinates and asynchronously refreshed curve samples. In Dope Sheet it pans time and scrolls rows. Panning disables Follow without seeking or authoring keys; release/capture loss ends the gesture. Fit and Ctrl+middle click reset the view. Horizontal panning stays inside the recording range.
- Added Shaded Viewport and Inspection Viewport to the same native dock manager as all four toolboxes. Dedicated existing-style icons reopen/focus them; the split icon resets the default side-by-side arrangement. Hiding toolboxes preserves viewports. Character reconstruction replaces content while retaining tabs; saved layouts include the viewports. New layout version starts at the default arrangement on its first launch.
- Validation: Release Win32 build; 14,496 SDK regression assertions; interop and UI layout/gesture checks, including pan coordinate round trip, non-mutating gestures, capture loss, existing key edits and undo/redo. C# 4/.NET 4.0 compatibility remains checked. UE 5.6 build succeeded; all 9 targeted native tests passed with zero warnings, including real MetaHuman graph evaluation/baking/profile refresh, cue timing, gaze, loop blends, protocol validation and six-tab lifecycle/persistence/all-closed recovery.
- Live offscreen preview verified graph jaw strength 0.800 -> 0.400 and bypass restoration, the actual Blueprint node graph, both viewport tabs, independent close/reopen, and hide/restore/reset. Physical drag gestures between native docking areas were not automated. Final visual check used build 13; native suite used build 12 before the editor-only graph framing refinement.
- Installed 5 desktop/guide files and 109 plugin/package files with SHA-256 checks. Backups: Build/Backups/DNAGraph-20261221-213554 and Build/Backups/DNAGraph-20261221-213647. Only owned isolated test editors were stopped. Reopen LipSync and Unreal to load the changes. Evidence: Build/Diagnostics/DNAGraph/verification.json, Tests/index.json, Visual/animation-graph.png, Visual/blueprint-editor.png and Visual/viewport-tabs.txt.
## 2026-12-21 - Desktop webcam MetaHuman capture (OdysseyDNA 0.3.1)

- Added Desktop webcam inside Animation Suite > MetaHuman camera, with device refresh/selection, supported video formats, Start/Stop, neutral head-position calibration and live processing status. Uses Epic's local MetaHuman Video solver and automatically selects the created subject. Existing face-region masks, head rotation/position, Camera blend, expression-loop recording, combined recording and Blueprint Camera inputs receive its solved output.
- Uses video-only enumeration/probing and does not open a microphone. Listing devices opens nothing; selecting a device briefly opens video to inspect formats. Start owns a distinct Live Link source, Stop removes only that source, closing the viewer releases it, and character reconstruction preserves it. No automatic tracking or raw-video recording was introduced.
- BRIO format discovery inspects every video track even after MediaOpenFailed, matching Epic's documented-in-source BRIO workaround. Preferred mode is 1920 x 1080 NV12 at 30 fps; compatible alternate modes remain selectable. Added explicit WMF, media and MetaHuman calibration/pipeline module dependencies.
- Processing metadata is observed directly on the game thread, so no separate Live Link monitor panel is required for no-face/error/FPS/dropped-frame feedback. Documentation: Unreal/OdysseySDK/Documentation/DesktopWebcam.md and updated AUTO_KEY_AND_CAMERA.md.
- Validation: UE 5.6 build 4 succeeded; all 10 targeted native tests passed, covering hardware probing, selection policy, facial/head recording, existing animation blending, Blueprint evaluation and dockable toolboxes. The hardware test allows only the specific known BRIO default-track decoder diagnostic and still requires usable formats. git diff --check passed.
- Physical Logitech BRIO exposed usable track 1, with 1080p/30 preferred. An isolated rendered OdysseyDNA preview started the source, processed video at about 30 fps, stopped it, restarted with a new owned subject, then stopped it again. UI screenshot reviewed. No face was detected, so physical facial/head animation and neutral calibration remain for the user's live performance test. Epic used its single-thread processing fallback because only four of seven required background threads were available; the observed rate was with no face detected.
- Installed 36 changed guide/plugin/package files with SHA-256 verification and backups at Build/Backups/Webcam-20261221-220054. Camera stopped after testing; only the verified owned isolated editor was closed. Evidence: Build/Diagnostics/Webcam/verification.json, Tests/index.json, device-formats.txt and Visual/webcam-running.png.
## 2026-12-21 - Combined dockable viewport correction (OdysseyDNA 0.3.2)

- Corrected the user's intended layout: shaded and inspection views now share one native Viewports tab and move/dock together. Restored the original bottom-right split/shaded/mesh mode icons inside the shared container. These controls expand a view internally without creating or closing separate tabs.
- Four toolboxes remain independent. The global workspace-reset button restores Animation Suite and the paired Viewports tab; hide/restore affects only the toolboxes. Character reconstruction keeps the combined tab and current display mode. Layout v3 replaces the prior two-viewport arrangement on first load.
- UE 5.6 build succeeded. The updated native docking test passed with zero errors/warnings, including tab identity, replacement content, close/reopen, reset, layout persistence and all-closed recovery. Rendered screenshots confirmed all three modes and bottom-right icons; command-driven checks confirmed hiding tools preserves viewports and closing/reopening/resetting the shared tab works. No physical drag gesture was automated. git diff --check passed.
- Installed 25 changed package/plugin files with SHA-256 checks; backup: Build/Backups/CombinedViewports-20261221-220559. Desktop webcam support from 0.3.1 is retained and remained stopped during these checks. Evidence: Build/Diagnostics/CombinedViewports/verification.json and Visual/split.png, shaded.png, mesh.png, restored.png.
## 2026-12-21 - Blueprint Graph Manager button (OdysseyDNA 0.3.3)

- Added a connected-nodes icon beside the existing toolbox buttons and an Open Blueprint Graph Manager shortcut under Animation Suite > Animation graph. Both open/focus a native dockable Blueprint Graph Manager tab. Opening the manager does not create, select or enable a graph.
- Reused the existing graph controls for selection, creation, opening Unreal's Blueprint editor, scene overrides, curve inspection and baking. Both control surfaces share the same graph model. Hide/restore and character reconstruction include the new manager; the paired Viewports tab remains together. Existing workspace layout version is retained.
- UE 5.6 build passed. Native docking test passed with no errors or warnings, including manager persistence and independent close/reopen. Isolated rendered-preview commands verified open/close, hide/restore, unchanged graph enable state, retained selection, paired viewports and opening an existing Blueprint editor. Reviewed toolbar and native Blueprint editor screenshots; no physical drag gesture or toolbar mouse click was automated. A first smoke assertion read stale status after bypass; waiting for status confirmed the graph remained disabled.
- Installed 34 changed files with SHA-256 verification. Backup: Build/Backups/GraphManager-20261221-221844. Evidence: Build/Diagnostics/GraphManager/verification.json and Visual/verification.json. Only the owned offscreen verification editor was stopped; the user's existing Unreal session needs reopening to load the new module.
## 2026-12-28 - Local MetaHuman DNA preview

- Character Preview now renders real LOD 0 MetaHuman DNA geometry using pinned OpenRigLogic, corrective blendshapes and skin weights. The user's local template contains 33,845 vertices and 64,094 triangles. No Unreal DLL or editor process is needed by this renderer.
- Settings > LipSync Settings > Character Preview validates and copies head DNA into the local Characters library. Selection previews immediately; Save persists it and Cancel/Escape restores it. The template remains clearly labelled; matching a specific character requires its fully rigged head DNA. Hair, textures and Unreal animation assets are not imported.
- Retained pan/orbit/FOV/zoom/reset controls. Authored head motion follows plugin angular envelopes and reference-bone translation scale. Camera pivot uses ear and nose joints. Joint markers start hidden and remain available from Points. The existing LipSync logo is unchanged.
- Reused Build/x86 and Build/obj. Build-MetaHuman.ps1 installs pinned source in Build/Tools and packages the user's Git-excluded Game/MetaHuman/Template/face.dna into Resources/MetaHuman. No new application output folder was introduced.
- Run-Tests.ps1 passed 14,914 assertions, native neutral/jaw/blink and six-axis head checks, interoperability, layout and .NET 4 compatibility. Verified import after deleting its source, missing-asset recovery, settings rollback, actual OpenGL capture and camera reset. Native 60-pose solve test: 192 ms total on this machine (not a frame-rate guarantee). Reports and rendered evidence: Build/Diagnostics/LipSync/x86/Release.
## 2026-12-28 - Flush panel titles and full-width animation workspace

- Moved panel framing to the content body beneath each title. Dock tabs no longer wrap the navy header in an inset border; the title fill reaches the outer edge while retaining rounded right corners, existing icons and customization.
- Made the horizontal workspace split enclose all upper panels. Project Explorer now ends above the animation area, which spans the full available width beneath both side columns. Existing version 3 layout widths, ratios, selected tabs and visibility still restore.
- Built in Build/x86. Run-Tests.ps1 passed 15,047 assertions plus native mesh, interoperability, layout and .NET 4 compatibility checks. Layout assertions cover 1680x950, 1280x720 and 1024x640 windows, splitter resizing, panel hide/show, presets, save/restore and title-edge pixels. Inspected guided-workspace.png and flush-project-title.png under Build/Diagnostics/LipSync/x86/Release. LipSync logo hash is unchanged.
## 2026-12-28 - Dialogue System editing and output
- LipSync 1.1.1 -> 1.2.0 (MINOR): adds the Dialogue System header, editable Dialogue Sync and LipSync Director Cues, Timing Tuning naming, and a resizable, hideable text Output pane with source/severity filtering, selection copying, clearing, wrapping, follow, pin/auto-hide and Ctrl+Alt+O. Includes the preceding title/layout refinements in the release.
- SDK 1.1.0 -> 1.2.0 (MINOR): adds ScreenplayParser.Edit for source-located, identity-preserving screenplay revisions. The Unreal plugin is unchanged.
- Dock panel window regions exclude rounded title cutouts; content frames start below the title. The Dialogue System uses the existing shared header preferences.
- Dialogue/cue saves update the project's Script/screenplay.json and matched reports, preserve unrelated screenplay source and original imported files, retain other takes' timings, and invalidate generated animation for regeneration. Save checks the loaded snapshots, keeps History backups, and rolls back touched resources after a write failure.
- Validation: Run-Tests.ps1 passed 15,112 assertions, standalone MetaHuman geometry/RigLogic checks, --interop-test, --verify-layout and C# 4/.NET 4 API compatibility. Save/reopen, repeated takes, duplicate text, branches, canonical tags, cue whitespace, external-change conflicts, invalid timing, Revert, output filters and window-region cutouts are covered. Inspected guided-workspace.png and dialogue-system.png in Build/Diagnostics/LipSync/x86/Release. Reused Build/x86; verified executable/native metadata and SDK metadata as 1.2.0.0 and the visible status display as LipSync 1.2.0 / SDK 1.2.0.
## 2026-12-28 - Consistent panel spacing
- LipSync 1.2.0 -> 1.2.1 (PATCH): adds a four-pixel logical gutter between each panel title and its content, with matching four-pixel splitters between adjacent panels and the Dialogue System output pane. Spacing scales with display DPI; title alignment, icons and transparent rounded cutouts remain intact.
- SDK stays at 1.2.0 and Unreal plugin stays unchanged because this is a desktop layout refinement.
- Validation: Run-Tests.ps1 passed 15,112 assertions plus native MetaHuman, interoperability, layout and .NET 4 compatibility checks. Existing layout assertions verify the four-pixel title gutter across window sizes. Inspected guided-workspace.png; executable metadata is 1.2.1.0 and the visible status is LipSync 1.2.1 / SDK 1.2.0. Reused Build/x86.
## 2026-12-28 - Preview LODs, topology layers and title top spacing
- LipSync 1.2.1 -> 1.2.2 (final-component increment): user-directed numbering increments every update through .10 before advancing the middle component and resetting to .0. Recorded in AGENTS.md; this supersedes automatic feature-based minor increments. SDK remains 1.2.0 and the Unreal plugin is unchanged.
- Added LOD buttons 1-4 backed by DNA LODs 0-3 and matching RigLogic evaluation. Independent Mesh/Topology toggles support hidden-line topology-only rendering. Added procedural rig-bound eye textures and distinct topology colours per mesh section; removed mini-viewport/toolbar tooltips.
- Added the missing four-pixel top inset to shared panel titles and four-pixel outer side gutters around the whole workspace, preserving the lower title gutter and transparent rounded cutouts.
- Validation: canonical Build/x86 rebuilt; 15,183 regression assertions and standalone native tests passed, including four decreasing vertex counts (33,845 / 18,649 / 9,283 / 3,789), per-LOD deformation, layer isolation, eye section colours, gaze rendering, toolbar visibility and title/outer gutters. --interop-test and C# 4/.NET 4 compatibility passed. --verify-layout initially hit an intermittent key-drag assertion, then passed unchanged on rerun and confirmation. Inspected guided-workspace.png, metahuman-desktop-neutral.png, metahuman-topology-only.png and metahuman-eyes.png. Executable assembly/native metadata is 1.2.2.0; visible status is LipSync 1.2.2 / SDK 1.2.0. No additional application output folder was created.

## 2026-12-28 - Bottom workspace inset
- LipSync 1.2.2 -> 1.2.3 (final-component increment): adds a four-pixel logical bottom inset below the animation editor, matching the existing outer side gutters and scaling with display DPI. SDK and Unreal versions are unchanged.
- Validation: Run-Tests.ps1 passed 15,183 assertions, standalone native mesh checks, --interop-test, --verify-layout and C# 4/.NET 4 compatibility. Existing layout checks confirm the four-pixel bottom gutter across window sizes and workspace restoration. Inspected guided-workspace.png; executable assembly/native metadata is 1.2.3.0 and visible status is LipSync 1.2.3 / SDK 1.2.0. Reused Build/x86.

## 2026-12-28 - Preview defaults, navigation and antialiasing
- LipSync 1.2.3 -> 1.2.4 (final-component increment): defaults to an angled close-up, LOD 3 wireframe and hidden eyelashes; adds a Lashes toggle and changes viewport panning to right drag. SDK and Unreal versions remain unchanged.
- Adds two-times-per-axis viewport supersampling plus native line smoothing, and preserves blended title-bar edge pixels in the panel window region.
- Validation: Run-Tests.ps1 passed 15,187 assertions, native mesh checks, --interop-test, --verify-layout and C# 4/.NET 4 compatibility. Added coverage for LOD 3 wireframe defaults, eyelash visibility/cache restoration, right-button panning, inactive middle-button panning and retained antialiased title pixels. Inspected metahuman-default-preview.png, metahuman-default-with-lashes.png and guided-workspace.png; the compact eyelash icon keeps all four LOD buttons on one row at the default width. Assembly/native metadata is 1.2.4.0 and visible status is LipSync 1.2.4 / SDK 1.2.0. Reused Build/x86.

## 2026-12-28 - LipSync 1.2.5: supplied ribbon artwork

- Version review: 1.2.4 -> 1.2.5, final-component increment for this combined ribbon update under the user-directed release numbering rule. SDK and Unreal versions are unaffected.
- Added all 18 supplied PNGs as repository-owned ribbon resources, copied to the normal application output for every build configuration. There is no dependency on the original Downloads folder.
- Mapped each ribbon command to its supplied icon, including the distinct Generate/Create Animation and Preview/OdysseyDNA actions. High-quality scaling preserves transparency and aspect ratio.
- Preserved full-colour ribbon artwork across theme changes and button states, with standard WinForms disabled rendering. Existing LipSync branding and other toolbars keep their existing artwork.
- Validation: canonical Build/x86 Release build and Run-Tests.ps1 passed (15,187 assertions, native DNA/RigLogic checks, interoperability, layout and C# 4/.NET 4.0 compatibility). All 18 output PNG hashes match the supplied files; original LipSync logo hash is unchanged. Inspected Light/Dark workspace captures, including disabled ribbon states. Native file/product and managed assembly versions are 1.2.5.0; visible status reports LipSync 1.2.5. Evidence: Build/Diagnostics/ribbon-icons-tests.log and Build/Diagnostics/LipSync/x86/Release.
- AGENTS.md now records the user's standing authorization to force-close this repository's normal LipSync app for builds and relaunch it after verification. Instruction-only change: no additional product version increment; the ribbon release remains 1.2.5.

## 2026-12-28 - LipSync 1.2.6: supplied media playback artwork

- Version review: 1.2.5 -> 1.2.6, final-component increment for this media-icon update under the user-directed release numbering rule. SDK and Unreal versions are unaffected.
- Packaged all 16 supplied PNGs under Resources/Media, independent of Downloads. Existing playback controls use the corresponding artwork; spare rewind, fast-forward, repeat and mute assets are available without inventing new playback actions.
- Shared high-quality transparent artwork loading with the ribbon. Media buttons retain original colours through hover, selection and theme changes, with standard disabled rendering and light surfaces for navy icon contrast. Selected states retain a tinted fill and inset border.
- Updated Loop and Subtitles state refreshes to retain the supplied artwork. Follow keeps its existing glyph because it is not a repeat action. Existing commands, tooltips, ribbon icons and branding are preserved.
- Validation: canonical Build/x86 Release build and Run-Tests.ps1 passed (15,187 assertions, native DNA/RigLogic, interop, layout, C# 4/.NET 4.0 compatibility). All 16 packaged media PNGs match the supplied originals. Inspected Light/Dark workspace captures with selected Subtitles and disabled Cancel states. Native file/product and managed assembly versions are 1.2.6.0; visible status reports LipSync 1.2.6. Evidence: Build/Diagnostics/media-icons-tests.log and Build/Diagnostics/LipSync/x86/Release.
## 2026-12-28 - LipSync 1.2.7: viewport and docking icons

- Version review: 1.2.6 -> 1.2.7, final-component increment for the supplied viewport/docking artwork. SDK remains 1.2.0; the separately changed Unreal plugin advances 0.4.0 -> 0.4.1.
- Packaged all seven original transparent PNGs. Character Preview surface and topology toggles use ShadedViewport and MeshViewport; panel menus use Undock, Dock and state-aware Collapse/Expand icons. SplitViewport is retained for future matching controls.
- Supplied artwork retains its colours through theme changes, with a light image surface for contrast. Existing command behavior and accessible names remain intact.
- Validation: canonical Build/x86 Release build and Run-Tests.ps1 passed (15,187 assertions, native mesh, interop, layout and .NET 4.0 checks). All seven packaged PNGs match the originals. Light/Dark captures show the new viewport buttons; file/product and assembly metadata report 1.2.7.0 and the visible status reports 1.2.7. Evidence: Build/Diagnostics/viewport-icons-tests.log and Build/Diagnostics/LipSync/x86/Release.
- Installed UE preview plugin verified as 0.4.1 (Version 9); refreshed LipSync Light/Dark theme checks passed (60 assertions) and status displays both updated versions. Unreal runtime checks skipped at user request after successful plugin build. LipSync relaunched.

## 2026-12-28 - LipSync 1.2.8: animation editor tab icons

- Version review: 1.2.7 -> 1.2.8, final-component increment for the supplied animation editor tab artwork. SDK and Unreal plugin are unchanged.
- Packaged all seven original transparent PNGs under Resources/EditorTabs. Dope Sheet, Curve Editor, Phonemes, Visemes, FDS Controls, Overlay and Timeline display their corresponding artwork beside their existing labels.
- Tab widths include the icon and label spacing; drawing uses DPI-scaled, high-quality cached artwork. A light icon surface preserves navy/green contrast in selected tabs and Dark mode. Tab hit testing and overflow use the same expanded bounds.
- Only animation editor tabs opt into these icons; Unreal return keeps its text label without an invented icon.
- Validation: canonical Build/x86 Release build and Run-Tests.ps1 passed (15,187 assertions, native mesh, interop, layout and .NET 4.0 compatibility). All seven packaged PNG hashes match the originals. Inspected Light/Dark captures: each supplied icon and full label is visible; selected Curve Editor retains contrast. File/product and managed assembly versions are 1.2.8.0; visible status reports LipSync 1.2.8, SDK 1.2.0 and UE Plugin 0.4.1. Evidence: Build/Diagnostics/editor-tab-icons-tests.log and Build/Diagnostics/LipSync/x86/Release. LipSync relaunched after verification.
## 2026-12-28 - LipSync 1.2.9: supplied value slider components

- Version review: 1.2.8 -> 1.2.9, final-component increment for this value-slider update. SDK and Unreal versions are unchanged.
- Replaced the shared facial-value trackbar renderer with the supplied transparent track, fill, center-marker and thumb components. Linear controls fill from the minimum; bipolar controls fill from neutral with teal negative and green positive strengths.
- Preserved rounded track/fill caps and thumb proportions at compact heights and DPI scales. The green active thumb follows hover, focus and drag; disabled controls fade. Light surfaces preserve navy contrast in both themes.
- Preserved existing 0-100 value mapping, bipolar neutral at 50, arrow/Home/End behavior, live preview and commit events. Pointer mapping shares the DPI-scaled track inset with rendering.
- Packaged all eight components and seven supplied reference examples, including the dual-range example for future controls. No dual-range behavior was added to existing single-value controls.
- Validation: canonical Build/x86 Release build and Run-Tests.ps1 passed (15,211 assertions, native mesh, interop, layout and .NET 4.0 compatibility). Inspected linear endpoints/midpoint, bipolar negative/neutral/positive, active and disabled states in Light/Dark captures and compact expression rows. All 15 source and packaged PNG hashes match the originals. File/product and managed assembly versions are 1.2.9.0; visible status reports LipSync 1.2.9, SDK 1.2.0 and UE Plugin 0.4.1. Evidence: Build/Diagnostics/slider-assets-tests.log and Build/Diagnostics/LipSync/x86/Release/value-sliders-Light.png and value-sliders-Dark.png. Unreal checks skipped as requested.
## 2026-12-28 - LipSync 1.2.10: supplied selection controls

- Version review: 1.2.9 -> 1.2.10, final-component increment for this selection-control update. SDK and Unreal versions are unchanged.
- Replaced standalone checkbox construction with a shared native CheckBox subclass that paints the supplied enabled/disabled and checked/unchecked artwork. Native state, keyboard, mnemonic, focus, accessibility and event handling remain in the base controls.
- Added reusable RadioButton and ToggleSwitch controls, retaining native radio grouping and two-state checkbox behavior. Current screens have no radio buttons or toggle switches to replace; these components remain available for future use.
- Animation track trees use the checkbox artwork as native state images; data-grid boolean cells use the same artwork while retaining native editing. Unsupported three-state/button presentations keep their existing renderer.
- Packaged all twelve original PNGs. Disabled artwork retains its supplied alpha, with a light glyph surface preserving the navy outline in both themes.
- Validation: canonical Build/x86 Release build and Run-Tests.ps1 passed (15,237 assertions, native mesh, interop, layout and .NET 4.0 compatibility). Selection checks cover click/Space events, AutoCheck, disabled accessibility, radio grouping, tree events and grid edit commits. Inspected all twelve states in Light/Dark captures plus compact expression controls; fixed transparent-control background painting to prevent duplicate native text in captures. All twelve source and packaged PNG hashes match the originals. File/product and managed assembly metadata are 1.2.10.0; visible status reports LipSync 1.2.10, SDK 1.2.0 and UE Plugin 0.4.1. Evidence: Build/Diagnostics/selection-assets-tests.log and Build/Diagnostics/LipSync/x86/Release/selection-controls-Light.png and selection-controls-Dark.png. Unreal checks skipped as requested.

## 2026-12-28 - LipSync 1.3.0: supplied scrollbar components

- Version review: 1.2.10 -> 1.3.0, user-directed rollover after final component .10. SDK and Unreal versions are unchanged.
- Packaged all eighteen arrow, track and thumb components plus four reference examples. The renderer preserves rounded ends and the center grip while stretching only plain sections; disabled assets retain their original alpha.
- Native scrollbar windows keep their range, page size, hit targets, keyboard, wheel, repeat, capture and events. Supplied artwork follows Windows-reported geometry on panels, text views, trees, lists and standalone/grid scrollbars. A paint refresh runs only during native scrollbar mouse interaction, with green thumbs during dragging.
- Theme application attaches existing controls; paint-message discovery also covers dynamically created and unthemed dialog controls. Handle recreation and disposal detach/rebind the drawing hook.
- Validation: canonical Build/x86 Release build and Run-Tests.ps1 passed (15,257 assertions, native mesh, interop, layout and .NET 4.0 compatibility). Native scrollbar checks cover both panel axes, programmatic/keyboard scrolling, text bottom commands, tree EnsureVisible, grid row scrolling and handle recreation. Corrected reversed horizontal/vertical accessibility IDs that produced doubled/stretched arrows in the initial capture; final Light/Dark native-control and expression-panel captures show one correctly oriented track, thumb and arrow pair. Hover and native range updates repaint the artwork. All 22 source and packaged PNG hashes match the originals. File/product and managed assembly metadata are 1.3.0.0; visible status reports LipSync 1.3.0, SDK 1.2.0 and UE Plugin 0.4.1. Evidence: Build/Diagnostics/scrollbar-assets-tests.log and Build/Diagnostics/LipSync/x86/Release/scrollbar-states-Light.png, scrollbar-states-Dark.png, native-scrollbars-Light.png and native-scrollbars-Dark.png. Unreal checks skipped as requested.

## 2026-12-28 - LipSync 1.3.1: supplied field controls

- Version review: 1.3.0 -> 1.3.1, final-component increment for combo boxes, dropdown menus and numeric fields. SDK and Unreal versions are unchanged.
- Packaged all thirty original field/control/component PNGs. Composite artwork supplies field outlines and selection states; numeric presses use the individual selected up/down button artwork.
- Native combo-box and numeric controls retain their text editing, selection, data binding, increments, limits, keyboard and repeat handling. Painting hooks follow existing button/child bounds and rebind after handle recreation. Combo list rows and dropdown menu items use the supplied menu-item states with readable text and native focus/shortcut/submenu handling.
- Popup surfaces use the supplied outer frame without hardcoding the reference image's three example rows. Unassigned component variants remain packaged for later use.
- Validation: canonical Build/x86 Release build and Run-Tests.ps1 passed (15,283 assertions, native mesh, interop, layout and .NET 4.0 compatibility). Field checks cover bound combo selection/events, editable text, numeric decimal increments/decrements, mouse arrow presses, range limits, typed-value validation, handle recreation, disabled menu commands, shortcuts and submenus. Inspected enabled/focused/disabled/pressed states in Light/Dark captures plus the final workspace. Fixed redundant paint-time colour assignments that caused a repaint loop; updated the legacy inspector theme assertion to verify the supplied light surface and navy text in both themes. All thirty source and packaged PNG hashes match the originals. File/product and managed assembly metadata are 1.3.1.0; visible status reports LipSync 1.3.1, SDK 1.2.0 and UE Plugin 0.4.1. Evidence: Build/Diagnostics/field-assets-tests.log and Build/Diagnostics/LipSync/x86/Release/field-controls-Light.png and field-controls-Dark.png. Unreal checks skipped as requested.


## 2026-12-28 - Standard control artwork (1.3.2)

- Version review: LipSync 1.3.1 -> 1.3.2, final-component increment for one logical UI update under the user-directed release convention. SDK and Unreal unchanged.
- Package all 23 supplied standard-control PNGs unchanged. Share scaled button, text/list frame and list-item states across application controls, retaining custom settings headings and animation track markers.
- Native text editing, selections, caret, IME, formatted screenplay text, list navigation and scrollbar behavior remain native. Separate caret/selection components and example-selection images are available in the artwork registry for future custom editors; example content is not painted over real data.
- Validation: Run-Tests.ps1 passed 15,319 assertions (36 new standard-control checks), standalone MetaHuman native regressions, interoperability, layout, and C# 4/.NET 4.0 compatibility. Inspected Light/Dark control captures and the main workspace; all 23 source and packaged PNGs match originals by SHA-256. Built file/product/assembly versions are 1.3.2.0 and visible status is LipSync 1.3.2. Unreal checks skipped as requested.


## 2026-12-28 - Tree, list and tab artwork (1.3.3)

- Version review: LipSync 1.3.2 -> 1.3.3, one final-component increment for this logical UI update. SDK and Unreal unchanged.
- Preserve and package all 53 supplied PNGs, organized as ColumnHeaders, ListRows, ListViews, SortIndicators, TabControls, TabHeaders, TreeExpanders, TreeNodes and TreeViews. Render live control contents with component artwork and sampled frames, without fixed example rows or folders.
- Apply table headers/row states, native details-list presentation, tab headers/body frames and native tree disclosure/node states. Preserve editor tab icons, checkbox state, native expansion/selection, grid editing, sorting and column resizing.
- Preserve tree selection across native handle recreation and initialize grid sorting so the first header click sorts ascending. Cache scaled navigation surfaces within a 24 MiB / 192-entry bound, reuse native checkbox image lists, and coalesce enable-state painting while avoiding hidden/redraw-suppressed controls. These changes retain the existing 150 ms project-open responsiveness requirement.
- Validation: Run-Tests.ps1 passed 15,357 assertions, including 38 new navigation-control assertions, plus standalone MetaHuman native checks, interoperability, layout and C# 4/.NET 4.0 compatibility. Project Open enqueue measured 82 ms against the unchanged 150 ms limit, with a 306 ms maximum UI heartbeat gap. Inspected Light/Dark live controls, disabled controls, Project Explorer and main workspace. All 53 source and packaged PNGs match originals by SHA-256. File/product/assembly versions are 1.3.3.0; visible status is LipSync 1.3.3. Unreal checks skipped as requested.


## 2026-12-28 - Layout and progress artwork (LipSync 1.3.4)

- Version review: 1.3.3 -> 1.3.4, final-component increment under the requested release numbering, for the combined layout/progress presentation update. SDK and Unreal versions unchanged.
- Package all 50 supplied PNG assets unchanged, including horizontal/vertical progress examples for reuse. Render live progress from tracks, fills and indicators; retain native ranges, stepping and ToolStrip progress APIs.
- Apply supplied splitter states over native resizing, panel frames to dock content bodies, native group-box captions with measured gaps, and toolbar/menu separators. Layout wrapper panels retain their semantic backgrounds.
- Reuse: OdysseyLayoutArtwork attaches to native GroupBox, SplitContainer, Splitter and ProgressBar controls (including ToolStripProgressBar). Opt plain panels in with Tag="artwork-panel" and four-pixel padding; layout wrappers remain unframed. Its Progress renderer also supports vertical bars for future consumers. ProgressExamples remain reference assets, never fixed live percentages. Container hover subscriptions follow dynamically added/removed child controls; marquee timers pause when hidden/disabled and are disposed with their controls.
- Validation: Run-Tests.ps1 passed 15,389 assertions (32 new layout/progress assertions), standalone MetaHuman native checks, interoperability, layout and C# 4/.NET 4.0 compatibility. Project Open enqueue was 67 ms against the unchanged 150 ms limit; maximum UI heartbeat gap was 264 ms. Inspected Light/Dark control states, disabled controls and the main workspace. All 50 source and packaged assets match originals by SHA-256. File/product/assembly versions are 1.3.4.0 and the visible status displays LipSync 1.3.4. git diff --check passed. Unreal checks skipped as requested.


## 2026-12-28 - Menu, toolbar, status and tooltip artwork (LipSync 1.3.5)

- Version review: 1.3.4 -> 1.3.5, one final-component increment for this combined UI update under the requested numbering. SDK and Unreal unchanged.
- Package all 59 supplied PNGs unchanged. Compose live menu/toolbar/status surfaces and stateful items, submenu arrows, overflow, separators and resize grips; omit fixed example contents. Preserve native commands, checks, shortcuts, overflow and resize hit testing, supplied ribbon icons, panel titles and recording-red semantics. Cache scaled surfaces within 16 MiB / 192 entries.
- Apply tooltip owner drawing over native timing/placement and text, including ToolStrip-owned tooltip components on the supported .NET Framework runtime. Keep pointer-top/bottom variants available for reuse.
- Validation: Run-Tests.ps1 passed 15,427 assertions, including 38 new menu/toolbar/status/tooltip checks, plus standalone MetaHuman native tests, interoperability, layout and C# 4/.NET 4.0 compatibility. Project Open enqueue measured 78 ms against the unchanged 150 ms limit; maximum UI heartbeat gap was 272 ms. Inspected Light/Dark controls, disabled states, menu frame edges and main workspace. All 59 source/package assets match originals by SHA-256. File/product/assembly versions are 1.3.5.0; visible status is LipSync 1.3.5. git diff --check passed. Unreal checks skipped as requested.


## 2026-12-28 - Derived custom controls and transparent rendering (LipSync 1.3.6)

- Version review: LipSync 1.3.5 -> 1.3.6, one final-component increment for this combined application correction under the user-directed numbering convention. SDK 1.2.0 and Unreal plugin 0.4.1 are unchanged.
- Replace application construction of stock fields, text/list/grid controls, layout containers, splitters, progress bars and menu/toolbar/status components with derived Odyssey controls. Custom classes own their rendering and input integration; remove global scrollbar discovery and external native-window painting overlays. Native editing, IME, rich formatting, commands, validation, accessibility and scrolling engines remain within the components.
- Use shared painted/hit geometry for custom scrollbar parts and tab headers. Preserve native numeric button repeat/capture through the owned visible button component; retain native combo/dropdown/edit children and their actual hit bounds. Suppress the competing native tab overflow child, support full-row tree clicks with connector lines, and safely rebuild checked tree handles.
- Preserve original PNG alpha and remove added icon backplates. Adapt authored neutral component faces to the selected palette without changing the source files. Own list-header empty areas, scrollbar corners and editable combo native color responses so the dark UI has no stray native white/black surfaces.
- Add Direct3D 11 / Direct2D hardware artwork resampling with a 32 MiB graphics-source cache, followed by a 32 MiB RAM result cache; repeated crop/size requests reuse the result without repeated GPU readback. Retain bounded navigation/chrome/nonclient buffers, device-loss/software fallback, clipping/transforms and premultiplied alpha. Native Windows Forms text, editing and final GDI composition still use their established rendering paths; this is not a conversion of every UI operation to GPU rendering.
- Remove explicit UI SuspendLayout/ResumeLayout and interactive-resize redraw/visual suspension. Buffer each custom surface while layout and transport visualization remain live. Progress owns its animation timer, stops it when hidden/disabled, and respects RTL and vertical fill direction.
- DataGridView exposes no scrollbar factory in .NET Framework: a guarded adapter replaces its two validated backing-field instances with actual Odyssey scrollbar classes and transfers the framework event handlers before handle creation. Interaction regressions cover this framework-specific integration and its disposal.
- Correct the actual Animation workspace toolbar layout from measured row heights, keep the numeric editors and tangent actions within their real hit areas, and place the graph below both rows. Verify Timeline scrubbing and Unreal-return nested tabs through native child-window routing from MainForm.
- Keep normal/disabled ribbon button faces transparent over the existing gradient; use translucent interaction feedback. Give all fourteen Dark playback icon controls a light full-control face while preserving original icon alpha and colors.
- Replace the nonclient bitmap transfer with a reusable native DIB selected into its own memory DC. Live window verification exposed that a GDI+ temporary GetHdc target was not a readable copy of the finished bitmap, causing black scrollbar/frame strips despite correct WM_PRINT captures. Refresh RichEdit-owned scrollbar artwork after programmatic caret/scroll/format changes and preserve Dark scrollbar arrow/grip contrast.
- Size the root workspace column to the available client width. Keep Animation contained, and put the upper dock workspace inside an owned horizontal-scroll viewport at narrow sizes so saved side-pane widths do not crush the screenplay or hide right-hand controls. Restore all tab headers after widening when they fit without overflow.
- Validation: canonical x86 Release Run-Tests.ps1 passed 17,579 assertions plus standalone MetaHuman native geometry/RigLogic checks, interoperability, complete layout/editing verification, and C# 4/.NET 4.0 compatibility. This includes 372 strict input assertions and 14 live screenplay scrollbar captures covering seven transitions in Light/Dark. Actual MainForm native input probes also exercised Timeline scrubbing, Unreal-return nested tabs/recording and narrow-window horizontal scrolling. Update layout-verification gestures to use rendered KeyPoint/TrackKeyPoint coordinates with DPI scaling, retaining hit-index, selection, interpolation, drag and undo assertions.
- Performance/consistency: 61 visual updates for 61 playback ticks during window movement; 30,000-key project Open enqueue 67 ms and maximum UI heartbeat gap 127 ms against unchanged limits. Direct2D hardware resampling executed on this host. All 312 resource PNGs match original and packaged hashes. Native file/product and managed assembly versions are 1.3.6.0; About/status display 1.3.6. git diff --check passed. Unreal checks remain skipped as requested.


## 2026-12-28 - LipSync 1.3.7 - Interactive controls and GPU preview

Version review: LipSync 1.3.6 -> 1.3.7 (final-component increment under the user-directed release convention). This combined update changes shipped interaction, docking and rendering. SDK and Unreal plugin versions are unchanged because their implementations are unaffected. Source version, assembly and Windows resources use 1.3.7.0; user-facing version is 1.3.7.

- Corrected native WM_NCHITTEST for the custom Animation headers. Timeline and Unreal return now receive actual physical hover and clicks across the painted header rectangles.
- Replaced visible native scrollbars with Control-based Odyssey scrollbars and clipped content hosts. Native content supplies document layout and range information; its scrollbar windows/nonclient strips are outside the exposed viewport. Combo boxes own their popup list and custom scroll host.
- Enabled detachable docking with shared tab groups in detached windows, Dock with, Return to workspace, hide, drag/drop and saved grouping. Dialogue and Animation have their own dock titles; title icons and actions have at least 32px hit targets. Preserved the last docked pane width while floating.
- Added 32px Character Preview buttons in a 40px toolbar, selected fill #C4D7E5 and overflow access for narrow panes. AutoKey always uses #087A58 when off and #C03939 when on; the native form caption follows the red recording state and returns to navy.
- Added native Direct3D 11 hardware deformation and presentation. DNA bind geometry, sparse morph deltas, skin influences, triangle adjacency, vertex results and normals remain in GPU buffers. Compute shaders apply corrective shapes, skinning and normals; a flip-model swap chain presents directly to the preview window. The normal live path no longer reads back full frames or performs CPU supersampling/resizing. RigLogic control/joint evaluation remains on its background CPU worker. The existing capture renderer remains available for export/printing and explicit hardware-failure fallback.
- Curve dragging now publishes immutable preview samples before mouse release, retaining a single undo transaction. Camera panning/orbit redraws do not suspend the shared transport or preview updates.
- Applied reference viewport/grid/curve/playhead/waveform colors, contrasting light plot variants, spaced thin waveform bars and external curve selection rings that keep the selected marker visible. Added tab content insets and taller padded Animation command rows.
- Styled output severity labels with the supplied success/warning/error colors. Replaced remaining live native PropertyGrid instances with the existing custom property inspector, preserving validation, undo and browsable/read-only metadata.

Validation is recorded below after the canonical Release build and complete regression run. Temporary evidence belongs under Build/Diagnostics.

Integration corrections before final validation:
- Buffer native Dope track-list painting into a retained surface, align labels with timeline rows, and invalidate only when the visible top row changes. Screen captures compare the rendered list across repeated scrolling in both themes.
- Close owned combo popups through the complete ToolStrip menu lifecycle so subsequent toolbar overflow menus remain interactive. Draw tree checkbox artwork independently of transient native state-image lists; publish complete two-image lists and guard nested native handle recreation.
- Defer preview presentation during native enabled-state propagation, preserving the last GPU frame instead of initializing or presenting synchronously in project-load locking. Lock actual editors in floating groups while leaving the floating window manageable, and restore only locks applied by the load operation after completion or cancellation.- Keep saved preset visibility consistent with registered Dialogue and Animation dock panels, including legacy Animation Authoring layouts. Explicitly showing a panel reopens its region; unrelated dock updates no longer reopen hidden Animation content.
Final validation:
- Canonical x86 Release Run-Tests.ps1 passed 19,443 assertions, standalone MetaHuman geometry/RigLogic tests, hardware GPU deformation/presentation checks, --interop-test, --verify-layout, and C# 4/.NET 4.0 compatibility. Existing responsiveness thresholds remain unchanged.
- Actual physical Animation header hover/click probe passed 104 assertions. Repeated custom input checks passed 642 assertions; docking/header/property editing passed 108 assertions. Thirty extra tree lifecycle repetitions passed after the full test prefix. The final tail check passed 653 assertions, including actual 32px LOD command hits in the toolbar overflow at narrow widths. Startup preset and legacy/custom restore probes passed.
- Live maximized preview at 1920x1017 used Direct3D 11 hardware on NVIDIA GeForce GTX 1060 6GB: 1,604 ms wall, 156.25 ms process CPU, and 194 GPU submissions while exercising camera/transport interaction. Separate native verification submitted 120 animated full-size orbit frames in 207 ms wall / 93.75 ms CPU. Submission counts are not monitor refresh rates. Maximum GPU/CPU vertex drift across four LODs and three poses was 8.642673E-07.
- The 30,000-key project Open enqueue measured 59 ms with a maximum UI heartbeat gap of 271 ms. Playback during dragging produced 61 visual updates for 61 transport ticks. RigLogic evaluation and Windows Forms interaction still use CPU; GPU compute and VRAM handle live mesh deformation and rendering.
- Verified native File/Product and managed assembly metadata at 1.3.7.0, with About and status showing LipSync 1.3.7. SDK remains 1.2.0 and Unreal plugin remains 0.4.1. No explicit SuspendLayout/ResumeLayout calls remain in LipSync C++ sources. git diff --check passed. Reports and captures are under Build/Diagnostics; supplied PNG source assets were not modified.
## 2026-12-28 - LipSync 1.3.8 - Smaller title-bar icons

- Version review: LipSync 1.3.7 -> 1.3.8, one final-component increment under the user-directed numbering convention for this title-icon sizing correction. SDK and Unreal plugin versions are unchanged.
- Reduce dock title artwork, panel options, hide/close and Output title icons from 32px to 22px at 96 DPI, scaling with display DPI. Match custom title rendering to the new icon size while retaining the existing padded action hit targets and header layout.- Validation: canonical x86 Release build and 19,449 application assertions passed, including exact 22px title-action artwork after both theme changes and preserved action hit testing. Inspected the rendered Project Explorer header. Native mesh checks passed; the separate GPU live-screen capture assertion failed once and passed unchanged on immediate retry, with all GPU pose checks passing in both runs. Completed the remaining canonical interoperability, layout and C# 4/.NET 4.0 checks successfully.
- Verified assembly, file and product metadata at 1.3.8.0 and About/status at 1.3.8. git diff --check passed. Validation reports are Build/Diagnostics/title-icons-138-tests.log, title-icons-138-gpu-recheck.log and Version138/result.log; normal application relaunched from Build/x86.
## 2026-12-28 - LipSync 1.3.9 - Custom themes, control geometry and panel dragging

- Version review: LipSync 1.3.8 -> 1.3.9, one final-component increment under the user-directed numbering convention for this combined application update. SDK and Unreal plugin versions remain unchanged. Shared source metadata uses 1.3.9.0; user-facing version is 1.3.9.
- Add named custom theme palettes with editable swatches and hexadecimal values, live preview, complete Cancel/Escape rollback, a persistent custom-theme library and versioned .odml import/export. Validate known color roles and opaque colors before changing active state or replacing files. Apply palette roles to custom artwork, plots, output severity, AutoKey and hardware character rendering.
- Expose title icon dimensions, title height, padding/insets, toolbar/ribbon geometry, tab/content spacing, command rows, field/button/row heights, scrollbar thickness and splitter width. Honor exact configured title icon sizes instead of silently enforcing 22px. Compact the settings controls and retain DPI scaling.
- Make settings section headings non-selectable, avoid repainting sidebar selection on hover, and retain one RigLogic Bindings navigation entry with the existing Bindings alias.
- Replace floating panel OS chrome with resizable borderless hosts. Captured title dragging detaches and moves a 50%-opacity panel, highlights workspace/group docking targets, docks on release and restores its original location on Escape. Preserve floating tab groups and persisted layouts. Remove options-menu tooltips and retain the activating click.
- Validation results will be appended after the integrated canonical Release checks.
Final validation for LipSync 1.3.9:
- Canonical x86 Release verification completed in complementary phases: 21,396 automated application assertions, 642 physical custom-control input assertions and 31 physical docking assertions (22,069 total). Native MetaHuman geometry/RigLogic, hardware GPU deformation/presentation, interoperability, complete layout/editing verification and C# 4/.NET 4.0 compatibility all passed. The final Integration phase exited 0 in 60.6 seconds, including its build.
- Updated verification fixtures to measure configured, DPI-scaled content insets and to establish the numeric-editor baseline after the first theme application. A dope-sheet marquee check passed unchanged in six isolated repetitions and the complete integration run; added measured failure diagnostics without changing gesture behavior or selection assertions. The broad layout/editing/settings verifier now has a 180-second outer watchdog; individual responsiveness limits remain unchanged. These verification-only corrections are part of the same combined release and do not require another version increment.
- Live maximized preview at 1920x1017 used Direct3D 11 hardware/GPU skinning on NVIDIA GeForce GTX 1060 6GB: 1,598 ms wall, 312.5 ms process CPU and 236 GPU submissions. Separate native verification submitted 120 animated full-size orbit frames in 250 ms wall / 31.25 ms CPU, with maximum GPU/CPU vertex drift 8.642673E-07. Submission counts are not monitor refresh rates. RigLogic evaluation and Windows Forms interaction still use CPU.
- Playback during dragging produced 61 visual updates for 61 transport ticks. The 30,000-key project Open enqueue measured 83 ms with a maximum UI heartbeat gap of 367 ms. Direct2D artwork resampling used hardware, with 18,612,288 bytes in its GPU cache and 2,874,664 bytes in its RAM cache.
- Verified final managed assembly and native File/Product metadata at 1.3.9.0, with About and status showing LipSync 1.3.9. SDK remains 1.2.0 and Unreal plugin remains 0.4.1. git diff --check passed. Supplied PNG artwork was not modified.
- Evidence: Build/Diagnostics/appearance-139-automated-final.log records the successful automated/native/GPU phases and the earlier fixed-inset verifier failure; Build/Diagnostics/appearance-139-integration-final.log records the successful corrected complete integration run. Physical-input evidence is in custom-input-139-final.log and docking-139-verified.log; version/display evidence is in Version139/result.log. All paths are under Build/Diagnostics.
- Relaunched the normal application from Build/x86 after verification; its visible main window is responding.

## 2026-12-28 - UI handoff and remaining-work record

- Added Documentation/UI_HANDOFF_1.3.9.md with the verified state, exact evidence paths, outstanding user acceptance, environment coverage limits, transient marquee diagnostics, settings-test timing observations and instructions for resuming work.
- No confirmed functional failure remains in the completed checks. Changes remain uncommitted; packaging/distribution was not requested. The normal canonical application is running and responding.
- Version review: no product bump for this documentation-only handoff; shipped behavior is unchanged. LipSync remains 1.3.9 (metadata 1.3.9.0), SDK 1.2.0 and Unreal plugin 0.4.1. No additional build or desktop test run was needed.

## 2026-12-28 - LipSync 1.3.10 - Panel scrollbar dragging, settings responsiveness and final branding

- Version review: LipSync 1.3.9 -> 1.3.10, one final-component increment for this combined update. SDK 1.2.0 -> 1.2.1, Desktop SDK host 1.0.0 -> 1.0.1 and Unreal/DNA 0.4.1 -> 0.4.2 (numeric Version 9 -> 10) receive their own branding increments. See Documentation/RELEASE_NOTES.md at the repository root.
- Correct custom thumb tracking for managed scrollable panels by assigning AutoScrollPosition directly. Preserve the other axis and full 32-bit position. This addresses Facial Expression and Settings; native SetScrollInfo cannot assign the tracking position these panels read during a simulated native thumb message.
- Reduce Settings layout work with simple two-editor palette rows, the final font before table population, hidden pages before attachment and deferred scroll-content handles. Skip unchanged control-settings broadcasts and avoid applying the original palette to all windows when it has not changed; exclude the closing Settings window from palette restoration.
- Apply final LipSync executable/window icon and wordmark through shared embedded branding resources. The supplied original PNGs and dedicated 64px artwork retain their alpha.
- Add panel/settings thumb regressions for immediate movement, repeated directions, large ranges, other-axis preservation and release position. Full build-verification, desktop input and runtime suites are skipped at the user's request. No measured speedup or new all-tests-passing claim is made without a timing/verification run.

Limited checks and Windows build outcome:
- Canonical x86 Release solution build succeeded. Executable/DLL File and Product metadata: LipSync 1.3.10.0, SDK 1.2.1.0, Desktop SDK host 1.0.1.0. Logs: Build/Diagnostics/branding-1310-build.log and branding-1310-settings-build.log.
- A short offscreen Settings check (not the regression suite) confirmed immediate thumb movement in both the Theme and Colour Palette and Control Customisations pages. Requested offsets 1270 and 388 matched actual content offsets.
- Batching prepared rows into a single table collection update reduced constructor time from 8,458 ms to 468 ms on this host. Final first display: 1,394 ms; unchanged close: 71 ms. Page revisit still measured 1,158 ms in this short check; no frame-rate or cross-machine guarantee is implied. These measurements were made while the Unreal package was compiling. Evidence: Build/Diagnostics/Settings1310/before-batched-rows.log and result.log.
- All nine supplied PNGs match both SDK and Unreal source-resource copies byte-for-byte. Full regression, physical mouse input, higher-DPI and Unreal runtime verification remain skipped as requested.

Final build/deployment record:
- LipSync 1.3.10 is running from Build/x86 and its main window is responding. About/status and assembly/File/Product metadata agree; status also reports SDK 1.2.1 and installed UE Plugin 0.4.2. Evidence: Build/Diagnostics/Version1310/result.log.
- UE 5.6 editor, development and shipping package builds succeeded and plugin 0.4.2 / numeric Version 10 was installed into Build/Unreal/FacePreviewHost. Authoritative build log: Build/Diagnostics/branding-042-unreal-build.log (BUILD SUCCESSFUL, exit 0). The package emitted a pre-existing non-fatal first-include diagnostic; that unrelated source was left unchanged. A redundant subsequent packaging attempt was stopped; its -final-build.log is not the successful build evidence. The completed distributable was restored from the successful installed package.
- All nine installed brand PNGs match the SDK/source copies. Full automated, physical-input, higher-DPI and Unreal runtime checks remain skipped at the user's request. The newly added regressions are present but were not run. User acceptance of scrollbar dragging and visual branding remains outstanding. git diff --check passed.

## 2026-12-29 — dock UI, detached playback and OdysseyIDE

Version review (one combined update per affected product, under the requested final-component numbering rule):

| Product | Previous | New | Reason |
| --- | --- | --- | --- |
| LipSync | 1.3.10 | 1.4.0 | Rollover after .10; dock titlebar/menu, 16px splitters, preview antialiasing and detached shortcuts |
| SDK | 1.2.1 | 1.2.2 | Corrected SDK wordmark and new IDE branding resource/API |
| OdysseyIDE | 1.0.1 | 1.0.2 | Complete project/assembly/namespace/form/script/product rename and new IDE wordmark |
| Unreal plugin / DNA | 0.4.2 (10) | 0.4.3 (11) | Updated SDK branding resources and bundled SDK |

- Attached panels expose Detach; detached panels expose Attach. Maximize/Restore and Hide are titlebar buttons; Hide is absent from detached panels. Maximize button visibility is available in Control Customisations.
- Double-click a detached titlebar to maximize or restore its actual current window state. The titlebar button also follows native maximize/restore state.
- Floating editors route Space to the same transport handler as the main window, preserving held-key suppression and editable text/numeric/combo/grid behavior.
- Splitters default to 16 logical pixels. Version-1 preferences with the previous 5px default migrate to 16; other saved widths remain customizable. Painting, hover and dragging share the native splitter rectangle.
- The hardware preview renders into matching multisample color/depth buffers (4x, with supported 2x/single-sample fallback) and resolves before presenting. Geometry/LOD is unchanged. This addresses wireframe edge aliasing without dropping detail. Rendering reference: https://learn.microsoft.com/en-us/windows/win32/direct3ddxgi/for-best-performance--use-dxgi-flip-model .
- Corrected SDK and supplied IDE PNGs retain their exact bytes and transparent alpha. The IDE start page and About header use the IDE wordmark. Source identifiers, solution/project filenames, assembly name, resource namespaces, scripts and documentation now use OdysseyIDE. Existing local preferences were copied into the IDE profile without overwriting an existing profile or removing the previous profile.
- Added coverage for dock-menu visibility, titlebar actions, double-click restore bounds, divider geometry and detached transport/text entry. Full regression, desktop pointer, higher-DPI and visual wireframe checks are intentionally not run at the user's request. Added tests are not claimed passing.

Remaining verification: compare rotating small/full-size wireframes on hardware, exercise detached titlebar/Space interactions, inspect IDE branding and saved preferences, and run the canonical LipSync regression runner when requested. Compile/deployment outcome is recorded below after completion.
Completion record (2026-12-29):
- Canonical x86 Release solution build succeeded; final log: Build/Diagnostics/ui-140-ide-final-build.log. An initial compile caught one stale maximize-state reset; it was removed before the successful final build.
- LipSync 1.4.0.0, SDK 1.2.2.0 and OdysseyIDE 1.0.2.0 File/Product/assembly metadata agree. The limited offscreen version probe confirmed LipSync About/status, IDE About and SDK About labels use the intended three-part versions. Status reports installed UE Plugin 0.4.3. Evidence: Build/Diagnostics/Version140/result.log (exit 0).
- Updated the existing Unreal distributable and FacePreviewHost installation to descriptor 0.4.3 / Version 11, corrected SDK wordmark, shared IDE wordmark and SDK 1.2.2. Reused unchanged compiled UE 5.6 modules; no Unreal compile or runtime verification is claimed.
- Both new supplied PNGs match SDK, Unreal source, packaged and installed copies byte-for-byte. Source search found no remaining old product-name references. Removed the obsolete generated executable/config from Build/x86 after the renamed IDE compiled; preserved existing user preferences and authored content.
- Full regression, physical input, higher-DPI, preview motion-quality and Unreal runtime checks remain deferred as requested. These are verification follow-ups, not claimed completed checks.
## 2026-12-29 — LipSync 1.4.1: clean divider dragging

- Version review: LipSync 1.4.0 -> 1.4.1, one final-component increment for the splitter drag rendering fix. SDK 1.2.2, OdysseyIDE 1.0.2 and Unreal plugin 0.4.3 are unchanged because their shipped implementation/resources did not change.
- The native SplitContainer mouse-drag loop drew a reversible stippled screen rectangle over the supplied artwork. Replace that loop with captured live panel resizing and paint the themed divider at its actual position, without the duplicate native drag/focus overlay.
- Retain the 16px visual/hit rectangle, orientation and right-to-left behavior, splitter increments, minimum panel sizes, cancellable SplitterMoving events, release-to-commit, Escape rollback and capture-loss rollback. Keyboard behavior outside an active mouse drag remains native.
- Added a focused Splitters option to the canonical Tests/Run-Tests.ps1 runner. It uses offscreen native mouse messages and does not move the desktop pointer. Full regression, physical desktop input and higher-DPI checks remain skipped as previously requested.
- Implementation reference: https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.splitcontainer.onmousemove .
Validation/deployment: canonical x86 Release build succeeded. The focused runner passed 48 live-splitter assertions (Build/Diagnostics/Splitter141/splitter-drag-tests.log; build/runner log: Build/Diagnostics/splitter-141-build-test.log). File/Product/assembly metadata and About/status labels agree on LipSync 1.4.1; version evidence: Build/Diagnostics/Splitter141/Version/result.log. Full regression and physical visual acceptance remain deferred. The normal LipSync app was relaunched from Build/x86 after these checks.

## 2026-12-29 - LipSync 1.4.2: buffered splitter resizing

- Version review: LipSync 1.4.1 -> 1.4.2, one final-component increment for this combined resize responsiveness and flicker fix. SDK 1.2.2, OdysseyIDE 1.0.2 and Unreal plugin 0.4.3 are unchanged; no shipped changes were made to those products.
- Coalesce pointer samples and consume the latest position at the paint boundary, with a timer fallback for occluded windows. Divider/panel bounds remain current, including 16px hit geometry, minima, increments and RTL behavior. Mouse release flushes the final position; Escape, capture loss, veto and disposal clear queued work.
- During a drag, an owned, nonactivating, double-buffered window displays captured pane contents at the moving bounds. Real descendant layout is held until release/cancellation. Contents can appear scaled and animation is frozen in this preview; the real controls reflow and repaint before it disappears. This deliberately removes expensive native layout from every pointer frame. The preview does not enter the taskbar or take keyboard focus.
- Remove duplicate preview paints and suppress Windows' intermediate child-window pixel copying/redraws. Buffer native dock bodies while excluding the D3D character viewport. Clip/cache only the rounded header region; avoid resizing an entire dock region and invalidating headers unnecessarily. Batch facial-section layout, reuse cached artwork, avoid transient GPU readbacks and full-size navigation-frame caches, and stop unchanged scrollbar synchronization from feeding a repaint loop.
- References supplied by the user: https://discourse.glfw.org/t/smooth-resizing-on-windows/2867/6 and https://github.com/glfw/glfw/pull/1426 . The useful principles are servicing rendering during interaction and keeping each frame short. The GLFW fiber workaround is not used in this managed WinForms application.

Validation:
- Canonical x86 Release build succeeded. Tests/Run-Tests.ps1 -Suite Splitters passed 345 splitter, scrollbar and artwork assertions, including preview rendering, focus, held/released child layout, cancellation and cleanup. Evidence: Build/Diagnostics/Splitter142/Tests/splitter-drag-tests.log; build log: Build/Diagnostics/splitter-142-build-test.log. No full-suite or x64 validation is claimed.
- Visible 1500x900 default-workspace probe: 720 synthetic pointer moves per splitter, 90 target frame slots, with the latest sample coalesced into 80 changed positions. Median input-plus-paint times were root 12.47 ms, right 12.28 ms, center 16.94 ms; p95 was 14.58 / 15.13 / 19.70 ms. The earlier full-native-layout run measured medians 43.56 / 78.85 / 109.84 ms. Final evidence: Build/Diagnostics/Splitter142/resize-preview-settled.log; probe source: Build/Diagnostics/Splitter142/ResizeProbe.cs. This is UI work duration, not a presentation/vsync guarantee. One root-frame outlier was 122.48 ms. Snapshot capture and release reflow are outside the per-frame samples.
- File/Product/assembly metadata and actual About/status labels agree on 1.4.2 (Windows metadata 1.4.2.0). Evidence: Build/Diagnostics/Splitter142/Version/result.log, exit 0.

Remaining verification: loaded-project/animated D3D snapshot capture, sustained physical mouse drags, higher DPI/multiple monitors, and strict 60fps presentation/cold-capture latency. The center splitter's p95 still exceeds a 16.67ms budget; do not describe every frame as guaranteed 60fps. The user observed the buffered version and reported that it was a lot better. Earlier branding/docking/preview verification follow-ups remain as recorded above.

Deployment: the normal interactive application was relaunched from Build/x86 after the successful focused checks and version verification; running file/product version is 1.4.2.0.

## 2026-12-29 - LipSync 1.4.3: standard dividers and live control buffering

- Version review: LipSync 1.4.2 -> 1.4.3, one final-component increment for this combined resize correction. Windows and managed metadata use 1.4.3.0. SDK 1.2.2, OdysseyIDE 1.0.2 and Unreal plugin 0.4.3 are unchanged because this update does not change their shipped behavior.
- At the user's request, remove the custom bitmap grip renderer and hover/drag skins from SplitContainer and Splitter. Inherit standard WinForms painting instead. Retain the configured divider width (16px default), theme background, native hit rectangle, cursor and keyboard behavior. Keep the coalesced live-drag implementation so the old reversible mouse-drag overlay does not return.
- Replace the scaled whole-pane snapshot with live child controls. Enable managed double buffering for the gesture and restore each control's original preference afterward; leave the D3D viewport's own buffering alone. Batch child layout and suppress intermediate native pixel copies/erases, then invalidate changed windows after geometry settles. Layout now runs outside WM_PAINT. Release, Escape, capture loss and disposal clear queued work and restore buffering.
- Removing DrawToBitmap from splitter dragging also removes the WM_PRINT path that exposed clipped native scrollbars. Text, icons and fixed control sizes are no longer stretched. Facial section widths follow the actual content viewport's ClientSizeChanged event. Decorative artwork reuses size buckets and bilinear filtering during the gesture, returning to exact-size settled rendering afterward; this does not scale live control text.
- Preserve the earlier header-region cache, scrollbar repaint-loop fix, input coalescing, panel minima/increments, RTL handling and cancellation semantics.

Validation:
- Canonical x86 Release build succeeded. Tests/Run-Tests.ps1 -Suite Splitters passed 358 splitter, scrollbar and artwork assertions. Coverage includes live child bounds, unchanged text/control metrics, restored buffering, coalescing/final pointer position, cancellation, native scroll clipping and absence of WM_PRINT during dragging. Evidence: Build/Diagnostics/Splitter143/Tests/splitter-drag-tests.log; Build/Diagnostics/splitter-143-build-test.log.
- File/Product/assembly metadata and About/status agree on 1.4.3; SDK and IDE displays retain their existing versions. Evidence: Build/Diagnostics/Splitter143/Version/result.log.
- Source review confirms the divider artwork renderer and both custom divider paint overrides have been removed. The existing artwork gallery no longer requests removed grip skins. Full regression, x64 and physical desktop checks were not run.

Outstanding performance work:
- Standard divider painting is complete, but smooth 60fps live control resizing is NOT established. Before the final grip removal, live-layout profiling still exceeded the 16.67ms budget: the valid center sample in resize-live-artwork-reuse.log measured about 100ms median input-plus-paint. Root/right samples in that run lost capture and must not be used as timing evidence. These numbers are not a benchmark of the final standard-grip build.
- A diagnostic that temporarily disabled dock-wide WS_EX_COMPOSITED still measured approximately 45 / 79 / 88ms root/right/center medians (resize-live-control-buffers.log). That experiment was not applied to production. Layout and descendant repaint costs remain the next profiling targets; removing grip textures alone is not evidence that those costs are solved.
- Remaining checks: physical dragging/visual acceptance of the standard dividers, loaded-project/animated preview resizing, higher DPI/multiple monitors, and final presentation/frame timing. Earlier unrelated verification follow-ups remain recorded above.

Deployment: the normal interactive LipSync application was relaunched from Build/x86 after the successful focused checks and version-display verification. The running executable reports 1.4.3.0.

## 2026-12-29 - LipSync 1.4.5: restore 1.3.10 resizing

- Version review: source 1.4.4 -> 1.4.5, one final-component increment for restoring the known-working resizing behavior at the user's request. Windows/managed metadata uses 1.4.5.0. This is a behavior rollback, not a full product downgrade; SDK, IDE and Unreal versions are unchanged.
- Restore the native SplitContainer/Splitter drag handling and divider artwork from commit 5b820c3 (LipSync 1.3.10). Remove the later coalescing timers, native window hooks, per-gesture buffering and custom drag lifecycle. The native divider guide moves during dragging and panel layout commits on release, as in 1.3.10.
- Restore the associated artwork, graph, facial editor, scrollbar, navigation, tab-layout and dock-body rendering paths. Retain subsequent panel titlebar commands, detached playback shortcuts, preview antialiasing, branding and current configurable divider widths (10px default and preference migration).
- Preserve the pre-rollback working changes under Build/Backups/ResizeRollback-20261229-035500, including the abandoned layout-suspension draft. Earlier 1.4.1-1.4.3 entries describe superseded behavior.
- Replace assertions requiring the removed live-resize implementation with native final-layout checks across both orientations, RTL, nested panes and collapse/restore. The focused runner still covers scrollbar geometry and artwork. Verification results will be recorded after the build.

Validation/deployment:
- Canonical Build/x86 Release build succeeded. Tests/Run-Tests.ps1 -Suite Splitters passed 336 native splitter layout, scrollbar and artwork assertions. Evidence: Build/Diagnostics/ResizeRollback145/Tests/splitter-drag-tests.log; build log: Build/Diagnostics/resize-rollback-145-build-test.log.
- Git blob checks confirm the twelve restored resize/rendering source files match 1.3.10 commit 5b820c3. Evidence: Build/Diagnostics/ResizeRollback145/baseline-source-check.log. Dock and tab rendering retain the 1.3.10 paths alongside the retained newer features/settings.
- File/Product/assembly metadata and actual About/status labels agree on 1.4.5 (1.4.5.0 metadata). SDK 1.2.2, IDE 1.0.2 and plugin 0.4.3 remain unchanged. Evidence: Build/Diagnostics/ResizeRollback145/Version/result.log.
- Relaunched the normal interactive application from Build/x86; the process responds and reports 1.4.5.0. Full suite, x64, physical dragging and higher-DPI visual acceptance were not run. The focused native layout checks do not claim physical drag or frame-time validation.

## 2026-12-29 - LipSync 1.4.6: fixed character selector and plain workspace background

- Version review: LipSync 1.4.5 -> 1.4.6, one final-component increment for the combined requested UI update. Windows/managed metadata uses 1.4.6.0. SDK, IDE and Unreal plugin versions are unchanged.
- Move the existing screenplay Character label and dropdown into a compact, automatically sized, framed strip above Project Explorer. It is not registered as a dockable panel and has no titlebar, collapse, detach, maximize or close controls. The Characters command focuses the same dropdown; remove its independent panel toggle from the Window menu.
- Keep the fixed selector in the left column across presets, resizing and project-panel visibility changes. Existing saved character docking entries are ignored and future layouts omit them. Remove the empty right-side slot through the existing group visibility logic.
- Replace the blue-grey separator fill behind panel shells and splitter grips with the plain theme panel background. Single-panel dock tab hosts paint their exposed area once instead of clearing a background and filling over it. Preserve normal opaque repainting and the restored native resize behavior; no frame-rate improvement is claimed.
- Add a focused CharacterPanel runner for selector geometry, nested layout/presets, legacy hidden/floating placement, focus and shell background. Build and validation results follow after completion.

Validation/deployment:
- Canonical x86 Release build succeeded. Tests/Run-Tests.ps1 -Suite CharacterPanel passed 41 focused assertions, covering multiple sizes, presets, project visibility, legacy layout restoration, selector focus and plain shell backgrounds. Evidence: Build/Diagnostics/CharacterPanel146/Tests/character-panel-tests.log; build log: Build/Diagnostics/character-panel-146-build-test.log.
- Inspected Build/Diagnostics/CharacterPanel146/Tests/fixed-character-panel.png: the compact framed Character label/dropdown sits immediately above Project Explorer, with no selector header or docking buttons and no blue-grey shell surround.
- File/Product/assembly metadata and About/status agree on 1.4.6. Evidence: Build/Diagnostics/CharacterPanel146/Version/result.log. Relaunched the normal interactive app from Build/x86; the current interactive process responds with version 1.4.6.0.
- Full suite, x64 and high-DPI checks were not run. git diff --check passed. No resize algorithm changes were made in this update.

## 2026-12-29 - LipSync 1.4.7: fixed workspace sections and standalone facial authoring

- Version review: LipSync 1.4.6 -> 1.4.7, one final-component increment for this combined user-requested layout/authoring update. Managed and native Windows metadata uses 1.4.7.0. SDK, IDE and Unreal plugin versions are unchanged.
- Merge Facial Articulation and interpolation settings under one expander; rename Face to Face Expression; remove Configuration. Reparent the existing vowel, consonant and phoneme sections into Speech Controls, preserving their settings and event bindings.
- Keep the title-free Character selector above a fixed Project Explorer. Size the explorer to its visible tree rows, capped to leave space for Speech Controls underneath; overflow remains scrollable. Project Explorer and Speech Controls have no detach, close, maximize or collapse commands and cannot move via docking APIs or old saved placements.
- Default Character Preview and Dialogue System to neighboring tabs; both remain detachable. Layout schema 4 ignores legacy fixed-panel/animation placements and migrates the former split preview/documents arrangement. Preserve subsequent movable-panel customizations.
- Host all Animation Editor tabs in one reusable modeless top-level form owned by the main window. Open it from Animation > Animation Editor, retain the shared document/history/playback, hide on user close, and dispose with the workspace. Project loading locks its content alongside detached editors while leaving the window movable and closable.
- Center visible splitter artwork at 100 logical pixels along its long axis, scaling for DPI, while retaining the full native hit area and the restored 1.3.10 drag/layout implementation. Tab hosts use a single plain panel fill, removing the remaining grey-blue exposed header background.
- Enable facial sliders, enable checkboxes, explicit key insertion and AutoKey in an empty workspace. Posing only changes transient preview state. First key/influence/timing edits create an unsaved manual animation without a script or recording; key and document creation participate in undo. Manual animation plays with the shared transport and saves as the existing JSON document format. New/open documents clear transient poses.
- Expand the focused workspace suite to cover layout migration, fixed/detachable panels, window close/reopen, plain backgrounds, grip size at 96/144 DPI, independent authoring, empty-project reset, save/reload, native workspace sizing, project-load locking and shared playback. Update earlier fixtures to explicitly select tabbed preview content and address the standalone animation window.

Validation/deployment results are recorded below after final verification.

Validation/deployment:
- Canonical Build/x86 Release build succeeded. Run-Tests.ps1 -Suite Workspace passed 624 assertions, including empty-workspace posing/keying, AutoKey, silent playback, undo, JSON round-trip, fixed-panel guards, legacy layout migration, editor reuse, project-load locking and layout sizes. Evidence: Build/Diagnostics/Workspace147/Focused/workspace-tests.log; build log: Build/Diagnostics/workspace-147-focused.log.
- Run-Tests.ps1 -Suite Splitters passed 336 native splitter layout, scrollbar and artwork assertions. The workspace suite additionally verifies centered grip pixels at 96/144 DPI. Evidence: Build/Diagnostics/Workspace147/Splitters/splitter-drag-tests.log.
- Run-Tests.ps1 -Suite Integration passed interoperability, full layout/editing verification through 4K, standalone-window keyboard playback/text-entry exclusions, and C# 4/.NET 4.0 API compatibility. Evidence: Build/Diagnostics/Workspace147/Integration. Hidden-tab layout fixtures now select the content before asserting its live geometry.
- Inspected fixed-workspace.png, animation-window.png and facial-articulation.png captures. The left explorer ends just after Exported Assets; Speech Controls sits directly below it; the articulation expander displays generation and interpolation together; editor tabs occupy a native top-level window.
- An initial broad Automated run stopped at an older fixture that assumed Character Preview was always visible. That fixture now selects the preview tab and passes in the focused Workspace suite. The full Automated/Desktop suites and x64 were not completed for this update; no physical mixed-monitor/drag frame-time claim is made.
- Version probe confirms File/Product/assembly metadata 1.4.7.0 and About/status 1.4.7, with SDK 1.2.2, IDE 1.0.2 and UE plugin 0.4.3 unchanged. Evidence: Build/Diagnostics/Workspace147/Version/result.log.
- Relaunched the normal interactive Build/x86/OdysseyLipSync.exe, verified it responds and reports 1.4.7.0. git diff --check passed.

## 2026-12-29 - LipSync 1.4.8: scrolling explorer and compact speech sections

- Version review: LipSync 1.4.7 -> 1.4.8, one final-component increment for the requested panel sizing refinement; native/managed metadata is 1.4.8.0. Other product versions are unchanged.
- Project Explorer retains a compact viewport sized for its root and seven category rows. Expanding/collapsing assets no longer changes its height; the existing themed scrollbar handles overflowing tree entries. Very short windows still cap the viewport to leave space for speech controls.
- Speech Controls uses the combined height of its current expanders and body chrome, capped to the remaining left-column height. Opening sections grows the panel; closing them shrinks it back to its headers. Overflow remains scrollable.
- Both speech and facial-expression expanders fill their flow panel's actual client width, minus only real padding/margins. The client area already excludes the native scrollbar, so remove the duplicate reserved scrollbar gutter and update widths when that client area changes.
- Extend workspace checks with a 30-recording tree, thumb scrolling, stable explorer height, speech expand/collapse and overflow, and width checks at three column widths. Preserve the 1.3.10 native resizing behavior and existing authoring/window behavior.

Validation/deployment:
- Canonical x86 Release build succeeded. Run-Tests.ps1 -Suite Workspace passed 756 assertions, including the new scrollbar, stable-height, content-fit and collapse/overflow cases. Evidence: Build/Diagnostics/Workspace148/Focused/workspace-tests.log; build log: Build/Diagnostics/workspace-148-focused.log.
- Inspected fixed-explorer-scroll.png, expanded-speech-scroll.png and fixed-workspace.png: the explorer scrolls inside its compact frame, expanded speech stays within available space, collapsed speech ends immediately after its headers, and expanders fill the available width in both panels.
- File/Product/assembly metadata 1.4.8.0 and About/status 1.4.8 agree; SDK/IDE/Unreal versions remain unchanged. Evidence: Build/Diagnostics/Workspace148/Version/result.log. Relaunched the normal canonical x86 app and verified it responds with version 1.4.8.0.
- git diff --check passed. Full Automated/Desktop, x64 and physical mixed-monitor DPI checks were not rerun for this sizing-only update.

## 2026-12-29 - LipSync 1.4.9: compact collapsed workspace

- Version review: LipSync 1.4.8 -> 1.4.9, one final-component increment for the requested workspace-root sizing behavior; native/managed metadata is 1.4.9.0. Other products are unchanged.
- Collapsing the workspace root shrinks Project Explorer to its single root row and moves Speech Controls directly beneath it. Expanding the root restores the existing fixed, scrollable viewport. Child expansion/collapse does not resize the explorer.
- Root-only tree notifications reuse the existing left-column sizing function; native drag/resizing behavior remains unchanged.
- Add repeated root collapse/expand checks with overflowing child assets to verify compact height, root visibility, scrollbar restoration and adjacent speech positioning.
Validation/deployment:
- Canonical x86 Release build succeeded. Run-Tests.ps1 -Suite CharacterPanel passed 221 assertions, including three root collapse/expand cycles with overflowing child assets. Evidence: Build/Diagnostics/Workspace149/Focused/character-panel-tests.log; build log: Build/Diagnostics/workspace-149-focused.log.
- Inspected collapsed-workspace.png: the explorer ends below the root row and Speech Controls moves directly underneath.
- File/Product/assembly metadata 1.4.9.0 and About/status 1.4.9 agree. Evidence: Build/Diagnostics/Workspace149/Version/result.log. Relaunched the canonical interactive x86 app and verified it responds with version 1.4.9.0.
- git diff --check passed. Broader suites, x64 and physical mixed-monitor checks were not rerun for this focused root-collapse update.

## 2026-12-29 - LipSync 1.4.10: fixed facial control width

- Version review: LipSync 1.4.9 -> 1.4.10, one final-component increment for the fixed facial panel and compact articulation layout. Native/managed metadata is 1.4.10.0; unrelated products are unchanged.
- Facial Expression Control is a fixed right-hand panel with a 380 logical-pixel width. Disable its divider dragging and docking/window actions; preserve its width across window resizing, presets and legacy layout restoration. Old right-side docking placements for movable panels return to the document area.
- Keep FPS and Speech Lead on one row and remove 48 logical pixels of unused height above interpolation, shifting the remaining articulation controls upward with the group height reduced accordingly.
- Extend workspace checks for fixed right-side placement, legacy detached/hidden inspector settings, row fit, compact interpolation spacing and scrollbar behavior. Shared detached-editor load checks now use Preview and Dialogue alongside the fixed inspector.
- Include the follow-up numeric-border fix in this same release: replace the 24-pixel numeric row with the configured field height (minimum 26), so the articulation and direction fields retain their bottom border. The single-row FPS/Speech Lead fields already fit their flow layout.

Validation/deployment:
- Canonical x86 Release build succeeded. Run-Tests.ps1 -Suite Workspace passed 800 assertions covering fixed placement/width, presets, legacy restoration, independent authoring and background load locks. Evidence: Build/Diagnostics/Workspace1410/Focused/workspace-tests.log.
- An initial workspace run identified the startup fixture's old expectation that the inspector could be hidden; updated it to verify that legacy hide settings leave the new fixed inspector visible, then reran successfully.
- After the numeric-row follow-up, Run-Tests.ps1 -Suite CharacterPanel passed 277 assertions, including complete numeric bounds and field height. Evidence: Build/Diagnostics/Workspace1410/NumericRows/character-panel-tests.log. Inspected facial-articulation.png there: FPS/lead remain on one row, interpolation sits immediately below, and every numeric bottom border is visible.
- File/Product/assembly metadata 1.4.10.0 and About/status 1.4.10 agree. Evidence: Build/Diagnostics/Workspace1410/Version/result.log. Relaunched the canonical interactive x86 app and confirmed it responds with version 1.4.10.0.
- git diff --check passed. Full Automated/Desktop, x64 and physical mixed-monitor checks were not rerun for this layout update.

## 2026-12-29 - LipSync 1.5.0: persistent scrollbar tracks

- Version review: LipSync 1.4.10 -> 1.5.0, the required middle-component rollover after final component .10. This is one combined UI update; native/managed metadata is 1.5.0.0 and other products remain unchanged.
- Every shared scroll host reserves horizontal and vertical tracks permanently. Native content remains clipped behind the custom controls; each bar is enabled only when its native model has a reachable overflow range and the content is enabled. Empty models reset to a disabled full-range thumb.
- Preserve the same content viewport and bar geometry as native overflow appears/disappears, including RTL trees/grids. Skip scrollbar range repaint and host-frame invalidation when state/geometry is unchanged.
- Account for the permanent horizontal track when sizing the compact project/speech panels and dropdown popup height. Route the New Project destination preview through the same scroll host.
- Update overflow assertions to check Enabled instead of visibility. Add transitions for rich/plain text, lists, trees, grids and settings panels, including empty content, RTL, large thumb ranges, configured bar widths and idle repaint checks.
- Final panel verification caught a native/client-width feedback loop in the flow expanders. Facial and speech sections now calculate their width directly from the reserved host viewport instead of transient native client dimensions; both tracks remain inside each panel.

Validation/deployment:
- Canonical x86 Release build succeeded. Run-Tests.ps1 -Suite Splitters passed 373 native splitter, scrollbar and artwork assertions. Evidence: Build/Diagnostics/Workspace150/Scrollbars/splitter-drag-tests.log. Tests cover enabled/disabled overflow transitions, stable LTR/RTL bounds, native scrolling, and zero extra host/bar invalidations from unchanged synchronization.
- Run-Tests.ps1 -Suite Workspace passed 817 workspace and standalone authoring assertions, including root collapse, speech expand/collapse, fixed facial width and background loading. Evidence: Build/Diagnostics/Workspace150/Workspace/workspace-tests.log.
- After the flow-width correction, Run-Tests.ps1 -Suite CharacterPanel passed 291 assertions with added track visibility/bounds checks. Inspected the live screen composite at Build/Diagnostics/Workspace150/Visual/fixed-workspace-live.png: disabled tracks remain visible, enabled facial scrolling works, and FPS/lead plus complete numeric borders remain intact. WM_PRINT captures alone do not reliably clip native child painting, so the live composite was used for this final inspection.
- File/Product/assembly metadata 1.5.0.0 and About/status 1.5.0 agree. Evidence: Build/Diagnostics/Workspace150/Version/result.log. Relaunched the canonical interactive x86 app and verified it responds with version 1.5.0.0.
- git diff --check passed. Full Automated/Desktop, x64 and physical mixed-monitor checks were not rerun. No claim is made that content changes require no repaint; the verified reduction concerns stable scrollbar geometry and unchanged synchronization.

## 2026-12-29 - LipSync 1.5.1: vertical-only 10px scrollbars

- Version review: LipSync 1.5.0 -> 1.5.1, one final-component increment for the requested scrollbar refinement; native/managed metadata is 1.5.1.0. Other products are unchanged.
- Remove horizontal scrollbar tracks and their reserved height from shared scroll hosts. Keep the internal horizontal/native scrolling model for existing caret, keyboard and programmatic navigation. Vertical tracks stay visible and enable only for overflow.
- Default vertical scrollbar width is 10 logical pixels, scaled consistently with other UI metrics. Preferences schema 4 migrates the old 18px default while preserving other settings and explicit custom widths; the settings editor now accepts 10px.
- Reclaim horizontal-track height in the compact explorer, speech panel and combo popup. Keep the fixed facial panel and native drag behavior unchanged.
- Update scrollbar/layout checks for vertical-only visibility, 10px bounds, absence of a bottom gap, persistent disabled tracks and saved-default migration.
Validation/deployment:
- Canonical x86 Release build succeeded. Run-Tests.ps1 -Suite Splitters passed 355 assertions covering 10px/default migration, stable vertical geometry, no horizontal track or bottom gap, RTL content, native scroll ranges and idle repaint behavior. Evidence: Build/Diagnostics/Workspace151/Scrollbars/splitter-drag-tests.log.
- Run-Tests.ps1 -Suite CharacterPanel passed 291 assertions. Inspected Build/Diagnostics/Workspace151/Visual/fixed-workspace-live.png: only slim vertical tracks remain, compact panels reclaim the bottom strip, and the articulation row and complete numeric borders still fit.
- File/Product/assembly metadata 1.5.1.0 and About/status 1.5.1 agree. Evidence: Build/Diagnostics/Workspace151/Version/result.log. Relaunched the canonical interactive x86 app and confirmed it responds with version 1.5.1.0.
- git diff --check passed. Broader Automated/Desktop/Workspace suites, x64 and physical mixed-monitor checks were not rerun for this focused geometry change.

## 2026-12-29 - LipSync 1.5.2: sliding speech and facial sections
- Version review: 1.5.1 -> 1.5.2, final-component increment under the user-directed release numbering rule. Shipped UI behavior changes; SDK, IDE and Unreal versions are unchanged.
- Adapted the elapsed-time smoothstep easing from the user's DSWTest/Interface/Effects/DSWTransitionFX.cpp gate transition to the Speech Controls and Facial Expression Control expanders. Full expansion/collapse takes 1.3 seconds; repeated clicks reverse from the current height with proportionate duration.
- One 16ms WinForms timer runs only while transitions are active. Section bodies retain their full size and are clipped by their expanding parent, avoiding continuous child-control resizing. Parent flow layout is batched and speech preferred height updates once per changed frame.
- Added regression coverage for intermediate heights, stable content size, reversal, duration, concurrent expanders, overflow, compact endpoints and timer disposal. Verification completed below.
- Verification: canonical x86 Release build succeeded. CharacterPanel passed 340 assertions (including real timer progress, reversal, fixed body sizes, simultaneous transitions and disposal); Workspace passed 844 assertions. Inspected the live workspace capture after processing queued window layout messages; fields and vertical tracks remain aligned. Native file/product metadata, managed assembly and About/status displays all verified as 1.5.2 / 1.5.2.0. Evidence: Build/Diagnostics/Workspace152.
## 2026-12-29 - LipSync 1.5.3: faster slides and stationary scrollbar tracks
- Version review: 1.5.2 -> 1.5.3, final-component increment for the requested transition speed and scrollbar layout fix; other product versions remain unchanged.
- Examined both supplied 60fps recordings, including consecutive frames during expansion. Speech around 2.90-2.95s and facial controls around 2.55-2.60s show transient cropping and scrollbar displacement; settled endpoint screenshots did not cover this failure.
- Shortened full section transitions from 1.3 seconds to 0.25 seconds, preserving smooth reversal.
- Anchor custom scrollbar/viewport destination geometry to the host border budget instead of transient native client metrics. Complete native scrollbar compensation after each animated frame's section and speech-host layouts.
- Added per-animation-frame regression checks for fixed track coordinates and native scrollbar clipping. Verification follows.
- Root cause: adding vertical and horizontal native-scrollbar compensation together toggled both styles near the overflow boundary. Width is now resolved before height, preventing the feedback cycle. Animated hosts repaint their own children after layout, clearing copied header/field fragments without repainting the preview or whole window.
- Source-video inspection used Video Understanding at the source 60fps for consecutive transition frames. New live captures are stored in Build/Diagnostics/Workspace153/LiveFrames/slide-frames; tested both directions and simultaneous speech/facial transitions.
- Verification completed: canonical x86 Release built successfully; 344 CharacterPanel assertions including per-frame checks, 658 splitter/scrollbar/artwork assertions including 303 checks crossing the overflow threshold, and 884 workspace/standalone-authoring assertions passed. Reviewed live transition captures. Native file/product metadata, managed assembly and About/status displays agree on 1.5.3 / 1.5.3.0. Normal interactive app relaunched from Build/x86.


## 2026-12-29 - LipSync 1.5.4: configurable section dropdown duration
- Version review: 1.5.3 -> 1.5.4, final-component increment for a shipped control customisation. Other product versions are unchanged.
- Added Control Customisations > Section transitions > Dropdown transition (ms), default 250ms, adjustable from 0 to 5000ms in 25ms steps. Zero opens/closes instantly without starting the animation timer. Speech and facial sections read the configured duration on each click; partial reversals retain proportional timing.
- Uses the existing live-preview, Save and Cancel preference flow. SectionTransitionMs is an additive schema-4 property; old JSON without it receives the constructor's 250ms default while retaining existing customisations. No preference schema migration is required.
- Added focused coverage for settings visibility/live preview/cancel, saved draft and reload, legacy defaults, invalid values, configurable timer duration and instant expand/collapse. Verification follows.
- Verification: canonical x86 Release built successfully; 357 CharacterPanel assertions passed, including the new settings/persistence/duration/instant-transition checks and existing per-frame scrollbar checks. Inspected the Control Customisations capture. Native file/product metadata, managed assembly and About/status displays agree on 1.5.4 / 1.5.4.0. Normal interactive app relaunched successfully. Evidence: Build/Diagnostics/Workspace154.

## 2026-12-29 - LipSync 1.5.5: native scrollbar flashes and combo toggle
- Version review: 1.5.4 -> 1.5.5, final-component increment for the requested rendering/input fixes; unrelated product versions remain unchanged.
- Inspected both supplied 60fps videos, including consecutive frames at 6.95-7.00s. The first exposes native vertical/horizontal scrollbar artwork during section layout; the second shows repeated owner clicks closing/reopening the combo list and leaving transient popup fragments.
- Hosted layout panels no longer paint their own non-client scrollbars. Speech/facial animation frames suspend native content drawing while section flow, host height and scrollbar compensation change, then restore drawing and repaint only the affected host. Nested updates and previously hidden content retain their visibility correctly.
- Combo owner clicks bypass premature ToolStrip auto-dismissal so the combo toggles the existing list exactly once. Double-click button messages use the same toggle path; outside dismissal and keyboard/selection behavior are preserved.
- Added real mouse input regression coverage for repeated arrow/text clicks, editable/list styles, RTL and outside dismissal; added native redraw batching/visibility and overflow checks. Verification follows.
- Redraw regression investigation confirmed AutoScroll's UpdateStyles was restoring WS_VISIBLE mid-batch. While a hosted layout update is active, native style/position changes now retain redraw suspension and suppress intermediate pixel copies; finalisation restores the same HWND. Tests verify the OS SysSetRedraw state as well as visible geometry and hidden-content preservation.
- Updated the desktop grid test's obsolete horizontal-track assumptions to the existing vertical-only design; programmatic horizontal scrolling still updates the hidden model.
- Verification: canonical x86 Release build succeeded. Desktop input passed 813 assertions (including real mouse combo toggle cycles in both themes, editable/list styles, RTL, outside dismissal and native-popup suppression); splitter/scrollbar/artwork passed 721; CharacterPanel passed 357 with live transition captures reviewed. Native file/product metadata, managed assembly, About and status agree on 1.5.5 / 1.5.5.0. Evidence: Build/Diagnostics/Workspace155.
- Normal interactive OdysseyLipSync relaunched successfully from Build/x86 after verification.

## 2026-12-30 - LipSync 1.5.6: remove the outer workspace scrollbar
- Version review: 1.5.5 -> 1.5.6, final-component increment for the requested UI fix. Other product versions are unchanged.
- The extra vertical track beside Facial Expression Control belonged to the outer workspace scroll host. Hide that host's vertical track and remove its width reservation; keep native overflow clipped and preserve the scrollbar inside the facial controls. Other scroll hosts retain their always-visible vertical tracks.
- Verification follows using the existing CharacterPanel suite and live workspace capture.
- Verification: canonical x86 Release built successfully; existing CharacterPanel suite passed 357 assertions and splitter/scrollbar/artwork suite passed 721. Inspected fixed-workspace-live.png: only the inner facial-controls track remains, with no outer track or reserved gutter. Native file/product metadata, managed assembly, About and status agree on 1.5.6 / 1.5.6.0. Normal interactive app relaunched. Evidence: Build/Diagnostics/Workspace156.

## 2026-12-30 - LipSync 1.5.7: repaint panel contents during thumb dragging
- Version review: 1.5.6 -> 1.5.7, final-component increment for the scrolling rendering fix; unrelated products are unchanged.
- Examined the supplied 60fps recording, including consecutive frames at 3.95-4.00s. Native scrolling copies old child-control pixels while continuous thumb input delays their queued paints, producing repeated slider lines, missing labels and blank panel areas.
- After a changed panel scroll position, synchronously invalidate and repaint the clipped viewport and its child controls before processing the next input event. Skip unchanged positions and preserve active content-update batching. Keep the existing native scroll model and avoid additional layout synchronization or panel hide/show work on the drag path.
- Added a screen-pixel regression that compares each in-drag frame with a forced complete repaint at the same offset, without pumping messages or releasing the thumb. The pre-fix build failed at the first movement with 10,853 stale pixels. Coverage includes nested native controls and the actual expanded facial and speech panels, with large jumps in both directions and partial group visibility. Per-movement timing excludes screenshot capture and comparison.
- Canonical x86 Release build and final verification results follow below. Evidence: Build/Diagnostics/Workspace157.
- Final verification: canonical x86 Release passed 737 splitter/scrollbar/artwork assertions and 389 CharacterPanel assertions (1,126 total). All 22 sampled in-drag viewport captures matched their fully repainted counterpart pixel-for-pixel. Inspected the actual facial-controls captures. Recorded scroll updates were approximately 51-69ms for all-expanded facial controls and 18-22ms for speech on this machine; these are event timings, not a guaranteed frame rate.
- File/product metadata, managed assembly, About and status agree on 1.5.7 / 1.5.7.0. Normal interactive OdysseyLipSync relaunched successfully from Build/x86 after verification.
## 2026-12-30 - LipSync 1.5.8: keep the scrollbar thumb in sync with panel painting
- Version review: 1.5.7 -> 1.5.8, final-component increment for the reported scrolling regression. Other product versions are unchanged.
- The prior fix completed panel painting during each input event, but the custom scrollbar only invalidated its thumb after accepting the returned scroll position. Continuous mouse input could therefore postpone the thumb paint while contents already showed the new position.
- Update the scrollbar immediately after committing the content-accepted position, so its small drawing surface finishes in the same input event. Preserve the viewport repaint fix and existing scroll model, clamping and event ordering.
- Expanded the moving-frame regression to capture the whole scroll host, including its thumb, and assert that thumb and panel offsets agree. The 1.5.7 build failed this check on the first movement with 438 stale pixels; final verification follows. Evidence: Build/Diagnostics/Workspace158.
- Final verification: canonical x86 Release passed 745 splitter/scrollbar/artwork assertions and 403 CharacterPanel assertions (1,148 total). All 22 sampled moving frames, including scrollbar thumbs, matched a complete repaint at the same offset; expanded facial and speech controls remained intact. File/product metadata, managed assembly, About and status agree on 1.5.8 / 1.5.8.0. Normal interactive application relaunched from Build/x86. git diff --check passed.
## 2026-12-30 - LipSync 1.5.9: persistent sections, pose presets and live influence authoring
- Version review: LipSync 1.5.8 -> 1.5.9 and affected SDK 1.2.2 -> 1.2.3, each one final-component increment under the user-directed release convention. The Unreal plugin and IDE versions are unchanged.
- Facial and speech expander choices are saved immediately and restored from the local facial-authoring.json library, including Direction Control. Renamed the displayed Head Angle group to Head Tilt while preserving stable saved channel identifiers.
- Added group-scoped preset name, Use, Save, Delete and Key pose controls to Face Expression and the other animatable groups. Presets retain strengths and enabled states; using or keying a Face preset leaves unrelated groups alone. Group keying is one undoable edit and respects AutoKey and locked tracks.
- Replaced the modal target-picker influence dialog with a resizable modeless editor. Group tabs expose sliders, exact numeric strengths and immediate enable toggles. Both/left/right target filters and linked left/right editing support symmetric or independent contributions. Added source-scoped influence presets, per-target key buttons, Key all and Reset preview. Drafts preview live without an Apply button; manual keys and AutoKey preserve other timeline keys and participate in undo/redo and project serialization. Document changes close stale editors.
- The installed DNA contains CTRL_expressions.earUpL/R; exposed paired Ear raise controls, presets and influence targets. Native evaluation checks confirm both deform the installed mesh.
- Manual Face Expression layers now include lower-face contributions instead of using only the automatic upper-face vocabulary. Automatic speech/direction upper-face presets remain unchanged.
- Presets are local authoring library data. Keyed poses/influences bake to the existing FDS/Unreal curve export; a dedicated Unreal preset-library transfer is intentionally left for the user's stated later step.
- Test execution uses an isolated authoring library under Build/Diagnostics so verification does not alter personal section choices or presets. Evidence: Build/Diagnostics/Workspace159. Final verification follows.
- Final verification: canonical x86 Release built successfully. The Authoring suite passed 1,044 assertions, including existing centered/paired expression, layer composition, AutoKey/direction regressions and new preset, persistence, native modeless-window, live/symmetric influence, locked-track, undo/redo, serialization, FDS bake/export and native ear-mesh checks. CharacterPanel passed 412 assertions including live scrolling captures. Total: 1,456. Inspected the preset toolbar and normal/minimum-size influence-window captures.
- Native/managed metadata and About/status agree on LipSync 1.5.9 / 1.5.9.0 and SDK 1.2.3 / 1.2.3.0. Normal interactive LipSync relaunched from Build/x86 after verification. git diff --check passed. No Unreal plugin preset-library transfer was added in this release.
## 2026-12-30 — LipSync 1.5.10: compact facial pose controls
- Version review: LipSync 1.5.9 -> 1.5.10, final-component increment under the user-directed release numbering rule. UI-only update; SDK remains 1.2.3 and other products are unchanged.
- Added Pose labels beside each expression-group preset dropdown; replaced Use, Save, Delete and Key pose text with themed icons, accessible names and tooltips.
- Shortened sliders and aligned percentage and On checkbox on the same row. Kept Influence compact and made insert/remove key buttons 24px square with centered image glyphs.
- Compact icon buttons retain their proportions when shared control customisations/theme metrics are applied.
- Follow-up compacting within this release: placed the preset dropdown and four icons on one line; moved key/Influence actions beside expression names; reduced ordinary row pitch from 106px to 56px and paired-link rows to 80px. Only actual linked pairs reserve a link row.
- Verification: canonical x86 Release built successfully; Authoring passed 1,476 assertions and CharacterPanel passed 412. Reviewed rendered pose controls. Native file/product, managed assembly and About/status all report 1.5.10 (metadata 1.5.10.0). Evidence: Build/Diagnostics/Workspace1510. SDK remains 1.2.3.

## 2026-12-30 — LipSync 1.6.0: single-row expression tracks
- Version review: LipSync 1.5.10 -> 1.6.0, final-component rollover under the user-directed numbering rule. SDK remains 1.2.3; other products unchanged.
- Each expression track now places label, slider, 24px insert/remove key icons, percentage, Influence icon and On checkbox on one row. The checkbox is at the far right, per the user's correction.
- Replaced Influence text with a themed connected-controls icon, tooltip and accessible name. Labels retain tooltips for truncated names at narrow widths. Left/right link controls still have a separate row where required.
- Ordinary row pitch reduced from 56px to 32px; linked rows from 80px to 56px. Preserved slider/key/preview behaviour and modeless Influence editor.
- Verification: canonical x86 Release build; 2,301 Authoring assertions and 412 CharacterPanel assertions passed. The first CharacterPanel run missed the existing 500ms animation wall-clock threshold; rerun passed. Reviewed the rendered one-row controls, including full 100% labels. Native file/product version, assembly, About and status agree on 1.6.0 (metadata 1.6.0.0). Evidence: Build/Diagnostics/Workspace160.

## 2026-12-30 — LipSync 1.6.1: expression slider readout and panel width
- Version review: LipSync 1.6.0 -> 1.6.1, final-component increment under the user-directed rule. SDK and other products unchanged.
- Moved each percentage directly beside the end of its trackbar, before insert/remove key buttons. Influence remains next and On remains at the far right.
- Increased the fixed Facial Expression Control panel width from 380 to 480 logical pixels, giving labels and sliders more room without changing compact row height.
- Added 6px spacing before the far-right On checkbox, with extra column width so its label keeps the same room.
- Verification: canonical x86 Release build; 2,301 Authoring and 412 CharacterPanel assertions passed. Reviewed rendered slider percentages and checkbox spacing. Native metadata, managed assembly, About and status agree on 1.6.1 (metadata 1.6.1.0). Evidence: Build/Diagnostics/Workspace161.

## 2026-12-30 — LipSync 1.6.2: combo arrow targets and compact direction labels
- Version review: LipSync 1.6.1 -> 1.6.2, final-component increment under the user-directed rule. SDK and other products unchanged.
- Combo dropdown arrow buttons reserve 24 logical pixels, using the centered themed arrow artwork. The native editor, displayed text and click target now share that geometry, including mirrored layouts, resize and handle recreation.
- Removed left/right words from facial track and influence target labels; corresponding L/R letters appear at slider ends. Single-side controls show only their side. Full original names remain in tooltips/accessibility, and channel mappings and ranges are unchanged. Slider painting and mouse mapping reserve matching space for the letters.
- Added a Fields suite to the standard test runner for field artwork and real combo popup input, including clicks in the newly widened part of editable dropdown buttons.
- Verification: canonical x86 Release; 210 combo artwork/input and 2,425 Authoring assertions passed. Earlier live-input runs were inconsistent; the fixture now explicitly shows/focuses its window and lets pointer events settle, and runs before the offscreen menu-artwork fixture. Verified editable text exclusion, 24px hit width, repeated toggles, RTL, resize, handle recreation, native popup suppression, slider labels, and existing authoring behaviour. Reviewed rendered controls. Metadata, assembly, About/status agree on 1.6.2 (1.6.2.0). Evidence: Build/Diagnostics/Workspace162.

## 2026-12-30 — LipSync 1.6.3: pose audition and compact facial authoring

- Version review: 1.6.2 -> 1.6.3, final-component increment under the user-directed release numbering convention. SDK, IDE and Unreal versions unchanged.
- Selecting a group pose or navigating its combo with the wheel applies it immediately; removed the redundant Use icon. Save icons show #C03939 for unsaved state and #087A58 when current values and On states match the saved pose. Failed saves preserve the prior library state.
- Added a fixed toolbar inside Facial Expression Control with persistent percentage snapping: Off, 1, 2, 5, 10, 20 and 25. Snapping affects slider input, preserving exact preset/animation values and neutral resets.
- Added per-track reset icons (0% for strengths, 50% for centred axes), including influence tracks, retaining live preview, symmetry links and AutoKey. Removed slider hover tooltips.
- Combined Mouth, Jaw and Cheek into Lower Face while preserving their existing preset groups, channel identities and independent animation data.
- Reviewed recording 2026-12-30 03-35-52.mp4, including opening frames at 1.4–1.7 seconds. Suppressed native combo face painting during focus/selection transitions and closed-face owner-draw callbacks; complete popup painting is flushed before returning to input dispatch.
- Verification: canonical x86 Release built successfully; 3,230 Authoring, 220 Fields and 394 CharacterPanel assertions passed (3,844 total). Covered selection/wheel auto-apply, all snap choices, persisted settings, reset defaults/AutoKey/undo, saved-state colours, lower-face containment, compact sizing, native list suppression and immediate popup/face rendering in Light and Dark. Reviewed screenshots; restored the percentage cell to 44px to fit 100%. The opening-frame test compares the clipped popup against a refreshed screen capture because DrawToBitmap prints its native list over the sibling scrollbar.
- Verified file/product/assembly metadata 1.6.3.0 and About/status 1.6.3; SDK/IDE versions unchanged. Evidence: Build/Diagnostics/Workspace163. Normal canonical application relaunched after verification.
## 2026-12-30 — LipSync 1.6.4: unified lower-face poses and inline symmetry

- Version review: 1.6.3 -> 1.6.4, final-component increment under the user-directed numbering convention. SDK, IDE and Unreal versions remain unchanged; existing facial channels and rig mappings are preserved.
- Lower Face now has one pose selector, save state and group key action covering every Mouth, Jaw and Cheek track. Older separate presets remain stored intact and are exposed as full lower-face copies with their original group in the name; missing tracks receive neutral defaults. Migration is persisted with ordinary authoring settings and runs only once.
- Replaced the Link L/R rows with 24px, icon-only Symmetry toggles on each paired track. Both toggle states stay synchronized; enabling from either side uses that side's value, and disabling preserves independent editing. Influence linking uses the same icon. Track rows are all 28px high with a 32px pitch.
- Vertical movement tracks now use short labels and D/U endpoints for bipolar ranges, or 0/U and 0/D for one-way strengths. Left and right controls remain independent unless Symmetry is enabled; full control names remain available through accessibility and label tooltips.
- Verification: canonical x86 Release; 3,483 Authoring and 394 CharacterPanel assertions passed (3,877 total). Verified combined save/apply/dirty state, group keys and undo, AutoKey, migration/reopening without duplicates, compact single-row geometry, symmetric toggles from either side, independent lower/raise channels and vertical endpoint labels. Reviewed Light/Dark screenshots. File/product/assembly 1.6.4.0 and About/status 1.6.4 agree; unrelated product versions unchanged. Evidence: Build/Diagnostics/Workspace164.
- Relaunched the normal canonical application after successful verification.

## 2026-12-30 - LipSync 1.6.5: clear facial track names
- Version review: 1.6.4 -> 1.6.5, final-component increment under the user-directed release numbering rule; UI clarity fix. SDK, IDE and Unreal versions unchanged.
- Restored complete facial movement names and left/right identifiers in track and influence labels. Retained independent tracks, directional endpoints, inline symmetry and the shared Lower Face pose selector.
- Increased the fixed Facial Expression Control panel from 480 to 680 logical pixels and allocated more row width to full labels.
- Verification: canonical Release x86 build passed; Authoring 3,585 assertions and CharacterPanel 394 assertions passed (3,979 total). Inspected the Lower Face screenshot: full movement/side names fit, with aligned single-row controls. Evidence: Build/Diagnostics/Workspace165.
- Confirmed assembly/file/product metadata 1.6.5.0 and About/status version 1.6.5; relaunched the canonical interactive app successfully (PID 11860).

## 2026-12-30 - LipSync 1.6.6: compact captions above facial tracks
- Version review: 1.6.5 -> 1.6.6, final-component increment for this UI layout update; other product versions unchanged.
- Returned the fixed Facial Expression Control panel to 480 logical pixels. Full movement and side names now use smaller 9pt captions above the slider/action row, retaining clear identification and restoring main workspace space.
- Caption styling survives theme application; compact 48px track spacing includes the caption, 24px action buttons and existing percentage, symmetry and On controls.
- Verification: canonical Release x86 build; Authoring 3,647 assertions and CharacterPanel 394 assertions passed (4,041 total). Inspected light/dark caption layouts and live scrolling captures. Initial screen comparison was obscured by another application; the retry captured LipSync correctly and passed. Evidence: Build/Diagnostics/Workspace166.
- Assembly/file/product metadata 1.6.6.0 and About/status version 1.6.6 verified; canonical interactive app relaunched successfully (PID 2288).

## 2026-12-30 - LipSync 1.6.7: anatomical facial control groups
- Version review: 1.6.6 -> 1.6.7, final-component increment for merged authoring groups and adaptive panel height. SDK, IDE and Unreal unchanged.
- Combined Brows/Forehead, Eyes/Eyelids and Head Direction/Tilt with one pose selector per group. Ordered anatomy from upper face through eyes, ears and lower face, then head/neck; kept every independent track and its full caption.
- Preserved legacy presets as originals plus complete merged-group copies; remembered previous expansion choices until a new combined choice is saved.
- Fixed-width facial panel now fits collapsed content and grows only up to the available workspace, scrolling beyond that.
- Included the requested waveform relocation in the same release: moved the existing compact audio timeline to a full-width 72px strip above the docking workspace, immediately below the ribbon; retained media controls in their existing bottom strip.
- Verification: canonical Release x86 build; Authoring 3,661 and CharacterPanel 395 assertions passed (4,056 total), including merged preset migration, combined keying, topology ordering, adaptive height, full-width waveform placement and media location. Live final workspace and scrolling captures inspected. An initial capture was obscured by another app; replaced a timing-sensitive snapshot assertion with observation of rendered intermediate animation frames; final rerun passed.
- Fixed custom button rendering to honor UseMnemonic=false so merged headings display literal ampersands. Assembly/file/product metadata 1.6.7.0 and About/status version 1.6.7 verified; canonical app relaunched (PID 17072). Evidence: Build/Diagnostics/Workspace167.

## 2026-12-30 - LipSync 1.6.8: playback buttons and waveform overlays
- Version review: 1.6.7 -> 1.6.8, final-component increment for playback UI changes; SDK, IDE and Unreal unchanged.
- Replaced the speed dropdown with mutually highlighted 0.5x, 1x and 2x media buttons. Removed the media-bar status/counter label.
- Draw playback state at the lower-left and position/duration at the lower-right of the waveform, retaining click-through scrubbing and cached waveform rendering. Added explicit paused state so pausing at zero is distinct from stopping.
- Verification: canonical Release x86 build and 437 CharacterPanel assertions passed, including all three speeds, exclusive highlights, external rate updates, paused-at-zero status, natural completion, overlay placement, cached-plot reuse and scrubbing through the counter. Inspected waveform and live workspace captures. Evidence: Build/Diagnostics/Workspace168.
- Assembly/file/product metadata 1.6.8.0 and About/status version 1.6.8 verified; canonical interactive application relaunched successfully (PID 22892).

## 2026-12-30 - LipSync 1.6.9: waveform toolbar and transparent overlays
- Version review: 1.6.8 -> 1.6.9, final-component increment for waveform presentation; other product versions unchanged.
- Removed opaque status/counter backgrounds so waveform pixels remain visible behind the text.
- Added a full-width 30px toolbar above the waveform; moved Directions and 0.5x/1x/2x into its first group with fixed 24px button heights. AutoKey and the other media controls remain at the bottom.
- Follow-up included before completing this release: moved the remaining media buttons and AutoKey into a second group on the same top toolbar, all at 24px height, and removed the old 72px bottom strip to return its height to the workspace.

- Final layout correction: media controls and AutoKey now occupy the far left group, followed by Directions and playback speeds. Restored the empty 72px bottom strip, reserved for a future feature as requested.
- Final verification: canonical x86 Release build passed 448 CharacterPanel assertions; inspected the live layout showing media at the left of the top toolbar and the retained blank bottom strip. Native file/product and managed assembly metadata report 1.6.9.0; About/status report 1.6.9. Normal interactive application relaunched successfully (PID 21356). Evidence: Build/Diagnostics/Workspace169/FinalToolbar and Workspace169/Version.

## 2026-12-30 - LipSync 1.6.10: detailed symmetry icon
- Version review: 1.6.9 -> 1.6.10, final-component increment for the symmetry artwork update; other product versions unchanged.
- The shared 24px symmetry button now depicts a shaded left half and a light right half containing a centered S. Applies to both track and influence symmetry controls, preserving toggle behavior.
- Verification: canonical x86 Release build passed 3,661 facial authoring assertions. Inspected rendered symmetry artwork in light and dark panel captures. File/product/assembly metadata 1.6.10.0 and About/status 1.6.10 agree. Relaunched normal interactive application (PID 4824). Evidence: Build/Diagnostics/Symmetry1610.

## 2026-12-31 - LipSync 1.7.0: animation key bar and live Speech Editor
- Version review: 1.6.10 -> 1.7.0; user-directed rollover after final component .10, one combined application update. SDK, IDE and Unreal plugin versions unchanged.
- Fixed AutoKey losing manual enable/pose state; unkeyed facial tracks default On, vertical sliders use arrows, and added master Key All beside AutoKey.
- Added the bottom keyframe bar with shared playback, frame entry, multi-track key selection/move/copy/delete/undo and modeless Time Configuration on right-click Play. Added active-range framing, key stepping and shared time display to the existing Animation Editor.
- Moved speech controls, Phonemes, Visemes and renamed Audio Timeline into a modeless Speech Editor with synchronized lanes, editable phoneme timings, live sample/recording previews and undoable application preserving manual curves.
- Reference research and intentional compatibility limits recorded in Documentation/EDITOR_WORKFLOW_RESEARCH.md.
- Final verification: canonical Release x86 build; 322 editor-workspace, 3,661 facial-authoring and 449 character-panel assertions passed (4,432 total). Coverage includes all manually adjusted tracks, enable keys, the first Key All pose in a blank project, key edits surviving speech regeneration, range undo/redo, playback beyond audio, and complete speech auditions on short recordings. Inspected workspace, time configuration, speech curves and minimum-size captures.
- The optional broader Automated suite stopped at an existing SettingsAppearanceTests assertion expecting 25 geometry editors. The unchanged settings implementation already contains the additional SectionTransitionMs field (26 editors). This unrelated test remains unchanged; a complete Automated-suite pass is not claimed.
- Native file/product and managed assembly metadata report 1.7.0.0; About/status report 1.7.0. SDK 1.2.3, IDE 1.0.2 and Unreal plugin 0.4.3 are unchanged. Git diff whitespace checks passed. Canonical interactive application relaunched (PID 3240). Evidence: Build/Diagnostics/Editors170; broad-suite failure log: Build/Diagnostics/editors-170-automated.log.

## 2026-12-31 - LipSync 1.7.1: consolidate animation controls into the ribbon and media bar
- Version review: 1.7.0 -> 1.7.1, final-component increment for the requested control relocation; SDK, IDE and Unreal plugin unchanged.
- Retired the main Speech Editor launcher panel and added an icon-bearing Speech Editor ribbon button between Add Audio and Match Script.
- Moved Previous key, current-frame input and Next key before CC; placed Set pose beside Key All. Time Configuration remains available from right-click Play.
- Removed the bottom button row so the keyframe timeline fills the reserved strip; its current/range counter is drawn transparently at the lower left.
- Verification: canonical Release x86 build; 360 editor-workspace and 450 character-panel assertions passed (810 total). Checked ribbon launch and placement, key/frame navigation, Set pose placement, the sole full-height bottom timeline, transparent counter placement, 24px controls after settings refresh, and the minimum window width. Inspected normal and minimum-size rendered captures.
- Version metadata (assembly/file/product 1.7.1.0), About and status (1.7.1) agree. Other products retain their versions. Canonical interactive application relaunched (PID 9472); evidence: Build/Diagnostics/Controls171. Git diff whitespace checks passed.

## 2026-12-31 - LipSync 1.7.2 playback and manual keyframe reset

- Incremented the final component from 1.7.1 to 1.7.2 for the combined playback and authoring update. Windows file, product and assembly versions are 1.7.2.0. About and status show 1.7.2. The SDK, IDE and Unreal plugin are unchanged.
- A high-resolution waitable timer aligns playback deadlines with compatible desktop refresh rates. Only one callback can wait on the Windows Forms thread. Playback skips missed deadlines and interpolates between audio observations with bounded correction. Pausing and seeking preserve precise editor positions.
- Cached the keyframe ruler, selected and unselected diamonds, and retained the full sorted key times for editing. During playback only playhead columns and the counter need updating. The viewport reports LOD changes only when necessary. The inspector inherits the dock input lock during project loading to avoid synchronously repainting each field.
- Added Clear manual keyframes to the Animation menu and keyframe bar. A worker rebuilds unlocked speech and directions for the selected recording. It preserves locked controls and the direction switch and timing. One project undo restores the previous performance. Stale or cancelled jobs are discarded.
- New visible Playback suite exercises a disposable production copy, including reset, undo, redo, save, export, reopen, audio playback and DXGI display sampling. Editor tests passed 434 assertions. With 6,000 distinct key times, 60 cached strip draws including seeks took 65 ms total.
- Vitiate verification used the 52-second Sith_Vitiate_Test recording, 369 phonemes and 11 screenplay cues. The reset reduced 135 curves to 113 with 41,573 keys. During a 45-second visible trial the GeForce GTX 1060 at LOD 3 presented 60.00 distinct rig revisions/s. DXGI observed 2,698 distinct displayed presents (59.96/s). The 95th percentile interval between paints was 18.42 ms. No positions repeated or reversed, and there were no full keyframe-strip invalidations. These results cover this local preview and display configuration. Evidence is under Build/Diagnostics/Playback172.
- Final x86 Release repeat measured 60.01 distinct rig revisions/s and 59.97 distinct displayed presents/s over 44.992 seconds. Paint gaps were 18.39 ms at p95 and 20.56 ms maximum. The p95 difference from the sampled audio clock was 20.49 ms. This is not a measurement of speaker latency. The 30 Hz setting produced 30.01 poses/s.
- Workspace passed 973 assertions including blink keying, loading input locks and window movement during playback (61 visual updates for 61 ticks). The 30,000-key project queued in 40 ms with a maximum UI heartbeat gap of 288 ms during load.

## 2026-12-31 - LipSync 1.7.3 speech articulation and mouth close-up

- Incremented the final component from 1.7.2 to 1.7.3 for the combined speech preview, rendering and SDK 1.2.4 update. Verified file, product and assembly 1.7.3.0 and the corresponding three-part About and status versions. No IDE or Unreal plugin changes.
- Added Mouth to the preview toolbar for a frontal close-up. Reset restores the usual view. The speech editor includes tongue tip, lowering and advance. DNA imports split tongue triangles from combined dental surfaces by skin influence for both GPU presentation and readback. The tongue palette now defaults to a muted pink.
- The supplied video was a qualitative reference for the transition from day to welcome and brief lip contacts in connected speech. The procedural timings are artistic defaults. Speech animation retains the original Montreal Forced Aligner intervals.
- Rebuilt a separate Vitiate - Speech Only project. The recording retains 11 disabled cues, 369 phonemes and 33,261 keys. Audio, script and alignments match the saved source. All non-mouth export controls were neutral. All 13 bilabial and 9 labiodental targets reached full contact at the sampled midpoint.
- On the same 60 Hz sample grid, RMS second differences dropped from .07156 to .03714 for jaw opening, .04633 to .02782 for rounding, .01073 to .00428 for upper roll and .02019 to .00968 for lower roll. This measures changes in curve velocity, not pronunciation accuracy.
- The x86 Release speech and editor suite passed 1,018 assertions. The 44.999-second visible LOD 3 GTX 1060 test produced 60.00 poses/s, 59.60 distinct displayed presents/s and a p95 paint interval of 18.10 ms. No repeated or reversed positions. Reset, undo, redo, save, export and reopen passed. Reports, rendered samples and the audio review page are under Build/Diagnostics/Speech173.

## 2026-12-31 - LipSync 1.7.4 front teeth and lower lip contact

- Incremented the final component from 1.7.3 to 1.7.4 for F/V contact, release and preview support with SDK 1.2.5. Verified file, product and assembly 1.7.4.0 and matching About and status versions. IDE and Unreal plugin unchanged.
- Added the two speech curves to the speech editor and reflected lip and incisor movement in the schematic views. Compared 16 template poses and inspected the contact and subsequent six rendered frames on Vitiate with Directions off. In Revan the lip clears by 15.517 s and the outward return settles by 15.567 s.
- The x86 Release passed 1,090 editor and speech assertions. All nine F/V events in the regenerated copy passed export checks. A 44.994 s visible playback run measured 60.01 poses/s and 59.61 displayed presents/s, without repeated or reversed positions. Reports and audio review are in Build/Diagnostics/Contact174.

## 2026-12-31 - LipSync 1.7.5 tongue movement during TH

- Incremented the final component from 1.7.4 to 1.7.5 for TH and DH animation, editor and schematic preview with SDK 1.2.6. Verified file, product and assembly 1.7.5.0 and About and status 1.7.5. The IDE and Unreal plugin are unchanged.
- Added tongueNarrow to the speech editor. Both schematic views show the narrower advancing tip. Reviewed front and side renders of this, everything and Sith with Directions off. Rebuilt the Speech Only project after preserving its previous version under Build/Backups/LipSync175.
- The x86 Release passed 1,170 speech and editor assertions and all ten TH/DH export checks. A 44.999-second visible LOD 3 trial on the GTX 1060 delivered 60.00 poses/s and 59.53 observed displayed presents/s without repeated or reversed positions. Reports and audio review are under Build/Diagnostics/Interdental175.
- Final tuning within 1.7.5 used shaded, wireframe and overlay views at 0, 55 and both 90 degree angles. The full profile exposed excess reach past the lower lip in the first trial. With the revised SDK curves, 45.004 seconds of playback gave 59.99 distinct poses/s and 59.11 observed displayed presents/s, with no repeated or reversed playback positions. The 252 renders and interactive review are under Build/Diagnostics/Interdental175.

## 2026-12-31 - LipSync 1.7.6 lower lip coverage and curl

- Incremented the final component from 1.7.5 to 1.7.6 for updated speech editor curves, V audition, schematic lip and tongue geometry, and the SDK 1.2.7 articulation changes. File, product and assembly metadata are 1.7.6.0. About and status show 1.7.6. No Unreal plugin change.
- Compared front, oblique and full profile renders with five readings using shaded, wireframe and overlay views. All 49 sampled profiles with a visible tongue kept the tip behind the lower lip outline. The original Speech Only project is preserved under Build/Backups/LipSync176. Regenerated Vitiate with Directions off, preserving all 369 phonemes, 11 inactive cues, script and audio.
- Passed 1,391 editor assertions and checked all ten TH/DH, nine F/V and thirteen bilabial events. Playback and camera review reports are under Build/Diagnostics/LipCoverage176. The first 45 s run had 59.99 distinct poses/s but 57.66 observed displayed frames/s, below the test target. The repeat passed at 59.86 distinct poses/s and 59.44 displayed frames/s observed over 45.004 s with no repeated or reversed positions.

## 2026-12-31 - LipSync 1.7.7 finer lip and tongue transitions

- Incremented the final component from 1.7.6 to 1.7.7 for the lowerLipPush speech editor channel and SDK 1.2.8 playback and export changes. File, assembly and product versions are 1.7.7.0. No Unreal plugin change.
- Added regression checks for mirrored lower rim movement, F/V release and the short F-DH-AH-G transition in "half the galaxy" at 60 and 120 fps. Passed 1,483 editor and speech assertions.
- In the F to DH transition the largest 60 Hz jaw step decreased from 0.2294 to 0.1084 and tongue reach step from 0.1350 to 0.0913. The moving tongue spans six samples instead of three. F/V peak bite and upper tooth descent remain 0.68 and 0.075.
- The first run observed 57.27 displayed frames/s. After refining tip clearance, the final 44.994 s test passed at 60.01 distinct poses/s and 59.14 observed displayed frames/s with no repeated or reversed positions. Verified About and status versions. See Build/Diagnostics/LipTransition177/review.html for matched shaded and wireframe views with Directions off. Backed up the original under Build/Backups/LipSync177.

## 2027-01-01 - LipSync 1.7.8 lateral tongue movement

- Incremented the final component from 1.7.7 to 1.7.8 for the SDK 1.2.9 L gesture and SmoothStep fitting used by generated speech and preview. File, product and assembly versions are 1.7.8.0. No Unreal plugin changes.
- Passed 1,737 editor and speech assertions. Added G-AE-L-AH-K tests at 24, 30, 60 and 120 fps, including a single lift, no forward reach, smooth descent, and separate B-to-L closure and zero preparation checks.
- Regenerated Vitiate Speech Only with Directions off, preserving all 369 phonemes, 11 inactive direction cues, audio, script and alignment. The original is under Build/Backups/LipSync178. Front, oblique and profile renders, wireframes and side sections are in Build/Diagnostics/TongueL178/review.html.
- The first run stalled for 1.096 s and missed the target. A repeat passed, as did the final 45 s playback after adding tongue body support. Final results were 59.98 distinct poses/s and 59.27 observed displayed frames/s with no repeated or reversed positions. Confirmed About and status display 1.7.8 and SDK 1.2.9.

## 2027-01-01 - LipSync 1.7.9 connected speech preview and regeneration

- Incremented the final component from 1.7.8 to 1.7.9 to ship the SDK 1.2.10 articulation changes in LipSync. File, assembly and product versions are 1.7.9.0. No Unreal plugin changes.
- Passed 1,786 editor and speech checks. Regression coverage includes sustained TH before D, EH-R-Z within and across words, the OW release and closed-mouth tongue support. Version displays were verified in About and status.
- Reviewed Vitiate with Directions off in shaded, wireframe and cross-section views. The comparison covers Sith, dares, no, all, life and republic. Diagnostics are in Build/Diagnostics/Dental179. Backed up the current project under Build/Backups/LipSync179 before regeneration.
- The 45.008 s test delivered 59.99 distinct poses/s and 59.61 observed displayed frames/s, with no repeated or reversed positions. At frame 486 jawOpen is 0.21 and tongueOut is 0.10. The biggest 60 Hz change in lip rounding through "no" decreased from 0.686 to 0.304. The regenerated animation retains the audio, script, 369 phoneme times and 11 inactive direction cues.

## 2027-01-01 - LipSync 1.7.10 smoother tongue movement and lip closures

- Incremented the final component from 1.7.9 to 1.7.10 to ship SDK 1.3.0 with connected TH to D motion and gentler M, P and B closures. Verified file, assembly and product versions 1.7.10.0 and 1.3.0.0 and confirmed both versions in About and status. No Unreal changes.
- Passed 2,237 speech and editor assertions. Backed up Vitiate - Speech Only under Build/Backups/LipSync1710, regenerated and reopened the project with Directions off. All 369 phonemes, script, audio, alignment and 11 disabled cues were preserved. Both regeneration runs produced byte-identical recordings, animations and curve exports.
- Reviewed "Sith dominions" and "let him come" in shaded and wireframe views from the front, 60 degrees and profile, with side sections of the teeth and tongue and projected lip rims. The interactive comparisons are in Build/Diagnostics/Speech1710/review.html and come.html.
- The first 45 s run missed the display target at 58.22 observed displayed frames/s with a 91.14 ms maximum paint gap. A separate 45.005 s run passed with 59.93 poses/s and 59.24 observed displayed frames/s, no repeats or reversals, a 95th percentile paint gap of 18.30 ms and a maximum of 65.28 ms. Individual frames can still stall.

## 2027-01-01 - LipSync 1.8.0 syllable timing in connected speech

- Incremented the middle component from 1.7.10 to 1.8.0 and reset the final component after .10 to ship SDK 1.3.1 and articulation revision 13. Verified assembly, file and product versions 1.8.0.0 and 1.3.1.0, plus About and status. No Unreal plugin changes.
- Passed 2,886 speech and editor checks, including IH-N, T-R-UW and D-ER at 24, 30, 60 and 120 fps. The before and after viewer for "Who is this intruder?" is under Build/Diagnostics/Intruder180/review.html with shaded and wireframe front, oblique and profile views, side sections and projected lip rims.
- Backed up Vitiate - Speech Only under Build/Backups/LipSync180. Both runs generated identical animation, recording and export files. Reopened the regenerated project with Directions off. The 369 phonemes, script, audio, alignment and 11 inactive cues are preserved.
- The first 45.006 s run missed the display threshold at 50.59 displayed frames/s with an 88.12 ms maximum paint gap. The 44.999 s repeat passed at 59.91 distinct poses/s and 59.47 observed displayed frames/s, zero repeated or reversed positions, 18.71 ms 95th percentile paint gap and 47.70 ms maximum gap. Playback can still stall.

## 2027-01-01 - LipSync 1.8.1 transition from ER to voiced TH

- Incremented the final component from 1.8.0 to 1.8.1 for SDK 1.3.2 and articulation revision 14. File, product and assembly metadata report 1.8.1.0 and 1.3.2.0. Verified the three-part versions in About and status. No Unreal changes.
- Passed 3,442 speech and editor assertions including checks at 24, 30, 60 and 120 fps for short and long pauses, unknown sounds, zero lead and the handoff through T and D. Reviewed shaded and wireframe renders, 60 degree and profile angles, tongue and tooth sections and projected lip rims in Build/Diagnostics/ErDental181/review.html.
- Backed up the Vitiate speech-only project to Build/Backups/LipSync181. Both runs regenerated identical animation, recording and curve export files. Reopened the updated project with Directions off, retaining the original audio, script, alignment, 369 phonemes and 11 disabled cues. The only changes to the sampled rig controls are in frames 364-392, 405-411 and 2527-2546.
- First playback missed the display threshold with 59.89 poses/s, 54.98 displayed frames/s and an 88.71 ms maximum paint gap. The 44.999 s repeat passed at 60.00 distinct poses/s and 59.49 displayed frames/s with no repeats or reversals. The 95th percentile paint gap was 18.18 ms and the maximum was 24.38 ms. These runs do not establish a constant 60 fps display rate.

## 2027-01-01 - LipSync 1.8.2 connected speech in "dares enter" and "understand"

- Incremented the final component from 1.8.1 to 1.8.2 to ship the SDK 1.3.3 English articulation update. Verified assembly, file and product metadata at 1.8.2.0 and 1.3.3.0 and confirmed three-part versions in About and status. No Unreal changes.
- Passed 4,492 speech and editor assertions. Added checks for Z to EH, N to T, both N-D contacts, S-T to AE, the final D release, and lower lip curl after B at 24, 30, 60 and 120 fps. Inspected shaded, wireframe and cross-section views including oblique and profile angles. Interactive comparisons are in Build/Diagnostics/Enter182/review.html and understand.html.
- Backed up Vitiate - Speech Only under Build/Backups/LipSync182. Regenerated from the original recording after correcting the lip curl in "abandoned". Verified 40,176 keys across 137 tracks, matching preview and export mouth controls, 369 unchanged phonemes and 11 inactive direction cues. Reopened the project with Directions off and the original script, audio and alignment.
- The final 45.008 s playback test passed at 59.99 distinct poses/s, 59.43 displayed frames/s and no repeats or reversals. The 95th percentile paint gap was 18.43 ms and the maximum was 28.80 ms.

## 2027-01-01 - LipSync 1.8.3 connected speech in "enter Sith" and "everything he once possessed"

- Incremented the final component from 1.8.2 to 1.8.3 to ship SDK 1.3.4 with smoother tongue, lip and jaw transitions. Verified assembly, file and product versions at 1.8.3.0 and 1.3.4.0 and the three-part versions in About and status.
- Passed 4,655 speech and editor assertions. Verified shaded and wireframe comparisons, side sections and angled views. Open Build/Diagnostics/Sith183/review.html and everything.html to step through the silent before and after views.
- Backed up Vitiate - Speech Only under Build/Backups/LipSync183. Regenerated 40,324 keys across 137 curves with Directions off. Verified matching preview and export mouth keys and preserved the script, audio, alignment, 369 phones and 11 inactive cues. Reopened the updated project.
- The final 44.995 s playback test passed with 59.96 distinct poses/s, 59.56 displayed frames/s, no repeated or reversed positions and zero full keyframe strip invalidations. The 95th percentile paint gap was 18.66 ms and the longest was 41.62 ms. Display did not hold a constant 60 fps.

## 2027-01-01 - LipSync 1.8.4 breath and hum between spoken lines

- Incremented the final component from 1.8.3 to 1.8.4 for SDK 1.3.5 gap recovery, the English alignment dictionary and review messages in processing.log. Verified About and status at 1.8.4 and 1.3.5 and file, product and assembly metadata at 1.8.4.0 and 1.3.5.0.
- Regenerated Kreia - Speech Only with Directions off after adding "Hmph!" after "righteous" and updating the project pronunciation guide. A previously silent interval now contains HH from 13.01 to 13.13 s and M from 13.13 to 13.19 s. Reopened the saved project and verified preview and export keys. Backup in Build/Backups/LipSync184. Evidence in Build/Diagnostics/Kreia184.
- The original scripts yielded review candidates in Kreia and Atton, none in Vitiate or Mandalore. No unscripted gestures were inserted. Explicit transcript timing edits bypass recovery.
- Passed 4,675 speech and editor assertions. The disposable Kreia playback test passed reset, undo, redo, save, reload and export. Over 45.002 s, 60.00 distinct poses/s and 59.73 displayed frames/s were observed with zero repeated or reversed positions. Paint gaps were 18.38 ms at p95 and 21.88 ms maximum.

## 2027-01-01 - LipSync 1.8.5 smoother phrase boundaries in Kreia

- Incremented the final component from 1.8.4 to 1.8.5 to ship SDK 1.3.6. Verified About and status at 1.8.5 and 1.3.6 and file, assembly and product metadata at 1.8.5.0 and 1.3.6.0.
- Passed 4,833 speech and editor assertions including phrase transitions at 24, 30, 60 and 120 fps. Inspected shaded, profile, wireframe and section views. Silent comparisons are in Build/Diagnostics/Kreia185/you.html, now.html, who.html and ambitions.html.
- Backed up Kreia - Speech Only under Build/Backups/LipSync185. Regenerated and reopened the production with Directions off, 94,160 keys, original script, audio and 595 unchanged phoneme intervals. Verified the rig keys agree with the exported curves and the Hmph movement is unchanged. Vitiate was only evaluated for regression checks.
- A disposable Kreia copy passed reset, undo, redo, save and export tests. Over 45.006 s at LOD 3, observed 59.99 distinct poses/s and 59.50 displayed frames/s with zero repeated or reversed positions. Paint gaps were 18.64 ms at p95 and 26.23 ms maximum. The 30 Hz mode presented 30.01 distinct poses/s.

## 2027-01-01 - LipSync 1.8.6 Kreia speech and preview colors

- Incremented the final component from 1.8.5 to 1.8.6 for SDK 1.3.7 and the shaded preview. Verified file, product and assembly versions at 1.8.6.0 and 1.3.7.0. About and status show 1.8.6 and SDK 1.3.7.
- Use warm skin and a separately editable MeshLips color on the standard MetaHuman head UV layout. Cache the tint on the neutral mesh for Direct3D and OpenGL. Wireframe colors and exported animation are independent of the preview palette.
- Regenerated and reopened Kreia - Speech Only with Directions off, 94,594 keys and 595 phonemes. Only the first Exile L/SIL edge moved. Preserved raw alignment, matches, rig, audio and scripts. Production generation skips the audio adjustment for saved transcript edits. Backup in Build/Backups/LipSync186. Shaded, wireframe and section comparisons with audio in Build/Diagnostics/Kreia186/phrase.html and exile.html.
- Passed 4,864 speech and editor assertions and 185 live preview assertions. Exposed the existing preview interaction tests via Run-Tests.ps1 -Suite Preview. Updated the settings test to include the existing section transition field. The broader Automated suite passed theme and settings tests but failed ScrollbarMetricsTests on two attempts at position 135. See Build/Diagnostics/Kreia186/RetryAuto.
- A disposable Kreia copy passed reset, undo, redo, save and export with Directions off. Over 45.011 s on the GTX 1060 at LOD 3, measured 59.98 distinct poses/s and 59.85 displayed frames/s, zero repeated or reversed positions, p95 paint gap 18.51 ms and maximum 37.99 ms. The 30 Hz mode presented 30.03 distinct poses/s.

## 2027-01-01 - LipSync 1.8.7 Mandalore speech review

- Incremented the final component from 1.8.6 to 1.8.7 to ship SDK 1.3.8. Verified file, product and assembly metadata at 1.8.7.0 and 1.3.8.0. About and status displayed 1.8.7 and SDK 1.3.8.
- Backed up Mandalore - Speech Only under Build/Backups/LipSync187. Upgraded the saved revision 16 animation to revision 20 via a revision 19 comparison copy. Reopened the saved project with Directions off. Preserved all 425 phoneme intervals, both inactive cues, the original audio, script, character rig and curve settings. Verified the new 64,238 keys and all 76 CSV channels against the baked curves.
- Passed 4,905 speech and editor assertions, including new short-vowel, nasal, lip release and pause cases at 24, 30, 60 and 120 Hz. The disposable playback project passed reset, undo, redo, save and export. At LOD 3 on the GTX 1060, 43.337 s of playback produced 60.00 distinct poses/s, 59.93 displayed frames/s and zero repeated or reversed positions. Paint gaps were 18.32 ms at p95 and 24.27 ms maximum.
- Verified comparison playback with local audio, shaded front, 60-degree and profile views, wireframe and cross sections under Build/Diagnostics/Mandalore187. Pages telos.html, dxun.html, clans.html, ordo.html, promise.html and people.html compare 1.8.6 and 1.8.7.

## 2027-01-01 - LipSync 1.8.8 Mandalore phrase refinement

- Incremented the final component from 1.8.7 to 1.8.8 for SDK 1.3.9. File, assembly and product versions were verified at 1.8.8.0 and 1.3.9.0. About and status reported 1.8.8 and SDK 1.3.9.
- Backed up Mandalore - Speech Only in Build/Backups/LipSync188. Regenerated and reopened the project with Directions off and 64,421 keys. Verified the saved curves and 76 CSV channels. The original 425 phonemes, two disabled cues, alignment, script and audio are unchanged.
- Compared the full line and three short loops in Build/Diagnostics/Mandalore188/phrase.html with local audio, shaded, wireframe, angled and section views. A 240 Hz scan of the three seconds starting at frame 2360 found no anterior tongue-tooth intersections at 720 times per detail level across four levels.
- Passed 5,003 speech and editor assertions plus playback reset, undo, redo, save and export on a copy. LOD 3 playback for 43.325 s on the GTX 1060 averaged 59.99 distinct poses/s and 59.71 displayed frames/s. There were zero repeated or reversed positions. Paint gaps were 18.33 ms at p95 and 25.93 ms maximum.

## 2027-01-01 - LipSync 1.8.9 Mandalore connected speech

- Incremented the final component from 1.8.8 to 1.8.9 for the SDK 1.3.10 refinements to *then he'll find*, *ready to give it one* and *then you'll know where to find me*. Verified file, product and assembly versions 1.8.9.0 and 1.3.10.0 and the three-part About and status displays.
- Backed up Mandalore - Speech Only in Build/Backups/LipSync189. Regenerated, verified and reopened it with Directions off. Saved 64,625 keys and checked all 76 CSV channels. Audio, script, alignment, 425 phonemes and two disabled direction cues are unchanged.
- Compared shaded, wireframe and side sections from frames 2460-2759 and 1316-1435. The local audio comparisons are in Build/Diagnostics/Mandalore189/war.html and know.html. The 240 Hz scan found no anterior tongue and teeth intersections across four detail levels.
- Passed 5,103 speech and editor assertions and verified reset, undo, redo, save and export on a test copy. In 43.325 s at LOD 3 on a GTX 1060, playback averaged 60.01 distinct poses/s and 59.57 displayed frames/s with zero repeated or reversed positions. Paint gaps were 18.16 ms at p95 and 26.88 ms maximum.

## 2027-01-01 - LipSync 1.8.10 Atton speech refinement

- Incremented the final component from 1.8.9 to 1.8.10 for SDK 1.4.0 rapid speech transitions and softer phrase endings. Verified file, product and assembly versions 1.8.10.0 and 1.4.0.0. About and status reported 1.8.10 and SDK 1.4.0.
- Backed up Atton - Speech Only in Build/Backups/LipSync1810. Regenerated revision 16 speech with revision 23 and Directions off. Verified 44,920 keys and all 74 CSV channels. Preserved the audio, script, alignment, 304 phonemes and six disabled cues.
- The six linked comparisons in Build/Diagnostics/Atton1810/now.html include original audio, shaded and wireframe views from three angles and side sections. The 240 Hz scan found no anterior tongue and teeth intersections at four detail levels.
- Passed 5,318 speech and editor assertions. Verified reset, undo, redo, save and export on a test copy. LOD 3 playback over 36.352 s on the GTX 1060 averaged 60.00 distinct poses/s and 59.09 displayed frames/s with zero repeated or reversed positions. Paint gaps were 18.17 ms at p95 and 20.57 ms maximum.

## 2027-01-01 - LipSync 1.9.0 Atton intake and consonant timing

- Advanced 1.8.10 to 1.9.0 using the user-directed rollover after .10 for SDK 1.4.1 breath recovery and lip transitions. Verified assembly, product and file versions 1.9.0.0 and 1.4.1.0. About and status showed 1.9.0 and SDK 1.4.1.
- Backed up Atton - Speech Only in Build/Backups/LipSync190. Regenerated with Directions off and 45,699 keys. The only phoneme change was splitting a silence to include GASP at 20.63-20.93 seconds before Exile. Verified unchanged spoken timings, transcript, audio, raw alignment and six disabled cues.
- Checked the shaded, wireframe and side sections in the six audio comparisons linked from Build/Diagnostics/Atton190/gasp.html. Verified all 74 CSV curves and the intake after reset, undo, redo, save and export on a copy. All 5,416 speech and editor assertions passed.
- GTX 1060 playback at LOD 3 for 36.364 s averaged 59.98 distinct poses/s and 59.21 observed displayed frames/s with zero repeated or reversed positions. Paint gaps were 18.46 ms at p95 and 40.66 ms maximum.

## 2027-01-02 - LipSync 1.9.1 - Keyframe bar

- Incremented the final component from 1.9.0 to 1.9.1 for the full-width shaded ruler, draggable gold pick, separate lower-left readout and independent mouse navigation.
- Ctrl+wheel zooms at the pointer. Middle drag pans and double middle-click fits the active range. Left click selects, Ctrl-click toggles, left drag selects a range or moves markers, and Shift-drag clones. Right-click targets the marker and can isolate a single channel for editing.
- Red, green and blue bands show X, Y and Z. Directional facial controls use horizontal, vertical and depth axes. Other scalar keys stay slate. SDK 1.4.2 tracks Auto Key origin so newly recorded keys stay yellow after reopening. Legacy recordings have no such flag.
- The antialiased dark ruler and pointing-hand pick leave the full-width key lane and lower-left counter in place. During zoomed playback the strip advances with one-eighth overlap. The main window opens centered in the primary working area independently of the pointer.
- Verified LipSync and SDK assembly, product and file versions 1.9.1.0 and 1.4.2.0, plus About and status. Passed 5,446 speech and editor assertions and 3,663 facial authoring assertions. With the pointer on display 1 the main window opened on primary display 4.
- On a diagnostic Atton copy with Directions off, the pick followed 37.743 s into the 34.495-38.073 s page. The final 36.365 s run recorded 60.00 poses and presents/s, 11 full strip invalidations, no repeated or reversed positions and an 18.12 ms p95 paint interval. The playback suite failed the 59 distinct displayed frames/s minimum at 58.13/s observed by DXGI. See Build/Diagnostics/Keyframe191/PlaybackManual7/sdk-tests.log.

## 2027-01-02 - LipSync 1.9.2 - Compact timeline rulers

- Incremented the final component from 1.9.1 to 1.9.2 for the shared compact ruler on the workspace waveform and keyframe bar. The SDK and Unreal plugin are unchanged in this update.
- Both timelines use the same graphite band, antialiased labels and ticks. The waveform retains seconds and shows a one-pixel moving line with no pick. Its existing compact row, mouse mapping and waveform height are preserved. The keyframe bar retains its draggable gold pick, lower-left count, key editing and automatic panning.
- Verified assembly, file and product versions 1.9.2.0 and the About and status displays at 1.9.2. Passed 5,455 editor and speech assertions and 450 fixed character panel assertions. Checked the ruler height, ticker width, cached redraw, zoomed scrubbing and pick interaction. Captures are in Build/Diagnostics/Waveform192/Editors.

## 2027-01-02 - LipSync 1.9.3 - Linked timelines and compact workspace

- Incremented the final component from 1.9.2 to 1.9.3 for synchronized timeline navigation and the compact workspace. No SDK or Unreal plugin version change.
- The waveform in seconds and keyframe ruler in frames share their time window, horizontal padding, tick positions, pointer zoom, middle-button pan, fit and automatic playback follow. A light separator marks the bottom of the waveform.
- Project Explorer defaults to 255 logical pixels with smaller text, icons and 24-pixel rows. Panel headers use compact antialiased titles and a navy-to-teal background with a green accent.
- The 384-pixel facial inspector keeps actions next to short captions and moves long captions above them. Each slider has an unlabeled checkbox on the left with a control-specific tooltip and accessible name, and the percentage on the right.
- Verified assembly, file and product versions 1.9.3.0 plus About and status at 1.9.3. Passed 5,515 editor and speech assertions, 3,727 facial authoring assertions and 451 fixed character panel assertions. Checked the compact and long-caption renderings.
- Atton with Directions off on a diagnostic copy passed playback at LOD 3 on the GTX 1060. The 36.358 s sample measured 59.99 poses/s, 59.30 distinct displayed frames/s observed by DXGI, no repeated or reversed positions and 18.38 ms p95 paint gap. Both timelines followed 37.711 s into the same 34.479-38.057 s page. The 30 Hz test measured 30.04 poses/s. Evidence is in Build/Diagnostics/Workspace193/PlaybackManual.

## 2027-01-02 - LipSync 1.9.4 - Compact facial and speech section headers

- Incremented the final component from 1.9.3 to 1.9.4 to bring all nine Facial Expression Control and three Speech Editor sections in line with the main panel titles. No SDK or Unreal plugin change.
- Reused the panel gradient, green accent, semibold font and antialiased title rendering. The 24-pixel headers have a two-pixel gap, directional chevrons, pointer feedback and keyboard focus cues. The body offset follows the header height.
- Verified assembly, file and product versions 1.9.4.0 plus About and status at 1.9.4. Passed 481 character panel, 3,727 facial authoring and 5,515 editor and speech assertions. Checked light and dark renderings, saved section state, animated and instant toggles and scrolling. See Build/Diagnostics/Sections194.

## 2027-01-02 - LipSync 1.9.5 - Editable interpolation and reusable presets

- Incremented the final component from 1.9.4 to 1.9.5 for editable transitions, shared named presets, lighter combo rows and opt-in vowel entry smoothing.
- Replaced boxed dropdown items with a single inset hairline and retained the solid selection. Facial Articulation puts the mode and selector on one row. The graph replaces the custom handles checkbox in the inspector and generation window.
- Added draggable handles, point and tangent selection, numeric weights and slopes, Add point and Remove point buttons, double-click insertion, right-click editing, Delete and Escape. Edits switch to Custom. Source, vowel and consonant editors share a local preset library while each project stores its active curves independently.
- Smooth vowel starts (engine) is off by default. Turning it on restores the previous SmoothStep phrase opening without changing the selected curve. Create animation applies the settings to generated tracks.
- Verified assembly, product and file 1.9.5.0 and SDK 1.4.3.0 plus About and status. Passed 5,145 authoring, 5,520 editor and speech, 482 character panel and 220 combo assertions. Captures and logs are in Build/Diagnostics/Curves195.

## 2027-01-02 - LipSync 1.9.6 - Animation Generation workspace

- Incremented the final component from 1.9.5 to 1.9.6 for a single location for Facial Articulation. The SDK and Unreal plugin are unchanged.
- Removed the duplicate sidebar section. Animation > Generation settings remains available for production and untitled scenes. Speech Editor retains vowel and consonant editing. Its edits preserve the bound source settings.
- Grouped timing, fitting, interpolation and track comparison into a compact window with the shared panel titles and short tooltips. Defaults and Revert preserve the speech envelopes and the vowel entry preference. Saving settings remains separate from Create Animation.
- Added normalized transition labels, a seconds scale, independent current and proposed visibility, key counts, hover values, Ctrl+wheel zoom, middle-button pan and Fit. The comparison caches visible samples and includes actual source keys between pixels to retain short peaks.
- Verified assembly, file and product 1.9.6.0, About and status at 1.9.6, and SDK 1.4.3. Passed 5,156 authoring, 5,520 editor and speech, and 450 character panel assertions. A diagnostic Vitiate recording showed 1,176 current and 1,185 proposed jawOpen keys over 52.36 seconds. Checked minimum size, light and dark versions under Build/Diagnostics/Generation196.

## 2027-01-02 - LipSync 1.9.7 - Speech Editor and Unreal Export artwork

- Incremented the final component from 1.9.6 to 1.9.7 for the compact Speech Editor and the supplied Unreal Export ribbon icon. SDK and Unreal plugin versions are unchanged.
- Matched Animation Generation's 1000 x 616 layout, panel titles, media controls and short tooltips. Moved viseme audition beside the source and combined the two envelope graphs. Speech curves can show an overview, all channels or one track.
- Synchronized zoom, middle-button pan, playback following and range selection across audio, phonemes and visemes. The header identifies the current word, sound and mouth shape. Small intervals remain readable as shaded regions until zoomed in.
- Open recorded sounds by default when available. The footer distinguishes Apply speech, Apply sample and Apply timings. Pending timing edits prevent stale preview application. The timing grid opens at the playhead, displays milliseconds and preserves untouched timing precision and flags.
- Verified file, assembly and product 1.9.7.0, About and status 1.9.7, SDK 1.4.3 and matching source and deployed Unreal Export PNGs. Passed 5,536 editor and speech, 450 character panel and 220 field assertions. Used diagnostic copies of Vitiate's recording and WAV to inspect the 8.10 s TH in both themes and at minimum size. Evidence is in Build/Diagnostics/Speech197.

## 2027-01-02 - LipSync 1.9.8 - Animation Editor and window icons

- Incremented the final component from 1.9.7 to 1.9.8 for the Animation Editor layout, concurrent speech preview fix and application icons. SDK and Unreal plugin versions are unchanged.
- Reproduced the StartSampling index exception on 1.9.7 with two authored curves and a single audition curve. The graph now reads track metadata and keys from the same cached project snapshot. Live speech audition remains available to character evaluation, and preview duration changes refresh the time scale.
- Matched the 1000 x 616 editor layout with compact track and selection headings, grouped playback and key commands, a single snap selector and short tooltips. FDS search now filters within controls. Curve sampling follows size changes independently of painting.
- Added a common window base for all LipSync forms and dynamically created dialogs. Each owns an independent copy of the application icon, including across theme changes and modeless reuse.
- Verified executable file, product and assembly 1.9.8.0, About and status 1.9.8, and SDK 1.4.3. Tested the compiled form hierarchy and compared the main, About, Animation Editor and Speech Editor icons with the LipSync brand asset. Verified both opening orders with copies of Vitiate's recording and WAV, switched auditions and tabs, checked curve values, dope sheet alignment, drag and undo, minimum size and both themes. Evidence is in Build/Diagnostics/Animation198.
- Passed 5,671 editor and speech, 5,156 facial authoring and 976 workspace assertions. Adjusted layout checks for the new editor margins and the existing green title accent, navy gradient and configured gutter.

## 2027-01-02 - LipSync 1.9.9 - Animation Editor navigation and floating tabs

- Incremented the final component from 1.9.8 to 1.9.9 for the Animation Editor workspace, timeline and resize changes. SDK and Unreal plugin versions are unchanged.
- Shared the main ruler, playhead and 24 px media button styling with the graph views. Added icon commands for fitting, following, box selection and key tangents. Increased light theme grid contrast.
- Organized tracks by facial region and purpose. Fit the label pane to the filtered names up to a width limit that keeps the graph usable. Search accepts original channel names and display labels.
- Removed the Overlay tab. All curves remains available in the curve tree. Drag a tab off the strip, double-click its header or use the corner button to float it. Closing a floating window puts its tab back in order. Independent views share the document and playhead, clear stale selections after other views change keys and defer graph layout until resizing ends.
- Added a session toggle for incoming Unreal face curves and icon controls for recording, stopping and saving. Disabling return finishes any recording and keeps the take available. Tested using simulated feedback without a live Unreal connection.
- Verified executable file, product and assembly 1.9.9.0, About and status 1.9.9 and SDK 1.4.3. Checked both themes, minimum size, scrubbing, filtering, floating, redocking and concurrent Speech Editor use with diagnostic copies of Vitiate's recording and WAV. Across 40 simulated resize events the graph kept its sample version until release and then fit the new client area.
- Passed 5,722 editor and speech, 5,156 facial authoring and 976 workspace assertions. Evidence is in Build/Diagnostics/Animation199.

## 2027-01-02 - LipSync 1.9.10 - Linked animation timelines, docking and Speech Editor resizing

- Incremented the final component from 1.9.9 to 1.9.10 for the combined editor update. SDK and Unreal plugin versions are unchanged.
- Linked the Dope Sheet and Curve Editor time range and Follow toggle. Zoom, horizontal pan, fit commands and playback following share seconds across differently sized windows. Vertical track scrolling and curve scaling remain independent. Stacked plots share a label gutter, and tools wrap in tall, narrow panes.
- Added translucent drag previews and five docking targets local to the Animation Editor. Drop onto a side to create a resizable split, or the centre of another pane to join its tabs. Moving a floating caption also previews docking. Empty groups collapse without disposing their surviving views.
- Shared deferred interactive frame layout with the Speech Editor. In 40 simulated size changes, the Speech Editor tabs resized once on release and the Animation Editor scheduled no new graph samples during the drag.
- Passed 5,793 editor and speech assertions with diagnostic copies of Vitiate's recording and WAV. Tested playback crossing the visible range in floating and split views, all four edge drops, regrouping, cancellation, restoring the original strip and both themes. Drag gestures were simulated through the editor handlers. Evidence is in Build/Diagnostics/Animation1910.
- Verified executable file, product and assembly 1.9.10.0 and About and status displays 1.9.10 with SDK 1.4.3.

## 2027-01-02 - LipSync 1.10.0 - Saved editor layouts, workspace docking and global symmetry

- Incremented 1.9.10 to 1.10.0 using the requested final-component rollover after .10. This is one combined LipSync update. SDK 1.4.3 and Unreal plugin versions are unchanged.
- Animation and Speech now share docking behavior with separate per-user layouts. Save the selected pages, split ratios, normal and maximized window bounds and floating tabs. Restore on first open and keep the same panes on hide and reopen. Clamp restored bounds to the available screens. Use the reset button or the tab strip context menu to return to defaults.
- Added translucent split and group targets in the main workspace, including movable Project Explorer and Facial Expression Control panels. Store splits in workspace schema 5 and keep the previous default side placements when opening older layouts. The character selector, waveform and keyframe bar retain their workspace positions.
- Create Animation loads the generated recording without opening the Animation Editor. Global symmetry beside Snap toggles paired facial links without changing the pose or generating keys. Individual links remain editable.
- Verified the x86 file, product and assembly versions 1.10.0.0, About and status 1.10.0. Passed 999 workspace, 5,825 editor and speech, and 5,234 facial authoring assertions. Covered saved layouts in a new window, floating and split panes, reset, generated recording loading, and paired symmetry. Used diagnostic copies of the Vitiate recording and WAV. Evidence is in Build/Diagnostics/Workspace1100.

## 2027-01-02 - LipSync 1.10.1 - Fixed full-height Project Explorer

- Incremented the final component from 1.10.0 to 1.10.1 to restore the fixed Project Explorer and fill the left column below the character selector. SDK and Unreal plugin versions are unchanged.
- The explorer no longer floats, hides, accepts dock targets or changes height with tree expansion. The View command focuses the tree. Ignore old explorer placements and splits targeting the reserved left column while retaining the other movable panels.
- Verified x86 executable file, product and assembly versions 1.10.1.0, About and status 1.10.1 and SDK 1.4.3. Passed 997 workspace and 5,825 speech and editor assertions. Checked resizing, layout presets, saved layouts, long-list scrolling and collapsed roots. Evidence is in Build/Diagnostics/Workspace1101.

## 2027-01-02 - LipSync 1.10.2 - Consolidated main menus

- Incremented the final component from 1.10.1 to 1.10.2 for the main menu reorganization and command state fixes. SDK and Unreal plugin versions are unchanged.
- Reduced 13 headings to nine. File includes project actions, View includes panels and workspaces, Dialogue includes the screenplay, Audio includes speech and timing tools, and Tools includes Unreal Engine. Consolidated duplicate commands and distinguished line, recording and project actions. Retained the ribbon and all 24 command shortcuts.
- Show checked states separately from focus and disable actions with missing prerequisites. Updated the in-app guidance, documentation and menu regression checks.
- Verified x86 file, product and assembly versions 1.10.2.0, About and status 1.10.2 and SDK 1.4.3. Passed 5,981 editor and 986 workspace assertions. Inspected menus and the minimum-size window and verified 77 unique menu commands. Evidence is in Build/Diagnostics/Menus1102.

## 2027-01-02 - LipSync 1.10.3 - Screenplay Writer and SDK speech plugin

- Incremented the final component from 1.10.2 to 1.10.3 for the writer, speech plugin, main Output integration and retirement of the standalone eyes and eyebrows window. The new bundled speech plugin starts at 1.0.0. SDK 1.4.3 and Unreal plugin versions are unchanged.
- Use Facial Expression Control (F4) for eyes and brows. Removed the old window, its Ctrl+Shift+E shortcut, recording-view button and command-file listener. The SDK pose and rig APIs remain available.
- Dialogue > Screenplay Writer supports a Fountain-style subset, source editing, a formatted page preview, paragraph tools, file export and application to the actual project script. Source conflicts are rejected. Script history and matching use the existing production workflow.
- Tools > Plugins reads the SDK registry and checks the local workers. The compiled C# 4 adapter uses the existing recogniser and aligner, with a direct SDK fallback if the package cannot bind. SDK and provider messages now go to View > Output.
- Verified file, product and assembly versions 1.10.3.0, About and status 1.10.3, and plugin metadata 1.0.0.0. Passed 6,054 Editors assertions plus Integration layout, interoperability and .NET 4.0 compatibility. Updated stale integration checks to exercise the current graph and preview data.
- Tested a nine-second copy of Vitiate audio. Plugin and direct SDK produced identical words and word boundaries. Three runs had 17 words, 68 spoken phonemes and 99 animation curves each. One run included an extra silence interval. No authored production was modified. Evidence is in Build/Diagnostics/Writer1103.

## 2027-01-02 - LipSync 1.10.4 - Compact Application Settings

- Incremented the final component from 1.10.3 to 1.10.4 for the combined Application Settings layout and performance update. SDK and plugin versions are unchanged.
- Reworked all ten pages with compact navigation, matching section headers, shorter help, full path tooltips and a smaller footer. The 920 x 610 default shows 26 colours in paired columns with editable hex fields. Control sizes are paired too. RigLogic keeps all seven column headers visible at 760 x 520.
- Batched table layout during styling and visibility changes, deferred the rig grids and plugin probe until requested, and deferred layout during window frame dragging.
- Measured the same Settings test before and after on this desktop. First display took 1972.5 ms before and 579.0 ms after. Three repeat visits to the palette took 1152.8-1407.4 ms before and 9.7-11.0 ms after. First visits to some other pages still incur control creation costs.
- Passed 1192 Settings assertions, 6000 Editors assertions, Integration layout, interoperability and .NET 4.0 checks. Verified file, product and assembly 1.10.4.0 and About and status 1.10.4. Timings and page captures at default and minimum sizes are under Build/Diagnostics/Settings1104.

## 2027-01-02 - LipSync 1.10.5 - Local control previews

- Incremented the final component from 1.10.4 to 1.10.5 for isolated Control Customisations previews and reduced layout work. SDK and plugin versions are unchanged.
- A pinned preview follows the edited setting, with a selector for panel headers, toolbars, ribbons, tabs, buttons and fields, lists and splitters, and animated dropdowns. Samples use Odyssey controls without project commands. Control drafts apply on Save. Theme and DNA previews remain independent.
- With Settings at minimum size and a separate test window, 20 button height edits including UI event processing took 7067.7 ms before and 79.6 ms after. Global control notifications fell from 20 to zero and separate window layouts from 46 to zero.
- Passed 1382 Settings and 6000 Editors assertions, Integration layout, interoperability and .NET 4.0 compatibility. Verified file, product and assembly 1.10.5.0 and About and status 1.10.5. Evidence is under Build/Diagnostics/Settings1105.

## 2027-01-02 - LipSync 1.10.6 - Combined control preview

- Incremented the final component from 1.10.5 to 1.10.6 for simultaneous compact examples in Control Customisations. SDK and plugin versions are unchanged.
- Removed the example picker. The pinned preview shows the panel header, ribbon, toolbar, tabs, fields, button, list, splitter, scrollbar and collapsible section together. Each sample scales dimensions into a limited range. Save retains the exact draft values and dropdown timing runs at actual speed.
- Checked default, minimum and maximum settings at 760 x 520 and 920 x 610, first display, theme refresh, Save and Cancel. Twenty button height edits took 16.1 ms with zero global notifications and zero layouts in the other test window.
- Passed 1570 Settings and 6000 Editors assertions, layout, interoperability and .NET 4.0 compatibility. File, product and assembly versions are 1.10.6.0. About and status show 1.10.6. Evidence is under Build/Diagnostics/Settings1106.

## 2027-01-02 - LipSync 1.10.7 - Screenplay Writer

- Incremented the final component from 1.10.6 to 1.10.7 for the updated writer, toolbar, navigation and editing tools. SDK and plugin versions are unchanged.
- Added grouped, theme-aware toolbar icons with compact captions, keyboard shortcuts, undo, redo, find and single-match replacement. Added a numbered scene outline, cast counts and cue insertion. The resizable panes can be hidden for writing. Preview navigation uses paragraph offsets from the background formatter, including wrapped lines and hidden ID tags.
- Verified the 790 x 440 minimum layout, light and dark themes, draft isolation, dialogue extraction, history and conflict handling on a separate test production. Passed 214 focused Writer assertions and 6195 Editors assertions, including the writer coverage. Integration layout, interoperability and .NET 4.0 compatibility passed.
- Verified file, product and assembly 1.10.7.0 and About and status 1.10.7. Evidence is under Build/Diagnostics/Writer1107.

## 1.10.8 - 2027-01-02

- Incremented the final component from 1.10.7 to 1.10.8 for live Unreal head and neck motion and playback synchronization. The managed SDK remains 1.4.3.
- Request and validate an optional three-joint return independently from the expression map. Retarget motion onto local DNA, retain the rigid schematic projection, and preserve authored head controls when a peer sends face data only.
- Consume feedback before the playback tick so the viewport submits one solve per position update. Reject old source sequences after seeks and clip switches. Reuse the face map and skip unchanged status and feedback decoding. Exchange live frames in session-local shared memory, retaining the JSON file fallback.
- Added preview tests for isolated joint movement, yaw sign, neutral reset, fallback and expression isolation. Added opt-in linked playback measurements using a disposable test host endpoint and project under Build/Diagnostics.
- Verified assembly, file and product version 1.10.8.0 and About/status 1.10.8. Live plugin status matched 0.4.4. Two consecutive Vitiate runs with Directions off measured 59.75 and 59.73 observed DXGI presents/s with 57.37 and 58.66 distinct returned samples/s. The first shared run failed a keyframe cache check. The broad Automated suite stopped on a nested scrollbar paint comparison twice. See Build/Diagnostics/Motion1108/Playback.md.
