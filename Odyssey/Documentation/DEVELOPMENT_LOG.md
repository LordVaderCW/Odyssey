# SDK development log

## 2026-12-30 - SDK 1.2.3: facial influence keying and complete manual expression poses

- Version review: 1.2.2 -> 1.2.3, one final-component increment for the shared facial animation changes, following the user-directed numbering convention.
- Added validated, frame-snapped influence key insertion that preserves other keys, checks locked relationships before mutation, writes both directions and establishes a neutral origin.
- Layer composition accepts transient influence-channel overrides for live authoring without modifying stored animation. Existing nonrecursive influence composition remains intact.
- Manual Face Expression definitions include lower-face controls; automatic UpperFaceAuthoring speech-preserving presets are unchanged. Added paired ear-raise definitions supported by the installed MetaHuman DNA.
- LipSync 1.5.9 consumes these APIs. Regression evidence is under Build/Diagnostics/Workspace159, with final verification recorded in the LipSync development log.

- Verification complete: 1,044 authoring/SDK assertions and 412 workspace assertions passed; native ear deformation, influence baking/export and SDK file/assembly/display version 1.2.3.0 verified. Evidence: Build/Diagnostics/Workspace159.
