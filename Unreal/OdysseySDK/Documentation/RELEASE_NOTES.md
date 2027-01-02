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
