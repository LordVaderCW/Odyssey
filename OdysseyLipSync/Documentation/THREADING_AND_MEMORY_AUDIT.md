# Project loading, threading and memory audit

19 December 2026. Scope: desktop project opening and the catalog, screenplay,
curve, waveform, preview, generation and disposal paths it triggers.

## Changes implemented

| Work | Execution and ownership |
| --- | --- |
| Project format detection, migration, JSON parsing and SDK validation | `ProjectLoader` runs on the host's existing worker. It does not access controls or the live document. |
| Saved animation, matches and associated audio | Loaded into a detached `PreparedDocument`, including the selected clip and recording. Guided clip loading uses the same preparation path. |
| Saved baseline and independent preview curves | Prepared on the worker. Installing the result swaps references and emits one document-change notification; it does not parse or serialize the project again. |
| Waveform peaks | Prepared with the audio. All timeline views share one array of at most 16,000 floats (64 KB). Other audio import paths populate the same session cache when their worker completes. |
| Screenplay formatting and dialogue lookup | RTF generation, text classification and paragraph matching run on the catalog worker. Assigning RTF to the native RichEdit control remains on the UI thread. |
| Asset availability and pipeline diagnostics | Saved-resource checks run in catalog/pipeline workers. The project tree reads their cached results instead of probing files during rendering. |
| Curve rendering | Uses the existing immutable preview snapshot instead of copying all keys again for each sampler request. Sampling remains on its bounded worker. |
| Window refresh and dirty title | Uses revision state and an existing edit baseline, avoiding repeated full-document serialization. Property editing captures its baseline when entering the editor. |
| Processing log | Reads only the latest 1 MiB into the UI cache; the complete log remains on disk. Output controls already cap retained entries at 5,000. |
| Snapshot JSON | Writes DTO properties in a stable order using cached metadata. Concurrent reflection lookups no longer cause false dirty-state/export-preservation failures. JSON fields, values and read compatibility are unchanged. |

## Publication and cancellation

The current project remains installed while a new one is prepared. UI publication
checks both document identity and edit revision. Failed, cancelled or stale loads
cannot overwrite it. Editing is disabled during loading, while the transport's
Cancel action and the window message loop remain available. Command states are
restored on every completion path.

Cancellation is checked between preparation stages and again before publication.
The existing JSON parser and audio decoder are not interruptible midway through
one call, so cancellation discards their result when that call finishes. Existing
legacy sidecar migrations and first-time guided-workspace creation can leave their
completed sidecars on disk; they do not replace the live document on cancellation.

Background workers never manipulate Windows Forms controls. The established
`OdysseyUiDispatcher` marshals completion to the UI synchronization context.
`DocumentSession::Open` remains a synchronous UI-independent convenience API for
explicit callers; interactive File/Open, Previous Projects and guided Open use
the asynchronous host loader.

## RAM and cleanup

- The session owns the current decoded PCM, shared peak array, saved baseline,
  document and immutable preview snapshot. These are replaced on project switch.
- Worker input is independent or immutable. There is no accumulating queue of
  project opens, curve sampling or preview frames; catalog/preview queues retain
  only the latest pending request.
- Obsolete load inputs, previous match/audio references, sampler results and
  pending catalog state are cleared when no longer needed.
- Disposal cancels active loading and lets its completion release the worker and
  cancellation source. Late completions ignore disposed views. Double disposal is
  safe. Existing graphics resources continue to use deterministic disposal.
- Managed data is released by dropping references, not by forcing garbage
  collection during playback. The regression harness explicitly collects only to
  verify that the previous audio becomes reclaimable after a project switch.

## Work that must stay on the UI thread

Control creation/disposal, binding lists to controls, native RichEdit assignment,
layout, focus, selection, mouse capture, graphics painting, and committing a
validated result to the live session remain on the UI thread. Putting these on a
worker would introduce cross-thread control access or race live editing state.
Short input snapshots and final state updates also remain there.

## Further safe candidates identified

These are separate editing operations, not part of the corrected Open path:

- Manual Save/Save As still validate and serialize on the calling UI thread.
  They can use a detached document snapshot with a revision check before marking
  the live document saved. A worker must not serialize the mutable live project.
- Character selection and some legacy rig/resource import commands still perform
  synchronous validation or file access. They need the same prepare/commit
  boundary and error-preservation behavior before moving to a worker.
- Native data-grid row installation and very large RichEdit assignments can still
  take UI time. Further improvement requires virtualization or incremental UI
  publication, rather than invoking native controls from background threads.

This audit does not claim that every application command is asynchronous or that
all supported project sizes maintain a 16 ms frame budget.

## Verification

The regression fixture opens a real 30,000-key project with a UI heartbeat and
illegal cross-thread control checks enabled. It verifies complete publication,
audio/peak restoration, clean state, cancellation, malformed-file preservation,
stale-result rejection, audio reclamation and disposal during an active load.
Existing layout, export, interoperability and .NET 4 compatibility checks also
cover the change. Vitiate verification uses a separate copied fixture, preserving
the user's project files and Unreal session.

Final desktop validation passed: Release build, 12,883 regression assertions,
offscreen layout, exports, interop and C# 4 / .NET 4 API compatibility. The
30,000-key load returned from Open in 62 ms; its largest measured UI heartbeat
gap was 147 ms, with 151 timer ticks during loading. These measurements establish
responsiveness for this fixture, not a general frame-time guarantee.

The copied Vitiate workspace restored audio, 246 acoustic phonemes and 77 curves.
All relevant editing commands were available; 11 matched dialogue rows and the
centered screenplay reader followed playback. The final run measured 3.57 ms per
seek (240 seeks) and 14.54 ms per curve commit (60 commits), including UI message
processing. The user's source project was not edited.

Evidence: `Build/Diagnostics/ProjectLoading-desktop.log` and
`Build/Diagnostics/ProjectLoadingVitiate/FinalEvidence/`.

The verified desktop build was installed in `Build/x86` with exclusive binary-lock
checks and matching file hashes. Previous files:
`Build/Backups/ProjectLoading-Desktop-20261219-002759`. No application was forcibly
closed or restarted. The Unreal plugin installed earlier is unchanged by this fix.
