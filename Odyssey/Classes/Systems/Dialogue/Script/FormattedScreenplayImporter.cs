// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Odyssey.Classes.Systems.Dialogue.Script
{
    internal sealed class WordScreenplayParagraph
    {
        internal string Text;
        internal bool Bold;
        internal bool Italic;
        internal bool InTable;
    }

    /// <summary>Preserves explicit role boundaries when Word uses bold cues and quoted speech.</summary>
    internal static class FormattedScreenplayImporter
    {
        private static readonly Regex Structural = new Regex(@"^(?:ACT\s|CHAPTER\s|PART\s|SCENE\s|CINEMATIC\s|OPENING CINEMATIC\b|INT\.|EXT\.|INT/EXT\.|BRANCH\s|SHARED CONVERGENCE\b|(?:LIGHT|DARK) SIDE\b|ALTERNATIVE\b|ROMANCE RESPONSE\b|MORAL DECISION\b|QUEST\b|GAMEPLAY\b|DECISION ID:|K3_)" , RegexOptions.IgnoreCase);

        internal static string Convert(IList<WordScreenplayParagraph> paragraphs)
        {
            // Require repeated positive evidence; ordinary Word prose retains the plain import path.
            var cues = new HashSet<string>(StringComparer.Ordinal);
            int evidence = 0;
            for (int i = 0; i < paragraphs.Count; ++i)
            {
                string cue = CleanCue(paragraphs[i].Text);
                if (!Candidate(paragraphs[i], cue)) continue;
                for (int j = i + 1; j < Math.Min(paragraphs.Count, i + 12); ++j)
                {
                    string next = paragraphs[j].Text.Trim();
                    if (next.Length == 0) continue;
                    if (Quoted(next)) { cues.Add(cue); ++evidence; break; }
                    if (LipSyncDirection(next)) continue;
                    if (!paragraphs[j].Italic || Structural.IsMatch(next)) break;
                }
            }
            if (evidence < 3) return null;
            var output = new List<string>();
            bool speaker = false, openQuote = false;
            int lastSpeech = -1;
            foreach (WordScreenplayParagraph paragraph in paragraphs)
            {
                string text = paragraph.Text.Trim();
                string clean = CleanCue(text);
                if (text.Length == 0) { output.Add(String.Empty); continue; }
                if (paragraph.InTable) { output.Add("[note] Table: " + OneLine(text)); speaker = false; openQuote = false; continue; }
                if (LipSyncDirection(text)) { output.Add(text); openQuote = false; continue; }
                if (Regex.IsMatch(text, @"^\[id=[0-9a-fA-F-]{36}\]$")) { output.Add(text); continue; }
                if (Regex.IsMatch(text, @"^\[(LIGHT SIDE|DARK SIDE|ALTERNATIVE)\]$", RegexOptions.IgnoreCase))
                { output.Add("[branch-choice] " + text.Substring(1, text.Length - 2)); openQuote = false; continue; }
                if (Regex.IsMatch(text, @"^(ACT|CHAPTER)\s", RegexOptions.IgnoreCase))
                { output.Add("# " + text); speaker = false; openQuote = false; continue; }
                if (Regex.IsMatch(text, @"^(SCENE\s|CINEMATIC\s|OPENING CINEMATIC\b)", RegexOptions.IgnoreCase))
                { output.Add("## " + text); speaker = false; openQuote = false; continue; }
                if (Regex.IsMatch(text, @"^(INT\.|EXT\.|INT/EXT\.)", RegexOptions.IgnoreCase))
                { output.Add("[location] " + text); speaker = false; openQuote = false; continue; }
                if (Regex.IsMatch(text, @"^(BRANCH\s|SHARED CONVERGENCE\b|(?:LIGHT|DARK) SIDE RESPONSE\b|ROMANCE RESPONSE\b)", RegexOptions.IgnoreCase))
                { output.Add("[branch] " + text); speaker = false; openQuote = false; continue; }
                if (Candidate(paragraph, clean) && cues.Contains(clean))
                {
                    string delivery;
                    string name = SplitCue(clean, out delivery);
                    output.Add("[speaker] " + name);
                    if (delivery.Length > 0) output.Add("[delivery] " + delivery);
                    speaker = true; openQuote = false; continue;
                }
                if (Quoted(text))
                {
                    if (!speaker) { output.Add("[unassigned] " + OneLine(text)); openQuote = false; continue; }
                    openQuote = !EndsQuote(text);
                    string speech = text.Substring(1);
                    if (!openQuote && speech.Length > 0) speech = speech.Substring(0, speech.Length - 1);
                    output.Add("[speech] " + OneLine(speech)); lastSpeech = output.Count - 1;
                    continue;
                }
                if (paragraph.Italic)
                { output.Add("[stage] " + OneLine(text)); openQuote = false; continue; }
                if (speaker && openQuote && !paragraph.Bold && !Structural.IsMatch(text))
                {
                    openQuote = !EndsQuote(text);
                    output[lastSpeech] += " " + OneLine(openQuote ? text : text.Substring(0, text.Length - 1));
                    continue;
                }
                output.Add((paragraph.Bold ? "[section] " : "[note] ") + OneLine(text));
                // Design prose and structural headings end a cue. Blank lines and stagewriting do not.
                speaker = false; openQuote = false;
            }
            string result = String.Join("\n", output.ToArray());
            if (result.Length > 4000000) throw new FormatException("Imported screenplay exceeds four million characters.");
            return result;
        }

        private static bool Candidate(WordScreenplayParagraph paragraph, string text)
        {
            return !paragraph.InTable && paragraph.Bold && !paragraph.Italic && text.Length > 0 && text.Length <= 80 &&
                text == text.ToUpperInvariant() && Regex.IsMatch(text, @"^\p{Lu}[\p{Lu}\p{N} ._'’()\-—–]*$") && !Structural.IsMatch(text);
        }

        private static string CleanCue(string text)
        {
            var result = new StringBuilder();
            foreach (char character in text.Trim())
                if (Char.GetUnicodeCategory(character) != UnicodeCategory.Format) result.Append(character);
            return result.ToString();
        }

        private static bool LipSyncDirection(string text)
        { return text.StartsWith("[lipsync] ", StringComparison.OrdinalIgnoreCase) || text.StartsWith("LipSync Directions:", StringComparison.OrdinalIgnoreCase); }

        private static string SplitCue(string cue, out string delivery)
        {
            delivery = String.Empty;
            int parenthesis = cue.IndexOf('(');
            if (parenthesis > 0 && cue.EndsWith(")", StringComparison.Ordinal))
            { delivery = cue.Substring(parenthesis + 1, cue.Length - parenthesis - 2); return cue.Substring(0, parenthesis).Trim(); }
            int separator = cue.IndexOf(" — ", StringComparison.Ordinal);
            if (separator < 0) separator = cue.IndexOf(" – ", StringComparison.Ordinal);
            if (separator > 0) { delivery = cue.Substring(separator + 3).Trim(); return cue.Substring(0, separator).Trim(); }
            return cue;
        }

        private static bool Quoted(string text) { return text.Length > 1 && (text[0] == '"' || text[0] == '“' || text[0] == '”'); }
        private static bool EndsQuote(string text) { char last = text[text.Length - 1]; return last == '"' || last == '”' || last == '“'; }
        private static string OneLine(string text) { return text.Replace("\r", "").Replace("\n", " ").Trim(); }
    }
}
