# Errors and troubleshooting

| Symptom | Check |
| --- | --- |
| Visual Studio rejects `fmodex.dll` as a reference | It is a native x86 library. Reference the managed `FMODCL.dll`; deploy the native DLL beside the x86 host. |
| FMOD playback fails from x64 | Use an x86 terminal/SDK host. x64 inspection does not imply x64 playback support. |
| Game installation unavailable | Supply the game root containing `chitin.key`, not its `modules` or `Override` folder. |
| Resource lookup returns `null` | Verify the ResRef, type and game index. Check whether the resource belongs to a module archive rather than the global KEY/BIF catalogue. |
| Rewritten archive appears stale | Use the same manager for cache reuse, but call `ClearCache` after replacements that preserve metadata stamps. |
| Localized field is blank or numeric | Supply the matching game's dialogue table and inspect its string references. |
| An editor overwrote its input | File-based editors can retain an editing path. Review `Save` versus `SaveAs`; terminal protection does not apply to direct SDK calls. |
| Map database is not selected | Check XML preference, legacy BFD fallback and any explicitly assigned `MapInfoFilePath`. |
| Unreal cannot start the host | Check packaged dependencies, configured terminal path, .NET Framework 4.8 and whether the package is current. |
| SDK script will not compile | Scripts retain C# 4 syntax. Match the running terminal architecture and use its imported SDK namespaces. |
| Documentation reports a missing contract | The implementation exists but its complete behavioural contract has not yet been authored. Consult source and add verified details. |

Handle argument, I/O and format errors near the host operation that can explain
them to a user. Do not suppress errors by treating every failure as an absent
resource. For batch writes, report which files were already created before a
failure; the SDK does not promise transactional rollback across a batch.

Include the SDK build, host architecture, selected game, resource type and exact
exception when reporting a defect. Reproduce with a copy or synthetic fixture
where possible. Do not include proprietary game data in a public issue unless
you have permission to distribute it.
