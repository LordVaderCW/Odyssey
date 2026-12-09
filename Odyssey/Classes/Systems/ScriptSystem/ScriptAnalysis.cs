// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Odyssey.Classes.Systems.ScriptSystem
{
    /// <summary>A compiler or structural finding with a source location.</summary>
    public sealed class ScriptDiagnostic
    {
        /// <summary>Error, Warning or Message.</summary>
        public string Severity { get; set; }
        /// <summary>Stable diagnostic category or compiler identifier.</summary>
        public string Code { get; set; }
        /// <summary>Human-readable explanation.</summary>
        public string Message { get; set; }
        /// <summary>Source filename or compiler-reported path.</summary>
        public string File { get; set; }
        /// <summary>One-based line, or zero when unknown.</summary>
        public int Line { get; set; }
        /// <summary>One-based column, or zero when unknown.</summary>
        public int Column { get; set; }
        /// <summary>Formats the location, severity and explanation.</summary>
        public override string ToString() { return File + "(" + Line + "," + Column + "): " + Severity + " " + Code + ": " + Message; }
    }
    /// <summary>A lexical source symbol or search occurrence; it does not represent compiler type resolution.</summary>
    public sealed class ScriptSymbol
    {
        /// <summary>Identifier or matching text.</summary>
        public string Name { get; internal set; }
        /// <summary>Function, Variable, Structure, Constant, Include, Reference or Text.</summary>
        public string Kind { get; internal set; }
        /// <summary>Declared type where available.</summary>
        public string Type { get; internal set; }
        /// <summary>Original declaration or initializer text where available.</summary>
        public string Value { get; internal set; }
        /// <summary>Zero-based character offset into the inspected source.</summary>
        public int Offset { get; internal set; }
        /// <summary>One-based source line.</summary>
        public int Line { get; internal set; }
        /// <summary>One-based source column.</summary>
        public int Column { get; internal set; }
        /// <summary>Returns the symbol name for navigation lists.</summary>
        public override string ToString() { return Name; }
    }
    /// <summary>Lexical navigation and structural checks, not a compiler or type checker. Locations are one-based.</summary>
    public sealed class ScriptAnalysis
    {
        /// <summary>Creates an empty analysis result.</summary>
        public ScriptAnalysis() { Diagnostics = new List<ScriptDiagnostic>(); Symbols = new List<ScriptSymbol>(); Includes = new List<ScriptSymbol>(); }
        /// <summary>Structural findings; successful analysis does not establish semantic or runtime correctness.</summary>
        public List<ScriptDiagnostic> Diagnostics { get; private set; }
        /// <summary>Lexically discovered declarations and includes.</summary>
        public List<ScriptSymbol> Symbols { get; private set; }
        /// <summary>Include directives outside comments and string literals.</summary>
        public List<ScriptSymbol> Includes { get; private set; }
        private string clean, source;
        private int[] lineStarts;
        private static MatchCollection Matches(string text, string pattern) { return Regex.Matches(text, pattern, RegexOptions.Multiline, TimeSpan.FromSeconds(2)); }
        /// <summary>Masks comments and strings, checks brackets and collects source navigation locations; never executes scripts.</summary>
        public static ScriptAnalysis Inspect(string source, string filename)
        {
            if (source == null) throw new ArgumentNullException("source");
            if (source.Length > 8 * 1024 * 1024) throw new ArgumentException("Source exceeds 8 MiB.");
            var result = new ScriptAnalysis { source = source }; var starts = new List<int> { 0 };
            for (int i = 0; i < source.Length; i++) { if (source[i] == '\r' && i + 1 < source.Length && source[i + 1] == '\n') i++; if (source[i] == '\r' || source[i] == '\n') starts.Add(i + 1); }
            result.lineStarts = starts.ToArray(); char[] code = source.ToCharArray();
            for (int i = 0; i < source.Length; i++)
            {
                int start = i; bool comment = i + 1 < source.Length && source[i] == '/' && (source[i + 1] == '/' || source[i + 1] == '*');
                if (!comment && source[i] != '"') continue;
                bool closed = false;
                if (comment && source[i + 1] == '/') { while (i < source.Length && source[i] != '\r' && source[i] != '\n') i++; closed = true; }
                else if (comment) { i += 2; while (i + 1 < source.Length && !(source[i] == '*' && source[i + 1] == '/')) i++; if (i + 1 < source.Length) { i += 2; closed = true; } else i = source.Length; }
                else { i++; while (i < source.Length) { if (source[i] == '\\' && i + 1 < source.Length) { i += 2; continue; } if (source[i] == '"') { i++; closed = true; break; } if (source[i] == '\r' || source[i] == '\n') break; i++; } }
                if (!closed) result.Add("Error", comment ? "Unterminated block comment." : "Unterminated string literal.", filename, start);
                for (int j = start; j < i; j++) if (code[j] != '\r' && code[j] != '\n') code[j] = ' ';
                i--;
            }
            result.clean = new string(code); var stack = new Stack<int>();
            for (int i = 0; i < code.Length; i++)
            {
                int open = "({[".IndexOf(code[i]), close = ")}]".IndexOf(code[i]);
                if (open >= 0) stack.Push(i);
                else if (close >= 0) { if (stack.Count == 0 || "({[".IndexOf(code[stack.Peek()]) != close) result.Add("Error", "Unexpected '" + code[i] + "'.", filename, i); else stack.Pop(); }
            }
            foreach (int offset in stack) result.Add("Error", "Unclosed '" + code[offset] + "'.", filename, offset);
            // Match directives in masked code first: strings/comments cannot invent includes.
            foreach (Match match in Matches(result.clean, @"^[ \t]*#[ \t]*include\b[^\r\n]*"))
            {
                string raw = source.Substring(match.Index, match.Length); var name = Regex.Match(raw, "#\\s*include\\s*\"([^\"]+)\"", RegexOptions.None, TimeSpan.FromSeconds(2));
                if (!name.Success) { result.Add("Error", "Use #include \"resource_name\".", filename, match.Index); continue; }
                int offset = match.Index + name.Groups[1].Index; var symbol = result.Symbol(name.Groups[1].Value, "Include", "", "", offset); result.Includes.Add(symbol); result.Symbols.Add(symbol);
            }
            const string types = @"(?:void|int|float|string|object|vector|location|effect|event|talent|action|struct\s+[A-Za-z_]\w*)";
            foreach (Match match in Matches(result.clean, @"\b(" + types + @")\s+([A-Za-z_]\w*)\s*\([^;{}]*\)\s*(?=[{;])")) result.Symbols.Add(result.Symbol(match.Groups[2].Value, "Function", match.Groups[1].Value, source.Substring(match.Index, match.Length).Trim(), match.Groups[2].Index));
            foreach (Match match in Matches(result.clean, @"\b(const\s+)?(" + types + @")\s+([A-Za-z_]\w*)\s*(?:=([^;]*))?;")) result.Symbols.Add(result.Symbol(match.Groups[3].Value, match.Groups[1].Success ? "Constant" : "Variable", match.Groups[2].Value, match.Groups[4].Success ? source.Substring(match.Groups[4].Index, match.Groups[4].Length).Trim() : "", match.Groups[3].Index));
            foreach (Match match in Matches(result.clean, @"\bstruct\s+([A-Za-z_]\w*)\s*\{")) result.Symbols.Add(result.Symbol(match.Groups[1].Value, "Structure", "struct", "", match.Groups[1].Index));
            return result;
        }
        private ScriptSymbol Symbol(string name, string kind, string type, string value, int offset)
        { int line, column; Locate(offset, out line, out column); return new ScriptSymbol { Name = name, Kind = kind, Type = type, Value = value, Offset = offset, Line = line, Column = column }; }
        private void Add(string severity, string message, string file, int offset)
        { int line, column; Locate(offset, out line, out column); Diagnostics.Add(new ScriptDiagnostic { Severity = severity, Code = "NSS-STRUCTURE", Message = message, File = file, Line = line, Column = column }); }
        private void Locate(int offset, out int line, out int column) { int index = Array.BinarySearch(lineStarts, offset); if (index < 0) index = ~index - 1; line = index + 1; column = offset - lineStarts[index] + 1; }
        /// <summary>Converts a character offset to one-based line and column, accepting CRLF, LF and CR line endings.</summary>
        public static void Position(string text, int offset, out int line, out int column)
        { line = column = 1; for (int i = 0; i < Math.Min(offset, text.Length); i++) { if (text[i] == '\n') { line++; column = 1; } else if (text[i] == '\r') { if (i + 1 >= text.Length || text[i + 1] != '\n') { line++; column = 1; } } else column++; } }
        /// <summary>Returns whole-identifier matches outside comments and string literals, without scope resolution.</summary>
        public ScriptSymbol[] References(string name)
        { if (!Regex.IsMatch(name ?? "", @"^[A-Za-z_]\w*$")) return new ScriptSymbol[0]; return Matches(clean, @"\b" + Regex.Escape(name) + @"\b").Cast<Match>().Select(m => Symbol(name, "Reference", "", "", m.Index)).ToArray(); }
        /// <summary>Finds non-overlapping, case-sensitive text occurrences, including comments and strings.</summary>
        public ScriptSymbol[] FindText(string text)
        {
            var matches = new List<ScriptSymbol>(); if (String.IsNullOrEmpty(text)) return matches.ToArray();
            for (int offset = 0; (offset = source.IndexOf(text, offset, StringComparison.Ordinal)) >= 0; offset += text.Length) matches.Add(Symbol(text, "Text", "", "", offset)); return matches.ToArray();
        }
        /// <summary>Changes leading indentation only; string contents and comments stay intact.</summary>
        public static string Indent(string source)
        {
            var parsed = Inspect(source, "source.nss"); if (parsed.Diagnostics.Any(d => d.Severity == "Error")) throw new InvalidOperationException("Fix unmatched brackets or unterminated strings/comments before formatting.");
            var result = new StringBuilder(); int depth = 0;
            foreach (Match line in Matches(source, @"[^\r\n]+(?:\r\n|\r|\n|$)|(?:\r\n|\r|\n)"))
            {
                string text = line.Value, mask = parsed.clean.Substring(line.Index, text.Length); string leading = mask.TrimStart(); int indent = Math.Max(0, depth - (leading.StartsWith("}") ? 1 : 0));
                // Lines within comments/strings have no code: keep their exact indentation.
                if (leading.Trim().Length == 0) result.Append(text); else result.Append(new string(' ', indent * 4)).Append(text.TrimStart(' ', '\t'));
                foreach (char c in mask) { if (c == '{') depth++; else if (c == '}') depth--; }
            }
            return result.ToString();
        }
    }
}
