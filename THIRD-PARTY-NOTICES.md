# Third-party attribution and missing information

Odyssey's original source and LordVaderCW's contributions are copyright
© 2026 LordVaderCW, licensed under GNU GPL version 3 only. The root `LICENSE`
contains the full licence. This notice does not replace or relicense third-party
material, binaries, trademarks or game assets.

## GhostRigger / Ghost-Studio adaptation

`Odyssey/Classes/Systems/ModelSystem/ASCII/AsciiAnimations.cs` retains its original
attribution to GhostRigger for ASCII animation-block/controller separation and
named-node track matching. Upstream evidence was recovered on 2026-12-09.

- Repository: [CrispyW0nton/Ghost-Studio](https://github.com/CrispyW0nton/Ghost-Studio).
- Verified historical reference: [`6567e088d3d08cc9d291caeda6cd183130710778`](https://github.com/CrispyW0nton/Ghost-Studio/tree/6567e088d3d08cc9d291caeda6cd183130710778), dated 2026-04-10.
- Current reference checked: [`4fad7ac20324a8574438b382990e2733d6d36f19`](https://github.com/CrispyW0nton/Ghost-Studio/tree/4fad7ac20324a8574438b382990e2733d6d36f19), `main` as inspected on 2026-12-09. These are pinned comparison snapshots, not a claim about the original import revision or a release version.
- Upstream copyright notice: `Copyright (c) 2026 GhostRigger Contributors`.
- Upstream licence: MIT. The complete [historical LICENSE](https://github.com/CrispyW0nton/Ghost-Studio/blob/6567e088d3d08cc9d291caeda6cd183130710778/LICENSE), including its game-trademark notice, is reproduced below. The [current LICENSE](https://github.com/CrispyW0nton/Ghost-Studio/blob/4fad7ac20324a8574438b382990e2733d6d36f19/LICENSE) retains the same MIT terms and copyright notice. Commit [`b250baf`](https://github.com/CrispyW0nton/Ghost-Studio/commit/b250baf78bda98b25d21d3ad56740186b8c9fe2c) removed only the trailing game-trademark paragraph and separator on 2026-11-22.

### Adapted portions: source comparison

This mapping records the correspondence found when checking Odyssey's existing
attribution against the historical reference. It identifies the relevant upstream
implementation; it does not establish a line-for-line port or the exact revision
originally consulted.

| Odyssey portion | Corresponding GhostRigger portion at `6567e088` |
| --- | --- |
| `ReadSource`: separate `newanim`/`doneanim` blocks, clip metadata and animation nodes from the model geometry | [`MDLAsciiParser.parse` and `_parse_anim_block`, `src/core/mdl_parser.py`](https://github.com/CrispyW0nton/Ghost-Studio/blob/6567e088d3d08cc9d291caeda6cd183130710778/src/core/mdl_parser.py#L336) |
| `ReadSource` / `ReadTrack`: position, orientation and scale controller keyframe tables associated with the current animation node | [`MDLAsciiParser._parse_node_block` controller-table handling and `_ASCII_CTRL_CMDS`](https://github.com/CrispyW0nton/Ghost-Studio/blob/6567e088d3d08cc9d291caeda6cd183130710778/src/core/mdl_parser.py#L610) |
| `BuildNodeLookup` / `ReadSource`: match animation tracks to model nodes by case-insensitive node name | [`AnimationEngine.__init__` (`_base_nodes`) and `_eval_node`, `src/core/animation_engine.py`](https://github.com/CrispyW0nton/Ghost-Studio/blob/6567e088d3d08cc9d291caeda6cd183130710778/src/core/animation_engine.py#L252) |

Odyssey implements these operations in C# with its own `ModelAnimationClip`,
`ModelAnimationTrack` and node-index representation. The comparison also shows
Odyssey-specific handling such as rejecting ambiguous duplicate node names and
supporting `endlist`-terminated key tables. This attribution does not claim that
all GhostRigger animation features, its renderer or its other dependencies were
ported into this file.

In the current reference, the parser is at `src/core/mdl/mdl_parser.py`; the
inspected animation engine is the packaged Python file at
`native/GhostRigger.Core.Workflow/Python/src/core/animation/animation_engine.py`.

### Confirmed LordVaderCW contributions upstream

GitHub associates the following commits with the `LordVaderCW` account:

- [`bba9b0012bc0a2430d4e162203f9c6c691398a72`](https://github.com/CrispyW0nton/Ghost-Studio/commit/bba9b0012bc0a2430d4e162203f9c6c691398a72), 2026-05-14: changes to `src/core/mdl_parser.py` mark ASCII/UV orientation and correct material-slot handling.
- [`235258306e1fcc5b38c9427b1fbe5691786c9187`](https://github.com/CrispyW0nton/Ghost-Studio/commit/235258306e1fcc5b38c9427b1fbe5691786c9187), 2026-05-21: moves the parser and animation engine into `src/core/mdl/` and `src/core/animation/`, updating imports. This commit is a relocation, not the creation of those implementations.
- [`9c3951bf1e20fffe521bf42d77818011f829458f`](https://github.com/CrispyW0nton/Ghost-Studio/commit/9c3951bf1e20fffe521bf42d77818011f829458f), 2026-05-29: changes `SuperModelResolver` to distinguish K1/K2 in its cache and loading paths.

These are examples, not a complete contributor audit. The animation-block,
controller-table and case-insensitive node-matching mechanisms are already
present at the 2026-04-10 reference, before these particular contributions.
Accordingly, the upstream collective copyright notice remains intact; these
commits do not establish sole authorship of the adapted mechanisms.

**Still unrecorded:** the exact upstream revision originally consulted and a
contemporaneous adaptation diff. Odyssey's first recorded version of this file,
commit `48cc01b4cacbad8f1f613a3cccc2b92f14e32c6d` (2026-12-04), already contains the
GhostRigger attribution without a source revision. The recovered source mapping
above is a retrospective comparison. LordVaderCW's Odyssey contributions remain
under GPL version 3 only; the upstream MIT notice is retained separately.

### Original upstream licence and notice (verbatim)

```text
MIT License

Copyright (c) 2026 GhostRigger Contributors

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

---

Star Wars: Knights of the Old Republic and The Sith Lords are trademarks of
LucasArts / Lucasfilm / Disney. This software is a fan-made modding utility
and is not affiliated with or endorsed by LucasArts, Lucasfilm, Aspyr Media,
or Obsidian Entertainment. Game data files are not included in this repository.
```

## FMOD Ex and Fred Tetra's legacy wrapper

**Audio engine: FMOD Ex by Firelight Technologies Pty Ltd.**

`Odyssey/fmodex.dll` is the native x86 FMOD Ex runtime, version **4.1.5**.
Its embedded notice is `Copyright © Firelight Technologies 2005`.
`Odyssey/FMODCL.dll`, version **1.0.2118.32981**, is the managed wrapper consumed
by the SDK's FMOD playback backend. Its metadata identifies **KotOR Tool**, company
**SCM**, and retains `(C) 2003-2005 TALII`.

LordVaderCW identifies FMODCL as **Fred Tetra's VB wrapper**, retained from KotOR
Tool pending a C# replacement. That individual-author credit is maintainer-supplied
provenance; the binary itself identifies the product and copyright strings above.
Both Odyssey DLLs are byte-for-byte identical to the corresponding files in the
supplied KotOR Tool restoration checkout. Their SHA-256 identities, source paths
and comparison details are recorded in
[the legacy attribution record](Documentation/guides/legacy-attribution.md).

**Missing:** the original applicable licence and redistribution notices for these
exact historical DLLs, and the wrapper's original source/licence. Author/product
identification has been recovered; the licensing gap has not. Firelight's
[current legal information](https://www.fmod.com/legal) is a vendor reference,
not proof of the terms supplied with these 2005 files. Odyssey's GPL notice does
not relicense either dependency.

## KotOR Tool research references and retained credits

**Fred Tetra** created the original KotOR Tool. His
[release thread and VB.NET implementation statement](https://lucasforumsarchive.com/thread/121572-kotor-tool-v10221016738-2006-1-19-1238)
establish its public development by January 2004. LordVaderCW's **2026 restoration,
source repair and Odyssey implementation work** are credited separately.

LordVaderCW reports studying KotOR Tool's functions and behaviour while developing
some initial Odyssey C# implementations, describing that study as fair dealing.
This is a record of the maintainer's development account, not a legal finding.
Observed functional correlations are documented without asserting literal copying
or certifying that no copied expression exists.

The inspected restoration is [LordVaderCW/KoTOR_Tool at
`7a0ccc584fc8ae2c4736de51e68457572ea30029`](https://github.com/LordVaderCW/KoTOR_Tool/tree/7a0ccc584fc8ae2c4736de51e68457572ea30029),
with README version **v1.0.3.5a**. It includes recovered legacy code and later
restoration work. Its `Licence.txt` is a **Modified MIT / Source-Available
Preservation Licence**, not the standard MIT licence or proof of the original
author's terms.

The [detailed attribution record](Documentation/guides/legacy-attribution.md)
maps examined 2DA, ERF, BIF, GFF, TLK, SSF, audio-inspection, texture and map functions
to their reference files. The following specific credits are retained:

| Contributor | Supported contribution and scope |
| --- | --- |
| **Fred Tetra** | Original KotOR Tool and studied legacy behaviour; default map calibration and most assembly credits in `clsMapInfoCreator`; legacy FMOD wrapper attribution supplied by LordVaderCW. |
| **T7Nowhere / T7nowhere** | Assembly credits for `201tel`, `203tel`, `204tel`, `207tel` and `208tel` retained in Odyssey's map data. Fred's [2005-09-10 post #1425](https://lucasforumsarchive.com/thread/121572/page/29) confirms the Telos map work. |
| **Gsccc** | Assembly of `502ond` (Onderon Merchant Quarter), with Fred Tetra credited for calibration. [Posts #1426–1427](https://lucasforumsarchive.com/thread/121572/page/29) corroborate the supplied map; #1426 is displayed under Doc Valentine and signed Gsccc. |
| **Eiz** | The restored KotOR Tool About form credits DXT1/5 converter code. The [contemporary tool index](https://lucasforumsarchive.com/thread/122049-list-of-downloads-tools-and-mods) also credits Eiz's Tpc2Tga and RIM utilities. This is historical reference-tool credit; authorship of Odyssey's managed DXT/RIM implementations has not been established. |
| **ChAiNz.2da** | Historical map/MapInfo hosting and distribution, documented in [2005-10-07 post #1525](https://lucasforumsarchive.com/thread/121572/page/31). This does not replace the maps' assembly/calibration credits. |
| **BioWare Corp.** | Underlying file formats and original [ERF](https://github.com/xoreos/xoreos-docs/blob/master/specs/bioware/ERF_Format.pdf) and [text 2DA](https://github.com/xoreos/xoreos-docs/blob/master/specs/bioware/2DA_Format.pdf) specifications. The ERF source notice distinguishes format credit from authorship of Odyssey's C# implementation. |

The restored About form also acknowledges **Achilles, illuzion69, CDRSeadog,
Darth333, death_disco, ChAiNz.2da, Guardian Archon, Gsccc and Uchiha Itachi** for
support. These are historical KotOR Tool community acknowledgements, not claims
that each person authored SDK source.

**Still unrecorded:** the exact reference revision used for each initial Odyssey
function and the original applicable terms for any retained legacy material.
The retrospective correlation record does not supply those missing facts.
Retained map data and other contributors' work are not reassigned to LordVaderCW
by the Odyssey source-file notices.

## Separately supplied model and script tools

Odyssey supports external tools through plugin descriptors and compiler profiles.
These credits identify those tools and their history; their code is not claimed
as original Odyssey C# code.

- **MDLOps:** **Chuck Chargin Jr. (cchargin)**, original 2004 copyright; **JdNoa**,
  changes in 2006–2007. Later contributors **VarsityPuppet, Fair Strides and ndix UR**
  are retained separately. The [upstream source header](https://github.com/ndixUR/mdlops/blob/7e40846d36acb5118e2e9feb2fd53620c29be540/mdlops.pl#L4)
  identifies the contributors and states GPL version 2 or later. Odyssey's MDLOps
  plugin descriptor already retains their names.
- **DeNCS:** **JdNoa**, original script decompiler; **Dashus**, original GUI;
  **th3w1zard1**, later maintainer, as distinguished in the
  [upstream credits](https://github.com/KotORPublicDomain/DeNCS/blob/1f87a47fdb93b19a560d07415b025d415a4905d2/README.md#L172).
  Odyssey's DeNCS descriptor retains these names.
- **NWScript compiler history:** **Torlack**, original NWN compiler; **HazardX**,
  KotOR port announced in his [2004-01-01 post](https://www.lucasforumsarchive.com/user/104805)
  and [author download page](https://hazardx.com/files/kotor_script_compiler-37).
  This does not assign a contributor list or licence to every later `nwnnsscomp`
  variant that an external compiler profile might invoke.

Preserve the notices supplied with the actual installed tool/package version.
These acknowledgements do not replace those packages' licences.

## Game data and Unreal Engine

KotOR, KotOR II and their data are external inputs, not content licensed by
Odyssey's GPL notice. Unreal Engine and its tooling are separately supplied and
remain subject to their own terms. Odyssey's native adapter source is covered by
the Odyssey notice; this is not a statement about compatibility or redistribution
rights for a combined Unreal package.

## Documentation tooling

The pre-generated reference in `Documentation/html` was produced with Doxygen
1.18.0. Users do not need to install or run Doxygen to read it. Doxygen is not
linked into `Odyssey.dll`. Retain the licence notices embedded in its generated
JavaScript, styles and other assets when redistributing the reference. Odyssey's
additional stylesheet carries its own source notice. The SDK's GPL notice does
not replace Doxygen's terms.

When missing information is recovered, add the exact source and licence text,
identify which files it covers, and update both this notice and the affected
source comments. Do not replace a recorded gap with an assumed licence.
