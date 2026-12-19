# Local speech and alignment setup

The Release build includes these scripts in `Powershell`, beside the application.
Keep this entire folder together: the scripts need the path helper and both
dependency lock files. The Python workers remain in the application's `Providers`
folder.

From the extracted application directory, run:

```powershell
.\Powershell\Setup-SpeechProvider.ps1
.\Powershell\Setup-AlignmentProvider.ps1
```

Use Windows x64. Speech setup requires an existing x64 Python installation with
`venv` (validated with Python 3.13). If `python` is not on PATH, provide its full
path with `-Python 'C:\Path\To\python.exe'`. Alignment setup installs its own
isolated Python environment and requires `tar` on PATH.

Setup downloads dependencies and English model files. Recognition and alignment
then run locally; the workers do not upload recordings or transcripts. See
`DEPENDENCIES.md` for model versions and dependency/licence information.

The scripts select the same shared `Tools` directory as LipSync. In a source
checkout or `Build\x86\Release` build, this is `Build\Tools`. For an extracted
application folder, it is normally the sibling `Tools` folder, one level above
the application directory. Keep that folder in place after setup.

`-Destination` overrides the environment directory. If you use it, configure
LipSync's existing `ODYSSEY_SPEECH_PYTHON` and `ODYSSEY_SPEECH_MODEL` overrides for
recognition, or `ODYSSEY_ALIGNMENT_ROOT` for alignment, to match your location.

Source-checkout users can still run the original scripts directly from
`OdysseyLipSync\Providers`; Release builds copy them automatically.
