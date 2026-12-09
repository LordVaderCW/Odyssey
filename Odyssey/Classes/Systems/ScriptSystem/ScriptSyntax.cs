// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
namespace Odyssey.Classes.Systems.ScriptSystem
{
    /// <summary>A source-colour span, not a language-validation result.</summary>
    public sealed class ScriptSyntaxSpan
    {
        /// <summary>Zero-based source character offset.</summary>
        public int Start { get; internal set; }
        /// <summary>Number of source characters.</summary>
        public int Length { get; internal set; }
        /// <summary>Keyword, String or Comment.</summary>
        public string Kind { get; internal set; }
    }
    /// <summary>Linear NWScript source colouring. Comments and quoted strings take precedence over keywords.</summary>
    public static class ScriptSyntax
    {
        /// <summary>Returns spans for at most 256 KiB of source. Larger sources fail explicitly, avoiding UI stalls.</summary>
        public static ReadOnlyCollection<ScriptSyntaxSpan> Inspect(string text)
        {
            if (text == null) throw new ArgumentNullException("text"); if (text.Length > 262144) throw new ArgumentException("Syntax colouring supports source up to 256 KiB.");
            var keywords = new HashSet<string>("int float string object vector action void struct const if else while do for switch case default break continue return".Split(' '),StringComparer.Ordinal);
            var spans = new List<ScriptSyntaxSpan>(); int i = 0;
            while (i < text.Length) { int start = i; string kind = null;
                if (i+1 < text.Length && text[i] == '/' && text[i+1] == '/') { i += 2; while (i < text.Length && text[i] != '\n') i++; kind = "Comment"; }
                else if (i+1 < text.Length && text[i] == '/' && text[i+1] == '*') { i += 2; while (i < text.Length && !(i+1 < text.Length && text[i] == '*' && text[i+1] == '/')) i++; i = Math.Min(text.Length,i+2); kind = "Comment"; }
                else if (text[i] == '"') { i++; while (i < text.Length) { if (text[i] == '\\') { i = Math.Min(text.Length,i+2); continue; } if (text[i++] == '"') break; } kind = "String"; }
                else if (Char.IsLetter(text[i]) || text[i] == '_') { i++; while (i < text.Length && (Char.IsLetterOrDigit(text[i]) || text[i] == '_')) i++; if (keywords.Contains(text.Substring(start,i-start))) kind = "Keyword"; }
                else i++;
                if (kind != null) spans.Add(new ScriptSyntaxSpan { Start = start,Length = i-start,Kind = kind });
            } return spans.AsReadOnly();
        }
    }
}
