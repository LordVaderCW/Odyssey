# AutoKey and camera performance

## LipSync

In the Curve Editor, hold the middle mouse button and drag to pan time and values.
Horizontal movement stays within the recording range (zoom in to move through
time); vertical movement shifts the value view. The Dope Sheet pans time and
scrolls track rows. Panning turns Follow off without changing the playhead,
selection or animation. **Ctrl + middle click** or **Fit** restores the view.

AutoKey sits immediately after Cancel in the playback controls. Neutral means off;
green means enabled. Enable the desired facial controls, turn on AutoKey, move the
playhead, and adjust a slider. Each completed drag or keyboard adjustment writes
an undoable key at that animation frame. Linked left/right controls key together.
Adjusting an enable checkbox also keys its state. Scrubbing alone creates no keys.
Playback pauses when you adjust a control with AutoKey armed.

For a previously unanimated control, the first edit after frame zero establishes
a neutral starting key. Existing animation is retained. Locked tracks reject the
whole linked edit. AutoKey turns off when opening another recording. With AutoKey
off, sliders continue to audition; the diamond button inserts a key explicitly.

Directions: On/Off switches generated screenplay directions in preview and
export. It does not delete detected directions or alter the screenplay. The
setting is saved with the recording, supports Undo/Redo, and survives normal
regeneration. Manually edited or locked expression controls remain independent.
Keying a muted generated control starts a new manual track; Undo restores its
original generated keys. This avoids reactivating old direction keys while acting
with the directions switch off.
Save the recording before generating/exporting through the production pipeline.

The behavior follows Autodesk's [Auto Key animation mode](https://help.autodesk.com/cloudhelp/2022/ENU/3DSMax-Animation/files/GUID-81590519-B1AC-4E8E-A8F4-4113AC324800.htm):
changes create keys at the selected time and establish the original value at the
starting frame. LipSync retains its existing audition behavior when AutoKey is off.

## Direction Control

Facial Expression Control includes a Direction Control group. A is the transition
into a pose, B is its hold, and C is the return to neutral. Fields use **seconds**
with three decimal places, for example 0.600, 1.200 and 0.800. Enable **Override
screenplay timing** to use these values for the selected recording, then choose
**Apply direction timing** to rebuild only detected directions and reload the
recording. With the override off, Apply restores each screenplay cue's own timing.
Manual and locked curves remain protected, and the preceding recording is backed
up in History. Review timing warnings in Output.

Writers append `| A=0.600 B=1.200 C=0.800` after a combined pose. See the full
[direction-writing guide](../AgenticTools/lipsync_directions.md) for sequences,
short-line handling, paired eyes and timing bounds.

## OdysseyDNA plugin

Incoming tuning now offers the same Linear, SmoothStep, SmootherStep, Ease,
Ease In, Ease Out, Ease In Out, Bezier and Step curves as the other curve editors.
Bezier exposes both handle times and values. The graph shows the final response,
including input response, strength and tuning blend. Existing exponent-based
profiles retain their response. Both the full expression profile and independent
tuning profiles store these curves and handles.

Animation Suite > MetaHuman camera sits between Loops and Record animation:

1. For a USB webcam, open **Desktop webcam**, select the device (for example,
   Logitech BRIO), choose a video format and press **Start webcam**. Odyssey
   creates the MetaHuman Video source and selects its tracking subject. The
   default preference is 1080p at 30 fps. See the
   [desktop webcam guide](../../Unreal/OdysseySDK/Documentation/DesktopWebcam.md).
   For an iPhone, choose **Configure camera / Live Link**, add a **Live Link Face**
   source and connect its subject. An ARKit-only source is not compatible with
   this FDS capture path.
2. For an externally configured source, select its subject and enable **Use camera
   performance**. **Start webcam** does this automatically for its own source.
3. Choose the facial regions to contribute: eyes, eyelids, brows, nose, mouth,
   jaw, cheeks, ears, tongue and other face controls. Unchecked regions retain
   the incoming animation. Camera blend mixes selected regions over the final
   facial performance. **Head rotation** captures turning, nodding and tilting;
   **Head position** captures calibrated translation. Both are independently
   selectable and use Camera blend. Unselected components retain existing motion.
   Desktop webcam enables both tracking components; use **Capture neutral head
   position** before testing translation. For external sources, enable **Head
   Orientation** and **Head Translation** in Live Link and capture neutral there. Without
   neutral calibration Epic may output zero translation.
4. **Record expression loop**, stop, name it, and **Save camera expression loop**.
   The saved Animation Sequence contains selected facial curves and a native head
   bone track at their captured strengths. Head-only takes are supported. Select it under Loops or Play animation. Adjust loop
   timing and blending there; the capture does not invent a seamless loop boundary.
5. Use the existing **Record animation** group to record the combined result,
   including speech, expressions and head motion.

Region and subject selection are fixed while a camera take is recording. A lost
or stale stream, or loss of a head component included when recording began,
stops recording and retains the partial take. Disabling camera
performance removes its contribution; use **Stop webcam** to release a webcam
started here, or stop an external source in Live Link. The plugin never opens a
camera automatically. Selecting a webcam briefly opens video to discover formats;
it does not open a microphone or start tracking until **Start webcam** is pressed.

This uses Epic's [MetaHuman real-time Live Link pipeline](https://dev.epicgames.com/documentation/en-us/metahuman/realtime-animation)
for UE 5.6 or later. The MetaHuman Live Link plugin is enabled as an editor
dependency. A connected camera and working MetaHuman Video subject are required
for live capture.

The user confirmed live facial capture on an iPhone XR on December 21, 2026.
That report predates the head-movement update; it is not a hardware validation
of the new head path or a statement about every iPhone model. The head path is
validated separately with solved Live Link packets and native animation playback.

## Animation Suite shared controls and playback

The Unreal preview toolbar provides four distinct icon buttons: Character Design, Lighting & Camera Control, Animation Suite, and Expression Control. Click a button to open or focus that toolbox. Drag its native tab to float or dock it; closing a tab does not remove its toolbar button. LOD Manager is inside Lighting & Camera Control. Layouts persist with the editor layout, and character changes keep the open toolboxes in place. A fresh layout opens Animation Suite first.

The head-motion, speech-protection and playback-following checkboxes, clear actions and audition help appear at the bottom of Animation Suite, below all its groups. A short panel scrolls to these controls.

Play animation uses the selected recording as the base layer. Poses, expression loops and regional loops blend over it using their existing weights, blend mode and speech protection. Head motion weight crossfades a selected head loop over the recording. Follow speech playback time synchronizes the loops to the recording while it is playing, paused or scrubbed; turn it off for independent loop timing. Stop restores desktop speech without clearing the selected overlays.

New recordings retain the selected character's reference pose for native head/neck retargeting. Playback reads the animation's authored reference pose, preventing offsets caused by differences between a MetaHuman mesh and its shared skeleton.

## Standalone facial animation (1.4.7)

A script, recording or production project is no longer required to pose the face.
Adjust Facial Expression Control sliders to preview a pose immediately. Preview
adjustments alone do not create a saved edit. Use a row's key button, or enable
AutoKey and complete an adjustment, to start an unsaved manual animation. Save
with the normal JSON project commands; the shared transport also plays silent
animations. Open the modeless Animation Editor from the Animation ribbon section
to work with the resulting curves. Closing its window preserves the shared edit.
