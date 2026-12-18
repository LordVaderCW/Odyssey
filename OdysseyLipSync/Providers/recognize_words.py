"""Local acoustic recognition worker. No manuscript or audio is sent to a service."""
import argparse
import json
import math
import os
from pathlib import Path
import sys


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--request", required=True)
    parser.add_argument("--output", required=True)
    args = parser.parse_args()
    request_path = Path(args.request)
    if request_path.stat().st_size > 65536:
        raise ValueError("Recognition request exceeds 64 KB")
    request = json.loads(request_path.read_text(encoding="utf-8-sig"))
    if request.get("Format") != "odyssey.speech-request" or request.get("Version") != 1:
        raise ValueError("Unsupported recognition request")
    if request.get("Language") != "en":
        raise ValueError("The installed small.en provider supports English only")
    audio_path = Path(request["AudioPath"])
    model_path = Path(request["ModelDirectory"])
    if not audio_path.is_file() or not model_path.is_dir():
        raise ValueError("Local audio file or installed acoustic model is missing")
    from faster_whisper import WhisperModel
    model = WhisperModel(str(model_path), device="cpu", compute_type="int8", cpu_threads=4, local_files_only=True)
    # Short, low-pitched replies can be classified as silence by VAD. Decode the
    # complete recording; script matching never supplies invented spoken words.
    segments, info = model.transcribe(str(audio_path), language="en", beam_size=5,
                                     word_timestamps=True, vad_filter=False,
                                     condition_on_previous_text=False)
    words = []
    for segment in segments:
        for word in segment.words or []:
            if not all(math.isfinite(v) for v in (word.start, word.end, word.probability)):
                raise ValueError("Recognizer produced non-finite timing or confidence")
            words.append({"Text": word.word.strip(), "Start": word.start, "End": word.end,
                          "Confidence": word.probability})
            if len(words) > 100000:
                raise ValueError("Recognition exceeds 100,000 words")
        print("Recognized through %.2f seconds" % segment.end, flush=True)
    result = {"Format": "odyssey.words", "Version": 1,
              "Provider": "faster-whisper 1.2.1 / small.en / CPU int8 / full-audio v2",
              "Language": "en", "Duration": info.duration, "Words": words}
    destination = Path(args.output)
    temporary = destination.with_suffix(destination.suffix + ".partial")
    temporary.write_text(json.dumps(result, ensure_ascii=False, allow_nan=False), encoding="utf-8")
    os.replace(temporary, destination)


if __name__ == "__main__":
    try:
        main()
    except Exception as error:
        print(str(error), file=sys.stderr)
        sys.exit(1)
