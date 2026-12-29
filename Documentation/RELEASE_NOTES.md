# Release notes

## 2026-12-28 — Final branding and LipSync panel corrections

Version review: one final-component increment per affected product under the user's release convention.

| Product | Previous | Updated | Reason |
| --- | --- | --- | --- |
| LipSync | 1.3.9 | 1.3.10 | Panel thumb dragging, settings work reduction and product branding |
| SDK | 1.2.0 | 1.2.1 | New embedded artwork and product-specific icon API |
| Desktop SDK host | 1.0.0 | 1.0.1 | Updated executable icon and embedded brand images |
| Unreal plugin / DNA | 0.4.1 (9) | 0.4.2 (10) | DNA tab/menu icon and wordmark; updated SDK branding |

Windows/managed metadata uses the corresponding fourth component `.0`. The developer terminal's own version is unchanged; it consumes the updated SDK without a separate implementation or embedded branding change.

- Preserve all nine supplied final PNGs byte-for-byte in the SDK and Unreal resources. Include the dedicated 64px icons and retain alpha. `Tools/Branding/Sync-Branding.ps1` packages three separate multi-resolution Windows icons, using the dedicated compact artwork for small frames.
- Keep the existing SDK branding API compatible and add access to LipSync/DNA icons, compact PNGs and the DNA wordmark. LipSync uses its own icon for the executable, main window, Settings and About. The Desktop SDK host retains the main SDK identity. DNA uses its own Unreal tab/menu icon and header wordmark, at the new artwork's aspect ratio.
- Route custom scrollbar positions directly into managed scrollable panels, preserving the other axis and full integer ranges. Windows' native thumb tracking position cannot be assigned through `SetScrollInfo`, which caused custom thumb drags to leave Facial Expression and Settings content stationary.
- Avoid eager native handle creation for hidden scroll-host content, use simple palette-row measurement instead of nested automatic flow measurement, establish the intended font before populating settings tables, and avoid broadcasting unchanged geometry or restoring an unchanged palette across every open window on close.
- Add regression coverage for panel thumb tracking, values beyond 65,535, axis preservation, release position and actual Settings content movement. The user requested skipping build-verification runs; no new full regression, live desktop or Unreal runtime pass is claimed for this release. Build/deployment outcomes are recorded in the product logs after compilation.

Windows build outcome: the x86 Release solution compiled successfully. File/Product metadata reports SDK 1.2.1.0, Desktop SDK host 1.0.1.0 and LipSync 1.3.10.0. A limited Settings diagnostic measured construction at 468 ms after batching rows (previously 8,458 ms), first display at 1,394 ms and unchanged close at 71 ms; Theme/Control Customisations thumb positions matched actual content positions. Full regression and desktop-input suites were not run. See the LipSync development log for evidence and limitations.

Final build/deployment record:
- LipSync 1.3.10 is running from Build/x86 and its main window is responding. About/status and assembly/File/Product metadata agree; status also reports SDK 1.2.1 and installed UE Plugin 0.4.2. Evidence: Build/Diagnostics/Version1310/result.log.
- UE 5.6 editor, development and shipping package builds succeeded and plugin 0.4.2 / numeric Version 10 was installed into Build/Unreal/FacePreviewHost. Authoritative build log: Build/Diagnostics/branding-042-unreal-build.log (BUILD SUCCESSFUL, exit 0). The package emitted a pre-existing non-fatal first-include diagnostic; that unrelated source was left unchanged. A redundant subsequent packaging attempt was stopped; its -final-build.log is not the successful build evidence. The completed distributable was restored from the successful installed package.
- All nine installed brand PNGs match the SDK/source copies. Full automated, physical-input, higher-DPI and Unreal runtime checks remain skipped at the user's request. The newly added regressions are present but were not run. User acceptance of scrollbar dragging and visual branding remains outstanding. git diff --check passed.
