# Patches required — Rhen Var investigation

Recorded: 6 December 2026, after the SDK/static mod checks and stock-module comparison completed. Updated after transcript review and authorization to implement SDK patches and consider feature requests. **SDK-01 through SDK-04, TERM-01, TERM-02 and the header-inspection feature are implemented and tested.** Mod alterations remain test candidates, not applied repairs. In-game combat testing remains outstanding.

## Implementation status after rechecking

| Item | Result |
| --- | --- |
| SDK-01 | Binary imports retain explicit parent object identities; names remain unchanged. Named ASCII hierarchies retain ambiguity checks. |
| SDK-02 | Public `WalkmeshDiagnostics.Inspect` and `inspect walkmesh` validate original navigation arrays explicitly. Existing geometry-only loading/export behavior is preserved. |
| SDK-03 | Public `ModDependencyInspector.Inspect` and `inspect mod` report explicit dependencies, provenance, sparse row labels, GIT placements and stock comparisons. |
| SDK-04 | Public `CompiledScriptInspector.Inspect` and `inspect ncs <file> [disassemble]` inspect bytecode without executing it or replacing the decompiler plugin. |
| TERM-01 | Host-owned prompt/edit buffer coordinates connection output and preserves pending local text/caret. Redirected streams do not print idle prompts. |
| TERM-02 | File-based script diagnostics identify the actual source path and line; generated/inline code is labelled `odyssey-inline`. |
| Feature request | `ResourceHeaderInspector.Inspect`, `inspect header` and `inspect headers` display signatures and compare supported formats/embedded names with filenames. Valid ERF-family aliases and unknown/headerless formats are handled explicitly. |
| MOD-01 through MOD-03 | Not applied: intended appearance/event behavior and in-game encounter/height effects still require isolated runtime tests. |

The pre-implementation review reconfirmed hierarchy identity loss, missing explicit pathfinding coverage, misleading compiler source labels and duplicate prompt ownership. It rejected adding a nonexistent `Games` member to accommodate an erroneous script and treating all extension/header differences as corruption. The feature request's claim that name/header mismatches cause most crashes is unverified and is not adopted as a diagnostic rule.

Builds: Debug x64 and x86, C# 4 / .NET Framework 4.8, both successful with no build warnings. Validation: **277 regression assertions on each architecture**, **five connection integration tests on each architecture**, **eight MCP tests**, and **four SDK compatibility tests**. Tests include duplicate-name binary parents/transforms, reordered nodes, cycles/external references, malformed pathfinding arrays, bytecode truncation/branch errors, sparse labels, module-local versus Override dependencies, real script diagnostic paths, and partial local input across remote success/failure output. Console edit-buffer logic is exercised independently; native window resizing/rendering has not been UI-automated.

Real-resource reruns: **9/9 Rhen Var models now import**, **9/9 WOKs pass the implemented checks**, and both NCS scripts pass structural checks (24 and 4,860 instructions). All **228 archive entry headers were inspected**; unsupported signatures remain explicitly unverified. The 149-room stock comparison remains **146 imports, zero duplicate-parent errors, three unchanged unsupported static previews**. All 12 stock source-container hashes and the original mod hash remain unchanged. No mod or save assets were changed by this implementation work.

Evidence: `Build/Diagnostics/RhenVar/patch-verification.log`, `patch-header-inspection.log`, `patch-stock-verification.log`, and `PostPatchStockComparison/results.tsv` / `source-hashes.tsv`. Usage and limitations: [Resource and mod diagnostics](Documentation/guides/diagnostics.md). The sections below retain the original evidence and acceptance criteria; read their required patches alongside the completed statuses above.

## Scope and limits

Investigated `Game/K2/MOD/Sao/Rhen Var/rnv_midlevel.mod` using `Build/x64/Debug/OdysseyDeveloperTerminal.exe`, SDK archive/GFF/walkmesh/model readers, and read-only diagnostic scripts. Output was streamed into the visible investigation terminal.

The supplied report describes intermittent combat crashes (one crash in four tests). No save, combat location, enemy identification, or further test-environment information is available. **The crash has not been reproduced and its cause is not confirmed.** The issues below must not be presented as a proven crash fix.

The reference installation was `H:/steam/steamapps/common/Knights of the Old Republic II`. It contains Override files, but no `appearance.2da` or `soundset.2da` override was found. This installation is a comparison source, not a reconstruction of the author's environment.

Original module SHA-256, verified unchanged after inspection:

`88F82F6B54A1905129493A1E3C2F7A1C04CAEB1C0FC43BFCADB1D9724A32B243`

Diagnostic extracts and scripts are in `Build/Diagnostics/RhenVar/`, which is ignored by Git. They are local evidence, not files to include in an SDK commit.

## Work order

1. Preserve these findings before editing the SDK.
2. Address the confirmed binary model import failure with a focused regression test.
3. Add the missing validation coverage exposed by this investigation.
4. Prepare separate mod test variants for dependency, spawning, and placement changes; change one factor at a time.
5. Reproduce combat in the game before claiming that any patch resolves the crash.

## Completed stock-module comparison

The unmodified SDK importer was tested against the room lists from six original game RIMs, reading their models directly from KEY/BIF resources. Override and replacement MOD files were bypassed. This tests SDK import behavior, not combat behavior in the running game.

| Game | Original module | Room models tested | Standard import passed | Duplicate-parent failures | Other result |
| --- | --- | ---: | ---: | ---: | --- |
| K1 | `danm13` | 21 | 20 | 0 | 1 with no supported visible triangles |
| K1 | `end_m01aa` | 15 | 14 | 0 | 1 with no supported visible triangles |
| K1 | `tar_m02aa` | 17 | 17 | 0 | None |
| K2 | `001EBO` | 18 | 17 | 0 | 1 with no supported visible triangles |
| K2 | `101PER` | 66 | 66 | 0 | None |
| K2 | `301NAR` | 12 | 12 | 0 | None |
| **Total** | **6 modules** | **149** | **146** | **0** | **3 unsupported static previews** |

**Conclusion:** The duplicate-parent error was not reproduced in this stock sample. Do not describe it as a confirmed stock-game import failure or a combat crash cause. It is a demonstrated SDK compatibility problem with the supplied Rhen Var models, whose duplicate names can coexist with explicit binary parent links.

The three other results are `m13aa_01f`, `M01aa_08d`, and `001EBO17`, each reporting `The model contains no supported visible triangles.` These are a separate static-preview result, not evidence of the duplicate-parent bug or corrupted game assets.

SHA-256 hashes taken before and after testing match for all **12 source containers**: both game KEY files, all six selected RIM files, and the model/layout BIF files used. No game files were modified. Detailed per-model results and full source hashes are saved in `Build/Diagnostics/RhenVar/StockComparison/results.tsv` and `source-hashes.tsv`.

This sample covers 149 room references, not every module or model shipped in either game.

## SDK patches

### SDK-01 — Preserve binary model parent identity

**Evidence:** All nine room MDL/MDX pairs reach `ModelDocument.ResolveHierarchy()` and fail with `Ambiguous model parent`. Examples include `ht_hook0_d0_a0`, `ht_hook0_d0_a270`, `AuroraLight244`, and `ani1`.

`BinaryModel.Node()` traverses explicit binary child offsets, but stores parents as names. `ModelDocument.ResolveHierarchy()` then tries to reconstruct those links from names and rejects duplicate parent names. The binary relationship is available before this conversion loses its identity. These failures demonstrate an SDK import limitation; they do not establish that the game's room models are corrupt.

**Controlled diagnostic:** Without editing the SDK, MDL, or MDX files, a diagnostic invoked the existing reader and assigned unique identities only in its temporary in-memory model projection, preserving the binary links. All nine Rhen Var room models then passed hierarchy and static geometry validation. They contain 1–7 duplicate node names per room. This narrows the import failure to the name-based hierarchy reconstruction. The stock comparison above did not reproduce that failure and must remain part of the evidence.

**Required patch:** Preserve the actual binary parent relationship using a stable node identity/index. Retain original display names. Keep name-based resolution available where an input format requires it, without using it to reconstruct already-known binary links.

**Acceptance:** A small synthetic model with duplicate node names under distinct parents imports with the correct hierarchy and transforms. Cyclic and invalid references still fail. Re-run all nine Rhen Var room imports. Static preview success must not imply animation or full engine validation.

Relevant files: `Odyssey/Classes/Systems/ModelSystem/Binary/BinaryModel.cs`, `Odyssey/Classes/Systems/ModelSystem/Geometry/ModelDocument.cs`.

### SDK-02 — Validate walkmesh pathfinding data as well as geometry

**Evidence:** `clsBWM` reads geometry, materials, and AABB nodes, but its normal loading/validation path does not validate the on-disk adjacency, boundary-edge, and perimeter arrays. The separate diagnostic checked those arrays for all nine room WOKs and found no issues in the checks performed.

**Required patch:** Add explicit bounded validation of adjacency ranges and reciprocity, shared-edge geometry, boundary-edge references, perimeter ranges, and AABB graph reachability/face references. Cross-room transition checks need layout context. Report exactly which checks ran; do not equate successful geometry loading with complete pathfinding validation.

**Acceptance:** Valid synthetic fixtures pass. Truncated arrays, invalid neighbor indices, nonreciprocal edges, malformed perimeter ranges, and invalid/cyclic AABB links produce useful diagnostics. All nine supplied WOKs retain the passing results observed here.

Relevant file: `Odyssey/Classes/Systems/Walkmesh/clsBWM.cs`. Diagnostic evidence: `Build/Diagnostics/RhenVar/DeepAudit.cs` and `PathAudit.cs`.

### SDK-03 — Add context-aware mod dependency diagnostics

**Evidence:** The archive/GFF structural checks pass despite unresolved appearance and script references. Conversely, the turret's out-of-table sound-set value is also present in its stock K2 template, so a range warning alone would misleadingly implicate it.

**Required patch:** Resolve dependencies against the selected game, the current module, and applicable overrides; use actual 2DA row labels. Identify which templates are placed or referenced. Show unresolved dependencies separately from structural errors and suspected crash causes. Where available, compare with the stock template and report resource provenance.

**Acceptance:** This module reports appearance 679 and the two missing duel scripts on the placed `rv_mandykn` creature. It explains that finding the scripts inside another module does not make them available in this one. Sound-set 77 is accompanied by its identical stock value, without being labelled a proven crash cause. Unused templates are distinguished from initially placed objects.

### SDK-04 — Expose compiled-script inspection independently of decompilation

**Evidence:** The SDK reports no installed `.ncs / decompile` plugin. A separate read-only diagnostic decoded both compiled scripts and checked their headers, instruction boundaries, and branch destinations: 24 instructions in `rv_sithcloak.ncs`, 4,860 in `rv_sithspawn.ncs`, with no invalid branch destinations found.

**Proposed patch:** Provide a supported read-only inspection/validation command, or integrate an appropriate existing plugin. Clearly distinguish bytecode inspection, decompilation, and runtime execution. Preserve the existing plugin boundary unless a deliberate design change is made.

**Acceptance:** Known valid and deliberately truncated/invalid-branch fixtures produce correct results. Action names use the selected game's definitions. Validation must not claim to prove stack correctness, source equivalence, or runtime safety unless those are actually checked.

Evidence: `Build/Diagnostics/RhenVar/ScriptAudit.cs` and the two generated `.disassembly.txt` files. The diagnostic is not a complete VM validator.

## Mod patches to prepare and test separately

### MOD-01 — Resolve Ino Kryze's missing dependencies first

**Confirmed:** `rv_mandykn.utc` is placed in the area and uses `Appearance_Type = 679`. The reference `appearance.2da` has labels 0–670, and the submitted module contains no replacement table supplying 679. The intended appearance cannot be determined from the submitted files.

It also references `k_fab_duelspawn` and `k_fab_dueluser`, neither present in this module nor resolved from the reference game's global resources. Both were located in the original game's `403DXN_s.rim`. `ScriptDeath = k_death_give_ls` resolves globally but needs review for suitability outside its original quest context.

**Proposed patch:** Restore/document the intended appearance dependency and deliberately choose the creature's event behavior. For an isolated diagnostic variant, substitute a verified stock appearance and appropriate standard event scripts. Do not copy unrelated quest scripts blindly or claim the substitute preserves the author's intended character.

**Acceptance:** Dependency checks resolve the intended appearance and event scripts. Test area entry, combat involving this creature, and its death. Compare with the original in the same controlled environment. Missing dependencies are confirmed; their connection to the intermittent combat crash remains unproven.

### MOD-02 — Guard the assassin encounter against repeated spawning

**Confirmed:** `rv_sithdoor.utd` has `OnOpen = rv_sithspawn`. The supplied source schedules four `rv_assassin` creations after four seconds with no one-time guard. The compiled main routine at `0x7124` likewise contains four delayed calls to the creation helper at `0x1F0C`, with no encounter-state check in that routine.

**Proposed patch:** If this is intended as a one-time encounter, set a persistent encounter/door flag before scheduling the spawns. Remove unused conversation-dependent lookups when rebuilding the script. Compile the changed NSS into NCS; changing the source alone does not change game behavior.

**Acceptance:** Opening, closing, and reopening the door, including reopening before the delay expires and saving/reloading, creates only the intended group. Deliberately repeat combat tests. Repeated spawning is a logic issue; it has not been shown to cause the reported crash.

### MOD-03 — Verify creature and spawn heights

**Measured:** All five initially placed creatures and all four assassin spawn positions overlap walkable triangles in XY. Ino Kryze, the first turret, and all four assassin spawns use Z = 0 while the underlying floor is approximately -1.275 (spawn 2 approximately -1.3175). The other three turrets match the floor at approximately -1.275.

**Proposed patch:** Check actual in-game placement and floor snapping, then align authored heights where necessary in a separate test variant. Do not treat the height difference alone as evidence of an engine crash.

**Acceptance:** Creatures stand on the intended floor and navigate/fight correctly. Compare this variant independently of dependency and spawning changes.

The final placement calculation uses area WOK coordinates directly. An earlier exploratory calculation in `terminal.log` incorrectly added room layout offsets a second time; its `NO WALKABLE XY HIT` results are superseded by the corrected `PathAudit.cs` run.

**Additional tester report reviewed, 6 December 2026:** `Game/K2/MOD/Sao/Rhen Var/mod_issue.txt` attributes to **vriff** a report that objects spawn above the floor and the game snaps them down, with potential slowdown when many UTC/UTP instances have incorrect heights. This corroborates the placement concern; the file supplies no frame-time measurements, object counts, reproduction steps, save, or evidence connecting snapping to the reported crash. Floor snapping and its performance cost have not been independently observed in this investigation.

The corrected static measurements in `Build/Diagnostics/RhenVar/terminal.log` are:

| Object / position | Authored Z | Walkable floor Z | Height above floor |
| --- | ---: | ---: | ---: |
| Ino Kryze | 0 | -1.2750 | 1.2750 |
| First turret | 0 | -1.2750 | 1.2750 |
| Assassin spawn 1 | 0 | -1.2750 | 1.2750 |
| Assassin spawn 2 | 0 | -1.3175 | 1.3175 |
| Assassin spawn 3 | 0 | -1.2750 | 1.2750 |
| Assassin spawn 4 | 0 | -1.2750 | 1.2750 |

The other three placed turrets match the floor. These measurements cover five placed creatures and four scripted spawn positions, not every placeable. All nine positions have a walkable XY hit. A structurally valid WOK does not imply objects are authored at its floor height.

**Expanded runtime acceptance:** Compare original and height-only variants from equivalent fresh states, recording active creature counts, visible snapping, frame times around spawn/combat, and crashes. Test repeated door opening separately: MOD-02's unguarded four-creature delayed spawn could increase the population and interact with the tester's concern, but this combined effect remains a hypothesis. Keep a spawn-guard-only variant separate before testing both changes together. Recompile the height-adjusted NSS into NCS; editing source alone does not change runtime spawn positions. Do not move intentional airborne objects or infer a safe floor automatically where multiple floors overlap.

**SDK feature candidate, not implemented:** Add an opt-in placement-height diagnostic that combines GIT instances with area WOKs and reports object identity, authored coordinates, candidate floor heights and deltas. Accept explicit scripted spawn positions for the same check; do not claim to discover every runtime-created object. Report no floor hit and multiple overlapping floor candidates distinctly, allow a height tolerance, and never auto-correct positions or classify offsets as crash causes. The current `inspect walkmesh` command checks mesh structure, not this relationship. Before implementation, cover flat/sloped floors, stacked floors, missing XY coverage, tolerance and area-coordinate handling with fixtures, then compare these known Rhen Var positions. This is additional diagnostic coverage suggested by the report, not a newly demonstrated defect in the implemented walkmesh checks.

### MOD-04 — Review embedded-name differences found by the requested header check

**New measured finding, not a proven defect:** The filename/header inspection reports these internal names:

| Resource filename | Embedded model name / TemplateResRef |
| --- | --- |
| `rnv974_room0.mdl` | `M01aa_02a` |
| `rnv974_room1.mdl` | `hallway_3` |
| `rnv974_room2.mdl` | `junction_2` |
| `rnv974_room3.mdl` | `junction_3` |
| `rnv974_room4.mdl` | `crew_quarters` |
| `rnv974_room5.mdl` | `room_2` |
| `rnv974_room6.mdl` | `hallway_3` |
| `rnv974_room7.mdl` | `escape_pods` |
| `rnv974_room8.mdl` | `room_4` |
| `rv_turret.utc` | `g_trttel002` |

The nine model names and turret template reference differ from their archive resource filenames. The turret value also supplies a stock-comparison reference; the new dependency inspector finds matching sound-set 77 in both `232TEL_s.rim` and `351NAR_s.rim`. These are embedded-name review warnings, not mismatched format signatures. No automatic renaming was performed.

**Next step:** Establish whether each internal name matters to the engine and the mod's references before preparing a separate name-only variant. Preserve the original baseline, then compare entry, repeated combat and save/reload behavior. Do not bundle speculative renames with dependency/spawn changes or claim the name difference caused the reported crash.

## Findings that do not justify a crash patch

- **Turret sound-set 77:** The stock `g_trttel002.utc` in `351NAR_s.rim` has the same appearance 182 and sound-set 77 as `rv_turret.utc`. Do not change this value solely because it is absent from the extracted sound-set table.
- **Visual effect 8001:** It exists in the reference `visualeffects.2da` as `VFX_DUR_CLOAK_REMOVAL`. The table has sparse row labels; comparing the ID to the physical row count would be incorrect.
- **`rv_sithcloak`:** The script uses `GetPCSpeaker()` to select an attack target, but no reference to it was found in the module's inspected GFF event fields. Establish an execution path before treating it as an active combat issue.
- **Missing conversations:** `351drd` on the turret and `rv_orders1/2/3` on unused placeable templates are unresolved in the current module/global lookup. Review packaging and intended use, but combat involvement has not been established.
- **Archive/GFF/WOK structure:** The 228 archive resources extracted successfully; 25 GFF resources passed structural validation. All nine WOKs passed the geometry, AABB, adjacency, edge, and perimeter checks performed. Passing these checks does not rule out all engine-specific or runtime faults.
- **Final walkmesh consistency pass:** All nine WOKs also passed the performed normal/plane consistency, walkable-material ordering, and destination-room index checks. These do not establish the correctness of every cross-room navigation route.
- **Visual assets:** All 86 TGA files decoded successfully. All texture/lightmap names referenced by the imported room meshes resolve within the module. The 84 TXI files contain only `compresstexture 0`, `downsamplemax 0`, `islightmap 1`, and `mipmap 0` directives. No missing room texture was identified. This is not an animation, effects, or GPU runtime test.

## Runtime verification required before declaring success

Use a separate test installation/profile and preserve the original module. Capture exact game build, overrides, save state, combat location/enemies, and any crash output. Establish an original-module baseline, then compare each isolated variant from equivalent fresh states. A single successful combat run cannot establish a fix for an intermittent failure. Record failures and successful runs, and retain any reproducible pre-crash save.

The original module has now been installed as a byte-identical copy at `H:/steam/steamapps/common/Knights of the Old Republic II/Modules/rnv_midlevel.mod`. Existing saves and the original game configuration were backed up under `Build/Diagnostics/RhenVar/Runtime-20261206-110946/`; autosaving was disabled for testing, and cheats were already enabled.

The first launch failed before mod loading because `steam_api.dll` was absent (Steam recorded exit code `0xC0000135`). Steam verification subsequently reacquired five files: `Patchw32.dll`, `steam_api.dll`, two controller-button textures, and `swkotor2.ini`. The previous game settings were restored with autosaving disabled. This startup failure is separate from the reported combat crash.

K2 subsequently reached its main menu. Automated control remained unreliable: refreshed window selection and activation encountered repeated input-detection errors and ultimately `foreground window did not report a process id`. The game process was responding at the final check. **No successful warp, combat run, or combat crash has been observed.** This control failure supplies no evidence about the mod's runtime stability. No crash dump analysis or crash fix has been completed. Runtime preparation and control outcomes are recorded in the backup directory's `test-events.txt`.

### Subsequent windowed launch test

After the user requested windowed 800x600, the configuration was backed up again and updated. The running game did not retain that resolution; its selectable resolution list started at 1024x768. Selecting 1024x768 at 60 Hz produced a working window and responsive menu controls. A fresh Quick Character female Jedi Guardian, `Klina Pacus`, was created, the prologue was skipped, and normal gameplay in the Peragus medbay was observed. Existing saves were not deliberately overwritten.

Attempts to enter `warp rnv_midlevel` through text input and then individual key presses produced no observed transition. Because the console is invisible and receipt of the command could not be verified, these attempts are inconclusive: they are neither a successful module-load test nor evidence of a module-load crash. Manual console entry is needed to get past the current input limitation. Combat testing remains outstanding; no SDK or mod edits were made.

## Live-terminal transcript review — 6 December 2026

Evidence: the user's complete transcript from terminal PID `28124`, checked against the then-current terminal source and local save-enhancement scripts/report. The initial review added requirements only. TERM-01 and TERM-02 were subsequently implemented under the later authorization, as recorded above; the save was not changed again.

### TERM-01 — Coordinate local prompts with connection output

**Confirmed presentation defect:** Each remotely submitted command leaves an empty `odyssey>` line followed by another `odyssey> [connection] ...` line. The local input loop already has a prompt outstanding when the connection prints its own. `TerminalCommandConnection.Execute()` also prints a new prompt after completion. `TerminalOutput.Prompt()` always starts a new line; neither caller tracks the existing prompt.

**Required patch:** Give the interactive host ownership of prompt display and coordinate connection output with it. Show the submitted command once, then its output, then one usable input prompt. Preserve any partially typed local command when remote output arrives; do not solve the cosmetic issue by consuming or discarding local input. The transcript confirms redundant prompts, not lost keystrokes or duplicate command execution.

**Acceptance:** Consecutive connection commands while the host is idle produce no redundant empty prompt lines. A connection command arriving during local typing preserves that text and executes the eventual local command exactly once. Check both successful and failed commands, local/remote interleaving, and redirected output. Existing session sharing and output streaming must continue to work.

Relevant files: `OdysseyDeveloperTerminal/Program.cs`, `TerminalCommandConnection.cs`, and `TerminalOutput.cs`.

### TERM-02 — Identify the actual script in compiler diagnostics

**Confirmed diagnostic defect:** Errors from both `InspectEnhancementGear.cs` and `CommitTestSave.cs` are attributed to `g:\AppData\Temp\demo(...)`, rather than the requested script. `TerminalShell.Sdk()` passes only file contents to `SdkWorkbench.Run()`, which unconditionally emits `#line 1 "demo"`. The line/column information is useful, but the displayed source filename is misleading.

**Required patch:** Pass the resolved source path through the workbench for `sdk run`, and use an appropriately escaped source mapping so compiler errors identify the real file. Keep a clearly labelled virtual source name for inline `sdk eval` and generated demos. Preserve the existing C# 4 language checks and error reporting.

**Acceptance:** An intentionally invalid script in a path containing spaces reports that script's actual filename and correct line/column. A second file reports its own path. Inline evaluation retains an explicit virtual source label. Compilation failure must still prevent script execution and return a nonzero command result.

Relevant files: `OdysseyDeveloperTerminal/TerminalShell.cs` and `SdkWorkbench.cs`.

### Script-authoring errors already corrected

These two compiler errors were mistakes in the assistant-authored diagnostic scripts. They do not establish SDK API failures, save corruption, or a mod combat defect:

- **CS1061, `OdysseyContext.Games`:** `InspectEnhancementGear.cs` attempted to use a nonexistent member. The supported context API exposes `Kotor1`, `Kotor2`, and `GetGame(0|1)`; K2's directory is available through `session.App.Context.GetGame(1).DirectoryPath`. The script was corrected to use the known installation's `dialog.tlk` path and then successfully listed all 45 requested equipment templates. Do not add a `Games` member solely to accommodate this erroneous call. If this local script becomes a reusable example, use the configured context path instead of its machine-specific literal.
- **CS0136, `data`:** `CommitTestSave.cs` used `data` both as a lambda parameter and as a local variable in an enclosing scope. The lambda parameter was renamed to `bytes`; the corrected script compiled and completed. This was correct C# compiler rejection, not a command-connection or SDK failure.

Both failures occurred during compilation, before the affected script bodies ran. The repeated command lines represent explicit retries after correcting the scripts; the transcript does not show automatic retries or duplicate execution by the connection.

### Save outcome and remaining limits

The final command reported `SAVED AND VERIFIED: TESTGAME_01 / Klina Pacus`. Its installed archive hash matches the prepared artifact:

`FAF18532808789F305E91887DF8D8E37DE3729F0BC9572A01EDB86D0246CFB4C`

The recorded checks cover both player records (190,000 XP, eight skills at rank 20, 32 unique feats), four stock K2 inventory items, preservation of unrelated GFF fields/resources, and equality of installed and prepared bytes. The original save is retained under `Build/Diagnostics/RhenVar/SaveEnhancement-TESTGAME_01/Original/`; details are in that directory's sibling `enhancement-report.md`. This intentionally updates the earlier historical statement that existing saves had not been overwritten: `TESTGAME_01` was subsequently replaced with the user's authorization and a backup.

These are serialization and file-verification results. Loading the enhanced save, completing level-ups, equipping the items, warping to Rhen Var, and testing combat remain unverified. The transcript supplies no new evidence of a combat crash or its cause. `Game 1 unavailable` is session configuration status, not a demonstrated fault. The brace-prefixed equipment names are values returned from the installation's talk table; this output alone does not justify a text-decoding patch.

## Fresh live-terminal mod check — 6 December 2026, 12:17 UTC

Ran `LiveModCheck.cs` through the user's running 32-bit terminal, PID `36496`, using the rebuilt SDK and the configured K2 installation. All resource bytes came directly from the current source archive, without using the earlier extracted copies. Full output, header details, dependency provenance and both script disassemblies are saved under `Build/Diagnostics/RhenVar/LiveCheck-20261206-121730/`.

- Read all 228 archive resources. All nine model imports, nine walkmesh inspections and two compiled-script inspections passed their supported structural checks; zero structural errors were reported. The NCS instruction counts were 4,860 (`rv_sithspawn`) and 24 (`rv_sithcloak`).
- Header inspection retained ten embedded-name review warnings. The 183 MDX/TGA/TXI entries remain unknown/headerless for this particular inspector; this does not replace the earlier texture decoding checks or assert that every format was validated.
- Reconfirmed the placed `rv_mandykn.utc` references absent appearance row 679 and unavailable `k_fab_duelspawn` / `k_fab_dueluser` scripts. Their copies in `403DXN_s.rim` do not make them globally available.
- Reconfirmed missing turret conversation `351drd.dlg` and three conversation references on templates not initially placed. Soundset 77 still matches both stock turret comparisons; its row absence alone does not justify changing it.
- Source and installed module copies were byte-identical and both retained SHA256 `88F82F6B54A1905129493A1E3C2F7A1C04CAEB1C0FC43BFCADB1D9724A32B243` after inspection. No mod assets or saves were edited.

This rerun confirms the existing findings and adds no newly demonstrated SDK bug. Combat execution and the reported crash remain unverified; no finding above establishes the crash cause.

## TERM-03 — Restore terminal colours and load a custom XML palette

**Confirmed regression:** `TerminalOutput.IsConsole` required writer identity with the original stdout/stderr. Connection commands replace those writers with a tee to the original console and pipe, so their headings/status messages incorrectly lost colour. `InteractivePrompt` also wrote its new prompt directly instead of using the styled renderer. Raw diagnostic scripts used `Console.WriteLine`, which has no semantic success/warning classification.

**Implemented:** The connection registers its known forwarding destinations for the command's lifetime. Script/test redirection still disables console styling; actual console handles are still required. Prompt drawing uses the shared renderer. `TerminalTheme.xml` beside the executable supplies Prompt, Heading, Text, Muted, Success, Warning, Error and Background colours at launch. It supports the 16 named console colours and partial palettes. Invalid XML falls back atomically with a stderr warning; missing XML uses defaults. Builds seed missing output palettes while preserving custom files; the Unreal host staging script follows the same rule. Raw script output receives the normal text colour, not inferred status colours.

**Validation:** Both architectures pass 296 self-test assertions, six theme integration tests and five connection integration tests each. Theme integration includes a hidden native console: its actual screen-buffer attributes confirm custom prompt, heading, success, warning, error, text and background colours during remote commands. Startup tests cover executable-relative loading, partial/missing palettes, invalid/malformed XML, prohibited entities, unchanged custom files and plain captured streams. Eight MCP tests also pass on x64. The current x86 Debug output is locked by the user's Visual Studio session, so the updated x86 build was tested in `Build/ThemeVerification/x86/`; x64 Debug output was rebuilt normally. The existing x86 session must end and be rebuilt/relaunched to pick up these changes. No mod or save assets were changed.

## TERM-04 / TERM-05 — Readable inspection results and command history

**Completed and verified, 8 December 2026:** Finished the work interrupted after implementation. `inspect header` and `inspect headers` now explain name differences with the filename, internal name and next review step. Unsupported/headerless formats are grouped under a neutral "not checked" summary, rather than producing a warning and success line for every resource. `--details` retains individual header text and bytes. SDK reports expose `Notes` and `SkippedChecks` separately from warnings/errors; a skipped format is not counted as validated. The unchanged Rhen Var archive reports 45 resources with header checks, 183 skipped, zero header errors and ten name differences. The fresh output is in `Build/Diagnostics/RhenVar/readable-headers.log`.

Up/Down recalls up to 200 local commands in the current terminal session. Blank commands and consecutive duplicates are excluded. Recalled commands can be edited; Down past the newest restores the draft and caret. Connection output preserves both the draft and history selection. History is not persisted to disk or filled with remote automation commands.

**Validation:** x64 and x86 each pass 321 self-test assertions, five live-connection tests, six XML-theme tests, and a native console history integration test. The history integration sends actual Up/Down/edit/Enter key events to an isolated hidden console, executes recalled commands, and verifies draft/caret preservation with interleaved connection output. Eight MCP tests also pass on x64. Both normal Debug output directories now contain the rebuilt terminal; the earlier x86 file lock no longer applies. No mod or save assets were changed.

## Desktop installation-configuration integration — 8 December 2026

The second sequential form pass implements `OdysseyConfigureGameInstallationForm`
and every actionable control in its designer. Added SDK installation profiles,
custom resource paths, discovery, read-only validation, TXT/CSV/XML reports,
configuration backups and host output protection. Contexts capture profile copies;
KEY caches include the configured BIF root so separate installations do not share
incorrect resolved archive paths. Root-only settings remain compatible.

Apply/OK commit draft profiles through SDK XML settings; cancellation preserves
the existing session. Launch validation, working directory, executable, arguments,
startup checks and monitoring/minimise/restore preferences are honoured. Terminal
`game profile` imports explicit settings for custom paths and built-in write guards.
Added callable examples for discovery, registration, validation/report export and
configuration backup to `FunctionLibrary.cs`.

Validation: **46 installation assertions**, **50 main-form assertions** and **321
existing SDK assertions**, each on x64 and x86; four SDK compatibility checks;
Debug/Release builds for both architectures. Monitoring uses a harmless test
process, not a running game. Four form tabs were rendered for layout review.
Evidence is under `Build/Diagnostics/DesktopIntegration/`.

The desktop project file was saved externally during work and lost several new
source entries. Required entries were reconciled without reverting other changes.
`OdysseyDesktop/FORM_INTEGRATION.md` tracks the remaining sequential form work.

## Desktop main-form integration — 8 December 2026

Under the later request to integrate forms one at a time, `OdysseyMainForm` and
its designer have received the first integration pass. The main window now owns
an SDK session, indexes installed and workspace resources, filters/selects/exports
them, prepares game launches, routes supported document commands, saves SDK
projects, persists/reopens recent projects and connects its embedded terminal.
The public SDK additions are `GameLaunchService` and `TerminalCommandClient`,
with corresponding callable examples in `FunctionLibrary.cs`.

Validation: 50 main-form/service assertions on each of x64 and x86; 321 existing
SDK regression assertions on each architecture; four compatibility checks.
The UI harness uses a real Windows Forms message loop and cross-thread checking.
Read-only indexing of installed K2 and the SDK workspace returned 31,240 resources;
Rhen Var's source archive hash remains unchanged. Logs and fixture/render evidence
are in `Build/Diagnostics/DesktopIntegration/`.

This does not mark the other forms implemented. The configuration form is next;
editor Save/Edit routing has been tested with a document contract fixture, while
actual editor operations await their own passes. See
`OdysseyDesktop/FORM_INTEGRATION.md` for the complete per-form checklist and limits.

## Desktop setup verification — 8 December 2026

The user added `OdysseyDesktop` and requested setup verification only for this pass. Its reference to a fixed `Build/AnyCPU/Debug/Odyssey.dll` was replaced with an SDK project reference. Explicit x64/x86 configurations and solution mappings now use the selected architecture and shared `Build` output folder for Debug and Release. Removed the desktop's local Release output override and the terminal's x86 Debug override to `Build/AnyCPU/Debug`.

The desktop's main window and all 36 additional forms construct and dispose successfully in x64 and x86 STA smoke tests. Logs are in `Build/Diagnostics/DesktopVerification/`. Existing unused tree-node-field compiler warnings remain in the new Area, Module and Script editor designers. SDK form event wiring and editor operations remain pending, as requested; a successful setup check is not a claim that those workflows are implemented. See `OdysseyDesktop/README.md`.

## Evidence and format references

- Local log: `Build/Diagnostics/RhenVar/terminal.log`.
- Archive inventory and GFF dumps: `Build/Diagnostics/RhenVar/Stage1/`.
- Extracted comparison resources: `Build/Diagnostics/RhenVar/Reference/`.
- Diagnostic scripts: `Inventory.cs`, `AuditAssets.cs`, `DeepAudit.cs`, `PathAudit.cs`, `ScriptAudit.cs`, `VisualAudit.cs`, `FinalConsistencyAudit.cs`, and `StockModelAudit.cs` in the diagnostics directory. The visual diagnostic uses reflection against the current SDK solely to inspect an in-memory projection; it is not a supported public workflow or a production fix.
- Binary pathfinding checks consulted the [PyKotor BWM reader/writer](https://github.com/OldRepublicDevs/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/formats/bwm/io_bwm.py).
- Compiled-script inspection consulted the [PyKotor NCS reader](https://github.com/OldRepublicDevs/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/formats/ncs/io_ncs.py) and [opcode definitions](https://github.com/OldRepublicDevs/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/formats/ncs/ncs_data.py). These format references support parsing, not a claim about the original engine's crash cause.
# Desktop project forms — verified 8 December 2026

New Project and Open Project are connected to SDK project and mod-workspace APIs.
Added eight SDK scaffolds, author/template metadata, safe no-overwrite creation,
rollback, canonical Game paths, manifest-link resolution and Save As link retention.
Existing community assets and mod manifests remain unchanged when attaching a project.
Read-only project loading now guards SDK saves and desktop writes to the linked mod.
Recent history is shared by the main window and Open Project, preserves legacy lists,
and records actual open times. FunctionLibrary includes plan/create/open examples.
Verified: 79 project workflow assertions and 50 main-form assertions on each of x64
and x86, including a real build of the generated SDK extension. See
`OdysseyDesktop/FORM_INTEGRATION.md` for the remaining forms; they are not yet all wired.
# 2DA editor and SDK — verified 8 December 2026

Connected the 2DA designer controls to SDK table editing, file operations, search,
comparison, validation, undo/redo and read-only/cancel handling. Added SDK
TwoDaDocument, text V2.0 serialization, quoted TSV and versioned JSON interchange,
with FunctionLibrary examples. Round-trip tests exposed XML reload dropping the
table DEFAULT property; reload and sorted-table copies now preserve it. Binary,
CSV and TSV conversions refuse a nonempty default instead of silently losing it.
Validation results now indicate when subsequent edits make them outdated.
Evidence: 56 SDK/UI checks and six stock K2 table round-trips on each architecture;
321 existing SDK regression checks and four compatibility checks also pass.

## GFF editor and Open Resource — verified 8 December 2026

Connected the GFF designer to transactional typed editing, graph-aware copy/paste,
localized/binary editors, history, search, comparison and file operations. Added SDK
GffDocument, GffValues, GffEditing, GffInterchange and GffSearch with callable examples.
Tests found and fixed XML newline normalization, label edits changing floating-point
bits, selection callbacks rebuilding live controls, and unhelpful reference errors.
All 18 field types, 64-bit integers, floating-point bits, aliases, cycles and orphan
structures survive supported interchange. Unrepresentable text fails explicitly.
Evidence: 65 SDK/UI checks and six stock K2 GFF round-trips per architecture;
321 existing SDK regressions and four compatibility checks pass.

Open Resource now indexes, filters, previews, extracts and hands supported resources
to the tested editors. SDK ModWorkspace.ImportBytes supports archive-to-workspace
copies with manifest hash registration and a FunctionLibrary example. Protected
installed loose files now open read-only instead of failing during the write check;
installation writes are still refused. Reload preserves a document's target game
when it differs from the main window's selection. Tests confirm source archives stay
unchanged. Evidence: 27 Open Resource assertions and 50 main-form checks per architecture.
Remaining editor formats are tracked explicitly in OdysseyDesktop/FORM_INTEGRATION.md.

## Save As — verified 8 December 2026

Connected the Save As designer and both working editors to supported format choices,
directory browsing, backups, project inventory registration and copy/continue options.
Added SDK ResourceFileWriter and document SaveWithBackup APIs with FunctionLibrary
examples. File.Replace creates a unique backup as part of atomic replacement;
failed serialization and cancelled overwrites create neither a replacement nor backup.
Tests also caught initial tree selection overriding the intended mod directory.
Evidence: 30 assertions on each architecture, including a locked-manifest fixture that
confirms partial success is reported as resource saved / inventory not updated.

## Talk Table editor — verified 8 December 2026

Connected TLK designer controls to SDK editing, history, stable StringRefs, language
conversion, filtering, import/export, Save As, validation and cancellable GFF reference
search. Tests confirmed and fixed language IDs being decoded with Windows-1252 for
Polish/East Asian tables, XML newline loss, floating-point duration loss in legacy XML
metadata, and virtual-list callbacks requesting removed rows after undoing an import.
The form preserves invalid drafts and prevents flag changes silently dropping text.

Added SDK TalkTableDocument/TalkTableInterchange, language encoding selection,
SoundResourceIndex and WindowsAudioPlaybackBackend with FunctionLibrary examples.
The existing FMOD backend requires x86; the new WAV/MP3 backend supports x86 and x64.
Configured talk tables now appear in the resource browser. Audio controls use real
SDK decoding/playback; their clipped layout was fixed after rendering the form.
Evidence: 87 SDK/UI assertions plus seven read-only K2 checks per architecture;
all 136,329 stock TLK entries retain their meaningful fields on serialization.
321 SDK regressions and four compatibility checks pass. These changes do not
establish the cause of the Rhen Var combat crash and do not alter any game/mod files.

## Dialogue editor — verified 8 December 2026

Connected designer controls to SDK graph editing and transactions, including separate
incoming edge conditions, K2 parameter fields, multilingual text, audio, animations,
camera values and Save As. Added DialogueGraph and manual DialoguePreview with
FunctionLibrary examples. Shared targets, cycles, unused nodes and unknown GFF fields
are preserved. Tests confirmed GFF localized strings incorrectly used Windows-1252
for every language; read/write now uses language ID encoded in each substring ID.
The before-fix failure is retained in dialogue-encoding-before.log under diagnostics.

UI testing found delayed selection callbacks replacing newer selections and clipped
camera controls. Both are fixed. TLK-backed text edits require switching to inline
StringRef -1 or editing the talk table, avoiding invisible inline changes. Save As
checks graph references before writing. Evidence: 81 assertions per architecture,
including six stock K2 resources, plus existing GFF and 321 SDK regression checks.
Manual preview does not execute scripts or evaluate conditions, and 3D camera preview
requires a scene. These limits are visible in the form.

## Script editor — verified 8 December 2026

Connected source/bytecode document tabs, history, save/cancel, source editing/search,
reference lookup, symbols/includes, compiler options/settings, build/cancel/history,
diagnostics and resource handoff. Added SDK ScriptDocument, ScriptAnalysis,
ScriptDependencySet and ScriptBuildService, with four FunctionLibrary examples.
Compiler configuration persists as XML; an installed compiler executable is required.

Tests found and fixed commented include directives being mistaken for dependencies,
RichEdit line-ending normalization affecting untouched source, archived copies staying
read-only after Save As, failed builds leaving the error list hidden, and K2 predefined
constants missing because nwscript.nss omits the const keyword. Bytecode now identifies
stale successful builds. Source locations use a line index for large engine references.
Compile snapshots use bounded dependency/output sizes, timeout and cancellation;
failed builds cannot replace the previous published NCS. Saves cannot overwrite another
open source tab. Existing game and mod files were not changed.

Evidence: 87 SDK/UI assertions on x86 and x64, including installed K2 definitions and
a controlled compiler process fixture; 321 SDK regressions, four compatibility checks,
and Main/Open Resource/Save As regressions pass. The compiler fixture does not establish
third-party NSS compiler compatibility or runtime behaviour; those require a configured
real compiler and game testing. This work does not establish the Rhen Var crash cause.
### Module Editor integration — implemented 2026-12-08

Connected the Module Editor to transactional archive/module SDK documents, area and
event operations, localized metadata, entry positions, embedded resource saves,
structural validation, dependencies, snapshot builds and explicit test deployment.
Added function examples for editing a module copy, importing an area, building,
preparing deployment and accepting an embedded GFF save. Fixed the designer's
collapsed entry controls and preserved untouched coordinate precision.

Verification: 111 module SDK/form assertions each on x86 and x64, including exact
stock K2 preservation, failure rollback, undo after save, metadata/resources,
guarded builds/cleanup/deployment and all five connected embedded resource editors.
Deployment tests use an isolated fixture, not the installed game. Empty areas lack
geometry; the preview is a waypoint plot; runtime behaviour and dynamic model/script
dependencies need separate testing. This does not establish the Rhen Var crash cause.

### Area Editor integration — implemented 2026-12-08

Connected the designer to SDK area packages, nine placement categories, room and
visibility editing, PTH navigation, actual WOK geometry queries, environment/audio,
events, validation, undo and guarded saving. Embedded area saves merge into the
parent module buffer. New APIs have FunctionLibrary examples.

Testing corrected merchant template references (ResRef), the misleading Disable
map control (now StealthXPEnabled), missing environment/Save bindings and stock
module companion resolution. Package writes retain backups and roll back previous
outputs on a later failure; deleted resources require publishing into a new folder.

Evidence: 132 area assertions on each architecture, seven reviewed tab layouts,
Debug/Release x86/x64 builds, 321 SDK regression assertions per architecture, four
compatibility checks and x64 Module/Main/TLK regressions. No installed game or mod
was changed. The preview is top-down WOK/placements, not a 3D renderer; changing LYT
coordinates does not rebuild baked geometry. Runtime combat remains unverified.

### Walkmesh Editor audit — completed integration; legacy writer limitation documented

A stock K2 001ebo2.wok snapshot contains 11 adjacency rows, 13 boundary edges and
one perimeter. Passing it through the legacy clsBWM.ToByteArray writer produces
zero entries in all three arrays. This is the existing geometry-only writer's
limitation, not proof of the Rhen Var combat crash.

The new WalkmeshDocument preserves untouched bytes and patches coordinates while
retaining navigation arrays. Topology edits explicitly rebuild normals, planes,
AABB, adjacency, boundary loops and room transitions. The form now uses this SDK
document for all edits, with separate normals/AABB repair commands and FunctionLibrary
examples. Tests also found and corrected stale material definitions after a game
change and invalid AABB bounds reaching the renderer.

Evidence: 103 assertions each on x86/x64, actual stock resource preservation,
transitions, rollback, copy/paste, keyboard/viewport edits, ASCII import and a
perimeter with a hole; Debug/Release builds, 321 SDK assertions per architecture,
four compatibility checks and Area/Module/Main/Save As regressions pass. Runtime
combat is still unverified. The legacy geometry-only writer remains unchanged;
callers requiring complete editable navigation should use WalkmeshDocument.

### Model Editor audit — implemented and verified 2026-12-08

Connected source-preserving model editing and complete-pair conversion instead of
using the partial native binary preview as a writer. Added SDK source transactions,
geometry/skin operations, memory animation parsing, XML MDLOps profiles and isolated
conversion with logs, bounded inputs, timeout/cancellation and output checks.

Testing found missing bitmap2 lightmap alias parsing, a duplicate-subtree parent
collision, stale archive texture lookup after a file switch, and an animation source
without a NULL-parent root that MDLOps accepted with exit zero but wrote malformed
binary output. Those paths are corrected or rejected before publication. Unsupported
source remains intact; preview limitations are explained. Six SDK examples added.

Evidence: 93 checks each on x86/x64, real MDLOps 1.0.2, stock K2 room and skinned
character snapshots, actual texture pixels and weighted skin deformation, reviewed
form layouts, Debug/Release builds, 321 SDK checks per architecture, four compatibility
checks and five affected form regressions. No installed resources were edited. These
structural/conversion tests do not prove game safety or the Rhen Var crash cause.

### Texture Editor audit — implemented and verified 2026-12-08

The existing SDK could preserve original TPC bytes but lacked complete editable
mip/cube transport and an encoder. Added transactional TextureDocument editing,
bounded PC TPC/DDS decoding/encoding, basic DXT compression, image exchange,
alpha-aware mip filtering, TXI scalar editing, histogram queries and batch conversion.
The form and Model/Module/Area handoffs now use these services; seven examples added.

Stock tests exposed missing texture-pack lookup and browser indexing; both now
honour the configured texture directory. Integration tests also caught BMP alpha
loss, RGB loss beneath fully transparent pixels during bitmap compositing, stale
compressed caches, and paired-save/export edge cases. Corrections retain original
payloads where possible, preserve lossless pixel data, guard both output paths and
merge image/TXI in one containing-document transaction. TXI-only JPEG edits retain
the original image bytes; Save As registers both package files.

Evidence: 123 checks on each architecture; real K2 cube/wall resources unchanged;
paired saves, backups, rollback, inventory registration and actual host dialogs;
Debug/Release builds, 321 SDK regressions each, four compatibility checks and six
affected form regressions. DXT is lossy; unsupported frame-packed/platform layouts
fail explicitly. No game/mod resource was changed, and combat remains unverified.

### Creature Editor audit — implemented and verified 2026-12-08

The designer was a shell. All tabs, commands and related-editor routes now use SDK
transactions and the shared session/save workflow. Added CreatureEditing and
CreatureReferences, plus eight FunctionLibrary examples. These APIs preserve full
records and translations instead of calling the legacy UTC editor's list rebuilders,
which can drop extra fields. Class moves carry their powers; inventory copies retain
nested data and use free positions. Legacy list-rebuilding methods are unchanged;
the preservation-aware API is the supported desktop path.

Corrected the misleading Immortal label to Minimum 1 HP and distinguished base skill
totals from game-calculated totals. Added typed validation, readable table/TLK choices,
reference and equipment checks, bounded resource lookup, portrait/static model preview,
and real Module/Area saves. GFF saves now reject changed external sources and unsafe
copy-only overwrites of the open source. Malformed loads retain the previous document.

Evidence: 97 checks per architecture; six stock K2 creatures preserved; real droid
and humanoid geometry; Main/Module/Area handoffs; Debug/Release builds; 321 SDK
assertions per architecture; four compatibility checks; GFF/Main/Save As/Open Resource/
Module/Area regressions. The old browser test expected UTC in the generic GFF Editor;
it now tests .gff, with UTC covered by the dedicated handoff test. No installed game
resource was changed. Combat/runtime behaviour and dynamic script dependencies remain
outside these editor tests.

### Item Editor audit — implemented and verified 2026-12-08

Connected all designer tabs and toolbar/context commands through SDK transactions,
including pending property edits, second parameters, translations and container
saves. Added ItemEditing/ItemReferences and eight FunctionLibrary examples. Complete
property records and custom nested data are preserved; the legacy clsUTIEditor
list-rebuilding writer is unchanged and avoided by the desktop path.

Corrected misleading effective-statistics/upgrade assumptions: show stored values
and definition cells, retain per-property UpgradeType, and distinguish conditional
upgrades from installed effects. Stock testing caught and fixed a false missing-row
warning for cost-table zero, which has no value table. Added numeric-ID validation,
real icon/model preview and related-editor handoffs. Malformed localized/base-item
fields fail preflight; invalid drafts remain visible instead of being discarded.

Evidence: 97 assertions per architecture, four stock K2 items unchanged, all eight
tabs reviewed, actual Module/Area saves with parent undo, all four Desktop builds,
321 SDK regressions per architecture, four compatibility checks and affected
Creature/Main/Module/Area/Save As/Open Resource regressions. Combat, pricing and
runtime upgrade activation remain outside editor validation.

### Placeable Editor audit — implemented and verified 2026-12-08

Connected all eleven designer tabs, commands and UTP routes through SDK transactions.
Added PlaceableEditing for complete inventory-record preservation and support for
K2's OnFailToOpen event in the desktop transaction API. KeyName remains an item tag,
while sound appearance is derived from placeables.2da. New NSS scripts are saved
before event assignment. Legacy inventory reconstruction remains unchanged and is
not used by the form. Eight FunctionLibrary examples cover the new workflows.

Added ModelThumbnailRenderer for actual bounded geometry/texture preview with depth,
alpha cutoff, wireframe, grid, axes and bounds. Fixed three designer property grids
whose suspended layout left them at their default size. Read-only inventory records
remain inspectable. Tests cover invalid drafts, backups, cancellation, external
changes, parent undo, missing references and preservation of unknown nested data.

Evidence: 101 assertions per architecture; six stock K2 placeables untouched; all
eleven tabs reviewed; real textured broken-droid geometry; all four Desktop builds;
321 SDK regressions each; four compatibility checks; Item/Main/Module/Area/Save As/
Open Resource regressions. Runtime traps, locks, script execution, inventory
generation and combat still require in-game testing.

### Door Editor audit — implemented and verified 2026-12-08

Connected all ten tabs, fourteen events and UTD routes. Added DoorEditing and bounded
DoorInstanceLookup with eight FunctionLibrary examples. GenericType selects the model;
legacy Appearance remains an independent DWORD. KeyName is an item tag. Template
edits preserve field types, unknown data and translations. New scripts save before
assignment; failed drafts and cancelled saves retain the current work.

Transitions stay in GIT placements. Open Area selects the matching instance, and
nested Module/Area saves have independent parent undo. Preview uses actual textured
geometry and door walkmeshes. Validation explains that stock script-controlled lock,
key and HP combinations do not alone demonstrate runtime faults. Corrected a clipped
button label and designer spelling. No installed game/mod files were changed.

Evidence: 106 assertions per architecture, six untouched stock K2 doors, all ten tabs
reviewed, actual engine-room model/DWK resolution, all four Desktop builds, 321 SDK
assertions each, four compatibility checks and Placeable/Main/Module/Area/Save As/
Open Resource regressions. Runtime door scripts and combat require game testing.

### Merchant Editor audit — implemented and verified 2026-12-08

Connected all seven tabs and UTM routes. Added MerchantEditing for preserving stock
transactions and MerchantPriceEstimate for full-DWORD percentage estimates; eight
FunctionLibrary examples demonstrate the workflows. UTM uses ResRef, not TemplateResRef.
Infinite flags, reserved trade bits, translations, custom nested fields and original
coordinate-label casing are retained. The desktop avoids legacy list reconstruction.

Pricing controls preserve signed values. Trade labels state the merchant's direction
relative to the player. The calculator is explicitly an estimate; inventory shows
stored UTI Cost rather than claiming an effective price. Item icons, related editors,
OnOpenStore, pending drafts, validation and parent-buffer saves are connected.

Evidence: 103 assertions each on x86/x64; six stock K2 merchants unchanged; absent and
existing Infinite flags retained during reference-only edits; all seven tabs reviewed;
all four Desktop builds; 321 SDK assertions each; four compatibility checks; affected
Door/Item/Main/Module/Area/Save As/Open Resource regressions. Runtime-generated stock,
script effects and final in-game prices are outside these editor tests.

### Journal Editor audit — implemented and verified 2026-12-08

Connected six tabs, inspectors, diagnostics and Main/Module/Area routes. Added
JournalEditing and JournalReferences plus eight FunctionLibrary examples. Quest
copies retain complete entry graphs; sorting retains IDs; translation edits retain
other languages; raw XP fractions survive unrelated edits. Save, cancel, external
change checks and one parent undo are connected. Save-game JNL has a distinct schema.

Testing fixed malformed-dialogue scan failures, stale reference rows after changing
quests, failed-navigation selection state and failed-game-change selector state.
The preview includes language and gender. Limited reference scans identify literal
NSS calls and explicit DLG fields; compiled scripts and dynamic expressions are
reported as coverage gaps, not interpreted as an absence of references.

Evidence: 100 assertions each on x86/x64, unchanged stock K2 global.jrl (117 quests,
728 entries), six tab layouts reviewed, four Desktop builds, 321 SDK assertions each,
four compatibility checks and Merchant/Dialogue/Main/Module/Area/Save As/Open Resource
regressions. Runtime quest logic and XP awards are not established by these tests.


### Find audit — implemented and verified 2026-12-09

Connected every Find control and scope to ResourceContentSearch, with open-buffer
snapshots, typed content categories, bounded regex, cancellation, history, result
commands and XML/CSV/text reports. Added seven FunctionLibrary examples and a bounded
resource-reader overload that checks resolved BIF length before allocating payloads.
Names/metadata remain searchable when binary content cannot be decoded as text.

Testing fixed an empty Texture window being treated as a document, stale async
results after game/project changes, exact StringRef matching against the -1 sentinel,
project game context being confused with the browser game, and overlapping directory
results. Directory enumeration reuses cached file metadata. The designer's preview
height and bottom command placement were corrected.

A Talk Table regression exposed its old filter excluding dedicated GFF editors.
Shared GFF classification now includes UTC/UTI/UTP/UTD/UTM/JRL/DLG/ARE/GFF; the expanded
reference-search test passes on x86 and x64.

Evidence: 97 Find assertions each on x86/x64, real K2 catalog/payload checks, four
Desktop builds, 321 SDK assertions each, four compatibility checks and affected
Journal/Script/Main/Module/Area/2DA/Talk Table/Save As/Open Resource regressions.
No installed game assets were changed. Binary content is not interpreted as text;
Open Result opens the resource and leaves the exact match address in the preview.

### Desktop form 24 — Search Resources (completed 2026-12-09)

Added SDK ResourceDiscovery and connected the form's twelve source categories,
name/type/matching options, archive results, cancellation, history, metadata details,
opening, extraction, project copy, location/clipboard and XML/CSV/text export.
Six FunctionLibrary examples accompany the SDK API. Discovery avoids payload reads;
later reads are bounded and reject source metadata changes. Duplicate handling is
explicit and does not claim to reproduce engine precedence.

Tests verified all source categories in isolated fixtures, flat-name extraction
conflicts, protected installed paths, manifest registration, stale search contexts,
changed files and actual K2 KEY/BIF reads. The details area and Stop control were
corrected during testing. Evidence: 94 assertions each x86/x64, all four Desktop
builds, 321 SDK assertions each, four compatibility checks, plus Find 97/Main 50/
Open Resource 27 regressions. No installed game resources were changed.

### Desktop form 25 — Import Resources (completed 2026-12-09)

Connected queue controls, source/destination browsing, drag/drop, validation,
directory organization, archive import, conflicts, replacement review, backups,
manifest registration and cancellation. Added ResourceImportService and seven
FunctionLibrary examples. Plans prepare complete bytes without writing, detect
changed sources/destinations and restore partial writes on cancellation/failure
when no external edit intervenes. Unknown archive entries are preserved.

Testing verified all conflict policies, byte preservation, canonical project
manifest hashes, protected game paths, rollback and external-edit preservation.
Fixed directory-add previews, stale-context status, mandatory game-backup display
and the designer's small queue/log areas. Evidence: 83 assertions each x86/x64,
four Desktop builds, 321 SDK checks each, four compatibility checks and Search
Resources 94. No installed game files changed. Validation reports coverage limits;
filename renaming does not rewrite references, and rollback may leave backups/empty
directories.

### Desktop form 26 — Extract Resources (completed 2026-12-09)

Added resource extraction catalogs, prepared extraction plans and seven function
examples. Connected configured/external/project source browsing, filters, queue
commands, validation, read-only opening, properties, clipboard, conflict review,
backups, inventory/log output, output opening and cancellation. Extracted bytes
are preserved and inventories record source provenance and SHA-256.

Known dependency closure supports explicit GFF script/conversation/item/placement
references; missing dependencies and dynamic/model/texture limits are reported.
Reused the import transaction for bounded publication, stale-source checks and
rollback. Testing fixed Collapse All losing selection, right-click source targeting,
invisible properties output and unknown external game identity handling.

Evidence: 84 assertions each x86/x64, real K2 KEY/BIF reads, four Desktop builds,
321 SDK checks each, four compatibility checks and Import 83/Search 94/Main 50/
Module 111 regressions. No installed game assets changed. Broad directory catalogs
report limits; extraction inventories are distinct from a project's mod.xml.

### Desktop form 27 — Archive Manager (completed 2026-12-09)

Connected every archive operation, resource filters/properties, embedded editor
saves, extraction, validation coverage, pending changes and output controls.
Main now includes this tool in document Save/Undo/Redo/Find tracking. KEY/BIF are
read-only indexes; ERF/SAV/HAK routing opens Archive Manager.

SDK additions expose actual offsets/IDs, pending change records, selective revert,
undoable rebuild and extraction from unsaved buffers. Saving a loaded archive now
rejects an externally changed/deleted source. Eight function examples demonstrate
the APIs. Tests verify exact original restoration, unknown resource preservation,
repeated embedded saves, stale callbacks, protected writes and cancellation rollback.

Evidence: 102 assertions each x86/x64, four Desktop builds, 321 SDK checks each,
four compatibility checks and Main 50/Find 97/Extract 84/Module 111 regressions.
Real K2 RIM/KEY/BIF data was read without modification. Validation coverage remains
explicit; resource renames do not rewrite references and rebuild can omit padding.

### Desktop form 28 — Resource Converter (completed 2026-12-09)

Connected queue management, format/game choices, read-only source opening,
properties, model process settings, XML presets, output options, replacement review,
reports and cancellation. Increased the designer's queue/results area. The new
ResourceConversionService exposes 30 codec targets and eight function examples.

Prepared conversion includes companions, detects source/destination conflicts,
backs up replacements and rolls back partial publication. Output reports record
coverage and SHA-256 hashes for primary and companion files. Testing confirmed
that companion conflicts publish no orphan texture, and fixed cancelled operations
remaining labelled Preparing. TLK newline checks compare to the existing SDK source
normalization rather than assuming literal input CRLF.

Evidence: 104 assertions each x86/x64, four Desktop builds, 321 SDK checks each,
four compatibility checks, Main 50/Import 83/Archive 102/Texture 123 regressions.
Real K2 table round trips and real MDLOps compile/decompile passed. Installed game
assets were not modified. Cross-game semantic remapping is rejected; audio unwrap,
walkmesh ASCII and preview glTF have explicit conversion limits. Model diagnostics
may remain after cancellation, while destination assets use rollback.

### Desktop form 29 — Script Compiler (completed 2026-12-09)

Connected compiler profile selection, queue/include management, build options,
progress/cancel, diagnostics, source navigation, clipboard and reports. Added batch
source resolution and compilation services with eight function examples. Prepared
NCS/NDB outputs detect stale sources, require replacement review, create backups and
roll back failed publication. Tests fixed navigation opening stale source tabs or
showing unsaved editor content against diagnostics from a different build snapshot.

Evidence: 79 assertions each x86/x64, four Desktop builds, 321 SDK checks each,
four compatibility checks, Main 50 and Script Editor 87 regressions. The process
runner uses a controlled fixture; actual K2 definitions are read from KEY/BIF.
Real NSS compilation requires a configured external compiler. No installed assets
were modified.

### Desktop form 30 — Resource Validator (completed 2026-12-09)

Replaced unimplemented designer rule claims with SDK-backed check groups and wired
queue/scope/profile/options, validation, dependency lookup, findings, summaries,
read-only opening, reports, clipboard and cancellation. Added bounded validation
and resolver APIs with seven function examples. Reports distinguish failures from
checks not performed and retain source SHA-256 provenance.

Testing covered stale findings and confirmed explicit revalidation recaptures changed
sources. Report/log outputs protect inspected resources and resolved dependencies.
Evidence: 80 assertions each x86/x64, four Desktop builds, 321 SDK checks each,
four compatibility checks and Main 50 regression. Actual K2 module/KEY/BIF reads
left installed assets unchanged. Runtime combat and unimplemented semantic checks
remain explicitly outside validation coverage.

### Desktop form 31 — Developer Terminal (completed 2026-12-09)

Built the empty form into a live SDK terminal with owned/attached sessions, endpoint
discovery, command input/output, history/draft restoration, XML colours, help,
clipboard and backed-up log saves. Added shared palette/history APIs and four
function examples; existing console colours now use the same SDK XML parser.

Testing caught an uninitialized default adapter when invalid XML triggered startup
fallback. Fixed it and added a permanent regression check. Stop Waiting reports
unknown outcomes after submission; attached processes are never disposed by this
window and no commands are automatically retried.

Evidence: 48 assertions each x86/x64 with actual terminal processes, four Desktop
and four Terminal builds, 322 SDK checks each, four compatibility checks, six
console theme/native-colour tests and Main 50 regression. No installed assets changed.

### Desktop form 32 — SDK Diagnostics (completed 2026-12-09)

Connected inventory, check categories/reruns, filters, properties, exception detail,
performance timer, cancellation and all five advertised report formats. Added
SdkDiagnosticsService with actual process/API observations, fourteen bounded smoke
checks and six function examples. API inventory and optional installation absence
are labelled separately from test results. No external host/game is launched.

Evidence: 67 assertions each x86/x64, four Desktop builds, 322 SDK checks each,
four compatibility checks and actual K2 installation path inspection. Verified
HTML escaping, report coverage, exception preservation, hidden-window timer stop,
context-change cancellation and read-only operation. Installed assets were unchanged.

### Desktop form 33 — Options (completed 2026-12-09)

Connected preferences to actual host/SDK consumers and added validated XML with
stale-write checks, transactional compiler/palette updates, backups and draft-only
Import/Defaults. Added opt-in persistent terminal history, command suggestions,
configurable index caching and bounded source-colour spans, with ten SDK examples.

Testing found and fixed three regressions before completion: retained the existing
three-argument ResourceBrowser.Load API, ignored formatting-only RichEdit events
when marking documents dirty, and preserved import's Ask conflict default.
Evidence: 55 checks each x86/x64; four Desktop builds; SDK 322 each; compatibility 4;
Main 50, Script 83, Import 83 and real-terminal 47 regressions. No game writes.

Feature requests still needing their own designs: document recovery/autosave and
workspace restoration; automatic updates; authenticated network MCP transports and
server lifecycle; defined experimental/compatibility modes. The original designer
advertised these without implementations. Options now states their actual status
and does not save ineffective flags. These are not claimed as implemented features.

### Desktop form 34 — Documentation (completed 2026-12-09)

Connected real packaged/local guides, index/search/history/references/bookmarks,
zoom/find/copy/export/print preview, cancellation, and explicit repository links.
Added bounded immutable DocumentationCatalog snapshots and transactional bookmark
XML, with six function examples. Malformed bookmark files remain untouched and do
not prevent guide reading. Fixed bookmark toolbar enabled-state wiring found by tests.
Evidence: 53 assertions each x86/x64, four Desktop builds, SDK 322 each and compatibility
4. Guide rendering/pagination was inspected without sending printer jobs or issues.

### Desktop form 35 — SDK Reference (completed 2026-12-09)

Connected metadata/XML browsing, public/inherited/obsolete filters, member tabs,
source examples, history/search, five exports, source lookup and Documentation.
Added isolated reflection-only SdkReferenceCatalog and actual FunctionExampleCatalog,
with four function examples. Inspection domains unload and do not execute inspected
assembly code. Fixed private-setter visibility, JSON export wiring and selection
retention during metadata option reload. Source examples ship with Desktop builds.
Evidence: 48 assertions each x86/x64, four Desktop builds, SDK 322 each and compatibility
4. Compiler fixtures verify metadata IDs, no constructor/attribute execution and no
retained file locks; actual SDK/example content is also exercised.


### Desktop form 36: GitHub Repository — implemented and tested

Connected every repository tab/action to a bounded public SDK client. Malformed JSON
initially escaped the per-section error handler; the test exposed it and the handler
now preserves successful sections. Verified 59 assertions per architecture, all four
Desktop configurations, SDK 322 per architecture and compatibility 4. A live .NET 4.8
SDK metadata request succeeded. Authenticated/private repositories, full pagination,
issue submission and automatic installation are not implemented or presented as such.


### Desktop form 37: About — implemented and tested

Replaced static version/framework placeholders with SDK-captured assembly and runtime
information. Packaged the actual licence/notices and preserved unknown attribution
facts, with bounded UTF-8 reads and source hashes. Wired every tab, copy/save, notice,
refresh, documentation and project-link action. Added capture/export/attribution
FunctionLibrary examples. Forty assertions pass on each architecture.

The sequential 37-form pass is complete. Final complete solution builds pass for
Debug/Release x86/x64; SDK 322 each; compatibility 4; Main 50, Reference 48 and GitHub
59 final regression checks each. See OdysseyDesktop/FORM_INTEGRATION.md for actual
capabilities and limits. This does not establish a Rhen Var crash fix or implement the
future recovery, network MCP and automatic-installation features recorded above.
