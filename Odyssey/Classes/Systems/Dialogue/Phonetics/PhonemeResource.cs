// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Dialogue.Phonetics
{
    /// <summary>A timed phoneme with source word and optional IPA transcription.</summary>
    public sealed class TimedPhoneme
    {
        /// <summary>Initializes an unknown phoneme.</summary>
        public TimedPhoneme() { Symbol = "UNK"; Ipa = ""; Word = ""; }
        /// <summary>ARPABET base symbol, GASP (nonverbal intake), SIL, or UNK.</summary>
        public string Symbol { get; set; }
        /// <summary>Optional International Phonetic Alphabet representation.</summary>
        public string Ipa { get; set; }
        /// <summary>Source word; empty for silence.</summary>
        public string Word { get; set; }
        /// <summary>Start time in seconds.</summary>
        public double Start { get; set; }
        /// <summary>End time in seconds.</summary>
        public double End { get; set; }
        /// <summary>Provider confidence in [0,1]; zero for rule-based estimates.</summary>
        public double Confidence { get; set; }
        /// <summary>True when timings have been manually corrected.</summary>
        public bool Manual { get; set; }
    }
    /// <summary>Versioned timed phonetic sequence independent of UI, audio devices and engines.</summary>
    public sealed class PhonemeResource
    {
        /// <summary>Creates a new version-one phonetic resource.</summary>
        public PhonemeResource() { Format = "ophn"; Version = 1; DialogueId = ""; Language = "en"; Provider = ""; Items = new List<TimedPhoneme>(); }
        /// <summary>Schema discriminator.</summary>
        public string Format { get; set; }
        /// <summary>Schema version.</summary>
        public int Version { get; set; }
        /// <summary>Associated dialogue identifier, or empty for audio-only work.</summary>
        public string DialogueId { get; set; }
        /// <summary>Pronunciation language tag.</summary>
        public string Language { get; set; }
        /// <summary>Provider name and provenance.</summary>
        public string Provider { get; set; }
        /// <summary>True for estimated rather than acoustically aligned timings.</summary>
        public bool Estimated { get; set; }
        /// <summary>Ordered, nonoverlapping phoneme intervals.</summary>
        public List<TimedPhoneme> Items { get; set; }
        /// <summary>Checks numerical bounds, ordering and metadata.</summary>
        public void Validate()
        {
            if (Format != "ophn" || Version != 1 || Language == null || Provider == null || Items == null || Items.Count > 1000000) throw new FormatException("Invalid phoneme resource.");
            Guid id; if (DialogueId == null || (DialogueId.Length != 0 && !Guid.TryParse(DialogueId, out id))) throw new FormatException("Invalid phoneme dialogue identifier.");
            double end = 0;
            foreach (var item in Items)
            {
                if (item == null || String.IsNullOrEmpty(item.Symbol) || item.Symbol.Length > 32 || item.Word == null || item.Ipa == null || !Finite(item.Start) || !Finite(item.End) || item.Start < end || item.End <= item.Start || item.End > 86400 || !Finite(item.Confidence) || item.Confidence < 0 || item.Confidence > 1)
                    throw new FormatException("Invalid phoneme interval or confidence.");
                end = item.End;
            }
        }
        private static bool Finite(double value) { return !Double.IsNaN(value) && !Double.IsInfinity(value); }
    }
}
