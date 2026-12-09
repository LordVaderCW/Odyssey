// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Odyssey.Classes.Systems.Editor.Archives;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>Editable directed VIS room visibility with exact preservation of unaffected text lines.</summary>
    /// <remarks>Schema checked against stock K2 VIS and PyKotor's resource/formats/vis/io_vis.py. Relationships are not silently made symmetric.</remarks>
    public sealed class AreaVisibility
    {
        private sealed class Line { internal string Text, Ending; }
        private sealed class Room { internal string Name; internal int Header; internal readonly List<int> Rows = new List<int>(); }
        private List<Line> lines;
        private readonly List<Room> rooms = new List<Room>();
        private static readonly Encoding TextEncoding = Encoding.GetEncoding(1252, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        /// <summary>Reads bounded VIS text, rejecting truncated counts and ambiguous duplicate rooms.</summary>
        public static AreaVisibility Parse(byte[] bytes)
        {
            if (bytes == null) throw new ArgumentNullException("bytes"); if (bytes.Length > 10485760) throw new InvalidDataException("VIS text exceeds 10 MiB."); string text = TextEncoding.GetString(bytes); if (text.IndexOf('\0') >= 0) throw new InvalidDataException("VIS contains binary NUL bytes.");
            var result = new AreaVisibility { lines = Regex.Matches(text, @"([^\r\n]*)(\r\n|\r|\n|$)").Cast<Match>().Where(m => m.Length > 0).Select(m => new Line { Text = m.Groups[1].Value, Ending = m.Groups[2].Value }).ToList() };
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int index = 0; index < result.lines.Count; index++)
            {
                var tokens = Tokens(result.lines[index].Text); if (tokens.Length == 0 || tokens.Length == 2 && tokens[1].StartsWith("V", StringComparison.OrdinalIgnoreCase)) continue;
                int count; if (tokens.Length != 2 || !Int32.TryParse(tokens[1], out count) || count < 0 || count > 100000) throw new InvalidDataException("Invalid VIS room/count at line " + (index + 1) + "."); ValidateName(tokens[0]); if (!names.Add(tokens[0])) throw new InvalidDataException("VIS repeats room " + tokens[0] + ".");
                var room = new Room { Name = tokens[0], Header = index }; result.rooms.Add(room); var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                while (room.Rows.Count < count) { if (++index >= result.lines.Count) throw new InvalidDataException("VIS ends before " + room.Name + "'s declared visible rooms."); tokens = Tokens(result.lines[index].Text); if (tokens.Length == 0) continue; if (tokens.Length != 1) throw new InvalidDataException("Expected a visible room name at line " + (index + 1) + "."); ValidateName(tokens[0]); if (!seen.Add(tokens[0])) throw new InvalidDataException("VIS duplicates " + room.Name + " -> " + tokens[0]); room.Rows.Add(index); }
            }
            return result;
        }
        /// <summary>Creates an empty VIS resource.</summary>
        public static AreaVisibility Create() { return Parse(new byte[0]); }
        /// <summary>Room header names in file order; referenced-only names remain visible through VisibleFrom.</summary>
        public ReadOnlyCollection<string> Rooms { get { return rooms.Select(room => room.Name).ToList().AsReadOnly(); } }
        /// <summary>Returns the ordered rooms visible from the requested room; missing headers have an empty list.</summary>
        public ReadOnlyCollection<string> VisibleFrom(string name) { var room = Find(name); return (room == null ? new List<string>() : room.Rows.Select(i => Tokens(lines[i].Text)[0]).ToList()).AsReadOnly(); }
        /// <summary>Returns current VIS bytes without normalizing unrelated text.</summary>
        public byte[] GetBytes() { return TextEncoding.GetBytes(String.Concat(lines.Select(line => line.Text + line.Ending).ToArray())); }
        /// <summary>Adds an empty visibility header if absent.</summary>
        public void AddRoom(string name)
        {
            ValidateName(name); if (Find(name) != null) return; var copy = Copy(); string newline = Newline(); if (copy.Count > 0 && copy.Last().Ending.Length == 0) copy.Last().Ending = newline; copy.Add(new Line { Text = name + " 0", Ending = newline }); Accept(copy);
        }
        /// <summary>Adds/removes one directed visibility edge; both room headers must exist.</summary>
        public void SetVisible(string from, string to, bool visible)
        {
            var room = Find(from); if (room == null || Find(to) == null) throw new ArgumentException("Add both VIS room headers before setting visibility."); int row = room.Rows.FirstOrDefault(i => Tokens(lines[i].Text)[0].Equals(to, StringComparison.OrdinalIgnoreCase)); bool exists = room.Rows.Contains(row) && Tokens(lines[row].Text)[0].Equals(to, StringComparison.OrdinalIgnoreCase); if (exists == visible) return;
            var copy = Copy(); ReplaceTokens(copy[room.Header], room.Name + " " + (room.Rows.Count + (visible ? 1 : -1)));
            if (visible) { int after = room.Rows.Count == 0 ? room.Header : room.Rows.Last(); string newline = Newline(); if (copy[after].Ending.Length == 0) copy[after].Ending = newline; copy.Insert(after + 1, new Line { Text = "  " + to, Ending = newline }); } else copy.RemoveAt(row); Accept(copy);
        }
        /// <summary>Renames a header and every reference to it; existing unrelated edges are retained.</summary>
        public void RenameRoom(string oldName, string name)
        {
            ValidateName(name); var room = Find(oldName); if (room == null) throw new ArgumentException("VIS room not found: " + oldName); var existing = Find(name); if (existing != null && existing != room) throw new IOException("VIS room already exists: " + name);
            var copy = Copy(); ReplaceTokens(copy[room.Header], name + " " + room.Rows.Count); foreach (var owner in rooms) foreach (int row in owner.Rows) if (Tokens(copy[row].Text)[0].Equals(oldName, StringComparison.OrdinalIgnoreCase)) ReplaceTokens(copy[row], name); Accept(copy);
        }
        /// <summary>Removes a room header and every incoming/outgoing visibility edge.</summary>
        public void RemoveRoom(string name)
        {
            var copy = Copy(); var removed = new HashSet<int>(); foreach (var room in rooms) { if (room.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) { removed.Add(room.Header); foreach (int row in room.Rows) removed.Add(row); } else { int count = 0; foreach (int row in room.Rows) if (Tokens(copy[row].Text)[0].Equals(name, StringComparison.OrdinalIgnoreCase)) { removed.Add(row); count++; } if (count > 0) ReplaceTokens(copy[room.Header], room.Name + " " + (room.Rows.Count - count)); } } foreach (int row in removed.OrderByDescending(i => i)) copy.RemoveAt(row); Accept(copy);
        }
        private Room Find(string name) { return rooms.FirstOrDefault(room => room.Name.Equals(name, StringComparison.OrdinalIgnoreCase)); }
        private static string[] Tokens(string text) { int comment = text.IndexOf('#'); if (comment >= 0) text = text.Substring(0, comment); return text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries); }
        private static void ValidateName(string name) { ArchiveResource.ValidateName(name); if (name.Any(Char.IsWhiteSpace) || name.Contains("#")) throw new ArgumentException("VIS room names cannot contain whitespace or comment markers."); }
        private List<Line> Copy() { return lines.Select(line => new Line { Text = line.Text, Ending = line.Ending }).ToList(); }
        private string Newline() { return lines.Select(line => line.Ending).FirstOrDefault(s => s.Length > 0) ?? "\r\n"; }
        private static void ReplaceTokens(Line line, string text) { string indent = Regex.Match(line.Text, @"^\s*").Value; int comment = line.Text.IndexOf('#'); line.Text = indent + text + (comment < 0 ? "" : " " + line.Text.Substring(comment)); }
        private void Accept(List<Line> copy) { var parsed = Parse(TextEncoding.GetBytes(String.Concat(copy.Select(line => line.Text + line.Ending).ToArray()))); lines = parsed.lines; rooms.Clear(); rooms.AddRange(parsed.rooms); }
    }
}
