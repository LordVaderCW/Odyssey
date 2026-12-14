# Speech animation workspace

The full editor remains the default. **Guided workflow** opens a simpler editor
with recordings on the left, Screenplay / Matched lines / Words / Animation /
Output tabs in the centre, a schematic preview on the right, and a shared waveform
and transport below. **Full editor** returns to all existing editing tools.
The actual MetaHuman remains in the native shaded/topology preview window.

Use **File > Open**, **Ctrl+O**, or the guided workspace's **Open** button to
open a saved project. Open `production.json` in the workspace's root folder to
restore the recording queue and its generated resources. The loader reads the
file's format: production manifests open the guided workspace, and dialogue JSON
or older `.odlg` files open the full editor. Keep the `Clips` folder and
`screenplay.json` beside the production manifest when copying a workspace.

The Screenplay tab is a read-only, word-wrapped reading view: scene headings and
character cues are distinct, dialogue is indented, and stage directions are italic.
Editorial notes and branches remain readable; internal tags and persistent IDs are
hidden. The original source is retained for parsing and the full editor. Opening a
workspace starts on this reading tab; matching results have their own tab.
**Follow dialogue** selects and scrolls the active matched line and screenplay
paragraph during playback or scrubbing. Disable it to browse independently.

1. **Add script** imports DOCX, Fountain or text. Choose a parent folder; the app
   creates a separate workspace beneath it. **New workspace** also supports starting
   with older audio and LIP data without a screenplay.
2. **Add audio** copies WAV/MP3 recordings into separate take folders and starts
   recognition and script matching. A same-named `.lip` beside the audio is detected
   automatically; **Import LIP** can associate a differently named file with the
   selected recording. Older wrapped KotOR WAV/MP3 audio uses the existing SDK
   format inspector before decoding.
3. Review **Matched lines** and **Words / timing**. Character names come from the
   screenplay, not acoustic speaker identification. **Load selected** auditions
   the recording. Correct recognized words before alignment; spell numbers as spoken.
4. **Create animation** aligns words and phonemes acoustically and generates forty
   MetaHuman FDS controls. For legacy LIP it preserves the original viseme times and
   retargets the mouth poses instead; it does not invent recognized words or phones.
5. **Preview MetaHuman** opens the existing native Unreal head and starts sound when
   connected. Both editor views share playback and manual corrections.
6. **Export to Unreal** writes standard `curves.csv` and `unreal-audio.wav` per take.
   In Unreal with the Odyssey plugin, select the target face mesh or skeleton in
   the Content Browser, then **Tools > Import facial animation CSV**. Select the
   exported CSV. The importer creates native AnimationSequence, CurveTable and
   SoundWave `.uasset` files under `/Game/OdysseyLipSync`, without overwriting assets.
   Alternatively use Unreal's built-in CSV import as a CurveTable with **Linear**
   interpolation and import the WAV normally.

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
Retargeting retains the source times and uses linear interpolation between poses.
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
OdysseyLipSync.exe --prepare-production "empty-output-folder" "screenplay.docx" "recording.mp3"
OdysseyLipSync.exe --open-production "output-folder/production.olwf"
OdysseyLipSync.exe --present-production "output-folder/production.olwf"
OdysseyLipSync.exe --verify-production "evidence-folder" "output-folder/production.olwf"
```

The verification mode loads the actual saved curves and decoded MP3 through the
guided UI, checks acoustic phoneme provenance, advances the real audio playback
clock and saves a UI bitmap. It does not launch Unreal. Presentation mode launches
the native head preview and starts synchronized playback after connection.

Implementation references: [MFA alignment command](https://montreal-forced-aligner.readthedocs.io/en/v3.3.7/user_guide/workflows/alignment.html),
[US ARPA acoustic model](https://mfa-models.readthedocs.io/en/latest/acoustic/English/English%20%28US%29%20ARPA%20acoustic%20model%20v3_0_0.html).
