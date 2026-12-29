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
## 2026-12-29 — LipSync 1.4.1: clean divider dragging

- Version review: LipSync 1.4.0 -> 1.4.1, one final-component increment for the splitter drag rendering fix. SDK 1.2.2, OdysseyIDE 1.0.2 and Unreal plugin 0.4.3 are unchanged because their shipped implementation/resources did not change.
- The native SplitContainer mouse-drag loop drew a reversible stippled screen rectangle over the supplied artwork. Replace that loop with captured live panel resizing and paint the themed divider at its actual position, without the duplicate native drag/focus overlay.
- Retain the 16px visual/hit rectangle, orientation and right-to-left behavior, splitter increments, minimum panel sizes, cancellable SplitterMoving events, release-to-commit, Escape rollback and capture-loss rollback. Keyboard behavior outside an active mouse drag remains native.
- Added a focused Splitters option to the canonical Tests/Run-Tests.ps1 runner. It uses offscreen native mouse messages and does not move the desktop pointer. Full regression, physical desktop input and higher-DPI checks remain skipped as previously requested.
- Implementation reference: https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.splitcontainer.onmousemove .
Validation/deployment: canonical x86 Release build succeeded. The focused runner passed 48 live-splitter assertions (Build/Diagnostics/Splitter141/splitter-drag-tests.log; build/runner log: Build/Diagnostics/splitter-141-build-test.log). File/Product/assembly metadata and About/status labels agree on LipSync 1.4.1; version evidence: Build/Diagnostics/Splitter141/Version/result.log. Full regression and physical visual acceptance remain deferred. The normal LipSync app was relaunched from Build/x86 after these checks.


## 2026-12-29 — LipSync 1.4.2: buffered splitter resizing

- Version review: LipSync 1.4.1 -> 1.4.2, one final-component increment for this combined resize responsiveness and flicker fix. SDK 1.2.2, OdysseyIDE 1.0.2 and Unreal plugin 0.4.3 are unchanged; no shipped changes were made to those products.
- Coalesce pointer samples and consume the latest position at the paint boundary, with a timer fallback for occluded windows. Divider/panel bounds remain current, including 16px hit geometry, minima, increments and RTL behavior. Mouse release flushes the final position; Escape, capture loss, veto and disposal clear queued work.
- During a drag, an owned, nonactivating, double-buffered window displays captured pane contents at the moving bounds. Real descendant layout is held until release/cancellation. Contents can appear scaled and animation is frozen in this preview; the real controls reflow and repaint before it disappears. This deliberately removes expensive native layout from every pointer frame. The preview does not enter the taskbar or take keyboard focus.
- Remove duplicate preview paints and suppress Windows' intermediate child-window pixel copying/redraws. Buffer native dock bodies while excluding the D3D character viewport. Clip/cache only the rounded header region; avoid resizing an entire dock region and invalidating headers unnecessarily. Batch facial-section layout, reuse cached artwork, avoid transient GPU readbacks and full-size navigation-frame caches, and stop unchanged scrollbar synchronization from feeding a repaint loop.
- References supplied by the user: https://discourse.glfw.org/t/smooth-resizing-on-windows/2867/6 and https://github.com/glfw/glfw/pull/1426 . The useful principles are servicing rendering during interaction and keeping each frame short. The GLFW fiber workaround is not used in this managed WinForms application.

Validation:
- Canonical x86 Release build succeeded. Tests/Run-Tests.ps1 -Suite Splitters passed 345 splitter, scrollbar and artwork assertions, including preview rendering, focus, held/released child layout, cancellation and cleanup. Evidence: Build/Diagnostics/Splitter142/Tests/splitter-drag-tests.log; build log: Build/Diagnostics/splitter-142-build-test.log. No full-suite or x64 validation is claimed.
- Visible 1500x900 default-workspace probe: 720 synthetic pointer moves per splitter, 90 target frame slots, with the latest sample coalesced into 80 changed positions. Median input-plus-paint times were root 12.47 ms, right 12.28 ms, center 16.94 ms; p95 was 14.58 / 15.13 / 19.70 ms. The earlier full-native-layout run measured medians 43.56 / 78.85 / 109.84 ms. Final evidence: Build/Diagnostics/Splitter142/resize-preview-settled.log; probe source: Build/Diagnostics/Splitter142/ResizeProbe.cs. This is UI work duration, not a presentation/vsync guarantee. One root-frame outlier was 122.48 ms. Snapshot capture and release reflow are outside the per-frame samples.
- File/Product/assembly metadata and actual About/status labels agree on 1.4.2 (Windows metadata 1.4.2.0). Evidence: Build/Diagnostics/Splitter142/Version/result.log, exit 0.

Remaining verification: loaded-project/animated D3D snapshot capture, sustained physical mouse drags, higher DPI/multiple monitors, and strict 60fps presentation/cold-capture latency. The center splitter's p95 still exceeds a 16.67ms budget; do not describe every frame as guaranteed 60fps. The user observed the buffered version and reported that it was a lot better. Earlier branding/docking/preview verification follow-ups remain as recorded above.

Deployment: the normal interactive application was relaunched from Build/x86 after the successful focused checks and version verification; running file/product version is 1.4.2.0.

## 2026-12-29 - LipSync 1.4.3: standard dividers and live control buffering

- Version review: LipSync 1.4.2 -> 1.4.3, one final-component increment for this combined resize correction. Windows and managed metadata use 1.4.3.0. SDK 1.2.2, OdysseyIDE 1.0.2 and Unreal plugin 0.4.3 are unchanged because this update does not change their shipped behavior.
- At the user's request, remove the custom bitmap grip renderer and hover/drag skins from SplitContainer and Splitter. Inherit standard WinForms painting instead. Retain the configured divider width (16px default), theme background, native hit rectangle, cursor and keyboard behavior. Keep the coalesced live-drag implementation so the old reversible mouse-drag overlay does not return.
- Replace the scaled whole-pane snapshot with live child controls. Enable managed double buffering for the gesture and restore each control's original preference afterward; leave the D3D viewport's own buffering alone. Batch child layout and suppress intermediate native pixel copies/erases, then invalidate changed windows after geometry settles. Layout now runs outside WM_PAINT. Release, Escape, capture loss and disposal clear queued work and restore buffering.
- Removing DrawToBitmap from splitter dragging also removes the WM_PRINT path that exposed clipped native scrollbars. Text, icons and fixed control sizes are no longer stretched. Facial section widths follow the actual content viewport's ClientSizeChanged event. Decorative artwork reuses size buckets and bilinear filtering during the gesture, returning to exact-size settled rendering afterward; this does not scale live control text.
- Preserve the earlier header-region cache, scrollbar repaint-loop fix, input coalescing, panel minima/increments, RTL handling and cancellation semantics.

Validation:
- Canonical x86 Release build succeeded. Tests/Run-Tests.ps1 -Suite Splitters passed 358 splitter, scrollbar and artwork assertions. Coverage includes live child bounds, unchanged text/control metrics, restored buffering, coalescing/final pointer position, cancellation, native scroll clipping and absence of WM_PRINT during dragging. Evidence: Build/Diagnostics/Splitter143/Tests/splitter-drag-tests.log; Build/Diagnostics/splitter-143-build-test.log.
- File/Product/assembly metadata and About/status agree on 1.4.3; SDK and IDE displays retain their existing versions. Evidence: Build/Diagnostics/Splitter143/Version/result.log.
- Source review confirms the divider artwork renderer and both custom divider paint overrides have been removed. The existing artwork gallery no longer requests removed grip skins. Full regression, x64 and physical desktop checks were not run.

Outstanding performance work:
- Standard divider painting is complete, but smooth 60fps live control resizing is NOT established. Before the final grip removal, live-layout profiling still exceeded the 16.67ms budget: the valid center sample in resize-live-artwork-reuse.log measured about 100ms median input-plus-paint. Root/right samples in that run lost capture and must not be used as timing evidence. These numbers are not a benchmark of the final standard-grip build.
- A diagnostic that temporarily disabled dock-wide WS_EX_COMPOSITED still measured approximately 45 / 79 / 88ms root/right/center medians (resize-live-control-buffers.log). That experiment was not applied to production. Layout and descendant repaint costs remain the next profiling targets; removing grip textures alone is not evidence that those costs are solved.
- Remaining checks: physical dragging/visual acceptance of the standard dividers, loaded-project/animated preview resizing, higher DPI/multiple monitors, and final presentation/frame timing. Earlier unrelated verification follow-ups remain recorded above.

Deployment: the normal interactive LipSync application was relaunched from Build/x86 after the successful focused checks and version-display verification. The running executable reports 1.4.3.0.

## 2026-12-29 - LipSync 1.4.5: restore 1.3.10 resizing

- Version review: source 1.4.4 -> 1.4.5, one final-component increment; metadata 1.4.5.0. Other product versions are unchanged.
- Restore 1.3.10 native divider dragging and its rendering/layout paths, removing the later live-resize experiments. Panel contents settle when the native drag is released.
- Keep newer panel commands, detached playback shortcuts, preview antialiasing, branding and divider-width preferences. This restores resizing only, rather than rolling the whole application back.
- Pre-rollback sources are preserved in Build/Backups/ResizeRollback-20261229-035500. Build and verification results are recorded in the LipSync development log.

Validation: canonical x86 Release build succeeded; 336 focused layout/scrollbar/artwork assertions passed. About/status and binary metadata agree on 1.4.5; the interactive application was relaunched. Physical dragging and higher-DPI visual acceptance remain unverified.
