// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Odyssey.Classes.Systems.Editor.Textures
{
    /// <summary>Edits named scalar TXI directives without replacing unknown lines, comments or counted payloads.</summary>
    public static class TextureTxi
    {
        /// <summary>Returns the first matching scalar directive, without its trailing comment.</summary>
        public static string Get(string source, string name)
        { CheckName(name); var match = Regex.Match(source ?? "", @"(?im)^\s*" + Regex.Escape(name) + @"[ \t]+([^\r\n#]*)"); return match.Success ? match.Groups[1].Value.Trim() : ""; }
        /// <summary>Updates all duplicate occurrences of one scalar directive, retaining line endings and comments. Blank values remove that directive.</summary>
        public static string Set(string source, string name, string value)
        {
            CheckName(name); source = source ?? ""; value = value ?? ""; if (value.IndexOfAny(new[] { '\r', '\n', '\0', '#' }) >= 0) throw new ArgumentException("Use one scalar TXI value without a comment.");
            var pattern = new Regex(@"(?im)^([ \t]*)" + Regex.Escape(name) + @"(?:[ \t]+[^\r\n#]*)?([ \t]*#[^\r\n]*)?(\r?\n|$)"); bool found = pattern.IsMatch(source);
            if (found) return pattern.Replace(source, match => value.Length == 0 ? "" : match.Groups[1].Value + name + " " + value + (match.Groups[2].Success ? " " + match.Groups[2].Value.TrimStart() : "") + match.Groups[3].Value);
            return value.Length == 0 ? source : source + (source.Length == 0 || source.EndsWith("\n", StringComparison.Ordinal) ? "" : "\r\n") + name + " " + value + "\r\n";
        }
        /// <summary>Checks basic scalar types without claiming to implement the game's TXI shader parser.</summary>
        public static IList<string> Validate(string source)
        {
            var errors = new List<string>(); foreach (string key in new[] { "numx", "numy", "fps", "decal", "mipmap", "clamp", "bumpmapscaling" }) { string value = Get(source, key); double number; if (value.Length > 0 && (!Double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number) || Double.IsNaN(number) || Double.IsInfinity(number))) errors.Add(key + " needs a finite numeric value."); }
            return errors;
        }
        private static void CheckName(string name) { if (String.IsNullOrEmpty(name) || !Regex.IsMatch(name, @"^[a-zA-Z][a-zA-Z0-9_]*$")) throw new ArgumentException("Use a TXI directive name."); }
    }
}
