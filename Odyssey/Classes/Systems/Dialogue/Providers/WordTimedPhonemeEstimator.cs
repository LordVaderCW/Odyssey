// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Threading;
using Odyssey.Classes.Systems.Dialogue.Alignment;
using Odyssey.Classes.Systems.Dialogue.Phonetics;

namespace Odyssey.Classes.Systems.Dialogue.Providers
{
    /// <summary>Previsualization estimates within acoustic word boundaries; never phoneme forced alignment.</summary>
    public sealed class WordTimedPhonemeEstimator
    {
        private readonly ScriptPhonemeGenerator generator;
        /// <summary>Uses a caller-supplied pronunciation dictionary and optional grapheme fallback.</summary>
        public WordTimedPhonemeEstimator(IPronunciationProvider dictionary, IPronunciationProvider fallback)
        { generator = new ScriptPhonemeGenerator(dictionary, fallback); }

        /// <summary>Subdivides each positive word interval into estimated phones, retaining silent gaps and zero phoneme confidence. Overlapping word intervals are clipped to the preceding end; fully overlapped and zero-length intervals are omitted.</summary>
        public PhonemeResource Generate(WordRecognitionResult recognition, CancellationToken cancellation)
        {
            if (recognition == null) throw new ArgumentNullException("recognition");
            recognition.Validate(); cancellation.ThrowIfCancellationRequested();
            var result = new PhonemeResource { Language = recognition.Language, Estimated = true,
                Provider = "Estimated phone subdivisions of acoustic words from " + recognition.Provider + "; not phoneme forced alignment" };
            double cursor = 0;
            foreach (var word in recognition.Words)
            {
                cancellation.ThrowIfCancellationRequested();
                double start = Math.Max(cursor, Math.Min(recognition.Duration, word.Start));
                double end = Math.Min(recognition.Duration, word.End);
                if (end <= start) continue;
                if (start > cursor) result.Items.Add(new TimedPhoneme { Symbol = "SIL", Word = "", Start = cursor, End = start, Confidence = 0 });
                var phones = new List<TimedPhoneme>();
                foreach (var phone in generator.Generate(word.Text, recognition.Language, 150, 0, cancellation).Items)
                    if (phone.Symbol != "SIL") phones.Add(phone);
                if (phones.Count == 0) phones.Add(new TimedPhoneme { Symbol = "UNK" });
                for (int i = 0; i < phones.Count; ++i)
                    result.Items.Add(new TimedPhoneme { Symbol = phones[i].Symbol, Word = word.Text,
                        Start = start + (end - start) * i / phones.Count,
                        End = i == phones.Count - 1 ? end : start + (end - start) * (i + 1) / phones.Count, Confidence = 0 });
                cursor = end;
                if (result.Items.Count > 1000000) throw new FormatException("Estimated phoneme limit exceeded.");
            }
            if (cursor < recognition.Duration) result.Items.Add(new TimedPhoneme { Symbol = "SIL", Word = "", Start = cursor, End = recognition.Duration, Confidence = 0 });
            result.Validate(); return result;
        }
    }
}
