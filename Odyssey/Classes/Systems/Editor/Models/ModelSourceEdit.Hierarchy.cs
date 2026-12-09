// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using Odyssey.Classes.Systems.ModelSystem.ASCII;

namespace Odyssey.Classes.Systems.Editor.Models
{
    public sealed partial class ModelSourceEdit
    {
        /// <summary>Renames a node and known parent, animation and skin-weight references while preserving unrelated text.</summary>
        public void RenameNode(int index, string name)
        {
            Identifier(name); string original = Node(index).Name;
            if (nodes.Any(node => !node.Animated && !String.Equals(node.Name, original, StringComparison.OrdinalIgnoreCase) && String.Equals(node.Name, name, StringComparison.OrdinalIgnoreCase))) throw new ArgumentException("A node already has that name.");
            RewriteReferences(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { { original, name } });
        }
        private void RewriteReferences(IDictionary<string, string> mapping)
        {
            for (int i = lines.Count - 1; i >= 0; i--) { var words = lines[i].Words; if (words.Length == 0) continue;
                int column = Key(lines[i], "node") ? 2 : Key(lines[i], "parent") || Key(lines[i], "animroot") ? 1 : -1;
                if (column >= 0 && words.Length > column && mapping.ContainsKey(words[column])) { words[column] = mapping[words[column]]; SetLine(i, String.Join(" ", words)); }
                else if (Key(lines[i], "weights")) { int count = AsciiModel.ReadCount(words), row = i + 1; for (int n = 0; n < count && row < lines.Count; row++) { var values = lines[row].Words; if (values.Length == 0) continue; n++; bool changed = false; for (int part = 0; part + 1 < values.Length; part += 2) if (mapping.ContainsKey(values[part])) { values[part] = mapping[values[part]]; changed = true; } if (changed) SetLine(row, String.Join(" ", values)); } }
            }
        }
        /// <summary>Changes the source parent. The containing transaction rejects missing parents and cycles.</summary>
        public void ReparentNode(int index, string parent) { Identifier(parent); SetNodeProperty(index, "parent", parent); }
        private HashSet<string> Subtree(IEnumerable<int> indices)
        {
            var model = AsciiModel.Parse(Text); var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase); foreach (int index in indices) { Node(index); result.Add(model.Nodes[index].Name); }
            bool changed; do { changed = false; foreach (var node in model.Nodes) if (result.Contains(node.ParentName) && result.Add(node.Name)) changed = true; } while (changed); return result;
        }
        /// <summary>Deletes selected subtrees and their animation channels. References from surviving skin weights are refused rather than silently changed.</summary>
        public void DeleteNodes(IEnumerable<int> indices)
        {
            var removed = Subtree(indices); var model = AsciiModel.Parse(Text); if (model.Nodes.All(node => removed.Contains(node.Name))) throw new InvalidOperationException("Keep at least one root node.");
            foreach (var node in model.Nodes.Where(node => !removed.Contains(node.Name) && node.Mesh != null)) if (node.Mesh.SkinWeights.SelectMany(row => row).Any(weight => removed.Contains(weight.BoneName))) throw new InvalidOperationException("A surviving skin is weighted to the deleted subtree. Reassign its weights first.");
            foreach (var block in nodes.Where(node => removed.Contains(node.Name)).OrderByDescending(node => node.Start).ToArray()) Replace(lines[block.Start].Start, lines[block.End].End - lines[block.Start].Start, "");
        }
        /// <summary>Copies complete source subtrees to bounded SDK XML. Animation clips remain separate explicit assets.</summary>
        public string CopyNodes(IEnumerable<int> indices)
        {
            var selected = Subtree(indices); var builder = new StringBuilder(); using (var writer = XmlWriter.Create(builder, new XmlWriterSettings { OmitXmlDeclaration = true })) { writer.WriteStartElement("OdysseyModelNodes"); writer.WriteAttributeString("version", "1"); foreach (var block in nodes.Where(node => !node.Animated && selected.Contains(node.Name))) { writer.WriteStartElement("Node"); writer.WriteString(Slice(block)); writer.WriteEndElement(); } writer.WriteEndElement(); } return builder.ToString();
        }
        /// <summary>Pastes independent source nodes under the selected parent, assigning unique names and remapping internal parents and skin weights.</summary>
        public string[] PasteNodes(string xml, string parent)
        {
            Identifier(parent); var sources = new List<string>(); var document = new XmlDocument { XmlResolver = null };
            using (var reader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 16777216 })) document.Load(reader);
            if (document.DocumentElement == null || document.DocumentElement.Name != "OdysseyModelNodes" || document.DocumentElement.GetAttribute("version") != "1") throw new InvalidDataException("Expected Odyssey model-node XML version 1.");
            foreach (XmlNode child in document.DocumentElement.ChildNodes) if (child is XmlElement) { if (child.Name != "Node") throw new InvalidDataException("Unexpected model clipboard element."); sources.Add(child.InnerText); }
            var fragment = new ModelSourceEdit(String.Concat(sources)); if (fragment.nodes.Count == 0 || fragment.nodes.Any(node => node.Animated)) throw new InvalidDataException("The clipboard contains no base model nodes.");
            var used = new HashSet<string>(nodes.Where(node => !node.Animated).Select(node => node.Name), StringComparer.OrdinalIgnoreCase); var mapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var node in fragment.nodes) { Identifier(node.Name); string stem = node.Name.Length > 52 ? node.Name.Substring(0, 52) : node.Name, candidate = node.Name; int suffix = 1; while (!used.Add(candidate)) candidate = stem + "_copy" + suffix++; if (mapping.ContainsKey(node.Name)) throw new InvalidDataException("Clipboard node names are ambiguous."); mapping.Add(node.Name, candidate); }
            var externalParents = new List<int>(); for (int i = 0; i < fragment.nodes.Count; i++) { Block block = fragment.Node(i); var parentLine = fragment.lines.Skip(block.Start + 1).Take(block.End - block.Start - 1).FirstOrDefault(line => Key(line, "parent")); if (parentLine == null || parentLine.Words.Length < 2 || !mapping.ContainsKey(parentLine.Words[1])) externalParents.Add(i); }
            fragment.RewriteReferences(mapping); foreach (int index in externalParents) fragment.SetNodeProperty(index, "parent", parent);
            int insertion = lines.FindIndex(line => Key(line, "endmodelgeom")); if (insertion < 0) throw new InvalidDataException("No endmodelgeom insertion point."); Replace(lines[insertion].Start, 0, fragment.Text.TrimEnd('\r', '\n') + NewLine); return mapping.Values.ToArray();
        }
        /// <summary>Changes model declarations without renaming node identities or external resource references.</summary>
        public void RenameModel(string name)
        {
            Identifier(name);
            for (int i = lines.Count - 1; i >= 0; i--) { var words = lines[i].Words; int column = Key(lines[i], "newmodel") || Key(lines[i], "beginmodelgeom") || Key(lines[i], "endmodelgeom") || Key(lines[i], "donemodel") || Key(lines[i], "setsupermodel") ? 1 : Key(lines[i], "newanim") || Key(lines[i], "doneanim") ? 2 : -1; if (column >= 0 && words.Length > column) { words[column] = name; SetLine(i, String.Join(" ", words)); } }
        }
    }
}
