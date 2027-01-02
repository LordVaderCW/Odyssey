# Odyssey dialogue resources — version 1

New editor resources use ordinary `.json` filenames. The internal `Format` values
below remain stable for backward compatibility; they no longer prescribe filename
extensions. Unreal export uses standard CurveTable `.csv` and PCM `.wav`; the native
editor importer creates actual `.uasset` files. Original KotOR `.lip` imports retain
the existing binary format. Earlier custom-extension JSON files remain readable. Property names are case-sensitive by convention; write the exact
names below. Serializers use fixed typed DTOs and no JavaScript type resolver,
BinaryFormatter or runtime type activation. Do not add polymorphic `__type` fields.

Every root contains `Format` and integer `Version: 1`. Unknown versions are rejected.
Older filename conventions are migrated without deleting the original files. Additive optional fields
receive documented constructor defaults; required envelopes and project/dialogue
identifiers must be present. Unknown fields are not retained when reserialized.
Consequently, use a new schema version for data requiring round-trip preservation.

Numerical time is always finite double-precision **seconds**, never frame indices.
Supported sample rates for animation are 24, 25, 30, 48, 50, 60 and 120 FPS. Do not
round stored seconds to frame precision when importing acoustic alignment.

## Project JSON (legacy `.odlg`)

Root fields: `Format: "odlg"`, `Version`, GUID `Id`, `Name`, `Screenplay`,
`FramesPerSecond` (default 60), `WordsPerMinute` (default 150), `Lines` array and
optional `Rig`. Project and dialogue GUIDs use canonical hyphenated D format.

Each line contains `Id`, `Chapter`, `Scene`, `Character`, `Text`, `Direction`,
`Emotion` (default Neutral), `Intensity` (0–1), `PauseSeconds` (0–3600), `Language`
(default en), `AudioPath`, string arrays `Takes` and `Branches`, `Status`, and
optional embedded `Phonemes` and `Animation` resources. Embedded resources' DialogueId
must equal the containing line Id. Branch values refer to existing dialogue IDs;
cycles are allowed, dangling IDs are rejected. Takes are alternative relative paths.

Additive optional fields `StageDirections` and `BranchContext` default to empty
strings when absent. StageDirections contains non-spoken preceding action prose;
BranchContext preserves an authored choice/convergence heading and does not create
entries in the ID-based Branches graph. Explicit null values are invalid.

`Status` is a numeric enum: 0 Written, 1 Recorded, 2 Aligned, 3 Animated, 4 Reviewed,
5 Exported. Review and export milestones are editorial decisions, not inferences
from successful serialization. Script estimates can be Animated without being
acoustically aligned. A screenplay text revision resets its matched line to Written
while retaining associated resources for review; it does not silently delete them.

Paths are relative to the project directory. Rooted paths, drive specifications,
invalid path characters and `..` components are rejected. Loading does not open
associated recordings automatically. Missing recordings remain editable metadata.
Filesystem junction/symlink containment is not a security boundary in this format.

The project reader limits input to 32 MB, 100,000 lines and JSON recursion 64.
Validation additionally applies all embedded-resource constraints. Files are saved
through same-directory temporary files and atomic replacement; `.bak` preserves
the previous destination. Failure before replacement leaves the live project intact.

## Screenplay grammar and identity

Supported inputs:

```text
# Chapter One
INT. CONTROL ROOM - DAY

[id=11111111-1111-1111-1111-111111111111]
(quietly, with concern)
ALEX: We need to leave now.

JAMIE
I know.
Give me a moment.
```

`#` introduces chapters; `##`, INT. and EXT. introduce scenes. Uppercase character
cues introduce dialogue blocks; CHARACTER: text is the unambiguous compact form.
Parenthesized standalone lines are directions. Blank lines end blocks. Action
prose outside a speaker block is ignored. This is a documented subset, not a full
Fountain parser (dual dialogue, title-page metadata and all screenplay conventions
are not implemented).

Explicit `[id=GUID]` tags retain identity across word changes/reordering. Without a
tag, exact chapter/scene/speaker/text matches use previous occurrence order. New or
ambiguous rewritten lines receive new GUIDs. `ToTaggedText` canonicalizes extracted
dialogue; it intentionally omits non-dialogue action prose. Keep the original
screenplay if those sections are needed. Duplicate/malformed IDs fail extraction.

Word formatting-aware imports use explicit role tags:

```text
# ACT I
## SCENE 003 — THE ARRIVAL
[location] INT. SHIP — MAIN HOLD
[speaker] ALEX
[delivery] V.O.
[stage] The lights dim.
[speech] Stay beside me.
[branch-choice] LIGHT SIDE
[speech] Help them.
```

`[speaker]` retains its speaker across blank paragraphs and `[stage]` text.
`[speech]` creates one dialogue resource without interpreting a colon or uppercase
speech as a new character. `[delivery]` applies to that speaker cue; inline square
bracket directions are removed from speech and stored with delivery. `[branch]`
resets the speaker, while `[branch-choice]` preserves an established speaker for
bracketed response choices. `[note]`, `[section]` and `[unassigned]` are non-spoken
and end the current speaker. Unassigned quotes remain visible for manual repair.
Canonical tagging retains stage and branch context but omits unrelated source notes.
Untagged identity matching includes chapter, scene, branch, speaker and exact text.

## Acoustic words and matching JSON

These additional JSON reports do not use `.ophn`: their times describe recognised
words, not phonemes. Recognition request format is `odyssey.speech-request`, version
1, with local `AudioPath`, `Language` and `ModelDirectory`. The supplied worker only
supports English. A process boundary isolates modern dependencies from the SDK.

`odyssey.words`, version 1: `Provider`, `Language`, `Duration` and `Words`. Each word
contains `Text`, `Start`, `End`, and model `Confidence` in [0,1]. Limits are 16 MB,
100,000 words, 4,096 characters per word and 86,400 seconds. Starts are ordered;
overlaps can be represented. Non-finite values and invalid envelopes are rejected.

`odyssey.audio-match`, version 1: `RecordingName`, `RecordingSha256`, `Recognition`,
`RecognizedTokens`, `MatchedTokens`, `RecordingCoverage`, and `Matches`. Each match
contains `DialogueId`, `Scene`, `BranchContext`, `Character`, authored `Text`, observed
word `Start`/`End`, `MatchedWords`, `ScriptWords`, `Coverage`, `AcousticConfidence`,
and `NeedsReview`. Coverage and model confidence are separate measures, neither a
guarantee of timing accuracy. Short/incomplete/low-confidence matches are flagged;
all candidates require audition. Reports are export-only review artifacts and do
not silently alter source projects, animation resources or production status.

## Phoneme JSON (legacy `.ophn`) phonetics / alignment interchange

Root: `Format: "ophn"`, `Version`, `DialogueId` (GUID or empty for audio-only data),
`Language`, `Provider`, `Estimated`, `Items`.

Each item: `Symbol` (ARPABET base phone, SIL or UNK), `Ipa` (optional IPA string),
`Word`, `Start`, `End`, `Confidence` (0–1), `Manual`. Intervals are ordered,
nonoverlapping, nonnegative and strictly positive duration. Gaps are legal. Explicit
SIL intervals preserve pauses. Resource time is limited to 86,400 seconds and count
to 1,000,000 phones. Unknown symbols map to the neutral pose.

Word-level boundaries can be reconstructed from consecutive Word labels, but there
is not yet a separate timed-word schema. IPA is retained as metadata; conversion
between arbitrary IPA and ARPABET is not implemented. Acoustic confidence values
are supplied by the external producer and validated only for range. Script
estimates set Estimated=true and Confidence=0, never fabricated acoustic confidence.

Example:

```json
{"Format":"ophn","Version":1,"DialogueId":"","Language":"en-GB",
 "Provider":"Example authored timing fixture","Estimated":true,
 "Items":[{"Symbol":"M","Ipa":"m","Word":"me","Start":0.1,"End":0.2,
 "Confidence":0.0,"Manual":false},{"Symbol":"IY","Ipa":"iː","Word":"me",
 "Start":0.2,"End":0.5,"Confidence":0.0,"Manual":false}]}
```

## `.ovis` viseme profile

Root: `Format: "ovis"`, `Version`, `Name`, `Phonemes` (symbol-to-viseme dictionary),
`Poses` (viseme-to-channel-weight dictionaries). `Neutral` is required. All mapping
targets must exist. Weights are finite 0–1. Maximum 4,096 mappings, 256 poses and
256 channels per pose. Default English poses: Neutral, Closed, Bite, Round, Wide,
Open, Tongue and Consonant. They drive jawOpen, lipClose, lipRound, lipStretch,
tongueUp and lowerLipBite. The basic generator samples those six channels only.

## `.olip` and `.ofac` animation

Root: `Format` is olip or ofac; `Version`, `DialogueId`, `FramesPerSecond`, `Duration`
and `Curves`. The same typed curve schema supports speech and expression resources.
The desktop currently exports combined animations as olip; SDK callers can write
ofac for a separate facial layer.

Curve fields: unique `Channel`, `Manual`, `Visible`, `Locked`, and `Keys`.
Key fields: `Time`, normalized `Value`, `Interpolation`, `InTangent`, `OutTangent`,
`InWeight`, `OutWeight`. Handle weights are fractions of the adjacent segment;
missing weights default to one third for older files.
Interpolation codes retain 0 Constant, 1 Linear, 2 SmoothStep, 3 Cubic Hermite;
new codes are 4 EaseIn, 5 EaseOut, 6 EaseInOut, 7 Bezier and 8 AutoClamped.
Bezier solves time along weighted handles. AutoClamped uses monotone harmonic
slopes, flattening extrema. `GenerationInterpolation` records the automatic
source mode. Older animations default to Linear.
Dialogue lines also persist `Markers` (each has `Time` in recording seconds and
`Name`). Missing marker lists default to empty; markers do not affect animation.
The preceding key controls the segment; Hermite tangent units are value/second.
Evaluation clamps endpoint values and Hermite overshoot to 0–1. Keys must be
strictly increasing, finite, nonnegative and within Duration. Maximum 256 channels,
2,000,000 total keys and 86,400 seconds.

Manual or Locked channels survive regeneration as independent copies. Other
non-articulation channels also survive speech regeneration. This is whole-channel
protection; partial-range regeneration/locking is not implemented. Generated
closure suppresses jaw opening, lip rounding and stretching; round suppresses
stretch. Manual edits are permitted to depart from those generated constraints.

Expression defaults affect only browUpLeft, browUpRight, browDown, eyeWide,
eyeSquint, cheekRaise and noseWrinkle. Multiple envelope layers add and clamp.
These defaults are not calibrated anatomical or MetaHuman control values.

## `.orig` rig calibration

Root: `Format: "orig"`, `Version`, `Name`, `TargetSystem`, `Bindings`.
Binding fields: `Source`, `Target`, `Scale` (default 1), `Offset` (0), `Invert`
(false), `Minimum` (0), `Maximum` (1). Values are finite and min <= max. A source
can drive many targets; duplicate target names fail validation to avoid ambiguous
mixing. Maximum 4,096 bindings. Evaluation is:

```text
input = Invert ? 1 - sourceValue : sourceValue
targetValue = clamp(input * Scale + Offset, Minimum, Maximum)
```

TargetSystem is metadata, not an implicit integration. Naming it MetaHuman does
not validate controls against a particular MetaHuman or engine installation.
The rig author supplies verified target names and character-specific calibration.

## Limits and interchange

Standalone performance/profile files are limited to 32 MB and JSON depth 64.
Call the typed `PerformanceResourceSerializer` readers; do not deserialize arbitrary
application objects. JSON output uses invariant numerical formatting. Dialogue CSV
quotes all fields, escapes quotes, and prefixes potential formula cells with an
apostrophe for safer spreadsheet consumption. CSV is an export view, not the
authoritative persistence format.

## Optional .orig semantic bone references

Version-one .orig profiles may include Bones, defaulting to an empty list for
older resources. Each entry contains Name (unique exact joint name), Region,
Side (L, R or C relative to the character) and Controls (existing target names
from Bindings). Null lists, duplicate bone names, invalid sides and dangling
controls are rejected. These are semantic relationships, not joint matrices,
skinning weights, hierarchical parents or a substitute for DNA/RigLogic.
The MetaHuman UE5.6.1 upper-face profile has 22 references and 26 FDS bindings.
metahuman-upper-face.ofac stores authored upper-face curves renamed to their
CTRL_expressions_* target controls; seconds, interpolation and ownership IDs
retain their usual .ofac meaning. No new binary resource format is introduced.

## Saved acoustic matching report (.json)

`DialogueAudioMatchReport.FromJson` reads `odyssey.audio-match`, version 1, using
typed JSON without a type resolver (32 million characters, depth 32). It validates
the nested acoustic word resource, ordered finite candidate intervals within the
recording, GUID dialogue IDs, token counts, coverage and confidence in [0,1]. An
optional SHA-256 must be 64 hexadecimal characters. IDs refer to the original
screenplay; an aggregate performance can have a different dialogue ID.

The desktop audio loader recognizes `matches.json` beside the .odlg project and
limits the input file to 32 MB before parsing. Attaching candidates additionally
requires a SHA-256 matching the actual selected audio file and a duration within
0.25 seconds of the decoded audio. Reports without that provenance remain
readable through the SDK but are not automatically attached in the desktop.
Missing, malformed or unrelated reports do not prevent audio decoding; the
desktop shows no stale candidates and logs rejected reports in Output.

## Local acoustic alignment result (version 1)

`alignment.json` uses `Format: odyssey.alignment`, `Version: 1`, `Words` (the typed
odyssey.words schema, now populated by acoustic forced alignment), `Phonemes`
(the ophn schema with Estimated=false) and `ReviewWords` (G2P pronunciation review
strings). Confidence zero means unavailable. Readers require the envelope and
reject estimated, unknown, unordered, empty or out-of-duration acoustic intervals.
JSON is typed, bounded to 32 MB and never uses runtime object type resolution.

`odyssey.alignment-request`, version 1, carries a local WAV AudioPath,
ModelDirectory and Recognition transcript. Recognition boundaries partition input;
they are not copied as the final word/phone boundaries. The worker produces only
local output and fails if any segment or phoneme cannot be aligned/represented.

## Application production queue (.olwf, version 1)

This is application metadata, not a core SDK resource. `production.olwf` contains
Format=odyssey.production, Version=1, ScriptName and Clips. Each clip has a GUID Id,
display Name and filename-only AudioFile. Paths derive from `Clips/<GUID>/`; rooted
paths, traversal, duplicate identities and malformed envelopes are rejected. The
manifest is capped at 2 MB and 10,000 entries. Writes use atomic replacement.

The root screenplay.odlg preserves the imported dialogue identities. Each clip
stores copied audio, matches.json, alignment.json, recording.ophn,
metahuman.ofac, metahuman.orig and recording.odlg. The latter includes abstract
editor channels and the precomputed FDS curves. Generated filenames are fixed;
user-supplied paths cannot select arbitrary output destinations. Presence of a
validated checkpoint permits resume; completed projects are never regenerated by
the queue. Recording SHA-256 is checked before reusing matches/preview curves.

FacialCurve's optional version-one `RigBaked` boolean defaults to false for old
resources. True identifies an automatic rig-control copy. A manual abstract source
correction supersedes that copy during MetaHuman evaluation; a manually edited FDS
curve still has final precedence. Sampling times and existing interpolation data
are unchanged. Export again after advanced edits to refresh derived files.


## Standard Unreal CurveTable CSV

The first row is `Name,0,<seconds>...`; subsequent rows contain one raw FDS control
name and normalized values at those times. Export is culture-independent and samples
at the selected frame rate, including the exact final time. Use Linear interpolation
when importing through Unreal's built-in CurveTable factory. The Odyssey native
importer validates the table and creates an AnimationSequence with identical float
curve names and samples. Animation assets are serialized only by Unreal itself.

The workspace now writes production.json, screenplay.json, recording.json,
phonemes.json, animation.json and rig.json. Schema discriminators and versions
are unchanged. This is metadata interchange, not a claim that Unreal directly reads
editor-project JSON. See PRODUCTION_WORKFLOW.md for the native asset import route.

## Detailed mouth tracks (compatible version-one extension)

The optional abstract tracks upperLipRaise, lowerLipDepress, upperLipRollIn,
lowerLipRollIn, lipPress, lipPurse, mouthCornerPull and mouthCornerDepress use the
existing normalized FacialCurve representation. Missing tracks evaluate to zero.
No extension or envelope change is required. The project JSON bound is 32 MB to accommodate 60 FPS recordings. Redundant constant samples are removed
without removing the endpoints of a hold. Old six-track projects remain readable.

Explicit Create animation upgrades six-track acoustic recordings once, with a
History backup and retention of manual/locked tracks. Completed detailed recordings
retain their existing authoring data on subsequent runs.

The further optional `upperLipDown` channel uses the same normalized representation
and maps to MetaHuman mouthUpperLipTowardsTeethL/R. Detailed acoustic recordings
without it are upgraded on Create animation, preserving manual/locked keys and
backing up the preceding recording. No file extension, format version, or bound
changes are required. Native Unreal transition settings are preview preferences,
not new SDK resource formats.


Optional speech-preparation fields (2026-12-17): production manifests and dialogue
projects accept `AnticipationSeconds` in [0, 0.2], defaulting to 0.08 when absent.
Generated facial animations record `AnticipationSeconds` and `ArticulationVersion`
(currently 3). Absent animation metadata defaults to zero, identifying older or
external animation without claiming it used the new algorithm. Existing version-1
envelopes and standard Unreal CSV/WAV exports are unchanged. Generation metadata
is validated and used only when explicitly creating/regenerating acoustic curves.


Optional `GenerationSettings` (2026-12-18) in production manifests and facial
animation resources records `ReductionTolerance` (0–0.02, default 0.0025),
`CustomBezier` (default false), `InWeight` / `OutWeight` (0.001–1, default 1/3),
and `InSlope` / `OutSlope` (0–3, default 0). Missing objects receive compatible
constructor defaults; explicitly null or non-finite settings are rejected.
Weights and slopes affect Bezier only when CustomBezier is enabled. These values
are source-generation metadata, not Unreal post-processing preferences. Changed
settings take effect on explicit Create animation, preserving manual/locked tracks.


### Custom transitions (LipSync 1.9.5 and SDK 1.4.3)

The Custom item is stored as Bezier with CustomBezier enabled. The optional
Points list in source, vowel and consonant settings holds up to 32 interior
FacialKey records, ordered by normalized time. Time and value run from 0 to
1 with fixed endpoints. Neighboring times must differ by at least 0.0001.
Interior slopes can be signed with magnitude up to 1000. Handle weights
are fractions of the respective neighboring intervals. Empty or absent
lists retain two endpoints.

Generated source curves flag inserted keys with TransitionPoint so a new
fit can replace them without accumulating extra keys. The local preset
dictionary lives in facial-authoring.curves.json alongside the pose library.
Project settings store a copy of the shape independent of the preset file.

The project setting `SmoothVowelEntry` defaults to false, including when
absent from older settings. True uses engine SmoothStep on the shared
opening of vowel-led phrases without replacing the stored vowel curve.
This setting is independent of the named presets.

### Speech envelope settings (articulation revision 4)

`CurveGenerationSettings.Vowels` and `.Consonants` each contain `Mode`, `InWeight`,
`OutWeight`, `InSlope` and `OutSlope`. Missing properties in older files use
SmoothStep, one-third handle weights and zero slopes. Explicit null envelopes,
invalid interpolation values, nonfinite numbers, weights outside [0.001, 1], or
slopes outside [0, 3] are rejected. These shapes affect source articulation before
fitting and rig baking; manual and locked tracks remain protected.

Version-one `odyssey.face-frame` packets optionally contain boolean `LivePreview`.
Absent means ordinary playback. True identifies direct desktop pose audition;
the plugin applies current controls without its speech-transition filter. Sequence
ordering and the atomic frame-file transport are unchanged.


Centered expression authoring retains existing ODYSSEY_layer_* intensity/enabled
curves. An ordinary constant manual curve named ODYSSEY_axis_<positive-layer-id>
marks a pair as one centered axis. Its presence makes evaluation subtract opposing
strengths before applying them, so crossing the midpoint is neutral. Legacy
animations without the marker retain their original layer mixtures.

Directed influence strengths use ordinary manual curves named
ODYSSEY_influence_<source-layer-id>__<target-layer-id>. Values are in [0,1].
Reversed polarity is represented by swapping target endpoint IDs, keeping the
existing normalized-curve format. The UI stores a constant key at time zero;
the evaluator samples at playback time. Disabling removes that influence's
channels. Only installed layer IDs participate, and contributions use original
source weights once, with bounded results and no recursive chains. These authoring
channels remain in project/animation resources; native preview and baked export
receive the evaluated standard facial and head controls.
