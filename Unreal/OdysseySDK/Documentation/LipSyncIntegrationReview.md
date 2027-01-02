# OdysseyDNA and OdysseyLipSync integration review

**Scope** · Odyssey SDK for Unreal 0.4.3 (descriptor 11) on UE 5.6, OdysseyLipSync 1.10.7. This is a design review. The recommendations below have no effect on saved projects or the live connection.

**First priority** — Make the head follow the same performance as the face in LipSync. The Unreal recorder already has the three bone transforms. The live return drops them. A separate clock issue can also prevent an independently playing head loop from moving in the first place.

## What works today

| Path | Implementation | What the developer gets |
| --- | --- | --- |
| Launch and attach | LipSync Settings → Unreal Engine, then OdysseyDNA. The controller can start or reuse the configured editor. The preview acknowledges readiness. | Live preview without first exporting a clip. Unreal also exposes Window → OdysseyDNA. |
| Desktop → editor | A bounded latest-frame JSON file carries session, sequence, playhead, character, subtitle state, curves, separated speech and direction layers, and optional cues and transitions. | Facial controls and up to 12 opposing head controls for yaw, pitch, roll and XYZ movement. Paused scrubbing and direct manipulation work independently of file export. |
| Unreal performance | Speech tuning, expressions, regional loops, poses, head motion, camera tracking and an optional Animation Blueprint feed the preview. The driver supports native RigLogic and mapped joints. | Shaded and inspection views, camera and lighting presets, character appearance, recording, expression profiles and optional .odna projects. |
| Editor → desktop | Version 1 returns blended expression controls before deformation, mesh identity, pose name, timing, subtitle state and plugin version. | LipSync displays facial controls, a five-second trace and a separate editable take. It can save the take as JSON. Returning the actual deformed mesh is outside this contract. |
| Recording in Unreal | The performance recorder samples expression values and evaluated head and neck transforms. The camera recorder separately captures its selected input. | Native animation sequences. Performance recording defaults to a 60 fps output grid. Graph baking of compatible saved recordings is fixed at 30 fps. Live graph sources require recording. |
| File interchange | LipSync bakes the selected recording to curves.csv, unreal-audio.wav and animation.json. Tools → Import facial animation CSV reads the table and can import audio. | The importer can bake authored head controls to the head bone. That single track cannot reconstruct an independent three-bone neck performance. |
| Game integration | Runtime animation nodes, uncooked Blueprint authoring nodes and editor tools are separate. Tools → Odyssey SDK hosts game assets and the advanced terminal. | For a game, supply graph inputs, route output into the character's RigLogic and body pose, or use baked sequences. The editor connection alone does not wire a packaged character. |

## Evidence from Vitiate

In the running **Vitiate – Speech Only** connection, both version 1 streams matched the same session. A 10.004 s observation at desktop time 0 showed 78 outbound controls including four head direction channels. All 251 returned channels were facial expressions. The channel count includes neutral values and says nothing about the amount of movement.

| Observation | Meaning |
| --- | --- |
| Outbound sequence advanced 580 times. Return advanced 238 times. | About 58 and 24 sequence increments per second. The observer saw 580 and 233 distinct packets. Replacement gaps resolved on retry. These are transport observations, not rendering benchmarks or evidence of dropped animation frames. |
| Shaded status ended near 60 fps. Feedback publication is limited to 30 Hz and skips a busy writer. | A smooth viewport and a lower-rate return can coexist. A file resampled at 60 fps does not imply 60 distinct poses per second. |
| Head motion was enabled at full weight with three idle tracks. The pose time changed on all 11 status observations. The head rotation string never changed. | The graph was enabled, Link LipSync Time was off, and the desktop playhead was stationary. The once-per-second readout cannot establish what happened between observations. Verify the graph clock before attributing everything to transport. |
| Preview ready, mapped speech active, native rig flag false. | Show the actual driver in the UI. Differences between mapped joints and native DNA can remain even when the controls agree. |

This was a passive sample and a built-in viewport capture. No seeking, playback, recording, project edits, camera access, baking or packaged-game test was performed. The recommendations need the moving tests below.

## Findings in priority order

### 1. Preserve authored motion and return evaluated motion

The [Unreal preview](../Source/OdysseySDKEditor/Private/OdysseyFacePreview.cpp) composes controls and head separately in **ApplyPose**. Around lines 1579–1595 its recorder reads local bone poses, while the adjacent [feedback writer](../Source/OdysseySDKEditor/Private/OdysseyFaceFeedback.h) serializes only CTRL_expressions_ entries. The once-per-second HeadRotation status is a formatted transform with no neck chain. It is unsuitable for animation.

[LipSync's parser](../../../OdysseyLipSync/Unreal/FaceFeedback.cpp) also accepts only expressions. [Both desktop rendering paths](../../../OdysseyLipSync/Controls/FacialPreviewControl.cpp) select a fresh return in place of the local control dictionary. [The head reader](../../../OdysseyLipSync/Rendering/SchematicViewport.h) expects ODYSSEY_head_ channels. A live face-only return can therefore mask authored motion on the desktop even while Unreal receives it. The original keys remain intact. Turning off **Unreal return** in the Animation Editor restores local evaluation and leaves outgoing streaming independent.

**Ship in two compatible steps**

1. Compose a read-only preview snapshot in LipSync. Keep local head channels for a face-only peer, including when the returned facial value is zero. Use it for both the native and schematic viewport. Keep export and outgoing preview on authored data. Expose the active face and head sources separately.
2. Add an optional motion object alongside Curves. Advertise support before sending it. Use the [existing relative transform conventions](../Source/OdysseySDKEditor/Private/OdysseyHeadMotion.h) for neck_01, neck_02 and head, captured once after evaluation on the same sample as the face. Specify quaternion order, local reference basis, bone-length units, rotation and translation validity, reference identity and source sequence. Never encode signed motion as a clamped facial value. Validate finite data, lengths, bounds and payload size in bytes. Keep a valid expression-only packet for older readers.

Use returned transforms once. With differing skeletons, retarget the chain against each reference pose. Preserve the exact chain for native playback and take storage. A schematic approximation may compose the chain into a single rigid head delta. Label that approximation. Distinguish missing motion from an explicitly neutral result. If the chain is unusable, fall back to the local head as a unit. Clear stale data on disconnect, mesh change, seek or stream change. Never echo the return into the outbound animation.

### 2. Resolve which clock and source own the performance

[The pose library](../Source/OdysseySDKEditor/Private/OdysseyFacePoseLibrary.cpp) uses wall time when unlinked. In the enabled graph branch of ApplyPose, an active desktop stream selects desktop Position for Inputs.Seconds and seeks a copy of the layers to that time. [The bridge](../../../OdysseyLipSync/Unreal/FacePreviewBridge.cpp) sets Active even while paused. A playing loop can consequently advance in the transport while its graph input keeps sampling the same time. This is a code-supported explanation to test, not a confirmed diagnosis of the observed pose.

Keep graph time deterministic for timeline seeks and offline baking. Sample independent loops from their evaluated local time once per preview tick. Make **Follow LipSync** explicit. Show which clock controls the transport. [Current resume logic](../Source/OdysseySDKEditor/Private/OdysseyFaceFrame.cpp) can switch away from a saved take when desktop time changes or live edits arrive. Offer **Pin take** for comparisons, with a visible **Return to live** action.

### 3. Make a capture usable on the original line

[Unreal return](../../../OdysseyLipSync/Controls/UnrealFeedbackControl.cpp) is enabled by default. It has a separate DocumentSession, graph and JSON save. There is no direct audition-on-character or apply-to-selected-line action in that panel. FeedbackCapture records elapsed engine time with 30 fps metadata and clamps values to 0–1. Scrubbing, pausing and playing at half speed do not map cleanly to the source line.

Offer **Free capture** for independent performance and **Follow recording** for dialogue. Include source clip and revision, source sequence, playback time, and an explicit discontinuity marker. For dialogue, split a pass on backward seek or a new loop, avoid duplicate samples while paused and align using the source playhead. Preserve the original take. Let the user compare **Authored / Returned / Take** on the character, then **Apply as layer** with face and head independently selectable, an undo step, and protection for locked and manual keys. Keep raw transforms when saving. Make conversion to the 12 editable head channels an explicit, lossy option.

### 4. Make feedback measurable and avoid excess work

* Distinguish a fresh Unreal packet from a newly evaluated LipSync sample. A held desktop pose can keep returning after the desktop stream stalls. Show per-direction age and sequence, active source, rig driver and measured rate. Avoid leaving the last “Live” label on a stale stream.
* Cache canonical face bindings across parses. Skip unchanged feedback and status files before decoding. Keep replacement retries bounded and off the UI thread. Count skipped writes, bad packets, stale inputs and unrecognized channels. Profile before replacing the file transport.
* A 60 Hz setting by itself cannot produce a complete take. For guaranteed timeline sampling, evaluate offline on a selected 30 or 60 fps grid when all sources support it. Flag live-only graphs before the user starts baking. For live return, measure actual cadence and interpolation separately.
* At 251 curves and 30 samples/s, two million keys last around 266 s before additional motion costs. Show remaining capacity alongside the five-minute cap. Keep partial takes on disconnect.
* [The playback policy](../Source/OdysseySDKEditor/Private/OdysseyFacePlaybackPolicy.cpp) changes editor-wide frame limits and background throttling until the last preview closes. Offer a visible performance option and restore prior settings when appropriate. Profile the repeated blending and camera ApplyPose calls in the preview tick under capture load.

## A simpler workspace

Keep the existing Slate tab manager, saved layouts, floating tools and reset action. Add a **Performance** layout preset without overwriting personal layouts. The captured workspace truncates three tool names in a narrow stack. The same BlueprintGraphControls() widget builder appears in Animation Suite and Blueprint Graph Manager. Start by removing that duplication.

| Where | Everyday controls | Available on demand |
| --- | --- | --- |
| Header | Character, active source, connection, face and head routing, active clock | .odna open/save, graph jump, layout presets, full diagnostics |
| Performance | Source, head motion, follow clock, protect speech, active layers | Regional blends, expression profiles, transition curves, tuning, camera calibration |
| Takes | Record performance, review, compare, save sequence, bake eligibility | Raw camera capture, file/display inputs, sample grid, destination and limits |
| Viewport | Front, three-quarter, profile, shaded, inspection and split | Lighting, lens, composition, LODs, bone maps, process and GPU details |
| Graph Manager | One graph selector, enable, create/open and parameter overrides | Source inspector, masks, graph debugging and bake diagnostics |
| Desktop Unreal return | Face source, head source, stream health, audition and take actions | Channel table, signed transform tracks, recording clock, packet diagnostics |

Use short tooltips such as “Keep the mouth driven by speech”, “Follow the audio when you scrub” and “Record the final face and head”. Name the save target explicitly. An .odna setup, a saved expression, an Unreal sequence and a LipSync take have different effects.

## Acceptance gates

1. Use a copy of Vitiate with Directions off. Compare return off, a legacy face-only peer and a motion-capable peer. Use independent yaw, pitch, roll, signed translation and neck-only samples. Verify neutral resets, missing bones, no double motion and unchanged outbound keys.
2. With LipSync parked, play an idle loop with graph on/off and follow on/off. Log actual bone deltas next to the transport. Repeat with speech, a saved take and camera rotation-only and translation-only input. Check jaw motion stays independent.
3. Record, scrub backwards, change speed, pause, loop, reconnect and swap mesh. Verify capture boundaries, fallback and partial takes. Reopen a saved take, audition against the line, apply head only, undo, then compare original keys.
4. Measure moving 30 and 60 fps runs separately. Record outbound, evaluated, returned and displayed samples, source-to-display latency percentiles, frame gaps, thread cost and audio drift. Include background focus and dual viewports. Compare a saved sequence against the same evaluation at matching timestamps.
5. Verify compact widths, keyboard navigation, floating and redocking, saved layouts, disabled-action explanations and project reopening. Smoke-test a packaged character with its own graph inputs before describing it as runtime-ready.

## Version review

Documentation and an offline UI concept only. No shipped behavior changed. Keep Unreal 0.4.3 (11), LipSync 1.10.7 and SDK 1.4.3 unchanged.
