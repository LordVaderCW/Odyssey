# MetaHuman eyes and eyebrows

Current desktop preview: real local DNA geometry and standalone RigLogic are now
the default; see [local mesh setup](../Native/README.md). The semantic-map and
schematic notes below document the earlier diagnostic view and export contract.

Target verified locally: Unreal Engine 5.6.1 (changelist 44394996). The schematic
uses a semantic map of 22 named MetaHuman joints and 26 independent left/right
expression inputs. Character left appears on the viewer's right.

The joint names were checked against the installed MetaHumanCharacter face
IdentityTemplate/SKM_Face.dna. Control names were checked against
MetaHumanSDKEditor/Private/Verification/VerifyMetaHumanCharacter.cpp and
MetaHumanCoreTech/Private/GuiToRawControlsUtils.cpp. Run
Tests/Verify-MetaHumanMap.ps1 with the engine directory, generated .orig profile
and report path to reproduce the name audit. The name-audit tool does not copy character assets. The newer local mesh preview
uses a separately supplied, Git-excluded copy of the user's head DNA.

## Mapping and limits

Each side includes ForeheadIn/Mid/Out, Eye, Pupil, EyelidUpperA/B,
EyelidLowerA/B and EyeCornerInner/Outer, using their FACIAL_L_ / FACIAL_R_
prefixes. The source controls are browRaiseIn, browRaiseOuter, browDown,
browLateral, eyeBlink, eyeWiden, eyeSquintInner, eyeCheekRaise, eyeRelax,
eyeLookUp/Down/Left/Right with L/R suffixes. Exported targets use the exact
CTRL_expressions_ prefix. Eye gaze directions are character-relative.

The .orig Bones field describes joint identity, region, side and semantically
related controls. It does NOT assert direct one-to-one control-to-bone weights,
a skeleton hierarchy, bind transforms or a character-specific RigLogic solution.
Schematic coordinates are authored normalized 2D projections. Eyelid closure
visually dominates widening; pupils are clipped inside the eyelids. Eye and brow
markers can be hovered for exact bone names. The bone-map tab lists all mappings.
This is the beginning of the MetaHuman authoring contract, not calibrated
MetaHuman deformation or proof of an Unreal animation-asset import.

Epic's rig model distinguishes semantic controls from solved joint transforms:
https://dev.epicgames.com/documentation/en-us/metahuman/metahuman-dna-rig-definition-and-rig-operation
Blink control semantics:
https://dev.epicgames.com/documentation/en-us/metahuman/mh-standards-docs/eyeBlinkL
A real character preview still requires that character's DNA and RigLogic
execution. The installed template is used here to verify names, not to invent
character-specific motion. No new Unreal API calls are claimed or introduced.

## Authoring

Open **View > Facial Expression Control** (F4). Expand **Brows & Forehead**
or **Eyes & Eyelids**. Use the paired controls for symmetric edits, or
unlink them for independent adjustments. Review and edit authored keys
in the Animation Editor. Use the normal project save and animation export
commands.

The SDK retains its upper-face mapping, preset and range operations. The
separate eyes and eyebrows form, its file-based command interface and its
special-purpose export buttons were retired in LipSync 1.10.3.
Existing projects and animation channels remain supported.

The command-line option --preview-expressions opens the performance with
the main expression panel visible. The --open-editors option also opens
Recording performance.
