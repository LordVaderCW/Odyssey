// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Odyssey.Classes.Systems.Editor.Archives;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>A room model and its world-space placement in an ASCII LYT resource.</summary>
    public sealed class AreaLayoutRoom
    {
        /// <summary>Room model resource name.</summary>
        public string Name { get; internal set; }
        /// <summary>World-space X position.</summary>
        public float X { get; internal set; }
        /// <summary>World-space Y position.</summary>
        public float Y { get; internal set; }
        /// <summary>World-space Z position.</summary>
        public float Z { get; internal set; }
    }
    /// <summary>LYT room editing that retains unrelated lines, comments, tracks, obstacles and door hooks.</summary>
    /// <remarks>Schema checked against stock K2 LYT and PyKotor's resource/formats/lyt/io_lyt.py. Room removal also removes its door hooks; renaming updates their owner names.</remarks>
    public sealed class AreaLayout
    {
        private sealed class Line { internal string Text, Ending; }
        private sealed class Block { internal int Header; internal readonly List<int> Rows = new List<int>(); }
        private List<Line> lines;
        private Block rooms, hooks;
        private static readonly Encoding TextEncoding = Encoding.GetEncoding(1252, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        /// <summary>Reads bounded LYT text without changing its bytes.</summary>
        public static AreaLayout Parse(byte[] bytes)
        {
            if (bytes == null) throw new ArgumentNullException("bytes"); if (bytes.Length > 10485760) throw new InvalidDataException("LYT text exceeds 10 MiB.");
            string text = TextEncoding.GetString(bytes); if (text.IndexOf('\0') >= 0) throw new InvalidDataException("LYT contains binary NUL bytes.");
            var result = new AreaLayout { lines = Regex.Matches(text, @"([^\r\n]*)(\r\n|\r|\n|$)").Cast<Match>().Where(m => m.Length > 0).Select(m => new Line { Text = m.Groups[1].Value, Ending = m.Groups[2].Value }).ToList() };
            result.rooms = result.ReadBlock("roomcount", 4, true); result.hooks = result.ReadBlock("doorhookcount", 10, false); result.ReadBlock("trackcount", 4, false); result.ReadBlock("obstaclecount", 4, false);
            var roomNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase); foreach (var room in result.Rooms) if (!roomNames.Add(room.Name)) throw new InvalidDataException("LYT contains duplicate room " + room.Name + "."); return result;
        }
        /// <summary>Creates an empty LYT resource.</summary>
        public static AreaLayout Create() { return Parse(Encoding.ASCII.GetBytes("#MAXLAYOUT ASCII\r\nbeginlayout\r\n   roomcount 0\r\n   trackcount 0\r\n   obstaclecount 0\r\n   doorhookcount 0\r\nendlayout\r\n")); }
        private static string[] Tokens(string text) { int comment = text.IndexOf('#'); if (comment >= 0) text = text.Substring(0, comment); return text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries); }
        private Block ReadBlock(string keyword, int columns, bool required)
        {
            var headers = Enumerable.Range(0, lines.Count).Where(i => Tokens(lines[i].Text).FirstOrDefault() == keyword).ToArray(); if (headers.Length == 0) { if (required) throw new InvalidDataException("LYT has no " + keyword + " section."); return null; } if (headers.Length != 1) throw new InvalidDataException("LYT repeats " + keyword + ".");
            var block = new Block { Header = headers[0] }; var tokens = Tokens(lines[block.Header].Text); int count; if (tokens.Length != 2 || !Int32.TryParse(tokens[1], out count) || count < 0 || count > 100000) throw new InvalidDataException("Invalid " + keyword + " count.");
            for (int index = block.Header + 1; block.Rows.Count < count; index++) { if (index >= lines.Count) throw new InvalidDataException(keyword + " ends before its declared rows."); tokens = Tokens(lines[index].Text); if (tokens.Length == 0) continue; if (tokens.Length != columns) throw new InvalidDataException("Invalid " + keyword + " row at line " + (index + 1) + "."); ValidateName(tokens[0]); if (columns == 4) { Number(tokens[1]); Number(tokens[2]); Number(tokens[3]); } block.Rows.Add(index); }
            return block;
        }
        private static float Number(string text) { float value; if (!Single.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) || Single.IsNaN(value) || Single.IsInfinity(value)) throw new InvalidDataException("Layout coordinates must be finite numbers: " + text); return value; }
        private static void ValidateName(string name) { ArchiveResource.ValidateName(name); if (name.Any(Char.IsWhiteSpace) || name.Contains("#")) throw new ArgumentException("Layout room names cannot contain whitespace or comment markers."); }
        /// <summary>Room placements in the original layout order.</summary>
        public ReadOnlyCollection<AreaLayoutRoom> Rooms { get { return rooms.Rows.Select(index => { var t = Tokens(lines[index].Text); return new AreaLayoutRoom { Name = t[0], X = Number(t[1]), Y = Number(t[2]), Z = Number(t[3]) }; }).ToList().AsReadOnly(); } }
        /// <summary>Returns exact original bytes when unchanged, or minimally edited lines.</summary>
        public byte[] GetBytes() { return TextEncoding.GetBytes(String.Concat(lines.Select(line => line.Text + line.Ending).ToArray())); }
        /// <summary>Adds a room, rejecting duplicate model names.</summary>
        public void AddRoom(string name, float x, float y, float z)
        {
            ValidateName(name); string row = RoomLine(name, x, y, z); if (Rooms.Any(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) throw new IOException("Room already exists: " + name);
            var copy = Copy(); string newline = Newline(); int after = rooms.Rows.Count == 0 ? rooms.Header : rooms.Rows.Last(); if (copy[after].Ending.Length == 0) copy[after].Ending = newline; copy.Insert(after + 1, new Line { Text = "      " + row, Ending = newline }); SetCount(copy, rooms.Header, rooms.Rows.Count + 1); Accept(copy);
        }
        /// <summary>Updates one room's placement/name; renaming updates door-hook owner names while retaining their remaining data.</summary>
        public void SetRoom(string oldName, string name, float x, float y, float z)
        {
            ValidateName(name); string row = RoomLine(name, x, y, z); int index = FindRoom(oldName); if (Rooms.Any(r => !r.Name.Equals(oldName, StringComparison.OrdinalIgnoreCase) && r.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) throw new IOException("Room already exists: " + name);
            var copy = Copy(); ReplaceTokens(copy[index], row); if (hooks != null) foreach (int hook in hooks.Rows) if (Tokens(copy[hook].Text)[0].Equals(oldName, StringComparison.OrdinalIgnoreCase)) copy[hook].Text = Regex.Replace(copy[hook].Text, @"^(\s*)\S+", m => m.Groups[1].Value + name); Accept(copy);
        }
        /// <summary>Removes one room and its door hooks; tracks, obstacles and other hooks retain their lines.</summary>
        public void RemoveRoom(string name)
        {
            int index = FindRoom(name); var copy = Copy(); var removed = new List<int> { index }; if (hooks != null) { var matches = hooks.Rows.Where(i => Tokens(copy[i].Text)[0].Equals(name, StringComparison.OrdinalIgnoreCase)).ToArray(); removed.AddRange(matches); SetCount(copy, hooks.Header, hooks.Rows.Count - matches.Length); } SetCount(copy, rooms.Header, rooms.Rows.Count - 1); foreach (int row in removed.OrderByDescending(i => i)) copy.RemoveAt(row); Accept(copy);
        }
        private int FindRoom(string name) { foreach (int index in rooms.Rows) if (Tokens(lines[index].Text)[0].Equals(name, StringComparison.OrdinalIgnoreCase)) return index; throw new ArgumentException("Layout room not found: " + name); }
        private static string RoomLine(string name, float x, float y, float z) { foreach (float number in new[] { x, y, z }) if (Single.IsNaN(number) || Single.IsInfinity(number)) throw new ArgumentException("Room coordinates must be finite."); return name + " " + x.ToString("R", CultureInfo.InvariantCulture) + " " + y.ToString("R", CultureInfo.InvariantCulture) + " " + z.ToString("R", CultureInfo.InvariantCulture); }
        private List<Line> Copy() { return lines.Select(line => new Line { Text = line.Text, Ending = line.Ending }).ToList(); }
        private string Newline() { return lines.Select(line => line.Ending).FirstOrDefault(s => s.Length > 0) ?? "\r\n"; }
        private static void ReplaceTokens(Line line, string text) { string indent = Regex.Match(line.Text, @"^\s*").Value; int comment = line.Text.IndexOf('#'); line.Text = indent + text + (comment < 0 ? "" : " " + line.Text.Substring(comment)); }
        private static void SetCount(List<Line> copy, int index, int count) { ReplaceTokens(copy[index], Tokens(copy[index].Text)[0] + " " + count.ToString(CultureInfo.InvariantCulture)); }
        private void Accept(List<Line> copy) { var parsed = Parse(TextEncoding.GetBytes(String.Concat(copy.Select(line => line.Text + line.Ending).ToArray()))); lines = parsed.lines; rooms = parsed.rooms; hooks = parsed.hooks; }
    }
}
