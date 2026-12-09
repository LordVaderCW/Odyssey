// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.ScriptSystem;

namespace Odyssey.Classes.Systems.Editor.Journal
{
    /// <summary>An explicit quest reference in a dialogue or literal NSS call. Not proof of runtime reachability.</summary>
    public sealed class JournalReference
    {
        /// <summary>Source resource name.</summary>
        public string Resource { get; internal set; }
        /// <summary>Referenced quest tag.</summary>
        public string QuestTag { get; internal set; }
        /// <summary>Literal entry ID, or null for whole-quest/dynamic-state references.</summary>
        public uint? EntryId { get; internal set; }
        /// <summary>Dialogue update or source function name.</summary>
        public string Operation { get; internal set; }
        /// <summary>One-based NSS line, or zero for a dialogue.</summary>
        public int Line { get; internal set; }
        /// <summary>Readable source line or dialogue list position.</summary>
        public string Location { get; internal set; }
    }
    /// <summary>Results and explicit coverage limits of a bounded caller-supplied resource scan.</summary>
    public sealed class JournalReferenceReport
    {
        /// <summary>Explicit references discovered.</summary>
        public IList<JournalReference> References { get; internal set; }
        /// <summary>Malformed resources or unresolved dynamic calls.</summary>
        public IList<string> Problems { get; internal set; }
        /// <summary>NCS resources counted but not interpreted.</summary>
        public int CompiledScriptsSkipped { get; internal set; }
        /// <summary>DLG and NSS resources inspected.</summary>
        public int ResourcesScanned { get; internal set; }
    }
    /// <summary>Read-only journal references in DLG fields and literal NSS calls. Does not execute/decompile scripts or resolve expressions.</summary>
    public static class JournalReferences
    {
        /// <summary>Scans at most 4096 resources and 64 MiB of DLG/NSS input. NCS is counted as skipped; per-resource parse failures are reported.</summary>
        public static JournalReferenceReport Scan(IEnumerable<KeyValuePair<string,byte[]>> resources,int game)
        {
            if (resources == null) throw new ArgumentNullException("resources"); var references = new List<JournalReference>(); var problems = new List<string>(); var result = new JournalReferenceReport { References = references.AsReadOnly(),Problems = problems.AsReadOnly() }; int files = 0; long total = 0;
            foreach (var resource in resources) { if (++files > 4096) throw new InvalidDataException("Journal reference scan exceeds 4096 supplied resources."); string ext = Path.GetExtension(resource.Key).ToLowerInvariant(); if (ext == ".ncs") { result.CompiledScriptsSkipped++; continue; } if (ext != ".dlg" && ext != ".nss") continue; if (resource.Value == null) { problems.Add(resource.Key + ": no resource data."); continue; } total += resource.Value.Length; if (total > 64L*1024*1024) throw new InvalidDataException("Journal reference scan exceeds 64 MiB."); result.ResourcesScanned++;
                try { if (ext == ".dlg") ReadDialogue(resource.Key,resource.Value,game,references); else ReadSource(resource.Key,resource.Value,references,problems); } catch (Exception error) { if (!(error is ArgumentException) && !(error is InvalidDataException) && !(error is IOException) && !(error is IndexOutOfRangeException) && !(error is FormatException) && !(error is OverflowException)) throw; problems.Add(resource.Key + ": " + error.Message); }
            } return result;
        }
        private static void ReadDialogue(string name,byte[] bytes,int game,List<JournalReference> results)
        {
            var model = new clsGFF(bytes,game,false); if (model.FileType.Trim() != "DLG") throw new InvalidDataException("Expected a DLG header."); foreach (string list in new[] { "EntryList","ReplyList" }) { int[] nodes = CreatureEditing.Entries(model,0,list); for (int i = 0; i < nodes.Length; i++) { string tag = DialogueGraph.Get(model,nodes[i],"Quest",""); if (tag.Length == 0) continue; uint id = UInt32.Parse(DialogueGraph.Get(model,nodes[i],"QuestEntry","0"),CultureInfo.InvariantCulture); results.Add(new JournalReference { Resource = name,QuestTag = tag,EntryId = id,Operation = "Dialogue quest update",Line = 0,Location = list + "[" + i + "]" }); } }
        }
        private static void Skip(string source,ref int index)
        { while (index < source.Length) { if (Char.IsWhiteSpace(source[index])) { index++; continue; } if (index+1 < source.Length && source[index] == '/' && source[index+1] == '/') { index += 2; while (index < source.Length && source[index] != '\r' && source[index] != '\n') index++; continue; } if (index+1 < source.Length && source[index] == '/' && source[index+1] == '*') { int end = source.IndexOf("*/",index+2,StringComparison.Ordinal); index = end < 0 ? source.Length : end+2; continue; } break; } }
        private static bool Take(string source,ref int index,char c) { Skip(source,ref index); if (index >= source.Length || source[index] != c) return false; index++; return true; }
        private static bool Literal(string source,ref int index,out string value)
        {
            value = null; if (!Take(source,ref index,'"')) return false; var text = new StringBuilder(); while (index < source.Length) { char c = source[index++]; if (c == '"') { value = text.ToString(); return true; } if (c == '\r' || c == '\n') return false; if (c == '\\') { if (index >= source.Length) return false; char escaped = source[index++]; if (escaped == '\\' || escaped == '"') c = escaped; else if (escaped == 'n') c = '\n'; else if (escaped == 't') c = '\t'; else return false; } text.Append(c); } return false;
        }
        private static void ReadSource(string name,byte[] bytes,List<JournalReference> results,List<string> problems)
        {
            string source = Odyssey.Classes.Systems.Editor.Text.ScriptDocument.Load(bytes,name,-1,true).Editor.Text; var analysis = ScriptAnalysis.Inspect(source,name); foreach (var diagnostic in analysis.Diagnostics.Where(d => d.Severity == "Error")) problems.Add(diagnostic.ToString());
            foreach (string function in new[] { "AddJournalQuestEntry","RemoveJournalQuestEntry","GetJournalEntry","GetJournalQuestExperience" }) foreach (var symbol in analysis.References(function)) {
                int pos = symbol.Offset+function.Length; string tag; if (!Take(source,ref pos,'(')) continue; if (!Literal(source,ref pos,out tag)) { problems.Add(name + " line " + symbol.Line + ": " + function + " does not have a literal quest tag; declarations and dynamic calls are not resolved."); continue; }
                Skip(source,ref pos); if (pos >= source.Length || source[pos] != ',' && source[pos] != ')') { problems.Add(name + " line " + symbol.Line + ": computed quest tag is not resolved."); continue; } uint? id = null;
                if (function == "AddJournalQuestEntry" && Take(source,ref pos,',')) { Skip(source,ref pos); int start = pos; while (pos < source.Length && source[pos] >= '0' && source[pos] <= '9') pos++; uint literal; bool numeric = UInt32.TryParse(source.Substring(start,pos-start),NumberStyles.None,CultureInfo.InvariantCulture,out literal); Skip(source,ref pos); if (numeric && pos < source.Length && (source[pos] == ',' || source[pos] == ')')) id = literal; else problems.Add(name + " line " + symbol.Line + ": entry state is an expression; only the quest tag is known."); }
                results.Add(new JournalReference { Resource = name,QuestTag = tag,EntryId = id,Operation = function,Line = symbol.Line,Location = "Line " + symbol.Line });
            }
        }
    }
}
