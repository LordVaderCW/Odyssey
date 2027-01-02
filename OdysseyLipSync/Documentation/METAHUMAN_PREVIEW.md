# OdysseyDNA

OdysseyDNA is the native Unreal character and lip-sync preview. The desktop
launcher and Unreal menu use this name; existing launch arguments and preview
settings remain compatible.

## Toolbox, expression profiles and custom characters

The left toolbox contains Character Presets, Lighting / Cameras, Animation /
Editing, Expression Control, and Mesh and LODs. Each group and its subgroups remain
individually collapsible. Animation / Editing contains the pose and loop browser.
Expression Control brings together **Layer weights and expressions**, **Blends**,
and **Curves**, alongside **Expression profiles**.

Enter a profile name and choose **Save expression profile asset** to store the
selected expression and regional curves, head motion, all layer weights, speech
protection, follow/loop settings, default blinking, keyframe interpolation and
speech transition curves together. Choose a saved asset and **Apply expression
profile** to use it on another compatible MetaHuman. Incoming dialogue continues
to drive speech; profiles do not contain or replace the recording. Unsupported
facial channels are ignored on the target character. Head motion references its
source animation asset; facial curves and their authored tangents are embedded.

Profiles are Unreal assets under **Content / OdysseyDNA / Expressions**. In
**Character Presets > Custom characters**, a required character name enables
**Save custom character asset**. This stores the appearance, body, proportions,
grooms, clothing, materials and colours under **Content / OdysseyDNA / Characters**.
Native MetaHuman character data is copied into the saved package; imported custom
meshes retain references to their original assets. The asset picker and **Load
custom character** restore the saved setup without replacing the active expression
profile. Reusing a name creates a uniquely named asset rather than overwriting one.
Referenced resources must remain available; use Unreal's asset migration when
moving these assets to another project.

**Toolbox** expands or collapses the sidebar. **Undock toolbox** opens it in a
standard Unreal dockable tab; drag that tab to a docking target or separate window.
**Dock toolbox**, or closing its separate tab, returns it to the sidebar. The
shared viewport area's bottom-right **Split**, **Shaded**, and **Mesh** buttons switch between
the two-view layout and either expanded viewport. These layout changes retain
the existing scenes, camera angles and animation clock. Camera distance adjusts
around the current orbit target to preserve vertical framing as the view widens.

These controls use the supplied toolbox, undock, split, shaded-cube and wire-cube
icons at 20 px, with compact button padding, tooltips and a blue highlight for the
active state. One shared layout selector remains visible in both split and expanded
views. Toolbox and playback icons use the same 20 px size. The top speech
status sentence is omitted. The bottom toolbar places **Play**, **Pause**,
**Stop**, **Loop**, and **CC** before the seek bar and time. Loop and CC are icon
toggles; CC controls subtitles even when no expression clip is selected. Original
transparent icon sheets are packaged under `Resources/OdysseyDNA` and remain
unmodified. At startup, each icon is isolated into a transient texture with a
gamma-correct, alpha-weighted mip chain and trilinear filtering. This smooths
downscaling at small sizes and different DPI scales without sampling adjacent icons.

Use the **OdysseyDNA** ribbon button or **Tools > Unreal Engine > OdysseyDNA**
(Ctrl+Shift+M) to open or reconnect to the preview.
Select **Open OdysseyDNA** to open
an external Unreal window containing a shaded head and its deformed wireframe.
The recording and eyes/eyebrows windows remain available from the main window.

The shaded head evaluates native RigLogic at LOD 0. An independent inspection
component follows its evaluated bone transforms and copies its corrective morph
weights. It has a separate preview scene and materials, so changing the right
view does not recolour the shaded head or require a second facial solve. Cameras start linked;
navigate in the shaded viewport using Unreal's standard viewport controls, or
turn camera linking off to inspect different angles. Front, 3/4 and Profile
buttons restore useful inspection angles. Playback and scrubbing use OdysseyLipSync's shared audio
clock; upper-face auditions also reach the head without saving them.

The **Lighting / Cameras** toolbox group provides **Exposure EV**, **Key light**,
**Ambient light**, **Background**, **Light yaw**, **Light elevation**, and
**Field of view**. Drag or type numeric values. Higher exposure EV darkens the
shaded image. Exposure is fixed, so playback does not trigger automatic brightness
changes. Light direction is in degrees and affects the shaded view; the wireframe
uses a shared background setting for contrast. The default lens is 45 degrees.
**Reset scene** restores lighting, background, lens and front view.
**Save setup** stores these viewer settings in the preview host's
`Saved/Config/OdysseyFacePreview.json`; the next launch restores them.
These controls do not change the recording, DNA or facial animation curves.

## Character Presets: DNA, eyes and skin

**Generate facial DNA / rig** sits directly inside Character Presets, above its
collapsible subgroups. It requests Epic's character-specific RigLogic and corrective
shapes for an unrigged MetaHuman Character. Epic sign-in may be required and the
button's tooltip identifies the geometry transfer. It is disabled while generating,
when DNA is already ready, or for imported meshes that must supply their own DNA.

The separate **Eyes** and **Skin appearance** dropdowns edit native material
parameters on temporary preview instances. Eyes includes iris tint, primary and
secondary hue/brightness, saturation, rotation, detail, outer ring, pupil dilation,
eye-white tint, vein intensity and coverage. It applies to both eyes. Skin includes
tint, hue, saturation and roughness across compatible head/body skin materials.
Controls unsupported by an imported model's shader are disabled.

Eyes also exposes the native eye-shell shadow strength, upper-shadow coverage and
hardness. These adjust the occlusion material independently of light yaw/elevation;
physical brow shadows still depend on the light angle. Reset to preset restores the
original occlusion values, and Save appearance retains custom values.
Manual lighting uses a neutral cubemap for its ambient skylight. The preview
updates sky/reflection captures, so Ambient light provides actual fill as the key
light yaw and elevation change; zero still disables that fill. Native lighting
presets retain their own skylights.

**Automatic preset blinks** is enabled by default under Eyes. It uses the blink
curves from Unreal's installed MetaHuman idle animation beneath presets that lack
closing blink keys. Selected animated clips retain their own blink timing, and
manual desktop blinks remain intact. Blink closure takes precedence over eye
widening and is independent of expression blend weight. Pause, scrub and Follow
speech use the active layer's clock; without an active layer the native idle blinks
continue. Disable the checkbox when inspecting a fixed expression. Save appearance
retains this preference; the dialogue animation and exports are unchanged.

The pose browser includes independently collapsible **Eyes**, **Eyebrows**,
**Eyelids** and **Ears** groups. They discover animated regional curves in installed
MetaHuman loops and compatible packs on expansion. A group reports when no animated
curves are available. Eyes controls gaze; Eyelids controls blinking, widening and
other eyelid controls. Each selection affects only its region and can run alongside
the expression, head motion and other regional loops without changing mouth speech.
Their independent 0-1 weights are in the collapsible **Eyes / eyebrows / eyelids /
ears** group in **Blends**, and each has a Clear button in Layer weights and
expressions. They share the preview transport, pause, seek, loop, interpolation and
Follow speech controls. An explicit eyelid loop crossfades the automatic blink source
using its own weight. Clear pose audition removes all selected regional layers.

Unrigged Creator presets can retain archetype eye joints far from their visible
eyes. For shared MetaHuman topology, mapped eye/lid motion first uses rotation
centres fitted to the selected mesh's eyeballs, including their pupil descendants.
This preserves the neutral mesh and keeps the upper lid from folding over the
lower lid around the wrong pivot. It does not change the independently selected
Eyes, Eyebrows or Eyelids loops or their weights.

Blinking then checks the selected mesh's skinned upper/lower lid samples. If a mixed expression would push the upper lid through
the lower rim, only that eye's eyelid motion is reduced to contact. Gaze, eyebrows,
speech and the other eye retain their own animation. This fallback is available
when compatible eyelid joints and skin weights identify the samples; it does not
replace character-specific corrective shapes. Heads with their own DNA rig use
native RigLogic without this fallback correction.

**Reset to preset** restores that group's original material values. **Save
appearance** stores overrides with the current head/body/hair setup in
`Saved/Config/OdysseyFaceAppearance.json`. Changes carry across compatible model
and skin-preset selections without modifying source assets or speech curves.

The dedicated preview host uses DX12/SM6 and generates mesh distance fields for
Lumen software tracing. Hardware ray tracing is disabled for this host, allowing
its native lighting environments to run on hardware without ray tracing support.
Changing distance-field generation requires restarting the editor.

## Right-hand mesh inspection

The controls above the right viewport provide **Wireframe**, **Solid**,
**Solid + wire**, and **Bone weights** modes. **Wire colour** and **Mesh colour**
open Unreal colour pickers with independent colours. **LOD** selects one of the
head's available mesh detail levels. These are display customisations; they do
not sculpt vertices, change mesh connectivity, or paint/write skin weights.

Type part of a bone name in **Filter bones**, then select it from the adjacent
list. Selecting a bone enters weight-map mode. All bones in the actual skeletal
mesh are selectable, including helpers with no direct skin influence. The status
reports the influenced vertex count and maximum weight at the selected LOD.
Weights are normalized direct skin influences, not parent/child influence sums
or RigLogic control sensitivity. Lower LODs may omit a bone's vertex influences.
The heatmap uses Unreal's native bone-weight material and CPU skinning overlay;
it remains attached to the animated, deformed mesh.

Save setup also writes `Saved/Config/OdysseyFaceInspection.json`, restoring the
mode, selected bone, LOD and linear RGB colours at the next launch. Invalid
bone/LOD settings are ignored without modifying the character. The `.inspection.json`
command sidecar accepts bounded, atomic patches through the same application path
as the UI, for example:

```json
{"Mode":"Bone weights","Bone":"FACIAL_C_Jaw","LOD":0}
```

```json
{"Mode":"Solid + wire","WireColor":[0.1,0.65,1],"MeshColor":[0.35,0.4,0.45]}
```

The acknowledgement includes `InspectionSettings` and `Inspection` statistics.
The desktop preview launcher and its original recording project remain the source
of playback and animation; display settings do not overwrite authored curves.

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
`Face/IdentityTemplate/SKM_Face.dna`. Other meshes use their own usable DNA when
available. DNA-less MetaHuman-compatible faces receive reference-relative joint
motion from a separate template driver. The adapter never attaches template DNA
to the selected character.
Neither the original asset nor its DNA is saved or modified.

Open a saved recording and launch the head through application commands:

```text
OdysseyLipSync.exe --preview-metahuman "path/to/recording.odlg"
```

This loads associated audio asynchronously, opens the eyes/eyebrows editor and
the launcher, then connects to Unreal. Initial transport is paused. Closing the
launcher stops its frame stream; Unreal holds its last pose and remains open.
Close that Unreal window/editor separately when finished.

**Preview MetaHuman** reuses an interactive Unreal editor running the exact
selected `.uproject`, including an editor started separately or left open after
restarting OdysseyLipSync. It connects to that editor's existing frame endpoint
(or its project `Saved/OdysseyPreview/frame.json` default) and opens/activates the
preview tab. Character, clothing, lighting, cameras and animation layers stay
loaded. The current desktop project supplies dialogue curves, timing and subtitles;
audio remains in the desktop transport. A new editor starts only when the selected
project is not running. Playback waits for a fresh acknowledgement of a frame from
the newly connected stream, rather than accepting the previous stream's readiness.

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
is required. A bounded `<frame>.scene.json` patch exercises the same scene
application path as the numeric controls, for example
`{"Exposure":4,"KeyLight":2,"Background":0.01,"ViewAngle":35}`.
Unknown fields, non-numeric values and out-of-range values are rejected atomically.
The acknowledgement includes the resulting `SceneSettings` JSON. These patches
are transient unless saved through Save setup.
Local frames are transient IPC, not a replacement for `.ofac`
or `.olip` resources. Old session folders may be removed when their previews
are closed.

## Validation

`OdysseyLipSync/Tests/Run-Tests.ps1` covers SDK mapping, calibration precedence,
the real asynchronous frame writer, launcher reuse/reopening, existing editing
flows, C++/CLI interop and compilation against C# 4 / .NET Framework 4.0 APIs.
The application itself retains the existing .NET Framework 4.8 toolchain.

Unreal automation tests `Odyssey.LipSync.FrameProtocol`,
`Odyssey.LipSync.SceneSettings`, `Odyssey.LipSync.InspectionSettings`, and
`Odyssey.LipSync.MetaHumanDeformation`
exercise malformed frames, scene settings and the installed
head's actual RigLogic jaw transform, including return to neutral, inspection pose/morph synchronization,
material isolation, real skin-weight buffers and invalid bone/LOD rejection. Run in the
prepared host with `-ExecCmds="Automation RunTests Odyssey.LipSync"`
and `-TestExit="Automation Test Queue Empty"`. See DEVELOPMENT_LOG.md for
the executed builds, visual checks and remaining limitations.

## Anatomical wire colours and hover

The right viewport's **Anatomy wire** mode draws the actual deformed triangles
with a fixed anatomical palette: white eyes, red eyelids, cyan brows/forehead,
violet nose, pink upper lip, purple lower lip, teal cheeks, mauve ears, pale blue
teeth, and blue-grey skin/neck. Yellow is reserved for the hovered region in this
mode. The existing uniform Wireframe, Solid, Solid + wire and direct Bone weights
modes remain available; uniform colour pickers apply to those modes.

These are semantic display groups inferred from summed named skin influences on
the selected LOD, not artist-authored segmentation, material slots, or changes to
the character's topology. Region boundaries blend across bordering triangles.
A dark opaque region surface occludes rear-facing wire edges. Component vertex
colour overrides and transient materials leave the source mesh/DNA unchanged.
The two views share the same evaluated bones and corrective morph weights.

Hover casts a ray against the nearest triangle of the current skinned mesh,
including active morph deltas, and highlights its region. Picking updates while
the pointer remains still during animation; leaving the viewport clears it.
Per-region IDs are compared in the vertex shader before interpolation, avoiding
false yellow bands from interpolated IDs. Changing hover updates only a material
parameter, not the vertex colour buffer.

For repeatable command-driven checks, `<frame>.hover.json` accepts normalized
viewport coordinates `{"X":0.5,"Y":0.4}` or `{"Leave":true}`. It invokes the same
ray-picking path as mouse hover. The acknowledgement includes `HoverRegion`.

## Background playback

While a preview window is open, a scoped native policy disables UE 5.6's
background CPU/realtime viewport throttling. A Slate active timer keeps frame
polling awake without mouse activity. Closing the last preview restores the
previous editor setting; no editor preference file is written. The desktop audio
clock remains authoritative and does not depend on which application has focus.
The same policy holds a balanced Slate throttle exemption while previews are
open. Holding buttons, dragging blend sliders or splitter grips, and opening
menus therefore do not suspend viewport rendering. Closing the last preview
releases only its own exemption and preserves requests owned by other tools.
`UnrealHasFocus` and `PreviewTicks` in the acknowledgement support verification.
A minimized window is not drawn by the operating system; its animation clock is
still driven by the current desktop stream when displayed again.

## Pose sidebar and Basic startup map

Three independently scrollable, resizable trees expose installed MetaHuman
facial idle loops, expression loops and facial poses; other mounted animation /
pose packs; and custom speech-expression snapshots. Search commits on Enter;
Refresh re-reads the asset registry and custom directory. Asset tooltips show
full source paths. Named poses within PoseAsset resources expand on selection.
Assets remain read-only. The browser never creates fictitious installed presets.

Selecting a compatible asset auditions its actual DNA expression curves on both
heads. Intensity blends those curves over the desktop frame. Protect speech is
on by default and restricts overrides to eyes, brows and ears. Disable it only
for a full-face audition. Follow speech playback time synchronizes loops with
the desktop timeline; uncheck it to run an idle independently. Clear pose
audition immediately restores desktop curves. Saving captures the current
composite facial controls, with the same speech-protection filter, into the
Custom speech expressions tree. It does not author or overwrite dialogue curves.

Supported sources are AnimSequence float curves, named PoseAsset curve values,
and ControlRigPoseAsset scalar controls whose names match the loaded DNA's raw
expression controls. GUI-transform-only Control Rig poses and bone-only clips
need conversion; the browser reports this instead of applying guessed controls.
Installed packs must be mounted in the dedicated Unreal preview project (content
plugin or project assets); unrelated Unreal projects are not searched or changed.
No additional pack was supplied for live validation.

Custom files reside in the user's local OdysseyLipSync/Poses directory. Each
GUID-named `.opose.json` file contains Format=`odyssey.face-pose`, Version=1,
Name (1-128 characters), and Controls (at most 512 finite 0-1 raw expression
values). Files are bounded to 64 KiB, validated before use and written through
an atomic temporary-file replacement. Invalid files are excluded from discovery;
a failed selection retains the previous audition. This version stores a pose
snapshot, not an animated clip. Desktop expression editing remains the authoring
path for timed dialogue curves.

`Unreal/BuildFacePreview.ps1` configures only the dedicated host's startup/game
map to `/Engine/Maps/Templates/Template_Default`, the installed UE 5.6 Basic map.
The preview scenes remain independent of the editor map.

For command-driven verification, `<frame>.pose.json` supports `Action=refresh`,
`Action=select` with an exact discovered Path, `Action=clear`, and `Action=save`
with Name. The acknowledgement reports Pose, PoseName and PoseTime. These commands
use the browser's model; they do not execute arbitrary Unreal commands.


## Independent inspection camera and speech close-up

Speech close-up frames both cameras at a 55-degree three-quarter angle, around
neutral eye/chin landmarks. It is the default startup preset and can be recalled
from the bottom bar. The right pane has its own Speech, front, 3/4, Profile and
Fit mesh buttons. Camera framing is sampled once from the neutral rig so jaw
motion cannot move the camera. Unknown rigs without these landmarks fall back
to full-mesh framing. Save setup stores CameraPreset (Speech or Full head);
older settings without this field use Speech.

The cameras start unlinked. In the right viewport use Alt + left drag to orbit,
Alt + middle drag to pan, and the wheel to zoom. Mouse camera input in the right
viewport automatically unlinks it, including after linked mode was enabled.
Linked mode follows the shaded camera's position, rotation and orbit pivot.
The speech preset positions cameras; it does not lock navigation or modify any
facial animation mapping.

Mesh detail lists the installed mesh's actual LODs with triangle counts and
percentage of full detail. Higher LOD numbers reduce geometry in the right
inspection pane only; the shaded head remains LOD 0. This selects existing
imported topology, not destructive mesh editing or random line omission.
Anatomy colours, picking and skin weights use the selected LOD. Transparency
shells excluded from Anatomy wire are also excluded from its triangle count.
Use Save setup to retain the selected detail level.

For command-driven checks, `<frame>.camera.json` accepts an Action string:
Speech, RightSpeech, RightFront, RightThreeQuarter, RightProfile, RightFit, Link,
or Unlink. Commands use the same handlers as the visible buttons and are
bounded to 1 KiB. Status includes LinkedCameras, both camera transforms and
InspectionTriangles. Camera/LOD commands never write dialogue resources.


## Expression transport and composition

The bottom expression transport controls the selected installed loop independently
of incoming speech: play/pause, restart, stop, normalized scrub slider and exact
seconds. Scrubbing pauses the expression while dragging and resumes it afterward
if it was playing. Stop holds the first pose; Clear pose audition removes the
layer. Static poses have no transport duration. Loop toggles repeat playback;
independent non-looping clips pause at their final pose. Follow speech is optional
and off by default. Enabling it immediately synchronizes active layers to the
audio position (wrapped for loops), including backwards seeks, restarts and
recording changes. Non-looping layers hold their last pose beyond the clip end
and remain armed to follow the next audio seek. Turning follow off preserves the
current pose for independent playback. Incoming speech
continues to update while the expression is paused or scrubbed.

The expression layer mode and Weight (the sidebar Intensity control) compose
matching normalized DNA controls with the incoming desktop curves:

- Blend: base * (1 - weight) + expression * weight.
- Add: base + expression * weight, clamped to 0-1.
- Multiply: base * (1 - weight + expression * weight).

Only controls present in the expression clip are composed. Missing incoming
controls start at zero; multiplying a zero channel leaves it zero. Add uses
normalized expression values, not a signed offset from a reference pose.
Protect speech remains enabled by default in every mode, restricting expression
overrides to eyes, brows and ears. Disable it explicitly for full-face layering.
This is live preview composition; it does not bake or overwrite dialogue curves.

Scene / Lighting and Right Camera / Mesh are collapsible sections in the left
sidebar's upper scrollable region. Drag the horizontal divider to allocate room
between those controls and the three pose trees. No controls cover the viewports.

The pose command endpoint also accepts play, pause, restart, stop, seek with
Seconds, follow/loop with Enabled, blend with Mode (Blend/Add/Multiply), and
weight with Value (0-1). Status reports expression time, duration, playing state,
clock mode, composition mode and weight.


Reduced LODs request their complete required-bone union from the shared pose
leader. Some MetaHuman grouping bones are unused at LOD 0 but weighted at
coarser LODs; omitting them produces long spikes toward the origin. The native
inspection component requests those bones through Unreal's follower API.
Automation checks deformed vertex bounds for every installed LOD.


## Head, hair, skin and preview dimensions

The left sidebar's HEAD / HAIR / SKIN section uses native UE 5.6.1 MetaHuman
assets. Face preset lists the installed rigged template and discovered MetaHuman
Character presets. Use selected face asset accepts a MetaHuman Character or face
skeletal mesh selected in Unreal's Content Browser. The standard presets require
MetaHuman Creator core data to be installed.

Hair lists native groom binding assets in the installed MetaHuman hair collection.
The preview duplicates and rebuilds the binding for the current face without
modifying the installed asset. First use may take time to build groom data and
compile shaders. The native MetaHuman assembly RBF step fits a private copy of
the groom, cards and hair meshes from the legacy reference head to the current
face. Its binding then uses the fitted rest geometry without a second source-head
transfer. The isolated preview world is updated
using Unreal's editor-preview tick. Hair is displayed on the shaded side; the topology inspector
continues to show the face mesh and its bone weights. Skin appearance from preset
applies the selected character's native skin settings and generated materials.
These operations use temporary editor assets and retain the source assets.

Width, Depth and Height adjust overall preview proportions between 75% and 125%.
Scaling is centred on the head bounds, includes the attached hair, and is shared by
the shaded head and topology inspector. Reset proportions restores 100%. This is
not anatomical vertex sculpting, a changed DNA rig, or an exported custom head.
Save setup persists native asset paths and dimensions in the dedicated host's
Saved/Config/OdysseyFaceAppearance.json. It does not modify dialogue animation.

Installed character presets can contain editable face geometry without facial
DNA. They remain speech-capable through mapped MetaHuman joints: the installed
template evaluates incoming controls, then transfers facial bone motion relative
to neutral onto the selected head's own reference pose. This also supports custom
meshes with the compatible MetaHuman facial hierarchy. The header identifies the
mapped mode; character-specific corrective morphs require the character's own DNA.
An incompatible mesh is rejected with an explanation while the existing animated
head and dialogue connection remain active. A custom arbitrary skeleton requires
a facial rig or compatible mapping; its name alone does not establish compatibility.
Switching heads preserves speech time, subtitles, expression/head layers, weights,
speech blending, cameras and scene settings, and reapplies the latest speech pose.
Generate facial rig (Epic service) invokes UE's native AutoRigFace workflow and
requires Epic authentication/service access. It is a user-triggered network
operation and was not exercised during local validation. The temporary generated
rig is session-only; use the native MetaHuman Character editor to rig and save a
persistent character, then select that saved character for subsequent previews.
No production-ready rig is inferred from appearance alone.

The local command interface also accepts `<frame>.appearance.json` with Version 1,
native Head/Hair/Skin object paths and Width/Depth/Height scale numbers. It rejects
invalid object paths, unsupported versions, nonnumeric/out-of-range dimensions and
files larger than 16 KiB. Status reports the selected native assets, Rigged,
HairReady, ReadyForPlayback, MappedSpeech, MappedBones, SpeechDriver and
AppearanceStatus. The interface never triggers cloud rigging.

Guided automatic audio playback waits for ReadyForPlayback: a native or mapped speech driver
and, when selected, a prepared groom. Initial native asset preparation can take
several minutes; the connection wait allows ten minutes and displays elapsed
startup/appearance progress in the guided workspace. Unreal's loading splash is
visible during startup. Playback uses the explicit, fresh ReadyForPlayback
acknowledgement rather than parsing a status sentence. Manual transport remains
available. Face switching retains old viewport resources until Slate has finished
rendering them, then releases the retired preview scenes.

## Dockable Unreal preview and isolated head motion

Open **Window > Odyssey MetaHuman Preview** in Unreal. The preview is a native
Nomad tab: drag its tab header into an editor docking area or leave it floating.
Launching from OdysseyLipSync opens the same registered tab. Appearance changes
replace only the preview's content, preserving the surrounding editor layout.
Reopening the tab uses the configured native face, hair, skin and scene setup.

The standard library includes **Head motion loops**, taken from the installed
MetaHuman idle/expression body companion animation sequences. Selecting a facial
loop also loads its matching head companion while automatic matching is enabled.
Selecting a head loop separately retains the facial expression and disables
automatic replacement, allowing different facial and head performances together.
Enable **Use matching head motion on next loop selection** to restore pairing.

**Head motion weight** blends from no motion (0) to the sampled head motion (1).
Its enable checkbox mutes that layer, and **Clear head motion only** retains the
facial layer. Facial expression weight and Blend/Add/Multiply remain independent.
The bottom transport scrubs and plays both selected layers; incoming speech
continues independently unless Follow speech is enabled.

Head motion samples only `neck_01`, `neck_02` and `head` local bone tracks. Source
reference-relative rotations are blended by quaternion interpolation after
RigLogic. Translation offsets are adjusted to target reference bone lengths.
Root, torso and facial bone tracks are excluded. This supports MetaHuman's shared
bone conventions, not arbitrary skeleton retargeting. Additive source sequences
are rejected explicitly because they require their authored additive reference.
The layer follows the same pose in both viewports, including attached groom skinning.

These are non-destructive preview layers referencing existing Unreal animation
assets. They are not baked into exported dialogue animations by this feature.
No new animation file extension or source-asset modification is introduced.
Pack sequences also expose a head/neck entry, with compatible tracks validated
when selected. Clips without these tracks report an unsupported head-motion source.

The existing pose command endpoint accepts `selectHead` with Path, `headWeight`
with Value (0-1), `headEnabled`/`autoHead` with Enabled and `clearHead`. Status adds
the head asset, track count, enabled state, weight and evaluated head rotation.

The desktop Preview MetaHuman button sends a bounded `<frame>.open.json` request
(`{"Version":1,"Action":"Open"}`). The editor module receives this request even
when the preview tab is closed, recreates or activates the tab, restores its
window if minimized, and brings it forward. Repeated clicks reuse the existing
editor process. Malformed, unsupported or oversized requests are consumed without
opening a tab. An exited editor is reported immediately and can be relaunched.

## Matched-line subtitles

Version-one face frames may include an optional Subtitle string, limited to 8192
characters. Older senders omit it and clear any previous caption. Native parsing
rejects non-string and oversized captions atomically. The shaded viewport overlays
this text at the bottom, with wrapping and a Subtitles toggle above the viewport.
No caption is drawn on topology inspection. Stale streams clear the caption.

## Native speech transition blending

Optional `Transition` in a face-frame contains Start, Boundary and End (ordered
finite recording-relative seconds), Word (boolean), and From/To maps of FDS
values sampled at adjacent phoneme midpoints. Existing 64 KiB frame and 512-control
bounds apply to each map. An absent context bypasses blending. Gaps, SIL and UNK
never supply a context. Authored and locked channels are omitted from these maps.
Word changes use phoneme word labels, augmented by recognized word interval indices
for repeated words where that transcript is available. Timing still inherits the
alignment provider's accuracy; LIP-only clips have no invented word boundaries.

`FOdysseySpeechBlend` in the native editor shapes adjacent poses with a bounded
transition window and a smooth envelope that returns to the exact source at the
window edges. The width is capped at the neighboring phoneme midpoints, so adjacent
windows cannot overlap or cross silence. Lip contact curves remain exact, fully
closed source poses bypass mouth smoothing, and eye/brow/head layers are separate.
There is no wall-clock low-pass state, audio latency, or frame-history dependency.

`frame.json.speech.json` accepts an atomic settings patch: Enabled (boolean),
PhonemeMs and WordMs (0..400), Strength (0..1), Shape (Linear, SmoothStep or
SmootherStep). The status reply includes SpeechBlend and SpeechTransitionAvailable.
The sidebar Save blending button persists Saved/Config/OdysseySpeechBlend.json;
stream command patches are transient until saved. This preview layer is not baked
into desktop exports or expression/head-motion assets.

The upper-lip control names and intent were verified against installed UE 5.6.1
MetaHuman verification source and Epic's reference:
https://dev.epicgames.com/documentation/en-us/metahuman/mh-standards-docs/mouthUpperLipTowardsTeethL


## Preview sidebar and transport (2026-12-17)

The native dockable preview now groups its sidebar into three vertically resizable,
independently scrolling regions with consistent section headings and spacing:

- **Character / Presets**: poses and animation loops (Standard, Packs and Custom
  tabs), plus face models, head proportions, grooms/hair and skin appearance.
- **Lighting / Cameras**: scene lighting, exposure and background; shaded and
  inspection camera presets, speech close-up, camera linking and field of view.
- **Animation / Editing**: head/expression weights, Add/Blend/Multiply, speech
  protection, follow-speech timing, custom-pose authoring, speech transition curves,
  and mesh/bone influence inspection.

Expand the relevant group; drag the horizontal dividers to give a region more
space. Each region scrolls independently at smaller window sizes. Pose libraries
use tabs so empty installed/custom libraries no longer reserve large blank panes.

The bottom bar is solely **Play**, **Pause**, **Stop**, the seek slider, editable
elapsed time / duration and **Loop**. Stop returns expression/head playback to zero;
Play resumes it. These remain the expression/head-layer controls; desktop speech
playback keeps its existing independent audio playhead. Follow speech is in the
Animation / Editing layer controls. There is one expression weight control and
one Loop control; scene, camera and blend settings no longer occupy the transport.


## Preset previews, environments and performance

Hair and skin/face preset menus use 40 Slate-unit rows with 36 x 36 thumbnails
(scaled by the editor's DPI setting). Hair uses the wardrobe item's supplied
ThumbnailImage, including aliases such as BobLayered. Face/skin uses the preset's
stored face thumbnail. Browsing these lists does not fit a groom or replace the
preview head. A dash explicitly marks assets without a supplied thumbnail.

The three main sidebar headers collapse and expand their regions. Expanded regions
retain splitter grips and independent scrolling. Lighting / cameras contains the
shaded mesh LOD and the 30 FPS legacy hardware option. The right LOD remains in
Mesh and bone influences. The hidden evaluation component stays at LOD 0 so the
visible shaded and inspection meshes can independently simplify without discarding
bones needed by the other view. This reduces visible geometry, not RigLogic cost.

Lighting and scene offers Manual plus the installed MetaHuman Studio, Split,
Fireside, Moonlight, Tungsten, Portrait, RedLantern and TextureBooth level assets.
Only the shaded preview world receives the lighting/background maps; inspection
keeps its readable neutral backdrop. Environment background toggles the supplied
base environment. Manual light settings apply in Manual; exposure remains available.
These maps are transient instances; no engine content is modified.

Each viewport displays its LOD, measured viewport draw FPS, target rate, Unreal
process resident RAM and GPU adapter. RAM is shared process usage, not attributed
per viewport; FPS counts viewport draws, not GPU presentation timings. Native
preview defaults to a 60 FPS target, with an explicit 30 FPS fallback. The previous
editor frame cap is restored after the last preview closes. Actual FPS depends on
rendering/evaluation cost and hardware. Save setup retains LOD, target and environment.

Desktop View offers 60 / 30 FPS preview update targets independently of a recording's
sampling rate. New projects and generated curves default to 60 FPS. Existing explicit
rates are retained until regeneration; Speech timing in the guided workspace selects
60 FPS or the 30 FPS legacy fallback for Create animation. Audio-clock and acoustic
word/phoneme timestamps are unchanged. Doubling the target alone does not guarantee
lower end-to-end latency.


### Preview editing sidebar (December 2026)

The docked preview has six collapsible, resizable sidebar groups. Character Presets contains head, skin and groom appearance, Body models, and Clothing. Lighting / Cameras contains environment selection and framing. Animation / Editing contains individual collapsible dropdowns for Poses and animation loops, and Layer weights and expressions. Blends contains separate Layer blending and Speech blending dropdowns. Curves contains collapsible speech transitions and expression-key interpolation. Mesh and LODs has separate collapsible Mesh LODs (both viewports) and Bone maps / weights dropdowns. Each subsection opens independently, retains its expansion state when changing heads, and leaves the outer group resize grips available. Standard / Packs / Custom remain tabs within the pose library.

Selecting an Epic lighting environment reads its actual primary light and skylight intensity and primary light rotation. The control identifies the primary light and uses its native intensity units. Other lights retain the environment's authored appearance. Editing these values updates transient light components; factory assets are unchanged. Exposure is a fixed preview override initialized from available preset post-process exposure settings. Clear background controls the viewport clear colour; switch off Environment background to see it. Reset lighting recalls factory values. Save custom lighting preset stores a named environment plus lighting overrides in the user's `OdysseyLipSync/Lighting/Presets.json`; recalling it leaves camera, LOD and playback settings alone. Old scene preferences migrate away from the previously ineffective manual-light values when using an environment.

Blends collects head and facial weights, expression blend mode, speech protection strength, phoneme/word durations and speech transition strength, with speech-blending enable, reset and save controls. Protect speech remains a checkbox in Layer weights and expressions. At strength 1, mouth speech controls remain exact; at 0, the expression layer contributes normally; intermediate strengths attenuate only its contribution to speech controls. Eyes, brows and ears remain available for expression.

Speech graphs share a time axis centred on the phoneme/word boundary: cyan is the phoneme transition, amber the word transition, and pink the effective strength envelope for the phoneme window. The live graph uses the same interpolation evaluator as playback. Linear, SmoothStep, SmootherStep, Ease, Ease In, Ease Out, Ease In Out, Step and cubic Bezier are supported; Bezier exposes both handles' time and value coordinates. Durations and strength live in Blends. Existing silence/contact protection still applies.

Expression keyframe interpolation can independently use the original asset interpolation or override interpolation between expression-loop keys with these shapes. Step holds the preceding key; Bezier solves the time component before evaluating its value. These controls shape native preview playback and do not rewrite imported assets or desktop animation exports.

### Character Presets: bodies and clothing

Character Presets contains separate collapsible Face models / head / hair / skin,
Body models, and Clothing sections. Body models can use the current character's
matching body, another installed MetaHuman Character's body state, or a compatible
body Skeletal Mesh selected in Unreal's Content Browser. Native body-state changes
use MetaHuman's face-from-body fitting to keep the neck seam joined. Custom meshes
must already fit the head and use the compatible MetaHuman bone names.

Body skin appearance is independent of the body shape and face skin. Select a
character skin preset, or Follow head / original custom skin to restore the
default. Body and skin selectors include supplied 36px thumbnails in 40px rows.
Native bodies also have Width, Depth and Height percentages (75–125%) and Reset
body proportions. Commit a value with Enter to fit the native body and skeleton,
update the neck seam, and refit supported native clothing. These are preview
settings saved by Save character setup, not edits to the source character.
Custom bodies retain imported proportions; preset skin swapping requires matching
MetaHuman body material slots and UVs. Clothing imported already rigged still
needs to fit the chosen body shape.

The body copies the evaluated head's shared joints after speech and head-motion
layers. Body-only joints retain their reference local transforms beneath those
shared joints. Both viewports receive the same pose; their LOD controls remain
independent. Frame full character fits both cameras to the assembled character.

Show body with head changes visibility after the body has been prepared. The same
body, head, groom and clothing components remain loaded; body clothing hides with
the body while head accessories remain visible. Speech and neck animation keep
updating while hidden. Native fitted head/body states are saved as generated
MetaHuman Character assets under `/Game/OdysseyPreview/BodyCache`. Cache keys
include source paths, source file revisions, body proportions and engine version.
Loading that combination again reuses the fitted state; changing the source or
proportions creates a new cache entry. Initial scene, material and groom setup
still occurs when reopening Unreal. Imported custom bodies already use their
existing mesh assets and are retained in memory during visibility changes.

Clothing has ten individual collapsible categories: Headwear, Facial accessories,
Ear accessories, Piercings, Upper body, Lower body, Belts, Feet, Capes or cloaks,
and Additional attachments. Multiple items can be equipped, up to 32 overall.
Choose installed clothing, then click **Add chosen clothing**, or select an imported
native Unreal asset in the Content Browser. Browsing does not equip items. The Add
button disables while that asset is equipped and becomes available after removal;
the same choice can be added again without reselecting it. Wardrobe items use their
authored display name or principal asset name, with source folders in the picker
and full paths in tooltips. The bundled **Default outfit (T-shirt + shorts)** is
one combined outfit available from each category, not a different item per category.
Rigged clothing from MetaTailor or another tool follows matching
bone names; import/retarget and fitting must already be complete. Rigid Static
Mesh accessories expose an attachment bone, position, rotation and scale.

Native MetaHuman wardrobe/outfit assets use Unreal's local fitting and skeletal
mesh export for preview. Cloth is shown in its skinned pose; cloth physics is not
simulated here. Up to eight fitted garments are retained for the current body so
removing and re-adding them does not repeat fitting. Changing the body invalidates
that temporary cache. Save character setup retains body and outfit choices in the
existing standard JSON appearance preferences. Render components and fitted garments
are temporary. Generated native fitting cache assets are saved in the preview
project; original character, clothing and mesh assets are not modified.

The preview host uses DX12 with Shader Model 6 for Nanite environment assets.
`Unreal/BuildFacePreview.ps1` preserves this configuration when preparing the host.
Both animation viewports render at 100% screen resolution with spatial FXAA;
motion blur, temporal accumulation and depth of field are disabled locally so
lighting environments cannot blur phonetic or gaze inspection. Lighting and
exposure still follow the selected environment; a dark preset with zero ambient
light can conceal skin detail. Manual lighting is useful for checking that detail.
Mapped preset/custom facial joints use parent-space reference-relative rotations,
matching Unreal's AnimationRelative convention and preserving gaze axes when
the target's neutral eye orientation differs from the template.

### Facial grooms and face details

Character Presets includes collapsible Facial grooms and Scars / tattoos sections. Each groom category has its own collapsible controls: eyebrows, eyelashes, beards, mustaches and facial hair / peach fuzz. Installed choices have 36 px supplied thumbnails in 40 px rows. Custom assets use Unreal's groom binding picker. Bindings need their source head for fitting, or an identical target face. Each slot can be cleared independently. Scalp hair selection stays in Face models / head / hair / skin; its colour controls are in Facial grooms.

Enable Custom colour for independent dye, melanin, redness and roughness controls. Disable it to restore that groom's authored materials. Colour controls target native MetaHuman groom material parameters; custom groom shaders must expose those parameters. All grooms are fitted to private copies and follow the preview face animation. Native eyelash cards are hidden only once a replacement eyelash groom is ready, and return when it is cleared.

Scars and Tattoos each accept an imported Texture2D mask using the selected face's UV layout: white marks the detail, black leaves skin unchanged (sRGB off / Masks compression recommended). Each has independent colour, strength and roughness. They are surface appearance layers, not geometry sculpting or displacement. There are no bundled scar or tattoo designs in the installed MetaHuman assets. Texture masks can contain multiple marks. Face details affect head/skin material slots only, preserve the source shader hierarchy, and deform with the face. Clear both masks to restore the original skin materials. These are preview settings and do not alter source assets or animation exports.

Save appearance stores all slots, masks and colour controls with the existing appearance preferences; settings also survive face preset changes. Legacy appearance JSON remains supported. The optional FacialGrooms and SkinDetails JSON objects expose the same settings to preview sidecar commands.

## Live head and neck return

When both programs support SharedFrames, the desktop creates a local Windows mapping named for the session GUID. The two single-writer slots use a generation counter to discard torn reads. A new frame replaces the previous one. The desktop and editor keep periodic JSON snapshots for diagnostics. A missing mapping or a stalled peer falls back to the original files. Use the SampleTime, FeedbackSequence, PreviewTicks and ShadedDraws status deltas to measure the shared connection. File timestamps alone measure only the snapshots.

LipSync 1.10.8 requests motion by setting ReturnMotion in its version 1 frame. OdysseyDNA 0.4.4 echoes the source sequence and adds Motion alongside Curves when the preview has a complete neck_01, neck_02 and head chain. Each row holds a unit quaternion in XYZW order followed by signed XYZ translation in bone lengths. Axes refer to the neutral Unreal mesh. The receiver converts to DNA axes, applies each joint relative to its neutral parent and lets the face inherit that pose once. Projected carries a rigid six-axis approximation for schematic or incomplete target rigs.

**Unreal return** in Animation Editor switches the local character between authored and evaluated performance. Facial-only peers retain authored head controls. Motion is a live preview input. The LipSync return recorder still saves expression curves only. Record the combined performance in Unreal to keep native bone tracks.

With **Link LipSync Time** enabled, playing loops follow the source timeline across pause, seek and resume. Disable it to audition independent loops while the speech playhead is parked. The graph samples the loop time already evaluated for that preview tick. The outgoing animation always uses authored data.

To measure a linked session, start a dedicated preview host using an OdysseyFaceFrame endpoint under Build/Diagnostics. Load a copy of a speech-only character setup, play a head loop and set the shaded viewport to 60 FPS. Set ODYSSEY_TEST_LINKED_PLAYBACK to 1 in the test process environment and run Tests/Run-Tests.ps1 with the Playback suite and a disposable PlaybackProject manifest under Build/Diagnostics. The linked test requires Directions off. Compare displayed presents, distinct return sequences, moving transforms, source age and the ShadedDraws counter separately.
