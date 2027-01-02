# Release notes

## 0.4.1 - 2026-12-28

- Version review: 0.4.0 -> 0.4.1 (final-component increment under the user-directed numbering convention); numeric plugin Version 8 -> 9.
- Added the seven supplied viewport/docking PNGs to the plugin resources. Split, shaded and mesh viewport controls now use the new artwork through the existing alpha-weighted mip-filtering pipeline.
- Toolbox visibility uses Collapse/Expand artwork that follows its current state. Dock/Undock artwork is registered and stored for future matching controls; native Unreal tab docking behavior remains unchanged.
- Validation: UE 5.6 editor and runtime package builds succeeded; installed in Build/Unreal/FacePreviewHost. Installed descriptor reports 0.4.1 / Version 9 and all seven installed PNGs match the source originals. LipSync status displays UE Plugin 0.4.1. Unreal runtime/docking checks were stopped and skipped at the user request; no passing runtime result is claimed. Earlier attempts encountered a full-host startup timeout and a minimal-host missing AnimationData module (enabled for the subsequent attempt). Build evidence: Build/Diagnostics/viewport-icons-unreal-build.log; attempted runtime evidence: Build/Diagnostics/Unreal/ViewportIcons.
## 0.4.2 - 2026-12-28

- Version review: 0.4.1 -> 0.4.2, one final-component increment for the final branding update; numeric plugin Version 9 -> 10.
- Preserve the nine supplied final PNGs in Resources/Branding, with separate SDK, LipSync and DNA icons and multi-resolution Windows icon packages.
- Use the dedicated compact DNA icon for the OdysseyDNA tab and menu, and the DNA wordmark in its preview header. Update the SDK logo and all wordmark aspect ratios to match the new artwork.
- Build-verification and Unreal runtime checks are skipped at the user's request. Build/install outcome is recorded separately after compilation.

Final build/deployment record:
- LipSync 1.3.10 is running from Build/x86 and its main window is responding. About/status and assembly/File/Product metadata agree; status also reports SDK 1.2.1 and installed UE Plugin 0.4.2. Evidence: Build/Diagnostics/Version1310/result.log.
- UE 5.6 editor, development and shipping package builds succeeded and plugin 0.4.2 / numeric Version 10 was installed into Build/Unreal/FacePreviewHost. Authoritative build log: Build/Diagnostics/branding-042-unreal-build.log (BUILD SUCCESSFUL, exit 0). The package emitted a pre-existing non-fatal first-include diagnostic; that unrelated source was left unchanged. A redundant subsequent packaging attempt was stopped; its -final-build.log is not the successful build evidence. The completed distributable was restored from the successful installed package.
- All nine installed brand PNGs match the SDK/source copies. Full automated, physical-input, higher-DPI and Unreal runtime checks remain skipped at the user's request. The newly added regressions are present but were not run. User acceptance of scrollbar dragging and visual branding remains outstanding. git diff --check passed.

## 0.4.3 - 2026-12-29

- Version review: 0.4.2 -> 0.4.3, final-component increment for corrected SDK branding; numeric Version 10 -> 11.
- Replace the SDK wordmark with the corrected original (same 985x193 dimensions); include the new IDE wordmark in shared brand resources and bundle SDK 1.2.2. Native plugin code is unchanged, so existing compiled UE 5.6 modules can be reused with the updated resources/descriptor/managed SDK.
- Full Unreal compilation and runtime verification are skipped at the user's request. Deployment outcome is recorded in Documentation/RELEASE_NOTES.md.
## 0.4.4 - 2027-01-02

- Incremented the final component from 0.4.3 to 0.4.4 and the numeric plugin version from 11 to 12 for live head and neck return and clock synchronization.
- Enabled peers receive an evaluated three-joint motion sample, a rigid fallback and the source frame sequence. Expression-only readers keep the existing v1 shape without motion.
- Use a bounded session-local shared-memory channel when both applications support it. Retain JSON file transport for older peers and periodic snapshots for diagnostics. Publish once per available preview tick with one asynchronous file write in flight. Stop republishing stale desktop poses. The status file now counts shaded draws and busy feedback ticks.
- Sample the active pose layer's clock once for the graph, preserving independent loops while LipSync is paused. Corrected the pose browser's first include for UnrealBuildTool.
- Verified the 0.4.4 editor module in the UE 5.6 FacePreviewHost and confirmed a matching LipSync status. Shaded draws averaged 59.77 and 59.91 per second during two linked Vitiate speech-only runs. A 40% authored turn round-tripped at 40%. The idle chain moved with an independent clock and held the parked playhead when linked.

## 0.4.5 - 2027-01-02

- Incremented the final component from 0.4.4 to 0.4.5 and the numeric plugin version from 12 to 13 for the OdysseyDNA workspace redesign.
- Performance groups source, follow, speech protection, head and neck motion, layer strength and outgoing data. The layer ruler uses the expression clock. The adjacent readout follows LipSync or the selected take.
- Takes contains recording and playback. Graph is the single Blueprint manager with parameter overrides, curve monitoring and baking. Tools opens the existing specialist panels and capture inputs.
- The native docking layout is saved independently. Choose **Project & layout > Use previous layout** to reopen the previous arrangement. Reset affects the current layout only. Existing Animation Suite and Blueprint Graph Manager commands remain supported.
- Kept the original toolbox, capture, reset, transport and viewport artwork. Stats toggles the viewport overlay. Camera and Inspect jump to the relevant controls. Character Design retains its existing controls and layout.
- The original viewport statistics overlay is on by default. Verified both the active and idle stream indicators and the shaded and split layouts in the UE 5.6 preview host.
- Odyssey.DNA.DockableToolboxes passed. Linked Vitiate playback with Directions off confirmed plugin 0.4.5 in the LipSync status, 251 face controls and 21 motion values. An initial run failed the desktop strip cache identity check. The repeat passed at 59.80 desktop presents/s over 45 seconds and 59.99 shaded Unreal draws/s over 44.29 seconds. No changes to the desktop cache were made.

## 0.4.6 - 2027-01-02

- Incremented the final component from 0.4.5 to 0.4.6 and the numeric plugin version from 13 to 14 for the Lighting & Camera and Expression Control redesign.
- Lighting and Camera open together. Adjust values by slider or numeric entry. Native high-intensity lights use logarithmic sliders. All eight shots and lens choices are in Framing, with separate shaded and inspection angles, linking, speech close-ups, guides, bars and the 30 fps option. Mesh detail and bone weights remain under Inspection.
- Expression, blend, curve and tuning profiles use the same Apply and Save rows. Edit layer weights alongside exact values. Choose a region in LipSync tuning to work with one curve at a time. Each of the nine regions retains separate strength, response, shape and Bezier handles.
- Kept existing tab identifiers, automation group names, icon resources and viewport statistics. No changes to the speech evaluator, recording or Live Link capture pipeline.
- Crowded native tabs use compact captions, including Scene and Face, with the full names available on hover and in Project & layout.
- All ten targeted UE 5.6 automation tests passed, including lighting environments, scene settings, cameras, expression profiles, blends, tuning and native docking. The LipSync status matched the 0.4.6 plugin descriptor. Linked Vitiate playback with Directions off passed at 59.87 desktop presents/s and 59.94 Unreal returns/s over 45 seconds. The first run had a paused motion layer. A subsequent run hit the intermittent desktop keyframe backdrop assertion before the final pass. Desktop cache behavior was unchanged.

## 0.4.7 - 2027-01-02

- Version review. Odyssey SDK Unreal plugin 0.4.6 -> 0.4.7, final-component increment, numeric Version 14 -> 15. This release addresses the MetaHuman webcam shutdown crash and desktop and local video startup. LipSync and the managed SDK are unchanged.
- The webcam keeps Epic's video sampler. Odyssey retains the concrete subject and its settings until the solver exits, cancels processing before removing its own Live Link source and clears the preview on failure. The exported webcam subject declaration uses the UE 5.6 MetaHuman plugin's private header path. Check that include when upgrading Unreal.
- Desktop and local video use a bounded input node feeding the MetaHuman mono solver. A slot becomes available when the node consumes an image. This avoids a stall when Unreal asks for a second frame before delivering the first result. The desktop uses the newest available image. The every-frame mode waits for space and drains the selected range at its original timestamps. A slower GPU can take longer than the clip duration.
- Selecting a display or opening a file requests model assets asynchronously. Desktop capture avoids repeated display-name lookups. The Windows FFmpeg pipe reads larger chunks without sleeping between successful reads. Preview texture uploads are capped independently of solving.
- For a local regression check, launch a dedicated preview with `-OdysseyCaptureTest` and use `Unreal/TestLiveCapture.ps1` with its frame path and explicit input names. The test starts only the requested sources and does not record a take. The host logs first input, first result, first face and total processed and tracked frames where available.
- Play video audio defaults on for files with a soundtrack. The first audio stream plays through Unreal's preview mixer, trimmed to the selected scene. The mixer clock paces real-time tracking at up to 30 fps with a 960-pixel longest edge. Late images can be skipped. Toggle during playback to mute or unmute. Turn off before starting for a silent solve at the source frame rate. Silent files stay in every-frame mode. Stop and scene completion release the audio player and decoder.
- Editor close and the pre-exit fallback stop Odyssey's webcam or active format probe, drain its worker and process the pending Live Link removal before engine teardown.
- Verification on the Vitiate Speech Only copy with Directions off. All 10 targeted UE 5.6 automation tests passed. Desktop first face took 1.43 seconds on the first successful run and 0.80 seconds on the final warm run. The silent 51.85-second file tracked 3,111 of 3,111 images in about 95 seconds. The final build also tracked 60 of 60 in a one-second silent range. With audio on, the Unreal mixer consumed 10 seconds during a 10-second range and tracked 288 frames. The video timestamp averaged 52 ms behind the mixer clock. This compares internal timestamps and does not measure speaker latency. Tested mute, unmute, manual stop and natural completion.
- BRIO testing included five tracked restarts, two stops during startup and closing the final build while actively tracking at 1080p30. Windows registered device release 5.64 seconds before Unreal's exit log. A separate local reader reopened the BRIO successfully. The preview host is closed. No capture takes were saved.
- Linked playback confirmed plugin 0.4.7, LipSync 1.10.8 and SDK 1.4.3. A first pass hit the existing intermittent keyframe background check. The retry passed at 59.85 LipSync presents/s and 59.96 Unreal returns/s over 45 seconds with capture stopped. Evidence is under Build/Diagnostics/DNA047.

## 0.4.8 - 2027-01-02

- Version review. Odyssey SDK Unreal plugin 0.4.7 -> 0.4.8, final-component increment, numeric Version 15 -> 16. This combined release improves video timing, playback cadence and header legibility. LipSync and the managed SDK are unchanged.
- Real-time file capture decodes up to 200 ms ahead. The OdysseyDNA viewport evaluates facial controls, head translation and quaternion rotation between timestamped Live Link samples at the audio playhead. A monotonic playback clock smooths mixer block updates. The monitor follows the same playhead. Gaps over 125 ms are never interpolated.
- Real-time tracking uses up to 30 solves per second at a maximum 720-pixel long edge, down from 960. The viewport can show a different interpolated pose every tick. Turn off Play video audio before starting for the original every-frame solve. Other camera inputs retain their previous sampling paths. Combined speech and camera updates now share one rig evaluation per tick.
- The original OdysseyDNA wordmark is 44 pixels high at standard scale, up from 22. The SDK asset browser logo is also 44 pixels high. Both have a light background for contrast on dark headers.
- Vitiate Speech Only, Directions off, shaded LOD 0, GTX 1060 6 GB. The 51.85-second reference file tracked 1,556/1,556 solver inputs. During the 51.03-second measurement window the viewport drew 59.71 frames/s with 59.71 distinct facial poses/s. The 95th percentile tick interval was 18.43 ms. Mean absolute pose-to-mixer timestamp difference was 5.26 ms, peak 15.88 ms. These are internal timing measurements. Physical speaker and display latency were not measured.
- The 2 to 12 second range averaged 5.17 ms absolute offset from the mixer. The previous release averaged 52 ms behind the mixer in sampled status reports. Verified mute, unmute, manual stop, natural completion, and 60 of 60 frames in a silent one-second range. All 11 targeted Unreal automation tests passed, including the new audio clock and interpolation checks.
- Verified 0.4.8 in the package, installed preview host and linked playback status. The separate 45-second Directions-off playback check measured 59.87 LipSync presents/s and 59.96 Unreal returns/s. Evidence and the workspace screenshot are under Build/Diagnostics/DNA048.
