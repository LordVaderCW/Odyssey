# Third-party attribution and missing information

Odyssey's original source and LordVaderCW's contributions are copyright
© 2026 LordVaderCW, licensed under GNU GPL version 3 only. The root `LICENSE`
contains the full licence. This notice does not replace or relicense third-party
material, binaries, trademarks or game assets.

## GhostRigger adaptation — information missing

`Odyssey/Classes/Systems/ModelSystem/ASCII/AsciiAnimations.cs` states that its ASCII
animation-block/controller separation and named-node track matching were adapted
from GhostRigger and that the original licence and attribution must be retained.

**Missing:** the original repository URL, revision/version, upstream copyright
holder, licence text, and a record of the adapted portions. These have not been
supplied in this checkout. The original attribution is retained, and the source
header explicitly records the gap. LordVaderCW's notice covers Odyssey
contributions only; no claim is made that the unknown upstream terms are GPL v3.

## FMOD binaries and managed wrapper — information missing

`Odyssey/fmodex.dll` is a third-party native x86 dependency.
`Odyssey/FMODCL.dll` is the managed wrapper used by the SDK. They are not authored
or relicensed by the source-file notices added to this project.

**Missing:** authoritative upstream provenance and the applicable licence and
redistribution notices for the exact supplied binaries/wrapper. Preserve any
original notices when they are located. A build script copying a DLL is not a
licence grant for that DLL.

## BioWare credit and legacy source

`Odyssey/Classes/Systems/FileFormats/clsERF.cs` retains its existing credit to
LordVaderCW and BioWare, Inc. The repository also describes historical VB origins
in some source comments. **Missing:** a complete upstream provenance and licence
record for that historical material. The new Odyssey notice does not remove
these credits or assert ownership of another author's contributions.

## Game data and Unreal Engine

KotOR, KotOR II and their data are external inputs, not content licensed by
Odyssey's GPL notice. Unreal Engine and its tooling are separately supplied and
remain subject to their own terms. Odyssey's native adapter source is covered by
the Odyssey notice; this is not a statement about compatibility or redistribution
rights for a combined Unreal package.

## Documentation tooling

Doxygen 1.18.0 is restored as an official portable development tool by
`Documentation/Tools/Restore-Doxygen.ps1`, with the published archive checksum
verified before extraction. It is not linked into `Odyssey.dll`. Retain Doxygen's
supplied licence and generated-asset notices when redistributing those materials.
Odyssey's additional stylesheet and layout configuration carry their own source
notices. The SDK's GPL notice does not replace Doxygen's terms.

When missing information is recovered, add the exact source and licence text,
identify which files it covers, and update both this notice and the affected
source comments. Do not replace a recorded gap with an assumed licence.
