// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using Odyssey.Classes.Systems.Dialogue.Script;

namespace Odyssey.Classes.Systems.Dialogue.Alignment
{
    /// <summary>One acoustically recognised word, with model confidence and recording-relative seconds.</summary>
    public sealed class RecognizedWord
    {
        /// <summary>Recognised text including optional punctuation.</summary>
        public string Text { get; set; }
        /// <summary>Recording-relative start in double-precision seconds.</summary>
        public double Start { get; set; }
        /// <summary>Recording-relative end in double-precision seconds.</summary>
        public double End { get; set; }
        /// <summary>Acoustic recognizer confidence in [0,1], not a calibrated alignment score.</summary>
        public double Confidence { get; set; }
    }

    /// <summary>Versioned acoustic word transcript. These timings are not phoneme-level forced alignment.</summary>
    public sealed class WordRecognitionResult
    {
        /// <summary>Initializes the word resource envelope.</summary>
        public WordRecognitionResult() { Format = "odyssey.words"; Version = 1; Words = new List<RecognizedWord>(); }
        /// <summary>Must be odyssey.words.</summary>
        public string Format { get; set; }
        /// <summary>Supported schema version, currently one.</summary>
        public int Version { get; set; }
        /// <summary>Recognizer/model provenance.</summary>
        public string Provider { get; set; }
        /// <summary>Recognised language code.</summary>
        public string Language { get; set; }
        /// <summary>Recording duration in seconds.</summary>
        public double Duration { get; set; }
        /// <summary>Recognised words in chronological order.</summary>
        public List<RecognizedWord> Words { get; set; }
        /// <summary>Rejects unsupported, oversized or malformed acoustic results.</summary>
        public void Validate()
        {
            if (Format != "odyssey.words" || Version != 1 || Words == null || Words.Count > 100000 ||
                String.IsNullOrWhiteSpace(Provider) || String.IsNullOrWhiteSpace(Language) || !Finite(Duration) || Duration <= 0 || Duration > 86400)
                throw new FormatException("Invalid acoustic word resource envelope.");
            double prior = 0;
            foreach (var word in Words)
            {
                if (word == null || String.IsNullOrWhiteSpace(word.Text) || word.Text.Length > 4096 || !Finite(word.Start) || !Finite(word.End) ||
                    word.Start < prior || word.End < word.Start || word.End > Duration + 0.1 || !Finite(word.Confidence) || word.Confidence < 0 || word.Confidence > 1)
                    throw new FormatException("Invalid acoustic word timing or confidence.");
                prior = word.Start;
            }
        }
        /// <summary>Deserializes bounded typed JSON and validates all timings.</summary>
        public static WordRecognitionResult FromJson(string json)
        {
            if (json == null || json.Length > 16000000) throw new FormatException("Acoustic resource exceeds 16 MB.");
            var serializer = new JavaScriptSerializer { MaxJsonLength = 16000000, RecursionLimit = 32 };
            var envelope = serializer.DeserializeObject(json) as Dictionary<string, object>;
            if (envelope == null || !envelope.ContainsKey("Format") || !envelope.ContainsKey("Version") || !envelope.ContainsKey("Words")) throw new FormatException("Acoustic envelope is missing.");
            var result = serializer.Deserialize<WordRecognitionResult>(json); result.Validate(); return result;
        }
        private static bool Finite(double number) { return !Double.IsNaN(number) && !Double.IsInfinity(number); }
    }

    /// <summary>Candidate association between a persistent dialogue ID and acoustically matched words.</summary>
    public sealed class DialogueAudioMatch
    {
        /// <summary>Persistent screenplay dialogue identifier.</summary>
        public string DialogueId { get; set; }
        /// <summary>Source scene heading.</summary>
        public string Scene { get; set; }
        /// <summary>Authored branch context, without inferred graph edges.</summary>
        public string BranchContext { get; set; }
        /// <summary>Speaker from the screenplay, not speaker diarization.</summary>
        public string Character { get; set; }
        /// <summary>Complete authored dialogue paragraph.</summary>
        public string Text { get; set; }
        /// <summary>First matched acoustic word start; omitted leading words are not invented.</summary>
        public double Start { get; set; }
        /// <summary>Last matched acoustic word end; omitted trailing words are not invented.</summary>
        public double End { get; set; }
        /// <summary>Number of authored tokens matched exactly after punctuation normalization.</summary>
        public int MatchedWords { get; set; }
        /// <summary>Number of authored tokens in this dialogue.</summary>
        public int ScriptWords { get; set; }
        /// <summary>Fraction of authored tokens with observed acoustic word matches.</summary>
        public double Coverage { get; set; }
        /// <summary>Mean model confidence of matched words; separate from script coverage.</summary>
        public double AcousticConfidence { get; set; }
        /// <summary>True for incomplete, short or low-confidence candidates. All results still require audition.</summary>
        public bool NeedsReview { get; set; }
    }

    /// <summary>Reviewable transcript-to-script matching report with recording provenance.</summary>
    public sealed class DialogueAudioMatchReport
    {
        /// <summary>Creates a version-one report.</summary>
        public DialogueAudioMatchReport() { Format = "odyssey.audio-match"; Version = 1; Matches = new List<DialogueAudioMatch>(); }
        /// <summary>Report discriminator.</summary>
        public string Format { get; set; }
        /// <summary>Report version.</summary>
        public int Version { get; set; }
        /// <summary>Recording filename, without a machine-specific directory.</summary>
        public string RecordingName { get; set; }
        /// <summary>SHA-256 of the recording used for recognition.</summary>
        public string RecordingSha256 { get; set; }
        /// <summary>Screenplay revision used for matching; absent in older reports.</summary>
        public string ScreenplaySha256 { get; set; }
        /// <summary>Required guided-project speaker, absent in older reports.</summary>
        public string SelectedCharacter { get; set; }
        /// <summary>True when the report retains every screenplay speaker, including non-animated dialogue.</summary>
        public bool IncludesAllSpeakers { get; set; }
        /// <summary>Underlying acoustic transcript and provenance.</summary>
        public WordRecognitionResult Recognition { get; set; }
        /// <summary>Recording token count used in matching.</summary>
        public int RecognizedTokens { get; set; }
        /// <summary>Recording tokens aligned to equal screenplay tokens.</summary>
        public int MatchedTokens { get; set; }
        /// <summary>Recognised token coverage; low values indicate missing text, revisions or incorrect recognition.</summary>
        public double RecordingCoverage { get; set; }
        /// <summary>Candidate dialogue spans in recording order.</summary>
        public List<DialogueAudioMatch> Matches { get; set; }
        /// <summary>Serializes the review report as typed, versioned JSON.</summary>
        public string ToJson() { return new JavaScriptSerializer { MaxJsonLength = 32000000, RecursionLimit = 32 }.Serialize(this); }
        /// <summary>Reads a bounded, versioned report and rejects invalid timings, identities and counts.</summary>
        public static DialogueAudioMatchReport FromJson(string json)
        {
            if (json == null || json.Length > 32000000) throw new FormatException("Match report exceeds 32 MB.");
            var serializer = new JavaScriptSerializer { MaxJsonLength = 32000000, RecursionLimit = 32 };
            var envelope = serializer.DeserializeObject(json) as Dictionary<string, object>;
            if (envelope == null || !envelope.ContainsKey("Format") || !envelope.ContainsKey("Version") || !envelope.ContainsKey("Matches"))
                throw new FormatException("Match report envelope is missing.");
            var result = serializer.Deserialize<DialogueAudioMatchReport>(json);
            if (result.Format != "odyssey.audio-match" || result.Version != 1 || result.Recognition == null || result.Matches == null || result.Matches.Count > 100000 ||
                result.RecognizedTokens < 0 || result.MatchedTokens < 0 || result.MatchedTokens > result.RecognizedTokens || !Unit(result.RecordingCoverage))
                throw new FormatException("Invalid match report envelope or counts.");
            result.Recognition.Validate();
            double prior = 0;
            foreach (var match in result.Matches)
            {
                Guid id;
                if (match == null || !Guid.TryParse(match.DialogueId, out id) || String.IsNullOrWhiteSpace(match.Text) ||
                    Double.IsNaN(match.Start) || Double.IsInfinity(match.Start) || Double.IsNaN(match.End) || Double.IsInfinity(match.End) ||
                    match.Start < prior || match.End < match.Start || match.End > result.Recognition.Duration + 0.1 ||
                    match.MatchedWords < 0 || match.ScriptWords < match.MatchedWords || !Unit(match.Coverage) || !Unit(match.AcousticConfidence))
                    throw new FormatException("Invalid matched dialogue timing, identity or confidence.");
                prior = match.Start;
            }
            if (!String.IsNullOrEmpty(result.RecordingSha256) && !Regex.IsMatch(result.RecordingSha256, "\\A[0-9a-fA-F]{64}\\z"))
                throw new FormatException("Invalid recording SHA-256.");
            return result;
        }
        private static bool Unit(double value) { return !Double.IsNaN(value) && !Double.IsInfinity(value) && value >= 0 && value <= 1; }
    }

    /// <summary>Matches recognised acoustic words to ordered screenplay dialogue, allowing omitted branches and recording revisions.</summary>
    public static class DialogueAudioMatcher
    {
        private sealed class Token { internal string Text; internal int Owner; }
        /// <summary>Performs bounded semi-global word alignment. Does not fabricate phonemes or mark production status aligned.</summary>
        /// <param name="lines">Dialogue in authored order; stagewriting must already be excluded.</param>
        /// <param name="recognition">Validated acoustic words with recording-relative timestamps.</param>
        /// <param name="cancellation">Cancellation checked during matrix construction.</param>
        /// <returns>Candidate word-backed spans for audition and manual review.</returns>
        public static DialogueAudioMatchReport Match(IList<DialogueLine> lines, WordRecognitionResult recognition, CancellationToken cancellation)
        {
            return MatchCore(lines, recognition, null, cancellation);
        }

        /// <summary>Matches with all speakers as context, resolving equal-text ambiguity toward the selected character.</summary>
        public static DialogueAudioMatchReport MatchCharacter(IList<DialogueLine> lines, WordRecognitionResult recognition, string character, CancellationToken cancellation)
        {
            var report = MatchRecording(lines, recognition, character, cancellation);
            report.Matches.RemoveAll(delegate(DialogueAudioMatch match) { return !String.Equals(match.Character, character, StringComparison.OrdinalIgnoreCase); });
            report.IncludesAllSpeakers = false;
            return report;
        }

        /// <summary>Matches all screenplay speakers while identifying which character supplies animation.</summary>
        public static DialogueAudioMatchReport MatchRecording(IList<DialogueLine> lines, WordRecognitionResult recognition, string character, CancellationToken cancellation)
        {
            if (lines == null) throw new ArgumentNullException("lines");
            if (String.IsNullOrWhiteSpace(character)) throw new InvalidOperationException("Select a screenplay character before matching.");
            bool found = false;
            foreach (var line in lines) if (String.Equals(line.Character, character, StringComparison.OrdinalIgnoreCase)) found = true;
            if (!found) throw new InvalidOperationException("The selected character is no longer in the screenplay. Select a character again.");
            var report = MatchCore(lines, recognition, character, cancellation);
            report.SelectedCharacter = character;
            report.IncludesAllSpeakers = true;
            return report;
        }

        /// <summary>Retains acoustic timing, replacing other speakers and unmatched speech with rest intervals.</summary>
        public static Phonetics.PhonemeResource CharacterPhonemes(Phonetics.PhonemeResource source, DialogueAudioMatchReport report)
        {
            if (report == null || String.IsNullOrWhiteSpace(report.SelectedCharacter)) throw new InvalidOperationException("Select a screenplay character before generating animation.");
            var result = Serialization.PerformanceResourceSerializer.ReadPhonemes(Serialization.PerformanceResourceSerializer.WritePhonemes(source));
            foreach (var phone in result.Items)
            {
                double middle = (phone.Start + phone.End) / 2;
                bool selected = false;
                foreach (var match in report.Matches)
                    if (String.Equals(match.Character, report.SelectedCharacter, StringComparison.OrdinalIgnoreCase) && middle >= match.Start && middle < match.End) { selected = true; break; }
                if (!selected) { phone.Symbol = "SIL"; phone.Word = ""; phone.Ipa = ""; }
            }
            return result;
        }

        private static DialogueAudioMatchReport MatchCore(IList<DialogueLine> lines, WordRecognitionResult recognition, string preferredCharacter, CancellationToken cancellation)
        {
            if (lines == null || recognition == null) throw new ArgumentNullException();
            recognition.Validate();
            var script = new List<Token>(); var audio = new List<Token>(); var counts = new int[lines.Count];
            for (int i = 0; i < lines.Count; ++i)
            {
                if (lines[i] == null) throw new ArgumentException("Null screenplay line.");
                foreach (string token in Tokens(lines[i].Text)) { script.Add(new Token { Text = token, Owner = i }); ++counts[i]; }
            }
            for (int i = 0; i < recognition.Words.Count; ++i) foreach (string token in Tokens(recognition.Words[i].Text)) audio.Add(new Token { Text = token, Owner = i });
            if (script.Count == 0 || audio.Count == 0) throw new InvalidOperationException("Matching requires spoken screenplay text and recognised speech.");
            int width = script.Count + 1;
            long cells = (long)width * (audio.Count + 1);
            if (cells > 64000000) throw new InvalidOperationException("Matching exceeds the 64-million-cell limit. Select a scene or trim the recording.");
            var trace = new byte[(int)cells]; var previous = new float[width]; var current = new float[width];
            for (int i = 1; i <= audio.Count; ++i)
            {
                cancellation.ThrowIfCancellationRequested(); current[0] = -1.5f * i;
                for (int j = 1; j < width; ++j)
                {
                    bool equal = audio[i-1].Text == script[j-1].Text;
                    float preference = preferredCharacter != null && String.Equals(lines[script[j-1].Owner].Character, preferredCharacter, StringComparison.OrdinalIgnoreCase) ? .05f : 0;
                    float best = previous[j-1] + (equal ? 3f + preference : -2f); byte direction = 1;
                    float skipScript = current[j-1] - 0.35f;
                    if (skipScript > best) { best = skipScript; direction = 2; }
                    float skipAudio = previous[j] - 1.5f;
                    if (skipAudio > best) { best = skipAudio; direction = 3; }
                    current[j] = best; trace[i * width + j] = direction;
                }
                var swap = previous; previous = current; current = swap;
            }
            int end = 0; for (int j = 1; j < width; ++j) if (previous[j] > previous[end]) end = j;
            var pairs = new List<int[]>(); int row = audio.Count, column = end;
            while (row > 0 && column > 0)
            {
                byte direction = trace[row * width + column];
                if (direction == 1) { if (audio[row-1].Text == script[column-1].Text) pairs.Add(new[] { row-1, column-1 }); --row; --column; }
                else if (direction == 2) --column;
                else --row;
            }
            pairs.Reverse();
            var report = new DialogueAudioMatchReport { Recognition = recognition, RecognizedTokens = audio.Count, MatchedTokens = pairs.Count, RecordingCoverage = (double)pairs.Count / audio.Count };
            var byLine = new Dictionary<int, DialogueAudioMatch>();
            foreach (int[] pair in pairs)
            {
                int index = script[pair[1]].Owner; var word = recognition.Words[audio[pair[0]].Owner]; DialogueAudioMatch match;
                if (!byLine.TryGetValue(index, out match))
                {
                    var line = lines[index];
                    match = new DialogueAudioMatch { DialogueId = line.Id, Scene = line.Scene, BranchContext = line.BranchContext, Character = line.Character, Text = line.Text, Start = word.Start, ScriptWords = counts[index] };
                    byLine.Add(index, match); report.Matches.Add(match);
                }
                match.End = word.End; ++match.MatchedWords; match.AcousticConfidence += word.Confidence;
            }
            foreach (var match in report.Matches)
            {
                match.Coverage = (double)match.MatchedWords / match.ScriptWords;
                match.AcousticConfidence /= match.MatchedWords;
                match.NeedsReview = match.Coverage < 0.9 || match.AcousticConfidence < 0.7 || match.MatchedWords < 3 || report.RecordingCoverage < 0.6;
            }
            return report;
        }

        private static IEnumerable<string> Tokens(string text)
        {
            foreach (Match token in Regex.Matches(text ?? "", @"[\p{L}\p{N}]+(?:['’\-][\p{L}\p{N}]+)*"))
                yield return token.Value.ToLowerInvariant().Replace("'", "").Replace("’", "").Replace("-", "");
        }
    }
}
