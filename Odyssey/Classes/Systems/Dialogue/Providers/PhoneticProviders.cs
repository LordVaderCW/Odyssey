// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using Odyssey.Classes.Systems.Dialogue.Audio;
using Odyssey.Classes.Systems.Dialogue.Phonetics;

namespace Odyssey.Classes.Systems.Dialogue.Providers
{
    /// <summary>Interchangeable audio-only recognizer. Implementations must perform acoustic recognition.</summary>
    public interface IPhonemeRecognitionProvider
    {
        /// <summary>Recognizes timed speech without requiring a screenplay.</summary>
        PhonemeResource Recognize(PcmAudio audio, string language, CancellationToken cancellation);
    }
    /// <summary>Interchangeable acoustic forced-aligner, independent of desktop and animation code.</summary>
    public interface IForcedAlignmentProvider
    {
        /// <summary>Aligns known words to recorded speech using an acoustic model.</summary>
        PhonemeResource Align(PcmAudio audio, string transcript, string language, CancellationToken cancellation);
    }
    /// <summary>Pronunciation source supporting alternative pronunciations.</summary>
    public interface IPronunciationProvider
    {
        /// <summary>Returns ARPABET phone arrays, or an empty list when unknown.</summary>
        IList<string[]> Pronounce(string word, string language);
    }
    /// <summary>Loads user-supplied CMU-style dictionaries without redistributing a third-party lexicon.</summary>
    public sealed class PronunciationDictionary : IPronunciationProvider
    {
        private readonly Dictionary<string, List<string[]>> entries = new Dictionary<string, List<string[]>>(StringComparer.OrdinalIgnoreCase);
        /// <summary>Loads WORD PHONE PHONE entries; WORD(2) adds an alternative pronunciation.</summary>
        public void Load(TextReader reader)
        {
            if (reader == null) throw new ArgumentNullException("reader");
            var parsed = new Dictionary<string, List<string[]>>(StringComparer.OrdinalIgnoreCase); string line; int count = 0;
            while ((line = reader.ReadLine()) != null)
            {
                if (++count > 1000000 || line.Length > 4096) throw new FormatException("Dictionary limit exceeded.");
                line = line.Trim(); if (line.Length == 0 || line.StartsWith(";;;")) continue;
                var parts = Regex.Split(line, @"\s+"); if (parts.Length < 2) throw new FormatException("Dictionary entry has no phones.");
                string word = Regex.Replace(parts[0], @"\(\d+\)$", ""); var phones = new string[parts.Length - 1];
                for (int i = 1; i < parts.Length; ++i) { phones[i - 1] = Regex.Replace(parts[i].ToUpperInvariant(), "[012]$", ""); if (!Regex.IsMatch(phones[i - 1], "^[A-Z]+$")) throw new FormatException("Invalid ARPABET symbol."); }
                List<string[]> alternatives; if (!parsed.TryGetValue(word, out alternatives)) { alternatives = new List<string[]>(); parsed.Add(word, alternatives); } alternatives.Add(phones);
            }
            entries.Clear(); foreach (var item in parsed) entries.Add(item.Key, item.Value);
        }
        /// <summary>Returns owned copies of English dictionary pronunciations.</summary>
        public IList<string[]> Pronounce(string word, string language)
        {
            var result = new List<string[]>(); List<string[]> values;
            if (language != null && language.StartsWith("en", StringComparison.OrdinalIgnoreCase) && entries.TryGetValue(word, out values)) foreach (var value in values) result.Add((string[])value.Clone());
            return result;
        }
    }
    /// <summary>English rule-based fallback for previs; not a recognizer or production pronunciation model.</summary>
    public sealed class EnglishGraphemeProvider : IPronunciationProvider
    {
        /// <summary>Produces approximate English ARPABET phones; unsupported languages produce no pronunciation.</summary>
        public IList<string[]> Pronounce(string word, string language)
        {
            var result = new List<string[]>(); if (language == null || !language.StartsWith("en", StringComparison.OrdinalIgnoreCase)) return result;
            var phones = new List<string>(); word = word.ToLowerInvariant();
            string[] letters = { "AE", "B", "K", "D", "EH", "F", "G", "HH", "IH", "JH", "K", "L", "M", "N", "AA", "P", "K", "R", "S", "T", "AH", "V", "W", "K S", "Y", "Z" };
            var pairs = new Dictionary<string, string> { { "sh", "SH" }, { "ch", "CH" }, { "th", "TH" }, { "ng", "NG" }, { "ph", "F" }, { "ee", "IY" }, { "oo", "UW" }, { "ow", "AW" }, { "oy", "OY" }, { "ai", "EY" }, { "ay", "EY" } };
            for (int i = 0; i < word.Length; ++i)
            {
                string phone;
                if (i + 1 < word.Length && pairs.TryGetValue(word.Substring(i, 2), out phone)) { phones.Add(phone); ++i; }
                else if (word[i] >= 'a' && word[i] <= 'z') phones.AddRange(letters[word[i] - 'a'].Split(' '));
                else if (word[i] != '\'') phones.Add("UNK");
            }
            if (phones.Count != 0) result.Add(phones.ToArray()); return result;
        }
    }
    /// <summary>Deterministic estimated script timing with explicit provenance and zero acoustic confidence.</summary>
    public sealed class ScriptPhonemeGenerator
    {
        private readonly IPronunciationProvider dictionary, fallback;
        /// <summary>Accepts language-specific pronunciation providers; either provider may be null.</summary>
        public ScriptPhonemeGenerator(IPronunciationProvider dictionary, IPronunciationProvider fallback) { this.dictionary = dictionary; this.fallback = fallback; }
        /// <summary>Estimates word/phone times at a configured speaking rate; punctuation contributes pauses.</summary>
        public PhonemeResource Generate(string text, string language, double wordsPerMinute, double trailingPause, CancellationToken cancellation)
        {
            if (text == null || text.Length > 1000000 || language == null || Double.IsNaN(wordsPerMinute) || wordsPerMinute < 40 || wordsPerMinute > 400 || Double.IsNaN(trailingPause) || trailingPause < 0 || trailingPause > 60) throw new ArgumentException("Invalid script generation parameters.");
            var result = new PhonemeResource { Language = language, Estimated = true, Provider = "Script estimate; dictionary with optional grapheme fallback (not acoustic alignment)" }; double time = 0;
            foreach (Match match in Regex.Matches(text, @"[\p{L}\p{N}']+|[.,!?;:]"))
            {
                cancellation.ThrowIfCancellationRequested(); string word = match.Value;
                if (word.Length == 1 && ".,!?;:".IndexOf(word[0]) >= 0) { Add(result, "SIL", "", time, time + (word == "," ? 0.12 : 0.25)); time = result.Items[result.Items.Count - 1].End; continue; }
                IList<string[]> choices = dictionary == null ? null : dictionary.Pronounce(word, language);
                if (choices == null || choices.Count == 0) choices = fallback == null ? null : fallback.Pronounce(word, language);
                string[] phones = choices == null || choices.Count == 0 ? new[] { "UNK" } : choices[0];
                if (phones.Length == 0) phones = new[] { "UNK" };
                double duration = 60.0 / wordsPerMinute / phones.Length;
                foreach (string phone in phones) { Add(result, phone, word, time, time + duration); time += duration; }
            }
            if (trailingPause > 0) Add(result, "SIL", "", time, time + trailingPause); result.Validate(); return result;
        }
        private static void Add(PhonemeResource result, string phone, string word, double start, double end)
        { result.Items.Add(new TimedPhoneme { Symbol = phone, Word = word, Start = start, End = end, Confidence = 0 }); }
    }
}
