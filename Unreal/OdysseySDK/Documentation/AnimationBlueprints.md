# OdysseyDNA Animation Blueprints

Implementation reference: the user-approved `C:\Users\KingJamesIX\Documents\Blueprint Plan OdysseyDNA.docx`.

## Create and use a graph

Click the connected-nodes toolbar icon to open the dockable **Blueprint Graph Manager**. You can also use **Animation Suite > Animation graph > Open Blueprint Graph Manager**. The manager shares graph selection, enable state, scene overrides, curve watch and recording bake controls with Animation Suite; opening it does not create or enable a graph. Its tab can be closed, reopened, docked or floated with the other toolboxes.

In either location, enter a name and choose **Create graph**. This creates a normal Unreal Animation Blueprint for the selected character's skeleton under `/Game/Odyssey/AnimationGraphs`. The Blueprint opens in Unreal's standard editor. The initial AnimGraph is:

`Current Performance Source -> Strength -> OdysseyDNA Output -> Output Pose`

The default strength is 1. Current Performance contains the existing incoming tuning, expression profile, selected recording, poses, loops and enabled camera contribution. It is already combined: do not add those individual sources again unless that duplication is intentional. Disable the graph to restore the existing preview pipeline. A missing, incompatible or failed Blueprint falls back to that pipeline and reports the problem.

Use **Open graph** to edit the selected Blueprint. Right-click the graph and search for **OdysseyDNA**. Compile changes to update the preview. Existing Unreal reroute nodes, comments, variables, functions, debugging and Pose Watch remain available. The Event Graph can drive parameters; frame-by-frame facial composition belongs in the AnimGraph.

## Nodes

| Node | Behaviour |
| --- | --- |
| Source | Choose Current Performance, combined LipSync, separated Speech/manual, generated Directions, Recorded Animation, Poses and Loops, or Camera. Missing sources are neutral. |
| Apply Expression Profile | Select an existing expression profile and its input source. The editor evaluates its incoming tuning, poses, loops, head layer and speech-transition settings at the graph clock. The profile does not recursively select another graph. |
| Region Mask | Keep a facial region, head, neck, or selected native control. Excluded regions do not override a mixer's base. |
| Strength | Scale the selected region or control. A named strength parameter can override the node default. |
| Response Curve | Remap normalized values using a standard Unreal Curve Float asset. |
| Clamp | Limit selected facial controls to a minimum/maximum. |
| Performance Mixer | Layer a region over a base with a weight, Blend/Add/Override/Multiply, and optional speech protection. Protection preserves mouth/jaw speech and allows eye/brow/ear expression. Multiply affects facial curves only. |
| Screenplay Direction | Evaluate the original direction target using its saved A/B/C seconds, or override those timings in the node. Character, dialogue identifier and control labels remain available in the input snapshot. |
| Transition / Hold / Release | Apply a smooth A/B/C envelope from absolute recording time, with start offset and optional loop. Values are seconds. Backward scrubbing does not accumulate state. |
| Eyes: Look Direction | Set either or both eyes. Horizontal -1/+1 means left/right; vertical -1/+1 means down/up; zero is neutral. |
| Head Direction | Set head yaw, pitch and tilt, with an adjustable share distributed across supported neck bones. |
| Look at Target | Convert a character-space target direction into coordinated eyes and head/neck movement. Use the Blueprint Direction to Target helper for world-space targets. Eye/head strengths and yaw/pitch limits are separately adjustable; the eyes aim relative to the head contribution. |
| Character Filter | Pass the base only when its character matches; otherwise output neutral. Empty filter accepts all. |
| Output | Produce finite normalized facial controls and supported head/neck transforms, removing internal routing markers. |

Processing nodes have an Enabled pin: disabling one passes its base through. A disabled Source emits neutral. Runtime facial values are clamped to [0,1]. A mask determines which layer channels participate; missing channels preserve the mixer's base. Choose Selected Control and use the Facial Control picker for the same names as LipSync. Opposing directions on a centered slider are selected together. These selections address the rig channels used by a control; they do not recover separate semantic layers from a flattened performance. The advanced Native Control Override field/pin can select a specific `CTRL_expressions_*` channel. Head/neck selections operate on the resulting bone transform; use the dedicated movement nodes to change individual axes. Head/neck motion is reference-relative; non-head skeleton tracks are not authored by these nodes.

## Profiles and scene overrides

Apply Expression Profile is an independent source: select the existing asset and the incoming performance to process. LipSync is the default input. Using Current Performance can apply tuning twice if it already contains the same profile. Use mixers to combine independently evaluated profiles. Missing/invalid profile assets fall back to the existing preview pipeline. Profile changes invalidate cached evaluation without changing the original keys.

Expression profiles save the selected graph, its enabled state and named parameter overrides alongside their existing curves, blends and layers. Selecting another character retains the selection and overrides; a different skeleton requires a compatible graph.

The default template uses the `ExpressionStrength` parameter. The Animation graph group's scene override field can change it without editing the graph asset. Enter a parameter name matching a node's Strength Parameter or Weight Parameter and adjust its value. Clearing the override returns to the node's default. Save a separate expression profile for a scene to preserve its overrides. Existing ancillary profiles remain independent and feed Current Performance as before.

The curve inspector shows a named output value, recording time and output curve count. Unreal Pose Watch provides inspection of individual animation nodes.

## LipSync exchange

The existing version-one combined Curves packet is retained. New packets additionally carry Character and Layers.Speech / Layers.Directions. Speech includes manual performance and transient slider overrides; Directions includes unedited generated screenplay-control layers. Manual/locked controls and a direct slider override take ownership from the generated direction source. The source recording is never mutated when partitioning.

The receiver validates each layer atomically and clears absent metadata when a legacy frame arrives. Legacy senders still drive combined LipSync, but separate sources are unavailable. Already flattened imported curves cannot be reconstructed into their original instructions. Regenerating recordings with explicit A/B/C directions now saves cue character, dialogue identifier, control names, original targets and timing. The current cue travels in DirectionCue and can be retimed with Screenplay Direction. Older recordings retain their sampled Directions source; regeneration is needed for original cue metadata. The cue is the latest started instruction for the selected performance, and manual control ownership takes priority.

Graph envelopes use one absolute recording clock. For the graph's Current Performance and Poses/Loops sources, configured loops and idle blinks are sampled at that clock. Live capture is naturally time-varying: reproducing it later requires recording it. Conventional Unreal Sequence Player nodes have their own time accumulation; use Sequence Evaluator with explicit time when deterministic scrubbing is required.

## Recording and baking

**Record animation** captures the final graph-evaluated face and head/neck result, including live inputs. It retains the existing saved-take workflow.

**Bake selected recording (30 fps)** evaluates a loaded recording plus current poses/loops through the graph and saves a new Animation Sequence. It samples exact timeline times, includes the final endpoint, and retains the character's reference pose. Source animation keys and playback state are not edited. It is limited to five minutes and the recorder's key budget. Graphs containing live-source or Screenplay Direction nodes are rejected for offline baking; record them during playback instead, so the incoming data is available.

## Runtime integration

The evaluation structs, nodes, instance and Blueprint helpers live in the **OdysseySDK runtime module**. They have no Slate or editor dependencies. Graph node authoring classes live in **OdysseyDNANodes**, an UncookedOnly module. The preview host, capture adapters, profile editors and baking remain in **OdysseySDKEditor**.

Use `OdysseyDNAAnimationInstance` as the AnimBlueprint parent. Publish a `FOdysseyDNAInputs` snapshot with **Set Odyssey DNA Inputs** on the game thread before animation evaluation. This updates matching main and linked instances. Native nodes copy inputs into their animation proxy before evaluation. Apply Expression Profile consumes prepared ProfileSources snapshots, keyed with the Profile Input Key helper. The preview supplies them from existing editor assets; a packaged runtime adapter must supply them or use baked animation. Editor profile references are not collected as runtime dependencies. Standard Unreal linked animation graphs/layers can contain these nodes; the calling Blueprint must arrange the linked layer and supply inputs.

The graph produces facial control curves and head/neck pose data. A game character must route its facial control output into its existing RigLogic setup, and combine its body pose appropriately. The OdysseyDNA editor preview performs that final RigLogic application automatically. Creating a graph does not replace a game's MetaHuman Animation Blueprint or configure a packaged game's live transport.

## Reusable setups

Build a Look-at-speaker setup from Direction to Target, Look at Target, Transition / Hold / Release and a regional mixer. Unreal collapsed graphs and Linked Animation Layers can package reusable chains. Creating a graph does not automatically generate those composites or wire a game character; packaged-game integration requires its own project validation.

The friendly-control catalog is generated from LipSync FacialLayerAuthoring.Controls. When that vocabulary changes, rebuild Odyssey.dll, compile Tools/ExportControlCatalog.cs as x86 against it, and run the exporter with Source/OdysseySDK/Private/OdysseyDNAControlCatalog.inl as its output.
