"""Local English acoustic forced alignment; no downloads and no estimated-phone fallback."""
import argparse
import json
import math
import os
from pathlib import Path
import re
import subprocess
import sys

ARPABET = set("AA AE AH AO AW AY B CH D DH EH ER EY F G HH IH IY JH K L M N NG OW OY P R S SH T TH UH UW V W Y Z ZH".split())


def tokens(text):
    text = text.lower().replace("’", "'").replace("‘", "'")
    if re.search(r"\d", text):
        raise ValueError("Spell out numbers in the transcript before phoneme alignment: " + text)
    return re.findall(r"[a-z]+(?:'[a-z]+)*", text)


def run_mfa(arguments, job):
    # The SDK owns this complete process tree, including Kaldi children, for cancellation.
    # Windows console-script launchers embed an absolute interpreter path. Calling
    # the module through this interpreter keeps relocated provider installs usable.
    command = [sys.executable, "-m", "montreal_forced_aligner"] + arguments
    completed = subprocess.run(command, cwd=job, check=False)
    if completed.returncode:
        raise RuntimeError("MFA failed (exit %d). See processing output above." % completed.returncode)


def align(request, output):
    import numpy as np
    import soundfile as sf
    from scipy.signal import resample_poly

    if request.get("Format") != "odyssey.alignment-request" or request.get("Version") != 1:
        raise ValueError("Unsupported alignment request")
    recognition = request["Recognition"]
    if recognition["Language"] != "en":
        raise ValueError("This installed model supports English only")
    words = recognition["Words"]
    if not words or len(words) > 100000:
        raise ValueError("Transcript is empty or too large")
    model = Path(request["ModelDirectory"])
    job = output.parent
    corpus, aligned = job / "corpus", job / "aligned"
    corpus.mkdir()
    samples, rate = sf.read(request["AudioPath"], dtype="float32", always_2d=True)
    duration = len(samples) / rate
    samples = samples.mean(axis=1)
    if rate != 16000:
        divisor = math.gcd(rate, 16000)
        samples = resample_poly(samples, 16000 // divisor, rate // divisor)
    if abs(duration - recognition["Duration"]) > .1:
        raise ValueError("Transcript duration does not match recording")
    # Partition at recognized word boundaries with silence margins. These rough times
    # select audio chunks only; every output boundary comes from Kaldi's acoustic alignment.
    groups, current = [], []
    for word in words:
        if not (0 <= word["Start"] <= word["End"] <= duration + .1):
            raise ValueError("Invalid transcript timestamp")
        if current and (word["Start"] - current[-1]["End"] > .35 or word["End"] - current[0]["Start"] > 12):
            groups.append(current)
            current = []
        current.append(word)
    if current:
        groups.append(current)
    vocabulary, segments = set(), []
    for i, group in enumerate(groups):
        text = " ".join(token for word in group for token in tokens(word["Text"]))
        if not text:
            raise ValueError("Transcript segment contains no words")
        vocabulary.update(text.split())
        left = 0 if i == 0 else (groups[i-1][-1]["End"] + group[0]["Start"]) / 2
        right = duration if i == len(groups)-1 else (group[-1]["End"] + groups[i+1][0]["Start"]) / 2
        start = max(left, group[0]["Start"] - .25)
        end = min(right, group[-1]["End"] + .25, duration)
        first, last = round(start * 16000), round(end * 16000)
        if last <= first:
            raise ValueError("Empty alignment segment")
        name = "segment_%05d" % i
        sf.write(corpus / (name + ".wav"), samples[first:last], 16000, subtype="PCM_16")
        (corpus / (name + ".lab")).write_text(text, encoding="utf-8")
        segments.append((name, first / 16000, (last-first) / 16000, text.split()))
    known, dictionary = set(), []
    for line in (model / "english_us_arpa.dict").read_text(encoding="utf-8").splitlines():
        fields = line.split()
        if fields and fields[0] in vocabulary:
            phones = [p for p in fields[1:] if re.fullmatch(r"[A-Z]+[012]?", p)]
            if phones:
                dictionary.append(fields[0] + "\t" + " ".join(phones))
                known.add(fields[0])
    # The English speech rig uses a soft nasal closure, without a final F bite.
    if "hmph" in vocabulary and "hmph" not in known:
        dictionary.append("hmph\tHH M")
        known.add("hmph")
    unknown = sorted(vocabulary - known)
    if unknown:
        g2p = model / "english_us_arpa_g2p.zip"
        if not g2p.exists():
            raise ValueError("Missing pronunciations; install G2P model or correct transcript: " + ", ".join(unknown))
        (job / "unknown.txt").write_text("\n".join(unknown), encoding="utf-8")
        run_mfa(["g2p", str(job / "unknown.txt"), str(g2p), str(job / "generated.dict"), "--num_jobs", "2", "--no_use_mp"], job)
        generated = (job / "generated.dict").read_text(encoding="utf-8").splitlines()
        dictionary.extend(generated)
        missing = set(unknown) - {line.split()[0] for line in generated if line.split()}
        if missing:
            raise ValueError("No pronunciation available for: " + ", ".join(sorted(missing)))
    (job / "pronunciation.dict").write_text("\n".join(dictionary) + "\n", encoding="utf-8")
    run_mfa(["align", str(corpus), str(job / "pronunciation.dict"), str(model / "english_us_arpa.zip"), str(aligned),
             "--output_format", "json", "--single_speaker", "--num_jobs", "2", "--no_use_postgres", "--clean", "--overwrite"], job)
    phones, aligned_words = [], []
    for name, offset, length, expected in segments:
        matches = list(aligned.rglob(name + ".json"))
        if len(matches) != 1:
            raise ValueError("MFA did not align segment " + name)
        data = json.loads(matches[0].read_text(encoding="utf-8"))
        wt = data["tiers"]["words"]["entries"]
        pt = data["tiers"]["phones"]["entries"]
        actual = [w[2] for w in wt if w[2] and w[2] not in {"<eps>", "sil"}]
        if actual != expected:
            raise ValueError("Aligned transcript differs in %s: %s" % (name, " ".join(actual)))
        for a, b, label in wt:
            if label and label not in {"<eps>", "sil"} and b > a:
                aligned_words.append(dict(Text=label, Start=offset+a, End=min(duration, offset+b), Confidence=0))
        for a, b, label in pt:
            if b <= a:
                continue
            symbol = re.sub(r"[012]$", "", label)
            if symbol in {"sil", "sp", "", "<eps>"}:
                symbol = "SIL"
            elif symbol not in ARPABET:
                raise ValueError("Unsupported aligned phone: " + label)
            word = next((w[2] for w in wt if w[0] <= (a+b)/2 <= w[1]), "") if symbol != "SIL" else ""
            phones.append(dict(Symbol=symbol, Ipa="", Word=word, Start=offset+a, End=min(duration, offset+b), Confidence=0, Manual=False))
    # Explicit neutral intervals fill real gaps between acoustic segments.
    complete, previous = [], 0.0
    for phone in phones:
        if phone["Start"] < previous - 1e-6:
            raise ValueError("Acoustic phone intervals overlap")
        phone["Start"] = max(previous, phone["Start"])
        if phone["Start"] > previous:
            complete.append(dict(Symbol="SIL", Ipa="", Word="", Start=previous, End=phone["Start"], Confidence=0, Manual=False))
        complete.append(phone)
        previous = phone["End"]
    if previous < duration:
        complete.append(dict(Symbol="SIL", Ipa="", Word="", Start=previous, End=duration, Confidence=0, Manual=False))
    provider = "Montreal Forced Aligner 3.3.7 / english_us_arpa; acoustic word + phone alignment; confidence unavailable"
    result = dict(Format="odyssey.alignment", Version=1,
                  Words=dict(Format="odyssey.words", Version=1, Provider=provider, Language="en", Duration=duration, Words=aligned_words),
                  Phonemes=dict(Format="ophn", Version=1, DialogueId="", Language="en", Provider=provider, Estimated=False, Items=complete), ReviewWords=unknown)
    temporary = output.with_suffix(".tmp")
    temporary.write_text(json.dumps(result, ensure_ascii=False, allow_nan=False), encoding="utf-8")
    os.replace(temporary, output)


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--request", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args()
    if args.request.stat().st_size > 16000000:
        raise ValueError("Alignment request exceeds 16 MB")
    align(json.loads(args.request.read_text(encoding="utf-8-sig")), args.output.resolve())
