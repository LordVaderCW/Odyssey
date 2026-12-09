// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Odyssey.Classes.Systems.ModelSystem.ASCII;

namespace Odyssey.Classes.Systems.Editor.Models
{
    /// <summary>A source-preserving model draft. Apply through ModelSourceDocument for transactional validation and undo.</summary>
    public sealed partial class ModelSourceEdit
    {
        private sealed class Line { internal int Start, End, ContentEnd; internal string[] Words; }
        private sealed class Block { internal int Start, End; internal string Name, Type; internal bool Animated; }
        private List<Line> lines;
        private List<Block> nodes, animations;
        /// <summary>Current source text.</summary>
        public string Text { get; private set; }
        /// <summary>Creates an independent source draft, retaining every supplied character.</summary>
        public ModelSourceEdit(string text) { Text = text ?? throwNull(); if (Text.Length > AsciiModel.MaximumFileSize || Text.IndexOf('\0') >= 0) throw new InvalidDataException("Expected bounded model source text."); Scan(); }
        private static string throwNull() { throw new ArgumentNullException("text"); }
        private string NewLine { get { return Text.Contains("\r\n") ? "\r\n" : Text.Contains("\n") ? "\n" : Text.Contains("\r") ? "\r" : Environment.NewLine; } }
        private void Scan()
        {
            lines = new List<Line>(); nodes = new List<Block>(); animations = new List<Block>(); int offset = 0; Block node = null, animation = null;
            while (offset < Text.Length) { int end = offset; while (end < Text.Length && Text[end] != '\r' && Text[end] != '\n') end++; int contentEnd = end; if (end < Text.Length && Text[end++] == '\r' && end < Text.Length && Text[end] == '\n') end++; lines.Add(new Line { Start = offset, End = end, ContentEnd = contentEnd, Words = AsciiModel.Words(Text.Substring(offset, contentEnd - offset)) }); offset = end; }
            for (int i = 0; i < lines.Count; i++) { string[] words = lines[i].Words; if (words.Length == 0) continue; string key = words[0].ToLowerInvariant();
                if (key == "newanim") { if (animation != null || node != null || words.Length < 2) throw new InvalidDataException("Nested or incomplete animation declaration."); animation = new Block { Start = i, Name = words[1] }; }
                else if (key == "doneanim") { if (animation == null || node != null) throw new InvalidDataException("Unexpected doneanim."); animation.End = i; animations.Add(animation); animation = null; }
                else if (key == "node") { if (node != null || words.Length < 3) throw new InvalidDataException("Nested or incomplete node declaration."); node = new Block { Start = i, Name = words[2], Type = words[1], Animated = animation != null }; }
                else if (key == "endnode") { if (node == null) throw new InvalidDataException("Unexpected endnode."); node.End = i; nodes.Add(node); node = null; }
            }
            if (node != null || animation != null) throw new InvalidDataException("An ASCII node or animation block is not terminated.");
        }
        /// <summary>Checks the source model declaration and unique base-node/animation identities.</summary>
        public void Validate()
        {
            if (lines.Count(line => Key(line, "newmodel")) != 1) throw new InvalidDataException("Expected one newmodel declaration.");
            if (nodes.Where(node => !node.Animated).GroupBy(node => node.Name, StringComparer.OrdinalIgnoreCase).Any(group => group.Count() > 1)) throw new InvalidDataException("Source editing requires unique base node names.");
            if (animations.GroupBy(block => block.Name, StringComparer.OrdinalIgnoreCase).Any(group => group.Count() > 1)) throw new InvalidDataException("Animation names must be unique.");
        }
        /// <summary>Checks source structure plus MDLOps' requirement for a root in each animation tree. Preview alone can evaluate partial channels that cannot be compiled safely.</summary>
        public void ValidateForCompilation()
        {
            Validate();
            var classification = lines.FirstOrDefault(line => Key(line, "classification")); if (classification == null || classification.Words.Length < 2 || !new[] { "Other", "Effect", "Tile", "Character", "Door", "Lightsaber", "Placeable", "Flyer" }.Contains(classification.Words[1], StringComparer.OrdinalIgnoreCase)) throw new InvalidDataException("Choose a supported model classification before compiling: Other, Effect, Tile, Character, Door, Lightsaber, Placeable or Flyer.");
            foreach (var animation in animations) { int roots = 0; foreach (var node in nodes.Where(node => node.Animated && node.Start > animation.Start && node.End < animation.End)) { var parent = lines.Skip(node.Start + 1).Take(node.End - node.Start - 1).FirstOrDefault(line => Key(line, "parent")); if (parent != null && parent.Words.Length > 1 && parent.Words[1].Equals("NULL", StringComparison.OrdinalIgnoreCase)) roots++; }
                if (roots != 1) throw new InvalidDataException("Animation '" + animation.Name + "' needs exactly one root node with parent NULL before MDLOps compilation. Partial preview channels are not a complete animation tree.");
            }
        }
        /// <summary>Validates an unquoted model identifier before inserting it into source.</summary>
        public static void Identifier(string value) { if (String.IsNullOrWhiteSpace(value) || value.Length > 64 || !Regex.IsMatch(value, @"^[A-Za-z0-9_]+$")) throw new ArgumentException("Use an identifier with 1–64 letters, digits or underscores."); }
        private static bool Key(Line line, string key) { return line.Words.Length > 0 && String.Equals(line.Words[0], key, StringComparison.OrdinalIgnoreCase); }
        private Block Node(int index) { var list = nodes.Where(block => !block.Animated).ToArray(); if (index < 0 || index >= list.Length) throw new ArgumentOutOfRangeException("index"); return list[index]; }
        private Block Animation(int index) { if (index < 0 || index >= animations.Count) throw new ArgumentOutOfRangeException("index"); return animations[index]; }
        private string Slice(Block block) { return Text.Substring(lines[block.Start].Start, lines[block.End].End - lines[block.Start].Start); }
        private void Replace(int start, int length, string value) { Text = Text.Substring(0, start) + value + Text.Substring(start + length); Scan(); }
        private void ReplaceBlock(Block block, string value) { Replace(lines[block.Start].Start, lines[block.End].End - lines[block.Start].Start, value.TrimEnd('\r', '\n') + NewLine); }
        private void SetLine(int index, string value)
        {
            var line = lines[index]; string old = Text.Substring(line.Start, line.ContentEnd - line.Start); string indent = new string(old.TakeWhile(Char.IsWhiteSpace).ToArray()); int comment = old.IndexOf('#'); string tail = comment < 0 ? "" : " " + old.Substring(comment); Replace(line.Start, line.ContentEnd - line.Start, indent + value + tail);
        }
        private void Scalar(int first, int last, int insertion, string key, string value)
        {
            Identifier(key); if (value == null || value.IndexOfAny(new[] { '\r', '\n', '\0', '#' }) >= 0) throw new ArgumentException("Use a single-line property value without comments.");
            int[] found = Enumerable.Range(first, Math.Max(0, last - first)).Where(index => Key(lines[index], key)).ToArray(); if (found.Length > 1) throw new InvalidDataException("The source has multiple " + key + " definitions; edit its source block explicitly.");
            if (found.Length == 1) SetLine(found[0], key + " " + value); else Replace(lines[insertion].Start, 0, "  " + key + " " + value + NewLine);
        }
        /// <summary>Reads a base-node source block, including unsupported properties and array rows.</summary>
        public string GetNodeSource(int index) { return Slice(Node(index)); }
        /// <summary>Replaces one complete node source block; the containing document validates its hierarchy and geometry before commit.</summary>
        public void SetNodeSource(int index, string source) { ReplaceBlock(Node(index), source); }
        /// <summary>Edits one known or custom scalar node property without regenerating unrelated source.</summary>
        public void SetNodeProperty(int index, string key, string value) { Block block = Node(index); Scalar(block.Start + 1, block.End, block.End, key, value); }
        /// <summary>Updates existing lightmap aliases consistently; new source uses MDLOps' bitmap2 field and explicit lightmapped flag.</summary>
        public void SetNodeLightmap(int index, string resourceName, bool enabled)
        {
            Identifier(resourceName); Block block = Node(index); bool legacy = lines.Skip(block.Start + 1).Take(block.End - block.Start - 1).Any(line => Key(line, "lightmap"));
            SetNodeProperty(index, "bitmap2", resourceName); if (legacy) SetNodeProperty(index, "lightmap", resourceName); SetNodeProperty(index, "lightmapped", enabled ? "1" : "0");
        }
        /// <summary>Edits a model header property before the geometry section.</summary>
        public void SetHeaderProperty(string key, string value)
        { int firstNode = nodes.Where(block => !block.Animated).Select(block => block.Start).DefaultIfEmpty(lines.Count).Min(); int begin = lines.FindIndex(line => Key(line, "beginmodelgeom")); int end = begin >= 0 ? begin : firstNode; Scalar(0, end, end, key, value); }
        /// <summary>Adds a base node under the selected parent. Specialized node payloads can be supplied through SetNodeSource.</summary>
        public void AddNode(string type, string name, string parent)
        {
            Identifier(type); Identifier(name); Identifier(parent); if (nodes.Any(node => !node.Animated && String.Equals(node.Name, name, StringComparison.OrdinalIgnoreCase))) throw new ArgumentException("A node already has that name.");
            int insertion = lines.FindIndex(line => Key(line, "endmodelgeom")); if (insertion < 0) throw new InvalidDataException("The model has no endmodelgeom insertion point.");
            Replace(lines[insertion].Start, 0, "node " + type.ToLowerInvariant() + " " + name + NewLine + "  parent " + parent + NewLine + "  position 0 0 0" + NewLine + "  orientation 0 0 1 0" + NewLine + "endnode" + NewLine);
        }
        /// <summary>Reads array rows while excluding comments and blank lines.</summary>
        public string[] GetNodeRows(int index, string key)
        { int first, last; ArrayRange(Node(index), key, out first, out last); if (first < 0) return new string[0]; return lines.Skip(first + 1).Take(last - first - 1).Where(line => line.Words.Length > 0).Select(line => String.Join(" ", line.Words)).ToArray(); }
        private void ArrayRange(Block block, string key, out int first, out int last)
        {
            var matches = Enumerable.Range(block.Start + 1, block.End - block.Start - 1).Where(index => Key(lines[index], key)).ToArray(); if (matches.Length > 1) throw new InvalidDataException("Multiple " + key + " arrays."); first = matches.Length == 0 ? -1 : matches[0]; last = first;
            if (first < 0) return; int count = AsciiModel.ReadCount(lines[first].Words), rows = 0; last = first + 1; while (rows < count && last < block.End) { if (lines[last].Words.Length > 0) rows++; last++; } if (rows != count) throw new InvalidDataException("Truncated " + key + " array.");
        }
        /// <summary>Replaces one counted geometry/weight array while preserving unrelated properties and controller blocks.</summary>
        public void SetNodeRows(int index, string key, IEnumerable<string> rows)
        {
            Identifier(key); string[] values = rows.ToArray(); if (values.Length > AsciiModel.MaximumArrayCount || values.Any(row => row == null || row.IndexOfAny(new[] { '\r', '\n', '\0', '#' }) >= 0)) throw new ArgumentException("Invalid array rows.");
            Block block = Node(index); int first, last; ArrayRange(block, key, out first, out last); string value = "  " + key + " " + values.Length.ToString(CultureInfo.InvariantCulture) + NewLine + String.Concat(values.Select(row => "    " + row + NewLine));
            if (first < 0) Replace(lines[block.End].Start, 0, value); else Replace(lines[first].Start, lines[last - 1].End - lines[first].Start, value);
        }
        /// <summary>Reads one complete local animation, including events and controllers unsupported by preview.</summary>
        public string GetAnimationSource(int index) { return Slice(Animation(index)); }
        /// <summary>Names of local source animations, including event-only clips.</summary>
        public string[] AnimationNames { get { return animations.Select(block => block.Name).ToArray(); } }
        /// <summary>Replaces a complete local animation source block.</summary>
        public void SetAnimationSource(int index, string source) { ReplaceBlock(Animation(index), source); }
        /// <summary>Removes a complete local animation as an explicit source edit.</summary>
        public void RemoveAnimation(int index) { Block block = Animation(index); Replace(lines[block.Start].Start, lines[block.End].End - lines[block.Start].Start, ""); }
        /// <summary>Inserts a complete animation source block before donemodel.</summary>
        public void AddAnimation(string source)
        { int insertion = lines.FindIndex(line => Key(line, "donemodel")); if (insertion < 0) throw new InvalidDataException("No donemodel insertion point."); Replace(lines[insertion].Start, 0, source.TrimEnd('\r', '\n') + NewLine); }
    }
}
