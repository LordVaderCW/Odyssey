# OdysseyLipSync

![Odyssey LipSync](../Odyssey/Resources/Branding/OdysseyLipSyncLogo.png)

C++/CLI Windows Forms screenplay and facial-animation authoring application in
the original OdysseyLipSync project. The professional workspace uses a reusable flat
UI layer, dock panels, shared commands and a single playback session. Architecture,
verification and current scope boundaries are documented in
[Desktop UI architecture](Documentation/DESKTOP_UI_ARCHITECTURE.md).

## Playback and clearing manual animation

For a speech-only review, select the recording and set **Directions** to **Off**.
In **Character Preview**, select **Mouth** beside the LOD buttons for a frontal
close-up. Use **Reset** to return to the normal angle. The camera changes only
the view. The Directions switch is saved per recording and leaves cues available
to turn back on. Other manually keyed animation remains active until cleared.

Articulation revision 24 applies to newly generated speech. Regenerating an older
recording preserves manual and locked tracks. Check **Speech Editor** to audition
the new envelopes. Speech lead sets a preparation window in milliseconds.
The generator shortens it within a phrase to protect brief sounds. The raw
alignment stays on the recording clock. For a short final AY–L followed by
a pause, production generation checks whether voicing continues past the L.
When it detects a sustained tail that fades to quiet, it moves the shared L
and silence boundary in the character phonemes. Manual timing, estimated
phonemes and recordings with transcript timing edits are excluded.

When a new phrase starts on a vowel, the jaw follows one opening curve
through the preparation window. A following consonant no longer starts a
second opening. In *you, my Exile* and *not by*, rounding and jaw movement
settle into M or B without an immediate full seal at the start of the lead.
Long pauses still return to rest.

In *go now, Exile* and *my Exile*, the lips carry AW or AY across a short gap into EH.
This transition spans gaps up to 90 ms when the speech lead covers the gap
plus 15 ms. The breath in *those who have* prepares the rounded UW sound
and then releases it into the open vowel. The transition from IY to AE in
*the ambitions* lowers the tongue before the lips close on M.

In *Telos*, the lips round as the tongue lowers from L and spread again
for S. In *Dxun* and *Mandalorians*, the tip starts lifting during AH and
settles into N. A final S can flow into AO across a gap under 90 ms when
the speech lead covers the gap plus 20 ms, as in *Canderous Ordo*. In
*promise* and *people*, the lips keep the P seal and open gradually through
the next short sound. These English patterns use the aligned sounds and
their durations. They work with Directions off.

In *whatever Revan's found out there wants a war*, the lower lip releases
from F and V as the next sound takes shape. The two AW vowels in *found
out* share the intervening N-D tongue contact. T leads into a shorter
tongue reach for DH in *out there*. In *war*, the lips round ahead of AO
and ease closed through the final R when a long pause follows.

After a pause, *then* opens gradually for DH and lifts the tongue tip
through EH into N. In *find the*, a very short DH after D uses a smaller
tongue reach. In *find me*, the lips start preparing M while the tongue
finishes N-D. In *ready to give it one*, the tip lifts through the short
vowels and the lips start rounding as T releases into W. Before a long
pause the mouth finishes the voiced endings of *one* and *me* before
returning to rest.

In rapid speech the tongue withdraws from TH before lifting for L in
*Sith Lords*. It dips between the two N sounds in *an entire*. The lips
prepare for M during *on me*, then ease into the vowel of *now*. In
*coming back*, the mouth opens briefly between the M and B seals. With a
pause after *yeah*, *you're*, *alive* or *much*, the lips settle over
the end of the sound and the first part of the pause.

For *survived* and *flattened*, the lower lip uncurls as the vowel or L
takes over from V or F. The tongue tip has time to lift in *worked right*
and the lips release P gradually into Y-UW in *navicomputer*.

### Audible intakes

When generating or upgrading aligned English speech, LipSync checks the
last 600 ms of long pauses before vowels for an isolated noisy intake.
The detector uses the sound envelope and zero crossings. It can miss
quieter or sustained breaths and cannot determine emotion. It skips
estimated timings, manual boundaries and clips with transcript edits.

In **Speech Editor → Phonemes**, look for **GASP** between two SIL
intervals. Adjust the interval there, or change GASP to SIL to remove the
movement. Apply the timings and speech curves to keep the edit. The jaw
opens quickly, relaxes and yields to the following vowel. This motion works
with Directions off and leaves the transcript and aligned words unchanged.

For an isolated **Hmph!**, put the word in the speaker's dialogue between
the surrounding words. When creating animation from an English alignment,
LipSync checks interior pauses for a short noisy breath followed by a voiced
pulse. It logs possible unscripted sounds in the project's `processing.log`.
After adding a missing cue to the source script, import the revision and
generate animation again. A matching cue and acoustic evidence let LipSync
split the silence into HH and M without moving the surrounding words.
Hand-timed silence and saved transcript timing edits are excluded.

The English rig holds the final hiss in *righteous* before settling. For
*Hmph!* the lips part, the tongue lifts inside the mouth and retracts, then
the lips press together on M and relax without a second opening. These
movements work with Directions off.
The detector is a heuristic for this particular sound. Review the suggested
timing against the recording, especially with background noise or music.

In **Settings → Theme and Colour Palette**, the shaded preview uses
**MeshSurface** for skin and **MeshLips** for the lip tint. The tint follows
the standard MetaHuman head UV layout. It does not change wireframe colors
or exported animation. Set both colors alike for a single-color surface.

For rounded vowels, **lowerLipUp** covers the lower teeth while **cornerNarrow**
draws the corners inward. **lowerLipRollOut** gives the rim a slight outward curl.
In *no*, the corners draw in early and the lips round progressively, then
relax into the pause. In *dares*, the EH opening carries through the R and
eases down at the Z. The same rule applies to EH-R-S in one word.

In *intruder*, IH opens briefly before the N contact. The lips start rounding
during T-R and hold their shape through UW. The tongue lifts for D while
the lips release, then the jaw opens into the sustained ER and relaxes
toward silence. These transitions follow the aligned sounds within a word.

Across a short pause in *intruder, that dares*, the tongue stays supported
behind the teeth as the lips relax. It flattens before advancing for the
voiced TH in *that*. The tip retracts through the vowel and lifts into T,
then stays up for D. Longer pauses and zero speech lead retain a full rest.

In *dares enter*, the lips stay apart across the brief gap after Z while the
tongue lowers for EH. It rises into N and keeps contact through T before
releasing into ER. In *understand*, the first N-D releases into a short ER.
The jaw opens gradually from S-T into AE and settles through the final N-D.

In *enter Sith*, the lips relax from ER as the tongue prepares for S.
The tip flattens during IH and advances gradually for TH. In *everything
he once possessed*, the same preparation follows IY. The lips round into W,
then ease open for the vowel before N. The following P keeps a complete seal.

For F and V, inspect **upperTeethDown** and **lowerLipBite** during contact.
The lower lip rises and **lowerLipPush** moves the rim slightly forward as the
upper incisors settle onto it. Before TH or DH, the lip releases early enough
for the jaw to open gradually and the tongue to advance between the teeth.
When a vowel follows immediately, **lowerLipRollOut** briefly brings the lower
lip forward during release. On short vowels that return is compressed into
the available time. No outward flick is added before a pause or consonant.

For L, **tongueTipUp** rises behind the upper teeth while **tongueNarrow** and
**tongueThin** shape the tip. The jaw opens enough for the lift after a lip
closure. In *galaxy*, the tip lowers through the short vowel before K.
**tongueOut** stays at rest during the L.

For TH (as in *thin*) and DH (as in *this*), **tongueThin** and **tongueNarrow**
prepare the tip as the teeth separate. **tongueOut** and **tongueTipUp** move it
toward the lips. The tip draws back before the jaw closes, sooner for a following
stop such as D. On a long TH before D, as in *Sith dominions*, the lip opening
shrinks after initial contact and the tip withdraws before the stop. A small
**tongueUp** value at rest keeps the sides clear of the lower teeth.

Listen for the transition in *Sith dominions*. As TH ends, the tip retracts
and rises gradually into D. For M, B and P, the lips ease into contact and
pressure follows the seal. The two M sounds in *let him come* have distinct
releases into K and silence. Speech lead still controls advance preparation.

The built-in English generator uses the sounds and their timing across scripts.
Regenerate an existing performance to see the updated motion against the original
audio. Check the side profile when using another character or editing individual
controls. The speech targets were calibrated on the preview rig.

Choose the 60 or 30 FPS preview rate in **View**. This changes desktop playback
cadence independently of the recording's animation frame rate. The preview follows
the audio position between device updates. When paused, a seek displays the exact
requested time.

Drag the gold handle or click the keyframe ruler to scrub. The waveform and
keyframe bar share one time range. Over either strip, **Ctrl + wheel** zooms
around the pointer, **middle-drag** pans and **double middle-click** fits
the active range. During zoomed playback both strips advance together when
the playhead leaves the visible range. The next view retains one eighth of
the previous page for context. Pausing leaves the view in place.

Click a marker to select that time, Ctrl-click to toggle it, or drag across
empty lane space to select a range. Drag selected markers to move them or
Shift-drag to copy. Right-click a marker for **Go to key** and **Delete**.
When multiple keys share a time, use **Select channel** to isolate one before
dragging or deleting it. The menu shows how many keys a deletion would affect.

X, Y and Z use red, green and blue. Stacked stripes show simultaneous axes.
For directional facial controls the axes represent horizontal, vertical and
depth movement in the preview. Other scalar controls use slate. Yellow takes
priority for keys recorded by Auto Key from LipSync 1.9.1 onward. Earlier
projects have no saved Auto Key origin.

Choose **Animation → Clear manual keyframes…** or right-click the bottom keyframe
bar. Confirm to reset the selected recording. This clears unlocked manual tracks,
pose keys, influence keys and manual overrides on generated tracks. When phonemes
are available, the editor rebuilds speech using the current generation settings.
It restores recorded directions from the matched production screenplay and
preserves direction timing, the Directions switch and locked controls. Standalone
recordings without a matching production retain their direction-owned controls.

Use **Edit → Undo project edit** (Ctrl+Alt+Z) to recover the previous performance
in one step. Save when satisfied. Existing exports require a fresh export.

For a visible GPU playback check, give `Tests/Run-Tests.ps1 -Suite Playback
-PlaybackProject <path>` a disposable copy of an aligned production under
`Build/Diagnostics`. This check resets, saves and exports that copy, then plays
the first recording in a maximized window. Leave it visible and uninterrupted
during measurement. Its report distinguishes clock ticks, presented poses and
distinct presents observed through DXGI.

## Editing interpolation

Use **Animation > Generation settings** to open Animation Generation.
Facial articulation, source interpolation and track comparison share this
window. The Speech Editor contains the vowel and consonant curves.

Choose a track to compare **Current** and **Proposed** keys. Hover over
the lower graph to read both values at a time. Use **Ctrl + wheel** to
zoom, middle-drag to pan, and **Fit** to see the full clip. **Defaults**
resets the source controls. **Revert** restores the values from when the
window opened. Both preserve your vowel and consonant settings.

Choose a mode as a starting point. Drag a circular handle or edit its weight
and slope to switch to **Custom**. The fields show the selected interior
point's handles. Click the background to edit the two endpoint handles.

**Add point** inserts a selected point halfway through the widest interval.
**Remove point** deletes the selected interior point. You can also
double-click to insert a point. A click near the curve splits the
segment, while a click away from it sets a new value. Drag the square to
move it. Press **Esc** during a drag to cancel. Select an interior point and
press **Delete**, or right-click to add or remove points. The endpoints stay
fixed. A transition supports up to 32 interior points.

Type a name in **Preset** and click the disk to save or replace that shape.
Choose a name to load it in any curve editor. The trash button removes the
library entry and leaves the current curve in the project. Use **Create
animation** to apply new settings to source tracks. Manual and locked tracks
are preserved.

By default, the vowel curve controls how a vowel-led phrase opens. Enable
**Smooth vowel starts (engine)** in the Vowel curve section to apply the
engine's SmoothStep opening instead. This is a project setting. Changing
presets keeps the checkbox as you set it.

## Build and run

Open `../Odyssey.sln` in Visual Studio 2022 with Desktop development with C++,
C++/CLI support for v143, .NET desktop development and the .NET 4.8 targeting pack.
Select Debug/Release and x64/x86. The existing project GUID and v143 toolset remain
unchanged; solution x86 and Any CPU map to the C++ project's Win32 configuration.
There is no additional C# Forms project or Forms library.

The **OdysseyLipSync** project contains the desktop application and its client-side
Unreal connection. The native OdysseyDNA/LipSync plugin implementation, tests,
resources and preview-host build script are grouped separately under
**Odyssey Unreal Plugin / LipSync** in Solution Explorer. Their files remain under
`../Unreal`, with the existing Unreal build and packaging paths.

The executable is `../Build/x86/OdysseyLipSync.exe` for x86, alongside the directly
referenced SDK assembly. Debug x86 uses `../Build/x86/Debug/OdysseyLipSync.exe`.
x64 follows the same layout: Release in `../Build/x64/`, Debug in `../Build/x64/Debug/`.
The host targets the SDK's **existing .NET Framework 4.8**; no existing framework
has been upgraded or downgraded. New dialogue SDK sources are separately compiled
against .NET 4.0 reference assemblies by the test script with `/langversion:4`.

```powershell
./OdysseyLipSync/Tests/Run-Tests.ps1 -Configuration Debug -Platform x64
```

Run that command from the solution directory. The harness also builds the host,
checks direct C++/CLI interoperability, runs an off-screen Forms workflow and checks
the new SDK sources against .NET 4.0 APIs. The separate console test harness and evidence are written below
`Build/Diagnostics/LipSync/<platform>/<configuration>`.

Launch `OdysseyLipSync.exe`. The shared solution output also contains older
`*FormIntegration.exe` programs from `OdysseyIDE/Tests`; those are test harnesses,
not separately launched parts of LipSync. `Odyssey.dll` is the referenced SDK.

## Guided recording workflow

The professional guided workspace is the sole application layout. Its preparation toolbar runs **screenplay → audio clips → automatic script
matching → acoustic word/phoneme alignment → saved MetaHuman curves → preview
with sound**. Install the optional local speech and alignment providers, then add
your DOCX and WAV/MP3 recordings. Full instructions and the distinction between
recognized words and acoustically aligned phonemes are in
[Production workflow](Documentation/PRODUCTION_WORKFLOW.md).

## Dialogue authoring tools

Use **Edit > Find dialogue** to open the **Dialogue resources** tab within the
guided workspace. Source screenplay editing is available through **Dialogue >
Screenplay Writer**. The former Advanced Editor / Full editor
switch has been retired. These tools share the workspace session.

1. Enter or import a text/Fountain or Word `.docx` screenplay. The supported grammar is documented
   in [resource specifications](Documentation/RESOURCE_FORMATS.md).
2. Choose **Dialogue > Extract dialogue**, then **Write identity tags into
   screenplay**. Keep these GUID tags when revising or reordering dialogue.
   Untagged exact-text matching retains IDs where unambiguous; arbitrary rewrites
   of untagged dialogue cannot reliably preserve identity.
3. Select a line in the Dialogue resources tab. Edit speaker, scene, chapter, language,
   directions, emotion, intensity, pauses, takes, branches and production status in
   Properties. Project properties expose FPS and estimated words per minute.
4. Save `.odlg` before associating WAV or MP3 files stored within its directory. Open audio
   also works without a screenplay for waveform inspection/playback. Use **Audio > Dialogue audio >
   Load audio for selected line** after selecting a line with saved audio.
5. Use **Animation > Dialogue animation** to estimate the selected line or all lines.
   The default English grapheme fallback is approximate, with zero acoustic
   confidence. It is not a pronunciation lexicon, speech recognizer or aligner.
   The SDK can load a user-supplied CMU-style dictionary; a dictionary picker is
   not yet connected in the application.
6. Alternatively import `.ophn` timings under **Audio > Phoneme timings** and choose
   **Animation > Dialogue animation > Generate from imported phonemes**. Independent audio-only resource generation is demonstrated in
   `FunctionLibrary.GenerateImportedPerformance`. Importing timings does not
   imply that this application performed acoustic recognition or alignment.
7. Correct timings in the independent phoneme editor. Corrections validate before
   committing. Regenerating from existing phonemes preserves those edits; script
   estimation refuses to replace manually corrected phonemes.
8. Edit animation keys in the graph. Double-click adds a frame-snapped key; drag
   moves the selected keys, committing on release; Delete removes them. Ctrl+click
   cycles a key's interpolation; I cycles the selection. Choose Box select and drag
   a marquee, then right-click for batch interpolation. Shift adds to the selection.
   Bezier keys show draggable gold handles; Key values opens precise time, value,
   tangent and handle-weight controls. Shapes distinguish hold, linear, easing and
   cubic keys. PgUp/PgDn selects channels, V toggles visibility, L toggles locking.
   Ctrl+wheel zooms, Ctrl+Shift+wheel pans and Ctrl+middle resets the view in both
   audio and curve timelines. M adds a shared, saved marker at the playhead.
   Play, Pause and Stop are separate; completion and Stop rewind to zero.
   Ctrl+wheel zooms time, Shift+wheel zooms values, wheel scrolls time. Click an
   empty graph position to scrub. Edited channels are marked manual and survive
   regeneration in their entirety. Ctrl+Alt+Z/Y undo/redo committed document edits.
9. **Blend dialogue expression** uses the selected emotion/intensity to add a
   separate upper-face layer. Defaults are stylized authoring aids, not calibrated
   MetaHuman performances. Jaw, lip and tongue curves remain unchanged.
10. Import a `.orig` calibration and test mapped values at the playhead in Output.
    Export `.ophn`, `.olip`, `.orig`, or dialogue CSV. Projects themselves are JSON.

F5 plays/pauses; Shift+F5 stops. The waveform, phoneme/viseme timeline, graph and
MetaHuman preview share double-precision playback seconds. Decoded WAV/MP3 playback uses the
existing SDK `WindowsAudioPlaybackBackend`, including its owned temporary copy.
Character Preview renders a local MetaHuman DNA mesh with standalone RigLogic.
Import a character head under Settings > LipSync Settings > Character Preview;
the bundled template is available immediately. See [local mesh setup](Native/README.md).

The main window opens on the primary display with a 1024×640 minimum size.
The nine menus group related actions. The ribbon keeps common actions one click away.

| Menu | Common actions |
| --- | --- |
| File | Open recent projects, save, edit project properties, validate (F7) |
| Edit | Undo, redo, find dialogue (Ctrl+F) |
| View | Show panels, choose the preview rate, switch workspaces, reset the layout |
| Dialogue | Import or edit a script, extract lines, export dialogue as CSV |
| Audio | Add recordings, match the script, open the Speech Editor, review phoneme timings and playback |
| Animation | Configure generation, create animation, open the Animation Editor, import LIP, export animation |
| Characters | Select a character, manage and test rig profiles |
| Tools | Open settings, plugins and diagnostics. Use **Unreal Engine** for OdysseyDNA and exports |
| Help | Open workflow help (F1) or check the application version |

### Screenplay Writer

Use **Dialogue > Screenplay Writer**. Enter an INT. or EXT. heading, separate
action paragraphs with blank lines and put each character name in capitals,
directly above the dialogue. The toolbar inserts editable examples. Enter
continues speaker cues and parentheticals or ends the current paragraph.
Shift+Enter adds a single line break. The formatted page and dialogue count
update as you write.

```text
INT. STATION - NIGHT

A lamp flickers above the counter.

MARA
(quietly)
Did you hear that?

JON
Just the wind.

CUT TO:
```

**Save As** (Ctrl+S) writes the editable source as UTF-8 .fountain or .txt.
**Apply to project** saves the project screenplay, extracts dialogue and
updates existing matches. The original imported file stays intact. Keep
existing Odyssey identity and direction tags in the source when editing.
The writer supports the screenplay conventions above, not the entire Fountain
specification. Use [the production workflow](Documentation/PRODUCTION_WORKFLOW.md)
for matching and animation.

### SDK speech plugin

**Tools > Plugins** shows the installed version and local file checks for word
recognition and phoneme alignment. **Show output** opens **View > Output**
(Ctrl+Alt+O) in the main workspace. See [speech plugin](Plugins/Speech/README.md)
for the C# script, SDK contract and fallback behavior.

## Architecture and ownership

* `Application/DocumentSession`: one project, selection, bounded snapshot history,
  playback ownership and shared timeline; no Forms dependency.
* `Forms`: composition, file dialogues, command dispatch, property inspection and
  independent editor windows. Processing uses `BackgroundWorker` snapshots and
  marshalled completion/progress callbacks. Concurrent edits cause results to be
  rejected instead of replacing newer changes.
* `Controls`: reusable C++/CLI/GDI+ waveform/timing, graph and schematic face views.
  Views unsubscribe from session events before the session is disposed. Drawing
  pens/brushes and explicitly created fonts are disposed.
* `Odyssey/Classes/Systems/Dialogue`: engine/UI-independent screenplay, PCM,
  phonetic, pronunciation/provider contracts, viseme, animation, expression, rig
  and JSON code. Existing game DLG/TLK editors and SDK playback remain intact.

`Audio/NativeMp3Decoder.cpp` is compiled as native C++ and uses Windows Media
Foundation with RAII for COM, media lifetime and locked buffers. The C++/CLI
`Interoperability/Mp3Decoder` implements the SDK's `IAudioDecoder`; it returns owned
PCM to the existing waveform, analysis and playback systems. The SDK has no
dependency on the application. Native Debug builds use the matching debug CRT.

## Word screenplay import

Word `.docx` is read directly through .NET `WindowsBase` packaging and bounded XML;
Microsoft Word, Open XML SDK and Office automation are not required. Legacy `.doc`,
encrypted Word documents and `.docm` are unsupported; save them as `.docx` first.
Paragraphs, split runs, Unicode, tabs, line breaks and visible tracked insertions
are retained. Deleted text, field instructions, drawings, headers and footers are
excluded. External main-document relationships and DTDs are rejected.

Documents with repeated bold character cues followed by quoted speech use a
format-aware import profile, validated against the supplied master manuscript:

* Character cues are separate from speech; voiceover, memory and commlink suffixes
  become delivery directions. Invisible formatting characters are removed from cues.
* Blank lines and italic stagewriting preserve the current speaker. Inline square
  bracket directions such as `[mutters]` are excluded from spoken words.
* Act/chapter, scene/location and branch headings remain structural metadata.
  Branch names are context, not automatically connected dialogue graph edges.
* Design notes and comparison tables remain readable source notes, rather than
  being voiced or creating characters called LIGHT SIDE or DARK SIDE.
* Paragraphs of quoted speech become independently addressable dialogue lines;
  an open quotation spanning adjacent paragraphs is joined. No automatic split
  into individual sentences is performed. Explicit identity tags survive import.

Role tags remain visible in the editable screenplay so extraction is reproducible.
Review unconventional formatting: the profile uses direct run bold/italic flags,
not arbitrary style inheritance. Unassigned quoted paragraphs are marked visibly.
Ordinary Word documents retain plain paragraph import with familiar screenplay
style IDs. Image-only/scanned documents require OCR, which is not implemented.

## Acoustic recording-to-screenplay matching

Install the optional **local** worker separately from the .NET application:

```powershell
./OdysseyLipSync/Providers/Setup-SpeechProvider.ps1
```

This creates `Build/Tools/LipSyncSpeech` using Python 3.9+ (tested with 3.13 x64),
faster-whisper 1.2.1 and PyAV 16.0.1, then downloads the approximately 484 MB
small.en model at a pinned revision. CPU int8 inference needs no CUDA installation.
The setup script downloads dependencies/model weights; recognition subsequently
uses local files with Hugging Face networking disabled. No recording or manuscript
is uploaded. PyAV is pinned because version 19 removed an API used by this worker.

Import the screenplay, Extract dialogue, then choose **Audio > Dialogue audio > Match recording to
screenplay**. Recognition supplies acoustic word times; the SDK matches these to
ordered dialogue while allowing skipped branches and textual revisions. The
independent review window shows persistent dialogue IDs in the exported JSON,
speaker/scene/branch context, observed word spans, script coverage and model
confidence. Seek and audition candidates before accepting their timing. Export
retains the complete recognized transcript and the recording's SHA-256.

This is **word recognition and text matching**, not phoneme-level forced alignment,
speaker diarization or verified production alignment. Short/partial/low-confidence
matches are flagged. Names come from the screenplay. Duplicate or reordered takes,
music, short generic phrases and recognition errors can produce ambiguous matches.
The current order-preserving matcher has a 64-million-cell bound; longer projects
may require a smaller script or recording. The report does not overwrite animation,
invent phoneme timings, associate clips automatically or advance production status.

Alternate installations can set `ODYSSEY_SPEECH_PYTHON`, `ODYSSEY_SPEECH_WORKER`
and `ODYSSEY_SPEECH_MODEL` to existing local paths. The provider checks output bounds,
times out after 30 minutes and terminates its owned process on cancellation.

Provider references: [faster-whisper](https://github.com/SYSTRAN/faster-whisper)
and [small.en model](https://huggingface.co/Systran/faster-whisper-small.en).

## Important current limits

* Optional English acoustic word recognition is implemented as described above.
  Phoneme recognition and acoustic forced alignment remain unimplemented.
* WAV supports RIFF PCM8/16/24/32 and IEEE float32 only. Extensible WAV, RF64,
  compressed WAV and FLAC/OGG decoding are not implemented. MP3 import uses Windows
  Media Foundation (Media Feature Pack may be needed on Windows N). It accepts mono
  and stereo Layer III, CBR/VBR, with 256 MB source and 64-million decoded-sample
  limits. Codec delay/padding is retained; times use the decoded recording clock.
  Normalize/resample/trim/silence tools exist in the SDK; only waveform,
  playback and peak/RMS analysis are exposed in the current host.
* Twenty-one speech channels cover the jaw, teeth, lips, corners, tongue body, tip and
  forward reach. The default English generator moves through AY, AW, EY, OW
  and OY within each aligned vowel. Custom viseme profiles keep their own
  mappings. These are procedural targets and need calibration for each rig.
* Graph editing is single-key; box/multiple selection, tangent handles and timeline
  markers are outstanding. Cubic tangents exist in the model/interchange. Visemes
  are derived from phonemes, not separately editable intervals yet.
* Batch estimation is transactional across all lines. Cancellation is checked
  between lines (WAV cancellation discards the completed decode). Durable queues,
  scene/chapter scope, retry/recovery, batch alignment and batch export are pending.
* Character definitions are currently speaker names derived from dialogue, not a
  full character database. Profile authoring UI, multiple rig management and
  calibrated performance presets remain pending. The desktop now renders actual
  local DNA geometry; see [local mesh setup](Native/README.md).
* Unreal 5.6.1 and MetaHuman Animator are installed, but no Unreal code is modified
  in this increment. AnimationSequence/Control Rig/Sequencer/Blueprint import and
  external preview remain pending; they are not claimed unavailable or tested.
* Layout resets work; persistent layout/preferences, autosave and project recovery
  remain pending. Save As with audio references stays within the same directory;
  relocate the complete project directory to retain relative paths.
* Decoder tests use synthetic PCM/MP3 fixtures. The supplied Scene 3 recording and
  master manuscript were additionally used to exercise real acoustic matching.
  Word matching is not validation of phoneme accuracy or MetaHuman animation quality.

See [development log](Documentation/DEVELOPMENT_LOG.md) for audit findings,
validation evidence and remaining implementation stages.

### Visible recording presentation

Run the existing C++/CLI executable with:

```powershell
& ./Build/x64/Debug/OdysseyLipSync.exe --present-recording 'C:/path/master.docx' 'C:/path/recording.mp3' 'P:/path/new-empty-output-folder'
```

This opens the real application, imports and extracts the document, runs the
configured local acoustic word recognizer in the background, matches dialogue,
and opens a recording-performance window. The window lists script candidates,
highlights the playing line, and shares one audio playback clock between its
waveform, estimated phonemes, visemes, facial curves and schematic face. Playback
starts automatically and loops until paused or Loop recording is unchecked.
Double-click a candidate to audition it. Save corrections persists graph edits.

WordTimedPhonemeEstimator divides each recognised word's acoustic interval into
approximate pronunciation phones. It retains silent gaps, clips overlapping word
intervals and skips zero-length intervals. It sets Estimated=true and zero phone
confidence. These are previsualization estimates, not phoneme forced alignment.
The current English grapheme fallback needs pronunciation review. Character names
come from the matched screenplay; the recognizer does not perform diarization.

The output folder must initially be empty. It contains manuscript.odlg (all
extracted original lines and IDs), matches.json (candidate associations and
original acoustic words), recording.odlg (one explicitly aggregate recording
performance), recording.ophn, recording.olip, english.ovis, a local Audio copy,
workflow.log, preview-status.txt and preview.png. The aggregate performance has
its own ID; it does not replace original dialogue resources or mark those lines
aligned. Source DOCX and MP3 files are not modified.

The preview supports a small command interface without mouse automation. Write
one command to transport.command in that output folder: play, pause, restart,
seek <invariant-seconds>, or capture. The UI consumes the file approximately
every two seconds. preview-status.txt reports playback position and jaw value;
capture writes the actual form's GDI+ rendering to preview.png. To avoid a partial
command read, write a temporary file then rename it to transport.command.

### Facial expression and recording controls

Use **View > Facial Expression Control** (F4) for brows, eyes and eyelids.
See [MetaHuman upper-face authoring](Documentation/METAHUMAN_UPPER_FACE.md)
for mapping and preview limits. The separate eyes and eyebrows editor and its
Ctrl+Shift+E shortcut have been retired.

**Audio > Recording performance** (Ctrl+Shift+R) opens the shared performance
view. Opening it again focuses the existing window. If a recording is associated
with the selected dialogue, the application loads it in the background.
Save corrections writes the shared project. Use **View > Close editor windows**
to close these views while keeping the project open.

A companion **matches.json** beside the project restores the recording's candidate
script lines on audio load. Its bounded/versioned schema, timings, SHA-256 and
duration are verified. Missing reports leave a usable current-dialogue preview;
invalid or unrelated reports are skipped with an Output message. Recognition is
not rerun when reopening the recording view. Match reports exported from the matching
review window can be placed beside the project with this name.

`OdysseyLipSync.exe --open-editors "path/to/recording.odlg"` opens a saved project
and shows Recording performance and the Facial Expression Control panel.
The older `--present-recording` command retains its separate new-output generation
workflow; it is not used by the toolbar buttons.

### Actual MetaHuman head and topology

**MetaHuman head** (Ctrl+Shift+M) opens the native Unreal preview launcher.
Its dual view displays the installed UE 5.6 head as shaded geometry and a
deformed wireframe, driven by the same audio playhead and expression controls.
See [native preview setup and limits](Documentation/METAHUMAN_PREVIEW.md).
The initial speech mappings require calibration; the recording's estimated
phonemes remain estimated.


### Standard formats and legacy recordings

The rebuilt guided view keeps the main editor's recording list, tabbed workspace,
preview and shared transport. New files use JSON; Unreal export uses CurveTable CSV
and PCM WAV. The native plugin's Tools > Import facial animation CSV creates actual
AnimationSequence, CurveTable and SoundWave assets for the selected facial skeleton.
Original KotOR LIP V1.0 recordings can bypass recognition using their timed mouth
poses. See [workflow and import instructions](Documentation/PRODUCTION_WORKFLOW.md).
