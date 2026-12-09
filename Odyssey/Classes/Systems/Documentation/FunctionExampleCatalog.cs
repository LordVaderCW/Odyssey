// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Odyssey.Classes.Systems.Resources;
namespace Odyssey.Classes.Systems.Documentation
{
    /// <summary>Actual public-static C# source example. It is never executed by the catalogue.</summary>
    public sealed class FunctionExample
    {
        /// <summary>Method name; overloads remain separate entries.</summary>
        public string Name { get; internal set; }
        /// <summary>Captured declaration and method body.</summary>
        public string Code { get; internal set; }
        /// <summary>Original local source filename.</summary>
        public string Path { get; internal set; }
        /// <summary>One-based starting source line.</summary>
        public int Line { get; internal set; }
        /// <summary>Display label including source coordinates.</summary>
        public override string ToString() { return Name+" (line "+Line+")"; }
    }
    /// <summary>Bounded extraction of public static C# 4 method bodies, preserving actual source rather than generating pretend examples.</summary>
    public static class FunctionExampleCatalog
    {
        /// <summary>Reads a source file of at most 8 MiB and returns at most 10000 methods. Comments, character and regular/verbatim strings do not affect brace matching.</summary>
        public static ReadOnlyCollection<FunctionExample> Load(string path,CancellationToken cancellation)
        {
            ResourceImportService.NoLinks(path); string text = new UTF8Encoding(false,true).GetString(ResourceImportService.Read(path,8*1024*1024)); var mask = text.ToCharArray();
            for (int i = 0; i < mask.Length; i++) {
                if ((i&8191) == 0) cancellation.ThrowIfCancellationRequested(); int start = i; bool comment = i+1 < mask.Length && text[i] == '/' && (text[i+1] == '/' || text[i+1] == '*'); bool verbatim = i+1 < mask.Length && text[i] == '@' && text[i+1] == '"';
                if (comment && text[i+1] == '/') { while (i < mask.Length && text[i] != '\n') i++; }
                else if (comment) { i += 2; while (i+1 < mask.Length && !(text[i] == '*' && text[i+1] == '/')) i++; i = Math.Min(mask.Length,i+2); }
                else if (verbatim || text[i] == '"' || text[i] == '\'') { char quote = verbatim ? '"' : text[i]; i += verbatim ? 2 : 1; while (i < mask.Length) { if (!verbatim && text[i] == '\\') { i = Math.Min(mask.Length,i+2); continue; } if (text[i] == quote) { if (verbatim && i+1 < mask.Length && text[i+1] == quote) { i += 2; continue; } i++; break; } i++; } }
                else continue;
                for (int n = start; n < i; n++) if (mask[n] != '\n' && mask[n] != '\r') mask[n] = ' '; i--;
            }
            string code = new string(mask); var results = new List<FunctionExample>(); var starts = new List<int> { 0 }; for (int i = 0; i < text.Length; i++) if (text[i] == '\n') starts.Add(i+1); int position = 0;
            while ((position = code.IndexOf("public",position,StringComparison.Ordinal)) >= 0) {
                cancellation.ThrowIfCancellationRequested(); int start = position; position += 6; if (start > 0 && (Char.IsLetterOrDigit(code[start-1]) || code[start-1] == '_')) continue; if (position >= code.Length || !Char.IsWhiteSpace(code[position])) continue; while (position < code.Length && Char.IsWhiteSpace(code[position])) position++; if (position+6 >= code.Length || code.Substring(position,6) != "static" || !Char.IsWhiteSpace(code[position+6])) continue; position += 6; while (position < code.Length && Char.IsWhiteSpace(code[position])) position++; int open = code.IndexOf('(',position); if (open < 0) break; if (open-position > 4096 || code.Substring(position,open-position).IndexOfAny(new[] { '{','}',';','=' }) >= 0) continue;
                int endName = open; while (endName > start && Char.IsWhiteSpace(code[endName-1])) endName--; if (endName > start && code[endName-1] == '>') { int depth = 1; endName--; while (endName > start && depth > 0) { char c = code[--endName]; if (c == '>') depth++; if (c == '<') depth--; } }
                int name = endName; while (name > start && (Char.IsLetterOrDigit(code[name-1]) || code[name-1] == '_')) name--; if (name == endName) continue;
                int close = Match(code,open,'(',')'); if (close < 0) continue; int body = code.IndexOf('{',close+1); if (body < 0 || body-close > 4096 || code.Substring(close+1,body-close-1).Contains(";")) continue; int end = Match(code,body,'{','}'); if (end < 0) continue; if (end-start > 1048576) throw new InvalidDataException("Example body exceeds 1 MiB.");
                if (results.Count >= 10000) throw new InvalidDataException("Example catalogue exceeds 10000 methods."); results.Add(new FunctionExample { Name = code.Substring(name,endName-name),Code = text.Substring(start,end-start+1),Path = System.IO.Path.GetFullPath(path),Line = Line(starts,start) }); position = end+1;
            } return results.AsReadOnly();
        }
        private static int Line(List<int> starts,int position) { int found = starts.BinarySearch(position); return found >= 0 ? found+1 : ~found; }
        private static int Match(string text,int start,char open,char close) { int depth = 0; for (int i = start; i < text.Length; i++) { if (text[i] == open) depth++; else if (text[i] == close && --depth == 0) return i; } return -1; }
    }
}
