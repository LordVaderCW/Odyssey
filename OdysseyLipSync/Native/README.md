# Standalone MetaHuman preview

`Build-MetaHuman.ps1` builds the native DNA reader, RigLogic evaluator and OpenGL
renderer for the existing desktop application. OpenRigLogic is Epic's MIT-licensed
library, pinned to commit `d3d329bbd6992ac38adc1c1b24203ceb998f75c0` (5.8).
The app does not load Unreal libraries, inspect an engine installation, or start an
engine process to display and animate its local DNA mesh.

Dependencies are downloaded into `Build/Tools/OpenRigLogic`; compiler files go to
`Build/obj/MetaHuman/<platform>`; the runtime DLL goes to the canonical application
output. The build copies license notices alongside the runtime data.

The optional default character is the user's locally supplied
`Game/MetaHuman/Template/face.dna`. The build copies it to
`Resources/MetaHuman/face.dna` beside the executable. This local character data is
excluded from Git; it is not part of the OpenRigLogic MIT source distribution.
A packaged application must include an appropriately supplied DNA file, or the
user can import their own head DNA through Settings > LipSync > Character Preview.
Imported files are copied into the application's local Characters library.

Evaluation uses selectable DNA LOD 0-3 geometry (UI levels 1-4), DNA neutral transforms, quaternion RigLogic joint
outputs, corrective blendshapes and linear skinning. Rendering shows neutral shaded
surfaces and independently toggled, section-coloured topology and joints, with depth testing.
Procedural sclera/iris/pupil textures follow the skinned eyeballs; the optical tear
shell stays transparent. Production skin textures, grooms, wrinkle materials and
clothing are not included in this geometric preview.
