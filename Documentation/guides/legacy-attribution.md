# KotOR Tool research references and historical credits

Reviewed on 2026-12-09. The distributable summary is in
[THIRD-PARTY-NOTICES.md](../../THIRD-PARTY-NOTICES.md).

## Development history and scope

LordVaderCW reports that some initial Odyssey SDK C# implementations were developed
after studying KotOR Tool to understand its functions and behaviour, and describes
that study as fair dealing. This records the maintainer's account of the development
process; it is not a legal determination about an exception or a licence grant.
The comparison below records functional relationships and retained credits. It
does not certify either literal copying or the absence of copied expression.

The supplied reference was examined read-only at:

```text
P:\OAI\Agent\Codex\Source\KotOR Tool (2026)\kotor_tool
```

Its repository is [LordVaderCW/KoTOR_Tool](https://github.com/LordVaderCW/KoTOR_Tool),
at local HEAD [`7a0ccc584fc8ae2c4736de51e68457572ea30029`](https://github.com/LordVaderCW/KoTOR_Tool/tree/7a0ccc584fc8ae2c4736de51e68457572ea30029),
dated 2026-11-28. Its README identifies restoration version **v1.0.3.5a**.
The examined classes, About designer and DLLs had no reported local changes; other
working-tree changes existed and were left untouched. This is a restored source
tree containing both recovered legacy code and later restoration work, not an
untouched 2000s source release. The original version used for each early Odyssey
function is not recorded.

A filename inventory found 64 same-name VB/C# file pairs, including duplicate
legacy paths. That inventory was used to select references, not as a similarity
score or a finding that 64 files were copied. Representative implementations,
explicit source comments, map credits and binary metadata were then inspected.

## Functional correlations examined

Reference paths below are relative to `kotor_tool`; Odyssey paths are relative to
`Odyssey/Classes/Systems`. These are research-reference acknowledgements unless a
row explicitly identifies a retained binary or data credit.

| Area | KotOR Tool reference | Odyssey implementation | Observed relationship |
| --- | --- | --- | --- |
| Binary 2DA | `Classes/2DASystem/cls2DA.vb` | `FileFormats/cls2DA.cs` | `CreateDataTable`, row/column access and `GetIndiceData`; both traverse column names, row labels, cell offsets and the string data. The C# reader uses different integer-reading expressions and typed storage. |
| ERF archives | `Classes/ERFSystem/clsERF.vb` | `FileFormats/clsERF.cs` | Archive keys/resources, localized descriptions, lookup and extraction; Odyssey explicitly preserves the legacy ERF/HAK string-terminator convention and documents corrections to the earlier VB behaviour. |
| BIF resources | `Classes/BIFFSystem/BIFFArchive.vb` | `FileFormats/clsBIFF.cs` | BIF resource-ID lookup and extraction. The C# reader uses explicit signatures, bounds and disposal handling. Shared format layouts alone do not identify an individual author. |
| GFF resources | `Classes/GFFSystem/clsGFF.vb` | `FileFormats/clsGFF.cs` | Struct/field traversal, byte/stream parsing and text/RTF presentation. Fred Tetra is credited for the reference tool; BioWare is credited for the underlying format documentation. |
| Talk tables | `Classes/DLGSystem/clsDialogTlk.vb` | `Dialogue/clsDialogTlk.cs` | StringRef-based text, sound references/lengths, talk-entry lists and serialization. The C# implementation adds validation and stream/lifetime handling. |
| Sound sets | `Classes/SoundSystem/clsSSF.vb` | `SoundSystem/SoundSets/clsSSF.cs` | Sound-set references and writing; the C# file explicitly describes compatibility with the VB indexed `RefArray` property. |
| Wrapped game audio | `WinForms/frmMain.vb`, `GetKotorSoundInfo` | `SoundSystem/Resources/clsSoundFormatInspector.cs` | RIFF/WAVE chunk inspection and MPEG identification. Odyssey explicitly retains the old MPEG version/layer description convention. |
| Texture inspection | `Classes/ImageSystem/clsTPCSystem.vb` | `FileFormats/Media/clsTPCSystem.cs`, `clsDXTSystem.cs` | TPC mip handling and texture decoding serve corresponding purposes. The reference calls `TpcTool`; Odyssey has a managed DXT decoder. This comparison does not establish that Eiz wrote Odyssey's decoder. |
| Map metadata | `Classes/MAPSystem/clsMapInfoCreator.vb` | `MapSystem/clsMapInfoCreator.cs` | Explicitly retained map assembly/calibration credits, map identifiers and calibration data. These data credits are more specific than a general functional resemblance; see the table below. |
| Audio runtime | `Lib/FMODCL.dll`, `fmodex.dll` | `Odyssey/FMODCL.dll`, `Odyssey/fmodex.dll` | The DLL pairs are byte-for-byte identical. They are retained dependencies, not newly implemented C# source. |

## FMOD and the retained VB wrapper

**Audio engine: FMOD Ex by Firelight Technologies Pty Ltd.**
The actual supplied binary names the product **FMOD Ex**, rather than FMODX.

LordVaderCW identifies `FMODCL.dll` as Fred Tetra's VB wrapper for FMOD Ex,
retained pending a planned C# replacement. Its embedded metadata independently
identifies a KotOR Tool component but does not contain Fred Tetra's name; the
individual wrapper-author attribution therefore records the maintainer's supplied
provenance. No original wrapper source or separate historic licence was located.

| SDK binary | File version | Product / company | Embedded copyright | Bytes |
| --- | --- | --- | --- | ---: |
| `Odyssey/FMODCL.dll` | `1.0.2118.32981` | KotOR Tool / SCM | `(C) 2003-2005 TALII` | 86,016 |
| `Odyssey/fmodex.dll` | `4.1.5` | FMOD Ex / Firelight Technologies | `Copyright © Firelight Technologies 2005` | 241,152 |

SHA-256 identities, also matching the corresponding local KotOR Tool files:

```text
FMODCL.dll  DFCC2A6C73960C972CBC99D4078E73AEE63CEE4A0F9EB1F30D5FD153F87C76D3
fmodex.dll  A3EF6760472BF637BD31FA895F59073F1063FADF4823ADD94FE10F742B099241
```

`AudioPlaybackBackend.cs` consumes the wrapper's `FMOD` namespace. The project
references `FMODCL.dll` and packages the native `fmodex.dll` for x86. Existing
copyright strings are retained exactly; SCM and TALII are not expanded into an
unverified individual or organisation name.

Firelight's [current legal information](https://www.fmod.com/legal) covers FMOD
products and provides a present-day vendor reference. It is not evidence of the
licence supplied with these particular 2005 files. The original applicable
licence/redistribution notices for these exact DLLs remain unlocated. Odyssey's
GPL notice does not relicense either binary.

## Credits reasonably supported by the evidence

### Fred Tetra: original KotOR Tool

Fred Tetra's [release thread](https://lucasforumsarchive.com/thread/121572-kotor-tool-v10221016738-2006-1-19-1238)
begins on 2004-01-19. In post #6 on 2004-01-20 he identifies the implementation as
VB.NET. His [preserved readme](https://deadlystream.com/files/file/280-kotor-tool/)
describes the tool's origins in 2DA/script work and its resource-editing functions.
The tool therefore predates 2005; the local binary notice spans 2003–2005, while
the reviewed public release evidence directly establishes January 2004.

Credit Fred Tetra for the original tool and the studied legacy behaviour.
Credit LordVaderCW separately for the 2026 restoration/source repair and Odyssey
development. The local `Licence.txt` is headed **Modified MIT / Source-Available
Preservation Licence**; it is a restoration-project document, not the standard
MIT text or proof of Fred Tetra's original licensing terms.

### Retained map assembly and calibration

Both inspected `clsMapInfoCreator` implementations record:

| Map identifiers | Assembly credit | Calibration credit |
| --- | --- | --- |
| `201tel`, `203tel`, `204tel`, `207tel`, `208tel` | T7Nowhere | Fred Tetra |
| `502ond` (Onderon Merchant Quarter) | Gsccc | Fred Tetra |
| Other default entries in the inspected creator | Fred Tetra | Fred Tetra |

Fred's [2005-09-10 post #1425](https://lucasforumsarchive.com/thread/121572/page/29)
credits T7nowhere's Telos model assembly. On the same page, post #1426, shown under
Doc Valentine and signed Gsccc, reports supplying `502OND`; Fred acknowledges it
in #1427. The post mentions additional Telos maps; only the entries actually
credited to T7Nowhere in Odyssey are listed above.

[ChAiNz.2da's 2005-10-07 post #1525](https://lucasforumsarchive.com/thread/121572/page/31)
documents hosting/distribution of maps and MapInfo updates. That supports a
community distribution credit, not replacing the recorded assembly or calibration
credits with ChAiNz.2da's name.

### Eiz: historical texture tools

The restored `WinForms/frmAbout.Designer.vb` explicitly credits **Eiz** for KotOR
Tool's DXT1/5 converter code. The contemporary [community tool index](https://lucasforumsarchive.com/thread/122049-list-of-downloads-tools-and-mods)
also credits Eiz for `Tpc2Tga`, RIM Extractor and RIM Builder. The About entry is
evidence from the supplied restoration; the index corroborates Eiz's historical
tools, not authorship of every later decoder or RIM implementation.

Retain Eiz's historical contribution credit. No matching original Eiz source,
licence or commit-level relationship to Odyssey's managed DXT code was established.

### BioWare: file formats and specifications

The original [ERF specification](https://github.com/xoreos/xoreos-docs/blob/master/specs/bioware/ERF_Format.pdf)
and [text 2DA specification](https://github.com/xoreos/xoreos-docs/blob/master/specs/bioware/2DA_Format.pdf),
preserved by xoreos, identify **BioWare Corp.** The inspected PDFs' creation metadata
dates are 2003-08-13 and 2003-07-02 respectively. The text 2DA document is not a
specification for KotOR's binary 2DA V2.b layout. The PDF author metadata says only
`jeff`, which is insufficient to identify a particular person.

Odyssey's `cls2DATextSerializer.cs` already cites the text 2DA document. Credit
BioWare for the formats/specifications without presenting BioWare as the author
of Odyssey's C# code. The retained ERF credit has been clarified accordingly.

### External tools supported by Odyssey

These are credits for separately supplied tools or their history, not claims that
their implementations are included in Odyssey's own C# classes. Credit the actual
installed tool version when distributing an optional plugin.

- **MDLOps:** Chuck Chargin Jr. (**cchargin**) is named in the 2004 copyright line;
  JdNoa is credited for changes during November 2006–May 2007. Later credits are
  VarsityPuppet and Fair Strides (2016), and ndix UR (2016–2018). The
  [upstream source header](https://github.com/ndixUR/mdlops/blob/7e40846d36acb5118e2e9feb2fd53620c29be540/mdlops.pl#L4)
  supplies these roles/dates and states GPL version 2 or later. Odyssey's
  `clsInstallPlugin.WriteMDLOpsPluginXml` already retains the contributor names.
- **DeNCS:** JdNoa (script decompiler) and Dashus (GUI) are the original developers;
  th3w1zard1 is identified as the current maintainer in the inspected
  [upstream README](https://github.com/KotORPublicDomain/DeNCS/blob/1f87a47fdb93b19a560d07415b025d415a4905d2/README.md#L172).
  Odyssey's `WriteDeNCSPluginXml` retains all three names. This maintainer credit
  is separate from the original developers' roles.
- **NWScript compiler history:** Torlack created the NWN compiler; HazardX's
  [own 2004-01-01 announcement](https://www.lucasforumsarchive.com/user/104805)
  identifies his KotOR port. His [download page](https://hazardx.com/files/kotor_script_compiler-37)
  confirms author and date. Odyssey accepts external compiler profiles and checks
  for compiler utilities in some plugin packages; this does not establish that
  every `nwnnsscomp` variant has the same contributors. No particular variant is
  assigned additional authors without its own evidence.

### Historic support acknowledgements

The restored About form thanks **Achilles, illuzion69, CDRSeadog, Darth333,
death_disco, ChAiNz.2da, Guardian Archon, Gsccc and Uchiha Itachi** for support.
Preserve this as a KotOR Tool community acknowledgement. It does not attribute
specific SDK functions or source ownership to each person.

## Remaining provenance limits

- The original licence accompanying the exact FMODCL/native FMOD binaries was not
  supplied in this checkout or recovered by this search.
- The reference is a later restoration. Original source revisions and per-function
  authorship are not recoverable merely from similar names, algorithms or layouts.
- Eiz's original converter source/licence and an exact relationship to Odyssey's
  managed decoder remain unverified.
- No source/binary was imported from the research tree as part of this attribution
  update. Existing Odyssey runtime behaviour and map values were left intact.

Research inventories, binary metadata and downloaded references are kept under
the ignored `Build/Diagnostics/Attribution/KotOR-Tool` directory. The public links,
pinned reference revision, file identities and findings above are the durable
record included with this source checkout.
