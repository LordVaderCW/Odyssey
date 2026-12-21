# AutoKey and camera performance

## LipSync

AutoKey sits immediately after Cancel in the playback controls. Green means off;
red means armed. Enable the desired facial controls, turn on AutoKey, move the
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

1. Choose **Configure camera / Live Link**. In Epic's Live Link panel add a
   **MetaHuman Video** source and subject for your camera, then configure its
   tracking and neutral calibration. An ARKit-only source is not compatible with
   this FDS capture path.
2. Select that subject in the camera group and enable **Use camera performance**.
3. Choose the facial regions to contribute: eyes, eyelids, brows, nose, mouth,
   jaw, cheeks, ears, tongue and other face controls. Unchecked regions retain
   the incoming animation. Camera blend mixes selected regions over the final
   facial performance. Head and neck remain controlled by the existing animation.
4. **Record expression loop**, stop, name it, and **Save camera expression loop**.
   The saved Animation Sequence contains only the selected camera channels at
   their captured strengths. Select it under Loops or Play animation. Adjust loop
   timing and blending there; the capture does not invent a seamless loop boundary.
5. Use the existing **Record animation** group to record the combined result,
   including speech, expressions and head motion.

Region and subject selection are fixed while a camera take is recording. A lost
or stale stream stops recording and retains the partial take. Disabling camera
performance removes its contribution; stop or remove the actual device source
in Live Link when finished. The plugin never opens a camera automatically.

This uses Epic's [MetaHuman real-time Live Link pipeline](https://dev.epicgames.com/documentation/en-us/metahuman/realtime-animation)
for UE 5.6 or later. The MetaHuman Live Link plugin is enabled as an editor
dependency. A connected camera and working MetaHuman Video subject are required
for live capture.
