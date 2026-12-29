# UI handoff — LipSync 1.3.9

Historical snapshot. Subsequent user reports identified broken panel thumb dragging and slow Settings opening. The 1.3.10 development-log entry and repository `Documentation/RELEASE_NOTES.md` record their correction, final branding, affected versions and the deliberately limited verification for the newer update.

Recorded 2026-12-28 at the user's request to stop implementation and document remaining work.

## Current state

- The canonical x86 Release application is built at `Build/x86/OdysseyLipSync.exe`. It was reopened after verification and its main window is responding.
- LipSync source, assembly, File/Product metadata and About/status agree on 1.3.9 (four-part metadata 1.3.9.0). SDK remains 1.2.0; Unreal plugin remains 0.4.1.
- Implemented configurable control geometry, compact settings inputs, editable named palettes with `.odml` persistence/import/export, nonselectable settings headings, one RigLogic Bindings entry, and borderless detachable docking with translucent dragging and highlighted targets.
- Title icons default to 22px and remain configurable. Custom scrollbar/input behavior and existing GPU preview work are retained. Supplied PNG artwork was not modified.
- The working tree contains uncommitted application changes and new source/test files, including work from earlier UI updates. No commit, push or packaged release was requested or performed. Preserve this work when continuing.

## What remains

No confirmed functional failure remains in the completed checks. The following are acceptance tasks, coverage limits or investigation notes, rather than unfinished fixes claimed to be complete.

1. **User acceptance in the normal project.** Review the final appearance and interaction in Light, Dark and a saved custom theme. In particular, confirm title/control geometry, theme save/reopen and Cancel rollback, tab hit areas, repeated scrollbar use, panel detachment/grouping/redocking, and realtime curve/camera interaction. Automated and physical checks cover these paths, but the user's visual approval is still outstanding.
2. **Additional environment coverage, if required.** The final build and integration pass were x86 Release on this host at 96 DPI. Higher-DPI/mixed-monitor docking was not repeated in the final follow-up. No x64 Release validation or live Unreal Editor/plugin validation is claimed for this update.
3. **Transient dope-sheet verification failure.** One marquee-selection attempt failed; its cause remains unproven. Six isolated repetitions and the complete integration run subsequently passed with unchanged gesture logic and strict selection counts. If it recurs, use the added mode/modifier/capture/coordinate diagnostics in `MainForm::VerifyLayout` before making a production change. Do not treat the earlier failure as a currently reproduced defect.
4. **Settings regression duration.** The settings/control-customisation test workload took about 36 seconds in isolation and about 149 seconds late in the full suite. No ownership leak or production responsiveness defect was established. Investigate only with a reproducible symptom or profiling evidence; this is not evidence that opening the settings page takes those durations.
5. **Release housekeeping, when requested.** Review and commit the combined working tree and perform any desired packaging/distribution. The verified application currently runs directly from the canonical build output.

## Verification already complete

Coverage was completed across complementary phases, not a single uninterrupted `All` run:

| Check | Result | Evidence under `Build/Diagnostics` |
| --- | --- | --- |
| Automated application regressions | 21,396 assertions passed | `appearance-139-automated-final.log` |
| Physical custom-control input | 642 assertions passed | `custom-input-139-final.log` |
| Physical docking interaction | 31 assertions passed | `docking-139-verified.log` |
| Native geometry/RigLogic and hardware GPU presentation/deformation | Passed | `appearance-139-automated-final.log` |
| Interoperability, complete layout/editing and C# 4/.NET 4.0 compatibility | Passed; exit 0, 60.6 seconds including build | `appearance-139-integration-final.log` |
| Assembly, Windows metadata, About/status | Passed; LipSync 1.3.9 | `Version139/result.log` |

Total application/input assertions: **22,069**, with native and integration checks additional.

The automated log ends with the earlier fixed-inset verifier failure after its successful application/native/GPU phases. The final integration log supersedes that failure. Do not use `docking-139-final.log` as final evidence: the successful docking report is `docking-139-verified.log`.

Verification now measures configured DPI-scaled insets instead of an obsolete fixed minimum. Containment checks apply when the tab body has drawable space; configured padding is always checked. Numeric-editor resize baselines are established after initial theme application. The complete layout/editing/settings verifier has a 180-second outer watchdog; individual responsiveness limits and strict assertions remain unchanged.

Hardware verification used NVIDIA GeForce GTX 1060 6GB with Direct3D 11/GPU skinning. Live mesh deformation and rendering use the GPU; RigLogic evaluation and Windows Forms interaction still use CPU. GPU submission counts in logs are not monitor frame rates.

## Resuming work

- Start from this handoff and the 1.3.9 entry in `DEVELOPMENT_LOG.md`; do not repeat broad verification solely because the conversation changed.
- Use `OdysseyLipSync/Tests/Run-Tests.ps1` and canonical `Build/x86` or `Build/x64` outputs. Diagnostics belong under `Build/Diagnostics`; intermediates belong under `Build/obj`.
- Runner suites are `All` (default), `Automated`, `Desktop` and `Integration`. Desktop input checks need an idle mouse/keyboard; the earlier permission window has ended. Do not launch competing verification hosts or assume the user is still idle.
- Root `AGENTS.md` authorizes closing only this repository's normal canonical LipSync app to release build files, and requires reopening it after successful build/verification. Preserve active verification hosts and unrelated applications.
- Main implementation locations: `Forms/ApplicationSettingsForm.*`, `UI/OdysseyThemes.*`, `UI/OdysseyControlMetrics.cpp`, `UI/OdysseyDockManager.*`, `UI/OdysseyFields.*`, `UI/OdysseyScrollbars.cpp`, and the palette/rendering integrations documented in the development log.
- Version review for this handoff: **no bump**, because only documentation changed and shipped behavior is unchanged. LipSync remains **1.3.9**. The next distinct application update should be **1.3.10**, then **1.4.0**, under the user's numbering convention.
