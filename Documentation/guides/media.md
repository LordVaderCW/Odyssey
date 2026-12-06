# Models, images, and audio

## Models

`Systems.ModelSystem` groups ASCII model handling, geometry, animations, preview,
extraction and export. `clsGLTFExporter` is the glTF export entry point. Keep
related resource files and game context available when resolving model data;
a model can depend on other model or texture resources.

ASCII animation loading supports named-node matching and supermodel lookup.
`AsciiAnimations.cs` contains retained GhostRigger attribution. The exact upstream
repository, revision and licence are **missing**; the source header and
[third-party notices](../../THIRD-PARTY-NOTICES.md) record this explicitly.

A complete compatibility matrix for every model variant, animation controller
and target renderer has not yet been documented. Exported geometry should be
reviewed in the target application; export alone does not reconstruct a full
game scene or all material behaviour.

## Images and textures

The texture and image-editor systems decode game textures and common image
formats. The terminal's `image` commands provide inspection and conversion;
`unreal texture` prepares PNG output through the SDK. Consult `help image` and
`help unreal` for exact argument forms.

Batch extraction and its resource, result, progress and container types share
`Odyssey.Classes.Systems.Texture.Extraction`. Format codecs remain under
`Odyssey.Classes.Systems.FileFormats.Media`.

The Unreal editor texture importer converts through the SDK and creates a new,
unsaved `Texture2D` under `/Game/Odyssey`. Decoded image import does not implement
all TXI material semantics, animated materials or complete game-material assembly.

## Audio and architecture

The supplied `fmodex.dll` is x86. `FMODCL.dll` is its managed wrapper. They are
third-party dependencies and retain their own licensing terms. Do not add the
native DLL as a managed assembly reference.

Audio data inspection is available in an x64 terminal, but the FMOD playback
backend requires an x86 process and reports that requirement when initialized
from x64. Use an x86 SDK host for playback. The Unreal adapter remains Win64 and
starts the x86 terminal out of process, so it can use the supplied FMOD binaries.

The precise FMOD redistribution terms and dependency provenance are not yet
included in this checkout. See the third-party notices before preparing a
redistribution package.
