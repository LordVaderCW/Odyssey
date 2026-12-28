# Release notes

## 0.4.1 - 2026-12-28

- Version review: 0.4.0 -> 0.4.1 (final-component increment under the user-directed numbering convention); numeric plugin Version 8 -> 9.
- Added the seven supplied viewport/docking PNGs to the plugin resources. Split, shaded and mesh viewport controls now use the new artwork through the existing alpha-weighted mip-filtering pipeline.
- Toolbox visibility uses Collapse/Expand artwork that follows its current state. Dock/Undock artwork is registered and stored for future matching controls; native Unreal tab docking behavior remains unchanged.
- Validation: UE 5.6 editor and runtime package builds succeeded; installed in Build/Unreal/FacePreviewHost. Installed descriptor reports 0.4.1 / Version 9 and all seven installed PNGs match the source originals. LipSync status displays UE Plugin 0.4.1. Unreal runtime/docking checks were stopped and skipped at the user request; no passing runtime result is claimed. Earlier attempts encountered a full-host startup timeout and a minimal-host missing AnimationData module (enabled for the subsequent attempt). Build evidence: Build/Diagnostics/viewport-icons-unreal-build.log; attempted runtime evidence: Build/Diagnostics/Unreal/ViewportIcons.