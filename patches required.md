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

## Evidence and format references

- Local log: `Build/Diagnostics/RhenVar/terminal.log`.
- Archive inventory and GFF dumps: `Build/Diagnostics/RhenVar/Stage1/`.
- Extracted comparison resources: `Build/Diagnostics/RhenVar/Reference/`.
- Diagnostic scripts: `Inventory.cs`, `AuditAssets.cs`, `DeepAudit.cs`, `PathAudit.cs`, `ScriptAudit.cs`, `VisualAudit.cs`, `FinalConsistencyAudit.cs`, and `StockModelAudit.cs` in the diagnostics directory. The visual diagnostic uses reflection against the current SDK solely to inspect an in-memory projection; it is not a supported public workflow or a production fix.
- Binary pathfinding checks consulted the [PyKotor BWM reader/writer](https://github.com/OldRepublicDevs/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/formats/bwm/io_bwm.py).
- Compiled-script inspection consulted the [PyKotor NCS reader](https://github.com/OldRepublicDevs/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/formats/ncs/io_ncs.py) and [opcode definitions](https://github.com/OldRepublicDevs/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/formats/ncs/ncs_data.py). These format references support parsing, not a claim about the original engine's crash cause.
