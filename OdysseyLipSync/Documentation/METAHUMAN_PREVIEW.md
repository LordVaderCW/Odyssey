# Native MetaHuman head preview

The main window's **MetaHuman head** button, **Unreal Engine > MetaHuman
shaded / topology preview** (Ctrl+Shift+M), and **Window > MetaHuman head
preview** open the same reusable launcher. Select **Open dual preview** to open
an external Unreal window containing a shaded head and its deformed wireframe.
The recording and eyes/eyebrows windows remain available from the main window.

Both Unreal viewports share one skeletal-mesh component evaluated by native
RigLogic at LOD 0. They therefore display the same pose. Cameras start linked;
navigate in the shaded viewport using Unreal's standard viewport controls, or
turn camera linking off to inspect different angles. Reset cameras restores
the initial framing. Playback and scrubbing use OdysseyLipSync's shared audio
clock; upper-face auditions also reach the head without saving them.

## Preparing the installed template

The adapter targets the installed Unreal Engine **5.6.1**. It uses the existing
OdysseySDK editor plugin and its new RigLogic dependency. It does not change
the desktop target framework, add a C# forms project, or upgrade an Unreal project.

Run from the solution directory:

```powershell
./Unreal/BuildFacePreview.ps1 -EngineDirectory 'E:/Epic Unreal Engine/UE_5.6'
```

This builds the native plugin and stages a dedicated host in
`Build/Unreal/FacePreviewHost/OdysseyFacePreview.uproject`. It does not modify
SWKoTORIII or TheFirm. `-SkipBuild` only stages an existing compiled package.
Visual Studio C++, the UE 5.6 installation and its MetaHumanCharacter/RigLogic
plugins are required. The binary plugin is specific to this engine build.

The launcher finds UE 5.6 through the Windows registry, or the optional
`ODYSSEY_UNREAL_ENGINE` environment variable. Editor/project/mesh choices are
saved in `%LOCALAPPDATA%/OdysseyLipSync/metahuman-preview.json`.

The selected head is `/MetaHumanCharacter/Face/SKM_Face.SKM_Face`. The host
duplicates it transiently and, if necessary, attaches its installed matching
`Face/IdentityTemplate/SKM_Face.dna`. Other meshes must carry their own usable
DNA. The adapter never substitutes template DNA onto an unrelated character.
Neither the original asset nor its DNA is saved or modified.

Open a saved recording and launch the head through application commands:

```text
OdysseyLipSync.exe --preview-metahuman "path/to/recording.odlg"
```

This loads associated audio asynchronously, opens the eyes/eyebrows editor and
the launcher, then starts Unreal. Initial transport is paused. Closing the
launcher stops its frame stream; Unreal holds its last pose and remains open.
Close that Unreal window/editor separately when finished. Reopening a closed
launcher creates a new stream; launch its preview again to connect to it.

## Mapping and accuracy

The SDK's `MetaHumanFaceMap.CreatePreviewProfile()` supplies 26 upper-face
bindings and 14 speech bindings. `EvaluatePreview()` samples these at double
precision seconds, applies FDS bindings from the current rig calibration, then
explicitly authored `CTRL_expressions_*` curves. A transient upper-face audition
has final precedence for the upper face. Non-MetaHuman calibration targets are
ignored by this preview. All transmitted values must be finite and in [0,1].

Abstract speech inputs are jawOpen, lipClose, lipRound, lipStretch,
lowerLipBite and tongueUp. The initial scales are artistic starting values;
they are not a calibrated, production-quality facial solve. The head really
uses its DNA rig, bones, skinning and available corrective morphs. This does
not improve the underlying recording's estimated phoneme timing. The template
is not an assembled, groomed, textured production character.

## Local frame protocol

One background worker writes the latest sampled frame atomically, with no
pending frame queue. The UI never waits for Unreal. Each launcher owns
`%LOCALAPPDATA%/OdysseyLipSync/Preview/<session>/frame.json`. Unreal is started
with `-OdysseyFaceFrame="<path>" -OdysseyFaceMesh="<object path>"`.

```json
{"Format":"odyssey.face-frame","Version":1,
 "Session":"123456781234123412341234567890ab","Sequence":1,
 "Seconds":2.25,"Active":true,
 "Curves":{"CTRL_expressions_jawOpen":0.7}}
```

The native reader accepts at most 64 KiB and 512 controls. It validates the
version, GUID, integer sequence, finite time (0–86400 seconds), Boolean active
flag, control prefix and normalized values before replacing a pose. Unsupported
DNA control names are counted in the status. Omitted controls return to neutral;
malformed frames preserve the last valid pose. Duplicate/out-of-order sequences
are ignored within a session. After two seconds without a new frame, the status
reports a disconnected stream and holds the last pose.

An atomic `<frame>.status.json` acknowledgement reports the accepted sequence,
position, mesh, bone count and jaw location. The desktop flags stale replies.
For command-driven visual verification, create an empty `<frame>.capture` file;
the native window captures itself to `<frame>.png`. No computer-use automation
is required. Local frames are transient IPC, not a replacement for `.ofac`
or `.olip` resources. Old session folders may be removed when their previews
are closed.

## Validation

`OdysseyLipSync/Tests/Run-Tests.ps1` covers SDK mapping, calibration precedence,
the real asynchronous frame writer, launcher reuse/reopening, existing editing
flows, C++/CLI interop and compilation against C# 4 / .NET Framework 4.0 APIs.
The application itself retains the existing .NET Framework 4.8 toolchain.

Unreal automation tests `Odyssey.LipSync.FrameProtocol` and
`Odyssey.LipSync.MetaHumanDeformation` exercise malformed frames and the installed
head's actual RigLogic jaw transform, including return to neutral. Run in the
prepared host with `-ExecCmds="Automation RunTests Odyssey.LipSync"`
and `-TestExit="Automation Test Queue Empty"`. See DEVELOPMENT_LOG.md for
the executed builds, visual checks and remaining limitations.
