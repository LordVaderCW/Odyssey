# Odyssey speech plugin 1.0.0

LipSync builds Speech.cs with the .NET Framework C# 4 compiler against
Odyssey.dll. The build installs the script, plugin.xml and OdysseySpeech.dll
together under Plugins/Speech in the application directory. On a fresh build,
the SDK library in Plugins/InstalledPlugins.xml lists odyssey.lipsync.speech.
Existing plugin registries are preserved. To merge an older registry, add the
InstalledPlugin entry from the source registry. The SDK plugin manager reads
the manifest and checks the required files. The host binds
both typed entry points in OdysseyLipSync.Plugins.Speech before use.

* Recognize takes the Python path, worker, model directory, recording path
  and cancellation token. It returns the SDK WordRecognitionResult.
* Align takes the runtime, worker, models, decoded PCM, recognised words
  and cancellation token. It returns the SDK ForcedAlignmentResult.

Plugins lists additional enabled SDK registrations whose manifest declares
OdysseyLipSync under Compatibility/Application. Their type, version and
description are visible for inspection. Only the bundled assembly is loaded. Opening a project, viewing a manifest
or pressing Refresh never compiles user text. Refresh checks local files.
Rebuild and restart to use a changed script. This release has no general
third-party code installer.

If the package cannot bind, the host reports the reason in View > Output
and uses the same SDK providers directly. A job that has already started
is never repeated automatically. Missing worker dependencies still need
[local provider setup](../../Providers/SETUP.md). The existing environment
overrides for Python, workers, model and alignment root remain in effect.
Acoustic models, provider scripts, match caches, manual timing edits and
animation generation remain outside the adapter.
