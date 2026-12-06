# Resource and mod diagnostics

The `Odyssey.Classes.Systems.Diagnostics` APIs inspect bytes without changing assets.
Each `DiagnosticReport` lists checks performed, structural errors, warnings,
informational `Notes`, and `SkippedChecks` with reasons.
`Passed` means no reported errors; unresolved dependencies or unsupported checks
can remain. Detailed errors and warnings are capped at 100 each. Reports do not
establish engine compatibility or diagnose a gameplay crash.

## Terminal commands

```text
inspect header "creature.utc"
inspect headers "example.mod"
inspect headers "example.mod" --details
inspect walkmesh "room.wok" 9
game set 2 "H:\Games\KotOR II"
inspect mod "example.mod"
inspect ncs "spawn.ncs"
inspect ncs "spawn.ncs" disassemble
```

`header` compares known signatures/versions with the filename extension and
reports embedded MDL names and GFF `TemplateResRef` differences. `headers` applies
it to each archive entry. By default, both commands show actionable findings and
coverage totals. Name warnings identify the internal name and filename and explain
what to review before changing them. `--details` also displays each resource's
first eight bytes as ASCII and hex and its individual check results.
Files the header checker cannot validate are grouped by extension, with one
plain-language reason per format. They are counted as **not checked**, not passed
or faulty. API consumers should display `SkippedChecks` and `Notes` as well as
errors and warnings; unsupported formats no longer produce warnings just because
the header check cannot inspect them.

ERF-family extensions need not equal the header tag: game saves can legitimately
contain a `MOD V1.0` header. Unknown/headerless formats such as MDX, TGA and TXI
remain explicitly unverified. Embedded-name differences are review warnings;
the inspector never renames files or treats them as proven crash causes.

`walkmesh` inspects original binary arrays for adjacency bounds and reciprocity,
matching edge geometry, boundary coverage, perimeter endpoints, and AABB graph,
bounds and face references. Its optional argument is the layout's room count for
transition-index checks. It does not validate routes across rooms or simulate
pathfinding. A missing AABB tree is reported as unverified. Geometry-only loading
and existing export behavior in `clsBWM` are unchanged; use this explicit diagnostic
when checking an original WOK. Surface-table ordering, normals and plane equations
are outside this command's current checks. Inputs are limited to 64 MiB.

`mod` uses the active game and resolves explicit GFF script, conversation and item
references against installation Override, the selected module, then KEY/BIF.
This diagnostic always includes installation Override, independently of the host's
`bUseOverrideFiles` preference. It reports resource provenance and uses actual
`appearance.2da` and `soundset.2da` row labels, including sparse labels. GIT placements
distinguish initially placed templates from templates whose dynamic use is unknown.
Other installed RIM/MOD catalogues supply provenance only; their scripts are not
made globally available. Matching stock KEY/RIM creature values are reported for
comparison. Runtime-created objects, dynamic references, additional packages,
Steam Workshop load order and complete dialogue/script execution paths are not inferred.

`ncs` checks the NCS signature/version, declared size, supported instruction
boundaries and branch destinations. With an active installation, action names
come from that game's `nwscript.nss`; otherwise action IDs remain numeric.
`disassemble` prints the inspected instructions. Unsupported opcodes/constants
and truncated operands stop inspection with an error; trailing data is reported.
This does not validate stack semantics, all operand-type combinations, or runtime
behavior. It neither executes scripts nor replaces the decompiler plugin interface.
Limits: 16 MiB of NCS data and one million instructions.

Structural errors return a nonzero terminal result. Dependency and embedded-name
warnings remain warnings so automation can distinguish them from invalid data.

## Managed API

```csharp
DiagnosticReport header = ResourceHeaderInspector.Inspect("creature.utc", bytes);
DiagnosticReport navigation = WalkmeshDiagnostics.Inspect(wokBytes, roomCount);
CompiledScriptInspection script = CompiledScriptInspector.Inspect(ncsBytes, nwscriptText);
DiagnosticReport dependencies = ModDependencyInspector.Inspect(context, 1, modulePath);
```

The last call uses SDK game index **1 for K2**, or **0 for K1**. Pass
`searchOtherModules: false` to skip the optional catalogue provenance scan.

Binary model imports set `ModelDocument.UseExplicitParentLinks` and preserve
`ModelNode.ParentNode` references. `ParentIndex` is recomputed from those identities
during validation, so duplicate display names and node-list reordering cannot
silently choose another parent. External parents and cycles are rejected. Named
ASCII hierarchies retain their existing resolution and ambiguity checks. Consumers
editing a binary hierarchy should update `ParentNode`; changing only `ParentName`
does not change its explicit relationship. Static import limitations still apply.

Format checks were cross-checked with the original diagnostic evidence and the
[PyKotor BWM layout](https://github.com/OldRepublicDevs/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/formats/bwm/io_bwm.py)
and [NCS reader](https://github.com/OldRepublicDevs/PyKotor/blob/master/Libraries/PyKotor/src/pykotor/resource/formats/ncs/io_ncs.py).
Those references describe format structure, not a mod's crash cause.
