// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Odyssey.Classes.Systems.Dialogue.Script
{
    /// <summary>Parses conventional character blocks or CHARACTER: dialogue, with optional [id=GUID] tags.</summary>
    /// <remarks>Explicit identifiers survive arbitrary revisions. Untagged lines match by scene,
    /// speaker and exact text using occurrence order. Ambiguous rewritten lines receive new identifiers;
    /// callers should adopt the returned tagged text before revising to preserve identities.</remarks>
    public static class ScreenplayParser
    {
        /// <summary>Extracts spoken lines without mutating the previous project.</summary>
        public static List<DialogueLine> Parse(string source, IList<DialogueLine> previous)
        { return ParseSource(source, previous, null); }

        private sealed class SourceSpan { internal int Start, Length; }
        private sealed class SourceLine
        {
            internal readonly List<SourceSpan> Speech = new List<SourceSpan>();
            internal readonly List<SourceSpan> Cues = new List<SourceSpan>();
        }
        private static void DeliveryCues(List<SourceSpan> cues, string direction, int start)
        {
            cues.Clear();
            foreach (Match match in Regex.Matches(direction, @"LipSync Directions:\s*(.*?)(?=\s*\|\s*LipSync Directions:|$)", RegexOptions.IgnoreCase))
                cues.Add(new SourceSpan { Start = start + match.Groups[1].Index, Length = match.Groups[1].Length });
        }
        private static List<DialogueLine> ParseSource(string source, IList<DialogueLine> previous, List<SourceLine> locations)
        {
            if (source == null) throw new ArgumentNullException("source");
            if (source.Length > 4000000) throw new ArgumentException("Screenplay exceeds four million characters.");
            var oldIds = new Dictionary<string, DialogueLine>(StringComparer.OrdinalIgnoreCase);
            var matches = new Dictionary<string, Queue<DialogueLine>>(StringComparer.Ordinal);
            if (previous != null) foreach (var line in previous)
            {
                oldIds.Add(line.Id, line); string key = Key(line);
                Queue<DialogueLine> queue;
                if (!matches.TryGetValue(key, out queue)) { queue = new Queue<DialogueLine>(); matches.Add(key, queue); }
                queue.Enqueue(line);
            }
            var result = new List<DialogueLine>(); var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var explicitIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string chapter = "", scene = "", speaker = "", direction = "", pendingId = "";
            string stage = "", branch = ""; bool explicitSpeaker = false;
            DialogueLine current = null;
            var activeCues = new List<SourceSpan>(); SourceLine location = null;
            foreach (Match paragraph in Regex.Matches(source, @"([^\r\n]*)(?:\r\n|\r|\n|$)"))
            {
                string raw = paragraph.Groups[1].Value;
                string text = raw.Trim();
                if (text.Length == 0) { current = null; if (!explicitSpeaker) { speaker = ""; direction = ""; activeCues.Clear(); } continue; }
                if (text.StartsWith("[speaker] ", StringComparison.Ordinal)) { speaker = text.Substring(10).Trim(); direction = ""; activeCues.Clear(); current = null; explicitSpeaker = true; continue; }
                bool lipSyncTag = text.StartsWith("[lipsync] ", StringComparison.OrdinalIgnoreCase);
                bool lipSyncLabel = text.StartsWith("LipSync Directions:", StringComparison.OrdinalIgnoreCase);
                if (lipSyncTag || lipSyncLabel)
                {
                    if (speaker.Length == 0) throw new FormatException("LipSync Directions must follow a speaker cue.");
                    string brief = text.Substring(lipSyncTag ? 10 : 19).Trim();
                    string[] parts = brief.Split('|');
                    if (parts.Length < 2 || (parts.Length == 2 && !parts[1].Contains("%")) || Array.Exists(parts, delegate(string part) { return String.IsNullOrWhiteSpace(part); }))
                        throw new FormatException("Use LipSync Directions: CHARACTER | FACIAL CONTROL NAME STRENGTH%, followed by optional controls and holds.");
                    if (!String.Equals(parts[0].Trim(), speaker, StringComparison.OrdinalIgnoreCase))
                        throw new FormatException("The LipSync Directions character must match the current speaker: " + speaker + ".");
                    for (int part = 0; part < parts.Length; ++part) parts[part] = parts[part].Trim();
                    parts[0] = speaker; brief = String.Join(" | ", parts);
                    int cueStart = raw.IndexOf(text, StringComparison.Ordinal) + (lipSyncTag ? 10 : 19);
                    while (cueStart < raw.Length && Char.IsWhiteSpace(raw[cueStart])) ++cueStart;
                    activeCues.Add(new SourceSpan { Start = paragraph.Index + cueStart, Length = raw.TrimEnd().Length - cueStart });
                    direction += (direction.Length == 0 ? "" : " | ") + "LipSync Directions: " + brief;
                    current = null; continue;
                }
                if (text.StartsWith("[delivery] ", StringComparison.Ordinal)) { direction = text.Substring(11).Trim(); DeliveryCues(activeCues, direction, paragraph.Index + raw.IndexOf(direction, StringComparison.Ordinal)); continue; }
                if (text.StartsWith("[stage] ", StringComparison.Ordinal)) { stage += (stage.Length == 0 ? "" : "\n") + text.Substring(8); current = null; continue; }
                if (text == "[branch]" || text.StartsWith("[branch] ", StringComparison.Ordinal)) { branch = text.Length > 8 ? text.Substring(9) : ""; speaker = ""; direction = ""; activeCues.Clear(); stage = ""; current = null; explicitSpeaker = false; continue; }
                if (text.StartsWith("[branch-choice] ", StringComparison.Ordinal)) { branch = text.Substring(16); direction = ""; activeCues.Clear(); stage = ""; current = null; continue; }
                if (text.StartsWith("[location] ", StringComparison.Ordinal)) { scene = scene.Length == 0 ? text.Substring(11) : scene + " | " + text.Substring(11); speaker = ""; direction = ""; activeCues.Clear(); current = null; explicitSpeaker = false; continue; }
                if (text.StartsWith("[note] ", StringComparison.Ordinal) || text.StartsWith("[section] ", StringComparison.Ordinal) || text.StartsWith("[unassigned] ", StringComparison.Ordinal))
                { speaker = ""; direction = ""; activeCues.Clear(); stage = ""; current = null; explicitSpeaker = false; continue; }
                bool explicitSpeech = text == "[speech]" || text.StartsWith("[speech] ", StringComparison.Ordinal);
                if (explicitSpeech) { text = text.Length > 8 ? text.Substring(9).Trim() : ""; current = null; if (speaker.Length == 0) throw new FormatException("Explicit speech requires a speaker cue."); }
                if (!explicitSpeech && (text == "#" || text.StartsWith("# "))) { chapter = text.Length > 1 ? text.Substring(2) : ""; current = null; speaker = ""; direction = ""; activeCues.Clear(); stage = ""; branch = ""; explicitSpeaker = false; continue; }
                if (!explicitSpeech && (text.StartsWith("INT.", StringComparison.OrdinalIgnoreCase) || text.StartsWith("EXT.", StringComparison.OrdinalIgnoreCase) || text.StartsWith("## ") || text == "##"))
                { scene = text == "##" ? "" : text.StartsWith("## ") ? text.Substring(3) : text; speaker = ""; direction = ""; activeCues.Clear(); stage = ""; branch = ""; explicitSpeaker = false; current = null; continue; }
                var tag = Regex.Match(explicitSpeech ? "" : text, @"^\[id=([0-9a-fA-F-]{36})\]\s*");
                if (text.StartsWith("[id=", StringComparison.OrdinalIgnoreCase) && !tag.Success) throw new FormatException("Malformed dialogue identifier tag.");
                if (tag.Success) { pendingId = tag.Groups[1].Value; text = text.Substring(tag.Length); current = null; }
                if (text.Length == 0) continue;
                var colon = Regex.Match(text, @"^([\p{L}\p{N}_ .'-]{1,80}):\s*(.+)$");
                if (!explicitSpeech && colon.Success) { speaker = colon.Groups[1].Value.Trim(); direction = ""; activeCues.Clear(); text = colon.Groups[2].Value; current = null; }
                else if (!explicitSpeech && text.StartsWith("(") && text.EndsWith(")")) { direction = text.Substring(1, text.Length - 2); DeliveryCues(activeCues, direction, paragraph.Index + raw.IndexOf(direction, StringComparison.Ordinal)); continue; }
                else if (!explicitSpeech && text.Length <= 80 && Regex.IsMatch(text, @"^[\p{Lu}][\p{Lu}\p{N} ._'()-]*$"))
                { speaker = text; direction = ""; activeCues.Clear(); current = null; continue; }
                else if (speaker.Length == 0) continue; // Action prose is not spoken dialogue.
                if (current != null) { current.Text += " " + text; if (locations != null) location.Speech.Add(new SourceSpan { Start = paragraph.Index + raw.LastIndexOf(text, StringComparison.Ordinal), Length = text.Length }); continue; }
                int speechStart = paragraph.Index + raw.LastIndexOf(text, StringComparison.Ordinal), speechLength = text.Length;
                string lineDirection = direction;
                text = Regex.Replace(text, @"\[([^\]\r\n]{1,160})\]", delegate(Match instruction)
                { lineDirection += (lineDirection.Length == 0 ? "" : " | ") + instruction.Groups[1].Value; return ""; });
                text = Regex.Replace(text, @"[ \t]{2,}", " ").Trim();
                if (text.Length == 0) continue;
                current = new DialogueLine { Chapter = chapter, Scene = scene, Character = speaker, Text = text, Direction = lineDirection, StageDirections = stage, BranchContext = branch }; stage = "";
                if (locations != null)
                {
                    location = new SourceLine(); location.Speech.Add(new SourceSpan { Start = speechStart, Length = speechLength });
                    if (lineDirection.Contains("LipSync Directions:")) location.Cues.AddRange(activeCues);
                    locations.Add(location);
                }
                if (pendingId.Length != 0) { Guid id; if (!Guid.TryParse(pendingId, out id)) throw new FormatException("Invalid dialogue identifier."); current.Id = id.ToString("D"); explicitIds.Add(current.Id); pendingId = ""; }
                result.Add(current);
            }
            foreach (var line in result)
            {
                DialogueLine prior = null; Queue<DialogueLine> queue;
                if (!oldIds.TryGetValue(line.Id, out prior) && !explicitIds.Contains(line.Id) && matches.TryGetValue(Key(line), out queue))
                {
                    while (queue.Count > 0 && used.Contains(queue.Peek().Id)) queue.Dequeue();
                    if (queue.Count > 0) prior = queue.Dequeue();
                }
                if (prior != null)
                {
                    // An explicit changed identifier must not accidentally inherit another line.
                    line.Id = prior.Id; line.AudioPath = prior.AudioPath;
                    line.Takes = new List<string>(prior.Takes); line.Branches = new List<string>(prior.Branches);
                    line.Language = prior.Language; line.Emotion = prior.Emotion; line.Intensity = prior.Intensity;
                    line.PauseSeconds = prior.PauseSeconds;
                    line.Phonemes = prior.Phonemes; line.Animation = prior.Animation;
                    line.Status = line.Text == prior.Text ? prior.Status : DialogueStatus.Written;
                }
                if (!used.Add(line.Id)) throw new FormatException("Duplicate dialogue identifier: " + line.Id);
            }
            return result;
        }

        /// <summary>Edits one identified dialogue paragraph or director cue in the project screenplay,
        /// preserving all surrounding source text and persistent line identities. Returns an independent project.</summary>
        public static DialogueProject Edit(DialogueProject project, string dialogueId, string dialogue, int cueIndex, string cue)
        {
            if (project == null) throw new ArgumentNullException("project");
            var locations = new List<SourceLine>(); var before = ParseSource(project.Screenplay, project.Lines, locations);
            int index = before.FindIndex(delegate(DialogueLine line) { return line.Id == dialogueId; });
            if (index < 0 || before.Count != project.Lines.Count) throw new InvalidOperationException("The screenplay changed. Reload before editing.");
            for (int i = 0; i < before.Count; ++i)
                if (before[i].Id != project.Lines[i].Id || before[i].Text != project.Lines[i].Text)
                    throw new InvalidOperationException("The screenplay and dialogue resources disagree. Reload before editing.");
            var replacements = new List<KeyValuePair<SourceSpan, string>>();
            if (dialogue != null && dialogue != before[index].Text)
            {
                if (String.IsNullOrWhiteSpace(dialogue) || dialogue.Length > 100000 || dialogue.IndexOfAny(new[]{'\r','\n','[',']'}) >= 0)
                    throw new FormatException("Enter one dialogue paragraph; keep direction tags in LipSync Director Cues.");
                for (int i = 0; i < locations[index].Speech.Count; ++i)
                {
                    var span = locations[index].Speech[i]; string original = project.Screenplay.Substring(span.Start, span.Length);
                    var instructions = Regex.Matches(original, @"\[([^\]\r\n]{1,160})\]");
                    string replacement = i == 0 ? dialogue.Trim() : "";
                    foreach (Match instruction in instructions) replacement += " " + instruction.Value;
                    replacements.Add(new KeyValuePair<SourceSpan, string>(span, replacement));
                }
            }
            if (cue != null)
            {
                if (cueIndex < 0 || cueIndex >= locations[index].Cues.Count)
                    throw new InvalidOperationException("This cue has no editable source location. Reimport the screenplay with explicit LipSync Directions paragraphs.");
                if (String.IsNullOrWhiteSpace(cue) || cue.Length > 10000 || cue.IndexOfAny(new[]{'\r','\n'}) >= 0)
                    throw new FormatException("Enter a single director cue, including its character and control strengths.");
                // Run the same cue syntax checks even for canonical [delivery] paragraphs.
                Parse("[speaker] " + before[index].Character + "\n[lipsync] " + cue + "\n[speech] Validation.\n", null);
                replacements.Add(new KeyValuePair<SourceSpan, string>(locations[index].Cues[cueIndex], cue.Trim()));
            }
            replacements.Sort(delegate(KeyValuePair<SourceSpan,string> a, KeyValuePair<SourceSpan,string> b) { return b.Key.Start.CompareTo(a.Key.Start); });
            string revised = project.Screenplay;
            foreach (var edit in replacements) revised = revised.Remove(edit.Key.Start, edit.Key.Length).Insert(edit.Key.Start, edit.Value);
            var after = Parse(revised, null);
            if (after.Count != before.Count) throw new FormatException("The edit would change screenplay structure. Enter dialogue text only.");
            var copy = Serialization.DialogueProjectSerializer.Deserialize(Serialization.DialogueProjectSerializer.Serialize(project));
            for (int i = 0; i < after.Count; ++i)
            {
                if (after[i].Character != before[i].Character || after[i].Scene != before[i].Scene || after[i].BranchContext != before[i].BranchContext ||
                    after[i].Text != (i == index && dialogue != null ? dialogue.Trim() : before[i].Text))
                    throw new FormatException("The edit would change another screenplay paragraph or its speaker.");
                copy.Lines[i].Text = after[i].Text; copy.Lines[i].Direction = after[i].Direction;
                if (after[i].Text != before[i].Text || after[i].Direction != before[i].Direction) copy.Lines[i].Status = DialogueStatus.Written;
            }
            copy.Screenplay = revised; return copy;
        }

        /// <summary>Writes an identity-preserving canonical screenplay for subsequent revisions.</summary>
        public static string ToTaggedText(IEnumerable<DialogueLine> lines)
        {
            if (lines == null) throw new ArgumentNullException("lines");
            var text = new StringBuilder(); string chapter = null, scene = null, branch = null;
            foreach (var line in lines)
            {
                if (line.Chapter != chapter) { chapter = line.Chapter; branch = null; text.Append("# ").AppendLine(chapter); }
                if (line.Scene != scene) { scene = line.Scene; branch = null; text.Append("## ").AppendLine(scene); }
                if (line.BranchContext != branch) { branch = line.BranchContext; text.Append("[branch] ").AppendLine(branch); }
                if (!String.IsNullOrEmpty(line.StageDirections)) foreach (string direction in line.StageDirections.Split('\n')) text.Append("[stage] ").AppendLine(direction);
                text.Append("[id=").Append(line.Id).AppendLine("]");
                text.Append("[speaker] ").AppendLine(line.Character);
                if (!String.IsNullOrEmpty(line.Direction)) text.Append("[delivery] ").AppendLine(line.Direction);
                text.Append("[speech] ").AppendLine(line.Text).AppendLine();
            }
            return text.ToString();
        }
        private static string Key(DialogueLine line) { return line.Chapter + "\u001f" + line.Scene + "\u001f" + line.BranchContext + "\u001f" + line.Character + "\u001f" + line.Text; }
    }
}
