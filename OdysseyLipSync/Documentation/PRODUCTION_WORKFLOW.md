# Speech animation workspace

The guided workspace is the sole application layout
with recordings on the left, Screenplay / Matched lines / Detected directions /
Words / timing / Output tabs in the centre, a schematic preview on the right, and a shared waveform
and transport below. The Advanced Editor / Full editor switch is retired.
**Edit > Find dialogue** opens a focused Dialogue resources tab; source editing
is available through **Dialogue > Screenplay Writer**. Use the paragraph tools
or Ctrl+1 through Ctrl+6 for a scene, action, character, parenthetical, dialogue
or transition. Select a heading in **Scenes** to jump to it. Double-click a
name in **Cast** to insert a cue. The numbers beside the names count dialogue
lines. Double-click a paragraph in the page preview to edit its source.

Drag the dividers to resize panes. F6 toggles the outline and F7 toggles the
page preview. Ctrl+F opens Find and Ctrl+H focuses the replacement. Use F3
or Shift+F3 to move between matches. Replace changes the selected match only.
Escape closes the search bar.

Use **Apply to project** to parse the dialogue and refresh the project.
**Save As** (Ctrl+S) writes a separate editable source file. Use
**Tools > Plugins** to check local speech dependencies and **View > Output**
to read the application log.
The actual MetaHuman remains in the native shaded/topology preview window.

Use **File > Open**, **Ctrl+O**, or the guided workspace's **Open** button to
open a saved project. Open `<ProjectName>.odyl` in the project's root folder to
restore the recording queue and its generated resources. The loader reads the
file's format: production manifests, dialogue JSON and older `.odlg` files all
open in the guided workspace. Copy the entire project folder when
relocating a workspace; resource paths remain relative.

**File > New / Ctrl+N** opens the New Project window. Enter a project name and
parent location, review the destination, then choose **Create Project**. To reuse
a folder such as `Projects/Vitiate` containing your script and audio, choose that
folder and uncheck **Create a folder for this project**. Existing sources are kept;
use **Add script** and **Add audio** to register them. A folder containing project
data must be opened instead. Cancel leaves the disk and current project unchanged.

New projects use these folders beside `<ProjectName>.odyl` (for example,
`Projects/Vitiate/Vitiate.odyl`):

| Folder | Contents |
| --- | --- |
| Script | Imported source documents and the parsed screenplay |
| Audio | Recordings, grouped by stable take ID |
| Animation Assets | Generated takes, alignment, curves, rig data and take history |
| Characters | Character resources and rig-profile import/export location |
| Reference Videos | Reference footage; double-click the explorer group to browse |
| Exported Assets | Unreal CurveTable CSV and PCM WAV, grouped by take ID |

Older `production.json` / `.olwf` projects retain their filename, root screenplay
and `Clips` layout when opened; no automatic relocation or deletion is performed.
The `.odyl` file is the single project entry point, not a packed media archive.
Internal JSON files remain editable asset data. The extension family reserves
`.odna` for OdysseyDNA projects and `.odsk` for OdysseyIDE projects; those
applications' project serializers are separate from this LipSync format.

The Screenplay tab is a read-only, word-wrapped reading view: scene headings and
character cues are distinct, dialogue is indented, and stage directions are italic.
LipSync Directions use compact Segoe UI text, a bold accent-colored label, and
subtle shading. Both `LipSync Directions:` and `[lipsync]` use this style; playback
highlights the following spoken dialogue, never the animation instructions.
Editorial notes and branches remain readable; internal tags and persistent IDs are
hidden. The original source is retained for parsing and Screenplay Writer. Opening a
workspace starts on this reading tab; matching results have their own tab.
**Follow dialogue** selects and scrolls the active matched line and screenplay
paragraph during playback or scrubbing. Disable it to browse independently.

1. **Add script** imports DOCX, Fountain or text and stays available after adding
   recordings. Reimport an edited script to refresh matches and subtitles while
   preserving recorded phonemes and authored curves. Import reads the saved version
   read-only, including documents open in Word. Choose the workspace root directly;
   no extra timestamped folder is created. Switching from a saved full-editor project
   to Guided workflow uses that project's root and imported screenplay. The guided
   title shows the root folder name.
   **Character to animate (required)** selects a speaker from the imported script.
   A script containing one speaker selects that speaker automatically; otherwise
   matching, generation, preview and export require an explicit choice. The choice
   is saved in the workspace. Replacing a script clears a selection that no longer exists.
2. **Add audio** copies WAV/MP3 recordings into separate take folders and starts
   recognition and script matching once a character is selected. A same-named `.lip` beside the audio is detected
   automatically; **Import LIP** can associate a differently named file with the
   selected recording. Older wrapped KotOR WAV/MP3 audio uses the existing SDK
   format inspector before decoding. The newest take becomes selected.
   **Audio > Remove recording** or the recording context menu removes the selected
   take from the project. Audio and generated files remain in its take folder;
   removing the loaded take also clears its playback and animation from the editor.
   Right-click a recording and choose **Reload recording** to refresh its saved
   audio, animation, matches, and directions after external regeneration. Existing
   unsaved-edit handling runs first; reloading leaves playback stopped at the start.
3. Review **Matched lines**, **Detected directions**, and **Words / timing**. Matched lines displays every
   speaker matched in the recording, regardless of the selected animation character.
   Character names come from the
   screenplay, not acoustic speaker identification. **Load selected** auditions
   the recording. Correct recognized words before alignment; spell numbers as spoken.
   **Detected directions** lists explicit `LipSync Directions:` metadata for the
   recording's matched dialogue across all speakers. It shows the direction text,
   associated dialogue, and matched-line start/end times (not individual motion-key
   timings). Double-click a row to seek in the loaded recording; **Follow dialogue**
   highlights active directions. Ordinary stage prose is not treated as an animation
   command. If the tab is empty, add directions to the screenplay, reimport it, and
   match the recording again. Detection does not mean curves have been generated;
   **Create animation** applies supported directions only to the selected character.
4. **Create animation** aligns words and phonemes acoustically and generates sixty
   MetaHuman FDS controls. It loads the selected recording's audio and curves into
   the lower animation workspace, ready for playback. For legacy LIP it preserves the original viseme times and
   retargets the mouth poses instead of generating phonemes. Both paths animate only
   the selected character's matched sections. Other speakers and unmatched speech
   leave the mouth at rest; the full recording and its timing remain unchanged.
   Matching retains other screenplay speakers in the review report; this is not acoustic
   speaker diarization, so review ambiguous or repeated short replies in Matched lines.
5. **Preview MetaHuman** opens the existing native Unreal head and starts sound when
   connected. Both editor views share playback and manual corrections.
6. **Export to Unreal** writes standard `curves.csv` and `unreal-audio.wav` per take.
   In Unreal with the Odyssey plugin, select the target face mesh or skeleton in
   the Content Browser, then **Tools > Import facial animation CSV**. Select the
   exported CSV. The importer creates native AnimationSequence, CurveTable and
   SoundWave `.uasset` files under `/Game/OdysseyLipSync`, without overwriting assets.
   Alternatively use Unreal's built-in CSV import as a CurveTable with **Linear**
   interpolation and import the WAV normally.

### Editing source curves and playback

**Animation > Generation settings** opens the only Facial articulation panel.
Here you can compare the current and proposed curves, adjust the speech lead
and frame rate, and edit the source transition. **Save settings** stores the
settings. **Create animation**
bakes the rig controls. AutoClamped is the default; Linear, Constant (hold),
SmoothStep, Cubic, EaseIn, EaseOut, EaseInOut and weighted Bezier are also available.
The generator reduces redundant source keys with a 0.0025 linear fitting tolerance,
retaining plateau boundaries and reversals. Manual and locked curves survive
regeneration. These are the source curves; OdysseyDNA's preview blending remains
an additional post-process.

Click a key to select it and drag to change time/value; release commits one undo
step. Ctrl+click cycles its interpolation and changes the marker shape. **Box select**
selects a group; Shift adds keys. Right-click or use the interpolation dropdown to
change the selected keys together. **Key values...** provides exact numbers; Bezier
keys have draggable gold tangent handles. **Snap frames** can be disabled for
subframe editing. Ctrl+A selects all keys in the active curve and Delete removes
selected keys. Locked channels reject editing.

In both waveform and graph, Ctrl+wheel zooms around the pointer,
Ctrl+Shift+wheel scrolls horizontally and Ctrl+middle resets the view. Press **M**
with either timeline focused to place a named marker at the playhead. Markers appear
in both timelines, participate in undo/redo, and save in the recording project.
**Play**, **Pause** and **Stop** are separate controls. Stop and natural completion
return to zero. Seeking updates the playhead immediately; audio-device operations
run on one background thread and obsolete seek requests are discarded. The static
waveform and curve plot are cached during playback.

Subtitles contain only character/dialogue text. Timing confidence and review notes
remain in Matched lines and other review controls.

Changing character or matching inputs marks completed output **Rebuild animation**.
Preview/export reject that stale output until Create animation finishes. Previous
resources are copied into each take's History folder before regeneration. Manual
and locked curves are retained when regenerating the same character; another
character receives newly generated curves, with the previous character's work in History.

Recognition decodes the full recording without pre-filtering quiet/short replies
through VAD. Older unreviewed VAD transcripts are refreshed once and acoustically
realigned; user-reviewed transcripts are retained. This recovers the Emperor clip's
short replies without substituting screenplay text for unheard speech.

The native animation holds raw `CTRL_expressions_*` float curves. Evaluate it
through the character's existing RigLogic facial graph; this is not a bake of
all facial bones and does not generate a per-clip Animation Blueprint. Imported
animation length is rounded up to a whole sample frame; the exact final control
sample and audio duration are retained. The adapter is compiled for UE 5.6.1.

New workspace and editor files use `.json`: `production.json`, `screenplay.json`,
`recording.json`, `phonemes.json`, `animation.json`, and `rig.json`. These are editor
metadata, not native Unreal assets. Previous `.olwf` workspaces and `.odlg` projects
remain readable. Opening an older workspace copies its known sidecars to standard
JSON names only when those files do not already exist; old originals are retained.
No custom extensions are required for newly generated work.

**Match script** retries matching. **Create animation** resumes incomplete stages
and preserves completed projects and manual curves. Re-export after manual edits
to update the derived CSV/WAV. Failed takes leave completed takes intact. **Output**
and `processing.log` retain full processing errors. Cancel terminates owned acoustic
worker processes and keeps successful checkpoints.

## Original LIP compatibility

Supported: little-endian KotOR `LIP V1.0`, duration plus time/shape records (16 poses).
Retargeting samples the original timeline at the workspace frame rate using linear
interpolation, then keeps only the selected character's matched speech sections.
It is an artistic mapping to MetaHuman controls, not recovery of phonetic information
or the original character's geometry. Duration differences over 0.5 s are rejected
instead of silently stretching data. Invalid sizes, timestamps and shape IDs are
rejected. Existing LIP files are read only; imported copies are retained as `source.lip`.
Reference: [PyKotor LIP format and pose definitions](https://github.com/OpenKotOR/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/formats/lip/lip_data.py).

## Native Unreal command import

Run against the project that should own the assets, with the Odyssey editor plugin
installed. The mesh must exist in that project. The commandlet does not upgrade it.

```powershell
& 'E:/Epic Unreal Engine/UE_5.6/Engine/Binaries/Win64/UnrealEditor-Cmd.exe' `
  'YourProject.uproject' -run=OdysseyImportFace `
  '-Curves=C:/Export/curves.csv' '-Audio=C:/Export/unreal-audio.wav' `
  '-Mesh=/Game/YourCharacter/FaceMesh.FaceMesh' '-Output=/Game/Dialogue/Scene3' `
  -unattended -nosplash -NullRHI
```

## Word timing versus phoneme timing

The recognizer produces a candidate transcript and rough word boundaries. Those
words locate the screenplay passage and divide the recording into short acoustic
segments. The local Montreal Forced Aligner 3.3.7 backend then uses a pronunciation
dictionary and an acoustic model to determine word and phone boundaries inside
each segment. The output is ARPABET with stress removed for viseme lookup, plus
explicit `SIL` intervals. It does not divide word durations equally between letters
or infer phonemes from amplitude. There is no automatic estimated-phone fallback.

Unknown dictionary words use the installed G2P pronunciation model and appear in
`ReviewWords`. Such pronunciations remain suggestions; fantasy names, unusual
delivery and recognition errors need listening/manual review. The aligner does not
provide calibrated per-phone probabilities, so confidence is zero (unavailable),
not an invented high score. `Estimated=false` describes acoustic boundary origin;
it does not certify perfect pronunciation or production-ready animation quality.

Initial setup supports English with US ARPABET models only. Whisper recognition,
MFA alignment and G2P run locally in separate environments. The SDK still compiles
as C# 4 against .NET Framework 4.0 reference assemblies. The existing desktop target
remains .NET Framework 4.8 / C++/CLI v143; no project toolchain was upgraded.

Install optional providers from the solution directory:

```powershell
./OdysseyLipSync/Providers/Setup-SpeechProvider.ps1
./OdysseyLipSync/Providers/Setup-AlignmentProvider.ps1
```

The alignment setup uses an explicit Windows x64 package lock and SHA-256-verified
acoustic v3.0.0, dictionary v3.0.0 and G2P v2.0.0a models. Runtime processing does not
download models. `ODYSSEY_ALIGNMENT_ROOT` and `ODYSSEY_ALIGNMENT_WORKER` override
the default isolated environment and worker paths. Recognition retains its existing
`ODYSSEY_SPEECH_*` settings.

## Command-driven verification

The normal executable exposes the same processing and preview code for repeatable
checks without computer-use automation:

```powershell
OdysseyLipSync.exe --prepare-production "output-folder" "screenplay.docx" "recording.mp3" "CHARACTER"
OdysseyLipSync.exe --rebuild-production "output-folder/production.json" "CHARACTER"
OdysseyLipSync.exe --open-production "output-folder/production.json"
OdysseyLipSync.exe --present-production "output-folder/production.json"
OdysseyLipSync.exe --verify-production "evidence-folder" "output-folder/production.json"
```

The verification mode loads the actual saved curves and decoded MP3 through the
guided UI, checks acoustic phoneme provenance, advances the real audio playback
clock and saves a UI bitmap. It does not launch Unreal. Presentation mode launches
the native head preview and starts synchronized playback after connection.

Implementation references: [MFA alignment command](https://montreal-forced-aligner.readthedocs.io/en/v3.3.7/user_guide/workflows/alignment.html),
[US ARPA acoustic model](https://mfa-models.readthedocs.io/en/latest/acoustic/English/English%20%28US%29%20ARPA%20acoustic%20model%20v3_0_0.html).

## Mouth articulation and subtitle review

Create animation upgrades older six-channel acoustic recordings to fourteen abstract
mouth tracks and 58 MetaHuman FDS controls. It reuses the existing aligned phonemes;
it does not rerun recognition or change matched speakers. A timestamped History
folder retains recording.json before upgrade. Manual and locked tracks are preserved,
including explicit FDS overrides; these can intentionally keep a mouth open in a pause.
Legacy LIP poses remain protected and are not treated as recognized phonemes.

The additional tracks are upperLipRaise, lowerLipDepress, upperLipRollIn,
lowerLipRollIn, lipPress, lipPurse, mouthCornerPull and mouthCornerDepress.
Silence and unaligned gaps return the jaw to zero and lipClose to one. Bilabial
contact is preserved even at reduced intensity. Coarticulation uses weighted poses
instead of taking the maximum of every overlapping vowel. These are editable
phonetic articulation defaults, not a learned performer-specific facial solve.

The schematic uses separate upper and lower lip wire ribbons, cheek/jaw edge loops,
teeth and tongue, driven by the same FDS evaluation as the native head. Pink is the
upper lip, purple the lower lip, teal the cheeks, pale blue the jaw, white the teeth
and green the tongue. Its topology is a diagram, not the MetaHuman DNA mesh.

In Animation, select a track in the scrolling list. The default view is eight
seconds; Follow playhead keeps the current speech visible. Fit recording shows the
whole take, and 8 seconds restores detail. Ctrl+wheel zooms and wheel pans.
Key editing, visibility, locks, undo and redo remain available.

The native shaded viewport has a Subtitles checkbox. Captions use the currently
loaded recording's matches.json, including screenplay speaker names and timing-review
labels. They follow scrubbing, disappear between matched lines, and clear if the
stream disconnects. Captions do not imply speaker diarization or separate overlapping
voices: a mixed recording still drives one head with its single aligned phone stream.

## Upper-lip lowering and native speech transitions (2026-12-17)

Create animation now generates an editable `upperLipDown` track. Closed P/B/M,
rounded sounds and the basic consonant pose use calibrated starting weights;
these are artistic defaults, not inferred facial capture. The track maps to
`CTRL_expressions_mouthUpperLipTowardsTeethL/R`, the MetaHuman lowering controls.
It moves the schematic upper-lip contour down without crossing the lower lip.
Silence and contact constraints remain in the generator. Select `upperLipDown`
in Animation to author corrections; manual/locked tracks survive regeneration.
Create animation upgrades earlier acoustic recordings once and keeps a History
backup. LIP-only imports without phoneme timing remain supported without fabricated
phonetic data. New acoustic clips contain 15 abstract and 60 mapped FDS tracks.

In the native Unreal preview, expand **SPEECH / TRANSITION CURVES** in the left
sidebar. Phoneme blend and Word blend set transition widths in milliseconds;
Blend amount controls strength. Choose Linear, SmoothStep, or SmootherStep and
inspect the easing graph. Uncheck Blend speech transitions for exact source
playback. Save blending stores the preview settings in this Unreal project.
This is a native preview layer applied before expression Add/Blend/Multiply.
It uses recording time, has no accumulated playback delay, and works when
scrubbing backwards or pausing. Source animation exports remain unchanged.


## Speech preparation (2026-12-17)

Use **Animation > Generation settings…** to set preparation from 0 to 200 ms
(default 80 ms), then **Create animation**, followed by **Preview MetaHuman**.
**File > Project properties** exposes **Speech preparation (seconds)**.
The duration is a tunable articulation setting, not a measured audiovisual offset.
Short contiguous phonemes cap their incoming preparation to half the preceding
phoneme duration. F/V lip-to-teeth contact is prepared before acoustic onset and
held during the consonant; P/B/M contact remains protected. Sustained silence
closes the mouth, allowing a short preparation interval before the next speech.
Sampling/interpolation can move a transition edge by up to one output frame.

This is generated speech articulation: the schematic, native preview and exported
Unreal curves share it. Audio, matched subtitles and acoustic word/phoneme timing
are not shifted. Unreal's existing transition blending remains a separate native
preview control. No additional rolling delay or history filter was added.

Create animation updates older generated acoustic clips and changed preparation
settings with a History backup, preserving manual/locked curves. Repeating it with
unchanged settings does not regenerate. LIP-only recordings without acoustic
phonemes keep their original timing. Existing completed projects are not migrated
merely by opening them. There is no new file extension or dependency.

SDK example (C# 4 / .NET 4):
```csharp
// Tune preparation independently of the acoustic alignment.
FacialAnimation prepared = FacialAnimationGenerator.Generate(
    phonemes, 30, 1.0, previousAnimation, 0.08);
```

Preparation is clamped at recording time zero; a sound at the very beginning has
no pre-roll time available. Device/display latency has not been measured by this
change. If a specific system still looks late, assess its end-to-end preview
latency separately rather than moving the acoustic transcript.


### Source curve workspace

Animation generation now previews the normalized interpolation and the selected
source track. When aligned phonemes are loaded, the recording preview regenerates
on a worker using the proposed preparation time, frame rate, interpolation and
fitting settings. Gray is the existing curve; gold is the proposed result.
Manual and locked tracks remain unchanged. Without phonemes, the preview refits
the existing source anchors; without a recording it shows a sample pulse.

Bezier has optional custom incoming/outgoing weights and relative slopes. Weights
are fractions of segment time, and slopes are multiples of the segment's secant.
Key fitting tolerance ranges from 0 (retain samples) to 0.02; the default is 0.0025.
Fitting keeps contact boundaries and extrema. Save settings, then Create animation
to regenerate and bake the result. Merely previewing or saving settings does not
replace authored recording curves.

The curve editor has searchable colored tracks, source-curve overlays, numeric
time/value entry (Enter applies), and Auto, Flat and Linear tangent actions.
Dope sheet displays time-aligned track rows; Box select spans multiple rows and
supports group movement, interpolation and deletion as one undo transaction.
Locked tracks are excluded from batch edits. V and L toggle the active track's
visibility and lock; M adds a shared waveform/curve marker. Existing zoom, pan,
frame snapping and Ctrl-click interpolation shortcuts remain available.

Curve sampling, generation previews and waveform peak calculation use background
workers with isolated inputs and stale-result checks. Playback painting reuses a
cached plot. Curve gestures and markers use compact history entries instead of
serializing the whole document or rebuilding unrelated panels. GDI painting,
selection and model publication stay on the UI thread.

Writer-authored performance briefs use `[lipsync]` or `LipSync Directions:` after
a speaker cue and before dialogue. They are stored as non-spoken delivery metadata.
See [the authoring guide](LIPSYNC_DIRECTIONS.md) and the bundled
[agent speech research](../AgenticTools/speech_research.md). Basic Looks/Eyes/Face sequences, holds and Snap transitions generate expression
controls for the selected character. Unsupported prose and unresolved targets are
reported for directed authoring; see the supported vocabulary in the guide.

The transport's **AutoKey** button records manual Facial Expression Control
adjustments at the current animation frame; green is enabled and neutral is off.
**Directions: On/Off** controls generated screenplay acting without deleting it.
The switch is saved with the recording and applies to preview and export.
See [AutoKey and camera performance](AUTO_KEY_AND_CAMERA.md) for linked controls,
undo, tuning curves, and MetaHuman camera recording in the Unreal plugin.


## Settings and panel controls

Open **Tools > Settings**. Application paths, appearance, Unreal integration and
LipSync settings now have separate sidebar groups and pages. Under **Appearance
Settings > Control Customisations**, choose whether panel headers display title
icons, options menus, maximize or hide buttons. Edit a setting to see its effect
in the pinned **Control preview** below the settings. All examples appear
together at a reduced scale. Save applies the exact dimensions you enter.
Try the tabs, drag the splitter or click the Face header to test its speed.
Sample commands leave your project untouched.

**Save** applies your control changes to the application and remembers them
for the next launch. Cancel, Escape or closing Settings discards the draft.
Theme colours still preview across windows as you edit them. Only Light
and Dark theme bases are offered. Use the **View** menu to
show or hide panels even when their header buttons are hidden.

**LipSync Settings > Frame Rate** sets the project's animation rate and the
current session's preview update rate. Regenerate existing animation to bake a
new animation rate. **Character Rig** and **Bindings** share the same editable rig
with **Unreal Engine > RigLogic Bindings**. The existing LipSync logo is retained.


Character Preview uses a local MetaHuman DNA mesh with standalone RigLogic.
Middle drag pans, Ctrl + left drag orbits, Ctrl + wheel changes FOV, and ordinary
wheel zooms. Reset restores the camera. Playback and timeline scrubbing evaluate
expression and authored head controls on the mesh without launching Unreal.

Under **LipSync Settings > Character Preview**, import a fully rigged character
head DNA. The app validates it and keeps its own copy in the local Characters
library. The bundled template works immediately; use the target character's own
DNA for identity-specific animation review. Selection previews immediately and
Cancel/Escape restores the previous selection. This viewport shows geometry and
rig deformation; it does not reproduce Unreal materials, hair or clothing.
