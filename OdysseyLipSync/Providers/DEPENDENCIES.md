# Optional local speech provider

The managed SDK and C++ application do not load Python packages. The optional
recognition process uses the versions recorded in `requirements.lock.txt`, tested
with Python 3.13.7 x64 on Windows. Installation belongs under `Build/Tools`, outside
the SDK and project sources. No existing Python installation is modified.

Primary components:

* [faster-whisper 1.2.1](https://github.com/SYSTRAN/faster-whisper/tree/v1.2.1), MIT.
* [CTranslate2](https://github.com/OpenNMT/CTranslate2), MIT; CPU int8 execution.
* [PyAV 16.0.1](https://github.com/PyAV-Org/PyAV), BSD-3-Clause. Its wheels include
  FFmpeg libraries with their own licence notices; retain the installed wheel's
  notices and review redistribution requirements before packaging a distribution.
* [Systran/faster-whisper-small.en](https://huggingface.co/Systran/faster-whisper-small.en),
  MIT model card, revision `d1d751a5f8271d482d14ca55d9e2deeebbae577f`.

Model files are downloaded during explicit setup. Runtime recognition sets
`HF_HUB_OFFLINE=1`, uses a local model directory with `local_files_only=True`, and
passes local recording paths. The worker does not send recordings, transcripts or
manuscripts to a hosted transcription service.

`recognize_words.py` speaks the version-one `odyssey.speech-request` / `odyssey.words`
JSON protocol described in `../Documentation/RESOURCE_FORMATS.md`. It recognizes
English words and their model-derived timestamps. It is not a forced aligner or
phoneme recognizer. Coverage, pronunciation quality, names and short utterance
boundaries need review. Automatic downloads are deliberately absent from the
application's recognition command.

MP3 desktop import is separate native Media Foundation decoding and does not need
this Python environment. Word import uses the framework's WindowsBase assembly.
