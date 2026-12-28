# MetaHuman eyes and eyebrows

Current desktop preview: real local DNA geometry and standalone RigLogic are now
the default; see [local mesh setup](../Native/README.md). The semantic-map and
schematic notes below document the earlier diagnostic view and export contract.

Target verified locally: Unreal Engine 5.6.1 (changelist 44394996). The schematic
uses a semantic map of 22 named MetaHuman joints and 26 independent left/right
expression inputs. Character left appears on the viewer's right.

The joint names were checked against the installed MetaHumanCharacter face
IdentityTemplate/SKM_Face.dna. Control names were checked against
MetaHumanSDKEditor/Private/Verification/VerifyMetaHumanCharacter.cpp and
MetaHumanCoreTech/Private/GuiToRawControlsUtils.cpp. Run
Tests/Verify-MetaHumanMap.ps1 with the engine directory, generated .orig profile
and report path to reproduce the name audit. The name-audit tool does not copy character assets. The newer local mesh preview
uses a separately supplied, Git-excluded copy of the user's head DNA.

## Mapping and limits

Each side includes ForeheadIn/Mid/Out, Eye, Pupil, EyelidUpperA/B,
EyelidLowerA/B and EyeCornerInner/Outer, using their FACIAL_L_ / FACIAL_R_
prefixes. The source controls are browRaiseIn, browRaiseOuter, browDown,
browLateral, eyeBlink, eyeWiden, eyeSquintInner, eyeCheekRaise, eyeRelax,
eyeLookUp/Down/Left/Right with L/R suffixes. Exported targets use the exact
CTRL_expressions_ prefix. Eye gaze directions are character-relative.

The .orig Bones field describes joint identity, region, side and semantically
related controls. It does NOT assert direct one-to-one control-to-bone weights,
a skeleton hierarchy, bind transforms or a character-specific RigLogic solution.
Schematic coordinates are authored normalized 2D projections. Eyelid closure
visually dominates widening; pupils are clipped inside the eyelids. Eye and brow
markers can be hovered for exact bone names. The bone-map tab lists all mappings.
This is the beginning of the MetaHuman authoring contract, not calibrated
MetaHuman deformation or proof of an Unreal animation-asset import.

Epic's rig model distinguishes semantic controls from solved joint transforms:
https://dev.epicgames.com/documentation/en-us/metahuman/metahuman-dna-rig-definition-and-rig-operation
Blink control semantics:
https://dev.epicgames.com/documentation/en-us/metahuman/mh-standards-docs/eyeBlinkL
A real character preview still requires that character's DNA and RigLogic
execution. The installed template is used here to verify names, not to invent
character-specific motion. No new Unreal API calls are claimed or introduced.

## Authoring

Open Animation > MetaHuman eyes and eyebrows (Ctrl+Shift+E), or Eyes / eyebrows
in the recording-performance window. The independent C++/CLI form provides 17
editable stylized emotive presets, intensity, independent L/R values, time range,
transition, a bilateral blink action, audition, undo/redo, waveform and playback.
The values table is the editable pose; the face can instead be playing authored
curves after Clear audition or Apply to range. Presets are artistic choices,
not emotions inferred from text/audio.

Apply to range writes SmoothStep envelopes in double seconds. It preserves
speech curves, locked channels and animation outside the selected range; it
splits existing boundary segments with Hermite interpolation. Authored channels
are marked Manual so lip-sync regeneration retains them. Legacy generic brow/eye
channels are supported and retained outside newly authored intervals. Closing an
editor clears transient audition values; authored changes remain in its owning
project session and the existing save/close workflow.

Save + export writes the project, combined recording.olip,
metahuman-upper-face.orig and metahuman-upper-face.ofac. The latter is an
engine-independent upper-face animation resource whose channels carry exact
MetaHuman FDS names. It is not an Unreal .uasset or a baked joint animation.

## Command interface

```powershell
& ./Build/x86/OdysseyLipSync.exe --preview-expressions 'P:/path/recording.odlg'
```

This opens an existing performance, decodes its relative audio association and
shows the expression editor. In its project folder, atomically rename a text
file to expression.command. Supported commands: preset <FacialEmotion>,
intensity <0..1>, range <start> <end>, apply, clear, blink, undo, redo, save,
seek <seconds>, play, pause, playpause, loop on, loop off and capture. Numeric
arguments use invariant decimal notation. expression-status.txt reports state.
The command file is consumed before execution; wait for status or the requested
output artifact before assuming an operation has finished. capture renders the
actual form to upper-face-preview.png. Commands use the same handlers as buttons.

## Local recording validation

A separate copy of the user's Scene 3 performance is under
Build/Diagnostics/Presentations/Scene3-Expressions-20261213-132511. Four explicitly authored
illustrative presets span 0-7 (Confused), 8-15 (Angry), 16-23 (Surprised), and
24-31 seconds (Sad), at intensity 0.8, with blinks at 3, 11 and 19 seconds.
These choices demonstrate the controls, not the manuscript's intended acting.
The first 32 seconds loop for on-screen review. Original manuscript/audio and
original six speech curves remain unchanged. The generated copy has 32 curves:
six original speech curves plus 26 upper-face curves. Disable Loop selected range
to play the full recording.

If a range boundary lands inside a clamped cubic overshoot, authoring rejects it
without committing changes. Move that boundary to an existing key; this avoids
silently changing the original interpolation outside the selected range.
