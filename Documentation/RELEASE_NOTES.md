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

## 2026-12-29 — dock UI, detached playback and OdysseyIDE

Version review (one combined update per affected product, under the requested final-component numbering rule):

| Product | Previous | New | Reason |
| --- | --- | --- | --- |
| LipSync | 1.3.10 | 1.4.0 | Rollover after .10; dock titlebar/menu, 16px splitters, preview antialiasing and detached shortcuts |
| SDK | 1.2.1 | 1.2.2 | Corrected SDK wordmark and new IDE branding resource/API |
| OdysseyIDE | 1.0.1 | 1.0.2 | Complete project/assembly/namespace/form/script/product rename and new IDE wordmark |
| Unreal plugin / DNA | 0.4.2 (10) | 0.4.3 (11) | Updated SDK branding resources and bundled SDK |

- Attached panels expose Detach; detached panels expose Attach. Maximize/Restore and Hide are titlebar buttons; Hide is absent from detached panels. Maximize button visibility is available in Control Customisations.
- Double-click a detached titlebar to maximize or restore its actual current window state. The titlebar button also follows native maximize/restore state.
- Floating editors route Space to the same transport handler as the main window, preserving held-key suppression and editable text/numeric/combo/grid behavior.
- Splitters default to 16 logical pixels. Version-1 preferences with the previous 5px default migrate to 16; other saved widths remain customizable. Painting, hover and dragging share the native splitter rectangle.
- The hardware preview renders into matching multisample color/depth buffers (4x, with supported 2x/single-sample fallback) and resolves before presenting. Geometry/LOD is unchanged. This addresses wireframe edge aliasing without dropping detail. Rendering reference: https://learn.microsoft.com/en-us/windows/win32/direct3ddxgi/for-best-performance--use-dxgi-flip-model .
- Corrected SDK and supplied IDE PNGs retain their exact bytes and transparent alpha. The IDE start page and About header use the IDE wordmark. Source identifiers, solution/project filenames, assembly name, resource namespaces, scripts and documentation now use OdysseyIDE. Existing local preferences were copied into the IDE profile without overwriting an existing profile or removing the previous profile.
- Added coverage for dock-menu visibility, titlebar actions, double-click restore bounds, divider geometry and detached transport/text entry. Full regression, desktop pointer, higher-DPI and visual wireframe checks are intentionally not run at the user's request. Added tests are not claimed passing.

Remaining verification: compare rotating small/full-size wireframes on hardware, exercise detached titlebar/Space interactions, inspect IDE branding and saved preferences, and run the canonical LipSync regression runner when requested. Compile/deployment outcome is recorded below after completion.
Completion record (2026-12-29):
- Canonical x86 Release solution build succeeded; final log: Build/Diagnostics/ui-140-ide-final-build.log. An initial compile caught one stale maximize-state reset; it was removed before the successful final build.
- LipSync 1.4.0.0, SDK 1.2.2.0 and OdysseyIDE 1.0.2.0 File/Product/assembly metadata agree. The limited offscreen version probe confirmed LipSync About/status, IDE About and SDK About labels use the intended three-part versions. Status reports installed UE Plugin 0.4.3. Evidence: Build/Diagnostics/Version140/result.log (exit 0).
- Updated the existing Unreal distributable and FacePreviewHost installation to descriptor 0.4.3 / Version 11, corrected SDK wordmark, shared IDE wordmark and SDK 1.2.2. Reused unchanged compiled UE 5.6 modules; no Unreal compile or runtime verification is claimed.
- Both new supplied PNGs match SDK, Unreal source, packaged and installed copies byte-for-byte. Source search found no remaining old product-name references. Removed the obsolete generated executable/config from Build/x86 after the renamed IDE compiled; preserved existing user preferences and authored content.
- Full regression, physical input, higher-DPI, preview motion-quality and Unreal runtime checks remain deferred as requested. These are verification follow-ups, not claimed completed checks.